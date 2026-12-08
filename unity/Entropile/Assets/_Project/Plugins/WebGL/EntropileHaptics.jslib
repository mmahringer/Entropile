// navigator.vibrate for the WebGL build (Platform/Haptics.cs, WebHaptics). Silently does nothing where
// the browser has no vibration (desktop, iOS Safari).
mergeInto(LibraryManager.library, {
  EntropileVibrate: function (pattern) {
    try {
      var s = UTF8ToString(pattern);
      if (typeof navigator !== "undefined" && navigator.vibrate) navigator.vibrate(s.split(",").map(Number));
    } catch (e) {}
  }
});
