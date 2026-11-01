using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace OpenPlay.Support
{
    /// <summary>
    /// <c>TaskCompletionSource</c> tabanlı, FIFO, iptal edilebilir zaman uyumsuz karşılıklı dışlama kilidi.
    ///
    /// <para><b>Neden yazıldı:</b> <c>SemaphoreSlim.WaitAsync</c> WebGL'de hiç tamamlanmaz (spec §9 P12, U5); <c>CsrfLane</c>'in seri bölümü, tek
    /// kullanımlık döner CSRF belirtecinin iki eşzamanlı mutasyonca harcanmaması için buna yaslanır (P25).</para>
    ///
    /// <para><b>Sözleşme:</b> bekleyenler gelişleri sırasıyla uyandırılır; kilit doğrudan sıradakine devredilir (araya giren olmaz). Uyandırma
    /// <c>RunContinuationsAsynchronously</c> ile yapılır: <see cref="IDisposable.Dispose"/> eden çağrıdan satır içi devam dönmez. İptal edilen
    /// bekleyen kuyruktan düşer, kilidi hiç tutmaz. Dönen tutamağın ikinci <c>Dispose</c>'u zararsızdır ve başkasının kilidini bırakmaz.
    /// Kilit yeniden girişli DEĞİLDİR (aynı akıştan ikinci <see cref="WaitAsync"/> kendini kilitler).</para>
    /// </summary>
    internal sealed class AsyncLock
    {
        private sealed class Waiter
        {
            internal readonly TaskCompletionSource<IDisposable> Source =
                new TaskCompletionSource<IDisposable>(TaskCreationOptions.RunContinuationsAsynchronously);
            internal CancellationTokenRegistration Registration;
        }

        private sealed class Releaser : IDisposable
        {
            private readonly AsyncLock _owner;
            private int _released;

            internal Releaser(AsyncLock owner)
            {
                _owner = owner;
            }

            public void Dispose()
            {
                if (Interlocked.Exchange(ref _released, 1) == 0) _owner.Release();
            }
        }

        private readonly object _gate = new object();
        private readonly LinkedList<Waiter> _waiters = new LinkedList<Waiter>();
        private bool _held;

        /// <summary>Kilidi bekleyen (henüz tutmayan) çağrı sayısı.</summary>
        internal int WaiterCount
        {
            get { lock (_gate) return _waiters.Count; }
        }

        /// <summary>Kilidi alır; doluysa sırasını bekler.</summary>
        /// <param name="cancellationToken">İptal belirteci; iptalde bekleyen kuyruktan düşer ve görev iptal olur.</param>
        /// <returns>Kilidi bırakan tutamak (<c>Dispose</c>).</returns>
        /// <exception cref="OperationCanceledException">Belirteç iptal edildiyse (kilit alınmaz).</exception>
        internal Task<IDisposable> WaitAsync(CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested) return Task.FromCanceled<IDisposable>(cancellationToken);

            LinkedListNode<Waiter> node;
            lock (_gate)
            {
                if (!_held)
                {
                    _held = true;
                    return Task.FromResult<IDisposable>(new Releaser(this));
                }
                node = _waiters.AddLast(new Waiter());
            }

            var waiter = node.Value;
            if (cancellationToken.CanBeCanceled)
            {
                waiter.Registration = cancellationToken.Register(() =>
                {
                    var removed = false;
                    lock (_gate)
                    {
                        if (node.List != null)
                        {
                            _waiters.Remove(node);
                            removed = true;
                        }
                    }
                    // Kuyruktan biz çıkardıysak kilit devredilmemiştir; devredildiyse çağıran kilidi tutuyor ve onu bırakmakla yükümlüdür.
                    if (removed) waiter.Source.TrySetCanceled(cancellationToken);
                });
            }
            return waiter.Source.Task;
        }

        private void Release()
        {
            Waiter next = null;
            lock (_gate)
            {
                if (_waiters.Count == 0)
                {
                    _held = false;
                    return;
                }
                next = _waiters.First.Value;
                _waiters.RemoveFirst(); // kilit _held = true kalarak sıradakine devredilir
            }
            // Kayıt, iptal geri çağrısı kilidi isterken kilit altında beklememek için kilit DIŞINDA bırakılır.
            next.Registration.Dispose();
            next.Source.TrySetResult(new Releaser(this));
        }
    }
}
