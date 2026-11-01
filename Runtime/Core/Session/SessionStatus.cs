namespace OpenPlay.Session
{
    /// <summary>
    /// Oyuncu oturumunun durum makinesi değerleri (SPEC-0198 §8.3; TS <c>SessionState.status</c> ile aynı dokuz durum).
    ///
    /// <para><b>Neden yazıldı:</b> oyun arayüzü "giriş yapıldı mı, yenileniyor mu, yeniden giriş gerekli mi, banlı mı" ayrımını tek bir
    /// enum'dan okur; metin karşılaştırması yoktur (AGENTS §11 karşılığı).</para>
    /// </summary>
    public enum SessionStatus
    {
        /// <summary>Oturum yok; <c>SignInGuestAsync</c>, e-posta girişi ya da <c>RestoreAsync</c> yapılabilir.</summary>
        SignedOut,

        /// <summary>Bir giriş ya da geri yükleme çağrısı sürüyor.</summary>
        Authenticating,

        /// <summary>Oturum açık ve doğrulanmış; <see cref="SessionState.PlayerId"/> ve profil alanları doludur.</summary>
        Authenticated,

        /// <summary>Yenileme belirteci ile oturum yenileniyor.</summary>
        Refreshing,

        /// <summary>Oturum kayboldu ya da yenilenemedi; yeniden giriş (ya da <c>RestoreAsync</c>) gerekir.</summary>
        ReauthRequired,

        /// <summary>Çıkış isteği sürüyor.</summary>
        SigningOut,

        /// <summary>Çıkış isteğinin sonucu belirsiz; sunucu oturumu kapanmamış olabilir, <c>LogoutAsync</c> yeniden denenebilir.</summary>
        LogoutUncertain,

        /// <summary>Hesap banlı (<c>account_banned</c>); terminaldir, yalnız <c>LogoutAsync</c> ile çıkılır.</summary>
        Banned,

        /// <summary>İstemci kapatıldı; hiçbir çağrı kabul edilmez.</summary>
        Disposed,
    }
}
