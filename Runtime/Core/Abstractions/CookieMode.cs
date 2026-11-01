namespace OpenPlay.Transport
{
    /// <summary>
    /// SDK'nın oturum/CSRF çerezlerini kimin taşıdığını söyleyen kip (SPEC-0198 P37, DESIGN §12.85).
    ///
    /// <para><b>Neden yazıldı:</b> yerel taşıma çerez motoru taşımaz, çerezleri elle okur ve yazar (<see cref="Manual"/>); WebGL'de ise
    /// tarayıcı çerez kavanozunu, <c>Origin</c>'i ve <c>User-Agent</c>'ı kendisi yönetir, oturum çerezleri sayfa JS'inden okunamaz
    /// (HttpOnly). İki dünya aynı boru hattını paylaşır; fark yalnız bu kiple seçilir.</para>
    /// </summary>
    public enum CookieMode
    {
        /// <summary>Varsayılan: <c>Cookie</c>/<c>Origin</c>/<c>Authorization</c> SDK tarafından yazılır, <c>Set-Cookie</c> SDK tarafından okunur.</summary>
        Manual = 0,

        /// <summary>
        /// WebGL: <c>Cookie</c>, <c>Origin</c>, <c>Authorization</c> ve <c>User-Agent</c> SDK tarafından ASLA yazılmaz (tarayıcı koyar ya da yasaktır);
        /// <c>Set-Cookie</c> okunmaz; CSRF çifti yalnız <c>x-csrf-token</c> belirtecidir. Yalnız aynı origin (<see cref="SameOriginRule"/>).
        /// </summary>
        Browser = 1,
    }
}
