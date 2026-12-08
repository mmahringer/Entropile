using System.Collections.Generic;
using Entropile.Core.Json;

namespace Entropile.Core.Balance
{
    /// <summary>
    /// balance/balance.json: the one file of numbers shared with balance_sim.py. Unity loads it as
    /// a TextAsset; the .NET tests read it from the repo. Journey numbers are kept as raw JSON until
    /// Entropile.Meta is ported.
    /// </summary>
    public sealed class BalanceConfig
    {
        public string Version;
        public UniverseParams Universe;
        public Dictionary<string, BotPolicyDef> Policies = new Dictionary<string, BotPolicyDef>();
        public Dictionary<string, JsonObject> Presets = new Dictionary<string, JsonObject>();
        public JsonObject Journey;
        /// <summary>The Outgrow core (docs/Fun_Redesign.md): its own block, untouched by the classic universe.</summary>
        public Entropile.Core.Outgrow.OutgrowParams Outgrow;

        public static BalanceConfig FromJson(string json)
        {
            var root = JsonReader.ParseObject(json);
            var cfg = new BalanceConfig
            {
                Version = root.Str("version"),
                Universe = UniverseParams.FromJson(root.Obj("universe")),
                Journey = root.Obj("journey"),
                Outgrow = Entropile.Core.Outgrow.OutgrowParams.FromJson(root.Has("outgrow") ? root.Obj("outgrow") : null),
            };
            var pol = root.Obj("policies");
            foreach (var name in pol.Keys) cfg.Policies[name] = BotPolicyDef.FromJson(name, pol.Obj(name));
            var pre = root.Obj("presets");
            foreach (var name in pre.Keys) cfg.Presets[name] = pre.Obj(name);
            return cfg;
        }
    }

    /// <summary>
    /// A scripted player from the simulator (active, checkin, idle, sloppy, ...). These are the
    /// headless bot runs; a human player sends the same commands through the Sky.
    /// </summary>
    public sealed class BotPolicyDef
    {
        public string Name;
        public string Schedule;        // always / checkin / idle
        public double ActEvery;        // seconds between acts while present
        public string Weave;           // null, "smart", "naive", "shortcut"
        public string Knots;           // null, "managed", "reckless"
        public bool Dodge;             // looks away when the fuse is lit
        public double? StopBuyingMin;  // stops buying (and automation) after this many minutes
        public bool Stir;              // PROVISIONAL: taps every rested tier for its Light burst
        public bool Drift;             // PROVISIONAL: guides every drifting light into the weakest tier
        public int? Law;               // PROVISIONAL: always takes this side (0 / 1) of an era crossroads

        public static BotPolicyDef FromJson(string name, JsonObject o)
        {
            foreach (var k in o.Keys)
                if (k != "schedule" && k != "act_every" && k != "weave" && k != "knots" && k != "dodge" && k != "stop_buying_min" && k != "stir" && k != "drift" && k != "law")
                    throw new System.FormatException($"policy '{name}': unknown key '{k}'");
            return new BotPolicyDef
            {
                Name = name,
                Schedule = o.Str("schedule"),
                ActEvery = o.Num("act_every"),
                Weave = o.Has("weave") ? (string)o["weave"] : null,
                Knots = o.Has("knots") ? (string)o["knots"] : null,
                Dodge = o.Bool("dodge"),
                Stir = o.Bool("stir"),
                Drift = o.Bool("drift"),
                Law = o.Has("law") ? o.Int("law") : (int?)null,
                StopBuyingMin = o.Has("stop_buying_min") ? o.Num("stop_buying_min") : (double?)null,
            };
        }
    }
}
