using System;
using System.Collections.Generic;
using System.Globalization;
using OpenPlay.Json;

namespace OpenPlay.Session
{
    /// <summary>Auth yanıtından okunan oturum belirteçleri (yalnız SDK içinde, durum nesnelerine girmez).</summary>
    internal sealed class AuthTokens
    {
        internal AuthTokens(string sessionToken, string refreshToken)
        {
            SessionToken = sessionToken;
            RefreshToken = refreshToken;
        }

        /// <summary>Bearer olarak gönderilen oturum belirteci (yalnız bellekte).</summary>
        internal string SessionToken { get; }

        /// <summary>Döner yenileme belirteci (<c>ISecretStore</c>'da saklanır).</summary>
        internal string RefreshToken { get; }

        public override string ToString() => "[redacted]";
    }

    /// <summary><c>GET /v1/auth/session</c> yanıtından okunan oturum kapsamı ve (varsa) profil.</summary>
    internal sealed class SessionWire
    {
        internal Guid EnvironmentId { get; set; }

        internal Guid PlayerId { get; set; }

        internal Guid SessionId { get; set; }

        internal bool? IsGuest { get; set; }

        /// <summary>Geçerli görünen ad; yoksa ya da geçersizse <c>null</c> (önceki geçerli değer korunur).</summary>
        internal string DisplayName { get; set; }

        /// <summary>E-posta alanı yanıtta geçerli biçimde vardı mı (<c>null</c> değeri dahil).</summary>
        internal bool EmailKnown { get; set; }

        /// <summary>E-posta; misafir/e-postasız için <c>null</c> (<see cref="EmailKnown"/> ile birlikte okunur).</summary>
        internal string Email { get; set; }
    }

    /// <summary>
    /// Auth uçlarının ELLE yazılmış tel tipleri: istek gövdesi kurucuları ve yanıt çözücüleri.
    ///
    /// <para><b>Neden yazıldı:</b> auth DTO'ları küçüktür ve sunucu serde'sinde sabittir; üretilmiş istemci bu kesimde kazanç getirmez. İstek gövdeleri
    /// snake_case (<c>bootstrap_token</c>, <c>refresh_token</c> ...), <c>GET /v1/auth/session</c> yanıtı camelCase (<c>displayName</c>, <c>email</c>) +
    /// snake_case kimlikler, yanıt zarfı <c>{player, tokens{session_token, refresh_token, access_token, expires_in_secs}, is_new_player}</c>'dir.
    /// <c>access_token</c> (JWT) istemcide KULLANILMAZ. Beklenmeyen biçim <see cref="ErrorKind.Contract"/> hatasıdır; bilinmeyen ek alanlar yok sayılır.</para>
    /// </summary>
    internal static class AuthWire
    {
        internal const string GuestPath = "/v1/auth/sign-in/guest";
        internal const string RefreshPath = "/v1/auth/refresh";
        internal const string LogoutPath = "/v1/auth/logout";
        internal const string SessionPath = "/v1/auth/session";
        internal const string SignUpPath = "/v1/auth/sign-up/email";
        internal const string SignInPath = "/v1/auth/sign-in/email";
        internal const string UpgradePath = "/v1/auth/guest/upgrade/email";
        internal const string ChangePasswordPath = "/v1/auth/change-password";
        internal const string DeleteAccountPath = "/v1/auth/account/delete";
        internal const string ForgotPasswordPath = "/v1/auth/forgot-password";
        internal const string ResetPasswordPath = "/v1/auth/reset-password";
        internal const string DisplayNamePath = "/v1/auth/session/display-name";

        /// <summary><c>{"bootstrap_token": …}</c> gövdesi.</summary>
        internal static JsonValue GuestBody(IJsonCodec codec, string bootstrapToken) => Obj(codec, "bootstrap_token", bootstrapToken);

        /// <summary><c>{"refresh_token": …}</c> gövdesi (yenileme ve çıkış).</summary>
        internal static JsonValue RefreshBody(IJsonCodec codec, string refreshToken) => Obj(codec, "refresh_token", refreshToken);

        /// <summary><c>{"email","password","display_name"}</c> (kayıt ve misafir terfisi; sıra TS ile aynı).</summary>
        internal static JsonValue SignUpBody(IJsonCodec codec, string email, string password, string displayName)
            => Obj(codec, "email", email, "password", password, "display_name", displayName);

        /// <summary><c>{"email","password"}</c> (e-posta girişi).</summary>
        internal static JsonValue SignInBody(IJsonCodec codec, string email, string password) => Obj(codec, "email", email, "password", password);

        /// <summary><c>{"old_password","new_password"}</c> (parola değiştirme).</summary>
        internal static JsonValue ChangePasswordBody(IJsonCodec codec, string oldPassword, string newPassword)
            => Obj(codec, "old_password", oldPassword, "new_password", newPassword);

        /// <summary><c>{"confirm": "delete_my_account"}</c> (hesap silme); the wire string is the enum's only spelling.</summary>
        internal static JsonValue DeleteAccountBody(IJsonCodec codec, AccountDeleteConfirmation confirm)
        {
            if (confirm != AccountDeleteConfirmation.DeleteMyAccount) throw new ArgumentOutOfRangeException(nameof(confirm));
            return Obj(codec, "confirm", "delete_my_account");
        }

        /// <summary><c>{"email"}</c> (sıfırlama bağlantısı isteği).</summary>
        internal static JsonValue ForgotBody(IJsonCodec codec, string email) => Obj(codec, "email", email);

        /// <summary><c>{"token","new_password"}</c> (parola sıfırlama).</summary>
        internal static JsonValue ResetBody(IJsonCodec codec, string token, string newPassword) => Obj(codec, "token", token, "new_password", newPassword);

        /// <summary><c>{"displayName"}</c> (görünen ad değişikliği; camelCase).</summary>
        internal static JsonValue RenameBody(IJsonCodec codec, string displayName) => Obj(codec, "displayName", displayName);

        /// <summary>Verilen çift listesinden (ad, metin) kompakt bir JSON nesnesi kurar; sıra korunur.</summary>
        internal static JsonValue Obj(IJsonCodec codec, params string[] namesAndValues)
        {
            var props = new List<KeyValuePair<string, JsonValue>>();
            for (var i = 0; i + 1 < namesAndValues.Length; i += 2)
            {
                props.Add(new KeyValuePair<string, JsonValue>(namesAndValues[i], codec.String(namesAndValues[i + 1])));
            }
            return codec.Object(props);
        }

        /// <summary>Auth başarı zarfından belirteçleri okur; <c>access_token</c> ve <c>player</c> kullanılmaz.</summary>
        /// <param name="body">Yanıt gövdesi (<c>default</c> olabilir).</param>
        /// <returns>Belirteçler.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Contract"/>: zarf ya da belirteç biçimi beklenenden farklıysa.</exception>
        internal static AuthTokens ParseAuthResponse(JsonValue body)
        {
            if (body.IsDefault || body.Kind != JsonKind.Object) throw Contract("auth_response_invalid");
            if (!body.TryGetProperty("tokens", out var tokens) || tokens.Kind != JsonKind.Object) throw Contract("auth_response_invalid");
            var session = ReadToken(tokens, "session_token");
            var refresh = ReadToken(tokens, "refresh_token");
            return new AuthTokens(session, refresh);
        }

        /// <summary><c>GET /v1/auth/session</c> yanıtını çözer; profil alanları isteğe bağlı görüntü verisidir, bozuk değer atılır.</summary>
        /// <param name="body">Yanıt gövdesi.</param>
        /// <param name="expectedEnvironment">İstemcinin ortamı; farklıysa <see cref="ErrorKind.Auth"/>.</param>
        /// <returns>Oturum kapsamı.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Contract"/> bozuk kimlik/tür; <see cref="ErrorKind.Auth"/> başka ortam.</exception>
        internal static SessionWire ParseSession(JsonValue body, Guid expectedEnvironment)
        {
            if (body.IsDefault || body.Kind != JsonKind.Object) throw Contract("session_shape_invalid");
            var environment = ReadUuid(body, "environment_id", "environmentId");
            var player = ReadUuid(body, "player_id", "playerId");
            var session = ReadUuid(body, "session_id", "sessionId");
            if (environment != expectedEnvironment) throw new OpenPlayException(ErrorKind.Auth, null, 0, null, "read_session");
            bool? isGuest = null;
            if (TryGet(body, "is_guest", "isGuest", out var guest) && guest.Kind != JsonKind.Null)
            {
                if (guest.Kind != JsonKind.Bool) throw Contract("session_shape_invalid");
                isGuest = guest.GetBool();
            }
            var wire = new SessionWire { EnvironmentId = environment, PlayerId = player, SessionId = session, IsGuest = isGuest };
            if (body.TryGetProperty("displayName", out var name)) wire.DisplayName = ProfileText(name, 1, 256);
            if (body.TryGetProperty("email", out var email))
            {
                if (email.Kind == JsonKind.Null)
                {
                    wire.EmailKnown = true;
                }
                else
                {
                    var text = ProfileText(email, 3, 320);
                    if (text != null)
                    {
                        wire.EmailKnown = true;
                        wire.Email = text;
                    }
                }
            }
            return wire;
        }

        /// <summary>Görünen ad değişikliği yanıtından (<c>{"displayName": …}</c>) adı okur; geçersizse <c>null</c>.</summary>
        /// <param name="body">Yanıt gövdesi.</param>
        /// <returns>Ad ya da <c>null</c>.</returns>
        internal static string ParseRenameResponse(JsonValue body)
        {
            if (body.IsDefault || body.Kind != JsonKind.Object) throw Contract("rename_response_invalid");
            return body.TryGetProperty("displayName", out var name) ? ProfileText(name, 1, 256) : null;
        }

        /// <summary>Belirteç biçimi: 1..4096 yazdırılabilir ASCII (boşluksuz).</summary>
        /// <param name="value">Aday.</param>
        /// <returns>Geçerliyse <c>true</c>.</returns>
        internal static bool IsSafeToken(string value)
        {
            if (value == null || value.Length < 1 || value.Length > 4096) return false;
            for (var i = 0; i < value.Length; i++)
            {
                if (value[i] < 0x21 || value[i] > 0x7e) return false;
            }
            return true;
        }

        private static string ReadToken(JsonValue tokens, string name)
        {
            if (!tokens.TryGetProperty(name, out var value) || value.Kind != JsonKind.String) throw Contract("auth_response_invalid");
            var text = value.GetString();
            if (!IsSafeToken(text)) throw Contract("auth_response_invalid");
            return text;
        }

        private static bool TryGet(JsonValue obj, string snake, string camel, out JsonValue value)
        {
            return obj.TryGetProperty(snake, out value) || obj.TryGetProperty(camel, out value);
        }

        private static Guid ReadUuid(JsonValue obj, string snake, string camel)
        {
            if (!TryGet(obj, snake, camel, out var value) || value.Kind != JsonKind.String) throw Contract("session_shape_invalid");
            if (!Guid.TryParseExact(value.GetString(), "D", out var id)) throw Contract("session_shape_invalid");
            return id;
        }

        private static string ProfileText(JsonValue value, int min, int max)
        {
            if (value.Kind != JsonKind.String) return null;
            var text = value.GetString();
            if (text.Length < min || text.Length > max) return null;
            for (var i = 0; i < text.Length; i++)
            {
                if (text[i] < 0x20 || text[i] == 0x7f) return null;
            }
            return text;
        }

        private static OpenPlayException Contract(string code) => new OpenPlayException(ErrorKind.Contract, null, 0, code, "auth.wire");
    }
}
