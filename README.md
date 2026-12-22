# Moon Rabbit Tea Garden (Vườn Trà Thỏ Trăng)

A cozy idle game for phones where moon rabbits run a tea and mochi garden, built in Unity 6 with a pure C# game-logic core, 1,055 unit tests that run in CI without Unity, and a team of AI coding agents held to machine-checked conventions.

**[Play it in the browser](https://kanenguyen03.github.io/moon-rabbit-tea-garden/)**: WebGPU, falling back to WebGL 2 in the same build. Portrait, Vietnamese and English.

<table>
  <tr>
    <td><img src="docs/anh/11-garden-en.png" alt="The garden: rabbits working at stations, tea power boost, bottom bar with Stations, Charms, Quests and Rabbits" width="260"></td>
    <td><img src="docs/anh/12-rabbits-en.png" alt="The rabbits screen" width="260"></td>
    <td><img src="docs/anh/po-146/146-ngay.png" alt="The 2.5D garden in progress: 3D ground, curved paths, painted-style (AI-generated, hand-edited) stations and rabbits standing as billboards" width="260"></td>
  </tr>
  <tr>
    <td>The 2D garden (22 Nov)</td>
    <td>Rabbits screen (22 Nov)</td>
    <td>The 2.5D garden in progress, behind a feature flag (29 Nov)</td>
  </tr>
</table>

## What it is

An idle garden in the style of the cozy mobile genre: stations brew tea and make mochi, rabbits staff them, income keeps accruing while the player is away, and the garden grows with upgrades, quests, collections, seasons and fairs. It targets iOS and Android in portrait; the web build is the public demo and the Mac build is used for play tests.

The game itself was the problem to solve, and so was the way it is built: one person working with several AI agents in parallel on one repository, one machine and one Unity install. Most of the engineering below is there to keep that setup fast and honest: rules a machine checks, tests that run without the engine, a queue for the single Unity install, and a QA step separate from the agent that wrote the code.

## Architecture

The strictest boundary is the assembly: game rules live in `VuonTra.Core`, which has `noEngineReferences: true` ([ADR-0001](docs/architecture/adr-0001-core-thuan-csharp.md)). Unity only drives time, input and drawing.

```mermaid
flowchart TB
  subgraph Unity["Unity 6 player (iOS · Android · Web · Mac)"]
    Runner["GameRunner<br/>Unity shell: clock, input, save timing"]
    UI["UI built in code (uGUI)<br/>2D garden · Garden25D · Rabbit25D"]
    Adapters["Platform adapters<br/>IAP · Play Games · Game Center · iCloud · notifications<br/>(empty on WebGL)"]
    SaveStore["SaveStore<br/>temp file, then swap"]
    Data["ScriptableObject content<br/>stations, upgrades, quests, items"]
  end
  subgraph Core["VuonTra.Core (pure C#, no engine reference)"]
    State["GameState"]
    Sim["Simulation.Tick / ClaimAway<br/>economy, BigNum"]
    Features["Quests · Shop · Seasons · Fairs · Overnight …"]
    Seams["Seams: IStorefront · IRewardedAds<br/>IAnalytics · ICloudSave"]
    Codec["SaveCodec<br/>versioned JSON"]
  end
  Runner -->|"UTC seconds, local day"| Sim
  Sim --> State
  Features --> State
  UI -->|reads, sends player actions| State
  Data -->|"plain *Def records"| Core
  Adapters -.implements.-> Seams
  SaveStore --> Codec
  Editor["VuonTra.Editor<br/>content seeders · PreviewShot · BuildScript"] --> Data
  Editor --> Web["WebGL / WebGPU build → gh-pages"]
```

Decisions behind it, each an ADR in [docs/architecture](docs/architecture/) (in Vietnamese; 0007, 0009 and 0010 are still Proposed): ScriptableObject data with plain `*Def` records in Core ([0002](docs/architecture/adr-0002-scriptableobject-data.md)); purchases, ads, analytics and cloud saves behind Core interfaces with fake or no-op defaults ([0003](docs/architecture/adr-0003-seam-storefront-ads-analytics.md)); one `Features.Monetization` flag, off by default ([0004](docs/architecture/adr-0004-co-monetization.md)); the move to 2.5D with a 3D ground and the existing 2D art standing as billboards ([0005](docs/architecture/adr-0005-huong-2-5d.md)–[0008](docs/architecture/adr-0008-hinh-2-5d-theo-tho-b.md)); a hand-written versioned save format ([0009](docs/architecture/adr-0009-dinh-dang-save.md)); time passed into Core as a parameter, with a day counter that never goes back ([0010](docs/architecture/adr-0010-nguon-thoi-gian.md)). The full map is the [architecture overview](docs/architecture/architecture.md).

## Tech stack

| Area | What |
|---|---|
| Engine | Unity 6000.6.10f1, URP 17.6 (Forward+ renderer for the 2.5D garden) |
| Language | C#; Python and Bash for tooling |
| UI | uGUI built from code, Unity Localization (vi, en); DOTween installed, motion migration pending |
| Platform | Unity IAP, Google Play Games, Game Center, iCloud key-value saves, mobile notifications |
| Web | Web target (WebAssembly), WebGPU first and WebGL 2 fallback, Brotli with decompression fallback, GitHub Pages |
| Tests | NUnit EditMode in Unity; the same pure test files compiled and run with `dotnet test` (.NET 8) outside Unity |
| CI | GitHub Actions: rule checker, Core tests, font coverage |
| Development | Claude Code agents coordinated in Orca; skills in `.claude` from [Claude Code Game Studios](https://github.com/Donchitos/Claude-Code-Game-Studios) (MIT), [SpriteCook skills](https://github.com/SpriteCook/skills) (MIT), img2game2d (Apache-2.0) and the project's own |

## Engineering highlights

- **Game logic that tests without the engine.** Core compiles with no Unity reference, so the CI job builds every test file that does not mention Unity into a plain .NET 8 project (`tools/ci/core-tests.sh`) and runs it in seconds. The run on `main` at `4ec210f` passed 1,055 of 1,055 in 2 s; the full Unity EditMode suite runs locally.
- **A rule ratchet instead of a style guide.** `tools/conventions.py` uses a small C# lexer to count banned patterns per file: comments, `Mathf.Sin`/`Lerp` animation in game code, scene searches, new per-frame `Update()`, and quick-fix workarounds such as `SendMessage`, `Invoke` by name or an empty `catch {}`. The count is checked against `tools/conventions.baseline`, which can only go down. 1,202 older violations are left today. The same check runs in an editor hook on every agent edit, in the pre-commit hook and in CI, and the checker has its own tests.
- **One Unity install, many agents.** `tools/unity-gate.sh` queues every Unity run from every checkout, limits how many run at once, keeps a copy of the player's save, and has a light mode (nothing starts while the owner is playing) and a gentle mode (tests only, `-nographics`, about 30% of the CPUs on efficiency cores, below-normal priority). `tools/test.sh --changed` maps changed files to test areas through `tools/test-areas.tsv`, so a change runs only the tests that cover it.
- **Screenshots as test output.** `tools/shot.sh <frame>` renders a named screen through the Editor (`PreviewShot`). Visual stories close only with before/after shots in `docs/anh/` and a graded verdict, for example the [2.5D garden evidence](docs/anh/po-146/).
- **Web build in the same pipeline.** `BuildScript.ConfigureWebGL` sets WebGPU before WebGL 2 on every build and `WebGraphicsTests` fails if either is dropped. The page template sizes the canvas to the device's real pixels. `tools/publish-pages.sh` adds the build as one commit on `gh-pages` without force-pushing and keeps an older WebGL-only build at [/old/](https://kanenguyen03.github.io/moon-rabbit-tea-garden/old/). Details: [web build notes](docs/phat-hanh/BAN-WEB.md) (Vietnamese).
- **Fonts checked against the text.** A CI job checks that the four bundled text faces, with their symbol subsets, cover all 146 accented Vietnamese letters and every character in the string tables, so no glyph falls back to a missing one.

## Quality

**CI** ([`checks.yml`](.github/workflows/checks.yml)) runs on every push and pull request:

| Job | What it checks |
|---|---|
| `conventions` | The rule checker against the baseline, plus the Python tests of the checker, the Pages publisher, the editor picker, the worktree helper and the art line gate |
| `core-tests` | 1,055 Core tests with `dotnet test`, no Unity (count from the run on `4ec210f`) |
| `fonts` | Font coverage of the string tables |

**Unity tests** run locally through the gate. The last recorded fast verify (29 Nov, in [story-146](production/epics/vuon-2-5d/story-146-dung-dung-billboard.md)) passed 2,118 of 2,140 EditMode tests with the `Slow` category skipped and checked that the player's save was left untouched. CI does not compile the Unity side; that gap is known and written down in [CLAUDE.md](CLAUDE.md).

**Process, and how AI is used.** Most of the code, tests, docs and QA in this repo were written by AI coding agents (Claude Code), working in parallel under my direction. Most of the art was generated with AI tools (SpriteCook, Antigravity/Gemini, and a local SDXL, Qwen-Image and Wan pipeline) and then edited and checked; see [ASSETS-LICENSE.md](ASSETS-LICENSE.md). I set the product direction, decide the rules the agents are checked against, choose between options, and merge. The current flow is in the [studio guide](docs/studio/HUONG-DAN-STUDIO.md) (Vietnamese):

1. A new GitHub issue becomes one story file in `production/` with acceptance criteria, and one pull request.
2. A builder agent works on its own branch and worktree, runs a smoke check and fills the pull request with each criterion and the command output that shows it.
3. A separate QA agent, which did not write the code, reviews the diff, runs the story's QA cases and takes its own screenshots. Since 28 Nov, a pull request merges only with green CI and a QA comment that says `Verdict: APPROVED`; this rule is a process, not a branch protection.
4. A check that needed Unity but could not run is marked `NOT ASSESSED`, never PASS, and a visual story does not merge on it.

21–29 Nov 2026: 828 commits and 215 issues. The pull request and QA flow started on 26 Nov and has merged 54 pull requests; 44 of them had an independent QA review before merge.

## Run locally

The rule check and Core tests need only Python 3 and the .NET 8 SDK. Everything else needs Unity 6000.6.10f1 with iOS Build Support (the build script uses `UnityEditor.iOS.Xcode`). On a Mac the scripts expect it at `/Applications/Unity/Hub/Editor/6000.6.10f1`; on Windows run them from WSL on a checkout under `/mnt/<drive>`. Set `UNITY` to use another editor.

```sh
git config core.hooksPath .githooks   # turn on the pre-commit rule check
python3 -I tools/conventions.py       # rules, 2–5 s
tools/ci/core-tests.sh                # Core tests, no Unity
tools/test.sh --changed               # Unity tests for the files you changed
tools/verify.sh --fast                # rules, content seed, compile, EditMode tests
```

Then open the project in Unity and play `Assets/VuonTra/Scenes/Garden.unity`. Gift codes need `Assets/Resources/keys.json`, which is never committed; `tools/make-code.sh` explains how to make one. To update the web demo after a merge: `tools/build-webgl.sh`, then `tools/publish-pages.sh`. Check times, traps and the Windows setup are in [CLAUDE.md](CLAUDE.md).

| Path | What is there |
|---|---|
| `Assets/VuonTra/Core` | Game rules in pure C#: economy, saves, quests |
| `Assets/VuonTra/Game` | The Unity side: runner, UI, platform adapters, the 2.5D garden |
| `Assets/VuonTra/Editor` | Content seeders, preview shots, build script |
| `Assets/Tests/EditMode` | All tests; files with no Unity reference also run without Unity |
| `tools` | Checks, the Unity gate, builds, web publishing |
| `docs`, `design`, `production` | ADRs, release plan, game design documents, stories, sprint status, QA plans, all mostly in Vietnamese. The enforced assembly layers are in [docs/architecture.md](docs/architecture.md); every ADR lives in `docs/architecture/adr-NNNN-*.md`, indexed in [docs/adr](docs/adr/README.md) |
| `.claude` | Agent skills, agents and the edit hook; third-party parts are listed in [ASSETS-LICENSE.md](ASSETS-LICENSE.md) |

## Roadmap

- **2.5D garden** ([ADR-0005](docs/architecture/adr-0005-huong-2-5d.md)): standing art and shadows are merged behind the feature flag (phase 1); lighting, post-processing and the mobile performance pass (draw calls, quality tiers, 60 fps) are next. It turns on by default when `Features.Garden25DByDefault` does.
- **Release** ([release roadmap](docs/phat-hanh/LO-TRINH-KIEM-TIEN.md), Vietnamese): analytics and crash reports, retention fixes, a 14-day closed Android test, then purchases and rewarded ads behind the monetization flag, then a soft launch.

## Licence

Source code is under the [MIT licence](LICENSE), which applies to source code only. Art and audio are © Kane Nguyen, all rights reserved.

Fonts, DOTween, the CC0 sound effects and the third-party agent skills keep their own licences: see [ASSETS-LICENSE.md](ASSETS-LICENSE.md).
