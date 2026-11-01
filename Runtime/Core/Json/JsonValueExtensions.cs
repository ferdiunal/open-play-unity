using System;

namespace OpenPlay.Json
{
    /// <summary>
    /// <see cref="JsonValue"/> için güvenli okuyucular: tür ya da alan uyuşmazlığı <see cref="ErrorKind.Contract"/> olur.
    ///
    /// <para><b>Neden yazıldı:</b> sunucu yanıtlarını ayrıştıran kod "eksik alan", "yanlış tür" ve "sığmayan sayı" durumlarının
    /// her birinde ham <see cref="InvalidOperationException"/> yerine sır taşımayan, sabit biçimli bir hata görmelidir
    /// (spec §7 invariant 8: bilinmeyen/uyumsuz değer <c>Contract</c> hatasıdır).</para>
    /// </summary>
    public static class JsonValueExtensions
    {
        /// <summary>Değerin beklenen türde olduğunu doğrular.</summary>
        /// <param name="value">Denetlenen değer.</param>
        /// <param name="expected">Beklenen tür.</param>
        /// <returns>Aynı değer.</returns>
        /// <exception cref="OpenPlayException">Tür uyuşmazsa ya da değer boşsa (<see cref="ErrorKind.Contract"/>, <c>json_kind_mismatch</c>).</exception>
        public static JsonValue Require(this JsonValue value, JsonKind expected)
        {
            if (value.IsDefault || value.Kind != expected) throw Contract("json_kind_mismatch");
            return value;
        }

        /// <summary>Dizge değerini okur.</summary>
        /// <param name="value">Tür <see cref="JsonKind.String"/> olmalıdır.</param>
        /// <returns>Dizge.</returns>
        /// <exception cref="OpenPlayException">Tür uyuşmazsa (<see cref="ErrorKind.Contract"/>).</exception>
        public static string RequireString(this JsonValue value) => value.Require(JsonKind.String).GetString();

        /// <summary>Mantıksal değeri okur.</summary>
        /// <param name="value">Tür <see cref="JsonKind.Bool"/> olmalıdır.</param>
        /// <returns>Değer.</returns>
        /// <exception cref="OpenPlayException">Tür uyuşmazsa (<see cref="ErrorKind.Contract"/>).</exception>
        public static bool RequireBool(this JsonValue value) => value.Require(JsonKind.Bool).GetBool();

        /// <summary>Tamsayıyı <c>long</c> olarak okur.</summary>
        /// <param name="value">Tür <see cref="JsonKind.Integer"/> olmalıdır.</param>
        /// <returns>Değer.</returns>
        /// <exception cref="OpenPlayException">Tür uyuşmazsa ya da değer <c>long</c>'a sığmıyorsa (<see cref="ErrorKind.Contract"/>, <c>json_integer_out_of_range</c>).</exception>
        public static long RequireInt64(this JsonValue value)
        {
            value.Require(JsonKind.Integer);
            if (!value.TryGetInt64(out var result)) throw Contract("json_integer_out_of_range");
            return result;
        }

        /// <summary>Tamsayıyı <c>ulong</c> olarak okur.</summary>
        /// <param name="value">Tür <see cref="JsonKind.Integer"/> olmalıdır.</param>
        /// <returns>Değer.</returns>
        /// <exception cref="OpenPlayException">Tür uyuşmazsa ya da değer <c>ulong</c>'a sığmıyorsa (<see cref="ErrorKind.Contract"/>, <c>json_integer_out_of_range</c>).</exception>
        public static ulong RequireUInt64(this JsonValue value)
        {
            value.Require(JsonKind.Integer);
            if (!value.TryGetUInt64(out var result)) throw Contract("json_integer_out_of_range");
            return result;
        }

        /// <summary>Nesnenin zorunlu özelliğini okur.</summary>
        /// <param name="obj">Tür <see cref="JsonKind.Object"/> olmalıdır.</param>
        /// <param name="name">Özellik adı.</param>
        /// <returns>Özellik değeri.</returns>
        /// <exception cref="OpenPlayException">Nesne değilse ya da özellik yoksa (<see cref="ErrorKind.Contract"/>, <c>json_property_missing</c>).</exception>
        public static JsonValue RequireProperty(this JsonValue obj, string name)
        {
            obj.Require(JsonKind.Object);
            if (!obj.TryGetProperty(name, out var value)) throw Contract("json_property_missing");
            return value;
        }

        /// <summary>Nesnenin isteğe bağlı dizge özelliğini okur.</summary>
        /// <param name="obj">Tür <see cref="JsonKind.Object"/> olmalıdır.</param>
        /// <param name="name">Özellik adı.</param>
        /// <returns>Dizge; özellik yoksa ya da JSON <c>null</c> ise <c>null</c>.</returns>
        /// <exception cref="OpenPlayException">Nesne değilse ya da özellik dizge/null dışındaysa (<see cref="ErrorKind.Contract"/>).</exception>
        public static string OptionalString(this JsonValue obj, string name)
        {
            obj.Require(JsonKind.Object);
            if (!obj.TryGetProperty(name, out var value) || value.Kind == JsonKind.Null) return null;
            return value.RequireString();
        }

        /// <summary>Nesnenin isteğe bağlı <c>long</c> özelliğini okur.</summary>
        /// <param name="obj">Tür <see cref="JsonKind.Object"/> olmalıdır.</param>
        /// <param name="name">Özellik adı.</param>
        /// <returns>Değer; özellik yoksa ya da JSON <c>null</c> ise <c>null</c>.</returns>
        /// <exception cref="OpenPlayException">Nesne değilse ya da özellik sığmayan/tamsayı olmayan değerse (<see cref="ErrorKind.Contract"/>).</exception>
        public static long? OptionalInt64(this JsonValue obj, string name)
        {
            obj.Require(JsonKind.Object);
            if (!obj.TryGetProperty(name, out var value) || value.Kind == JsonKind.Null) return null;
            return value.RequireInt64();
        }

        private static OpenPlayException Contract(string code) => new OpenPlayException(ErrorKind.Contract, null, 0, code, "json.read");
    }
}
