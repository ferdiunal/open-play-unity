using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using OpenPlay.Http;
using OpenPlay.Plugins;
using OpenPlay.Realtime;
using OpenPlay.Session;
using OpenPlay.Support;

namespace OpenPlay
{
    /// <summary>
    /// Open Play SDK'sının giriş noktası: seçenekleri doğrular, varsayılanları seçer ve oturum yüzünü kurar (SPEC-0198 §8.9, P30).
    ///
    /// <para><b>Neden yazıldı:</b> oyun kodu tek bir nesneyle (<see cref="Create"/>) çalışır; taşıma, zamanlayıcı, sır deposu ve JSON dikişi
    /// seçeneklerden gelir. <see cref="Session"/>, <see cref="Plugin"/> ve <see cref="Realtime"/> yüzleri burada toplanır.
    /// <see cref="DisposeAsync"/> oturumu ve boru hattını kapatır; bekleyen işlemler <see cref="ErrorKind.Disposed"/> alır.</para>
    /// </summary>
    public sealed class OpenPlayClient : IAsyncDisposable
    {
        private readonly object _gate = new object();
        private readonly List<PluginClient> _plugins = new List<PluginClient>();
        private readonly IRandomSource _random;
        private int _disposed;

        private OpenPlayClient(OpenPlayOptions options, HttpPipeline pipeline, PlayerSession session, RealtimeClient realtime, IRandomSource random)
        {
            Options = options;
            Pipeline = pipeline;
            Session = session;
            Realtime = realtime;
            _random = random;
        }

        /// <summary>Oyuncu oturumu (misafir/e-posta girişi, geri yükleme, yenileme, çıkış).</summary>
        public PlayerSession Session { get; }

        /// <summary>Realtime (WebSocket) istemcisi: bilet, bağlantı, yeniden bağlanma, kalp atışı (SPEC-0198 S2.5).</summary>
        public RealtimeClient Realtime { get; }

        /// <summary>
        /// İstemcinin kullandığı JSON kodlayıcı (P23 dikişi): <see cref="OpenPlayOptions.JsonCodec"/> ya da varsayılan Newtonsoft uygulaması.
        /// Neden var: üretilmiş tipli yüzler (<c>OpenPlay.PackageRide</c>) girdiyi aynı kodlayıcıyla kurmalı; ayrı bir Newtonsoft örneği oluşmasın.
        /// </summary>
        public Json.IJsonCodec JsonCodec => Options.ResolveJsonCodec();

        internal OpenPlayOptions Options { get; }

        internal HttpPipeline Pipeline { get; }

        /// <summary>
        /// İstemciyi kurar. Seçenekler doğrulanır (<see cref="OpenPlayOptions.Validate"/>); <see cref="OpenPlayOptions.Scheduler"/> zorunludur
        /// (çekirdek zamanlayıcı iş parçacığı oluşturmaz; Unity yapıştırıcısı <c>OpenPlayUnity.Options</c> ile verir), <see cref="OpenPlayOptions.SecretStore"/>
        /// verilmezse oturumlar arası KALICI OLMAYAN bellek deposu kullanılır, <see cref="OpenPlayOptions.EventContext"/> verilmezse
        /// <c>Create</c> anındaki <see cref="SynchronizationContext.Current"/> (o da yoksa olaylar satır içi) kullanılır.
        /// </summary>
        /// <param name="options">Seçenekler; kopyalanmaz ama değiştirilmez.</param>
        /// <returns>Kurulmuş istemci.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="options"/> <c>null</c> ise.</exception>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Configuration"/>: ilk geçersiz seçenek ya da zamanlayıcı yok.</exception>
        public static OpenPlayClient Create(OpenPlayOptions options)
        {
            if (options == null) throw new ArgumentNullException(nameof(options));
            options.Validate();
            if (options.Scheduler == null) throw Guard.ConfigurationError("scheduler_required", "client.create");
            var codec = options.ResolveJsonCodec();
            var store = options.SecretStore ?? new MemorySecretStore();
            var random = options.Random ?? new SystemRandomSource();
            var events = options.EventContext ?? SynchronizationContext.Current;
            var pipeline = new HttpPipeline(options, options.Scheduler, codec);
            var session = new PlayerSession(options, pipeline, options.Scheduler, store, random, codec, events);
            var realtime = new RealtimeClient(options, session, options.Scheduler, random, codec, events);
            return new OpenPlayClient(options, pipeline, session, realtime, random);
        }

        /// <summary>
        /// Bir eklenti bağlaması için genel plugin istemcisi kurar (SPEC-0198 P30). <paramref name="expected"/> verilirse bağlamanın pin'i onunla
        /// BİREBİR eşit olmalıdır (şema özeti, protokol, kodlama profili, verilmişse sürüm); aksi halde ağa çıkmadan <see cref="ErrorKind.UpgradeRequired"/>.
        /// </summary>
        /// <param name="binding">Eklenti bağlaması.</param>
        /// <param name="expected">Oyunun kabul ettiği pin; <c>null</c> ise yalnız bağlamanın biçimi denetlenir.</param>
        /// <returns>İstemci kapanınca kapanan plugin istemcisi.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="binding"/> <c>null</c> ise.</exception>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.UpgradeRequired"/>, <see cref="ErrorKind.Disposed"/>.</exception>
        public PluginClient Plugin(PluginBinding binding, PluginPin expected = null)
        {
            if (binding == null) throw new ArgumentNullException(nameof(binding));
            if (Volatile.Read(ref _disposed) == 1) throw new OpenPlayException(ErrorKind.Disposed, null, 0, null, "client.plugin");
            if (expected != null) binding.AssertCompatible(expected);
            else if (!binding.Pin.IsWellFormed()) throw PluginPin.Mismatch("plugin.binding");
            var client = new PluginClient(binding, Session, Pipeline, _random);
            lock (_gate)
            {
                if (Volatile.Read(ref _disposed) == 1) throw new OpenPlayException(ErrorKind.Disposed, null, 0, null, "client.plugin");
                _plugins.Add(client);
            }
            return client;
        }

        /// <summary>Oturumu ve boru hattını kapatır; ikinci çağrı zararsızdır. Kalıcı belirteçler silinmez.</summary>
        /// <returns>Tamamlanmış görev.</returns>
        public async ValueTask DisposeAsync()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 1) return;
            lock (_gate)
            {
                foreach (var plugin in _plugins) plugin.Dispose();
                _plugins.Clear();
            }
            await Realtime.DisposeAsync();
            await Session.DisposeAsync();
            Pipeline.Dispose();
        }
    }
}
