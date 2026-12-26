# Değişiklik günlüğü

Bu dosya `com.openplay.sdk` paketinin kullanıcıya dönük değişikliklerini tutar. Depo kaydı (`CHG-…`) için kök `CHANGELOG.md`'ye bakın.

## [0.2.0] — yayımlanmadı

- **Eşleştirme** (`client.Match`): parti, kuyruk, kabul, bilet, geçmiş, derece, sıralama ve oyuncu bildirme; 2 saniyelik yoklama ve olayları (`MatchFound`, `MatchReady`, `QueueStopped`, `StateChanged`).
- **Odalar** (`client.Rooms`): süzgeçli liste, kurma, katılma, hızlı katılma, hızlı katılma ya da kurma, ayrılma, atma, bitirme, kapatma; host kalp atışı ve koltuk izleme. `match` eklentisinin 1.1.0 ve 1.2.0 sürümleriyle çalışacak biçimde yazıldı; yeni alanlar yalnız doldurulursa gönderilir.
- **Aktarım odası** (`client.CreateRelayRoom()`): oyun sunucusu olmadan maç; host durumu, konuk girdisi, sessiz oyuncular ve kopan odanın bildirilmesi.
- **Adanmış sunucu**: `MatchServer`, `MatchServerConfig` ve ağsız bilet denetimi `MatchTicketVerifier`.
- **Akıcı çizim ve hat**: `NetClock`, `MovingAverage`, `LinkMeter`; editörde ve geliştirme derlemesinde kötü hat denemesi (`RealtimeOptions.SimulateLink`). Mirror'dan uyarlanan parçalar için `Runtime/THIRD-PARTY-NOTICES.md` eklendi (MIT).
- **Tanılama** (`OpenPlayOptions.Diagnostics`): istek, yeniden deneme, realtime durumu ve çerçeve olayları; sunucunun kullanımdan kaldırdığı işlemler için `deprecated` olayı.
- `OpenPlayOptions.Profile`: aynı bilgisayarda birden çok oyuncu. Boşken saklanan anahtarlar değişmez.
- İstekler artık `User-Agent: OpenPlay-Unity/<sürüm>` taşır (WebGL dışında); `OpenPlayOptions.UserAgent` onu yine değiştirir.
- `RealtimeOptions.MaxPendingInputs` üst sınırı 8'den 32'ye çıktı (varsayılan aynı): 20 Hz gönderen bir oyun 1,2 saniyelik kesintide girdi göndermeyi sürdürebilir.
- Ping 10 saniyede yanıtlanmazsa bağlantı kapatılıp yeniden açılır (`heartbeat_timeout`; tarayıcı kipinde uygulanmaz).
- Plugin sorguları artık POST da olabilir: `OperationDescriptor.PostQuery` ve girdili `PluginClient.QueryAsync`.
- `OpenPlayException.IsRejection(reason)`: sunucunun ret nedenini sınar.
- `Samples~/RoomMatch` örneği.
- **Düzeltme:** durumu olan ama henüz kaydı bulunmayan bir sahneye abonelik `Recovering` durumunda kalıyordu ve girdi gönderilemiyordu; artık kurtarma çerçevesiyle `Live` olur.
- **Düzeltme:** sonucu belirsiz bir plugin komutunda `ResumeAsync` hiçbir şey gönderemezse ya da 401/429 alırsa durum artık `Uncertain` kalır; önce `Prepared` oluyordu ve ilk gönderim hiç yapılmamış gibi görünüyordu.
- **Düzeltme:** bir göndericinin daha eski `(streamEpoch, revision)` taşıyan durumu artık oyuna iletilmez.
- `PlayerSession.DeleteAccountAsync(DeleteAccountInput)`: a player deletes their own account from inside the game (mirrors the TypeScript `session.deleteAccount`), including the `recent_sign_in_required` mapping.

## [0.1.0] — 2026-11-01 (GitHub Packages'a yayımlandı)

- İlk kullanılabilir kesim: misafir ve e-posta/şifre oturumu, oturum geri yükleme/yenileme/kapatma, plugin komut ve sorguları, realtime soketi.
- `OpenPlay.Unity` yapıştırıcısı: ana iş parçacığı pompası, `Update` zamanlayıcısı, `PlayerPrefs` deposu, varsayılan taşıma.
- `Samples~/BasicLogin` örneği.
- WebGL tarayıcı kipi (aynı origin): `UnityWebRequest` taşıması, jslib WebSocket köprüsü, JS zamanlayıcılı kalp atışı; `com.unity.modules.unitywebrequest` bağımlılığı. WebGL oynatıcı koşusu 2026-11-01'de yapıldı (aynı origin, Chrome); ayrıntı README'de.
- Dağıtım: GitHub Packages npm kayıt defteri (`publishConfig`), `files` izin listesi (yalnız `Runtime`, `Tests`, `Samples~`, belgeler ve `pin.json` paketlenir), README'de kurulum adımları; kurulum kanıtı 2026-11-01'de alındı (G-U10; temiz Unity 6000.6.7f1 projesi paketi kayıt defterinden çözdü).
- Yalnız Unity 6000.6.7f1 derleme denetimi hedeflenir; diğer editör sürümleri ve platformlar doğrulanmadı.
