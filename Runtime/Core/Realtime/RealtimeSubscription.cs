using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace OpenPlay.Realtime
{
    /// <summary>Bir aboneliğin yaşam evresi.</summary>
    public enum RealtimeSubscriptionState
    {
        /// <summary>Sunucuya katıldı ya da yeniden katılıyor; katılmanın bitmesi (ilk anlık görüntü ya da sahne boşsa <c>DurableRecovery</c>) bekleniyor, girdi gönderilemez.</summary>
        Recovering,

        /// <summary>Canlı: anlık görüntü alındı, sahnenin boş olduğu bildirildi ya da modül durumsuz; girdi gönderilebilir.</summary>
        Live,

        /// <summary>Bırakıldı, bağlantı kapatıldı ya da kurtarma başarısız oldu; terminal.</summary>
        Stale,
    }

    /// <summary>
    /// Bir hedefe açılmış realtime aboneliği (.5 ikinci yarı).
    ///
    /// <para><b>Neden yazıldı:</b> oyun bir modüle bir kez abone olur; yeniden bağlanma, tam yeniden eşitleme ve sunucunun verdiği abonelik kimliğinin değişmesi
    /// bu nesneyi DEĞİŞTİRMEZ (çağıranın başvurusu sabit kalır, <see cref="SubscriptionId"/> güncellenir). Anlık görüntüler kaynak başına (<c>resourceId</c>)
    /// akış dönemi ve revizyonla çitlenir: aynı dönemde eski revizyon düşer, aynı revizyon farklı yükle gelirse <see cref="ErrorKind.Contract"/> olur.</para>
    ///
    /// <para><b>Sözleşme:</b> iç durum yalnız <see cref="RealtimeClient"/>'ın kilidi altında değişir; olaylar <see cref="OpenPlayOptions.EventContext"/> üzerinde tetiklenir
    /// ve dinleyici istisnası yutulur. <c>sessionEpoch</c> ve <c>inputSeq</c> çağıranın elinde değildir; ilk girdi her <c>Join</c> sonrası 1'den başlar.</para>
    /// </summary>
    public sealed class RealtimeSubscription
    {
        private readonly RealtimeClient _owner;
        private readonly Dictionary<Guid, ModuleSnapshot> _snapshots = new Dictionary<Guid, ModuleSnapshot>();
        private readonly Dictionary<Guid, string> _fingerprints = new Dictionary<Guid, string>();
        private Guid _id;
        private RealtimeSubscriptionState _state;
        private ModuleSnapshot _latest;
        private long _inputSeq;
        private int _inputEpoch;
        private bool _leaving;
        private bool _fullResyncAttempted;
        private int _droppedSnapshots;
        private TaskCompletionSource<bool> _recovery;
        private OpenPlayException _lastError;

        internal RealtimeSubscription(RealtimeClient owner, RealtimeModuleDescriptor module, RealtimeTarget target, Guid id)
        {
            _owner = owner;
            Module = module;
            Target = target;
            _id = id;
            _state = module.HasState ? RealtimeSubscriptionState.Recovering : RealtimeSubscriptionState.Live;
            Input = new InputChannel(this);
        }

        /// <summary>Anlık görüntü kabul edildiğinde tetiklenir (<see cref="OpenPlayOptions.EventContext"/> üzerinde).</summary>
        public event Action<ModuleSnapshot> SnapshotReceived;

        /// <summary>Modül üst verisi sınırını aşan bir anlık görüntü görünür biçimde düşürüldüğünde tetiklenir (sessiz düşürme yok).</summary>
        public event Action<ModuleSnapshot> SnapshotDropped;

        /// <summary>
        /// Raised when <see cref="State"/> changes (on <see cref="OpenPlayOptions.EventContext"/>). <see cref="RealtimeSubscriptionState.Stale"/> is the last one:
        /// the subscription is over, <see cref="LastError"/> says why.
        /// </summary>
        public event Action<RealtimeSubscriptionState> StateChanged;

        /// <summary>Why the subscription ended; <c>null</c> while it is in use.</summary>
        public OpenPlayException LastError
        {
            get { lock (_owner.SyncRoot) return _lastError; }
        }

        /// <summary>Abone olunan modül.</summary>
        public RealtimeModuleDescriptor Module { get; }

        /// <summary>Abonelik hedefi.</summary>
        public RealtimeTarget Target { get; }

        /// <summary>Sıkı girdi gönderim yüzü.</summary>
        public InputChannel Input { get; }

        /// <summary>Sunucunun verdiği güncel abonelik kimliği (yeniden katılımda değişir).</summary>
        public Guid SubscriptionId
        {
            get { lock (_owner.SyncRoot) return _id; }
        }

        /// <summary>Abonelik evresi.</summary>
        public RealtimeSubscriptionState State
        {
            get { lock (_owner.SyncRoot) return _state; }
        }

        /// <summary>Son kabul edilen anlık görüntü; yoksa <c>null</c>.</summary>
        public ModuleSnapshot LatestSnapshot
        {
            get { lock (_owner.SyncRoot) return _latest; }
        }

        /// <summary>Üst veri sınırı aşıldığı için düşürülen anlık görüntü sayısı.</summary>
        public int DroppedSnapshots
        {
            get { lock (_owner.SyncRoot) return _droppedSnapshots; }
        }

        /// <summary>
        /// Aboneliği bırakır: tek uçuşlu ve deyimsizdir (idempotent). Bekleyen girdiler <see cref="ErrorKind.UnknownOutcome"/> alır. Bırakma başarısız olursa
        /// niyet silinir ve otomatik yeniden bağlanma aboneliği kurtarır.
        /// </summary>
        /// <param name="cancellationToken">Çağıranın bekleme iptali.</param>
        /// <returns>Sunucu <c>Left</c> verince (ya da bağlantı yokken yerelde) tamamlanan görev.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Realtime"/>, <see cref="ErrorKind.Disposed"/>.</exception>
        public Task LeaveAsync(CancellationToken cancellationToken = default)
        {
            return _owner.LeaveAsync(this, cancellationToken);
        }

        // ---- iç durum: yalnız RealtimeClient kilidi altında ----

        internal RealtimeClient Owner => _owner;

        internal InputWindow Window { get; } = new InputWindow();

        internal TokenBucket Bucket { get; } = new TokenBucket();

        internal Guid Id => _id;

        internal RealtimeSubscriptionState StateLocked => _state;

        internal bool Leaving => _leaving;

        internal int InputEpoch => _inputEpoch;

        /// <summary>Durable cursor; never set in this version (see <c>HandleResyncErrorLocked</c>).</summary>
        internal Guid? Cursor => null;

        internal void ReplaceId(Guid id) => _id = id;

        internal bool BeginLeave()
        {
            if (_state == RealtimeSubscriptionState.Stale || _leaving) return false;
            _leaving = true;
            return true;
        }

        internal void CancelLeave()
        {
            if (_state != RealtimeSubscriptionState.Stale) _leaving = false;
        }

        internal void BeginResume()
        {
            if (_state != RealtimeSubscriptionState.Stale) _leaving = false;
        }

        internal bool BeginFullResync()
        {
            if (_state == RealtimeSubscriptionState.Stale || _fullResyncAttempted) return false;
            _fullResyncAttempted = true;
            return true;
        }

        internal long NextInputSeq()
        {
            _inputSeq++;
            return _inputSeq;
        }

        /// <summary>Sokete hiç verilmemiş girdinin sırasını geri alır; yalnız son verilen sıraysa (aksi halde araya başka sıra girmiştir).</summary>
        internal void RewindInputSeq(long seq)
        {
            if (_inputSeq == seq) _inputSeq--;
        }

        /// <summary>Soket kaybı ya da tam yeniden eşitleme başlangıcı: anlık görüntü bariyeri yeniden kurulmalı; girdi dönemi ilerler.</summary>
        internal void MarkRecovering()
        {
            _inputEpoch++;
            if (_state == RealtimeSubscriptionState.Stale) return;
            SettleRecovery(new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_recovery_interrupted", "realtime.recovery"));
            Move(Module.HasState ? RealtimeSubscriptionState.Recovering : RealtimeSubscriptionState.Live);
            ClearSnapshots();
        }

        /// <summary><c>Joined</c> sonrası: sıra sıfırlanır (sahip sunucudur), kova dolar, eski dönemin onayları artık resync açmaz.</summary>
        internal void MarkJoined(bool fullResync)
        {
            if (_state == RealtimeSubscriptionState.Stale) return;
            if (!fullResync) _fullResyncAttempted = false;
            _inputSeq = 0;
            _inputEpoch++;
            Bucket.Reset();
            Window.Clear();
            if (fullResync) ClearSnapshots();
            Move(Module.HasState ? RealtimeSubscriptionState.Recovering : RealtimeSubscriptionState.Live);
            if (_state == RealtimeSubscriptionState.Live)
            {
                _fullResyncAttempted = false;
                SettleRecovery(null);
            }
        }

        internal void MarkStale(OpenPlayException error)
        {
            _leaving = false;
            _fullResyncAttempted = false;
            _lastError = error;
            Move(RealtimeSubscriptionState.Stale);
            SettleRecovery(error);
            ClearSnapshots();
        }

        /// <summary>Sunucu katılmayı bitirdi: anlık görüntü gelmediyse sahne boştur; abonelik yine de canlıdır.</summary>
        internal void MarkRecovered()
        {
            if (_state != RealtimeSubscriptionState.Recovering) return;
            Move(RealtimeSubscriptionState.Live);
            _fullResyncAttempted = false;
            SettleRecovery(null);
        }

        private void Move(RealtimeSubscriptionState state)
        {
            if (_state == state) return;
            _state = state;
            var handler = StateChanged;
            if (handler == null) return;
            foreach (var listener in handler.GetInvocationList())
            {
                var target = (Action<RealtimeSubscriptionState>)listener;
                _owner.PostAction(() => target(state));
            }
        }

        internal Task WaitForRecovery()
        {
            if (_state == RealtimeSubscriptionState.Live) return Task.CompletedTask;
            if (_state == RealtimeSubscriptionState.Stale) return Task.FromException(new OpenPlayException(ErrorKind.Disposed, null, 0, null, "realtime.recovery"));
            if (_recovery == null) _recovery = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            return _recovery.Task;
        }

        /// <summary>Anlık görüntüyü modül üst verisiyle ve kaynak başına çitle doğrular.</summary>
        /// <returns>Kabul edilen anlık görüntü; düşürülen/yok sayılan için <c>null</c> (<paramref name="dropped"/> görünür düşürmeyi bildirir).</returns>
        internal ModuleSnapshot AcceptSnapshot(SnapshotFrame frame, out ModuleSnapshot dropped)
        {
            dropped = null;
            if (_state == RealtimeSubscriptionState.Stale) throw new OpenPlayException(ErrorKind.Disposed, null, 0, null, "realtime.snapshot");
            var spec = Module.State;
            if (spec == null || !string.Equals(frame.MessageType, spec.MessageType, StringComparison.Ordinal))
            {
                throw new OpenPlayException(ErrorKind.Contract, null, 0, "realtime_snapshot_type_unexpected", "realtime.snapshot");
            }
            if (frame.SchemaVersion != spec.SchemaVersion) throw new OpenPlayException(ErrorKind.UpgradeRequired, null, 0, "realtime_snapshot_schema_version", "realtime.snapshot");
            var snapshot = new ModuleSnapshot(frame.SubscriptionId, frame.ResourceId, frame.MessageType, spec.SchemaVersion, frame.StreamEpoch, frame.Revision, frame.Payload);
            var json = frame.Payload.ToJson();
            if (Encoding.UTF8.GetByteCount(json) > spec.MaxBytes)
            {
                _droppedSnapshots++;
                dropped = snapshot;
                return null;
            }
            // Eski bir akış döneminden geç kalan durum, yeni dönemin durumunu ezemez.
            if (_snapshots.TryGetValue(frame.ResourceId, out var previous) && frame.StreamEpoch < previous.StreamEpoch) return null;
            if (previous != null && previous.StreamEpoch == frame.StreamEpoch)
            {
                if (frame.Revision < previous.Revision) return null;
                if (frame.Revision == previous.Revision)
                {
                    if (_fingerprints.TryGetValue(frame.ResourceId, out var seen) && seen == json) return null;
                    throw new OpenPlayException(ErrorKind.Contract, null, 0, "realtime_snapshot_revision_conflict", "realtime.snapshot");
                }
            }
            _snapshots[frame.ResourceId] = snapshot;
            _fingerprints[frame.ResourceId] = json;
            _latest = snapshot;
            Move(RealtimeSubscriptionState.Live);
            _fullResyncAttempted = false;
            SettleRecovery(null);
            return snapshot;
        }

        internal void RaiseSnapshot(ModuleSnapshot snapshot, bool dropped, Action<Action> post)
        {
            var handler = dropped ? SnapshotDropped : SnapshotReceived;
            if (handler == null) return;
            foreach (var listener in handler.GetInvocationList())
            {
                var target = (Action<ModuleSnapshot>)listener;
                post(() => target(snapshot));
            }
        }

        private void ClearSnapshots()
        {
            _snapshots.Clear();
            _fingerprints.Clear();
            _latest = null;
        }

        private void SettleRecovery(OpenPlayException error)
        {
            var source = _recovery;
            _recovery = null;
            if (source == null) return;
            if (error != null) source.TrySetException(error);
            else source.TrySetResult(true);
        }
    }
}
