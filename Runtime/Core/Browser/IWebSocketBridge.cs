using System;

namespace OpenPlay.Browser
{
    /// <summary>
    /// Tarayıcının <c>WebSocket</c>'ine çıkış kapısı (SPEC-0198 P40, DESIGN §12.86); WebGL'de jslib köprüsü, testte sahte köprü arkasındadır.
    ///
    /// <para><b>Neden yazıldı:</b> WebGL'de <c>System.Net.WebSockets</c> çalışmaz; soket JS'de yaşar ve mesaj dizgeleri JS'de tutulur. Soket mantığı
    /// (kuyruk, 256 KiB sınırı, kapanış, zaman aşımı) Unity'siz <see cref="BridgedRealtimeSocket"/>'tedir ve bu arayüzle <c>dotnet test</c>
    /// altında sınanır; yalnız ince yapıştırıcı (<c>WebGlSocketBridge</c>) Unity'ye bağlıdır.</para>
    ///
    /// <para><b>Sözleşme:</b> (1) Kimlikler pozitif tam sayıdır ve bir kimlik kapanıştan sonra YENİDEN KULLANILMAZ; (2) olaylar yalnız
    /// <see cref="Connect"/>'ten sonra ve kimlik serbest bırakılana kadar gelir, tüketici kendi kimliği dışındakileri yok sayar (köprü tek
    /// ve paylaşımlıdır); (3) <see cref="Send"/> eşzamanlıdır (JS <c>ws.send</c> eşzamanlıdır), sonuç 0 (kuyruğa alındı) ya da -1 (açık değil);
    /// (4) <see cref="MessageReady"/> geldiğinde ileti <see cref="TakeMessage"/> ile ÇEKİLİR (çağrı iletiyi tüketir; ikili çerçeve ve bilinmeyen
    /// kimlik <c>null</c> döner); (5) <see cref="Abort"/> el sıkışmasız keser, kimliği serbest bırakır ve bir daha olay göndermez;
    /// (6) olay geri çağrıları ana makinenin kendi turunda, kare beklemeden çalışabilir.</para>
    /// </summary>
    public interface IWebSocketBridge
    {
        /// <summary>Bağlantı açıldı: <c>(kimlik, sunucunun seçtiği alt protokol)</c>.</summary>
        event Action<int, string> Opened;

        /// <summary>Yeni bir ileti çekilmeye hazır: <c>(kimlik)</c>.</summary>
        event Action<int> MessageReady;

        /// <summary>Bağlantı kapandı: <c>(kimlik, kapanış kodu, neden)</c>; açılmadan kapanış da bununla bildirilir.</summary>
        event Action<int, int, string> Closed;

        /// <summary>Taşıma hatası: <c>(kimlik)</c>; tarayıcı ayrıntı vermez, ardından normalde <see cref="Closed"/> gelir.</summary>
        event Action<int> Errored;

        /// <summary>Bir soket kimliği ayırır (henüz bağlanmaz).</summary>
        /// <param name="url"><c>ws</c>/<c>wss</c> adresi.</param>
        /// <param name="subProtocol">İstenen alt protokol.</param>
        /// <returns>Pozitif kimlik; ayrılamazsa -1.</returns>
        int Create(string url, string subProtocol);

        /// <summary>Upgrade'i başlatır; sonuç <see cref="Opened"/> ya da <see cref="Closed"/> olayıyla gelir.</summary>
        /// <param name="id"><see cref="Create"/>'in kimliği.</param>
        void Connect(int id);

        /// <summary>Tek bir metin iletisini gönderir (eşzamanlı).</summary>
        /// <param name="id">Soket kimliği.</param>
        /// <param name="text">İletinin metni.</param>
        /// <returns>0 kuyruğa alındı; -1 soket açık değil ya da kimlik bilinmiyor.</returns>
        int Send(int id, string text);

        /// <summary>Kapanış el sıkışmasını başlatır; bitişi <see cref="Closed"/> ile bildirilir.</summary>
        /// <param name="id">Soket kimliği.</param>
        /// <param name="code">WebSocket kapanış kodu.</param>
        /// <param name="reason">Kapanış nedeni.</param>
        void Close(int id, int code, string reason);

        /// <summary>El sıkışmasız keser, kimliği serbest bırakır; sonrasında olay gelmez.</summary>
        /// <param name="id">Soket kimliği.</param>
        void Abort(int id);

        /// <summary>Sıradaki iletiyi çeker.</summary>
        /// <param name="id">Soket kimliği.</param>
        /// <returns>İletinin metni; kuyruk boşsa, çerçeve ikiliyse ya da kimlik bilinmiyorsa <c>null</c>.</returns>
        string TakeMessage(int id);
    }
}
