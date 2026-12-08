using Entropile.Core.Json;
using Entropile.Core.Universe;
using Xunit;

namespace Entropile.Core.Tests
{
    /// <summary>PROVISIONAL era crossroads (docs/UX_Gameplay_Improvements.md, step 3).</summary>
    public class CrossroadsTests
    {
        static UniverseSim Until(UniverseSim sim, double epoch)
        {
            sim.Step();                                                  // Epoch reads 0 before the first step
            while (!sim.Ended && sim.Epoch > epoch) sim.Step();
            return sim;
        }

        [Fact]
        public void A_crossroads_opens_at_its_era_and_lapses_unchosen()
        {
            var p = Repo.Balance.Universe;
            Assert.Equal(3, p.Crossroads.Count);
            var sim = Sim.Make("active");
            sim.Step();
            Assert.Equal(-1, sim.OpenCrossroads());                      // Epoch ~120: the first is at 116
            Until(sim, p.Crossroads[0].At - 0.01);
            sim.Step();
            Assert.Equal(0, sim.OpenCrossroads());
            Assert.True(sim.CrossroadsLeft(0) > 0);
            Until(sim, p.Crossroads[0].At - p.CrossroadsWindow - 0.01);
            sim.Step();
            Assert.Equal(-1, sim.OpenCrossroads());                      // nobody chose: it passed, no law
            Assert.False(sim.Decided(0));
            Assert.False(sim.ChooseLaw(0, 0));
        }

        [Fact]
        public void A_law_holds_for_the_rest_of_the_universe()
        {
            var p = Repo.Balance.Universe;
            var a = Until(Sim.Make("active"), p.Crossroads[1].At - 0.5);
            var b = Until(Sim.Make("active"), p.Crossroads[1].At - 0.5);
            Assert.Equal(1, a.OpenCrossroads());
            Assert.False(a.ChooseLaw(1, 2));                             // there are two sides
            Assert.True(a.ChooseLaw(1, 0));                              // fertile worlds: Life past its cap
            Assert.False(a.ChooseLaw(1, 1));                             // one choice per crossroads
            Assert.Equal(0, a.ChosenAt(1));
            for (int i = 0; i < 60; i++) { a.Step(); b.Step(); }
            Assert.True(a.CaptureOf(Form.L) > b.CaptureOf(Form.L));
        }

        [Fact]
        public void Laws_survive_a_snapshot_bit_for_bit()
        {
            var sim = Sim.Make("law_a");
            Until(sim, 60);
            var back = UniverseSim.Restore(Repo.Balance.Universe, JsonReader.ParseObject(JsonWriter.Write(sim.Snapshot())),
                                           new Bots.BotPlayer(Repo.Balance.Policies["law_a"], null));
            Assert.Equal(0, back.ChosenAt(0));
            Assert.Equal(0, back.ChosenAt(1));
            var r1 = sim.Run();
            var r2 = back.Run();
            Assert.Equal(r1.Meaning, r2.Meaning);
            Assert.Equal(r1.Constants, r2.Constants);
        }

        [Fact]
        public void Both_sides_matter_and_neither_dominates()
        {
            double active = Sim.Run("active").Meaning;
            double a = Sim.Run("law_a").Meaning / active - 1, b = Sim.Run("law_b").Meaning / active - 1;
            Assert.InRange(a, -0.04, 0.08);
            Assert.InRange(b, -0.04, 0.08);
            Assert.True(System.Math.Abs(a - b) < 0.06);
        }
    }
}
