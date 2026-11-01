using System;

namespace OpenPlay
{
    /// <summary>
    /// Tarayıcı kipinde sayfa kökeni ile API kökeninin aynı olup olmadığını söyleyen kural (SPEC-0198 P38, DESIGN §12.85).
    ///
    /// <para><b>Neden yazıldı:</b> sunucuda CORS yoktur (TD-861); çapraz origin istek tarayıcıda sessizce başarısız olur. Bu yüzden
    /// yapılandırma hatası <see cref="OpenPlayOptions.Validate"/> anında yüksek sesle verilir. Karşılaştırma şema + küçük harf ana makine +
    /// varsayılan olmayan portadır; yol, sorgu ve parça yok sayılır.</para>
    /// </summary>
    internal static class SameOriginRule
    {
        /// <summary>İki adresin kökeni aynı mı.</summary>
        /// <param name="page">Sayfanın adresi (WebGL'de <c>Application.absoluteURL</c>); yol/sorgu yok sayılır.</param>
        /// <param name="baseUrl">API kök adresi.</param>
        /// <returns>İkisi de mutlak <c>http</c>/<c>https</c> ise ve şema, ana makine ile (varsayılan olmayan) port eşitse <c>true</c>; aksi halde <c>false</c>.</returns>
        internal static bool Matches(Uri page, Uri baseUrl)
        {
            if (!IsWeb(page) || !IsWeb(baseUrl)) return false;
            return string.Equals(NativeOriginRule.Derive(page), NativeOriginRule.Derive(baseUrl), StringComparison.Ordinal);
        }

        private static bool IsWeb(Uri uri)
        {
            if (uri == null || !uri.IsAbsoluteUri) return false;
            var scheme = uri.Scheme.ToLowerInvariant();
            return scheme == "http" || scheme == "https";
        }
    }
}
