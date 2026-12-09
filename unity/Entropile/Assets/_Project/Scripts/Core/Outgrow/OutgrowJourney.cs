using System;
using System.Collections.Generic;
using Entropile.Core.Json;
using Entropile.Core.Util;

namespace Entropile.Core.Outgrow
{
    /// <summary>
    /// The universes one after another: the running one, the Constants every Heat Death leaves
    /// (they brighten every later star), the law picked at each Big Bang, and the time away. Away
    /// time is not lost and not free: the universe goes on burning at <see cref="OutgrowParams.AwaySpeed"/>
    /// while a careless autopilot keeps it going, so being away moves you on but plays worse than you.
    /// </summary>
    public sealed class OutgrowJourney
    {
        public readonly OutgrowParams P;
        public OutgrowSim Sim { get; private set; }
        /// <summary>The number of the running universe (1 for the first).</summary>
        public int Universe { get; private set; } = 1;
        public double Constants { get; private set; }
        public double BestLogLives { get; private set; } = double.NegativeInfinity;
        public int BestChain { get; private set; }
        /// <summary>The Heat Death of the running universe is booked (its Constants are in).</summary>
        public bool Booked { get; private set; }
        readonly long _seed;

        public OutgrowJourney(OutgrowParams p, long seed)
        {
            P = p; _seed = seed;
            Sim = new OutgrowSim(p, SeedOf(1), null, 1, waitForBang: true);
        }

        long SeedOf(int universe) => _seed * 1000003 + universe;

        public double Bonus => OutgrowSim.BonusFor(P, Constants);

        /// <summary>Books the ended universe once: its Constants join the pile. Returns its tally.</summary>
        public OutgrowResult Finish()
        {
            var r = Sim.Result();
            if (Booked || !Sim.Ended) return r;
            Booked = true;
            Constants += r.Constants;
            if (r.LogLives > BestLogLives) BestLogLives = r.LogLives;
            BestChain = Math.Max(BestChain, r.BestChain);
            return r;
        }

        /// <summary>Three laws to pick from at this Big Bang (the same three until it happens).</summary>
        public Law[] Offer()
        {
            var rng = new PyRandom(SeedOf(Universe) + 17);
            var pool = new List<Law>(Law.All);
            var pick = new Law[Math.Min(3, pool.Count)];
            for (int i = 0; i < pick.Length; i++)
            {
                int k = (int)(rng.Random() * pool.Count);
                pick[i] = pool[k];
                pool.RemoveAt(k);
            }
            return pick;
        }

        /// <summary>A new Big Bang under <paramref name="law"/> (null for none). Books the old universe first.</summary>
        public void BigBang(Law law)
        {
            if (Sim.Ended) Finish();
            Universe++;
            Booked = false;
            Sim = new OutgrowSim(P, SeedOf(Universe), law, Bonus, waitForBang: true);
        }

        /// <summary>What happened while the player was away.</summary>
        public sealed class AwayReport
        {
            public double Seconds;
            public readonly List<OutgrowResult> Ended = new List<OutgrowResult>();
            public double LogLivesBefore, LogLivesAfter;
            public double ConstantsGained;
            public int Ignited, Novae;
        }

        /// <summary>
        /// The universe runs on while the player is away (×AwaySpeed, a careless autopilot). A universe that
        /// burns out with time left is booked and followed by a Big Bang under a random offered law, up to
        /// <paramref name="maxUniverses"/> of them; the rest of the time is let go. A universe that burns out
        /// with less than <see cref="WaitAtHeatDeath"/> of the absence left stays ended, so the player sees its Heat Death.
        /// </summary>
        /// <summary>Away time left (real seconds) below which an ended universe waits for the player.</summary>
        public const double WaitAtHeatDeath = 90;

        public AwayReport Away(double seconds, int maxUniverses = 2, double maxStep = 1.0 / 60)
        {
            var rep = new AwayReport { Seconds = Math.Max(0, seconds), LogLivesBefore = Sim.LogLives };
            double left = rep.Seconds * P.AwaySpeed, c0 = Constants;
            int ign0 = Sim.Ignited, nov0 = Sim.Novae;
            var bot = new Autopilot(Autopilot.Style.Away, SeedOf(Universe) + 5);
            while (left > 1e-9)
            {
                if (Sim.Ended)
                {
                    // a short absence ends at the Heat Death, so the player sees it; a long one moves on
                    if (rep.Ended.Count >= maxUniverses || left / P.AwaySpeed < WaitAtHeatDeath) break;
                    rep.Ignited += Sim.Ignited - ign0; rep.Novae += Sim.Novae - nov0;
                    rep.Ended.Add(Finish());
                    var offer = Offer();
                    BigBang(offer[(int)(new PyRandom(SeedOf(Universe) + 23).Random() * offer.Length)]);
                    ign0 = 0; nov0 = 0;
                    bot = new Autopilot(Autopilot.Style.Away, SeedOf(Universe) + 5);
                }
                double h = Math.Min(left, P.AwayStep);
                bot.Act(Sim);
                Sim.Step(h, maxStep);
                Sim.TakeEvents();
                left -= h;
            }
            rep.Ignited += Sim.Ignited - ign0; rep.Novae += Sim.Novae - nov0;
            rep.LogLivesAfter = Sim.LogLives;
            rep.ConstantsGained = Constants - c0;
            return rep;
        }

        public JsonObject ToJson()
        {
            var o = new JsonObject();
            o["v"] = 1.0;
            o["seed"] = (double)_seed;
            o["universe"] = (double)Universe;
            o["constants"] = Constants;
            o["best_log_lives"] = double.IsNegativeInfinity(BestLogLives) ? -1.0 : BestLogLives;
            o["best_chain"] = (double)BestChain;
            o["booked"] = Booked;
            o["sim"] = Sim.ToJson();
            return o;
        }

        public static OutgrowJourney FromJson(OutgrowParams p, JsonObject o)
        {
            var j = new OutgrowJourney(p, (long)o.Num("seed"))
            {
                Universe = o.Int("universe"),
                Constants = o.Num("constants"),
                BestChain = o.Int("best_chain"),
                Booked = o.Bool("booked"),
            };
            double b = o.Num("best_log_lives");
            j.BestLogLives = b < 0 ? double.NegativeInfinity : b;
            j.Sim = OutgrowSim.FromJson(p, o.Obj("sim"));
            return j;
        }
    }
}
