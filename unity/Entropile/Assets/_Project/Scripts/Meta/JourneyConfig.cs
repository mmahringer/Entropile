using System;
using System.Collections.Generic;
using Entropile.Core.Balance;
using Entropile.Core.Json;

namespace Entropile.Meta
{
    /// <summary>Q1: how many tuning steps the budget buys at a Big Bang.</summary>
    public enum TuningSteps
    {
        /// <summary>T rounded to 0.1 (v0.8 journey): every Auto Big Bang gets a slightly new setup.</summary>
        Tenths,
        /// <summary>Whole steps: a new step only at a budget doubling, so away setups repeat (Q1 proposal).</summary>
        Whole,
    }

    /// <summary>Q2: when Invariants get inscribed.</summary>
    public enum InscribeRule
    {
        /// <summary>At every Heat Death, also while away (v0.8 journey simulation).</summary>
        Auto,
        /// <summary>Only if the player opened the game during that universe (Q2 proposal).</summary>
        NextCheckin,
        /// <summary>Only at a Heat Death the player watches.</summary>
        PresentBigBang,
        /// <summary>
        /// The game's rule (Martin, 2026-12-07): the player inscribes at a check-in and queues the next
        /// Invariant; while away only the queued one is inscribed, once the budget covers it.
        /// </summary>
        Queued,
    }

    public sealed class InvariantDef
    {
        public string Name;
        public double Cost;
        public JsonObject Effect;
    }

    /// <summary>The "journey" block of balance.json, typed.</summary>
    public sealed class JourneyConfig
    {
        public List<InvariantDef> Invariants = new List<InvariantDef>();
        public int FreeInvariants;
        public Dictionary<string, (int hour, int minutes)[]> Schedules = new Dictionary<string, (int, int)[]>();
        public Dictionary<string, int> DimensionChoice = new Dictionary<string, int>();
        public double MissRate;
        public Dictionary<string, int> Seeds = new Dictionary<string, int>();
        public int AttendHorizon, JourneySeeds;
        public double OfferMinAttended;
        public double? InstallMin;
        public string BriefUnlock;
        public int[] BriefWeekdays;
        public double UnshapedWeight, ShapeRef, SizePerInvariant, CosmosC, CosmosC2, InstallT;
        public double AfterlightCapMult, AfterlightLineShift, AfterlightCostMult;
        /// <summary>
        /// PROVISIONAL (not in the concept, not simulated): the first law's effect. Every universe after the
        /// Letting Go begins with this share of the ending's score as Meaning already made, like Conservation
        /// of Memory but carried from the final universe: the memory that became the new voice.
        /// </summary>
        public double FirstLawCarry = 0.05;
        public bool AfterlightEmber;
        public TuningSteps TuningSteps;
        public InscribeRule Inscribe;

        public static JourneyConfig From(BalanceConfig balance) => FromJson(balance.Journey);

        public static JourneyConfig FromJson(JsonObject j)
        {
            var c = new JourneyConfig
            {
                FreeInvariants = j.Int("free_invariants"),
                MissRate = j.Num("miss_rate"),
                AttendHorizon = j.Int("attend_horizon"),
                JourneySeeds = j.Int("journey_seeds"),
                OfferMinAttended = j.Num("offer_min_attended"),
                InstallMin = j["install_min"] == null ? (double?)null : j.Num("install_min"),
                BriefUnlock = (string)j["brief_unlock"],
                UnshapedWeight = j.Num("unshaped_weight"),
                ShapeRef = j.Num("shape_ref"),
                SizePerInvariant = j.Num("size_per_invariant"),
                CosmosC = j.Num("cosmos_c"),
                CosmosC2 = j.Num("cosmos_c2"),
                InstallT = j.Num("install_t"),
                TuningSteps = j.Has("tuning_steps") ? ParseTuning(j.Str("tuning_steps")) : TuningSteps.Tenths,
                Inscribe = j.Has("inscribe") ? ParseInscribe(j.Str("inscribe")) : InscribeRule.Auto,   // balance.json: queued
            };
            foreach (JsonObject inv in j.Arr("invariants"))
                c.Invariants.Add(new InvariantDef { Name = inv.Str("name"), Cost = inv.Num("cost"), Effect = inv.Obj("effect") });
            var sch = j.Obj("schedules");
            foreach (var prof in sch.Keys)
            {
                var list = new List<(int, int)>();
                foreach (List<object> hm in sch.Arr(prof)) list.Add((Convert.ToInt32(hm[0]), Convert.ToInt32(hm[1])));
                c.Schedules[prof] = list.ToArray();
            }
            var dim = j.Obj("dimension_choice");
            foreach (var k in dim.Keys) c.DimensionChoice[k] = dim.Int(k);
            var seeds = j.Obj("seeds");
            foreach (var k in seeds.Keys) c.Seeds[k] = seeds.Int(k);
            var wd = j.Arr("brief_weekdays");
            c.BriefWeekdays = new int[wd.Count];
            for (int i = 0; i < wd.Count; i++) c.BriefWeekdays[i] = Convert.ToInt32(wd[i]);
            var al = j.Obj("afterlight");
            c.AfterlightCapMult = al.Num("cap_mult");
            c.AfterlightLineShift = al.Num("line_shift");
            c.AfterlightEmber = al.Bool("ember");
            c.AfterlightCostMult = al.Num("cost_mult");
            return c;
        }

        public static TuningSteps ParseTuning(string s) =>
            s == "tenths" ? TuningSteps.Tenths : s == "whole" ? TuningSteps.Whole : throw new FormatException($"tuning_steps '{s}'");

        public static InscribeRule ParseInscribe(string s) =>
            s == "auto" ? InscribeRule.Auto : s == "next_checkin" ? InscribeRule.NextCheckin
            : s == "present_big_bang" ? InscribeRule.PresentBigBang : s == "queued" ? InscribeRule.Queued : throw new FormatException($"inscribe '{s}'");

        public InvariantDef Invariant(string name) => Invariants.Find(i => i.Name == name)
            ?? throw new KeyNotFoundException($"Invariant '{name}'");
    }
}
