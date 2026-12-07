# Entropile — Unity project

Unity **6.3 LTS** (`ProjectSettings/ProjectVersion.txt`). Only the code skeleton is checked in so far:
open the folder with Unity Hub and Unity creates the missing project settings, the package
manifest and the `.meta` files (commit those after the first open). Add URP when the Sky renderer
starts (grey box, roadmap phase 3).

| Assembly | Folder | Unity references | State |
|---|---|---|---|
| `Entropile.Core` | `Assets/_Project/Scripts/Core` | none (`noEngineReferences`) | universe simulation, bot players, balance loader; parity-tested against Python |
| `Entropile.Meta` | `Assets/_Project/Scripts/Meta` | none | journey rules, game session (Heat Death, Big Bang, inscribing, away catch-up), Ashfall cache, saves |
| `Entropile.Services` | `Assets/_Project/Scripts/Services` | none | presence, number format, Witness and epitaphs, notification planner, analytics, store rules, remote-config overlay |
| `Entropile.PresentationLogic` | `Assets/_Project/Scripts/PresentationLogic` | none | gestures → commands, node layout, eras (tested outside Unity) |
| `Entropile.Platform` | `Assets/_Project/Scripts/Platform` | yes | save path, notification schedulers, analytics log sink |
| `Entropile.Presentation` | `Assets/_Project/Scripts/Presentation` | yes | `GameRoot` composition root; Sky, HUD, Cascade sheet, Heat Death and return screens (UI Toolkit, built in code) |
| `Entropile.Editor` | `Assets/_Project/Scripts/Editor` | editor | `Entropile > Sync balance.json from repo` |
| `Entropile.Tests.EditMode` | `Assets/Tests/EditMode` | test runner | one smoke test: the Unity-compiled core reproduces a Python trace |

`GameRoot` starts itself after the first scene loads (`RuntimeInitializeOnLoadMethod`), so any
empty scene runs the game: press Play. Definitions load from `Resources/Definitions`, the style
from `Resources/UI/Entropile.uss`, and the panel uses the default runtime theme
(`Resources/UI/EntropileTheme.tss`). In the editor, `timeScale` on the `Entropile` object
fast-forwards the universe.

The Core sources are also compiled outside Unity by `dotnet/Entropile.Core` (netstandard2.1,
C# 9), which is where the full parity and bot tests run (`dotnet test dotnet/Entropile.sln`).

`Assets/_Project/Resources/Definitions/balance.json` is a copy of `balance/balance.json` for Unity's
TextAsset import. Edit the root file, then sync; CI fails if the copy is stale.

Not yet verified in the Unity editor: the code was written without a Unity install. Every script
compiles against minimal Unity API stubs (`dotnet build tools/unitycheck/UnityCheck.csproj`, also in
CI); that catches C# errors, not differences between the stubs and Unity.
