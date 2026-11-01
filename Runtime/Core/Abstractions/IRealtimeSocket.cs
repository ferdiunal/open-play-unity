using System;
using System.Threading;
using System.Threading.Tasks;

namespace OpenPlay.Transport
{
    /// <summary>
    /// <see cref="IRealtimeSocket.ConnectAsync"/>'e verilen bağlantı isteği.
    ///
    /// <para><b>Neden yazıldı:</b> yerel taşıma upgrade isteğine sabit <c>Origin</c> ve alt protokolü elle koyar (DESIGN §12.82);
    /// ikisi de çekirdekte belirlenir ve taşımaya veri olarak iner.</para>
    /// </summary>
    public sealed class RealtimeConnectRequest
    {
        /// <summary>İsteği oluşturur.</summary>
        /// <param name="url"><c>ws</c>/<c>wss</c> adresi; boş olamaz.</param>
        /// <param name="origin">Upgrade'de gönderilecek <c>Origin</c> dizgesi; boş olamaz.</param>
        /// <param name="subProtocol">İstenen alt protokol (örn. <c>openplay.realtime.v1</c>); boş olamaz.</param>
        /// <exception cref="ArgumentException">Herhangi bir alan boşsa.</exception>
        public RealtimeConnectRequest(string url, string origin, string subProtocol)
        {
            if (string.IsNullOrEmpty(url)) throw new ArgumentException("Soket adresi boş olamaz.", nameof(url));
            if (string.IsNullOrEmpty(origin)) throw new ArgumentException("Origin boş olamaz.", nameof(origin));
            if (string.IsNullOrEmpty(subProtocol)) throw new ArgumentException("Alt protokol boş olamaz.", nameof(subProtocol));
            Url = url;
            Origin = origin;
            SubProtocol = subProtocol;
        }

        /// <summary><c>ws</c>/<c>wss</c> adresi.</summary>
        public string Url { get; }

        /// <summary>Upgrade'de gönderilecek <c>Origin</c> dizgesi.</summary>
        public string Origin { get; }

        /// <summary>İstenen alt protokol.</summary>
        public string SubProtocol { get; }
    }

    /// <summary>
    /// Çekirdeğin WebSocket'e çıkış kapısı (yalnız metin iletileri).
    ///
    /// <para><b>Neden yazıldı:</b> yerelde <c>ClientWebSocket</c>, WebGL'de jslib köprüsü arkasında aynı sözleşmeyle çalışmak için.</para>
    ///
    /// <para><b>Sözleşme:</b> (1) <see cref="ReceiveAsync"/> tek seferde bir TAM metin iletisi ya da kapanış döndürür (parça birleştirme
    /// taşımanın işidir, üst sınır 256 KiB); (2) ikili çerçeve ya da sınırı aşan ileti protokol hatasıdır; (3) deflate teklif edilmez;
    /// (4) <see cref="Abort"/> bekleyen <see cref="ReceiveAsync"/>'i hemen çözer ve yeniden kullanılmaz; (5) bir örnek tek bağlantı içindir.</para>
    /// </summary>
    public interface IRealtimeSocket
    {
        /// <summary>Bağlantıyı açar (upgrade).</summary>
        /// <param name="request">Adres, <c>Origin</c> ve alt protokol.</param>
        /// <param name="cancellationToken">İptal belirteci.</param>
        /// <returns>Bağlantı kurulunca tamamlanan görev.</returns>
        Task ConnectAsync(RealtimeConnectRequest request, CancellationToken cancellationToken);

        /// <summary>Tek bir metin iletisi gönderir.</summary>
        /// <param name="text">İletinin metni.</param>
        /// <param name="cancellationToken">İptal belirteci.</param>
        /// <returns>İleti yazılınca tamamlanan görev.</returns>
        Task SendTextAsync(string text, CancellationToken cancellationToken);

        /// <summary>Sıradaki tam iletiyi ya da kapanış bildirimini bekler.</summary>
        /// <param name="cancellationToken">İptal belirteci.</param>
        /// <returns>Metin iletisi ya da kapanış.</returns>
        Task<SocketMessage> ReceiveAsync(CancellationToken cancellationToken);

        /// <summary>Kapanış el sıkışmasını başlatır.</summary>
        /// <param name="code">WebSocket kapanış kodu.</param>
        /// <param name="reason">Kapanış nedeni.</param>
        /// <param name="cancellationToken">İptal belirteci.</param>
        /// <returns>Kapanış bitince tamamlanan görev.</returns>
        Task CloseAsync(int code, string reason, CancellationToken cancellationToken);

        /// <summary>Bağlantıyı el sıkışmasız keser ve bekleyen alımı çözer.</summary>
        void Abort();
    }
}
