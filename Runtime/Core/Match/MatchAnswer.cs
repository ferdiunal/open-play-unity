using System;
using System.Collections.Generic;
using System.Globalization;
using OpenPlay.Json;

namespace OpenPlay.Match
{
    /// <summary>
    /// Reads one object of an answer. A field the SDK does not know is ignored and a missing one gets a neutral value, so an older or newer server does not break
    /// the game; only an id without which the answer is useless is required.
    /// </summary>
    internal readonly struct MatchAnswer
    {
        private readonly JsonValue _value;

        internal MatchAnswer(JsonValue value)
        {
            _value = value;
        }

        internal static MatchAnswer Of(JsonValue value)
        {
            if (value.IsDefault || value.Kind != JsonKind.Object) throw Invalid();
            return new MatchAnswer(value);
        }

        internal JsonValue Raw => _value;

        internal static OpenPlayException Invalid() => new OpenPlayException(ErrorKind.Contract, null, 1, "match_answer_invalid", "match.read");

        internal string Text(string name) => TryText(name) ?? string.Empty;

        internal string TryText(string name)
        {
            return Has(name, JsonKind.String, out var value) ? value.GetString() : null;
        }

        internal bool Flag(string name) => Has(name, JsonKind.Bool, out var value) && value.GetBool();

        internal int Int(string name)
        {
            return Has(name, JsonKind.Integer, out var value) && value.TryGetInt64(out var number) && number >= int.MinValue && number <= int.MaxValue ? (int)number : 0;
        }

        /// <summary>A 64-bit integer: decimal text on the wire; a JSON integer is read too.</summary>
        internal long? TryLong(string name)
        {
            if (Has(name, JsonKind.String, out var text)) return TryParseLong(text.GetString(), out var parsed) ? parsed : (long?)null;
            return Has(name, JsonKind.Integer, out var number) && number.TryGetInt64(out var value) ? value : (long?)null;
        }

        internal long Long(string name) => TryLong(name) ?? 0;

        internal Guid? TryId(string name)
        {
            return TryParseId(TryText(name), out var id) ? id : (Guid?)null;
        }

        internal Guid Id(string name) => TryId(name) ?? Guid.Empty;

        internal Guid RequireId(string name) => TryId(name) ?? throw Invalid();

        internal T Enum<T>(string name, WireEnum<T> wire, T fallback) where T : struct => wire.Read(TryText(name), fallback);

        internal MatchAnswer? Child(string name)
        {
            return Has(name, JsonKind.Object, out var value) ? new MatchAnswer(value) : (MatchAnswer?)null;
        }

        /// <summary>Whether the field is there and not <c>null</c>.</summary>
        internal bool Has(string name) => !_value.IsDefault && _value.TryGetProperty(name, out var value) && value.Kind != JsonKind.Null;

        internal bool HasList(string name) => Has(name, JsonKind.Array, out _);

        /// <summary>The objects of a list; anything else in it is skipped.</summary>
        internal List<T> List<T>(string name, Func<MatchAnswer, T> read) where T : class
        {
            var items = new List<T>();
            if (!Has(name, JsonKind.Array, out var array)) return items;
            var count = array.Count;
            for (var i = 0; i < count; i++)
            {
                var item = array[i];
                var decoded = item.Kind == JsonKind.Object ? read(new MatchAnswer(item)) : null;
                if (decoded != null) items.Add(decoded);
            }
            return items;
        }

        /// <summary>The ids of a list, each one once.</summary>
        internal List<Guid> Ids(string name)
        {
            var ids = new List<Guid>();
            if (!Has(name, JsonKind.Array, out var array)) return ids;
            var count = array.Count;
            for (var i = 0; i < count; i++)
            {
                if (array[i].Kind == JsonKind.String && TryParseId(array[i].GetString(), out var id) && !ids.Contains(id)) ids.Add(id);
            }
            return ids;
        }

        internal static bool TryParseId(string text, out Guid id)
        {
            id = Guid.Empty;
            return text != null && Guid.TryParseExact(text, "D", out id) && id != Guid.Empty;
        }

        /// <summary>Canonical decimal text of a signed 64-bit integer: no sign for zero, no leading zeros, no plus.</summary>
        internal static bool TryParseLong(string text, out long value)
        {
            return long.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value)
                && string.Equals(value.ToString(CultureInfo.InvariantCulture), text, StringComparison.Ordinal);
        }

        private bool Has(string name, JsonKind kind, out JsonValue value)
        {
            value = default;
            return !_value.IsDefault && _value.TryGetProperty(name, out value) && value.Kind == kind;
        }
    }
}
