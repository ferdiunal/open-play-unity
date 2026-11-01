using System;
using System.Collections.Generic;

namespace OpenPlay.Realtime
{
    /// <summary>
    /// Girdi (<c>Input</c>) onayının sonucu (Rust <c>RealtimeAckStatus</c>; SPEC-0198 P29).
    ///
    /// <para><b>Neden yazıldı:</b> sunucunun <c>Ack.status</c> dizgesi enum'dur (AGENTS §11); tel dizgesi yalnız <see cref="FrameEnums"/> kanalından geçer,
    /// bilinmeyen değer sessizce geçilmez (<see cref="ErrorKind.Contract"/>).</para>
    /// </summary>
    public enum RealtimeAckStatus
    {
        /// <summary>Girdi yetkili durumu ilerletti.</summary>
        Applied,

        /// <summary>Aynı sıra ve parmak izi daha önce uygulanmıştı.</summary>
        Replayed,

        /// <summary>Sıra, yazarın mevcut durumundan eski.</summary>
        Stale,

        /// <summary>Aynı sıra farklı parmak iziyle geldi.</summary>
        Mismatch,

        /// <summary>İstemci yeni, yetkili bir anlık görüntü almalı.</summary>
        ResyncRequired,
    }

    /// <summary>
    /// Sunucunun tel üzerinde bildirdiği hata kodu (Rust <c>RealtimeErrorCode</c>; SPEC-0198 P29).
    ///
    /// <para><b>Neden yazıldı:</b> hata <c>Error</c> çerçevesinde makine kodu olarak gelir; uygulama ve bağlantı yaşam döngüsü bu enum ile karar verir.</para>
    /// </summary>
    public enum RealtimeErrorCode
    {
        /// <summary>Çerçeve bağlantının mevcut evresinde geçerli değildi.</summary>
        UnexpectedFrame,

        /// <summary>Protokol ana sürümü desteklenmiyor.</summary>
        UnsupportedProtocol,

        /// <summary>JSON ya da kayıtlı plugin yükü geçersizdi.</summary>
        InvalidPayload,

        /// <summary>Kimlik doğrulama başarısız, süresi dolmuş, zaman aşımına uğramış ya da geri alınmış.</summary>
        AuthenticationFailed,

        /// <summary>Hedef/modül/eylem yetkili değil.</summary>
        PermissionDenied,

        /// <summary>Çerçeve ya da gövde bütçesi aşıldı.</summary>
        PayloadTooLarge,

        /// <summary>Hız ya da kapasite bütçesi tükendi.</summary>
        CapacityExceeded,

        /// <summary>Bağımlılık kullanılamıyor; yeniden deneme yetkiyi aşmaz.</summary>
        Unavailable,

        /// <summary>Opak imleç yok, süresi dolmuş, uyumsuz, boşluklu ya da tekrar bütçesini aşmış.</summary>
        ResyncRequired,
    }

    /// <summary>Sunucu çerçevesinin türü (Rust <c>ServerRealtimeFrame</c> etiketi).</summary>
    internal enum ServerFrameKind
    {
        Ready,
        Joined,
        Left,
        CommandResult,
        Ack,
        Snapshot,
        DurableRecovery,
        DurableEvent,
        Pong,
        Error,
    }

    /// <summary>İstemci çerçevesinin türü (Rust <c>ClientRealtimeFrame</c> etiketi; <c>Command</c> S2b'dir).</summary>
    internal enum ClientFrameKind
    {
        Authenticate,
        Join,
        Leave,
        Input,
        Ping,
    }

    /// <summary>
    /// Realtime çerçeve enum'ları için TEK dönüştürücü kanal: enum ↔ tel dizgesi (SPEC-0198 P29, spec §7 invariant 8, AGENTS §11).
    ///
    /// <para><b>Neden yazıldı:</b> elle <c>switch</c> dizgesi yazmak yasaktır; dönüşüm burada, her enum için kapsamlı <c>switch</c> ile tanımlıdır
    /// (yeni varyant eklenince derleme/sınama kırılır). Okuma yönü büyük/küçük harf DUYARLIdır ve bilinmeyen dizge <c>false</c> döner.</para>
    /// </summary>
    internal static class FrameEnums
    {
        internal static string ToWire(RealtimeAckStatus value)
        {
            switch (value)
            {
                case RealtimeAckStatus.Applied: return "Applied";
                case RealtimeAckStatus.Replayed: return "Replayed";
                case RealtimeAckStatus.Stale: return "Stale";
                case RealtimeAckStatus.Mismatch: return "Mismatch";
                case RealtimeAckStatus.ResyncRequired: return "ResyncRequired";
                default: throw Unknown("ack_status");
            }
        }

        internal static string ToWire(RealtimeErrorCode value)
        {
            switch (value)
            {
                case RealtimeErrorCode.UnexpectedFrame: return "UnexpectedFrame";
                case RealtimeErrorCode.UnsupportedProtocol: return "UnsupportedProtocol";
                case RealtimeErrorCode.InvalidPayload: return "InvalidPayload";
                case RealtimeErrorCode.AuthenticationFailed: return "AuthenticationFailed";
                case RealtimeErrorCode.PermissionDenied: return "PermissionDenied";
                case RealtimeErrorCode.PayloadTooLarge: return "PayloadTooLarge";
                case RealtimeErrorCode.CapacityExceeded: return "CapacityExceeded";
                case RealtimeErrorCode.Unavailable: return "Unavailable";
                case RealtimeErrorCode.ResyncRequired: return "ResyncRequired";
                default: throw Unknown("error_code");
            }
        }

        internal static string ToWire(ServerFrameKind value)
        {
            switch (value)
            {
                case ServerFrameKind.Ready: return "Ready";
                case ServerFrameKind.Joined: return "Joined";
                case ServerFrameKind.Left: return "Left";
                case ServerFrameKind.CommandResult: return "CommandResult";
                case ServerFrameKind.Ack: return "Ack";
                case ServerFrameKind.Snapshot: return "Snapshot";
                case ServerFrameKind.DurableRecovery: return "DurableRecovery";
                case ServerFrameKind.DurableEvent: return "DurableEvent";
                case ServerFrameKind.Pong: return "Pong";
                case ServerFrameKind.Error: return "Error";
                default: throw Unknown("server_frame_kind");
            }
        }

        internal static string ToWire(ClientFrameKind value)
        {
            switch (value)
            {
                case ClientFrameKind.Authenticate: return "Authenticate";
                case ClientFrameKind.Join: return "Join";
                case ClientFrameKind.Leave: return "Leave";
                case ClientFrameKind.Input: return "Input";
                case ClientFrameKind.Ping: return "Ping";
                default: throw Unknown("client_frame_kind");
            }
        }

        internal static string ToWire(RealtimeTargetKind value)
        {
            switch (value)
            {
                case RealtimeTargetKind.PlayerSelf: return "PlayerSelf";
                case RealtimeTargetKind.Room: return "Room";
                case RealtimeTargetKind.Scene: return "Scene";
                case RealtimeTargetKind.InterestSet: return "InterestSet";
                default: throw Unknown("target_kind");
            }
        }

        internal static bool TryParse(string wire, out RealtimeAckStatus value) => Find(wire, ToWire, out value);

        internal static bool TryParse(string wire, out RealtimeErrorCode value) => Find(wire, ToWire, out value);

        internal static bool TryParse(string wire, out ServerFrameKind value) => Find(wire, ToWire, out value);

        internal static bool TryParse(string wire, out ClientFrameKind value) => Find(wire, ToWire, out value);

        internal static bool TryParse(string wire, out RealtimeTargetKind value) => Find(wire, ToWire, out value);

        private static bool Find<T>(string wire, Func<T, string> toWire, out T value)
            where T : struct, Enum
        {
            if (wire != null)
            {
                foreach (var candidate in (T[])Enum.GetValues(typeof(T)))
                {
                    if (string.Equals(toWire(candidate), wire, StringComparison.Ordinal))
                    {
                        value = candidate;
                        return true;
                    }
                }
            }
            value = default;
            return false;
        }

        private static OpenPlayException Unknown(string what)
        {
            return new OpenPlayException(ErrorKind.Contract, null, 0, "realtime_enum_unknown_" + what, "realtime.frame");
        }
    }
}
