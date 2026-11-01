using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OpenPlay.Json;
using OpenPlay.Transport;

namespace OpenPlay.Http
{
    /// <summary>
    /// Başarılı (2xx) bir REST yanıtı: durum, ham yanıt (başlıklar için) ve ayrıştırılmış JSON gövde (SPEC-0198 P25).
    ///
    /// <para><b>Neden yazıldı:</b> plugin yanıtları gövdeyle birlikte <c>x-crx-message-type</c> / <c>x-crx-schema-version</c> başlıklarını da
    /// okur; boru hattı ham gövdeyi dışarı vermez, yalnız <see cref="JsonValue"/> verir.</para>
    /// </summary>
    internal sealed class HttpResult
    {
        internal HttpResult(int status, HttpResponse raw, JsonValue body)
        {
            Status = status;
            Raw = raw;
            Body = body;
        }

        /// <summary>HTTP durum kodu (2xx).</summary>
        internal int Status { get; }

        /// <summary>Ham yanıt (yalnız başlık okumak için).</summary>
        internal HttpResponse Raw { get; }

        /// <summary>JSON gövde; 204 ya da gövdesiz kabul edilen 200'de <c>default</c>.</summary>
        internal JsonValue Body { get; }

        /// <summary>Gövde var mı.</summary>
        internal bool HasBody => !Body.IsDefault;

        /// <summary>İlk başlık değerini döndürür (büyük/küçük harf duyarsız).</summary>
        /// <param name="name">Başlık adı.</param>
        /// <returns>Değer ya da <c>null</c>.</returns>
        internal string GetHeader(string name) => Raw.GetHeader(name);
    }

    /// <summary>
    /// Bir istek/yanıt değişiminin sonucu: başarı ya da hata, ve yanıtın taşıdığı döner CSRF çifti (SPEC-0198 P25).
    ///
    /// <para><b>Neden yazıldı:</b> <see cref="CsrfLane"/> hata yanıtındaki döner çifti de benimsemeli ve 403'ün CSRF katmanı reddi mi uç reddi mi
    /// olduğuna karar vermelidir; bu bilgi <c>OpenPlayException</c> üzerinde taşınamaz (üye listesi sabittir), bu yüzden değişim sonucu
    /// istisnadan ayrı bir nesnedir.</para>
    /// </summary>
    internal sealed class HttpOutcome
    {
        internal HttpOutcome(HttpResult success, OpenPlayException failure, string rotatedToken, string rotatedCookie, bool codedError)
        {
            Success = success;
            Failure = failure;
            RotatedToken = rotatedToken;
            RotatedCookie = rotatedCookie;
            CodedError = codedError;
        }

        /// <summary>Başarılı yanıt; hata ise <c>null</c>.</summary>
        internal HttpResult Success { get; }

        /// <summary>Hata; başarı ise <c>null</c>.</summary>
        internal OpenPlayException Failure { get; }

        /// <summary>Yanıtın <c>x-csrf-token</c> başlığı (geçerliyse).</summary>
        internal string RotatedToken { get; }

        /// <summary>Yanıtın <c>Set-Cookie</c>'sindeki CSRF çerez değeri (geçerliyse).</summary>
        internal string RotatedCookie { get; }

        /// <summary>Hata gövdesi bir JSON <c>code</c> taşıyor muydu.</summary>
        internal bool CodedError { get; }

        /// <summary>
        /// 403'ün CSRF katmanı reddi olduğuna karar verir: JSON hata kodu YOK ve yanıtta döner belirteç YOK
        /// (CSRF katmanı belirteci ancak isteği kabul ettikten sonra döndürür).
        /// </summary>
        internal bool IsCsrfRejection => Failure != null && Failure.Status == 403 && !CodedError && RotatedToken == null;

        /// <summary>Hata uç işleyicisinin kararıydı mı (döner belirteç vardı: CSRF katmanı isteği kabul etmişti).</summary>
        internal bool IsEndpointRejection => Failure != null && RotatedToken != null;
    }

    /// <summary>
    /// Uç işleyicisinin reddettiği (CSRF katmanını geçmiş) hata istisnalarının işareti (TS <c>ENDPOINT_REJECTIONS</c> portu).
    ///
    /// <para><b>Neden yazıldı:</b> misafir sırrı ancak uç reddinde döndürülür, yanlış parola 403'ü CSRF reddinden ayrılır; istisnanın üye listesi
    /// sabit olduğundan işaret zayıf bir tabloda tutulur ve istisna çöpe gidince kaybolur.</para>
    /// </summary>
    internal static class EndpointRejections
    {
        private static readonly ConditionalWeakTable<OpenPlayException, object> Marks = new ConditionalWeakTable<OpenPlayException, object>();

        /// <summary>İstisnayı uç reddi olarak işaretler.</summary>
        /// <param name="error">İstisna.</param>
        internal static void Mark(OpenPlayException error)
        {
            if (error == null) return;
            Marks.GetValue(error, _ => new object());
        }

        /// <summary>İstisna uç reddi olarak işaretlendi mi.</summary>
        /// <param name="error">İstisna.</param>
        /// <returns>İşaretliyse <c>true</c>.</returns>
        internal static bool Has(Exception error)
        {
            return error is OpenPlayException typed && Marks.TryGetValue(typed, out _);
        }
    }
}
