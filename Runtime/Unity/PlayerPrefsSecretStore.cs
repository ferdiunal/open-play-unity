using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Support;
using UnityEngine;

namespace OpenPlay.Unity
{
    /// <summary>
    /// <see cref="ISecretStore"/>'un <c>PlayerPrefs</c> uygulaması. <b>GÜVENLİ DEPO DEĞİLDİR.</b>
    ///
    /// <para><b>Neden yazıldı:</b> oturum geri yükleme için sürümler arası kalıcı bir depo gerekir; <c>PlayerPrefs</c> her
    /// Unity hedefinde vardır ve geliştirme/masaüstü için yeter. Değerler düz metin olarak diske yazılır (Windows kayıt
    /// defteri, macOS plist, Linux <c>prefs</c> dosyası); işletim sistemi anahtar zinciri ya da şifreleme YOKTUR. Üretimde
    /// hassas oturum belirteci için platformun güvenli deposu (Keychain/Keystore) gereklidir (TD-890); bu sınıf adı ve
    /// belgesiyle bunu bilerek açıkça söyler.</para>
    /// <para>Anahtarlar <see cref="KeyPrefix"/> ile öneklenir (<c>openplay.</c>): oyunun kendi <c>PlayerPrefs</c> anahtarlarıyla çakışmaz.</para>
    /// </summary>
    public sealed class PlayerPrefsSecretStore : ISecretStore
    {
        /// <summary>Her anahtarın başına eklenen önek.</summary>
        public const string KeyPrefix = "openplay.";

        /// <summary>Önekli tam <c>PlayerPrefs</c> anahtarını verir (<paramref name="key"/> boş olamaz).</summary>
        public static string PrefsKey(string key)
        {
            if (string.IsNullOrEmpty(key)) throw new System.ArgumentException("key boş olamaz", nameof(key));
            return KeyPrefix + key;
        }

        /// <inheritdoc />
        public Task<string> GetAsync(string key, CancellationToken cancellationToken)
        {
            var prefsKey = PrefsKey(key);
            return Task.FromResult(PlayerPrefs.HasKey(prefsKey) ? PlayerPrefs.GetString(prefsKey) : null);
        }

        /// <inheritdoc />
        public Task SetAsync(string key, string value, CancellationToken cancellationToken)
        {
            PlayerPrefs.SetString(PrefsKey(key), value ?? string.Empty);
            PlayerPrefs.Save();
            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task ClearAsync(string key, CancellationToken cancellationToken)
        {
            PlayerPrefs.DeleteKey(PrefsKey(key));
            PlayerPrefs.Save();
            return Task.CompletedTask;
        }
    }
}
