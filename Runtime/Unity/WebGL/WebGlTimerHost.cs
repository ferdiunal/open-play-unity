#if UNITY_WEBGL && !UNITY_EDITOR
using System;
using System.Runtime.InteropServices;
using AOT;
using OpenPlay.Browser;

namespace OpenPlay.Unity.WebGL
{
    /// <summary>
    /// <see cref="IHostTimers"/>'ın WebGL uygulaması: saat <c>performance.now()</c>, zamanlayıcılar tarayıcının <c>setTimeout</c>'u (SPEC-0198 P39).
    ///
    /// <para><b>Neden yazıldı:</b> gizli sekmede <c>requestAnimationFrame</c> durur ve Unity <c>Update</c> döngüsü koşmaz (TD-873); kare ile
    /// pompalanan zamanlayıcı kalp atışını kaçırır. <c>setTimeout</c> gizli sekmede de (kısılmış olarak) çalışır; süre dolunca jslib bu sınıfın
    /// statik geri çağrısını çağırır ve <see cref="Fired"/> olayı <c>HostTimerScheduler.Fire</c>'a bağlanır: kare gerekmez.</para>
    ///
    /// <para><b>Sözleşme:</b> tek örnek ve tek zamanlayıcı bağlıdır (<see cref="Shared"/>); jslib geri çağrısı süreç boyunca bir kez kaydedilir.</para>
    /// </summary>
    public sealed class WebGlTimerHost : IHostTimers
    {
        [DllImport("__Internal")] private static extern int OpenPlayTimer_Set(double delayMs, int token);
        [DllImport("__Internal")] private static extern void OpenPlayTimer_Clear(int handle);
        [DllImport("__Internal")] private static extern void OpenPlayTimer_SetCallback(Action<int> callback);
        [DllImport("__Internal")] private static extern double OpenPlayClock_NowMs();

        private static WebGlTimerHost s_shared;

        /// <summary>Süreç boyunca tek ana makine zamanlayıcısı (jslib geri çağrısı tek yere gider).</summary>
        public static WebGlTimerHost Shared
        {
            get
            {
                if (s_shared == null)
                {
                    s_shared = new WebGlTimerHost();
                    OpenPlayTimer_SetCallback(OnTimerFired);
                }
                return s_shared;
            }
        }

        private WebGlTimerHost()
        {
        }

        /// <summary>Bir zamanlayıcının süresi dolduğunda <c>(belirteç)</c> ile çağrılır; <c>HostTimerScheduler.Fire</c>'a bağlanır.</summary>
        public event Action<int> Fired;

        /// <inheritdoc />
        public long NowMs => (long)OpenPlayClock_NowMs();

        /// <inheritdoc />
        public int SetTimeout(long delayMs, int token) => OpenPlayTimer_Set(Math.Max(0L, Math.Min(delayMs, int.MaxValue)), token);

        /// <inheritdoc />
        public void ClearTimeout(int handle) => OpenPlayTimer_Clear(handle);

        [MonoPInvokeCallback(typeof(Action<int>))]
        private static void OnTimerFired(int token)
        {
            var host = s_shared;
            if (host == null) return;
            var handler = host.Fired;
            if (handler == null) return;
            try
            {
                handler(token);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogException(ex);
            }
        }
    }
}
#endif
