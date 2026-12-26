using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Http;
using OpenPlay.Json;
using OpenPlay.Session;
using OpenPlay.Support;

namespace OpenPlay.Match
{
    /// <summary>
    /// Matchmaking for the signed-in player: party, queue, the match that was found, history, rating and reports.
    ///
    /// <para>The state of a player changes on the server, so the client asks for it every <see cref="PollIntervalMs"/> while <see cref="IsPolling"/> and raises an event
    /// for what changed. Polling starts by itself after <see cref="PartyCreateAsync"/>, <see cref="PartyJoinAsync"/> and <see cref="QueueJoinAsync"/>, and stops when
    /// nothing changes soon: the player is idle, or the match is ready, running or over.</para>
    /// <para>Every call throws an <see cref="OpenPlayException"/>: <see cref="ErrorKind.Contract"/> with a <see cref="OpenPlayException.Code"/> such as
    /// <c>invalid_mode</c> when the SDK refuses it before sending, or the answer of the server, whose <see cref="OpenPlayException.Reason"/> says why
    /// (see <see cref="MatchReasons"/>). Events are raised on <see cref="OpenPlayOptions.EventContext"/>.</para>
    /// <para>Get it from <see cref="OpenPlayClient.Match"/>.</para>
    /// </summary>
    public sealed class MatchClient
    {
        /// <summary>The time between two polls unless the game changes it.</summary>
        public const int DefaultPollIntervalMs = 2000;

        /// <summary>The shortest time between two polls.</summary>
        public const int MinPollIntervalMs = 500;

        private readonly object _gate = new object();
        private readonly IMatchCaller _caller;
        private readonly PlayerSession _session;
        private readonly MatchEvents _events;
        private readonly MatchTimer _timer;
        private int _pollIntervalMs = DefaultPollIntervalMs;
        private bool _polling;
        private bool _inFlight;
        private bool _due;
        private bool _closed;
        private long _asked;
        private long _applied;
        private MatchSnapshot _last;
        private Guid? _lastPlayer;

        internal MatchClient(IMatchCaller caller, PlayerSession session, IScheduler scheduler, SynchronizationContext events)
        {
            _caller = caller;
            _session = session;
            _events = new MatchEvents(events);
            _timer = new MatchTimer(scheduler, OnDue);
        }

        /// <summary>The state, the match or the room of the player changed: the state before (<c>null</c> the first time) and the state now.</summary>
        public event Action<MatchSnapshot, MatchSnapshot> StateChanged;

        /// <summary>A match was found and waits for <see cref="AcceptAsync"/>.</summary>
        public event Action<MatchSnapshot> MatchFound;

        /// <summary>The game server is ready: get a ticket with <see cref="TicketAsync"/> and connect.</summary>
        public event Action<MatchSnapshot> MatchReady;

        /// <summary>The player was searching or accepting and is idle now.</summary>
        public event Action<MatchSnapshot> QueueStopped;

        /// <summary>A poll failed. Polling goes on unless the player has no valid session any more.</summary>
        public event Action<OpenPlayException> PollFailed;

        /// <summary>The time between two polls in milliseconds, at least <see cref="MinPollIntervalMs"/>. It counts from the next poll on.</summary>
        /// <exception cref="ArgumentOutOfRangeException">The value is too small.</exception>
        public int PollIntervalMs
        {
            get { lock (_gate) return _pollIntervalMs; }
            set
            {
                if (value < MinPollIntervalMs) throw new ArgumentOutOfRangeException(nameof(value));
                lock (_gate) _pollIntervalMs = value;
            }
        }

        /// <summary>Whether the client asks for the state regularly.</summary>
        public bool IsPolling
        {
            get { lock (_gate) return _polling; }
        }

        /// <summary>What the last successful poll said; <c>null</c> before the first one and after another player signed in.</summary>
        public MatchSnapshot LastSnapshot
        {
            get { lock (_gate) return _lastPlayer == _session.State.PlayerId ? _last : null; }
        }

        /// <summary>Creates a party and starts polling.</summary>
        /// <param name="mode">The mode the party is for; <c>null</c> for the default of the environment.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The party.</returns>
        /// <exception cref="OpenPlayException"><c>invalid_mode</c>, or a failure of the server.</exception>
        public async Task<MatchParty> PartyCreateAsync(string mode = null, CancellationToken cancellationToken = default)
        {
            if (mode != null && !MatchRules.IsKey(mode)) throw MatchRules.Refuse("match.party.create", "invalid_mode");
            var party = ReadParty(await CallAsync(MatchMessage.PartyCreate, Input().TextIfSet("mode", mode), cancellationToken));
            StartPolling();
            return party;
        }

        /// <summary>Joins the party with a code and starts polling.</summary>
        /// <param name="code">The code of the party.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The party.</returns>
        /// <exception cref="OpenPlayException"><c>invalid_code</c>, or a failure of the server.</exception>
        public async Task<MatchParty> PartyJoinAsync(string code, CancellationToken cancellationToken = default)
        {
            if (!MatchRules.IsToken(code, 16)) throw MatchRules.Refuse("match.party.join", "invalid_code");
            var party = ReadParty(await CallAsync(MatchMessage.PartyJoin, Input().Text("code", code), cancellationToken));
            StartPolling();
            return party;
        }

        /// <summary>Leaves the party.</summary>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>A task that ends when the server did it.</returns>
        /// <exception cref="OpenPlayException">A failure of the server.</exception>
        public Task PartyLeaveAsync(CancellationToken cancellationToken = default) => CallAsync(MatchMessage.PartyLeave, Input(), cancellationToken);

        /// <summary>Removes a player from the party (its leader only).</summary>
        /// <param name="playerId">The player.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The party without the player.</returns>
        /// <exception cref="OpenPlayException"><c>invalid_player_id</c>, or a failure of the server.</exception>
        public async Task<MatchParty> PartyKickAsync(Guid playerId, CancellationToken cancellationToken = default)
        {
            if (playerId == Guid.Empty) throw MatchRules.Refuse("match.party.kick", "invalid_player_id");
            return ReadParty(await CallAsync(MatchMessage.PartyKick, Input().Id("playerId", playerId), cancellationToken));
        }

        /// <summary>Starts to search for a match, with the whole party if there is one, and starts polling.</summary>
        /// <param name="mode">The mode.</param>
        /// <param name="regions">The regions the player accepts, the best first; <c>null</c> or empty for all.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The place in the queue.</returns>
        /// <exception cref="OpenPlayException"><c>invalid_mode</c>, or a failure of the server.</exception>
        public async Task<MatchQueueEntry> QueueJoinAsync(string mode, IReadOnlyList<string> regions = null, CancellationToken cancellationToken = default)
        {
            if (!MatchRules.IsKey(mode)) throw MatchRules.Refuse("match.queue.join", "invalid_mode");
            var input = Input().Text("mode", mode);
            if (regions != null && regions.Count > 0) input.Texts("regions", regions);
            var entry = new MatchQueueEntry(await CallAsync(MatchMessage.QueueJoin, input, cancellationToken));
            StartPolling(true);
            return entry;
        }

        /// <summary>Stops searching.</summary>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>What the player is doing now.</returns>
        /// <exception cref="OpenPlayException">A failure of the server.</exception>
        public async Task<MatchPlayerState> QueueLeaveAsync(CancellationToken cancellationToken = default)
        {
            var answer = await CallAsync(MatchMessage.QueueLeave, Input(), cancellationToken);
            return answer.Enum("state", MatchWire.PlayerState, MatchPlayerState.Unknown);
        }

        /// <summary>Accepts the match that was found.</summary>
        /// <param name="sessionId">The match (<see cref="MatchSnapshot.SessionId"/>).</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>How many players accepted.</returns>
        /// <exception cref="OpenPlayException"><c>invalid_session_id</c>, or a failure of the server.</exception>
        public async Task<MatchAcceptance> AcceptAsync(Guid sessionId, CancellationToken cancellationToken = default)
        {
            return new MatchAcceptance(await CallForSessionAsync(MatchMessage.SessionAccept, sessionId, cancellationToken));
        }

        /// <summary>Declines the match that was found. The player may get a short penalty.</summary>
        /// <param name="sessionId">The match.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The state of the match.</returns>
        /// <exception cref="OpenPlayException"><c>invalid_session_id</c>, or a failure of the server.</exception>
        public async Task<MatchAcceptance> DeclineAsync(Guid sessionId, CancellationToken cancellationToken = default)
        {
            return new MatchAcceptance(await CallForSessionAsync(MatchMessage.SessionDecline, sessionId, cancellationToken));
        }

        /// <summary>The current match with its players.</summary>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The match; <c>null</c> when the player is in none.</returns>
        /// <exception cref="OpenPlayException">A failure of the server.</exception>
        public async Task<MatchSession> CurrentSessionAsync(CancellationToken cancellationToken = default)
        {
            return MatchSession.Read(await CallAsync(MatchMessage.SessionCurrentGet, Input(), cancellationToken));
        }

        /// <summary>A ticket for the game server of a match that is ready.</summary>
        /// <param name="sessionId">The match.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The ticket and where to connect.</returns>
        /// <exception cref="OpenPlayException"><c>invalid_session_id</c>, <c>no_ticket</c>, or a failure of the server.</exception>
        public async Task<MatchEntryTicket> TicketAsync(Guid sessionId, CancellationToken cancellationToken = default)
        {
            return new MatchEntryTicket(await CallForSessionAsync(MatchMessage.SessionTicketGet, sessionId, cancellationToken));
        }

        /// <summary>The matches the player finished, the newest first.</summary>
        /// <param name="before"><see cref="MatchHistoryPage.NextBefore"/> of the page before; <c>null</c> for the first one.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>A page.</returns>
        /// <exception cref="OpenPlayException">A failure of the server.</exception>
        public async Task<MatchHistoryPage> HistoryAsync(long? before = null, CancellationToken cancellationToken = default)
        {
            var input = Input();
            if (before.HasValue) input.Long("before", before.Value);
            return new MatchHistoryPage(await CallAsync(MatchMessage.HistoryList, input, cancellationToken));
        }

        /// <summary>The rating of the player in a mode.</summary>
        /// <param name="mode">The mode.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The rating.</returns>
        /// <exception cref="OpenPlayException"><c>invalid_mode</c>, or a failure of the server.</exception>
        public async Task<MatchRating> RatingAsync(string mode, CancellationToken cancellationToken = default)
        {
            if (!MatchRules.IsKey(mode)) throw MatchRules.Refuse("match.rating.get", "invalid_mode");
            return new MatchRating(await CallAsync(MatchMessage.RatingGet, Input().Text("mode", mode), cancellationToken));
        }

        /// <summary>The best players of a mode.</summary>
        /// <param name="mode">The mode.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The ladder.</returns>
        /// <exception cref="OpenPlayException"><c>invalid_mode</c>, or a failure of the server.</exception>
        public async Task<MatchLadder> LadderAsync(string mode, CancellationToken cancellationToken = default)
        {
            if (!MatchRules.IsKey(mode)) throw MatchRules.Refuse("match.ladder.list", "invalid_mode");
            return new MatchLadder(await CallAsync(MatchMessage.LadderList, Input().Text("mode", mode), cancellationToken));
        }

        /// <summary>Reports a player of a match.</summary>
        /// <param name="sessionId">The match.</param>
        /// <param name="targetPlayerId">The player who is reported.</param>
        /// <param name="category">What for.</param>
        /// <param name="note">A note of at most 280 characters; <c>null</c> for none.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The report.</returns>
        /// <exception cref="OpenPlayException"><c>invalid_id</c>, <c>invalid_report</c>, or a failure of the server.</exception>
        public async Task<Guid> ReportPlayerAsync(Guid sessionId, Guid targetPlayerId, MatchReportCategory category, string note = null, CancellationToken cancellationToken = default)
        {
            if (sessionId == Guid.Empty || targetPlayerId == Guid.Empty) throw MatchRules.Refuse("match.report.create", "invalid_id");
            if (!MatchWire.ReportCategory.TryWrite(category, out _) || (note != null && MatchRules.Characters(note) > MatchRules.MaxNoteCharacters))
            {
                throw MatchRules.Refuse("match.report.create", "invalid_report");
            }
            var input = Input().Id("sessionId", sessionId).Id("targetPlayerId", targetPlayerId).Enum("category", MatchWire.ReportCategory, category)
                .TextIfSet("note", string.IsNullOrEmpty(note) ? null : note);
            return (await CallAsync(MatchMessage.ReportCreate, input, cancellationToken)).RequireId("reportId");
        }

        /// <summary>Asks for the state of the player once and raises the events for what changed.</summary>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The state.</returns>
        /// <exception cref="OpenPlayException">A failure of the server; <see cref="PollFailed"/> gets it too.</exception>
        public async Task<MatchSnapshot> PollOnceAsync(CancellationToken cancellationToken = default)
        {
            long turn;
            lock (_gate) turn = ++_asked;
            var player = _session.State.PlayerId;
            MatchSnapshot current;
            try
            {
                current = new MatchSnapshot(await CallAsync(MatchMessage.PlayerStateGet, Input(), cancellationToken));
            }
            catch (OpenPlayException error)
            {
                if (error.Kind == ErrorKind.Auth || error.Kind == ErrorKind.Disposed) StopPolling();
                if (error.Kind != ErrorKind.Cancelled && !IsClosed) _events.Raise(PollFailed, error);
                throw;
            }
            MatchSnapshot previous;
            lock (_gate)
            {
                // An answer that was overtaken by a newer one, or that belongs to the player before, changes nothing.
                if (_closed || turn < _applied || player != _session.State.PlayerId) return current;
                _applied = turn;
                previous = _lastPlayer == player ? _last : null;
                _last = current;
                _lastPlayer = player;
            }
            Announce(previous, current);
            if (current.IsResting) StopPolling();
            return current;
        }

        /// <summary>Asks for the state regularly until nothing changes soon, or until <see cref="StopPolling"/>.</summary>
        /// <param name="afterInterval"><c>true</c> to wait one interval before the first poll.</param>
        public void StartPolling(bool afterInterval = false)
        {
            int delay;
            lock (_gate)
            {
                if (_closed) return;
                _polling = true;
                _due = false;
                delay = afterInterval ? _pollIntervalMs : 0;
            }
            _timer.In(delay);
        }

        /// <summary>Stops asking.</summary>
        public void StopPolling()
        {
            lock (_gate)
            {
                _polling = false;
                _due = false;
            }
            _timer.Stop();
        }

        internal void Close()
        {
            lock (_gate) _closed = true;
            StopPolling();
        }

        private bool IsClosed
        {
            get { lock (_gate) return _closed; }
        }

        private void OnDue()
        {
            int interval;
            lock (_gate)
            {
                if (!_polling) return;
                if (_inFlight)
                {
                    // The answer to the last poll is still missing: ask as soon as it is here.
                    _due = true;
                    return;
                }
                _inFlight = true;
                interval = _pollIntervalMs;
            }
            _timer.In(interval);
            _ = PollInBackgroundAsync();
        }

        private async Task PollInBackgroundAsync()
        {
            try
            {
                await PollOnceAsync();
            }
            catch (Exception)
            {
                // Reported by PollFailed.
            }
            bool again;
            lock (_gate)
            {
                _inFlight = false;
                again = _due && _polling;
                _due = false;
            }
            if (again) _timer.In(0);
        }

        private void Announce(MatchSnapshot previous, MatchSnapshot current)
        {
            if (!current.LooksLike(previous)) _events.Raise(StateChanged, previous, current);
            var sameMatch = previous != null && previous.SessionId == current.SessionId;
            if (current.State == MatchPlayerState.Accepting && !(sameMatch && previous.State == MatchPlayerState.Accepting)) _events.Raise(MatchFound, current);
            if (current.SessionIsReady && !(sameMatch && previous.SessionIsReady)) _events.Raise(MatchReady, current);
            if (previous != null && (previous.State == MatchPlayerState.Queued || previous.State == MatchPlayerState.Accepting) && current.State == MatchPlayerState.Idle)
            {
                _events.Raise(QueueStopped, current);
            }
        }

        private Task<MatchAnswer> CallForSessionAsync(MatchMessage message, Guid sessionId, CancellationToken cancellationToken)
        {
            if (sessionId == Guid.Empty) throw MatchRules.Refuse(MatchRoutes.IdOf(message), "invalid_session_id");
            return CallAsync(message, Input().Id("sessionId", sessionId), cancellationToken);
        }

        private MatchPayload Input() => new MatchPayload(_caller.Codec);

        private async Task<MatchAnswer> CallAsync(MatchMessage message, MatchPayload input, CancellationToken cancellationToken)
        {
            return MatchAnswer.Of(await _caller.CallAsync(message, input.Done(), SafeRetry.DefaultRetries, cancellationToken));
        }

        private static MatchParty ReadParty(MatchAnswer answer)
        {
            var party = answer.Child("party");
            return party.HasValue ? MatchParty.Read(party.Value) : null;
        }
    }
}
