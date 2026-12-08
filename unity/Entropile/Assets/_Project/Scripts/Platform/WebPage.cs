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

        [DllImport("__Internal")] static extern void EntropileSaveOnHide(string gameObject, string method);
        /// <summary>When the tab is hidden or closed, the page calls <paramref name="method"/> on <paramref name="gameObject"/>.</summary>
        public static void SaveOnHide(string gameObject, string method) { try { EntropileSaveOnHide(gameObject, method); } catch { } }
#else
        public static void FullWindow() { }
        public static void SaveOnHide(string gameObject, string method) { }
#endif
    }
}
