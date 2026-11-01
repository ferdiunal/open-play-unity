using System;
using System.Collections.Generic;

namespace OpenPlay.Transport
{
    /// <summary>
    /// <see cref="IHttpTransport"/>'a verilen tek bir HTTP isteği.
    ///
    /// <para><b>Neden yazıldı:</b> çekirdek hiçbir platform HTTP türünü bilmez (DESIGN §12.81); bütün REST trafiği bu değişmez
    /// değer nesnesiyle taşıma katmanına iner. Başlıklar sıralı çift listesidir: aynı ad birden çok kez gönderilebilir ve
    /// <c>Cookie</c>/<c>x-csrf-token</c> gibi başlıkların tam olarak ne gittiği sınamada kaydedilebilir.</para>
    /// </summary>
    public sealed class HttpRequest
    {
        /// <summary>İsteği oluşturur.</summary>
        /// <param name="method">Büyük harfli HTTP yöntemi (<c>GET</c>, <c>POST</c>, ...); boş olamaz.</param>
        /// <param name="url">Mutlak istek adresi; boş olamaz.</param>
        /// <param name="headers">Giden başlıklar, sıra korunur; <c>null</c> boş liste sayılır.</param>
        /// <param name="body">İstek gövdesi (UTF-8 bayt) ya da gövdesiz istek için <c>null</c>.</param>
        /// <param name="timeout">Tüm istek için zaman aşımı; sıfır ya da negatif değer sınırsız anlamına gelmez, <see cref="ArgumentOutOfRangeException"/> atar.</param>
        /// <exception cref="ArgumentException"><paramref name="method"/> ya da <paramref name="url"/> boşsa.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeout"/> sıfır ya da negatifse.</exception>
        public HttpRequest(string method, string url, IReadOnlyList<KeyValuePair<string, string>> headers, byte[] body, TimeSpan timeout)
        {
            if (string.IsNullOrEmpty(method)) throw new ArgumentException("HTTP yöntemi boş olamaz.", nameof(method));
            if (string.IsNullOrEmpty(url)) throw new ArgumentException("İstek adresi boş olamaz.", nameof(url));
            if (timeout <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(timeout), "Zaman aşımı pozitif olmalıdır.");
            Method = method;
            Url = url;
            Headers = headers ?? Array.Empty<KeyValuePair<string, string>>();
            Body = body;
            Timeout = timeout;
        }

        /// <summary>Büyük harfli HTTP yöntemi.</summary>
        public string Method { get; }

        /// <summary>Mutlak istek adresi.</summary>
        public string Url { get; }

        /// <summary>Giden başlıklar (sıralı çift listesi; aynı ad tekrar edebilir).</summary>
        public IReadOnlyList<KeyValuePair<string, string>> Headers { get; }

        /// <summary>İstek gövdesi ya da gövdesiz istekte <c>null</c>.</summary>
        public byte[] Body { get; }

        /// <summary>Tüm istek için zaman aşımı.</summary>
        public TimeSpan Timeout { get; }
    }
}
