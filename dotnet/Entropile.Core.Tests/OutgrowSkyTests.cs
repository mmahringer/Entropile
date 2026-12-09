using System;
using Entropile.Core.Json;
using Entropile.Core.Outgrow;
using Xunit;

namespace Entropile.Core.Tests
{
    /// <summary>docs/Outgrow_Ideas_v2.md step 3: a sky without edges (it wraps around) and time away played in slices.</summary>
    public class OutgrowSkyTests
    {
        static OutgrowParams P => Repo.Balance.Outgrow;

        static OutgrowSim Quiet()
        {
            var p = OutgrowParams.FromJson(null);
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
    }
}
