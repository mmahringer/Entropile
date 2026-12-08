using Entropile.Core.Util;

namespace Entropile.Core.Outgrow
{
    /// <summary>Names for the civilizations that live on the worlds the player seeded.</summary>
    public static class Names
    {
        static readonly string[] Syllables = { "va", "el", "os", "ar", "ith", "un", "ka", "mi", "ra", "tho", "sel", "qu", "an", "ve", "lo", "ri", "sa", "dor", "ny", "ae" };

        public static string Civ(PyRandom rng)
        {
            int n = 2 + (rng.Random() < 0.4 ? 1 : 0);
            var s = "";
            for (int i = 0; i < n; i++) s += Syllables[(int)(rng.Random() * Syllables.Length) % Syllables.Length];
            if (rng.Random() < 0.5) s += "i";
            return char.ToUpperInvariant(s[0]) + s.Substring(1);
        }
    }
}
