using System;
using OpenPlay.Session;
using OpenPlay.Unity;
using UnityEngine;

namespace OpenPlay.Samples
{
    /// <summary>
    /// Open Play'e misafir olarak giriş yapan en küçük örnek.
    ///
    /// <para><b>Neden yazıldı:</b> "paketi ekledim, şimdi ne yapacağım?" sorusunun cevabı: bir <c>GameObject</c>'e bu bileşeni
    /// ekleyin, <c>baseUrl</c> ve <c>environmentId</c> alanlarını doldurun, oyuna girin. Bileşen önce kayıtlı oturumu geri
    /// yüklemeyi dener (<c>RestoreAsync</c>), oturum yoksa misafir oturumu açar (<c>SignInGuestAsync</c>) ve durumu konsola yazar.
    /// Parola, belirteç ve çerez günlüğe girmez.</para>
    /// <para><see cref="allowInsecureTransport"/> yalnız yerel geliştirme içindir (<c>http://localhost</c>); varsayılan <c>false</c>,
    /// üretimde <c>https</c> kullanılır.</para>
    /// </summary>
    public sealed class BasicLogin : MonoBehaviour
    {
        [SerializeField] private string baseUrl = "https://api.example.com";
        [SerializeField] private string environmentId = "";
        [SerializeField] private bool allowInsecureTransport = false;

        private OpenPlayClient _client;

        private async void Start()
        {
            try
            {
                var options = OpenPlayUnity.Options(new Uri(baseUrl), Guid.Parse(environmentId));
                options.AllowInsecureTransport = allowInsecureTransport;
                _client = OpenPlayClient.Create(options);
                _client.Session.StateChanged += state => Debug.Log("[BasicLogin] oturum durumu: " + state.Status);

                var state = await _client.Session.RestoreAsync();
                if (state.Status != SessionStatus.Authenticated) state = await _client.Session.SignInGuestAsync();
                Debug.Log("[BasicLogin] hazır: " + state.Status + ", misafir=" + state.IsGuest + ", ad=" + state.DisplayName);
            }
            catch (OpenPlayException ex)
            {
                Debug.LogError("[BasicLogin] Open Play hatası: " + ex.Kind + " (" + ex.Code + ")");
            }
            catch (Exception ex) when (ex is FormatException || ex is UriFormatException)
            {
                Debug.LogError("[BasicLogin] baseUrl ya da environmentId geçersiz.");
            }
        }

        private async void OnDestroy()
        {
            if (_client != null) await _client.DisposeAsync();
        }
    }
}
