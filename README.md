# Open Play SDK (Unity)

`com.openplay.sdk`: Open Play'e Unity'den bağlanan C# istemcisi (REST + WebSocket). Misafir ve e-posta/şifre oturumu, oturumun
yeniden başlatmalar arası geri yüklenmesi, plugin komutları ve sorguları, realtime soketi.

> Durum: ilk kullanılabilir kesim (0.1.0), yayımlanmadı. Yalnız **Unity 6000.6.7f1** hedeflenir; başka editör sürümleri doğrulanmadı.
>
> Kurulum kanıtı: bekliyor (G-U10). GitHub Packages'a henüz yayın yapılmadı; gerçek Unity ↔ GitHub çözümlemesi ölçülünce bu satır kanıt dosyasına (`install_proof_github.json`) atıf yapacak. Aşağıdaki kayıt defteri adımları o zamana kadar belgedir, ölçüm değil.

## Kurulum

### GitHub Packages (özel kayıt defteri)

Paket `https://npm.pkg.github.com/@ferdiunal` adresindeki GitHub Packages npm kayıt defterinden gelir. Paket adı kapsamsızdır (`com.openplay.sdk`; Unity `@kapsam/ad`
biçimini kabul etmez), kapsam kayıt defteri adresindedir.

1. **Kimlik:** GitHub herkese açık paketlerde bile belirteç ister. Kullanıcı klasörünüzde `~/.upmconfig.toml` dosyası oluşturun (belirteç bir sırdır: depoya koymayın, günlüğe yazmayın;
   `read:packages` yetkili klasik belirteç beklenir, ince ayarlı belirteç ölçülmedi):

   ```toml
   [npmAuth."https://npm.pkg.github.com/@ferdiunal"]
   token = "<read:packages yetkili belirteç>"
   alwaysAuth = true
   ```

2. **Proje manifest'i:** oyun projesinin `Packages/manifest.json` dosyasına kapsamlı kayıt defterini ve bağımlılığı ekleyin:

   ```json
   {
     "dependencies": { "com.openplay.sdk": "0.1.0" },
     "scopedRegistries": [
       { "name": "Open Play", "url": "https://npm.pkg.github.com/@ferdiunal", "scopes": ["com.openplay"] }
     ]
   }
   ```

3. Unity'yi açın. İki bilinen davranış: Package Manager'ın arama/listeleme arayüzünde paket **görünmez** (GitHub'ın arama uç noktası `405` döner; paket `manifest.json`'a elle yazılır) ve
   günlükte `Package 'com.openplay.sdk' has been installed without a signature` uyarısı çıkar (zararsızdır: kayıt defteri paketleri imzalamaz).

`com.unity.nuget.newtonsoft-json` 3.2.1 ve `com.unity.modules.unitywebrequest` bağımlılıkları Package Manager tarafından kendiliğinden çözülür.

### Yedek yollar

Yerel yol (geliştirme için en kolayı), oyun projesinin `Packages/manifest.json` dosyasında:

```json
{ "dependencies": { "com.openplay.sdk": "file:<yol>/sdks/unity" } }
```

Git URL (yalnız geliştirme ve kayıt defteri yolu çalışmazsa yedek; depo özel olduğundan kimlik bilgisi ister, yayın deposu `open-play-unity` oluşturulduktan sonra):

```
https://github.com/ferdiunal/open-play-unity.git#v0.1.0
```

## Hızlı başlangıç

```csharp
using System;
using OpenPlay;
using OpenPlay.Session;
using OpenPlay.Unity;
using UnityEngine;

public class Login : MonoBehaviour
{
    private async void Start()
    {
        var client = OpenPlayClient.Create(OpenPlayUnity.Options(new Uri("https://api.example.com"), Guid.Parse("<ortam-kimliği>")));
        var state = await client.Session.RestoreAsync();
        if (state.Status != SessionStatus.Authenticated) state = await client.Session.SignInGuestAsync();
        Debug.Log("hazır: " + state.Status);
    }
}
```

Tam örnek: Package Manager > Open Play SDK > Samples > **Basic Login** (`Samples~/BasicLogin`).

## WebGL

WebGL oynatıcısında SDK **tarayıcı kipine** geçer (`OpenPlayUnity.Options(...)` bunu kendisi seçer): HTTP `UnityWebRequest` ile, realtime tarayıcının WebSocket'i ile (küçük bir jslib köprüsü) gider ve
oturum çerezlerini tarayıcı yönetir (SDK `Cookie`, `Origin`, `Authorization` ya da `User-Agent` başlığı koymaz; her mutasyon `x-csrf-token` taşır).

- **Yalnız aynı origin:** oyun sayfası ve Open Play API'si aynı kökten (şema + ana makine + port) sunulmalıdır; sunucuda CORS yoktur (TD-861). Farklı origin yapılandırması `Configuration` hatası verir
  (`webgl_cross_origin_unsupported`), sessizce başarısız olmaz.
- **Gizli sekme:** bağlantının kalp atışı JS zamanlayıcısıyla sürer, bu yüzden sekme arka plana alınınca bağlantı açık kalır (TD-873). Gizliyken gelen mesajlar ve HTTP tamamlanmaları Unity karesini bekler
  ve sekme görünür olunca işlenir (TD-1114). `Application.runInBackground` kapalıyken oyun döngüsü gizli sekmede durur; SDK kalp atışı yine sürer. Oyununuz gizliyken de ilerlemeliyse
  `Application.runInBackground = true` yapın.
- **Çok sekme:** aynı origin'deki birden fazla sekme tek çerez kavanozunu paylaşır; ikinci sekmedeki giriş birincinin oturum çerezini değiştirir (TD-1114).
- Yalnız Unity 6000.6.7f1 ve Chrome ile ölçülmesi hedeflenir; Firefox ve Safari doğrulanmadı. WebGL oynatıcı koşusunun sonucu henüz kaydedilmedi (aşağıdaki tablo).

## Geliştirme taşıması

Yerel sunucu için `http://localhost:<port>` kullanılır ve `OpenPlayOptions.AllowInsecureTransport = true` gerekir (yalnız loopback
adreslerine izin verir; varsayılan `false`). Sunucuda `CRX_AUTH_TRUSTED_ORIGINS` yerel kökeni içermelidir. Üretim `https`/`wss`'dir.

## Platformlar

Düzey: **R** = Unity'de ölçüldü, **B** = yalnız belge ya da `dotnet` göstergesi, **—** = yok.

| Hedef | Düzey | Not |
|---|---|---|
| Unity 6000.6.7f1 Editör (Linux) | R | S1'de Mono ve IL2CPP ölçüldü; S2 derleme denetimi `tools~/package_check.py compile` ile |
| Windows | B | doğrulanmadı |
| macOS | B | doğrulanmadı |
| Android | B | doğrulanmadı (telefon ölçümü ertelendi, TD-1022) |
| iOS | — | doğrulanmadı |
| WebGL (aynı origin) | B | taşıma, köprü ve birim sınamaları yazıldı; WebGL oynatıcı koşusu ve gizli sekme ölçümü henüz yapılmadı, doğrulanmadı |

## Bilinen sınırlar

- Yanıt sıkıştırması (permessage-deflate) yok (TD-860).
- WebGL yalnız aynı origin'de ve oynatıcı koşusu yapılana kadar doğrulanmadı; gizliyken HTTP/alım kare bekler, çok sekme tek çerez kavanozunu paylaşır (TD-1114).
- Android/iOS/macOS oynatıcı koşuları yapılmadı.
- `PlayerPrefsSecretStore` **güvenli depo değildir** (düz metin `PlayerPrefs`; Keychain/Keystore yok, TD-890): üretimde kendi `ISecretStore` uygulamanızı verin.
- Unity 2022.3 doğrulanmadı (`package.json` `unity` alanı yalnız alt sınırdır).
- Sunucuya özel (server-key/yönetici) işlemler pakette yoktur.

## Doğrulama araçları

`tools~/package_check.py meta` ve `compile` Unity batchmode ile `.meta` kapısını ve örnek dahil derlemeyi denetler (koordinatör koşar). Bunlar ve kurulum kanıtı betiği (`tools~/install_proof.py`) kaynak depodadır; yayımlanan pakete girmez.
