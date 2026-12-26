# Open Play SDK (Unity)

`com.openplay.sdk`: Open Play'e Unity'den bağlanan C# istemcisi (REST + WebSocket). Misafir ve e-posta/şifre oturumu, oturumun
yeniden başlatmalar arası geri yüklenmesi, eşleştirme ve odalar, oyun sunucusuz maç aktarımı, plugin komutları ve sorguları, realtime soketi.

> Sürüm 0.2.0. Yayımlanana kadar aşağıdaki kurulum adımlarında `0.1.0` yazın: ilk kesim (0.1.0) GitHub Packages'ta yayımlandı (2026-11-01, `ferdiunal/open-play-unity` `v0.1.0`). Yalnız **Unity 6000.6.7f1** hedeflenir; başka editör sürümleri doğrulanmadı.
>
> Kurulum kanıtı: 2026-11-01'de temiz bir Unity 6000.6.7f1 projesi `com.openplay.sdk@0.1.0`'ı `https://npm.pkg.github.com/@ferdiunal` kayıt defterinden çözdü ve 0 derleme hatasıyla açtı (Editor çıkış 0; kilit girdisi `source registry`). Kanıt: kaynak depoda `sdks/unity/spike~/results/install_proof_github.json`.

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
     "dependencies": { "com.openplay.sdk": "0.2.0" },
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
https://github.com/ferdiunal/open-play-unity.git#v0.2.0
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

## Eşleştirme ve odalar

Ortamda `match` eklentisi (1.1.0 ya da 1.2.0) bağlı olmalıdır; aktarım için `relay` de gerekir. Üç yüzey vardır:

| Üye | Ne yapar |
|---|---|
| `client.Match` | Parti, kuyruk, kabul, bilet, geçmiş, derece ve sıralama. `StartPolling()` durumu 2 saniyede bir sorar; `MatchFound`, `MatchReady`, `QueueStopped`, `StateChanged` olaylarını yükseltir |
| `client.Rooms` | Oda listesi (süzgeçli), kurma, katılma, hızlı katılma, ayrılma, atma, bitirme, kapatma; host için `StartHeartbeat`, konuk için `StartSeatWatch` |
| `client.CreateRelayRoom()` | Oyun sunucusu olmadan maç: host durum yayınlar (`PublishState`), konuklar girdi gönderir (`PublishInput`) |

```csharp
var room = await client.Rooms.QuickJoinOrCreateAsync(new RoomOptions { Name = "Benim odam", Mode = "duel", Map = "arena", Build = "1.4.0" });
var relay = client.CreateRelayRoom();
relay.HostState += body => { /* host'un durumu (JSON metni) */ };
relay.GuestInput += (player, body) => { /* yalnız host'ta: bir konuğun girdisi */ };
relay.RoomLost += error => { /* bağlantı geri gelmedi */ };
await relay.JoinAsync(room);
if (relay.IsHost) client.Rooms.StartHeartbeat(room.RoomId, () => RoomPhase.Live, relay);
else client.Rooms.StartSeatWatch(room.RoomId);
```

- Her gövde en çok 3072 baytlık (UTF-8) bir metindir; JSON olması gerekmez. `PublishState`/`PublishInput` hat doluyken `false` döner; bir sonraki durum zaten daha yenidir.
- Sunucunun ret nedenleri `MatchReasons` içindedir: `catch (OpenPlayException e) when (e.IsRejection(MatchReasons.RoomFull))`.
- Odadan çıkarken önce `relay.Leave()`, sonra `Rooms.LeaveAsync` (host için `CloseAsync` ya da `FinishAsync`) çağırın.
- `build`, `mode`, `map`, `freeSeats`, `withoutPassword`, `withParty` alanları yalnız siz doldurursanız gönderilir. `QuickJoinAsync` ve bu alanlar sunucuda `match` 1.2.0 ister.

Tam örnek: Samples > **Room Match** (`Samples~/RoomMatch`).

### Akıcı çizim ve hat kalitesi

- `NetClock`: durumları kısa bir gecikmeyle çizmek için saat. Gelen her durumda `Observe`, her karede `Advance` çağırın; saat geri gitmez.
- `client.Realtime.LinkMeter`: gidiş-dönüş süresi, oynama, trafik ve hat kalitesi.
- **Kötü hat denemesi:** `options.Realtime = new RealtimeOptions { SimulateLink = new LinkSimulation { LatencyMs = 60, JitterMs = 20, LossPercent = 1 } }`. Yalnız editörde ve geliştirme derlemesinde vardır; yayın derlemesinde `Create` hata verir.

### Adanmış oyun sunucusu

`MatchServer`, adanmış bir Unity sunucusunun Open Play'e kaydolmasını, 5 saniyede bir kalp atışı göndermesini, atanan maçı almasını, biletleri tüketmesini ve sonucu yazmasını sağlar.
`MatchTicketVerifier` bileti ağ olmadan denetler (HMAC-SHA256, sabit süreli karşılaştırma).

```csharp
var config = MatchServerConfig.FromEnvironment(); // CRX_API_URL, CRX_ENVIRONMENT_ID, CRX_SERVER_KEY, CRX_REGION, CRX_BUILD, CRX_ENDPOINT_ENET ...
var server = MatchServer.Create(config, OpenPlayUnity.Options(config.BaseUrl, config.EnvironmentId));
server.AssignmentReceived += assignment => { /* haritayı yükle, sonra ReadyAsync */ };
await server.RegisterAsync();
```

**Sunucu anahtarı bir sırdır:** oyuncuya giden derlemeye koymayın; yalnız sunucunun ortam değişkeninden okuyun. `CRX_SERVER_ID` verilmezse her açılışta yeni bir kimlik üretilir. WebGL'de çalışmaz.

## Tanılama ve profil

- `options.Diagnostics = e => Debug.Log(e);` istekleri, yeniden denemeleri, realtime durumunu ve çerçeveleri bildirir. Belirteç, gövde, kimlik ve sorgu metni taşımaz. Dinleyicinin attığı hata SDK'yı etkilemez.
- Sunucu bir işlemi `Deprecation` başlığıyla işaretlerse işlem başına bir kez `deprecated` olayı gelir.
- İstekler `User-Agent: OpenPlay-Unity/<sürüm>` taşır (WebGL dışında; tarayıcı buna izin vermez). WebSocket bağlantısı bu başlığı taşımaz.
- `options.Profile = "player-2";` aynı bilgisayarda ayrı bir oyuncu saklar (küçük harf, rakam, `_`, `-`; en çok 32). Boşken saklanan anahtarlar öncekiyle aynıdır. WebGL'de oturum çerezi tarayıcıda ortaktır, profil onu ayırmaz.
- Bir ping 10 saniyede yanıtlanmazsa bağlantı kapatılıp yeniden açılır (`heartbeat_timeout`). Tarayıcı kipinde bu süre uygulanmaz.

## WebGL

WebGL oynatıcısında SDK **tarayıcı kipine** geçer (`OpenPlayUnity.Options(...)` bunu kendisi seçer): HTTP `UnityWebRequest` ile, realtime tarayıcının WebSocket'i ile (küçük bir jslib köprüsü) gider ve
oturum çerezlerini tarayıcı yönetir (SDK `Cookie`, `Origin`, `Authorization` ya da `User-Agent` başlığı koymaz; her mutasyon `x-csrf-token` taşır).

- **Yalnız aynı origin:** oyun sayfası ve Open Play API'si aynı kökten (şema + ana makine + port) sunulmalıdır; sunucudaki CORS desteğini (CHG-0900) bu SDK kullanmaz (TD-861). Farklı origin yapılandırması `Configuration` hatası verir
  (`webgl_cross_origin_unsupported`), sessizce başarısız olmaz.
- **Gizli sekme:** bağlantının kalp atışı JS zamanlayıcısıyla sürer, bu yüzden sekme arka plana alınınca bağlantı açık kalır (TD-873). Gizliyken gelen mesajlar ve HTTP tamamlanmaları Unity karesini bekler
  ve sekme görünür olunca işlenir (TD-1114). `Application.runInBackground` kapalıyken oyun döngüsü gizli sekmede durur; SDK kalp atışı yine sürer. Oyununuz gizliyken de ilerlemeliyse
  `Application.runInBackground = true` yapın.
- **Çok sekme:** aynı origin'deki birden fazla sekme tek çerez kavanozunu paylaşır; ikinci sekmedeki giriş birincinin oturum çerezini değiştirir (TD-1114).
- Yalnız Unity 6000.6.7f1 ve Chrome (headless, Playwright) ile ölçüldü; Firefox ve Safari doğrulanmadı.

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
| WebGL (aynı origin) | R | 2026-11-01 BasicLogin WebGL oynatıcısı gerçek Open Play API'sine karşı: misafir ve e-posta girişi, plugin sorgusu, realtime `Ready`, katılım ve girdi onayı `Applied`; 35 sn gizli sekmede kalp atışı sürdü (negatif kontrol kırmızı). Chrome yalnız |

## Bilinen sınırlar

- Yanıt sıkıştırması (permessage-deflate) yok (TD-860).
- WebGL yalnız aynı origin'de çalışır; gizliyken HTTP/alım kare bekler, çok sekme tek çerez kavanozunu paylaşır (TD-1114).
- Android/iOS/macOS oynatıcı koşuları yapılmadı.
- `PlayerPrefsSecretStore` **güvenli depo değildir** (düz metin `PlayerPrefs`; Keychain/Keystore yok, TD-890): üretimde kendi `ISecretStore` uygulamanızı verin.
- Unity 2022.3 doğrulanmadı (`package.json` `unity` alanı yalnız alt sınırdır).
- Sunucu anahtarıyla yalnız maç sunucusu işlemleri vardır (`MatchServer`); yönetici işlemleri pakette yoktur.
- 0.2.0 ile gelen maç yüzeyi yalnız `dotnet` ile sınandı; Unity Editor, IL2CPP ve WebGL oynatıcısında ölçülmedi.

## Doğrulama araçları

`tools~/package_check.py meta` ve `compile` Unity batchmode ile `.meta` kapısını ve örnek dahil derlemeyi denetler (koordinatör koşar). Bunlar ve kurulum kanıtı betiği (`tools~/install_proof.py`) kaynak depodadır; yayımlanan pakete girmez.

Bu paket Mirror'dan uyarlanmış parçalar içerir (MIT): `Runtime/THIRD-PARTY-NOTICES.md`.

**API başvurusu:** https://open-play.b4klabs.dev/docs/sdk/unity/ (kaynak yorumlardan üretilir: `python3 scripts/build_sdk_reference.py`).
