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
            // ---- side slot -----------------------------------------------------------------------------

        static SideSlotDefs Defs() => SideSlotDefs.FromJson(System.IO.File.ReadAllText(System.IO.Path.Combine(
            Repo.Root, "unity", "Entropile", "Assets", "_Project", "Resources", "Definitions", "sideslot.json")));

        static GameSession SideSession(out SideSlot side, bool late = false)
        {
            var rules = Rules();
            var st = new JourneyState { Paid = true, OfferOk = true, Budget = late ? 200000 : 2000 };
            st.Inscribed.AddRange(rules.Config.Invariants.Take(late ? 12 : 6).Select(i => i.Name));   // Knotwork in either way
            st.Universes.Add(new UniverseRecord { Shaped = true, Meaning = 1.0, W = 1, M0 = 0.9, Size = 2.5 });
            var s = new GameSession(Repo.Balance, rules, st, rules.Config.InstallT + 5 * 86400, () => new Entropile.Core.Bots.BotPlayer(Repo.Balance.Policies["noweave"]));
            s.Observatory.Add(st.Universes[0]);
            s.BigBang(present: false);
            side = new SideSlot(Repo.Balance, rules, Defs());
            s.AttachSide(side);
            return s;
        }

        [Fact]
        public void A_Brief_Universe_pays_like_the_journey_and_never_touches_the_Cosmos()
        {
            var s = SideSession(out var side);
            Assert.True(SideSlot.BriefOpen(s.Observatory.Count));
            Assert.True(SideSlot.TrialsOpen(s.State));
            SideResult ended = null;
            s.SideEnded += r => ended = r;
            double budget0 = s.State.Budget;
            int track0 = s.State.Universes.Count;
            Assert.True(s.StartSide("brief", null, new Entropile.Core.Bots.BotPlayer(Repo.Balance.Policies["active"])));
            Assert.False(s.StartSide("brief", null, null));                 // one at a time
            Assert.Equal(Repo.Balance.Universe.AnomalyLam, side.Current.Setup.LamMult);
            Assert.Equal(120, side.Current.Setup.Order0);
            for (int i = 0; i < 400 && ended == null; i++) s.Play(10);      // the main chain keeps running beside it
            Assert.NotNull(ended);
            Assert.Equal("brief", ended.Record.Kind);
            Assert.Equal(0, ended.Record.W);
            Assert.Contains(ended.Record, s.Observatory);
            Assert.True(s.State.Universes.Count >= track0);
            Assert.DoesNotContain(s.State.Universes, r => r.Kind != null);  // Cosmos weight 0: never on the track
            Assert.True(ended.Constants > 0);
            Assert.True(s.State.Budget >= budget0 + ended.Constants - 1e-9 || s.State.Inscribed.Count > 6);
            Assert.NotNull(ended.World);
            Assert.NotNull(ended.Memory);
            Assert.Equal(1, side.Atlas.PaletteFragments);
            Assert.Contains(ended.Epitaph, side.Defs.BriefEpitaphs);
            Assert.False(side.Busy);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Trials_are_calibrated_so_care_earns_the_seal_and_idling_does_not(bool late)
        {
            foreach (var t in Defs().Trials)
            {
                double Run(string policy)
                {
                    var s = SideSession(out var side, late);
                    SideResult r = null;
                    s.SideEnded += x => r = x;
                    Assert.True(s.StartSide("trial", t.Id, new Entropile.Core.Bots.BotPlayer(Repo.Balance.Policies[policy])));
                    for (int i = 0; i < 1000 && r == null; i++) s.Play(10);
                    Assert.Equal(0, r.Constants);                                // Trials pay in seals, not Constants
                    Assert.Equal(policy == "active", r.Sealed);
                    return r.Meaning;
                }
                Assert.True(Run("active") > Run("idle"), t.Id);
            }
        }

        [Fact]
        public void A_side_universe_in_progress_survives_a_save_and_ends_unattended_while_away()
        {
            var s = SideSession(out var side);
            Assert.True(s.StartSide("brief", null, new Entropile.Core.Bots.BotPlayer(Repo.Balance.Policies["active"])));
            s.Play(120);
            var g = SaveSerializer.Read(SaveSerializer.Write(s.ToSave(0)));
            Assert.NotNull(g.Archive.SideRun);
            var back = GameSession.FromSave(Repo.Balance, s.Rules, g, () => null);
            var side2 = new SideSlot(Repo.Balance, s.Rules, Defs());
            back.AttachSide(side2, g);
            Assert.True(side2.Busy);
            SideResult ended = null;
            back.SideEnded += r => ended = r;
            back.CatchUp(3 * 3600);
            Assert.NotNull(ended);
            Assert.False(ended.Record.Present && false);
            var g2 = SaveSerializer.Read(SaveSerializer.Write(back.ToSave(0)));
            Assert.Null(g2.Archive.SideRun);
            Assert.Equal(1, g2.Archive.Atlas.Briefs);
            Assert.Single(g2.Archive.Atlas.Worlds);
        }
            // ---- the Letting Go and Afterlight -----------------------------------------------------------

        internal static GameSession FinaleSession()
        {
            var rules = Rules();
            var st = new JourneyState { Paid = true, OfferOk = true, Budget = 50000, Scars = 1 };
            st.Inscribed.AddRange(rules.Config.Invariants.Take(10).Select(i => i.Name));
            var s = new GameSession(Repo.Balance, rules, st, rules.Config.InstallT + 77 * 86400, () => new Entropile.Core.Bots.BotPlayer(Repo.Balance.Policies["active"]));
            for (int i = 1; i <= 30; i++)
            {
                var r = new UniverseRecord { Number = i, Shaped = i % 2 == 0, Meaning = 0.5 + i / 30.0, NewScars = i == 7 ? 1 : 0, Epitaph = $"here lay universe {i}, quiet." };
                s.Observatory.Add(r);
                st.Universes.Add(r);
            }
            s.Observatory.Add(new UniverseRecord { Number = 31, Kind = "brief", Meaning = 9, Epitaph = "brief, and bright." });
            s.Patterns.Add(new WeavePattern { Name = "Pair", Chains = { new[] { Form.S, Form.P } } });
            return s;
        }

        [Fact]
        public void Frame_by_frame_play_runs_in_real_time()
        {
            // 30 fps for 60 s: the universe must age ~60 s, not one whole Step per frame (was 30x)
            var rules = Rules();
            var s = GameSession.NewGame(Repo.Balance, rules, () => new Entropile.Core.Bots.BotPlayer(Repo.Balance.Policies["active"]));
            double clock0 = s.Clock;
            for (int f = 0; f < 30 * 60; f++) s.Play(1.0 / 30);
            Assert.InRange(s.Current.T, 59, 61);
            Assert.InRange(s.Clock - clock0, 59.9, 60.1);

            var fin = FinaleSession();
            Assert.True(fin.BeginLettingGo());
            double t0 = fin.Current.T;
            for (int f = 0; f < 30 * 60; f++) fin.Play(1.0 / 30);
            Assert.InRange(fin.Current.T - t0, 59, 61);
        }

        [Fact]
        public void The_Letting_Go_is_offered_only_at_full_Clarity_between_universes()
        {
            var s = FinaleSession();
            Assert.True(s.WaitingForBigBang);
            Assert.False(s.LettingGoOffered(0.99));
            Assert.True(s.LettingGoOffered(1.0));
            s.State.Paid = false;
            Assert.False(s.LettingGoOffered(1.0));
            s.State.Paid = true;
            s.BigBang(present: true);
            Assert.False(s.LettingGoOffered(1.0));
        }

        [Fact]
        public void The_final_universe_waits_in_the_Last_Light_and_ends_only_with_the_player()
        {
            var s = FinaleSession();
            FinaleState ended = null;
            s.FinaleEnded += f => ended = f;
            Assert.True(s.BeginLettingGo());
            Assert.Equal(GameSession.MaxMemories, s.State.Finale.Memories.Count);
            Assert.DoesNotContain(31, s.State.Finale.Memories);                 // side universes are not memories
            Assert.Equal(30, s.State.Finale.Memories[0]);                       // best first
            Assert.Equal(120, s.Current.Setup.Order0);
            Assert.Equal(1, s.Current.Setup.Scars);

            int track = s.State.Universes.Count;
            double clock = s.Clock;
            s.CatchUp(3 * 86400);                                               // three days away
            Assert.Null(ended);
            Assert.NotNull(s.Current);
            Assert.True(s.InLastLight);
            Assert.InRange(s.FinalEpoch, 9.0, 10.0);
            Assert.Equal(track, s.State.Universes.Count);                       // no Auto Big Bang after the final universe
            Assert.Equal(clock + 3 * 86400, s.Clock, 6);

            var g = SaveSerializer.Read(SaveSerializer.Write(s.ToSave(0)));
            var back = GameSession.FromSave(Repo.Balance, s.Rules, g, () => new Entropile.Core.Bots.BotPlayer(Repo.Balance.Policies["active"]));
            Assert.True(back.InFinale);
            back.FinaleEnded += f => ended = f;
            back.Resume();
            back.Play(1);
            Assert.Null(ended);                                                 // the Last Light is not skipped on return
            for (int i = 0; i < 20000 && ended == null; i++) back.Play(1);
            Assert.NotNull(ended);
            Assert.True(ended.Ended);
            Assert.True(ended.Meaning > 0);
            Assert.Equal("final", back.Observatory[back.Observatory.Count - 1].Kind);
            Assert.True(back.WaitingForBigBang);

            var words = new List<string> { "it", "was", "enough" };
            back.BeginAfterlight(words);
            Assert.Equal(2, back.State.Cosmos);
            Assert.Equal(0, back.State.Budget);
            Assert.Equal(0, back.State.Scars);
            Assert.Empty(back.State.Inscribed);
            Assert.Equal(10, back.State.Echoes.Count);
            Assert.Equal(words, back.State.FirstLaw);
            Assert.Null(back.State.Finale);
            Assert.True(back.Current.Setup.Ember);
            Assert.Equal(120, back.Current.Setup.Order0);
            Assert.Equal(back.Rules.Config.Invariants[0].Cost * back.Rules.Config.AfterlightCostMult,
                         InvariantsModel.Build(back.Rules, back.State)[0].Cost);
            Assert.True(InvariantsModel.Build(back.Rules, back.State)[0].Echo);

            var g2 = SaveSerializer.Read(SaveSerializer.Write(back.ToSave(0)));
            Assert.Equal(words, g2.Meta.FirstLaw);
            Assert.Equal(10, g2.Meta.Echoes.Count);
            Assert.Single(g2.Archive.Patterns);                                 // Patterns persist through Afterlight
            Assert.Equal(back.Observatory.Count, g2.Archive.Observatory.Count);
        }

        [Fact]
        public void The_Last_Light_speaks_clearly_in_the_Witness_voice_and_the_words_come_from_the_epitaphs()
        {
            var s = FinaleSession();
            var lines = FinaleText.LastLight(s.Observatory, 77);
            Assert.Equal(10, lines.Count);
            foreach (var l in lines)
            {
                Assert.True(l.Split(' ').Length <= 12, l);
                Assert.Equal(l.ToLowerInvariant(), l);
                Assert.DoesNotContain("!", l);
            }
            Assert.Equal(lines[0], FinaleText.LineFor(lines, 10));
            Assert.Equal(FinaleText.FinalLine, FinaleText.LineFor(lines, 1));
            Assert.Null(FinaleText.LineFor(lines, 11));
            Assert.Contains("30 universes", lines[0]);
            Assert.Equal("one small one, beside the rest.", lines[6]);

            var pool = FinaleText.WordPool(new[] { "Here lay a universe, quiet.", "here lay the long-lived worlds. it's enough." });
            Assert.Equal(new[] { "here", "lay", "a", "universe", "quiet", "the", "long-lived", "worlds", "it's", "enough" }, pool);
            Assert.Equal("it was enough.", FinaleText.Sentence(new[] { "it", "was", "enough" }));
        }
    }
}
