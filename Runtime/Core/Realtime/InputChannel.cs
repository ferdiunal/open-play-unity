using System;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Json;

namespace OpenPlay.Realtime
{
    /// <summary>
    /// Bir <c>Input</c> çerçevesine sunucunun verdiği onay (<c>Ack</c>).
    ///
    /// <para><b>Neden yazıldı:</b> her girdi kendi sırası ve revizyonuyla çözülür; <see cref="RealtimeAckStatus.Stale"/> ve <see cref="RealtimeAckStatus.Mismatch"/> tipli kalır
    /// ve mevcut anlık görüntüyü geçersiz kılmaz; <see cref="RealtimeAckStatus.ResyncRequired"/> otomatik tam yeniden eşitleme başlatır.</para>
    /// </summary>
    public sealed class RealtimeInputResult
    {
        internal RealtimeInputResult(RealtimeAckStatus status, long inputSeq, long? revision)
        {
            Status = status;
            InputSeq = inputSeq;
            Revision = revision;
        }

        /// <summary>Onay sonucu.</summary>
        public RealtimeAckStatus Status { get; }

        /// <summary>Onaylanan girdinin sırası (abonelik başına, <c>Join</c> sonrası 1'den).</summary>
        public long InputSeq { get; }

        /// <summary>Yeni durum revizyonu; protokolde yoksa <c>null</c>.</summary>
        public long? Revision { get; }
    }

    /// <summary>
    /// Bir aboneliğin sıkı girdi gönderim yüzü (<see cref="RealtimeSubscription.Input"/>).
    ///
    /// <para><b>Neden yazıldı:</b> girdi sırası (<c>inputSeq</c>) ve yazar dönemi (<c>sessionEpoch</c>) çağıranın değil sunucunun sahipliğindedir; çağıran yalnız yükü verir,
    /// boru hattı penceresi, jeton kovası, boyut kapısı ve sıra yönetimi <see cref="RealtimeClient"/>'tadır.</para>
    /// </summary>
    public sealed class InputChannel
    {
        private readonly RealtimeSubscription _subscription;

        internal InputChannel(RealtimeSubscription subscription)
        {
            _subscription = subscription;
        }

        /// <summary>
        /// Sıkı bir girdi gönderir ve onayını bekler. Pencere (<c>min(MaxPendingInputs, burst)</c>) ya da istemci kovası doluysa sıra numarası HARCANMADAN
        /// <see cref="ErrorKind.Backpressure"/> verir; kapı sonrası yerel hata (boyut, kodlama, gönderim) sırayı ve jetonu geri verir.
        /// </summary>
        /// <param name="payload">Girdi yükü (JSON); varsayılan değer olamaz.</param>
        /// <param name="cancellationToken">Çağıranın bekleme iptali (gönderilmiş girdiyi geri almaz).</param>
        /// <returns>Girdinin onayı.</returns>
        /// <exception cref="OpenPlayException">
        /// <see cref="ErrorKind.Backpressure"/>; <see cref="ErrorKind.Contract"/> (boyut, kötü biçimli hız üst verisi, kodlama); <see cref="ErrorKind.Realtime"/> (abonelik canlı değil);
        /// <see cref="ErrorKind.UnknownOutcome"/> (yanıt gelmeden bağlantı koptu ya da abonelik bırakıldı); <see cref="ErrorKind.Disposed"/>.
        /// </exception>
        public Task<RealtimeInputResult> SendAsync(JsonValue payload, CancellationToken cancellationToken = default)
        {
            return _subscription.Owner.SendInputAsync(_subscription, payload, cancellationToken);
        }
    }
}
