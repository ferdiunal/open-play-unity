namespace OpenPlay
{
    /// <summary>
    /// Bir mutasyonun (komut) sunucuya teslim durumu.
    ///
    /// <para><b>Neden yazıldı:</b> yanıtı kaybolan bir komutun uygulanıp uygulanmadığı belirsizdir; çağıran, güvenli yeniden
    /// denemenin (aynı <c>Idempotency-Key</c> ile sorgu) mümkün olup olmadığını bu durumdan okur (spec §7 invariant 7).</para>
    /// </summary>
    public enum DeliveryState
    {
        /// <summary>İstek hiç gönderilmedi.</summary>
        NotSent,

        /// <summary>İstek ve anahtarı hazırlandı, henüz gönderilmedi.</summary>
        Prepared,

        /// <summary>İstek yolda; sonuç henüz bilinmiyor.</summary>
        Sending,

        /// <summary>Sunucu uyguladığını doğruladı.</summary>
        Confirmed,

        /// <summary>Sunucu işlemi uygulamadan reddetti.</summary>
        Rejected,

        /// <summary>Sonuç belirsiz: işlem uygulanmış olabilir.</summary>
        Uncertain,
    }
}
