using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Diagnostics;
using OpenPlay.Http;
using OpenPlay.Json;
using OpenPlay.Support;

namespace OpenPlay.Match
{
    /// <summary>The match a game server was given.</summary>
    public sealed class MatchAssignment
    {
        internal MatchAssignment(MatchAnswer answer, Guid sessionId)
        {
            SessionId = sessionId;
            Mode = answer.Text("mode");
            Map = answer.Text("map");
            Roster = answer.List("roster", MatchRosterPlayer.Read);
            var deadlines = answer.Child("deadlines");
            if (!deadlines.HasValue) return;
            ReadyDeadlineMs = deadlines.Value.Long("readyDeadlineMs");
            ConnectWindowMs = deadlines.Value.Long("connectWindowMs");
            MaxDurationMs = deadlines.Value.Long("maxDurationMs");
        }

        /// <summary>The match.</summary>
        public Guid SessionId { get; }

        /// <summary>The mode.</summary>
        public string Mode { get; }

        /// <summary>The map to load.</summary>
        public string Map { get; }

        /// <summary>The players who will come, with team and place.</summary>
        public IReadOnlyList<MatchRosterPlayer> Roster { get; }

        /// <summary>Until when <see cref="MatchServer.ReadyAsync"/> has to be called (Unix time in milliseconds).</summary>
        public long ReadyDeadlineMs { get; }

        /// <summary>How long the players have to connect after that, in milliseconds.</summary>
        public long ConnectWindowMs { get; }

        /// <summary>How long the match may take, in milliseconds.</summary>
        public long MaxDurationMs { get; }
    }

    /// <summary>A player whose ticket was redeemed.</summary>
    public sealed class MatchPlayer
    {
        internal MatchPlayer(MatchAnswer answer, Guid playerId)
        {
            PlayerId = playerId;
            Team = answer.Int("team");
            Slot = answer.Int("slot");
            DisplayName = answer.Text("displayName");
        }

        /// <summary>The player.</summary>
        public Guid PlayerId { get; }

        /// <summary>The team, 0 or 1.</summary>
        public int Team { get; }

        /// <summary>The place in the team.</summary>
        public int Slot { get; }

        /// <summary>The name to show.</summary>
        public string DisplayName { get; }
    }

    /// <summary>
    /// The side of a dedicated game server: register, get matches, let players in, hand in results.
    ///
    /// <para>For a server the operator runs, never for the game players get: it needs the server key. After <see cref="RegisterAsync"/> it reports every
    /// <see cref="HeartbeatIntervalMs"/>; the answer brings a match (<see cref="AssignmentReceived"/>). Load the map, call <see cref="ReadyAsync"/>, check every player with
    /// <see cref="ConsumeTicketAsync"/>, call <see cref="StartMatchAsync"/> and at the end <see cref="SubmitResultsAsync"/>.</para>
    /// <para>Calls throw an <see cref="OpenPlayException"/>: <see cref="ErrorKind.Contract"/> with a code such as <c>no_assignment</c> when nothing was sent, or the answer of
    /// Open Play. Events are raised on <see cref="OpenPlayOptions.EventContext"/>.</para>
    /// </summary>
    public sealed class MatchServer : IDisposable
    {
        /// <summary>The time between two heartbeats.</summary>
        public const int HeartbeatIntervalMs = 5000;

        private readonly object _gate = new object();
        private readonly IMatchCaller _caller;
        private readonly HttpPipeline _pipeline;
        private readonly MatchTicketVerifier _verifier;
        private readonly MatchEvents _events;
        private readonly MatchTimer _timer;
        private MatchAssignment _assignment;
        private MatchServerState _state = MatchServerState.Idle;
        private int _players;
        private long _tickOverruns;
        private bool _registered;
        private bool _beatInFlight;
        private bool _beatDue;
        private bool _disposed;

        private MatchServer(MatchServerConfig config, IMatchCaller caller, HttpPipeline pipeline, IScheduler scheduler, IJsonCodec codec, SynchronizationContext events, Func<long> unixTimeMs)
        {
            Config = config;
            JsonCodec = codec;
            _caller = caller;
            _pipeline = pipeline;
            _verifier = new MatchTicketVerifier(config.ServerId, config.EnvironmentId, unixTimeMs, codec);
            _events = new MatchEvents(events);
            _timer = new MatchTimer(scheduler, OnBeatDue);
        }

        /// <summary>A match was assigned: load its map and call <see cref="ReadyAsync"/>.</summary>
        public event Action<MatchAssignment> AssignmentReceived;

        /// <summary>The match was taken away (cancelled or given to another server): remove its players.</summary>
        public event Action<Guid> AssignmentRevoked;

        /// <summary>These players have to go, for example because they were banned.</summary>
        public event Action<IReadOnlyList<Guid>> PlayersRemoved;

        /// <summary>A heartbeat failed or its answer could not be used. The next one still comes.</summary>
        public event Action<OpenPlayException> HeartbeatFailed;

        /// <summary>The configuration.</summary>
        public MatchServerConfig Config { get; }

        /// <summary>The JSON codec, for the evidence of <see cref="ReportSignalAsync"/>.</summary>
        public IJsonCodec JsonCodec { get; }

        /// <summary>What the server reports about itself. It follows from the calls; see <see cref="SetDraining"/>.</summary>
        public MatchServerState State
        {
            get { lock (_gate) return _state; }
        }

        /// <summary>The match; <c>null</c> without one.</summary>
        public MatchAssignment Assignment
        {
            get { lock (_gate) return _assignment; }
        }

        /// <summary>Whether the server is registered and sends heartbeats.</summary>
        public bool IsRegistered
        {
            get { lock (_gate) return _registered; }
        }

        /// <summary>How many players are connected; the next heartbeat reports it.</summary>
        /// <exception cref="ArgumentOutOfRangeException">The value is negative.</exception>
        public int Players
        {
            get { lock (_gate) return _players; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value));
                lock (_gate) _players = value;
            }
        }

        /// <summary>How often the server was too slow for its tick rate; the next heartbeat reports it. See <see cref="NoteTickOverrun"/>.</summary>
        public long TickOverruns
        {
            get { lock (_gate) return _tickOverruns; }
        }

        /// <summary>Creates the server side. Nothing is sent until <see cref="RegisterAsync"/>.</summary>
        /// <param name="config">What the server is.</param>
        /// <param name="options">Transport, scheduler and the other parts, as for <see cref="OpenPlayClient.Create"/>. The address and the environment come from
        /// <paramref name="config"/>; the ones in the options are not used.</param>
        /// <returns>The server side.</returns>
        /// <exception cref="ArgumentNullException">A parameter is <c>null</c>.</exception>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Configuration"/>: the first problem of the configuration or of the options; <c>server_in_browser</c> in a browser.</exception>
        public static MatchServer Create(MatchServerConfig config, OpenPlayOptions options)
        {
            return Create(config, options, null);
        }

        internal static MatchServer Create(MatchServerConfig config, OpenPlayOptions options, Func<long> unixTimeMs)
        {
            Guard.NotNull(config, nameof(config));
            Guard.NotNull(options, nameof(options));
            config.Validate();
            if (options.Transport != null && options.Transport.CookieMode == Transport.CookieMode.Browser) throw Guard.ConfigurationError("server_in_browser", "match.server.create");
            var own = new OpenPlayOptions
            {
                BaseUrl = config.BaseUrl,
                EnvironmentId = config.EnvironmentId,
                AllowInsecureTransport = options.AllowInsecureTransport,
                Transport = options.Transport,
                Scheduler = options.Scheduler,
                Random = options.Random,
                JsonCodec = options.JsonCodec,
                TimeoutMs = options.TimeoutMs,
                MaxResponseBytes = options.MaxResponseBytes,
                UserAgent = options.UserAgent,
            };
            own.Validate();
            if (own.Scheduler == null) throw Guard.ConfigurationError("scheduler_required", "match.server.create");
            var codec = own.ResolveJsonCodec();
            var events = options.EventContext ?? SynchronizationContext.Current;
            var diagnostics = options.Diagnostics == null ? DiagnosticHub.Silent : new DiagnosticHub(options.Diagnostics, events);
            var pipeline = new HttpPipeline(own, own.Scheduler, codec, OpenPlaySdk.DefaultUserAgent, diagnostics);
            var caller = new ServerMatchCaller(pipeline, own.Random ?? new SystemRandomSource(), config.ServerKey);
            return new MatchServer(config, caller, pipeline, own.Scheduler, codec, events, unixTimeMs);
        }

        // ------------------------------------------------------------------ registration and heartbeat

        /// <summary>Tells Open Play that this server is there and starts the heartbeat.</summary>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>A task that ends when Open Play knows the server.</returns>
        /// <exception cref="OpenPlayException">A failure of the server.</exception>
        public async Task RegisterAsync(CancellationToken cancellationToken = default)
        {
            var endpoints = Input().Text("enet", Config.EnetEndpoint).TextIfSet("wss", Config.WebSocketEndpoint).Done();
            var input = Server().Text("region", Config.Region).Text("build", Config.Build).Number("capacity", Config.Capacity).Value("endpoints", endpoints);
            await CallAsync(MatchMessage.ServerRegister, input, cancellationToken);
            lock (_gate)
            {
                if (_disposed) return;
                _registered = true;
            }
            _timer.In(HeartbeatIntervalMs);
        }

        /// <summary>Tells Open Play that this server goes away and stops the heartbeat.</summary>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>A task that ends when Open Play forgot the server.</returns>
        /// <exception cref="OpenPlayException">A failure of the server; the heartbeat goes on.</exception>
        public async Task DeregisterAsync(CancellationToken cancellationToken = default)
        {
            await CallAsync(MatchMessage.ServerDeregister, Server(), cancellationToken);
            lock (_gate)
            {
                _registered = false;
                _beatDue = false;
                _state = MatchServerState.Idle;
            }
            _timer.Stop();
        }

        /// <summary>Sends a heartbeat now and handles its answer, like the regular ones.</summary>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>A task that ends when the answer was handled.</returns>
        /// <exception cref="OpenPlayException">A failure of the server, or <c>bad_assignment</c>. <see cref="HeartbeatFailed"/> gets it too.</exception>
        public async Task HeartbeatNowAsync(CancellationToken cancellationToken = default)
        {
            Guid? held;
            MatchPayload input;
            lock (_gate)
            {
                held = _assignment?.SessionId;
                input = Server().Enum("state", MatchWire.ServerState, _state).Number("players", _players).Long("tickOverruns", _tickOverruns);
            }
            if (held.HasValue) input.Id("sessionId", held.Value);
            try
            {
                HandleHeartbeat(MatchAnswer.Of(await _caller.CallAsync(MatchMessage.ServerHeartbeat, input.Done(), 0, cancellationToken)), held);
            }
            catch (OpenPlayException error)
            {
                if (error.Kind != ErrorKind.Cancelled && !IsDisposed) _events.Raise(HeartbeatFailed, error);
                throw;
            }
        }

        private void HandleHeartbeat(MatchAnswer answer, Guid? held)
        {
            var revoked = answer.TryId("revokedSessionId");
            var ended = false;
            if (revoked.HasValue && revoked == held)
            {
                lock (_gate) ended = EndAssignmentLocked(revoked.Value);
            }
            if (ended) _events.Raise(AssignmentRevoked, revoked.Value);

            MatchAssignment fresh = null;
            if (answer.Has("assignment"))
            {
                var raw = answer.Child("assignment");
                var id = raw?.TryId("sessionId");
                if (!id.HasValue || !MatchTicketVerifier.TryReadSecret(raw.Value.TryText("matchSecret"), out var secret)) throw MatchRules.Refuse("match.server.heartbeat", "bad_assignment");
                lock (_gate)
                {
                    if (!_disposed && _assignment?.SessionId != id)
                    {
                        if (_assignment != null) _verifier.EndSession(_assignment.SessionId);
                        // The server stays "idle" until the match starts: Open Play reserved it already, and a server may not report "reserved" itself.
                        fresh = _assignment = new MatchAssignment(raw.Value, id.Value);
                        _verifier.BeginSession(id.Value, secret);
                    }
                }
                Array.Clear(secret, 0, secret.Length);
            }
            if (fresh != null) _events.Raise(AssignmentReceived, fresh);

            var removed = answer.Ids("removedPlayerIds");
            if (removed.Count > 0 && Assignment != null) _events.Raise<IReadOnlyList<Guid>>(PlayersRemoved, removed);
        }

        private void OnBeatDue()
        {
            lock (_gate)
            {
                if (!_registered || _disposed) return;
                if (_beatInFlight)
                {
                    _beatDue = true;
                    return;
                }
                _beatInFlight = true;
            }
            _timer.In(HeartbeatIntervalMs);
            _ = BeatInBackgroundAsync();
        }

        private async Task BeatInBackgroundAsync()
        {
            try
            {
                await HeartbeatNowAsync();
            }
            catch (Exception)
            {
                // Reported by HeartbeatFailed.
            }
            bool again;
            lock (_gate)
            {
                _beatInFlight = false;
                again = _beatDue && _registered && !_disposed;
                _beatDue = false;
            }
            if (again) _timer.In(0);
        }

        /// <summary>Counts ticks that took too long.</summary>
        /// <param name="count">How many; a negative number counts as none.</param>
        public void NoteTickOverrun(int count = 1)
        {
            lock (_gate) _tickOverruns += Math.Max(0, count);
        }

        /// <summary>Takes no new match any more: finish the current one, then <see cref="DeregisterAsync"/>.</summary>
        public void SetDraining()
        {
            lock (_gate) _state = MatchServerState.Draining;
        }

        // ------------------------------------------------------------------ the match

        /// <summary>Tells Open Play that the map is loaded and the players can come.</summary>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>Until when they have to connect (Unix time in milliseconds).</returns>
        /// <exception cref="OpenPlayException"><c>no_assignment</c>, or a failure of the server.</exception>
        public async Task<long> ReadyAsync(CancellationToken cancellationToken = default)
        {
            var session = RequireSession("match.server.ready");
            return (await CallAsync(MatchMessage.ServerReady, Server().Id("sessionId", session), cancellationToken)).Long("connectDeadlineMs");
        }

        /// <summary>
        /// Checks the ticket a player sent, first here (<see cref="MatchTicketVerifier"/>) and then at Open Play. Let the player in only when this succeeds. A ticket that was
        /// checked once is used up, even if Open Play could not be reached: the player asks for a new one.
        /// </summary>
        /// <param name="ticket">The ticket text.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>Who the player is.</returns>
        /// <exception cref="OpenPlayException">
        /// <c>no_assignment</c>; a refused ticket, for example <c>expired</c> or <c>bad_mac</c> (see <see cref="MatchTicketFailure"/>); <c>player_mismatch</c>; or a failure of the server.
        /// </exception>
        public async Task<MatchPlayer> ConsumeTicketAsync(string ticket, CancellationToken cancellationToken = default)
        {
            const string label = "match.server.consume_ticket";
            var session = RequireSession(label);
            var verdict = _verifier.Verify(ticket, session);
            if (!verdict.IsValid) throw MatchRules.Refuse(label, verdict.FailureCode);
            var answer = await CallAsync(MatchMessage.SessionConsume, Server().Id("sessionId", session).Text("ticket", ticket), cancellationToken);
            var player = answer.RequireId("playerId");
            if (player != verdict.Claims.PlayerId) throw MatchRules.Refuse(label, "player_mismatch");
            return new MatchPlayer(answer, player);
        }

        /// <summary>Tells Open Play that the match begins.</summary>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>When it began (Unix time in milliseconds).</returns>
        /// <exception cref="OpenPlayException"><c>no_assignment</c>, or a failure of the server.</exception>
        public async Task<long> StartMatchAsync(CancellationToken cancellationToken = default)
        {
            var session = RequireSession("match.server.start");
            var answer = await CallAsync(MatchMessage.SessionStart, Server().Id("sessionId", session), cancellationToken);
            lock (_gate)
            {
                if (_assignment?.SessionId == session && _state != MatchServerState.Draining) _state = MatchServerState.Busy;
            }
            return answer.Long("startedAtMs");
        }

        /// <summary>Cancels the match.</summary>
        /// <param name="reason"><see cref="MatchCancelReason.ServerCancelled"/>, <see cref="MatchCancelReason.ServerNotReady"/>, <see cref="MatchCancelReason.NoShow"/> or
        /// <see cref="MatchCancelReason.MaxDuration"/>; a server may not use the others.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>A task that ends when Open Play cancelled it.</returns>
        /// <exception cref="OpenPlayException"><c>no_assignment</c>, <c>invalid_cancel_reason</c>, or a failure of the server.</exception>
        public async Task CancelMatchAsync(MatchCancelReason reason = MatchCancelReason.ServerCancelled, CancellationToken cancellationToken = default)
        {
            const string label = "match.server.cancel";
            var session = RequireSession(label);
            switch (reason)
            {
                case MatchCancelReason.ServerCancelled:
                case MatchCancelReason.ServerNotReady:
                case MatchCancelReason.NoShow:
                case MatchCancelReason.MaxDuration:
                    break;
                default:
                    throw MatchRules.Refuse(label, "invalid_cancel_reason");
            }
            await CallAsync(MatchMessage.SessionCancel, Server().Id("sessionId", session).Enum("reason", MatchWire.CancelReason, reason), cancellationToken);
            lock (_gate) EndAssignmentLocked(session);
        }

        /// <summary>Tells Open Play that a player left the match early.</summary>
        /// <param name="playerId">The player.</param>
        /// <param name="reason">Why.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>Whether it was written down; <c>false</c> when it was known already.</returns>
        /// <exception cref="OpenPlayException"><c>no_assignment</c>, <c>invalid_player_id</c>, <c>invalid_leave_reason</c>, or a failure of the server.</exception>
        public async Task<bool> PlayerLeftAsync(Guid playerId, MatchLeaveReason reason = MatchLeaveReason.Disconnected, CancellationToken cancellationToken = default)
        {
            const string label = "match.server.player_left";
            var session = RequireSession(label);
            if (playerId == Guid.Empty) throw MatchRules.Refuse(label, "invalid_player_id");
            if (!MatchWire.LeaveReason.TryWrite(reason, out _)) throw MatchRules.Refuse(label, "invalid_leave_reason");
            var input = Server().Id("sessionId", session).Id("playerId", playerId).Enum("reason", MatchWire.LeaveReason, reason);
            return (await CallAsync(MatchMessage.SessionPlayerLeft, input, cancellationToken)).Flag("recorded");
        }

        /// <summary>Hands in the result. The match is over for this server when it succeeds.</summary>
        /// <param name="result">The result, with one line for every player of the roster.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>A task that ends when Open Play has the result.</returns>
        /// <exception cref="OpenPlayException"><c>no_assignment</c>, <c>invalid_result</c>, or a failure of the server; then the match stays assigned and the call can be made again.</exception>
        public async Task SubmitResultsAsync(MatchResult result, CancellationToken cancellationToken = default)
        {
            const string label = "match.server.submit_results";
            var session = RequireSession(label);
            if (!MatchRules.IsPlausible(result, MatchRules.MaxMatchPlayers)) throw MatchRules.Refuse(label, "invalid_result");
            await CallAsync(MatchMessage.ResultsSubmit, Server().Id("sessionId", session).Write(JsonCodec, result), cancellationToken);
            lock (_gate) EndAssignmentLocked(session);
        }

        /// <summary>Reports something that looks like cheating. An operator decides what happens.</summary>
        /// <param name="playerId">The player.</param>
        /// <param name="signal">What it looked like.</param>
        /// <param name="scoreBp">How sure the server is, in basis points: 0 to 10000.</param>
        /// <param name="evidence">What the server saw: an object of at most 2048 bytes as JSON, built with <see cref="JsonCodec"/>; <c>default</c> for none.</param>
        /// <param name="sessionId">The match; <c>null</c> for the current one. Name it to report after the match is over.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>What Open Play did with it.</returns>
        /// <exception cref="OpenPlayException"><c>no_assignment</c>, <c>invalid_session_id</c>, <c>invalid_signal</c>, <c>evidence_too_large</c>, or a failure of the server.</exception>
        public async Task<MatchSignalOutcome> ReportSignalAsync(Guid playerId, MatchCheatSignal signal, int scoreBp, JsonValue evidence = default, Guid? sessionId = null, CancellationToken cancellationToken = default)
        {
            const string label = "match.server.report_signal";
            var session = sessionId ?? RequireSession(label);
            if (session == Guid.Empty) throw MatchRules.Refuse(label, "invalid_session_id");
            if (playerId == Guid.Empty || !MatchWire.CheatSignal.TryWrite(signal, out _) || scoreBp < 0 || scoreBp > 10000) throw MatchRules.Refuse(label, "invalid_signal");
            var text = "{}";
            if (!evidence.IsDefault)
            {
                if (evidence.Kind != JsonKind.Object) throw MatchRules.Refuse(label, "invalid_signal");
                text = evidence.ToJson();
                if (Encoding.UTF8.GetByteCount(text) > MatchRules.MaxEvidenceBytes) throw MatchRules.Refuse(label, "evidence_too_large");
            }
            var input = Server().Id("sessionId", session).Id("playerId", playerId).Enum("signal", MatchWire.CheatSignal, signal).Number("scoreBp", scoreBp).Text("evidence", text);
            return (await CallAsync(MatchMessage.ReportSignal, input, cancellationToken)).Enum("outcome", MatchWire.SignalOutcome, MatchSignalOutcome.Unknown);
        }

        /// <summary>Forgets the match without telling Open Play, for example after the game itself found out that it is over.</summary>
        public void ClearAssignment()
        {
            lock (_gate)
            {
                if (_assignment != null) EndAssignmentLocked(_assignment.SessionId);
            }
        }

        /// <summary>Stops the heartbeat and forgets the match. Does not tell Open Play; call <see cref="DeregisterAsync"/> before.</summary>
        public void Dispose()
        {
            lock (_gate)
            {
                if (_disposed) return;
                _disposed = true;
                _registered = false;
                if (_assignment != null) EndAssignmentLocked(_assignment.SessionId);
            }
            _timer.Stop();
            _pipeline.Dispose();
        }

        // ------------------------------------------------------------------ helpers

        private bool IsDisposed
        {
            get { lock (_gate) return _disposed; }
        }

        private bool EndAssignmentLocked(Guid sessionId)
        {
            // An answer that comes late must not end the match that was assigned meanwhile.
            if (_assignment == null || _assignment.SessionId != sessionId) return false;
            _verifier.EndSession(sessionId);
            _assignment = null;
            if (_state != MatchServerState.Draining) _state = MatchServerState.Idle;
            return true;
        }

        private Guid RequireSession(string operation)
        {
            lock (_gate) return _assignment?.SessionId ?? throw MatchRules.Refuse(operation, "no_assignment");
        }

        private MatchPayload Input() => new MatchPayload(JsonCodec);

        private MatchPayload Server() => Input().Id("serverId", Config.ServerId);

        private async Task<MatchAnswer> CallAsync(MatchMessage message, MatchPayload input, CancellationToken cancellationToken)
        {
            return MatchAnswer.Of(await _caller.CallAsync(message, input.Done(), SafeRetry.DefaultRetries, cancellationToken));
        }
    }
}
