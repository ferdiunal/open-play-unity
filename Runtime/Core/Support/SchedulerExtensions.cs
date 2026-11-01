using System;
using System.Threading;
using System.Threading.Tasks;

namespace OpenPlay.Support
{
    /// <summary>
    /// <see cref="IScheduler"/> üzerine zaman uyumsuz bekleme.
    ///
    /// <para><b>Neden yazıldı:</b> <c>Task.Delay</c> yasaktır (WebGL'de tamamlanmaz); çekirdekteki her bekleme bu yoldan geçer (DESIGN §12.81).</para>
    /// </summary>
    public static class SchedulerExtensions
    {
        /// <summary>Verilen süre dolunca tamamlanan bir görev döndürür; <paramref name="cancellationToken"/> iptal edilirse iptal olur.</summary>
        /// <param name="scheduler">Zaman kaynağı.</param>
        /// <param name="delay">Beklenecek süre; negatif ise <see cref="ArgumentOutOfRangeException"/>.</param>
        /// <param name="cancellationToken">İptal belirteci; iptalde zamanlanmış geri çağrı kaldırılır.</param>
        /// <returns>Süre dolunca tamamlanan görev (devamlar eşzamansız çalıştırılır).</returns>
        /// <exception cref="ArgumentNullException"><paramref name="scheduler"/> <c>null</c> ise.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="delay"/> negatifse.</exception>
        public static Task DelayAsync(this IScheduler scheduler, TimeSpan delay, CancellationToken cancellationToken)
        {
            if (scheduler == null) throw new ArgumentNullException(nameof(scheduler));
            if (delay < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(delay), "Bekleme süresi negatif olamaz.");
            if (cancellationToken.IsCancellationRequested) return Task.FromCanceled(cancellationToken);

            var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            IDisposable handle = null;
            var registration = cancellationToken.Register(() =>
            {
                tcs.TrySetCanceled(cancellationToken);
                var h = Volatile.Read(ref handle);
                if (h != null) h.Dispose();
            });
            var scheduled = scheduler.Schedule(delay, () =>
            {
                registration.Dispose();
                tcs.TrySetResult(true);
            });
            Volatile.Write(ref handle, scheduled);
            // İptal Schedule çağrısı sürerken yarıştıysa tutamak henüz yoktu; şimdi kaldır.
            if (tcs.Task.IsCanceled) scheduled.Dispose();
            return tcs.Task;
        }
    }
}
