using System.IO;
using UnityEditor;
using UnityEngine;

namespace Entropile.EditorTools
{
    /// <summary>
    /// balance/balance.json at the repo root is the source of truth (shared with balance_sim.py).
    /// Unity needs it inside Assets as a TextAsset; this copies it in. CI fails if the copy is stale.
    /// </summary>
    public static class BalanceSync
    {
        const string Target = "Assets/_Project/Resources/Definitions/balance.json";

        static string Source => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "..", "balance", "balance.json"));

        [MenuItem("Entropile/Sync balance.json from repo")]
        public static void Sync()
        {
            File.Copy(Source, Target, overwrite: true);
            AssetDatabase.ImportAsset(Target);
            Debug.Log($"Entropile: copied {Source} to {Target}");
        }

        [InitializeOnLoadMethod]
        static void WarnIfStale()
        {
            if (File.Exists(Source) && (!File.Exists(Target) || File.ReadAllText(Source) != File.ReadAllText(Target)))
                Debug.LogWarning("Entropile: Assets/_Project/Resources/Definitions/balance.json differs from balance/balance.json. Run Entropile > Sync balance.json from repo.");
        }
    }
}
