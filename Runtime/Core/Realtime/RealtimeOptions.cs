using System;
using OpenPlay.Net;
using OpenPlay.Support;

namespace OpenPlay.Realtime
{
    /// <summary>
    /// Realtime istemcisinin ayarları.
    ///
    /// <para><b>Neden yazıldı:</b> yeniden bağlanma, kalp atışı, kimlik doğrulama zaman aşımı ve girdi penceresi sınırları tek yerde ve
    /// istemci kurulmadan ÖNCE doğrulanır; aralık dışı değer sessizce kırpılmaz, <see cref="ErrorKind.Configuration"/> olur
    /// (<see cref="OpenPlayOptions.Validate"/> çağırır). Varsayılanlar TS ile aynıdır.</para>
    /// </summary>
    public sealed class RealtimeOptions
    {
        /// <summary>Varsayılan yeniden bağlanma tabanı (ms).</summary>
        public const int DefaultReconnectBaseMs = 1000;

        /// <summary>Varsayılan en çok yeniden bağlanma denemesi.</summary>
        public const int DefaultMaxReconnectAttempts = 8;

        /// <summary>Varsayılan kalp atışı aralığı (ms).</summary>
        public const int DefaultHeartbeatMs = 15000;

        /// <summary>Varsayılan <c>Authenticate</c> zaman aşımı (ms).</summary>
        public const int DefaultAuthTimeoutMs = 5000;

        /// <summary>Varsayılan abonelik başına uçuştaki girdi sayısı.</summary>
        public const int DefaultMaxPendingInputs = 4;

        /// <summary>The largest accepted <see cref="MaxPendingInputs"/>: 1.6 s of inputs at 20 a second.</summary>
        public const int MaxPendingInputsLimit = 32;

        /// <summary>Yeniden bağlanma gecikmesinin üst sınırı (ms).</summary>
        public const int MaxReconnectDelayMs = 30000;

        /// <summary>Yeniden bağlanma ilk denemesinin tabanı (ms); 100..10000, varsayılan 1000.</summary>
        public int ReconnectBaseMs { get; set; } = DefaultReconnectBaseMs;

        /// <summary>En çok yeniden bağlanma denemesi; 0..20, varsayılan 8.</summary>
        public int MaxReconnectAttempts { get; set; } = DefaultMaxReconnectAttempts;

        /// <summary>Uygulama düzeyi <c>Ping</c> aralığı (ms); 10..60000, varsayılan 15000.</summary>
        public int HeartbeatMs { get; set; } = DefaultHeartbeatMs;

        /// <summary>Bilet alma ve <c>Authenticate</c> → <c>Ready</c> bekleme süresi (ms); 1..5000, varsayılan 5000.</summary>
        public int AuthTimeoutMs { get; set; } = DefaultAuthTimeoutMs;

        /// <summary>Abonelik başına eşzamanlı uçuştaki sıkı girdi sayısı; 1..32, varsayılan 4. Geniş pencere kısa kesintide girdi göndermeyi sürdürür.</summary>
        public int MaxPendingInputs { get; set; } = DefaultMaxPendingInputs;

        /// <summary>Soket koptuğunda kendiliğinden yeniden bağlanılsın mı (varsayılan <c>true</c>).</summary>
        public bool AutoReconnect { get; set; } = true;

        /// <summary>
        /// Sunucunun AFK kesmesinde (4100 <c>idle_timeout</c>) çağrılır; verilirse istemci <see cref="RealtimeConnectionState.IdleClosed"/>'ta bekler
        /// ve kendiliğinden yeniden bağlanmaz (oyun "Devam et" ile <see cref="RealtimeClient.ConnectAsync"/> çağırır); verilmezse kopma sıradan sayılır.
        /// Geri çağrı <see cref="OpenPlayOptions.EventContext"/> üzerinde çalışır.
        /// </summary>
        public Action<RealtimeCloseInfo> OnIdleClose { get; set; }

        /// <summary>
        /// Puts a bad line on top of the real connection, for tests. Only in the editor and in development builds: a release build refuses it
        /// (<c>simulate_link_in_release</c>). <c>null</c> (the default) changes nothing.
        /// </summary>
        public LinkSimulation SimulateLink { get; set; }

        /// <summary>Ayarları doğrular.</summary>
        /// <exception cref="OpenPlayException">
        /// <see cref="ErrorKind.Configuration"/>; <see cref="OpenPlayException.Code"/>: <c>realtime_reconnect_base_out_of_range</c>,
        /// <c>realtime_max_reconnect_attempts_out_of_range</c>, <c>realtime_heartbeat_out_of_range</c>, <c>realtime_auth_timeout_out_of_range</c>,
        /// <c>realtime_max_pending_inputs_out_of_range</c>.
        /// </exception>
        public void Validate()
        {
            if (ReconnectBaseMs < 100 || ReconnectBaseMs > 10000) throw Guard.ConfigurationError("realtime_reconnect_base_out_of_range");
            if (MaxReconnectAttempts < 0 || MaxReconnectAttempts > 20) throw Guard.ConfigurationError("realtime_max_reconnect_attempts_out_of_range");
            if (HeartbeatMs < 10 || HeartbeatMs > 60000) throw Guard.ConfigurationError("realtime_heartbeat_out_of_range");
            if (AuthTimeoutMs < 1 || AuthTimeoutMs > 5000) throw Guard.ConfigurationError("realtime_auth_timeout_out_of_range");
            if (MaxPendingInputs < 1 || MaxPendingInputs > MaxPendingInputsLimit) throw Guard.ConfigurationError("realtime_max_pending_inputs_out_of_range");
            if (SimulateLink != null) SimulateLink.Validate(LinkSimulation.Available);
        }
    }
}
