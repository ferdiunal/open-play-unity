// Otomatik üretilmiştir — scripts/generate_unity_sdk.py (SPEC-0198 S2.6); elle düzenlenmez.
using System;
using OpCore = global::OpenPlay;
using OpJson = global::OpenPlay.Json;
using System.Threading;
using System.Threading.Tasks;
using OpPlugins = global::OpenPlay.Plugins;
using OpRealtime = global::OpenPlay.Realtime;

namespace OpenPlay.PackageRide
{
    /// <summary>
    /// Tipli komut yüzü (SPEC-0198 P28): girdiyi tel JSON'una çevirip genel <see cref="OpPlugins.PluginClient"/> ile hazırlar.
    /// Neden var: Idempotency-Key, yeniden deneme ve belirsiz sonuç kuralları genel istemcide tek yerde kalsın.
    /// </summary>
    /// <typeparam name="TInput">Üretilmiş girdi modeli.</typeparam>
    /// <typeparam name="TOutput">Üretilmiş çıktı modeli.</typeparam>
    public sealed class TypedCommand<TInput, TOutput> where TInput : class
    {
        private readonly OpPlugins.PluginClient _client;
        private readonly OpJson.IJsonCodec _codec;
        private readonly string _name;
        private readonly Func<TInput, OpJson.IJsonCodec, OpJson.JsonValue> _encode;
        private readonly Func<OpJson.JsonValue, TOutput> _decode;

        internal TypedCommand(OpPlugins.PluginClient client, OpJson.IJsonCodec codec, string name, Func<TInput, OpJson.IJsonCodec, OpJson.JsonValue> encode, Func<OpJson.JsonValue, TOutput> decode)
        {
            _client = client;
            _codec = codec;
            _name = name;
            _encode = encode;
            _decode = decode;
        }

        /// <summary>Komutun artifact'taki adı.</summary>
        public string Name => _name;

        /// <summary>Girdiyi doğrulayıp komutu hazırlar (ağa çıkmaz; tek Idempotency-Key üretir).</summary>
        /// <param name="input">Komut girdisi.</param>
        /// <param name="options">İsteğe bağlı sürüm, izleme kimliği ve anahtar.</param>
        /// <returns>Hazırlanmış komut.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: girdi sözleşmeye uymuyor.</exception>
        public OpPlugins.PreparedCommand Prepare(TInput input, OpPlugins.CommandOptions options = null)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            return _client.PrepareCommand(_name, _encode(input, _codec), options);
        }

        /// <summary>Komut makbuzunun gövdesini tipli çıktıya çözer.</summary>
        /// <param name="receipt">Gönderim makbuzu.</param>
        /// <returns>Çıktı modeli.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: gövde sözleşmeye uymuyor.</exception>
        public TOutput ParseOutput(OpPlugins.CommandReceipt receipt)
        {
            if (receipt == null) throw new ArgumentNullException(nameof(receipt));
            return _decode(receipt.Body);
        }

        /// <summary>Bir JSON gövdesini (örn. sonuç sorgusundan) tipli çıktıya çözer.</summary>
        /// <param name="body">Gövde.</param>
        /// <returns>Çıktı modeli.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: gövde sözleşmeye uymuyor.</exception>
        public TOutput ParseOutput(OpJson.JsonValue body) => _decode(body);
    }

    /// <summary>
    /// Tipli sorgu yüzü (SPEC-0198 P28): girdi sorgu dizgesine çevrilir; herkese açık sorgu kimlik bilgisiz gider.
    /// </summary>
    /// <typeparam name="TInput">Üretilmiş girdi modeli.</typeparam>
    /// <typeparam name="TOutput">Üretilmiş çıktı modeli.</typeparam>
    public sealed class TypedQuery<TInput, TOutput> where TInput : class
    {
        private readonly OpPlugins.PluginClient _client;
        private readonly OpJson.IJsonCodec _codec;
        private readonly string _name;
        private readonly bool _public;
        private readonly Func<TInput, OpJson.IJsonCodec, OpJson.JsonValue> _encode;
        private readonly Func<OpJson.JsonValue, TOutput> _decode;

        internal TypedQuery(OpPlugins.PluginClient client, OpJson.IJsonCodec codec, string name, bool isPublic, Func<TInput, OpJson.IJsonCodec, OpJson.JsonValue> encode, Func<OpJson.JsonValue, TOutput> decode)
        {
            _client = client;
            _codec = codec;
            _name = name;
            _public = isPublic;
            _encode = encode;
            _decode = decode;
        }

        /// <summary>Sorgunun artifact'taki adı.</summary>
        public string Name => _name;

        /// <summary>Sorgu herkese açıksa <c>true</c> (kimlik bilgisi gönderilmez).</summary>
        public bool IsPublic => _public;

        /// <summary>Sorguyu çalıştırır ve çıktıyı tipli olarak çözer.</summary>
        /// <param name="input">Sorgu girdisi.</param>
        /// <param name="cancellationToken">İptal.</param>
        /// <returns>Çıktı modeli.</returns>
        /// <exception cref="OpCore.OpenPlayException">Sözleşme, oturum, ağ ve HTTP hataları.</exception>
        public async Task<TOutput> RunAsync(TInput input, CancellationToken cancellationToken = default)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            var encoded = _encode(input, _codec);
            var body = _public ? await _client.PublicQueryAsync(_name, encoded, cancellationToken) : await _client.QueryAsync(_name, encoded, cancellationToken);
            return _decode(body);
        }
    }

    /// <summary>Modül girdi iletisinin teslim sınıfı (artifact <c>input.delivery</c>).</summary>
    /// <typeparam name="TInput">Üretilmiş girdi modeli.</typeparam>
    /// <typeparam name="TState">Üretilmiş durum modeli.</typeparam>
    public sealed class TypedModule<TInput, TState> where TInput : class
    {
        private readonly Func<TInput, OpJson.IJsonCodec, OpJson.JsonValue> _encode;
        private readonly Func<OpJson.JsonValue, TState> _decode;

        internal TypedModule(OpRealtime.RealtimeModuleDescriptor descriptor, ModuleInputDelivery inputDelivery, ModuleStateDelivery stateDelivery, ModuleSequencePolicy sequencePolicy, Func<TInput, OpJson.IJsonCodec, OpJson.JsonValue> encode, Func<OpJson.JsonValue, TState> decode)
        {
            Descriptor = descriptor;
            InputDelivery = inputDelivery;
            StateDelivery = stateDelivery;
            SequencePolicy = sequencePolicy;
            _encode = encode;
            _decode = decode;
        }

        /// <summary>Realtime <c>Join</c> için modül tanımı (girdi ve durum ileti türleri, sınırlar).</summary>
        public OpRealtime.RealtimeModuleDescriptor Descriptor { get; }

        /// <summary>Girdi teslim sınıfı.</summary>
        public ModuleInputDelivery InputDelivery { get; }

        /// <summary>Durum teslim sınıfı.</summary>
        public ModuleStateDelivery StateDelivery { get; }

        /// <summary>Sıra politikası.</summary>
        public ModuleSequencePolicy SequencePolicy { get; }

        /// <summary>Girdiyi tel JSON'una çevirir.</summary>
        /// <param name="input">Modül girdisi.</param>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON yükü.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: girdi sözleşmeye uymuyor.</exception>
        public OpJson.JsonValue EncodeInput(TInput input, OpJson.IJsonCodec codec)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            if (codec == null) throw new ArgumentNullException(nameof(codec));
            return _encode(input, codec);
        }

        /// <summary>Girdiyi kodlayıp abonelik kanalından gönderir.</summary>
        /// <param name="channel">Abonelik girdi kanalı.</param>
        /// <param name="input">Modül girdisi.</param>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <param name="cancellationToken">İptal.</param>
        /// <returns>Ack sonucu.</returns>
        /// <exception cref="OpCore.OpenPlayException">Sözleşme ve realtime hataları.</exception>
        public Task<OpRealtime.RealtimeInputResult> SendAsync(OpRealtime.InputChannel channel, TInput input, OpJson.IJsonCodec codec, CancellationToken cancellationToken = default)
        {
            if (channel == null) throw new ArgumentNullException(nameof(channel));
            return channel.SendAsync(EncodeInput(input, codec), cancellationToken);
        }

        /// <summary>Anlık görüntü yükünü tipli duruma çözer; ileti türü ya da şema sürümü uyuşmazsa reddeder.</summary>
        /// <param name="snapshot">Anlık görüntü.</param>
        /// <returns>Durum modeli.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: başka modül/sürüm ya da bozuk yük.</exception>
        public TState DecodeState(OpRealtime.ModuleSnapshot snapshot)
        {
            if (snapshot == null) throw new ArgumentNullException(nameof(snapshot));
            if (!string.Equals(snapshot.MessageType, Descriptor.State.MessageType, StringComparison.Ordinal) || snapshot.SchemaVersion != Descriptor.State.SchemaVersion)
            {
                throw PluginWire.Fail("plugin_state_mismatch", "package_ride.decode");
            }
            return _decode(snapshot.Payload);
        }
    }
}
