// Phone motion for the endless Sky in the WebGL build (Platform/Tilt.cs, WebTilt). The gyroscope's
// rotation rate (devicemotion) is integrated here, between Unity frames, into two endless angles in
// degrees: x = turned right, y = tilted up, in screen axes.
//
// iOS Safari (13+) only sends motion after DeviceMotionEvent.requestPermission() was called inside a
// real user gesture. Unity handles touches a frame later, and its canvas cancels the touches, so a tap
// on the game is not a reliable gesture: a small HTML pill over the canvas ("allow motion") carries
// the request in its own click. A touchend anywhere tries too. A request that fails because it was not
// a gesture keeps the pill up; only the player's "Don't allow" counts as declined.
//
// State: 0 no motion API, 1 listening (no reading yet), 2 waiting for a tap to ask, 3 denied, 4 readings arrive, 5 off.
var EntropileTiltLib = {
  $EntropileTiltData: { x: 0, y: 0, state: 5, last: 0, listener: null, arm: null, pill: null, asking: false },

  EntropileTiltStart: function () {
    var T = EntropileTiltData;
    if (T.state === 1 || T.state === 4) return T.state;
    if (typeof window === "undefined" || typeof DeviceMotionEvent === "undefined") { T.state = 0; return 0; }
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
        T.state = 4;
      };
    }
    var listen = function () { T.last = 0; window.addEventListener("devicemotion", T.listener); if (T.state !== 4) T.state = 1; };
    var hidePill = function () { if (T.pill) T.pill.style.display = "none"; };
    var unarm = function () {
      if (!T.arm) return;
      document.removeEventListener("touchend", T.arm, true);
      document.removeEventListener("click", T.arm, true);
      T.arm = null;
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
        unarm(); hidePill();
        if (answer === "granted") listen(); else T.state = 3;
      }).catch(function () { T.asking = false; });  // refused as no gesture: the pill stays for a real tap
    };
    T.hidePill = hidePill;
    T.unarm = unarm;
    if (typeof DeviceMotionEvent.requestPermission !== "function") { listen(); return T.state; }

    T.state = 2;
    if (!T.arm) {
      T.arm = function (e) {
        var t = e && e.target;
        if (t && t.getAttribute && t.getAttribute("aria-label") === "not now") return;   // the pill's close
        ask();
      };
      document.addEventListener("touchend", T.arm, true);
      document.addEventListener("click", T.arm, true);
    }
    if (!T.pill && document.body) {
      var pill = document.createElement("div");
      pill.setAttribute("role", "button");
      pill.style.cssText = "position:fixed;z-index:2147483000;left:50%;transform:translateX(-50%);" +
        "bottom:calc(env(safe-area-inset-bottom, 0px) + 96px);display:flex;align-items:center;gap:10px;" +
        "padding:9px 8px 9px 16px;border-radius:20px;background:rgba(18,16,26,0.88);" +
        "border:1px solid rgba(242,196,109,0.55);color:#f2c46d;font:600 14px -apple-system,system-ui,sans-serif;" +
        "letter-spacing:0.5px;-webkit-user-select:none;user-select:none;cursor:pointer;white-space:nowrap;";
      var label = document.createElement("span");
      label.textContent = "✦ allow motion to look around";
      var close = document.createElement("span");
      close.textContent = "×";
      close.setAttribute("aria-label", "not now");
      close.style.cssText = "padding:0 8px;color:#9a97a3;font-size:18px;line-height:14px;";
      pill.appendChild(label);
      pill.appendChild(close);
      pill.addEventListener("click", function (e) {
        e.stopPropagation();
        if (e.target === close) { hidePill(); return; }   // not now: Settings brings it back
        ask();
      });
      pill.addEventListener("touchend", function (e) { e.stopPropagation(); }, false);
      document.body.appendChild(pill);
      T.pill = pill;
    }
    if (T.pill) T.pill.style.display = "flex";
    return 2;
  },

  EntropileTiltStop: function () {
    var T = EntropileTiltData;
    if (T.listener) window.removeEventListener("devicemotion", T.listener);
    if (T.unarm) T.unarm();
    if (T.hidePill) T.hidePill();
    if (T.state !== 0 && T.state !== 3) T.state = 5;
  },

  EntropileTiltState: function () { return EntropileTiltData.state; },
  EntropileTiltX: function () { return EntropileTiltData.x; },
  EntropileTiltY: function () { return EntropileTiltData.y; }
};
autoAddDeps(EntropileTiltLib, "$EntropileTiltData");
mergeInto(LibraryManager.library, EntropileTiltLib);
