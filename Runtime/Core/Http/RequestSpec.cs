using System;
using System.Collections.Generic;
using OpenPlay.Json;

namespace OpenPlay.Http
{
    /// <summary>
    /// <see cref="HttpPipeline"/>'a verilen mantıksal REST isteği.
    ///
    /// <para><b>Neden yazıldı:</b> çağıran yalnız yol, yöntem, JSON gövde ve (varsa) Bearer belirteci verir; <c>x-crx-env</c>, <c>Accept</c>,
    /// çerez/CSRF başlıkları ve zaman aşımı boru hattının işidir. Böylece oturum belirteci yalnız bu istek nesnesinde yaşar
    /// (durum nesnelerine girmez) ve yeniden gönderimde (<see cref="WithBearer"/>) başlıklar aynı kalır (aynı <c>Idempotency-Key</c>).</para>
    /// </summary>
    internal sealed class RequestSpec
    {
        /// <summary>HTTP yöntemi (<c>GET</c>, <c>POST</c> ...).</summary>
        internal string Method { get; set; } = "GET";

        /// <summary>API köküne göreli yol (<c>/</c> ile başlar, sorgu dizgesi olabilir).</summary>
        internal string Path { get; set; }

        /// <summary>JSON gövde; <c>default</c> ise gövde yoktur.</summary>
        internal JsonValue Body { get; set; }

        /// <summary>Ek başlıklar (<c>Idempotency-Key</c> gibi); ayrılmış başlıklar (çerez, kaynak, belirteç) reddedilir.</summary>
        internal IReadOnlyList<KeyValuePair<string, string>> Headers { get; set; }

        /// <summary>Oturum belirteci (<c>Authorization: Bearer</c>); yoksa <c>null</c>.</summary>
        internal string BearerToken { get; set; }

        /// <summary>Hata etiketi (<see cref="OpenPlayException.Operation"/>); yalnız <c>[A-Za-z0-9._:-]</c>.</summary>
        internal string Operation { get; set; }

        /// <summary><c>true</c> ise gövdesiz, <c>Content-Type</c>'sız 200 başarıdır (şifre kurtarma uçları).</summary>
        internal bool AcceptEmptyOk { get; set; }

        /// <summary>Gövdesiz, <c>Content-Type</c>'sız başarı sayılan ek durum kodları (örn. komut sonuç sorgusunun <c>202</c>'si); <c>null</c> ise yok.</summary>
        internal IReadOnlyList<int> EmptyOkStatuses { get; set; }

        /// <summary>
        /// Giden isteğe yazılacak <c>Origin</c> dizgesi; yalnız realtime ticket POST'unda doludur (REST'te <c>Origin</c> yoktur,
        /// ticket POST ve WebSocket upgrade AYNI sabit dizgeyi taşır). <c>null</c> ise başlık yazılmaz.
        /// </summary>
        internal string Origin { get; set; }

        /// <summary>İstek zaman aşımı; <c>null</c> ise <c>OpenPlayOptions.TimeoutMs</c>.</summary>
        internal TimeSpan? Timeout { get; set; }

        /// <summary>Kaçıncı deneme olduğu (1'den başlar); yalnız tanı olaylarında görünür.</summary>
        internal int Attempt { get; set; } = 1;

        /// <summary>Belirtilen yolda bir GET isteği kurar.</summary>
        /// <param name="path">Göreli yol.</param>
        /// <param name="operation">Hata etiketi.</param>
        /// <returns>İstek.</returns>
        internal static RequestSpec Get(string path, string operation = null)
        {
            return new RequestSpec { Method = "GET", Path = path, Operation = operation };
        }

        /// <summary>Belirtilen yolda JSON gövdeli bir POST isteği kurar.</summary>
        /// <param name="path">Göreli yol.</param>
        /// <param name="body">JSON gövde.</param>
        /// <param name="operation">Hata etiketi.</param>
        /// <returns>İstek.</returns>
        internal static RequestSpec Post(string path, JsonValue body, string operation = null)
        {
            return new RequestSpec { Method = "POST", Path = path, Body = body, Operation = operation };
        }

        /// <summary>Aynı isteğin yalnız Bearer belirteci değişmiş kopyasını döndürür (başlıklar ve gövde aynı).</summary>
        /// <param name="token">Yeni belirteç.</param>
        /// <returns>Kopya.</returns>
        internal RequestSpec WithBearer(string token)
        {
            var copy = (RequestSpec)MemberwiseClone();
            copy.BearerToken = token;
            return copy;
        }
    }
}
