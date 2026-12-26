using System.Globalization;
using System.Text;
using OpenPlay.Realtime;

namespace OpenPlay.Diagnostics
{
    /// <summary>What a <see cref="DiagnosticEvent"/> reports.</summary>
    public enum DiagnosticEventKind
    {
        /// <summary>One HTTP request ended: <c>Operation</c>, <c>Status</c>, <c>DurationMs</c>, <c>Attempt</c>, <c>Code</c>.</summary>
        Request,

        /// <summary>A request that failed is sent again: <c>Operation</c>, <c>Attempt</c> (the number of the new attempt), <c>Status</c> and <c>Code</c> of the failure.</summary>
        Retry,

        /// <summary>The server marked an operation as deprecated. Reported once for each <c>Operation</c>.</summary>
        Deprecated,

        /// <summary>The realtime connection changed its state: <c>From</c>, <c>To</c>.</summary>
        RealtimeState,

        /// <summary>A realtime frame was sent: <c>Frame</c>, <c>Bytes</c>.</summary>
        FrameSent,

        /// <summary>A realtime frame arrived: <c>Frame</c>, <c>Bytes</c>.</summary>
        FrameReceived,

        /// <summary>A realtime socket was closed: <c>CloseCode</c>, <c>Reason</c>.</summary>
        RealtimeClosed,
    }

    /// <summary>The one place that turns a <see cref="DiagnosticEventKind"/> into the text used in logs.</summary>
    public static class DiagnosticEventKinds
    {
        /// <summary>The name shared by all Open Play SDKs, for example <c>frame_sent</c>.</summary>
        /// <param name="kind">The kind.</param>
        /// <returns>The lower-case name.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Contract"/>: the value is not a member of the enum.</exception>
        public static string ToWire(DiagnosticEventKind kind)
        {
            switch (kind)
            {
                case DiagnosticEventKind.Request: return "request";
                case DiagnosticEventKind.Retry: return "retry";
                case DiagnosticEventKind.Deprecated: return "deprecated";
                case DiagnosticEventKind.RealtimeState: return "realtime_state";
                case DiagnosticEventKind.FrameSent: return "frame_sent";
                case DiagnosticEventKind.FrameReceived: return "frame_received";
                case DiagnosticEventKind.RealtimeClosed: return "realtime_closed";
                default: throw new OpenPlayException(ErrorKind.Contract, null, 0, "diagnostic_kind_unknown", "diagnostics");
            }
        }
    }

    /// <summary>
    /// One thing the SDK did, for logs and support (see <see cref="OpenPlayOptions.Diagnostics"/>).
    ///
    /// <para>It never holds a token, a message body, the id of a player, room or scene, a password, or the query part of an address.
    /// Fields that a kind does not use are <c>null</c>.</para>
    /// </summary>
    public sealed class DiagnosticEvent
    {
        internal DiagnosticEvent(DiagnosticEventKind kind)
        {
            Kind = kind;
        }

        /// <summary>What happened.</summary>
        public DiagnosticEventKind Kind { get; }

        /// <summary>The method and the path of the request; ids in the path are written as <c>{id}</c>, the query is left out.</summary>
        public string Operation { get; internal set; }

        /// <summary>The HTTP status, or <c>null</c> when there was no answer.</summary>
        public int? Status { get; internal set; }

        /// <summary>How long the request took, in milliseconds.</summary>
        public long? DurationMs { get; internal set; }

        /// <summary>The number of the attempt, starting at 1.</summary>
        public int? Attempt { get; internal set; }

        /// <summary>The machine code of the failure. Without an answer it is <c>network</c>, <c>timeout</c>, <c>cancelled</c> or <c>disposed</c>.</summary>
        public string Code { get; internal set; }

        /// <summary>The type of the realtime frame, for example <c>Input</c>; <c>null</c> for a frame the client could not read.</summary>
        public string Frame { get; internal set; }

        /// <summary>The size of the realtime frame in bytes.</summary>
        public int? Bytes { get; internal set; }

        /// <summary>The state before the change.</summary>
        public RealtimeConnectionState? From { get; internal set; }

        /// <summary>The state after the change.</summary>
        public RealtimeConnectionState? To { get; internal set; }

        /// <summary>Why the socket was closed, for example <c>heartbeat_timeout</c>.</summary>
        public string Reason { get; internal set; }

        /// <summary>The WebSocket close code.</summary>
        public int? CloseCode { get; internal set; }

        /// <summary>One line for a log: the kind and the fields that are set.</summary>
        /// <returns>For example <c>request operation="POST /v1/realtime/tickets" status=200 duration_ms=41 attempt=1</c>.</returns>
        public override string ToString()
        {
            var text = new StringBuilder(DiagnosticEventKinds.ToWire(Kind));
            if (Operation != null) text.Append(" operation=\"").Append(Operation).Append('"');
            Append(text, "status", Status);
            Append(text, "duration_ms", DurationMs);
            Append(text, "attempt", Attempt);
            Append(text, "code", Code);
            Append(text, "frame", Frame);
            Append(text, "bytes", Bytes);
            if (From.HasValue) Append(text, "from", From.Value.ToString());
            if (To.HasValue) Append(text, "to", To.Value.ToString());
            Append(text, "reason", Reason);
            Append(text, "close_code", CloseCode);
            return text.ToString();
        }

        private static void Append(StringBuilder text, string name, long? value)
        {
            if (value.HasValue) text.Append(' ').Append(name).Append('=').Append(value.Value.ToString(CultureInfo.InvariantCulture));
        }

        private static void Append(StringBuilder text, string name, string value)
        {
            if (value != null) text.Append(' ').Append(name).Append('=').Append(value);
        }
    }
}
