namespace OpenPlay.Realtime
{
    /// <summary>
    /// Abonelik başına uçuştaki sıkı girdi penceresi (boru hattı sınırı).
    ///
    /// <para><b>Neden yazıldı:</b> yüksek RTT'de tek uçuşlu giriş 20 Hz'i taşıyamaz; bu yüzden aynı anda <c>MaxPendingInputs</c> (varsayılan 4) girdi uçuşta
    /// olabilir ve penceredeki <b>sığmayan</b> gönderim sıra numarası harcanmadan <see cref="ErrorKind.Backpressure"/> olur (sunucuda sıra boşluğu doğmaz).
    /// Etkin kapasite <c>min(MaxPendingInputs, descriptor.burst)</c>'tür. İş parçacığı güvenli DEĞİLDİR: çağıran kilidi tutar.</para>
    /// </summary>
    internal sealed class InputWindow
    {
        private int _inFlight;

        /// <summary>Şu an uçuştaki girdi sayısı.</summary>
        internal int InFlight => _inFlight;

        /// <summary>Etkin pencere kapasitesi.</summary>
        /// <param name="maxPendingInputs">İstemci ayarı (1..32).</param>
        /// <param name="burst">Descriptor burst'ü ya da <c>null</c>.</param>
        /// <returns><c>min(maxPendingInputs, burst ?? maxPendingInputs)</c>.</returns>
        internal static int Capacity(int maxPendingInputs, int? burst)
        {
            return burst.HasValue && burst.Value < maxPendingInputs ? burst.Value : maxPendingInputs;
        }

        /// <summary>Bir yuva almayı dener.</summary>
        /// <param name="capacity">Etkin kapasite.</param>
        /// <returns>Yuva alındıysa <c>true</c>; pencere doluysa <c>false</c>.</returns>
        internal bool TryEnter(int capacity)
        {
            if (_inFlight >= capacity) return false;
            _inFlight++;
            return true;
        }

        /// <summary>Bir yuvayı bırakır (ack, hata, kopma ya da gönderim geri alımı).</summary>
        internal void Exit()
        {
            if (_inFlight > 0) _inFlight--;
        }

        /// <summary>Bütün yuvaları bırakır (abonelik yeniden kuruldu).</summary>
        internal void Clear()
        {
            _inFlight = 0;
        }
    }
}
