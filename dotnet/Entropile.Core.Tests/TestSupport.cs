using System;
using System.IO;
using Entropile.Core.Balance;
using Entropile.Core.Bots;
using Entropile.Core.Json;
using Entropile.Core.Universe;

namespace Entropile.Core.Tests
{
    /// <summary>Finds balance.json and the parity files from the test's working directory.</summary>
    public static class Repo
    {
        static string _root;

        public static string Root
        {
            get
            {
                if (_root != null) return _root;
                var dir = new DirectoryInfo(AppContext.BaseDirectory);
                while (dir != null && !File.Exists(Path.Combine(dir.FullName, "balance", "balance.json"))) dir = dir.Parent;
                return _root = dir?.FullName ?? throw new InvalidOperationException("repo root with balance/balance.json not found");
            }
        }

        public static string BalancePath => Environment.GetEnvironmentVariable("ENTROPILE_BALANCE") ?? Path.Combine(Root, "balance", "balance.json");
        public static string ParityDir => Path.Combine(Root, "tools", "parity");
        /// <summary>CI points this at freshly generated Python traces; locally the committed fixtures are used.</summary>
        public static string FixtureDir => Environment.GetEnvironmentVariable("ENTROPILE_PARITY_FIXTURES") ?? Path.Combine(ParityDir, "fixtures");

        static BalanceConfig _balance;
        public static BalanceConfig Balance => _balance ??= BalanceConfig.FromJson(File.ReadAllText(BalancePath));
    }

    /// <summary>Runs a universe the way balance_sim.simulate(policy, setup, presence_fn, dt_away) does.</summary>
    public static class Sim
    {
        public static UniverseSim Make(string policy, UniverseSetup setup = null, Func<double, bool> presence = null,
                                       double dtAway = 1.0, bool trace = false, UniverseParams p = null)
        {
            var bot = new BotPlayer(Repo.Balance.Policies[policy], presence);
            return new UniverseSim(p ?? Repo.Balance.Universe, setup ?? new UniverseSetup(), bot, 0.0, dtAway, trace);
        }

        public static UniverseResult Run(string policy, UniverseSetup setup = null, Func<double, bool> presence = null,
                                         double dtAway = 1.0, UniverseParams p = null)
            => Make(policy, setup, presence, dtAway, false, p).Run();

        public static UniverseSetup Setup(string json) => UniverseSetup.FromJson(JsonReader.ParseObject(json));

        /// <summary>A setup spec from cases.json: optional "preset" plus overrides.</summary>
        public static UniverseSetup FromSpec(JsonObject spec)
        {
            if (spec == null) return new UniverseSetup();
            var merged = new JsonObject();
            if (spec.Has("preset"))
            {
                var pre = Repo.Balance.Presets[spec.Str("preset")];
                foreach (var k in pre.Keys) merged[k] = pre[k];
            }
            foreach (var k in spec.Keys) if (k != "preset") merged[k] = spec[k];
            return UniverseSetup.FromJson(merged);
        }

        public static Func<double, bool> PresenceFromSpec(object spec)
        {
            switch (spec)
            {
                case null: return null;
                case "never": return Presence.Never;
                case "always": return Presence.Always;
                case JsonObject o when o.Has("checkin_once"):
                    var a = o.Arr("checkin_once");
                    return Presence.CheckinOnce(Convert.ToDouble(a[0]), Convert.ToDouble(a[1]));
                default: throw new FormatException($"presence spec {spec}");
            }
        }
    }
}
