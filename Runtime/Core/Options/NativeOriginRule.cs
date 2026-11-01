using System;
using System.Globalization;
using OpenPlay.Support;

namespace OpenPlay
{
    /// <summary>
    /// Yerel taşımanın sabit <c>Origin</c> dizgesinin türetilmesi ve doğrulanması (P26, spec §7 invariant 2).
    ///
    /// <para><b>Neden yazıldı:</b> sunucu ticket'ın verildiği kökenle WebSocket upgrade kökenini eşit arar; bu yüzden dizge bir kez,
    /// yalnız yapılandırmadan (asla ağ yanıtından ya da oyuncu girdisinden) üretilir ve ikisi AYNI dizgeyi gönderir. Biçim
    /// <c>şema://küçük-harf-ana-makine[:varsayılan-olmayan-port]</c>'tur; yol, sorgu, parça ve kullanıcı bilgisi yoktur.</para>
    /// </summary>
    internal static class NativeOriginRule
    {
        /// <summary>BaseUrl'den varsayılan <c>Origin</c> dizgesini türetir.</summary>
        /// <param name="baseUrl">Mutlak <c>http</c>/<c>https</c> adresi.</param>
        /// <returns>Örn. <c>https://ride.thracestudio.com</c>; varsayılan port elenir, ana makine küçük harfe çevrilir, yol atılır.</returns>
        /// <exception cref="OpenPlayException"><paramref name="baseUrl"/> mutlak değilse ya da şeması <c>http</c>/<c>https</c> değilse (<see cref="ErrorKind.Configuration"/>, <c>native_origin_invalid</c>).</exception>
        internal static string Derive(Uri baseUrl)
        {
            if (baseUrl == null || !baseUrl.IsAbsoluteUri) throw Guard.ConfigurationError("native_origin_invalid");
            var scheme = baseUrl.Scheme.ToLowerInvariant();
            if (scheme != "http" && scheme != "https") throw Guard.ConfigurationError("native_origin_invalid");
            var origin = scheme + "://" + baseUrl.Host.ToLowerInvariant();
            if (!baseUrl.IsDefaultPort) origin += ":" + baseUrl.Port.ToString(CultureInfo.InvariantCulture);
            return origin;
        }

        /// <summary>Açıkça verilen <c>NativeOrigin</c>'i doğrular ve dizgeye çevirir.</summary>
        /// <param name="origin">Mutlak <c>http</c>/<c>https</c> adresi; yol yalnız <c>/</c> olabilir.</param>
        /// <returns>Normalleştirilmiş dizge (sonda eğik çizgi yok).</returns>
        /// <exception cref="OpenPlayException">Mutlak değilse, şema <c>http</c>/<c>https</c> değilse ya da yol, sorgu, parça ya da kullanıcı bilgisi varsa (<see cref="ErrorKind.Configuration"/>, <c>native_origin_invalid</c>).</exception>
        internal static string Normalize(Uri origin)
        {
            if (origin == null || !origin.IsAbsoluteUri) throw Guard.ConfigurationError("native_origin_invalid");
            if (origin.UserInfo.Length != 0 || origin.Query.Length != 0 || origin.Fragment.Length != 0 || origin.AbsolutePath != "/")
            {
                throw Guard.ConfigurationError("native_origin_invalid");
            }
            return Derive(origin);
        }
    }
}
