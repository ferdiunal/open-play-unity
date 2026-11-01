# Değişiklik günlüğü

Bu dosya `com.openplay.sdk` paketinin kullanıcıya dönük değişikliklerini tutar. Depo kaydı (`CHG-…`) için kök `CHANGELOG.md`'ye bakın.

## [0.1.0] — yayımlanmadı

- İlk kullanılabilir kesim: misafir ve e-posta/şifre oturumu, oturum geri yükleme/yenileme/kapatma, plugin komut ve sorguları, realtime soketi.
- `OpenPlay.Unity` yapıştırıcısı: ana iş parçacığı pompası, `Update` zamanlayıcısı, `PlayerPrefs` deposu, varsayılan taşıma.
- `Samples~/BasicLogin` örneği.
- WebGL tarayıcı kipi (aynı origin): `UnityWebRequest` taşıması, jslib WebSocket köprüsü, JS zamanlayıcılı kalp atışı; `com.unity.modules.unitywebrequest` bağımlılığı. WebGL oynatıcı koşusu henüz yapılmadı (doğrulanmadı).
- Dağıtım: GitHub Packages npm kayıt defteri (`publishConfig`), `files` izin listesi (yalnız `Runtime`, `Tests`, `Samples~`, belgeler ve `pin.json` paketlenir), README'de kurulum adımları; kurulum kanıtı bekliyor (G-U10).
- Yalnız Unity 6000.6.7f1 derleme denetimi hedeflenir; diğer editör sürümleri ve platformlar doğrulanmadı.
