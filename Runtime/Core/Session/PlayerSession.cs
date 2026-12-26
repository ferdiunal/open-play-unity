using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Http;
using OpenPlay.Json;
using OpenPlay.Support;

namespace OpenPlay.Session
{
    /// <summary>
    /// The player session: guest and email sign-in, restore, refresh, sign-out and the session state machine.
    ///
    /// <para>A native (Bearer-first) client does not carry a cookie session: the <c>session_token</c> from the sign-in response lives in memory only
    /// and is sent as <c>Authorization: Bearer</c>; the <c>refresh_token</c> is kept in the <see cref="ISecretStore"/>. Session state is managed in one place:
    /// a scope generation and an authentication attempt counter fence stale operations with <see cref="ErrorKind.ScopeChanged"/>, refresh is single-flight,
    /// and after a lost response the old refresh token is never sent a second time.</para>
    /// <para>Session and refresh tokens, the bootstrap secret and passwords never appear in a state object, an exception or <c>ToString()</c>.
    /// State events (<see cref="StateChanged"/>) are raised on <see cref="OpenPlayOptions.EventContext"/>; a failing listener does not kill the session.</para>
    /// </summary>
    public sealed class PlayerSession
    {
        private const string OpGuest = "sign_in_guest";
        private const string OpRefresh = "refresh";
        private const string OpRestore = "restore";
        private const string OpLogout = "logout";
        private const string OpReadSession = "read_session";
        private const string OpSignUp = "sign_up_email";
        private const string OpSignIn = "sign_in_email";
        private const string OpUpgrade = "upgrade_guest";
        private const string OpChangePassword = "change_password";
        private const string OpDeleteAccount = "delete_account";
        private const string OpForgotPassword = "request_password_reset";
        private const string OpResetPassword = "reset_password";
        private const string OpRename = "rename";
        internal const string CurrentPasswordRejected = "current_password_rejected";
        internal const string RecentSignInRequired = "recent_sign_in_required";
        internal const string ResetTokenRejected = "reset_token_rejected";

        private readonly object _gate = new object();
        private readonly OpenPlayOptions _options;
        private readonly HttpPipeline _pipeline;
        private readonly IRandomSource _random;
        private readonly IJsonCodec _codec;
        private readonly SynchronizationContext _events;
        private readonly SecretVault _guestVault;
        private readonly SecretVault _refreshVault;
        private readonly CancellationTokenSource _disposeSource = new CancellationTokenSource();
        private SessionState _state;
        private SessionProfile _profile;
        private string _sessionToken;
        private long _generation;
        private long _authAttempt;
        private int _disposed;
        private Task<SessionState> _refreshFlight;

        internal PlayerSession(
            OpenPlayOptions options,
            HttpPipeline pipeline,
            IScheduler scheduler,
            ISecretStore store,
            IRandomSource random,
            IJsonCodec codec,
            SynchronizationContext events)
        {
            _options = Guard.NotNull(options, nameof(options));
            _pipeline = Guard.NotNull(pipeline, nameof(pipeline));
            _random = Guard.NotNull(random, nameof(random));
            _codec = Guard.NotNull(codec, nameof(codec));
            _events = events;
            var origin = NativeOriginRule.Derive(options.BaseUrl);
            _guestVault = new SecretVault(Guard.NotNull(store, nameof(store)), Guard.NotNull(scheduler, nameof(scheduler)), GuestBootstrap.GuestKey(origin, options.EnvironmentId, options.Profile), GuestBootstrap.IsValid);
            _refreshVault = new SecretVault(store, scheduler, GuestBootstrap.RefreshKey(origin, options.EnvironmentId, options.Profile), AuthWire.IsSafeToken);
            _state = new SessionState(SessionStatus.SignedOut, options.EnvironmentId, 0);
        }

        /// <summary>The current session state (a snapshot without secrets).</summary>
        public SessionState State
        {
            get { lock (_gate) return _state; }
        }

        /// <summary>
        /// Raised whenever the state changes (writing the same value again is also reported). Listeners run on <see cref="OpenPlayOptions.EventContext"/>
        /// (inline when there is none); an exception thrown by a listener is swallowed and does not kill the session.
        /// </summary>
        public event Action<SessionState> StateChanged;

        /// <summary>
        /// Restores the stored session; it <b>never creates a guest</b>.
        /// </summary>
        /// <param name="cancellationToken">Cancellation.</param>
        /// <returns>The resulting state: <see cref="SessionStatus.Authenticated"/>, or <see cref="SessionStatus.SignedOut"/> when there is no stored session or it was rejected.</returns>
        /// <exception cref="OpenPlayException">A network or contract failure (state <see cref="SessionStatus.ReauthRequired"/>); a banned account (<c>account_banned</c>, state <see cref="SessionStatus.Banned"/>); <see cref="ErrorKind.ScopeChanged"/> or <see cref="ErrorKind.Disposed"/>.</exception>
        public async Task<SessionState> RestoreAsync(CancellationToken cancellationToken = default)
        {
            AssertAlive();
            string cached;
            lock (_gate) cached = _sessionToken;
            if (cached != null)
            {
                long owner;
                long attempt;
                lock (_gate)
                {
                    owner = Interlocked.Read(ref _generation);
                    attempt = Interlocked.Increment(ref _authAttempt);
                }
                SetState(Plain(SessionStatus.Authenticating));
                try
                {
                    using (var linked = Link(cancellationToken))
                    {
                        var session = await ReadSessionAsync(cached, linked.Token);
                        Fence(owner, attempt);
                        if (session != null) return Establish(session);
                    }
                    // Oturum belirteci sunucuda ölü: yenileme yoluna düş.
                    lock (_gate)
                    {
                        if (_sessionToken == cached) _sessionToken = null;
                    }
                }
                catch (Exception error)
                {
                    throw await FailPlainAsync(error, owner, attempt, OpRestore);
                }
            }
            string stored;
            try
            {
                using (var linked = Link(cancellationToken))
                {
                    stored = await _refreshVault.GetAsync(linked.Token);
                }
            }
            catch (Exception error)
            {
                throw Translate(error, OpRestore);
            }
            AssertAlive();
            if (stored == null)
            {
                SetState(Plain(SessionStatus.SignedOut));
                return State;
            }
            return await StartRefresh(SessionStatus.Authenticating, true, cancellationToken);
        }

        /// <summary>
        /// Signs in as a guest: a 32-byte bootstrap secret is written to the store FIRST and then sent with
        /// <c>POST /v1/auth/sign-in/guest</c> (after a lost response the same guest comes back).
        /// </summary>
        /// <param name="cancellationToken">Cancellation.</param>
        /// <returns>The state of the opened session (<see cref="SessionStatus.Authenticated"/>).</returns>
        /// <exception cref="OpenPlayException">
        /// <see cref="ErrorKind.Configuration"/> (no secure random source; the state is unchanged), <see cref="ErrorKind.Auth"/> (<c>account_banned</c>: state Banned, the secret is kept),
        /// <see cref="ErrorKind.UnknownOutcome"/> (a lost reply; the secret is kept and the next call returns the same guest), <see cref="ErrorKind.ScopeChanged"/> or <see cref="ErrorKind.Disposed"/>.
        /// </exception>
        public async Task<SessionState> SignInGuestAsync(CancellationToken cancellationToken = default)
        {
            AssertAlive();
            if (State.Status == SessionStatus.Banned)
            {
                // Banlı oyuncu yeni misafirle ban'ı dolanamaz: terminal; yalnız LogoutAsync ile çıkılır.
                throw new OpenPlayException(ErrorKind.Auth, 403, 0, CsrfLane.AccountBannedCode, OpGuest);
            }
            (string Value, bool Stored) acquired;
            try
            {
                using (var linked = Link(cancellationToken))
                {
                    acquired = await _guestVault.AcquireAsync(() => GuestBootstrap.Generate(_random), linked.Token);
                }
            }
            catch (Exception error)
            {
                throw Translate(error, OpGuest);
            }
            AssertAlive();
            return await AuthenticateAsync(
                OpGuest,
                async (policy, owner, attempt, ct) => await PostGuestAsync(acquired, owner, attempt, policy, ct),
                AuthMode.Plain,
                cancellationToken);
        }

        /// <summary>
        /// Refreshes the session with the refresh token (<c>POST /v1/auth/refresh</c>); single-flight (concurrent calls share the same request).
        /// After a lost response the old token is NOT sent a second time.
        /// </summary>
        /// <param name="cancellationToken">Cancellation (cancelling the call that started the flight applies to the flight).</param>
        /// <returns>The state of the refreshed session.</returns>
        /// <exception cref="OpenPlayException">
        /// <see cref="ErrorKind.Auth"/> (no token, the token was rejected, or the reply was lost; state <see cref="SessionStatus.ReauthRequired"/>; for <c>account_banned</c> the state is Banned),
        /// <see cref="ErrorKind.ScopeChanged"/> or <see cref="ErrorKind.Disposed"/>.
        /// </exception>
        public Task<SessionState> RefreshAsync(CancellationToken cancellationToken = default)
        {
            return StartRefresh(SessionStatus.Refreshing, false, cancellationToken);
        }

        /// <summary>
        /// Signs out and deletes the local tokens (<c>POST /v1/auth/logout</c>).
        /// </summary>
        /// <param name="cancellationToken">Cancellation.</param>
        /// <returns>The resulting state: <see cref="SessionStatus.SignedOut"/>.</returns>
        /// <exception cref="OpenPlayException">
        /// When the server's answer is uncertain (network, 5xx, ambiguous 403) <see cref="ErrorKind.UnknownOutcome"/> and the state is <see cref="SessionStatus.LogoutUncertain"/>
        /// (the refresh token and the guest secret are kept and <c>LogoutAsync</c> may be retried); a 401 means the session is already gone on the server and the sign-out is complete.
        /// </exception>
        public async Task<SessionState> LogoutAsync(CancellationToken cancellationToken = default)
        {
            AssertAlive();
            var before = State.Status;
            if (before == SessionStatus.SignedOut) return State;
            // Banlı oyuncu misafir sırrını silmeden çıkar: silmek aynı oyuncunun yeni misafirle ban'ı dolanmasına izin verirdi.
            var wasBanned = before == SessionStatus.Banned;
            long owner;
            long attempt;
            lock (_gate)
            {
                attempt = Interlocked.Increment(ref _authAttempt);
                owner = Interlocked.Increment(ref _generation);
            }
            SetState(Plain(SessionStatus.SigningOut));
            try
            {
                using (var linked = Link(cancellationToken))
                {
                    var refresh = wasBanned ? null : await _refreshVault.GetAsync(linked.Token);
                    if (refresh != null)
                    {
                        var spec = RequestSpec.Post(AuthWire.LogoutPath, AuthWire.RefreshBody(_codec, refresh), OpLogout);
                        await _pipeline.SendMutationAsync(spec, MutationPolicy.Identity(), linked.Token);
                    }
                    Fence(owner, attempt);
                    await ClearLocalAsync(!wasBanned);
                }
                SetState(Plain(SessionStatus.SignedOut));
                return State;
            }
            catch (Exception error)
            {
                if (IsDisposed) throw Disposed(OpLogout);
                if (Interlocked.Read(ref _generation) != owner || Interlocked.Read(ref _authAttempt) != attempt) throw ScopeChanged(OpLogout);
                var safe = Normalize(error);
                if (safe.Kind == ErrorKind.Auth && safe.Status == 401)
                {
                    // 401: oturum sunucuda zaten yok, çıkış tamam.
                    await ClearLocalAsync(!wasBanned);
                    SetState(Plain(SessionStatus.SignedOut));
                    return State;
                }
                lock (_gate) _sessionToken = null;
                SetState(Plain(SessionStatus.LogoutUncertain));
                throw new OpenPlayException(ErrorKind.UnknownOutcome, safe.Status, safe.Attempts, null, OpLogout, DeliveryState.Uncertain);
            }
        }

        /// <summary>
        /// Closes the session object: pending operations end with <see cref="ErrorKind.Disposed"/> and the token is dropped from memory. A second call is harmless.
        /// Persistent secrets (the refresh token and the guest secret) are NOT deleted; the next start uses <see cref="RestoreAsync"/>.
        /// </summary>
        /// <returns>A completed task.</returns>
        public ValueTask DisposeAsync()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 1) return default;
            lock (_gate)
            {
                Interlocked.Increment(ref _authAttempt);
                Interlocked.Increment(ref _generation);
                _sessionToken = null;
            }
            try { _disposeSource.Cancel(); } catch (ObjectDisposedException) { }
            SetState(Plain(SessionStatus.Disposed));
            return default;
        }

        /// <summary>
        /// Signs up with email and password and opens a session (<c>POST /v1/auth/sign-up/email</c>; there is no magic link).
        /// </summary>
        /// <param name="input">Email (3..320), password (1..1024) and display name (1..256); no C0 or DEL characters. The policy is enforced by the server.</param>
        /// <param name="cancellationToken">Cancellation.</param>
        /// <returns>The state of the opened session. On success the stored guest secret is deleted.</returns>
        /// <exception cref="OpenPlayException">
        /// Every error carries <c>Operation = sign_up_email</c>; the password and raw server text are never carried. <see cref="ErrorKind.Contract"/> for an input limit (no request is sent);
        /// <see cref="ErrorKind.Auth"/> for 401/403 (state SignedOut; Banned for <c>account_banned</c>); <see cref="ErrorKind.Http"/> for 400/409/429 and other rejections;
        /// <see cref="ErrorKind.UnknownOutcome"/> for a lost reply; <see cref="ErrorKind.ScopeChanged"/> or <see cref="ErrorKind.Disposed"/>.
        /// </exception>
        public async Task<SessionState> SignUpEmailAsync(SignUpEmailInput input, CancellationToken cancellationToken = default)
        {
            AssertAlive();
            var email = ReadEmail(input == null ? null : input.Email, OpSignUp);
            var password = ReadPassword(input.Password, OpSignUp);
            var name = ReadDisplayName(input.DisplayName, OpSignUp);
            return await AuthenticateAsync(
                OpSignUp,
                (policy, owner, attempt, ct) => PostIdentityAsync(AuthWire.SignUpPath, AuthWire.SignUpBody(_codec, email, password, name), OpSignUp, policy, null, ct),
                AuthMode.Plain,
                cancellationToken);
        }

        /// <summary>
        /// Signs in with email and password (<c>POST /v1/auth/sign-in/email</c>). A wrong-password 403 is NOT resent (so the server's limit is not halved)
        /// and the reason for the rejection is not leaked.
        /// </summary>
        /// <param name="input">Email and password.</param>
        /// <param name="cancellationToken">Cancellation.</param>
        /// <returns>The state of the opened session. On success the stored guest secret is deleted.</returns>
        /// <exception cref="OpenPlayException">Errors follow the same rules as <see cref="SignUpEmailAsync"/>, with <c>Operation = sign_in_email</c>.</exception>
        public async Task<SessionState> SignInEmailAsync(SignInEmailInput input, CancellationToken cancellationToken = default)
        {
            AssertAlive();
            var email = ReadEmail(input == null ? null : input.Email, OpSignIn);
            var password = ReadPassword(input.Password, OpSignIn);
            return await AuthenticateAsync(
                OpSignIn,
                (policy, owner, attempt, ct) => PostIdentityAsync(AuthWire.SignInPath, AuthWire.SignInBody(_codec, email, password), OpSignIn, policy, null, ct),
                AuthMode.Plain,
                cancellationToken);
        }

        /// <summary>
        /// Upgrades the open guest session to an email account on the SAME player id (<c>POST /v1/auth/guest/upgrade/email</c>).
        /// </summary>
        /// <param name="input">Email, password and display name.</param>
        /// <param name="cancellationToken">Cancellation.</param>
        /// <returns>The state of the replacement session (<see cref="SessionState.IsGuest"/> is <c>false</c>); the guest capability (the stored secret) is deleted.</returns>
        /// <exception cref="OpenPlayException">
        /// <see cref="ErrorKind.Auth"/> when no session is open (no request is sent). A definite rejection (4xx) KEEPS the session; after a 5xx or a lost reply the session is probed once and, if the upgrade is not visible,
        /// <see cref="ErrorKind.UnknownOutcome"/> is thrown. Other errors behave like <see cref="SignUpEmailAsync"/>, with <c>Operation = upgrade_guest</c>.
        /// </exception>
        public async Task<SessionState> UpgradeGuestAsync(UpgradeGuestInput input, CancellationToken cancellationToken = default)
        {
            AssertAlive();
            var email = ReadEmail(input == null ? null : input.Email, OpUpgrade);
            var password = ReadPassword(input.Password, OpUpgrade);
            var name = ReadDisplayName(input.DisplayName, OpUpgrade);
            var held = RequireAuthenticatedToken(OpUpgrade);
            return await AuthenticateAsync(
                OpUpgrade,
                (policy, owner, attempt, ct) => PostIdentityAsync(AuthWire.UpgradePath, AuthWire.SignUpBody(_codec, email, password, name), OpUpgrade, policy, held, ct),
                new AuthMode(true, true, true),
                cancellationToken);
        }

        /// <summary>
        /// Changes the password (<c>POST /v1/auth/change-password</c>). On success ALL of the player's sessions end: this client becomes
        /// <see cref="SessionStatus.SignedOut"/> locally (tokens are deleted) and the player must sign in again.
        /// </summary>
        /// <param name="input">The current and the new password.</param>
        /// <param name="cancellationToken">Cancellation.</param>
        /// <returns>The <see cref="SessionStatus.SignedOut"/> state.</returns>
        /// <exception cref="OpenPlayException">
        /// <see cref="ErrorKind.Http"/> 403 + <c>Reason = current_password_rejected</c> (the current password was rejected; the SESSION STAYS); other 4xx as received
        /// (401: <see cref="SessionStatus.ReauthRequired"/>); <see cref="ErrorKind.UnknownOutcome"/> for a 5xx or a lost reply (the password may have changed and the sessions may have ended: state ReauthRequired);
        /// <see cref="ErrorKind.Auth"/> when there is no session; <see cref="ErrorKind.Contract"/> for an input limit. <c>Operation = change_password</c>.
        /// </exception>
        public async Task<SessionState> ChangePasswordAsync(ChangePasswordInput input, CancellationToken cancellationToken = default)
        {
            AssertAlive();
            var current = ReadPassword(input == null ? null : input.CurrentPassword, OpChangePassword);
            var next = ReadPassword(input.NewPassword, OpChangePassword);
            if (cancellationToken.IsCancellationRequested) throw new OpenPlayException(ErrorKind.Cancelled, null, 0, null, OpChangePassword);
            SessionState owner;
            string held;
            lock (_gate)
            {
                owner = _state;
                held = _sessionToken;
            }
            if (owner.Status != SessionStatus.Authenticated || held == null) throw new OpenPlayException(ErrorKind.Auth, null, 0, null, OpChangePassword);
            var ownerPlayer = owner.PlayerId.Value;
            SessionState ended = null;
            var sent = false;
            HttpResult result;
            var policy = MutationPolicy.Identity();
            policy.BeforeAttempt = () =>
            {
                sent = false;
                AssertSamePlayer(ownerPlayer, OpChangePassword);
            };
            policy.BeforeSend = () =>
            {
                if (cancellationToken.IsCancellationRequested) throw new OpenPlayException(ErrorKind.Cancelled, null, 0, null, OpChangePassword);
                sent = true;
            };
            // 204 gelince oyuncunun bütün oturumları gitmiştir; bunu kilit bırakılmadan yayınla ki sırada bekleyen mutasyon ölü oturumla koşmasın.
            policy.AfterResponse = response =>
            {
                if (response.Status == 204 && !IsDisposed) ended = EndAllSessions();
            };
            try
            {
                var spec = RequestSpec.Post(AuthWire.ChangePasswordPath, AuthWire.ChangePasswordBody(_codec, current, next), OpChangePassword);
                spec.BearerToken = held;
                using (var linked = Link(cancellationToken))
                {
                    result = await _pipeline.SendMutationAsync(spec, policy, linked.Token);
                }
            }
            catch (Exception error)
            {
                if (IsDisposed) throw Disposed(OpChangePassword);
                var safe = Normalize(error);
                if (safe.Kind == ErrorKind.ScopeChanged || safe.Kind == ErrorKind.Disposed) throw safe;
                // Hiçbir şey istemciden çıkmadı (kuyrukta iptal ya da CSRF grant hatası): parola değişmedi.
                if (!sent) throw safe;
                if (safe.Status == 403 && EndpointRejections.Has(safe) && !IsAccountBanned(safe))
                {
                    // CSRF isteği kabul etti ve oturum geçerli (yoksa 401): işleyici mevcut parolayı ya da kimlik bilgisinin yokluğunu reddetti.
                    throw new OpenPlayException(ErrorKind.Http, 403, safe.Attempts, null, OpChangePassword, null, null, CurrentPasswordRejected);
                }
                if (safe.Status.HasValue && safe.Status.Value >= 400 && safe.Status.Value <= 499)
                {
                    if (safe.Status.Value == 401) MarkReauthRequired(ownerPlayer, true, owner.Generation);
                    throw WithOperation(safe, OpChangePassword);
                }
                // 5xx, taşıma kaybı ya da okunamayan yanıt: parola ve oturum iptali (iki ayrı sunucu çağrısı) uygulanmış olabilir.
                MarkReauthRequired(ownerPlayer, false, owner.Generation);
                throw new OpenPlayException(ErrorKind.UnknownOutcome, safe.Status, safe.Attempts, null, OpChangePassword, DeliveryState.Uncertain);
            }
            if (IsDisposed) throw Disposed(OpChangePassword);
            if (result.Status != 204 || ended == null)
            {
                MarkReauthRequired(ownerPlayer, false, owner.Generation);
                throw new OpenPlayException(ErrorKind.UnknownOutcome, result.Status, 0, null, OpChangePassword, DeliveryState.Uncertain);
            }
            return ended;
        }

        /// <summary>
        /// Permanently deletes the signed-in player's own account (<c>POST /v1/auth/account/delete</c>). This cannot be undone: the server revokes every
        /// session, detaches the linked identities and erases the player's data, and this client moves to <see cref="SessionStatus.SignedOut"/>.
        /// Ask the player for explicit confirmation before calling it. For an account with a linked identity (email or Google) whose sign-in is older than
        /// ten minutes the server refuses with 403 <c>recent_sign_in_required</c> and deletes nothing: sign the player in again and repeat the call.
        /// A guest account is deleted directly. After an uncertain outcome nothing is retried automatically; call <see cref="RestoreAsync"/> to learn the real state.
        /// </summary>
        /// <param name="input">The request; <see cref="DeleteAccountInput.Confirm"/> must be <see cref="AccountDeleteConfirmation.DeleteMyAccount"/>.</param>
        /// <param name="cancellationToken">Cancellation.</param>
        /// <returns>The <see cref="SessionStatus.SignedOut"/> state.</returns>
        /// <exception cref="OpenPlayException">
        /// <see cref="ErrorKind.Contract"/> when the confirmation is missing (no request is sent); <see cref="ErrorKind.Http"/> 403 with <c>Code = Reason = recent_sign_in_required</c>
        /// (sign in again; the account is intact and the session stays); other 4xx as received (401 moves the session to <see cref="SessionStatus.ReauthRequired"/>);
        /// <see cref="ErrorKind.UnknownOutcome"/> after a 5xx or a lost reply (the account may be deleted; the state becomes ReauthRequired);
        /// <see cref="ErrorKind.Auth"/> when there is no signed-in session. <c>Operation = delete_account</c>.
        /// </exception>
        public async Task<SessionState> DeleteAccountAsync(DeleteAccountInput input, CancellationToken cancellationToken = default)
        {
            AssertAlive();
            if (input == null || input.Confirm != AccountDeleteConfirmation.DeleteMyAccount) throw BadInput(OpDeleteAccount);
            if (cancellationToken.IsCancellationRequested) throw new OpenPlayException(ErrorKind.Cancelled, null, 0, null, OpDeleteAccount);
            SessionState owner;
            string held;
            lock (_gate)
            {
                owner = _state;
                held = _sessionToken;
            }
            if (owner.Status != SessionStatus.Authenticated || held == null) throw new OpenPlayException(ErrorKind.Auth, null, 0, null, OpDeleteAccount);
            var ownerPlayer = owner.PlayerId.Value;
            SessionState ended = null;
            var sent = false;
            HttpResult result;
            var policy = MutationPolicy.Identity();
            policy.BeforeAttempt = () =>
            {
                sent = false;
                AssertSamePlayer(ownerPlayer, OpDeleteAccount);
            };
            policy.BeforeSend = () =>
            {
                if (cancellationToken.IsCancellationRequested) throw new OpenPlayException(ErrorKind.Cancelled, null, 0, null, OpDeleteAccount);
                sent = true;
            };
            // On 204 every session of this player is gone: publish that before the lock is released so a queued mutation never runs on the dead session.
            policy.AfterResponse = response =>
            {
                if (response.Status != 204 || IsDisposed) return;
                ended = EndAllSessions();
                // The deleted player's guest capability is dead: the next guest sign-in mints a fresh secret and a new player.
                FireAndForget(_guestVault.ClearAsync());
            };
            try
            {
                var spec = RequestSpec.Post(AuthWire.DeleteAccountPath, AuthWire.DeleteAccountBody(_codec, input.Confirm), OpDeleteAccount);
                spec.BearerToken = held;
                using (var linked = Link(cancellationToken))
                {
                    result = await _pipeline.SendMutationAsync(spec, policy, linked.Token);
                }
            }
            catch (Exception error)
            {
                if (IsDisposed) throw Disposed(OpDeleteAccount);
                var safe = Normalize(error);
                if (safe.Kind == ErrorKind.ScopeChanged || safe.Kind == ErrorKind.Disposed) throw safe;
                // Nothing left the client (cancelled in the queue or the CSRF grant failed): the account is untouched.
                if (!sent) throw safe;
                if (safe.Status == 403 && EndpointRejections.Has(safe) && !IsAccountBanned(safe) && safe.Code == RecentSignInRequired)
                {
                    // The request was accepted by the CSRF layer and the session is valid: the handler wants a fresh sign-in. Nothing was deleted.
                    throw new OpenPlayException(ErrorKind.Http, 403, safe.Attempts, RecentSignInRequired, OpDeleteAccount, null, null, RecentSignInRequired);
                }
                if (safe.Status.HasValue && safe.Status.Value >= 400 && safe.Status.Value <= 499)
                {
                    if (safe.Status.Value == 401) MarkReauthRequired(ownerPlayer, true, owner.Generation);
                    throw WithOperation(safe, OpDeleteAccount);
                }
                // 5xx, transport loss or an unreadable reply: the deletion may have committed.
                MarkReauthRequired(ownerPlayer, false, owner.Generation);
                throw new OpenPlayException(ErrorKind.UnknownOutcome, safe.Status, safe.Attempts, null, OpDeleteAccount, DeliveryState.Uncertain);
            }
            if (IsDisposed) throw Disposed(OpDeleteAccount);
            if (result.Status != 204 || ended == null)
            {
                MarkReauthRequired(ownerPlayer, false, owner.Generation);
                throw new OpenPlayException(ErrorKind.UnknownOutcome, result.Status, 0, null, OpDeleteAccount, DeliveryState.Uncertain);
            }
            return ended;
        }

        /// <summary>
        /// Requests a password reset link (<c>POST /v1/auth/forgot-password</c>). The response does not reveal whether the address is registered:
        /// an unknown address gets the same result. The live server does not send email; the flow is proven only in the isolated end-to-end run.
        /// </summary>
        /// <param name="input">The email address.</param>
        /// <param name="cancellationToken">Cancellation.</param>
        /// <returns>A completed task.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Http"/> 429 (rate limit) and other rejections; <see cref="ErrorKind.UnknownOutcome"/> for a lost reply; <c>Operation = request_password_reset</c>.</exception>
        public async Task RequestPasswordResetAsync(PasswordResetRequestInput input, CancellationToken cancellationToken = default)
        {
            AssertAlive();
            var email = ReadEmail(input == null ? null : input.Email, OpForgotPassword);
            await RecoveryAsync(AuthWire.ForgotPasswordPath, AuthWire.ForgotBody(_codec, email), OpForgotPassword, null, cancellationToken);
        }

        /// <summary>
        /// Resets the password with the single-use token from the email (<c>POST /v1/auth/reset-password</c>); on success the server ends all sessions.
        /// </summary>
        /// <param name="input">The token (1..512 characters of <c>[A-Za-z0-9_-]</c>) and the new password.</param>
        /// <param name="cancellationToken">Cancellation.</param>
        /// <returns>A completed task.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Http"/> 403 + <c>Reason = reset_token_rejected</c> (the token is invalid or already used); others as <see cref="RequestPasswordResetAsync"/>; <c>Operation = reset_password</c>.</exception>
        public async Task ResetPasswordAsync(ResetPasswordInput input, CancellationToken cancellationToken = default)
        {
            AssertAlive();
            var token = ReadLinkToken(input == null ? null : input.Token, OpResetPassword);
            var password = ReadPassword(input.NewPassword, OpResetPassword);
            await RecoveryAsync(AuthWire.ResetPasswordPath, AuthWire.ResetBody(_codec, token, password), OpResetPassword, ResetTokenRejected, cancellationToken);
        }

        /// <summary>
        /// Changes the session owner's display name (<c>POST /v1/auth/session/display-name</c>, body <c>{"displayName"}</c>); the state is updated from the response.
        /// If the session token is dead it is refreshed once and the request is resent.
        /// </summary>
        /// <param name="displayName">The new name (transport limit 1..256, no C0 or DEL characters; the server rule of 2..24 characters and the hourly limit are enforced by the server).</param>
        /// <param name="cancellationToken">Cancellation.</param>
        /// <returns>The updated session state.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Http"/> 400 (name rule) and 429; <see cref="ErrorKind.Auth"/> when there is no session; <c>Operation = rename</c>.</exception>
        public async Task<SessionState> RenameAsync(string displayName, CancellationToken cancellationToken = default)
        {
            AssertAlive();
            var name = ReadDisplayName(displayName, OpRename);
            SessionState owner;
            lock (_gate) owner = _state;
            if (owner.Status != SessionStatus.Authenticated) throw new OpenPlayException(ErrorKind.Auth, null, 0, null, OpRename);
            var ownerPlayer = owner.PlayerId.Value;
            var policy = MutationPolicy.Identity();
            policy.BeforeAttempt = () => AssertSamePlayer(ownerPlayer, OpRename);
            HttpResult response;
            try
            {
                var spec = RequestSpec.Post(AuthWire.DisplayNamePath, AuthWire.RenameBody(_codec, name), OpRename);
                response = await SendAuthorizedAsync(spec, true, policy, cancellationToken);
            }
            catch (Exception error)
            {
                if (IsDisposed) throw Disposed(OpRename);
                throw Normalize(error);
            }
            var confirmed = AuthWire.ParseRenameResponse(response.Body) ?? name;
            lock (_gate)
            {
                var current = _state;
                if (current.Status != SessionStatus.Authenticated || current.PlayerId != owner.PlayerId) return current;
                var known = _profile != null && _profile.PlayerId == owner.PlayerId.Value ? _profile : null;
                _profile = new SessionProfile(owner.PlayerId.Value, confirmed, known != null && known.EmailKnown, known != null ? known.Email : current.Email);
                _state = new SessionState(SessionStatus.Authenticated, _options.EnvironmentId, current.Generation, current.PlayerId, current.SessionId, current.IsGuest, confirmed, current.Email);
            }
            var updated = State;
            Raise(updated);
            return updated;
        }

        /// <summary>
        /// Oturum belirteciyle (Bearer) yetkili bir istek gönderir: 401 gelirse TEK KEZ (tek uçuşlu) yenileyip yeniden gönderir;
        /// ikinci 401 <see cref="SessionStatus.ReauthRequired"/> yapar ve hatayı döner. 403 yeniden denenmez.
        /// </summary>
        /// <param name="spec">İstek (Bearer burada eklenir; yeniden gönderimde başlıklar ve gövde aynı).</param>
        /// <param name="mutation"><c>true</c> ise CSRF şeridinden gider.</param>
        /// <param name="policy">Mutasyon politikası (<c>null</c> varsayılan).</param>
        /// <param name="cancellationToken">İptal.</param>
        /// <returns>Başarılı yanıt.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Auth"/> oturum yoksa/yenilenemediyse; boru hattı hataları.</exception>
        internal async Task<HttpResult> SendAuthorizedAsync(RequestSpec spec, bool mutation, MutationPolicy policy, CancellationToken cancellationToken)
        {
            AssertAlive();
            Task<SessionState> flight;
            lock (_gate) flight = _refreshFlight;
            if (flight != null)
            {
                try { await flight; } catch (OpenPlayException) { /* durum kendisi söyler: aşağıda oturum yoksa Auth */ }
                AssertAlive();
            }
            string token;
            long generation;
            lock (_gate)
            {
                if (_state.Status != SessionStatus.Authenticated || _sessionToken == null) throw new OpenPlayException(ErrorKind.Auth, null, 0, null, spec.Operation);
                token = _sessionToken;
                generation = Interlocked.Read(ref _generation);
            }
            try
            {
                return await SendOnceAsync(spec.WithBearer(token), mutation, policy, cancellationToken);
            }
            catch (OpenPlayException first) when (first.Kind == ErrorKind.Auth && first.Status == 401)
            {
                AssertAlive();
                if (Interlocked.Read(ref _generation) != generation)
                {
                    string moved;
                    lock (_gate) moved = _sessionToken;
                    if (moved == null || moved == token) throw;
                    token = moved; // başkası zaten yeniledi
                }
                else
                {
                    await RefreshAsync(cancellationToken);
                    lock (_gate) token = _sessionToken;
                    if (token == null) throw;
                }
                try
                {
                    return await SendOnceAsync(spec.WithBearer(token), mutation, policy, cancellationToken);
                }
                catch (OpenPlayException second) when (second.Kind == ErrorKind.Auth && second.Status == 401)
                {
                    MarkReauthRequired();
                    throw;
                }
            }
        }

        /// <summary>
        /// Oturum belirteciyle (Bearer) CSRF'siz, YENİLEMESİZ tek bir istek gönderir (realtime ticket POST'u).
        /// 401 gelirse oturumu <see cref="SessionStatus.ReauthRequired"/> yapar ve hatayı döner; yeniden denemez. 403 gerçek ret sayılır.
        /// </summary>
        /// <param name="spec">İstek (Bearer burada eklenir).</param>
        /// <param name="cancellationToken">İptal.</param>
        /// <returns>Başarılı yanıt.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Auth"/> oturum yoksa; boru hattı hataları.</exception>
        internal async Task<HttpResult> SendAuthorizedOnceAsync(RequestSpec spec, CancellationToken cancellationToken)
        {
            AssertAlive();
            var token = RequireAuthenticatedToken(spec.Operation);
            try
            {
                return await _pipeline.SendAsync(spec.WithBearer(token), cancellationToken);
            }
            catch (OpenPlayException error) when (error.Kind == ErrorKind.Auth && error.Status == 401)
            {
                MarkReauthRequired();
                throw;
            }
        }

        /// <summary>
        /// Tarayıcı kipinde (<see cref="OpenPlay.Transport.CookieMode.Browser"/>) realtime ticket POST'u: CSRF şeridinden (seri kilit, döner belirteç, CSRF katmanı reddinde tek
        /// yeniden gönderim) geçer ama oturum yenilemesi YAPMAZ. Oturum çerezi tarayıcıdadır, <c>Authorization</c> yazılmaz.
        /// 401 gelirse oturumu <see cref="SessionStatus.ReauthRequired"/> yapar ve hatayı döner; uç reddi (belirteç dönen 403) yeniden gönderilmez.
        /// </summary>
        /// <param name="spec">Mutasyon isteği.</param>
        /// <param name="cancellationToken">İptal.</param>
        /// <returns>Başarılı yanıt.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Auth"/> oturum yoksa; şerit ve boru hattı hataları.</exception>
        internal async Task<HttpResult> SendAuthorizedMutationOnceAsync(RequestSpec spec, CancellationToken cancellationToken)
        {
            AssertAlive();
            var token = RequireAuthenticatedToken(spec.Operation);
            try
            {
                return await _pipeline.SendMutationAsync(spec.WithBearer(token), MutationPolicy.Identity(), cancellationToken);
            }
            catch (OpenPlayException error) when (error.Kind == ErrorKind.Auth && error.Status == 401)
            {
                MarkReauthRequired();
                throw;
            }
        }

        /// <summary>Realtime sunucusu kimlik doğrulamayı reddetti (<c>AuthenticationFailed</c>): oturum yeniden kimlik ister.</summary>
        internal void ReportRealtimeAuthFailure() => MarkReauthRequired();

        private async Task<AuthTokens> PostIdentityAsync(string path, JsonValue body, string operation, MutationPolicy policy, string bearer, CancellationToken ct)
        {
            var spec = RequestSpec.Post(path, body, operation);
            spec.BearerToken = bearer;
            var response = await _pipeline.SendMutationAsync(spec, policy, ct);
            // Sunucu kimliği kabul etti: kayıtlı kimlik artık saklı misafir yeteneği üzerinden erişilebilir kalmamalı.
            FireAndForget(_guestVault.ClearAsync());
            return AuthWire.ParseAuthResponse(response.Body);
        }

        /// <summary>
        /// Oturum kurmayan kurtarma mutasyonu (şifremi unuttum/sıfırla): gövdesiz 200 kabul edilir, yalnız CSRF katmanı reddi yeniden gönderilir.
        /// </summary>
        private async Task RecoveryAsync(string path, JsonValue body, string operation, string rejectedReason, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested) throw new OpenPlayException(ErrorKind.Cancelled, null, 0, null, operation);
            var sent = false;
            var policy = MutationPolicy.Identity();
            policy.BeforeSend = () =>
            {
                if (cancellationToken.IsCancellationRequested) throw new OpenPlayException(ErrorKind.Cancelled, null, 0, null, operation);
                sent = true;
            };
            try
            {
                var spec = RequestSpec.Post(path, body, operation);
                spec.AcceptEmptyOk = true;
                using (var linked = Link(cancellationToken))
                {
                    await _pipeline.SendMutationAsync(spec, policy, linked.Token);
                }
            }
            catch (Exception error)
            {
                if (IsDisposed) throw Disposed(operation);
                var safe = Normalize(error);
                if (!sent) throw safe;
                if (rejectedReason != null && safe.Status == 403 && EndpointRejections.Has(safe) && !IsAccountBanned(safe))
                {
                    throw new OpenPlayException(ErrorKind.Http, 403, safe.Attempts, null, operation, null, null, rejectedReason);
                }
                if (IsTransportLoss(safe)) throw new OpenPlayException(ErrorKind.UnknownOutcome, safe.Status, safe.Attempts, null, operation, DeliveryState.Uncertain);
                throw safe;
            }
        }

        private string RequireAuthenticatedToken(string operation)
        {
            lock (_gate)
            {
                if (_state.Status != SessionStatus.Authenticated || _sessionToken == null) throw new OpenPlayException(ErrorKind.Auth, null, 0, null, operation);
                return _sessionToken;
            }
        }

        private void AssertSamePlayer(Guid playerId, string operation)
        {
            if (IsDisposed) throw Disposed(operation);
            lock (_gate)
            {
                if (_state.Status != SessionStatus.Authenticated || _state.PlayerId != playerId) throw ScopeChanged(operation);
            }
        }

        private void MarkReauthRequired(Guid playerId, bool sameSession, long generation)
        {
            lock (_gate)
            {
                if (IsDisposed || _state.Status != SessionStatus.Authenticated || _state.PlayerId != playerId) return;
                if (sameSession && _state.Generation != generation) return;
                _sessionToken = null;
            }
            SetState(Plain(SessionStatus.ReauthRequired));
        }

        /// <summary>Oyuncunun bütün oturumları sunucuda düştü (parola değişikliği): yerel belirteçler, CSRF çifti ve oturum silinir; kapsam üretimi artar.</summary>
        private SessionState EndAllSessions()
        {
            lock (_gate)
            {
                Interlocked.Increment(ref _authAttempt);
                Interlocked.Increment(ref _generation);
                _sessionToken = null;
            }
            _pipeline.Lane.Clear();
            FireAndForget(_refreshVault.ClearAsync());
            var state = Plain(SessionStatus.SignedOut);
            SetState(state);
            return state;
        }

        private static OpenPlayException BadInput(string operation) => new OpenPlayException(ErrorKind.Contract, null, 0, "input_invalid", operation);

        private static bool NoControl(string text)
        {
            for (var i = 0; i < text.Length; i++)
            {
                if (text[i] < 0x20 || text[i] == 0x7f) return false;
            }
            return true;
        }

        private static string ReadEmail(string value, string operation)
        {
            if (value == null || value.Length < 3 || value.Length > 320 || !NoControl(value)) throw BadInput(operation);
            return value;
        }

        private static string ReadPassword(SecretText value, string operation)
        {
            var text = value == null ? null : value.Reveal();
            if (text == null || text.Length < 1 || text.Length > 1024 || !NoControl(text)) throw BadInput(operation);
            return text;
        }

        private static string ReadDisplayName(string value, string operation)
        {
            if (value == null || value.Length < 1 || value.Length > 256 || !NoControl(value)) throw BadInput(operation);
            return value;
        }

        private static string ReadLinkToken(SecretText value, string operation)
        {
            var text = value == null ? null : value.Reveal();
            if (text == null || text.Length < 1 || text.Length > 512) throw BadInput(operation);
            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                var ok = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_' || c == '-';
                if (!ok) throw BadInput(operation);
            }
            return text;
        }

        private static OpenPlayException WithOperation(OpenPlayException error, string operation)
        {
            return new OpenPlayException(error.Kind, error.Status, error.Attempts, error.Code, operation, error.DeliveryState, error.Reference, error.Reason);
        }

        private Task<HttpResult> SendOnceAsync(RequestSpec spec, bool mutation, MutationPolicy policy, CancellationToken ct)
        {
            return mutation ? _pipeline.SendMutationAsync(spec, policy, ct) : _pipeline.SendAsync(spec, ct);
        }

        private Task<SessionState> StartRefresh(SessionStatus working, bool restoreMode, CancellationToken cancellationToken)
        {
            AssertAlive();
            TaskCompletionSource<SessionState> source;
            long owner;
            long attempt;
            lock (_gate)
            {
                if (_refreshFlight != null) return _refreshFlight;
                owner = Interlocked.Read(ref _generation);
                attempt = Interlocked.Increment(ref _authAttempt);
                source = new TaskCompletionSource<SessionState>(TaskCreationOptions.RunContinuationsAsynchronously);
                _refreshFlight = source.Task;
            }
            _ = RunRefreshAsync(source, working, restoreMode, owner, attempt, cancellationToken);
            return source.Task;
        }

        private async Task RunRefreshAsync(TaskCompletionSource<SessionState> source, SessionStatus working, bool restoreMode, long owner, long attempt, CancellationToken cancellationToken)
        {
            SessionState result = null;
            Exception failure = null;
            try
            {
                result = await RefreshOnceAsync(working, restoreMode, owner, attempt, cancellationToken);
            }
            catch (Exception error)
            {
                failure = error;
            }
            lock (_gate)
            {
                if (ReferenceEquals(_refreshFlight, source.Task)) _refreshFlight = null;
            }
            if (failure != null) source.TrySetException(failure);
            else source.TrySetResult(result);
        }

        private async Task<SessionState> RefreshOnceAsync(SessionStatus working, bool restoreMode, long owner, long attempt, CancellationToken cancellationToken)
        {
            var operation = restoreMode ? OpRestore : OpRefresh;
            SetState(Plain(working));
            try
            {
                using (var linked = Link(cancellationToken))
                {
                    var stored = await _refreshVault.GetAsync(linked.Token);
                    if (stored == null) throw new OpenPlayException(ErrorKind.Auth, null, 0, "refresh_token_missing", operation);
                    var spec = RequestSpec.Post(AuthWire.RefreshPath, AuthWire.RefreshBody(_codec, stored), operation);
                    var response = await _pipeline.SendMutationAsync(spec, MutationPolicy.Identity(), linked.Token);
                    var tokens = AuthWire.ParseAuthResponse(response.Body);
                    Fence(owner, attempt);
                    // Dönen yeni belirteç HEMEN saklanır (eskisi sunucuda tüketildi); sonraki adım hata verse bile kaybolmaz.
                    await ApplyTokensAsync(tokens);
                    var session = await ReadSessionAsync(tokens.SessionToken, linked.Token);
                    Fence(owner, attempt);
                    if (session == null) throw new OpenPlayException(ErrorKind.Auth, null, 0, null, operation);
                    return Establish(session);
                }
            }
            catch (Exception error)
            {
                if (IsDisposed) throw Disposed(operation);
                if (Interlocked.Read(ref _generation) != owner || Interlocked.Read(ref _authAttempt) != attempt) throw ScopeChanged(operation);
                var safe = Normalize(error);
                if (IsAccountBanned(safe))
                {
                    await EnterBannedAsync();
                    throw safe;
                }
                if (IsDefiniteRefreshRejection(safe))
                {
                    // Reddedilen belirteç ölüdür: saklı kopya bir daha sunulmasın.
                    lock (_gate) _sessionToken = null;
                    await _refreshVault.ClearAsync();
                }
                if (restoreMode && IsAuthStatus(safe))
                {
                    lock (_gate) _sessionToken = null;
                    SetState(Plain(SessionStatus.SignedOut));
                    return State;
                }
                SetState(Plain(SessionStatus.ReauthRequired));
                if (restoreMode) throw safe;
                throw safe.Kind == ErrorKind.Auth ? safe : new OpenPlayException(ErrorKind.Auth, safe.Status, safe.Attempts, null, operation);
            }
        }

        private async Task<AuthTokens> PostGuestAsync((string Value, bool Stored) acquired, long owner, long attempt, MutationPolicy policy, CancellationToken ct)
        {
            async Task<AuthTokens> Send(string secret)
            {
                var spec = RequestSpec.Post(AuthWire.GuestPath, AuthWire.GuestBody(_codec, secret), OpGuest);
                var response = await _pipeline.SendMutationAsync(spec, policy, ct);
                return AuthWire.ParseAuthResponse(response.Body);
            }

            try
            {
                return await Send(acquired.Value);
            }
            catch (OpenPlayException error) when (acquired.Stored && IsEndpointGuestRejection(error))
            {
                // Saklı sır süresi dolmuş/emekli: bir kez döndürülür (karşılaştır-ve-değiştir; başka çağrı döndürdüyse onun değeri).
                Fence(owner, attempt);
                var fresh = await _guestVault.CompareAndRotateAsync(acquired.Value, () => GuestBootstrap.Generate(_random), ct);
                Fence(owner, attempt);
                return await Send(fresh);
            }
        }

        /// <summary>
        /// Kimlik kuran bir mutasyonu (misafir, e-posta) çalıştırır, belirteçleri uygular, oturumu okur ve kurar; TS <c>#authenticateWithMutation</c> portu.
        /// </summary>
        /// <param name="operation">Hata etiketi.</param>
        /// <param name="send">Mutasyonu gönderen ve belirteçleri döndüren işlev (verilen politikayı mutasyona iletir).</param>
        /// <param name="mode">Başarısızlık davranışı.</param>
        /// <param name="cancellationToken">İptal.</param>
        /// <returns>Kurulan oturumun durumu.</returns>
        private async Task<SessionState> AuthenticateAsync(
            string operation,
            Func<MutationPolicy, long, long, CancellationToken, Task<AuthTokens>> send,
            AuthMode mode,
            CancellationToken cancellationToken)
        {
            long owner;
            long attempt;
            SessionState previous;
            lock (_gate)
            {
                owner = Interlocked.Read(ref _generation);
                attempt = Interlocked.Increment(ref _authAttempt);
                var before = _state;
                // Uçuştaki bir akışın geçici durumu dönülecek yer değildir: bu çağrı o akışı çitledi, onu kimse sonlandırmaz.
                previous = before.Status == SessionStatus.Authenticating || before.Status == SessionStatus.Refreshing || before.Status == SessionStatus.SigningOut
                    ? Plain(SessionStatus.ReauthRequired)
                    : before;
            }
            var sent = false;
            var policy = MutationPolicy.Identity();
            policy.BeforeAttempt = () => { sent = false; };
            policy.BeforeSend = () =>
            {
                // Zaten iptal edilmiş çağrı ağa çıkmaz: hiçbir şey gönderilmedi, belirsizlik yok.
                if (cancellationToken.IsCancellationRequested) throw new OpenPlayException(ErrorKind.Cancelled, null, 0, null, operation);
                sent = true;
            };
            SetState(Plain(SessionStatus.Authenticating));
            try
            {
                using (var linked = Link(cancellationToken))
                {
                    var tokens = await send(policy, owner, attempt, linked.Token);
                    Fence(owner, attempt);
                    await ApplyTokensAsync(tokens);
                    var session = await ReadSessionAsync(tokens.SessionToken, linked.Token);
                    Fence(owner, attempt);
                    if (session == null) throw new OpenPlayException(ErrorKind.Auth, null, 0, null, operation);
                    return Establish(session);
                }
            }
            catch (Exception error)
            {
                if (IsDisposed) throw Disposed(operation);
                if (Interlocked.Read(ref _generation) != owner || Interlocked.Read(ref _authAttempt) != attempt) throw ScopeChanged(operation);
                var safe = Normalize(error);
                if (IsAccountBanned(safe))
                {
                    await EnterBannedAsync();
                    throw safe;
                }
                if (!sent)
                {
                    SetState(previous);
                    throw safe;
                }
                if (IsTransportLoss(safe) || (mode.KeepSessionOnRejection && IsServerFault(safe)))
                {
                    // Kimlik uygulanmış olabilir (yanıt kaybı ya da işlemden sonra 5xx): kör tekrar YOK. Elde oturum belirteci varsa (terfi) bir kez yoklanır.
                    SessionWire probed = null;
                    string held;
                    lock (_gate) held = _sessionToken;
                    if (mode.Probe && held != null)
                    {
                        try
                        {
                            using (var probe = Link(cancellationToken))
                            {
                                probed = await ReadSessionAsync(held, probe.Token);
                            }
                        }
                        catch (Exception) { /* yanıt kaybı belirsiz kalır */ }
                        if (IsDisposed) throw Disposed(operation);
                        if (Interlocked.Read(ref _generation) != owner || Interlocked.Read(ref _authAttempt) != attempt) throw ScopeChanged(operation);
                    }
                    if (probed != null && (!mode.RegisteredOnly || probed.IsGuest == false)) return Establish(probed);
                    if (probed != null)
                    {
                        Establish(probed);
                    }
                    else
                    {
                        lock (_gate) _sessionToken = null;
                        SetState(Plain(SessionStatus.ReauthRequired));
                    }
                    throw new OpenPlayException(ErrorKind.UnknownOutcome, safe.Status, safe.Attempts, null, operation, DeliveryState.Uncertain);
                }
                // Yalnız 4xx kesin retir: sunucuda hiçbir şey değişmediğini kanıtlar (5xx yukarıdaki yoklama dalındaydı).
                if (mode.KeepSessionOnRejection && safe.Kind == ErrorKind.Http)
                {
                    SetState(previous);
                    throw safe;
                }
                lock (_gate) _sessionToken = null;
                SetState(safe.Kind == ErrorKind.Auth ? Plain(SessionStatus.SignedOut) : Plain(SessionStatus.ReauthRequired));
                throw safe;
            }
        }

        private async Task<SessionWire> ReadSessionAsync(string bearer, CancellationToken ct)
        {
            try
            {
                var spec = RequestSpec.Get(AuthWire.SessionPath, OpReadSession);
                spec.BearerToken = bearer;
                var response = await _pipeline.SendAsync(spec, ct);
                return AuthWire.ParseSession(response.Body, _options.EnvironmentId);
            }
            catch (OpenPlayException error) when (IsAuthStatus(error))
            {
                return null;
            }
        }

        private async Task ApplyTokensAsync(AuthTokens tokens)
        {
            lock (_gate) _sessionToken = tokens.SessionToken;
            await _refreshVault.SetAsync(tokens.RefreshToken);
        }

        private async Task ClearLocalAsync(bool clearGuestSecret)
        {
            lock (_gate) _sessionToken = null;
            _pipeline.Lane.Clear();
            await _refreshVault.ClearAsync();
            if (clearGuestSecret) await _guestVault.ClearAsync();
        }

        private async Task EnterBannedAsync()
        {
            lock (_gate) _sessionToken = null;
            _pipeline.Lane.Clear();
            // Banlı oyuncunun yenileme belirteci işe yaramaz; misafir sırrı KORUNUR (silmek ban'ın dolanılmasına izin verir).
            await _refreshVault.ClearAsync();
            SetState(Plain(SessionStatus.Banned));
        }

        private void MarkReauthRequired()
        {
            lock (_gate)
            {
                if (_state.Status != SessionStatus.Authenticated) return;
                _sessionToken = null;
            }
            SetState(Plain(SessionStatus.ReauthRequired));
        }

        private SessionState Establish(SessionWire session)
        {
            // Kayıtlı (misafir olmayan) kimlik, saklı misafir yeteneği üzerinden erişilebilir kalmamalı (SPEC-0159 K8g).
            if (session.IsGuest == false) FireAndForget(_guestVault.ClearAsync());
            SessionState state;
            lock (_gate)
            {
                var generation = Interlocked.Increment(ref _generation);
                // Atlanmış ya da bozuk profil alanı aynı oyuncunun son geçerli değerini korur.
                var known = _profile != null && _profile.PlayerId == session.PlayerId ? _profile : null;
                var displayName = session.DisplayName ?? (known != null ? known.DisplayName : null);
                var emailKnown = session.EmailKnown || (known != null && known.EmailKnown);
                var email = session.EmailKnown ? session.Email : (known != null ? known.Email : null);
                _profile = new SessionProfile(session.PlayerId, displayName, emailKnown, email);
                state = new SessionState(SessionStatus.Authenticated, _options.EnvironmentId, generation, session.PlayerId, session.SessionId, session.IsGuest, displayName, email);
            }
            SetState(state);
            return state;
        }

        private SessionState Plain(SessionStatus status)
        {
            return new SessionState(status, _options.EnvironmentId, Interlocked.Read(ref _generation));
        }

        private void SetState(SessionState state)
        {
            lock (_gate)
            {
                _state = state;
                // Oturumu kapalı, banlı ya da kapatılmış istemci profili unutur; sonraki oturum e-postayı diriltmez.
                if (state.Status == SessionStatus.SignedOut || state.Status == SessionStatus.Banned || state.Status == SessionStatus.Disposed) _profile = null;
            }
            Raise(state);
        }

        private void Raise(SessionState state)
        {
            var handler = StateChanged;
            if (handler == null) return;
            foreach (var listener in handler.GetInvocationList())
            {
                var target = (Action<SessionState>)listener;
                if (_events != null) _events.Post(_ => Invoke(target, state), null);
                else Invoke(target, state);
            }
        }

        private static void Invoke(Action<SessionState> listener, SessionState state)
        {
            try { listener(state); }
            catch (Exception) { /* bir arayüz dinleyicisi oturum sahibini öldüremez */ }
        }

        private static void FireAndForget(Task task)
        {
            task.ContinueWith(t => { var ignored = t.Exception; }, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously);
        }

        private CancellationTokenSource Link(CancellationToken cancellationToken)
        {
            return CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _disposeSource.Token);
        }

        private bool IsDisposed => Volatile.Read(ref _disposed) == 1;

        private void AssertAlive()
        {
            if (IsDisposed) throw Disposed(null);
        }

        private void Fence(long owner, long attempt)
        {
            if (IsDisposed) throw Disposed(null);
            if (Interlocked.Read(ref _generation) != owner || Interlocked.Read(ref _authAttempt) != attempt) throw ScopeChanged(null);
        }

        private static OpenPlayException Disposed(string operation) => new OpenPlayException(ErrorKind.Disposed, null, 0, null, operation);

        private static OpenPlayException ScopeChanged(string operation) => new OpenPlayException(ErrorKind.ScopeChanged, null, 0, null, operation);

        private static OpenPlayException Normalize(Exception error)
        {
            if (error is OpenPlayException typed) return typed;
            if (error is OperationCanceledException) return new OpenPlayException(ErrorKind.Cancelled);
            return new OpenPlayException(ErrorKind.Contract);
        }

        private OpenPlayException Translate(Exception error, string operation)
        {
            if (IsDisposed) return Disposed(operation);
            return Normalize(error);
        }

        /// <summary>Durum <see cref="SessionStatus.ReauthRequired"/> olmadan, yalnız çitleri ve eşlemeyi uygulayıp atılacak hatayı üretir (geri yükleme doğrulama yolu).</summary>
        private async Task<OpenPlayException> FailPlainAsync(Exception error, long owner, long attempt, string operation)
        {
            if (IsDisposed) return Disposed(operation);
            if (Interlocked.Read(ref _generation) != owner || Interlocked.Read(ref _authAttempt) != attempt) return ScopeChanged(operation);
            var safe = Normalize(error);
            if (IsAccountBanned(safe))
            {
                await EnterBannedAsync();
                return safe;
            }
            SetState(Plain(SessionStatus.ReauthRequired));
            return safe;
        }

        private static bool IsAuthStatus(OpenPlayException error)
        {
            return error.Kind == ErrorKind.Auth && (error.Status == 401 || error.Status == 403);
        }

        private static bool IsAccountBanned(OpenPlayException error)
        {
            return error.Kind == ErrorKind.Auth && error.Code == CsrfLane.AccountBannedCode;
        }

        private static bool IsEndpointGuestRejection(OpenPlayException error)
        {
            return error.Kind == ErrorKind.Auth && error.Status == 403 && EndpointRejections.Has(error) && !IsAccountBanned(error);
        }

        private static bool IsDefiniteRefreshRejection(OpenPlayException error)
        {
            return error.Kind == ErrorKind.Auth && !IsAccountBanned(error) && (error.Status == 401 || (error.Status == 403 && EndpointRejections.Has(error)));
        }

        private static bool IsTransportLoss(OpenPlayException error)
        {
            return error.Kind == ErrorKind.Network || error.Kind == ErrorKind.Timeout || error.Kind == ErrorKind.Cancelled;
        }

        private static bool IsServerFault(OpenPlayException error)
        {
            return error.Kind == ErrorKind.Http && error.Status.HasValue && error.Status.Value >= 500;
        }

        private sealed class SessionProfile
        {
            internal SessionProfile(Guid playerId, string displayName, bool emailKnown, string email)
            {
                PlayerId = playerId;
                DisplayName = displayName;
                EmailKnown = emailKnown;
                Email = email;
            }

            internal Guid PlayerId { get; }

            internal string DisplayName { get; }

            internal bool EmailKnown { get; }

            internal string Email { get; }
        }

        /// <summary>Kimlik akışının başarısızlık davranışı (TS <c>mode</c> parametresi).</summary>
        private sealed class AuthMode
        {
            internal static readonly AuthMode Plain = new AuthMode(false, false, false);

            internal AuthMode(bool registeredOnly, bool keepSessionOnRejection, bool probe)
            {
                RegisteredOnly = registeredOnly;
                KeepSessionOnRejection = keepSessionOnRejection;
                Probe = probe;
            }

            /// <summary>Yoklama sonucu ancak misafir olmayan bir oturumsa "uygulandı" sayılır (misafir terfisi).</summary>
            internal bool RegisteredOnly { get; }

            /// <summary>Kesin 4xx retinde (ve yoklanmış 5xx'te) açık oturum korunur.</summary>
            internal bool KeepSessionOnRejection { get; }

            /// <summary>Yanıt kaybında elde oturum belirteci varsa bir kez yoklanır.</summary>
            internal bool Probe { get; }
        }
    }
}
