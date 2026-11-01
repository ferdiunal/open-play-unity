using System;

namespace OpenPlay.Support
{
    /// <summary>
    /// İç yardımcılar: yapılandırma hatası üretimi, null koruması ve metadata süzgeci.
    ///
    /// <para><b>Neden yazıldı:</b> hata nesnesine giren her metin tek bir süzgeçten geçmeli ki URL, belirteç ya da parola
    /// yanlışlıkla bir alana yazılsa bile istisna ve günlükler sır taşımasın (spec §7 invariant 9; TS <c>safeMetadata</c>).</para>
    /// </summary>
    internal static class Guard
    {
        /// <summary>Metadata alanının en büyük uzunluğu.</summary>
        internal const int MaxMetadataLength = 128;

        /// <summary>Hata alanına yazılabilecek metni daraltır.</summary>
        /// <param name="value">Aday metin; <c>null</c> olabilir.</param>
        /// <returns>
        /// Metin 1..128 karakterdir ve yalnız <c>A-Z a-z 0-9 . _ : -</c> içeriyorsa kendisi, aksi halde <c>null</c>
        /// (URL, boşluk, <c>/</c>, <c>=</c> ve benzeri karakterler metni eler).
        /// </returns>
        internal static string SafeMetadata(string value)
        {
            if (value == null || value.Length == 0 || value.Length > MaxMetadataLength) return null;
            for (var i = 0; i < value.Length; i++)
            {
                var c = value[i];
                var ok = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '.' || c == '_' || c == ':' || c == '-';
                if (!ok) return null;
            }
            return value;
        }

        /// <summary>Yapılandırma hatası (<see cref="ErrorKind.Configuration"/>) üretir.</summary>
        /// <param name="code">Makine kodu (örn. <c>base_url_required</c>); metadata süzgecinden geçer.</param>
        /// <param name="operation">İşlem etiketi; varsayılan <c>options.validate</c>.</param>
        /// <returns>Fırlatılmaya hazır istisna.</returns>
        internal static OpenPlayException ConfigurationError(string code, string operation = "options.validate")
        {
            return new OpenPlayException(ErrorKind.Configuration, null, 0, code, operation);
        }

        /// <summary><paramref name="value"/> <c>null</c> ise <see cref="ArgumentNullException"/> atar.</summary>
        /// <typeparam name="T">Başvuru türü.</typeparam>
        /// <param name="value">Denetlenen değer.</param>
        /// <param name="name">Hata iletisinde görünecek parametre adı.</param>
        /// <returns>Aynı değer.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> <c>null</c> ise.</exception>
        internal static T NotNull<T>(T value, string name) where T : class
        {
            if (value == null) throw new ArgumentNullException(name);
            return value;
        }
    }
}
