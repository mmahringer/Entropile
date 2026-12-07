using System.Collections.Generic;
using Entropile.Meta;

namespace Entropile.Services.Analytics
{
    /// <summary>Where events go: Unity Analytics/UGS in the game, a list in tests.</summary>
    public interface IAnalyticsSink
    {
        void Send(string name, IReadOnlyDictionary<string, object> parameters);
    }

    public sealed class MemorySink : IAnalyticsSink
    {
        public readonly List<(string name, Dictionary<string, object> p)> Events = new List<(string, Dictionary<string, object>)>();
        public void Send(string name, IReadOnlyDictionary<string, object> p) => Events.Add((name, new Dictionary<string, object>(p)));
    }

    /// <summary>
    /// The event set of implementation concept 9.1: every closed-test and soft-launch criterion is
    /// measurable from these. Nothing is sent before consent; events wait in a small queue.
    /// No personal data, no device ids.
    /// </summary>
    public sealed class AnalyticsService
    {
        public static readonly string[] EventNames =
        {
            "session_start", "session_end", "onboarding_step", "tier_unlocked", "era_reached", "thread_woven",
            "flare_used", "flare_missed", "fever_seen_present", "scorch_fuse_lit", "extinction", "scar_gained",
            "scar_healed", "universe_end", "big_bang", "return_screen", "clarity_daily", "offer_shown",
            "offer_tapped", "iap_purchase", "iap_restore", "notification_opened", "perf_sample",
        };

        readonly IAnalyticsSink _sink;
        readonly List<(string, Dictionary<string, object>)> _queue = new List<(string, Dictionary<string, object>)>();
        const int QueueMax = 200;
        public bool? Consent { get; private set; }

        public AnalyticsService(IAnalyticsSink sink) => _sink = sink;

        public void SetConsent(bool granted)
        {
            Consent = granted;
            if (granted) foreach (var (n, p) in _queue) _sink.Send(n, p);
            _queue.Clear();
        }

        public void Track(string name, Dictionary<string, object> p = null)
        {
            if (System.Array.IndexOf(EventNames, name) < 0) throw new System.ArgumentException($"unknown analytics event '{name}'");
            p ??= new Dictionary<string, object>();
            if (Consent == true) _sink.Send(name, p);
            else if (Consent == null && _queue.Count < QueueMax) _queue.Add((name, p));
        }

        // ---- typed helpers for the events the concept's gates depend on -----------------------------

        public void UniverseEnd(int universe, UniverseRecord r, double attunement, double minutes, double presentShare, bool bigRip) =>
            Track("universe_end", new Dictionary<string, object>
            {
                ["universe"] = universe, ["shaped"] = r.Shaped, ["attunement"] = attunement, ["meaning"] = r.Meaning,
                ["m0"] = r.M0, ["w"] = r.W, ["constants"] = r.Constants, ["minutes"] = minutes,
                ["present_share"] = presentShare, ["big_rip"] = bigRip,
            });

        public void ReturnScreen(ReturnSummary s) =>
            Track("return_screen", new Dictionary<string, object>
            {
                ["away_hours"] = s.AwaySeconds / 3600, ["universes_ended"] = s.UniversesEnded, ["best_meaning"] = s.BestMeaning,
            });

        public void OfferShown(double attendedMinutes, double day, double awayMeaning) =>
            Track("offer_shown", new Dictionary<string, object>
            {
                ["attended_minutes"] = attendedMinutes, ["day"] = day, ["away_meaning_shown"] = awayMeaning,
            });

        public void ClarityDaily(double clarityPct, int day) =>
            Track("clarity_daily", new Dictionary<string, object> { ["clarity"] = clarityPct, ["day"] = day });
    }
}
