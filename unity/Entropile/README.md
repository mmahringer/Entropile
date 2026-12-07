# Entropile — Unity project

Unity **6.3 LTS** (`ProjectSettings/ProjectVersion.txt`). Only the code skeleton is checked in so far:
open the folder with Unity Hub and Unity creates the missing project settings, the package
manifest and the `.meta` files (commit those after the first open). Add URP when the Sky renderer
starts (grey box, roadmap phase 3).

| Assembly | Folder | Unity references | State |
|---|---|---|---|
| `Entropile.Core` | `Assets/_Project/Scripts/Core` | none (`noEngineReferences`) | universe simulation, bot players, balance loader; parity-tested against Python |
| `Entropile.Meta` | `Assets/_Project/Scripts/Meta` | none | not started (journey, waits for Q1/Q2) |
| `Entropile.Platform` | `Assets/_Project/Scripts/Platform` | yes | not started |
| `Entropile.Presentation` | `Assets/_Project/Scripts/Presentation` | yes | `GameLoop` grey-box stub that steps a universe and logs its beats |
| `Entropile.Editor` | `Assets/_Project/Scripts/Editor` | editor | `Entropile > Sync balance.json from repo` |
| `Entropile.Tests.EditMode` | `Assets/Tests/EditMode` | test runner | one smoke test: the Unity-compiled core reproduces a Python trace |

The Core sources are also compiled outside Unity by `dotnet/Entropile.Core` (netstandard2.1,
C# 9), which is where the full parity and bot tests run (`dotnet test dotnet/Entropile.sln`).

`Assets/_Project/Definitions/balance.json` is a copy of `balance/balance.json` for Unity's
TextAsset import. Edit the root file, then sync; CI fails if the copy is stale.

Not yet verified in the Unity editor: the skeleton was written without a Unity install.
