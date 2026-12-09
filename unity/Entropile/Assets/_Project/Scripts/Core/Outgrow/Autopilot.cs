using System;
using System.Linq;

namespace Entropile.Core.Outgrow
{
    /// <summary>
    /// A scripted player for tests, pacing checks and the universes that pass while the player is
    /// away. <see cref="Style.Good"/> plays like an attentive player, <see cref="Style.Sloppy"/>
    /// pops stars early, <see cref="Style.Lazy"/> only ignites, <see cref="Style.Away"/> is the slow,
    /// careless automation of an absent player.
    /// </summary>
    public sealed class Autopilot
    {
        public enum Style { Good, Sloppy, Lazy, Away }

        readonly Style _style;
        readonly Util.PyRandom _rng;
        double _next;

        public Autopilot(Style style, long seed = 7) { _style = style; _rng = new Util.PyRandom(seed); }

        double Every => _style == Style.Away ? 2.0 : 0.25;

        /// <summary>Acts on the universe if it is time to (call every step with the sim's clock).</summary>
        public void Act(OutgrowSim sim)
        {
            if (!sim.Banged) { sim.Bang(sim.P.BangDefault); return; }
            if (sim.Ended || sim.T < _next) return;
            _next = sim.T + Every;
            bool away = _style == Style.Away;

            foreach (var n in sim.Nebulae.ToList())
            {
                if (away && _rng.Random() < 0.5) continue;
                n.Charge = 0.6;
                sim.Ignite(n);
            }
            if (_style == Style.Lazy) return;

            double at = _style == Style.Good ? 0.8 : _style == Style.Sloppy ? 0.55 : 0.95;
            foreach (var s in sim.Stars.ToList())
                if (s.Age > s.Life * at) { sim.TapStar(s); break; }      // its worlds keep orbiting the remnant

            if (sim.Stars.Any(o => !o.Remnant))
                foreach (var w in sim.Worlds.ToList())
                {
                    if (w.Host != null || _rng.Random() >= (away ? 0.1 : 0.05)) continue;
                    var s = sim.Stars.Where(o => !o.Remnant).OrderByDescending(o => (o.Life - o.Age) * Math.Min(Isolation(sim, o), 150)).First();
                    double a = _rng.Random() * 2 * Math.PI;
                    w.X = s.X + Math.Cos(a) * 45; w.Y = s.Y + Math.Sin(a) * 45;
                    sim.Orbit(w, s); w.Kept = true;
                }

            if (sim.Comets.Count > 0 && (!away || _rng.Random() < 0.25))
            {
                var w = sim.Worlds.FirstOrDefault(q => q.Host != null && q.Life == null);
                if (w != null)
                {
                    var c = sim.Comets[0];
                    c.X = w.X; c.Y = w.Y; c.Vx = w.Vx; c.Vy = w.Vy;
                }
            }

            for (int k = 0; k < (away ? 1 : 5); k++)
            {
                int bi = -1; double bc = double.MaxValue;
                for (int i = 0; i < 4; i++) if (sim.Unlocked(i) && sim.Cost(i) < bc) { bc = sim.Cost(i); bi = i; }
                if (bi < 0 || !sim.Buy(bi)) break;
            }
        }

        static double Isolation(OutgrowSim sim, Star s)
        {
            double best = 999;
            foreach (var o in sim.Stars) if (o != s) best = Math.Min(best, Math.Sqrt((o.X - s.X) * (o.X - s.X) + (o.Y - s.Y) * (o.Y - s.Y)));
            return best;
        }

        /// <summary>Plays a whole universe; returns its result.</summary>
        public static OutgrowResult Play(OutgrowParams p, Style style, long seed, Law law = null, double bonus = 1, double step = 1.0 / 30)
        {
            var sim = new OutgrowSim(p, seed, law, bonus);
            var bot = new Autopilot(style, seed + 1);
            while (!sim.Ended && sim.T < 3600)
            {
                bot.Act(sim);
                sim.Step(step);
                sim.TakeEvents();
            }
            return sim.Result();
        }
    }
}
