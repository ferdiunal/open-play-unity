// The idea is Mirror's LatencySimulation (MIT), rewritten for a stream. See Runtime/THIRD-PARTY-NOTICES.md in this package.
#if UNITY_EDITOR || DEVELOPMENT_BUILD || OPENPLAY_SIMULATED_LINK
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenPlay.Support;
using OpenPlay.Transport;

namespace OpenPlay.Net
{
    /// <summary>A realtime socket on a bad line; not part of a release build. The game sets it up with <see cref="LinkSimulation"/>.</summary>
    internal sealed class SimulatedRealtimeSocket : IRealtimeSocket
    {
        private readonly object _gate = new object();
        private readonly IRealtimeSocket _inner;
        private readonly LinkSimulation _settings;
        private readonly IScheduler _scheduler;
        private readonly Lane _outbound;
        private readonly Lane _inbound;
        private readonly Queue<SocketMessage> _ready = new Queue<SocketMessage>();
        private readonly CancellationTokenSource _reading = new CancellationTokenSource();
        private TaskCompletionSource<SocketMessage> _waiter;
        private SocketMessage _closed;
        private OpenPlayException _failure;
        private Task _sending = Task.CompletedTask;
        private ulong _random;
        private bool _open;

        internal SimulatedRealtimeSocket(IRealtimeSocket inner, LinkSimulation settings, IScheduler scheduler, ulong seed)
        {
            _inner = inner;
            _settings = settings;
            _scheduler = scheduler;
            _random = seed;
            _outbound = new Lane(this, text => _sending = SendAfterAsync(_sending, text));
            _inbound = new Lane(this, text => PushLocked(SocketMessage.FromText(text)));
        }

        public async Task ConnectAsync(RealtimeConnectRequest request, CancellationToken cancellationToken)
        {
            await _inner.ConnectAsync(request, cancellationToken);
            lock (_gate) _open = true;
            _ = ReadAsync();
        }

        public Task SendTextAsync(string text, CancellationToken cancellationToken)
        {
            lock (_gate)
            {
                if (!_open) return Task.FromException(new OpenPlayException(ErrorKind.Realtime, null, 0, "ws_not_open", "realtime.simulated"));
                _outbound.PutLocked(text);
            }
            return Task.CompletedTask;
        }

        public async Task<SocketMessage> ReceiveAsync(CancellationToken cancellationToken)
        {
            TaskCompletionSource<SocketMessage> waiter;
            lock (_gate)
            {
                if (_ready.Count > 0) return _ready.Dequeue();
                if (_failure != null) throw _failure;
                if (_closed != null) return _closed;
                waiter = new TaskCompletionSource<SocketMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
                _waiter = waiter;
            }
            using (cancellationToken.Register(() => waiter.TrySetCanceled(cancellationToken))) return await waiter.Task;
        }

        public Task CloseAsync(int code, string reason, CancellationToken cancellationToken)
        {
            lock (_gate) StopLocked();
            return _inner.CloseAsync(code, reason, cancellationToken);
        }

        public void Abort()
        {
            lock (_gate) StopLocked();
            _inner.Abort();
        }

        private async Task ReadAsync()
        {
            try
            {
                while (true)
                {
                    var message = await _inner.ReceiveAsync(_reading.Token);
                    lock (_gate)
                    {
                        if (message.Kind == SocketMessageKind.Text)
                        {
                            if (_open) _inbound.PutLocked(message.Text);
                            continue;
                        }
                        // What is still on its way is lost; the close itself is not delayed.
                        StopLocked();
                        _closed = message;
                        PushLocked(message);
                        return;
                    }
                }
            }
            catch (Exception error)
            {
                lock (_gate)
                {
                    StopLocked();
                    _failure = error as OpenPlayException ?? new OpenPlayException(ErrorKind.Realtime, null, 0, "ws_receive_failed", "realtime.simulated");
                    var waiter = _waiter;
                    _waiter = null;
                    if (waiter != null) waiter.TrySetException(_failure);
                }
            }
        }

        private async Task SendAfterAsync(Task previous, string text)
        {
            await previous;
            try
            {
                await _inner.SendTextAsync(text, CancellationToken.None);
            }
            catch (Exception)
            {
                // The line broke while the message was on its way; reading reports it.
            }
        }

        private void PushLocked(SocketMessage message)
        {
            var waiter = _waiter;
            _waiter = null;
            if (waiter != null && waiter.TrySetResult(message)) return;
            if (message.Kind == SocketMessageKind.Text) _ready.Enqueue(message);
        }

        private void StopLocked()
        {
            _open = false;
            _outbound.ClearLocked();
            _inbound.ClearLocked();
        }

        private long DelayLocked()
        {
            long delay = _settings.LatencyMs;
            if (_settings.JitterMs > 0) delay += (long)(NextLocked() % (ulong)(_settings.JitterMs + 1));
            if (_settings.LossPercent > 0 && NextLocked() % 100 < (ulong)_settings.LossPercent) delay += _settings.RetransmitMs;
            return delay;
        }

        /// <summary>SplitMix64: small, and the same numbers on every platform.</summary>
        private ulong NextLocked()
        {
            unchecked
            {
                _random += 0x9E3779B97F4A7C15UL;
                var z = _random;
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }

        /// <summary>The messages on their way in one direction, in order; one never overtakes the one before it.</summary>
        private sealed class Lane
        {
            private readonly SimulatedRealtimeSocket _owner;
            private readonly Action<string> _deliver;
            private readonly Queue<KeyValuePair<long, string>> _items = new Queue<KeyValuePair<long, string>>();
            private IDisposable _timer;
            private long _lastDue;

            internal Lane(SimulatedRealtimeSocket owner, Action<string> deliver)
            {
                _owner = owner;
                _deliver = deliver;
            }

            internal void PutLocked(string text)
            {
                var now = _owner._scheduler.NowMs;
                var due = Math.Max(now + _owner.DelayLocked(), _items.Count > 0 ? _lastDue : now);
                _lastDue = due;
                _items.Enqueue(new KeyValuePair<long, string>(due, text));
                FlushLocked();
            }

            internal void ClearLocked()
            {
                _items.Clear();
                if (_timer != null) _timer.Dispose();
                _timer = null;
            }

            private void OnDue()
            {
                lock (_owner._gate)
                {
                    _timer = null;
                    FlushLocked();
                }
            }

            private void FlushLocked()
            {
                var now = _owner._scheduler.NowMs;
                while (_items.Count > 0 && _items.Peek().Key <= now) _deliver(_items.Dequeue().Value);
                if (_items.Count > 0 && _timer == null) _timer = _owner._scheduler.Schedule(TimeSpan.FromMilliseconds(_items.Peek().Key - now), OnDue);
            }
        }
    }
}
#endif
