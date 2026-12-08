using System.Collections.Generic;
using System.Linq;
using Entropile.Core.Universe;
using Entropile.PresentationLogic;
using Xunit;

namespace Entropile.Core.Tests
{
    public class PresentationLogicTests
    {
        static readonly IReadOnlyList<IReadOnlyList<(double x, double y)>> NoThreads = new List<IReadOnlyList<(double, double)>>();

        static (NodeLayout layout, SkyNode s, SkyNode p, SkyNode l) ThreeNodes()
        {
            var layout = new NodeLayout(1);
            var tiers = new[] { Form.S, Form.P, Form.L };
            layout.Update(tiers, t => 1.0, 0.1);
            for (int i = 0; i < 30; i++) layout.Update(tiers, t => 1.0, 0.1);
            var s = layout.Nodes.First(n => n.Tier == Form.S);
            var p = layout.Nodes.First(n => n.Tier == Form.P);
            var l = layout.Nodes.First(n => n.Tier == Form.L);
            return (layout, s, p, l);
        }

        static GestureResult Draw(WeaveGesture g, params SkyNode[] through)
        {
            double t = 0;
            g.Down(through[0].X, through[0].Y, t);
            foreach (var n in through.Skip(1)) { t += 0.2; g.Move(n.X, n.Y, t); }
            var last = through[through.Length - 1];
            return g.Up(last.X, last.Y, t + 0.1, NoThreads, false);
        }

        [Fact]
        public void Node_counts_follow_shares_and_the_layout_is_seeded()
        {
            var a = new NodeLayout(42);
            var b = new NodeLayout(42);
            var tiers = new[] { Form.S, Form.P, Form.L };
            for (int i = 0; i < 40; i++)
            {
                a.Update(tiers, t => t == Form.S ? 0.8 : 0.1, 0.1);
                b.Update(tiers, t => t == Form.S ? 0.8 : 0.1, 0.1);
            }
            Assert.Equal(a.Nodes.Select(n => (n.X, n.Y)), b.Nodes.Select(n => (n.X, n.Y)));
            int stars = a.Nodes.Count(n => n.Tier == Form.S && !n.Leaving);
            Assert.True(stars > a.Nodes.Count(n => n.Tier == Form.P && !n.Leaving));
            Assert.InRange(a.Nodes.Count(n => !n.Leaving), 3, 24);
        }

        [Fact]
        public void A_leaving_node_hands_its_Threads_to_the_nearest_node_of_its_tier()
        {
            var (layout, s, _, _) = ThreeNodes();
            var other = layout.Nodes.FirstOrDefault(n => n.Tier == Form.S && n != s);
            Assert.NotNull(other);
            Assert.Equal(Form.S, layout.Reanchor(s).Tier);
        }

        [Fact]
        public void Drawing_downhill_through_lights_weaves_a_Thread()
        {
            var (layout, s, p, l) = ThreeNodes();
            var g = new WeaveGesture(layout);
            var r = Draw(g, s, p, l);
            Assert.Equal(GestureKind.Weave, r.Kind);
            Assert.Equal(new[] { Form.S, Form.P, Form.L }, r.Tiers);
            Assert.False(r.SkipsTiers);
            var skip = Draw(g, s, l);
            Assert.True(skip.SkipsTiers);
            var uphill = Draw(g, l, s);
            Assert.Equal(GestureKind.None, uphill.Kind);
            Assert.False(uphill.ValidOrder);
        }

        [Fact]
        public void A_tap_inspects_empty_sky_pans_and_crossing_a_Thread_ties_a_Knot()
        {
            var (layout, s, p, l) = ThreeNodes();
            var g = new WeaveGesture(layout);
            g.Down(s.X, s.Y, 0);
            Assert.Equal(GestureKind.Inspect, g.Up(s.X, s.Y, 0.1, NoThreads, true).Kind);
            g.Down(0.001, 0.999, 0);
            g.Move(0.3, 0.9, 0.2);
            Assert.Equal(GestureKind.Pan, g.Up(0.4, 0.9, 0.3, NoThreads, true).Kind);
            var midX = (s.X + p.X) / 2;
            var crossing = new List<IReadOnlyList<(double, double)>> { new List<(double, double)> { (midX, -1.0), (midX, 2.0) } };
            g.Down(s.X, s.Y, 0);
            g.Move(p.X, p.Y, 0.2);
            Assert.Equal(GestureKind.Knot, g.Up(p.X, p.Y, 0.3, crossing, true).Kind);
        }

        [Fact]
        public void Commands_from_gestures_change_the_universe_like_a_bot_would()
        {
            var human = new HumanPlayer();
            var sim = new UniverseSim(Repo.Balance.Universe, new UniverseSetup(), human);
            while (!sim.Unlocked("threads", sim.Epoch) || sim.Epoch == 0) sim.Step();
            human.Enqueue(new Command.WeaveChain { Tiers = new[] { Form.S, Form.P } });
            sim.Step();
            Assert.True(human.Log.Single().ok);
            Assert.Single(sim.Threads);
            Assert.True(sim.Shaped);
            human.Enqueue(new Command.Cut { Thread = sim.Threads[0] });
            sim.Step();
            Assert.Empty(sim.Threads);
        }
    
        [Fact]
        public void A_tap_stirs_a_tier_for_a_Light_burst_then_it_rests()
        {
            var human = new HumanPlayer();
            var sim = new UniverseSim(Repo.Balance.Universe, new UniverseSetup(), human);
            sim.Step();
            double light = sim.Light, gain = sim.StirGain(Form.S);
            Assert.True(gain > 0);
            Command applied = null;
            human.Applied = (c, ok) => { if (ok) applied = c; };
            human.Enqueue(new Command.Stir { Tier = Form.S });
            human.Flush(sim);                                  // answered in the same frame, not at the next step
            Assert.Equal(light + gain, sim.Light, 9);
            Assert.Equal(gain, ((Command.Stir)applied).Gained, 9);
            Assert.False(sim.CanStir(Form.S));
            Assert.Equal(0.0, sim.Stir(Form.S));               // resting
            Assert.False(sim.CanStir(Form.L));                 // not live yet
            while (sim.StirRest(Form.S) > 0) sim.Step();
            Assert.True(sim.CanStir(Form.S));
        }

        [Fact]
        public void The_stir_clock_survives_a_save()
        {
            var sim = new UniverseSim(Repo.Balance.Universe, new UniverseSetup(), new HumanPlayer());
            sim.Step();
            sim.Stir(Form.S);
            var back = UniverseSim.Restore(Repo.Balance.Universe, sim.Snapshot(), new HumanPlayer());
            Assert.False(back.CanStir(Form.S));
            Assert.Equal(sim.StirRest(Form.S), back.StirRest(Form.S));
        }

        [Fact]
        public void Impact_tells_hand_purchases_from_Self_Organization_and_fires_milestones_once()
        {
            var human = new HumanPlayer();
            var sim = new UniverseSim(Repo.Balance.Universe, new UniverseSetup { AutoFromStart = true }, human);
            var impact = new Impact();
            human.Applied = (c, ok) => impact.Applied(c, ok, sim);
            impact.Begin(1, sim);
            int hand = 0, auto = 0, starMilestones = 0;
            for (int t = 0; t < 900 && !sim.Ended; t++)
            {
                if (sim.Light >= sim.Cost(Form.S)) { human.Enqueue(new Command.BuyForm { Form = Form.S }); human.Flush(sim); }
                sim.Step();
                impact.Observe(sim);
                foreach (var ev in impact.Pending)
                {
                    if (ev.Kind == ImpactKind.Bought) hand++;
                    if (ev.Kind == ImpactKind.AutoBought) auto++;
                    if (ev.Kind == ImpactKind.FormMilestone && ev.Tier == Form.S && ev.Value == 10) starMilestones++;
                }
                impact.Clear();
            }
            Assert.True(hand > 5);
            Assert.Equal(hand, impact.Log.Bought[(int)Form.S]);
            Assert.True(auto > 0);
            Assert.Equal(1, starMilestones);
            Assert.True(impact.Log.MeaningByEpoch.Count > 0);
        }

        [Fact]
        public void The_creation_log_survives_a_save_and_a_new_universe_starts_a_new_one()
        {
            var log = new CreationLog();
            log.Reset(3);
            log.Bought[(int)Form.P] = 4; log.Woven = 2; log.LongestChain = 3; log.StirLight = 12.5;
            log.MeaningByEpoch.Add(0.01); log.MeaningByEpoch.Add(0.02);
            log.Milestones.Add("f:S:10");
            var settings = new Entropile.Core.Json.JsonObject();
            log.WriteTo(settings);
            var json = Entropile.Core.Json.JsonWriter.Write(settings);
            var back = CreationLog.From(Entropile.Core.Json.JsonReader.ParseObject(json));
            Assert.Equal(3, back.Universe);
            Assert.Equal(4, back.Bought[(int)Form.P]);
            Assert.Equal(3, back.LongestChain);
            Assert.Equal(12.5, back.StirLight);
            Assert.Equal(2, back.MeaningByEpoch.Count);
            Assert.Contains("f:S:10", back.Milestones);
            var impact = new Impact { Log = back };
            impact.Begin(3, null);
            Assert.Equal(4, impact.Log.Bought[(int)Form.P]);
            impact.Begin(4, null);
            Assert.Equal(0, impact.Log.Bought[(int)Form.P]);
        }
}
}
