using System.Collections.Generic;

namespace OpenPlay.Json
{
    /// <summary>
    /// JSON dikişi: çekirdeğin bütün JSON okuma/yazma gereksinimi bu arayüzdedir (P23, DESIGN §12.82).
    ///
    /// <para><b>Neden yazıldı:</b> Unity'de JSON kitaplığı seçimi platforma göre değişebilir (Newtonsoft varsayılan; Android
    /// U6 doğrulaması ertelendi, D-2). Arayüz, kitaplık değişse de çekirdeğin ve üretilmiş bağlamanın değişmemesini sağlar.</para>
    ///
    /// <para><b>Uygulayıcının uyması gereken sözleşme:</b> (1) hiçbir tamsayı <c>double</c>'dan geçmez; <c>long</c>/<c>ulong</c>
    /// sınırları ve bunları aşan tamsayılar <see cref="JsonKind.Integer"/> olarak kayıpsız kalır; (2) ondalık sayılar kayıpsız
    /// ondalık metin olarak taşınır, temsil edilemeyen değer reddedilir (sessiz yuvarlama yok); (3) yinelenen nesne anahtarı,
    /// ardıl veri, yorum, <c>NaN</c>/<c>Infinity</c>, taşan üs ve 64'ten derin iç içelik <see cref="ErrorKind.Contract"/>
    /// ile reddedilir; (4) tarih benzeri dizgeler dizge kalır; (5) yazım kompakt ve kültürden bağımsızdır; (6) nesne özellik
    /// sırası korunur; (7) okuma düğümü kopyalamaz (aynı düğüme aynı <see cref="JsonValue.Handle"/> ile erişilir);
    /// (8) kendisine ait olmayan bir <see cref="JsonValue"/> verilirse <see cref="System.InvalidOperationException"/> atar.</para>
    /// </summary>
    public interface IJsonCodec
    {
        /// <summary>Metni ayrıştırır.</summary>
        /// <param name="json">Tek bir JSON değeri.</param>
        /// <returns>Kök değer.</returns>
        /// <exception cref="OpenPlayException">Metin geçersizse ya da sözleşmeyi bozarsa (<see cref="ErrorKind.Contract"/>).</exception>
        JsonValue Parse(string json);

        /// <summary>Değeri kompakt JSON metnine yazar.</summary>
        /// <param name="value">Yazılacak değer.</param>
        /// <returns>Kültürden bağımsız, boşluksuz JSON.</returns>
        /// <exception cref="OpenPlayException">Değer 64'ten derin iç içeyse (<see cref="ErrorKind.Contract"/>).</exception>
        string Write(JsonValue value);

        /// <summary>Değerin türünü döndürür.</summary>
        /// <param name="value">Okunan değer.</param>
        /// <returns>JSON türü.</returns>
        JsonKind GetKind(JsonValue value);

        /// <summary>Tamsayıyı <c>long</c> olarak kayıpsız okumayı dener.</summary>
        /// <param name="value">Okunan değer.</param>
        /// <param name="result">Başarılıysa değer.</param>
        /// <returns>Değer tamsayıysa ve <c>long</c>'a sığıyorsa <c>true</c>.</returns>
        bool TryGetInt64(JsonValue value, out long result);

        /// <summary>Tamsayıyı <c>ulong</c> olarak kayıpsız okumayı dener.</summary>
        /// <param name="value">Okunan değer.</param>
        /// <param name="result">Başarılıysa değer.</param>
        /// <returns>Değer negatif olmayan tamsayıysa ve <c>ulong</c>'a sığıyorsa <c>true</c>.</returns>
        bool TryGetUInt64(JsonValue value, out ulong result);

        /// <summary>Sayının kayıpsız ondalık metnini döndürür.</summary>
        /// <param name="value">Tür <see cref="JsonKind.Integer"/> ya da <see cref="JsonKind.Decimal"/> olmalıdır.</param>
        /// <returns>Kültürden bağımsız metin.</returns>
        string GetNumberText(JsonValue value);

        /// <summary>Dizge değerini döndürür.</summary>
        /// <param name="value">Tür <see cref="JsonKind.String"/> olmalıdır.</param>
        /// <returns>Dizge.</returns>
        string GetString(JsonValue value);

        /// <summary>Mantıksal değeri döndürür.</summary>
        /// <param name="value">Tür <see cref="JsonKind.Bool"/> olmalıdır.</param>
        /// <returns>Değer.</returns>
        bool GetBool(JsonValue value);

        /// <summary>Dizinin eleman sayısı.</summary>
        /// <param name="array">Tür <see cref="JsonKind.Array"/> olmalıdır.</param>
        /// <returns>Eleman sayısı.</returns>
        int Count(JsonValue array);

        /// <summary>Dizinin bir elemanı (kopyasız).</summary>
        /// <param name="array">Tür <see cref="JsonKind.Array"/> olmalıdır.</param>
        /// <param name="index">Sıfır tabanlı sıra.</param>
        /// <returns>Eleman tutamağı.</returns>
        JsonValue Item(JsonValue array, int index);

        /// <summary>Nesne özelliğini arar.</summary>
        /// <param name="obj">Tür <see cref="JsonKind.Object"/> olmalıdır.</param>
        /// <param name="name">Özellik adı (büyük/küçük harf duyarlı).</param>
        /// <param name="value">Bulunduysa değer.</param>
        /// <returns>Özellik varsa <c>true</c>.</returns>
        bool TryGetProperty(JsonValue obj, string name, out JsonValue value);

        /// <summary>Nesne özelliklerini sırayla döndürür.</summary>
        /// <param name="obj">Tür <see cref="JsonKind.Object"/> olmalıdır.</param>
        /// <returns>Ad ve değer çiftleri.</returns>
        IEnumerable<KeyValuePair<string, JsonValue>> Properties(JsonValue obj);

        /// <summary>JSON <c>null</c> kurar.</summary>
        /// <returns>Null değeri.</returns>
        JsonValue Null();

        /// <summary>Mantıksal değer kurar.</summary>
        /// <param name="value">Değer.</param>
        /// <returns>Mantıksal değer.</returns>
        JsonValue Bool(bool value);

        /// <summary><c>long</c> tamsayı kurar.</summary>
        /// <param name="value">Değer.</param>
        /// <returns>Tamsayı değeri.</returns>
        JsonValue Int64(long value);

        /// <summary><c>ulong</c> tamsayı kurar.</summary>
        /// <param name="value">Değer.</param>
        /// <returns>Tamsayı değeri.</returns>
        JsonValue UInt64(ulong value);

        /// <summary>Sayıyı kayıpsız ondalık metinden kurar.</summary>
        /// <param name="text">Geçerli bir JSON sayı sözcüğü.</param>
        /// <returns>Sayı değeri.</returns>
        /// <exception cref="OpenPlayException">Metin geçerli bir JSON sayısı değilse ya da kayıpsız temsil edilemiyorsa (<see cref="ErrorKind.Contract"/>).</exception>
        JsonValue NumberText(string text);

        /// <summary>Dizge kurar.</summary>
        /// <param name="value">Dizge; boş olamaz (<c>null</c> değil).</param>
        /// <returns>Dizge değeri.</returns>
        JsonValue String(string value);

        /// <summary>Dizi kurar.</summary>
        /// <param name="items">Elemanlar (sıra korunur).</param>
        /// <returns>Dizi değeri.</returns>
        JsonValue Array(IReadOnlyList<JsonValue> items);

        /// <summary>Nesne kurar.</summary>
        /// <param name="properties">Ad ve değer çiftleri (sıra korunur, ad yinelenemez).</param>
        /// <returns>Nesne değeri.</returns>
        /// <exception cref="OpenPlayException">Ad yinelenirse (<see cref="ErrorKind.Contract"/>).</exception>
        JsonValue Object(IReadOnlyList<KeyValuePair<string, JsonValue>> properties);
    }
}
