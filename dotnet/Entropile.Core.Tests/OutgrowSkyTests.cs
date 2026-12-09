using System;
using System.Linq;
using Entropile.Core.Json;
using Entropile.Core.Outgrow;
using Xunit;

namespace Entropile.Core.Tests
{
    /// <summary>docs/Outgrow_Ideas_v2.md step 3: a sky without edges (endless, or wrapping around) and time away played in slices.</summary>
    public class OutgrowSkyTests
    {
        static OutgrowParams P => Repo.Balance.Outgrow;

        /// <summary>The wrapping sky (the first version of step 3, still supported by the core).</summary>
        static OutgrowSim Quiet()
        {
            var p = OutgrowParams.FromJson(null);
            p.Wrap = 1; p.Endless = 0;
            p.NebMax = 0; p.NebMaxCap = 0;
            var sim = new OutgrowSim(p, 1);
            sim.Nebulae.Clear();
            sim.Comets.Clear();
            return sim;
        }

        [Fact]
        public void Distances_take_the_short_way_around()
        {
            var sim = Quiet();
            Assert.Equal(20, sim.DX(790, 10), 9);
            Assert.Equal(-20, sim.DX(10, 790), 9);
            Assert.Equal(30, sim.DY(1265, 15), 9);
            Assert.Equal(100, sim.DX(100, 200), 9);
        }

        [Fact]
        public void A_body_leaving_one_edge_comes_back_on_the_other()
        {
            var sim = Quiet();
            var n = new Nebula { X = 795, Y = 640, Charge = 0.6 };
            sim.Nebulae.Add(n);
            var s = sim.Ignite(n);
            s.Life = 999; s.X = 795; s.Y = 640; s.Vx = 60; s.Vy = 0;
            sim.Step(0.5);
            Assert.InRange(s.X, 0, 60);
            Assert.InRange(s.Y, 600, 680);
        }

        [Fact]
        public void Gravity_reaches_across_the_seam()
        {
            var sim = Quiet();
            Star Put(double x)
            {
                var n = new Nebula { X = x, Y = 640, Charge = 0.6 };
                sim.Nebulae.Add(n);
                var s = sim.Ignite(n);
                s.Life = 999; s.X = x; s.Y = 640; s.Vx = s.Vy = 0;
                return s;
            }
            var a = Put(780);
            var b = Put(20);              // 40 units apart through the seam, 760 the long way
            sim.Step(1.0 / 30);
            Assert.True(a.Vx > 0, "the left star falls right, through the seam");
            Assert.True(b.Vx < 0, "the right star falls left, through the seam");
        }

        [Fact]
        public void Comets_fade_out_instead_of_flying_off_the_sky()
        {
            var sim = Quiet();
            var c = new Comet { X = 400, Y = 640, Vx = 40, Vy = 10 };
            sim.Comets.Add(c);
            sim.Step(P.CometLife * 0.5);
            Assert.Contains(c, sim.Comets);
            sim.Step(P.CometLife * 0.6 + 1);
            Assert.DoesNotContain(c, sim.Comets);
        }

        [Fact]
        public void Time_away_in_slices_ends_where_the_whole_absence_ends()
        {
            var start = new OutgrowJourney(P, 21);
            start.Sim.Step(5);
            string saved = JsonWriter.Write(start.ToJson());
            var whole = OutgrowJourney.FromJson(P, JsonReader.ParseObject(saved));
            var sliced = OutgrowJourney.FromJson(P, JsonReader.ParseObject(saved));

            var r1 = whole.Away(240);
            var run = sliced.BeginAway(240);
            int frames = 0;
            double last = -1;
            while (!run.Advance(2))
            {
                Assert.True(run.Progress >= last);
                last = run.Progress;
                frames++;
            }
            Assert.True(frames > 10, "a long absence takes many frames, so a phone never freezes");
            Assert.Equal(1, run.Progress, 9);
            Assert.Equal(r1.LogLivesAfter, run.Report.LogLivesAfter, 9);
            Assert.Equal(r1.Ignited, run.Report.Ignited);
            Assert.Equal(JsonWriter.Write(whole.ToJson()), JsonWriter.Write(sliced.ToJson()));
        }
    
        // ---- the endless sky ----

        static OutgrowSim Open(long seed = 1)
        {
            var p = OutgrowParams.FromJson(null);
            p.NebMax = 0; p.NebMaxCap = 0;
            var sim = new OutgrowSim(p, seed);
            return sim;
        }

        [Fact]
        public void The_balance_sky_is_endless()
        {
            Assert.True(P.Endless > 0);
            Assert.Equal(0, P.Wrap);
        }

        [Fact]
        public void Looking_somewhere_new_makes_that_region_and_only_once()
        {
            var sim = Open();
            Assert.Contains(sim.RegionOf(sim.CenterX, sim.CenterY), sim.Regions);
            var far = (x: 4000.0, y: -3000.0);
            var r = sim.RegionOf(far.x, far.y);
            Assert.DoesNotContain(r, sim.Regions);
            Assert.DoesNotContain(sim.Nebulae, n => sim.RegionOf(n.X, n.Y) == r);

            sim.Look(far.x, far.y);
            Assert.Contains(r, sim.Regions);
            int there = sim.Nebulae.Count(n => sim.RegionOf(n.X, n.Y) == r);
            Assert.InRange(there, (int)P.RegionGasMin, (int)P.RegionGasMax);
            int all = sim.Nebulae.Count + sim.Stars.Count + sim.Comets.Count;
            sim.Look(far.x + 10, far.y + 10);
            Assert.Equal(all, sim.Nebulae.Count + sim.Stars.Count + sim.Comets.Count);
        }

        [Fact]
        public void A_region_is_the_same_for_a_seed_whenever_it_is_found()
        {
            var a = Open(9); var b = Open(9);
            b.Step(3);                        // found later, after other things happened
            a.Look(-2500, 2600); b.Look(-2500, 2600);
            var r = a.RegionOf(-2500, 2600);
            var pa = a.Nebulae.Where(n => a.RegionOf(n.X, n.Y) == r).Select(n => (n.X, n.Y, n.Radius)).ToList();
            var pb = b.Nebulae.Where(n => b.RegionOf(n.X, n.Y) == r).Select(n => (n.X, n.Y, n.Radius)).ToList();
            Assert.NotEmpty(pa);
            Assert.Equal(pa, pb);
        }

        [Fact]
        public void Far_from_the_big_bang_the_gas_is_richer()
        {
            var sim = Open(3);
            double x = sim.CenterX + P.RegionW * 8, y = sim.CenterY;
            sim.Look(x, y);
            var r = sim.RegionOf(x, y);
            Assert.All(sim.Nebulae.Where(n => sim.RegionOf(n.X, n.Y) == r), n => Assert.Equal((int)P.RegionRichMax, n.Z));
        }

        [Fact]
        public void Nothing_bounces_off_an_edge_any_more()
        {
            var sim = Open();
            sim.Nebulae.Clear(); sim.Comets.Clear();
            var n = new Nebula { X = 790, Y = 640, Charge = 0.6 };
            sim.Nebulae.Add(n);
            var s = sim.Ignite(n);
            s.Life = 999; s.X = 790; s.Y = 640; s.Vx = 80; s.Vy = 0;
            sim.Step(1);
            Assert.True(s.X > 840, "the star flies on past where the old edge was");
            Assert.True(s.Vx > 0);
        }

        [Fact]
        public void The_seen_regions_and_the_view_survive_a_save()
        {
            var sim = Open(5);
            sim.Look(3000, 3000);
            sim.Step(1);
            var back = OutgrowSim.FromJson(sim.P, JsonReader.ParseObject(JsonWriter.Write(sim.ToJson())));
            Assert.Equal(sim.Regions.OrderBy(r => r).ToList(), back.Regions.OrderBy(r => r).ToList());
            Assert.Equal(3000, back.FocusX, 9);
            int all = back.Nebulae.Count + back.Stars.Count;
            back.Look(3000, 3000);
            Assert.Equal(all, back.Nebulae.Count + back.Stars.Count);
        }
    }
}
