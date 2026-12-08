using System.Collections.Generic;
using Entropile.Core.Json;
using Entropile.Core.Universe;
using Entropile.PresentationLogic;
using Xunit;

namespace Entropile.Core.Tests
{
    /// <summary>PROVISIONAL drifting light (docs/UX_Gameplay_Improvements.md, step 2).</summary>
    public class DriftTests
    {
        static UniverseSim UntilDrift(UniverseSim sim, int maxSteps = 4000)
        {
            for (int i = 0; i < maxSteps && !sim.DriftOpen && !sim.Ended; i++) sim.Step();
            return sim;
        }

        [Fact]
        public void A_light_crosses_from_the_first_thread_on_and_fades_unguided()
        {
            var sim = UntilDrift(Sim.Make("active"));
            Assert.True(sim.DriftOpen);
            Assert.True(sim.Unlocked("threads", sim.Epoch));
            Assert.Equal(sim.Params.DriftLife - 1, sim.DriftLeft, 6);    // opened in the step just run
            for (int i = 0; i < (int)sim.Params.DriftLife + 1; i++) sim.Step();
            Assert.False(sim.DriftOpen);                                  // nobody guided it: it faded, nothing changed
            foreach (var t in sim.LiveTiers()) Assert.Equal(0, sim.GlowLeft(t));
        }

        [Fact]
        public void Absence_never_sees_a_light()
        {
            var sim = Sim.Make("active", presence: t => t < 60);       // leaves after a minute, before Threads
            for (int i = 0; i < 3000 && !sim.Ended; i++) { sim.Step(); Assert.False(sim.DriftOpen); }
        }

        [Fact]
        public void A_guided_light_makes_its_tier_glow()
        {
            var sim = UntilDrift(Sim.Make("active"));
            var twin = UntilDrift(Sim.Make("active"));
            var tier = Form.P;
            Assert.False(sim.Guide(Form.A));                              // not a live tier
            Assert.True(sim.Guide(tier));
            Assert.False(sim.DriftOpen);
            Assert.False(sim.Guide(tier));                                // one light, one glow
            Assert.Equal(sim.Params.DriftHold, sim.GlowLeft(tier), 6);
            sim.Step();
            twin.Step();
            Assert.True(sim.CaptureOf(tier) > twin.CaptureOf(tier));
            Assert.True(sim.Heat <= twin.Heat);                           // ... and, unlike a Knot, no heat: less waste
            for (int i = 0; i < (int)sim.Params.DriftHold + 2; i++) sim.Step();
            Assert.Equal(0, sim.GlowLeft(tier));
        }

        [Fact]
        public void Guiding_every_light_pays_but_less_than_weaving()
        {
            var active = Sim.Run("active");
            var drifter = Sim.Run("drifter");
            var noweave = Sim.Run("noweave");
            double gain = drifter.Meaning / active.Meaning - 1;
            Assert.InRange(gain, 0.02, 0.08);
            Assert.True(gain < active.Meaning / noweave.Meaning - 1);
        }

        [Fact]
        public void The_light_and_the_glow_survive_a_snapshot()
        {
            var sim = UntilDrift(Sim.Make("active"));
            sim.Step();
            var back = UniverseSim.Restore(Repo.Balance.Universe, JsonReader.ParseObject(JsonWriter.Write(sim.Snapshot())), new Bots.BotPlayer(Repo.Balance.Policies["active"], null));
            Assert.True(back.DriftOpen);
            Assert.Equal(sim.DriftLeft, back.DriftLeft, 9);
            Assert.True(back.Guide(Form.S));
            var again = UniverseSim.Restore(Repo.Balance.Universe, JsonReader.ParseObject(JsonWriter.Write(back.Snapshot())), new Bots.BotPlayer(Repo.Balance.Policies["active"], null));
            Assert.Equal(back.GlowLeft(Form.S), again.GlowLeft(Form.S), 9);
            Assert.False(again.DriftOpen);
        }

        [Fact]
        public void The_path_crosses_the_sky_and_a_release_finds_the_nearest_node()
        {
            var (x0, y0) = Drift.At(3, 0);
            var (x1, y1) = Drift.At(3, 1);
            Assert.True(System.Math.Abs(x1 - x0) > 1.0);                 // edge to edge
            foreach (var y in new[] { y0, y1 }) Assert.InRange(y, Drift.Top, Drift.Bottom);
            Assert.Equal(Drift.At(3, 0.4), Drift.At(3, 0.4));            // seeded

            var nodes = new List<SkyNode>
            {
                new SkyNode { Id = 1, Tier = Form.S, X = 0.5, Y = 0.4 },
                new SkyNode { Id = 2, Tier = Form.P, X = 0.55, Y = 0.4 },
                new SkyNode { Id = 3, Tier = Form.L, X = 0.2, Y = 0.4, Leaving = true },
            };
            Assert.Equal(Form.P, Drift.Target(0.56 * 430, 0.4 * 932, nodes, 430, 932, 56).Tier);
            Assert.Null(Drift.Target(0.2 * 430, 0.4 * 932, nodes, 430, 932, 56));   // only a leaving node there
            Assert.Null(Drift.Target(0.9 * 430, 0.9 * 932, nodes, 430, 932, 56));
        }

        [Fact]
        public void Guiding_a_light_meets_its_aim()
        {
            var aims = new Aims();
            aims.Force(1, double.NaN, "drift");
            var sim = UntilDrift(Sim.Make("active"));
            Assert.Empty(aims.Update(Aims.View(sim, false, false)));
            sim.Guide(Form.S);
            Assert.Equal(new[] { "drift" }, aims.Update(Aims.View(sim, false, false)));
        }
    }
}
