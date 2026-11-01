using System;
using System.Collections.Generic;
using OpenPlay.Support;

namespace OpenPlay.Browser
{
    /// <summary>
    /// Zamanı ve zamanlayıcıları ana makineden (<see cref="IHostTimers"/>) alan <see cref="IScheduler"/> (SPEC-0198 P39, DESIGN §12.86).
    ///
    /// <para><b>Neden yazıldı:</b> <see cref="PumpedScheduler"/> her karede pompalanır; gizli WebGL sekmesinde kare yoktur ve kalp atışı ile zaman
    /// aşımları durur (TD-873). Bu sınıf her geri çağrı için TEK ana makine zamanlayıcısı (<c>setTimeout</c>) kurar; süre dolunca ana makine
    /// <see cref="Fire"/>'ı çağırır. Kare, <c>Update</c> ya da pompa gerekmez; mantık Unity'siz olduğundan <c>dotnet test</c> ile sınanır.</para>
    ///
    /// <para><b>Sözleşme:</b> bir geri çağrı en fazla bir kez çalışır; <c>Dispose</c> edilen zamanlayıcı ana makinede kaldırılır ve geç gelen
    /// <see cref="Fire"/> hiçbir şey yapmaz. Sıfır/negatif gecikme de eşzamanlı çalışmaz, ana makinenin bir sonraki turunda koşar. Gecikme
    /// <see cref="int.MaxValue"/> ms'e sıkıştırılır (JS <c>setTimeout</c> sınırı). Bekleyen belirteçler (token) benzersizdir ve pozitiftir.
    /// Bir geri çağrının istisnası diğer zamanlayıcıları ve ana makinenin çağrısını bozmaz; <see cref="OnCallbackError"/> ile bildirilir.
    /// Bütün üyeler iş parçacığı güvenlidir; geri çağrılar kilit dışında koşar.</para>
    /// </summary>
    public sealed class HostTimerScheduler : IScheduler
    {
        private sealed class Entry : IDisposable
        {
            private readonly HostTimerScheduler _owner;
            internal readonly int Token;
            internal Action Callback;
            internal int Handle;

            internal Entry(HostTimerScheduler owner, int token, Action callback)
            {
                _owner = owner;
                Token = token;
                Callback = callback;
            }

            public void Dispose() => _owner.Cancel(this);
        }

        private readonly IHostTimers _host;
        private readonly object _gate = new object();
        private readonly Dictionary<int, Entry> _entries = new Dictionary<int, Entry>();
        private int _nextToken = 1;

        /// <summary>Zamanlayıcıyı ana makineye bağlar.</summary>
        /// <param name="host">Ana makinenin saat ve zamanlayıcı dikişi; boş olamaz.</param>
        /// <exception cref="ArgumentNullException"><paramref name="host"/> <c>null</c> ise.</exception>
        public HostTimerScheduler(IHostTimers host)
        {
            _host = host ?? throw new ArgumentNullException(nameof(host));
        }

        /// <summary>Ana makinenin monoton saati (ms); sistem saati DEĞİLDİR.</summary>
        public long NowMs => _host.NowMs;

        /// <summary>Henüz tetiklenmemiş ve iptal edilmemiş geri çağrı sayısı.</summary>
        public int PendingCount
        {
            get { lock (_gate) return _entries.Count; }
        }

        /// <summary>
        /// Bir geri çağrının istisnası fırlatıldığında çağrılır (Unity'de günlüğe yazar); atanmamışsa istisna yutulur ama diğer zamanlayıcılar etkilenmez.
        /// Bildirimin kendisi atarsa yutulur.
        /// </summary>
        public Action<Exception> OnCallbackError { get; set; }

        /// <inheritdoc />
        public IDisposable Schedule(TimeSpan delay, Action callback)
        {
            if (callback == null) throw new ArgumentNullException(nameof(callback));
            var delayMs = ToHostDelayMs(delay);
            Entry entry;
            lock (_gate)
            {
                entry = new Entry(this, AllocateTokenLocked(), callback);
                _entries.Add(entry.Token, entry);
            }
            try
            {
                // Giriş ana makine çağrısından ÖNCE kayıtlıdır: ana makine eşzamanlı tetiklese bile Fire onu bulur.
                var handle = _host.SetTimeout(delayMs, entry.Token);
                lock (_gate) entry.Handle = handle;
            }
            catch
            {
                lock (_gate) _entries.Remove(entry.Token);
                throw;
            }
            return entry;
        }

        /// <summary>
        /// Ana makine bir zamanlayıcının süresinin dolduğunu bildirir; ilgili geri çağrıyı bir kez çalıştırır.
        ///
        /// <para><b>Neden yazıldı:</b> WebGL'de JS <c>setTimeout</c> geri çağrısı bu yöntemi (köprü üzerinden) çağırır; kare gerekmez.</para>
        /// </summary>
        /// <param name="token"><see cref="IHostTimers.SetTimeout"/>'a verilen belirteç; bilinmeyen, iptal edilmiş ya da zaten çalışmış belirteç yok sayılır.</param>
        public void Fire(int token)
        {
            Action callback;
            lock (_gate)
            {
                if (!_entries.TryGetValue(token, out var entry)) return;
                _entries.Remove(token);
                callback = entry.Callback;
                entry.Callback = null;
            }
            if (callback == null) return;
            try
            {
                callback();
            }
            catch (Exception error)
            {
                try { OnCallbackError?.Invoke(error); } catch (Exception) { /* bildirim ana makine çağrısını bozmamalı */ }
            }
        }

        /// <summary>Sınama: belirteç sayacını verilen değerden sürdürür (taşma/sarma sınaması için).</summary>
        /// <param name="next">Sıradaki belirteç adayı.</param>
        internal void SeedTokenForTest(int next)
        {
            lock (_gate) _nextToken = next;
        }

        private void Cancel(Entry entry)
        {
            int handle;
            lock (_gate)
            {
                if (!_entries.TryGetValue(entry.Token, out var current) || !ReferenceEquals(current, entry)) return;
                _entries.Remove(entry.Token);
                entry.Callback = null;
                handle = entry.Handle;
            }
            _host.ClearTimeout(handle);
        }

        private int AllocateTokenLocked()
        {
            while (true)
            {
                var token = _nextToken;
                _nextToken = token == int.MaxValue ? 1 : token + 1;
                if (token > 0 && !_entries.ContainsKey(token)) return token;
            }
        }

        private static long ToHostDelayMs(TimeSpan delay)
        {
            if (delay <= TimeSpan.Zero) return 0;
            var ms = Math.Ceiling(delay.TotalMilliseconds);
            return ms >= int.MaxValue ? int.MaxValue : (long)ms;
        }
    }
}
