#if UNITY_WEBGL && !UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Browser;
using OpenPlay.Transport;
using UnityEngine.Networking;

namespace OpenPlay.Unity.WebGL
{
    /// <summary>
    /// <see cref="IHttpTransport"/>'un WebGL uygulaması: tarayıcının <c>XMLHttpRequest</c>'i üzerinden <c>UnityWebRequest</c> (SPEC-0198 P41, DESIGN §12.85).
    ///
    /// <para><b>Neden yazıldı:</b> WebGL'de <c>System.Net.Http</c> çalışmaz ve çerez kavanozu, <c>Origin</c> ile <c>User-Agent</c> tarayıcıdadır
    /// (<see cref="CookieMode.Browser"/>). Bu sınıf yalnız ince yapıştırıcıdır: yasaklı başlık denetimi (<see cref="BrowserHeaderPolicy"/>) ve
    /// bütün karar mantığı Unity'siz çekirdektedir ve <c>dotnet test</c> ile sınanır; burada yalnız <c>UnityWebRequest</c> kurulur ve
    /// <c>AsyncOperation.completed</c> ile bir <see cref="Task"/>'a çevrilir (<c>Task.Delay</c> yok; asıl zaman aşımı boru hattının
    /// <see cref="IScheduler"/>'ındadır).</para>
    ///
    /// <para><b>Sözleşme:</b> yasaklı başlık adı sessizce düşürülmez, <see cref="ErrorKind.Configuration"/> hatasıdır; <c>Set-Cookie</c> tarayıcıda
    /// görünmez ve okunmaz; HTTP 4xx/5xx istisna DEĞİL normal <see cref="HttpResponse"/>'dur; bağlantı/veri hatası <see cref="ErrorKind.Network"/>,
    /// çağıranın iptali <see cref="OperationCanceledException"/> olur; hata nesnesi URL ya da başlık taşımaz.</para>
    /// </summary>
    public sealed class UnityWebRequestTransport : IHttpTransport
    {
        /// <summary>
        /// İsteği tarayıcının ağ yığınıyla gönderir.
        ///
        /// **Neden yazıldı:** WebGL taşıması budur (P41).
        /// # Parametreler
        /// - <paramref name="request"/> — <see cref="HttpRequest"/>; başlıkları <see cref="BrowserHeaderPolicy"/>'den geçer
        /// - <paramref name="cancellationToken"/> — çağıranın iptali; <c>UnityWebRequest.Abort()</c> çağırır
        /// # Dönüş
        /// - <see cref="HttpResponse"/> — durum, aynı origin'de okunabilen yanıt başlıkları ve gövde
        /// # Hatalar
        /// - <see cref="OpenPlayException"/> (<see cref="ErrorKind.Configuration"/>) — yasaklı başlık adı
        /// - <see cref="OpenPlayException"/> (<see cref="ErrorKind.Network"/>) — <c>ConnectionError</c>/<c>DataProcessingError</c>
        /// - <see cref="OperationCanceledException"/> — çağıran iptal etti
        /// </summary>
        public Task<HttpResponse> SendAsync(HttpRequest request, CancellationToken cancellationToken)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            BrowserHeaderPolicy.Validate(request.Headers);
            if (cancellationToken.IsCancellationRequested) return Task.FromCanceled<HttpResponse>(cancellationToken);

            var completion = new TaskCompletionSource<HttpResponse>();
            var web = new UnityWebRequest(request.Url, request.Method)
            {
                downloadHandler = new DownloadHandlerBuffer(),
                // Asıl sınır boru hattının zamanlayıcısıdır; bu yedektir (P41).
                timeout = (int)Math.Ceiling(request.Timeout.TotalSeconds) + 1,
            };
            if (request.Body != null && request.Body.Length > 0) web.uploadHandler = new UploadHandlerRaw(request.Body);
            for (var i = 0; i < request.Headers.Count; i++) web.SetRequestHeader(request.Headers[i].Key, request.Headers[i].Value);

            var registration = cancellationToken.Register(() => web.Abort());
            var operation = web.SendWebRequest();
            operation.completed += _ =>
            {
                registration.Dispose();
                try
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        completion.TrySetCanceled(cancellationToken);
                        return;
                    }
                    switch (web.result)
                    {
                        case UnityWebRequest.Result.Success:
                        case UnityWebRequest.Result.ProtocolError:
                            completion.TrySetResult(new HttpResponse((int)web.responseCode, ReadHeaders(web), web.downloadHandler?.data));
                            break;
                        default:
                            completion.TrySetException(new OpenPlayException(ErrorKind.Network, null, 0, null, "http.send"));
                            break;
                    }
                }
                catch (Exception ex)
                {
                    completion.TrySetException(ex);
                }
                finally
                {
                    web.Dispose();
                }
            };
            return completion.Task;
        }

        private static IReadOnlyList<KeyValuePair<string, string>> ReadHeaders(UnityWebRequest web)
        {
            var raw = web.GetResponseHeaders();
            var list = new List<KeyValuePair<string, string>>();
            if (raw == null) return list;
            foreach (var pair in raw) list.Add(new KeyValuePair<string, string>(pair.Key, pair.Value));
            return list;
        }
    }
}
#endif
