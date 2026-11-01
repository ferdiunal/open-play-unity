using System;
using OpenPlay.Support;
using UnityEngine;

namespace OpenPlay.Unity
{
    /// <summary>
    /// Unity ana iş parçacığı pompası: her karede zamanlayıcıyı ilerletir ve olay kuyruğunu boşaltır.
    ///
    /// <para><b>Neden yazıldı:</b> çekirdek <c>Task</c>'ları (ve WebGL'de tek iş parçacığını) ana iş parçacığına bağlar:
    /// geri çağrılar ve olaylar <see cref="Context"/> kuyruğuna <c>Post</c> edilir, zamanlayıcı bir <c>Task.Delay</c> değil
    /// <see cref="Scheduler"/>'ın <c>Update</c> ile sürülen saatidir. Pompa tek örnektir (<see cref="Instance"/>),
    /// <c>DontDestroyOnLoad</c> ile sahne değişiminde kalır ve ilk sahneden önce kendiliğinden kurulur
    /// (<c>RuntimeInitializeOnLoadMethod</c>). İkinci bir örnek kendini yok eder.</para>
    /// </summary>
    [AddComponentMenu("")]
    public sealed class MainThreadPump : MonoBehaviour
    {
        private static MainThreadPump _instance;

        /// <summary>Tek pompa örneği (yoksa oluşturulur; yalnız ana iş parçacığında çağrılır).</summary>
        public static MainThreadPump Instance
        {
            get
            {
                if (_instance == null) _instance = Create();
                return _instance;
            }
        }

        /// <summary>Geri çağrıların ve olayların ana iş parçacığında çalıştığı kuyruk bağlamı (<c>OpenPlayOptions.EventContext</c>).</summary>
        public QueueSynchronizationContext Context { get; } = new QueueSynchronizationContext();

        /// <summary>Her karede ilerletilen zamanlayıcı (<c>OpenPlayOptions.Scheduler</c>).</summary>
        public UpdateScheduler Scheduler { get; } = new UpdateScheduler();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoCreate()
        {
            if (_instance == null) _instance = Create();
        }

        private static MainThreadPump Create()
        {
            var go = new GameObject("OpenPlay.MainThreadPump") { hideFlags = HideFlags.HideAndDontSave };
            if (Application.isPlaying) DontDestroyOnLoad(go);
            return go.AddComponent<MainThreadPump>();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                if (Application.isPlaying) Destroy(gameObject); else DestroyImmediate(gameObject);
                return;
            }
            _instance = this;
            // Saati ilk kareden önce gerçek zamana oturt: önceden kurulan gecikmeler 0 ms tabanından kaymasın.
            Scheduler.Pump(NowMs());
        }

        private void Update() => Tick();

        /// <summary>Bir pompa turu: saati ilerlet, vadesi gelenleri çalıştır, kuyruğu boşalt (<c>Update</c> ve EditMode sınamaları çağırır).</summary>
        public void Tick()
        {
            Scheduler.Pump(NowMs());
            Context.Drain();
        }

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }

        private static long NowMs() => (long)(Time.realtimeSinceStartupAsDouble * 1000.0);
    }
}
