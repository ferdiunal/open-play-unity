using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Http;
using OpenPlay.Session;
using OpenPlay.Support;

namespace OpenPlay.Match
{
    /// <summary>
    /// Rooms: matches that one of the players hosts. The players talk through a <see cref="RelayRoom"/>.
    ///
    /// <para>The host tells Open Play every <see cref="HeartbeatIntervalMs"/> that the room lives and who is still there (<see cref="StartHeartbeat(Guid, Func{RoomPhase}, RelayRoom)"/>);
    /// the answer says who holds a seat. A guest can watch the own seat (<see cref="StartSeatWatch"/>). A seat list that is older than the one already known is ignored.</para>
    /// <para>Every call throws an <see cref="OpenPlayException"/>: <see cref="ErrorKind.Contract"/> with a <see cref="OpenPlayException.Code"/> such as
    /// <c>invalid_room_id</c> when the SDK refuses it before sending, or the answer of the server, whose <see cref="OpenPlayException.Reason"/> says why
    /// (see <see cref="MatchReasons"/>). Events are raised on <see cref="OpenPlayOptions.EventContext"/>.</para>
    /// <para>Get it from <see cref="OpenPlayClient.Rooms"/>.</para>
    /// </summary>
    public sealed class RoomClient
    {
        /// <summary>The time between two heartbeats of the host.</summary>
        public const int HeartbeatIntervalMs = 5000;

        /// <summary>The shortest time between two extra heartbeats (<see cref="HeartbeatNowAsync"/>).</summary>
        public const int HeartbeatNowMinIntervalMs = 3000;

        /// <summary>The time between two looks at the own seat.</summary>
        public const int SeatWatchIntervalMs = 10000;

        private const int MaxRememberedRooms = 8;

        private readonly object _gate = new object();
        private readonly IMatchCaller _caller;
        private readonly PlayerSession _session;
        private readonly IScheduler _scheduler;
        private readonly MatchEvents _events;
        private readonly MatchTimer _beatTimer;
        private readonly MatchTimer _watchTimer;
        private readonly List<KeyValuePair<Guid, long>> _seatRevisions = new List<KeyValuePair<Guid, long>>();
        private bool _closed;

        private Beat _beat;
        private bool _beatInFlight;
        private bool _beatDue;
        private bool _rateLimited;
        private int _hold;
        private long? _lastForcedMs;
        private HashSet<Guid> _seenSeats;
        private IReadOnlyList<RoomSeat> _seats = new RoomSeat[0];

        private Watch _watch;

        /// <summary>One running heartbeat. A new object for every start, so a late answer of an old one is recognised.</summary>
        private sealed class Beat
        {
            internal Guid RoomId;
            internal Func<RoomPhase> Phase;
            internal Func<IEnumerable<Guid>> Players;
            internal RelayRoom Relay;
        }

        private sealed class Watch
        {
            internal Guid RoomId;
            internal Guid? PlayerId;
        }

        internal RoomClient(IMatchCaller caller, PlayerSession session, IScheduler scheduler, SynchronizationContext events)
        {
            _caller = caller;
            _session = session;
            _scheduler = scheduler;
            _events = new MatchEvents(events);
            _beatTimer = new MatchTimer(scheduler, OnBeatDue);
            _watchTimer = new MatchTimer(scheduler, OnWatchDue);
        }

        /// <summary>The set of players in the hosted room changed: the new seat list. Also raised for the first list.</summary>
        public event Action<IReadOnlyList<RoomSeat>> SeatsChanged;

        /// <summary>A heartbeat failed. The next one still comes, unless the room is gone or belongs to somebody else: then the heartbeat stopped.</summary>
        public event Action<OpenPlayException> HeartbeatFailed;

        /// <summary>The seat watch found that the player holds no seat in the room any more. The watch stopped.</summary>
        public event Action<Guid> SeatLost;

        /// <summary>The seat watch found that the room is gone: the room and the reason, for example <c>room_closed</c>. The watch stopped.</summary>
        public event Action<Guid, string> RoomLost;

        /// <summary>Whether the host heartbeat runs.</summary>
        public bool IsHeartbeating
        {
            get { lock (_gate) return _beat != null; }
        }

        /// <summary>The room of the heartbeat; <c>null</c> without one.</summary>
        public Guid? HeartbeatRoomId
        {
            get { lock (_gate) return _beat?.RoomId; }
        }

        /// <summary>The newest seat list of the hosted room.</summary>
        public IReadOnlyList<RoomSeat> Seats
        {
            get { lock (_gate) return _seats; }
        }

        /// <summary>The number of that seat list; <c>null</c> before one is known.</summary>
        public long? SeatRevision
        {
            get { lock (_gate) return _beat == null ? null : KnownRevisionLocked(_beat.RoomId); }
        }

        /// <summary>Whether the seat watch runs.</summary>
        public bool IsWatchingSeat
        {
            get { lock (_gate) return _watch != null; }
        }

        /// <summary>The room of the seat watch; <c>null</c> without one.</summary>
        public Guid? SeatWatchRoomId
        {
            get { lock (_gate) return _watch?.RoomId; }
        }

        // ------------------------------------------------------------------ the calls

        /// <summary>Lists open rooms, the newest first.</summary>
        /// <param name="filter">Which rooms; <c>null</c> for all.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>A page.</returns>
        /// <exception cref="OpenPlayException"><c>invalid_build</c>, <c>invalid_mode</c>, <c>invalid_map</c>, <c>invalid_free_seats</c>, or a failure of the server.</exception>
        public async Task<RoomPage> ListAsync(RoomFilter filter = null, CancellationToken cancellationToken = default)
        {
            filter = filter ?? new RoomFilter();
            var problem = MatchRules.ChoiceProblem(filter.Build, filter.Mode, filter.Map);
            if (problem == null && filter.FreeSeats.HasValue && (filter.FreeSeats.Value < 1 || filter.FreeSeats.Value > MatchRules.MaxFreeSeats)) problem = "invalid_free_seats";
            if (problem != null) throw MatchRules.Refuse("match.room.list", problem);
            var input = Input();
            if (filter.Before.HasValue) input.Long("before", filter.Before.Value);
            input.TextIfSet("build", filter.Build).TextIfSet("mode", filter.Mode).TextIfSet("map", filter.Map);
            if (filter.FreeSeats.HasValue) input.Number("freeSeats", filter.FreeSeats.Value);
            input.TrueOnly("withoutPassword", filter.WithoutPassword);
            return new RoomPage(await CallAsync(MatchMessage.RoomList, input, cancellationToken));
        }

        /// <summary>Creates a room and takes its first seat: this player is the host. Start the heartbeat right after it.</summary>
        /// <param name="options">The room.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The room and its scenes.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="options"/> is <c>null</c>.</exception>
        /// <exception cref="OpenPlayException"><c>invalid_room_name</c>, <c>invalid_map</c>, <c>invalid_mode</c>, <c>invalid_bots</c>, <c>invalid_bot_difficulty</c>,
        /// <c>invalid_password</c>, <c>invalid_build</c>, or a failure of the server; the reason <see cref="MatchReasons.RelayUnavailable"/> when the <c>relay</c> plugin is off.</exception>
        public async Task<RoomEntry> CreateAsync(RoomOptions options, CancellationToken cancellationToken = default)
        {
            Guard.NotNull(options, nameof(options));
            var problem = CreateProblem(options);
            if (problem != null) throw MatchRules.Refuse("match.room.create", problem);
            var input = Input().Text("name", options.Name).Text("map", options.Map).Text("mode", options.Mode).Number("bots", options.Bots)
                .Enum("botDifficulty", MatchWire.Difficulty, options.BotDifficulty)
                .TextIfSet("password", string.IsNullOrEmpty(options.Password) ? null : options.Password)
                .TextIfSet("build", options.Build).TrueOnly("withParty", options.WithParty);
            MatchAnswer answer;
            try
            {
                answer = await CallAsync(MatchMessage.RoomCreate, input, cancellationToken);
            }
            catch (OpenPlayException error) when (string.Equals(error.Code, "scene_target_unavailable", StringComparison.Ordinal))
            {
                throw new OpenPlayException(error.Kind, error.Status, error.Attempts, error.Code, error.Operation, error.DeliveryState, error.Reference, MatchReasons.RelayUnavailable);
            }
            return new RoomEntry(answer.RequireId("roomId"), _session.State.PlayerId ?? Guid.Empty, true, answer);
        }

        /// <summary>Takes a seat in a room. Joining again while holding a seat answers with the room as it is.</summary>
        /// <param name="roomId">The room.</param>
        /// <param name="options">Password, version and party; <c>null</c> for none.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The room, its scenes and its seats.</returns>
        /// <exception cref="OpenPlayException"><c>invalid_room_id</c>, <c>invalid_password</c>, <c>invalid_build</c>, or a failure of the server.</exception>
        public async Task<RoomEntry> JoinAsync(Guid roomId, RoomJoinOptions options = null, CancellationToken cancellationToken = default)
        {
            const string label = "match.room.join";
            options = options ?? new RoomJoinOptions();
            RequireRoom(roomId, label);
            if (!MatchRules.IsPassword(options.Password)) throw MatchRules.Refuse(label, "invalid_password");
            if (options.Build != null && !MatchRules.IsBuild(options.Build)) throw MatchRules.Refuse(label, "invalid_build");
            var input = Input().Id("roomId", roomId).TextIfSet("password", string.IsNullOrEmpty(options.Password) ? null : options.Password)
                .TextIfSet("build", options.Build).TrueOnly("withParty", options.WithParty);
            var answer = await CallAsync(MatchMessage.RoomJoin, input, cancellationToken);
            return Entered(roomId, answer);
        }

        /// <summary>
        /// Takes a seat in an open room that fits; the server picks it. <see cref="MatchReasons.NoOpenRoom"/> when there is none. Needs a server with match plugin 1.2 or newer.
        /// </summary>
        /// <param name="options">What the room has to be like; <c>null</c> for any.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The room, its scenes and its seats.</returns>
        /// <exception cref="OpenPlayException"><c>invalid_build</c>, <c>invalid_mode</c>, <c>invalid_map</c>, or a failure of the server.</exception>
        public async Task<RoomEntry> QuickJoinAsync(QuickJoinOptions options = null, CancellationToken cancellationToken = default)
        {
            options = options ?? new QuickJoinOptions();
            var problem = MatchRules.ChoiceProblem(options.Build, options.Mode, options.Map);
            if (problem != null) throw MatchRules.Refuse("match.room.quick_join", problem);
            var input = Input().TextIfSet("mode", options.Mode).TextIfSet("map", options.Map).TextIfSet("build", options.Build).TrueOnly("withParty", options.WithParty);
            var answer = await CallAsync(MatchMessage.RoomQuickJoin, input, cancellationToken);
            return Entered(answer.RequireId("roomId"), answer);
        }

        /// <summary>Takes a seat in an open room with this mode, map and version, or creates the room when there is none (<see cref="RoomEntry.Created"/>).</summary>
        /// <param name="options">The room to look for, and to create.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The room.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="options"/> is <c>null</c>.</exception>
        /// <exception cref="OpenPlayException">What <see cref="QuickJoinAsync"/> and <see cref="CreateAsync"/> throw.</exception>
        public async Task<RoomEntry> QuickJoinOrCreateAsync(RoomOptions options, CancellationToken cancellationToken = default)
        {
            Guard.NotNull(options, nameof(options));
            try
            {
                return await QuickJoinAsync(new QuickJoinOptions { Mode = options.Mode, Map = options.Map, Build = options.Build, WithParty = options.WithParty }, cancellationToken);
            }
            catch (OpenPlayException error) when (error.IsRejection(MatchReasons.NoOpenRoom))
            {
                // No room fits: open one.
            }
            return await CreateAsync(options, cancellationToken);
        }

        /// <summary>Gives the seat back. A host who leaves closes the room. The heartbeat and the seat watch of this room stop.</summary>
        /// <param name="roomId">The room.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>A task that ends when the server did it.</returns>
        /// <exception cref="OpenPlayException"><c>invalid_room_id</c>, or a failure of the server.</exception>
        public async Task LeaveAsync(Guid roomId, CancellationToken cancellationToken = default)
        {
            RequireRoom(roomId, "match.room.leave");
            if (SeatWatchRoomId == roomId) StopSeatWatch();
            await CallForRoomAsync(roomId, MatchMessage.RoomLeave, Input().Id("roomId", roomId), cancellationToken);
        }

        /// <summary>The room with its seats. Only a player who holds a seat may ask.</summary>
        /// <param name="roomId">The room.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The room.</returns>
        /// <exception cref="OpenPlayException"><c>invalid_room_id</c>, or a failure of the server.</exception>
        public async Task<RoomDetail> GetAsync(Guid roomId, CancellationToken cancellationToken = default)
        {
            RequireRoom(roomId, "match.room.get");
            var answer = await CallAsync(MatchMessage.RoomGet, Input().Id("roomId", roomId), cancellationToken);
            var detail = new RoomDetail(answer);
            NoteSeats(roomId, answer);
            return detail;
        }

        /// <summary>Takes a player's seat away (host only). The player cannot come back into this room.</summary>
        /// <param name="roomId">The room.</param>
        /// <param name="playerId">The player.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>A task that ends when the server did it.</returns>
        /// <exception cref="OpenPlayException"><c>invalid_room_id</c>, <c>invalid_player_id</c>, or a failure of the server.</exception>
        public async Task KickAsync(Guid roomId, Guid playerId, CancellationToken cancellationToken = default)
        {
            RequireRoom(roomId, "match.room.kick");
            if (playerId == Guid.Empty) throw MatchRules.Refuse("match.room.kick", "invalid_player_id");
            await CallAsync(MatchMessage.RoomKick, Input().Id("roomId", roomId).Id("playerId", playerId), cancellationToken);
        }

        /// <summary>Hands in the result and closes the room (host only). The heartbeat of this room stops.</summary>
        /// <param name="roomId">The room.</param>
        /// <param name="result">The result, with one line for every player who holds a seat.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The match in the history of the players.</returns>
        /// <exception cref="OpenPlayException"><c>invalid_room_id</c>, <c>invalid_result</c>, or a failure of the server.</exception>
        public async Task<Guid> FinishAsync(Guid roomId, MatchResult result, CancellationToken cancellationToken = default)
        {
            RequireRoom(roomId, "match.room.finish");
            if (!MatchRules.IsPlausible(result, int.MaxValue)) throw MatchRules.Refuse("match.room.finish", "invalid_result");
            var answer = await CallForRoomAsync(roomId, MatchMessage.RoomFinish, Input().Id("roomId", roomId).Write(_caller.Codec, result), cancellationToken);
            return answer.RequireId("sessionId");
        }

        /// <summary>Closes the room without a result (host only). The heartbeat of this room stops.</summary>
        /// <param name="roomId">The room.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>A task that ends when the server did it.</returns>
        /// <exception cref="OpenPlayException"><c>invalid_room_id</c>, or a failure of the server.</exception>
        public async Task CloseAsync(Guid roomId, CancellationToken cancellationToken = default)
        {
            RequireRoom(roomId, "match.room.close");
            await CallForRoomAsync(roomId, MatchMessage.RoomClose, Input().Id("roomId", roomId), cancellationToken);
        }

        // ------------------------------------------------------------------ the heartbeat of the host

        /// <summary>
        /// Starts the heartbeat of the host; the first one is sent at once. It reports the players <paramref name="relay"/> still hears, and hands every new seat list
        /// to <see cref="RelayRoom.SetSeats"/>. A heartbeat that runs already is replaced.
        /// </summary>
        /// <param name="roomId">The room.</param>
        /// <param name="phase">Asked before every heartbeat: <see cref="RoomPhase.Lobby"/> or <see cref="RoomPhase.Live"/>.</param>
        /// <param name="relay">The relay room of the host.</param>
        /// <exception cref="ArgumentNullException">A parameter is <c>null</c>.</exception>
        /// <exception cref="OpenPlayException"><c>invalid_room_id</c>.</exception>
        public void StartHeartbeat(Guid roomId, Func<RoomPhase> phase, RelayRoom relay)
        {
            Guard.NotNull(relay, nameof(relay));
            StartHeartbeat(roomId, phase, null, relay);
        }

        /// <summary>Starts the heartbeat of a host that does not use a <see cref="RelayRoom"/>; the game itself says who is still there.</summary>
        /// <param name="roomId">The room.</param>
        /// <param name="phase">Asked before every heartbeat: <see cref="RoomPhase.Lobby"/> or <see cref="RoomPhase.Live"/>.</param>
        /// <param name="players">Asked before every heartbeat: the players who are there, the host included.</param>
        /// <exception cref="ArgumentNullException">A parameter is <c>null</c>.</exception>
        /// <exception cref="OpenPlayException"><c>invalid_room_id</c>.</exception>
        public void StartHeartbeat(Guid roomId, Func<RoomPhase> phase, Func<IEnumerable<Guid>> players)
        {
            Guard.NotNull(players, nameof(players));
            StartHeartbeat(roomId, phase, players, null);
        }

        private void StartHeartbeat(Guid roomId, Func<RoomPhase> phase, Func<IEnumerable<Guid>> players, RelayRoom relay)
        {
            Guard.NotNull(phase, nameof(phase));
            RequireRoom(roomId, "match.room.heartbeat");
            StopHeartbeat();
            lock (_gate)
            {
                if (_closed) throw new OpenPlayException(ErrorKind.Disposed, null, 0, null, "match.room.heartbeat");
                _beat = new Beat { RoomId = roomId, Phase = phase, Players = players, Relay = relay };
            }
            _beatTimer.In(0);
        }

        /// <summary>Stops the heartbeat. Open Play closes the room when none arrives for a while.</summary>
        public void StopHeartbeat()
        {
            lock (_gate)
            {
                _beat = null;
                _beatInFlight = false;
                _beatDue = false;
                _rateLimited = false;
                _hold = 0;
                _lastForcedMs = null;
                _seenSeats = null;
                _seats = new RoomSeat[0];
            }
            _beatTimer.Stop();
        }

        /// <summary>
        /// Sends a heartbeat now, for example after a guest arrived; the next regular one comes a full interval later. A guest who joined is in the answer.
        /// </summary>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The seat list after it.</returns>
        /// <exception cref="OpenPlayException">
        /// Not sent: <c>not_heartbeating</c>, <c>heartbeat_in_flight</c>, <c>room_busy</c> (leaving, finishing or closing), <c>heartbeat_backing_off</c> (the server asked for a break;
        /// until the next regular heartbeat), <c>heartbeat_throttled</c> (less than <see cref="HeartbeatNowMinIntervalMs"/> after the last extra one), <c>invalid_phase</c> or <c>invalid_players</c> (what the game answered).
        /// Otherwise a failure of the server; <see cref="HeartbeatFailed"/> gets it too.
        /// </exception>
        public async Task<IReadOnlyList<RoomSeat>> HeartbeatNowAsync(CancellationToken cancellationToken = default)
        {
            Beat beat;
            lock (_gate)
            {
                var now = _scheduler.NowMs;
                string refusal = null;
                if (_beat == null) refusal = "not_heartbeating";
                else if (_beatInFlight) refusal = "heartbeat_in_flight";
                else if (_hold > 0) refusal = "room_busy";
                else if (_rateLimited) refusal = "heartbeat_backing_off";
                else if (_lastForcedMs.HasValue && now - _lastForcedMs.Value < HeartbeatNowMinIntervalMs) refusal = "heartbeat_throttled";
                if (refusal != null) throw MatchRules.Refuse("match.room.heartbeat", refusal);
                beat = _beat;
                _beatInFlight = true;
                _lastForcedMs = now;
            }
            _beatTimer.In(HeartbeatIntervalMs);
            try
            {
                await BeatAsync(beat, cancellationToken);
            }
            finally
            {
                EndBeat(beat);
            }
            return Seats;
        }

        private void OnBeatDue()
        {
            Beat beat;
            lock (_gate)
            {
                beat = _beat;
                if (beat == null) return;
                if (_beatInFlight || _hold > 0)
                {
                    _beatDue = true;
                    return;
                }
                _beatInFlight = true;
                // A regular heartbeat is the retry the server asked for: extra ones are allowed again once it is sent.
                _rateLimited = false;
            }
            _beatTimer.In(HeartbeatIntervalMs);
            _ = BeatInBackgroundAsync(beat);
        }

        private async Task BeatInBackgroundAsync(Beat beat)
        {
            try
            {
                await BeatAsync(beat, CancellationToken.None);
            }
            catch (Exception)
            {
                // Reported by HeartbeatFailed.
            }
            EndBeat(beat);
        }

        private void EndBeat(Beat beat)
        {
            lock (_gate)
            {
                if (!ReferenceEquals(_beat, beat)) return;
                _beatInFlight = false;
            }
            RunDueBeat();
        }

        private void RunDueBeat()
        {
            lock (_gate)
            {
                if (!_beatDue || _beat == null || _beatInFlight || _hold > 0) return;
                _beatDue = false;
            }
            _beatTimer.In(0);
        }

        private async Task BeatAsync(Beat beat, CancellationToken cancellationToken)
        {
            try
            {
                var phase = AskPhase(beat);
                var players = AskPlayers(beat);
                long? seen;
                lock (_gate) seen = KnownRevisionLocked(beat.RoomId);
                var input = HeartbeatInput(_caller.Codec, beat.RoomId, phase, players, seen);
                var answer = MatchAnswer.Of(await _caller.CallAsync(MatchMessage.RoomHeartbeat, input, 0, cancellationToken));
                NoteSeats(beat.RoomId, answer, beat);
            }
            catch (OpenPlayException error)
            {
                lock (_gate)
                {
                    if (!ReferenceEquals(_beat, beat)) throw;
                    if (error.Status == 429) _rateLimited = true;
                }
                // Stopped first, so a listener that asks IsHeartbeating gets the right answer.
                if (IsGone(error)) StopIfCurrent(beat);
                if (error.Kind != ErrorKind.Cancelled) _events.Raise(HeartbeatFailed, error);
                throw;
            }
        }

        internal static Json.JsonValue HeartbeatInput(Json.IJsonCodec codec, Guid roomId, RoomPhase phase, IEnumerable<Guid> players, long? seenSeatRevision)
        {
            var input = new MatchPayload(codec).Id("roomId", roomId).Enum("phase", MatchWire.Phase, phase).Ids("seats", players);
            if (seenSeatRevision.HasValue) input.Long("seenSeatRev", seenSeatRevision.Value);
            return input.Done();
        }

        private static RoomPhase AskPhase(Beat beat)
        {
            var phase = RoomPhase.Unknown;
            MatchEvents.Safe(() => phase = beat.Phase());
            if (phase != RoomPhase.Lobby && phase != RoomPhase.Live) throw MatchRules.Refuse("match.room.heartbeat", "invalid_phase");
            return phase;
        }

        private List<Guid> AskPlayers(Beat beat)
        {
            IEnumerable<Guid> asked = null;
            if (beat.Players != null)
            {
                // Copied inside the guard: the list of the game may be built while it is read.
                MatchEvents.Safe(() => asked = new List<Guid>(beat.Players()));
                // An empty list would take every seat away, so a broken answer of the game must not turn into one.
                if (asked == null) throw MatchRules.Refuse("match.room.heartbeat", "invalid_players");
            }
            else if (beat.Relay.HasRoom)
            {
                asked = beat.Relay.ActiveSeats;
            }
            else
            {
                // The relay lost its room and knows nobody: say what the server said last instead of an empty list.
                var last = new List<Guid>();
                foreach (var seat in Seats) last.Add(seat.PlayerId);
                asked = last;
            }
            var players = new List<Guid>();
            foreach (var id in asked)
            {
                if (id != Guid.Empty && !players.Contains(id)) players.Add(id);
            }
            return players;
        }

        // ------------------------------------------------------------------ the seat watch of a guest

        /// <summary>
        /// Looks every <see cref="SeatWatchIntervalMs"/> whether the player still holds the seat, and raises <see cref="SeatLost"/> or <see cref="RoomLost"/> once when not.
        /// A watch that runs already is replaced.
        /// </summary>
        /// <param name="roomId">The room.</param>
        /// <param name="playerId">The player; <c>null</c> for the signed-in one.</param>
        /// <exception cref="OpenPlayException"><c>invalid_room_id</c>, <c>invalid_player_id</c>.</exception>
        public void StartSeatWatch(Guid roomId, Guid? playerId = null)
        {
            RequireRoom(roomId, "match.room.watch");
            if (playerId == Guid.Empty) throw MatchRules.Refuse("match.room.watch", "invalid_player_id");
            lock (_gate)
            {
                if (_closed) throw new OpenPlayException(ErrorKind.Disposed, null, 0, null, "match.room.watch");
                _watch = new Watch { RoomId = roomId, PlayerId = playerId };
            }
            _watchTimer.In(SeatWatchIntervalMs);
        }

        /// <summary>Stops the seat watch.</summary>
        public void StopSeatWatch()
        {
            lock (_gate) _watch = null;
            _watchTimer.Stop();
        }

        private void OnWatchDue()
        {
            Watch watch;
            lock (_gate) watch = _watch;
            if (watch != null) _ = LookAsync(watch);
        }

        private async Task LookAsync(Watch watch)
        {
            var startedMs = _scheduler.NowMs;
            var lost = false;
            string gone = null;
            try
            {
                var answer = MatchAnswer.Of(await _caller.CallAsync(MatchMessage.RoomGet, Input().Id("roomId", watch.RoomId).Done(), 0, CancellationToken.None));
                var detail = new RoomDetail(answer);
                var phase = detail.Room?.Phase ?? RoomPhase.Unknown;
                var player = watch.PlayerId ?? _session.State.PlayerId;
                if (phase == RoomPhase.Closed || phase == RoomPhase.Finished) gone = MatchReasons.RoomClosed;
                else lost = player.HasValue && answer.HasList("seats") && !Holds(detail.Seats, player.Value);
            }
            catch (OpenPlayException error)
            {
                // Anything else (no connection, a busy server) says nothing about the seat: look again later.
                if (error.IsRejection(MatchReasons.NotSeated)) lost = true;
                else if (error.IsRejection(MatchReasons.RoomClosed) || error.IsRejection(MatchReasons.RoomNotFound)) gone = error.Reason;
            }
            catch (Exception)
            {
                // Same.
            }
            lock (_gate)
            {
                if (!ReferenceEquals(_watch, watch)) return;
                if (lost || gone != null) _watch = null;
            }
            if (gone != null) _events.Raise(RoomLost, watch.RoomId, gone);
            else if (lost) _events.Raise(SeatLost, watch.RoomId);
            else _watchTimer.In(Math.Max(0, startedMs + SeatWatchIntervalMs - _scheduler.NowMs));
        }

        private static bool Holds(IReadOnlyList<RoomSeat> seats, Guid player)
        {
            foreach (var seat in seats)
            {
                if (seat.PlayerId == player) return true;
            }
            return false;
        }

        // ------------------------------------------------------------------ helpers

        internal void Close()
        {
            lock (_gate) _closed = true;
            StopHeartbeat();
            StopSeatWatch();
        }

        private static string CreateProblem(RoomOptions options)
        {
            if (!MatchRules.IsRoomName(options.Name)) return "invalid_room_name";
            if (!MatchRules.IsKey(options.Map)) return "invalid_map";
            if (!MatchRules.IsKey(options.Mode)) return "invalid_mode";
            if (options.Bots < 0 || options.Bots > MatchRules.MaxBots) return "invalid_bots";
            if (!MatchWire.Difficulty.TryWrite(options.BotDifficulty, out _)) return "invalid_bot_difficulty";
            if (!MatchRules.IsPassword(options.Password)) return "invalid_password";
            return options.Build != null && !MatchRules.IsBuild(options.Build) ? "invalid_build" : null;
        }

        private static void RequireRoom(Guid roomId, string operation)
        {
            if (roomId == Guid.Empty) throw MatchRules.Refuse(operation, "invalid_room_id");
        }

        /// <summary>The room cannot be hosted by this player any more.</summary>
        private static bool IsGone(OpenPlayException error)
        {
            return error.IsRejection(MatchReasons.RoomClosed) || error.IsRejection(MatchReasons.RoomNotFound) || error.IsRejection(MatchReasons.NotHost);
        }

        private RoomEntry Entered(Guid roomId, MatchAnswer answer)
        {
            var entry = new RoomEntry(roomId, answer.RequireId("hostPlayerId"), false, answer);
            NoteSeats(roomId, answer);
            return entry;
        }

        /// <summary>
        /// Leaving, finishing and closing hold the heartbeat back: one that overtakes them would be answered with "room closed" and look like a failure.
        /// </summary>
        private async Task<MatchAnswer> CallForRoomAsync(Guid roomId, MatchMessage message, MatchPayload input, CancellationToken cancellationToken)
        {
            Beat held = null;
            lock (_gate)
            {
                if (_beat != null && _beat.RoomId == roomId)
                {
                    held = _beat;
                    _hold++;
                }
            }
            var over = false;
            try
            {
                var answer = await CallAsync(message, input, cancellationToken);
                over = true;
                return answer;
            }
            catch (OpenPlayException error)
            {
                over = IsGone(error);
                throw;
            }
            finally
            {
                if (held != null) Release(held, over);
            }
        }

        private void Release(Beat held, bool over)
        {
            lock (_gate)
            {
                if (!ReferenceEquals(_beat, held)) return;
                _hold--;
            }
            if (over) StopIfCurrent(held);
            else RunDueBeat();
        }

        private void StopIfCurrent(Beat beat)
        {
            lock (_gate)
            {
                if (!ReferenceEquals(_beat, beat)) return;
            }
            StopHeartbeat();
        }

        /// <summary>Takes a seat list over unless a newer one is known. <paramref name="only"/> is the heartbeat that asked; its answer is worthless once it stopped.</summary>
        private void NoteSeats(Guid roomId, MatchAnswer answer, Beat only = null)
        {
            var seats = answer.HasList("seats") ? answer.List("seats", RoomSeat.Read) : null;
            var revision = answer.TryLong("seatRev");
            RelayRoom relay;
            var ids = new HashSet<Guid>();
            bool changed;
            lock (_gate)
            {
                if (_closed || (only != null && !ReferenceEquals(_beat, only))) return;
                if (!AcceptRevisionLocked(roomId, revision)) return;
                if (seats == null || _beat == null || _beat.RoomId != roomId) return;
                foreach (var seat in seats) ids.Add(seat.PlayerId);
                changed = _seenSeats == null || !_seenSeats.SetEquals(ids);
                _seenSeats = ids;
                _seats = seats;
                relay = _beat.Relay;
            }
            relay?.SetSeats(ids);
            if (changed) _events.Raise<IReadOnlyList<RoomSeat>>(SeatsChanged, seats);
        }

        private bool AcceptRevisionLocked(Guid roomId, long? revision)
        {
            if (!revision.HasValue || revision.Value < 0) return true;
            var known = _seatRevisions.FindIndex(pair => pair.Key == roomId);
            if (known >= 0)
            {
                if (revision.Value < _seatRevisions[known].Value) return false;
                _seatRevisions[known] = new KeyValuePair<Guid, long>(roomId, revision.Value);
                return true;
            }
            if (_seatRevisions.Count >= MaxRememberedRooms)
            {
                // Forget the oldest room, but never the one that is hosted right now.
                _seatRevisions.RemoveAt(_seatRevisions.FindIndex(pair => _beat == null || pair.Key != _beat.RoomId));
            }
            _seatRevisions.Add(new KeyValuePair<Guid, long>(roomId, revision.Value));
            return true;
        }

        private long? KnownRevisionLocked(Guid roomId)
        {
            var known = _seatRevisions.FindIndex(pair => pair.Key == roomId);
            return known < 0 ? (long?)null : _seatRevisions[known].Value;
        }

        private MatchPayload Input() => new MatchPayload(_caller.Codec);

        private async Task<MatchAnswer> CallAsync(MatchMessage message, MatchPayload input, CancellationToken cancellationToken)
        {
            return MatchAnswer.Of(await _caller.CallAsync(message, input.Done(), SafeRetry.DefaultRetries, cancellationToken));
        }
    }
}
