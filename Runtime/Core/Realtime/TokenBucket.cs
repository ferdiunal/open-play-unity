using System;

namespace OpenPlay.Realtime
{
    /// <summary>
    /// İstemci tarafı sıkı girdi hız sınırı: abonelik başına jeton kovası (SPEC-0146 D2; TS <c>takeInputToken</c> portu).
    ///
    /// <para><b>Neden yazıldı:</b> sunucu abonelik başına <c>burst</c> kapasiteli, <c>ratePerSecond</c> dolumlu bir kova uygular; boru hattıyla dürüst istemci
    /// bu sınıra takılırsa ret sıra boşluğu (<c>ResyncRequired</c>) üretir. İstemci kovası 0,5 sn jitter payıyla daha sıkıdır (kapasite
    /// <c>max(1, burst − ceil(rate / 2))</c>). Zamanlayıcı kullanmaz; dolum verilen saatten hesaplanır. Saat geri adım atarsa o adım dolum üretmez ve çapa yeni saate
    /// taşınır (dolum sonraki ilerlemeden itibaren hemen sürer). İş parçacığı güvenli DEĞİLDİR: çağıran kilidi tutar.</para>
    /// </summary>
    internal sealed class TokenBucket
    {
        private const long Unit = 1000;
        private long _milliTokens;
        private long _anchorMs;
        private bool _initialized;

        /// <summary>Kovayı "dolu" duruma getirir (yeni sunucu aboneliği dolu kovayla başlar).</summary>
        internal void Reset()
        {
            _initialized = false;
        }

        /// <summary>Bir jeton harcamayı dener.</summary>
        /// <param name="ratePerSecond">Dolum hızı (pozitif).</param>
        /// <param name="burst">Sunucu burst'ü (pozitif).</param>
        /// <param name="nowMs">Monoton saat (ms).</param>
        /// <returns>Jeton harcandıysa <c>true</c>; kova boşsa <c>false</c> ve hiçbir şey harcanmaz.</returns>
        internal bool TryTake(int ratePerSecond, int burst, long nowMs)
        {
            var capacity = Math.Max(1, burst - (long)Math.Ceiling(ratePerSecond / 2.0)) * Unit;
            long available;
            if (!_initialized) available = capacity;
            else available = Math.Min(capacity, _milliTokens + Math.Max(0, nowMs - _anchorMs) * ratePerSecond);
            var granted = available >= Unit;
            _milliTokens = granted ? available - Unit : available;
            _anchorMs = nowMs;
            _initialized = true;
            return granted;
        }

        /// <summary>Aynı gönderimde alınmış jetonu geri koyar (frame sokete hiç verilmediyse); kova yoksa bir şey yapmaz.</summary>
        internal void Refund()
        {
            if (_initialized) _milliTokens += Unit;
        }

        /// <summary>Şu anki jeton sayısı (binde bir birim); sınama içindir.</summary>
        internal long MilliTokens => _milliTokens;
    }
}
