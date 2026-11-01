namespace OpenPlay.Json
{
    /// <summary>
    /// <see cref="JsonValue"/>'nun JSON türü.
    ///
    /// <para><b>Neden yazıldı:</b> tamsayı ile ondalık sayı ayrı türlerdir (<see cref="Integer"/> ASLA <c>double</c>'dan geçmez);
    /// bu ayrım <c>long</c>/<c>ulong</c> sınır değerlerinin (2^53 ± 1, i64 min/max, u64 max) kayıpsız taşınmasının koşuludur.</para>
    /// </summary>
    public enum JsonKind
    {
        /// <summary>JSON <c>null</c>.</summary>
        Null,

        /// <summary><c>true</c> ya da <c>false</c>.</summary>
        Bool,

        /// <summary>Dizge.</summary>
        String,

        /// <summary>Ondalık ya da üslü gösterimi olmayan tamsayı (boyutu sınırsız olabilir; <c>long</c>/<c>ulong</c>'a sığması ayrıca sorulur).</summary>
        Integer,

        /// <summary>Ondalık nokta ya da üs içeren sayı; kayıpsız ondalık metin olarak taşınır.</summary>
        Decimal,

        /// <summary>Sıralı dizi.</summary>
        Array,

        /// <summary>Özellik sırası korunan nesne.</summary>
        Object,
    }
}
