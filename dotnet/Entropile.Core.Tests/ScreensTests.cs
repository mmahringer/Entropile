using System.Collections.Generic;
using System.Linq;
using Entropile.Core.Bots;
using Entropile.Core.Universe;
using Entropile.Meta;
using Entropile.Meta.Save;
using Entropile.PresentationLogic;
using Xunit;

namespace Entropile.Core.Tests
{
    /// <summary>The logic behind the menus: Invariants constellation, Weave Patterns, their save.</summary>
    public class ScreensTests
    {
        static JourneyRules Rules() => new JourneyRules(Repo.Balance);

        // ---- Invariants ----------------------------------------------------------------------------

        [Fact]
        public void Every_Invariant_of_the_balance_has_a_text_a_place_and_lines_to_known_stars()
        {
            var names = Rules().Config.Invariants.Select(i => i.Name).ToList();
            foreach (var n in names) Assert.True(InvariantsModel.HasText(n), n);
            foreach (var (a, b) in InvariantsModel.Edges) { Assert.Contains(a, names); Assert.Contains(b, names); }
            var entries = InvariantsModel.Build(Rules(), new JourneyState());
            Assert.All(entries, e => { Assert.InRange(e.X, 0, 1); Assert.InRange(e.Y, 0, 1); Assert.InRange(e.Stage, 3, 8); });
            Assert.Equal(entries.Count, entries.Select(e => (e.X, e.Y)).Distinct().Count());
        }

        [Fact]
        public void Status_follows_budget_free_tier_and_queue()
        {
            var r = Rules();
            var s = new JourneyState { Paid = false, Budget = 100 };
            var e = InvariantsModel.Build(r, s);
            Assert.Equal(InvariantStatus.Affordable, e[0].Status);        // Stellar Nurseries, 60
            Assert.Equal(InvariantStatus.Ahead, e[1].Status);             // Emergence, 150
            Assert.All(e.Skip(r.Config.FreeInvariants), x => Assert.Equal(InvariantStatus.Locked, x.Status));
            Assert.Same(e[0], InvariantsModel.Focus(e));

            Assert.True(r.Inscribe(s, "Stellar Nurseries"));
            Assert.True(r.Queue(s, "Emergence"));
            e = InvariantsModel.Build(r, s);
            Assert.Equal(InvariantStatus.Inscribed, e[0].Status);
            Assert.True(e[1].Queued);
            Assert.Same(e[1], InvariantsModel.Focus(e));

            s.Paid = true; s.OfferOk = true; s.Budget = 1e9;
            e = InvariantsModel.Build(r, s);
            Assert.DoesNotContain(e, x => x.Status == InvariantStatus.Locked);
        }

        [Fact]
        public void Inscribing_preview_shows_both_costs()
        {
            var r = Rules();
            var s = new JourneyState { Paid = true, OfferOk = true, Budget = 51200 };
            s.Inscribed.AddRange(r.Config.Invariants.Take(8).Select(i => i.Name));
            var braid = InvariantsModel.Build(r, s).Single(x => x.Name == "Braid");
            var pv = InvariantsModel.Preview(r, s, braid);
            Assert.Equal(360, pv.SizeBefore, 6);                          // mockup 32: 10^360 → 10^390
            Assert.Equal(390, pv.SizeAfter, 6);
            Assert.True(pv.StepsAfter < pv.StepsBefore);
            Assert.Equal(r.TuningStepsFor(51200), pv.StepsBefore);
            Assert.Equal(360, InvariantsModel.StartOrder(r, s), 6);
        }

        [Fact]
        public void Afterlight_shows_Echo_prices()
        {
            var r = Rules();
            var s = new JourneyState { Cosmos = 2, Budget = 0 };
            Assert.Equal(r.Config.Invariants[0].Cost * r.Config.AfterlightCostMult, InvariantsModel.Build(r, s)[0].Cost);
        }

        // ---- Patterns ------------------------------------------------------------------------------

        static UniverseSim Woven()
        {
            var sim = Sim.Make("noweave", Sim.Setup("{\"minds\": true, \"knots\": true, \"extra_tension\": 3}"));
            return sim;
        }

        [Fact]
        public void A_saved_weave_names_itself_and_re_weaves_as_commands()
        {
            var threads = new List<WovenThread>
            {
                new WovenThread { Tiers = new[] { Form.S, Form.P, Form.L, Form.M } },
                new WovenThread { Tiers = new[] { Form.P, Form.L } },
                new WovenThread { Tiers = new Form[0], Vent = true },
            };
            var p = PatternBook.Capture(threads, 1, new List<WeavePattern>());
            Assert.Equal(2, p.Chains.Count);
            Assert.Equal("Knot long spine and pair", p.Name);
            Assert.Equal("hot", PatternBook.Character(p));
            Assert.Equal(4 + 2 + 3, PatternBook.TensionCost(p, 3));

            var live = new[] { Form.S, Form.P, Form.L, Form.M };
            var all = PatternBook.Plan(p, live, 9.4, 3, true, out bool partial);
            Assert.False(partial);
            Assert.Equal(3, all.Count);
            Assert.IsType<Command.TieKnot>(all[2]);

            var some = PatternBook.Plan(p, live, 5, 3, true, out partial);   // the long spine fits, the rest waits
            Assert.True(partial);
            Assert.Single(some);

            var noMinds = PatternBook.Plan(p, new[] { Form.S, Form.P, Form.L }, 9, 3, false, out partial);
            Assert.True(partial);
            Assert.Single(noMinds);                                         // only the pair: no Minds, no Knots here
            Assert.Equal(new[] { Form.P, Form.L }, ((Command.WeaveChain)noMinds[0]).Tiers);
        }

        [Fact]
        public void Applying_a_pattern_weaves_like_a_hand()
        {
            var sim = Woven();
            for (int i = 0; i < 4000 && !sim.LiveTiers().Contains(Form.L); i++) sim.Step();
            Assert.Contains(Form.L, sim.LiveTiers());
            var p = new WeavePattern { Name = "Spine", Chains = { new[] { Form.S, Form.P, Form.L } } };
            var cmds = PatternBook.Plan(p, sim.LiveTiers(), sim.Tension, sim.Params.KnotTension, sim.HasKnots, out _);
            int before = sim.Threads.Count;
            foreach (var c in cmds) Assert.True(c.Apply(sim));
            Assert.Equal(before + 1, sim.Threads.Count);
        }

        [Fact]
        public void Names_stay_unique_and_skips_are_marked()
        {
            var existing = new List<WeavePattern> { new WeavePattern { Name = "Pair" }, new WeavePattern { Name = "Pair II" } };
            Assert.Equal("Pair III", PatternBook.UniqueName("Pair", existing));
            Assert.True(PatternBook.Skips(new[] { Form.S, Form.L }));
            Assert.False(PatternBook.Skips(new[] { Form.S, Form.P }));
            Assert.Null(PatternBook.Capture(new List<WovenThread>(), 0, existing));
        }

        [Fact]
        public void Patterns_survive_saves_and_Afterlight()
        {
            var g = new SaveGame();
            g.Archive.Patterns.Add(new WeavePattern { Name = "Long spine", Knots = 1, Chains = { new[] { Form.S, Form.P, Form.L, Form.M } } });
            var back = SaveSerializer.Read(SaveSerializer.Write(g));
            Assert.Equal("Long spine", back.Archive.Patterns.Single().Name);
            Assert.Equal(new[] { Form.S, Form.P, Form.L, Form.M }, back.Archive.Patterns[0].Chains[0]);
            Assert.Equal(1, back.Archive.Patterns[0].Knots);
            back.ResetForAfterlight();
            back.ResetForHeatDeath();
            Assert.Single(back.Archive.Patterns);
        }
            // ---- Observatory ---------------------------------------------------------------------------

        static UniverseRecord U(int n, double day, bool shaped, double meaning, int newScars = 0) =>
            new UniverseRecord { Number = n, Day = day, Shaped = shaped, Meaning = meaning, NewScars = newScars, Epitaph = "e" + n };

        [Fact]
        public void Observatory_groups_Ashfall_by_absence_and_shows_the_best_as_witnessed()
        {
            double installT = Rules().Config.InstallT;         // 08:00
            var all = new List<UniverseRecord>
            {
                U(1, 0.1, true, 0.9),
                U(2, 0.6, false, 0.3), U(3, 0.7, false, 0.5), U(4, 0.8, false, 0.4),   // that night (20:24 – 03:12)
                U(5, 1.2, true, 1.1, newScars: 1),
            };
            var install = new System.DateTime(2026, 12, 5);
            var secs = ObservatoryModel.Build(all, ObservatoryFilter.All, install, 1, installT);
            Assert.Equal("today", secs[0].Heading);
            Assert.Equal(5, secs[0].Items[0].Universe.Number);                     // newest first
            var group = secs.SelectMany(s => s.Items).Single(i => i.IsGroup);
            Assert.Equal(new[] { 2, 3, 4 }, group.Ashfall.Select(r => r.Number));
            Assert.Equal(3, group.Witnessed.Number);
            Assert.Equal(0.4, group.AverageMeaning, 9);
            Assert.Equal(new[] { "today", "last night · ashfall", "yesterday" }, secs.Select(s => s.Heading));
            var later = ObservatoryModel.Build(all, ObservatoryFilter.All, install, 3, installT);
            Assert.Equal(new[] { "6 December", "night of 5 December · ashfall", "5 December" }, later.Select(s => s.Heading));

            var scars = ObservatoryModel.Build(all, ObservatoryFilter.Scars, install, 1, installT);
            Assert.Equal(5, scars.Single().Items.Single().Universe.Number);
            var ash = ObservatoryModel.Build(all, ObservatoryFilter.Ashfall, install, 1, installT);
            Assert.True(ash.SelectMany(s => s.Items).Single().IsGroup);
        }

        [Fact]
        public void Every_Heat_Death_gets_a_number_and_records_survive_a_save()
        {
            var rules = Rules();
            var s = GameSession.NewGame(Repo.Balance, rules, () => new Entropile.Core.Bots.BotPlayer(Repo.Balance.Policies["noweave"]));
            s.HeatDeath += (r, _) => r.Epitaph = "here lay " + r.Number;
            s.CatchUp(6 * 3600);
            Assert.True(s.Observatory.Count >= 2);
            Assert.Equal(Enumerable.Range(1, s.Observatory.Count), s.Observatory.Select(r => r.Number));
            var back = GameSession.FromSave(Repo.Balance, rules, SaveSerializer.Read(SaveSerializer.Write(s.ToSave(0))), () => null);
            Assert.Equal(s.Observatory.Select(r => r.Epitaph), back.Observatory.Select(r => r.Epitaph));
        }

        // ---- Settings ------------------------------------------------------------------------------

        [Fact]
        public void Settings_round_trip_and_default_when_missing()
        {
            var d = GameSettings.From(new Entropile.Core.Json.JsonObject());
            Assert.Equal(Entropile.Services.Format.Notation.Exponent, d.Notation);
            Assert.Equal(Entropile.Services.Witness.WitnessSetting.Faint, d.Witness);
            Assert.False(d.Allows("heat_death_soon"));
            var s = new GameSettings { Notation = Entropile.Services.Format.Notation.Named, Witness = Entropile.Services.Witness.WitnessSetting.Off,
                                       NotifyFever = false, SequentialWeave = true, BatterySaver = true };
            var g = new SaveGame();
            s.WriteTo(g.Archive.Settings);
            var back = GameSettings.From(SaveSerializer.Read(SaveSerializer.Write(g)).Archive.Settings);
            Assert.Equal(s.Notation, back.Notation);
            Assert.Equal(s.Witness, back.Witness);
            Assert.False(back.Allows("fever_approaching"));
            Assert.True(back.SequentialWeave);
            Assert.True(back.TargetFrameRate < d.TargetFrameRate);
        }

        [Fact]
        public void Sequential_taps_weave_the_same_Thread_as_drawing()
        {
            var layout = new NodeLayout(1);
            var tiers = new[] { Form.S, Form.P, Form.L };
            for (int i = 0; i < 31; i++) layout.Update(tiers, t => 1.0, 0.1);
            var s = layout.Nodes.First(n => n.Tier == Form.S);
            var p = layout.Nodes.First(n => n.Tier == Form.P);
            var l = layout.Nodes.First(n => n.Tier == Form.L);
            var g = new WeaveGesture(layout) { Sequential = true };
            var none = new List<IReadOnlyList<(double x, double y)>>();
            GestureResult Tap(SkyNode n) { g.Down(n.X, n.Y, 0); return g.Up(n.X, n.Y, 0.1, none, false); }
            Assert.Equal(GestureKind.None, Tap(s).Kind);
            Assert.Equal(GestureKind.None, Tap(p).Kind);
            Assert.Equal(GestureKind.None, Tap(l).Kind);
            Assert.Equal(3, g.Sequence.Count);
            var r = Tap(l);                                     // the last node again: weave
            Assert.Equal(GestureKind.Weave, r.Kind);
            Assert.Equal(tiers, r.Tiers);
            Assert.Empty(g.Sequence);

            Tap(l); Tap(s);
            var back = Tap(s);
            Assert.Equal(GestureKind.None, back.Kind);
            Assert.Equal("the light only falls one way", back.Reason);
            g.Down(0.999, 0.999, 0); g.Up(0.999, 0.999, 0.1, none, false);   // empty sky lets go (if nothing is there)
        }
    }
}
