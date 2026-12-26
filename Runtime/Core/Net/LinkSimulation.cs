using OpenPlay.Support;

namespace OpenPlay.Net
{
    /// <summary>
    /// A bad line for tests: delay, variation and loss on top of the real connection (see <see cref="Realtime.RealtimeOptions.SimulateLink"/>).
    ///
    /// <para>Two games on one desk talk without any delay, so a match that only works there looks fine. The setting works in the editor and in development builds;
    /// a release build refuses it with <c>simulate_link_in_release</c> and does not contain the code.</para>
    /// <para>The connection is a stream: nothing disappears and the order stays. A lost message is sent again, so it arrives <see cref="RetransmitMs"/> later and
    /// everything behind it waits. Connecting and closing are not delayed; a message still on its way when the socket closes is lost.</para>
    /// </summary>
    public sealed class LinkSimulation
    {
        /// <summary>Added to each message in each direction, 0 to 2000. 60 adds 120 to the round trip.</summary>
        public int LatencyMs { get; set; }

        /// <summary>Up to this much more, at random, 0 to 1000.</summary>
        public int JitterMs { get; set; }

        /// <summary>The share of messages that get lost on the way, 0 to 50.</summary>
        public int LossPercent { get; set; }

        /// <summary>How much later a lost message arrives, 0 to 5000.</summary>
        public int RetransmitMs { get; set; } = 200;

        /// <summary>The same number gives the same line again; <c>null</c> picks a new line each time. 0 to 9007199254740991.</summary>
        public long? Seed { get; set; }

        /// <summary>Whether this build contains the simulator.</summary>
        internal const bool Available =
#if UNITY_EDITOR || DEVELOPMENT_BUILD || OPENPLAY_SIMULATED_LINK
            true;
#else
            false;
#endif

        internal void Validate(bool available)
        {
            if (!available) throw Guard.ConfigurationError("simulate_link_in_release");
            Check(LatencyMs, 2000, "simulate_link_latency_ms_out_of_range");
            Check(JitterMs, 1000, "simulate_link_jitter_ms_out_of_range");
            Check(LossPercent, 50, "simulate_link_loss_percent_out_of_range");
            Check(RetransmitMs, 5000, "simulate_link_retransmit_ms_out_of_range");
            Check(Seed ?? 0, 9007199254740991L, "simulate_link_seed_out_of_range");
        }

        private static void Check(long value, long max, string code)
        {
            if (value < 0 || value > max) throw Guard.ConfigurationError(code);
        }
    }
}
