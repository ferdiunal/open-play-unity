using System;
using OpenPlay.Support;
using OpenPlay.Transport;
#if UNITY_WEBGL && !UNITY_EDITOR
using OpenPlay.Browser;
using OpenPlay.Unity.WebGL;
using UnityEngine;
#else
using OpenPlay.Native;
#endif

namespace OpenPlay.Unity
{
    /// <summary>
    /// Unity için varsayılanları bir araya getiren ince yapıştırıcı: taşıma, depo, zamanlayıcı ve olay bağlamı.
    ///
    /// <para><b>Neden yazıldı:</b> <see cref="OpenPlayOptions"/> bilerek hiçbir Unity türüne bağlı değildir (çekirdek
    /// <c>noEngineReferences</c>); Unity geliştiricisi tek satırla <c>OpenPlayClient.Create(OpenPlayUnity.Options(url, envId))</c>
    /// diyebilsin diye bu sınıf ana iş parçacığı pompasını, <c>PlayerPrefs</c> deposunu ve yerel taşımayı seçer.
    /// WebGL oynatıcısında (<c>UNITY_WEBGL &amp;&amp; !UNITY_EDITOR</c>) tarayıcı kümesi seçilir: <c>UnityWebRequest</c> taşıması, jslib WebSocket
    /// köprüsü, <c>setTimeout</c> tabanlı zamanlayıcı ve <see cref="CookieMode.Browser"/> (SPEC-0198 P42); Editor'de WebGL hedefi seçili olsa
    /// bile yerel küme döner (oynat moduna giren geliştirici SDK'yı kullanabilsin).</para>
    /// </summary>
    public static class OpenPlayUnity
    {
        /// <summary>
        /// Platformun varsayılan taşıma kümesini verir.
        ///
        /// **Neden yazıldı:** yerel hedeflerde (Android, Windows, macOS, iOS, Linux ve Editor) <c>HttpClient</c> + <c>ClientWebSocket</c>, WebGL
        /// oynatıcısında tarayıcı kümesi (<see cref="CookieMode.Browser"/>) varsayılandır; ikisi de aynı çekirdeği sürer.
        /// # Dönüş
        /// - <see cref="TransportSet"/> — yerelde her çağrıda yeni <c>NativeHttpTransport</c> ve soket fabrikası; WebGL'de
        ///   <c>UnityWebRequestTransport</c> ve <c>BridgedRealtimeSocket</c> fabrikası (paylaşımlı köprü ve zamanlayıcı)
        /// </summary>
        public static TransportSet DefaultTransport()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            var scheduler = WebGlScheduler();
            var bridge = WebGlSocketBridge.Shared;
            return new TransportSet(
                new UnityWebRequestTransport(),
                () => new BridgedRealtimeSocket(bridge, scheduler, WebGlCloseTimeout),
                CookieMode.Browser);
#else
            return new TransportSet(new NativeHttpTransport(), () => new NativeRealtimeSocket());
#endif
        }

        /// <summary>
        /// <c>PlayerPrefs</c> tabanlı oturum deposunu verir. <b>Güvenli depo değildir</b> (bkz. <see cref="PlayerPrefsSecretStore"/>).
        /// </summary>
        public static ISecretStore PlayerPrefsStore() => new PlayerPrefsSecretStore();

        /// <summary>
        /// Unity varsayılanlarıyla dolu <see cref="OpenPlayOptions"/> üretir.
        ///
        /// **Neden yazıldı:** taşıma, depo, zamanlayıcı ve olay bağlamı elle bağlanırsa her oyun aynı hatayı tekrarlar.
        /// # Parametreler
        /// - <paramref name="baseUrl"/> — Open Play API kök adresi (üretimde <c>https</c>)
        /// - <paramref name="environmentId"/> — ortam kimliği
        /// # Dönüş
        /// - <see cref="OpenPlayOptions"/> — <c>Transport</c>, <c>SecretStore</c>, <c>Scheduler</c> ve <c>EventContext</c> dolu;
        ///   WebGL oynatıcısında ek olarak <c>PageOrigin</c> (<c>Application.absoluteURL</c>) ve ana makine zamanlayıcısı;
        ///   <c>AllowInsecureTransport</c> varsayılan <c>false</c> kalır.
        /// </summary>
        public static OpenPlayOptions Options(Uri baseUrl, Guid environmentId)
        {
            var pump = MainThreadPump.Instance;
            var options = new OpenPlayOptions
            {
                BaseUrl = baseUrl,
                EnvironmentId = environmentId,
                Transport = DefaultTransport(),
                SecretStore = PlayerPrefsStore(),
                Scheduler = pump.Scheduler,
                EventContext = pump.Context,
            };
#if UNITY_WEBGL && !UNITY_EDITOR
            // Gizli sekmede kare yoktur: zamanlayıcı kareyle değil tarayıcının setTimeout'uyla sürülür (TD-873).
            options.Scheduler = WebGlScheduler();
            options.PageOrigin = WebGlPageOrigin();
#endif
            return options;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        private static readonly TimeSpan WebGlCloseTimeout = TimeSpan.FromSeconds(5);
        private static HostTimerScheduler s_webGlScheduler;

        private static HostTimerScheduler WebGlScheduler()
        {
            if (s_webGlScheduler == null)
            {
                var host = WebGlTimerHost.Shared;
                var scheduler = new HostTimerScheduler(host) { OnCallbackError = ex => Debug.LogException(ex) };
                host.Fired += scheduler.Fire;
                s_webGlScheduler = scheduler;
            }
            return s_webGlScheduler;
        }

        private static Uri WebGlPageOrigin()
        {
            if (Uri.TryCreate(Application.absoluteURL, UriKind.Absolute, out var page)) return page;
            return Uri.TryCreate(WebGlSocketBridge.PageOrigin(), UriKind.Absolute, out var origin) ? origin : null;
        }
#endif
    }
}
