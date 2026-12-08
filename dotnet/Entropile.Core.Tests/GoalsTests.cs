using System;
using System.Collections.Generic;
using System.Linq;
using Entropile.Core.Json;
using Entropile.Core.Universe;
using Entropile.PresentationLogic;
using Xunit;

namespace Entropile.Core.Tests
{
    /// <summary>Goal strip, aims, Light income and Cascade advice (docs/UX_Gameplay_Improvements.md, step 1).</summary>
    public class GoalsTests
    {
        static readonly Func<string, bool> Universe1 = key => key != "M" && key != "A" && !new[] { "supernovae", "vents", "comet", "blackholes" }.Contains(key);

        [Fact]
        public void Next_beat_walks_the_unlock_table_of_universe_one()
        {
            var unlock = Repo.Balance.Universe.Unlock;
            var b = Goals.Next(120, unlock, Universe1);
            Assert.Equal("P", b.Key);
            Assert.Equal("planets form", b.Name);
            Assert.Equal(4, b.EpochsLeft, 6);
            Assert.Equal(0, b.Progress, 6);

            b = Goals.Next(110, unlock, Universe1);             // threads (113) passed, Life at 104 next
            Assert.Equal("L", b.Key);
            Assert.Equal(1.0 / 3.0, b.Progress, 6);
            Assert.Equal("6 epochs", Goals.Distance(b.EpochsLeft));

            Assert.Equal("reddwarfs", Goals.Next(50, unlock, Universe1).Key);    // no Minds or Archives in universe 1
            Assert.Equal("the long dusk", Goals.Next(50, unlock, Universe1).Name);
            var end = Goals.Next(5, unlock, Universe1);
            Assert.Equal(Goals.HeatDeathKey, end.Key);
            Assert.Equal("heat death", end.Name);
            Assert.Equal(0.5, end.Progress, 6);                 // from the Last Light at 10 to 0
            Assert.Equal("1 epoch", Goals.Distance(0.4));
            Assert.Equal("now", Goals.Distance(0));
        }

        [Fact]
        public void Next_beat_of_a_running_universe_knows_its_tiers()
        {
            var plain = Sim.Make("active");
            for (int i = 0; i < 2000 && plain.Epoch > 85 || i == 0; i++) plain.Step();
            Assert.NotEqual("M", Goals.Next(plain).Key);

            var minds = Sim.Make("active", Sim.Setup("{\"minds\": true}"));
            for (int i = 0; minds.Epoch > 84 || i == 0; i++) minds.Step();
            var b = Goals.Next(minds);
            Assert.True(b.Key == "M" || b.Key == "radiators", b.Key);    // Minds (80) and radiators share Epoch 80
        }

        [Fact]
        public void Aims_are_deterministic_and_fit_the_universe()
        {
            var a = new Aims();
            var b = new Aims();
            Assert.True(a.Begin(4, false, false, double.NaN));
            b.Begin(4, false, false, double.NaN);
            Assert.Equal(a.Picked, b.Picked);
            Assert.Equal(Aims.PerUniverse, a.Picked.Count);
            Assert.False(a.Begin(4, false, false, double.NaN));     // already picked for this universe
            foreach (var id in a.Picked)
            {
                var d = Aims.Def(id);
                Assert.False(d.NeedsMinds || d.NeedsKnots || d.NeedsBest);
            }

            for (int u = 1; u < 30; u++)
            {
                var m = new Aims();
                m.Begin(u, true, false, 0.7);
                Assert.True(Aims.Def(m.Picked[0]).NeedsMinds);         // a new tier comes with a goal
                Assert.Equal(m.Picked.Count, m.Picked.Distinct().Count());
            }
        }

        [Fact]
        public void Active_play_meets_the_universe_one_aims_and_the_summary_names_them()
        {
            var aims = new Aims();
            aims.Force(1, double.NaN, "full_flow", "resonant", "wide", "cool_dusk", "early_life");
            var sim = Sim.Make("active");
            var metAt = new Dictionary<string, double>();
            while (!sim.Ended)
            {
                sim.Step();
                foreach (var id in aims.Update(Aims.View(sim, false, false))) metAt[id] = sim.Epoch;
            }
            Assert.Contains("full_flow", metAt.Keys);
            Assert.Contains("early_life", metAt.Keys);
            Assert.DoesNotContain("resonant", metAt.Keys);      // the bot weaves the best pair, a player can do more
            Assert.Contains("wide", metAt.Keys);
            Assert.Contains("cool_dusk", metAt.Keys);           // careful play stays out of Fever (concept 5.9)
            Assert.True(metAt["cool_dusk"] < 0.1, metAt["cool_dusk"].ToString());   // only at the end
            Assert.StartsWith("4 of 5 aims · nine tenths to life", aims.Summary());
        }

        [Fact]
        public void A_dusk_in_fever_misses_the_cool_dusk_and_best_needs_a_record()
        {
            var aims = new Aims();
            aims.Force(2, 0.6, "cool_dusk", "best");
            Assert.Empty(aims.Update(new AimView { Epoch = 30, Fever = true, Meaning = 0.5 }));
            Assert.Equal(new[] { "best" }, aims.Update(new AimView { Epoch = 20, Meaning = 0.61 }));
            Assert.Empty(aims.Update(new AimView { Epoch = 0, Ended = true, Meaning = 0.7 }));
            Assert.False(aims.IsMet("cool_dusk"));
            Assert.Equal(1, aims.MetCount);
        }

        [Fact]
        public void Aims_survive_the_save()
        {
            var aims = new Aims();
            aims.Force(7, 0.8, "resonant", "flare", "best");
            aims.Update(new AimView { Epoch = 90, WovenInFlare = true });
            var settings = new JsonObject();
            aims.WriteTo(settings);
            var back = Aims.From(JsonReader.ParseObject(JsonWriter.Write(settings)));
            Assert.Equal(7, back.Universe);
            Assert.Equal(0.8, back.Best, 9);
            Assert.Equal(aims.Picked, back.Picked);
            Assert.True(back.IsMet("flare"));
            Assert.False(back.Begin(7, false, false, 0.8));       // same universe after a restart: kept
            Assert.Empty(Aims.From(new JsonObject()).Picked);
        }

        [Fact]
        public void Resonance_needs_the_cascade_order()
        {
            var tiers = new[] { Form.S, Form.P, Form.L, Form.M };
            Assert.True(Aims.InOrder(new[] { Form.P, Form.L, Form.M }, tiers));
            Assert.False(Aims.InOrder(new[] { Form.S, Form.L, Form.M }, tiers));   // skips Planets
            Assert.False(Aims.InOrder(new[] { Form.L, Form.P }, tiers));
        }

        [Fact]
        public void Light_income_ignores_purchases_and_tells_the_wait()
        {
            var inc = new LightIncome();
            double light = 0;
            inc.Sample(light, 0);
            for (int i = 0; i < 100; i++) { light += 0.5; inc.Sample(light, 0.1); }   // 5 Light per second
            Assert.Equal(5, inc.PerSecond, 6);
            light -= 40;                                                         // a purchase
            inc.Sample(light, 0.1);
            Assert.Equal(5, inc.PerSecond, 6);
            Assert.Equal(2, inc.SecondsTo(light + 10, light), 6);
            Assert.Equal(0, inc.SecondsTo(1, light));
            Assert.Equal("in 2 s", LightIncome.Label(2));
            Assert.Equal("in 3 min", LightIncome.Label(150));
            Assert.Equal("", LightIncome.Label(double.PositiveInfinity));
            Assert.Equal("", LightIncome.Label(7200));
        }

        [Fact]
        public void Cascade_advice_marks_the_weakest_link_and_projects_constants()
        {
            var live = new List<Form> { Form.S, Form.P, Form.L };
            var cap = new Dictionary<Form, double> { [Form.S] = 0.95, [Form.P] = 0.96, [Form.L] = 0.80 };
            Assert.Equal(Form.L, CascadeAdvice.Weakest(live, f => cap[f]));
            cap[Form.L] = 0.94;
            Assert.Null(CascadeAdvice.Weakest(live, f => cap[f]));               // close: no marker
            Assert.Null(CascadeAdvice.Weakest(new List<Form> { Form.S }, f => 0.1));

            Assert.Equal("full", CascadeAdvice.GainLabel(0.0001));
            Assert.Equal("+2.1 %", CascadeAdvice.GainLabel(0.021));
            Assert.Equal("+12 %", CascadeAdvice.GainLabel(0.12));

            var sim = Sim.Make("active");
            var r = sim.Run();
            Assert.Equal(r.Constants * 1.5, CascadeAdvice.ConstantsSoFar(sim, 1.5), 9);
        }
    }
}
