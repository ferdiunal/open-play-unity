using System;
using System.Collections.Generic;
using OpenPlay.Json;

namespace OpenPlay.Realtime
{
    /// <summary>
    /// Çözülmüş bir sunucu çerçevesinin taban türü (SPEC-0198 P29).
    ///
    /// <para><b>Neden yazıldı:</b> <see cref="FrameCodec.DecodeServerFrame"/> çıktısı kapalı bir birleşimdir; her alt tür Rust
    /// <c>ServerRealtimeFrame</c> varyantının birebir alan kümesini taşır (<c>deny_unknown_fields</c>). Sayaçlar <c>long</c>'tur (dizgeden kayıpsız okunur);
    /// <see cref="JsonValue"/> yükler kopyalanmadan tutulur. <c>CommandResult</c>, <c>DurableRecovery</c> ve <c>DurableEvent</c> geçerli çözülür ama bu kesimde
    /// eylemsizdir (davranış S2b/TD-863).</para>
    /// </summary>
    internal abstract class ServerFrame
    {
        private protected ServerFrame(ServerFrameKind kind)
        {
            Kind = kind;
        }

        /// <summary>Çerçeve türü.</summary>
        internal ServerFrameKind Kind { get; }
    }

    /// <summary>Kimlik doğrulama tamam (<c>Ready</c>).</summary>
    internal sealed class ReadyFrame : ServerFrame
    {
        internal ReadyFrame(int protocolVersion, Guid connectionId, Guid playerId, long sessionEpoch, long authorityGeneration)
            : base(ServerFrameKind.Ready)
        {
            ProtocolVersion = protocolVersion;
            ConnectionId = connectionId;
            PlayerId = playerId;
            SessionEpoch = sessionEpoch;
            AuthorityGeneration = authorityGeneration;
        }

        internal int ProtocolVersion { get; }

        internal Guid ConnectionId { get; }

        internal Guid PlayerId { get; }

        internal long SessionEpoch { get; }

        internal long AuthorityGeneration { get; }
    }

    /// <summary>Abonelik yetkilendirildi (<c>Joined</c>).</summary>
    internal sealed class JoinedFrame : ServerFrame
    {
        internal JoinedFrame(Guid requestId, Guid subscriptionId, RealtimeTarget target)
            : base(ServerFrameKind.Joined)
        {
            RequestId = requestId;
            SubscriptionId = subscriptionId;
            Target = target;
        }

        internal Guid RequestId { get; }

        internal Guid SubscriptionId { get; }

        internal RealtimeTarget Target { get; }
    }

    /// <summary>Abonelik bırakıldı (<c>Left</c>).</summary>
    internal sealed class LeftFrame : ServerFrame
    {
        internal LeftFrame(Guid requestId, Guid subscriptionId)
            : base(ServerFrameKind.Left)
        {
            RequestId = requestId;
            SubscriptionId = subscriptionId;
        }

        internal Guid RequestId { get; }

        internal Guid SubscriptionId { get; }
    }

    /// <summary>Dayanıklı komut sonucu (<c>CommandResult</c>; bu kesimde eylemsiz).</summary>
    internal sealed class CommandResultFrame : ServerFrame
    {
        internal CommandResultFrame(Guid requestId, string messageType, long schemaVersion, JsonValue payload)
            : base(ServerFrameKind.CommandResult)
        {
            RequestId = requestId;
            MessageType = messageType;
            SchemaVersion = schemaVersion;
            Payload = payload;
        }

        internal Guid RequestId { get; }

        internal string MessageType { get; }

        internal long SchemaVersion { get; }

        internal JsonValue Payload { get; }
    }

    /// <summary>Girdi onayı (<c>Ack</c>).</summary>
    internal sealed class AckFrame : ServerFrame
    {
        internal AckFrame(Guid requestId, long inputSeq, RealtimeAckStatus status, long? revision)
            : base(ServerFrameKind.Ack)
        {
            RequestId = requestId;
            InputSeq = inputSeq;
            Status = status;
            Revision = revision;
        }

        internal Guid RequestId { get; }

        internal long InputSeq { get; }

        internal RealtimeAckStatus Status { get; }

        /// <summary>Yeni durum revizyonu; yok ya da <c>null</c> ise <c>null</c> (protokolde "yok").</summary>
        internal long? Revision { get; }
    }

    /// <summary>Alıcıya güvenli geçici durum izdüşümü (<c>Snapshot</c>).</summary>
    internal sealed class SnapshotFrame : ServerFrame
    {
        internal SnapshotFrame(Guid subscriptionId, Guid resourceId, string messageType, long schemaVersion, long streamEpoch, long revision, JsonValue payload)
            : base(ServerFrameKind.Snapshot)
        {
            SubscriptionId = subscriptionId;
            ResourceId = resourceId;
            MessageType = messageType;
            SchemaVersion = schemaVersion;
            StreamEpoch = streamEpoch;
            Revision = revision;
            Payload = payload;
        }

        internal Guid SubscriptionId { get; }

        internal Guid ResourceId { get; }

        internal string MessageType { get; }

        internal long SchemaVersion { get; }

        internal long StreamEpoch { get; }

        internal long Revision { get; }

        internal JsonValue Payload { get; }
    }

    /// <summary>Dayanıklı akış kurtarma bariyeri (<c>DurableRecovery</c>; bu kesimde eylemsiz).</summary>
    internal sealed class DurableRecoveryFrame : ServerFrame
    {
        internal DurableRecoveryFrame(Guid subscriptionId, Guid cursor, long barrierSequence, IReadOnlyList<Guid> coveredEventIds, JsonValue snapshot)
            : base(ServerFrameKind.DurableRecovery)
        {
            SubscriptionId = subscriptionId;
            Cursor = cursor;
            BarrierSequence = barrierSequence;
            CoveredEventIds = coveredEventIds;
            Snapshot = snapshot;
        }

        internal Guid SubscriptionId { get; }

        internal Guid Cursor { get; }

        internal long BarrierSequence { get; }

        internal IReadOnlyList<Guid> CoveredEventIds { get; }

        /// <summary>Taze anlık görüntü; imleçten devam ederken (alan yok ya da <c>null</c>) <c>default</c>.</summary>
        internal JsonValue Snapshot { get; }

        internal bool HasSnapshot => !Snapshot.IsDefault;
    }

    /// <summary>Sıralı dayanıklı olay (<c>DurableEvent</c>; bu kesimde eylemsiz).</summary>
    internal sealed class DurableEventFrame : ServerFrame
    {
        internal DurableEventFrame(Guid subscriptionId, string streamId, long sequence, Guid eventId, string messageType, long schemaVersion, Guid cursor, JsonValue payload)
            : base(ServerFrameKind.DurableEvent)
        {
            SubscriptionId = subscriptionId;
            StreamId = streamId;
            Sequence = sequence;
            EventId = eventId;
            MessageType = messageType;
            SchemaVersion = schemaVersion;
            Cursor = cursor;
            Payload = payload;
        }

        internal Guid SubscriptionId { get; }

        internal string StreamId { get; }

        internal long Sequence { get; }

        internal Guid EventId { get; }

        internal string MessageType { get; }

        internal long SchemaVersion { get; }

        internal Guid Cursor { get; }

        internal JsonValue Payload { get; }
    }

    /// <summary>Kalp atışı yanıtı (<c>Pong</c>).</summary>
    internal sealed class PongFrame : ServerFrame
    {
        internal PongFrame(string nonce)
            : base(ServerFrameKind.Pong)
        {
            Nonce = nonce;
        }

        /// <summary>Yankılanan nonce; yok ya da <c>null</c> ise <c>null</c>.</summary>
        internal string Nonce { get; }
    }

    /// <summary>Tipli, sır içermeyen hata (<c>Error</c>).</summary>
    internal sealed class ErrorFrame : ServerFrame
    {
        internal ErrorFrame(Guid? requestId, RealtimeErrorCode code, bool retryable)
            : base(ServerFrameKind.Error)
        {
            RequestId = requestId;
            Code = code;
            Retryable = retryable;
        }

        /// <summary>İlişkili istek; yok ya da <c>null</c> ise <c>null</c>.</summary>
        internal Guid? RequestId { get; }

        internal RealtimeErrorCode Code { get; }

        internal bool Retryable { get; }
    }
}
