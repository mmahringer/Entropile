#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Entropile.Platform
{
    /// <summary>The browser page around the WebGL build (Plugins/WebGL/EntropilePage.jslib). Does nothing elsewhere.</summary>
    public static class WebPage
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void EntropileFullWindow();
        /// <summary>The canvas fills the browser window (the default template's desktop canvas is a fixed 960 x 600).</summary>
        public static void FullWindow() { try { EntropileFullWindow(); } catch { } }
#else
        public static void FullWindow() { }
#endif
    }
}
