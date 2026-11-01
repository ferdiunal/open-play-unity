using System.Globalization;
using OpenPlay.Json;

namespace OpenPlay.Realtime
{
    /// <summary>
    /// Realtime tel sayaçları: negatif olmayan <c>int64</c>'ün KANONİK ondalık metni (SPEC-0198 P29; Rust <c>WireInt64</c>, TS <c>asWireCounter</c> portu).
    ///
    /// <para><b>Neden yazıldı:</b> sayaçlar (<c>sessionEpoch</c>, <c>inputSeq</c>, <c>revision</c>, <c>authorityGeneration</c> ...) JSON sayısı değil
    /// DİZGE olarak taşınır; 2^53 + 1 ve <c>long.MaxValue</c> <c>double</c>'dan geçmez (spec §7 invariant 5). Kanonik biçim: boş değil, yalnız
    /// <c>0-9</c>, tek <c>0</c> dışında baştaki sıfır yok, <c>long.MaxValue</c>'yu aşmaz, işaret/boşluk yok.</para>
    /// </summary>
    internal static class WireInt
    {
        /// <summary>Sayacı kanonik metne çevirir.</summary>
        /// <param name="value">Negatif olmayan sayaç.</param>
        /// <returns>Örn. <c>9007199254740993</c>.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Contract"/>: negatif değer.</exception>
        internal static string Format(long value)
        {
            if (value < 0) throw new OpenPlayException(ErrorKind.Contract, null, 0, "realtime_counter_negative", "realtime.frame");
            return value.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Kanonik sayaç metnini okur.</summary>
        /// <param name="text">Metin.</param>
        /// <param name="value">Başarılıysa değer.</param>
        /// <returns>Kanonik ve <c>long</c>'a sığıyorsa <c>true</c>.</returns>
        internal static bool TryParse(string text, out long value)
        {
            value = 0;
            if (string.IsNullOrEmpty(text) || text.Length > 19) return false;
            if (text.Length > 1 && text[0] == '0') return false;
            for (var i = 0; i < text.Length; i++)
            {
                if (text[i] < '0' || text[i] > '9') return false;
            }
            return long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value);
        }

        /// <summary>
        /// Zorunlu sayacı okur: değer bir DİZGE ve kanonik olmalıdır (JSON sayısı, <c>null</c>, işaretli/sıfır dolgulu ya da sığmayan metin reddedilir).
        /// </summary>
        /// <param name="value">Alan değeri.</param>
        /// <param name="minimum">Kabul edilen en küçük değer (0 ya da 1).</param>
        /// <param name="operation">Hata etiketi.</param>
        /// <returns>Sayaç.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Contract"/>.</exception>
        internal static long Read(JsonValue value, long minimum, string operation)
        {
            if (value.IsDefault || value.Kind != JsonKind.String || !TryParse(value.GetString(), out var parsed) || parsed < minimum)
            {
                throw new OpenPlayException(ErrorKind.Contract, null, 0, "realtime_counter_invalid", operation);
            }
            return parsed;
        }
    }
}
