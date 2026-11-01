using OpenPlay.Json;

namespace OpenPlay.Plugins
{
    /// <summary>
    /// Başarıyla uygulanmış bir komutun alındısı (SPEC-0198 P27).
    ///
    /// <para><b>Neden yazıldı:</b> çağıran sonucu <see cref="Body"/> (ham <see cref="JsonValue"/>; <c>int64</c> alanlar ondalık metin kalır) ile
    /// okur ve <see cref="IdempotencyKey"/> ile işlemi sonradan sorgulayabilir.</para>
    /// </summary>
    public sealed class CommandReceipt
    {
        internal CommandReceipt(string idempotencyKey, int status, JsonValue body)
        {
            IdempotencyKey = idempotencyKey;
            Status = status;
            Body = body;
        }

        /// <summary>Komutun anahtarı; anahtarsız komutta <c>null</c>.</summary>
        public string IdempotencyKey { get; }

        /// <summary>Sunucunun başarı durumu (genellikle 200).</summary>
        public int Status { get; }

        /// <summary>Çıktı gövdesi; gövdesiz başarıda <c>default</c>.</summary>
        public JsonValue Body { get; }
    }

    /// <summary>Komut sonuç sorgusunun durumu.</summary>
    public enum CommandLookupStatus
    {
        /// <summary>İşlendi (<c>200</c>); <see cref="CommandLookup.Body"/> çıktıdır.</summary>
        Committed,

        /// <summary>Hâlâ işleniyor (<c>202</c> ya da <c>409</c>).</summary>
        Pending,

        /// <summary>Bu anahtarla işlem yok (<c>404</c>).</summary>
        NotFound,

        /// <summary>Kayıt süresi doldu (<c>410</c>); sonuç artık bilinemez.</summary>
        Expired,

        /// <summary>Sunucu işlemi reddetti (<c>422</c>).</summary>
        Rejected,
    }

    /// <summary>
    /// Komut sonuç sorgusunun cevabı (SPEC-0198 P27; TS <c>PluginCommandLookup</c>).
    ///
    /// <para><b>Neden yazıldı:</b> yanıtı kaybolan komutun uygulanıp uygulanmadığı kör yeniden oynatmayla değil, aynı anahtarla sorgulanarak öğrenilir.</para>
    /// </summary>
    public sealed class CommandLookup
    {
        internal CommandLookup(CommandLookupStatus status, JsonValue body)
        {
            Status = status;
            Body = body;
        }

        /// <summary>Sorgu durumu.</summary>
        public CommandLookupStatus Status { get; }

        /// <summary>Yalnız <see cref="CommandLookupStatus.Committed"/> iken çıktı gövdesi; aksi halde <c>default</c>.</summary>
        public JsonValue Body { get; }
    }

    /// <summary>
    /// Komut hazırlama seçenekleri.
    ///
    /// <para><b>Neden yazıldı:</b> iyimser kilit (<see cref="ExpectedVersion"/>), izleme kimliği ve uygulama yeniden başlatması sonrası aynı anahtarla
    /// devam etmek için dışarıdan verilen anahtar.</para>
    /// </summary>
    public sealed class CommandOptions
    {
        /// <summary>Verilirse <c>If-Match: "&lt;sürüm&gt;"</c> olarak gönderilir (0..<c>long.MaxValue</c>).</summary>
        public long? ExpectedVersion { get; set; }

        /// <summary>Verilirse <c>x-request-id</c> (en çok 128 güvenli karakter).</summary>
        public string RequestId { get; set; }

        /// <summary>Verilirse (örn. uygulama yeniden başlatması sonrası saklanan anahtar) üretilmek yerine bu <c>Idempotency-Key</c> kullanılır (en çok 200 güvenli karakter).</summary>
        public string IdempotencyKey { get; set; }
    }
}
