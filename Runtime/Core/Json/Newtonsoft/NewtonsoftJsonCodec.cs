using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace OpenPlay.Json
{
    /// <summary>
    /// <see cref="IJsonCodec"/>'in Newtonsoft.Json 13 uygulaması (P23, DESIGN §12.82). Newtonsoft'a dokunan TEK dosya.
    ///
    /// <para><b>Neden yazıldı:</b> Unity'de <c>com.unity.nuget.newtonsoft-json</c> 3.2.1 ile gelir; S1'de Linux Mono ve IL2CPP
    /// altında JSON/bellek sınamalarından geçti (U1/U2, T12; Android U6 ertelendi, D-2). Sağlam sayı ve sıra davranışı için ayrıştırma
    /// <c>JToken.Parse</c>'a bırakılmaz: bir <see cref="JsonTextReader"/> belirteçlerinden ağaç elle kurulur, böylece yinelenen anahtar,
    /// yorum, tek tırnak, tırnaksız ad, <c>NaN</c>/<c>Infinity</c>, ardıl veri ve 64'ten derin iç içelik tek geçişte reddedilir.</para>
    ///
    /// <para><b>Sayılar:</b> <c>FloatParseHandling.Decimal</c> (<c>double</c> yok), tarihler dizge kalır; tamsayı <c>long</c>'a
    /// sığmazsa <see cref="BigInteger"/> olarak <see cref="JsonKind.Integer"/> kalır; ondalık sayı <see cref="decimal"/> ile tutulur
    /// (28-29 anlamlı basamağı aşan ya da <c>decimal</c> aralığı dışındaki sayı reddedilir, sessiz yuvarlama yok; üslü yazım
    /// <c>1e2</c> ondalık metne <c>100</c> olarak normalleşir). Kopyasızlık: <see cref="JsonValue.Handle"/> doğrudan düğümdür.</para>
    /// </summary>
    public sealed class NewtonsoftJsonCodec : IJsonCodec
    {
        /// <summary>İç içelik üst sınırı.</summary>
        internal const int MaxDepth = 64;

        /// <summary>Paylaşılan, durumsuz örnek.</summary>
        public static readonly NewtonsoftJsonCodec Instance = new NewtonsoftJsonCodec();

        private NewtonsoftJsonCodec()
        {
        }

        /// <inheritdoc />
        public JsonValue Parse(string json)
        {
            if (json == null) throw Contract("json_invalid");
            try
            {
                using (var text = new StringReader(json))
                using (var reader = new JsonTextReader(text))
                {
                    reader.DateParseHandling = DateParseHandling.None;
                    reader.FloatParseHandling = FloatParseHandling.Decimal;
                    reader.MaxDepth = MaxDepth;
                    reader.SupportMultipleContent = false;
                    return Wrap(Build(reader, FloatLexemes(json)));
                }
            }
            catch (JsonException)
            {
                throw Contract("json_invalid");
            }
            catch (FormatException)
            {
                throw Contract("json_invalid");
            }
            catch (OverflowException)
            {
                throw Contract("json_invalid");
            }
        }

        private static JToken Build(JsonTextReader reader, Queue<string> floatLexemes)
        {
            JToken root = null;
            var stack = new Stack<JContainer>();
            string pendingName = null;
            while (reader.Read())
            {
                JToken created;
                switch (reader.TokenType)
                {
                    case JsonToken.StartObject:
                        created = new JObject();
                        Attach(created);
                        stack.Push((JContainer)created);
                        continue;
                    case JsonToken.StartArray:
                        created = new JArray();
                        Attach(created);
                        stack.Push((JContainer)created);
                        continue;
                    case JsonToken.EndObject:
                    case JsonToken.EndArray:
                        stack.Pop();
                        continue;
                    case JsonToken.PropertyName:
                        if (reader.QuoteChar != '"') throw Contract("json_invalid");
                        pendingName = (string)reader.Value;
                        if (((JObject)stack.Peek()).ContainsKey(pendingName)) throw Contract("json_duplicate_key");
                        continue;
                    case JsonToken.String:
                        if (reader.QuoteChar != '"') throw Contract("json_invalid");
                        Attach(new JValue((string)reader.Value));
                        continue;
                    case JsonToken.Integer:
                        if (reader.Value is long l) Attach(new JValue(l));
                        else if (reader.Value is BigInteger b) Attach(new JValue(b));
                        else throw Contract("json_invalid");
                        continue;
                    case JsonToken.Float:
                        // NaN, Infinity ve -Infinity sabitleri Newtonsoft'ta double olarak gelir: ondalık dışı her şey reddedilir.
                        if (!(reader.Value is decimal d)) throw Contract("json_invalid");
                        // Newtonsoft ondalık basamak taşmasını ya da üs alt taşmasını sessizce yuvarlar/sıfırlar (1e-30 -> 0):
                        // ham sözcükle kayıpsızlık doğrulanır.
                        if (floatLexemes.Count == 0 || !IsExact(floatLexemes.Dequeue(), d)) throw Contract("json_number_not_exact");
                        Attach(new JValue(d));
                        continue;
                    case JsonToken.Boolean:
                        Attach(new JValue((bool)reader.Value));
                        continue;
                    case JsonToken.Null:
                        Attach(JValue.CreateNull());
                        continue;
                    default:
                        // Comment, Undefined, Raw, Bytes, Date: geçerli JSON değil ya da seçeneklerle kapalı.
                        throw Contract("json_invalid");
                }
            }
            if (root == null || stack.Count != 0) throw Contract("json_invalid");
            return root;

            void Attach(JToken token)
            {
                if (stack.Count == 0)
                {
                    if (root != null) throw Contract("json_invalid");
                    root = token;
                    return;
                }
                var top = stack.Peek();
                if (top is JObject obj)
                {
                    obj.Add(pendingName, token);
                    pendingName = null;
                }
                else
                {
                    ((JArray)top).Add(token);
                }
            }
        }

        /// <inheritdoc />
        public string Write(JsonValue value)
        {
            var token = Tok(value);
            using (var text = new StringWriter(CultureInfo.InvariantCulture))
            {
                using (var writer = new JsonTextWriter(text))
                {
                    writer.Formatting = Formatting.None;
                    writer.Culture = CultureInfo.InvariantCulture;
                    WriteToken(writer, token, 1);
                }
                return text.ToString();
            }
        }

        private static void WriteToken(JsonTextWriter writer, JToken token, int depth)
        {
            switch (token)
            {
                case JObject obj:
                    if (depth > MaxDepth) throw Contract("json_too_deep");
                    writer.WriteStartObject();
                    foreach (var property in obj.Properties())
                    {
                        writer.WritePropertyName(property.Name);
                        WriteToken(writer, property.Value, depth + 1);
                    }
                    writer.WriteEndObject();
                    break;
                case JArray arr:
                    if (depth > MaxDepth) throw Contract("json_too_deep");
                    writer.WriteStartArray();
                    foreach (var item in arr) WriteToken(writer, item, depth + 1);
                    writer.WriteEndArray();
                    break;
                case JValue v:
                    switch (v.Type)
                    {
                        case JTokenType.Float:
                            // Ham ondalık metin: Newtonsoft'un "100" -> "100.0" ondalık-basamak ekleme davranışı bypass edilir.
                            writer.WriteRawValue(((decimal)v.Value).ToString(CultureInfo.InvariantCulture));
                            break;
                        case JTokenType.Null:
                            writer.WriteNull();
                            break;
                        case JTokenType.Boolean:
                        case JTokenType.String:
                        case JTokenType.Integer:
                            v.WriteTo(writer);
                            break;
                        default:
                            throw Contract("json_invalid");
                    }
                    break;
                default:
                    throw Contract("json_invalid");
            }
        }

        /// <inheritdoc />
        public JsonKind GetKind(JsonValue value)
        {
            switch (Tok(value).Type)
            {
                case JTokenType.Null: return JsonKind.Null;
                case JTokenType.Boolean: return JsonKind.Bool;
                case JTokenType.String: return JsonKind.String;
                case JTokenType.Integer: return JsonKind.Integer;
                case JTokenType.Float: return JsonKind.Decimal;
                case JTokenType.Array: return JsonKind.Array;
                case JTokenType.Object: return JsonKind.Object;
                default: throw Contract("json_invalid");
            }
        }

        /// <inheritdoc />
        public bool TryGetInt64(JsonValue value, out long result)
        {
            result = 0;
            var v = Tok(value) as JValue;
            if (v == null || v.Type != JTokenType.Integer) return false;
            switch (v.Value)
            {
                case long l:
                    result = l;
                    return true;
                case ulong u when u <= long.MaxValue:
                    result = (long)u;
                    return true;
                case BigInteger b when b >= long.MinValue && b <= long.MaxValue:
                    result = (long)b;
                    return true;
                default:
                    return false;
            }
        }

        /// <inheritdoc />
        public bool TryGetUInt64(JsonValue value, out ulong result)
        {
            result = 0;
            var v = Tok(value) as JValue;
            if (v == null || v.Type != JTokenType.Integer) return false;
            switch (v.Value)
            {
                case long l when l >= 0:
                    result = (ulong)l;
                    return true;
                case ulong u:
                    result = u;
                    return true;
                case BigInteger b when b >= 0 && b <= ulong.MaxValue:
                    result = (ulong)b;
                    return true;
                default:
                    return false;
            }
        }

        /// <inheritdoc />
        public string GetNumberText(JsonValue value)
        {
            var v = Tok(value) as JValue;
            if (v == null) throw new InvalidOperationException("JSON değeri bir sayı değil.");
            switch (v.Value)
            {
                case long l when v.Type == JTokenType.Integer: return l.ToString(CultureInfo.InvariantCulture);
                case ulong u when v.Type == JTokenType.Integer: return u.ToString(CultureInfo.InvariantCulture);
                case BigInteger b when v.Type == JTokenType.Integer: return b.ToString(CultureInfo.InvariantCulture);
                case decimal d when v.Type == JTokenType.Float: return d.ToString(CultureInfo.InvariantCulture);
                default: throw new InvalidOperationException("JSON değeri bir sayı değil.");
            }
        }

        /// <inheritdoc />
        public string GetString(JsonValue value)
        {
            var v = Tok(value) as JValue;
            if (v == null || v.Type != JTokenType.String) throw new InvalidOperationException("JSON değeri bir dizge değil.");
            return (string)v.Value;
        }

        /// <inheritdoc />
        public bool GetBool(JsonValue value)
        {
            var v = Tok(value) as JValue;
            if (v == null || v.Type != JTokenType.Boolean) throw new InvalidOperationException("JSON değeri mantıksal değil.");
            return (bool)v.Value;
        }

        /// <inheritdoc />
        public int Count(JsonValue array) => Arr(array).Count;

        /// <inheritdoc />
        public JsonValue Item(JsonValue array, int index) => Wrap(Arr(array)[index]);

        /// <inheritdoc />
        public bool TryGetProperty(JsonValue obj, string name, out JsonValue value)
        {
            if (name == null) throw new ArgumentNullException(nameof(name));
            if (Obj(obj).TryGetValue(name, StringComparison.Ordinal, out var token))
            {
                value = Wrap(token);
                return true;
            }
            value = default(JsonValue);
            return false;
        }

        /// <inheritdoc />
        public IEnumerable<KeyValuePair<string, JsonValue>> Properties(JsonValue obj)
        {
            var o = Obj(obj);
            return Enumerate(o);
        }

        private IEnumerable<KeyValuePair<string, JsonValue>> Enumerate(JObject o)
        {
            foreach (var property in o.Properties())
            {
                yield return new KeyValuePair<string, JsonValue>(property.Name, Wrap(property.Value));
            }
        }

        /// <inheritdoc />
        public JsonValue Null() => Wrap(JValue.CreateNull());

        /// <inheritdoc />
        public JsonValue Bool(bool value) => Wrap(new JValue(value));

        /// <inheritdoc />
        public JsonValue Int64(long value) => Wrap(new JValue(value));

        /// <inheritdoc />
        public JsonValue UInt64(ulong value) => Wrap(new JValue(value));

        /// <inheritdoc />
        public JsonValue NumberText(string text)
        {
            if (!IsJsonNumber(text, out var integral)) throw Contract("json_invalid_number");
            if (integral)
            {
                if (long.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var l)) return Wrap(new JValue(l));
                return Wrap(new JValue(BigInteger.Parse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture)));
            }
            if (!decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) || !IsExact(text, d)) throw Contract("json_invalid_number");
            return Wrap(new JValue(d));
        }

        /// <inheritdoc />
        public JsonValue String(string value)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));
            return Wrap(new JValue(value));
        }

        /// <inheritdoc />
        public JsonValue Array(IReadOnlyList<JsonValue> items)
        {
            if (items == null) throw new ArgumentNullException(nameof(items));
            var arr = new JArray();
            for (var i = 0; i < items.Count; i++) arr.Add(Tok(items[i]));
            return Wrap(arr);
        }

        /// <inheritdoc />
        public JsonValue Object(IReadOnlyList<KeyValuePair<string, JsonValue>> properties)
        {
            if (properties == null) throw new ArgumentNullException(nameof(properties));
            var obj = new JObject();
            for (var i = 0; i < properties.Count; i++)
            {
                var name = properties[i].Key;
                if (name == null) throw new ArgumentNullException(nameof(properties));
                if (obj.ContainsKey(name)) throw Contract("json_duplicate_key");
                obj.Add(name, Tok(properties[i].Value));
            }
            return Wrap(obj);
        }

        // Dizge dışındaki ondalık/üslü sayı sözcüklerini (nokta, e ya da E içerenler) görünüş sırasıyla toplar.
        private static Queue<string> FloatLexemes(string json)
        {
            var result = new Queue<string>();
            var i = 0;
            while (i < json.Length)
            {
                var c = json[i];
                if (c == '"')
                {
                    i++;
                    while (i < json.Length && json[i] != '"')
                    {
                        i += json[i] == '\\' ? 2 : 1;
                    }
                    i++;
                }
                else if (c == '-' || (c >= '0' && c <= '9'))
                {
                    var start = i;
                    while (i < json.Length && IsNumberChar(json[i])) i++;
                    var lexeme = json.Substring(start, i - start);
                    if (lexeme.IndexOf('.') >= 0 || lexeme.IndexOf('e') >= 0 || lexeme.IndexOf('E') >= 0) result.Enqueue(lexeme);
                }
                else
                {
                    i++;
                }
            }
            return result;
        }

        private static bool IsNumberChar(char c) => (c >= '0' && c <= '9') || c == '-' || c == '+' || c == '.' || c == 'e' || c == 'E';

        // Sözcüğün sayısal değeri decimal ile tam eşit mi (mantis x 10^üs; sondaki sıfırlar normalleştirilir)?
        private static bool IsExact(string lexeme, decimal d)
        {
            try
            {
                var i = 0;
                var negative = false;
                if (lexeme[0] == '-')
                {
                    negative = true;
                    i = 1;
                }
                var digits = new StringBuilder();
                var fraction = 0;
                var seenDot = false;
                var exponent = 0;
                for (; i < lexeme.Length; i++)
                {
                    var c = lexeme[i];
                    if (c >= '0' && c <= '9')
                    {
                        digits.Append(c);
                        if (seenDot) fraction++;
                    }
                    else if (c == '.')
                    {
                        seenDot = true;
                    }
                    else
                    {
                        exponent = int.Parse(lexeme.Substring(i + 1), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
                        break;
                    }
                }
                var m1 = BigInteger.Parse(digits.ToString(), CultureInfo.InvariantCulture);
                if (negative) m1 = -m1;
                var e1 = exponent - fraction;

                var bits = decimal.GetBits(d);
                var m2 = (new BigInteger((uint)bits[2]) << 64) | (new BigInteger((uint)bits[1]) << 32) | new BigInteger((uint)bits[0]);
                if (bits[3] < 0) m2 = -m2;
                var e2 = -((bits[3] >> 16) & 0xFF);

                Normalize(ref m1, ref e1);
                Normalize(ref m2, ref e2);
                return m1 == m2 && e1 == e2;
            }
            catch (FormatException)
            {
                return false;
            }
            catch (OverflowException)
            {
                return false;
            }
        }

        private static void Normalize(ref BigInteger mantissa, ref int exponent)
        {
            if (mantissa.IsZero)
            {
                exponent = 0;
                return;
            }
            while (mantissa % 10 == 0)
            {
                mantissa /= 10;
                exponent++;
            }
        }

        // JSON sayı sözcüğü: -? (0 | [1-9][0-9]*) (. [0-9]+)? ([eE] [+-]? [0-9]+)?  (Regex yasak, elle taranır).
        private static bool IsJsonNumber(string s, out bool integral)
        {
            integral = false;
            if (string.IsNullOrEmpty(s)) return false;
            var i = 0;
            if (s[i] == '-') i++;
            if (i >= s.Length) return false;
            if (s[i] == '0')
            {
                i++;
            }
            else if (s[i] >= '1' && s[i] <= '9')
            {
                while (i < s.Length && s[i] >= '0' && s[i] <= '9') i++;
            }
            else
            {
                return false;
            }
            integral = true;
            if (i < s.Length && s[i] == '.')
            {
                integral = false;
                i++;
                var start = i;
                while (i < s.Length && s[i] >= '0' && s[i] <= '9') i++;
                if (i == start) return false;
            }
            if (i < s.Length && (s[i] == 'e' || s[i] == 'E'))
            {
                integral = false;
                i++;
                if (i < s.Length && (s[i] == '+' || s[i] == '-')) i++;
                var start = i;
                while (i < s.Length && s[i] >= '0' && s[i] <= '9') i++;
                if (i == start) return false;
            }
            return i == s.Length;
        }

        private JsonValue Wrap(JToken token) => new JsonValue(this, token);

        private JToken Tok(JsonValue value)
        {
            if (value.IsDefault) throw new InvalidOperationException("JsonValue boş (default).");
            if (!ReferenceEquals(value.Codec, this) || !(value.Handle is JToken token))
            {
                throw new InvalidOperationException("JsonValue başka bir kodlayıcıya ait.");
            }
            return token;
        }

        private JArray Arr(JsonValue value) => Tok(value) as JArray ?? throw new InvalidOperationException("JSON değeri bir dizi değil.");

        private JObject Obj(JsonValue value) => Tok(value) as JObject ?? throw new InvalidOperationException("JSON değeri bir nesne değil.");

        private static OpenPlayException Contract(string code) => new OpenPlayException(ErrorKind.Contract, null, 0, code, "json.codec");
    }
}
