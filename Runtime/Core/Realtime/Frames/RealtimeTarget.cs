using System;

namespace OpenPlay.Realtime
{
    /// <summary>Abonelik hedefinin türü (Rust <c>RealtimeTarget</c> etiketi).</summary>
    public enum RealtimeTargetKind
    {
        /// <summary>Oyuncunun özel kanalı.</summary>
        PlayerSelf,

        /// <summary>Sunucunun yetkilendirdiği oda.</summary>
        Room,

        /// <summary>Sunucunun yetkilendirdiği sahne.</summary>
        Scene,

        /// <summary>Sunucunun verdiği ilgi kümesi bağı.</summary>
        InterestSet,
    }

    /// <summary>
    /// <c>Join</c> hedefi: <see cref="PlayerSelf"/>, <see cref="Room"/>, <see cref="Scene"/> ya da <see cref="InterestSet"/> (SPEC-0198 P29).
    ///
    /// <para><b>Neden yazıldı:</b> hedef serbest metin değil, kapalı bir birleşimdir (AGENTS §11); tel biçimi <c>{"kind":"Room","roomId":"..."}</c>
    /// (alan adları camelCase) yalnız çerçeve kodlayıcısında üretilir ve çözülür. Kimlikler sunucunun verdiği opak UUID'lerdir; ham arka uç anahtarı
    /// ya da joker değildir. Nesne değişmezdir ve değer eşitliği taşır.</para>
    /// </summary>
    public sealed class RealtimeTarget : IEquatable<RealtimeTarget>
    {
        private RealtimeTarget(RealtimeTargetKind kind, Guid? id)
        {
            Kind = kind;
            Id = id;
        }

        /// <summary>Oyuncunun özel kanalı.</summary>
        public static RealtimeTarget PlayerSelf { get; } = new RealtimeTarget(RealtimeTargetKind.PlayerSelf, null);

        /// <summary>Hedef türü.</summary>
        public RealtimeTargetKind Kind { get; }

        /// <summary>Oda/sahne/ilgi kümesi kimliği; <see cref="RealtimeTargetKind.PlayerSelf"/> için <c>null</c>.</summary>
        public Guid? Id { get; }

        /// <summary>Oda hedefi.</summary>
        /// <param name="roomId">Sunucunun verdiği oda kimliği.</param>
        /// <returns>Hedef.</returns>
        public static RealtimeTarget Room(Guid roomId) => Create(RealtimeTargetKind.Room, roomId);

        /// <summary>Sahne hedefi.</summary>
        /// <param name="sceneId">Sunucunun verdiği sahne kimliği.</param>
        /// <returns>Hedef.</returns>
        public static RealtimeTarget Scene(Guid sceneId) => Create(RealtimeTargetKind.Scene, sceneId);

        /// <summary>İlgi kümesi hedefi.</summary>
        /// <param name="interestSetId">Sunucunun verdiği ilgi kümesi kimliği.</param>
        /// <returns>Hedef.</returns>
        public static RealtimeTarget InterestSet(Guid interestSetId) => Create(RealtimeTargetKind.InterestSet, interestSetId);

        /// <inheritdoc />
        public bool Equals(RealtimeTarget other) => other != null && other.Kind == Kind && other.Id == Id;

        /// <inheritdoc />
        public override bool Equals(object obj) => Equals(obj as RealtimeTarget);

        /// <inheritdoc />
        public override int GetHashCode() => ((int)Kind * 397) ^ (Id.HasValue ? Id.Value.GetHashCode() : 0);

        /// <summary>Yalnız tür ve (varsa) kimlik.</summary>
        /// <returns>Örn. <c>Room(00000000-...)</c>.</returns>
        public override string ToString() => Id.HasValue ? Kind + "(" + Id.Value.ToString("D") + ")" : Kind.ToString();

        internal static RealtimeTarget FromWire(RealtimeTargetKind kind, Guid? id)
        {
            return kind == RealtimeTargetKind.PlayerSelf ? PlayerSelf : Create(kind, id ?? Guid.Empty);
        }

        private static RealtimeTarget Create(RealtimeTargetKind kind, Guid id)
        {
            return new RealtimeTarget(kind, id);
        }
    }
}
