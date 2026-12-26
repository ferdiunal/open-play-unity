using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using OpenPlay.Realtime;
using OpenPlay.Support;

namespace OpenPlay.Diagnostics
{
    /// <summary>
    /// Hands events to the one optional listener. Without a listener every call is a cheap no-op; a listener that throws is ignored.
    /// </summary>
    internal sealed class DiagnosticHub
    {
        internal static readonly DiagnosticHub Silent = new DiagnosticHub(null, null);

        private const int MaxDeprecatedOperations = 256;

        private readonly Action<DiagnosticEvent> _listener;
        private readonly SynchronizationContext _events;
        private readonly HashSet<string> _deprecated = new HashSet<string>(StringComparer.Ordinal);

        internal DiagnosticHub(Action<DiagnosticEvent> listener, SynchronizationContext events)
        {
            _listener = listener;
            _events = events;
        }

        internal bool Enabled => _listener != null;

        internal void Request(string method, string path, int? status, long durationMs, int attempt, string code)
        {
            if (!Enabled) return;
            Emit(new DiagnosticEvent(DiagnosticEventKind.Request)
            {
                Operation = OperationOf(method, path), Status = status, DurationMs = Math.Max(0, durationMs), Attempt = attempt, Code = Guard.SafeMetadata(code),
            });
        }

        internal void Retry(string method, string path, int attempt, OpenPlayException failure)
        {
            if (!Enabled) return;
            Emit(new DiagnosticEvent(DiagnosticEventKind.Retry) { Operation = OperationOf(method, path), Attempt = attempt, Status = failure.Status, Code = CodeOf(failure) });
        }

        internal void Deprecated(string method, string path)
        {
            if (!Enabled) return;
            var operation = OperationOf(method, path);
            lock (_deprecated)
            {
                if (_deprecated.Count >= MaxDeprecatedOperations || !_deprecated.Add(operation)) return;
            }
            Emit(new DiagnosticEvent(DiagnosticEventKind.Deprecated) { Operation = operation });
        }

        internal void State(RealtimeConnectionState from, RealtimeConnectionState to)
        {
            if (Enabled) Emit(new DiagnosticEvent(DiagnosticEventKind.RealtimeState) { From = from, To = to });
        }

        internal void FrameSent(string frame, int bytes)
        {
            if (Enabled) Emit(new DiagnosticEvent(DiagnosticEventKind.FrameSent) { Frame = frame, Bytes = bytes });
        }

        internal void FrameReceived(string frame, int bytes)
        {
            if (Enabled) Emit(new DiagnosticEvent(DiagnosticEventKind.FrameReceived) { Frame = frame, Bytes = bytes });
        }

        internal void Closed(int closeCode, string reason)
        {
            if (Enabled) Emit(new DiagnosticEvent(DiagnosticEventKind.RealtimeClosed) { CloseCode = closeCode, Reason = ReasonOf(reason) });
        }

        /// <summary>The code of a failure; a failure without an answer from the server is named after its kind.</summary>
        internal static string CodeOf(OpenPlayException error)
        {
            if (error.Code != null) return error.Code;
            switch (error.Kind)
            {
                case ErrorKind.Network: return "network";
                case ErrorKind.Timeout: return "timeout";
                case ErrorKind.Cancelled: return "cancelled";
                case ErrorKind.Disposed: return "disposed";
                default: return null;
            }
        }

        /// <summary><c>METHOD /path</c> without the query; a part of the path that is an id becomes <c>{id}</c>.</summary>
        internal static string OperationOf(string method, string path)
        {
            var query = path.IndexOf('?');
            var parts = (query < 0 ? path : path.Substring(0, query)).Split('/');
            var text = new StringBuilder(method.Length + path.Length + 1);
            text.Append(method).Append(' ');
            for (var i = 0; i < parts.Length; i++)
            {
                if (i > 0) text.Append('/');
                text.Append(Guid.TryParse(parts[i], out _) ? "{id}" : parts[i]);
            }
            return text.ToString();
        }

        /// <summary>
        /// A close reason that is safe to report: words of lower-case letters, joined by <c>_</c>. Anything else (it could hold an id) is left out.
        /// </summary>
        internal static string ReasonOf(string reason)
        {
            if (string.IsNullOrEmpty(reason) || reason.Length > 64) return null;
            var text = new StringBuilder(reason.Length);
            foreach (var c in reason)
            {
                if (c == ' ') text.Append('_');
                else if ((c >= 'a' && c <= 'z') || c == '_') text.Append(c);
                else return null;
            }
            return text.ToString();
        }

        private void Emit(DiagnosticEvent item)
        {
            if (_events != null) _events.Post(state => Call((DiagnosticEvent)state), item);
            else Call(item);
        }

        private void Call(DiagnosticEvent item)
        {
            try
            {
                _listener(item);
            }
            catch (Exception)
            {
                // The listener belongs to the game; its mistakes must not reach the SDK.
            }
        }
    }
}
