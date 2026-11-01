using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading;

namespace OpenPlay.Support
{
    /// <summary>
    /// Dışarıdan pompalanan <see cref="IScheduler"/>: zaman yalnız <see cref="Pump"/> çağrısıyla ilerler.
    ///
    /// <para><b>Neden yazıldı:</b> WebGL'de <c>System.Threading.Timer</c> ve iş parçacığı havuzu yoktur (spec §9 P12); Unity'de zamanlayıcının
    /// tek güvenilir kalp atışı ana döngüdür. <c>OpenPlay.Unity.MainThreadPump</c> her karede <c>Pump(NowMs)</c> çağırır; mantık Unity'siz
    /// olduğundan <c>dotnet test</c> ile sınanır (P32).</para>
    ///
    /// <para><b>Sözleşme:</b> <see cref="NowMs"/> monotondur (geri giden <see cref="Pump"/> değeri yok sayılır, hiçbir geri çağrı erken ateşlenmez).
    /// Geri çağrılar (vade zamanı, sonra ekleme sırası) sırasıyla yalnız <see cref="Pump"/> çağıranın iş parçacığında koşar. Pompa sırasında
    /// zamanlanan geri çağrılar (sıfır gecikmeli olsa da) BİR SONRAKİ pompada koşar: tek pompa sonsuz döngüye giremez. Bir geri çağrı atarsa
    /// kalan vadesi gelmişler yine koşar ve ilk istisna pompa sonunda yeniden atılır (Unity günlüğünde görünür, zamanlayıcı kilitlenmez).
    /// Bütün üyeler iş parçacığı güvenlidir.</para>
    /// </summary>
    public sealed class PumpedScheduler : IScheduler
    {
        private sealed class Entry : IDisposable
        {
            private readonly PumpedScheduler _owner;
            internal readonly long DueMs;
            internal readonly long Seq;
            internal Action Callback;

            internal Entry(PumpedScheduler owner, long dueMs, long seq, Action callback)
            {
                _owner = owner;
                DueMs = dueMs;
                Seq = seq;
                Callback = callback;
            }

            public void Dispose() => _owner.Cancel(this);
        }

        private sealed class EntryOrder : IComparer<Entry>
        {
            public int Compare(Entry x, Entry y)
            {
                var byDue = x.DueMs.CompareTo(y.DueMs);
                return byDue != 0 ? byDue : x.Seq.CompareTo(y.Seq);
            }
        }

        private readonly object _gate = new object();
        private readonly SortedSet<Entry> _entries = new SortedSet<Entry>(new EntryOrder());
        private long _seq;
        private long _nowMs;

        /// <summary>Monoton geçen süre (ms); son pompanın en büyük değeridir.</summary>
        public long NowMs
        {
            get { lock (_gate) return _nowMs; }
        }

        /// <summary>Henüz koşmamış ve iptal edilmemiş geri çağrı sayısı.</summary>
        public int PendingCount
        {
            get { lock (_gate) return _entries.Count; }
        }

        /// <inheritdoc />
        public IDisposable Schedule(TimeSpan delay, Action callback)
        {
            if (callback == null) throw new ArgumentNullException(nameof(callback));
            var ms = delay <= TimeSpan.Zero ? 0 : (long)Math.Ceiling(delay.TotalMilliseconds);
            lock (_gate)
            {
                var entry = new Entry(this, _nowMs + ms, _seq++, callback);
                _entries.Add(entry);
                return entry;
            }
        }

        /// <summary>
        /// Saati ilerletir ve vadesi gelen geri çağrıları sırayla çalıştırır.
        ///
        /// <para><b>Neden yazıldı:</b> Unity <c>Update</c>'i her karede bu yöntemi <c>NowMs</c> kaynağıyla çağırır.</para>
        /// </summary>
        /// <param name="nowMs">Çağıranın monoton saati (ms); mevcut <see cref="NowMs"/>'ten küçükse yok sayılır.</param>
        /// <exception cref="Exception">Bir geri çağrı atmışsa, hepsi koştuktan sonra İLK istisna yeniden atılır.</exception>
        public void Pump(long nowMs)
        {
            long cutoffSeq;
            lock (_gate)
            {
                if (nowMs > _nowMs) _nowMs = nowMs;
                cutoffSeq = _seq; // bu pompanın başında var olanlar; pompa sırasında eklenenler sonraki pompaya kalır
            }

            ExceptionDispatchInfo firstFailure = null;
            while (true)
            {
                Entry next = null;
                lock (_gate)
                {
                    foreach (var candidate in _entries)
                    {
                        if (candidate.DueMs > _nowMs) break;
                        if (candidate.Seq >= cutoffSeq) continue;
                        next = candidate;
                        break;
                    }
                    if (next == null) break;
                    _entries.Remove(next);
                }
                var callback = Interlocked.Exchange(ref next.Callback, null);
                if (callback == null) continue;
                try
                {
                    callback();
                }
                catch (Exception ex)
                {
                    if (firstFailure == null) firstFailure = ExceptionDispatchInfo.Capture(ex);
                }
            }
            if (firstFailure != null) firstFailure.Throw();
        }

        private void Cancel(Entry entry)
        {
            lock (_gate) _entries.Remove(entry);
            Interlocked.Exchange(ref entry.Callback, null);
        }
    }
}
