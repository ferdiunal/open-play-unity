using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Plugins;

namespace OpenPlay.Realtime
{
    public sealed partial class RealtimeClient
    {
        private const int MaxSubscriptions = 64;
        private const int MaxSubscriptionTombstones = 64;
        private const long SubscriptionTombstoneTtlMs = 30000;

        private sealed class PendingJoin
        {
            internal Guid RequestId;
            internal RealtimeModuleDescriptor Module;
            internal RealtimeTarget Target;
            internal RealtimeSubscription Existing;
            internal bool FullResync;
            internal TaskCompletionSource<RealtimeSubscription> Source;

            /// <summary>Abonelik kurulur kurulmaz, sonraki çerçeve işlenmeden önce çağrılır (dinleyici bağlamak için); olmayabilir.</summary>
            internal Action<RealtimeSubscription> Created;
        }

        private sealed class PendingLeave
        {
            internal Guid RequestId;
            internal RealtimeSubscription Subscription;
            internal TaskCompletionSource<bool> Source;
        }

        private sealed class PendingInput
        {
            internal Guid RequestId;
            internal RealtimeSubscription Subscription;
            internal long InputSeq;
            internal int InputEpoch;
            internal long SentMs;
            internal TaskCompletionSource<RealtimeInputResult> Source;
        }

        /// <summary>Bir hata çerçevesinin bekleyen isteklerle ilişkilendirilmesinin sonucu (resync kararı için).</summary>
        private sealed class ErrorOutcome
        {
            internal readonly HashSet<RealtimeSubscription> RetriedJoins = new HashSet<RealtimeSubscription>();
            internal readonly HashSet<RealtimeSubscription> ResyncTargets = new HashSet<RealtimeSubscription>();
            internal readonly HashSet<RealtimeSubscription> ExhaustedResync = new HashSet<RealtimeSubscription>();
            internal bool ResyncInputCorrelated;
        }

        private readonly List<RealtimeSubscription> _subscriptions = new List<RealtimeSubscription>();
        private readonly Dictionary<Guid, PendingJoin> _joins = new Dictionary<Guid, PendingJoin>();
        private readonly Dictionary<Guid, PendingLeave> _leaves = new Dictionary<Guid, PendingLeave>();
        private readonly Dictionary<Guid, PendingInput> _inputs = new Dictionary<Guid, PendingInput>();
        private readonly Dictionary<RealtimeSubscription, Task> _joinFlights = new Dictionary<RealtimeSubscription, Task>();
        private readonly Dictionary<RealtimeSubscription, Task> _leaveFlights = new Dictionary<RealtimeSubscription, Task>();
        private readonly List<KeyValuePair<Guid, long>> _tombstones = new List<KeyValuePair<Guid, long>>();

        /// <summary>Uçuştaki sıkı girdi sayısı (bütün abonelikler); sınama içindir.</summary>
        internal int PendingInputCount
        {
            get { lock (_gate) return _inputs.Count; }
        }

        /// <summary>Canlı abonelik sayısı; sınama içindir.</summary>
        internal int SubscriptionCount
        {
            get { lock (_gate) return _subscriptions.Count; }
        }

        // ------------------------------------------------------------------ katılma / bırakma

        /// <summary>
        /// Hedefe abone olur: <c>Join</c> gönderir ve sunucu <c>Joined</c> verince çözülür (anlık görüntü beklenmez; durumlu modülde abonelik ilk anlık görüntüye kadar
        /// <see cref="RealtimeSubscriptionState.Recovering"/>'dir).
        /// </summary>
        /// <param name="module">Modül tanımı.</param>
        /// <param name="target">Hedef.</param>
        /// <param name="cancellationToken">Çağıranın bekleme iptali.</param>
        /// <returns>Abonelik.</returns>
        /// <exception cref="OpenPlayException">
        /// <see cref="ErrorKind.Realtime"/> (bağlantı hazır değil: <see cref="RealtimeConnectionState.IdleClosed"/> dahil), <see cref="ErrorKind.Backpressure"/> (64 abonelik),
        /// sunucunun hata çerçevesi eşlemesi (<see cref="ErrorKind.Auth"/>, <see cref="ErrorKind.Realtime"/>), <see cref="ErrorKind.Disposed"/>, <see cref="ErrorKind.ScopeChanged"/>.
        /// </exception>
        internal Task<RealtimeSubscription> JoinAsync(RealtimeModuleDescriptor module, RealtimeTarget target, CancellationToken cancellationToken)
        {
            return JoinAsync(module, target, null, cancellationToken);
        }

        /// <summary>
        /// <see cref="JoinAsync(RealtimeModuleDescriptor, RealtimeTarget, CancellationToken)"/> ile aynı; <paramref name="created"/> abonelik kurulunca, ilk anlık görüntü
        /// işlenmeden önce çağrılır, böylece dinleyici hiçbir durumu kaçırmaz.
        /// </summary>
        internal async Task<RealtimeSubscription> JoinAsync(RealtimeModuleDescriptor module, RealtimeTarget target, Action<RealtimeSubscription> created, CancellationToken cancellationToken)
        {
            if (module == null) throw new ArgumentNullException(nameof(module));
            if (target == null) throw new ArgumentNullException(nameof(target));
            Guid requestId;
            PendingJoin pending;
            Task send;
            lock (_gate)
            {
                if (_disposed) throw new OpenPlayException(ErrorKind.Disposed, null, 0, null, "realtime.join");
                if (_subscriptions.Count >= MaxSubscriptions) throw new OpenPlayException(ErrorKind.Backpressure, null, 0, null, "realtime.join");
                var link = _link;
                if (_state != RealtimeConnectionState.Ready || link == null || !link.Authenticated) throw new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_not_ready", "realtime.join");
                requestId = NewRequestId();
                var wire = _frames.EncodeJoin(requestId, module.PluginId, module.ModuleId, target, null);
                pending = new PendingJoin
                {
                    RequestId = requestId,
                    Module = module,
                    Target = target,
                    Source = new TaskCompletionSource<RealtimeSubscription>(TaskCreationOptions.RunContinuationsAsynchronously),
                    Created = created,
                };
                _joins[requestId] = pending;
                send = SendFrameAsync(link, ClientFrameKind.Join, wire);
            }
            try
            {
                await send;
            }
            catch (Exception error)
            {
                lock (_gate) _joins.Remove(requestId);
                throw Normalize(error, "realtime.join");
            }
            return await WithCancellation(pending.Source.Task, cancellationToken);
        }

        internal Task LeaveAsync(RealtimeSubscription subscription, CancellationToken cancellationToken)
        {
            Task flight;
            lock (_gate)
            {
                if (_leaveFlights.TryGetValue(subscription, out flight)) return WithCancellation(flight, cancellationToken);
                if (!_subscriptions.Contains(subscription)) return Task.CompletedTask;
                if (!subscription.BeginLeave()) return Task.CompletedTask;
                flight = LeaveOnceAsync(subscription);
                _leaveFlights[subscription] = flight;
                var captured = flight;
                flight.ContinueWith(
                    t =>
                    {
                        var ignored = t.Exception;
                        lock (_gate)
                        {
                            if (_leaveFlights.TryGetValue(subscription, out var current) && ReferenceEquals(current, captured)) _leaveFlights.Remove(subscription);
                        }
                    },
                    TaskContinuationOptions.ExecuteSynchronously);
            }
            return WithCancellation(flight, cancellationToken);
        }

        private async Task LeaveOnceAsync(RealtimeSubscription subscription)
        {
            Task recovery;
            lock (_gate)
            {
                var drop = new List<Guid>();
                foreach (var pair in _inputs)
                {
                    if (!ReferenceEquals(pair.Value.Subscription, subscription)) continue;
                    pair.Value.Source.TrySetException(UnknownInputOutcome());
                    subscription.Window.Exit();
                    drop.Add(pair.Key);
                }
                foreach (var key in drop) _inputs.Remove(key);
                _joinFlights.TryGetValue(subscription, out recovery);
            }
            if (recovery != null)
            {
                try
                {
                    await recovery;
                }
                catch (Exception error)
                {
                    lock (_gate) subscription.CancelLeave();
                    throw Normalize(error, "realtime.leave");
                }
            }
            Guid requestId;
            Task send;
            TaskCompletionSource<bool> source;
            lock (_gate)
            {
                if (!_subscriptions.Contains(subscription) || subscription.StateLocked == RealtimeSubscriptionState.Stale) return;
                var link = _link;
                if (link == null || !link.Authenticated || _state != RealtimeConnectionState.Ready)
                {
                    _subscriptions.Remove(subscription);
                    subscription.MarkStale(new OpenPlayException(ErrorKind.Disposed, null, 0, null, "realtime.leave"));
                    RememberTombstoneLocked(subscription.Id);
                    return;
                }
                requestId = NewRequestId();
                var wire = _frames.EncodeLeave(requestId, subscription.Id);
                source = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                _leaves[requestId] = new PendingLeave { RequestId = requestId, Subscription = subscription, Source = source };
                send = SendFrameAsync(link, ClientFrameKind.Leave, wire);
            }
            try
            {
                await send;
            }
            catch (Exception error)
            {
                lock (_gate)
                {
                    _leaves.Remove(requestId);
                    subscription.CancelLeave();
                }
                throw Normalize(error, "realtime.leave");
            }
            await source.Task;
        }

        // ------------------------------------------------------------------ girdi

        internal async Task<RealtimeInputResult> SendInputAsync(RealtimeSubscription subscription, OpenPlay.Json.JsonValue payload, CancellationToken cancellationToken)
        {
            if (payload.IsDefault) throw new OpenPlayException(ErrorKind.Contract, null, 0, "realtime_payload_missing", "realtime.input");
            var spec = subscription.Module.Input;
            PendingInput pending;
            Task send;
            bool limited;
            long seq;
            lock (_gate)
            {
                if (_disposed) throw new OpenPlayException(ErrorKind.Disposed, null, 0, null, "realtime.input");
                if (subscription.StateLocked == RealtimeSubscriptionState.Stale || subscription.Leaving) throw new OpenPlayException(ErrorKind.Disposed, null, 0, null, "realtime.input");
                // Bağlantı düzeyi "yeniden kurtarma" başka bir çoklanmış aboneliğten olabilir: canlı abonelik, onaylı yazar dönemiyle yazılabilir kalır.
                var link = _link;
                if (subscription.StateLocked != RealtimeSubscriptionState.Live || link == null || !link.Authenticated || !_sessionEpoch.HasValue)
                {
                    throw new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_not_ready", "realtime.input");
                }
                if ((spec.RatePerSecond.HasValue && spec.RatePerSecond.Value < 1) || (spec.Burst.HasValue && spec.Burst.Value < 1))
                {
                    throw new OpenPlayException(ErrorKind.Contract, null, 0, "realtime_rate_metadata_invalid", "realtime.input");
                }
                // Pencere ve istemci hız sınırı sıra numarası harcanmadan uygulanır; reddedilen gönderim sunucuda boşluk (ResyncRequired) üretmez.
                if (!subscription.Window.TryEnter(InputWindow.Capacity(Math.Max(_rt.MaxPendingInputs, spec.MinPendingInputs), spec.Burst)))
                {
                    throw new OpenPlayException(ErrorKind.Backpressure, null, 0, null, "realtime.input");
                }
                limited = spec.RatePerSecond.HasValue && spec.Burst.HasValue;
                if (limited && !subscription.Bucket.TryTake(spec.RatePerSecond.Value, spec.Burst.Value, _scheduler.NowMs))
                {
                    subscription.Window.Exit();
                    throw new OpenPlayException(ErrorKind.Backpressure, null, 0, null, "realtime.input");
                }
                var requestId = NewRequestId();
                seq = subscription.NextInputSeq();
                string wire;
                try
                {
                    wire = _frames.EncodeInput(requestId, subscription.Module.PluginId, subscription.Module.ModuleId, spec.MessageType, spec.SchemaVersion, subscription.Id, _sessionEpoch.Value, seq, payload);
                    var limit = Math.Min(FrameCodec.MaxInputFrameBytes, spec.MaxBytes ?? FrameCodec.MaxInputFrameBytes);
                    if (Encoding.UTF8.GetByteCount(wire) > limit) throw new OpenPlayException(ErrorKind.Contract, null, 0, "realtime_input_too_large", "realtime.input");
                }
                catch (Exception)
                {
                    // Kapıdan sonra, frame sokete verilmeden oluşan yerel hata sırayı ve jetonu geri verir (TD-84).
                    subscription.RewindInputSeq(seq);
                    if (limited) subscription.Bucket.Refund();
                    subscription.Window.Exit();
                    throw;
                }
                pending = new PendingInput
                {
                    RequestId = requestId,
                    Subscription = subscription,
                    InputSeq = seq,
                    InputEpoch = subscription.InputEpoch,
                    SentMs = _scheduler.NowMs,
                    Source = new TaskCompletionSource<RealtimeInputResult>(TaskCreationOptions.RunContinuationsAsynchronously),
                };
                _inputs[requestId] = pending;
                send = SendFrameAsync(link, ClientFrameKind.Input, wire);
            }
            try
            {
                await send;
            }
            catch (Exception error)
            {
                lock (_gate)
                {
                    if (_inputs.Remove(pending.RequestId))
                    {
                        subscription.Window.Exit();
                        subscription.RewindInputSeq(seq);
                        if (limited) subscription.Bucket.Refund();
                    }
                }
                throw Normalize(error, "realtime.input");
            }
            return await WithCancellation(pending.Source.Task, cancellationToken);
        }

        // ------------------------------------------------------------------ gelen abonelik çerçeveleri

        private void HandleSubscriptionFrame(Link link, ServerFrame frame)
        {
            lock (_gate)
            {
                if (!Current(link)) return;
                switch (frame.Kind)
                {
                    case ServerFrameKind.Joined: HandleJoinedLocked((JoinedFrame)frame); return;
                    case ServerFrameKind.Left: HandleLeftLocked((LeftFrame)frame); return;
                    case ServerFrameKind.Ack: HandleAckLocked((AckFrame)frame); return;
                    case ServerFrameKind.Snapshot: HandleSnapshotLocked((SnapshotFrame)frame); return;
                    default: throw new OpenPlayException(ErrorKind.Contract, null, 0, "realtime_frame_unexpected", OpSocket);
                }
            }
        }

        private void HandleJoinedLocked(JoinedFrame frame)
        {
            if (!_joins.TryGetValue(frame.RequestId, out var pending)) throw new OpenPlayException(ErrorKind.Contract, null, 0, "realtime_join_unknown", OpSocket);
            if (!pending.Target.Equals(frame.Target)) throw new OpenPlayException(ErrorKind.Contract, null, 0, "realtime_join_target_mismatch", OpSocket);
            _joins.Remove(frame.RequestId);
            RealtimeSubscription subscription;
            if (pending.Existing != null)
            {
                subscription = pending.Existing;
                if (subscription.Id != frame.SubscriptionId) RememberTombstoneLocked(subscription.Id);
                subscription.ReplaceId(frame.SubscriptionId);
                subscription.MarkJoined(pending.FullResync);
            }
            else
            {
                subscription = new RealtimeSubscription(this, pending.Module, pending.Target, frame.SubscriptionId);
                _subscriptions.Add(subscription);
                pending.Created?.Invoke(subscription);
            }
            pending.Source.TrySetResult(subscription);
        }

        private void HandleLeftLocked(LeftFrame frame)
        {
            if (!_leaves.TryGetValue(frame.RequestId, out var pending)) throw new OpenPlayException(ErrorKind.Contract, null, 0, "realtime_leave_unknown", OpSocket);
            _leaves.Remove(frame.RequestId);
            if (frame.SubscriptionId != pending.Subscription.Id) throw new OpenPlayException(ErrorKind.Contract, null, 0, "realtime_leave_mismatch", OpSocket);
            pending.Subscription.MarkStale(new OpenPlayException(ErrorKind.Disposed, null, 0, null, "realtime.leave"));
            _subscriptions.Remove(pending.Subscription);
            RememberTombstoneLocked(frame.SubscriptionId);
            pending.Source.TrySetResult(true);
        }

        private void HandleAckLocked(AckFrame frame)
        {
            if (!_inputs.TryGetValue(frame.RequestId, out var pending)) return;
            if (frame.InputSeq != pending.InputSeq) throw new OpenPlayException(ErrorKind.Contract, null, 0, "realtime_ack_sequence_mismatch", OpSocket);
            _inputs.Remove(frame.RequestId);
            pending.Subscription.Window.Exit();
            LinkMeter.Sample(_scheduler.NowMs - pending.SentMs);
            pending.Source.TrySetResult(new RealtimeInputResult(frame.Status, frame.InputSeq, frame.Revision));
            // Aynı sıra boşluğunun boru hattındaki diğer ResyncRequired onayları, resync başlatıldıktan (dönem arttıktan) sonra gelir; yalnız sonucu kapanır.
            if (frame.Status == RealtimeAckStatus.ResyncRequired && pending.InputEpoch == pending.Subscription.InputEpoch) RequestFullResyncLocked(pending.Subscription);
        }

        private void HandleSnapshotLocked(SnapshotFrame frame)
        {
            var subscription = SubscriptionForFrameLocked(frame.SubscriptionId);
            if (subscription == null) return;
            var accepted = subscription.AcceptSnapshot(frame, out var dropped);
            if (accepted != null) subscription.RaiseSnapshot(accepted, false, PostAction);
            else if (dropped != null) subscription.RaiseSnapshot(dropped, true, PostAction);
            if (accepted != null && _joinFlights.TryGetValue(subscription, out var flight) && subscription.StateLocked == RealtimeSubscriptionState.Live && flight.IsCompleted) _joinFlights.Remove(subscription);
        }

        /// <summary>
        /// Katılmanın son çerçevesi. Durumu olan ama henüz hiç yazılmamış bir sahne (örneğin boş aktarma odası) anlık görüntü göndermez; sunucu katılmayı bu çerçeveyle
        /// bitirir, dolayısıyla abonelik burada canlı olur ve ilk yazan bu istemci olabilir. Bilinmeyen ya da bırakılmış kimlik yok sayılır.
        /// </summary>
        private void HandleDurableRecovery(Link link, DurableRecoveryFrame frame)
        {
            lock (_gate)
            {
                if (!Current(link)) return;
                foreach (var subscription in _subscriptions)
                {
                    if (subscription.Id != frame.SubscriptionId) continue;
                    subscription.MarkRecovered();
                    return;
                }
            }
        }

        /// <summary>Abonelik olaylarını olay bağlamında çalıştırır.</summary>
        internal void PostAction(Action action) => Post(action);

        // ------------------------------------------------------------------ hata çerçevesi: korelasyon ve resync

        private ErrorOutcome HandleCorrelatedErrorLocked(ErrorFrame frame, OpenPlayException error)
        {
            var outcome = new ErrorOutcome();
            if (!frame.RequestId.HasValue) return outcome;
            var id = frame.RequestId.Value;
            var code = frame.Code;
            if (_joins.TryGetValue(id, out var join))
            {
                if (code == RealtimeErrorCode.ResyncRequired && join.Existing != null && !join.FullResync)
                {
                    _joins.Remove(id);
                    if (!join.Existing.BeginFullResync())
                    {
                        FailRecoveryLocked(join.Existing, error);
                        join.Source.TrySetException(error);
                        outcome.ExhaustedResync.Add(join.Existing);
                    }
                    else
                    {
                        join.Existing.MarkRecovering();
                        var retryId = NewRequestId();
                        var retry = new PendingJoin { RequestId = retryId, Module = join.Module, Target = join.Target, Existing = join.Existing, FullResync = true, Source = join.Source };
                        _joins[retryId] = retry;
                        var link = _link;
                        if (link == null) throw new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_not_ready", OpSocket);
                        var wire = _frames.EncodeJoin(retryId, join.Module.PluginId, join.Module.ModuleId, join.Target, null);
                        FireSend(link, wire, failure =>
                        {
                            lock (_gate)
                            {
                                if (!_joins.Remove(retryId)) return;
                                FailRecoveryLocked(join.Existing, error);
                                join.Source.TrySetException(error);
                            }
                        });
                        outcome.RetriedJoins.Add(join.Existing);
                    }
                }
                else if (code == RealtimeErrorCode.ResyncRequired && join.Existing != null && join.FullResync)
                {
                    _joins.Remove(id);
                    FailRecoveryLocked(join.Existing, error);
                    join.Source.TrySetException(error);
                    outcome.ExhaustedResync.Add(join.Existing);
                }
                else
                {
                    _joins.Remove(id);
                    if (join.Existing != null && code == RealtimeErrorCode.PermissionDenied) FailRecoveryLocked(join.Existing, error);
                    join.Source.TrySetException(error);
                }
            }
            if (_leaves.TryGetValue(id, out var leave))
            {
                _leaves.Remove(id);
                leave.Subscription.CancelLeave();
                leave.Source.TrySetException(error);
            }
            if (_inputs.TryGetValue(id, out var input))
            {
                _inputs.Remove(id);
                input.Subscription.Window.Exit();
                input.Source.TrySetException(error);
                // Önceki dönemde gönderilmiş girdinin hatası yeni resync açmaz; korelasyonlu olduğu için "bütün abonelikler" dönüşüne de düşmez.
                if (code == RealtimeErrorCode.ResyncRequired)
                {
                    outcome.ResyncInputCorrelated = true;
                    if (input.InputEpoch == input.Subscription.InputEpoch) outcome.ResyncTargets.Add(input.Subscription);
                }
            }
            return outcome;
        }

        private void HandleResyncErrorLocked(ErrorFrame frame, ErrorOutcome outcome)
        {
            // SPEC-0181 K10: tam resync yalnız hatanın GERÇEKTEN ilgilendirdiği aboneliklere gider:
            // korelasyonlu girdi → yalnız o abonelik; korelasyonlu join (yeni, yeniden deneme, tükenmiş) yukarıda ele alındı ve başka aboneliği sürüklemez;
            // requestId var ama hiçbir bekleyen isteğe bağlanmıyorsa (geç yanıt) yok sayılır; requestId yok: yalnız dayanıklı imleç taşıyan abonelikleri
            // ilgilendirir (S2'de imleç yok: kural eylemsizdir, S2b/TD-863).
            IEnumerable<RealtimeSubscription> targets;
            if (outcome.ResyncTargets.Count > 0 || outcome.ResyncInputCorrelated) targets = outcome.ResyncTargets;
            else if (frame.RequestId.HasValue) targets = new RealtimeSubscription[0];
            else
            {
                var durable = new List<RealtimeSubscription>();
                foreach (var subscription in _subscriptions)
                {
                    if (subscription.Cursor.HasValue) durable.Add(subscription);
                }
                targets = durable;
            }
            foreach (var subscription in new List<RealtimeSubscription>(targets))
            {
                if (outcome.RetriedJoins.Contains(subscription) || subscription.StateLocked == RealtimeSubscriptionState.Stale || outcome.ExhaustedResync.Contains(subscription)) continue;
                RequestFullResyncLocked(subscription);
            }
        }

        private void RequestFullResyncLocked(RealtimeSubscription subscription)
        {
            if (_disposed || !_subscriptions.Contains(subscription) || subscription.StateLocked == RealtimeSubscriptionState.Stale || subscription.Leaving) return;
            if (!subscription.BeginFullResync())
            {
                FailRecoveryLocked(subscription, new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_resync_exhausted", "realtime.resync"));
                return;
            }
            subscription.MarkRecovering();
            ObserveJoinAgain(subscription, JoinAgainLocked(subscription, true));
        }

        private void FailRecoveryLocked(RealtimeSubscription subscription, OpenPlayException error)
        {
            subscription.MarkStale(error);
            if (_subscriptions.Remove(subscription)) RememberTombstoneLocked(subscription.Id);
        }

        // ------------------------------------------------------------------ yeniden katılma

        private Task JoinAgainLocked(RealtimeSubscription subscription, bool fullResync)
        {
            if (_joinFlights.TryGetValue(subscription, out var flight)) return flight;
            var operation = JoinAgainOnceAsync(subscription, fullResync);
            _joinFlights[subscription] = operation;
            operation.ContinueWith(
                t =>
                {
                    var ignored = t.Exception;
                    lock (_gate)
                    {
                        if (_joinFlights.TryGetValue(subscription, out var current) && ReferenceEquals(current, operation)) _joinFlights.Remove(subscription);
                    }
                },
                TaskContinuationOptions.ExecuteSynchronously);
            return operation;
        }

        private async Task JoinAgainOnceAsync(RealtimeSubscription subscription, bool fullResync)
        {
            Link link;
            Guid requestId;
            Task send;
            TaskCompletionSource<RealtimeSubscription> joined;
            lock (_gate)
            {
                if (subscription.StateLocked == RealtimeSubscriptionState.Stale || subscription.Leaving) throw new OpenPlayException(ErrorKind.Disposed, null, 0, null, "realtime.recovery");
                link = _link;
                if (link == null || !link.Authenticated) throw new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_not_ready", "realtime.recovery");
                subscription.MarkRecovering();
                requestId = NewRequestId();
                var wire = _frames.EncodeJoin(requestId, subscription.Module.PluginId, subscription.Module.ModuleId, subscription.Target, null);
                joined = new TaskCompletionSource<RealtimeSubscription>(TaskCreationOptions.RunContinuationsAsynchronously);
                _joins[requestId] = new PendingJoin { RequestId = requestId, Module = subscription.Module, Target = subscription.Target, Existing = subscription, FullResync = fullResync, Source = joined };
                send = SendFrameAsync(link, ClientFrameKind.Join, wire);
            }
            try
            {
                await send;
            }
            catch (Exception error)
            {
                lock (_gate) _joins.Remove(requestId);
                throw Normalize(error, "realtime.recovery");
            }
            await joined.Task;
            AssertRecoveryAlive(subscription, link);
            await WaitForRecoveryAsync(subscription);
            AssertRecoveryAlive(subscription, link);
        }

        /// <summary>Waits until the subscription can be written to; fails when the join does not finish.</summary>
        internal Task WaitUntilLiveAsync(RealtimeSubscription subscription, CancellationToken cancellationToken)
        {
            return WithCancellation(WaitForRecoveryAsync(subscription), cancellationToken);
        }

        private Task WaitForRecoveryAsync(RealtimeSubscription subscription)
        {
            lock (_gate) return subscription.WaitForRecovery();
        }

        private void AssertRecoveryAlive(RealtimeSubscription subscription, Link link)
        {
            lock (_gate)
            {
                if (_disposed || !_subscriptions.Contains(subscription)) throw new OpenPlayException(ErrorKind.Disposed, null, 0, null, "realtime.recovery");
                if (!ReferenceEquals(_link, link) || link.Dead) throw new OpenPlayException(ErrorKind.Realtime, null, 0, "realtime_recovery_interrupted", "realtime.recovery");
            }
        }

        /// <summary>Kurtarma çabasının sonucunu gözlemler: terminal hata (kimlik, sözleşme, sürüm) aboneliği bitirir, diğeri yeniden kurtarmaya bırakır.</summary>
        private void ObserveJoinAgain(RealtimeSubscription subscription, Task operation)
        {
            operation.ContinueWith(
                t =>
                {
                    if (!t.IsFaulted) return;
                    var safe = Normalize(t.Exception.InnerException, "realtime.recovery");
                    lock (_gate)
                    {
                        if (IsTerminalRecoveryError(safe)) FailRecoveryLocked(subscription, safe);
                        else if (subscription.StateLocked != RealtimeSubscriptionState.Stale) subscription.MarkRecovering();
                    }
                },
                TaskContinuationOptions.ExecuteSynchronously);
        }

        private static bool IsTerminalRecoveryError(OpenPlayException error)
        {
            return error.Kind == ErrorKind.Auth || error.Kind == ErrorKind.Contract || error.Kind == ErrorKind.UpgradeRequired;
        }

        private void RecoverSubscriptions()
        {
            lock (_gate)
            {
                foreach (var subscription in new List<RealtimeSubscription>(_subscriptions))
                {
                    if (subscription.StateLocked == RealtimeSubscriptionState.Stale || subscription.Leaving) continue;
                    ObserveJoinAgain(subscription, JoinAgainLocked(subscription, false));
                }
            }
        }

        // ------------------------------------------------------------------ bağlantı olaylarına tepkiler (RealtimeClient.cs çağırır)

        private void RejectPendingLocked(OpenPlayException joinLeaveError, OpenPlayException inputError)
        {
            foreach (var join in _joins.Values) join.Source.TrySetException(joinLeaveError);
            _joins.Clear();
            foreach (var leave in _leaves.Values)
            {
                leave.Subscription.CancelLeave();
                leave.Source.TrySetException(joinLeaveError);
            }
            _leaves.Clear();
            FenceInputsLocked(inputError);
        }

        private void FencePendingInputsLocked() => FenceInputsLocked(UnknownInputOutcome());

        private void FenceInputsLocked(OpenPlayException error)
        {
            foreach (var input in _inputs.Values)
            {
                input.Subscription.Window.Exit();
                input.Source.TrySetException(error);
            }
            _inputs.Clear();
        }

        private bool HasWorkLocked() => _subscriptions.Count > 0 || _joins.Count > 0 || _leaves.Count > 0 || _inputs.Count > 0;

        private void MarkSubscriptionsRecoveringLocked()
        {
            foreach (var subscription in _subscriptions) subscription.MarkRecovering();
        }

        private void StaleAllSubscriptionsLocked(OpenPlayException error)
        {
            foreach (var subscription in _subscriptions) subscription.MarkStale(error);
            _subscriptions.Clear();
            _joinFlights.Clear();
        }

        // ------------------------------------------------------------------ yardımcılar

        private Guid NewRequestId() => Guid.Parse(PluginPaths.NewUuid(_random));

        /// <summary>Kilit altında başlatılan, sonucu beklenmeyen bir yeniden katılma gönderimini izler; hata olursa <paramref name="onFailure"/> çağrılır.</summary>
        private void FireSend(Link link, string wire, Action<Exception> onFailure)
        {
            SendFrameAsync(link, ClientFrameKind.Join, wire).ContinueWith(
                t =>
                {
                    if (t.IsFaulted) onFailure(t.Exception.InnerException);
                },
                TaskContinuationOptions.ExecuteSynchronously);
        }

        /// <summary>Çerçevenin aboneliğini bulur; yakın zamanda bırakılmış kimlik için <c>null</c> (geç çerçeve düşer); bilinmeyen kimlik protokol hatasıdır.</summary>
        private RealtimeSubscription SubscriptionForFrameLocked(Guid id)
        {
            foreach (var subscription in _subscriptions)
            {
                if (subscription.Id == id) return subscription;
            }
            var now = _scheduler.NowMs;
            for (var i = 0; i < _tombstones.Count; i++)
            {
                if (_tombstones[i].Key != id) continue;
                if (_tombstones[i].Value > now) return null;
                _tombstones.RemoveAt(i);
                break;
            }
            throw new OpenPlayException(ErrorKind.Contract, null, 0, "realtime_subscription_unknown", OpSocket);
        }

        private void RememberTombstoneLocked(Guid id)
        {
            var now = _scheduler.NowMs;
            _tombstones.RemoveAll(t => t.Value <= now || t.Key == id);
            while (_tombstones.Count >= MaxSubscriptionTombstones) _tombstones.RemoveAt(0);
            _tombstones.Add(new KeyValuePair<Guid, long>(id, now + SubscriptionTombstoneTtlMs));
        }
    }
}
