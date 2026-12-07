namespace Entropile.Core.Universe
{
    /// <summary>
    /// The five cascade tiers plus the two helper Forms (concept 5.3/5.4). The order of S..A is
    /// the cascade order: Nebulae (Stars) → Planets → Life → Minds → Archives.
    /// </summary>
    public enum Form
    {
        S = 0,   // Stars (Nebulae)
        P = 1,   // Planets
        L = 2,   // Life (Biosphere)
        M = 3,   // Minds (universe 2+, Emergence)
        A = 4,   // Archives (stage 6)
        R = 5,   // radiators (cooling)
        RD = 6,  // Red Dwarfs (absorb Dusk heat, ignore difficulty)
        SN = 7,  // Supernovae (PROVISIONAL rules, Q3): seed Planets ignoring difficulty, burn out fast
        BH = 8,  // Black Holes (PROVISIONAL rules, Q3): absorb heat, return Hawking flux as Light
    }

    public static class Forms
    {
        public const int Count = 9;
        public static readonly Form[] Cascade = { Form.S, Form.P, Form.L, Form.M, Form.A };
        public static readonly string[] Keys = { "S", "P", "L", "M", "A", "R", "RD", "SN", "BH" };

        public static string Key(this Form f) => Keys[(int)f];

        public static Form Parse(string key)
        {
            for (int i = 0; i < Keys.Length; i++)
                if (Keys[i] == key) return (Form)i;
            throw new System.ArgumentException($"unknown Form '{key}'");
        }

        /// <summary>Life and above: Scars cut their cap, alpha tunes them.</summary>
        public static bool IsLifeOrAbove(this Form f) => f == Form.L || f == Form.M || f == Form.A;
    }
}
