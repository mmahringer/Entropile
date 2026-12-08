using System;
using System.Collections.Generic;
using Entropile.Core.Universe;

namespace Entropile.PresentationLogic
{
    /// <summary>The next beat of the running universe and how far away it is (the goal strip).</summary>
    public struct NextBeat
    {
        public string Key, Name;
        /// <summary>The Epoch the beat arrives at, and the Epoch of the beat before it (or 120).</summary>
        public double At, From;
        public double EpochsLeft;
        /// <summary>0 at the previous beat → 1 when this one arrives.</summary>
        public double Progress;
    }

    /// <summary>
    /// The goal strip under the HUD (docs/UX_Gameplay_Improvements.md, step 1): the next beat of this universe
    /// from the unlock table in balance.json, named in the player's words, with the Epochs to go. Beats this
    /// universe does not have (Minds before Emergence, the provisional beats while they are off, automation
    /// that already runs from the Big Bang) are left out. Shows what is coming, never what to do.
    /// </summary>
    public static class Goals
    {
        /// <summary>Player-facing names; a key missing here is not shown as a beat.</summary>
        public static readonly IReadOnlyDictionary<string, string> Names = new Dictionary<string, string>
        {
            ["P"] = "planets form",
            ["threads"] = "threads",
            ["L"] = "life awakens",
            ["supernovae"] = "supernovae",
            ["selforg"] = "self-organization",
            ["radiators"] = "radiators",
            ["M"] = "minds awaken",
            ["vents"] = "vent threads",
            ["A"] = "archives",
            ["comet"] = "a comet",
            ["reddwarfs"] = "the long dusk",
            ["blackholes"] = "black holes",
            ["lastlight"] = "the last light",
        };

        public const string HeatDeathKey = "heat_death";

        /// <summary>
        /// The next beat below <paramref name="epoch"/>. <paramref name="beats"/> are (key, Epoch) pairs in any
        /// order; <paramref name="has"/> says whether this universe has the beat. Heat Death at Epoch 0 always ends
        /// the list.
        /// </summary>
        public static NextBeat Next(double epoch, IEnumerable<KeyValuePair<string, double>> beats, Func<string, bool> has)
        {
            var list = new List<KeyValuePair<string, double>>();
            foreach (var kv in beats)
                if (Names.ContainsKey(kv.Key) && (has == null || has(kv.Key))) list.Add(kv);
            list.Add(new KeyValuePair<string, double>(HeatDeathKey, 0));
            list.Sort((a, b) => b.Value.CompareTo(a.Value));       // 116, 113, 104, ... 0

            double from = 120;
            foreach (var kv in list)
            {
                if (kv.Value < epoch)
                {
                    double span = Math.Max(1e-9, from - kv.Value);
                    return new NextBeat
                    {
                        Key = kv.Key,
                        Name = kv.Key == HeatDeathKey ? "heat death" : Names[kv.Key],
                        At = kv.Value,
                        From = from,
                        EpochsLeft = Math.Max(0, epoch - kv.Value),
                        Progress = Math.Max(0, Math.Min(1, (from - epoch) / span)),
                    };
                }
                from = Math.Min(from, kv.Value);
            }
            return new NextBeat { Key = HeatDeathKey, Name = "heat death", At = 0, From = from, EpochsLeft = Math.Max(0, epoch), Progress = 1 };
        }

        /// <summary>The next beat of a running universe.</summary>
        public static NextBeat Next(UniverseSim sim)
        {
            var p = sim.Params;
            var tiers = new HashSet<Form>(sim.Tiers);
            return Next(sim.Epoch, p.Unlock, key =>
            {
                switch (key)
                {
                    case "M": return tiers.Contains(Form.M);
                    case "A": return tiers.Contains(Form.A);
                    case "selforg": return !sim.Setup.AutoFromStart;
                    case "supernovae": case "vents": case "comet": case "blackholes": return p.Beats;
                    default: return true;
                }
            });
        }

        /// <summary>"6 epochs", "1 epoch", "now".</summary>
        public static string Distance(double epochsLeft)
        {
            int n = (int)Math.Ceiling(epochsLeft - 1e-9);
            if (n <= 0) return "now";
            return n == 1 ? "1 epoch" : n + " epochs";
        }
    }
}
