using System;
using System.Collections.Generic;
using Entropile.Core.Balance;
using Entropile.Core.Json;

namespace Entropile.Services.RemoteConfig
{
    /// <summary>
    /// Remote-config overlay on balance.json (implementation concept 9.3): only the levers the concept
    /// names may change remotely, never a heat line; the result gets its own version so the Ashfall
    /// cache does not mix outcomes; the session applies it at the next Big Bang, never mid-universe.
    /// Every payload must have passed balance_sim.py --checks first (process, recorded in "approved_by").
    /// </summary>
    public static class BalanceOverlay
    {
        public static readonly HashSet<string> Allowed = new HashSet<string>
        {
            "dusk_heat", "dusk_ramp", "flare_every", "flare_len", "flare_strength", "tension_regen_s",
        };

        /// <summary>Returns a new balance, or throws if the payload touches anything not allowed.</summary>
        public static BalanceConfig Apply(string baseJson, string overlayJson)
        {
            var overlay = JsonReader.ParseObject(overlayJson);
            var root = JsonReader.ParseObject(baseJson);
            var u = root.Obj("universe");
            var values = overlay.Obj("universe");
            foreach (var k in values.Keys)
            {
                if (!Allowed.Contains(k)) throw new ArgumentException($"remote config may not change '{k}'");
                if (!u.Has(k)) throw new ArgumentException($"unknown balance key '{k}'");
                u[k] = values.Num(k);
            }
            string tag = overlay.Has("id") ? overlay.Str("id") : "remote";
            root["version"] = root.Str("version") + "+rc." + tag;
            return BalanceConfig.FromJson(JsonWriter.Write(root));
        }
    }
}
