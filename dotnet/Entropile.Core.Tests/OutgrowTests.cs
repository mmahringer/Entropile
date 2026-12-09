using System;
using System.Linq;
using Entropile.Core.Json;
using Entropile.Core.Outgrow;
using Xunit;

namespace Entropile.Core.Tests
{
    /// <summary>The Outgrow core (docs/Fun_Redesign.md option B): physics, economy, pacing.</summary>
    public class OutgrowTests
    {
        static OutgrowParams P => Repo.Balance.Outgrow;

        /// <summary>A quiet sky: no gas spawns, so a test places exactly the bodies it needs.</summary>
        static OutgrowSim Empty(OutgrowParams p = null)
        {
            p ??= OutgrowParams.FromJson(null);
            p.NebMax = 0; p.NebMaxCap = 0;
            var sim = new OutgrowSim(p, 1);
            sim.Nebulae.Clear();
            return sim;
        }

        static Star Place(OutgrowSim sim, double x, double y, double charge = 0.6, double life = 999)
        {
            var n = new Nebula { X = x, Y = y, Charge = charge };
            sim.Nebulae.Add(n);
            var s = sim.Ignite(n);
            s.Life = life;
            return s;
        }

        static double D(Body a, Body b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

        [Fact]
        public void Balance_json_carries_the_outgrow_block_and_rejects_unknown_keys()
        {
            Assert.Equal(800, P.Width);
            Assert.Equal(1280, P.Height);
            Assert.True(P.Endless > 0);
            Assert.Equal(new[] { 12.0, 20, 80, 300 }, P.UpBase);
            Assert.Equal("fuel_seconds", OutgrowParams.Snake("FuelSeconds"));
            Assert.Throws<FormatException>(() => OutgrowParams.FromJson(JsonReader.ParseObject("{\"no_such_key\": 1}")));
        }

        [Fact]
        public void A_universe_is_deterministic_for_a_seed()
        {
            var a = Autopilot.Play(P, Autopilot.Style.Good, 5);
            var b = Autopilot.Play(P, Autopilot.Style.Good, 5);
            Assert.Equal(a.LogLives, b.LogLives);
            Assert.Equal(a.Merges, b.Merges);
            Assert.Equal(a.Civs.Select(c => c.Name), b.Civs.Select(c => c.Name));
        }

        [Fact]
        public void Holding_gas_ignites_a_star_and_a_short_touch_does_not()
        {
            var sim = Empty();
            var n = new Nebula { X = 200, Y = 300 };
            sim.Nebulae.Add(n);
            sim.BeginHold(n); sim.Step(0.1);
            Assert.Null(sim.EndHold());
            sim.BeginHold(n); sim.Step(0.5);
            var s = sim.EndHold();
            Assert.NotNull(s);
            Assert.True(s.Mass > 1);
            Assert.Empty(sim.Nebulae);
        }

        [Fact]
        public void A_second_star_born_near_the_first_becomes_a_stable_binary()
        {
            var sim = Empty();
            var a = Place(sim, 200, 300);
            var b = Place(sim, 260, 300);
            double min = 1e9, max = 0;
            for (int i = 0; i < 300; i++) { sim.Step(0.1); min = Math.Min(min, D(a, b)); max = Math.Max(max, D(a, b)); }
            Assert.Equal(2, sim.Stars.Count);
            Assert.InRange(min, 35, 70);
            Assert.InRange(max, 50, 80);
            Assert.Contains(sim.TakeEvents(), e => e.Kind == OutgrowEventKind.Binary);
        }

        [Fact]
        public void Three_stars_tangle_chaotically_and_tiny_differences_grow()
        {
            // the same nudge grows ~100x in a three-body system and stays tiny in a two-body one
            double Gap(bool three)
            {
                double Run(double nudge)
                {
                    var sim = Empty();
                    Place(sim, 170, 300);
                    var b = Place(sim, 230, 300 + (three ? 0 : nudge));
                    var c = three ? Place(sim, 200, 350 + nudge) : b;
                    sim.Step(30);
                    return c.X;
                }
                return Math.Abs(Run(0) - Run(1e-3));
            }
            Assert.True(Gap(true) > 0.02, $"three-body gap {Gap(true)}");
            Assert.True(Gap(false) < 0.01, $"two-body gap {Gap(false)}");

            var s3 = Empty();
            Place(s3, 170, 300); Place(s3, 230, 300); Place(s3, 200, 350);
            s3.Step(10);
            Assert.Contains(s3.TakeEvents(), e => e.Kind == OutgrowEventKind.ThreeBody);
        }

        [Fact]
        public void A_star_thrown_through_a_binary_can_fling_one_out()
        {
            int ejected = 0;
            foreach (var x in new[] { 195.0, 205, 215, 225 })
            {
                var sim = Empty();
                Place(sim, 180, 300); Place(sim, 240, 300);
                var t = Place(sim, x, 180);
                sim.Grab(t); sim.Release(t, 0, 140);
                for (int i = 0; i < 400; i++) sim.Step(0.05);
                ejected += sim.Ejections;
            }
            Assert.True(ejected > 0, "some throw into a binary should fling a star out");
        }

        [Fact]
        public void A_world_dropped_next_to_a_star_stays_in_orbit()
        {
            var sim = Empty();
            var s = Place(sim, 200, 320);
            var w = new World { X = 240, Y = 320 };
            sim.Worlds.Add(w);
            sim.Grab(w); sim.Release(w, 300, 0);   // a sloppy, fast drop
            Assert.Same(s, w.Host);
            for (int i = 0; i < 200; i++) { sim.Step(0.1); Assert.Same(s, w.Host); }
            Assert.InRange(D(w, s), 26, 60);
        }

        [Fact]
        public void A_dying_star_sets_off_its_old_neighbours_and_the_chain_pays_more()
        {
            var p = OutgrowParams.FromJson(null);
            p.RemnantGasChance = 1;                  // every death returns its cloud here (in play only half do)
            var sim = Empty(p);
            var a = Place(sim, 200, 300, life: 10);
            var b = Place(sim, 240, 300, life: 10);
            var c = Place(sim, 200, 340, life: 10);
            foreach (var s in new[] { a, b, c }) s.Age = 6;
            Assert.True(sim.TapStar(a));
            for (int i = 0; i < 30; i++) sim.Step(0.05);
            Assert.True(sim.BestChain >= 2);
            Assert.Equal(3, sim.Novae);
            // the life cycle: each supernova leaves a neutron star and a metal-rich cloud (no worlds from ash any more)
            Assert.Equal(3, sim.Stars.Count(q => q.Kind == StarKind.Neutron));
            Assert.Equal(3, sim.Nebulae.Count(n => n.Z == 1) + sim.Stars.Count(q => q.Z == 1));   // the other shocks ignite that gas
            var young = Place(sim, 100, 100);
            Assert.False(sim.TapStar(young));
        }

        [Fact]
        public void A_comet_seeds_life_and_life_compounds_into_minds()
        {
            var sim = Empty();
            var s = Place(sim, 200, 320);
            var w = new World { X = 240, Y = 320 };
            sim.Worlds.Add(w);
            sim.Orbit(w, s);
            var c = new Comet { X = w.X, Y = w.Y };
            sim.Comets.Add(c);
            sim.Step(0.02);
            Assert.NotNull(w.Life);
            Assert.True(sim.LifeOn);
            for (int i = 0; i < 400; i++) sim.Step(0.1);
            Assert.True(w.Life.Mind);
            Assert.True(sim.LogLives > 8);
        }

        [Fact]
        public void Upgrades_cost_more_each_time_and_unlock_with_play()
        {
            var sim = Empty();
            Assert.False(sim.Unlocked(0));
            Place(sim, 100, 100); Place(sim, 300, 500);
            Assert.True(sim.Unlocked(0));
            sim.Light = 1e9;
            double c0 = sim.Cost(0);
            Assert.True(sim.Buy(0));
            Assert.True(sim.Cost(0) > c0);
            Assert.False(sim.Buy(3));
        }

        [Fact]
        public void Pacing_a_good_universe_lasts_about_nine_minutes_and_ends_in_ridiculous_numbers()
        {
            foreach (var seed in new long[] { 1, 2 })
            {
                var sim = new OutgrowSim(P, seed);
                var bot = new Autopilot(Autopilot.Style.Good, seed + 1);
                while (!sim.Ended) { bot.Act(sim); sim.Step(1.0 / 30); }
                Assert.InRange(sim.T, 7 * 60, 11 * 60);
                var r = sim.Result();
                Assert.InRange(r.LogLives, 150, 900);
                Assert.True(r.Civs.Count >= 10);
                Assert.True(r.Constants > 100);
            }
        }

        [Fact]
        public void Playing_beats_absence_and_never_popping_stars_lags_far_behind()
        {
            double good = 0, away = 0;
            foreach (var seed in new long[] { 1, 2 })
            {
                good += Autopilot.Play(P, Autopilot.Style.Good, seed).LogLives;
                away += Autopilot.Play(P, Autopilot.Style.Away, seed).LogLives;
            }
            Assert.True(away < good, $"away {away} should stay below good {good}");
            Assert.True(away > 0.5 * good, "absence is never punished hard");
            // heavy stars now go supernova by themselves and comets find the planets, so a lazy universe has some life
            Assert.True(Autopilot.Play(P, Autopilot.Style.Lazy, 1).LogLives < 0.6 * good / 2, "never touching a star should lag far behind");
        }

        [Fact]
        public void Every_law_plays_through()
        {
            foreach (var law in Law.All)
            {
                var r = Autopilot.Play(P, Autopilot.Style.Good, 3, law);
                Assert.Equal(law.Id, r.LawId);
                Assert.True(r.LogLives > 50, law.Id);
            }
        }

        [Fact]
        public void Constants_grow_the_next_universe_gently()
        {
            Assert.Equal(1, OutgrowSim.BonusFor(P, 0));
            Assert.InRange(OutgrowSim.BonusFor(P, 700), 3, 4);
        }

        [Fact]
        public void Lives_add_up_in_log_space()
        {
            Assert.Equal(2, OutgrowSim.LogSum(double.NegativeInfinity, 2));
            Assert.Equal(Math.Log10(200), OutgrowSim.LogSum(2, 2), 9);
            Assert.Equal(400, OutgrowSim.LogSum(400, 10), 9);
        }
    }
}
