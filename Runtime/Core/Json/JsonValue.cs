using System;
using System.Collections.Generic;

namespace OpenPlay.Json
{
    /// <summary>
    /// Kopyasız JSON değer tutamağı: <see cref="IJsonCodec"/> + o kodlayıcıya ait opak <see cref="Handle"/>.
    ///
    /// <para><b>Neden yazıldı:</b> çekirdek hiçbir JSON kitaplığı türünü bilmez (P23); Newtonsoft yalnız
    /// <c>Json/Newtonsoft/</c> klasöründedir. Bu yapı dikişin tek veri türüdür: ayrıştırılmış bir ağacın düğümlerine
    /// işaret eder, ağacı kopyalamaz (aynı düğümden iki okuma aynı <see cref="Handle"/>'ı verir). Kodlayıcıyı değiştirmek
    /// (örn. Newtonsoft yerine yedek bir ayrıştırıcı) çekirdeğin geri kalanını etkilemez.</para>
    ///
    /// <para><b>Sözleşme:</b> <c>default(JsonValue)</c> "değer yok" demektir (<see cref="IsDefault"/>); üzerinde okuma
    /// yapılırsa <see cref="InvalidOperationException"/> atılır. Okuyucular tür uyuşmazlığında
    /// <see cref="InvalidOperationException"/> atar; sözleşme denetimi (<see cref="ErrorKind.Contract"/>) için
    /// <see cref="JsonValueExtensions"/> kullanılır.</para>
    /// </summary>
    public readonly struct JsonValue
    {
        /// <summary>Tutamağı oluşturur (yalnız kodlayıcı uygulamaları çağırır).</summary>
        /// <param name="codec">Değeri üreten kodlayıcı; boş olamaz.</param>
        /// <param name="handle">Kodlayıcıya özgü opak düğüm; boş olamaz.</param>
        /// <exception cref="ArgumentNullException">Herhangi biri <c>null</c> ise.</exception>
        public JsonValue(IJsonCodec codec, object handle)
        {
            Codec = codec ?? throw new ArgumentNullException(nameof(codec));
            Handle = handle ?? throw new ArgumentNullException(nameof(handle));
        }

        /// <summary>Değeri üreten kodlayıcı; <see cref="IsDefault"/> iken <c>null</c>.</summary>
        public IJsonCodec Codec { get; }

        /// <summary>Kodlayıcıya özgü opak düğüm; <see cref="IsDefault"/> iken <c>null</c>.</summary>
        public object Handle { get; }

        /// <summary>Değer yoksa (<c>default</c>) <c>true</c>.</summary>
        public bool IsDefault => Codec == null;

        /// <summary>Değerin JSON türü.</summary>
        public JsonKind Kind => Live().GetKind(this);

        /// <summary>Değeri <c>long</c> olarak, kayıpsız okumayı dener.</summary>
        /// <param name="result">Başarılıysa değer.</param>
        /// <returns>Değer bir tamsayıysa ve <c>long</c>'a sığıyorsa <c>true</c>.</returns>
        public bool TryGetInt64(out long result) => Live().TryGetInt64(this, out result);

        /// <summary>Değeri <c>ulong</c> olarak, kayıpsız okumayı dener.</summary>
        /// <param name="result">Başarılıysa değer.</param>
        /// <returns>Değer negatif olmayan bir tamsayıysa ve <c>ulong</c>'a sığıyorsa <c>true</c>.</returns>
        public bool TryGetUInt64(out ulong result) => Live().TryGetUInt64(this, out result);

        /// <summary>Sayının kayıpsız ondalık metnini döndürür (kültürden bağımsız, <c>.</c> ayracı).</summary>
        /// <returns>Örn. <c>18446744073709551615</c>, <c>1.0</c>.</returns>
        public string GetNumberText() => Live().GetNumberText(this);

        /// <summary>Dizge değerini döndürür.</summary>
        /// <returns>Dizge.</returns>
        public string GetString() => Live().GetString(this);

        /// <summary>Mantıksal değeri döndürür.</summary>
        /// <returns><c>true</c> ya da <c>false</c>.</returns>
        public bool GetBool() => Live().GetBool(this);

        /// <summary>Dizinin eleman sayısını döndürür.</summary>
        public int Count => Live().Count(this);

        /// <summary>Dizinin <paramref name="index"/>'inci elemanını döndürür (kopyalamadan).</summary>
        /// <param name="index">Sıfır tabanlı sıra.</param>
        /// <returns>Eleman tutamağı.</returns>
        public JsonValue this[int index] => Live().Item(this, index);

        /// <summary>Nesnenin adı verilen özelliğini arar (büyük/küçük harf duyarlı, sıra korunur).</summary>
        /// <param name="name">Özellik adı.</param>
        /// <param name="value">Bulunduysa özellik değeri.</param>
        /// <returns>Özellik varsa <c>true</c>.</returns>
        public bool TryGetProperty(string name, out JsonValue value) => Live().TryGetProperty(this, name, out value);

        /// <summary>Nesnenin özelliklerini ayrıştırma sırasıyla döndürür.</summary>
        /// <returns>Ad ve değer çiftleri.</returns>
        public IEnumerable<KeyValuePair<string, JsonValue>> Properties() => Live().Properties(this);

        /// <summary>Değeri kompakt JSON metnine yazar.</summary>
        /// <returns>Kültürden bağımsız, boşluksuz JSON.</returns>
        public string ToJson() => Live().Write(this);

        private IJsonCodec Live()
        {
            if (Codec == null) throw new InvalidOperationException("JsonValue boş (default).");
            return Codec;
        }
    }
}
