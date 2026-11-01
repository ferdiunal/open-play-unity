using System;
using System.Collections.Generic;
using System.Text;
using OpenPlay.Json;

namespace OpenPlay.Plugins
{
    /// <summary>
    /// Plugin isteklerinin elle yazılmış doğrulayıcıları ve sorgu dizgesi kodlayıcısı (SPEC-0198 P27; TS <c>validPluginPath</c> / <c>appendQuery</c> portu).
    ///
    /// <para><b>Neden yazıldı:</b> yol, anahtar adı ve başlık değerleri ağa çıkmadan karakter taramasıyla doğrulanır (<c>Regex</c> kullanılmaz: Global Constraints).
    /// Sorgu dizgesi <c>URLSearchParams</c> ile aynı biçimdedir (boşluk <c>+</c>, <c>*-._</c> ve harf/rakam dışı <c>%XX</c>).</para>
    /// </summary>
    internal static class PluginPaths
    {
        internal const int MaxQueryDepth = 64;

        /// <summary>Sunucudaki şema artifact'ının yol şablonu (<c>{plugin_id}</c> yerine pin'deki eklenti kimliği konur); kapsam denetimi (<c>check_unity_scope.py</c>) şablonu kaynakta tam literal olarak arar.</summary>
        internal const string SchemaPathTemplate = "/v1/plugins/{plugin_id}/schema";

        /// <summary><c>^/v1/[A-Za-z0-9_./{}-]+$</c>, <c>//</c> yok, <c>.</c>/<c>..</c> parçası yok.</summary>
        internal static bool IsValidPath(string path)
        {
            if (path == null || path.Length < 5 || path.Length > 2048 || !path.StartsWith("/v1/", StringComparison.Ordinal)) return false;
            for (var i = 4; i < path.Length; i++)
            {
                var c = path[i];
                var ok = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_' || c == '.' || c == '/' || c == '{' || c == '}' || c == '-';
                if (!ok) return false;
            }
            if (path.IndexOf("//", StringComparison.Ordinal) >= 0) return false;
            foreach (var segment in path.Split('/'))
            {
                if (segment == "." || segment == "..") return false;
            }
            return true;
        }

        /// <summary>Yazdırılabilir ASCII (boşluksuz) 1..<paramref name="max"/> karakter.</summary>
        internal static bool IsSafeToken(string value, int max)
        {
            if (value == null || value.Length < 1 || value.Length > max) return false;
            for (var i = 0; i < value.Length; i++)
            {
                if (value[i] < 0x21 || value[i] > 0x7e) return false;
            }
            return true;
        }

        /// <summary><c>[A-Za-z0-9._:-]{1,max}</c>.</summary>
        internal static bool IsSafeIdentifier(string value, int max)
        {
            if (value == null || value.Length < 1 || value.Length > max) return false;
            for (var i = 0; i < value.Length; i++)
            {
                var c = value[i];
                var ok = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '.' || c == '_' || c == ':' || c == '-';
                if (!ok) return false;
            }
            return true;
        }

        /// <summary>Küçük harf onaltılık 64 karakter.</summary>
        internal static bool IsSha256(string value)
        {
            if (value == null || value.Length != 64) return false;
            for (var i = 0; i < value.Length; i++)
            {
                var c = value[i];
                if (!((c >= '0' && c <= '9') || (c >= 'a' && c <= 'f'))) return false;
            }
            return true;
        }

        /// <summary><c>^[A-Za-z][A-Za-z0-9_.-]{0,127}$</c>.</summary>
        internal static bool IsQueryKey(string key)
        {
            if (key == null || key.Length < 1 || key.Length > 128) return false;
            var first = key[0];
            if (!((first >= 'a' && first <= 'z') || (first >= 'A' && first <= 'Z'))) return false;
            for (var i = 1; i < key.Length; i++)
            {
                var c = key[i];
                var ok = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_' || c == '.' || c == '-';
                if (!ok) return false;
            }
            return true;
        }

        /// <summary>Rastgele 16 bayttan küçük harf UUID v4 üretir.</summary>
        internal static string NewUuid(OpenPlay.Support.IRandomSource random)
        {
            var bytes = new byte[16];
            random.Fill(bytes);
            bytes[6] = (byte)((bytes[6] & 0x0f) | 0x40);
            bytes[8] = (byte)((bytes[8] & 0x3f) | 0x80);
            var text = new StringBuilder(36);
            for (var i = 0; i < 16; i++)
            {
                if (i == 4 || i == 6 || i == 8 || i == 10) text.Append('-');
                text.Append("0123456789abcdef"[bytes[i] >> 4]);
                text.Append("0123456789abcdef"[bytes[i] & 0x0f]);
            }
            return text.ToString();
        }

        /// <summary>
        /// Girdi nesnesini <c>?k=v&amp;...</c> dizgesine çevirir (TS <c>appendQuery</c>): <c>null</c>/boş değer sorgusuz; nesne dışı girdi,
        /// güvensiz anahtar adı <see cref="ErrorKind.Contract"/>; değer <c>null</c> → <c>"null"</c>, dizge/mantıksal/sayı kendi metni, dizi/nesne sıralı kanonik JSON.
        /// </summary>
        internal static string BuildQuery(JsonValue input, string operation)
        {
            if (input.IsDefault || input.Kind == JsonKind.Null) return string.Empty;
            if (input.Kind != JsonKind.Object) throw Contract("plugin_query_input_invalid", operation);
            var text = new StringBuilder();
            foreach (var pair in input.Properties())
            {
                if (!IsQueryKey(pair.Key)) throw Contract("plugin_query_key_invalid", operation);
                text.Append(text.Length == 0 ? '?' : '&');
                text.Append(EncodeForm(pair.Key, operation));
                text.Append('=');
                text.Append(EncodeForm(QueryValue(pair.Value, operation), operation));
            }
            return text.ToString();
        }

        /// <summary><c>application/x-www-form-urlencoded</c> kodlaması (<c>URLSearchParams</c> ile aynı).</summary>
        internal static string EncodeForm(string value, string operation)
        {
            byte[] bytes;
            try
            {
                bytes = new UTF8Encoding(false, true).GetBytes(value);
            }
            catch (EncoderFallbackException)
            {
                throw Contract("plugin_query_text_invalid", operation);
            }
            var text = new StringBuilder(bytes.Length + 8);
            foreach (var b in bytes)
            {
                var c = (char)b;
                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '*' || c == '-' || c == '.' || c == '_') text.Append(c);
                else if (c == ' ') text.Append('+');
                else
                {
                    text.Append('%');
                    text.Append("0123456789ABCDEF"[b >> 4]);
                    text.Append("0123456789ABCDEF"[b & 0x0f]);
                }
            }
            return text.ToString();
        }

        private static string QueryValue(JsonValue value, string operation)
        {
            switch (value.Kind)
            {
                case JsonKind.Null: return "null";
                case JsonKind.String: return value.GetString();
                case JsonKind.Bool: return value.GetBool() ? "true" : "false";
                case JsonKind.Integer:
                case JsonKind.Decimal: return value.GetNumberText();
                default: return Canonical(value, 1, operation);
            }
        }

        /// <summary>Nesne anahtarları sıralı (ordinal) kompakt JSON; sayılar kayıpsız metin.</summary>
        internal static string Canonical(JsonValue value, int depth, string operation)
        {
            if (depth > MaxQueryDepth) throw Contract("plugin_query_too_deep", operation);
            switch (value.Kind)
            {
                case JsonKind.Null: return "null";
                case JsonKind.Bool: return value.GetBool() ? "true" : "false";
                case JsonKind.Integer:
                case JsonKind.Decimal: return value.GetNumberText();
                case JsonKind.String: return value.Codec.String(value.GetString()).ToJson();
                case JsonKind.Array:
                {
                    var parts = new List<string>(value.Count);
                    for (var i = 0; i < value.Count; i++) parts.Add(Canonical(value[i], depth + 1, operation));
                    return "[" + string.Join(",", parts) + "]";
                }
                case JsonKind.Object:
                {
                    var entries = new List<KeyValuePair<string, JsonValue>>(value.Properties());
                    entries.Sort((a, b) => string.CompareOrdinal(a.Key, b.Key));
                    var parts = new List<string>(entries.Count);
                    foreach (var entry in entries)
                    {
                        parts.Add(value.Codec.String(entry.Key).ToJson() + ":" + Canonical(entry.Value, depth + 1, operation));
                    }
                    return "{" + string.Join(",", parts) + "}";
                }
                default: throw Contract("plugin_query_value_invalid", operation);
            }
        }

        private static OpenPlayException Contract(string code, string operation) => new OpenPlayException(ErrorKind.Contract, null, 0, code, operation);
    }
}
