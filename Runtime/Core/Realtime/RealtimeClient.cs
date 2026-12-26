using System;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Diagnostics;
using OpenPlay.Http;
using OpenPlay.Json;
using OpenPlay.Net;
using OpenPlay.Plugins;
using OpenPlay.Session;
using OpenPlay.Support;
using OpenPlay.Transport;

namespace OpenPlay.Realtime
{
    /// <summary>
    /// Realtime (WebSocket) bağlantısının yaşam döngüsü: bilet, upgrade, <c>Authenticate</c>, yeniden bağlanma, kalp atışı ve AFK kapanışı
    /// (.5 ilk yarı).
    ///
    /// <para><b>Neden yazıldı:</b> oyun tek bir nesneyle (<see cref="ConnectAsync"/>) kimlik doğrulanmış bir soket alır; bilet alma
    /// (yerel kipte <c>Authorization: Bearer</c> + <c>x-crx-env</c> + sabit <c>Origin</c>, çerez ve CSRF YOK; <c>CookieMode.Browser</c>'da <c>Authorization</c>/<c>Origin</c>/çerez YOK, CSRF şeridinden <c>x-csrf-token</c> VAR), <c>Authenticate</c> zaman aşımı, protokol
    /// ihlalinde 4002 ile kapatma, kopmada artan gecikmeli yeniden bağlanma ve sunucu AFK kesmesinde (4100) park etme burada çözülür.
    /// Bütün beklemeler <see cref="IScheduler"/> üzerindedir (<c>Task.Delay</c> yok); olaylar <see cref="OpenPlayOptions.EventContext"/> üzerinde tetiklenir.</para>
    ///
    /// <para><b>Sözleşme:</b> bilet, durum nesnelerine, hatalara ve <c>ToString()</c>'e girmez; soketin geç geri çağrıları (kapsam çitlendikten ya da
    /// yeni soket açıldıktan sonra gelenler) hiçbir durumu değiştirmez; <c>1002</c>/<c>1011</c> ile kapatılmaz (tarayıcı uyumu için 4002/4011);
    /// oturum kapsamı (oyuncu) değişirse bağlantı <c>4001</c> ile kapatılır ve bekleyen işler <see cref="ErrorKind.ScopeChanged"/> alır.</para>
    /// </summary>
    public sealed partial class RealtimeClient : IAsyncDisposable
    {
        /// <summary>Sunucunun AFK kesmesinin WebSocket kapanış kodu (Rust <c>RealtimeCloseReason::IdleTimeout::code</c>).</summary>
        public const int IdleCloseCode = 4100;

        /// <summary>Sunucunun AFK kesmesinin kapanış nedeni; kodla BİRLİKTE eşlenir.</summary>
        public const string IdleCloseReason = "idle_timeout";

        internal const string SubProtocol = "openplay.realtime.v1";
        private const string OpTicket = "realtime.ticket";
        private const string OpConnect = "realtime.connect";
        private const string OpSocket = "realtime.socket";
        private const int CloseHandshakeMs = 2000;

        /// <summary>Bir <c>Ping</c>'ten sonra bu sürede hiçbir çerçeve gelmezse hat ölü sayılır.</summary>
        internal const int PongDeadlineMs = 10000;

        /// <summary>Süre dolumu bundan daha geç fark edildiyse uygulama uykudaydı: hat hakkında bir şey söylemez, yeniden sorulur.</summary>
        private const int PongLatenessMs = 250;

        private const string HeartbeatTimeoutReason = "heartbeat_timeout";

        private sealed class Link
        {
            internal Link(IRealtimeSocket socket)
            {
                Socket = socket;
            }

            internal IRealtimeSocket Socket { get; }

            internal CancellationTokenSource Cts { get; } = new CancellationTokenSource();

            internal AsyncLock SendLock { get; } = new AsyncLock();

            internal bool Dead { get; set; }

            internal bool Authenticated { get; set; }

            internal bool CloseReported { get; set; }
        }

        private readonly object _gate = new object();
        private readonly OpenPlayOptions _options;
        private readonly RealtimeOptions _rt;
        private readonly PlayerSession _session;
        private readonly IScheduler _scheduler;
        private readonly IRandomSource _random;
        private readonly FrameCodec _frames;
        private readonly IJsonCodec _codec;
        private readonly SynchronizationContext _events;
        private readonly RealtimeConnection _connection;
        private readonly string _wsUrl;
        private readonly string _origin;
        private RealtimeConnectionState _state = RealtimeConnectionState.Idle;
        private RealtimeCloseInfo _lastClose;
        private OpenPlayException _lastError;
        private Link _link;
        private Guid _scopePlayer;
        private bool _disposed;
        private bool _connectedOnce;
        private int _reconnectAttempt;
        private long? _sessionEpoch;
        private Task<RealtimeConnection> _connectFlight;
        private TaskCompletionSource<bool> _authSource;
        private IDisposable _authTimer;
        private IDisposable _heartbeatTimer;
        private IDisposable _pongTimer;
        private IDisposable _reconnectTimer;
        private readonly DiagnosticHub _diagnostics;
        private readonly bool _pongDeadline;
        private string _pingNonce;
        private long _pingSentMs;
        private int _ignoredFrames;

        internal RealtimeClient(OpenPlayOptions options, PlayerSession session, IScheduler scheduler, IRandomSource random, IJsonCodec codec, SynchronizationContext events, DiagnosticHub diagnostics = null)
        {
            _options = Guard.NotNull(options, nameof(options));
            _session = Guard.NotNull(session, nameof(session));
            _scheduler = Guard.NotNull(scheduler, nameof(scheduler));
            _random = Guard.NotNull(random, nameof(random));
            _codec = Guard.NotNull(codec, nameof(codec));
            _events = events;
            _diagnostics = diagnostics ?? DiagnosticHub.Silent;
            LinkMeter = new LinkMeter(() => _scheduler.NowMs);
            // Gizli tarayıcı sekmesinde gelen çerçeveler kare olmadığı için işlenmeden bekler ama ana makine zamanlayıcıları sürer: orada sessizlik hattın öldüğünü göstermez.
            _pongDeadline = Guard.NotNull(options.Transport, nameof(options.Transport)).CookieMode != CookieMode.Browser;
            _rt = options.Realtime ?? new RealtimeOptions();
            _frames = new FrameCodec(codec);
            var root = options.BaseUrl.GetLeftPart(UriPartial.Path).TrimEnd('/');
            _wsUrl = (root.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ? "wss://" + root.Substring(8) : "ws://" + root.Substring(7)) + "/v1/realtime/ws";
            _origin = options.ResolveNativeOrigin();
            _connection = new RealtimeConnection(this);
            _session.StateChanged += OnSessionState;
        }

        /// <summary>Bağlantı fazı değiştiğinde tetiklenir (<see cref="OpenPlayOptions.EventContext"/> üzerinde; dinleyici istisnası yutulur).</summary>
        public event Action<RealtimeConnectionState> StateChanged;

        /// <summary>Şu anki bağlantı fazı.</summary>
        public RealtimeConnectionState State
        {
            get { lock (_gate) return _state; }
        }

        /// <summary>Son soket kapanışının güvenli özeti; hiç kapanmadıysa <c>null</c>.</summary>
        public RealtimeCloseInfo LastClose
        {
            get { lock (_gate) return _lastClose; }
        }

        /// <summary>
        /// Bağlantı kurulamadıysa ya da kimlik/protokol reddiyle düştüyse son hata (ham soket, bilet ve iç istisna içermez); AFK kapanışı ve başarılı
        /// bağlantıda <c>null</c>.
        /// </summary>
        public OpenPlayException LastError
        {
            get { lock (_gate) return _lastError; }
        }

        /// <summary>
        /// How good the line between the game and Open Play is: round trip, variation and traffic. The client feeds it with each acknowledged input and each
        /// answered ping; the round trips start again with each new connection.
        /// </summary>
        public LinkMeter LinkMeter { get; }

        /// <summary>Zaman kaynağı.</summary>
        internal IScheduler Scheduler => _scheduler;

        /// <summary>Geçerli ve geçmişi atılmış protokol-eylemsiz çerçeve sayısı (<c>CommandResult</c>, <c>DurableRecovery</c>, <c>DurableEvent</c>).</summary>
        internal int IgnoredFrames => Volatile.Read(ref _ignoredFrames);

        /// <summary>Abonelik durumunun korunduğu kilit (<see cref="RealtimeSubscription"/> okuyucuları kullanır).</summary>
        internal object SyncRoot => _gate;

        /// <summary>Sunucunun <c>Ready</c> ile bildirdiği yazar dönemi (<c>sessionEpoch</c>); bağlı değilse <c>null</c>.</summary>
        internal long? SessionEpoch
        {
            get { lock (_gate) return _sessionEpoch; }
        }

        /// <summary>
        /// Sunucunun AFK kesmesi olup olmadığını söyler: uzak uç soketi 4100 / <c>idle_timeout</c> ile kapattıysa <c>true</c> (yerel kapanış sayılmaz).
        /// </summary>
        /// <param name="info"><see cref="LastClose"/> ya da <see cref="RealtimeOptions.OnIdleClose"/>'a verilen özet.</param>
        /// <returns>Kod ve neden birlikte eşleşiyorsa <c>true</c>.</returns>
        public static bool IsIdleClose(RealtimeCloseInfo info)
        {
            return info != null && !info.Local && info.Code == IdleCloseCode && info.Reason == IdleCloseReason;
        }

        /// <summary>
        /// Kimlik doğrulanmış soketi döndürür; hazırsa aynı bağlantıyı, sürüyorsa süren çabayı paylaşır. <see cref="RealtimeConnectionState.IdleClosed"/>'tan
        /// çağrılırsa taze bilet alıp abonelikleri sürdürür.
        /// </summary>
        /// <param name="cancellationToken">Çağıranın bekleme iptali (süren bağlantı çabasını durdurmaz).</param>
        /// <returns>Kimlik doğrulanmış bağlantı.</returns>
        /// <exception cref="OpenPlayException">
        /// <see cref="ErrorKind.Auth"/> (oturum yok, bilet 401/403, <c>Ready</c> başka oyuncuya ait); <see cref="ErrorKind.UpgradeRequired"/> (426, protokol uyuşmazlığı);
        /// <see cref="ErrorKind.Http"/> (ör. 404 <c>module_disabled</c>); <see cref="ErrorKind.Network"/>/<see cref="ErrorKind.Timeout"/>/<see cref="ErrorKind.Realtime"/>;
        /// <see cref="ErrorKind.Cancelled"/>, <see cref="ErrorKind.ScopeChanged"/>, <see cref="ErrorKind.Disposed"/>.
        /// </exception>
        public Task<RealtimeConnection> ConnectAsync(CancellationToken cancellationToken = default)
        {
            Task<RealtimeConnection> flight;
            TaskCompletionSource<RealtimeConnection> start = null;
            Guid scope = Guid.Empty;
            lock (_gate)
            {
                if (_disposed) return Task.FromException<RealtimeConnection>(new OpenPlayException(ErrorKind.Disposed, null, 0, null, OpConnect));
                if (_connectFlight != null)
                {
                    flight = _connectFlight;
                }
                else if (_link != null && _link.Authenticated && !_link.Dead)
                {
                    return Task.FromResult(_connection);
                }
                else
                {
                    var current = _session.State;
                    if (current.Status != SessionStatus.Authenticated || !current.PlayerId.HasValue)
                    {
                        return Task.FromException<RealtimeConnection>(new OpenPlayException(ErrorKind.Auth, null, 0, null, OpConnect));
                    }
                    scope = current.PlayerId.Value;
                    _scopePlayer = scope;
                    CancelReconnectTimerLocked();
                    start = new TaskCompletionSource<RealtimeConnection>(TaskCreationOptions.RunContinuationsAsynchronously);
                    _connectFlight = start.Task;
                    flight = start.Task;
                }
            }
            if (start != null) _ = RunConnectAsync(start, scope);
            return WithCancellation(flight, cancellationToken);
        }

        /// <summary>Bağlantıyı, zamanlayıcıları ve bekleyen işleri kapatır (<see cref="ErrorKind.Disposed"/>); ikinci çağrı zararsızdır.</summary>
        /// <returns>Tamamlanmış görev.</returns>
        public ValueTask DisposeAsync()
        {
            Link link;
            lock (_gate)
            {
                if (_disposed) return default;
                _disposed = true;
                ClearTimersLocked();
                FailAuthLocked(new OpenPlayException(ErrorKind.Disposed, null, 0, null, OpConnect));
                var error = new OpenPlayException(ErrorKind.Disposed, null, 0, null, OpConnect);
                RejectPendingLocked(error, error);
                StaleAllSubscriptionsLocked(error);
                link = DetachLinkLocked();
                _sessionEpoch = null;
                SetStateLocked(RealtimeConnectionState.Closed);
            }
            _session.StateChanged -= OnSessionState;
            if (link != null) CloseLink(link, 1000, "disposed");
            return default;
        }

        /// <summary>
        /// Oturum kapsamı değişince (çıkış, ban, başka oyuncu) bağlantıyı 4001 ile kapatır, bekleyen işleri <see cref="ErrorKind.ScopeChanged"/> ile bitirir ve
        /// <see cref="RealtimeConnectionState.Idle"/>'a döner. Eski soketin geç geri çağrıları artık hiçbir durumu değiştirmez.
        /// </summary>
        internal void Invalidate()
        {
            Link link;
            lock (_gate)
            {
                if (_disposed) return;
                ClearTimersLocked();
                var scope = new OpenPlayException(ErrorKind.ScopeChanged, null, 0, null, OpConnect);
                FailAuthLocked(scope);
                RejectPendingLocked(scope, scope);
                StaleAllSubscriptionsLocked(scope);
                link = DetachLinkLocked();
                _sessionEpoch = null;
                _scopePlayer = Guid.Empty;
                _connectedOnce = false;
                _reconnectAttempt = 0;
                _lastError = null;
                SetStateLocked(RealtimeConnectionState.Idle);
            }
            if (link != null) CloseLink(link, 4001, "scope changed");
        }

        // ------------------------------------------------------------------ bağlanma

        private async Task RunConnectAsync(TaskCompletionSource<RealtimeConnection> source, Guid scope)
        {
            RealtimeConnection result = null;
            Exception failure = null;
            try
            {
                result = await ConnectOnceAsync(scope);
            }
            catch (Exception error)
            {
                failure = error;
            }
            lock (_gate)
            {
                if (ReferenceEquals(_connectFlight, source.Task)) _connectFlight = null;
            }
            if (failure != null) source.TrySetException(failure);
            else source.TrySetResult(result);
        }

        private async Task<RealtimeConnection> ConnectOnceAsync(Guid scope)
        {
            Link link = null;
            try
            {
                lock (_gate) SetStateLocked(RealtimeConnectionState.Ticketing);
                var ticket = await IssueTicketAsync(scope);
                lock (_gate) AssertScopeLocked(scope);
                lock (_gate) SetStateLocked(RealtimeConnectionState.Connecting);
                var socket = CreateSocket();
                link = new Link(socket);
                TaskCompletionSource<bool> authSource;
                lock (_gate)
                {
                    AssertScopeLocked(scope);
                    _link = link;
                    authSource = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    _authSource = authSource;
                }
                await socket.ConnectAsync(new RealtimeConnectRequest(_wsUrl, _origin, SubProtocol), link.Cts.Token);
                lock (_gate)
                {
                    AssertScopeLocked(scope);
                    if (!Current(link)) throw new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_socket_closed", OpConnect);
                    SetStateLocked(RealtimeConnectionState.Authenticating);
                    var captured = link;
                    _authTimer = _scheduler.Schedule(TimeSpan.FromMilliseconds(_rt.AuthTimeoutMs), () => OnAuthTimeout(captured));
                }
                _ = ReceiveLoopAsync(link);
                await SendFrameAsync(link, ClientFrameKind.Authenticate, _frames.EncodeAuthenticate(ticket.Reveal()));
                await authSource.Task;
                lock (_gate)
                {
                    AssertScopeLocked(scope);
                    if (!Current(link)) throw new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_socket_closed", OpConnect);
                    ClearAuthTimerLocked();
                    _authSource = null;
                    link.Authenticated = true;
                    _connectedOnce = true;
                    _reconnectAttempt = 0;
                    _lastError = null;
                    LinkMeter.Reset();
                    SetStateLocked(RealtimeConnectionState.Ready);
                    ArmHeartbeatLocked(link);
                }
                RecoverSubscriptions();
                return _connection;
            }
            catch (Exception raw)
            {
                var safe = Normalize(raw, OpConnect);
                Link toClose = null;
                lock (_gate)
                {
                    ClearAuthTimerLocked();
                    _authSource = null;
                    if (link != null && ReferenceEquals(_link, link)) toClose = DetachLinkLocked();
                    else if (link != null) toClose = link;
                    if (_disposed) throw safe.Kind == ErrorKind.Disposed ? safe : new OpenPlayException(ErrorKind.Disposed, null, 0, null, OpConnect);
                    if (_scopePlayer != scope) throw safe.Kind == ErrorKind.ScopeChanged ? safe : new OpenPlayException(ErrorKind.ScopeChanged, null, 0, null, OpConnect);
                    if (safe.Kind == ErrorKind.Auth || safe.Kind == ErrorKind.UpgradeRequired)
                    {
                        _lastError = safe;
                        SetStateLocked(RealtimeConnectionState.Idle);
                    }
                    else if (safe.Kind == ErrorKind.Cancelled)
                    {
                        SetStateLocked(RealtimeConnectionState.Idle);
                    }
                    else
                    {
                        _lastError = safe;
                        if (_connectedOnce) ScheduleReconnectLocked();
                        else SetStateLocked(RealtimeConnectionState.Idle);
                    }
                }
                if (toClose != null) CloseLink(toClose, 1000, "connect failed");
                throw safe;
            }
        }

        private IRealtimeSocket CreateSocket()
        {
            var socket = _options.Transport.CreateSocket();
#if UNITY_EDITOR || DEVELOPMENT_BUILD || OPENPLAY_SIMULATED_LINK
            var link = _rt.SimulateLink;
            if (link != null)
            {
                var bytes = new byte[8];
                if (link.Seed.HasValue) bytes = BitConverter.GetBytes(link.Seed.Value);
                else _random.Fill(bytes);
                socket = new SimulatedRealtimeSocket(socket, link, _scheduler, BitConverter.ToUInt64(bytes, 0));
            }
#endif
            return socket;
        }

        private async Task<RealtimeTicket> IssueTicketAsync(Guid scope)
        {
            var spec = RequestSpec.Post("/v1/realtime/tickets", _codec.Object(new System.Collections.Generic.KeyValuePair<string, JsonValue>[0]), OpTicket);
            var browser = _options.Transport.CookieMode == CookieMode.Browser;
            // Tarayıcı kipinde Origin'i tarayıcı koyar (SDK yazmaz) ve ticket POST'u CSRF şeridinden geçer (spec F3); yerelde sabit Origin + Bearer, CSRF yok.
            if (!browser) spec.Origin = _origin;
            spec.Timeout = TimeSpan.FromMilliseconds(_rt.AuthTimeoutMs);
            HttpResult result;
            try
            {
                result = browser
                    ? await _session.SendAuthorizedMutationOnceAsync(spec, CancellationToken.None)
                    : await _session.SendAuthorizedOnceAsync(spec, CancellationToken.None);
            }
            catch (OpenPlayException)
            {
                throw;
            }
            var ticket = result.HasBody && result.Body.Kind == JsonKind.Object && result.Body.TryGetProperty("ticket", out var value) && value.Kind == JsonKind.String
                ? value.GetString()
                : null;
            if (!PluginPaths.IsSafeToken(ticket, 4096)) throw new OpenPlayException(ErrorKind.Contract, result.Status, 1, "realtime_ticket_invalid", OpTicket);
            return new RealtimeTicket(ticket);
        }

        private void OnAuthTimeout(Link link)
        {
            lock (_gate)
            {
                if (!Current(link) || link.Authenticated) return;
                FailAuthLocked(new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_authenticate_timeout", OpConnect));
            }
        }

        // ------------------------------------------------------------------ alım döngüsü ve çerçeveler

        private async Task ReceiveLoopAsync(Link link)
        {
            try
            {
                while (true)
                {
                    SocketMessage message;
                    try
                    {
                        message = await link.Socket.ReceiveAsync(link.Cts.Token);
                    }
                    catch (OperationCanceledException)
                    {
                        return;
                    }
                    lock (_gate)
                    {
                        if (!Current(link)) return;
                        ClearPongDeadlineLocked(); // her gelen çerçeve yaşam belirtisidir
                    }
                    if (message.Kind == SocketMessageKind.Closed)
                    {
                        OnClosed(link, message);
                        return;
                    }
                    try
                    {
                        var bytes = Encoding.UTF8.GetByteCount(message.Text ?? string.Empty);
                        LinkMeter.CountReceived(bytes);
                        ServerFrame frame;
                        try
                        {
                            frame = _frames.DecodeServerFrame(message.Text);
                        }
                        catch (Exception)
                        {
                            _diagnostics.FrameReceived(null, bytes);
                            throw;
                        }
                        if (_diagnostics.Enabled) _diagnostics.FrameReceived(FrameEnums.ToWire(frame.Kind), bytes);
                        DispatchFrame(link, frame);
                    }
                    catch (Exception error)
                    {
                        ProtocolFailure(link, Normalize(error, OpSocket));
                        return;
                    }
                }
            }
            catch (OpenPlayException error)
            {
                if (error.Kind == ErrorKind.Cancelled) return;
                if (error.Kind == ErrorKind.Realtime) ProtocolFailure(link, error);
                else TransportFailure(link, error, 4011, "socket error");
            }
            catch (Exception)
            {
                TransportFailure(link, new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_socket_error", OpSocket), 4011, "socket error");
            }
        }

        private void DispatchFrame(Link link, ServerFrame frame)
        {
            switch (frame.Kind)
            {
                case ServerFrameKind.Ready: HandleReady(link, (ReadyFrame)frame); return;
                case ServerFrameKind.Pong: HandlePong(link, (PongFrame)frame); return;
                case ServerFrameKind.Error: HandleError(link, (ErrorFrame)frame); return;
                case ServerFrameKind.DurableRecovery:
                    Interlocked.Increment(ref _ignoredFrames);
                    HandleDurableRecovery(link, (DurableRecoveryFrame)frame);
                    return;
                case ServerFrameKind.CommandResult:
                case ServerFrameKind.DurableEvent:
                    // Geçerli ama bu kesimde eylemsiz (S2b/TD-863): protokol hatası değil, sayaçla yok sayılır.
                    Interlocked.Increment(ref _ignoredFrames);
                    return;
                default:
                    HandleSubscriptionFrame(link, frame);
                    return;
            }
        }

        private void HandleReady(Link link, ReadyFrame ready)
        {
            lock (_gate)
            {
                if (!Current(link)) return;
                if (link.Authenticated || _authSource == null) throw new OpenPlayException(ErrorKind.Contract, null, 0, "realtime_ready_unexpected", OpSocket);
                if (ready.ProtocolVersion != FrameCodec.ProtocolVersion) throw new OpenPlayException(ErrorKind.UpgradeRequired, null, 0, "realtime_protocol_version", OpSocket);
                var state = _session.State;
                if (state.PlayerId != ready.PlayerId) throw new OpenPlayException(ErrorKind.Auth, null, 0, "realtime_player_mismatch", OpSocket);
                var previous = _sessionEpoch;
                _sessionEpoch = ready.SessionEpoch;
                if (previous.HasValue && previous.Value != ready.SessionEpoch) FencePendingInputsLocked();
                _authSource.TrySetResult(true);
            }
        }

        private void HandlePong(Link link, PongFrame pong)
        {
            lock (_gate)
            {
                if (!Current(link) || !link.Authenticated) return;
                if (_pingNonce != null && string.Equals(pong.Nonce, _pingNonce, StringComparison.Ordinal))
                {
                    _pingNonce = null;
                    LinkMeter.Sample(_scheduler.NowMs - _pingSentMs);
                }
                ArmHeartbeatLocked(link);
            }
        }

        private void HandleError(Link link, ErrorFrame frame)
        {
            var error = ErrorForCode(frame.Code, frame.RequestId.HasValue ? "realtime" : null);
            Link toClose = null;
            int closeCode = 0;
            string closeReason = null;
            lock (_gate)
            {
                if (!Current(link)) return;
                var outcome = HandleCorrelatedErrorLocked(frame, error);
                switch (frame.Code)
                {
                    case RealtimeErrorCode.AuthenticationFailed:
                        _lastError = error;
                        FailAuthLocked(error);
                        RejectPendingLocked(error, error);
                        if (link.Authenticated)
                        {
                            toClose = DetachLinkLocked();
                            ClearTimersLocked();
                            SetStateLocked(RealtimeConnectionState.Idle);
                        }
                        closeCode = 4001;
                        closeReason = "authentication failed";
                        break;
                    case RealtimeErrorCode.UnsupportedProtocol:
                        _lastError = error;
                        FailAuthLocked(error);
                        RejectPendingLocked(error, error);
                        if (link.Authenticated)
                        {
                            toClose = DetachLinkLocked();
                            ClearTimersLocked();
                            SetStateLocked(RealtimeConnectionState.Idle);
                        }
                        closeCode = 4002;
                        closeReason = "unsupported protocol";
                        break;
                    case RealtimeErrorCode.PayloadTooLarge:
                    case RealtimeErrorCode.CapacityExceeded:
                        _lastError = new OpenPlayException(ErrorKind.Backpressure, null, 0, null, "realtime");
                        break;
                    case RealtimeErrorCode.ResyncRequired:
                        HandleResyncErrorLocked(frame, outcome);
                        break;
                }
            }
            if (frame.Code == RealtimeErrorCode.AuthenticationFailed) _session.ReportRealtimeAuthFailure();
            if (toClose != null) CloseLink(toClose, closeCode, closeReason);
        }

        private void OnClosed(Link link, SocketMessage message)
        {
            RealtimeCloseInfo info;
            lock (_gate)
            {
                if (!Current(link)) return;
                info = new RealtimeCloseInfo(message.CloseCode, message.CloseReason, false);
                _lastClose = info;
                link.CloseReported = true;
                _diagnostics.Closed(message.CloseCode, message.CloseReason);
                link.Dead = true;
                if (ReferenceEquals(_link, link)) _link = null;
                ClearLivenessLocked();
                try { link.Cts.Cancel(); } catch (ObjectDisposedException) { }
                if (!link.Authenticated)
                {
                    FailAuthLocked(new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_socket_closed", OpSocket));
                    return;
                }
                _sessionEpoch = null;
                RejectPendingLocked(new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_socket_closed", "realtime.join"), UnknownInputOutcome());
                MarkSubscriptionsRecoveringLocked();
                var idle = _connectedOnce && _rt.OnIdleClose != null && IsIdleClose(info);
                if (idle)
                {
                    _reconnectAttempt = 0;
                    _lastError = null;
                    SetStateLocked(RealtimeConnectionState.IdleClosed);
                    Post(() => _rt.OnIdleClose(info));
                    return;
                }
                _lastError = new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_socket_closed", OpSocket);
                if (_connectedOnce) ScheduleReconnectLocked();
                else SetStateLocked(RealtimeConnectionState.Idle);
            }
        }

        private void TransportFailure(Link link, OpenPlayException error, int closeCode, string reason)
        {
            lock (_gate)
            {
                if (!Current(link)) return;
                if (!link.Authenticated)
                {
                    FailAuthLocked(error);
                    return;
                }
                _lastClose = new RealtimeCloseInfo(closeCode, reason, true);
                _lastError = error;
                _sessionEpoch = null;
                RejectPendingLocked(error, UnknownInputOutcome());
                MarkSubscriptionsRecoveringLocked();
                DetachLinkLocked();
                ClearLivenessLocked();
                if (_connectedOnce) ScheduleReconnectLocked();
                else SetStateLocked(RealtimeConnectionState.Idle);
            }
            CloseLink(link, closeCode, reason);
        }

        private void ProtocolFailure(Link link, OpenPlayException error)
        {
            var failure = error.Kind == ErrorKind.UpgradeRequired || error.Kind == ErrorKind.Auth
                ? error
                : new OpenPlayException(ErrorKind.UpgradeRequired, error.Status, error.Attempts, "realtime_protocol", "realtime.protocol");
            lock (_gate)
            {
                if (!Current(link)) return;
                _lastClose = new RealtimeCloseInfo(4002, "protocol", true);
                _lastError = failure;
                FailAuthLocked(failure);
                RejectPendingLocked(failure, failure);
                StaleAllSubscriptionsLocked(failure);
                DetachLinkLocked();
                ClearTimersLocked();
                _sessionEpoch = null;
                SetStateLocked(RealtimeConnectionState.Idle);
            }
            CloseLink(link, 4002, "protocol");
        }

        // ------------------------------------------------------------------ kalp atışı ve yeniden bağlanma

        private void ArmHeartbeatLocked(Link link)
        {
            ClearHeartbeatLocked();
            _heartbeatTimer = _scheduler.Schedule(TimeSpan.FromMilliseconds(_rt.HeartbeatMs), () => OnHeartbeat(link));
        }

        private void OnHeartbeat(Link link)
        {
            string wire;
            lock (_gate)
            {
                if (!Current(link) || !link.Authenticated) return;
                _heartbeatTimer = null; // tetiklendi; ping gönderimi bitince yeniden kurulur
                _pingNonce = PluginPaths.NewUuid(_random);
                _pingSentMs = _scheduler.NowMs;
                wire = _frames.EncodePing(_pingNonce);
                // Abonelik ya da bekleyen istek yoksa kaybedilecek bir şey de yoktur; ilk katılmadan sonraki ping süreyi başlatır.
                if (_pongDeadline && _pongTimer == null && HasWorkLocked()) ArmPongDeadlineLocked(link);
            }
            _ = SendPingAsync(link, wire);
        }

        private void ArmPongDeadlineLocked(Link link)
        {
            var dueMs = _scheduler.NowMs + PongDeadlineMs;
            _pongTimer = _scheduler.Schedule(TimeSpan.FromMilliseconds(PongDeadlineMs), () => OnPongDeadline(link, dueMs));
        }

        /// <summary>
        /// Ping'e süresinde hiçbir çerçeve gelmedi: hat ölüdür (kopan TCP hattı kendini bildirmez). Süre dolumu çok geç işlendiyse uygulama uykudaydı ve gelen
        /// çerçeveler henüz okunmamış olabilir; o durumda kapatmak yerine yeniden ping atılır.
        /// </summary>
        private void OnPongDeadline(Link link, long dueMs)
        {
            bool late;
            lock (_gate)
            {
                if (!Current(link) || !link.Authenticated || _pongTimer == null) return;
                _pongTimer = null;
                late = _scheduler.NowMs - dueMs > PongLatenessMs;
                if (late) ClearHeartbeatLocked();
            }
            if (late) OnHeartbeat(link);
            else TransportFailure(link, new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_heartbeat_timeout", "realtime.heartbeat"), 4011, HeartbeatTimeoutReason);
        }

        private void ClearPongDeadlineLocked()
        {
            if (_pongTimer == null) return;
            _pongTimer.Dispose();
            _pongTimer = null;
        }

        private async Task SendPingAsync(Link link, string wire)
        {
            try
            {
                await SendFrameAsync(link, ClientFrameKind.Ping, wire);
            }
            catch (Exception)
            {
                TransportFailure(link, new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_heartbeat_failed", "realtime.heartbeat"), 4011, "heartbeat");
                return;
            }
            lock (_gate)
            {
                if (Current(link) && link.Authenticated && _heartbeatTimer == null) ArmHeartbeatLocked(link);
            }
        }

        private void ScheduleReconnectLocked()
        {
            if (_disposed) return;
            if (!_rt.AutoReconnect || _reconnectTimer != null || _reconnectAttempt >= _rt.MaxReconnectAttempts)
            {
                if (_reconnectTimer == null) SetStateLocked(RealtimeConnectionState.Idle);
                return;
            }
            _reconnectAttempt++;
            double baseDelay = Math.Min((double)_rt.ReconnectBaseMs * Math.Pow(2, Math.Min(_reconnectAttempt - 1, 5)), RealtimeOptions.MaxReconnectDelayMs);
            var delay = Math.Min(RealtimeOptions.MaxReconnectDelayMs, baseDelay + Math.Floor(baseDelay * NextUnit()));
            _reconnectTimer = _scheduler.Schedule(TimeSpan.FromMilliseconds(delay), OnReconnectDue);
            SetStateLocked(RealtimeConnectionState.Reconnecting);
        }

        private void OnReconnectDue()
        {
            lock (_gate)
            {
                _reconnectTimer = null;
                if (_disposed) return;
                var current = _session.State;
                if (current.Status != SessionStatus.Authenticated || current.PlayerId != _scopePlayer)
                {
                    _lastError = new OpenPlayException(ErrorKind.Auth, null, 0, null, OpConnect);
                    SetStateLocked(RealtimeConnectionState.Idle);
                    return;
                }
            }
            ConnectAsync().ContinueWith(t => { var ignored = t.Exception; }, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously);
        }

        private double NextUnit()
        {
            var bytes = new byte[4];
            _random.Fill(bytes);
            var value = (uint)bytes[0] | ((uint)bytes[1] << 8) | ((uint)bytes[2] << 16) | ((uint)bytes[3] << 24);
            return value / 4294967296.0;
        }

        // ------------------------------------------------------------------ gönderim, kapatma, yardımcılar

        private async Task SendFrameAsync(Link link, ClientFrameKind kind, string text)
        {
            using (await link.SendLock.WaitAsync(link.Cts.Token))
            {
                lock (_gate)
                {
                    if (link.Dead || _disposed) throw new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_send_closed", "realtime.send");
                }
                try
                {
                    await link.Socket.SendTextAsync(text, link.Cts.Token);
                }
                catch (OpenPlayException)
                {
                    throw;
                }
                catch (OperationCanceledException)
                {
                    throw new OpenPlayException(ErrorKind.Cancelled, null, 0, null, "realtime.send");
                }
                catch (Exception)
                {
                    throw new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_send_failed", "realtime.send");
                }
                var bytes = Encoding.UTF8.GetByteCount(text);
                LinkMeter.CountSent(bytes);
                if (_diagnostics.Enabled) _diagnostics.FrameSent(FrameEnums.ToWire(kind), bytes);
            }
        }

        /// <summary>Soketi kapatır: 1002/1011 tarayıcı uyumu için 4002/4011'e çevrilir; el sıkışma zaman aşımı zamanlayıcıdadır.</summary>
        private void CloseLink(Link link, int code, string reason)
        {
            bool report;
            lock (_gate)
            {
                link.Dead = true;
                report = !link.CloseReported;
                link.CloseReported = true;
            }
            _ = CloseQuietlyAsync(link, WireCloseCode(code), reason);
            // After the close has begun: a slow listener must not hold it up.
            if (report) _diagnostics.Closed(WireCloseCode(code), reason);
        }

        private async Task CloseQuietlyAsync(Link link, int code, string reason)
        {
            var timeout = new CancellationTokenSource();
            IDisposable timer = null;
            try
            {
                timer = _scheduler.Schedule(TimeSpan.FromMilliseconds(CloseHandshakeMs), () => { try { timeout.Cancel(); } catch (ObjectDisposedException) { } });
                await link.Socket.CloseAsync(code, reason, timeout.Token);
            }
            catch (Exception)
            {
                // Geç yerel kapanış sınırlı temizliktir.
            }
            finally
            {
                if (timer != null) timer.Dispose();
                try { link.Socket.Abort(); } catch (Exception) { }
                try { link.Cts.Cancel(); } catch (ObjectDisposedException) { }
                timeout.Dispose();
            }
        }

        internal static int WireCloseCode(int code)
        {
            if (code == 1000 || (code >= 3000 && code <= 4999)) return code;
            if (code == 1002) return 4002;
            if (code == 1011) return 4011;
            return 1000;
        }

        private Link DetachLinkLocked()
        {
            var link = _link;
            if (link != null)
            {
                link.Dead = true;
                _link = null;
            }
            return link;
        }

        private bool Current(Link link) => !_disposed && !link.Dead && ReferenceEquals(_link, link);

        private void AssertScopeLocked(Guid scope)
        {
            if (_disposed) throw new OpenPlayException(ErrorKind.Disposed, null, 0, null, OpConnect);
            if (_scopePlayer != scope) throw new OpenPlayException(ErrorKind.ScopeChanged, null, 0, null, OpConnect);
        }

        private void FailAuthLocked(OpenPlayException error)
        {
            var source = _authSource;
            if (source != null) source.TrySetException(error);
        }

        private void ClearAuthTimerLocked()
        {
            if (_authTimer != null)
            {
                _authTimer.Dispose();
                _authTimer = null;
            }
        }

        private void ClearHeartbeatLocked()
        {
            if (_heartbeatTimer != null)
            {
                _heartbeatTimer.Dispose();
                _heartbeatTimer = null;
            }
        }

        private void ClearLivenessLocked()
        {
            ClearHeartbeatLocked();
            ClearPongDeadlineLocked();
            _pingNonce = null;
        }

        private void CancelReconnectTimerLocked()
        {
            if (_reconnectTimer != null)
            {
                _reconnectTimer.Dispose();
                _reconnectTimer = null;
            }
        }

        private void ClearTimersLocked()
        {
            ClearAuthTimerLocked();
            ClearLivenessLocked();
            CancelReconnectTimerLocked();
        }

        private void SetStateLocked(RealtimeConnectionState state)
        {
            if (_state == state) return;
            _diagnostics.State(_state, state);
            _state = state;
            var handler = StateChanged;
            if (handler == null) return;
            foreach (var listener in handler.GetInvocationList())
            {
                var target = (Action<RealtimeConnectionState>)listener;
                Post(() => target(state));
            }
        }

        private void Post(Action action)
        {
            void Safe()
            {
                try { action(); }
                catch (Exception) { /* bir arayüz dinleyicisi bağlantıyı öldüremez */ }
            }
            if (_events != null) _events.Post(_ => Safe(), null);
            else Safe();
        }

        private void OnSessionState(SessionState state)
        {
            switch (state.Status)
            {
                case SessionStatus.SignedOut:
                case SessionStatus.SigningOut:
                case SessionStatus.LogoutUncertain:
                case SessionStatus.Banned:
                case SessionStatus.Disposed:
                    Invalidate();
                    return;
                case SessionStatus.Authenticated:
                    bool moved;
                    lock (_gate) moved = _scopePlayer != Guid.Empty && state.PlayerId != _scopePlayer;
                    if (moved) Invalidate();
                    return;
            }
        }

        private static OpenPlayException UnknownInputOutcome()
        {
            return new OpenPlayException(ErrorKind.UnknownOutcome, null, 0, null, "realtime.input", DeliveryState.Uncertain);
        }

        private static OpenPlayException Normalize(Exception error, string operation)
        {
            if (error is OpenPlayException known) return known;
            if (error is OperationCanceledException) return new OpenPlayException(ErrorKind.Cancelled, null, 0, null, operation);
            return new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_failure", operation);
        }

        private static OpenPlayException ErrorForCode(RealtimeErrorCode code, string operation)
        {
            switch (code)
            {
                case RealtimeErrorCode.AuthenticationFailed:
                case RealtimeErrorCode.PermissionDenied:
                    return new OpenPlayException(ErrorKind.Auth, null, 0, null, operation);
                case RealtimeErrorCode.UnsupportedProtocol:
                    return new OpenPlayException(ErrorKind.UpgradeRequired, null, 0, null, operation);
                case RealtimeErrorCode.PayloadTooLarge:
                    return new OpenPlayException(ErrorKind.Contract, null, 0, null, operation);
                case RealtimeErrorCode.CapacityExceeded:
                    return new OpenPlayException(ErrorKind.Backpressure, null, 0, null, operation);
                default:
                    return new OpenPlayException(ErrorKind.Realtime, null, 0, null, operation);
            }
        }

        private static async Task WithCancellation(Task task, CancellationToken cancellationToken)
        {
            if (!cancellationToken.CanBeCanceled)
            {
                await task;
                return;
            }
            var cancelled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            using (cancellationToken.Register(() => cancelled.TrySetResult(true)))
            {
                var winner = await Task.WhenAny(task, cancelled.Task);
                if (!ReferenceEquals(winner, task))
                {
                    _ = task.ContinueWith(t => { var ignored = t.Exception; }, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously);
                    throw new OpenPlayException(ErrorKind.Cancelled, null, 0, null, OpConnect);
                }
                await task;
            }
        }

        private static async Task<T> WithCancellation<T>(Task<T> task, CancellationToken cancellationToken)
        {
            if (!cancellationToken.CanBeCanceled) return await task;
            var cancelled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            using (cancellationToken.Register(() => cancelled.TrySetResult(true)))
            {
                var winner = await Task.WhenAny(task, cancelled.Task);
                if (!ReferenceEquals(winner, task))
                {
                    _ = task.ContinueWith(t => { var ignored = t.Exception; }, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously);
                    throw new OpenPlayException(ErrorKind.Cancelled, null, 0, null, OpConnect);
                }
                return await task;
            }
        }
    }
}
