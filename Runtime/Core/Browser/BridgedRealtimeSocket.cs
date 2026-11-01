using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Support;
using OpenPlay.Transport;

namespace OpenPlay.Browser
{
    /// <summary>
    /// <see cref="IRealtimeSocket"/>'in tarayıcı köprüsü (<see cref="IWebSocketBridge"/>) üzerindeki uygulaması (SPEC-0198 P39/P40, DESIGN §12.86).
    ///
    /// <para><b>Neden yazıldı:</b> WebGL'de soket JS'dedir; kuyruk, sınır, kapanış ve zaman aşımı mantığı Unity'siz burada yaşar ve
    /// <c>dotnet test</c> ile sınanır. <b>Gizli sekme (TD-873):</b> <see cref="SendTextAsync"/> TAMAMLANMIŞ görev döndürür (JS <c>ws.send</c>
    /// eşzamanlıdır); böylece <c>RealtimeClient</c>'in kalp atışı yolu (zamanlayıcı → ping → gönderim → yeniden kurma) bağlam sıçraması ya da
    /// kare beklemeden eşzamanlı yürür ve yalnız ana makine zamanlayıcısıyla sürer.</para>
    ///
    /// <para><b>Sözleşme:</b> ileti <see cref="IWebSocketBridge.MessageReady"/>'de HEMEN çekilir ve sıraya girer (JS belleği boşalır); tek ileti
    /// ≤ <see cref="MaxMessageBytes"/> (UTF-8); aşımda 1009 ile kapatılır ve <see cref="ErrorKind.Realtime"/> (<c>ws_message_too_large</c>)
    /// fırlatılır; ikili çerçeve ya da boş çekiş <see cref="ErrorKind.Realtime"/> (<c>ws_binary_frame</c>) protokol hatasıdır. Açılmadan kapanış
    /// ya da hata <see cref="ErrorKind.Network"/> (<c>ws_connect_failed</c>) olur. Kapanış hata değil değerdir; alım sırası önce kuyruktaki iletileri,
    /// sonra kapanışı (kalıcı) verir. <see cref="Abort"/> bekleyen alımı 1006 <c>aborted</c> ile çözer; sonrasında köprü olayları yok sayılır. Köprü
    /// paylaşımlıdır: yalnız kendi kimliğinin olayları işlenir, kapanmış kimlikler yeniden kullanılmaz (köprü sözleşmesi). Bir örnek tek bağlantı içindir.
    /// <c>Origin</c> yok sayılır (tarayıcı sayfa <c>Origin</c>'ini kendisi koyar).</para>
    /// </summary>
    public sealed class BridgedRealtimeSocket : IRealtimeSocket
    {
        /// <summary>Tek iletinin üst sınırı (256 KiB, UTF-8).</summary>
        public const int MaxMessageBytes = 256 * 1024;

        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, false);

        private enum Phase
        {
            New,
            Connecting,
            Open,
            Closing,
            Closed,
        }

        private readonly IWebSocketBridge _bridge;
        private readonly IScheduler _scheduler;
        private readonly TimeSpan _closeTimeout;
        private readonly object _gate = new object();
        private readonly Queue<SocketMessage> _incoming = new Queue<SocketMessage>();
        private Phase _phase = Phase.New;
        private int _id;
        private string _subProtocol;
        private TaskCompletionSource<bool> _connect;
        private TaskCompletionSource<bool> _closeDone;
        private TaskCompletionSource<SocketMessage> _waiter;
        private SocketMessage _terminal;
        private OpenPlayException _pendingFailure;
        private bool _subscribed;

        /// <summary>Köprüyü ve zamanlayıcıyı bağlar.</summary>
        /// <param name="bridge">Tarayıcı WebSocket köprüsü; boş olamaz.</param>
        /// <param name="scheduler">Kapanış süre aşımı için zamanlayıcı; boş olamaz.</param>
        /// <param name="closeTimeout">Kapanış el sıkışmasının üst süresi; sıfırdan büyük olmalıdır.</param>
        /// <exception cref="ArgumentNullException">Köprü ya da zamanlayıcı <c>null</c> ise.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="closeTimeout"/> pozitif değilse.</exception>
        public BridgedRealtimeSocket(IWebSocketBridge bridge, IScheduler scheduler, TimeSpan closeTimeout)
        {
            _bridge = bridge ?? throw new ArgumentNullException(nameof(bridge));
            _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
            if (closeTimeout <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(closeTimeout));
            _closeTimeout = closeTimeout;
        }

        /// <summary>Upgrade'i yapar ve köprü <c>Opened</c> bildirene kadar bekler.</summary>
        /// <param name="request">Adres ve alt protokol (<c>Origin</c> yok sayılır).</param>
        /// <param name="cancellationToken">İptal belirteci.</param>
        /// <returns>Bağlantı açılınca tamamlanan görev.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Cancelled"/>, <see cref="ErrorKind.Network"/> (açılmadan kapandı/hata) ya da <see cref="ErrorKind.Realtime"/> (alt protokol uyuşmadı).</exception>
        public async Task ConnectAsync(RealtimeConnectRequest request, CancellationToken cancellationToken)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (cancellationToken.IsCancellationRequested) throw Cancelled("realtime.connect");
            TaskCompletionSource<bool> connect;
            int id;
            lock (_gate)
            {
                if (_phase != Phase.New) throw new InvalidOperationException("Bir BridgedRealtimeSocket tek bağlantı içindir.");
                _phase = Phase.Connecting;
                connect = new TaskCompletionSource<bool>();
                _connect = connect;
                Subscribe();
            }
            id = _bridge.Create(request.Url, request.SubProtocol);
            if (id <= 0)
            {
                Terminate(SocketMessage.FromClose(1006, "abnormal_closure"), false);
                throw NetworkError("ws_connect_failed", "realtime.connect");
            }
            lock (_gate)
            {
                if (_phase != Phase.Connecting)
                {
                    _bridge.Abort(id);
                    throw NetworkError("ws_connect_failed", "realtime.connect");
                }
                _id = id;
            }
            using (cancellationToken.Register(() => connect.TrySetCanceled(cancellationToken)))
            {
                try
                {
                    _bridge.Connect(id);
                    await connect.Task;
                }
                catch (OperationCanceledException)
                {
                    Abort();
                    throw Cancelled("realtime.connect");
                }
            }
            if (!string.Equals(_subProtocol, request.SubProtocol, StringComparison.Ordinal))
            {
                Abort();
                throw new OpenPlayException(ErrorKind.Realtime, null, 0, "ws_subprotocol_mismatch", "realtime.connect");
            }
        }

        /// <summary>Tek bir metin iletisi gönderir; sonuç HER ZAMAN tamamlanmış görevdir (gizli sekme kalp atışının dayanağı).</summary>
        /// <param name="text">İletinin metni.</param>
        /// <param name="cancellationToken">İptal belirteci.</param>
        /// <returns>Tamamlanmış görev; hata olursa tamamlanmış ve hatalı görev (<see cref="ErrorKind.Network"/>, <c>ws_send_failed</c>).</returns>
        public Task SendTextAsync(string text, CancellationToken cancellationToken)
        {
            if (text == null) throw new ArgumentNullException(nameof(text));
            if (cancellationToken.IsCancellationRequested) return Task.FromException(Cancelled("realtime.send"));
            int id;
            lock (_gate)
            {
                if (_phase != Phase.Open) return Task.FromException(NetworkError("ws_send_failed", "realtime.send"));
                id = _id;
            }
            var result = _bridge.Send(id, text);
            return result == 0 ? Task.CompletedTask : Task.FromException(NetworkError("ws_send_failed", "realtime.send"));
        }

        /// <summary>Sıradaki tam metin iletisini ya da kapanış bildirimini bekler.</summary>
        /// <param name="cancellationToken">İptal belirteci.</param>
        /// <returns>Metin iletisi ya da kapanış (kapanış sonrası aynı kapanış tekrar verilir).</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Cancelled"/> ya da <see cref="ErrorKind.Realtime"/> (ikili çerçeve, 256 KiB aşımı; bağlantı kesilir).</exception>
        public Task<SocketMessage> ReceiveAsync(CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested) return Task.FromException<SocketMessage>(Cancelled("realtime.receive"));
            TaskCompletionSource<SocketMessage> waiter;
            lock (_gate)
            {
                if (_incoming.Count > 0) return Task.FromResult(_incoming.Dequeue());
                if (_pendingFailure != null)
                {
                    var failure = _pendingFailure;
                    _pendingFailure = null;
                    return Task.FromException<SocketMessage>(failure);
                }
                if (_terminal != null) return Task.FromResult(_terminal);
                if (_waiter != null) throw new InvalidOperationException("Aynı anda tek ReceiveAsync desteklenir.");
                waiter = new TaskCompletionSource<SocketMessage>();
                _waiter = waiter;
            }
            if (cancellationToken.CanBeCanceled)
            {
                cancellationToken.Register(() =>
                {
                    lock (_gate)
                    {
                        if (ReferenceEquals(_waiter, waiter)) _waiter = null;
                    }
                    waiter.TrySetException(Cancelled("realtime.receive"));
                });
            }
            return waiter.Task;
        }

        /// <summary>Kapanış el sıkışmasını başlatır; köprü <c>Closed</c> bildirince ya da zamanlayıcı süresi dolunca (kesilerek) döner.</summary>
        /// <param name="code">WebSocket kapanış kodu.</param>
        /// <param name="reason">Kapanış nedeni.</param>
        /// <param name="cancellationToken">İptal belirteci.</param>
        /// <returns>Kapanış bitince tamamlanan görev; soket zaten kapalıysa hemen.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Cancelled"/> (çağıran iptal etti).</exception>
        public async Task CloseAsync(int code, string reason, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested) throw Cancelled("realtime.close");
            TaskCompletionSource<bool> done;
            int id;
            lock (_gate)
            {
                if (_phase == Phase.New || _phase == Phase.Closed) return;
                id = _id;
                if (_phase == Phase.Closing)
                {
                    done = _closeDone;
                }
                else
                {
                    done = new TaskCompletionSource<bool>();
                    _closeDone = done;
                    _phase = Phase.Closing;
                    id = _id;
                }
            }
            IDisposable timer = null;
            try
            {
                timer = _scheduler.Schedule(_closeTimeout, () =>
                {
                    Abort();
                    done.TrySetResult(true);
                });
                _bridge.Close(id, code, reason ?? string.Empty);
                using (cancellationToken.Register(() => done.TrySetCanceled(cancellationToken)))
                {
                    await done.Task;
                }
            }
            catch (OperationCanceledException)
            {
                throw Cancelled("realtime.close");
            }
            finally
            {
                if (timer != null) timer.Dispose();
            }
        }

        /// <summary>Bağlantıyı el sıkışmasız keser; bekleyen alım 1006 <c>aborted</c> ile çözülür, sonraki köprü olayları yok sayılır.</summary>
        public void Abort()
        {
            Terminate(SocketMessage.FromClose(1006, "aborted"), true);
        }

        // ------------------------------------------------------------------ köprü olayları

        private void Subscribe()
        {
            if (_subscribed) return;
            _subscribed = true;
            _bridge.Opened += OnOpened;
            _bridge.MessageReady += OnMessageReady;
            _bridge.Closed += OnClosed;
            _bridge.Errored += OnErrored;
        }

        private void Unsubscribe()
        {
            if (!_subscribed) return;
            _subscribed = false;
            _bridge.Opened -= OnOpened;
            _bridge.MessageReady -= OnMessageReady;
            _bridge.Closed -= OnClosed;
            _bridge.Errored -= OnErrored;
        }

        private bool Mine(int id)
        {
            return id > 0 && id == _id && _phase != Phase.Closed;
        }

        private void OnOpened(int id, string subProtocol)
        {
            TaskCompletionSource<bool> connect;
            lock (_gate)
            {
                if (!Mine(id) || _phase != Phase.Connecting) return;
                _phase = Phase.Open;
                _subProtocol = subProtocol;
                connect = _connect;
                _connect = null;
            }
            if (connect != null) connect.TrySetResult(true);
        }

        private void OnMessageReady(int id)
        {
            lock (_gate)
            {
                if (!Mine(id) || (_phase != Phase.Open && _phase != Phase.Closing)) return;
            }
            var text = _bridge.TakeMessage(id);
            if (text == null)
            {
                ProtocolFailure(id, "ws_binary_frame");
                return;
            }
            if (Utf8.GetByteCount(text) > MaxMessageBytes)
            {
                ProtocolFailure(id, "ws_message_too_large");
                return;
            }
            Deliver(id, SocketMessage.FromText(text));
        }

        private void OnClosed(int id, int code, string reason)
        {
            lock (_gate)
            {
                if (!Mine(id)) return;
            }
            Terminate(SocketMessage.FromClose(code, reason), false);
        }

        private void OnErrored(int id)
        {
            lock (_gate)
            {
                if (!Mine(id) || _phase != Phase.Connecting) return;
            }
            // Açılmadan hata: ardından gelen Closed'ı beklemeden bağlanmayı başarısız say; açıldıktan sonraki hata için Closed olayı beklenir.
            Terminate(SocketMessage.FromClose(1006, "abnormal_closure"), true);
        }

        private void Deliver(int id, SocketMessage message)
        {
            TaskCompletionSource<SocketMessage> waiter;
            lock (_gate)
            {
                if (!Mine(id)) return;
                waiter = _waiter;
                if (waiter == null)
                {
                    _incoming.Enqueue(message);
                    return;
                }
                _waiter = null;
            }
            waiter.TrySetResult(message);
        }

        /// <summary>İkili çerçeve ya da aşırı büyük ileti: 1009/1002 ile kapat, bağlantıyı kopar ve hatayı alımdan fırlat.</summary>
        private void ProtocolFailure(int id, string code)
        {
            TaskCompletionSource<SocketMessage> waiter;
            var error = new OpenPlayException(ErrorKind.Realtime, null, 0, code, "realtime.receive");
            lock (_gate)
            {
                if (!Mine(id)) return;
                waiter = _waiter;
                _waiter = null;
                _incoming.Clear();
                _terminal = SocketMessage.FromClose(1006, "aborted");
                if (waiter == null) _pendingFailure = error;
                _phase = Phase.Closed;
            }
            TaskCompletionSource<bool> closeDone;
            lock (_gate)
            {
                closeDone = _closeDone;
                _closeDone = null;
                Unsubscribe();
            }
            _bridge.Close(id, code == "ws_message_too_large" ? 1009 : 1002, code);
            _bridge.Abort(id);
            if (closeDone != null) closeDone.TrySetResult(true);
            if (waiter != null) waiter.TrySetException(error);
        }

        /// <summary>Soketi kalıcı kapalı duruma alır: sonlandırıcı iletiyi saklar, bekleyenleri çözer, olay aboneliğini bırakır.</summary>
        private void Terminate(SocketMessage terminal, bool abortBridge)
        {
            TaskCompletionSource<SocketMessage> waiter;
            TaskCompletionSource<bool> connect;
            TaskCompletionSource<bool> closeDone;
            int id;
            lock (_gate)
            {
                if (_phase == Phase.Closed) return;
                id = _id;
                _phase = Phase.Closed;
                _terminal = terminal;
                waiter = _waiter;
                _waiter = null;
                connect = _connect;
                _connect = null;
                closeDone = _closeDone;
                _closeDone = null;
                Unsubscribe();
            }
            if (abortBridge && id > 0) _bridge.Abort(id);
            if (connect != null) connect.TrySetException(NetworkError("ws_connect_failed", "realtime.connect"));
            if (closeDone != null) closeDone.TrySetResult(true);
            if (waiter != null) waiter.TrySetResult(terminal);
        }

        private static OpenPlayException NetworkError(string code, string operation) => new OpenPlayException(ErrorKind.Network, null, 0, code, operation);

        private static OpenPlayException Cancelled(string operation) => new OpenPlayException(ErrorKind.Cancelled, null, 0, null, operation);
    }
}
