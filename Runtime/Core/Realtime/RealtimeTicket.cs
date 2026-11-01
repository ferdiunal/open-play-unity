namespace OpenPlay.Realtime
{
    /// <summary>
    /// Tek kullanımlık WebSocket bileti (<c>POST /v1/realtime/tickets</c> yanıtı).
    ///
    /// <para><b>Neden yazıldı:</b> bilet bir sırdır; <c>string</c> olarak durum nesnelerinde dolaşırsa <c>ToString()</c> ve hata ayıklayıcıya sızar
    /// (spec §7 invariant 9). <see cref="ToString"/> sabit metin döner; değer yalnız <see cref="Reveal"/> ile, <c>Authenticate</c> çerçevesi
    /// yazılırken okunur ve hiçbir hata/durum nesnesine girmez.</para>
    /// </summary>
    internal sealed class RealtimeTicket
    {
        private readonly string _value;

        internal RealtimeTicket(string value)
        {
            _value = value;
        }

        /// <summary>Biletin kendisi; yalnız <c>Authenticate</c> kodlanırken çağrılır.</summary>
        /// <returns>Bilet metni.</returns>
        internal string Reveal() => _value;

        /// <summary>Bileti göstermeyen sabit metin.</summary>
        /// <returns><c>[redacted]</c>.</returns>
        public override string ToString() => "[redacted]";
    }
}
