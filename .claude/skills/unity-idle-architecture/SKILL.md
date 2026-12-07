---
name: unity-idle-architecture
description: Unity (C#) architecture for incremental/idle mobile games — project layout, data-driven ScriptableObject definitions, deterministic simulation tick separated from presentation, big-number / log-space types, save/load with versioning, offline progress calculation, time handling, number formatting, and performance rules for UI-heavy idle games. Use when writing or reviewing Unity C# code, creating new systems (resources, generators, upgrades, prestige), or setting up the Entropile Unity project.
---

# Unity Idle Game Architecture

Target: Unity 6 (6000.x LTS), C#, URP 2D, mobile (iOS/Android). Use `idle-economy-math` for
formulas and `unity-mobile-idle-platform` for lifecycle, ads, IAP, notifications, builds.

## 1. Core principle: Simulation ≠ Presentation

```
Definitions (ScriptableObjects, read-only data)
        │
        ▼
Simulation (plain C#, no UnityEngine.Object, deterministic, testable)
        │  events / read-only views
        ▼
Presentation (MonoBehaviours, UI Toolkit/uGUI, VFX, audio)
```

- The simulation is a plain C# class tree (`GameState` + `Systems`) advanced by
  `Simulation.Tick(double dt)`. It must run headless in EditMode tests and for offline catch-up.
- MonoBehaviours never mutate state directly; they issue **commands** (`BuyForm(tierId, count)`)
  that the simulation validates.
- Presentation reads state each frame (or on change events) and interpolates visuals.

## 2. Suggested folder layout

```
Assets/
  _Project/
    Scripts/
      Core/          // Simulation, GameState, Systems, Commands, BigNumber, TimeService
      Data/          // ScriptableObject definition classes
      Persistence/   // SaveService, migrations
      Presentation/  // Views, presenters, formatting, VFX hooks
      Platform/      // Ads, IAP, notifications, analytics adapters
    Definitions/     // .asset instances (tiers, upgrades, constants)
    Scenes/          // Boot, Main
    Art/ Audio/ UI/
  Tests/
    EditMode/        // simulation & math tests (most tests live here)
    PlayMode/
```

Use assembly definitions: `Entropile.Core` (no UnityEngine dependency beyond Mathf if
avoidable), `Entropile.Presentation`, `Entropile.Platform`, `Entropile.Tests.EditMode`.

## 3. Data-driven definitions

```csharp
[CreateAssetMenu(menuName = "Entropile/Tier Definition")]
public sealed class TierDefinition : ScriptableObject
{
    public string id;                 // stable id, used in saves — never rename
    public string displayNameKey;     // localization key
    public double decayConstant;      // λ (1/s)
    public double captureK;           // capture per form
    public string paidFromTierId;     // which stock pays for forms
    public double costFraction0 = 0.004;
    public double costGrowth = 1.12;
    public double maxCostFraction = 0.5;
}
```

- **Stable string ids** in data and saves; never serialize asset references or indexes.
- Keep balance numbers in definitions (or a remote-config overlay), never hard-coded.
- A `DefinitionDatabase` ScriptableObject lists all definitions and builds lookup
  dictionaries at boot.

## 4. Simulation tick

```csharp
public sealed class Simulation
{
    readonly GameState _s;
    readonly IReadOnlyList<ISystem> _systems;
    const double MaxStep = 0.25; // seconds; sub-step large dt for stability

    public void Tick(double dt)
    {
        while (dt > 0)
        {
            double step = Math.Min(dt, MaxStep);
            foreach (var sys in _systems) sys.Tick(_s, step);
            _s.RunTime += step;
            dt -= step;
        }
    }
}
```

- Drive from one `GameLoop` MonoBehaviour using `Time.unscaledDeltaTime`; fixed logic tick
  (e.g. 10 Hz) accumulated, visuals interpolate every frame.
- Systems are small and ordered: `DecaySystem`, `CaptureSystem`, `EchoSystem`,
  `HeatDeathSystem`, `AutomationSystem`.
- Use `double` (not `float`) everywhere in the simulation.

## 5. Big numbers / log space

For Entropile, stocks span ~10^120 → 10^0. Store `log10` values:

```csharp
[Serializable]
public struct LogNum : IComparable<LogNum>
{
    public double Log10;                       // value = 10^Log10; -inf = zero
    public static readonly LogNum Zero = new() { Log10 = double.NegativeInfinity };
    public static LogNum FromDouble(double v) => new() { Log10 = v > 0 ? Math.Log10(v) : double.NegativeInfinity };
    public static LogNum operator *(LogNum a, LogNum b) => new() { Log10 = a.Log10 + b.Log10 };
    public static LogNum operator *(LogNum a, double f) => new() { Log10 = a.Log10 + Math.Log10(f) };
    public static LogNum operator +(LogNum a, LogNum b)
    {
        if (double.IsNegativeInfinity(a.Log10)) return b;
        if (double.IsNegativeInfinity(b.Log10)) return a;
        double hi = Math.Max(a.Log10, b.Log10), lo = Math.Min(a.Log10, b.Log10);
        return new() { Log10 = hi + Math.Log10(1 + Math.Pow(10, lo - hi)) };
    }
    public static LogNum operator -(LogNum a, LogNum b) // clamps at zero
    {
        if (b.Log10 >= a.Log10) return Zero;
        if (double.IsNegativeInfinity(b.Log10)) return a;
        return new() { Log10 = a.Log10 + Math.Log10(1 - Math.Pow(10, b.Log10 - a.Log10)) };
    }
    public int CompareTo(LogNum o) => Log10.CompareTo(o.Log10);
}
```

Exponential decay over `dt` is then exact and cheap: `s.Log10 -= lambda * dt / Math.Log(10)`.
If values stay below 1e300 a plain `double` is fine; prefer it for simplicity where possible.

## 6. Time and offline progress

- Store `lastSaveUtc` as Unix seconds (`DateTimeOffset.UtcNow.ToUnixTimeSeconds()`).
- On resume/boot: `offline = clamp(now - lastSaveUtc, 0, maxOffline)`.
- Detect clock tampering: if `now < lastSaveUtc - tolerance`, grant 0 and keep the old
  timestamp; optionally validate against server/NTP time when online.
- Apply offline time via **step simulation with event detection** (unlocks, Fever Lines,
  Thread fraying, auto-buy) using coarse adaptive sub-steps (10–60 s, smaller near events);
  use closed forms (Bateman chain, see math skill) only for event-free, linear segments.
  Entropile: rules are identical online and away (Fever, aging); only Scorch is suppressed while
  away (Temperature clamped just below it). An app idle > 60 s counts as away. When a universe
  ends while away, run an auto Big Bang with the last tuning and keep simulating. Cap the CPU budget (< 200 ms on low-end); show a "while you were away" screen
  that animates the result instead of real-time replay.
- Entropile: offline time runs at an accelerated rate (`offlineTimeScale`) — apply that
  multiplier before simulating, and record a summary (epochs passed, peak life, echo gained)
  for the return screen.

## 7. Save system

```csharp
[Serializable]
public sealed class SaveData
{
    public int version = 1;
    public long lastSaveUtc;
    public double runTime;
    public List<StockEntry> stocks = new();   // { id, log10 }
    public List<CountEntry> forms = new();    // { id, count }
    public double echoLog10;
    public List<string> constantsChosen = new();
    // meta: prestige currency, unlocked laws, settings…
}
```

- JSON (`JsonUtility` for speed, or Newtonsoft for dictionaries), written to
  `Application.persistentDataPath` via **write-temp-then-rename** (atomic) plus one backup.
- Save on: `OnApplicationPause(true)`, `OnApplicationFocus(false)`, every 30 s, after purchases
  that matter, and before prestige.
- `version` + a chain of `Migrate_vN_to_vN+1` functions; never break old saves.
- Optional: checksum/HMAC to deter casual editing; cloud save via platform services.
- Doubles in JSON: use `"R"` / invariant culture; never locale-format numbers.

## 8. Number formatting

- One `NumberFormatter` in Presentation with modes: `Short` (K/M/B…), `Scientific`
  (1.23e45), `Exponent` ("10^45.2"), selectable in settings.
- Cache formatted strings; only reformat when the displayed precision changes
  (avoid per-frame string allocations — use `StringBuilder` / `TMP_Text.SetText` with args).

## 9. UI and performance rules

- Idle games are UI-heavy: prefer **event-driven updates** and throttle label refresh to
  ~10 Hz; split canvases (static vs dynamic) in uGUI, or use UI Toolkit with bindings.
- No `Update()` per list item; one presenter updates visible rows. Virtualize long lists.
- Pool VFX/particles; target 60 fps on mid devices, 30 fps battery-saver mode; lower
  `Application.targetFrameRate` when nothing is animating.
- Avoid LINQ and allocations in the tick; check with the Profiler's GC Alloc column.
- Use Addressables for heavy art per era if the build grows.

## 10. Testing

- EditMode tests for: cost formulas, bulk buy, LogNum arithmetic, offline closed forms vs
  step simulation (must agree within tolerance), save migrations, prestige reward.
- A headless "bot run" test that simulates a full run with a greedy policy and asserts
  timings stay within the design targets (guards against balance regressions).

## 11. Code conventions

- C# 9 features OK; `sealed` by default; no static mutable state except service locators
  set at boot.
- Namespaces `Entropile.Core`, `Entropile.Data`, `Entropile.Presentation`, `Entropile.Platform`.
- All player-facing strings via localization keys (Unity Localization package).
