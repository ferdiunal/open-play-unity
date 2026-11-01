using System;
using System.Text;

namespace OpenPlay.Realtime
{
    /// <summary>
    /// <see cref="RealtimeClient"/>'in gözlemlenebilir yaşam döngüsü fazı (SPEC-0198 P29).
    ///
    /// <para><b>Neden yazıldı:</b> oyun arayüzü bağlantı fazını enum ile okur (AGENTS §11); TS'in <c>backoff</c>/<c>recovering</c> fazları
    /// burada <see cref="Reconnecting"/> altında, <c>reauthRequired</c>/<c>upgradeRequired</c> ise <see cref="Idle"/> + <see cref="RealtimeClient.LastError"/> olarak görünür.</para>
    /// </summary>
    public enum RealtimeConnectionState
    {
        /// <summary>Bağlı değil (hiç bağlanılmadı, bağlantı başarısız, kimlik/protokol reddi ya da yeniden deneme bütçesi bitti); <see cref="RealtimeClient.ConnectAsync"/> yeniden denenebilir.</summary>
        Idle,

        /// <summary><c>POST /v1/realtime/tickets</c> ile tek kullanımlık bilet alınıyor.</summary>
        Ticketing,

        /// <summary>WebSocket upgrade yapılıyor.</summary>
        Connecting,

        /// <summary><c>Authenticate</c> gönderildi, <c>Ready</c> bekleniyor.</summary>
        Authenticating,

        /// <summary>Kimlik doğrulandı; abonelik açılabilir ve girdi gönderilebilir.</summary>
        Ready,

        /// <summary>Soket koptu; yeniden bağlanma beklemede ya da sürüyor.</summary>
        Reconnecting,

        /// <summary>Sunucu AFK kesmesi (4100 <c>idle_timeout</c>); kendiliğinden yeniden bağlanılmaz, <see cref="RealtimeClient.ConnectAsync"/> sürdürür.</summary>
        IdleClosed,

        /// <summary>İstemci kapatıldı; terminal.</summary>
        Closed,
    }

    /// <summary>
    /// Son soket kapanışının güvenli özeti (TS <c>RealtimeCloseInfo</c> portu).
    ///
    /// <para><b>Neden yazıldı:</b> uygulama soketin NEDEN düştüğünü (ağ 1006, sunucu AFK 4100, kendi protokol kapatmamız) ayırt edebilsin; ham olay,
    /// bilet ya da iç istisna taşınmaz. Neden metni denetim karakterlerinden arındırılır ve en çok <see cref="MaxReasonLength"/> karakterdir.</para>
    /// </summary>
    public sealed class RealtimeCloseInfo
    {
        /// <summary>Kapanış nedeninin en büyük uzunluğu.</summary>
        public const int MaxReasonLength = 120;

        internal RealtimeCloseInfo(int code, string reason, bool local)
        {
            Code = code;
            Reason = Sanitize(reason);
            Local = local;
        }

        /// <summary>WebSocket kapanış kodu.</summary>
        public int Code { get; }

        /// <summary>Denetim karakteri içermeyen, sınırlı kapanış nedeni; boşsa <c>null</c>.</summary>
        public string Reason { get; }

        /// <summary><c>true</c> ise soketi bu istemci kapattı (protokol ihlali, zaman aşımı vb.), <c>false</c> ise uzak uç ya da ağ.</summary>
        public bool Local { get; }

        /// <summary>Kod ve neden.</summary>
        /// <returns>Örn. <c>RealtimeCloseInfo(code=4100, local=False)</c>.</returns>
        public override string ToString() => "RealtimeCloseInfo(code=" + Code.ToString(System.Globalization.CultureInfo.InvariantCulture) + ", local=" + Local + ")";

        private static string Sanitize(string reason)
        {
            if (string.IsNullOrEmpty(reason)) return null;
            var builder = new StringBuilder(Math.Min(reason.Length, MaxReasonLength));
            for (var i = 0; i < reason.Length && builder.Length < MaxReasonLength; i++)
            {
                var c = reason[i];
                if (c < 0x20 || c == 0x7f) continue;
                builder.Append(c);
            }
            return builder.Length == 0 ? null : builder.ToString();
        }
    }
}
