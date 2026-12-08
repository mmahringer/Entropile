using System.Collections.Generic;
using Entropile.Core.Json;
using Entropile.Core.Universe;

namespace Entropile.PresentationLogic
{
    /// <summary>The colour a moment is told in (mockup toasts: life green, gold, amber, red, blue).</summary>
    public enum MomentTone { Ink, Gold, Amber, Red, Life, Blue, Star }

    /// <summary>A full-screen wash under the moment: a bloom that fades out.</summary>
    public enum MomentFlash { None, White, Tone, Dark }

    /// <summary>How a first-time event is shown. Purely presentation: no moment changes the universe.</summary>
    public sealed class FirstMoment
    {
        public string Id;
        public string Toast;                 // the pill on the Sky (mockups 05, 09, 16, 17), null for none
        public MomentTone Tone;
        public MomentFlash Flash;
        public double FlashSeconds = 1.6;
        public Form? Ripple;                 // rings spreading from the first light of this tier
        public bool RippleCenter;            // rings from the middle of the Sky (a Big Bang)
        public bool Flicker;                 // the Order exponent flickers (payment as theme, mockup 03)
        public bool Emerge;                  // the exponent fades in from nothing (the first Big Bang)
        public bool ThreadsGlow;             // the Threads brighten for a moment
        public string CardTitle, CardText, CardAside;   // a "Discovered" card (mockup 14), null for none
    }

    /// <summary>
    /// First-time events (concept 5.13's beats, mockups 02–19): each plays an animation once in the whole
    /// journey, then never again. Which ones were seen lives in the save's Archive settings, so they
    /// survive restarts and Big Bangs, and a hard reset (a new save) brings them all back.
    /// </summary>
    public sealed class FirstMoments
    {
        public const string Key = "firsts";
        readonly HashSet<string> _seen = new HashSet<string>();

        public static FirstMoments From(JsonObject settings)
        {
            var m = new FirstMoments();
            if (settings != null && settings.Has(Key) && settings[Key] is string v)
                foreach (var id in v.Split(','))
                    if (id.Length > 0) m._seen.Add(id);
            return m;
        }

        public void WriteTo(JsonObject settings)
        {
            var ids = new List<string>(_seen);
            ids.Sort(System.StringComparer.Ordinal);
            settings[Key] = string.Join(",", ids);
        }

        public bool Seen(string id) => _seen.Contains(id);

        /// <summary>The moment for an event the first time it happens; null if seen before or not a moment.</summary>
        public FirstMoment Trigger(string id)
        {
            if (_seen.Contains(id)) return null;
            var m = Define(id);
            if (m == null) return null;
            _seen.Add(id);
            return m;
        }

        /// <summary>Every event that has a first-time moment.</summary>
        public static readonly string[] Ids =
        {
            "big_bang", "first_form", "unlock:P", "first_thread", "flare", "unlock:L", "unlock:selforg", "haze",
            "fever_enter", "fuse_lit", "extinction", "unlock:M", "unlock:A", "heat_death", "second_big_bang",
        };

        public static FirstMoment Define(string id)
        {
            switch (id)
            {
                case "big_bang":
                    return new FirstMoment { Id = id, Flash = MomentFlash.White, FlashSeconds = 2.6, RippleCenter = true, Emerge = true, Tone = MomentTone.Ink };
                case "first_form":
                    return new FirstMoment { Id = id, Ripple = Form.S, Flicker = true, Tone = MomentTone.Star, Toast = "Stars · the first Form" };
                case "unlock:P":
                    return new FirstMoment { Id = id, Ripple = Form.P, Tone = MomentTone.Blue, Toast = "Planets · the dust holds still" };
                case "first_thread":
                    return new FirstMoment { Id = id, ThreadsGlow = true, Tone = MomentTone.Gold, Toast = "Thread · the fall bends" };
                case "flare":
                    return new FirstMoment { Id = id, Tone = MomentTone.Star, Flash = MomentFlash.Tone, FlashSeconds = 1.2, ThreadsGlow = true, Toast = "Flare · Threads ×1.6" };
                case "unlock:L":
                    return new FirstMoment { Id = id, Ripple = Form.L, Tone = MomentTone.Life, Flash = MomentFlash.Tone, FlashSeconds = 2.2, Toast = "Life · the first living world" };
                case "unlock:selforg":
                    return new FirstMoment
                    {
                        Id = id, Tone = MomentTone.Gold, Flash = MomentFlash.Tone,
                        CardTitle = "Self-Organization",
                        CardText = "The universe has begun to arrange itself. Every 30 s it buys a Form, also while you are away. It fills any tier below 8 Forms first, then buys the cheapest.",
                        CardAside = "It never looks for the bottleneck. You still do.",
                    };
                case "haze":
                    return new FirstMoment { Id = id, Tone = MomentTone.Amber, Flash = MomentFlash.Tone, FlashSeconds = 2.0, Toast = "Haze · the sky dims" };
                case "fever_enter":
                    return new FirstMoment { Id = id, Tone = MomentTone.Red, Flash = MomentFlash.Tone, FlashSeconds = 1.4, Flicker = true, Toast = "Fever · capture falls" };
                case "fuse_lit":
                    return new FirstMoment { Id = id, Tone = MomentTone.Red, Flash = MomentFlash.Tone, FlashSeconds = 1.0, Toast = "Scorch · the fuse is lit · cool it" };
                case "extinction":
                    return new FirstMoment { Id = id, Tone = MomentTone.Red, Flash = MomentFlash.White, FlashSeconds = 1.8, Ripple = Form.L, Toast = "Extinction · a Heat Scar" };
                case "unlock:M":
                    return new FirstMoment { Id = id, Ripple = Form.M, Tone = MomentTone.Blue, Flash = MomentFlash.Tone, Toast = "Minds · a thought, far down" };
                case "unlock:A":
                    return new FirstMoment { Id = id, Ripple = Form.A, Tone = MomentTone.Gold, Toast = "Archives · memory that outlives" };
                case "heat_death":
                    return new FirstMoment { Id = id, Flash = MomentFlash.Dark, FlashSeconds = 3.0 };
                case "second_big_bang":
                    return new FirstMoment { Id = id, Flash = MomentFlash.White, FlashSeconds = 2.0, RippleCenter = true, Emerge = true, Toast = "A new Big Bang · new constants" };
                default:
                    return null;
            }
        }
    }
}
