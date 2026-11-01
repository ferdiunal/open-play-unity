using System;
using System.Collections.Generic;

namespace OpenPlay.Http
{
    /// <summary>
    /// <c>Set-Cookie</c> yanıt başlıklarından yalnız CSRF çerezinin değerini okuyan ayrıştırıcı (SPEC-0198 P25, DESIGN §12.82).
    ///
    /// <para><b>Neden yazıldı:</b> yerel taşıma (<c>UseCookies = false</c>) çerez motoru taşımaz; sunucu <c>GET /v1/auth/csrf</c> ve her
    /// CSRF korumalı mutasyon yanıtında mühürlü CSRF çerezini yalnız <c>Set-Cookie</c>'de döndürür. SDK bu tek çerezi elle okuyup bellekte tutar.
    /// Oturum ve yenileme çerezleri (<c>__Secure-crx.session</c>, <c>__Secure-crx.refresh</c>) aynı yanıtlarda gelse bile asla alınmaz
    /// (spec §7 invariant 1): ayrıştırıcı yalnız tam ad eşleşmesini kabul eder.</para>
    /// </summary>
    internal static class SetCookieParser
    {
        /// <summary>İzin verilen tek çerezin tam (büyük/küçük harf duyarlı) adı.</summary>
        internal const string CsrfCookieName = "__Secure-crx.csrf";

        internal const int MaxValueLength = 1024;

        /// <summary>
        /// Birden çok <c>Set-Cookie</c> değerinden CSRF çerezinin değerini okur; birden çok geçerli değerde sonuncu kazanır.
        /// </summary>
        /// <param name="setCookieValues">Yanıttaki her <c>Set-Cookie</c> başlık değeri (ayrı ayrı); <c>null</c> boş sayılır.</param>
        /// <param name="value">Bulunan onaltılık çerez değeri; yoksa <c>null</c>.</param>
        /// <returns>Geçerli bir <c>__Secure-crx.csrf</c> değeri bulunduysa <c>true</c>.</returns>
        internal static bool TryReadCsrfValue(IEnumerable<string> setCookieValues, out string value)
        {
            value = null;
            if (setCookieValues == null) return false;
            foreach (var header in setCookieValues)
            {
                if (header == null) continue;
                var semicolon = header.IndexOf(';');
                var pair = semicolon < 0 ? header : header.Substring(0, semicolon);
                var equals = pair.IndexOf('=');
                if (equals <= 0) continue;
                var name = pair.Substring(0, equals).Trim();
                if (!string.Equals(name, CsrfCookieName, StringComparison.Ordinal)) continue;
                var candidate = pair.Substring(equals + 1).Trim();
                if (IsValidValue(candidate)) value = candidate;
            }
            return value != null;
        }

        private static bool IsValidValue(string candidate)
        {
            if (candidate.Length < 1 || candidate.Length > MaxValueLength) return false;
            for (var i = 0; i < candidate.Length; i++)
            {
                var c = candidate[i];
                var hex = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
                if (!hex) return false;
            }
            return true;
        }
    }
}
