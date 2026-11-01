// SPEC-0198 S3.2 (CHG-0810, Görev 7): Open Play C# SDK'sının WebGL köprüsü: tarayıcı WebSocket'i, `setTimeout` zamanlayıcısı ve `performance.now()` saati.
//
// Neden var: WebGL'de `System.Net.WebSockets` çalışmaz ve gizli sekmede kare döngüsü durur (TD-873). Soketi ve kalp atışı zamanlayıcısını tarayıcının kendi
// çalışma zamanına taşımak, gizli sekmede de (kısılmış olarak) kalp atışının sürmesini sağlar. Mantık C# tarafında Unity'siz yaşar
// (`BridgedRealtimeSocket`, `HostTimerScheduler`; `dotnet test` ile sınanır); bu dosya yalnız ince köprüdür ve `tools~/jslib_tests` altında Node ile sınanır.
// Kalıp: S1 sondasının (`spike~/UnityProbe/Assets/Plugins/WebGL/ProbeWebSocket.jslib`) dize ayırma kalıbı (`_malloc` + `stringToUTF8`) ile Unity'nin kendi
// jslib'lerindeki paylaşımlı durum kalıbı (`$Durum` + `autoAddDeps`); geri çağrılar S1'in yoklamasının yerine bildirimdir.
//
// Sözleşme (P40, DESIGN §12.86):
// - Kimlikler pozitif ve artandır; bir kimlik kapanıştan ya da `Abort`'tan sonra SERBEST BIRAKILIR ve YENİDEN KULLANILMAZ; serbest kimliğin geç olayları düşer.
// - Olaylar yalnız bildirir: ileti metni JS'de kuyruktadır, C# `OpenPlayWs_TakeMessage(id)` ile çeker (dize `_malloc` ile ayrılır, çağıran/Unity serbest bırakır).
//   Geri çağrılara geçen dizeler (alt protokol, kapanış nedeni) çağrıdan hemen sonra burada `_free` edilir.
// - Tarayıcı ikili çerçeveyi ya da > 256 KiB iletiyi kuyruğa ALMAZ: ikili hata olarak bildirilir; aşımda soket 1000 ile kapatılır (tarayıcı istemciden 1009 kabul etmez)
//   ve C#'a kapanış 1009 olarak bildirilir (`BridgedRealtimeSocket` aynı kuralı kendi tarafında da uygular).
// - `Origin` parametresi YOK: tarayıcı sayfa `Origin`'ini kendisi koyar. Zamanlayıcı yalnız `setTimeout`'a dayanır; çizim ya da sayfa görünürlüğü olayına bağlı değildir.
// - Geri çağrılar kaydedilmeden gelen olay bırakılır ve `eventsDropped` ile sayılır (ara belleğe alınmaz; belirleyici).
// - `window.__openplayBridge`: yalnız-okunur sayaçlar (`wsSent`, `pingSent`, `lastSendAtMs`, `timerFires`, `eventsDropped`, `openSockets`); e2e gizli sekme kanıtı içindir.
// - Geri çağrı çağrısı tek yardımcıdan (`invoke`) geçer; işlev işaretçisi yolu ilk WebGL derlemesinde çalışmazsa değişiklik yalnız oradadır.
var LibraryOpenPlayWebGl = {
  $OpenPlayBridge: {
    next: 1,
    nextTimer: 1,
    sockets: {},
    timers: {},
    callbacks: null,
    timerCallback: 0,
    installed: false,
    stats: { wsSent: 0, pingSent: 0, lastSendAtMs: 0, timerFires: 0, eventsDropped: 0 },

    // `window.__openplayBridge` yalnız-okunur görünümünü bir kez kurar.
    install: function () {
      if (this.installed) return;
      this.installed = true;
      var self = this;
      var view = {};
      ['wsSent', 'pingSent', 'lastSendAtMs', 'timerFires', 'eventsDropped'].forEach(function (name) {
        Object.defineProperty(view, name, { enumerable: true, get: function () { return self.stats[name]; } });
      });
      Object.defineProperty(view, 'openSockets', { enumerable: true, get: function () { return Object.keys(self.sockets).length; } });
      Object.freeze(view);
      Object.defineProperty(window, '__openplayBridge', { value: view, writable: false, configurable: false, enumerable: false });
    },

    // Dizeyi `_malloc` ile ayırır (S1 kalıbı); çağıran serbest bırakır.
    alloc: function (s) {
      var n = lengthBytesUTF8(s) + 1;
      var p = _malloc(n);
      stringToUTF8(s, p, n);
      return p;
    },

    // Geri çağrı çağrısının TEK yeri. kind: 'open' (id, dizge), 'message' (id), 'close' (id, kod, dizge), 'error' (id).
    invoke: function (kind, id, a, b) {
      var cb = this.callbacks && this.callbacks[kind];
      if (!cb) {
        this.stats.eventsDropped++;
        return;
      }
      var ptr = 0;
      try {
        if (kind === 'open') {
          ptr = this.alloc(a);
          {{{ makeDynCall('vii', 'cb') }}}(id, ptr);
        } else if (kind === 'message') {
          {{{ makeDynCall('vi', 'cb') }}}(id);
        } else if (kind === 'close') {
          ptr = this.alloc(b);
          {{{ makeDynCall('viii', 'cb') }}}(id, a, ptr);
        } else {
          {{{ makeDynCall('vi', 'cb') }}}(id);
        }
      } finally {
        if (ptr) _free(ptr);
      }
    },

    // Kimliği serbest bırakır (yeniden kullanılmaz).
    release: function (id) {
      delete this.sockets[id];
    },

    // Kimlik hâlâ bu kayıtta mı (serbest kimliğin geç olayları düşer).
    live: function (id, entry) {
      return this.sockets[id] === entry;
    }
  },

  // `OpenPlayWs_Create(altProtokol)`: kimlik ayırır (henüz bağlanmaz). Boş alt protokol teklifsiz demektir.
  OpenPlayWs_Create: function (subProtocolPtr) {
    OpenPlayBridge.install();
    var id = OpenPlayBridge.next++;
    OpenPlayBridge.sockets[id] = { ws: null, sub: UTF8ToString(subProtocolPtr), queue: [] };
    return id;
  },

  // `OpenPlayWs_Connect(kimlik, url)`: tarayıcı WebSocket'ini açar; sonuç olaylarla gelir.
  OpenPlayWs_Connect: function (id, urlPtr) {
    OpenPlayBridge.install();
    var B = OpenPlayBridge;
    var entry = B.sockets[id];
    if (!entry || entry.ws) return;
    var url = UTF8ToString(urlPtr);
    var ws;
    try {
      ws = entry.sub ? new WebSocket(url, [entry.sub]) : new WebSocket(url);
    } catch (e) {
      B.release(id);
      B.invoke('error', id);
      B.invoke('close', id, 1006, 'connect_failed');
      return;
    }
    entry.ws = ws;
    ws.onopen = function () {
      if (!B.live(id, entry)) return;
      B.invoke('open', id, ws.protocol || '');
    };
    ws.onmessage = function (ev) {
      if (!B.live(id, entry)) return;
      if (typeof ev.data !== 'string') {
        B.invoke('error', id);
        return;
      }
      if (lengthBytesUTF8(ev.data) > 262144) {
        // Tarayıcı istemciden 1009 göndermeye izin vermez: gerçek kapanış 1000 ile yapılır, 1009 yalnız C#'a bildirilir.
        B.release(id);
        ws.onopen = ws.onmessage = ws.onerror = ws.onclose = null;
        try { ws.close(1000, 'message_too_big'); } catch (e) { /* kapanış zaten sürüyor */ }
        B.invoke('close', id, 1009, 'message_too_big');
        return;
      }
      entry.queue.push(ev.data);
      B.invoke('message', id);
    };
    ws.onerror = function () {
      if (!B.live(id, entry)) return;
      B.invoke('error', id);
    };
    ws.onclose = function (ev) {
      if (!B.live(id, entry)) return;
      B.release(id);
      B.invoke('close', id, ev.code, ev.reason || '');
    };
  },

  // `OpenPlayWs_Send(kimlik, metin)`: 0 kuyruğa alındı, -1 açık değil/bilinmiyor. `Ping` çerçeveleri sayılır (e2e kanıtı).
  OpenPlayWs_Send: function (id, textPtr) {
    OpenPlayBridge.install();
    var B = OpenPlayBridge;
    var entry = B.sockets[id];
    if (!entry || !entry.ws || entry.ws.readyState !== 1) return -1;
    var text = UTF8ToString(textPtr);
    try {
      entry.ws.send(text);
    } catch (e) {
      return -1;
    }
    B.stats.wsSent++;
    B.stats.lastSendAtMs = performance.now();
    if (text.length <= 256 && /"type"\s*:\s*"Ping"/.test(text)) B.stats.pingSent++;
    return 0;
  },

  // `OpenPlayWs_Close(kimlik, kod, neden)`: kapanış el sıkışmasını başlatır; bitişi kapanış olayıyla gelir.
  OpenPlayWs_Close: function (id, code, reasonPtr) {
    OpenPlayBridge.install();
    var B = OpenPlayBridge;
    var entry = B.sockets[id];
    if (!entry) return;
    var reason = UTF8ToString(reasonPtr);
    if (!entry.ws) {
      B.release(id);
      B.invoke('close', id, code, reason);
      return;
    }
    try {
      entry.ws.close(code, reason);
    } catch (e) {
      // Tarayıcı bu kodu kabul etmedi (yalnız 1000 ve 3000-4999 geçerlidir): kodsuz kapat.
      try { entry.ws.close(); } catch (e2) { /* kapanış zaten sürüyor */ }
    }
  },

  // `OpenPlayWs_Abort(kimlik)`: el sıkışmasız keser, kimliği serbest bırakır, bir daha olay göndermez (kapanış olayı da yok).
  OpenPlayWs_Abort: function (id) {
    OpenPlayBridge.install();
    var B = OpenPlayBridge;
    var entry = B.sockets[id];
    if (!entry) return;
    B.release(id);
    if (!entry.ws) return;
    entry.ws.onopen = entry.ws.onmessage = entry.ws.onerror = entry.ws.onclose = null;
    try { entry.ws.close(); } catch (e) { /* zaten kapalı */ }
  },

  // `OpenPlayWs_TakeMessage(kimlik)`: sıradaki iletinin dizesi (`_malloc`); kuyruk boşsa ya da kimlik yoksa 0.
  OpenPlayWs_TakeMessage: function (id) {
    OpenPlayBridge.install();
    var entry = OpenPlayBridge.sockets[id];
    if (!entry || entry.queue.length === 0) return 0;
    return OpenPlayBridge.alloc(entry.queue.shift());
  },

  // `OpenPlayWs_SetCallbacks(açıldı, ileti, kapandı, hata)`: dört işlev işaretçisi (imzalar: vii, vi, viii, vi).
  OpenPlayWs_SetCallbacks: function (onOpen, onMessage, onClose, onError) {
    OpenPlayBridge.install();
    OpenPlayBridge.callbacks = { open: onOpen, message: onMessage, close: onClose, error: onError };
  },

  // `OpenPlayTimer_Set(ms, belirteç)`: `setTimeout` kurar ve tutamak döndürür; süre dolunca kayıtlı geri çağrı `belirteç` ile bir kez çağrılır.
  OpenPlayTimer_Set: function (delayMs, token) {
    OpenPlayBridge.install();
    var B = OpenPlayBridge;
    var handle = B.nextTimer++;
    B.timers[handle] = setTimeout(function () {
      delete B.timers[handle];
      B.stats.timerFires++;
      var cb = B.timerCallback;
      if (!cb) {
        B.stats.eventsDropped++;
        return;
      }
      {{{ makeDynCall('vi', 'cb') }}}(token);
    }, delayMs);
    return handle;
  },

  // `OpenPlayTimer_Clear(tutamak)`: henüz tetiklenmemiş zamanlayıcıyı kaldırır; tetiklenmiş/bilinmeyen tutamak zararsızdır.
  OpenPlayTimer_Clear: function (handle) {
    OpenPlayBridge.install();
    var B = OpenPlayBridge;
    if (!Object.prototype.hasOwnProperty.call(B.timers, handle)) return;
    clearTimeout(B.timers[handle]);
    delete B.timers[handle];
  },

  // `OpenPlayTimer_SetCallback(işlev)`: zamanlayıcı geri çağrısı (imza: vi).
  OpenPlayTimer_SetCallback: function (cb) {
    OpenPlayBridge.install();
    OpenPlayBridge.timerCallback = cb;
  },

  // `OpenPlayClock_NowMs()`: `performance.now()` (ms, kesirli); Unity zamanı gizliyken durabilir, bu saat durmaz.
  OpenPlayClock_NowMs: function () {
    return performance.now();
  },

  // `OpenPlayPage_Origin()`: `window.location.origin` (`_malloc` dizesi).
  OpenPlayPage_Origin: function () {
    OpenPlayBridge.install();
    return OpenPlayBridge.alloc(window.location.origin);
  }
};

autoAddDeps(LibraryOpenPlayWebGl, '$OpenPlayBridge');
mergeInto(LibraryManager.library, LibraryOpenPlayWebGl);
