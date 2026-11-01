using System.Threading;
using System.Threading.Tasks;

namespace OpenPlay.Realtime
{
    /// <summary>
    /// Kimlik doğrulanmış realtime bağlantısının oyun yüzü (SPEC-0198 P29/P30).
    ///
    /// <para><b>Neden yazıldı:</b> <see cref="RealtimeClient.ConnectAsync"/> bu tutamağı döndürür; abonelik açma ve bağlantıyı kapatma buradan yapılır.
    /// Tutamak ince bir cephedir: durumu ve yaşam döngüsünü <see cref="RealtimeClient"/> yönetir, bu yüzden yeniden bağlanma sonrası aynı tutamak geçerli kalır.</para>
    /// </summary>
    public sealed class RealtimeConnection
    {
        private readonly RealtimeClient _client;

        internal RealtimeConnection(RealtimeClient client)
        {
            _client = client;
        }

        /// <summary>Şu anki bağlantı fazı.</summary>
        public RealtimeConnectionState State => _client.State;

        /// <summary>
        /// Hedefe abone olur; sunucu <c>Joined</c> verince çözülür (durumlu modülde abonelik ilk anlık görüntüye kadar <see cref="RealtimeSubscriptionState.Recovering"/>).
        /// </summary>
        /// <param name="module">Modül tanımı (üretilmiş bağlama sağlar).</param>
        /// <param name="target">Hedef (<see cref="JoinTarget"/>).</param>
        /// <param name="cancellationToken">Çağıranın bekleme iptali.</param>
        /// <returns>Abonelik.</returns>
        /// <exception cref="OpenPlayException">
        /// <see cref="ErrorKind.Realtime"/> (bağlantı hazır değil, <see cref="RealtimeConnectionState.IdleClosed"/> dahil), <see cref="ErrorKind.Backpressure"/> (64 abonelik),
        /// sunucunun hata çerçevesi eşlemesi, <see cref="ErrorKind.Disposed"/>.
        /// </exception>
        public Task<RealtimeSubscription> JoinAsync(RealtimeModuleDescriptor module, RealtimeTarget target, CancellationToken cancellationToken = default)
        {
            return _client.JoinAsync(module, target, cancellationToken);
        }

        /// <summary>Bağlantıyı kapatır (<see cref="RealtimeClient.DisposeAsync"/>); ikinci çağrı zararsızdır.</summary>
        /// <returns>Tamamlanmış görev.</returns>
        public async Task CloseAsync()
        {
            await _client.DisposeAsync();
        }
    }
}
