namespace Entropile.Core.Universe
{
    /// <summary>
    /// A Thread woven across tiers (concept 5.8). It frays with a half-life, adds capture to the
    /// tiers it links, accelerates decay when it starts at a Nebula, and leaks heat when it skips
    /// tiers. Resonance: +35 % per tier beyond 2 on a cascade-order chain.
    /// </summary>
    public sealed class WovenThread
    {
        public Form[] Tiers;
        public double Strength = 1.0;
        public bool Accel;          // starts at a Nebula (S): accelerates decay, adds heat
        public double Res = 1.0;    // resonance multiplier
        public double Leak;         // tier-skip heat
        public bool Vent;           // PROVISIONAL (Q3): a Vent Thread links no tiers and carries heat away

        public bool Links(Form f)
        {
            foreach (var t in Tiers) if (t == f) return true;
            return false;
        }

        public int Length => Tiers.Length;
    }
}
