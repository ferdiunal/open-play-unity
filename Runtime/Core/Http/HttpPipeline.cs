using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Diagnostics;
using OpenPlay.Json;
using OpenPlay.Support;
using OpenPlay.Transport;

namespace OpenPlay.Http
{
    /// <summary>
    /// SDK'nın tek REST boru hattı: başlıklar, zaman aşımı, yanıt sınırı ve hata eşlemesi.
    ///
    /// <para><b>Neden yazıldı:</b> oturum, plugin ve gelecekteki her REST çağrısı aynı kurallardan geçmeli: <c>x-crx-env</c> + <c>Accept</c> + (varsa)
    /// <c>Authorization: Bearer</c>; <c>Origin</c>/<c>Referer</c>/<c>Sec-Fetch-*</c> asla; oturum ve yenileme çerezleri asla; CSRF korumalı
    /// mutasyonlarda yalnız <c>__Secure-crx.csrf</c> çerezi ve <c>x-csrf-token</c> (<see cref="CsrfLane"/>). Düz metin hata gövdesi SDK dışına çıkmaz.
    /// Zaman aşımı <see cref="IScheduler"/> ile ölçülür (<c>Task.Delay</c> yasak; WebGL'de tamamlanmaz).</para>
    /// <para><b>Hata eşlemesi:</b> 401/403 → <see cref="ErrorKind.Auth"/>, 426 → <see cref="ErrorKind.UpgradeRequired"/>, 3xx → <see cref="ErrorKind.Contract"/>,
    /// diğer 4xx/5xx (429 dahil) → <see cref="ErrorKind.Http"/>; ağ kaybı <see cref="ErrorKind.Network"/>, süre aşımı <see cref="ErrorKind.Timeout"/>,
    /// çağıran iptali <see cref="ErrorKind.Cancelled"/>, yanıt sınırı aşımı <see cref="ErrorKind.Contract"/>.</para>
    /// </summary>
    internal sealed class HttpPipeline : IDisposable
    {
        private static readonly string[] ReservedHeaders =
        {
            "cookie", "set-cookie", "authorization", "origin", "referer", "host", "x-csrf-token", "x-crx-env", "content-type", "accept", "content-length", "user-agent",
        };

        private readonly IHttpTransport _transport;
        private readonly IScheduler _scheduler;
        private readonly IJsonCodec _codec;
        private readonly string _root;
        private readonly string _environment;
        private readonly TimeSpan _defaultTimeout;
        private readonly int _maxResponseBytes;
        private readonly string _userAgent;
        private readonly bool _browser;
        private readonly CancellationTokenSource _disposed = new CancellationTokenSource();
        private readonly CsrfLane _lane;
        private readonly DiagnosticHub _diagnostics;

        /// <summary>Boru hattını doğrulanmış seçeneklerden kurar.</summary>
        /// <param name="options">Doğrulanmış seçenekler (<see cref="OpenPlayOptions.Validate"/> çağrılmış olmalı).</param>
        /// <param name="scheduler">Zaman kaynağı (zaman aşımı).</param>
        /// <param name="codec">JSON dikişi.</param>
        /// <param name="defaultUserAgent">Oyun <c>User-Agent</c> vermediyse gönderilecek değer; <c>null</c> ise başlık yazılmaz (tarayıcı kipinde hiç yazılmaz).</param>
        /// <param name="diagnostics">Tanı olaylarının alıcısı; <c>null</c> ise olay üretilmez.</param>
        internal HttpPipeline(OpenPlayOptions options, IScheduler scheduler, IJsonCodec codec, string defaultUserAgent = null, DiagnosticHub diagnostics = null)
        {
            Guard.NotNull(options, nameof(options));
            _transport = Guard.NotNull(options.Transport, nameof(options.Transport)).Http;
            _scheduler = Guard.NotNull(scheduler, nameof(scheduler));
            _codec = Guard.NotNull(codec, nameof(codec));
            _root = options.BaseUrl.GetLeftPart(UriPartial.Path).TrimEnd('/');
            _environment = options.EnvironmentId.ToString("D", CultureInfo.InvariantCulture).ToLowerInvariant();
            _defaultTimeout = TimeSpan.FromMilliseconds(options.TimeoutMs);
            _maxResponseBytes = options.MaxResponseBytes;
            _userAgent = options.UserAgent ?? defaultUserAgent;
            _diagnostics = diagnostics ?? DiagnosticHub.Silent;
            _browser = options.Transport.CookieMode == CookieMode.Browser;
            _lane = new CsrfLane(this);
        }

        /// <summary>
        /// Tarayıcı kipi mi (<see cref="CookieMode.Browser"/>): <c>Cookie</c>, <c>Origin</c>, <c>Authorization</c>, <c>User-Agent</c> yazılmaz,
        /// <c>Set-Cookie</c> okunmaz, CSRF çifti yalnız belirteçtir.
        /// </summary>
        internal bool IsBrowser => _browser;

        /// <summary>Zaman kaynağı (yeniden deneme beklemeleri de bunu kullanır).</summary>
        internal IScheduler Scheduler => _scheduler;

        /// <summary>JSON dikişi.</summary>
        internal IJsonCodec Codec => _codec;

        /// <summary>Tanı olaylarının alıcısı.</summary>
        internal DiagnosticHub Diagnostics => _diagnostics;

        /// <summary>CSRF şeridi (mutasyonlar bunun üzerinden gider).</summary>
        internal CsrfLane Lane => _lane;

        /// <summary>CSRF içermeyen okuma isteği gönderir (GET); 2xx dışı <see cref="OpenPlayException"/> atar.</summary>
        /// <param name="spec">İstek.</param>
        /// <param name="cancellationToken">İptal.</param>
        /// <returns>Başarılı yanıt.</returns>
        /// <exception cref="OpenPlayException">Ağ, zaman aşımı, sözleşme ya da HTTP hatası.</exception>
        internal async Task<HttpResult> SendAsync(RequestSpec spec, CancellationToken cancellationToken)
        {
            var outcome = await ExchangeAsync(spec, null, null, cancellationToken);
            if (outcome.Success != null) return outcome.Success;
            throw outcome.Failure;
        }

        /// <summary>CSRF korumalı mutasyon gönderir (seri şerit, döner çift, 403'te tek yeniden gönderim).</summary>
        /// <param name="spec">İstek.</param>
        /// <param name="policy">Şerit politikası; <c>null</c> varsayılan.</param>
        /// <param name="cancellationToken">İptal.</param>
        /// <returns>Başarılı yanıt.</returns>
        /// <exception cref="OpenPlayException">Aynı kurallar; şerit kapatıldıysa <see cref="ErrorKind.Disposed"/>.</exception>
        internal Task<HttpResult> SendMutationAsync(RequestSpec spec, MutationPolicy policy, CancellationToken cancellationToken)
        {
            return _lane.SendAsync(spec, policy ?? MutationPolicy.Default, cancellationToken);
        }

        /// <summary>Boru hattını ve şeridi kapatır; bekleyen işlemler <see cref="ErrorKind.Disposed"/> alır.</summary>
        public void Dispose()
        {
            try { _disposed.Cancel(); } catch (ObjectDisposedException) { }
            _lane.Dispose();
        }

        /// <summary>
        /// Tek bir istek/yanıt değişimi yapar ve sonucu (başarı ya da hata) döner çift bilgisiyle verir; ağ, süre aşımı, iptal ve
        /// boru hattı kapanması istisna olarak çıkar.
        /// </summary>
        /// <param name="spec">İstek.</param>
        /// <param name="cookie">Gönderilecek CSRF çerez değeri; <c>null</c> ise çerez gönderilmez.</param>
        /// <param name="token">Gönderilecek <c>x-csrf-token</c>; <c>null</c> ise gönderilmez.</param>
        /// <param name="cancellationToken">İptal.</param>
        /// <returns>Değişim sonucu.</returns>
        internal async Task<HttpOutcome> ExchangeAsync(RequestSpec spec, string cookie, string token, CancellationToken cancellationToken)
        {
            Guard.NotNull(spec, nameof(spec));
            if (_disposed.IsCancellationRequested) throw Disposed(spec);
            var request = BuildRequest(spec, cookie, token);
            var startedMs = _scheduler.NowMs;
            HttpResponse response;
            try
            {
                response = await SendBoundedAsync(request, spec, cancellationToken);
            }
            catch (OpenPlayException error)
            {
                _diagnostics.Request(spec.Method, spec.Path, null, _scheduler.NowMs - startedMs, spec.Attempt, DiagnosticHub.CodeOf(error));
                throw;
            }
            var outcome = ReadOutcome(spec, response);
            if (_diagnostics.Enabled)
            {
                _diagnostics.Request(spec.Method, spec.Path, response.Status, _scheduler.NowMs - startedMs, spec.Attempt, outcome.Failure?.Code);
                if (response.GetHeader("Deprecation") != null) _diagnostics.Deprecated(spec.Method, spec.Path);
            }
            return outcome;
        }

        private HttpOutcome ReadOutcome(RequestSpec spec, HttpResponse response)
        {
            var rotatedToken = ValidToken(response.GetHeader("x-csrf-token"));
            // Tarayıcı kipinde çerezi tarayıcı yönetir (HttpOnly/Set-Cookie sayfaya görünmez); SDK onu asla ayrıştırmaz.
            string rotatedCookie = null;
            if (!_browser) SetCookieParser.TryReadCsrfValue(response.GetHeaders("Set-Cookie"), out rotatedCookie);

            if (response.Body.Length > _maxResponseBytes)
            {
                return Fail(spec, ErrorKind.Contract, response.Status, "response_too_large", default, rotatedToken, rotatedCookie, false);
            }
            if (response.Status >= 300 && response.Status < 400)
            {
                return Fail(spec, ErrorKind.Contract, response.Status, "unexpected_redirect", default, rotatedToken, rotatedCookie, false);
            }
            if (response.Status < 200 || response.Status > 299)
            {
                var envelope = ErrorEnvelope.Read(response, _codec);
                var kind = response.Status == 401 || response.Status == 403 ? ErrorKind.Auth
                    : response.Status == 426 ? ErrorKind.UpgradeRequired
                    : ErrorKind.Http;
                return Fail(spec, kind, response.Status, envelope.Code, envelope, rotatedToken, rotatedCookie, envelope.HasCode);
            }
            if (response.Status == 204)
            {
                return Ok(new HttpResult(response.Status, response, default), rotatedToken, rotatedCookie);
            }
            if (!ErrorEnvelope.IsJson(response))
            {
                if (response.Body.Length == 0 && ((spec.AcceptEmptyOk && response.Status == 200) || IsEmptyOkStatus(spec, response.Status)))
                {
                    return Ok(new HttpResult(response.Status, response, default), rotatedToken, rotatedCookie);
                }
                return Fail(spec, ErrorKind.Contract, response.Status, "unexpected_content_type", default, rotatedToken, rotatedCookie, false);
            }
            JsonValue body;
            try
            {
                body = _codec.Parse(new UTF8Encoding(false, true).GetString(response.Body));
            }
            catch (Exception)
            {
                return Fail(spec, ErrorKind.Contract, response.Status, "json_invalid", default, rotatedToken, rotatedCookie, false);
            }
            return Ok(new HttpResult(response.Status, response, body), rotatedToken, rotatedCookie);
        }

        private static bool IsEmptyOkStatus(RequestSpec spec, int status)
        {
            if (spec.EmptyOkStatuses == null) return false;
            foreach (var allowed in spec.EmptyOkStatuses)
            {
                if (allowed == status) return true;
            }
            return false;
        }

        private static HttpOutcome Ok(HttpResult result, string rotatedToken, string rotatedCookie)
        {
            return new HttpOutcome(result, null, rotatedToken, rotatedCookie, false);
        }

        private static HttpOutcome Fail(RequestSpec spec, ErrorKind kind, int status, string code, ErrorEnvelope envelope, string rotatedToken, string rotatedCookie, bool coded)
        {
            var error = new OpenPlayException(kind, status, 1, code, spec.Operation, null, null, envelope.Reason);
            // CSRF katmanı belirteci ancak isteği kabul ettikten sonra döndürür: hata yanıtında döner belirteç = uç işleyicisi reddetti.
            if (rotatedToken != null) EndpointRejections.Mark(error);
            return new HttpOutcome(null, error, rotatedToken, rotatedCookie, coded);
        }

        private OpenPlayException Disposed(RequestSpec spec) => new OpenPlayException(ErrorKind.Disposed, null, 0, null, spec.Operation);

        private HttpRequest BuildRequest(RequestSpec spec, string cookie, string token)
        {
            var path = spec.Path;
            if (!IsSafePath(path)) throw new OpenPlayException(ErrorKind.Contract, null, 0, "request_path_invalid", spec.Operation);
            var method = spec.Method;
            var headers = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Accept", "application/json"),
                new KeyValuePair<string, string>("x-crx-env", _environment),
            };
            if (spec.BearerToken != null && !_browser)
            {
                if (!IsSafeHeaderValue(spec.BearerToken, 4096)) throw new OpenPlayException(ErrorKind.Contract, null, 0, "bearer_invalid", spec.Operation);
                headers.Add(new KeyValuePair<string, string>("Authorization", "Bearer " + spec.BearerToken));
            }
            byte[] body = null;
            if (!spec.Body.IsDefault)
            {
                body = new UTF8Encoding(false).GetBytes(spec.Body.ToJson());
                headers.Add(new KeyValuePair<string, string>("Content-Type", "application/json"));
            }
            if (token != null)
            {
                // Tarayıcı kipinde çift yalnız belirteçtir; çerezi tarayıcı kendi kavanozundan koyar.
                if ((!_browser && cookie == null) || !IsSafeHeaderValue(token, 512)) throw new OpenPlayException(ErrorKind.Contract, null, 0, "csrf_pair_invalid", spec.Operation);
                if (!_browser) headers.Add(new KeyValuePair<string, string>("Cookie", SetCookieParser.CsrfCookieName + "=" + cookie));
                headers.Add(new KeyValuePair<string, string>("x-csrf-token", token));
            }
            if (_userAgent != null && !_browser) headers.Add(new KeyValuePair<string, string>("User-Agent", _userAgent));
            if (spec.Origin != null && !_browser)
            {
                if (!IsSafeHeaderValue(spec.Origin, 512)) throw new OpenPlayException(ErrorKind.Configuration, null, 0, "origin_invalid", spec.Operation);
                headers.Add(new KeyValuePair<string, string>("Origin", spec.Origin));
            }
            if (spec.Headers != null)
            {
                foreach (var extra in spec.Headers)
                {
                    if (!IsSafeHeaderName(extra.Key) || IsReserved(extra.Key) || !IsSafeHeaderValue(extra.Value, 4096))
                    {
                        throw new OpenPlayException(ErrorKind.Configuration, null, 0, "request_header_rejected", spec.Operation);
                    }
                    headers.Add(extra);
                }
            }
            return new HttpRequest(method, _root + path, headers, body, spec.Timeout ?? _defaultTimeout);
        }

        private async Task<HttpResponse> SendBoundedAsync(HttpRequest request, RequestSpec spec, CancellationToken cancellationToken)
        {
            using (var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _disposed.Token))
            {
                var stop = new TaskCompletionSource<ErrorKind>(TaskCreationOptions.RunContinuationsAsynchronously);
                Task<HttpResponse> send;
                using (_scheduler.Schedule(request.Timeout, () =>
                {
                    stop.TrySetResult(ErrorKind.Timeout);
                    CancelQuietly(linked);
                }))
                using (linked.Token.Register(() =>
                {
                    stop.TrySetResult(_disposed.IsCancellationRequested ? ErrorKind.Disposed : ErrorKind.Cancelled);
                }))
                {
                    try
                    {
                        send = _transport.SendAsync(request, linked.Token);
                    }
                    catch (OperationCanceledException)
                    {
                        throw Failure(await WhichStop(stop, cancellationToken), spec);
                    }
                    catch (OpenPlayException)
                    {
                        throw;
                    }
                    catch (Exception)
                    {
                        throw new OpenPlayException(ErrorKind.Network, null, 1, null, spec.Operation);
                    }
                    var winner = await Task.WhenAny(send, stop.Task);
                    if (!ReferenceEquals(winner, send))
                    {
                        // Taşıma iptali yok sayarsa geç yanıt/hata gözlemlenir ki işlenmemiş görev istisnası oluşmasın.
                        _ = send.ContinueWith(t => { var ignored = t.Exception; }, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously);
                        throw Failure(await stop.Task, spec);
                    }
                    try
                    {
                        return await send;
                    }
                    catch (OperationCanceledException)
                    {
                        throw Failure(await WhichStop(stop, cancellationToken), spec);
                    }
                    catch (OpenPlayException)
                    {
                        throw;
                    }
                    catch (Exception)
                    {
                        throw new OpenPlayException(ErrorKind.Network, null, 1, null, spec.Operation);
                    }
                }
            }
        }

        private static async Task<ErrorKind> WhichStop(TaskCompletionSource<ErrorKind> stop, CancellationToken caller)
        {
            if (stop.Task.IsCompleted) return await stop.Task;
            return caller.IsCancellationRequested ? ErrorKind.Cancelled : ErrorKind.Disposed;
        }

        private static OpenPlayException Failure(ErrorKind kind, RequestSpec spec) => new OpenPlayException(kind, null, 1, null, spec.Operation);

        private static void CancelQuietly(CancellationTokenSource source)
        {
            try { source.Cancel(); } catch (ObjectDisposedException) { }
        }

        private static string ValidToken(string value)
        {
            return value != null && IsSafeHeaderValue(value, 512) && IsPrintableToken(value) ? value : null;
        }

        private static bool IsPrintableToken(string value)
        {
            for (var i = 0; i < value.Length; i++)
            {
                if (value[i] < 0x21 || value[i] > 0x7e) return false;
            }
            return true;
        }

        private static bool IsSafePath(string path)
        {
            if (string.IsNullOrEmpty(path) || path[0] != '/' || path.Length > 2048) return false;
            if (path.Length > 1 && path[1] == '/') return false;
            for (var i = 0; i < path.Length; i++)
            {
                var c = path[i];
                if (c < 0x21 || c == 0x7f || c == '\\' || c == '#') return false;
            }
            var lowered = path.ToLowerInvariant().Replace("%2e", ".");
            var query = lowered.IndexOf('?');
            var pathOnly = query < 0 ? lowered : lowered.Substring(0, query);
            foreach (var segment in pathOnly.Split('/'))
            {
                if (segment == "..") return false;
            }
            return true;
        }

        private static bool IsSafeHeaderName(string name)
        {
            if (string.IsNullOrEmpty(name) || name.Length > 64) return false;
            for (var i = 0; i < name.Length; i++)
            {
                var c = name[i];
                var ok = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-';
                if (!ok) return false;
            }
            return true;
        }

        private static bool IsSafeHeaderValue(string value, int max)
        {
            if (value == null || value.Length == 0 || value.Length > max) return false;
            for (var i = 0; i < value.Length; i++)
            {
                var c = value[i];
                if (c < 0x20 || c == 0x7f || c > 0x7e) return false;
            }
            return true;
        }

        private static bool IsReserved(string name)
        {
            var lowered = name.ToLowerInvariant();
            if (lowered.StartsWith("sec-fetch-", StringComparison.Ordinal)) return true;
            return Array.IndexOf(ReservedHeaders, lowered) >= 0;
        }
    }
}
