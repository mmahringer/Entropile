// Phone motion for the endless Sky in the WebGL build (Platform/Tilt.cs, WebTilt). The gyroscope's
// rotation rate (devicemotion) is integrated here, between Unity frames, into two endless angles in
// degrees: x = turned right, y = tilted up, in screen axes. iOS Safari (13+) only sends motion after
// DeviceMotionEvent.requestPermission() was called inside a real touch; Unity handles touches a frame
// later, so the request is armed on the page's next touchend / click instead.
// State: 0 no motion API, 1 listening (no reading yet), 2 waiting for a tap to ask, 3 denied, 4 readings arrive, 5 off.
var EntropileTiltLib = {
  $EntropileTiltData: { x: 0, y: 0, state: 5, last: 0, listener: null, arm: null },

  EntropileTiltStart: function () {
    var T = EntropileTiltData;
    if (T.state === 1 || T.state === 2 || T.state === 4) return T.state;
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
    if (typeof DeviceMotionEvent.requestPermission === "function") {
      T.state = 2;
      if (!T.arm) {
        T.arm = function () {
          document.removeEventListener("touchend", T.arm, true);
          document.removeEventListener("click", T.arm, true);
          T.arm = null;
          if (T.state !== 2) return;                // switched off meanwhile
          DeviceMotionEvent.requestPermission().then(function (answer) {
            if (T.state !== 2) return;
            if (answer === "granted") listen(); else T.state = 3;
          }).catch(function () { if (T.state === 2) T.state = 3; });
        };
        document.addEventListener("touchend", T.arm, true);
        document.addEventListener("click", T.arm, true);
      }
      return 2;
    }
    listen();
    return T.state;
  },

  EntropileTiltStop: function () {
    var T = EntropileTiltData;
    if (T.listener) window.removeEventListener("devicemotion", T.listener);
    if (T.arm) {
      document.removeEventListener("touchend", T.arm, true);
      document.removeEventListener("click", T.arm, true);
      T.arm = null;
    }
    if (T.state !== 0 && T.state !== 3) T.state = 5;
  },

  EntropileTiltState: function () { return EntropileTiltData.state; },
  EntropileTiltX: function () { return EntropileTiltData.x; },
  EntropileTiltY: function () { return EntropileTiltData.y; }
};
autoAddDeps(EntropileTiltLib, "$EntropileTiltData");
mergeInto(LibraryManager.library, EntropileTiltLib);
