using System;
using System.Collections.Generic;
using System.Linq;
using Entropile.Core.Universe;
using Entropile.PresentationLogic;
using Xunit;

namespace Entropile.Core.Tests
{
    /// <summary>The score's rules and the placeholder voices (concept 8, implementation concept 6).</summary>
    public class SoundscapeTests
    {
        [Fact]
        public void Each_live_tier_adds_a_layer_mixed_by_share_and_dead_tiers_are_silent()
        {
            var live = new List<Form> { Form.S, Form.P };
            var share = new Dictionary<Form, double> { [Form.S] = 0.75, [Form.P] = 0.25 };
            var mix = Soundscape.Mix(live, f => share.TryGetValue(f, out var v) ? v : 0);
            Assert.True(mix[Form.S] > mix[Form.P]);
            Assert.True(mix[Form.P] > 0);
            Assert.Equal(0, mix[Form.L]);
            Assert.Equal(0, mix[Form.M]);
            Assert.All(mix.Values, v => Assert.InRange(v, 0, 0.8));
            var quiet = Soundscape.Mix(live, f => share.TryGetValue(f, out var v) ? v : 0, 0.35);
            Assert.True(quiet[Form.S] < mix[Form.S]);
        }

        [Fact]
        public void The_score_sinks_a_semitone_per_era_and_slows_down()
        {
            Assert.Equal(1.0, Soundscape.EraPitch(0), 9);
            double prev = 2;
            for (double t = 0; t <= 1.0; t += 0.05)
            {
                double p = Soundscape.EraPitch(t);
                Assert.True(p <= prev + 1e-12);
                prev = p;
            }
            Assert.Equal(Math.Pow(2, -4 / 12.0), Soundscape.EraPitch(1.0), 9);
            Assert.True(Soundscape.PluckInterval(1) > Soundscape.PluckInterval(0));
        }

        [Fact]
        public void Layers_loop_without_a_click_and_stay_in_range()
        {
            foreach (var tier in Soundscape.Layered)
            {
                var x = Synth.Layer(tier, 2);
                Assert.Equal(2 * Synth.Rate, x.Length);
                Assert.All(x, v => Assert.InRange(v, -1f, 1f));
                Assert.True(x.Max() > 0.05f, tier + " is silent");
                // the end meets the start: the jump from the last sample to the first is no bigger than any step inside
                double step = 0;
                for (int i = 1; i < x.Length; i++) step = Math.Max(step, Math.Abs(x[i] - x[i - 1]));
                Assert.True(Math.Abs(x[0] - x[x.Length - 1]) <= step * 1.05, tier + " clicks at the loop");
            }
        }

        [Fact]
        public void Cues_and_plucks_fade_in_and_out_and_never_clip()
        {
            foreach (var name in Synth.Cues)
            {
                var x = Synth.Cue(name);
                Assert.NotEmpty(x);
                Assert.All(x, v => Assert.InRange(v, -1f, 1f));
                Assert.True(Math.Abs(x[x.Length - 1]) < 0.01f, name + " ends with a click");
                Assert.True(x.Max() > 0.02f, name + " is silent");
            }
            var p = Synth.Pluck(220, 1.0, 5);
            Assert.Equal(p, Synth.Pluck(220, 1.0, 5));                     // seeded: the same pluck every time
            Assert.True(Math.Abs(p[p.Length - 1]) < 0.01f);
            Assert.Equal(220.0, Synth.LoopFit(220, 2), 9);
            Assert.Equal(220.5, Synth.LoopFit(220.3, 2), 9);
        }

        [Fact]
        public void Haptics_speak_softly_and_the_Heat_Death_fades_long()
        {
            Assert.Single(HapticCues.Pattern(HapticCues.Kind.Epoch));
            Assert.True(HapticCues.Pattern(HapticCues.Kind.Epoch)[0].amp < 0.5f);
            var hd = HapticCues.Pattern(HapticCues.Kind.HeatDeath);
            Assert.True(HapticCues.TotalMs(HapticCues.Kind.HeatDeath) >= 1000);
            for (int i = 1; i < hd.Length; i++) Assert.True(hd[i].amp <= hd[i - 1].amp);
            Assert.Empty(HapticCues.Pattern(HapticCues.Kind.None));
            Assert.Equal(HapticCues.Kind.Extinction, HapticCues.ForEvent("extinction"));
            Assert.Equal(HapticCues.Kind.None, HapticCues.ForEvent("unlock:L"));
        }
    }
}
