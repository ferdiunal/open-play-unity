using System;

namespace OpenPlay.Transport
{
    /// <summary>
    /// Bir <c>OpenPlayClient</c>'in kullandığı taşıma çifti.
    ///
    /// <para><b>Neden yazıldı:</b> HTTP taşıması tek örnektir ama WebSocket her yeniden bağlanmada yeni örnek ister
    /// (<see cref="IRealtimeSocket"/> bir bağlantı içindir); bu yüzden soket bir fabrika olarak verilir.</para>
    /// </summary>
    public sealed class TransportSet
    {
        /// <summary>Taşıma çiftini oluşturur.</summary>
        /// <param name="http">REST taşıması; boş olamaz.</param>
        /// <param name="createSocket">Her çağrıda yeni <see cref="IRealtimeSocket"/> üreten fabrika; boş olamaz.</param>
        /// <exception cref="ArgumentNullException">Herhangi biri <c>null</c> ise.</exception>
        public TransportSet(IHttpTransport http, Func<IRealtimeSocket> createSocket)
            : this(http, createSocket, CookieMode.Manual)
        {
        }

        /// <summary>Taşıma çiftini çerez kipiyle oluşturur (WebGL tarayıcı kümesi <see cref="CookieMode.Browser"/> verir).</summary>
        /// <param name="http">REST taşıması; boş olamaz.</param>
        /// <param name="createSocket">Her çağrıda yeni <see cref="IRealtimeSocket"/> üreten fabrika; boş olamaz.</param>
        /// <param name="cookieMode">Çerez/başlık kipi; varsayılan kurucu <see cref="CookieMode.Manual"/> kullanır.</param>
        /// <exception cref="ArgumentNullException">Herhangi biri <c>null</c> ise.</exception>
        public TransportSet(IHttpTransport http, Func<IRealtimeSocket> createSocket, CookieMode cookieMode)
        {
            Http = http ?? throw new ArgumentNullException(nameof(http));
            CreateSocket = createSocket ?? throw new ArgumentNullException(nameof(createSocket));
            CookieMode = cookieMode;
        }

        /// <summary>REST taşıması.</summary>
        public IHttpTransport Http { get; }

        /// <summary>Her çağrıda yeni bir soket örneği üreten fabrika.</summary>
        public Func<IRealtimeSocket> CreateSocket { get; }

        /// <summary>Çerez/başlık kipi (<see cref="Transport.CookieMode.Manual"/> yerel, <see cref="Transport.CookieMode.Browser"/> WebGL).</summary>
        public CookieMode CookieMode { get; }
    }
}
