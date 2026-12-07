namespace Entropile.PresentationLogic
{
    /// <summary>Era names by Epoch (concept 5.6), for the HUD, the palette and the Witness.</summary>
    public static class Eras
    {
        public static string Name(double epoch, bool hasMinds, bool hasArchives)
        {
            if (epoch > 116) return "Primordial Light";
            if (epoch > 104) return "Stellar Age";
            if (epoch > 80) return "Age of Worlds";
            if (epoch > 60) return hasMinds ? "Age of Minds" : "Age of Worlds";
            if (epoch > 40) return hasArchives ? "Age of Archives" : hasMinds ? "Age of Minds" : "Age of Worlds";
            if (epoch > 10) return "The Long Dusk";
            return "The Last Light";
        }

        /// <summary>0 at the Big Bang → 1 at Heat Death; drives the palette LUT (blue-white → gold → amber → red → black).</summary>
        public static double PaletteT(double epoch) => 1 - System.Math.Max(0, System.Math.Min(120, epoch)) / 120;

        public static string TierName(Entropile.Core.Universe.Form f)
        {
            switch (f)
            {
                case Entropile.Core.Universe.Form.S: return "Stars";
                case Entropile.Core.Universe.Form.P: return "Planets";
                case Entropile.Core.Universe.Form.L: return "Life";
                case Entropile.Core.Universe.Form.M: return "Minds";
                case Entropile.Core.Universe.Form.A: return "Archives";
                case Entropile.Core.Universe.Form.R: return "Radiators";
                case Entropile.Core.Universe.Form.RD: return "Red Dwarfs";
                case Entropile.Core.Universe.Form.SN: return "Supernovae";
                default: return "Black Holes";
            }
        }
    }
}
