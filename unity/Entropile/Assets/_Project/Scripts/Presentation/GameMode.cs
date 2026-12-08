using UnityEngine;

namespace Entropile.Presentation
{
    /// <summary>
    /// Which game runs: Outgrow (the rebuilt core, default) or the classic game (kept until it is dropped).
    /// Each keeps its own save; switching destroys the running root and spawns the other.
    /// </summary>
    public static class GameMode
    {
        public const string Key = "entropile.mode";

        public static bool Classic => PlayerPrefs.GetString(Key, "outgrow") == "classic";

        /// <summary>Switches now. <paramref name="remember"/> false (tests) leaves the saved choice alone.</summary>
        public static void Switch(bool classic, bool remember = true)
        {
            if (remember)
            {
                PlayerPrefs.SetString(Key, classic ? "classic" : "outgrow");
                PlayerPrefs.Save();
            }
            var g = Object.FindAnyObjectByType<GameRoot>();
            if (g != null) Object.Destroy(g.gameObject);
            var o = Object.FindAnyObjectByType<Outgrow.OutgrowRoot>();
            if (o != null) { o.SaveNow(); Object.Destroy(o.gameObject); }
            if (classic) GameRoot.Spawn();
            else Outgrow.OutgrowRoot.Spawn();
        }
    }
}
