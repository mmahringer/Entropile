using System;
using Entropile.Core.Json;

namespace Entropile.Core.Outgrow
{
    /// <summary>
    /// The "outgrow" block of balance/balance.json: every number of the Outgrow core
    /// (docs/Fun_Redesign.md, option B, built after the prototype in prototype/outgrow).
    /// Lengths are sky units (the sky is <see cref="Width"/> × <see cref="Height"/>), times are
    /// universe seconds. Defaults mirror the tuned prototype, so a missing key never breaks a build.
    /// </summary>
    public sealed class OutgrowParams
    {
        // the sky
        public double Width = 800, Height = 1280, Wrap = 0, CometLife = 24;
        /// <summary>An endless sky (Endless 1): no edges and no wrap; regions of RegionW × RegionH are made as the player looks at them.</summary>
        public double Endless = 1, RegionW = 400, RegionH = 640, RegionGasMin = 2, RegionGasMax = 4, RegionOldStar = 0.35, RegionComet = 0.2, RegionRichEvery = 3, RegionRichMax = 2;
        // the fuse
        public double Fuel = 120, FuelSeconds = 900, BurnPerStar = 0.009, BurnMax = 1.5, LastLight = 12, LastLightRate = 1.4;
        // gas
        public double NebMax = 4, NebMaxCap = 12, NebEvery = 3.2, NebEveryMin = 0.8, NebEveryPerLevel = 0.3;
        public double HoldIgnite = 0.35, HoldFull = 1.25, HoldRate = 1.6;
        // stars
        public double StarLifeMin = 26, StarLifeMax = 34, StarSize = 8, StarMaxMass = 3.5, DyingAt = 0.5, ChainAt = 0.4;
        public double LightPerStar = 1, LightPerOrbit = 0.6, NovaLight = 15, ChainShockLight = 5;
        // physics
        public double GStar = 20000, StarSoft = 20, StarFriction = 0.3, FrictionRange = 120, Restitution = 0.7, MergeFactor = 0.2, MaxWorlds = 40;
        public double GWorld = 72000, WorldSoft = 10, CaptureRange = 130, MaxWorldSpeed = 420;
        public double CircularizeRadial = 1.2, CircularizeTangent = 0.8;
        public double GasPull = 0.03, GasRange = 200, GasDrag = 0.6, CometPull = 0.3;
        public double BirthSpin = 1.0, BirthSpinRange = 140, BirthMinGap = 50;
        public double ShockSpeed = 2.2, ShockRadius = 0.1, ShockPushWorld = 200, ShockPushStar = 110, ShockPushGas = 90, ShockChainPush = 0.15;
        public double EjectSpeed = 90, EjectQuiet = 8;
        // life
        public double LifeStart = 3, Growth = 0.22, GrowthPerLevel = 0.1, MindGrowth = 1.05, MindAt = 7, MindStep = 5, AdriftGrowth = 0.25;
        public double CometEvery = 14, CometFirst = 4, WorldFade = 20;
        // upgrades: gas, brighter, shockwave, evolve
        public double[] UpBase = { 12, 20, 80, 300 };
        public double[] UpGrowth = { 1.9, 1.85, 2.1, 2.0 };
        public double Brighter = 1.25, BrighterMilestone = 2, ShockPerLevel = 0.1, ShockMax = 2.5;
        // heat death and the next Big Bang
        public double ConstantsExp = 1.3, ConstantsDiv = 4, ConstantsBonus = 0.1;
        public double AwaySpeed = 2, AwayStep = 1.0 / 30;
        // the Big Bang: held for up to BangFull seconds; its strength (0..1) sets how much gas and how far it flies
        public double BangGasMin = 4, BangGasMax = 9, BangSpeedMin = 70, BangSpeedMax = 170, BangFull = 1.5, BangDefault = 0.5;
        // god's finger: a gravity well where a finger holds empty sky; a held star's time runs HastenRate times faster
        public double WellG = 25000, WellSoft = 30, WellRange = 240, WellCore = 45, WellDamp = 2, HastenRate = 6;
        // gas clouds that overlap by GasMerge of their radii become one heavier cloud
        public double GasMerge = 0.5, GasMaxMass = 2.5;
        // the life cycle (docs/Outgrow_Ideas_v2.md §3): protostars grow planets from metal-rich gas; light stars end as
        // giants and white dwarfs, heavy ones as supernovae leaving neutron stars or black holes; every death leaves gas
        public double ProtoSeconds = 3, ProtoLight = 0.3, NovaMass = 1.6, GiantSeconds = 5, GiantLight = 1.5;
        public double DwarfLight = 0.25, NeutronLight = 0.5, NeutronMass = 1.0, RemnantLife = 40, BlackHoleMass = 3.2, MaxBlackHoles = 1, HoleLife = 45;
        public double HoleHorizon = 4, HoleMaxMass = 5, HoleGrowth = 0.25, HoleEatLight = 10, RemnantGasSpeed = 55, RemnantGasCalm = 2.5, RemnantGasChance = 0.5;

        public static OutgrowParams FromJson(JsonObject o)
        {
            var p = new OutgrowParams();
            if (o == null) return p;
            foreach (var f in typeof(OutgrowParams).GetFields())
            {
                var key = Snake(f.Name);
                if (!o.Has(key)) continue;
                if (f.FieldType == typeof(double)) f.SetValue(p, o.Num(key));
                else if (f.FieldType == typeof(double[]))
                {
                    var a = o.Arr(key);
                    var d = new double[a.Count];
                    for (int i = 0; i < a.Count; i++) d[i] = Convert.ToDouble(a[i], System.Globalization.CultureInfo.InvariantCulture);
                    f.SetValue(p, d);
                }
            }
            foreach (var k in o.Keys)
                if (!k.StartsWith("_") && typeof(OutgrowParams).GetField(Pascal(k)) == null)
                    throw new FormatException($"outgrow: unknown key '{k}'");
            return p;
        }

        /// <summary>FuelSeconds → fuel_seconds.</summary>
        public static string Snake(string name)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < name.Length; i++)
            {
                var c = name[i];
                if (char.IsUpper(c) && i > 0) sb.Append('_');
                sb.Append(char.ToLowerInvariant(c));
            }
            return sb.ToString();
        }

        static string Pascal(string key)
        {
            var sb = new System.Text.StringBuilder();
            bool up = true;
            foreach (var c in key)
            {
                if (c == '_') { up = true; continue; }
                sb.Append(up ? char.ToUpperInvariant(c) : c);
                up = false;
            }
            return sb.ToString();
        }
    }
}
