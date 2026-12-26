using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Http;
using OpenPlay.Json;
using OpenPlay.Session;
using OpenPlay.Support;

namespace OpenPlay.Plugins
{
    /// <summary>
    /// Generic plugin runtime for one <see cref="PluginBinding"/>: commands, queries, result lookup and server schema check.
    ///
    /// <para><b>Neden yazıldı:</b> package-ride ya da başka bir eklenti, üretilmiş tipli yüzün altında aynı kurallardan geçmelidir: komutlar
    /// <see cref="PreparedCommand"/> ile tek <c>Idempotency-Key</c>, CSRF şeridi ve kör olmayan yeniden deneme güvenceleriyle gider; oturumlu sorgular
    /// 401'de tek yenileme alır; herkese açık sorgular kimlik bilgisi (<c>Authorization</c>, çerez, CSRF) taşımaz. Yanıt ileti türü ve şema sürümü
    /// başlıkları beklenenle eşit değilse <see cref="ErrorKind.Contract"/> olur.</para>
    /// <para><b>Kapsam:</b> <c>GET</c> sorgular, <see cref="OperationDescriptor.PostQuery"/> ile açıkça tanımlanmış <c>POST</c> oyuncu sorguları ve <c>POST</c> komutlar; sunucuya özel işlemler yoktur.
    /// Örnek tek bir <see cref="OpenPlayClient.Plugin"/> çağrısıyla kurulur ve istemci kapanınca kapanır (<see cref="ErrorKind.Disposed"/>).</para>
    /// </summary>
    public sealed class PluginClient
    {
        /// <summary>Plugin oran sınırı (429) için sunucunun beklettiği süre (429 → 60 sn; yanıtta <c>Retry-After</c> yoktur).</summary>
        public static readonly TimeSpan RateLimitRetryAfter = TimeSpan.FromSeconds(60);

        private readonly PluginBinding _binding;
        private readonly PlayerSession _session;
        private readonly HttpPipeline _pipeline;
        private readonly IRandomSource _random;
        private int _disposed;

        internal PluginClient(PluginBinding binding, PlayerSession session, HttpPipeline pipeline, IRandomSource random)
        {
            _binding = Guard.NotNull(binding, nameof(binding));
            _session = Guard.NotNull(session, nameof(session));
            _pipeline = Guard.NotNull(pipeline, nameof(pipeline));
            _random = Guard.NotNull(random, nameof(random));
        }

        /// <summary>Bağlama.</summary>
        public PluginBinding Binding => _binding;

        /// <summary>
        /// Hata bir plugin oran sınırı (HTTP 429) ise istemcinin beklemesi gereken süreyi verir.
        /// </summary>
        /// <param name="error">SDK hatası.</param>
        /// <returns>429 için 60 sn; başka hatalarda <c>null</c>.</returns>
        public static TimeSpan? RetryAfter(OpenPlayException error)
        {
            return error != null && error.Status == 429 ? RateLimitRetryAfter : (TimeSpan?)null;
        }

        /// <summary>
        /// Bir komutu hazırlar: ağa çıkmaz; tek <c>Idempotency-Key</c> (UUID v4, ya da <see cref="CommandOptions.IdempotencyKey"/>) üretir ve girdiyi dondurur.
        /// </summary>
        /// <param name="name">Komut adı.</param>
        /// <param name="input">İstek gövdesi (JSON).</param>
        /// <param name="options">İsteğe bağlı sürüm, izleme kimliği ve anahtar.</param>
        /// <returns>Hazırlanmış komut.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Contract"/>: bilinmeyen/yanlış türde işlem, bozuk yol, başlık ya da sürüm; <see cref="ErrorKind.Disposed"/>.</exception>
        public PreparedCommand PrepareCommand(string name, JsonValue input, CommandOptions options = null)
        {
            var label = Label(name);
            AssertAlive(label);
            var operation = Find(name, label);
            if (operation.Kind != OperationKind.Command || operation.Method != OperationMethod.Post) throw Contract("plugin_operation_kind_mismatch", label);
            ValidateDescriptor(operation, label);
            options = options ?? new CommandOptions();
            if (options.ExpectedVersion.HasValue && options.ExpectedVersion.Value < 0) throw Contract("plugin_expected_version_invalid", label);
            if (options.RequestId != null && !PluginPaths.IsSafeToken(options.RequestId, 128)) throw Contract("plugin_request_id_invalid", label);
            string key = null;
            if (operation.IdempotencyRequired)
            {
                key = options.IdempotencyKey ?? PluginPaths.NewUuid(_random);
                if (!PluginPaths.IsSafeToken(key, 200)) throw Contract("plugin_idempotency_key_invalid", label);
            }
            else if (options.IdempotencyKey != null)
            {
                throw Contract("plugin_idempotency_key_unsupported", label);
            }
            if (input.IsDefault) throw Contract("plugin_command_input_missing", label);
            return new PreparedCommand(this, operation, input, key, options.ExpectedVersion, options.RequestId, _session.State.PlayerId);
        }

        /// <summary>
        /// Oturumlu sorguyu çalıştırır; 401'de tek yenileme, sonra yeniden gönderim (<see cref="PlayerSession"/>). <see cref="OperationDescriptor.PostQuery"/> sorgusu
        /// girdisini gövdede taşır ve cevap kaybolursa en çok iki kez daha gönderilir (salt okunurdur).
        /// </summary>
        /// <param name="name">Sorgu adı.</param>
        /// <param name="input">Sorgu girdisi: <c>null</c> ya da nesne (sorgu dizgesine çevrilir).</param>
        /// <param name="cancellationToken">İptal.</param>
        /// <returns>Çıktı gövdesi; <c>int64</c> alanlar ondalık metin kalır.</returns>
        /// <exception cref="OpenPlayException">Sözleşme, oturum, ağ ve HTTP hataları; <see cref="ErrorKind.Disposed"/>.</exception>
        public Task<JsonValue> QueryAsync(string name, JsonValue input, CancellationToken cancellationToken = default)
        {
            return QueryAsync(name, input, SafeRetry.DefaultRetries, cancellationToken);
        }

        /// <summary><see cref="QueryAsync(string, JsonValue, CancellationToken)"/> with a number of extra attempts; only a POST query uses it.</summary>
        internal async Task<JsonValue> QueryAsync(string name, JsonValue input, int maxRetries, CancellationToken cancellationToken)
        {
            var label = Label(name);
            AssertAlive(label);
            var operation = Find(name, label);
            HttpResult result;
            if (operation.IsPostQuery)
            {
                if (input.IsDefault) input = _pipeline.Codec.Object(new KeyValuePair<string, JsonValue>[0]);
                result = await SafeRetry.RunAsync(_pipeline, "POST", operation.Path, maxRetries, attempt =>
                {
                    AssertAlive(label);
                    return SendPostQueryAsync(operation, input, label, attempt, cancellationToken);
                }, cancellationToken);
            }
            else
            {
                result = await _session.SendAuthorizedAsync(BuildQuerySpec(operation, input, label), false, null, cancellationToken);
            }
            AssertAlive(label);
            ThrowIfInvalid(operation, result, operation.Success, label);
            return result.Body;
        }

        private Task<HttpResult> SendPostQueryAsync(OperationDescriptor operation, JsonValue input, string label, int attempt, CancellationToken cancellationToken)
        {
            ValidateDescriptor(operation, label);
            var spec = RequestSpec.Post(operation.Path, input, label);
            spec.Headers = ContractHeaders(operation);
            spec.Attempt = attempt;
            // Tarayıcı kipinde çerezle doğrulanan her POST CSRF şeridinden geçer; yerel kipte Bearer yeter (bilet POST'u ile aynı kural).
            return _pipeline.IsBrowser
                ? _session.SendAuthorizedAsync(spec, true, MutationPolicy.Identity(), cancellationToken)
                : _session.SendAuthorizedAsync(spec, false, null, cancellationToken);
        }

        /// <summary>
        /// Herkese açık sorguyu KİMLİK BİLGİSİZ çalıştırır: <c>Authorization</c>, <c>Cookie</c> ve CSRF gönderilmez; oturum gerekmez.
        /// </summary>
        /// <param name="name">Sorgu adı (<see cref="OperationAccess.Public"/> olmalı).</param>
        /// <param name="input">Sorgu girdisi.</param>
        /// <param name="cancellationToken">İptal.</param>
        /// <returns>Çıktı gövdesi.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.CapabilityUnavailable"/>: işlem herkese açık bir <c>GET</c> sorgusu değil; diğer hatalar <see cref="QueryAsync(string, JsonValue, CancellationToken)"/> ile aynı.</exception>
        public async Task<JsonValue> PublicQueryAsync(string name, JsonValue input, CancellationToken cancellationToken = default)
        {
            var label = Label(name);
            AssertAlive(label);
            var operation = Find(name, label);
            if (operation.Kind != OperationKind.Query || operation.Access != OperationAccess.Public || operation.Method != OperationMethod.Get)
            {
                throw new OpenPlayException(ErrorKind.CapabilityUnavailable, null, 0, null, label);
            }
            var spec = BuildQuerySpec(operation, input, label);
            var result = await _pipeline.SendAsync(spec, cancellationToken);
            AssertAlive(label);
            ThrowIfInvalid(operation, result, operation.Success, label);
            return result.Body;
        }

        /// <summary>
        /// Sunucudaki şema artifact'ının pin alanlarını (<c>pluginId</c>, <c>schemaSha256</c>, <c>protocolVersion</c>, <c>codecProfile</c> ve, pin'de verilmişse, <c>version</c>)
        /// bağlamanın pin'iyle birebir karşılaştırır; artifact'ın başka hiçbir alanı okunmaz.
        /// </summary>
        /// <param name="cancellationToken">İptal.</param>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.UpgradeRequired"/> (<c>plugin_binding_mismatch</c>); <see cref="ErrorKind.Contract"/>: pin alanı yok/bozuk; ağ ve oturum hataları.</exception>
        public async Task VerifyServerSchemaAsync(CancellationToken cancellationToken = default)
        {
            const string label = "plugin.verify_schema";
            AssertAlive(label);
            var pin = _binding.Pin;
            if (!PluginPaths.IsSafeIdentifier(pin.PluginId, 256)) throw Contract("plugin_id_invalid", label);
            var spec = RequestSpec.Get(PluginPaths.SchemaPathTemplate.Replace("{plugin_id}", pin.PluginId), label);
            var result = await _session.SendAuthorizedAsync(spec, false, null, cancellationToken);
            AssertAlive(label);
            var body = result.Body.Require(JsonKind.Object);
            var pluginId = body.RequireProperty("pluginId").RequireString();
            var sha = body.RequireProperty("schemaSha256").RequireString();
            var protocol = body.RequireProperty("protocolVersion").RequireInt64();
            var profileText = body.RequireProperty("codecProfile").RequireString();
            if (!PluginCodecProfiles.TryParse(profileText, out var profile)) throw Contract("plugin_codec_profile_unknown", label);
            string version = null;
            if (pin.Version != null)
            {
                var versionValue = body.RequireProperty("version");
                version = versionValue.Kind == JsonKind.String ? versionValue.GetString()
                    : versionValue.Kind == JsonKind.Integer ? versionValue.GetNumberText()
                    : throw Contract("plugin_version_invalid", label);
            }
            if (protocol < 1 || protocol > int.MaxValue
                || !string.Equals(pluginId, pin.PluginId, StringComparison.Ordinal)
                || !string.Equals(sha, pin.SchemaSha256, StringComparison.Ordinal)
                || (int)protocol != pin.ProtocolVersion
                || profile != pin.CodecProfile
                || (pin.Version != null && !string.Equals(version, pin.Version, StringComparison.Ordinal)))
            {
                throw PluginPin.Mismatch(label);
            }
        }

        internal void Dispose() => Interlocked.Exchange(ref _disposed, 1);

        internal bool IsDisposed => Volatile.Read(ref _disposed) == 1;

        internal Guid? CurrentPlayerId => _session.State.PlayerId;

        internal void AssertAlive(string label)
        {
            if (IsDisposed) throw new OpenPlayException(ErrorKind.Disposed, null, 0, null, label);
        }

        internal static string Label(string name)
        {
            return "plugin." + (PluginPaths.IsSafeIdentifier(name, 100) ? name : "operation");
        }

        internal static OpenPlayException Contract(string code, string label) => new OpenPlayException(ErrorKind.Contract, null, 0, code, label);

        internal static void ValidateDescriptor(OperationDescriptor operation, string label)
        {
            if (!PluginPaths.IsValidPath(operation.Path)) throw Contract("plugin_path_invalid", label);
            if (operation.ResultPath != null && !PluginPaths.IsValidPath(operation.ResultPath)) throw Contract("plugin_path_invalid", label);
            if (!PluginPaths.IsSafeToken(operation.RequestMessageType, 256) || !PluginPaths.IsSafeToken(operation.ResponseMessageType, 256)) throw Contract("plugin_message_type_invalid", label);
            if (operation.SchemaVersion < 1) throw Contract("plugin_schema_version_invalid", label);
            if (operation.Success < 200 || operation.Success > 299) throw Contract("plugin_success_status_invalid", label);
        }

        internal static List<KeyValuePair<string, string>> ContractHeaders(OperationDescriptor operation)
        {
            return new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("x-crx-schema-version", operation.SchemaVersion.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<string, string>("x-crx-message-type", operation.RequestMessageType),
            };
        }

        internal Task<HttpResult> SendCommandAsync(RequestSpec spec, MutationPolicy policy, CancellationToken cancellationToken)
        {
            return _session.SendAuthorizedAsync(spec, true, policy, cancellationToken);
        }

        /// <summary>Başarılı yanıtı beklenen durum ve ileti başlıklarıyla karşılaştırır; uyuşmazlık <see cref="ErrorKind.Contract"/> döner (atmaz).</summary>
        internal static OpenPlayException Validate(OperationDescriptor operation, HttpResult result, int expectedStatus, string label)
        {
            if (result.Status != expectedStatus) return new OpenPlayException(ErrorKind.Contract, result.Status, 1, "plugin_status_unexpected", label);
            if (result.Status == 204) return null;
            var type = result.GetHeader("x-crx-message-type");
            var version = result.GetHeader("x-crx-schema-version");
            if (!string.Equals(type, operation.ResponseMessageType, StringComparison.Ordinal)
                || !string.Equals(version, operation.SchemaVersion.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal))
            {
                return new OpenPlayException(ErrorKind.Contract, result.Status, 1, "plugin_response_header_mismatch", label);
            }
            return null;
        }

        private static void ThrowIfInvalid(OperationDescriptor operation, HttpResult result, int expectedStatus, string label)
        {
            var failure = Validate(operation, result, expectedStatus, label);
            if (failure != null) throw failure;
        }

        private OperationDescriptor Find(string name, string label)
        {
            if (!_binding.TryGetOperation(name, out var operation)) throw Contract("plugin_operation_unknown", label);
            return operation;
        }

        private RequestSpec BuildQuerySpec(OperationDescriptor operation, JsonValue input, string label)
        {
            if (operation.Kind != OperationKind.Query) throw Contract("plugin_operation_kind_mismatch", label);
            // POST sorgusu yalnız OperationDescriptor.PostQuery ile açıkça istenir ve buraya gelmez.
            if (operation.Method != OperationMethod.Get) throw new OpenPlayException(ErrorKind.CapabilityUnavailable, null, 0, null, label);
            ValidateDescriptor(operation, label);
            var query = PluginPaths.BuildQuery(input, label);
            var spec = RequestSpec.Get(operation.Path + query, label);
            spec.Headers = ContractHeaders(operation);
            return spec;
        }

        internal Task<CommandLookup> LookupAsync(OperationDescriptor operation, string key, CancellationToken cancellationToken)
        {
            return LookupCoreAsync(operation, key, cancellationToken);
        }

        private async Task<CommandLookup> LookupCoreAsync(OperationDescriptor operation, string key, CancellationToken cancellationToken)
        {
            var label = Label(operation.Name);
            AssertAlive(label);
            if (operation.ResultPath == null) throw new OpenPlayException(ErrorKind.CapabilityUnavailable, null, 0, null, label);
            ValidateDescriptor(operation, label);
            if (!PluginPaths.IsSafeToken(key, 200)) throw Contract("plugin_idempotency_key_invalid", label);
            var path = operation.ResultPath
                + "?idempotency_key=" + PluginPaths.EncodeForm(key, label)
                + "&output_message_type=" + PluginPaths.EncodeForm(operation.ResponseMessageType, label)
                + "&output_schema_version=" + operation.SchemaVersion.ToString(CultureInfo.InvariantCulture);
            var spec = RequestSpec.Get(path, label + ".lookup");
            spec.EmptyOkStatuses = new[] { 202 };
            HttpResult result;
            try
            {
                result = await _session.SendAuthorizedAsync(spec, false, null, cancellationToken);
            }
            catch (OpenPlayException error) when (error.Kind == ErrorKind.Http && !(error.Code == "module_disabled"))
            {
                AssertAlive(label);
                switch (error.Status)
                {
                    case 404: return new CommandLookup(CommandLookupStatus.NotFound, default);
                    case 409: return new CommandLookup(CommandLookupStatus.Pending, default);
                    case 410: return new CommandLookup(CommandLookupStatus.Expired, default);
                    case 422: return new CommandLookup(CommandLookupStatus.Rejected, default);
                    default: throw;
                }
            }
            AssertAlive(label);
            if (result.Status == 202) return new CommandLookup(CommandLookupStatus.Pending, default);
            if (result.Status != 200) throw new OpenPlayException(ErrorKind.Contract, result.Status, 1, "plugin_status_unexpected", label);
            ThrowIfInvalid(operation, result, 200, label);
            if (!result.HasBody) throw Contract("plugin_lookup_body_missing", label);
            return new CommandLookup(CommandLookupStatus.Committed, result.Body);
        }
    }
}
