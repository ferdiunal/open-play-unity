using System;

namespace OpenPlay.Support
{
    /// <summary>
    /// Çekirdeğin tek zaman kaynağı ve zamanlayıcısı.
    ///
    /// <para><b>Neden yazıldı:</b> WebGL'de <c>Task.Delay</c>, <c>System.Threading.Timer</c> ve iş parçacığı havuzu çalışmaz
    /// (spec §9 P12, DESIGN §12.81); beklemeler ve zaman aşımları bu arayüzle Unity ana döngüsüne (ya da testte sanal saate) bağlanır.</para>
    ///
    /// <para><b>Sözleşme:</b> <see cref="NowMs"/> monotondur (milisaniye; duvar saati değil); geri çağrılar <see cref="Schedule"/>'ı çağıran
    /// bağlamda değil zamanlayıcının kendi döngüsünde (Unity'de ana iş parçacığı) çalışır; döndürülen tutamak <c>Dispose</c> edilirse
    /// henüz çalışmamış geri çağrı hiç çalışmaz; bir geri çağrı en fazla bir kez çalışır.</para>
    /// </summary>
    public interface IScheduler
    {
        /// <summary>Monoton geçen süre (ms).</summary>
        long NowMs { get; }

        /// <summary>Geri çağrıyı <paramref name="delay"/> sonra bir kez çalıştırmak üzere kaydeder.</summary>
        /// <param name="delay">Beklenecek süre; negatif değer sıfır sayılır.</param>
        /// <param name="callback">Çalıştırılacak eylem; <c>null</c> olamaz.</param>
        /// <returns>İptal tutamağı: <c>Dispose</c> geri çağrıyı kaldırır; geri çağrı çalıştıktan sonra <c>Dispose</c> zararsızdır.</returns>
        IDisposable Schedule(TimeSpan delay, Action callback);
    }
}
