using System;

namespace OpenPlay.Http
{
    /// <summary>
    /// Bir CSRF'li mutasyonun şerit davranışı (TS <c>MutationPolicy</c> portu; SPEC-0198 P25).
    ///
    /// <para><b>Neden yazıldı:</b> kimlik uçları (misafir, e-posta, parola) yanlış parola 403'ünü CSRF reddi sanıp ikinci kez
    /// göndermemeli; parola değişikliği ise yanıtı kilit bırakılmadan işlemelidir. Bu farklar çağrı başına seçenekle taşınır;
    /// boş politika (varsayılan) <c>account_banned</c> dışındaki her 403'te bir kez taze grant ile yeniden gönderir.</para>
    /// </summary>
    internal sealed class MutationPolicy
    {
        /// <summary>Varsayılan (boş) politika.</summary>
        internal static readonly MutationPolicy Default = new MutationPolicy();

        /// <summary>Kimlik uçları için: yalnız CSRF katmanı reddi (düz metin 403, döner belirteç yok) yeniden gönderilir.</summary>
        internal static MutationPolicy Identity() => new MutationPolicy { RetryOnlyCsrfRejected = true };

        /// <summary><c>true</c> ise yalnız CSRF katmanı reddi yeniden gönderilir; uç reddi 403 çağırana döner.</summary>
        internal bool RetryOnlyCsrfRejected { get; set; }

        /// <summary>Her kilit bölümünün başında (ve grant'tan sonra) çağrılır; atarsa istek gönderilmez (kapsam çiti).</summary>
        internal Action BeforeAttempt { get; set; }

        /// <summary>İstek taşımaya verilmeden hemen önce çağrılır; "gönderildi" işaretini koymak içindir.</summary>
        internal Action BeforeSend { get; set; }

        /// <summary>2xx yanıt alındığında, kilit bırakılmadan çağrılır.</summary>
        internal Action<HttpResult> AfterResponse { get; set; }
    }
}
