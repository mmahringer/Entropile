using System;
using System.IO;

namespace Entropile.Meta.Save
{
    /// <summary>
    /// Atomic save files: write to a temp file, keep the previous save as a backup, then move the
    /// temp file into place. Loading falls back to the backup if the main file is missing or corrupt.
    /// Unity's Platform layer passes Application.persistentDataPath.
    /// </summary>
    public sealed class SaveStore
    {
        readonly string _path, _tmp, _bak;

        public SaveStore(string directory, string name = "entropile.save.json")
        {
            Directory.CreateDirectory(directory);
            _path = Path.Combine(directory, name);
            _tmp = _path + ".tmp";
            _bak = _path + ".bak";
        }

        public string MainPath => _path;
        public string BackupPath => _bak;

        public void Save(SaveGame g)
        {
            File.WriteAllText(_tmp, SaveSerializer.Write(g));
            if (File.Exists(_path))
            {
                if (File.Exists(_bak)) File.Delete(_bak);
                File.Move(_path, _bak);
            }
            File.Move(_tmp, _path);
        }

        /// <summary>Hard reset: removes the save, its backup and any half-written temp file. The next
        /// Load returns null, as on a first launch.</summary>
        public void Delete()
        {
            foreach (var p in new[] { _path, _bak, _tmp })
                if (File.Exists(p)) File.Delete(p);
        }

        /// <summary>The newest readable save, or null for a first launch.</summary>
        public SaveGame Load(out string usedPath)
        {
            foreach (var p in new[] { _path, _bak })
            {
                if (!File.Exists(p)) continue;
                try
                {
                    var g = SaveSerializer.Read(File.ReadAllText(p));
                    usedPath = p;
                    return g;
                }
                catch (Exception e) when (e is FormatException || e is InvalidCastException || e is System.Collections.Generic.KeyNotFoundException
                                          || e is IndexOutOfRangeException || e is ArgumentOutOfRangeException || e is NullReferenceException)
                {
                    // corrupt: try the backup
                }
            }
            usedPath = null;
            return null;
        }
    }
}
