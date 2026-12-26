using System;

namespace OpenPlay.Realtime
{
    /// <summary>
    /// Bir realtime modülünün girdi (<c>input</c>) tanımı: artifact <c>modules.&lt;ad&gt;.input</c> girdisi.
    ///
    /// <para><b>Neden yazıldı:</b> istemci hız sınırı ve boyut kapısı sunucunun bildirdiği değerlerle çalışır; değerler doğrulanmadan taşınır
    /// (kötü biçimli üst veri 'te <see cref="ErrorKind.Contract"/> ile GÖNDERİM SIRASINDA kapanır, sessizce yutulmaz).</para>
    /// </summary>
    public sealed class RealtimeInputSpec
    {
        /// <summary>Tanımı oluşturur.</summary>
        /// <param name="messageType">Girdi ileti türü (örn. <c>arena.drive.input</c>).</param>
        /// <param name="schemaVersion">Yük şema sürümü (en az 1).</param>
        /// <param name="maxBytes">Çerçevenin en büyük boyutu (bayt); <c>null</c> ise 4 KiB sıkı girdi sınırı.</param>
        /// <param name="ratePerSecond">Saniyedeki dolum hızı; <c>null</c> ise istemci kovası yoktur, yalnız boru hattı penceresi uygulanır.</param>
        /// <param name="burst">Sunucu burst'ü; <c>null</c> ise istemci kovası yoktur. Etkin pencereyi de sınırlar.</param>
        public RealtimeInputSpec(string messageType, int schemaVersion, int? maxBytes = null, int? ratePerSecond = null, int? burst = null)
        {
            MessageType = messageType;
            SchemaVersion = schemaVersion;
            MaxBytes = maxBytes;
            RatePerSecond = ratePerSecond;
            Burst = burst;
        }

        /// <summary>Girdi ileti türü.</summary>
        public string MessageType { get; }

        /// <summary>Yük şema sürümü.</summary>
        public int SchemaVersion { get; }

        /// <summary>Çerçevenin en büyük boyutu (bayt) ya da <c>null</c>.</summary>
        public int? MaxBytes { get; }

        /// <summary>Saniyedeki dolum hızı ya da <c>null</c>.</summary>
        public int? RatePerSecond { get; }

        /// <summary>Sunucu burst'ü ya da <c>null</c>.</summary>
        public int? Burst { get; }

        /// <summary>
        /// At least this many inputs may wait for their answer, whatever <see cref="RealtimeOptions.MaxPendingInputs"/> says. Set for modules of the SDK that send many
        /// small messages, where a player far from the server would otherwise lose some.
        /// </summary>
        internal int MinPendingInputs { get; set; }
    }

    /// <summary>
    /// Bir realtime modülünün geçici durum (<c>state</c>) tanımı: artifact <c>modules.&lt;ad&gt;.state</c> girdisi.
    ///
    /// <para><b>Neden yazıldı:</b> durumu olan modülün aboneliği ilk <c>Snapshot</c>'a kadar <see cref="RealtimeSubscriptionState.Recovering"/> kalır;
    /// gelen anlık görüntü bu tanımla (ileti türü, şema sürümü, boyut) doğrulanır.</para>
    /// </summary>
    public sealed class RealtimeStateSpec
    {
        /// <summary>Varsayılan en büyük anlık görüntü yükü (64 KiB).</summary>
        public const int DefaultMaxBytes = 64 * 1024;

        /// <summary>Tanımı oluşturur.</summary>
        /// <param name="messageType">Durum ileti türü (örn. <c>arena.drive.state</c>).</param>
        /// <param name="schemaVersion">Yük şema sürümü (en az 1).</param>
        /// <param name="maxBytes">Yük JSON'unun en büyük boyutu (bayt); varsayılan 64 KiB.</param>
        public RealtimeStateSpec(string messageType, int schemaVersion, int maxBytes = DefaultMaxBytes)
        {
            MessageType = messageType;
            SchemaVersion = schemaVersion;
            MaxBytes = maxBytes;
        }

        /// <summary>Durum ileti türü.</summary>
        public string MessageType { get; }

        /// <summary>Yük şema sürümü.</summary>
        public int SchemaVersion { get; }

        /// <summary>Yük JSON'unun en büyük boyutu (bayt).</summary>
        public int MaxBytes { get; }
    }

    /// <summary>
    /// Abone olunacak realtime modülünün tanımı: eklenti, modül kimliği, girdi ve (varsa) durum.
    ///
    /// <para><b>Neden yazıldı:</b> <c>Join</c>/<c>Input</c> çerçeveleri <c>pluginId</c> + <c>moduleId</c> taşır ve girdi/anlık görüntü doğrulaması modülün
    /// üst verisiyle yapılır; üretilmiş package-ride bağlaması bu tanımı üretir. Plugin bağlamasındaki <c>OpenPlay.Plugins.ModuleDescriptor</c>
    /// yalnız kimlik/ad taşır; bu tür realtime çalışma zamanı üst verisini ekler (adlar çakışmasın diye <c>Realtime</c> öneki taşır).</para>
    /// </summary>
    public sealed class RealtimeModuleDescriptor
    {
        /// <summary>Tanımı oluşturur.</summary>
        /// <param name="pluginId">Eklenti ad alanı (örn. <c>arena</c>); boş olamaz.</param>
        /// <param name="moduleId">Modül kimliği (örn. <c>arena.drive</c>); boş olamaz.</param>
        /// <param name="input">Girdi tanımı; boş olamaz.</param>
        /// <param name="state">Geçici durum tanımı; durumsuz modülde <c>null</c>.</param>
        /// <exception cref="ArgumentException">Kimlikler boşsa.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="input"/> <c>null</c> ise.</exception>
        public RealtimeModuleDescriptor(string pluginId, string moduleId, RealtimeInputSpec input, RealtimeStateSpec state = null)
        {
            if (string.IsNullOrEmpty(pluginId)) throw new ArgumentException("Eklenti kimliği boş olamaz.", nameof(pluginId));
            if (string.IsNullOrEmpty(moduleId)) throw new ArgumentException("Modül kimliği boş olamaz.", nameof(moduleId));
            PluginId = pluginId;
            ModuleId = moduleId;
            Input = input ?? throw new ArgumentNullException(nameof(input));
            State = state;
        }

        /// <summary>Eklenti ad alanı.</summary>
        public string PluginId { get; }

        /// <summary>Modül kimliği.</summary>
        public string ModuleId { get; }

        /// <summary>Girdi tanımı.</summary>
        public RealtimeInputSpec Input { get; }

        /// <summary>Geçici durum tanımı; durumsuz modülde <c>null</c>.</summary>
        public RealtimeStateSpec State { get; }

        /// <summary>Modül geçici durum taşıyor mu (abonelik ilk anlık görüntüye kadar kurtarma fazındadır).</summary>
        public bool HasState => State != null;
    }
}
