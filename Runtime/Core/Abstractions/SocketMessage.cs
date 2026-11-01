namespace OpenPlay.Transport
{
    /// <summary><see cref="SocketMessage"/>'ın türü.</summary>
    public enum SocketMessageKind
    {
        /// <summary>Tam bir metin iletisi geldi (<see cref="SocketMessage.Text"/> dolu).</summary>
        Text,

        /// <summary>Karşı taraf bağlantıyı kapattı (<see cref="SocketMessage.CloseCode"/> ve <see cref="SocketMessage.CloseReason"/> dolu).</summary>
        Closed,
    }

    /// <summary>
    /// <see cref="IRealtimeSocket.ReceiveAsync"/>'ın döndürdüğü tek ileti ya da kapanış bildirimi.
    ///
    /// <para><b>Neden yazıldı:</b> kapanış kodu (örn. 4100 <c>idle_timeout</c>) hata değil bilgidir ve istemcinin yeniden bağlanma
    /// kararını belirler; bu yüzden istisna değil değer olarak taşınır.</para>
    /// </summary>
    public sealed class SocketMessage
    {
        private SocketMessage(SocketMessageKind kind, string text, int closeCode, string closeReason)
        {
            Kind = kind;
            Text = text;
            CloseCode = closeCode;
            CloseReason = closeReason;
        }

        /// <summary>İletinin türü.</summary>
        public SocketMessageKind Kind { get; }

        /// <summary>Metin iletisi; <see cref="SocketMessageKind.Closed"/> iken <c>null</c>.</summary>
        public string Text { get; }

        /// <summary>WebSocket kapanış kodu; <see cref="SocketMessageKind.Text"/> iken 0.</summary>
        public int CloseCode { get; }

        /// <summary>Kapanış nedeni metni; yoksa boş dizge, <see cref="SocketMessageKind.Text"/> iken <c>null</c>.</summary>
        public string CloseReason { get; }

        /// <summary>Metin iletisi oluşturur.</summary>
        /// <param name="text">İletinin metni.</param>
        /// <returns>Türü <see cref="SocketMessageKind.Text"/> olan ileti.</returns>
        public static SocketMessage FromText(string text) => new SocketMessage(SocketMessageKind.Text, text, 0, null);

        /// <summary>Kapanış bildirimi oluşturur.</summary>
        /// <param name="code">WebSocket kapanış kodu.</param>
        /// <param name="reason">Kapanış nedeni; <c>null</c> boş dizge sayılır.</param>
        /// <returns>Türü <see cref="SocketMessageKind.Closed"/> olan ileti.</returns>
        public static SocketMessage FromClose(int code, string reason) => new SocketMessage(SocketMessageKind.Closed, null, code, reason ?? string.Empty);
    }
}
