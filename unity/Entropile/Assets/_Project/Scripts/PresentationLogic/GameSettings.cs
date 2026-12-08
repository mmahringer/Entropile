using Entropile.Core.Json;
using Entropile.Services.Format;
using Entropile.Services.Witness;

namespace Entropile.PresentationLogic
{
    /// <summary>
    /// The player's settings (concept 7.7, mockup 46), kept in the save's Archive section (they never
    /// reset). Unknown or missing keys fall back to the defaults, so older saves load.
    /// </summary>
    public sealed class GameSettings
    {
        public Notation Notation = Notation.Exponent;
        public WitnessSetting Witness = WitnessSetting.Faint;
        public bool NotifyFirstLife = true, NotifyFever = true, NotifyHeatDeath;
        public bool Music = true, Haptics = true;
        public bool BatterySaver;
        public bool SequentialWeave;       // accessibility: tap nodes in turn instead of drawing
        public bool LookAround = true;     // turning the phone looks around the endless Sky (drag works either way)

        public static GameSettings From(JsonObject j)
        {
            var s = new GameSettings();
            if (j == null) return s;
            s.Notation = Parse(j, "notation", s.Notation);
            s.Witness = Parse(j, "witness", s.Witness);
            s.NotifyFirstLife = j.Bool("notify_first_life", s.NotifyFirstLife);
            s.NotifyFever = j.Bool("notify_fever", s.NotifyFever);
            s.NotifyHeatDeath = j.Bool("notify_heat_death", s.NotifyHeatDeath);
            s.Music = j.Bool("music", s.Music);
            s.Haptics = j.Bool("haptics", s.Haptics);
            s.BatterySaver = j.Bool("battery_saver", s.BatterySaver);
            s.SequentialWeave = j.Bool("sequential_weave", s.SequentialWeave);
            s.LookAround = j.Bool("look_around", s.LookAround);
            return s;
        }

        public void WriteTo(JsonObject j)
        {
            j["notation"] = Notation.ToString().ToLowerInvariant();
            j["witness"] = Witness.ToString().ToLowerInvariant();
            j["notify_first_life"] = NotifyFirstLife;
            j["notify_fever"] = NotifyFever;
            j["notify_heat_death"] = NotifyHeatDeath;
            j["music"] = Music;
            j["haptics"] = Haptics;
            j["battery_saver"] = BatterySaver;
            j["sequential_weave"] = SequentialWeave;
            j["look_around"] = LookAround;
        }

        /// <summary>Whether a planned notification of this kind may be sent (NotificationPlanner kinds).</summary>
        public bool Allows(string notificationKind)
        {
            switch (notificationKind)
            {
                case "first_life": return NotifyFirstLife;
                case "fever_approaching": return NotifyFever;
                case "heat_death_soon": return NotifyHeatDeath;
                default: return true;
            }
        }

        /// <summary>Frames per second: the sky is slow by nature (concept 7); the saver halves the budget's headroom.</summary>
        public int TargetFrameRate => BatterySaver ? 20 : 30;

        static T Parse<T>(JsonObject j, string key, T fallback) where T : struct
        {
            if (!j.Has(key) || !(j[key] is string v)) return fallback;
            return System.Enum.TryParse<T>(v, true, out var r) ? r : fallback;
        }
    }
}
