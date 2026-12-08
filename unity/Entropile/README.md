# Entropile — Unity project

Unity **6.3 LTS**, 6000.3.30f1 (`ProjectSettings/ProjectVersion.txt`; the newest 6.3 patch with GameCI editor images). Only the code skeleton is checked in so far:
open the folder with Unity Hub and Unity creates the missing project settings, the package
manifest and the `.meta` files (commit those after the first open). Add URP when the Sky renderer
starts (grey box, roadmap phase 3).

## Opening the project locally

1. `git pull` the default branch, so `Packages/manifest.json` (with the Unity Test Framework) is
   there. If Unity already created a `Packages` folder in your clone, delete
   `unity/Entropile/Packages/manifest.json` and `packages-lock.json` first, then pull.
2. Unity Hub > Add > `unity/Entropile`. Any Unity 6.3 patch works (CI uses 6000.3.30f1, the
   newest with GameCI images); accept Hub's version prompt.
3. Press Play in any scene: `GameRoot` starts itself.

If it still opens in Safe Mode, check that Unity opened the repository's project:
- the Unity Hub entry must point at `<your clone>/unity/Entropile` (not a project Hub created);
- `Packages/manifest.json` there must list `com.unity.test-framework` (Unity's Project window then
  shows "Test Framework" under Packages, not only "Multiplayer Center");
- `git log -1` in the clone shows the latest merge.
Then close Unity, delete `unity/Entropile/Library` and reopen.

The test assemblies compile only when the Unity Test Framework package is installed
(`versionDefines` in their asmdefs), so a missing package never puts the project in Safe Mode.
Commit what Unity generates on first open (`.meta` files, `ProjectSettings/*`,
`Packages/packages-lock.json`); `Library`, `Logs`, `UserSettings` and IDE files are ignored.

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

## Unity in CI (GitHub Actions)

`.github/workflows/unity.yml` runs the project in Unity with [GameCI](https://game.ci): EditMode
tests (core parity smoke test), PlayMode tests (the game boots in an empty scene and a universe
decays, with no errors logged), then an Android APK (debug-signed) and a WebGL build, uploaded as
workflow artifacts. **Android and iOS builds are paused for now:** pushes and PRs build WebGL only;
start the workflow by hand (Actions > unity > Run workflow) with "mobile" ticked to build them, or
set the `mobile` input's default to `true` in the workflow to turn them back on. The build entry point is `Entropile.EditorTools.CiBuild.Build`; it creates the
empty scene `Assets/_Project/Scenes/Main.unity` if the project has none.

It needs three repository secrets (Settings > Secrets and variables > Actions):

| Secret | What |
|---|---|
| `UNITY_LICENSE` | the full contents of a Unity Personal license file (`Unity_lic.ulf`) |
| `UNITY_EMAIL` | the Unity account's email |
| `UNITY_PASSWORD` | the Unity account's password |

To get the `.ulf`: sign in to Unity Hub, Preferences > Licenses > Add > "Get a free personal
license". The file is then at `C:\ProgramData\Unity\Unity_lic.ulf` (Windows),
`/Library/Application Support/Unity/Unity_lic.ulf` (macOS) or
`~/.local/share/unity3d/Unity/Unity_lic.ulf` (Linux). Without the secrets the Unity jobs skip
with a warning.

### Play in the browser (GitHub Pages)

On every push to the default branch that touches the game, the `pages` job publishes the WebGL
build to GitHub Pages: `https://mmahringer.github.io/Entropile/` (works in Safari on iPhone; the
build is uncompressed, so no server settings are needed). One-time setup: Settings > Pages >
Build and deployment > Source: **GitHub Actions**. Pages for a private repository needs a paid
GitHub plan (Pro/Team), and the published site is public to anyone with the link.

### iOS

Unity on Linux writes the Xcode project (artifact `Entropile-iOS`, a `.tgz` so Unity's build
scripts keep their executable bits); a macOS job then compiles it with `xcodebuild` for the device
SDK **without signing** (artifact `Entropile-iOS-unsigned-app`). That proves the iOS build compiles
and links, but an unsigned app can't be installed on an iPhone.

Installing on a device or uploading to TestFlight needs an Apple Developer Program membership and
these extra secrets (not wired yet; add them and the signing step follows):

| Secret | What |
|---|---|
| `APPLE_TEAM_ID` | the 10-character team id |
| `IOS_DIST_CERT_P12_BASE64`, `IOS_DIST_CERT_PASSWORD` | Apple Distribution certificate exported as .p12, base64, and its password |
| `IOS_PROVISIONING_PROFILE_BASE64` | App Store provisioning profile for `com.entropile.game`, base64 |
| `ASC_KEY_ID`, `ASC_ISSUER_ID`, `ASC_KEY_P8_BASE64` | App Store Connect API key (TestFlight upload) |
