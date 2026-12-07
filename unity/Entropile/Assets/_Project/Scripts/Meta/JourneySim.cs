using System;
using System.Collections.Generic;
using Entropile.Core.Bots;
using Entropile.Core.Universe;

namespace Entropile.Meta
{
    /// <summary>
    /// Weeks of play by a bot with daily check-ins (simulate_journey() in balance_sim.py): Big
    /// Bangs, Auto Big Bangs while away, Brief Universes, the unlock offer, inscribing by the Q2
    /// rule, Scars, Cosmos weights. Used for pacing checks and to test the Meta layer against Python.
    /// </summary>
    public sealed class JourneySim
    {
        public sealed class Result
        {
            public List<UniverseRecord> Records = new List<UniverseRecord>();
            public List<(double day, string name)> Log = new List<(double, string)>();
            public List<(int day, double constants, double meaning)> Briefs = new List<(int, double, double)>();
            public (double day, double attendedMin)? Offer;
            public JourneyState State;
        }

        readonly JourneyRules _rules;
        public JourneySim(JourneyRules rules) => _rules = rules;

        public Result Run(string profile, double days = 112, double dtAway = 5.0, bool paid = true, int cosmos = 1, int seedK = 0)
        {
            var c = _rules.Config;
            var bal = _rules.Balance;
            var plan = new AttendancePlan(c, profile, seedK);
            var s = new JourneyState { Cosmos = cosmos, Paid = paid, OfferOk = cosmos == 2 };
            if (c.DimensionChoice.TryGetValue(profile, out var dim)) s.Dimension = dim;
            var res = new Result { State = s };
            var doneBrief = new HashSet<int>();
            double costMult = _rules.CostMult(s);
            double T = c.InstallT;
            var policy = bal.Policies["journey"];
            while (T < c.InstallT + days * 86400)
            {
                var setup = _rules.BuildSetup(s, out double cmult);
                var r = new UniverseSim(bal.Universe, setup, new BotPlayer(policy, plan.Present), T, dtAway).Run();
                T += r.RealMin * 60;
                double day = (T - c.InstallT) / 86400;
                int dnow = (int)Math.Floor(T / 86400);
                var rec = _rules.HeatDeath(s, setup, cmult, r, T, dtAway);
                if (!s.OfferOk && (plan.Present(T - 30) || plan.AttendedUntil(T) >= c.OfferMinAttended))
                    s.OfferOk = true;                  // a present Heat Death, or an hour of attention
                bool sawApp = r.Present;
                foreach (var bd in new List<int>(plan.BriefDays))
                {
                    if (bd > dnow || doneBrief.Contains(bd)) continue;
                    doneBrief.Add(bd);
                    if (!plan.BriefOpen) continue;
                    sawApp = true;
                    var b = setup.Clone();
                    b.Order0 = 120.0;
                    b.LamMult = bal.Universe.AnomalyLam;
                    double b0 = bd * 86400 + plan.Windows[0].a;
                    var br = new UniverseSim(bal.Universe, b, new BotPlayer(policy, plan.BriefPresent), b0, dtAway).Run();
                    double bc = br.Constants * setup.Order0 / 120 * cmult;
                    s.Budget += bc;
                    res.Briefs.Add((bd, bc, br.Meaning));
                }
                int limit = _rules.InscribeLimit(s);
                if (res.Offer == null && s.Inscribed.Count >= c.FreeInvariants && s.OfferOk
                    && s.Budget >= c.Invariants[c.FreeInvariants].Cost * costMult)
                    res.Offer = (day, plan.AttendedUntil(T));
                if (c.Inscribe == InscribeRule.Queued && !sawApp)
                {
                    string q = s.Queued;
                    if (_rules.InscribeQueued(s)) res.Log.Add((day, q));
                }
                bool mayInscribe = c.Inscribe == InscribeRule.Auto
                                   || ((c.Inscribe == InscribeRule.NextCheckin || c.Inscribe == InscribeRule.Queued) && sawApp)
                                   || (c.Inscribe == InscribeRule.PresentBigBang && plan.Present(T - 30));
                if (mayInscribe)
                    for (int i = 0; i < limit; i++)
                    {
                        var inv = c.Invariants[i];
                        if (!s.Inscribed.Contains(inv.Name) && _rules.Inscribe(s, inv.Name)) res.Log.Add((day, inv.Name));
                        if (!s.Inscribed.Contains(inv.Name)) break;
                    }
                if (c.Inscribe == InscribeRule.Queued && sawApp)    // the player queues the next one at every check-in
                    s.Queued = c.Invariants.Find(inv => !s.Inscribed.Contains(inv.Name))?.Name;
                if (c.BriefUnlock != null && s.Inscribed.Contains(c.BriefUnlock)) plan.BriefOpen = true;
                s.PrevMeaning = r.Meaning;
                s.Universes.Add(rec);
                res.Records.Add(rec);
            }
            return res;
        }
    }
}
