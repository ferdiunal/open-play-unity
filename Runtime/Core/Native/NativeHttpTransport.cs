#if !(UNITY_WEBGL && !UNITY_EDITOR)
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Transport;

namespace OpenPlay.Native
{
    /// <summary>
    /// <see cref="IHttpTransport"/>'un yerel (<c>HttpClient</c>) uygulaması: Android, Windows, macOS, iOS ve Linux oynatıcı (WebGL değil).
    ///
    /// <para><b>Neden yazıldı:</b> yerel taşıma çerez oturumu taşımaz (spec §7 invariant 1); <c>Cookie</c>/<c>x-csrf-token</c> başlıklarını
    /// çekirdek elle koyar ve <c>Set-Cookie</c>'yi elle ayıklar. Bu yüzden işleyici <c>UseCookies = false</c> (çerez kavanozu yok, yanıttaki
    /// <c>Set-Cookie</c> sonraki isteğe kendiliğinden eklenmez), <c>UseProxy = false</c>, <c>AllowAutoRedirect = false</c> (yönlendirmeyi
    /// çekirdek görür; ölçülmedi, P26) ve <c>GZip | Deflate</c> çözmeyle kurulur. <c>User-Agent</c> eklenmez; başlıklar çekirdeğin verdiği
    /// gibi gider. Yanıtta çok değerli başlıklar (<c>Set-Cookie</c>) AYRI girdiler olarak görünür (DESIGN §12.82).</para>
    ///
    /// <para><b>Hata eşlemesi:</b> çağıranın iptali <see cref="ErrorKind.Cancelled"/>, <see cref="HttpRequest.Timeout"/> dolması
    /// <see cref="ErrorKind.Timeout"/>, bağlantı/okuma hatası <see cref="ErrorKind.Network"/> olur; hata nesnesi URL, başlık ya da iç
    /// istisna taşımaz. Yanıt gövdesi tamamen belleğe okunur; üst sınır (<c>MaxResponseBytes</c>) boru hattının işidir.</para>
    /// </summary>
    public sealed class NativeHttpTransport : IHttpTransport, IDisposable
    {
        private readonly HttpClient _client;

        /// <summary>Yerel taşımayı P26 ayarlarıyla oluşturur.</summary>
        public NativeHttpTransport()
        {
            var handler = new HttpClientHandler
            {
                UseCookies = false,
                UseProxy = false,
                AllowAutoRedirect = false,
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            };
            _client = new HttpClient(handler, true) { Timeout = System.Threading.Timeout.InfiniteTimeSpan };
        }

        /// <summary>İsteği gönderir ve yanıtı tamamen okur.</summary>
        /// <param name="request">Gönderilecek istek.</param>
        /// <param name="cancellationToken">Çağıranın iptal belirteci.</param>
        /// <returns>Durum kodu, başlıklar (çok değerliler ayrı girdi) ve çözülmüş gövde.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Cancelled"/>, <see cref="ErrorKind.Timeout"/> ya da <see cref="ErrorKind.Network"/>.</exception>
        public async Task<HttpResponse> SendAsync(HttpRequest request, CancellationToken cancellationToken)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            using (var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                linked.CancelAfter(request.Timeout);
                try
                {
                    using (var message = BuildMessage(request))
                    using (var response = await _client.SendAsync(message, HttpCompletionOption.ResponseHeadersRead, linked.Token))
                    {
                        var body = await response.Content.ReadAsByteArrayAsync();
                        linked.Token.ThrowIfCancellationRequested();
                        return new HttpResponse((int)response.StatusCode, CollectHeaders(response), body);
                    }
                }
                catch (OperationCanceledException)
                {
                    throw cancellationToken.IsCancellationRequested
                        ? new OpenPlayException(ErrorKind.Cancelled, null, 0, null, "http.send")
                        : new OpenPlayException(ErrorKind.Timeout, null, 0, null, "http.send");
                }
                catch (Exception ex) when (ex is HttpRequestException || ex is IOException || ex is SocketException || ex is ObjectDisposedException)
                {
                    throw new OpenPlayException(ErrorKind.Network, null, 0, null, "http.send");
                }
            }
        }

        /// <summary>Altta yatan <c>HttpClient</c>'ı ve işleyicisini serbest bırakır.</summary>
        public void Dispose()
        {
            _client.Dispose();
        }

        private static HttpRequestMessage BuildMessage(HttpRequest request)
        {
            var message = new HttpRequestMessage(new HttpMethod(request.Method), request.Url);
            if (request.Body != null) message.Content = new ByteArrayContent(request.Body);
            foreach (var header in request.Headers)
            {
                if (!message.Headers.TryAddWithoutValidation(header.Key, header.Value))
                {
                    if (message.Content == null || !message.Content.Headers.TryAddWithoutValidation(header.Key, header.Value))
                    {
                        throw new OpenPlayException(ErrorKind.Configuration, null, 0, "http_header_rejected", "http.send");
                    }
                }
            }
            return message;
        }

        private static IReadOnlyList<KeyValuePair<string, string>> CollectHeaders(HttpResponseMessage response)
        {
            var list = new List<KeyValuePair<string, string>>();
            foreach (var header in response.Headers)
            {
                foreach (var value in header.Value) list.Add(new KeyValuePair<string, string>(header.Key, value));
            }
            foreach (var header in response.Content.Headers)
            {
                foreach (var value in header.Value) list.Add(new KeyValuePair<string, string>(header.Key, value));
            }
            return list;
        }
    }
}
#endif
