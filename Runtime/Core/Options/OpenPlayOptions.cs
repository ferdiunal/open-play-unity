using System;
using System.Threading;
using OpenPlay.Diagnostics;
using OpenPlay.Json;
using OpenPlay.Realtime;
using OpenPlay.Support;
using OpenPlay.Transport;

namespace OpenPlay
{
    /// <summary>
    /// <c>OpenPlayClient.Create</c>'e verilen yapılandırma.
    ///
    /// <para><b>Neden yazıldı:</b> bütün güvenlik kararları (taşıma şeması, <c>Origin</c>, sınırlar) tek yerde ve istemci
    /// oluşturulmadan ÖNCE doğrulanır: <see cref="Validate"/> ilk hatayı <see cref="ErrorKind.Configuration"/> olarak fırlatır.
    /// Varsayılanlar güvenli taraftadır (<see cref="AllowInsecureTransport"/> kapalı).</para>
    ///
    /// <para><see cref="SecretStore"/> ve <see cref="Scheduler"/> boş bırakılabilir, varsayılanları <c>Create</c> seçer; <see cref="Realtime"/>
    /// boş bırakılırsa varsayılan <see cref="RealtimeOptions"/> kullanılır.</para>
    /// </summary>
    public sealed class OpenPlayOptions
    {
        /// <summary>Varsayılan toplam istek süresi (ms).</summary>
        public const int DefaultTimeoutMs = 15000;

        /// <summary>İzin verilen en büyük <see cref="TimeoutMs"/> (ms).</summary>
        public const int MaxTimeoutMs = 120000;

        /// <summary>Varsayılan en büyük yanıt gövdesi (2 MiB).</summary>
        public const int DefaultMaxResponseBytes = 2 * 1024 * 1024;

        /// <summary>İzin verilen en büyük <see cref="MaxResponseBytes"/> (16 MiB).</summary>
        public const int MaxMaxResponseBytes = 16 * 1024 * 1024;

        /// <summary>Open Play API kök adresi (mutlak <c>https</c>; geliştirmede loopback <c>http</c>). Sorgu, parça ve kullanıcı bilgisi içeremez.</summary>
        public Uri BaseUrl { get; set; }

        /// <summary>Oyun ortamının kimliği (<c>x-crx-env</c> başlığı); boş (<see cref="Guid.Empty"/>) olamaz.</summary>
        public Guid EnvironmentId { get; set; }

        /// <summary>
        /// Ticket POST'u ve WebSocket upgrade'inde gönderilen sabit <c>Origin</c>; <c>null</c> ise <see cref="BaseUrl"/>'in
        /// şema + ana makine + varsayılan olmayan port'u kullanılır. Sunucuda <c>CRX_AUTH_TRUSTED_ORIGINS</c> listesinde olmalıdır.
        /// </summary>
        public Uri NativeOrigin { get; set; }

        /// <summary>
        /// Yalnız <see cref="CookieMode.Browser"/> kipinde: sayfanın adresi (WebGL'de <c>Application.absoluteURL</c>); <see cref="BaseUrl"/> ile AYNI
        /// origin olmalıdır (şema + ana makine + varsayılan olmayan port; yol yok sayılır). <see cref="CookieMode.Manual"/> kipinde yok sayılır.
        /// </summary>
        public Uri PageOrigin { get; set; }

        /// <summary>
        /// Yalnız geliştirme: düz <c>http</c>/<c>ws</c> taşımaya, yalnız loopback adreslerinde (<c>localhost</c>, <c>127.0.0.1</c>,
        /// <c>::1</c>) izin verir. Varsayılan <c>false</c>.
        /// </summary>
        public bool AllowInsecureTransport { get; set; }

        /// <summary>HTTP ve WebSocket taşıma çifti; boş olamaz.</summary>
        public TransportSet Transport { get; set; }

        /// <summary>Kalıcı sır deposu (misafir bootstrap sırrı, yenileme belirteci); <c>null</c> ise <c>Create</c> bellek deposu seçer.</summary>
        public ISecretStore SecretStore { get; set; }

        /// <summary>Zamanlayıcı; <c>null</c> ise <c>Create</c> varsayılanı seçer.</summary>
        public IScheduler Scheduler { get; set; }

        /// <summary>Olayların tetikleneceği bağlam; <c>null</c> ise <c>Create</c> anındaki <see cref="SynchronizationContext.Current"/>, o da yoksa satır içi.</summary>
        public SynchronizationContext EventContext { get; set; }

        /// <summary>Rastgele bayt kaynağı (<c>Idempotency-Key</c>, jitter); <c>null</c> ise kriptografik güvenli kaynak.</summary>
        public IRandomSource Random { get; set; }

        /// <summary>JSON kodlayıcı (dikişi); <c>null</c> ise <see cref="ResolveJsonCodec"/> Newtonsoft uygulamasını seçer.</summary>
        public IJsonCodec JsonCodec { get; set; }

        /// <summary>Tüm istek için toplam süre sınırı, ms; 1..120000, varsayılan 15000.</summary>
        public int TimeoutMs { get; set; } = DefaultTimeoutMs;

        /// <summary>En büyük yanıt gövdesi, bayt; 1..16 MiB, varsayılan 2 MiB.</summary>
        public int MaxResponseBytes { get; set; } = DefaultMaxResponseBytes;

        /// <summary>
        /// The <c>User-Agent</c> header. When it is <c>null</c> the client sends <c>OpenPlay-Unity/&lt;version&gt;</c>; a browser build sends its own and the SDK adds
        /// nothing. No control characters.
        /// </summary>
        public string UserAgent { get; set; }

        /// <summary>
        /// A name for a separate player on the same device, for example <c>second</c>: lower-case letters, digits, <c>_</c> and <c>-</c>, at most 32 characters.
        /// Two copies of the game with different profiles keep different players. Leave it <c>null</c> in the released game: setting or changing it later
        /// starts a new guest, because the stored keys change with it. In a browser build the sign-in cookie belongs to the browser, so two tabs still share
        /// one signed-in player.
        /// </summary>
        public string Profile { get; set; }

        /// <summary>
        /// Receives what the SDK does (requests, retries, realtime frames and states), for logs and support. It runs on <see cref="EventContext"/>;
        /// an exception it throws is ignored. The events never hold tokens, message bodies or ids.
        /// </summary>
        public Action<DiagnosticEvent> Diagnostics { get; set; }

        /// <summary>Realtime istemci ayarları; <c>null</c> ise varsayılanlar.</summary>
        public RealtimeOptions Realtime { get; set; }

        /// <summary>Yapılandırmayı doğrular.</summary>
        /// <exception cref="OpenPlayException">
        /// İlk hata <see cref="ErrorKind.Configuration"/> ile; <see cref="OpenPlayException.Code"/> sırayla:
        /// <c>base_url_required</c>, <c>base_url_scheme_invalid</c>, <c>base_url_invalid</c>, <c>environment_id_required</c>,
        /// <c>transport_required</c>, <c>insecure_transport_not_allowed</c>, <c>insecure_transport_not_loopback</c>,
        /// yalnız <see cref="CookieMode.Browser"/> kipinde <c>webgl_page_origin_required</c>, <c>webgl_cross_origin_unsupported</c>,
        /// <c>webgl_user_agent_unsupported</c>, <c>webgl_native_origin_unsupported</c>, ardından
        /// <c>native_origin_invalid</c>, <c>timeout_out_of_range</c>, <c>max_response_bytes_out_of_range</c>, <c>user_agent_invalid</c>, <c>profile_invalid</c>,
        /// ardından <see cref="RealtimeOptions.Validate"/> kodları (<c>realtime_*_out_of_range</c>).
        /// </exception>
        public void Validate()
        {
            if (BaseUrl == null || !BaseUrl.IsAbsoluteUri) throw Guard.ConfigurationError("base_url_required");
            var scheme = BaseUrl.Scheme.ToLowerInvariant();
            if (scheme != "http" && scheme != "https") throw Guard.ConfigurationError("base_url_scheme_invalid");
            if (BaseUrl.UserInfo.Length != 0 || BaseUrl.Query.Length != 0 || BaseUrl.Fragment.Length != 0)
            {
                throw Guard.ConfigurationError("base_url_invalid");
            }
            if (EnvironmentId == Guid.Empty) throw Guard.ConfigurationError("environment_id_required");
            if (Transport == null) throw Guard.ConfigurationError("transport_required");
            if (scheme == "http")
            {
                if (!AllowInsecureTransport) throw Guard.ConfigurationError("insecure_transport_not_allowed");
                if (!IsLoopbackHost(BaseUrl.Host)) throw Guard.ConfigurationError("insecure_transport_not_loopback");
            }
            if (Transport.CookieMode == CookieMode.Browser)
            {
                // WebGL: tarayıcı Origin/User-Agent'ı kendisi koyar; çapraz origin'de sunucuda CORS yoktur (TD-861) → yüksek sesle başarısız ol.
                if (PageOrigin == null || !PageOrigin.IsAbsoluteUri || (PageOrigin.Scheme != Uri.UriSchemeHttp && PageOrigin.Scheme != Uri.UriSchemeHttps))
                {
                    throw Guard.ConfigurationError("webgl_page_origin_required");
                }
                if (!SameOriginRule.Matches(PageOrigin, BaseUrl)) throw Guard.ConfigurationError("webgl_cross_origin_unsupported");
                if (UserAgent != null) throw Guard.ConfigurationError("webgl_user_agent_unsupported");
                if (NativeOrigin != null) throw Guard.ConfigurationError("webgl_native_origin_unsupported");
            }
            if (NativeOrigin != null) NativeOriginRule.Normalize(NativeOrigin);
            if (TimeoutMs < 1 || TimeoutMs > MaxTimeoutMs) throw Guard.ConfigurationError("timeout_out_of_range");
            if (MaxResponseBytes < 1 || MaxResponseBytes > MaxMaxResponseBytes) throw Guard.ConfigurationError("max_response_bytes_out_of_range");
            if (UserAgent != null && !IsSafeHeaderValue(UserAgent)) throw Guard.ConfigurationError("user_agent_invalid");
            if (!string.IsNullOrEmpty(Profile) && !IsProfile(Profile)) throw Guard.ConfigurationError("profile_invalid");
            if (Realtime != null) Realtime.Validate();
        }

        /// <summary>Ticket POST'unda ve upgrade'de gönderilecek tek <c>Origin</c> dizgesini döndürür.</summary>
        /// <returns>Açık <see cref="NativeOrigin"/> normalleştirilmiş haliyle; yoksa <see cref="BaseUrl"/>'den türetilmiş dizge.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Configuration"/> (<c>native_origin_invalid</c>) geçersiz değerde.</exception>
        internal string ResolveNativeOrigin()
        {
            return NativeOrigin != null ? NativeOriginRule.Normalize(NativeOrigin) : NativeOriginRule.Derive(BaseUrl);
        }

        /// <summary>Kullanılacak JSON kodlayıcıyı döndürür.</summary>
        /// <returns>Açık <see cref="JsonCodec"/>; yoksa <see cref="NewtonsoftJsonCodec.Instance"/>.</returns>
        internal IJsonCodec ResolveJsonCodec() => JsonCodec ?? NewtonsoftJsonCodec.Instance;

        private static bool IsLoopbackHost(string host)
        {
            var h = host.ToLowerInvariant();
            return h == "localhost" || h == "127.0.0.1" || h == "[::1]" || h == "::1";
        }

        /// <summary><c>^[a-z0-9_-]{1,32}$</c>.</summary>
        private static bool IsProfile(string value)
        {
            if (value.Length < 1 || value.Length > 32) return false;
            foreach (var c in value)
            {
                if (!((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_' || c == '-')) return false;
            }
            return true;
        }

        private static bool IsSafeHeaderValue(string value)
        {
            if (value.Length == 0 || value.Length > 256) return false;
            for (var i = 0; i < value.Length; i++)
            {
                var c = value[i];
                if (c < 0x20 || c == 0x7f) return false;
            }
            return true;
        }
    }
}
