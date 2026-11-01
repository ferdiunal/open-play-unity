using System;
using System.Security.Cryptography;

namespace OpenPlay.Support
{
    /// <summary>
    /// Kriptografik güvenli <see cref="IRandomSource"/> (varsayılan).
    ///
    /// <para><b>Neden yazıldı:</b> <c>Idempotency-Key</c>, misafir bootstrap sırrı ve <c>requestId</c> tahmin edilemez olmalıdır; sınamalar
    /// belirlenebilir bir kaynak verir, üretimde bu sınıf kullanılır (spec §8.2, P30). <c>System.Random</c> kullanılmaz.</para>
    /// </summary>
    internal sealed class SystemRandomSource : IRandomSource
    {
        private static readonly RandomNumberGenerator Generator = RandomNumberGenerator.Create();
        private static readonly object Gate = new object();

        /// <inheritdoc />
        /// <exception cref="ArgumentNullException"><paramref name="buffer"/> <c>null</c> ise.</exception>
        public void Fill(byte[] buffer)
        {
            if (buffer == null) throw new ArgumentNullException(nameof(buffer));
            if (buffer.Length == 0) return;
            lock (Gate) Generator.GetBytes(buffer);
        }
    }
}
