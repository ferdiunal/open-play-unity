using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Http;
using OpenPlay.Json;

namespace OpenPlay.Plugins
{
    /// <summary>
    /// A prepared plugin command with a single <c>Idempotency-Key</c>: send, resend with the same key, and look up the result.
    ///
    /// <para><b>Neden yazıldı:</b> yanıtı kaybolan bir komutun uygulanıp uygulanmadığı belirsizdir. Bu nesne anahtarı ve istek baytlarını
    /// DONDURUR: <see cref="ResumeAsync"/> hiçbir zaman yeni anahtar üretmez; anahtarsız bir komut hiçbir zaman otomatik tekrarlanmaz;
    /// belirsiz sonuç <see cref="ErrorKind.UnknownOutcome"/> + <see cref="DeliveryState.Uncertain"/> olur ve <see cref="LookupAsync"/> ile aynı anahtarla sorgulanır
    ///.</para>
    /// <para><b>Durumlar (<see cref="State"/>):</b> <c>Prepared</c> → <c>Sending</c> → <c>Confirmed</c> (uygulandı) | <c>Rejected</c> (kesin ret, uç durum) |
    /// <c>Uncertain</c> (yanıt kaybı, 409, 5xx, bozuk 2xx yanıtı). 401 ve 429 işlemi hiç uygulamaz: durum <c>Prepared</c>'a döner ve aynı anahtarla yeniden
    /// gönderilebilir (429 için bkz. <see cref="PluginClient.RetryAfter"/>). Komut, hazırlandığı oyuncuya bağlıdır: oyuncu değişirse ağa çıkmadan
    /// <see cref="ErrorKind.ScopeChanged"/> olur. Aynı nesnede aynı anda tek gönderim sürer.</para>
    /// </summary>
    public sealed class PreparedCommand
    {
        private readonly object _gate = new object();
        private readonly PluginClient _client;
        private readonly OperationDescriptor _operation;
        private readonly JsonValue _input;
        private readonly long? _expectedVersion;
        private readonly string _requestId;
        private readonly string _label;
        private Guid? _owner;
        private DeliveryState _state = DeliveryState.Prepared;
        private CommandReceipt _receipt;
        private OpenPlayException _failure;
        private bool _busy;
        private int _sends;

        internal PreparedCommand(PluginClient client, OperationDescriptor operation, JsonValue input, string key, long? expectedVersion, string requestId, Guid? owner)
        {
            _client = client;
            _operation = operation;
            _input = input;
            IdempotencyKey = key;
            _expectedVersion = expectedVersion;
            _requestId = requestId;
            _owner = owner;
            _label = PluginClient.Label(operation.Name);
        }

        /// <summary>Komutun anahtarı; anahtarsız (<see cref="OperationDescriptor.IdempotencyRequired"/> <c>false</c>) komutta <c>null</c>. Uygulama yeniden başlatması için saklanabilir.</summary>
        public string IdempotencyKey { get; }

        /// <summary>İşlem adı.</summary>
        public string OperationName => _operation.Name;

        /// <summary>Teslim durumu.</summary>
        public DeliveryState State
        {
            get { lock (_gate) return _state; }
        }

        /// <summary>
        /// Komutu gönderir (yalnız <c>Prepared</c> durumunda; <c>Confirmed</c> ise saklı alındıyı verir).
        /// </summary>
        /// <param name="cancellationToken">İptal; gönderimden sonra iptal belirsiz sonuç (<see cref="ErrorKind.UnknownOutcome"/>) olur.</param>
        /// <returns>Alındı.</returns>
        /// <exception cref="OpenPlayException">Hata eşlemesi için sınıf açıklamasına bakın; <c>Uncertain</c> durumda yeniden <c>SendAsync</c> yerine <see cref="ResumeAsync"/>/<see cref="LookupAsync"/> kullanılır.</exception>
        public Task<CommandReceipt> SendAsync(CancellationToken cancellationToken = default) => RunAsync(false, cancellationToken);

        /// <summary>
        /// Belirsiz bir gönderimi AYNI anahtar ve AYNI baytlarla sürdürür: sonuç sorgusu yolu varsa önce sorgular (işlendiyse alındıyı verir,
        /// bekliyorsa/süresi dolduysa belirsiz kalır, reddedildiyse hata, bulunamadıysa yeniden gönderir); sorgu ağ/zaman aşımıyla düşerse yeniden gönderir.
        /// Anahtarsız komut asla yeniden gönderilmez.
        /// </summary>
        /// <param name="cancellationToken">İptal.</param>
        /// <returns>Alındı.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.UnknownOutcome"/>: sonuç hâlâ belirsiz ya da komut anahtarsız.</exception>
        public Task<CommandReceipt> ResumeAsync(CancellationToken cancellationToken = default) => RunAsync(true, cancellationToken);

        /// <summary>
        /// Komutun sonucunu aynı anahtarla sorgular (<c>GET .../result?idempotency_key&amp;output_message_type&amp;output_schema_version</c>).
        /// İşlendi → durum <c>Confirmed</c>; reddedildi → <c>Rejected</c>.
        /// </summary>
        /// <param name="cancellationToken">İptal.</param>
        /// <returns>Sorgu cevabı.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.CapabilityUnavailable"/>: işlemin sonuç yolu ya da anahtarı yok; <see cref="ErrorKind.UnknownOutcome"/>: gönderim sürüyor.</exception>
        public async Task<CommandLookup> LookupAsync(CancellationToken cancellationToken = default)
        {
            _client.AssertAlive(_label);
            if (IdempotencyKey == null || _operation.ResultPath == null) throw new OpenPlayException(ErrorKind.CapabilityUnavailable, null, 0, null, _label);
            lock (_gate)
            {
                if (_busy || _state == DeliveryState.Sending) throw Unknown(DeliveryState.Sending);
                _busy = true;
            }
            try
            {
                var lookup = await _client.LookupAsync(_operation, IdempotencyKey, cancellationToken);
                Apply(lookup);
                return lookup;
            }
            finally
            {
                lock (_gate) _busy = false;
            }
        }

        private async Task<CommandReceipt> RunAsync(bool resume, CancellationToken cancellationToken)
        {
            _client.AssertAlive(_label);
            bool wasUncertain;
            lock (_gate)
            {
                if (_state == DeliveryState.Confirmed) return _receipt;
                if (_state == DeliveryState.Rejected) throw _failure;
                if (_busy || _state == DeliveryState.Sending) throw Unknown(DeliveryState.Sending);
                wasUncertain = _state == DeliveryState.Uncertain;
                if (wasUncertain && !resume) throw Unknown(DeliveryState.Uncertain);
                _busy = true;
            }
            try
            {
                if (wasUncertain)
                {
                    // Anahtarsız komut hiçbir koşulda yeniden gönderilmez.
                    if (IdempotencyKey == null) throw Unknown(DeliveryState.Uncertain);
                    if (_operation.ResultPath != null)
                    {
                        CommandLookup lookup = null;
                        try
                        {
                            lookup = await _client.LookupAsync(_operation, IdempotencyKey, cancellationToken);
                        }
                        catch (OpenPlayException error) when (error.Kind == ErrorKind.Network || error.Kind == ErrorKind.Timeout)
                        {
                            // Sınırlı bir ağ/zaman aşımı hatası "uygulanmadı" kanıtı değildir ama aynı anahtar sunucuda zaten tekilleştirilir.
                        }
                        if (lookup != null)
                        {
                            Apply(lookup);
                            switch (lookup.Status)
                            {
                                case CommandLookupStatus.Committed: lock (_gate) return _receipt;
                                case CommandLookupStatus.Rejected: lock (_gate) throw _failure;
                                case CommandLookupStatus.Pending:
                                case CommandLookupStatus.Expired:
                                    throw Unknown(DeliveryState.Uncertain);
                                case CommandLookupStatus.NotFound:
                                    break;
                            }
                        }
                    }
                }
                return await SendCoreAsync(wasUncertain, cancellationToken);
            }
            finally
            {
                lock (_gate) _busy = false;
            }
        }

        private async Task<CommandReceipt> SendCoreAsync(bool wasUncertain, CancellationToken cancellationToken)
        {
            var sent = false;
            var policy = MutationPolicy.Identity();
            policy.BeforeAttempt = AssertOwner;
            policy.BeforeSend = () =>
            {
                if (cancellationToken.IsCancellationRequested) throw new OpenPlayException(ErrorKind.Cancelled, null, 0, null, _label);
                sent = true;
                lock (_gate) _state = DeliveryState.Sending;
            };
            var spec = new RequestSpec { Method = _operation.HttpMethod, Path = _operation.Path, Body = _input, Operation = _label, Attempt = ++_sends };
            var headers = PluginClient.ContractHeaders(_operation);
            if (IdempotencyKey != null) headers.Insert(0, new KeyValuePair<string, string>("Idempotency-Key", IdempotencyKey));
            if (_expectedVersion.HasValue)
            {
                headers.Add(new KeyValuePair<string, string>("If-Match", "\"" + _expectedVersion.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) + "\""));
            }
            if (_requestId != null) headers.Add(new KeyValuePair<string, string>("x-request-id", _requestId));
            spec.Headers = headers;

            HttpResult result;
            try
            {
                result = await _client.SendCommandAsync(spec, policy, cancellationToken);
            }
            catch (Exception error)
            {
                throw Classify(error, sent, wasUncertain);
            }
            if (_client.IsDisposed) throw Settle(DeliveryState.Uncertain, new OpenPlayException(ErrorKind.Disposed, null, 0, null, _label));
            var invalid = PluginClient.Validate(_operation, result, _operation.Success, _label);
            if (invalid != null) throw Settle(DeliveryState.Uncertain, invalid);
            var receipt = new CommandReceipt(IdempotencyKey, result.Status, result.Body);
            lock (_gate)
            {
                _state = DeliveryState.Confirmed;
                _receipt = receipt;
            }
            return receipt;
        }

        private OpenPlayException Classify(Exception error, bool sent, bool wasUncertain)
        {
            var typed = error as OpenPlayException ?? new OpenPlayException(ErrorKind.Contract, null, 1, "plugin_send_failed", _label);
            if (!sent)
            {
                // Bu deneme hiç gönderilmedi (iptal, kapsam çiti, yapılandırma): durum önceki değerinde kalır. Önceki gönderim belirsizse hâlâ belirsizdir.
                lock (_gate) _state = wasUncertain ? DeliveryState.Uncertain : DeliveryState.Prepared;
                return typed;
            }
            switch (typed.Kind)
            {
                case ErrorKind.Network:
                case ErrorKind.Timeout:
                case ErrorKind.Cancelled:
                    Settle(DeliveryState.Uncertain, typed);
                    return new OpenPlayException(ErrorKind.UnknownOutcome, typed.Status, typed.Attempts, null, _label, DeliveryState.Uncertain, IdempotencyKey);
                case ErrorKind.Disposed:
                case ErrorKind.Contract:
                    return Settle(DeliveryState.Uncertain, typed);
            }
            if (typed.Status == 401 || typed.Status == 429)
            {
                // Sunucu BU denemeyi uygulamadı: aynı anahtarla yeniden gönderilebilir. Önceki belirsiz gönderim hakkında bir şey söylemez.
                if (wasUncertain) return Settle(DeliveryState.Uncertain, typed);
                lock (_gate) _state = DeliveryState.Prepared;
                return Rewrap(typed, DeliveryState.NotSent);
            }
            if (typed.Status == 409 || typed.Status >= 500) return Settle(DeliveryState.Uncertain, typed);
            // Kesin ret (400, 403, 404, 422, 426 ...): terminal.
            return Settle(DeliveryState.Rejected, typed);
        }

        private OpenPlayException Settle(DeliveryState state, OpenPlayException error)
        {
            var wrapped = Rewrap(error, state);
            lock (_gate)
            {
                _state = state;
                if (state == DeliveryState.Rejected) _failure = wrapped;
            }
            return wrapped;
        }

        private OpenPlayException Rewrap(OpenPlayException error, DeliveryState state)
        {
            return new OpenPlayException(error.Kind, error.Status, error.Attempts, error.Code, error.Operation ?? _label, state, IdempotencyKey, error.Reason);
        }

        private OpenPlayException Unknown(DeliveryState state)
        {
            return new OpenPlayException(ErrorKind.UnknownOutcome, null, 0, null, _label, state, IdempotencyKey);
        }

        private void AssertOwner()
        {
            lock (_gate)
            {
                var current = _client.CurrentPlayerId;
                if (!_owner.HasValue) _owner = current;
                if (_owner != current) throw new OpenPlayException(ErrorKind.ScopeChanged, null, 0, null, _label);
            }
        }

        private void Apply(CommandLookup lookup)
        {
            lock (_gate)
            {
                if (lookup.Status == CommandLookupStatus.Committed)
                {
                    _state = DeliveryState.Confirmed;
                    _receipt = new CommandReceipt(IdempotencyKey, 200, lookup.Body);
                }
                else if (lookup.Status == CommandLookupStatus.Rejected)
                {
                    _state = DeliveryState.Rejected;
                    _failure = new OpenPlayException(ErrorKind.Http, 422, 1, null, _label, DeliveryState.Rejected, IdempotencyKey);
                }
            }
        }
    }
}
