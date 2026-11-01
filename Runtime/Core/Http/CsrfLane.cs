using System;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Json;
using OpenPlay.Support;

namespace OpenPlay.Http
{
    /// <summary>
    /// CSRF çift gönderim şeridi: seri kilit, döner çift ve 403'te tek yeniden gönderim (SPEC-0198 P25, DESIGN §12.82; TS <c>#mutation</c> portu).
    ///
    /// <para><b>Neden yazıldı:</b> sunucu CSRF belirtecini tek kullanımlık tutar ve her kabulde döndürür. Eşzamanlı iki mutasyon aynı
    /// belirteci harcayıp ikincisini 403'e düşürürdü; bu yüzden mutasyonlar <see cref="AsyncLock"/> ile seri gider ve her yanıttaki
    /// (hata yanıtı dahil: sunucu belirteci işleyiciden önce tüketir) döner çift benimsenir. Yerel taşıma çerez motoru taşımaz: çerez değeri
    /// <c>Set-Cookie</c>'den <see cref="SetCookieParser"/> ile okunur ve bellekte tutulur.</para>
    /// <para><b>Yeniden gönderim kuralı:</b> 403 yalnız CSRF katmanı reddiyse (JSON kod yok + döner belirteç yok) çifti temizleyip taze grant ile,
    /// AYNI kilit bölümünde, AYNI başlıklarla (aynı <c>Idempotency-Key</c>) tam bir kez yeniden gönderilir. <c>account_banned</c> hiçbir politikada
    /// yeniden gönderilmez; uç reddi (yanlış parola, <c>module_disabled</c>) <see cref="MutationPolicy.RetryOnlyCsrfRejected"/> iken gönderilmez;
    /// ikinci 403 çağırana döner, döngü yoktur. Yanıt kaybında (ağ/zaman aşımı) çift atılır: sonraki mutasyon taze grant alır.</para>
    /// </summary>
    internal sealed class CsrfLane : IDisposable
    {
        internal const string AccountBannedCode = "account_banned";
        internal const string GrantPath = "/v1/auth/csrf";

        private readonly HttpPipeline _pipeline;
        private readonly AsyncLock _lock = new AsyncLock();
        private readonly CancellationTokenSource _disposed = new CancellationTokenSource();
        private readonly object _gate = new object();
        private string _cookie;
        private string _token;

        internal CsrfLane(HttpPipeline pipeline)
        {
            _pipeline = Guard.NotNull(pipeline, nameof(pipeline));
        }

        /// <summary>Şu anda bir çift tutuluyor mu.</summary>
        internal bool HasPair
        {
            get { lock (_gate) return HasPairLocked(); }
        }

        // Tarayıcı kipinde çift yalnız belirteçtir (çerez tarayıcıdadır); yerel kipte çerez de gerekir.
        private bool HasPairLocked() => _token != null && (_pipeline.IsBrowser || _cookie != null);

        /// <summary>Tutulan çifti atar (çıkış, bütün oturumların kapanması); sonraki mutasyon taze grant alır.</summary>
        internal void Clear()
        {
            lock (_gate)
            {
                _cookie = null;
                _token = null;
            }
        }

        /// <summary>Şeridi kapatır: bekleyenler ve uçuştakiler <see cref="ErrorKind.Disposed"/> alır.</summary>
        public void Dispose()
        {
            try { _disposed.Cancel(); } catch (ObjectDisposedException) { }
        }

        /// <summary>
        /// Mutasyonu şeritte gönderir.
        /// </summary>
        /// <param name="spec">İstek (<c>Idempotency-Key</c> dahil başlıklar yeniden gönderimde aynen korunur).</param>
        /// <param name="policy">Şerit politikası.</param>
        /// <param name="cancellationToken">İptal.</param>
        /// <returns>2xx yanıt.</returns>
        /// <exception cref="OpenPlayException">İkinci 403 dahil <see cref="HttpPipeline"/>'ın, grant'ın ve politika çitlerinin hatası.</exception>
        internal async Task<HttpResult> SendAsync(RequestSpec spec, MutationPolicy policy, CancellationToken cancellationToken)
        {
            Guard.NotNull(spec, nameof(spec));
            Guard.NotNull(policy, nameof(policy));
            try
            {
                using (var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _disposed.Token))
                using (await _lock.WaitAsync(linked.Token))
                {
                    // İlk gönderim, karar ve (gerekirse) taze grant + yeniden gönderim TEK kilit bölümündedir:
                    // arada başka mutasyon tek CSRF çerezini değiştiremez.
                    var first = await AttemptAsync(spec, policy, false, linked.Token);
                    if (first.Success != null) return first.Success;
                    var failure = first.Failure;
                    if (failure.Status != 403) throw failure;
                    if (first.CodedError && failure.Code == AccountBannedCode) throw failure;
                    if (policy.RetryOnlyCsrfRejected && !first.IsCsrfRejection) throw failure;
                    var second = await AttemptAsync(spec, policy, true, linked.Token);
                    if (second.Success != null) return second.Success;
                    throw second.Failure;
                }
            }
            catch (Exception ex) when (_disposed.IsCancellationRequested && !(ex is OpenPlayException typed && typed.Kind == ErrorKind.Disposed))
            {
                throw new OpenPlayException(ErrorKind.Disposed, null, 0, null, spec.Operation);
            }
        }

        private async Task<HttpOutcome> AttemptAsync(RequestSpec spec, MutationPolicy policy, bool freshGrant, CancellationToken cancellationToken)
        {
            policy.BeforeAttempt?.Invoke();
            if (freshGrant) Clear();
            string cookie;
            string token;
            lock (_gate)
            {
                cookie = _cookie;
                token = _token;
            }
            if (token == null || (cookie == null && !_pipeline.IsBrowser))
            {
                await IssueGrantAsync(spec.Operation, cancellationToken);
                // Grant kilit içinde beklendi; kapsam bu arada değişmiş olabilir.
                policy.BeforeAttempt?.Invoke();
                lock (_gate)
                {
                    cookie = _cookie;
                    token = _token;
                }
            }
            policy.BeforeSend?.Invoke();
            HttpOutcome outcome;
            try
            {
                outcome = await _pipeline.ExchangeAsync(spec, cookie, token, cancellationToken);
            }
            catch (OpenPlayException ex) when (ex.Kind == ErrorKind.Network || ex.Kind == ErrorKind.Timeout || ex.Kind == ErrorKind.Cancelled)
            {
                // Yanıt kaybı: sunucu belirteci tüketmiş olabilir; çift bayattır.
                Clear();
                throw;
            }
            Adopt(outcome);
            if (outcome.Success != null) policy.AfterResponse?.Invoke(outcome.Success);
            return outcome;
        }

        private void Adopt(HttpOutcome outcome)
        {
            lock (_gate)
            {
                if (outcome.RotatedToken != null) _token = outcome.RotatedToken;
                if (outcome.RotatedCookie != null && !_pipeline.IsBrowser) _cookie = outcome.RotatedCookie;
            }
        }

        private async Task IssueGrantAsync(string operation, CancellationToken cancellationToken)
        {
            var grant = RequestSpec.Get(GrantPath, operation);
            var outcome = await _pipeline.ExchangeAsync(grant, null, null, cancellationToken);
            if (outcome.Failure != null) throw outcome.Failure;
            var cookie = outcome.RotatedCookie;
            var token = outcome.RotatedToken;
            if (token == null && outcome.Success.HasBody && outcome.Success.Body.Kind == JsonKind.Object
                && outcome.Success.Body.TryGetProperty("token", out var bodyToken) && bodyToken.Kind == JsonKind.String)
            {
                var text = bodyToken.GetString();
                if (IsPrintable(text, 512)) token = text;
            }
            if (token == null || (cookie == null && !_pipeline.IsBrowser))
            {
                throw new OpenPlayException(ErrorKind.Contract, null, 1, "csrf_grant_invalid", operation);
            }
            lock (_gate)
            {
                _cookie = _pipeline.IsBrowser ? null : cookie;
                _token = token;
            }
        }

        private static bool IsPrintable(string value, int max)
        {
            if (value == null || value.Length == 0 || value.Length > max) return false;
            for (var i = 0; i < value.Length; i++)
            {
                if (value[i] < 0x21 || value[i] > 0x7e) return false;
            }
            return true;
        }
    }
}
