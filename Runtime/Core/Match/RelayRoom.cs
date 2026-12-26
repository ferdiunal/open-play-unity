using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Json;
using OpenPlay.Realtime;
using OpenPlay.Session;
using OpenPlay.Support;

namespace OpenPlay.Match
{
    /// <summary>
    /// The channel between the players of a room: the host publishes the state of the match, the guests publish their inputs, Open Play passes the texts on.
    ///
    /// <para>A room has two scenes. Everybody joins both; the host writes to one and the guests to the other. The helper hands on only what may be believed: a state only
    /// from the host, an input only from a player who holds a seat. It also notices who went quiet.</para>
    /// <para>Bodies are text of at most <see cref="MaxBodyBytes"/> bytes in UTF-8 and may get lost: only the newest text of a player is kept, so send whole states, not
    /// changes. <see cref="PublishState"/> and <see cref="PublishInput"/> never throw; they answer <c>false</c> when a text was dropped.</para>
    /// <para>Create one per match with <see cref="OpenPlayClient.CreateRelayRoom"/> and call <see cref="Leave"/> when it is over.
    /// Events are raised on <see cref="OpenPlayOptions.EventContext"/>.</para>
    /// </summary>
    public sealed class RelayRoom
    {
        /// <summary>The largest body in bytes (UTF-8).</summary>
        public const int MaxBodyBytes = 3072;

        /// <summary>A player who sent nothing for this long is silent.</summary>
        public const int SilenceMs = 6000;

        /// <summary>At most one <see cref="UnseatedInput"/> per sender in this time.</summary>
        public const int UnseatedReportIntervalMs = 1000;

        internal const string PluginId = "relay";
        internal const string ModuleId = "relay.channel";
        internal const string InputMessage = "relay.channel.publish";
        internal const string StateMessage = "relay.channel.state";

        private const int MaxFrameBytes = 4096;
        private const int RatePerSecond = 40;
        private const int Burst = 80;
        private const int PendingInputs = 8;
        private const int MaxUnseatedSenders = 64;
        private const int CheckIntervalMs = 1000;
        private const int LatenessMs = 1000;

        private static readonly RealtimeModuleDescriptor Channel = new RealtimeModuleDescriptor(
            PluginId, ModuleId,
            new RealtimeInputSpec(InputMessage, 1, MaxFrameBytes, RatePerSecond, Burst) { MinPendingInputs = PendingInputs },
            new RealtimeStateSpec(StateMessage, 1, MaxFrameBytes));

        // Never held while the realtime client is called: its lock is taken first when it calls in here.
        private readonly object _gate = new object();
        private readonly RealtimeClient _realtime;
        private readonly PlayerSession _session;
        private readonly IScheduler _scheduler;
        private readonly IJsonCodec _codec;
        private readonly MatchEvents _events;
        private readonly MatchTimer _timer;

        private int _epoch;
        private bool _joining;
        private bool _joined;
        private RealtimeSubscription _hostScene;
        private RealtimeSubscription _guestScene;
        private Guid _host;
        private HashSet<Guid> _seats = new HashSet<Guid>();
        private readonly Dictionary<Guid, long> _heardMs = new Dictionary<Guid, long>();
        private readonly HashSet<Guid> _silent = new HashSet<Guid>();
        private readonly Dictionary<Guid, long> _unseatedMs = new Dictionary<Guid, long>();
        private long _checkAtMs;
        private int _droppedBodies;
        private OpenPlayException _lastError;

        internal RelayRoom(RealtimeClient realtime, PlayerSession session, IScheduler scheduler, IJsonCodec codec, SynchronizationContext events)
        {
            _realtime = realtime;
            _session = session;
            _scheduler = scheduler;
            _codec = codec;
            _events = new MatchEvents(events);
            _timer = new MatchTimer(scheduler, CheckSilence);
        }

        /// <summary>The host published a state (everybody but the host hears it).</summary>
        public event Action<string> HostState;

        /// <summary>A player with a seat published an input: the player and the text. The host hears everybody; a guest hears the other guests.</summary>
        public event Action<Guid, string> GuestInput;

        /// <summary>A player sent nothing for <see cref="SilenceMs"/>. The host watches every guest, a guest only the host. Raised again only after the player was heard in between.</summary>
        public event Action<Guid> PeerSilent;

        /// <summary>
        /// Somebody without a seat sent an input, which was not handed on. Often a player who just joined: the host can ask for the seats with
        /// <see cref="RoomClient.HeartbeatNowAsync"/>.
        /// </summary>
        public event Action<Guid> UnseatedInput;

        /// <summary>A scene was lost for good, for example because the room was closed. The helper left the other one and can join another room.</summary>
        public event Action<OpenPlayException> RoomLost;

        /// <summary><c>true</c> while both scenes are joined and can be written to.</summary>
        public bool IsJoined
        {
            get
            {
                RealtimeSubscription host, guest;
                lock (_gate)
                {
                    if (!_joined) return false;
                    host = _hostScene;
                    guest = _guestScene;
                }
                return IsLive(host) && IsLive(guest);
            }
        }

        /// <summary>
        /// <c>true</c> from the end of <see cref="JoinAsync(RoomEntry, CancellationToken)"/> until the room is left or lost. Stays <c>true</c> while the connection of the player
        /// is down and the scenes are joined again.
        /// </summary>
        public bool HasRoom
        {
            get { lock (_gate) return _joined; }
        }

        /// <summary>The host of the room; <c>null</c> without a room.</summary>
        public Guid? HostPlayerId
        {
            get { lock (_gate) return _host == Guid.Empty ? (Guid?)null : _host; }
        }

        /// <summary>Whether this player is the host.</summary>
        public bool IsHost
        {
            get { lock (_gate) return _host != Guid.Empty && _session.State.PlayerId == _host; }
        }

        /// <summary>The players who hold a seat, as far as this helper knows.</summary>
        public IReadOnlyList<Guid> Seats
        {
            get { lock (_gate) return new List<Guid>(_seats); }
        }

        /// <summary>The seats without the silent players: what the host reports with its heartbeat.</summary>
        public IReadOnlyList<Guid> ActiveSeats
        {
            get
            {
                lock (_gate)
                {
                    var active = new List<Guid>();
                    foreach (var id in _seats)
                    {
                        if (!_silent.Contains(id)) active.Add(id);
                    }
                    return active;
                }
            }
        }

        /// <summary>The players who are silent now.</summary>
        public IReadOnlyList<Guid> SilentPeers
        {
            get { lock (_gate) return new List<Guid>(_silent); }
        }

        /// <summary>How many texts of this player were dropped.</summary>
        public int DroppedBodies
        {
            get { lock (_gate) return _droppedBodies; }
        }

        /// <summary>Why the last text was dropped; <c>null</c> when none was.</summary>
        public OpenPlayException LastError
        {
            get { lock (_gate) return _lastError; }
        }

        /// <summary>Joins the room <see cref="RoomClient"/> gave a seat in.</summary>
        /// <param name="entry">The seat.</param>
        /// <param name="cancellationToken">Cancels the call; nothing stays joined.</param>
        /// <returns>A task that ends when both scenes can be used.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="entry"/> is <c>null</c>.</exception>
        /// <exception cref="OpenPlayException">See <see cref="JoinAsync(Guid, Guid, Guid, IEnumerable{Guid}, CancellationToken)"/>.</exception>
        public Task JoinAsync(RoomEntry entry, CancellationToken cancellationToken = default)
        {
            Guard.NotNull(entry, nameof(entry));
            var seated = new List<Guid>();
            foreach (var seat in entry.Seats) seated.Add(seat.PlayerId);
            return JoinAsync(entry.HostSceneId, entry.GuestSceneId, entry.HostPlayerId, seated, cancellationToken);
        }

        /// <summary>
        /// Joins both scenes of a room and waits until they can be used. Connects first when there is no connection. If one scene fails the other is left again.
        /// </summary>
        /// <param name="hostSceneId">The scene the host writes to.</param>
        /// <param name="guestSceneId">The scene the guests write to.</param>
        /// <param name="hostPlayerId">The host.</param>
        /// <param name="seated">The players who hold a seat now; the host always counts as one.</param>
        /// <param name="cancellationToken">Cancels the call; nothing stays joined.</param>
        /// <returns>A task that ends when both scenes can be used.</returns>
        /// <exception cref="OpenPlayException">
        /// <see cref="ErrorKind.Contract"/> with <c>invalid_argument</c> or <c>already_joined</c>; <see cref="ErrorKind.Realtime"/> with <c>room_unavailable</c> when the server cannot
        /// take the room right now (try again); <see cref="ErrorKind.Auth"/> for a scene that is closed or not open to this player; <see cref="ErrorKind.Cancelled"/> with
        /// <c>left</c> when <see cref="Leave"/> was called meanwhile; a failure to connect.
        /// </exception>
        public async Task JoinAsync(Guid hostSceneId, Guid guestSceneId, Guid hostPlayerId, IEnumerable<Guid> seated, CancellationToken cancellationToken = default)
        {
            const string label = "relay.join";
            if (hostSceneId == Guid.Empty || guestSceneId == Guid.Empty || hostSceneId == guestSceneId || hostPlayerId == Guid.Empty || seated == null)
            {
                throw MatchRules.Refuse(label, "invalid_argument");
            }
            var seats = new HashSet<Guid>(seated);
            if (seats.Contains(Guid.Empty)) throw MatchRules.Refuse(label, "invalid_argument");
            seats.Add(hostPlayerId);
            int epoch;
            lock (_gate)
            {
                if (_joining || _joined) throw MatchRules.Refuse(label, "already_joined");
                _joining = true;
                epoch = _epoch;
            }
            try
            {
                await _realtime.ConnectAsync(cancellationToken);
                lock (_gate)
                {
                    if (epoch == _epoch)
                    {
                        _host = hostPlayerId;
                        _seats = seats;
                        _silent.Clear();
                        _unseatedMs.Clear();
                        RestartTimersLocked();
                    }
                }
                // Both are asked at once; the failure of the host scene is the one that is told.
                var host = JoinOneAsync(hostSceneId, true, epoch, cancellationToken);
                var guest = JoinOneAsync(guestSceneId, false, epoch, cancellationToken);
                var hostFailure = await host;
                var guestFailure = await guest;
                bool left;
                lock (_gate) left = epoch != _epoch;
                if (left) throw new OpenPlayException(ErrorKind.Cancelled, null, 0, "left", label);
                var failure = hostFailure ?? guestFailure;
                if (failure != null) throw failure;
                RealtimeSubscription hostScene, guestScene;
                lock (_gate)
                {
                    if (epoch != _epoch) throw new OpenPlayException(ErrorKind.Cancelled, null, 0, "left", label);
                    _joined = true;
                    hostScene = _hostScene;
                    guestScene = _guestScene;
                    RestartTimersLocked();
                }
                // The first scene can be lost while the second one is still being joined; from here on OnSceneState notices it.
                var dead = hostScene.State == RealtimeSubscriptionState.Stale ? hostScene : guestScene.State == RealtimeSubscriptionState.Stale ? guestScene : null;
                if (dead != null) throw dead.LastError ?? new OpenPlayException(ErrorKind.Realtime, null, 0, "scene_lost", label);
            }
            catch (Exception)
            {
                lock (_gate) _joining = false;
                Release(epoch);
                throw;
            }
            lock (_gate) _joining = false;
            PlanCheck();
        }

        /// <summary>Leaves the room and forgets it. The helper can join another one afterwards. Does not wait for the server.</summary>
        public void Leave() => Release(null);

        /// <summary>
        /// Replaces the players who hold a seat. <see cref="RoomClient"/> does it for the host while the heartbeat runs. The host of the room always keeps the seat; a player who
        /// is new starts with a fresh silence timer.
        /// </summary>
        /// <param name="players">The players.</param>
        public void SetSeats(IEnumerable<Guid> players)
        {
            Guard.NotNull(players, nameof(players));
            var next = new HashSet<Guid>(players);
            next.Remove(Guid.Empty);
            lock (_gate)
            {
                if (_host != Guid.Empty) next.Add(_host);
                var now = _scheduler.NowMs;
                foreach (var id in next)
                {
                    if (!_seats.Contains(id)) _heardMs[id] = now;
                }
                foreach (var id in _seats)
                {
                    if (next.Contains(id)) continue;
                    _heardMs.Remove(id);
                    _silent.Remove(id);
                }
                _seats = next;
            }
        }

        /// <summary>Publishes the state of the match (the host only).</summary>
        /// <param name="body">The text, 1 to <see cref="MaxBodyBytes"/> bytes in UTF-8.</param>
        /// <returns><c>false</c> when it was dropped; <see cref="LastError"/> says why (<c>not_joined</c>, <c>not_host</c>, <c>empty_body</c>, <c>body_too_large</c>, or too many at once).</returns>
        public bool PublishState(string body)
        {
            RealtimeSubscription scene;
            lock (_gate)
            {
                if (!_joined) return DropLocked("not_joined");
                if (_session.State.PlayerId != _host) return DropLocked("not_host");
                scene = _hostScene;
            }
            return Publish(scene, body);
        }

        /// <summary>Publishes an input of this player; the host hears it.</summary>
        /// <param name="body">The text, 1 to <see cref="MaxBodyBytes"/> bytes in UTF-8.</param>
        /// <returns><c>false</c> when it was dropped; <see cref="LastError"/> says why (<c>not_joined</c>, <c>empty_body</c>, <c>body_too_large</c>, or too many at once).</returns>
        public bool PublishInput(string body)
        {
            RealtimeSubscription scene;
            lock (_gate)
            {
                if (!_joined) return DropLocked("not_joined");
                scene = _guestScene;
            }
            return Publish(scene, body);
        }

        private bool Publish(RealtimeSubscription scene, string body)
        {
            string refusal = null;
            if (string.IsNullOrEmpty(body)) refusal = "empty_body";
            else if (Encoding.UTF8.GetByteCount(body) > MaxBodyBytes) refusal = "body_too_large";
            if (refusal != null)
            {
                lock (_gate) return DropLocked(refusal);
            }
            var sent = scene.Input.SendAsync(new MatchPayload(_codec).Text("body", body).Done());
            if (!sent.IsFaulted)
            {
                // It is on its way. What the server says later changes nothing: the next text replaces this one.
                sent.ContinueWith(task => { var ignored = task.Exception; }, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously);
                return true;
            }
            lock (_gate)
            {
                _droppedBodies++;
                _lastError = sent.Exception.InnerException as OpenPlayException ?? MatchRules.Refuse("relay.publish", "send_failed");
            }
            return false;
        }

        private bool DropLocked(string code)
        {
            _droppedBodies++;
            _lastError = MatchRules.Refuse("relay.publish", code);
            return false;
        }

        // ------------------------------------------------------------------ joining

        /// <summary>Joins one scene and waits until it can be written to. Answers with the failure instead of throwing it, so the caller can look at both.</summary>
        private async Task<OpenPlayException> JoinOneAsync(Guid sceneId, bool isHostScene, int epoch, CancellationToken cancellationToken)
        {
            try
            {
                var scene = await _realtime.JoinAsync(Channel, JoinTarget.Scene(sceneId), created => Adopt(created, isHostScene, epoch), cancellationToken);
                await _realtime.WaitUntilLiveAsync(scene, cancellationToken);
                return null;
            }
            catch (OpenPlayException error)
            {
                // The server has no room for another scene right now.
                return error.Kind == ErrorKind.Backpressure ? new OpenPlayException(ErrorKind.Realtime, error.Status, error.Attempts, "room_unavailable", "relay.join") : error;
            }
            catch (Exception)
            {
                return new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_failure", "relay.join");
            }
        }

        /// <summary>Takes a new subscription over before its first state is read, or gives it back when nobody waits for it any more.</summary>
        private void Adopt(RealtimeSubscription scene, bool isHostScene, int epoch)
        {
            bool wanted;
            lock (_gate)
            {
                wanted = _joining && epoch == _epoch;
                if (wanted && isHostScene) _hostScene = scene;
                else if (wanted) _guestScene = scene;
            }
            if (!wanted)
            {
                GiveBack(scene);
                return;
            }
            scene.SnapshotReceived += snapshot => OnSnapshot(scene, snapshot);
            scene.StateChanged += state => OnSceneState(scene, state);
        }

        /// <summary>Forgets the room and leaves its scenes; with an epoch only when nothing happened since.</summary>
        private bool Release(int? epoch)
        {
            RealtimeSubscription host, guest;
            lock (_gate)
            {
                if (epoch.HasValue && epoch.Value != _epoch) return false;
                _epoch++;
                host = _hostScene;
                guest = _guestScene;
                _hostScene = null;
                _guestScene = null;
                _joined = false;
                _host = Guid.Empty;
                _seats = new HashSet<Guid>();
                _heardMs.Clear();
                _silent.Clear();
                _unseatedMs.Clear();
            }
            _timer.Stop();
            GiveBack(host);
            GiveBack(guest);
            return true;
        }

        private static void GiveBack(RealtimeSubscription scene)
        {
            scene?.LeaveAsync().ContinueWith(task => { var ignored = task.Exception; }, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously);
        }

        private static bool IsLive(RealtimeSubscription scene) => scene != null && scene.State == RealtimeSubscriptionState.Live && scene.Owner.State == RealtimeConnectionState.Ready;

        // ------------------------------------------------------------------ receiving

        private void OnSceneState(RealtimeSubscription scene, RealtimeSubscriptionState state)
        {
            int epoch;
            lock (_gate)
            {
                if (!_joined || (!ReferenceEquals(scene, _hostScene) && !ReferenceEquals(scene, _guestScene))) return;
                epoch = _epoch;
                // The connection is back: nobody could be heard meanwhile, so everybody starts over.
                if (state == RealtimeSubscriptionState.Live) RestartTimersLocked();
            }
            if (state != RealtimeSubscriptionState.Stale) return;
            var reason = scene.LastError ?? new OpenPlayException(ErrorKind.Realtime, null, 0, "scene_lost", "relay.room");
            if (Release(epoch)) RaiseEach(RoomLost, reason);
        }

        private void OnSnapshot(RealtimeSubscription scene, ModuleSnapshot snapshot)
        {
            // Runs on the event context already, so the events of this class are raised right here and keep the order of the texts.
            if (!snapshot.Payload.TryGetProperty("body", out var value) || value.Kind != JsonKind.String) return;
            var body = value.GetString();
            if (body.Length == 0) return;
            var sender = snapshot.ResourceId;
            bool fromHostScene;
            var unseated = false;
            lock (_gate)
            {
                fromHostScene = ReferenceEquals(scene, _hostScene);
                if (!fromHostScene && !ReferenceEquals(scene, _guestScene)) return;
                if (sender == _session.State.PlayerId) return;
                if (fromHostScene && sender != _host) return;
                if (!fromHostScene && !_seats.Contains(sender))
                {
                    if (!ReportUnseatedLocked(sender)) return;
                    unseated = true;
                }
                else
                {
                    _heardMs[sender] = _scheduler.NowMs;
                    _silent.Remove(sender);
                }
            }
            if (unseated) RaiseEach(UnseatedInput, sender);
            else if (fromHostScene) RaiseEach(HostState, body);
            else RaiseEach(GuestInput, sender, body);
        }

        private bool ReportUnseatedLocked(Guid sender)
        {
            var now = _scheduler.NowMs;
            if (_unseatedMs.TryGetValue(sender, out var last) && now - last < UnseatedReportIntervalMs) return false;
            if (_unseatedMs.Count >= MaxUnseatedSenders) _unseatedMs.Clear();
            _unseatedMs[sender] = now;
            return true;
        }

        private static void RaiseEach<T>(Action<T> listeners, T value)
        {
            if (listeners == null) return;
            foreach (var one in listeners.GetInvocationList()) MatchEvents.Safe(() => ((Action<T>)one)(value));
        }

        private static void RaiseEach<T1, T2>(Action<T1, T2> listeners, T1 first, T2 second)
        {
            if (listeners == null) return;
            foreach (var one in listeners.GetInvocationList()) MatchEvents.Safe(() => ((Action<T1, T2>)one)(first, second));
        }

        // ------------------------------------------------------------------ silence

        private void RestartTimersLocked()
        {
            var now = _scheduler.NowMs;
            foreach (var id in _seats)
            {
                if (!_silent.Contains(id)) _heardMs[id] = now;
            }
        }

        private void CheckSilence()
        {
            var joined = IsJoined;
            var silent = new List<Guid>();
            lock (_gate)
            {
                if (!_joined) return;
                var now = _scheduler.NowMs;
                // While the own connection is down nobody can be blamed. A check that comes far too late means that this device slept (a paused game, a hidden browser tab):
                // the texts of the others are still waiting to be read.
                if (!joined || now - _checkAtMs > LatenessMs) RestartTimersLocked();
                foreach (var id in WatchedLocked())
                {
                    if (_silent.Contains(id) || !_heardMs.TryGetValue(id, out var heard) || now - heard < SilenceMs) continue;
                    _silent.Add(id);
                    silent.Add(id);
                }
            }
            PlanCheck();
            foreach (var id in silent) _events.Raise(PeerSilent, id);
        }

        /// <summary>Plans the next look for the moment the next player can become silent, but at least one every second.</summary>
        private void PlanCheck()
        {
            long delay = CheckIntervalMs;
            lock (_gate)
            {
                if (!_joined) return;
                var now = _scheduler.NowMs;
                foreach (var id in WatchedLocked())
                {
                    if (!_silent.Contains(id) && _heardMs.TryGetValue(id, out var heard)) delay = Math.Min(delay, Math.Max(1, heard + SilenceMs - now));
                }
                _checkAtMs = now + delay;
            }
            _timer.In(delay);
        }

        /// <summary>Whose silence matters: every guest to the host, only the host to a guest.</summary>
        private List<Guid> WatchedLocked()
        {
            var watched = new List<Guid>();
            var self = _session.State.PlayerId;
            if (self != _host)
            {
                watched.Add(_host);
                return watched;
            }
            foreach (var id in _seats)
            {
                if (id != self) watched.Add(id);
            }
            return watched;
        }
    }
}
