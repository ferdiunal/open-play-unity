using System.Threading;
using System.Threading.Tasks;

namespace OpenPlay.Transport
{
    /// <summary>
    /// Çekirdeğin HTTP'ye çıkış kapısı.
    ///
    /// <para><b>Neden yazıldı:</b> <c>OpenPlay.Core</c> platform HTTP yığınını bilmez (yerelde <c>HttpClient</c>, WebGL'de
    /// <c>UnityWebRequest</c>); oturum ve plugin mantığı bu arayüze karşı yazılır ve sahte uygulamayla sınanır (DESIGN §12.81).</para>
    ///
    /// <para><b>Sözleşme (implementer'ın uyması gerekenler):</b> (1) yönlendirme izlenmez; (2) çerez saklanmaz ya da tekrar
    /// gönderilmez, yalnız verilen <c>Cookie</c> başlığı gider; (3) <c>Set-Cookie</c> yanıt başlıklarında her değer ayrı girdidir;
    /// (4) <c>User-Agent</c> istekte yoksa eklenmez; (5) gövde sıkıştırması çözülmüş döner; (6) 4xx/5xx istisna DEĞİL normal
    /// <see cref="HttpResponse"/>'dur; (7) hata eşlemesi: zaman aşımı <c>OpenPlayException(Timeout)</c>, çağıranın iptali
    /// <see cref="System.OperationCanceledException"/>/<c>Cancelled</c>, bağlantı hatası <c>Network</c>.</para>
    /// </summary>
    public interface IHttpTransport
    {
        /// <summary>İsteği gönderir ve yanıtı döndürür.</summary>
        /// <param name="request">Gönderilecek istek.</param>
        /// <param name="cancellationToken">Çağıranın iptal belirteci.</param>
        /// <returns>HTTP yanıtı (4xx/5xx dahil).</returns>
        Task<HttpResponse> SendAsync(HttpRequest request, CancellationToken cancellationToken);
    }
}
