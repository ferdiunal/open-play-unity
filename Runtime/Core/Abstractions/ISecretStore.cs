using System.Threading;
using System.Threading.Tasks;

namespace OpenPlay.Support
{
    /// <summary>
    /// Kalıcı sırların (misafir bootstrap sırrı, yenileme belirteci) deposu.
    ///
    /// <para><b>Neden yazıldı:</b> SDK sırları diske kendisi yazmaz; Unity'de <c>PlayerPrefs</c> ("güvenli depo DEĞİL" etiketli),
    /// testte bellek ya da hatalı depo bağlanır (DESIGN §12.82).</para>
    ///
    /// <para><b>Sözleşme:</b> anahtar opak dizgedir (<c>guest-bootstrap:v1:...</c>, <c>refresh:v1:...</c>); değer asla günlüğe,
    /// istisna iletisine ya da <c>ToString()</c>'e girmez; olmayan anahtar için <see cref="GetAsync"/> <c>null</c> döner; her işlem
    /// başarısız olabilir ya da geç dönebilir (çağıran <c>SecretVault</c> bunu 3 sn zaman aşımıyla yutar).</para>
    /// </summary>
    public interface ISecretStore
    {
        /// <summary>Anahtarın değerini okur.</summary>
        /// <param name="key">Opak anahtar.</param>
        /// <param name="cancellationToken">İptal belirteci.</param>
        /// <returns>Değer ya da yoksa <c>null</c>.</returns>
        Task<string> GetAsync(string key, CancellationToken cancellationToken);

        /// <summary>Anahtara değer yazar (varsa üzerine).</summary>
        /// <param name="key">Opak anahtar.</param>
        /// <param name="value">Saklanacak sır.</param>
        /// <param name="cancellationToken">İptal belirteci.</param>
        /// <returns>Yazma bitince tamamlanan görev.</returns>
        Task SetAsync(string key, string value, CancellationToken cancellationToken);

        /// <summary>Anahtarı siler (yoksa sessizce başarılı).</summary>
        /// <param name="key">Opak anahtar.</param>
        /// <param name="cancellationToken">İptal belirteci.</param>
        /// <returns>Silme bitince tamamlanan görev.</returns>
        Task ClearAsync(string key, CancellationToken cancellationToken);
    }
}
