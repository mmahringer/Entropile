// The page around the WebGL build (Platform/WebPage.cs). Unity's default template draws a fixed 960 x 600 canvas in the
// middle of a desktop browser window, so the portrait game showed as a squashed landscape. This makes the canvas fill
// the window on every device (the template already does that on phones); the UI centres a phone-shaped column in it
// (GameRoot.BuildUi). Unity matches its render size to the canvas's CSS size, also after window resizes.
mergeInto(LibraryManager.library, {
  EntropileFullWindow: function () {
    if (typeof document === "undefined" || document.getElementById("entropile-full-window")) return;
    var s = document.createElement("style");
    s.id = "entropile-full-window";
    s.textContent =
      "html,body{margin:0;padding:0;width:100%;height:100%;overflow:hidden;background:#06070c}" +
      "#unity-container{position:fixed!important;left:0!important;top:0!important;right:0!important;bottom:0!important;" +
      "width:100%!important;height:100%!important;transform:none!important}" +
      "#unity-canvas{width:100%!important;height:100%!important;background:#06070c!important;display:block}" +
      "#unity-footer,#unity-warning{display:none!important}";
    document.head.appendChild(s);
  },

  // A browser never calls OnApplicationQuit, and closing or switching a tab does not always blur the window, so
  // Unity's focus event alone missed saves (an Invariant inscribed just before a reload was lost). When the page is
  // hidden or unloaded, ask the game to save at once; SendMessage runs the C# method synchronously.
  EntropileSaveOnHide: function (objPtr, methodPtr) {
    if (typeof document === "undefined" || typeof window === "undefined") return;
    var obj = UTF8ToString(objPtr), method = UTF8ToString(methodPtr);
    var send = function () {
      try {
        if (typeof SendMessage === "function") SendMessage(obj, method);
        else if (typeof Module !== "undefined" && Module.SendMessage) Module.SendMessage(obj, method);
      } catch (e) { }
    };
    document.addEventListener("visibilitychange", function () { if (document.visibilityState === "hidden") send(); });
    window.addEventListener("pagehide", send);
  }
});
