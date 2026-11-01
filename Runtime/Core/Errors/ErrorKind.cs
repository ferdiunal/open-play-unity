namespace OpenPlay
{
    /// <summary>
    /// SDK hata kategorisi (spec §8.8; TS <c>ErrorKind</c> ile aynı 17 değer).
    ///
    /// <para><b>Neden yazıldı:</b> uygulama kodu iletiye bakmadan <see cref="OpenPlayException.Kind"/> ile karar verir; kategori
    /// sabittir, serbest metin değildir (AGENTS §11: enum tek gerçek kaynaktır). Yeni değer eklenince eksik <c>switch</c> kolları
    /// derleme uyarısı verir.</para>
    /// </summary>
    public enum ErrorKind
    {
        /// <summary>API hata durumu (HTTP 4xx/5xx).</summary>
        Http,

        /// <summary>Bağlantı koptu; mutasyon uygulanmış olabilir.</summary>
        Network,

        /// <summary>Toplam süre sınırı doldu.</summary>
        Timeout,

        /// <summary>Çağıran <c>CancellationToken</c> ile iptal etti.</summary>
        Cancelled,

        /// <summary>Girdi ya da yanıt pinli sözleşmeye uymuyor.</summary>
        Contract,

        /// <summary>Güvensiz ya da bozuk yapılandırma (örn. <c>http</c> taşıma, loopback dışı adres).</summary>
        Configuration,

        /// <summary>Cursor döngüsü ya da sayfa sınırı aşıldı.</summary>
        Pagination,

        /// <summary>Pin, üretim ya da dosya reddi.</summary>
        Codegen,

        /// <summary>Oyuncu oturumu yeniden doğrulama istiyor.</summary>
        Auth,

        /// <summary>Yanıt gelmeden önce sunucu işlemi uygulamış olabilir; aynı anahtarla sorgulanmalıdır.</summary>
        UnknownOutcome,

        /// <summary>Sır deposu ya da yerel saklama kullanılamıyor.</summary>
        Storage,

        /// <summary>Realtime soket ya da protokol yaşam döngüsü hatası.</summary>
        Realtime,

        /// <summary>Kuyruk ya da arabellek kapasitesi dolu; sessiz düşürme yapılmadı.</summary>
        Backpressure,

        /// <summary>Plugin şema/protokol pini istemciyle uyuşmuyor.</summary>
        UpgradeRequired,

        /// <summary>Özellik bu platformda ya da bu SDK sürümünde sunulmuyor.</summary>
        CapabilityUnavailable,

        /// <summary>İstemci kapatıldı; yeni iş başlatılamaz.</summary>
        Disposed,

        /// <summary>Kapsam ya da oturum nesli değişti; eski iş çitle durduruldu.</summary>
        ScopeChanged,
    }
}
