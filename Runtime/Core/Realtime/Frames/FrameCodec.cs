using System;
using System.Collections.Generic;
using System.Text;
using OpenPlay.Json;
using OpenPlay.Plugins;

namespace OpenPlay.Realtime
{
    /// <summary>
    /// Realtime çerçeve kodlayıcısı/çözücüsü: 5 istemci çerçevesi kodlanır, sunucu çerçevelerinin 10'u çözülür (SPEC-0198 P29, DESIGN §12.84;
    /// Rust <c>ClientRealtimeFrame</c>/<c>ServerRealtimeFrame</c> ve TS <c>realtime.ts</c> portu).
    ///
    /// <para><b>Neden yazıldı:</b> tel biçimi tek yerde, JSON dikişi (<see cref="IJsonCodec"/>) üstünden durur; <c>RealtimeClient</c> yalnız türlenmiş
    /// çerçeve görür. <b>Kanonik istemci kodlaması:</b> kompakt JSON, <c>type</c> ilk, alanlar Rust bildirim sırasında, isteğe bağlı alan <c>null</c> ise
    /// YAZILMAZ; sayaçlar (<c>sessionEpoch</c>, <c>inputSeq</c>) kanonik ondalık DİZGE (<see cref="WireInt"/>). Boyut sınırları gönderimden ÖNCE
    /// uygulanır: kimlik doğrulama çerçevesi ≤ 4 KiB, diğer istemci çerçeveleri ≤ 16 KiB (aşım <see cref="ErrorKind.Contract"/>).</para>
    /// <para><b>Çözme kuralları (<c>deny_unknown_fields</c>):</b> sunucu çerçevesi ≤ 256 KiB; bozuk JSON, nesne olmayan kök, eksik/bilinmeyen <c>type</c> protokol
    /// hatasıdır (<see cref="ErrorKind.Realtime"/>); alan düzeyi her sorun (bilinmeyen/eksik alan, yanlış tür, kanonik olmayan sayaç, bilinmeyen enum değeri,
    /// bozuk UUID) <see cref="ErrorKind.Contract"/>'tır. Zorunlu sayaç <c>null</c> olamaz; isteğe bağlı alanlar (<c>Ack.revision</c>, <c>Pong.nonce</c>,
    /// <c>Error.requestId</c>, <c>DurableRecovery.snapshot</c>) yok ya da <c>null</c> = "yok" kabul edilir (TS ile aynı).</para>
    /// </summary>
    internal sealed class FrameCodec
    {
        internal const int ProtocolVersion = 1;
        internal const int MaxAuthFrameBytes = 4 * 1024;
        internal const int MaxClientFrameBytes = 16 * 1024;
        internal const int MaxInputFrameBytes = 4 * 1024;
        internal const int MaxServerFrameBytes = 256 * 1024;
        internal const int MaxSchemaVersion = int.MaxValue;
        private const string Op = "realtime.frame";

        private readonly IJsonCodec _codec;

        internal FrameCodec(IJsonCodec codec)
        {
            _codec = codec ?? throw new ArgumentNullException(nameof(codec));
        }

        // ---------------------------------------------------------------- kodlama

        /// <summary>İlk (ve tek) çerçeve: <c>Authenticate</c>.</summary>
        /// <param name="ticket">Tek kullanımlık bilet (1..4096 yazdırılabilir ASCII).</param>
        /// <returns>Kanonik JSON metni (≤ 4 KiB).</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Contract"/>: bozuk bilet ya da aşırı boyut.</exception>
        internal string EncodeAuthenticate(string ticket)
        {
            if (!PluginPaths.IsSafeToken(ticket, 4096)) throw Contract("realtime_ticket_invalid");
            return Finish(Frame(ClientFrameKind.Authenticate, P("ticket", _codec.String(ticket))), MaxAuthFrameBytes);
        }

        /// <summary><c>Join</c>: hedefe abonelik isteği.</summary>
        /// <param name="requestId">Deneme başına ilişki kimliği.</param>
        /// <param name="pluginId">Plugin ad alanı.</param>
        /// <param name="moduleId">Kayıtlı realtime modül kimliği.</param>
        /// <param name="target">Hedef.</param>
        /// <param name="cursor">Önceki kurtarma bariyerinden opak imleç; <c>null</c> ise yazılmaz.</param>
        /// <returns>Kanonik JSON metni (≤ 16 KiB).</returns>
        internal string EncodeJoin(Guid requestId, string pluginId, string moduleId, RealtimeTarget target, Guid? cursor)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));
            RequireId(pluginId);
            RequireId(moduleId);
            var props = new List<KeyValuePair<string, JsonValue>>
            {
                P("requestId", Uuid(requestId)),
                P("pluginId", _codec.String(pluginId)),
                P("moduleId", _codec.String(moduleId)),
                P("target", Target(target)),
            };
            if (cursor.HasValue) props.Add(P("cursor", Uuid(cursor.Value)));
            return Finish(Frame(ClientFrameKind.Join, props.ToArray()), MaxClientFrameBytes);
        }

        /// <summary><c>Leave</c>: aboneliği bırakır.</summary>
        /// <param name="requestId">Deneme başına ilişki kimliği.</param>
        /// <param name="subscriptionId">Sunucunun verdiği abonelik kimliği.</param>
        /// <returns>Kanonik JSON metni.</returns>
        internal string EncodeLeave(Guid requestId, Guid subscriptionId)
        {
            return Finish(Frame(ClientFrameKind.Leave, P("requestId", Uuid(requestId)), P("subscriptionId", Uuid(subscriptionId))), MaxClientFrameBytes);
        }

        /// <summary><c>Input</c>: geçici girdi (sayaçlar kanonik dizge).</summary>
        /// <param name="requestId">Deneme başına ilişki kimliği.</param>
        /// <param name="pluginId">Plugin ad alanı.</param>
        /// <param name="moduleId">Modül kimliği.</param>
        /// <param name="messageType">Girdi ileti türü.</param>
        /// <param name="schemaVersion">Yük şema sürümü (en az 1).</param>
        /// <param name="subscriptionId">Abonelik kimliği.</param>
        /// <param name="sessionEpoch">Çitlenmiş yazar dönemi (negatif olmayan).</param>
        /// <param name="inputSeq">Yazar başına girdi sırası (negatif olmayan).</param>
        /// <param name="payload">Plugin girdi yükü.</param>
        /// <returns>Kanonik JSON metni (≤ 16 KiB).</returns>
        internal string EncodeInput(Guid requestId, string pluginId, string moduleId, string messageType, int schemaVersion, Guid subscriptionId, long sessionEpoch, long inputSeq, JsonValue payload)
        {
            RequireId(pluginId);
            RequireId(moduleId);
            RequireId(messageType);
            if (schemaVersion < 1) throw Contract("realtime_schema_version_invalid");
            if (payload.IsDefault) throw Contract("realtime_payload_missing");
            return Finish(
                Frame(
                    ClientFrameKind.Input,
                    P("requestId", Uuid(requestId)),
                    P("pluginId", _codec.String(pluginId)),
                    P("moduleId", _codec.String(moduleId)),
                    P("messageType", _codec.String(messageType)),
                    P("schemaVersion", _codec.Int64(schemaVersion)),
                    P("subscriptionId", Uuid(subscriptionId)),
                    P("sessionEpoch", _codec.String(WireInt.Format(sessionEpoch))),
                    P("inputSeq", _codec.String(WireInt.Format(inputSeq))),
                    P("payload", payload)),
                MaxClientFrameBytes);
        }

        /// <summary><c>Ping</c>: uygulama düzeyi kalp atışı.</summary>
        /// <param name="nonce">1..128 yazdırılabilir ASCII; <c>null</c> ise yazılmaz.</param>
        /// <returns>Kanonik JSON metni.</returns>
        internal string EncodePing(string nonce)
        {
            if (nonce == null) return Finish(Frame(ClientFrameKind.Ping), MaxClientFrameBytes);
            if (!PluginPaths.IsSafeToken(nonce, 128)) throw Contract("realtime_nonce_invalid");
            return Finish(Frame(ClientFrameKind.Ping, P("nonce", _codec.String(nonce))), MaxClientFrameBytes);
        }

        // ---------------------------------------------------------------- çözme

        /// <summary>Sunucu çerçevesini çözer.</summary>
        /// <param name="text">Metin iletisi.</param>
        /// <returns>Türlenmiş çerçeve.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Realtime"/>: aşırı boyut, bozuk JSON, kök nesne değil, <c>type</c> eksik/bilinmeyen; <see cref="ErrorKind.Contract"/>: alan düzeyi sorun.</exception>
        internal ServerFrame DecodeServerFrame(string text)
        {
            if (text == null) throw Protocol("realtime_frame_missing");
            if (Encoding.UTF8.GetByteCount(text) > MaxServerFrameBytes) throw Protocol("realtime_frame_too_large");
            JsonValue root;
            try
            {
                root = _codec.Parse(text);
            }
            catch (Exception)
            {
                throw Protocol("realtime_frame_invalid");
            }
            if (root.Kind != JsonKind.Object) throw Protocol("realtime_frame_not_object");
            if (!root.TryGetProperty("type", out var typeValue) || typeValue.Kind != JsonKind.String) throw Protocol("realtime_frame_type_missing");
            if (!FrameEnums.TryParse(typeValue.GetString(), out ServerFrameKind kind)) throw Protocol("realtime_frame_type_unknown");
            switch (kind)
            {
                case ServerFrameKind.Ready:
                    Exact(root, new[] { "type", "protocolVersion", "connectionId", "playerId", "sessionEpoch", "authorityGeneration" });
                    return new ReadyFrame(
                        ReadInt(root, "protocolVersion", 0, ushort.MaxValue),
                        ReadGuid(root, "connectionId"),
                        ReadGuid(root, "playerId"),
                        WireInt.Read(Field(root, "sessionEpoch"), 0, Op),
                        WireInt.Read(Field(root, "authorityGeneration"), 0, Op));
                case ServerFrameKind.Joined:
                    Exact(root, new[] { "type", "requestId", "subscriptionId", "target" });
                    return new JoinedFrame(ReadGuid(root, "requestId"), ReadGuid(root, "subscriptionId"), ReadTarget(Field(root, "target")));
                case ServerFrameKind.Left:
                    Exact(root, new[] { "type", "requestId", "subscriptionId" });
                    return new LeftFrame(ReadGuid(root, "requestId"), ReadGuid(root, "subscriptionId"));
                case ServerFrameKind.CommandResult:
                    Exact(root, new[] { "type", "requestId", "messageType", "schemaVersion", "payload" });
                    return new CommandResultFrame(
                        ReadGuid(root, "requestId"),
                        ReadText(root, "messageType", 256),
                        ReadLong(Field(root, "schemaVersion"), 1, 4294967295L),
                        Field(root, "payload"));
                case ServerFrameKind.Ack:
                    Exact(root, new[] { "type", "requestId", "inputSeq", "status" }, new[] { "revision" });
                    return new AckFrame(
                        ReadGuid(root, "requestId"),
                        WireInt.Read(Field(root, "inputSeq"), 1, Op),
                        ReadEnumAck(Field(root, "status")),
                        OptionalCounter(root, "revision", 0));
                case ServerFrameKind.Snapshot:
                    Exact(root, new[] { "type", "subscriptionId", "resourceId", "messageType", "schemaVersion", "streamEpoch", "revision", "payload" });
                    return new SnapshotFrame(
                        ReadGuid(root, "subscriptionId"),
                        ReadGuid(root, "resourceId"),
                        ReadText(root, "messageType", 256),
                        ReadLong(Field(root, "schemaVersion"), 1, 4294967295L),
                        WireInt.Read(Field(root, "streamEpoch"), 0, Op),
                        WireInt.Read(Field(root, "revision"), 0, Op),
                        Field(root, "payload"));
                case ServerFrameKind.DurableRecovery:
                    Exact(root, new[] { "type", "subscriptionId", "cursor", "barrierSequence", "coveredEventIds" }, new[] { "snapshot" });
                    return new DurableRecoveryFrame(
                        ReadGuid(root, "subscriptionId"),
                        ReadGuid(root, "cursor"),
                        WireInt.Read(Field(root, "barrierSequence"), 0, Op),
                        ReadGuidArray(Field(root, "coveredEventIds")),
                        root.TryGetProperty("snapshot", out var snapshot) && snapshot.Kind != JsonKind.Null ? snapshot : default);
                case ServerFrameKind.DurableEvent:
                    Exact(root, new[] { "type", "subscriptionId", "streamId", "sequence", "eventId", "messageType", "schemaVersion", "cursor", "payload" });
                    return new DurableEventFrame(
                        ReadGuid(root, "subscriptionId"),
                        ReadText(root, "streamId", 256),
                        WireInt.Read(Field(root, "sequence"), 1, Op),
                        ReadGuid(root, "eventId"),
                        ReadText(root, "messageType", 256),
                        ReadLong(Field(root, "schemaVersion"), 1, 4294967295L),
                        ReadGuid(root, "cursor"),
                        Field(root, "payload"));
                case ServerFrameKind.Pong:
                    Exact(root, new[] { "type" }, new[] { "nonce" });
                    return new PongFrame(OptionalNonce(root));
                case ServerFrameKind.Error:
                    Exact(root, new[] { "type", "code", "retryable" }, new[] { "requestId" });
                    if (Field(root, "retryable").Kind != JsonKind.Bool) throw Contract("realtime_field_invalid");
                    return new ErrorFrame(OptionalGuid(root, "requestId"), ReadEnumError(Field(root, "code")), Field(root, "retryable").GetBool());
                default:
                    throw Protocol("realtime_frame_type_unknown");
            }
        }

        // ---------------------------------------------------------------- yardımcılar

        private static KeyValuePair<string, JsonValue> P(string name, JsonValue value) => new KeyValuePair<string, JsonValue>(name, value);

        private JsonValue Uuid(Guid id) => _codec.String(id.ToString("D"));

        private JsonValue Target(RealtimeTarget target)
        {
            var props = new List<KeyValuePair<string, JsonValue>> { P("kind", _codec.String(FrameEnums.ToWire(target.Kind))) };
            switch (target.Kind)
            {
                case RealtimeTargetKind.PlayerSelf: break;
                case RealtimeTargetKind.Room: props.Add(P("roomId", Uuid(target.Id.Value))); break;
                case RealtimeTargetKind.Scene: props.Add(P("sceneId", Uuid(target.Id.Value))); break;
                case RealtimeTargetKind.InterestSet: props.Add(P("interestSetId", Uuid(target.Id.Value))); break;
                default: throw Contract("realtime_target_kind_unknown");
            }
            return _codec.Object(props);
        }

        private JsonValue Frame(ClientFrameKind kind, params KeyValuePair<string, JsonValue>[] fields)
        {
            var props = new List<KeyValuePair<string, JsonValue>>(fields.Length + 2)
            {
                P("type", _codec.String(FrameEnums.ToWire(kind))),
                P("protocolVersion", _codec.Int64(ProtocolVersion)),
            };
            props.AddRange(fields);
            return _codec.Object(props);
        }

        private static string Finish(JsonValue frame, int limit)
        {
            var text = frame.ToJson();
            if (Encoding.UTF8.GetByteCount(text) > limit) throw Contract("realtime_frame_too_large");
            return text;
        }

        private static void RequireId(string id)
        {
            if (!PluginPaths.IsSafeIdentifier(id, 96)) throw Contract("realtime_identifier_invalid");
        }

        private static JsonValue Field(JsonValue obj, string name)
        {
            if (!obj.TryGetProperty(name, out var value)) throw Contract("realtime_field_missing");
            return value;
        }

        private static void Exact(JsonValue obj, string[] required, string[] optional = null)
        {
            foreach (var pair in obj.Properties())
            {
                if (Array.IndexOf(required, pair.Key) < 0 && (optional == null || Array.IndexOf(optional, pair.Key) < 0)) throw Contract("realtime_field_unknown");
            }
            foreach (var name in required)
            {
                if (!obj.TryGetProperty(name, out _)) throw Contract("realtime_field_missing");
            }
        }

        private static Guid ReadGuidValue(JsonValue value)
        {
            if (value.Kind != JsonKind.String || !Guid.TryParseExact(value.GetString(), "D", out var id)) throw Contract("realtime_uuid_invalid");
            return id;
        }

        private static Guid ReadGuid(JsonValue obj, string name) => ReadGuidValue(Field(obj, name));

        private static Guid? OptionalGuid(JsonValue obj, string name)
        {
            return obj.TryGetProperty(name, out var value) && value.Kind != JsonKind.Null ? ReadGuidValue(value) : (Guid?)null;
        }

        private static List<Guid> ReadGuidArray(JsonValue value)
        {
            if (value.Kind != JsonKind.Array) throw Contract("realtime_field_invalid");
            var list = new List<Guid>(value.Count);
            for (var i = 0; i < value.Count; i++) list.Add(ReadGuidValue(value[i]));
            return list;
        }

        private static int ReadInt(JsonValue obj, string name, long min, long max) => (int)ReadLong(Field(obj, name), min, max);

        private static long ReadLong(JsonValue value, long min, long max)
        {
            if (value.Kind != JsonKind.Integer || !value.TryGetInt64(out var parsed) || parsed < min || parsed > max) throw Contract("realtime_field_invalid");
            return parsed;
        }

        private static string ReadText(JsonValue obj, string name, int max)
        {
            var value = Field(obj, name);
            if (value.Kind != JsonKind.String) throw Contract("realtime_field_invalid");
            var text = value.GetString();
            if (text.Length < 1 || text.Length > max) throw Contract("realtime_field_invalid");
            for (var i = 0; i < text.Length; i++)
            {
                if (text[i] < 0x20 || text[i] == 0x7f) throw Contract("realtime_field_invalid");
            }
            return text;
        }

        private static long? OptionalCounter(JsonValue obj, string name, long minimum)
        {
            if (!obj.TryGetProperty(name, out var value) || value.Kind == JsonKind.Null) return null;
            return WireInt.Read(value, minimum, Op);
        }

        private static string OptionalNonce(JsonValue obj)
        {
            if (!obj.TryGetProperty("nonce", out var value) || value.Kind == JsonKind.Null) return null;
            if (value.Kind != JsonKind.String || !PluginPaths.IsSafeToken(value.GetString(), 128)) throw Contract("realtime_nonce_invalid");
            return value.GetString();
        }

        private static RealtimeAckStatus ReadEnumAck(JsonValue value)
        {
            if (value.Kind != JsonKind.String || !FrameEnums.TryParse(value.GetString(), out RealtimeAckStatus status)) throw Contract("realtime_ack_status_unknown");
            return status;
        }

        private static RealtimeErrorCode ReadEnumError(JsonValue value)
        {
            if (value.Kind != JsonKind.String || !FrameEnums.TryParse(value.GetString(), out RealtimeErrorCode code)) throw Contract("realtime_error_code_unknown");
            return code;
        }

        private static RealtimeTarget ReadTarget(JsonValue value)
        {
            if (value.Kind != JsonKind.Object) throw Contract("realtime_target_invalid");
            if (!value.TryGetProperty("kind", out var kindValue) || kindValue.Kind != JsonKind.String || !FrameEnums.TryParse(kindValue.GetString(), out RealtimeTargetKind kind))
            {
                throw Contract("realtime_target_kind_unknown");
            }
            switch (kind)
            {
                case RealtimeTargetKind.PlayerSelf:
                    Exact(value, new[] { "kind" });
                    return RealtimeTarget.PlayerSelf;
                case RealtimeTargetKind.Room:
                    Exact(value, new[] { "kind", "roomId" });
                    return RealtimeTarget.FromWire(kind, ReadGuid(value, "roomId"));
                case RealtimeTargetKind.Scene:
                    Exact(value, new[] { "kind", "sceneId" });
                    return RealtimeTarget.FromWire(kind, ReadGuid(value, "sceneId"));
                case RealtimeTargetKind.InterestSet:
                    Exact(value, new[] { "kind", "interestSetId" });
                    return RealtimeTarget.FromWire(kind, ReadGuid(value, "interestSetId"));
                default:
                    throw Contract("realtime_target_kind_unknown");
            }
        }

        private static OpenPlayException Contract(string code) => new OpenPlayException(ErrorKind.Contract, null, 0, code, Op);

        private static OpenPlayException Protocol(string code) => new OpenPlayException(ErrorKind.Realtime, null, 0, code, Op);
    }
}
