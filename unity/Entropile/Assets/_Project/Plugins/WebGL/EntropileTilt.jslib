// Phone motion for the endless Sky in the WebGL build (Platform/Tilt.cs, WebTilt). The gyroscope's
// rotation rate (devicemotion) is integrated here, between Unity frames, into two endless angles in
// degrees: x = turned right, y = tilted up, in screen axes.
//
// iOS Safari (13+) only sends motion after DeviceMotionEvent.requestPermission() was called inside a
// real user gesture. Unity handles touches a frame later, and its canvas cancels the touches, so a tap
// on the game is not a reliable gesture: a small HTML pill over the canvas ("allow motion") carries
// the request in its own touchend / click. A request refused as "no gesture" keeps the pill up; only
// the player's own answer counts. The pill shows only on touch devices, only once the game runs (the
// root starts tilt after the splash), and not again after the player closed it or said no, until they
// switch "Look around" on again in Settings (askAgain). Once readings arrive the pill says so and fades.
//
// For checking in a browser console: window.entropileTilt holds the state and the angles.
// State: 0 no motion API, 1 listening (no reading yet), 2 waiting for a tap to ask, 3 denied, 4 readings arrive, 5 off.
var EntropileTiltLib = {
  $EntropileTiltData: { x: 0, y: 0, state: 5, last: 0, events: 0, listener: null, pill: null, label: null, close: null, asking: false },

  EntropileTiltStart: function (askAgain) {
    var T = EntropileTiltData;
    if (typeof window === "undefined" || typeof document === "undefined") { T.state = 0; return 0; }
    window.entropileTilt = T;
    var KEY = "entropile.motion.closed";
    var store = function (v) { try { if (v) localStorage.setItem(KEY, "1"); else localStorage.removeItem(KEY); } catch (e) { } };
    var closed = function () { try { return localStorage.getItem(KEY) === "1"; } catch (e) { return false; } };
    if (askAgain) store(false);
    if (T.state === 1 || T.state === 4) return T.state;
    if (typeof DeviceMotionEvent === "undefined") { T.state = 0; return 0; }
    var touch = ("ontouchstart" in window) || (navigator.maxTouchPoints || 0) > 0;

    var hidePill = function () { if (T.pill) T.pill.style.display = "none"; };
    var say = function (text, ms) {
      if (!T.pill) return;
      T.label.textContent = text;
      T.close.style.display = "none";
      T.pill.style.display = "flex";
      setTimeout(hidePill, ms);
    };
    if (!T.listener) {
      T.listener = function (e) {
        var r = e.rotationRate;
        if (!r || (r.beta == null && r.gamma == null)) return;
        var now = performance.now();
        var dt = T.last ? (now - T.last) / 1000 : 0;
        T.last = now;
        if (dt > 0.2) dt = 0;                       // a gap (tab hidden, phone asleep): no jump
        var b = r.beta || 0, g = r.gamma || 0;      // deg/s about the device's x (across) and y (up) axes
        var ang = 0;
        if (screen.orientation && typeof screen.orientation.angle === "number") ang = screen.orientation.angle;
        else if (typeof window.orientation === "number") ang = window.orientation;
        ang = ((ang % 360) + 360) % 360;
        var sx, sy;                                 // about the screen's across and up axes
        if (ang === 90) { sx = -g; sy = b; }
        else if (ang === 180) { sx = -b; sy = -g; }
        else if (ang === 270) { sx = g; sy = -b; }
        else { sx = b; sy = g; }
        T.x += -sy * dt;                            // turning about the up axis to the left is positive: look left
        T.y += sx * dt;                             // tilting the top away is positive: look up
        T.events++;
        T.state = 4;
      };
    }
    var listen = function (confirm) {
      T.last = 0;
      window.addEventListener("devicemotion", T.listener);
      if (T.state !== 4) T.state = 1;
      if (confirm) setTimeout(function () {
        if (T.state === 4) say("✦ motion on · turn your phone to look around", 3500);
        else say("no motion readings from this device · drag the sky instead", 4500);
      }, 1200);
    };
    // must run synchronously inside the gesture's own handler
    var ask = function () {
      if (T.state !== 2 || T.asking) return;
      var p;
      try { p = DeviceMotionEvent.requestPermission(); } catch (e) { return; }   // not a gesture: wait for the next
      T.asking = true;
      p.then(function (answer) {
        T.asking = false;
        if (T.state !== 2) return;
        if (answer === "granted") { T.granted = true; hidePill(); listen(true); }
        else { T.state = 3; store(true); say("motion declined · drag the sky instead", 3500); }
      }).catch(function () { T.asking = false; });  // refused as no gesture: the pill stays for a real tap
    };
    T.hidePill = hidePill;

    if (typeof DeviceMotionEvent.requestPermission !== "function" || T.granted) { listen(false); return T.state; }

    T.state = 2;
    if (!touch || closed()) { hidePill(); return 2; }     // no pill on a desktop, nor after "not now" / "no"
    if (!T.pill && document.body) {
      var pill = document.createElement("div");
      pill.setAttribute("role", "button");
      pill.style.cssText = "position:fixed;z-index:2147483000;left:50%;transform:translateX(-50%);" +
        "top:calc(env(safe-area-inset-top, 0px) + 14px);display:flex;align-items:center;gap:10px;" +
        "padding:10px 8px 10px 16px;border-radius:22px;background:rgba(18,16,26,0.92);" +
        "border:1px solid rgba(242,196,109,0.7);color:#f2c46d;font:600 15px -apple-system,system-ui,sans-serif;" +
        "letter-spacing:0.3px;-webkit-user-select:none;user-select:none;cursor:pointer;white-space:nowrap;" +
        "box-shadow:0 0 18px rgba(242,196,109,0.25);touch-action:manipulation;";
      var label = document.createElement("span");
      var close = document.createElement("span");
      close.textContent = "×";
      close.style.cssText = "padding:4px 8px;color:#9a97a3;font-size:20px;line-height:14px;";
      pill.appendChild(label);
      pill.appendChild(close);
      var onTap = function (e) {
        e.stopPropagation();
        if (e.type === "touchend") e.preventDefault();   // no second (click) round
        if (e.target === close) { hidePill(); store(true); return; }   // not now: Settings brings it back
        ask();
      };
      pill.addEventListener("touchend", onTap, false);
      pill.addEventListener("click", onTap, false);
      document.body.appendChild(pill);
      T.pill = pill; T.label = label; T.close = close;
    }
    if (T.pill) {
      T.label.textContent = "✦ tap to allow motion · look around";
      T.close.style.display = "";
      T.pill.style.display = "flex";
    }
    return 2;
  },

  EntropileTiltStop: function () {
    var T = EntropileTiltData;
    if (T.listener) window.removeEventListener("devicemotion", T.listener);
    if (T.hidePill) T.hidePill();
    if (T.state !== 0 && T.state !== 3) T.state = 5;
  },

  EntropileTiltState: function () { return EntropileTiltData.state; },
  EntropileTiltX: function () { return EntropileTiltData.x; },
  EntropileTiltY: function () { return EntropileTiltData.y; }
};
autoAddDeps(EntropileTiltLib, "$EntropileTiltData");
mergeInto(LibraryManager.library, EntropileTiltLib);
