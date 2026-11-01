namespace OpenPlay.Support
{
    /// <summary>
    /// Sır metni (oturum/yenileme belirteci, parola, ticket) için sarmalayıcı.
    ///
    /// <para><b>Neden yazıldı:</b> sır bir <c>string</c> olarak durum nesnelerinde dolaşırsa <c>ToString()</c>, dize
    /// enterpolasyonu ve hata ayıklayıcı günlüğe sızar (spec §7 invariant 9). Sarmalayıcıda <see cref="ToString"/> her zaman
    /// <c>[redacted]</c> döner; değer yalnız <see cref="Reveal"/> ile, kasıtlı olarak okunur. <c>Equals</c>/<c>GetHashCode</c>
    /// değer üzerinden hesaplanmaz (başvuru eşitliği), böylece karma kodu da değeri sızdırmaz.</para>
    /// </summary>
    public sealed class SecretText
    {
        private readonly string _value;

        /// <summary>Sırrı sarar (parola girdileri için herkese açık: değer yalnız SDK içinde, giden isteğe yazılırken açılır).</summary>
        /// <param name="value">Sır; <c>null</c> olamaz.</param>
        /// <exception cref="System.ArgumentNullException"><paramref name="value"/> <c>null</c> ise.</exception>
        public SecretText(string value)
        {
            _value = Guard.NotNull(value, nameof(value));
        }

        /// <summary>Sırrın kendisini döndürür; yalnız giden isteğe yazılırken çağrılır.</summary>
        /// <returns>Sarılan metin.</returns>
        internal string Reveal() => _value;

        /// <summary>Sırrı göstermeyen sabit metin.</summary>
        /// <returns><c>[redacted]</c>.</returns>
        public override string ToString() => "[redacted]";
    }
}
