using System;
using System.Collections.Generic;
using OpenPlay.Support;

namespace OpenPlay.Browser
{
    /// <summary>
    /// Tarayıcının <c>XMLHttpRequest</c>/<c>fetch</c>'inde SDK'nın koyamayacağı başlık adları (SPEC-0198 P41, DESIGN §12.85).
    ///
    /// <para><b>Neden yazıldı:</b> tarayıcı bu başlıkları kendisi koyar ya da koymaya izin vermez; sessizce düşürmek kimliğin/çerezin
    /// gittiğini sanmaya yol açar (spec §7 <c>Browser</c> kipi invariantı). Bu yüzden yasak ad <see cref="ErrorKind.Configuration"/> hatasıdır,
    /// düşürülmez. Mantık Unity'siz olduğundan <c>dotnet test</c> ile sınanır; <c>UnityWebRequest</c> yapıştırıcısı bunu çağırır.</para>
    ///
    /// <para><b>Sözleşme:</b> karşılaştırma büyük/küçük harf duyarsızdır; <c>Sec-*</c> ve <c>Proxy-*</c> önek olarak yasaktır.</para>
    /// </summary>
    public static class BrowserHeaderPolicy
    {
        /// <summary>İhlalde fırlatılan <see cref="OpenPlayException"/>'ın makine kodu.</summary>
        public const string ForbiddenCode = "request_header_forbidden_in_browser";

        private static readonly HashSet<string> Forbidden = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Accept-Charset", "Accept-Encoding", "Access-Control-Request-Headers", "Access-Control-Request-Method", "Connection", "Content-Length",
            "Cookie", "Cookie2", "Date", "DNT", "Expect", "Host", "Keep-Alive", "Origin", "Referer", "Set-Cookie", "TE", "Trailer", "Transfer-Encoding",
            "Upgrade", "User-Agent", "Via",
        };

        /// <summary>Başlık adının tarayıcıda yasak olup olmadığını söyler.</summary>
        /// <param name="name">Başlık adı; boş ya da <c>null</c> yasak sayılır.</param>
        /// <returns>Yasaksa <c>true</c>.</returns>
        public static bool IsForbidden(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return true;
            var trimmed = name.Trim();
            return Forbidden.Contains(trimmed)
                || trimmed.StartsWith("Sec-", StringComparison.OrdinalIgnoreCase)
                || trimmed.StartsWith("Proxy-", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Bir başlık listesinde yasak ad varsa hata fırlatır.</summary>
        /// <param name="headers">Ad/değer çiftleri; <c>null</c> boş sayılır.</param>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Configuration"/> (<c>request_header_forbidden_in_browser</c>); ad hata iletisine konmaz.</exception>
        public static void Validate(IReadOnlyList<KeyValuePair<string, string>> headers)
        {
            if (headers == null) return;
            for (var i = 0; i < headers.Count; i++)
            {
                if (IsForbidden(headers[i].Key)) throw Guard.ConfigurationError(ForbiddenCode, "http.request");
            }
        }
    }
}
