using System;
using System.Text;
using OpenPlay.Support;

namespace OpenPlay.Session
{
    /// <summary>
    /// Misafir bootstrap sırrının biçimi, üretimi ve saklama anahtarları.
    ///
    /// <para><b>Neden yazıldı:</b> misafir kimliği, istekten ÖNCE saklanan 32 baytlık CSPRNG sırrıyla kurtarılır (aynı sır = aynı oyuncu).
    /// Sır 64 küçük onaltılık karakter olmalıdır (sunucu sözleşmesi); biçim dışı depo değeri yok sayılır. Anahtarlar kaynak (origin) ve ortama
    /// göre ayrılır, böylece iki sunucu ya da iki ortam aynı sırrı paylaşmaz.</para>
    /// </summary>
    internal static class GuestBootstrap
    {
        internal const int ByteLength = 32;

        /// <summary>Sırrın biçim doğrulayıcısı: tam 64 küçük onaltılık karakter.</summary>
        /// <param name="value">Aday değer.</param>
        /// <returns>Geçerliyse <c>true</c>.</returns>
        internal static bool IsValid(string value)
        {
            if (value == null || value.Length != ByteLength * 2) return false;
            for (var i = 0; i < value.Length; i++)
            {
                var c = value[i];
                if (!((c >= '0' && c <= '9') || (c >= 'a' && c <= 'f'))) return false;
            }
            return true;
        }

        /// <summary>Yeni bir sır üretir: 32 bayt CSPRNG, küçük onaltılık.</summary>
        /// <param name="random">Rastgelelik kaynağı.</param>
        /// <returns>64 karakterlik sır.</returns>
        /// <exception cref="OpenPlayException">Kaynak yoksa/atarsa ya da sıfır dolduruyorsa <see cref="ErrorKind.Configuration"/> (<c>csprng_unavailable</c>); durum değişmez.</exception>
        internal static string Generate(IRandomSource random)
        {
            var bytes = new byte[ByteLength];
            try
            {
                random.Fill(bytes);
            }
            catch (Exception)
            {
                throw Guard.ConfigurationError("csprng_unavailable", "guest.bootstrap");
            }
            var any = false;
            for (var i = 0; i < bytes.Length; i++)
            {
                if (bytes[i] != 0) any = true;
            }
            if (!any) throw Guard.ConfigurationError("csprng_unavailable", "guest.bootstrap");
            var sb = new StringBuilder(ByteLength * 2);
            for (var i = 0; i < bytes.Length; i++) sb.Append(bytes[i].ToString("x2", System.Globalization.CultureInfo.InvariantCulture));
            return sb.ToString();
        }

        /// <summary>Misafir sırrının <see cref="ISecretStore"/> anahtarı.</summary>
        /// <param name="origin">Sunucu kaynağı (şema + ana makine [+ port]).</param>
        /// <param name="environmentId">Ortam kimliği.</param>
        /// <param name="profile">Aynı cihazdaki ayrı oyuncunun adı; <c>null</c> ise anahtar profilsiz sürümle bayt bayt aynıdır (kayıtlı hesap kaybolmaz).</param>
        /// <returns><c>guest-bootstrap:v1:&lt;origin&gt;:&lt;environmentId küçük harf&gt;[:&lt;profile&gt;]</c>.</returns>
        internal static string GuestKey(string origin, Guid environmentId, string profile = null) => "guest-bootstrap:v1:" + origin + ":" + Lower(environmentId) + Suffix(profile);

        /// <summary>Yenileme belirtecinin <see cref="ISecretStore"/> anahtarı.</summary>
        /// <param name="origin">Sunucu kaynağı.</param>
        /// <param name="environmentId">Ortam kimliği.</param>
        /// <param name="profile">Aynı cihazdaki ayrı oyuncunun adı; <c>null</c> ise ek yoktur.</param>
        /// <returns><c>refresh:v1:&lt;origin&gt;:&lt;environmentId küçük harf&gt;[:&lt;profile&gt;]</c>.</returns>
        internal static string RefreshKey(string origin, Guid environmentId, string profile = null) => "refresh:v1:" + origin + ":" + Lower(environmentId) + Suffix(profile);

        private static string Suffix(string profile) => string.IsNullOrEmpty(profile) ? string.Empty : ":" + profile;

        private static string Lower(Guid id) => id.ToString("D", System.Globalization.CultureInfo.InvariantCulture).ToLowerInvariant();
    }
}
