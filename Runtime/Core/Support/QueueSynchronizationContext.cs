using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading;

namespace OpenPlay.Support
{
    /// <summary>
    /// Gönderilen eylemleri kuyruğa alan, yalnız <see cref="Drain"/> anında çalıştıran <see cref="SynchronizationContext"/>.
    ///
    /// <para><b>Neden yazıldı:</b> SDK olayları (<c>OpenPlayOptions.EventContext</c>) ve zaman uyumsuz devamlar tüketicinin ana iş parçacığında
    /// koşmalıdır; Unity'de bu kuyruğu <c>MainThreadPump</c> her karede boşaltır (spec §9 P22/P32). Mantık Unity'siz olduğundan
    /// <c>dotnet test</c> ile sınanır.</para>
    ///
    /// <para><b>Sözleşme:</b> <see cref="Post"/> iş parçacığı güvenlidir ve hiçbir şeyi hemen koşturmaz; <see cref="Drain"/> eylemleri
    /// gönderim sırasıyla çalıştırır. <see cref="Drain"/> sırasında gönderilenler bir SONRAKİ <see cref="Drain"/>'e kalır (bir karenin süresi
    /// sınırlı kalır); iç içe <see cref="Drain"/> hiçbir şey koşturmaz ve 0 döner. Bir eylem atarsa kalanlar yine koşar ve ilk istisna
    /// boşaltma sonunda yeniden atılır. <see cref="Send"/> desteklenmez (ana iş parçacığını bekleyerek bloklamak WebGL'de kilitlenir).</para>
    /// </summary>
    public sealed class QueueSynchronizationContext : SynchronizationContext
    {
        private readonly object _gate = new object();
        private readonly Queue<KeyValuePair<SendOrPostCallback, object>> _queue = new Queue<KeyValuePair<SendOrPostCallback, object>>();
        private int _draining;

        /// <summary>Çalıştırılmayı bekleyen eylem sayısı.</summary>
        public int PendingCount
        {
            get { lock (_gate) return _queue.Count; }
        }

        /// <summary>Eylemi kuyruğa alır; hiçbir şeyi hemen çalıştırmaz.</summary>
        /// <param name="d">Çalıştırılacak eylem; <c>null</c> olamaz.</param>
        /// <param name="state">Eyleme verilecek durum.</param>
        /// <exception cref="ArgumentNullException"><paramref name="d"/> <c>null</c> ise.</exception>
        public override void Post(SendOrPostCallback d, object state)
        {
            if (d == null) throw new ArgumentNullException(nameof(d));
            lock (_gate) _queue.Enqueue(new KeyValuePair<SendOrPostCallback, object>(d, state));
        }

        /// <summary>Desteklenmez.</summary>
        /// <param name="d">Kullanılmaz.</param>
        /// <param name="state">Kullanılmaz.</param>
        /// <exception cref="NotSupportedException">Her zaman.</exception>
        public override void Send(SendOrPostCallback d, object state)
        {
            throw new NotSupportedException("QueueSynchronizationContext.Send desteklenmez; Post kullanın.");
        }

        /// <summary>Aynı kuyruğu paylaşan bağlamı döndürür (kopya kendi kuyruğunu açmaz).</summary>
        /// <returns>Bu örneğin kendisi.</returns>
        public override SynchronizationContext CreateCopy() => this;

        /// <summary>
        /// Boşaltmanın başında kuyrukta olan eylemleri gönderim sırasıyla çalıştırır.
        /// </summary>
        /// <returns>Çalıştırılan eylem sayısı; iç içe çağrıda 0.</returns>
        /// <exception cref="Exception">Bir eylem atmışsa, hepsi koştuktan sonra İLK istisna yeniden atılır.</exception>
        public int Drain()
        {
            if (Interlocked.CompareExchange(ref _draining, 1, 0) != 0) return 0;
            ExceptionDispatchInfo firstFailure = null;
            var ran = 0;
            try
            {
                int budget;
                lock (_gate) budget = _queue.Count;
                for (var i = 0; i < budget; i++)
                {
                    KeyValuePair<SendOrPostCallback, object> item;
                    lock (_gate)
                    {
                        if (_queue.Count == 0) break;
                        item = _queue.Dequeue();
                    }
                    ran++;
                    try
                    {
                        item.Key(item.Value);
                    }
                    catch (Exception ex)
                    {
                        if (firstFailure == null) firstFailure = ExceptionDispatchInfo.Capture(ex);
                    }
                }
            }
            finally
            {
                Volatile.Write(ref _draining, 0);
            }
            if (firstFailure != null) firstFailure.Throw();
            return ran;
        }
    }
}
