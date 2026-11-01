using System;
using System.Text;
using OpenPlay.Json;
using OpenPlay.Transport;

namespace OpenPlay.Http
{
    /// <summary>
    /// Sunucu hata yanıtından yalnız güvenli alanları (<c>code</c>, <c>reason</c>, <c>retryable</c>) okuyan zarf (SPEC-0198 §8.8, spec §7 invariant 9).
    ///
    /// <para><b>Neden yazıldı:</b> sunucu hataları ya düz metindir (<c>permission denied</c> gibi) ya da küçük bir JSON'dur
    /// (<c>account_banned</c>, <c>module_disabled</c>). Ham gövde ve <c>message</c> SDK dışına çıkmaz: yalnız makine kodu ve gerekçe okunur,
    /// düz metin hiçbir şey vermez. <c>HasCode</c>, kodun <c>OpenPlayException.Code</c> güvenlik süzgecinden geçip geçmediğinden
    /// bağımsızdır: CSRF katmanı reddi ayrımı (<c>403</c> + JSON kodu YOK) buna bakar.</para>
    /// </summary>
    internal readonly struct ErrorEnvelope
    {
        internal const int MaxBodyBytes = 4096;

        private ErrorEnvelope(string code, string reason, bool? retryable)
        {
            Code = code;
            Reason = reason;
            Retryable = retryable;
        }

        /// <summary>Boş zarf (düz metin, bozuk ya da büyük gövde).</summary>
        internal static ErrorEnvelope Empty => default;

        /// <summary>JSON <c>code</c> alanı (dizge ise).</summary>
        internal string Code { get; }

        /// <summary>JSON <c>reason</c> alanı (dizge ise).</summary>
        internal string Reason { get; }

        /// <summary>JSON <c>retryable</c> alanı (mantıksal ise).</summary>
        internal bool? Retryable { get; }

        /// <summary>Gövde, bir <c>code</c> dizgesi taşıyan JSON nesnesi miydi.</summary>
        internal bool HasCode => Code != null;

        /// <summary>
        /// Yanıtın hata zarfını okur; JSON olmayan, 4 KiB'ı aşan ya da bozuk gövde <see cref="Empty"/> döner.
        /// </summary>
        /// <param name="response">Hata yanıtı.</param>
        /// <param name="codec">JSON dikişi.</param>
        /// <returns>Güvenli alanlar.</returns>
        internal static ErrorEnvelope Read(HttpResponse response, IJsonCodec codec)
        {
            if (response == null || response.Body.Length == 0 || response.Body.Length > MaxBodyBytes) return Empty;
            if (!IsJson(response)) return Empty;
            try
            {
                var text = new UTF8Encoding(false, true).GetString(response.Body);
                var root = codec.Parse(text);
                if (root.Kind != JsonKind.Object) return Empty;
                return new ErrorEnvelope(ReadString(root, "code"), ReadString(root, "reason"), ReadBool(root, "retryable"));
            }
            catch (Exception)
            {
                return Empty;
            }
        }

        /// <summary>Yanıtın <c>Content-Type</c> medya türü <c>application/json</c> mı (parametreler yok sayılır).</summary>
        /// <param name="response">Yanıt.</param>
        /// <returns>JSON ise <c>true</c>.</returns>
        internal static bool IsJson(HttpResponse response)
        {
            var type = response.GetHeader("content-type");
            if (type == null) return false;
            var semicolon = type.IndexOf(';');
            if (semicolon >= 0) type = type.Substring(0, semicolon);
            return string.Equals(type.Trim(), "application/json", StringComparison.OrdinalIgnoreCase);
        }

        private static string ReadString(JsonValue root, string name)
        {
            return root.TryGetProperty(name, out var v) && v.Kind == JsonKind.String ? v.GetString() : null;
        }

        private static bool? ReadBool(JsonValue root, string name)
        {
            return root.TryGetProperty(name, out var v) && v.Kind == JsonKind.Bool ? v.GetBool() : (bool?)null;
        }
    }
}
