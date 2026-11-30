# Architecture: assemblies, directions, debts

The enforced layer map of the Unity project, as the code stands on 30 Nov 2026. The full Vietnamese master document, with modules, data flow and API boundaries, is [docs/architecture/architecture.md](architecture/architecture.md); this page does not repeat it. Decisions are ADRs. Every ADR file lives in `docs/architecture/adr-NNNN-<slug>.md`, one number series, numbered by `/architecture-decision`; [docs/adr/](adr/README.md) holds only the short template and the index of all of them, never an ADR of its own. `tools/layers.py` fails when an ADR is missing from that index or a numbered ADR appears in `docs/adr/`.

Two machines check the rules here:

- `tools/layers.py` reads every `.asmdef` under `Assets/` and fails on a reference the table below forbids, a cycle, an assembly outside a layer folder, or `UnityEditor` used in runtime code outside `#if UNITY_EDITOR`. CI runs it in the `conventions` job; its tests are `tools/test_layers.py`.
- `tools/conventions.py` counts comments, procedural animation math, scene searches, new `Update()` and workarounds against `tools/conventions.baseline` (see `CLAUDE.md`).

## Layers

| Layer | Folder | Assemblies | What lives there |
|---|---|---|---|
| core | `Assets/VuonTra/Core/` | `VuonTra.Core` | Every game rule and number in pure C#: `GameState`, `Simulation`, economy, saves (`SaveCodec`), seams for store, ads, analytics, cloud save, haptics, review. `noEngineReferences: true` ([ADR-0001](architecture/adr-0001-core-thuan-csharp.md)) |
| runtime | `Assets/VuonTra/Game/` | `VuonTra.Game` | The Unity shell: `GameRunner` (load, tick, save, events), `UI/` (screens built in code), `Garden25D/`, `Rabbit25D/`, `Audio/`, `Text/` (L10n), `Data/` (ScriptableObjects), `Platform/` and `Store/` (SDK adapters), `SaveStore`, `Prefs` |
| editor | `Assets/VuonTra/Editor/` | `VuonTra.Editor`, `VuonTra.Editor.Rabbit25D`, `VuonTra.Editor.Notifications` | Content seeders, build script, preview shots, art and rig builders. Editor platform only |
| tests | `Assets/Tests/` | `VuonTra.Core.Tests` | All EditMode tests, pure and Unity-backed, behind `UNITY_INCLUDE_TESTS` |
| vendor | `Assets/Plugins/` | `DOTween.Modules` | Third-party code kept in the repo |

## Allowed directions

```mermaid
flowchart BT
  core["core<br/>VuonTra.Core<br/>(no references)"]
  vendor["vendor<br/>DOTween.Modules"]
  runtime["runtime<br/>VuonTra.Game"]
  editor["editor<br/>VuonTra.Editor<br/>VuonTra.Editor.Rabbit25D<br/>VuonTra.Editor.Notifications"]
  tests["tests<br/>VuonTra.Core.Tests"]
  pkgR(["Unity runtime packages<br/>URP, uGUI, Input System, Localization,<br/>IAP, Notifications, Play Games"])
  pkgE(["Unity editor packages<br/>*.Editor, UnityEditor.*"])
  pkgT(["Test framework<br/>UnityEngine/UnityEditor.TestRunner, nunit"])
  runtime --> core
  runtime --> vendor
  runtime --> pkgR
  editor --> core
  editor --> runtime
  editor --> vendor
  editor --> pkgR
  editor --> pkgE
  tests --> core
  tests --> runtime
  tests --> editor
  tests --> vendor
  tests --> pkgR
  tests --> pkgE
  vendor --> pkgR
  tests --> pkgT
```

| From \ may reference | core | runtime | editor | tests | vendor | runtime packages | editor packages | test framework |
|---|---|---|---|---|---|---|---|---|
| core | | | | | | | | |
| runtime | yes | | | | yes | yes | | |
| editor | yes | yes | yes | | yes | yes | yes | |
| tests | yes | yes | yes | | yes | yes | yes | yes |
| vendor | | | | | yes | yes | | |

Also enforced: editor and tests assemblies set `includePlatforms: ["Editor"]`; runtime and core do not, and do not exclude player platforms; core keeps `noEngineReferences: true`; tests keep `UNITY_INCLUDE_TESTS`; references are by name, not GUID; no `.asmref`; no cycles. A new assembly outside these folders fails until the layer is added here, in `tools/layers.py` and in an ADR ([ADR-0011](architecture/adr-0011-assembly-layers-enforced.md)).

`UnityEditor` in runtime code counts as guarded only inside a branch that no player build compiles: `#if UNITY_EDITOR` alone or joined with `&&`, never with `||` a player symbol, and never the `#else` of an editor branch. Test packages are known by name (the test runners, `Unity.PerformanceTesting*`, `Unity.TestTools.*`, a `Tests` segment), so a test package named otherwise would slip through.

Not enforced by any assembly, only by convention and review: the tiers inside Core (feature systems over core state over foundation, master doc §System Layer Map), and the split inside `VuonTra.Game` between `GameRunner`, `UI/`, `Platform/` and `Store/`.

## Side effects and I/O

| Effect | Where | Rule |
|---|---|---|
| Save file (`save.json` via `save.tmp`) | `Game/SaveStore.cs`; format in `Core/SaveCodec.cs` | Only `SaveStore` reads or writes it ([ADR-0009](architecture/adr-0009-dinh-dang-save.md)) |
| Device settings | `Game/Prefs.cs` (PlayerPrefs) | Tests use an in-memory store (`Assets/Tests/EditMode/TestPrefs.cs`) |
| Clock | `GameRunner.Now`, `GameRunner.Today` and the injectable `GameRunner.LocalClock` | Core takes time as a parameter ([ADR-0010](architecture/adr-0010-nguon-thoi-gian.md)); direct reads elsewhere are debt below |
| Store, ads, analytics, cloud save, accounts, notifications, haptics, review | `Game/Store/UnityStorefront.cs`, `Game/Platform/*` | Behind Core interfaces with safe defaults ([ADR-0003](architecture/adr-0003-seam-storefront-ads-analytics.md)); selling behind `Features.Monetization` ([ADR-0004](architecture/adr-0004-co-monetization.md)) |
| Sound, haptics, tweens, particles | `Game/Audio`, `Game/UI` | React to `GameRunner` events ([ADR-0012](architecture/adr-0012-one-gamerunner-shell.md)) |
| Localized text loading | `Game/Text/L10n.cs` over Unity Localization | Async on WebGL ([ADR-0014](architecture/adr-0014-text-through-l10n.md)) |
| Asset writes, builds, screenshots | `Editor/*` (seeders, `BuildScript`, `PreviewShot`) | Unity runs only through `tools/unity-gate.sh` |

Core has no side effects: no files, no clock, no engine.

## Known debts

Each is later work; this PR does not fix them.

| Debt | Where | Notes |
|---|---|---|
| One screen class of 9018 lines, split into 12 partial files | `Assets/VuonTra/Game/UI/GardenScreen.cs` and `GardenScreen.*.cs` | Master doc Open Question 4; story-148 |
| 952 comments in one file | `Assets/VuonTra/Game/UI/GardenScreen.cs` | `tools/conventions.baseline` |
| Procedural animation math: 246 hits in 29 files, 116 in `GardenScreen.cs`, 49 in `Sfx.cs`, 17 in `StationActorView.cs` | `Assets/VuonTra/Game/**` | `tools/conventions.baseline`; part of `Sfx.cs` may be tone synthesis rather than motion, not yet sorted |
| Three per-frame `Update()` | `Game/GameRunner.cs`, `Game/UI/GardenScreen.cs`, `Game/UI/PressDip.cs` | Only `GameRunner`'s tick is by design |
| One scene search | `Game/UI/GardenScreen.cs` | `tools/conventions.baseline` |
| Real clock read outside the three providers | `Game/Audio/Sfx.cs:71,156`, `Game/GameRunner.Offers.cs:17`, `Game/GameRunner.cs:1283` (`PlanReminders`), `Game/UI/GardenScreen.cs:1284,2169,2334,4331` | Flaky tests #166, #179; fix tracked in #253 |
| UI and the Unity shell share one assembly | `Assets/VuonTra/Game/VuonTra.Game.asmdef` | Nothing stops UI from calling a platform SDK or `SaveStore`; only review and `.coderabbit.yaml` catch it |
| The test assembly is named for Core but holds every EditMode test and references Game and Editor | `Assets/Tests/EditMode/VuonTra.Core.Tests.asmdef` | Pure tests are picked by a text search for Unity names in `tools/ci/core-tests.sh` |
| CI compiles neither `VuonTra.Game` nor `VuonTra.Editor` | `.github/workflows/checks.yml` | A broken Game compile reaches review; `tools/verify.sh --fast` is the only gate |
| One Editor file compiled into the pure test build | `tools/ci/CoreTests.csproj` includes `Assets/VuonTra/Editor/AndroidSigning.cs` | A pure rule living in the editor layer |
| PSB rig builder kept after ADR-0008 moved the rabbit to sprite frames | `Assets/VuonTra/Editor/Rabbit25D/` | Still has tests (`tools/test-areas.tsv` row `rig`); whether it is still needed is open |
| ADR-0007 is Proposed and partly replaced by ADR-0008 | `docs/architecture/adr-0007-*.md` | `docs/architecture/architecture-review-2026-11-29.md` |

## Changing a boundary

A PR that adds an assembly, changes an `.asmdef` reference, or moves code between layers updates this page, the table in `tools/layers.py` and an ADR in the same PR. `.coderabbit.yaml` asks the reviewer to flag a PR that does not.
