using System;
using OpenPlay.Json;

namespace OpenPlay.Realtime
{
    /// <summary>
    /// Kabul edilmiş bir anlık görüntü (<c>Snapshot</c> çerçevesi) ve çit bilgisi.
    ///
    /// <para><b>Neden yazıldı:</b> oyun kodu durum yükünü ve onun kaynağını (<see cref="ResourceId"/>), akış dönemini ve revizyonunu birlikte okur; ortak
    /// sahne kitlelerinde birden çok oyuncu kaynağı aynı abonelikten gelir ve her kaynağın sırası ayrı izlenir. Sayaçlar <c>long</c>'tur (tel dizgesinden kayıpsız okunur);
    /// <see cref="Payload"/> kopyalanmadan tutulur.</para>
    /// </summary>
    public sealed class ModuleSnapshot
    {
        internal ModuleSnapshot(Guid subscriptionId, Guid resourceId, string messageType, int schemaVersion, long streamEpoch, long revision, JsonValue payload)
        {
            SubscriptionId = subscriptionId;
            ResourceId = resourceId;
            MessageType = messageType;
            SchemaVersion = schemaVersion;
            StreamEpoch = streamEpoch;
            Revision = revision;
            Payload = payload;
        }

        /// <summary>Anlık görüntünün geldiği abonelik kimliği.</summary>
        public Guid SubscriptionId { get; }

        /// <summary>Durumun ait olduğu kaynak (örn. oyuncu).</summary>
        public Guid ResourceId { get; }

        /// <summary>Durum ileti türü.</summary>
        public string MessageType { get; }

        /// <summary>Yük şema sürümü.</summary>
        public int SchemaVersion { get; }

        /// <summary>Akış dönemi; yeni dönem revizyonu sıfırlar.</summary>
        public long StreamEpoch { get; }

        /// <summary>Aynı dönemde monoton artan revizyon.</summary>
        public long Revision { get; }

        /// <summary>Durum yükü (JSON).</summary>
        public JsonValue Payload { get; }

        /// <summary>Yalnız kimlikler ve sayaçlar (yük yazılmaz).</summary>
        /// <returns>Örn. <c>ModuleSnapshot(resource=..., epoch=1, revision=5)</c>.</returns>
        public override string ToString()
        {
            return "ModuleSnapshot(resource=" + ResourceId.ToString("D") + ", epoch=" + StreamEpoch + ", revision=" + Revision + ")";
        }
    }
}
