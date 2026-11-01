using System;
using System.Threading;
using System.Threading.Tasks;

namespace OpenPlay.Support
{
    /// <summary>
    /// Tek bir kalıcı sırrı (misafir bootstrap sırrı ya da yenileme belirteci) hata yutan, sıralı ve zaman aşımlı sarmalayan sahip.
    ///
    /// <para><b>Neden yazıldı:</b> depo çökerse ya da hiç yanıt vermezse oturum açma kilitlenmemeli (TS <c>GuestBootstrapVault</c> karşılığı,
    /// spec §9 P24, DESIGN §12.82). Asenkron depoda <see cref="ClearAsync"/> ile hemen ardından gelen <see cref="GetAsync"/> birbirini
    /// geçmemeli; kayıp yanıtta aynı sır yeniden sunulabilmeli; iki istemci aynı reddedilen sırrı döndürürken tek yenisine yakınsamalı.</para>
    ///
    /// <para><b>Davranış:</b> bütün işlemler tek <see cref="AsyncLock"/> altında sırayla koşar. Her depo çağrısı <see cref="TimeoutMs"/> (3 sn)
    /// ile <see cref="IScheduler"/> üzerinde yarıştırılır (<c>Task.Delay</c> yok); depo atarsa, senkron atarsa ya da süre aşılırsa sahip bu kasanın
    /// ömrü boyunca belleğe düşer, geç gelen yanıt (değer ya da hata) yok sayılır ve hiçbir istisna çağırana çıkmaz. Sırrın kendisi yalnız özel
    /// alanlarda ve depoda yaşar; <see cref="ToString"/>, istisna ve durum nesnelerine girmez (spec §7 invariant 9). Anahtar çağıranın verdiği
    /// opak dizgedir (örn. <c>guest-bootstrap:v1:&lt;origin&gt;:&lt;ortam kimliği küçük harf&gt;</c>).</para>
    /// </summary>
    internal sealed class SecretVault
    {
        /// <summary>Bir depo işleminin en çok bekleneceği süre (ms); aşımda sahip belleğe düşer.</summary>
        internal const int TimeoutMs = 3000;

        private readonly ISecretStore _store;
        private readonly IScheduler _scheduler;
        private readonly string _key;
        private readonly Func<string, bool> _validator;
        private readonly AsyncLock _lock = new AsyncLock();
        private string _memory;
        private bool _degraded;

        /// <summary>Kasayı kurar; depoya dokunmaz.</summary>
        /// <param name="store">Kalıcı depo; <c>null</c> olamaz.</param>
        /// <param name="scheduler">Zaman aşımı için zaman kaynağı; <c>null</c> olamaz.</param>
        /// <param name="ownerKey">Bu kasanın sahip olduğu depo anahtarı (opak); <c>null</c> olamaz.</param>
        /// <param name="validator">Depodan okunan değerin biçimini denetler; <c>false</c> dönen değer yok sayılır. <c>null</c> ise her değer geçerli.</param>
        /// <exception cref="ArgumentNullException"><paramref name="store"/>, <paramref name="scheduler"/> ya da <paramref name="ownerKey"/> <c>null</c> ise.</exception>
        internal SecretVault(ISecretStore store, IScheduler scheduler, string ownerKey, Func<string, bool> validator = null)
        {
            _store = Guard.NotNull(store, nameof(store));
            _scheduler = Guard.NotNull(scheduler, nameof(scheduler));
            _key = Guard.NotNull(ownerKey, nameof(ownerKey));
            _validator = validator;
        }

        /// <summary>Saklı sırrı okur.</summary>
        /// <param name="cancellationToken">Yalnız sıra beklerken geçerli iptal belirteci.</param>
        /// <returns>Sır; yok, biçimi bozuk ya da depo hatalı/takılı ise <c>null</c>.</returns>
        /// <exception cref="OperationCanceledException">Sıra beklerken iptal edildiyse.</exception>
        internal async Task<string> GetAsync(CancellationToken cancellationToken = default)
        {
            using (await _lock.WaitAsync(cancellationToken))
            {
                return await ReadAsync();
            }
        }

        /// <summary>Sırrı yazar (varsa üzerine); depo hatasında belleğe düşer ve orada tutar.</summary>
        /// <param name="value">Saklanacak sır; <c>null</c> olamaz.</param>
        /// <param name="cancellationToken">Yalnız sıra beklerken geçerli iptal belirteci.</param>
        /// <returns>Yazma bitince (ya da belleğe düşünce) tamamlanan görev.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> <c>null</c> ise.</exception>
        /// <exception cref="OperationCanceledException">Sıra beklerken iptal edildiyse.</exception>
        internal async Task SetAsync(string value, CancellationToken cancellationToken = default)
        {
            Guard.NotNull(value, nameof(value));
            using (await _lock.WaitAsync(cancellationToken))
            {
                await WriteAsync(value);
            }
        }

        /// <summary>Saklı sırrı siler; hiçbir durumda atmaz (depo hatası belleğe düşürür).</summary>
        /// <param name="cancellationToken">Yalnız sıra beklerken geçerli iptal belirteci.</param>
        /// <returns>Silme bitince tamamlanan görev.</returns>
        /// <exception cref="OperationCanceledException">Sıra beklerken iptal edildiyse.</exception>
        internal async Task ClearAsync(CancellationToken cancellationToken = default)
        {
            using (await _lock.WaitAsync(cancellationToken))
            {
                await DiscardAsync();
            }
        }

        /// <summary>
        /// Gönderilecek sırrı verir; yoksa üretir ve <b>istekten önce</b> yazar.
        ///
        /// <para><b>Neden yazıldı:</b> yanıtı kaybolan bir istekte bir sonraki çağrı aynı sırrı yeniden sunar ve aynı oyuncuya ulaşır; yazım
        /// istekten sonra olsaydı kayıp yanıt yeni oyuncu doğururdu (SPEC-0159 K8g).</para>
        /// </summary>
        /// <param name="create">Yeni sır üretici (örn. 32 bayt CSPRNG, 64 hex); yalnız saklı sır yoksa çağrılır.</param>
        /// <param name="cancellationToken">Yalnız sıra beklerken geçerli iptal belirteci.</param>
        /// <returns><c>Value</c>: sır; <c>Stored</c>: sırrın depodan (daha önce sunulmuş olabilir) geldiği, <c>false</c> ise bu çağrıda üretildiği.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="create"/> <c>null</c> ise.</exception>
        /// <exception cref="OperationCanceledException">Sıra beklerken iptal edildiyse.</exception>
        internal async Task<(string Value, bool Stored)> AcquireAsync(Func<string> create, CancellationToken cancellationToken = default)
        {
            Guard.NotNull(create, nameof(create));
            using (await _lock.WaitAsync(cancellationToken))
            {
                var existing = await ReadAsync();
                if (existing != null) return (existing, true);
                var created = create();
                await WriteAsync(created);
                return (created, false);
            }
        }

        /// <summary>
        /// Reddedilen sırrı karşılaştır-ve-değiştir ile döndürür: yenisini üretir ve istekten önce yazar.
        ///
        /// <para><b>Neden yazıldı:</b> iki istemci aynı eski sırrı sunup ikisi de reddedilirse her biri kendi sırrını üretseydi iki ayrı misafir
        /// doğardı. Sıra içinde depo yeniden okunur; saklı değer reddedilenden farklıysa başkası çoktan döndürmüştür ve o değer olduğu gibi
        /// kullanılır (tek misafir). Depo tek atomik işlem sunmadığından iki sürecin aynı anda okuyup yazdığı dar pencere kalır (en iyi çaba).</para>
        /// </summary>
        /// <param name="rejected">Sunucunun reddettiği, depodan gelmiş sır.</param>
        /// <param name="create">Yeni sır üretici; yalnız saklı değer reddedilenle aynı ya da boşsa çağrılır.</param>
        /// <param name="cancellationToken">Yalnız sıra beklerken geçerli iptal belirteci.</param>
        /// <returns>Yeniden denenecek sır: başkasının döndürdüğü geçerli değer ya da yeni, henüz sunulmamış sır.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="rejected"/> ya da <paramref name="create"/> <c>null</c> ise.</exception>
        /// <exception cref="OperationCanceledException">Sıra beklerken iptal edildiyse.</exception>
        internal async Task<string> CompareAndRotateAsync(string rejected, Func<string> create, CancellationToken cancellationToken = default)
        {
            Guard.NotNull(rejected, nameof(rejected));
            Guard.NotNull(create, nameof(create));
            using (await _lock.WaitAsync(cancellationToken))
            {
                var current = await ReadAsync();
                if (current != null && !string.Equals(current, rejected, StringComparison.Ordinal)) return current;
                var created = create();
                await DiscardAsync();
                await WriteAsync(created);
                return created;
            }
        }

        /// <summary>Sırrı göstermeyen sabit metin.</summary>
        /// <returns><c>SecretVault</c>.</returns>
        public override string ToString() => nameof(SecretVault);

        private async Task<string> ReadAsync()
        {
            if (_degraded) return Validate(_memory);
            try
            {
                var value = await BoundedAsync(ct => _store.GetAsync(_key, ct));
                return Validate(value);
            }
            catch (Exception)
            {
                _degraded = true;
                return Validate(_memory);
            }
        }

        private async Task WriteAsync(string value)
        {
            if (!_degraded)
            {
                try
                {
                    await BoundedAsync(async ct =>
                    {
                        await _store.SetAsync(_key, value, ct);
                        return true;
                    });
                    return;
                }
                catch (Exception)
                {
                    _degraded = true;
                }
            }
            _memory = value;
        }

        private async Task DiscardAsync()
        {
            _memory = null;
            if (_degraded) return;
            try
            {
                await BoundedAsync(async ct =>
                {
                    await _store.ClearAsync(_key, ct);
                    return true;
                });
            }
            catch (Exception)
            {
                // Silinemeyen depo bayat sırrı yeniden okutmasın diye belleğe düşülür.
                _degraded = true;
            }
        }

        private string Validate(string value)
        {
            if (value == null) return null;
            return _validator == null || _validator(value) ? value : null;
        }

        /// <summary>Depo çağrısını <see cref="TimeoutMs"/> ile <see cref="IScheduler"/> üzerinde yarıştırır; atma ve aşım çağırana (iç) istisna olarak döner.</summary>
        private async Task<T> BoundedAsync<T>(Func<CancellationToken, Task<T>> operation)
        {
            using (var cts = new CancellationTokenSource())
            {
                var task = operation(cts.Token); // senkron atma çağıran catch'ine gider
                if (task.IsCompleted) return await task;

                var timeout = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                using (_scheduler.Schedule(TimeSpan.FromMilliseconds(TimeoutMs), () => timeout.TrySetResult(true)))
                {
                    var winner = await Task.WhenAny(task, timeout.Task);
                    if (!ReferenceEquals(winner, task))
                    {
                        // Geç yanıt (değer ya da hata) yok sayılır; hata gözlemlenir ki işlenmemiş görev istisnası oluşmasın.
                        _ = task.ContinueWith(t => { var ignored = t.Exception; }, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously);
                        try { cts.Cancel(); } catch (Exception) { }
                        throw new TimeoutException("secret store timed out");
                    }
                    return await task;
                }
            }
        }
    }
}
