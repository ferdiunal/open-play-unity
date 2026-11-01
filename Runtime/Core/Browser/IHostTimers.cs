namespace OpenPlay.Browser
{
    /// <summary>
    /// Ana makinenin (WebGL'de tarayıcının JS çalışma zamanı) zaman kaynağı ve zamanlayıcıları (SPEC-0198 P39, DESIGN §12.86).
    ///
    /// <para><b>Neden yazıldı:</b> gizli sekmede tarayıcı <c>requestAnimationFrame</c>'i durdurur ve Unity <c>Update</c> döngüsü koşmaz; kare ile
    /// pompalanan zamanlayıcı kalp atışını kaçırır (TD-873). <c>setTimeout</c> gizli sekmede de (kısılmış olarak) çalışır; bu dikiş çekirdeği
    /// Unity'siz tutarak zamanlayıcıyı ana makineye bağlar ve <c>dotnet test</c> ile sınanabilir kılar.</para>
    ///
    /// <para><b>Sözleşme:</b> <see cref="SetTimeout"/> geri çağrıyı HEMEN çalıştırmaz (ana makinenin bir sonraki turunda <see cref="HostTimerScheduler.Fire"/>
    /// çağrılır); <see cref="ClearTimeout"/> henüz tetiklenmemiş zamanlayıcıyı kaldırır, tetiklenmiş ya da bilinmeyen tutamakta zararsızdır.</para>
    /// </summary>
    public interface IHostTimers
    {
        /// <summary>Ana makinenin monoton saati (ms); WebGL'de <c>performance.now()</c>.</summary>
        long NowMs { get; }

        /// <summary>Bir ana makine zamanlayıcısı kurar.</summary>
        /// <param name="delayMs">Gecikme (ms); 0..<see cref="int.MaxValue"/> (JS <c>setTimeout</c> sınırı), çağıran sıkıştırır.</param>
        /// <param name="token">Süre dolunca <see cref="HostTimerScheduler.Fire"/>'a geri verilecek belirteç.</param>
        /// <returns>Ana makinenin zamanlayıcı tutamağı (<see cref="ClearTimeout"/> için).</returns>
        int SetTimeout(long delayMs, int token);

        /// <summary>Henüz tetiklenmemiş bir zamanlayıcıyı kaldırır.</summary>
        /// <param name="handle"><see cref="SetTimeout"/>'un döndürdüğü tutamak.</param>
        void ClearTimeout(int handle);
    }
}
