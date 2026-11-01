namespace OpenPlay.Support
{
    /// <summary>
    /// Rastgele bayt kaynağı.
    ///
    /// <para><b>Neden yazıldı:</b> <c>Idempotency-Key</c>, yeniden bağlanma jitter'ı ve <c>requestId</c> üretimi sınamada belirlenebilir
    /// olmalıdır; varsayılan uygulama kriptografik güvenli rastgeleliktir (Görev 6).</para>
    /// </summary>
    public interface IRandomSource
    {
        /// <summary>Verilen diziyi rastgele baytlarla doldurur.</summary>
        /// <param name="buffer">Doldurulacak dizi; <c>null</c> olamaz.</param>
        void Fill(byte[] buffer);
    }
}
