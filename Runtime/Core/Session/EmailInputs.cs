using OpenPlay.Support;

namespace OpenPlay.Session
{
    /// <summary>
    /// E-posta ile kayıt girdisi (<c>POST /v1/auth/sign-up/email</c>; .3).
    ///
    /// <para><b>Neden yazıldı:</b> parola <see cref="SecretText"/> olarak taşınır: <c>ToString()</c>, hata ayıklayıcı ve günlükler onu göstermez.
    /// Taşıma sınırları istek atılmadan denetlenir (e-posta 3..320, parola 1..1024, görünen ad 1..256, C0/DEL kontrol karakteri yok); parola
    /// politikası ve ad kuralları sunucudadır.</para>
    /// </summary>
    public sealed class SignUpEmailInput
    {
        /// <summary>E-posta adresi.</summary>
        public string Email { get; set; }

        /// <summary>Parola (sarmalanmış sır).</summary>
        public SecretText Password { get; set; }

        /// <summary>Görünen ad.</summary>
        public string DisplayName { get; set; }

        /// <summary>Girdinin hiçbir alanını göstermeyen metin.</summary>
        /// <returns>Sabit metin.</returns>
        public override string ToString() => nameof(SignUpEmailInput);
    }

    /// <summary>E-posta ile giriş girdisi (<c>POST /v1/auth/sign-in/email</c>); parola sarmalanmış sırdır.</summary>
    public sealed class SignInEmailInput
    {
        /// <summary>E-posta adresi.</summary>
        public string Email { get; set; }

        /// <summary>Parola (sarmalanmış sır).</summary>
        public SecretText Password { get; set; }

        /// <summary>Girdinin hiçbir alanını göstermeyen metin.</summary>
        /// <returns>Sabit metin.</returns>
        public override string ToString() => nameof(SignInEmailInput);
    }

    /// <summary>Misafiri aynı oyuncu kimliğinde e-posta hesabına terfi ettirme girdisi (<c>POST /v1/auth/guest/upgrade/email</c>).</summary>
    public sealed class UpgradeGuestInput
    {
        /// <summary>E-posta adresi.</summary>
        public string Email { get; set; }

        /// <summary>Parola (sarmalanmış sır).</summary>
        public SecretText Password { get; set; }

        /// <summary>Görünen ad.</summary>
        public string DisplayName { get; set; }

        /// <summary>Girdinin hiçbir alanını göstermeyen metin.</summary>
        /// <returns>Sabit metin.</returns>
        public override string ToString() => nameof(UpgradeGuestInput);
    }

    /// <summary>Parola değiştirme girdisi (<c>POST /v1/auth/change-password</c>); başarıda oyuncunun TÜM oturumları düşer.</summary>
    public sealed class ChangePasswordInput
    {
        /// <summary>Mevcut parola (sarmalanmış sır).</summary>
        public SecretText CurrentPassword { get; set; }

        /// <summary>Yeni parola (sarmalanmış sır); politika sunucudadır.</summary>
        public SecretText NewPassword { get; set; }

        /// <summary>Girdinin hiçbir alanını göstermeyen metin.</summary>
        /// <returns>Sabit metin.</returns>
        public override string ToString() => nameof(ChangePasswordInput);
    }

    /// <summary>The explicit confirmation a player must give before their account is deleted.</summary>
    public enum AccountDeleteConfirmation
    {
        /// <summary>No confirmation was given; the request is rejected before anything is sent.</summary>
        None = 0,

        /// <summary>The player confirmed they want their account permanently deleted.</summary>
        DeleteMyAccount = 1,
    }

    /// <summary>Input of <see cref="PlayerSession.DeleteAccountAsync"/> (<c>POST /v1/auth/account/delete</c>).</summary>
    public sealed class DeleteAccountInput
    {
        /// <summary>The explicit confirmation; must be <see cref="AccountDeleteConfirmation.DeleteMyAccount"/>.</summary>
        public AccountDeleteConfirmation Confirm { get; set; }

        /// <summary>Text that shows no field of the input.</summary>
        /// <returns>A constant string.</returns>
        public override string ToString() => nameof(DeleteAccountInput);
    }

    /// <summary>Parola sıfırlama bağlantısı isteme girdisi (<c>POST /v1/auth/forgot-password</c>); sunucu yanıtı adres varlığını sızdırmaz.</summary>
    public sealed class PasswordResetRequestInput
    {
        /// <summary>E-posta adresi.</summary>
        public string Email { get; set; }

        /// <summary>Girdinin hiçbir alanını göstermeyen metin.</summary>
        /// <returns>Sabit metin.</returns>
        public override string ToString() => nameof(PasswordResetRequestInput);
    }

    /// <summary>Parolayı e-postayla gelen tek kullanımlık belirteçle sıfırlama girdisi (<c>POST /v1/auth/reset-password</c>).</summary>
    public sealed class ResetPasswordInput
    {
        /// <summary>E-postadaki tek kullanımlık belirteç (1..512, <c>[A-Za-z0-9_-]</c>); bir sırdır, hataya girmez.</summary>
        public SecretText Token { get; set; }

        /// <summary>Yeni parola (sarmalanmış sır).</summary>
        public SecretText NewPassword { get; set; }

        /// <summary>Girdinin hiçbir alanını göstermeyen metin.</summary>
        /// <returns>Sabit metin.</returns>
        public override string ToString() => nameof(ResetPasswordInput);
    }
}
