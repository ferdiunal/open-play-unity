# Basic Login örneği

**Neden var:** SDK'yı ekleyen bir Unity geliştiricisinin Open Play'e ilk girişini tek bileşenle görmesi için.

## Kullanım

1. Package Manager > Open Play SDK > Samples > **Basic Login** > Import.
2. Boş bir `GameObject`'e `BasicLogin` bileşenini ekleyin.
3. `baseUrl` (Open Play API kök adresi, üretimde `https`) ve `environmentId` (ortam kimliği, GUID) alanlarını doldurun.
4. Oynatın. Konsolda `[BasicLogin] hazır: Authenticated, misafir=True` satırını görmelisiniz.

Yerel geliştirmede `http://localhost:<port>` için `allowInsecureTransport` kutusunu işaretleyin ve sunucuda
`CRX_AUTH_TRUSTED_ORIGINS` içine yerel kökeni ekleyin. Üretimde bu kutu kapalı kalır.

Bu örnek Unity 6000.6.7f1 ile derleme denetiminden geçirilmek üzere yazıldı; oynatıcıda çalıştığı kanıtlanmadı.

## WebGL notu

WebGL oynatıcısında SDK tarayıcı kipine geçer: oyun sayfası ve Open Play API'si **aynı origin**'de olmalıdır (CORS yok). Sekme arka plana alınınca oyun döngüsünün durmaması için
`Application.runInBackground = true` yapın (`runInBackground` kapalıyken bağlantı kalp atışı yine sürer, ama kare bekleyen işler görünür olana dek bekler). Ayrıntı: paket `README.md` "WebGL" bölümü.
