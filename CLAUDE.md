# Vườn Trà Thỏ Trăng

## Code Comments
Never add comments to code. No `//`, `/* */`, `///` XML docs, `#` notes or commented-out code in any file you write or edit. Names and structure carry the meaning. Leave existing comments as they are unless the task is to remove them.

## Enforced Rules
`tools/conventions.py` holds the rules a machine checks: no comments, no procedural animation math or scene searches in `Game`, no new per-frame `Update()`, and no quick-fix workarounds (a deferred frame, `Invoke` by name, `SendMessage`, a swallowed `catch {}`, a disabled warning). It counts them per file, with strings and comments told apart by a small C# lexer, against `tools/conventions.baseline`, which only goes down (`python3 tools/conventions.py --lower`). A Claude hook checks every edit, `.githooks/pre-commit` checks the staged snapshot (`git config core.hooksPath .githooks`), `tools/verify.sh` runs it first, and CI runs it with the Core tests (`tools/ci/core-tests.sh`, the pure-C# tests without Unity; its last line prints the count). When a check fails, fix the cause; a workaround copied once becomes the pattern everyone copies.

## Architecture And CodeRabbit
The assembly layers and their allowed directions are in `docs/architecture.md`; decisions are ADRs in `docs/architecture/adr-*.md` (index and short template in `docs/adr/`). `tools/layers.py` fails CI on a reference that crosses a layer, a cycle or `UnityEditor` in runtime code outside a branch only the editor compiles (`#if UNITY_EDITOR`, alone or with `&&`). CodeRabbit reviews every PR with `.coderabbit.yaml`; it is an extra reviewer, not a required check, and the Opus QA review stays the merge gate.

Before a builder hands a PR to review:
- Address every CodeRabbit comment: fix it, or reply on the thread why not. An unanswered comment means the PR is not ready.
- When the PR changes a boundary (an `.asmdef` reference, a new assembly or code folder, code moved between layers, a new side effect or I/O path), update `docs/architecture.md`, the table in `tools/layers.py` and an ADR in the same PR. When it fixes a debt listed in `docs/architecture.md`, remove that row.

## Studio Workflow On This Project
Every agent works through the Claude Code Game Studios skills in `.claude/skills` (`docs/studio/HUONG-DAN-STUDIO.md` §7 has the full map). One GitHub issue is one story is one PR:

| How we run | Studio step | Who runs it | Story `Status` / sprint-status, and who writes it |
|---|---|---|---|
| Vietnamese GitHub issue enters the week | `/sprint-plan` (new or update), then `/create-stories <epic>`; the issue gets a `Spec:` line | Coordinator | `Ready` / `ready-for-dev`, written by those skills |
| Coordinator briefs a builder from `docs/studio/brief-builder.md` | `/story-readiness <story>` | Coordinator | unchanged |
| Builder worker: one branch, one PR, `Refs #<issue>` | the phases of `/dev-story` | Builder | `In Progress` / `in-progress`, written by the builder when it starts |
| Builder hands over | `/smoke-check` per `production/qa/smoke-tests.md`; PR has the AC table with real output and the Unity commands left | Builder | `In Review` / `review`, written by the builder after `/smoke-check` has no FAIL |
| Separate Opus QA briefed from `docs/studio/brief-qa.md` | `/code-review` on the diff, the story's cases in `production/qa/qa-plan-sprint-<NN>-*.md`, `visual-critic-gate` on QA's own shots in `docs/anh/qa/<issue>/` | QA | unchanged; PR comment `## QA review @ <SHA>` with `Verdict: APPROVED` |
| Merge on green CI and QA `APPROVED` | `gh pr merge`, then `/story-done <story>`; the issue gets `chờ-PO-duyệt` | The merging session: B or the coordinator, never a builder or QA | `Complete` / `done`, written by `/story-done` or its equivalent below |

A builder starts from a story in the current sprint. The coordinator creates it (`/sprint-plan update`, `/create-stories`) before writing the brief, so the brief always names a story; the one exception is a fix-up on a PR that is already open, which works under that PR's story. A check that needs Unity and could not run (light mode, gate busy) is `NOT ASSESSED`, never PASS, and a visual or UI story does not merge on it.

`/dev-story` and `/story-done` have `disable-model-invocation: true`: no agent can start them through the Skill tool, and both stop to ask the user before writing a status. They run as skills only when a person types them (`/story-done <story>` in the merging session). Otherwise a worker, or a coordinating session that is itself an agent, does the equivalent: it reads the skill's `SKILL.md` and follows its phases, asks no local question, and sends any question the skill would ask to the coordinator with `orca orchestration ask`. The brief, or the coordinator's merge instruction, is the yes the skill asks for. Statuses are written only at the steps in the table above and only with the commands the skills themselves use: `bash .claude/scripts/md-section.sh set-field <story> Status "<status>"`, then `set-field <story> "Last Updated" <YYYY-MM-DD> --after Status`, and that story's `status:` line (with `completed:` and the top-level `updated:` when closing) in `production/sprint-status.yaml`. Any other change to `sprint-status.yaml` goes through `/sprint-plan update`; this is what its header's "DO NOT edit manually" means. `In Review` has no skill of its own, so the builder's `set-field` is its only writer.

## Checking Your Work
Measured on this Mac on 26 Nov 2026, unless a row says otherwise.

| Check | Command | Covers | Time |
|---|---|---|---|
| Rules | `python3 -I tools/conventions.py` | The enforced rules, counted against the baseline | 2–5 s |
| Checker self-tests | `python3 -I tools/test_conventions.py` | `tools/conventions.py` itself | 6–19 s |
| Core tests | `tools/ci/core-tests.sh` | Test files in `Assets/Tests/EditMode` with no Unity reference: game rules, saves, economy. No Unity needed | 24–47 s with compile |
| Area tests | `tools/test.sh --changed` | The Unity tests `tools/test-areas.tsv` maps to the files changed since `main` (or to paths you name), without the Slow ones. It prints the area and the Unity seconds | Recorded test time 0–106 s for a narrow area, 309 s for `text`, 960 s for `ui`, on top of the Unity start below |
| One test group | `tools/test.sh <filter>` | Unity EditMode tests whose full name matches the regular expression, e.g. `tools/test.sh SaveStoreTests`; `--fast` leaves the Slow ones out | Unity start plus the tests |
| One screen's picture | `tools/shot.sh <frame>` | One named preview frame as `Logs/shot/<frame>.png`, e.g. `tools/shot.sh 113-ruong-mo`; `--list` and `--groups` print the names without Unity. Its own test: `python3 -I tools/test_shot.py` (30 s, no Unity, outside the sandbox) | 113 s of Unity for `113-ruong-mo`, whose group starts alone; 521 s when the groups before it had to play first (one run each, 26 Nov) |
| Fast verify | `tools/verify.sh --fast` | Rules, content seed, compile of every assembly, EditMode tests except `[Category("Slow")]`, player save untouched | About 90 min on the PC in the run of 29 Dec. On the Mac its tests took 496 s and 986 s in two recorded full runs. Three Unity starts: seed, tests, play-mode tests |
| Full verify | `tools/verify.sh` | Fast verify plus preview shots and the Slow tests; `--build` adds a Mac build that is opened | Test step alone took 31, 39, 71 and 76 min in four recorded runs (24–26 Nov). The 32 Slow tests are three quarters of it |

Of the four Unity rows only the area tests ran for this table: `tools/test.sh --changed` on the `content` area took 316 s of Unity in a fresh worktree (275 s first import, 21 s for its 47 tests), after two earlier waits of 45 minutes without a slot. Test times are sums of per-test durations in the `TestResults.xml` of two full runs (24 and 26 Nov; the second shared the Mac with other runs). A Unity start took 6–12 s in a checkout that has a `Library` folder and 144–275 s for the first import in a fresh worktree (logs of three fresh worktrees and four warm starts, 26 Nov). Waiting for a slot is extra: `tools/unity-gate.sh status`.

| Change | Run |
|---|---|
| Docs, `production/`, `design/` only | Rules |
| `tools/conventions.py` or its baseline | Rules and checker self-tests |
| `tools/layers.py`, an `*.asmdef` or `docs/architecture.md` | Rules, `python3 -I tools/layers.py` and `python3 -I tools/test_layers.py` (1 s, no Unity) |
| `.coderabbit.yaml` | Rules and `check-jsonschema --schemafile https://coderabbit.ai/integrations/schema.v2.json .coderabbit.yaml` (CI job `coderabbit-config`) |
| `tools/unity-gate.sh` or a tool that starts Unity | Rules and `python3 -I tools/test_unity_gate.py` (24 s, no Unity, outside the sandbox) |
| `tools/unity-env.sh`, `tools/unity.sh` or `tools/ci/core-tests.sh` | Rules and `python3 -I tools/test_unity_env.py` (1 s, no Unity) |
| `Assets/VuonTra/Core` or a pure test | Rules and Core tests |
| `tools/test.sh`, `tools/verify.sh`, `tools/play_tests.py` or `tools/test-areas.tsv` | Rules, `python3 -I tools/test_test_areas.py` (1 s) and `python3 -I tools/test_play_tests.py` (a few seconds, no Unity, a fake editor) |
| `tools/worktree.py` | Rules and `python3 -I tools/test_worktree.py` (2 s, no Unity) |
| `docs/anh/asset-spec/cong-cu/do_net.py` (the art line gate) | Rules and `python3 -I docs/anh/asset-spec/cong-cu/test_do_net.py` (about 2 s, no Unity) |
| `docs/anh/asset-spec/cong-cu/den_roi.py` or its two pictures in `Assets/VuonTra/Art/Ui` | Rules and `python3 -I docs/anh/asset-spec/cong-cu/test_den_roi.py` (under 1 s, no Unity) |
| `Game`, `Editor`, a screen test, assets | Rules, Core tests, `tools/test.sh --changed`, then fast verify before merge |
| A round of merges on `main`, or a release | Full verify |

CI (`.github/workflows/checks.yml`) runs only the first three rows, the layer check and the CodeRabbit schema check. Nothing in CI compiles `Game` or `Editor`.

**Tests that enter play mode run in a Unity process of their own.** Play mode leaves the editor changed for the tests after it: a Game view that resizes the canvas, destroyed sounds, stale sprites (#310). Mark such a test class `[Category("PlayMode")]`; that mark is the only thing to add. `tools/test.sh` (by name, `--changed`, `.` for everything) and `tools/verify.sh` (with and without `--fast`) leave marked tests out of the first process, run them in a second one after it in the same gate slot, and add both counts. The run fails when the second process fails, crashes or runs fewer tests than `python3 -I tools/play_tests.py` lists. A class that enters play mode without the mark fails the `play` step of `tools/verify.sh` (`python3 -I tools/play_tests.py --check`). Results: `TestResults-play.xml` (`Logs/TestResults-play.xml` for `tools/test.sh`), log `Logs/test-play.log`.

Traps:
- `tools/ci/core-tests.sh` fails inside the Claude Code sandbox with `SocketException (13): Permission denied`, because the .NET test host binds a local socket. Run it outside the sandbox.
- Every checkout shares one Mac and one Unity queue, `tools/unity-gate.sh` (`docs/save-va-test.md`). `tools/verify.sh`, `tools/test.sh` and `tools/build.sh` queue through it themselves; never start the Unity binary any other way. `tools/unity-gate.sh status` shows who holds Unity, who waits and for how long. The gate and its status need to run outside the Claude Code sandbox. Any session may run Unity, only through the gate. The gate limits how many runs go at once and keeps a copy of the player's save; it does not undo a changed save, bound a run's length or clean the checkout. So never touch the player's save, give waits a limit (`UNITY_GATE_MAX_WAIT=1800`), and restore assets Unity rewrites that are not your change (`git status`, then `git checkout -- <file>`). Session B holds the main checkout. B or the coordinating session merges; builders and QA never do.
- Batch mode cannot open a project the Unity Editor holds, and Unity builds nothing from a checkout under `.claude/worktrees`.

Who does what, which file is the source of truth, and which skill each role uses: `docs/studio/HUONG-DAN-STUDIO.md` (Vietnamese). Folder map and first-clone setup: `README.md`.

## Working On The PC (Windows 11 + WSL2)
All game work now runs on the owner's PC: Orca and Claude Code in WSL2 (Ubuntu), Unity 6000.6.10f1 for Windows, one RTX 4070. The tables above were measured on the Mac; the same scripts run here from WSL (PR #165). On the PC:

- **Checkouts.** The main checkout is `/mnt/d/Projects/moon-rabbit-tea-garden` (`D:\Projects\moon-rabbit-tea-garden`). Make every worktree that will run Unity with WSL git under `/mnt/d/Projects/mrtg-wt/<name>`: `git -C /mnt/d/Projects/moon-rabbit-tea-garden worktree add --detach /mnt/d/Projects/mrtg-wt/<name> origin/<branch>`. Unity.exe runs projects on a Windows drive, not on the WSL disk (`/home/...`, where Orca workspaces live): edit in an Orca workspace if you like, but run Unity on a `D:` worktree. Never use Windows git on these checkouts: it checks files out with CRLF, which breaks every bash tool, and Windows `git worktree prune` deletes the WSL worktrees' records because it cannot resolve their `/mnt/d` paths.
- **Unity.** In WSL the tools pick `/mnt/d/Unity/Editors/<version in ProjectSettings/ProjectVersion.txt>/Editor/Unity.exe` when `UNITY` is unset (`tools/unity.sh --which` prints the choice); set `UNITY` only to use another editor. `project.yaml`'s `engine.path` is `tools/unity.sh`, which runs that editor through the gate on either machine, and `tools/verify.sh --build` builds the WebGL player with the Windows editor (the Mac build needs a Mac). Everything still goes through `tools/unity-gate.sh`, run outside the Claude Code sandbox.
- **Light mode.** When the owner is playing on the PC, do not start Unity, ComfyUI, builds, browser renders or other GPU or heavy CPU jobs, even through the gate. The owner marks this with `D:\Projects\.pc-busy` (double-click `tools/windows/pc-busy.cmd`, then `pc-free.cmd`; or `tools/unity-gate.sh busy <reason>` and `free` from WSL). While the file exists the gate starts no new run, `tools/unity-gate.sh status` prints `HOLD:`, and runs already holding a slot go on. Check `status` before any GPU or heavy job, not only Unity. Reading, editing, git, `gh`, the Python tool tests and pushing for CI are fine. Write the Unity checks you skipped into the PR as exact commands for later.
- **Gentle mode.** The owner allows work without the GPU while playing, kept to about 30% of the PC. `tools/unity-gate.sh busy --gentle [reason]` (or `tools/windows/pc-gentle.cmd`) writes the same flag with a second line `level=gentle`; `status` then prints `GENTLE:` with the CPU mask. Under gentle the gate starts only `tools/test.sh` and `tools/verify.sh --fast` (no `--preview`, no `--build`); shots, builds, verify without `--fast` and anything else wait for `free` and say why. Their Unity gets `-nographics`, and on Windows `tools/windows/gentle-unity.ps1` starts Unity.exe itself: it first lowers its own process to BelowNormal (`UNITY_GENTLE_PRIORITY=Idle` for lower) on the CPU mask, so Unity.exe and every process Unity starts inherit both, then checks them on Unity's handle and stops Unity if they did not hold (log in `Logs/gentle-unity.log`). It never lists, opens or scans other processes, because scanning processes has crashed the owner's anti-cheat game. The same holds for every tool: `tools/verify.sh` and `tools/shot.sh` tell an open Editor by trying an exclusive open of `Temp/UnityLockfile` (`tools/windows/editor-lock.ps1`), never by looking for Unity.exe. The mask is about 30% of the logical processors (`UNITY_GENTLE_SHARE`), efficiency cores first, read once from `GetSystemCpuSetInformation` by `tools/windows/cpu-sets.ps1` and kept in `/tmp/unity-gate-cpu-classes`. On this Core Ultra 7 265K that is LP 12-17, mask `0x3F000` (LP 0, 1, 6-9, 18 and 19 are P-cores). When the classes cannot be read on Windows, gentle runs wait and `status` names the mask the highest-numbered CPUs would have given; only the Mac and `UNITY_GATE_CPUS` take the highest-numbered CPUs. When Windows gives no processor count or the launcher is missing, gentle runs wait instead of starting Unity unlowered. Gentle runs skip EditMode tests marked `[Category("Graphics")]` and print their names (`python3 -I tools/gpu_tests.py` lists them); mark a test that way when it renders (a `RenderTexture` drawn by a camera, `SubmitRenderRequest`, `ReadPixels`). To measure a gentle run, `tools/windows/gentle-measure.ps1 -Out <csv>` logs every 5 s the priority, mask and CPU share of the processes named Unity (it looks up no other process), the busy share of the mask's CPUs and of the others from the per-CPU counters, and `nvidia-smi --query-gpu`. Core tests need no GPU and may run under gentle. Plain `busy` still holds everything, and the Mac only gains `-nographics` under gentle.
- **Files Unity rewrites.** A batch run on Windows rewrites files that are not your change: `ProjectSettings/ProjectSettings.asset`, `Assets/Localization/LocalizationSettings.asset`, `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`, `Assets/Settings/Garden25DRenderer.asset`, `Assets/VuonTra/Scenes/Garden.unity` and `Assets/VuonTra/Art/Placeholder/bg_*.png.meta`. After each run, `git status`, then `git checkout -- <file>` for each of these your branch did not mean to change. Never commit them by accident.
- **Core tests.** WSL has no .NET SDK, so `tools/ci/core-tests.sh` uses the `Data/DotNetSdk/dotnet.exe` inside that Windows editor (`tools/ci/core-tests.sh --which` prints it). Run it outside the sandbox, or let CI run it on push.
- **PlayerPrefs.** The Editor's PlayerPrefs live in the Windows registry, shared by every checkout and every parallel run. A test that reads a pref another run writes flakes (#188, #191). Tests that depend on the real clock (`DateTime.Now`) flake by the hour (#166, #179). Name these when a run fails, and do not count them against a change that does not touch them.
- **Push.** Use `gh` as the credential helper: `git -c credential.helper='!gh auth git-credential' push -u origin <branch>`.
- **Times.** A fresh worktree imports for 144–275 s and grows a Library of about 3.7 GB. QA runs held the gate 18–30 minutes (#185 to #197); give waits a limit with `UNITY_GATE_MAX_WAIT`. `tools/unity-gate.sh status` shows the live queue; `tools/unity-gate.sh history` shows recent finished waits and holds.

## Unity Anti-Slop Rules
1. **No Procedural Animation Math:** Never animate character limbs, props, or poses via `Mathf.Sin`/`Lerp` in C#. Use Unity `Animator`, `.anim` clips, or `2D Bone Rigging`.
2. **Data-Driven Modularity:** Use `ScriptableObject` for all items, characters, and station stats. For 2D character customization/skins, use `SpriteLibrary` + `SpriteResolver` + `SortingGroup`, never duplicate prefabs per skin. One approved exception (owner, Q5, 29 Nov 2026; ADR-0008 item 4): rabbit breeds share rabbit B's sprite-frame animation and get their fur colour from breed data (a `ScriptableObject` palette, applied by a shader with a fur mask). Breeds with a clearly different silhouette (e.g. lop ears) get their own clips under #164. Accessories and hats still go through `SpriteLibrary`; breed portraits in the UI are drawn per breed.
3. **Native VFX Only:** Never bake sparkles, dust, steam, or falling leaves into character/prop PNGs. Use Unity `ParticleSystem` (Shuriken).
4. **Clean Lifecycle:** Keep `Update()` empty unless handling per-frame input/physics. Use C# events and `DOTween` for UI transitions and tactile "juice" feedback.
5. **Visual Proof Required:** Before marking any visual/UI/animation task complete, generate a composite preview image or GameView screenshot (`tools/shot.sh <frame>` renders one screen) and verify alignment, palette consistency, and clean alpha edges.

## Project Skills (`.claude/skills/`)
| Skill | Use for |
|---|---|
| `unity-developer` | C# architecture: no `GameObject.Find`/`FindObjectOfType` in `Update()`, UI split from gameplay, ScriptableObject data, SO event channels, object pooling |
| `unity-mcp-orchestrator` | Driving the Unity Editor over MCP (`CoplayDev/unity-mcp`): read Hierarchy, inspect components, wire `[SerializeField]`, run PlayMode tests, capture GameView. The package is not in `Packages/manifest.json`, so the skill has no tools to call until it is installed |
| `create-game-assets` | Lock an art-direction brief (palette hex, line weight, light direction) before generating art; asset QA and preview sheets |
| `shader-programming` | URP 2D shader effects: watercolor paper grain, wind sway, rim light |
| `img2game2d` | Post-processing art: background removal, defringing, layer split on one canvas size, atlas packing |
| `game-ui-ux` | 9-slice frames, warm palette, World Space vs Screen Space, `RenderTexture` for characters inside UI cards |
| `unity-2d-native-rigging` | Character animation with `SpriteLibrary`/`SpriteResolver`/`SortingGroup`/`Animator`, never transform code |
| `game-feel-juice` | DOTween punch/bounce, random-pitch SFX, Shuriken particles for every interaction |
| `visual-critic-gate` | Mandatory QA sheet or GameView capture graded by a vision model; only `APPROVED` closes a visual task |
| `cozy-watercolor-art` | House art style for this game |
