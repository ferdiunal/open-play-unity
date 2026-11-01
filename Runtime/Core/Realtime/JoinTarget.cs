using System;

namespace OpenPlay.Realtime
{
    /// <summary>
    /// <see cref="RealtimeConnection.JoinAsync"/> hedef kurucuları (SPEC-0198 S2.5).
    ///
    /// <para><b>Neden yazıldı:</b> hedef serbest metin değil kapalı bir birleşimdir (AGENTS §11); oyun kodu <c>JoinTarget.Room(id)</c> gibi okunur çağrılarla
    /// <see cref="RealtimeTarget"/> üretir. Tür tek kaynaktır: <see cref="RealtimeTarget"/> (tel biçimi çerçeve kodlayıcıdadır).</para>
    /// </summary>
    public static class JoinTarget
    {
        /// <summary>Oyuncunun özel kanalı.</summary>
        /// <returns>Hedef.</returns>
        public static RealtimeTarget PlayerSelf() => RealtimeTarget.PlayerSelf;

        /// <summary>Sunucunun yetkilendirdiği oda.</summary>
        /// <param name="roomId">Sunucunun verdiği oda kimliği.</param>
        /// <returns>Hedef.</returns>
        public static RealtimeTarget Room(Guid roomId) => RealtimeTarget.Room(roomId);

        /// <summary>Sunucunun yetkilendirdiği sahne.</summary>
        /// <param name="sceneId">Sunucunun verdiği sahne kimliği.</param>
        /// <returns>Hedef.</returns>
        public static RealtimeTarget Scene(Guid sceneId) => RealtimeTarget.Scene(sceneId);

        /// <summary>Sunucunun verdiği ilgi kümesi bağı.</summary>
        /// <param name="interestSetId">Sunucunun verdiği ilgi kümesi kimliği.</param>
        /// <returns>Hedef.</returns>
        public static RealtimeTarget InterestSet(Guid interestSetId) => RealtimeTarget.InterestSet(interestSetId);
    }
}
