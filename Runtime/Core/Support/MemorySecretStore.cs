using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace OpenPlay.Support
{
    /// <summary>
    /// Bellek tabanlı <see cref="ISecretStore"/>.
    ///
    /// <para><b>Neden yazıldı:</b> testlerin ve kalıcı depo vermeyen tüketicilerin varsayılanıdır (spec §8.2, P24); sırlar yalnız süreç
    /// ömrü boyunca yaşar, yeniden başlatmada kaybolur. Bu yüzden misafir kimliği oturumlar arası KORUNMAZ; kalıcılık isteyen
    /// <c>PlayerPrefsSecretStore</c> (Unity, "güvenli depo DEĞİL") ya da kendi deposunu verir.</para>
    ///
    /// <para><b>Sözleşme:</b> iş parçacığı güvenlidir; her işlem eşzamanlı tamamlanmış görev döndürür; iptal belirteci yok sayılır;
    /// <c>ToString()</c> değer göstermez.</para>
    /// </summary>
    public sealed class MemorySecretStore : ISecretStore
    {
        private readonly object _gate = new object();
        private readonly Dictionary<string, string> _values = new Dictionary<string, string>();

        /// <inheritdoc />
        public Task<string> GetAsync(string key, CancellationToken cancellationToken)
        {
            lock (_gate) return Task.FromResult(_values.TryGetValue(key, out var value) ? value : null);
        }

        /// <inheritdoc />
        public Task SetAsync(string key, string value, CancellationToken cancellationToken)
        {
            lock (_gate) _values[key] = value;
            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task ClearAsync(string key, CancellationToken cancellationToken)
        {
            lock (_gate) _values.Remove(key);
            return Task.CompletedTask;
        }

        /// <summary>Değer göstermeyen sabit metin.</summary>
        /// <returns><c>MemorySecretStore</c>.</returns>
        public override string ToString() => nameof(MemorySecretStore);
    }
}
