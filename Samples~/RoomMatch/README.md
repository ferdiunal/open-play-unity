# Room Match örneği

**Neden var:** oyun sunucusu olmadan bir maçın nasıl kurulduğunu tek bileşenle göstermek için: oda bul ya da aç, aktarıma katıl, host durumu yayınlasın, konuklar yumuşatarak çizsin.

## Kullanım

1. Package Manager > Open Play SDK > Samples > **Room Match** > Import.
2. Boş bir `GameObject`'e `RoomMatch` bileşenini ekleyin; `baseUrl` ve `environmentId` alanlarını doldurun. `mode` ve `map`, ortamın `match` eklentisi yapılandırmasındaki adlardır.
3. Oyunu iki kez çalıştırın. Aynı bilgisayarda ikinci oyuncu için `profile` alanına başka bir ad yazın (örneğin `player-2`); yoksa iki pencere aynı oyuncu olur.
4. İlk oyuncu odayı açar ve host olur, ikincisi aynı `build` değeriyle odayı bulur. Küpü ekrandaki düğmelerle oynatın.

Sunucuda `match` ve `relay` eklentileri ortama bağlı olmalıdır.

## Neye bakmalı

- **Host** oyunun tek doğrusudur: konuklar yalnız istedikleri yönü gönderir. Host odadan çıkarsa oda kapanır.
- **`NetClock`** konuklarda durumları kısa bir gecikmeyle ve arada kalan anları tamamlayarak çizdirir.
- **Kötü hat denemesi:** editörde ve geliştirme derlemesinde `options.Realtime = new RealtimeOptions { SimulateLink = new LinkSimulation { LatencyMs = 60, JitterMs = 20, LossPercent = 1 } };`.
- Örnek maçı bitirmez; sonucu yazan çağrı `Rooms.FinishAsync`'tir.

Bu örnek Unity Editor'de çalıştırılmadı; yalnız imzaları paketin genel arayüzüne karşı derlendi.
