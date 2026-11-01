#if UNITY_WEBGL && !UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AOT;
using OpenPlay.Browser;

namespace OpenPlay.Unity.WebGL
{
    /// <summary>
    /// <see cref="IWebSocketBridge"/>'in WebGL uygulaması: <c>OpenPlayWebGl.jslib</c>'e <c>DllImport("__Internal")</c> ve statik geri çağrılar (SPEC-0198 P40).
    ///
    /// <para><b>Neden yazıldı:</b> WebGL'de <c>System.Net.WebSockets</c> çalışmaz; soket tarayıcının kendi <c>WebSocket</c>'indedir. Soket mantığı
    /// (kuyruk, sınır, kapanış) Unity'siz <see cref="BridgedRealtimeSocket"/>'tedir; bu sınıf yalnız çağrıları iletir ve JS olaylarını C# olaylarına
    /// çevirir. Olaylar yalnız BİLDİRİR; ileti metni <see cref="TakeMessage"/> ile çekilir (metin JS'de tutulur).</para>
    ///
    /// <para><b>Sözleşme:</b> tek örnek (<see cref="Shared"/>) ve paylaşımlı köprü; geri çağrılar <c>MonoPInvokeCallback</c> statik yöntemleridir
    /// (IL2CPP yöntemi sıyırmasın diye). Geri çağrı işaretçisi yolu ilk WebGL derlemesinde çalışmazsa değişiklik yalnız jslib'in <c>invoke</c>
    /// yardımcısındadır (<c>Module.SendMessage</c> yolu); bu arayüz aynı kalır. Adres <see cref="Create"/>'te saklanır, <see cref="Connect"/>'te
    /// jslib'e verilir (jslib <c>Create</c> yalnız alt protokolü alır, tarayıcı <c>Origin</c>'i kendisi koyar).</para>
    /// </summary>
    public sealed class WebGlSocketBridge : IWebSocketBridge
    {
        [DllImport("__Internal")] private static extern int OpenPlayWs_Create(string subProtocol);
        [DllImport("__Internal")] private static extern void OpenPlayWs_Connect(int id, string url);
        [DllImport("__Internal")] private static extern int OpenPlayWs_Send(int id, string text);
        [DllImport("__Internal")] private static extern void OpenPlayWs_Close(int id, int code, string reason);
        [DllImport("__Internal")] private static extern void OpenPlayWs_Abort(int id);
        [DllImport("__Internal")] private static extern string OpenPlayWs_TakeMessage(int id);
        [DllImport("__Internal")] private static extern string OpenPlayPage_Origin();
        [DllImport("__Internal")] private static extern void OpenPlayWs_SetCallbacks(Action<int, IntPtr> onOpen, Action<int> onMessage, Action<int, int, IntPtr> onClose, Action<int> onError);

        private static WebGlSocketBridge s_shared;

        private readonly Dictionary<int, string> _urls = new Dictionary<int, string>();

        /// <summary>Süreç boyunca tek köprü (jslib geri çağrıları tek yere gider).</summary>
        public static WebGlSocketBridge Shared
        {
            get
            {
                if (s_shared == null)
                {
                    s_shared = new WebGlSocketBridge();
                    OpenPlayWs_SetCallbacks(OnOpen, OnMessage, OnClose, OnError);
                }
                return s_shared;
            }
        }

        private WebGlSocketBridge()
        {
        }

        /// <summary>
        /// Sayfanın origin'ini (<c>window.location.origin</c>) verir; tarayıcının soket el sıkışmasına koyacağı <c>Origin</c> değeridir.
        ///
        /// **Neden yazıldı:** <c>Application.absoluteURL</c> boş ya da çözülemezse <c>OpenPlayUnity.Options</c> aynı-origin denetimi için buna düşer.
        /// # Dönüş
        /// - <see cref="string"/> — <c>https://host[:port]</c>; jslib dizge döndürmezse <c>null</c>
        /// </summary>
        public static string PageOrigin() => OpenPlayPage_Origin();

        /// <inheritdoc />
        public event Action<int, string> Opened;

        /// <inheritdoc />
        public event Action<int> MessageReady;

        /// <inheritdoc />
        public event Action<int, int, string> Closed;

        /// <inheritdoc />
        public event Action<int> Errored;

        /// <inheritdoc />
        public int Create(string url, string subProtocol)
        {
            var id = OpenPlayWs_Create(subProtocol ?? string.Empty);
            if (id > 0) _urls[id] = url;
            return id;
        }

        /// <inheritdoc />
        public void Connect(int id)
        {
            if (!_urls.TryGetValue(id, out var url)) return;
            OpenPlayWs_Connect(id, url);
        }

        /// <inheritdoc />
        public int Send(int id, string text) => OpenPlayWs_Send(id, text ?? string.Empty);

        /// <inheritdoc />
        public void Close(int id, int code, string reason) => OpenPlayWs_Close(id, code, reason ?? string.Empty);

        /// <inheritdoc />
        public void Abort(int id)
        {
            _urls.Remove(id);
            OpenPlayWs_Abort(id);
        }

        /// <inheritdoc />
        public string TakeMessage(int id) => OpenPlayWs_TakeMessage(id);

        [MonoPInvokeCallback(typeof(Action<int, IntPtr>))]
        private static void OnOpen(int id, IntPtr subProtocol)
        {
            var bridge = s_shared;
            if (bridge == null) return;
            Raise(() => bridge.Opened?.Invoke(id, subProtocol == IntPtr.Zero ? string.Empty : Marshal.PtrToStringUTF8(subProtocol)));
        }

        [MonoPInvokeCallback(typeof(Action<int>))]
        private static void OnMessage(int id)
        {
            var bridge = s_shared;
            if (bridge == null) return;
            Raise(() => bridge.MessageReady?.Invoke(id));
        }

        [MonoPInvokeCallback(typeof(Action<int, int, IntPtr>))]
        private static void OnClose(int id, int code, IntPtr reason)
        {
            var bridge = s_shared;
            if (bridge == null) return;
            var text = reason == IntPtr.Zero ? string.Empty : Marshal.PtrToStringUTF8(reason);
            bridge._urls.Remove(id);
            Raise(() => bridge.Closed?.Invoke(id, code, text));
        }

        [MonoPInvokeCallback(typeof(Action<int>))]
        private static void OnError(int id)
        {
            var bridge = s_shared;
            if (bridge == null) return;
            Raise(() => bridge.Errored?.Invoke(id));
        }

        private static void Raise(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogException(ex);
            }
        }
    }
}
#endif
