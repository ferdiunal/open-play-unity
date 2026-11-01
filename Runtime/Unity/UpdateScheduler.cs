using System;
using OpenPlay.Support;

namespace OpenPlay.Unity
{
    /// <summary>
    /// <see cref="IScheduler"/>'ın Unity <c>Update</c> döngüsüyle sürülen uygulaması.
    ///
    /// <para><b>Neden yazıldı:</b> çekirdek <c>Task.Delay</c>/<c>System.Threading.Timer</c> kullanmaz (WebGL'de tamamlanmaz);
    /// zaman yalnız <see cref="PumpedScheduler"/> üzerinden ilerler. Bu sınıf o pompayı Unity ana iş parçacığında, her kare
    /// <see cref="MainThreadPump"/> tarafından <see cref="Pump"/> çağrılarak sürer. Sıralama ve iptal mantığı çekirdekte
    /// <c>dotnet test</c> ile sınanmıştır (DESIGN §12.81); burada yalnız ince bir sarmalayıcı vardır.</para>
    /// </summary>
    public sealed class UpdateScheduler : IScheduler
    {
        private readonly PumpedScheduler _inner = new PumpedScheduler();

        /// <inheritdoc />
        public long NowMs => _inner.NowMs;

        /// <inheritdoc />
        public IDisposable Schedule(TimeSpan delay, Action callback) => _inner.Schedule(delay, callback);

        /// <summary>
        /// Saati ilerletir ve vadesi gelen geri çağrıları çalıştırır.
        ///
        /// **Neden yazıldı:** zamanlayıcı kendi başına ilerlemez; her karede <see cref="MainThreadPump"/> çağırır.
        /// # Parametreler
        /// - <paramref name="nowMs"/> — tekdüze (monoton) milisaniye saati; geriye giderse yok sayılır.
        /// </summary>
        public void Pump(long nowMs) => _inner.Pump(nowMs);
    }
}
