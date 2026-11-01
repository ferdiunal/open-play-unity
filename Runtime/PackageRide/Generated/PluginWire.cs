// Otomatik üretilmiştir — scripts/generate_unity_sdk.py (SPEC-0198 S2.6); elle düzenlenmez.
using System;
using OpCore = global::OpenPlay;
using OpJson = global::OpenPlay.Json;
using System.Collections.Generic;
using System.Globalization;

namespace OpenPlay.PackageRide
{
    /// <summary>
    /// Üretilmiş package-ride modellerinin ortak tel arayüzü (SPEC-0198 P28).
    /// Neden var: ilişkili tipler (sınıf ve birleşim) tek yoldan JSON'a çevrilsin ve boş değer yazılamasın.
    /// </summary>
    public interface IPackageRideModel
    {
        /// <summary>Modeli tel JSON'una çevirir.</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON değeri.</returns>
        OpJson.JsonValue ToJson(OpJson.IJsonCodec codec);
    }

    /// <summary>Tel metnini enum değerine çeviren dönüştürücü imzası (<c>XxxWire.TryParse</c>).</summary>
    /// <typeparam name="T">Enum türü.</typeparam>
    /// <param name="wire">Tel metni.</param>
    /// <param name="value">Çözülen değer.</param>
    /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
    internal delegate bool WireTryParse<T>(string wire, out T value);

    /// <summary>
    /// Tel kodlama ve çözme yardımcıları (SPEC-0198 P28, spec §7 invariant 5, 8): <c>int64</c> ondalık metindir ve
    /// kayan nokta türünden geçmez; <c>int32</c>/<c>uint32</c> JSON sayısıdır; kapalı <c>pattern</c> listesi elle yazılmış eşleyicilerle uygulanır (düzenli ifade motoru yok).
    /// </summary>
    internal static class PluginWire
    {
        private const string Decode = "package_ride.decode";
        private const string Encode = "package_ride.encode";

        internal static OpCore.OpenPlayException Fail(string code, string operation) => new OpCore.OpenPlayException(OpCore.ErrorKind.Contract, null, 0, code, operation);

        private static OpJson.JsonValue Need(OpJson.JsonValue value, OpJson.JsonKind kind)
        {
            if (value.IsDefault || value.Kind != kind) throw Fail("plugin_value_kind", Decode);
            return value;
        }

        private static bool IsNull(OpJson.JsonValue value)
        {
            if (value.IsDefault) throw Fail("plugin_value_kind", Decode);
            return value.Kind == OpJson.JsonKind.Null;
        }

        internal static bool ReadBool(OpJson.JsonValue value) => Need(value, OpJson.JsonKind.Bool).GetBool();

        internal static OpJson.JsonValue WriteBool(OpJson.IJsonCodec codec, bool value) => codec.Bool(value);

        private static int CodePoints(string text)
        {
            var count = 0;
            for (var i = 0; i < text.Length; i++)
            {
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1])) i++;
                count++;
            }
            return count;
        }

        private static bool IsLowerHex(char c) => (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f');

        private static void CheckString(string text, int min, int max, int pattern, string operation)
        {
            var length = CodePoints(text);
            if (length < min || length > max) throw Fail("plugin_value_invalid", operation);
            var ok = true;
            switch (pattern)
            {
                case 0:
                    break;
                case 1: // ^[0-9a-f]{64}$
                    ok = text.Length == 64;
                    for (var i = 0; ok && i < text.Length; i++) ok = IsLowerHex(text[i]);
                    break;
                case 2: // ^#[0-9a-f]{6}$
                    ok = text.Length == 7 && text[0] == '#';
                    for (var i = 1; ok && i < text.Length; i++) ok = IsLowerHex(text[i]);
                    break;
                case 3: // ^[A-Za-z0-9-]{8,64}$
                    ok = text.Length >= 8 && text.Length <= 64;
                    for (var i = 0; ok && i < text.Length; i++)
                    {
                        var c = text[i];
                        ok = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-';
                    }
                    break;
                default:
                    ok = false;
                    break;
            }
            if (!ok) throw Fail("plugin_value_invalid", operation);
        }

        internal static string ReadString(OpJson.JsonValue value, int min, int max, int pattern)
        {
            var text = Need(value, OpJson.JsonKind.String).GetString();
            CheckString(text, min, max, pattern, Decode);
            return text;
        }

        internal static OpJson.JsonValue WriteString(OpJson.IJsonCodec codec, string value, int min, int max, int pattern)
        {
            if (value == null) throw Fail("plugin_value_null", Encode);
            CheckString(value, min, max, pattern, Encode);
            return codec.String(value);
        }

        private static bool IsDecimal(string text)
        {
            if (text.Length == 0 || text.Length > 20) return false;
            var start = text[0] == '-' ? 1 : 0;
            if (start == text.Length) return false;
            if (text[start] == '0') return text.Length == 1;
            for (var i = start; i < text.Length; i++)
            {
                if (text[i] < '0' || text[i] > '9') return false;
            }
            return true;
        }

        internal static long ReadInt64(OpJson.JsonValue value, long min, long max)
        {
            var text = Need(value, OpJson.JsonKind.String).GetString();
            if (!IsDecimal(text) || !long.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number)) throw Fail("plugin_value_invalid", Decode);
            if (number < min || number > max) throw Fail("plugin_value_range", Decode);
            return number;
        }

        internal static OpJson.JsonValue WriteInt64(OpJson.IJsonCodec codec, long value, long min, long max)
        {
            if (value < min || value > max) throw Fail("plugin_value_range", Encode);
            return codec.String(value.ToString(CultureInfo.InvariantCulture));
        }

        private static long ReadNarrow(OpJson.JsonValue value, long min, long max)
        {
            Need(value, OpJson.JsonKind.Integer);
            if (!value.TryGetInt64(out var number)) throw Fail("plugin_value_range", Decode);
            if (number < min || number > max) throw Fail("plugin_value_range", Decode);
            return number;
        }

        internal static int ReadInt32(OpJson.JsonValue value, long min, long max) => (int)ReadNarrow(value, min, max);

        internal static uint ReadUInt32(OpJson.JsonValue value, long min, long max) => (uint)ReadNarrow(value, min, max);

        internal static OpJson.JsonValue WriteInt32(OpJson.IJsonCodec codec, int value, long min, long max)
        {
            if (value < min || value > max) throw Fail("plugin_value_range", Encode);
            return codec.Int64(value);
        }

        internal static OpJson.JsonValue WriteUInt32(OpJson.IJsonCodec codec, uint value, long min, long max)
        {
            if (value < min || value > max) throw Fail("plugin_value_range", Encode);
            return codec.Int64(value);
        }

        private static bool IsHex(char c) => (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');

        internal static Guid ReadUuid(OpJson.JsonValue value)
        {
            var text = Need(value, OpJson.JsonKind.String).GetString();
            var ok = text.Length == 36;
            for (var i = 0; ok && i < 36; i++) ok = (i == 8 || i == 13 || i == 18 || i == 23) ? text[i] == '-' : IsHex(text[i]);
            if (!ok || !Guid.TryParseExact(text, "D", out var guid)) throw Fail("plugin_value_invalid", Decode);
            return guid;
        }

        internal static OpJson.JsonValue WriteUuid(OpJson.IJsonCodec codec, Guid value) => codec.String(value.ToString("D", CultureInfo.InvariantCulture));

        internal static T ReadEnum<T>(OpJson.JsonValue value, WireTryParse<T> parse)
        {
            var text = Need(value, OpJson.JsonKind.String).GetString();
            if (!parse(text, out var result)) throw Fail("plugin_enum_unknown", Decode);
            return result;
        }

        internal static OpJson.JsonValue WriteEnum<T>(OpJson.IJsonCodec codec, T value, Func<T, string> toWire) => codec.String(toWire(value));

        internal static OpJson.JsonValue WriteModel(OpJson.IJsonCodec codec, IPackageRideModel model)
        {
            if (model == null) throw Fail("plugin_value_null", Encode);
            return model.ToJson(codec);
        }

        internal static OpJson.JsonValue ReadJson(OpJson.JsonValue value)
        {
            if (value.IsDefault) throw Fail("plugin_value_kind", Decode);
            return value;
        }

        internal static OpJson.JsonValue WriteJson(OpJson.JsonValue value)
        {
            if (value.IsDefault) throw Fail("plugin_value_null", Encode);
            return value;
        }

        internal static IReadOnlyList<T> ReadArray<T>(OpJson.JsonValue value, int min, int max, Func<OpJson.JsonValue, T> read)
        {
            Need(value, OpJson.JsonKind.Array);
            var count = value.Count;
            if (count < min || count > max) throw Fail("plugin_value_invalid", Decode);
            var list = new List<T>(count);
            for (var i = 0; i < count; i++) list.Add(read(value[i]));
            return list;
        }

        internal static OpJson.JsonValue WriteArray<T>(OpJson.IJsonCodec codec, IReadOnlyList<T> items, int min, int max, Func<T, OpJson.JsonValue> write)
        {
            if (items == null) throw Fail("plugin_value_null", Encode);
            if (items.Count < min || items.Count > max) throw Fail("plugin_value_invalid", Encode);
            var list = new List<OpJson.JsonValue>(items.Count);
            for (var i = 0; i < items.Count; i++) list.Add(write(items[i]));
            return codec.Array(list);
        }

        internal static IReadOnlyDictionary<string, T> ReadMap<T>(OpJson.JsonValue value, Func<OpJson.JsonValue, T> read)
        {
            Need(value, OpJson.JsonKind.Object);
            var map = new Dictionary<string, T>(StringComparer.Ordinal);
            foreach (var pair in value.Properties())
            {
                if (map.ContainsKey(pair.Key)) throw Fail("plugin_field_duplicate", Decode);
                map.Add(pair.Key, read(pair.Value));
            }
            return map;
        }

        internal static OpJson.JsonValue WriteMap<T>(OpJson.IJsonCodec codec, IReadOnlyDictionary<string, T> map, Func<T, OpJson.JsonValue> write)
        {
            if (map == null) throw Fail("plugin_value_null", Encode);
            var keys = new List<string>();
            foreach (var pair in map) keys.Add(pair.Key);
            keys.Sort(StringComparer.Ordinal);
            var list = new List<KeyValuePair<string, OpJson.JsonValue>>(keys.Count);
            foreach (var key in keys) list.Add(new KeyValuePair<string, OpJson.JsonValue>(key, write(map[key])));
            return codec.Object(list);
        }

        internal static T? ReadNullableValue<T>(OpJson.JsonValue value, Func<OpJson.JsonValue, T> read) where T : struct => IsNull(value) ? (T?)null : read(value);

        internal static T ReadNullableRef<T>(OpJson.JsonValue value, Func<OpJson.JsonValue, T> read) where T : class => IsNull(value) ? null : read(value);

        internal static OpJson.JsonValue WriteNullableValue<T>(OpJson.IJsonCodec codec, T? value, Func<T, OpJson.JsonValue> write) where T : struct => value.HasValue ? write(value.Value) : codec.Null();

        internal static OpJson.JsonValue WriteNullableRef<T>(OpJson.IJsonCodec codec, T value, Func<T, OpJson.JsonValue> write) where T : class => value == null ? codec.Null() : write(value);

        internal static string PeekTag(OpJson.JsonValue value, string name)
        {
            if (value.IsDefault || value.Kind != OpJson.JsonKind.Object) return null;
            if (!value.TryGetProperty(name, out var tag) || tag.Kind != OpJson.JsonKind.String) return null;
            return tag.GetString();
        }

        internal static bool TryDecode<T>(OpJson.JsonValue value, Func<OpJson.JsonValue, T> read, out T result)
        {
            try
            {
                result = read(value);
                return true;
            }
            catch (OpCore.OpenPlayException error) when (error.Kind == OpCore.ErrorKind.Contract)
            {
                result = default;
                return false;
            }
        }

        /// <summary>JSON nesnesini alan alan tüketen okuyucu: eksik zorunlu alan ve bilinmeyen alan reddedilir.</summary>
        internal sealed class ObjectReader
        {
            private readonly Dictionary<string, OpJson.JsonValue> _fields = new Dictionary<string, OpJson.JsonValue>(StringComparer.Ordinal);

            internal ObjectReader(OpJson.JsonValue value)
            {
                Need(value, OpJson.JsonKind.Object);
                foreach (var pair in value.Properties())
                {
                    if (_fields.ContainsKey(pair.Key)) throw Fail("plugin_field_duplicate", Decode);
                    _fields.Add(pair.Key, pair.Value);
                }
            }

            internal OpJson.JsonValue Require(string name)
            {
                if (!_fields.TryGetValue(name, out var value)) throw Fail("plugin_field_missing", Decode);
                _fields.Remove(name);
                return value;
            }

            internal bool TryTake(string name, out OpJson.JsonValue value)
            {
                if (!_fields.TryGetValue(name, out value)) return false;
                _fields.Remove(name);
                return true;
            }

            internal void RequireTag(string name, string tag)
            {
                var text = ReadString(Require(name), 0, int.MaxValue, 0);
                if (!string.Equals(text, tag, StringComparison.Ordinal)) throw Fail("plugin_tag_mismatch", Decode);
            }

            internal void Finish()
            {
                if (_fields.Count != 0) throw Fail("plugin_field_unknown", Decode);
            }
        }
    }
}
