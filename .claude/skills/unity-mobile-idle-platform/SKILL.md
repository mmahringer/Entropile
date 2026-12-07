---
name: unity-mobile-idle-platform
description: Mobile platform concerns for Unity idle games — app lifecycle (pause/resume/kill) and saving, local push notifications for return moments, rewarded ads and IAP design that fits idle games, analytics events and funnels, remote config / A-B tests, cloud save, battery and performance budgets, iOS/Android build settings and store requirements. Use when integrating Unity Ads/LevelPlay, Unity IAP, Mobile Notifications, Analytics, Remote Config, or preparing a mobile build of an idle game.
---

# Unity Mobile Platform for Idle Games

## 1. App lifecycle

Mobile OSes kill backgrounded apps without warning. Rules:

```csharp
void OnApplicationPause(bool paused)
{
    if (paused) { _save.SaveNow(); _notifications.ScheduleReturnReminders(_state); }
    else        { _offline.ApplyElapsed(); _notifications.CancelAll(); }
}
void OnApplicationFocus(bool focus) { if (!focus) _save.SaveNow(); }
```

- `OnApplicationQuit` is **not** reliable on mobile; never rely on it alone.
- Saving must be fast (< 50 ms): serialize on main thread, write file synchronously
  (small JSON) or hand bytes to a background thread with atomic rename.
- Resume path = same code as cold boot offline calculation.

## 2. Local notifications (com.unity.mobile.notifications)

- Ask for permission **after** the player has experienced value (e.g. after first prestige
  or first offline return), with an in-game pre-prompt explaining the benefit.
- Schedule from simulation predictions, not fixed timers. Entropile examples:
  "Your first life has appeared", "The last star is fading — heat death in ~1 h",
  "Your universe has ended. A new Big Bang awaits."
- Max 1–2 per day, quiet hours respected, all toggleable in settings.

## 3. Monetization patterns that fit idle games

Rewarded ads (opt-in only, never forced interstitials during flow):
- Placement examples: double offline gains, temporary boost, extra prestige choice reroll.
- Cooldowns / daily caps; track `ad_offer_shown`, `ad_started`, `ad_completed`.
- Use Unity LevelPlay (ironSource) or AdMob mediation; initialize after consent (GDPR/ATT).

IAP (com.unity.purchasing):
- "Remove ads + rewards without ads" non-consumable — the most liked purchase in the genre.
- Starter pack (one-time, time-limited), cosmetic themes, permanent QoL (offline cap ext.,
  automation), optional season/battle pass.
- Avoid pay-to-skip pressure that breaks the pacing the game is built around.
- Validate receipts (server or Unity IAP validator); restore purchases button on iOS.

Entropile (concept v0.7): **no ads**. Free through stage 3 (stage-gated, not by universe count)
+ one-time "The Long Dark" unlock through the Letting Go (Unity IAP non-consumable, with restore),
offered on the Big Bang screen only, never on the return screen + €3.99 Cosmos expansions
(non-consumable content, Steam includes all) + cosmetic packs. Never sell stopping decay, Scar
healing, extinction protection, offline time scale or Clarity. Notifications: never "you missed
…" or "universe ending unshaped".

## 4. Analytics (minimal useful event set)

| Event | Params |
|---|---|
| `session_start` / `session_end` | session_len, offline_seconds |
| `tutorial_step` | step_id |
| `tier_unlocked` | tier_id, run_time, prestige_count |
| `form_bought` (sampled) | tier_id, count_owned |
| `epoch_reached` | epoch, run_time |
| `prestige` | prestige_count, run_time, reward, constants_chosen |
| `offline_return` | seconds, gains_summary |
| `ad_*`, `iap_*` | placement, product_id |

Key funnels: tutorial completion, first automation, first prestige, D1/D7 return,
time-to-prestige distribution. Never log personal data; honour consent settings.

## 5. Remote Config & A/B tests

- Keep balance constants (decay λ, cost growth, offline cap/time scale) overridable by
  Remote Config (Unity Gaming Services or Firebase); the Definitions remain defaults.
- Apply config only at safe points (boot or new run) — never mid-run, to avoid
  inconsistent saves.

## 6. Cloud save & accounts

- Anonymous auth first (UGS Authentication), optional Game Center / Google Play Games link.
- Conflict resolution: prefer the save with greater meta progress (prestige count, total
  echo), then latest timestamp; ask the player when ambiguous.

## 7. Performance & battery budgets

- Target: cold start < 4 s on mid-range Android, memory < 400 MB, APK/AAB < 150 MB base.
- Frame rate: 60 when interacting, drop to 30 (or lower) when idle-watching; offer a
  battery-saver toggle. Idle games are left open on screen — this matters.
- Prefer GPU particles/shaders for the cosmic visuals; keep overdraw low (additive stars).

## 8. Build settings checklist

Android: IL2CPP, ARM64, target API level per current Google Play requirement, AAB, Play
Asset Delivery if big, `minSdk` reasonable (e.g. 24+).
iOS: IL2CPP, ATT prompt string (if ads with IDFA), privacy manifest (PrivacyInfo.xcprivacy)
listing required-reason APIs and SDKs, Sign in with Apple only if other social logins are offered.
Both: privacy policy URL, data safety / nutrition labels consistent with analytics + ads SDKs,
age rating, localization of store listing.
