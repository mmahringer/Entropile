using System.Collections.Generic;
using Entropile.Core.Outgrow;

namespace Entropile.PresentationLogic
{
    /// <summary>
    /// The one line of guidance over the Outgrow sky: at most one hint at a time, each shown until the
    /// player has done it once (then never again, also in later universes). It teaches the verbs in the
    /// order the universe offers them: bang, hold gas, touch a dying star, spend light, put a world in
    /// orbit, throw a comet at it, pull with the finger's gravity, hurry a star's time, throw a star.
    /// </summary>
    public sealed class OutgrowGuide
    {
        readonly HashSet<string> _done = new HashSet<string>();
        double _shownFor;

        /// <summary>The hint on screen (its key), or null.</summary>
        public string Key { get; private set; }
        public string Text { get; private set; }

        public static readonly string[] Keys = { "bang", "hold", "nova", "buy", "orbit", "comet", "look", "well", "hasten", "throw" };

        public static string TextOf(string key)
        {
            switch (key)
            {
                case "bang": return "Hold the light, then let go";
                case "hold": return "Hold a cloud of gas until it ignites";
                case "nova": return "A star is dying. Touch it.";
                case "buy": return "Spend your light below";
                case "orbit": return "Drag the new world next to a star";
                case "comet": return "Throw the comet at a world in orbit";
                case "throw": return "Drag a young star and throw it. Gravity does the rest.";
                case "look": return "Drag empty sky to explore: the universe goes on · pinch to zoom";
                case "well": return "Hold empty sky: your finger pulls like gravity";
                case "hasten": return "Hold a young star to hurry its time";
                default: return null;
            }
        }

        public bool IsDone(string key) => _done.Contains(key);

        /// <summary>The player did it: the hint goes and never comes back.</summary>
        public void Done(string key)
        {
            _done.Add(key);
            if (Key == key) { Key = null; Text = null; }
        }

        /// <summary>Per frame: marks what the universe shows was done, then picks the hint to show.</summary>
        public void Update(OutgrowSim sim, double dt)
        {
            if (sim.Banged) Done("bang");
            if (sim.Ignited > 0) Done("hold");
            if (sim.Novae > 0) Done("nova");
            if (sim.Levels[0] + sim.Levels[1] + sim.Levels[2] + sim.Levels[3] > 0) Done("buy");
            if (sim.LifeOn) { Done("comet"); Done("orbit"); }
            foreach (var w in sim.Worlds) if (w.Kept) { Done("orbit"); break; }

            if (Key != null)
            {
                _shownFor += dt;
                if ((Key == "throw" || Key == "look" || Key == "well" || Key == "hasten") && _shownFor > 12) Done(Key);      // suggestions, not tasks
            }
            if (sim.Ended) { Key = null; Text = null; return; }
            string want = Want(sim);
            if (want != Key) { Key = want; Text = TextOf(want); _shownFor = 0; }
        }

        string Want(OutgrowSim sim)
        {
            if (!sim.Banged) return IsDone("bang") ? null : "bang";
            if (!IsDone("hold") && sim.T > 2) return "hold";
            if (!IsDone("nova") && sim.Novae == 0)
                foreach (var s in sim.Stars) if (s.Dying(sim.P)) return "nova";
            if (!IsDone("buy"))
                for (int i = 0; i < 4; i++) if (sim.Unlocked(i) && sim.Light >= sim.Cost(i)) return "buy";
            if (!IsDone("orbit") && sim.Stars.Count > 0)
                foreach (var w in sim.Worlds) if (w.Host == null && w.Life == null) return "orbit";
            if (!IsDone("comet") && sim.Comets.Count > 0)
                foreach (var w in sim.Worlds) if (w.Host != null && w.Life == null) return "comet";
            if (!IsDone("look") && sim.Novae >= 1 && sim.T > 40) return "look";
            if (!IsDone("well") && sim.Novae >= 2 && sim.Nebulae.Count >= 2) return "well";
            if (!IsDone("hasten") && IsDone("well") && sim.Novae >= 4 && sim.Stars.Count >= 2) return "hasten";
            if (!IsDone("throw") && sim.Novae >= 3 && sim.LifeOn) return "throw";
            return null;
        }

        /// <summary>The done hints, for the save ("hold,nova,...").</summary>
        public string Save() => string.Join(",", _done);

        public static OutgrowGuide From(string saved)
        {
            var g = new OutgrowGuide();
            if (!string.IsNullOrEmpty(saved)) foreach (var k in saved.Split(',')) if (k.Length > 0) g._done.Add(k);
            return g;
        }
    }
}
