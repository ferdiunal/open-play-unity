// Adapted from Mirror's snapshot interpolation (MIT). See Runtime/THIRD-PARTY-NOTICES.md in this package.
using System;

namespace OpenPlay.Net
{
    /// <summary>
    /// Says which moment of a sender's time to draw.
    ///
    /// <para>A sender (the host of a room) publishes its state at a steady rate and stamps each state with its own clock. Drawing the newest state as soon as
    /// it arrives stutters, because the line delivers unevenly. This clock stays a little behind the newest state, so there are states on both sides to blend,
    /// and it moves on evenly.</para>
    /// <para><b>Use:</b> call <see cref="Observe"/> for each state that arrives, then <see cref="Advance"/> once a frame, then blend the two states around
    /// <see cref="RenderMs"/>.</para>
    /// <para><b>Rules:</b> the clock runs up to 2 % faster or 4 % slower until it is where it should be, so a line that changes does not make players jump.
    /// It never goes back: past the newest state it waits until half of the buffer is there again. It skips forward only when it is more than two buffers behind.
    /// A difference of more than <see cref="RestartMs"/> means that the sender started its clock again; this clock then starts over too.</para>
    /// <para>All times are milliseconds. Not thread-safe; use it from one thread.</para>
    /// </summary>
    public sealed class NetClock
    {
        /// <summary>A newest state farther than this from where the clock stands belongs to another clock: start over.</summary>
        public const double RestartMs = 1000.0;

        private const double CatchUpSpeed = 0.02;
        private const double SlowDownSpeed = 0.04;
        private const double DriftIntervals = 1.0;
        private const double DriftWindowMs = 1000.0;
        private const double DeliveryWindowMs = 2000.0;

        private readonly MovingAverage _behind;
        private readonly MovingAverage _delivery;
        private double _rate = 1.0;
        private double _arrivedAt;
        private bool _justStarted;
        private bool _waiting;
        private bool _fresh;

        /// <summary>Creates a clock for one sender.</summary>
        /// <param name="sendIntervalMs">How often the sender publishes, for example <c>1000.0 / 30</c>; less than 1 counts as 1.</param>
        /// <param name="tolerance">How many send intervals the buffer holds on top of the one that is drawn; 1 is enough for an even line.</param>
        /// <param name="minBufferMs">The smallest buffer; 0 means two send intervals.</param>
        /// <param name="maxBufferMs">The largest buffer; 0 means fifteen send intervals.</param>
        public NetClock(double sendIntervalMs, double tolerance = 1.0, double minBufferMs = 0, double maxBufferMs = 0)
        {
            IntervalMs = Math.Max(1.0, sendIntervalMs);
            Tolerance = tolerance;
            MinBufferMs = minBufferMs > 0 ? minBufferMs : 2.0 * IntervalMs;
            MaxBufferMs = Math.Max(MinBufferMs, maxBufferMs > 0 ? maxBufferMs : 15.0 * IntervalMs);
            _behind = new MovingAverage((int)MovingAverage.RoundHalfAway(DriftWindowMs / IntervalMs));
            _delivery = new MovingAverage((int)MovingAverage.RoundHalfAway(DeliveryWindowMs / IntervalMs));
        }

        /// <summary>The send interval of the sender.</summary>
        public double IntervalMs { get; }

        /// <summary>How many send intervals the buffer holds on top of the one that is drawn.</summary>
        public double Tolerance { get; }

        /// <summary>The smallest buffer.</summary>
        public double MinBufferMs { get; }

        /// <summary>The largest buffer.</summary>
        public double MaxBufferMs { get; }

        /// <summary><c>true</c> once a state has arrived.</summary>
        public bool IsStarted { get; private set; }

        /// <summary>The sender's time to draw at; 0 before the first state.</summary>
        public double RenderMs { get; private set; }

        /// <summary>The time stamp of the newest state; 0 before the first one.</summary>
        public double NewestMs { get; private set; }

        /// <summary>How far behind the newest state the clock wants to be.</summary>
        public double BufferMs => Math.Min(MaxBufferMs, Math.Max(MinBufferMs, IntervalMs * (1.0 + Tolerance) + JitterMs));

        /// <summary>How uneven the arrivals are: the standard deviation of the time between two of them.</summary>
        public double JitterMs => _delivery.Deviation;

        /// <summary>How far the clock is from where it wants to be, averaged; positive when it is too far behind.</summary>
        public double DriftMs => _behind.Count == 0 ? 0 : _behind.Mean - BufferMs;

        /// <summary>The speed of the clock: 1 is normal, 0 while it waits.</summary>
        public double Speed => _waiting ? 0 : _rate;

        /// <summary>How often the clock had to wait for a state.</summary>
        public int Waits { get; private set; }

        /// <summary>How often the clock skipped forward.</summary>
        public int Skips { get; private set; }

        /// <summary>How often the clock started over because the sender's clock did.</summary>
        public int Restarts { get; private set; }

        /// <summary>Notes that a state arrived.</summary>
        /// <param name="remoteMs">The time stamp of the state (the sender's clock).</param>
        /// <param name="localMs">When it arrived (the clock that <see cref="Advance"/> moves).</param>
        /// <returns><c>false</c> when the state is not newer than the newest one: it came late or twice, do not draw it.</returns>
        public bool Observe(double remoteMs, double localMs)
        {
            if (IsStarted && remoteMs <= NewestMs && NewestMs - remoteMs <= RestartMs) return false;
            if (!IsStarted || Math.Abs(remoteMs - RenderMs) > RestartMs + BufferMs)
            {
                Restart(remoteMs, localMs);
                return true;
            }
            if (localMs > _arrivedAt)
            {
                // States that arrive together (a stall on a stream) count as one arrival.
                _delivery.Add(localMs - _arrivedAt);
                _arrivedAt = localMs;
            }
            NewestMs = remoteMs;
            _fresh = true;
            return true;
        }

        /// <summary>Moves the clock. Call it once a frame, also when nothing arrived, after the frame's <see cref="Observe"/> calls.</summary>
        /// <param name="deltaMs">The time since the last frame; a negative value counts as 0.</param>
        /// <returns><see cref="RenderMs"/>.</returns>
        public double Advance(double deltaMs)
        {
            if (!IsStarted) return 0;
            if (_justStarted)
            {
                // The time of this frame passed before the first state came.
                _justStarted = false;
                return RenderMs;
            }
            if (_waiting && NewestMs - RenderMs >= BufferMs * 0.5)
            {
                _waiting = false;
                _behind.Clear();
            }
            if (!_waiting) RenderMs += Math.Max(0, deltaMs) * _rate;
            if (_fresh)
            {
                _fresh = false;
                Steer();
            }
            return RenderMs;
        }

        /// <summary>Forgets the sender and the measured line. The counters stay.</summary>
        public void Clear()
        {
            IsStarted = false;
            RenderMs = 0;
            NewestMs = 0;
            _justStarted = false;
            _waiting = false;
            _fresh = false;
            _arrivedAt = 0;
            _rate = 1.0;
            _behind.Clear();
            _delivery.Clear();
        }

        private void Restart(double remoteMs, double localMs)
        {
            if (IsStarted) Restarts++;
            IsStarted = true;
            NewestMs = remoteMs;
            RenderMs = remoteMs - BufferMs;
            _arrivedAt = localMs;
            _justStarted = true;
            _waiting = false;
            _fresh = false;
            _rate = 1.0;
            _behind.Clear();
        }

        private void Steer()
        {
            var buffer = BufferMs;
            var gap = NewestMs - RenderMs;
            if (gap < 0)
            {
                if (_waiting) return;
                _waiting = true;
                Waits++;
                return;
            }
            if (_waiting) return;
            if (gap > 2.0 * buffer)
            {
                gap = 2.0 * buffer;
                RenderMs = NewestMs - gap;
                Skips++;
                _behind.Clear();
            }
            _behind.Add(gap);
            var off = _behind.Mean - buffer;
            var limit = DriftIntervals * IntervalMs;
            if (off > limit) _rate = 1.0 + CatchUpSpeed;
            else if (off < -limit) _rate = 1.0 - SlowDownSpeed;
            else _rate = 1.0;
        }
    }
}
