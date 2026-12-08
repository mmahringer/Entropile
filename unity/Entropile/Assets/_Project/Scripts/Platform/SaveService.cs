using System;
using Entropile.Meta.Save;
using UnityEngine;

namespace Entropile.Platform
{
    /// <summary>The save file under Application.persistentDataPath (atomic, with a backup).</summary>
    public sealed class SaveService
    {
        readonly SaveStore _store = new SaveStore(Application.persistentDataPath);

        public static double NowUnix => (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;

        public void Save(SaveGame g)
        {
            var t0 = Time.realtimeSinceStartupAsDouble;
            _store.Save(g);
            double ms = (Time.realtimeSinceStartupAsDouble - t0) * 1000;
            if (ms > 50) Debug.LogWarning($"Entropile: save took {ms:0} ms (budget 50 ms)");
        }

        /// <summary>Hard reset: the save and its backup are gone; the next launch is a first launch.</summary>
        public void Delete() => _store.Delete();

        public SaveGame Load()
        {
            var g = _store.Load(out var used);
            if (g != null && used == _store.BackupPath) Debug.LogWarning("Entropile: main save unreadable, loaded the backup");
            return g;
        }
    }
}
