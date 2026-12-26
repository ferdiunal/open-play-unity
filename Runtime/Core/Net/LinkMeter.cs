// The quality steps are adapted from Mirror's ConnectionQuality (MIT). See Runtime/THIRD-PARTY-NOTICES.md in this package.
using System;

namespace OpenPlay.Net
{
    /// <summary>How a line feels in a fast game.</summary>
    public enum LinkQuality
    {
        /// <summary>Too few measurements yet.</summary>
        Estimating,

        /// <summary>Hard to play: over 400 ms, or a very uneven line.</summary>
        Poor,

        /// <summary>The delay is felt: up to 400 ms.</summary>
        Fair,

        /// <summary>Good for almost everybody: up to 200 ms.</summary>
        Good,

        /// <summary>Up to 100 ms, and even.</summary>
        Excellent,
    }

    /// <summary>The one place that turns a <see cref="LinkQuality"/> into text.</summary>
    public static class LinkQualities
    {
        /// <summary>The name shared by all Open Play SDKs, for example <c>good</c>.</summary>
        /// <param name="quality">The quality.</param>
        /// <returns>The lower-case name.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Contract"/>: the value is not a member of the enum.</exception>
        public static string ToWire(LinkQuality quality)
        {
            switch (quality)
            {
                case LinkQuality.Estimating: return "estimating";
                case LinkQuality.Poor: return "poor";
                case LinkQuality.Fair: return "fair";
                case LinkQuality.Good: return "good";
                case LinkQuality.Excellent: return "excellent";
                default: throw new OpenPlayException(ErrorKind.Contract, null, 0, "link_quality_unknown", "net.link_meter");
            }
        }
    }

    /// <summary>The traffic of one second.</summary>
    public readonly struct LinkTraffic
    {
        internal LinkTraffic(long sentMessages, long sentBytes, long receivedMessages, long receivedBytes)
        {
            SentMessages = sentMessages;
            SentBytes = sentBytes;
            ReceivedMessages = receivedMessages;
            ReceivedBytes = receivedBytes;
        }

        /// <summary>Messages sent.</summary>
        public long SentMessages { get; }

        /// <summary>Bytes sent.</summary>
        public long SentBytes { get; }

        /// <summary>Messages received.</summary>
        public long ReceivedMessages { get; }

        /// <summary>Bytes received.</summary>
        public long ReceivedBytes { get; }
    }

    /// <summary>
    /// Measures how good a line is: the round trip, how much it varies, and the traffic.
    ///
    /// <para><c>client.Realtime.LinkMeter</c> is the one for the line between the game and Open Play; the SDK feeds it. A game that knows how long another
    /// player's answer takes keeps one of its own and calls <see cref="Sample"/>. All times are milliseconds. Safe to use from any thread.</para>
    /// </summary>
    public sealed class LinkMeter
    {
        /// <summary>How many round trips the average covers.</summary>
        public const int AverageSamples = 20;

        /// <summary>With fewer measurements than this the quality is <see cref="LinkQuality.Estimating"/>.</summary>
        public const int MinSamples = 5;

        private const long TrafficWindowMs = 1000;

        private readonly object _gate = new object();
        private readonly MovingAverage _rtt = new MovingAverage(AverageSamples);
        private readonly Func<long> _nowMs;
        private LinkTraffic _total;
        private LinkTraffic _windowStart;
        private LinkTraffic _perSecond;
        private long? _windowAt;

        /// <summary>Creates an empty meter. Call <see cref="Tick"/> once a frame if you read <see cref="PerSecond"/>.</summary>
        public LinkMeter()
        {
        }

        /// <summary>A meter that moves its own traffic window with the clock of the SDK.</summary>
        internal LinkMeter(Func<long> nowMs)
        {
            _nowMs = nowMs;
        }

        /// <summary>The averaged round trip; 0 before the first measurement.</summary>
        public double RttMs
        {
            get { lock (_gate) return _rtt.Mean; }
        }

        /// <summary>How much the round trip varies (its standard deviation).</summary>
        public double JitterMs
        {
            get { lock (_gate) return _rtt.Deviation; }
        }

        /// <summary>How many round trips were measured since the last <see cref="Reset"/>.</summary>
        public int Samples
        {
            get { lock (_gate) return _rtt.Count; }
        }

        /// <summary>The quality of the line.</summary>
        public LinkQuality Quality
        {
            get { lock (_gate) return _rtt.Count < MinSamples ? LinkQuality.Estimating : QualityOf(_rtt.Mean, _rtt.Deviation); }
        }

        /// <summary>All traffic since the meter was created.</summary>
        public LinkTraffic Total
        {
            get { lock (_gate) return _total; }
        }

        /// <summary>The traffic of the last whole second.</summary>
        public LinkTraffic PerSecond
        {
            get
            {
                lock (_gate)
                {
                    if (_nowMs != null) TickLocked(_nowMs());
                    return _perSecond;
                }
            }
        }

        /// <summary>The quality of a line with this round trip and this variation.</summary>
        /// <param name="rttMs">The round trip.</param>
        /// <param name="jitterMs">Its standard deviation.</param>
        /// <returns>The quality; never <see cref="LinkQuality.Estimating"/>.</returns>
        public static LinkQuality QualityOf(double rttMs, double jitterMs)
        {
            if (rttMs <= 100 && jitterMs <= 30) return LinkQuality.Excellent;
            if (rttMs <= 200 && jitterMs <= 60) return LinkQuality.Good;
            if (rttMs <= 400 && jitterMs <= 120) return LinkQuality.Fair;
            return LinkQuality.Poor;
        }

        /// <summary>Notes one measured round trip.</summary>
        /// <param name="rttMs">The round trip; a negative one is ignored.</param>
        public void Sample(double rttMs)
        {
            if (!(rttMs >= 0)) return;
            lock (_gate) _rtt.Add(rttMs);
        }

        /// <summary>Counts one message that was sent.</summary>
        /// <param name="bytes">Its size.</param>
        public void CountSent(int bytes)
        {
            lock (_gate)
            {
                if (_nowMs != null) TickLocked(_nowMs());
                _total = new LinkTraffic(_total.SentMessages + 1, _total.SentBytes + bytes, _total.ReceivedMessages, _total.ReceivedBytes);
            }
        }

        /// <summary>Counts one message that was received.</summary>
        /// <param name="bytes">Its size.</param>
        public void CountReceived(int bytes)
        {
            lock (_gate)
            {
                if (_nowMs != null) TickLocked(_nowMs());
                _total = new LinkTraffic(_total.SentMessages, _total.SentBytes, _total.ReceivedMessages + 1, _total.ReceivedBytes + bytes);
            }
        }

        /// <summary>Moves the window of <see cref="PerSecond"/>. The meter of the SDK does this by itself.</summary>
        /// <param name="nowMs">A clock in milliseconds that never goes back.</param>
        public void Tick(long nowMs)
        {
            lock (_gate) TickLocked(nowMs);
        }

        /// <summary>Forgets the round trips, because the line is a new one. The traffic counters stay.</summary>
        public void Reset()
        {
            lock (_gate) _rtt.Clear();
        }

        private void TickLocked(long nowMs)
        {
            if (!_windowAt.HasValue)
            {
                _windowAt = nowMs;
                _windowStart = _total;
                return;
            }
            var passed = nowMs - _windowAt.Value;
            if (passed < TrafficWindowMs) return;
            _perSecond = new LinkTraffic(
                Rate(_total.SentMessages - _windowStart.SentMessages, passed),
                Rate(_total.SentBytes - _windowStart.SentBytes, passed),
                Rate(_total.ReceivedMessages - _windowStart.ReceivedMessages, passed),
                Rate(_total.ReceivedBytes - _windowStart.ReceivedBytes, passed));
            _windowAt = nowMs;
            _windowStart = _total;
        }

        private static long Rate(long amount, long passedMs) => (long)MovingAverage.RoundHalfAway(amount * 1000.0 / passedMs);
    }
}
