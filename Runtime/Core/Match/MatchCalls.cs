using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Http;
using OpenPlay.Json;
using OpenPlay.Plugins;
using OpenPlay.Support;

namespace OpenPlay.Match
{
    /// <summary>Where the messages of the match plugin go. The digest of the server's schema is not compared, so the SDK works with every server that knows the messages.</summary>
    internal static class MatchRoutes
    {
        internal const string PluginId = "match";
        internal const int SchemaVersion = 1;

        private const string QueryPathTemplate = "/v1/plugins/{plugin_id}/queries/{message_type}";
        private const string CommandPathTemplate = "/v1/plugins/{plugin_id}/commands/{message_type}";

        internal static bool IsQuery(MatchMessage message)
        {
            switch (message)
            {
                case MatchMessage.PlayerStateGet:
                case MatchMessage.SessionCurrentGet:
                case MatchMessage.SessionTicketGet:
                case MatchMessage.HistoryList:
                case MatchMessage.RatingGet:
                case MatchMessage.LadderList:
                case MatchMessage.RoomList:
                case MatchMessage.RoomGet:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>The message id, for example <c>match.room.list</c>.</summary>
        internal static string IdOf(MatchMessage message)
        {
            if (!MatchWire.Message.TryWrite(message, out var id)) throw new ArgumentOutOfRangeException(nameof(message));
            return id;
        }

        internal static OperationDescriptor Describe(MatchMessage message)
        {
            var id = IdOf(message);
            var input = id + ".input";
            var output = id + ".output";
            return IsQuery(message)
                ? OperationDescriptor.PostQuery(id, Fill(QueryPathTemplate, input), input, output, SchemaVersion)
                : new OperationDescriptor(id, OperationKind.Command, OperationMethod.Post, Fill(CommandPathTemplate, input), input, output, SchemaVersion);
        }

        private static string Fill(string template, string messageType)
        {
            return template.Replace("{plugin_id}", PluginId).Replace("{message_type}", messageType);
        }
    }

    /// <summary>Sends one message of the match plugin and returns the body of the answer.</summary>
    internal interface IMatchCaller
    {
        IJsonCodec Codec { get; }

        /// <param name="message">The message.</param>
        /// <param name="input">Its input.</param>
        /// <param name="maxRetries">How often a failure that can pass by itself is tried again. A command keeps its <c>Idempotency-Key</c>.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        Task<JsonValue> CallAsync(MatchMessage message, JsonValue input, int maxRetries, CancellationToken cancellationToken);
    }

    /// <summary>Calls with the session of the signed-in player.</summary>
    internal sealed class PlayerMatchCaller : IMatchCaller
    {
        private readonly PluginClient _plugin;
        private readonly HttpPipeline _pipeline;

        internal PlayerMatchCaller(PluginClient plugin, HttpPipeline pipeline)
        {
            _plugin = plugin;
            _pipeline = pipeline;
        }

        public IJsonCodec Codec => _pipeline.Codec;

        /// <summary>The binding of the player messages. Its pin says "not compared": nobody asks the server for its digest.</summary>
        internal static PluginBinding Binding()
        {
            var operations = new List<OperationDescriptor>();
            for (var message = MatchMessage.PlayerStateGet; message < MatchMessage.ServerRegister; message++) operations.Add(MatchRoutes.Describe(message));
            return new PluginBinding(new PluginPin(MatchRoutes.PluginId, new string('0', 64), 1, PluginCodecProfile.PluginV1DecimalInt64), operations);
        }

        public async Task<JsonValue> CallAsync(MatchMessage message, JsonValue input, int maxRetries, CancellationToken cancellationToken)
        {
            var id = MatchRoutes.IdOf(message);
            if (MatchRoutes.IsQuery(message)) return await _plugin.QueryAsync(id, input, maxRetries, cancellationToken);
            var command = _plugin.PrepareCommand(id, input);
            var path = MatchRoutes.Describe(message).Path;
            var maybeDone = false;
            try
            {
                var receipt = await SafeRetry.RunAsync(_pipeline, "POST", path, maxRetries, async attempt =>
                {
                    try
                    {
                        return await (attempt == 1 ? command.SendAsync(cancellationToken) : command.ResumeAsync(cancellationToken));
                    }
                    catch (OpenPlayException error)
                    {
                        maybeDone |= error.DeliveryState == DeliveryState.Uncertain;
                        throw;
                    }
                }, cancellationToken);
                return receipt.Body;
            }
            catch (OpenPlayException error) when (maybeDone && error.DeliveryState != DeliveryState.Uncertain && error.DeliveryState != DeliveryState.Rejected)
            {
                // The last attempt was not sent, but the answer to an earlier one was lost: the server may have done it.
                throw new OpenPlayException(ErrorKind.UnknownOutcome, error.Status, error.Attempts, error.Code, error.Operation, DeliveryState.Uncertain, command.IdempotencyKey);
            }
        }
    }

    /// <summary>Calls with the key of a game server. There is no player session and no cookie.</summary>
    internal sealed class ServerMatchCaller : IMatchCaller
    {
        private readonly HttpPipeline _pipeline;
        private readonly IRandomSource _random;
        private readonly string _serverKey;

        internal ServerMatchCaller(HttpPipeline pipeline, IRandomSource random, string serverKey)
        {
            _pipeline = pipeline;
            _random = random;
            _serverKey = serverKey;
        }

        public IJsonCodec Codec => _pipeline.Codec;

        public async Task<JsonValue> CallAsync(MatchMessage message, JsonValue input, int maxRetries, CancellationToken cancellationToken)
        {
            var operation = MatchRoutes.Describe(message);
            var label = PluginClient.Label(operation.Name);
            var key = PluginPaths.NewUuid(_random);
            try
            {
                return await SafeRetry.RunAsync(_pipeline, "POST", operation.Path, maxRetries, async attempt =>
                {
                    var spec = RequestSpec.Post(operation.Path, input, label);
                    var headers = PluginClient.ContractHeaders(operation);
                    headers.Insert(0, new KeyValuePair<string, string>("Idempotency-Key", key));
                    spec.Headers = headers;
                    spec.BearerToken = _serverKey;
                    spec.Attempt = attempt;
                    var answer = await _pipeline.SendAsync(spec, cancellationToken);
                    var invalid = PluginClient.Validate(operation, answer, operation.Success, label);
                    if (invalid != null) throw invalid;
                    return answer.Body;
                }, cancellationToken);
            }
            catch (OpenPlayException error) when (error.Kind == ErrorKind.Network || error.Kind == ErrorKind.Timeout)
            {
                // The answer was lost: the server may have done it. Calling again is a new command, so the caller has to know.
                throw new OpenPlayException(ErrorKind.UnknownOutcome, error.Status, error.Attempts, error.Code, label, DeliveryState.Uncertain, key);
            }
        }
    }

    /// <summary>Builds the input of a message. 64-bit integers go on the wire as decimal text.</summary>
    internal sealed class MatchPayload
    {
        private readonly IJsonCodec _codec;
        private readonly List<KeyValuePair<string, JsonValue>> _fields = new List<KeyValuePair<string, JsonValue>>();

        internal MatchPayload(IJsonCodec codec)
        {
            _codec = codec;
        }

        internal MatchPayload Value(string name, JsonValue value)
        {
            _fields.Add(new KeyValuePair<string, JsonValue>(name, value));
            return this;
        }

        internal MatchPayload Text(string name, string value) => Value(name, _codec.String(value));

        /// <summary>Leaves the field out when the game did not set it: an older server refuses fields it does not know.</summary>
        internal MatchPayload TextIfSet(string name, string value) => value == null ? this : Text(name, value);

        internal MatchPayload TrueOnly(string name, bool value) => value ? Value(name, _codec.Bool(true)) : this;

        internal MatchPayload Id(string name, Guid value) => Text(name, value.ToString("D"));

        internal MatchPayload Number(string name, long value) => Value(name, _codec.Int64(value));

        internal MatchPayload Long(string name, long value) => Text(name, value.ToString(CultureInfo.InvariantCulture));

        internal MatchPayload Texts(string name, IEnumerable<string> values)
        {
            var items = new List<JsonValue>();
            foreach (var value in values) items.Add(_codec.String(value));
            return Value(name, _codec.Array(items));
        }

        internal MatchPayload Ids(string name, IEnumerable<Guid> values)
        {
            var items = new List<JsonValue>();
            foreach (var value in values) items.Add(_codec.String(value.ToString("D")));
            return Value(name, _codec.Array(items));
        }

        internal MatchPayload Enum<T>(string name, WireEnum<T> wire, T value) where T : struct
        {
            // The callers check the value first; a member without a text would be a hole in that check.
            if (!wire.TryWrite(value, out var text)) throw new ArgumentOutOfRangeException(name);
            return Text(name, text);
        }

        internal JsonValue Done() => _codec.Object(_fields);
    }

    /// <summary>What the server accepts, checked before anything is sent.</summary>
    internal static class MatchRules
    {
        internal const int MaxRoomNameCharacters = 32;
        internal const int MinPasswordCharacters = 4;
        internal const int MaxPasswordCharacters = 32;
        internal const int MaxBots = 9;
        internal const int MaxFreeSeats = 10;
        internal const int MaxNoteCharacters = 280;
        internal const int MaxEvidenceBytes = 2048;
        internal const int MaxMatchPlayers = 10;
        internal const int TeamsPerMatch = 2;
        internal const long MaxResultDurationMs = 86400000;

        /// <summary>A mode, region or map: a lower-case letter, then at most 31 lower-case letters, digits or underscores.</summary>
        internal static bool IsKey(string text)
        {
            if (string.IsNullOrEmpty(text) || text.Length > 32 || text[0] < 'a' || text[0] > 'z') return false;
            foreach (var c in text)
            {
                if (!((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_')) return false;
            }
            return true;
        }

        /// <summary>A build label: 1 to 40 letters, digits, dots, underscores or hyphens.</summary>
        internal static bool IsBuild(string text)
        {
            if (string.IsNullOrEmpty(text) || text.Length > 40) return false;
            foreach (var c in text)
            {
                if (!((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '.' || c == '_' || c == '-')) return false;
            }
            return true;
        }

        /// <summary>Visible ASCII without spaces.</summary>
        internal static bool IsToken(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text) || text.Length > maxLength) return false;
            foreach (var c in text)
            {
                if (c < 0x21 || c > 0x7E) return false;
            }
            return true;
        }

        internal static bool IsRoomName(string text)
        {
            if (string.IsNullOrEmpty(text) || Characters(text) > MaxRoomNameCharacters) return false;
            foreach (var c in text)
            {
                if (c < 0x20 || c == 0x7F) return false;
            }
            return true;
        }

        /// <summary>No password, or 4 to 32 characters.</summary>
        internal static bool IsPassword(string text)
        {
            if (string.IsNullOrEmpty(text)) return true;
            var length = Characters(text);
            return length >= MinPasswordCharacters && length <= MaxPasswordCharacters;
        }

        /// <summary>Counts characters the way the server does: an emoji made of two UTF-16 units is one.</summary>
        internal static int Characters(string text)
        {
            var count = 0;
            for (var i = 0; i < text.Length; i++)
            {
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1])) i++;
                count++;
            }
            return count;
        }

        /// <summary>The problem of a build, mode, map choice; <c>null</c> when each one is fine or not set.</summary>
        internal static string ChoiceProblem(string build, string mode, string map)
        {
            if (build != null && !IsBuild(build)) return "invalid_build";
            if (mode != null && !IsKey(mode)) return "invalid_mode";
            if (map != null && !IsKey(map)) return "invalid_map";
            return null;
        }

        internal static bool IsPlausible(MatchResult report, int maxPlayers)
        {
            if (report == null || !MatchWire.Outcome.TryWrite(report.Outcome, out _)) return false;
            if (report.DurationMs < 0 || report.DurationMs > MaxResultDurationMs) return false;
            if (report.Teams.Count != TeamsPerMatch || report.Players.Count < 1 || report.Players.Count > maxPlayers) return false;
            foreach (var team in report.Teams)
            {
                if (team == null) return false;
            }
            foreach (var player in report.Players)
            {
                if (player == null || player.PlayerId == Guid.Empty) return false;
            }
            return true;
        }

        internal static MatchPayload Write(this MatchPayload payload, IJsonCodec codec, MatchResult report)
        {
            var teams = new List<JsonValue>();
            foreach (var team in report.Teams) teams.Add(new MatchPayload(codec).Number("team", team.Team).Number("score", team.Score).Done());
            var players = new List<JsonValue>();
            foreach (var player in report.Players)
            {
                var stats = new MatchPayload(codec).Number("kills", player.Kills).Number("deaths", player.Deaths).Number("assists", player.Assists).Number("score", player.Score).Done();
                players.Add(new MatchPayload(codec).Id("playerId", player.PlayerId).Number("team", player.Team).Value("stats", stats).Done());
            }
            return payload.Enum("outcome", MatchWire.Outcome, report.Outcome).Long("durationMs", report.DurationMs).Value("teams", codec.Array(teams)).Value("players", codec.Array(players));
        }

        /// <summary>A call that is refused before it is sent; <paramref name="code"/> says why.</summary>
        internal static OpenPlayException Refuse(string operation, string code) => new OpenPlayException(ErrorKind.Contract, null, 0, code, operation);
    }

    /// <summary>Raises events where the game wants them; a listener that throws harms nobody.</summary>
    internal sealed class MatchEvents
    {
        private readonly SynchronizationContext _context;

        internal MatchEvents(SynchronizationContext context)
        {
            _context = context;
        }

        /// <summary>Runs <paramref name="action"/> on the event context, or right away when there is none.</summary>
        internal void Post(Action action)
        {
            if (_context == null) Safe(action);
            else _context.Post(_ => Safe(action), null);
        }

        internal void Raise(Action listeners)
        {
            if (listeners == null) return;
            foreach (var one in listeners.GetInvocationList()) Post((Action)one);
        }

        internal void Raise<T>(Action<T> listeners, T value)
        {
            if (listeners == null) return;
            foreach (var one in listeners.GetInvocationList()) Post(() => ((Action<T>)one)(value));
        }

        internal void Raise<T1, T2>(Action<T1, T2> listeners, T1 first, T2 second)
        {
            if (listeners == null) return;
            foreach (var one in listeners.GetInvocationList()) Post(() => ((Action<T1, T2>)one)(first, second));
        }

        internal static void Safe(Action action)
        {
            try { action(); }
            catch (Exception) { /* a listener of the game cannot stop the SDK */ }
        }
    }

    /// <summary>One timer that is set again and again; setting it replaces what was planned before.</summary>
    internal sealed class MatchTimer
    {
        private readonly object _gate = new object();
        private readonly IScheduler _scheduler;
        private readonly Action _due;
        private IDisposable _planned;
        private int _generation;

        internal MatchTimer(IScheduler scheduler, Action due)
        {
            _scheduler = scheduler;
            _due = due;
        }

        internal void In(long delayMs)
        {
            lock (_gate)
            {
                _planned?.Dispose();
                var generation = ++_generation;
                _planned = _scheduler.Schedule(TimeSpan.FromMilliseconds(Math.Max(0, delayMs)), () => Fire(generation));
            }
        }

        internal void Stop()
        {
            lock (_gate)
            {
                _generation++;
                _planned?.Dispose();
                _planned = null;
            }
        }

        private void Fire(int generation)
        {
            lock (_gate)
            {
                if (generation != _generation) return;
                _planned = null;
            }
            _due();
        }
    }
}
