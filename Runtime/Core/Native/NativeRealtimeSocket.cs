#if !(UNITY_WEBGL && !UNITY_EDITOR)
using System;
using System.IO;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Transport;

namespace OpenPlay.Native
{
    /// <summary>
    /// <see cref="IRealtimeSocket"/>'in yerel (<c>ClientWebSocket</c>) uygulaması: tek bağlantı, yalnız metin iletileri.
    ///
    /// <para><b>Neden yazıldı:</b> sunucu WebSocket upgrade'inde sabit <c>Origin</c> ve <c>openplay.realtime.v1</c> alt protokolünü ister
    /// (spec §7 invariant 2, S1 U1 ölçümü); <c>Origin</c> başlığı <c>ClientWebSocket.Options.SetRequestHeader</c> ile elle konur, oturum çerezi
    /// ASLA gönderilmez (<c>Options.Cookies</c> boş). Deflate teklif edilmez (<c>DangerousDeflateOptions</c> <c>null</c>; S1 U1.c). Çok parçalı
    /// metin iletisi ≤ 256 KiB'a kadar birleştirilir; ikili çerçeve ya da sınırı aşan ileti protokol hatasıdır
    /// (<see cref="ErrorKind.Realtime"/>) ve bağlantıyı keser. Sunucu kapanışı hata değil değerdir (<see cref="SocketMessage.FromClose"/>);
    /// el sıkışmasız kopma 1006, <see cref="Abort"/> sonrası bekleyen alım 1006 <c>aborted</c> ile çözülür.</para>
    /// </summary>
    public sealed class NativeRealtimeSocket : IRealtimeSocket, IDisposable
    {
        /// <summary>Birleştirilen tek iletinin üst sınırı (256 KiB).</summary>
        public const int MaxMessageBytes = 256 * 1024;

        private static readonly UTF8Encoding StrictUtf8 = new UTF8Encoding(false, true);

        private readonly ClientWebSocket _socket = new ClientWebSocket();
        private int _aborted;

        /// <summary>Upgrade'i <c>Origin</c> + alt protokolle yapar.</summary>
        /// <param name="request">Adres, <c>Origin</c> ve alt protokol.</param>
        /// <param name="cancellationToken">İptal belirteci.</param>
        /// <returns>Bağlantı kurulunca tamamlanan görev.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Cancelled"/>, <see cref="ErrorKind.Network"/> (upgrade reddedildi ya da bağlanılamadı) ya da <see cref="ErrorKind.Realtime"/> (alt protokol uyuşmadı).</exception>
        public async Task ConnectAsync(RealtimeConnectRequest request, CancellationToken cancellationToken)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            _socket.Options.Proxy = null;
            _socket.Options.SetRequestHeader("Origin", request.Origin);
            _socket.Options.AddSubProtocol(request.SubProtocol);
            try
            {
                await _socket.ConnectAsync(new Uri(request.Url), cancellationToken);
            }
            catch (OperationCanceledException)
            {
                throw new OpenPlayException(ErrorKind.Cancelled, null, 0, null, "realtime.connect");
            }
            catch (Exception ex) when (ex is WebSocketException || ex is IOException || ex is SocketException || ex is ObjectDisposedException)
            {
                throw new OpenPlayException(ErrorKind.Network, null, 0, "ws_connect_failed", "realtime.connect");
            }
            if (!string.Equals(_socket.SubProtocol, request.SubProtocol, StringComparison.Ordinal))
            {
                Abort();
                throw new OpenPlayException(ErrorKind.Realtime, null, 0, "ws_subprotocol_mismatch", "realtime.connect");
            }
        }

        /// <summary>Tek bir metin iletisi gönderir.</summary>
        /// <param name="text">İletinin metni (UTF-8 yazılır).</param>
        /// <param name="cancellationToken">İptal belirteci.</param>
        /// <returns>İleti yazılınca tamamlanan görev.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Cancelled"/> ya da <see cref="ErrorKind.Network"/> (soket kapalı/koptu).</exception>
        public async Task SendTextAsync(string text, CancellationToken cancellationToken)
        {
            if (text == null) throw new ArgumentNullException(nameof(text));
            var bytes = Encoding.UTF8.GetBytes(text);
            try
            {
                await _socket.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                throw new OpenPlayException(ErrorKind.Cancelled, null, 0, null, "realtime.send");
            }
            catch (Exception ex) when (ex is WebSocketException || ex is IOException || ex is SocketException || ex is ObjectDisposedException || ex is InvalidOperationException)
            {
                throw new OpenPlayException(ErrorKind.Network, null, 0, "ws_send_failed", "realtime.send");
            }
        }

        /// <summary>Sıradaki tam metin iletisini ya da kapanış bildirimini bekler.</summary>
        /// <param name="cancellationToken">İptal belirteci.</param>
        /// <returns>Metin iletisi ya da kapanış (kapanış kodu ve nedeni dahil).</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Cancelled"/> (çağıran iptal etti) ya da <see cref="ErrorKind.Realtime"/> (ikili çerçeve, 256 KiB aşımı, geçersiz UTF-8; bağlantı kesilir).</exception>
        public async Task<SocketMessage> ReceiveAsync(CancellationToken cancellationToken)
        {
            var buffer = new byte[16 * 1024];
            using (var assembled = new MemoryStream())
            {
                while (true)
                {
                    WebSocketReceiveResult result;
                    try
                    {
                        result = await _socket.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken);
                    }
                    catch (Exception ex) when (ex is OperationCanceledException || ex is WebSocketException || ex is IOException || ex is SocketException || ex is ObjectDisposedException || ex is InvalidOperationException)
                    {
                        if (Volatile.Read(ref _aborted) != 0) return SocketMessage.FromClose(1006, "aborted");
                        if (cancellationToken.IsCancellationRequested) throw new OpenPlayException(ErrorKind.Cancelled, null, 0, null, "realtime.receive");
                        if (ex is OperationCanceledException) throw new OpenPlayException(ErrorKind.Cancelled, null, 0, null, "realtime.receive");
                        return SocketMessage.FromClose(1006, "abnormal_closure");
                    }

                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        var code = result.CloseStatus.HasValue ? (int)result.CloseStatus.Value : 1005;
                        var reason = result.CloseStatusDescription ?? string.Empty;
                        await TryCompleteCloseHandshake();
                        return SocketMessage.FromClose(code, reason);
                    }
                    if (result.MessageType == WebSocketMessageType.Binary)
                    {
                        Abort();
                        throw new OpenPlayException(ErrorKind.Realtime, null, 0, "ws_binary_frame", "realtime.receive");
                    }
                    if (assembled.Length + result.Count > MaxMessageBytes)
                    {
                        Abort();
                        throw new OpenPlayException(ErrorKind.Realtime, null, 0, "ws_message_too_large", "realtime.receive");
                    }
                    assembled.Write(buffer, 0, result.Count);
                    if (!result.EndOfMessage) continue;
                    try
                    {
                        return SocketMessage.FromText(StrictUtf8.GetString(assembled.GetBuffer(), 0, (int)assembled.Length));
                    }
                    catch (ArgumentException)
                    {
                        Abort();
                        throw new OpenPlayException(ErrorKind.Realtime, null, 0, "ws_invalid_utf8", "realtime.receive");
                    }
                }
            }
        }

        /// <summary>Kapanış el sıkışmasını başlatır; kapanış zaten bitmişse sessizce döner.</summary>
        /// <param name="code">WebSocket kapanış kodu.</param>
        /// <param name="reason">Kapanış nedeni.</param>
        /// <param name="cancellationToken">İptal belirteci.</param>
        /// <returns>Kapanış bitince tamamlanan görev.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Cancelled"/> (çağıran iptal etti).</exception>
        public async Task CloseAsync(int code, string reason, CancellationToken cancellationToken)
        {
            try
            {
                await _socket.CloseAsync((WebSocketCloseStatus)code, reason ?? string.Empty, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                throw new OpenPlayException(ErrorKind.Cancelled, null, 0, null, "realtime.close");
            }
            catch (Exception ex) when (ex is WebSocketException || ex is IOException || ex is SocketException || ex is ObjectDisposedException || ex is InvalidOperationException)
            {
                // Kapanış en iyi çabadır: soket zaten kapalı/kopmuşsa istenen son durum sağlanmıştır.
            }
        }

        /// <summary>Bağlantıyı el sıkışmasız keser; bekleyen <see cref="ReceiveAsync"/> kapanış (1006) ile çözülür.</summary>
        public void Abort()
        {
            Interlocked.Exchange(ref _aborted, 1);
            _socket.Abort();
        }

        /// <summary>Altta yatan soketi serbest bırakır.</summary>
        public void Dispose()
        {
            Abort();
            _socket.Dispose();
        }

        private async Task TryCompleteCloseHandshake()
        {
            try
            {
                if (_socket.State == WebSocketState.CloseReceived)
                {
                    using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2)))
                    {
                        await _socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, string.Empty, cts.Token);
                    }
                }
            }
            catch (Exception ex) when (ex is WebSocketException || ex is IOException || ex is OperationCanceledException || ex is ObjectDisposedException || ex is InvalidOperationException)
            {
                // El sıkışmanın bitmemesi kapanış bildirimini değiştirmez.
            }
        }
    }
}
#endif
