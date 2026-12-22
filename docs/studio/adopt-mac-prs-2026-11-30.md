# Adopting the Mac PRs (30 Nov 2026)

The owner moved seven open PRs from the outside Mac session into the PC queue: #260, #261, #262, #265, #266, #269, #271. Everything that existed only on the Mac is backed up as `backup/mac-2026-11-30/<checkout>`. Each backup is one snapshot commit of the working tree, on top of that checkout's local HEAD.

This triage only reads: `gh`, `git diff`, `git merge-tree` against `origin/main`, and `tools/conventions.py` run on the merge trees. No Unity, no Core tests, no pushes to the adopted branches. Every Unity check below is NOT ASSESSED.

The facts were first checked at `215948d9` (30 Nov) and refreshed at `e0eb06eb` (1 Dec), after QA's review of this PR. Since the first check, #269, #260, #261 and #262 merged on 30 Nov, following the order below. #284 (#252, from the `VuonTraNam-252` backup) merged too. #253 is PR #286, in progress.

## Summary, in order of work

| # | PR | Issue | Backup | Conflicts with main at `e0eb06eb` | Recommendation, status |
|---|---|---|---|---|---|
| 1 | #269 Slow tests get a 10-minute timeout, and the rules check enforces it | #268 | `VuonTraNam-268` = PR head, nothing extra | — | **Merged** 30 Nov, `5dd3e004` |
| 2 | #260 Reminder and map tests run on a pinned clock | #166, #179 | `VuonTraNam-166m` = PR head; `VuonTraNam-166` = PR head + the #253 work (15 files) | — | **Merged** 30 Nov, `e08eac9b`. #253 is PR #286, started from `VuonTraNam-166` |
| 3 | #261 Daytime rain: thin night-and-grass wash | #198 (story `do-hoa-198`) | covered by `VuonTraNam-198` (which holds #261, #262 and #271) | — | **Merged** 30 Nov, `dd0f99c0` |
| 4 | #262 Clear daytime no longer milky | #212 (story `do-hoa-212`) | same | — | **Merged** 30 Nov, `e0eb06eb` |
| 5 | #266 Early garden layout, one pad size, lantern clusters | #169 | `VuonTraNam-169` = PR head + design's 29 Nov decisions (9 files); `MoonRabbitTeaGarden-169g` = PR head; `MoonRabbitTeaGarden-169` = its first commit | `tools/conventions.baseline` (take main's line); then conventions ok (1198, one entry can be lowered) | **MERGE after fixes**: create the story, apply the backup's code (not its Unity-rewritten files), visual gate |
| 6 | #271 Lamps brighten in the evening, dim at dawn | #270 | `VuonTraNam-198` = PR head + a lamp retune (4 files) | none; conventions ok (1199) | **Keep draft, then MERGE after fixes**: retarget to `main` now, then it needs a story and design's numbers; its own AC fails today |
| 7 | #265 Next goal, Core only | #172 | `VuonTraNam-172` = first PR commit + the held UI badge (16 files, +696) | none; conventions ok (1199) | **Hold until #172 has a story**, then MERGE the Core part; the UI from the backup goes in the same PR or a follow-up |

Not one of the seven should be closed: each was still needed after the merges up to #281, and none duplicates work on `main`.

When this was first written, only #198 and #212 had a story in sprint 2 (`production/sprint-status.yaml`); #252 got one since (`gan-bo-252`). #169, #270 and #172 still need `/sprint-plan update` and `/create-stories` before a builder takes them (CLAUDE.md, studio workflow). #268 and #166/#179 merged without a story.

Loose end: on `main` at `e0eb06eb`, `do-hoa-198`, `do-hoa-212` and `gan-bo-252` were still `status: review` with no `completed:`, although their PRs had merged and #198, #212 and #252 were closed. The merging session owes `/story-done`, or its equivalent, for all three. That is not part of this PR; PR #287 does it.

## Facts every PR shares

- All seven branched from `fb8c52be` (#259). At `215948d9` they were 47 commits behind `main`; at `e0eb06eb`, #265 and #266 are 86 behind and #271 is 76. By `215948d9`, `main` had gained #267, #273, #154, #274, #160, #275 (#146 2.5D phase 1) and #281; since then, #282, #269, #260, #284, #261 and #262.
- The lighting and wash PRs #185, #187 and #189 were already in `fb8c52be`, so #261, #262 and #271 are built on top of them. They do not revert them.
- The stack is real in git: `#261 ⊂ #262 ⊂ #271`. #261 targets `main`, #262 targets #261's branch, #271 targets #262's branch.
- At `215948d9`, `main` still had the milky daylight wash (`Palette.Mix(Lantern, white, 0.55)` at 0.2 in `GardenScreen.UpdateDaylight`) and the old rain wash. #261 and #262 replaced both.

## Per PR

The sections for #269, #260, #261 and #262 are kept as written at `215948d9`, as the record the merges followed. Each now opens with what happened.

### #269 (#268): Slow tests get a timeout

**Merged** on 30 Nov as `5dd3e004`.

**What it does.** `[Timeout(600000)]` on the three Slow tests in `AccessibilityTests` that had none, and a new rule `slow-test-without-timeout` in `tools/conventions.py` with eight self-tests. No game code.

**Still needed.** Yes. On `main` the three `[Category("Slow")]` methods in `AccessibilityTests.cs` (lines 631, 694, 817) still have no timeout. #275 changed the same file elsewhere (`TextFit.Height`); the merge is clean, and `conventions.py` from the PR passes on the merged tree (`ok (1202 known violations left)`), so no Slow test added since then lacks a timeout.

**Why its CI is red.** It is a flaky Core test, not this PR. Run `46227163482` (pull_request, 29 Nov 04:59 UTC) failed `core-tests` with `Failed: 1, Passed: 1029`. The push run on the same SHA `af3b908` four seconds earlier passed, and so did the backup branch's push run on 30 Nov. The pull-request run tests `af3b908` merged into `fb8c52be`, which is `af3b908`'s own parent, so the tree is identical in all three runs. The PR touches no file the Core tests compile: one Unity screen test file and two Python files. The log does not name the failing test, because `tools/ci/core-tests.sh` prints only the summary line. A follow-up worth filing: print failing test names in CI (for example `--logger "console;verbosity=normal"`), so the next flake can be found.

**Backup.** `VuonTraNam-268` is exactly the PR head.

**Fixes before merge.** Re-run the failed job. Run `tools/test.sh AccessibilityTests` once through the gate (the PR's third criterion is NOT ASSESSED). QA.

### #260 (#166, #179): tests on a pinned clock

**Merged** on 30 Nov as `e08eac9b`. #253 is now PR #286 (open, branch `KaneNguyen03/issue-253-clock`), started from `VuonTraNam-166`. A note for its builder: onto `main` at `e0eb06eb`, `VuonTraNam-166` conflicts in three files, not only `tools/test-areas.tsv`:
- `Assets/VuonTra/Game/GameRunner.cs`, from #284's `FreshGarden`;
- `tools/conventions.py`, from #269's Slow-timeout rule;
- `tools/test-areas.tsv`.

ADR-0010 on `main` still names neither `WallClock` nor `DeviceClock`, so that item stays open for #286.

**What it does.** Adds `GameRunner.WallClock` (defaults to `DateTimeOffset.Now`). `Save`, `LocalSaveText` and `PlanReminders` read it. `GardenScreen.ClockHours` reads the runner's clock unless a test sets its own. The reminder test runs at a fixed date, and a new Core test, `RemindersTests`, covers the season-versus-"miss you" rule. 5 files, +60/−6.

**Still needed.** Yes. `main` has no `WallClock`, and 11 direct `DateTime.Now`/`DateTimeOffset.Now` reads remain in `Assets/VuonTra/Game`. #199 (PlayerPrefs store) fixed a different flake.

**Conflicts.** None. Conventions ok on the merge.

**Overlap with #253 and ADR-0010.** #253 asks for every clock read in `Game` to go through a replaceable clock, plus a rule that bans `DateTime.Now` in `Game`. ADR-0010 names #166 and #179 as cases of #253. The backup `VuonTraNam-166` (branch `agent-253`) is that #253 work, built on top of #260's head:
- a new `DeviceClock.Now`;
- `DayClock`, `SessionClock`, `FishingClock`, `LocalClock` and `OfferWallClock` all derived from `WallClock`;
- `Sfx.Attach` takes the hour instead of reading `DateTime.Now`;
- the shop's next-day countdown uses `Runner.WallClock()`;
- a `conventions.py` rule with tests;
- `WallClockScreenTests` (184 lines).

It has never been committed or run as far as the record shows. Onto `main` it conflicts only in `tools/test-areas.tsv`. #260 is a working subset of #253, so the two don't compete.

**Recommendation.** Merge #260 first: it is small, green and fixes two known flakes now. Then a #253 builder starts from `backup/mac-2026-11-30/VuonTraNam-166`. That builder updates ADR-0010's clock list (it names `DayClock`…`ClockHours` but not `WallClock` or `DeviceClock`) and resolves `test-areas.tsv`. Folding #260 into #253 would hold a finished fix behind unverified work.

**Fixes before merge.** None in the code. Before merge: `tools/test.sh --changed` (Garden, Map and Reminder screen tests) through the gate, and QA. AC "20 runs in a row" can be shown with `tools/test.sh MapViewScreenTests` repeated.

### #261 (#198): daytime rain

**Merged** on 30 Nov as `dd0f99c0`, with QA's frames, including a 2.5D frame, in `docs/anh/po-198/pc/`.

**What it does.** `SceneOverlays.RainAt(hour)`: daytime rain lays `Mix(Night, Grass, 0.5)` at 0.10, night rain keeps (0.16, 0.23, 0.38) at 0.22, and the two blend by hour. `GardenScreen.RainWash` uses it. Adds frame `62-quang-ngay` and the evidence in `docs/anh/po-198/`.

**Still needed.** Yes; see above. Story `do-hoa-198` is `ready-for-dev`, must-have.

**Conflicts.** `Assets/VuonTra/Game/UI/SceneOverlays.cs`. #275 added `SceneOverlays.Combined(...)` and a `canvasRenderer.GetAlpha()` check in `Over` at the same spot where #261 adds `DayRain`/`NightRain`/`RainAt`. Resolution: keep both blocks. Nothing overlaps in meaning.

**Interaction with #146 (`main`).** On `main`, `GardenScreen.WashFlatGround` passes the 2D day and rain washes (`SceneOverlays.OnScreen(day)`, `OnScreen(rain)`) to `Garden25DWorld.Wash` when the 2.5D switch is on. #261 and #262 therefore also change the 2.5D island's ground wash. The evidence frames predate #146 and cover only 2D. QA should shoot a 2.5D rain frame (one of the #275 rain frames) too.

**Backup.** No separate checkout. `VuonTraNam-198` contains this head.

**Fixes before merge.** Merge `main` and resolve `SceneOverlays.cs`. Then: Core tests, `tools/test.sh --changed`, re-shoot `62-mua-ngay`/`62-mua-dem`/`62-quang-ngay` plus one 2.5D rain frame, and QA's own `visual-critic-gate`. The PR's gate verdict is "PASS by design sign-off", which QA still has to grade.

### #262 (#212): clear daytime not milky

**Merged** on 30 Nov as `e0eb06eb`, right after #261, with QA's frames in `docs/anh/po-212/pc/`. QA's condition: the 2.5D day sky stays with #148, and #276 waits for #148.

**What it does.** `SceneOverlays.LightAt(hour)`: `Lantern` at 0.03 by day, `Carrot` at 0.06 × lift at dusk, rose-blue at 0.08 × lift at dawn, as design chose in option (b) on 29 Nov. It also adjusts the grass colours by hour, updates the story file, and adds frames and `docs/anh/po-212/`.

**Still needed.** Yes. Story `do-hoa-212` is `ready-for-dev`, must-have.

**Overlap with #185, #187, #189.** It builds on them and replaces only the daylight wash constant that #185 left at 0.2. It does not touch the night vignette (#185) or the paths (#187, #189).

**Conflicts.** The same `SceneOverlays.cs` hunk (its diff against `main` includes #261's part). GitHub shows it `CLEAN` only against its base branch.

**Fixes before merge.** Merge #261, retarget to `main`, merge `main`. Then the same Unity checks as #261, plus a 2.5D clear-day frame. Item 3(e) of the gate was moved to #270 by design's signature; QA should check that the signature is in `docs/anh/po-212/VERDICT.md`.

Folding #261 into #262 would save one QA round, but #198 and #212 are separate stories in the sprint. Keep two PRs and merge them back to back.

### #266 (#169): early garden layout

**What it does.**
- At levels 2–7 the garden opens with the stations centred at 45 % of the screen height.
- Every station stands on one pad size (0.7 × `FloorSize`).
- Stone lanterns stand in 2–3-piece clusters on the lawn's lower edge.
- The positions sit in a new Core table, `GardenDressing`.
- The stone-ring pad's brightness is fixed (`pad_vong-da.png`).
- New tests and frames.

**Still needed.** Yes. #169 is open, and nothing on `main` does this.

**Overlap with #169 and #280.**
- `MoonRabbitTeaGarden-169` is commit `323c3ba0`, the pad brightness fix, which is already the PR's first commit. `MoonRabbitTeaGarden-169g` is the PR head. Neither adds anything.
- The 168 backup carries the same `pad_vong-da.png` change.
- #280 is about the 2.5D station level labels, not the 2D layout, so it does not overlap #266. The fix #280 needs is in the `VuonTraNam-146` backup (see below).
- One risk to check: #266 moves the 2D opening glide. With the 2.5D switch on, the 2D street is hidden, so the glide should not matter. The #172 PR notes the same pattern for camera taps.

**Conflicts.** At `215948d9`: none. At `e0eb06eb`: `tools/conventions.baseline`, on the line `comment GardenScreen.cs` (merge base 953, `main` 951, branch 952). Take `main`'s line. The merge then passes with `ok (1198 …, 1 entries can be lowered)`, so fix 6 (`--lower`) still applies.

**Backup `VuonTraNam-169` adds** design's decisions from the 29 Nov PR comment:
- `MostPastEdge = 100` (clusters reach at most 100 into locked land);
- forest-rim lanterns are hidden only when the screen edge cuts them at default zoom (`ShowRimLanterns`, `CutInOpeningView`);
- garden XP is set after the plots in the preview, so the "Garden level 8!" card no longer covers the level 6–7 frames;
- a metrics logger in `PreviewShot.EarlyGarden` (`169-metrics.txt`: largest empty band, pad ratio, cut objects);
- the matching tests.

This is useful and is the work design asked for. It also rewrote `Assets/Localization/LocalizationSettings.asset` and `Assets/VuonTra/Scenes/Garden.unity`. Those are files Unity rewrites on every batch run (CLAUDE.md) and must not be carried over.

**Fixes before merge.**
1. Merge `main`, taking `main`'s line in `tools/conventions.baseline`, and create the #169 story.
2. Apply the backup's changes under `Assets/VuonTra/Core`, `Editor`, `Game` and `Assets/Tests`, without the `.asset`/`.unity` files.
3. Drop the "next locked plot centred in the lower band" criterion, as design decided.
4. Re-render the level 2/4/7 vi/en frames without the level-up card.
5. Run `visual-critic-gate`.
6. Run `--lower` if conventions asks.

### #271 (#270): lamps by the hour

**What it does.** `Daylight.LampAt(hour, lamp)` and `LampDelay(lamp)`: lamps sit at 0.25 by day, rise from 16:00 to 1.0 at 18:30, and fall from 05:30 to 07:30, each with a 0–20 min offset. `GardenScreen` keeps one record per lamp, and its level is set in `UpdateDaylight`, with no new `Update()`. Two older tests now pin 22:00. Nine preview frames.

**Still needed.** Yes. Design split this from #212.

**Status.** Draft. Its own criterion fails: at 17:30 the lamp pools are +9.8 % brighter than at 15:00, against a target of ≥ +25 %. The gate is REJECTED on 3(a), and the art director has not signed. No story.

**Conflicts.** At `215948d9`: `SceneOverlays.cs`, inherited from #261. At `e0eb06eb`, with #261 and #262 merged: none, and conventions pass (`ok (1199)`). Its base is still `KaneNguyen03/issue-212-daylight`, a merged branch.

**Backup `VuonTraNam-198` (branch `agent-270`) adds** an unshot retune toward the +25 %:
- `LampLow` 0.25 → 0.10;
- `LampRiseEnd` 18.5 → 17.5;
- a new `Daylight.LampPoolScale(level)` = 0.85 + 0.25 × level, which grows the pool's `localScale` with the level;
- the matching test changes.

It is useful as a starting point, but it has not been rendered or graded. It also needs design's yes, because it changes the numbers in the issue.

**Fixes before merge.** Retarget to `main` now; there is nothing left to wait for. Then: create the #270 story, ask design for the lamp values (the backup's or others), apply them, re-shoot the nine frames, run the gate, and get the art director's line.

### #265 (#172): next goal, Core only

**What it does.** Adds a Core `NextGoal.Pick`, which always returns one goal in the issue's priority order. `GoalWatch` holds a reached goal for 1.5 s. Three funnel events: `goal_shown`, `goal_tapped`, `goal_done`. Has 18 tests and a 17-garden simulation. No call sites yet: the UI badge was held by the PO.

**Still needed.** Yes. Nothing on `main` picks a goal. It merges cleanly and conventions pass on the merge (at `e0eb06eb`: `ok (1199)`). `AnalyticsTests` expects 51 events, and `main` has not changed `Analytics.cs` since `fb8c52be`.

**Backup `VuonTraNam-172`** sits on the PR's first commit `c4f0de96` (before its merge of `main`). It adds the held UI:
- `GoalBadgeView`, `GardenScreen.Goal.cs`, `GoalBadgeScreenTests`;
- three localization tables and `L10nStrings`;
- QA before/after sheets in `docs/anh/qa/172/`.

This is the round-1 fix for the REJECTED gate (height 108, Card face), not rendered since. It is useful once the PO un-holds the UI. It merges cleanly onto `main`. Note from the PR body: with the 2.5D switch on, tapping the goal moves the hidden 2D street. Since #275 put 2.5D on `main`, that needs a decision before the UI merges.

**Recommendation.** Do not merge Core-only code with no caller ahead of the story. When #172 enters a sprint: create the story, put the backup's UI on this branch (or a stacked PR), handle the 2.5D camera case, and run the screen tests and the gate. If the PO wants the Core in early, it is safe to merge as is: green, Core only, no behaviour change.

## The other backups

### `VuonTraNam-146` (78 files, +983/−1919): what is left for `main`

Still holds at `e0eb06eb`: `Garden25D/` and `Garden25DLabelTests.cs` are unchanged since `215948d9`, and #280 is still open with no PR.

This checkout is branch `agent-146` (`8507c0bd`, `4c45d4ab`, also on `origin/KaneNguyen03/issue-146-billboards`). It is **not** the line that merged: #275 merged `KaneNguyen03/issue-146` as two new commits (`e76007b0`, `ee465777`). Onto `main` the backup has 87 conflicts, and every one of its 78 files differs from `main`. Do not merge or rebase it whole.

What it holds (its own round-10 notes are in `docs/anh/qa/146-vong10-design/VERDICT.md`):

| Part | Useful? | Where it goes |
|---|---|---|
| `StandLabel.cs` pill label: text 24, plate 56 high, padding 18, rounded caps, plate alpha 0.92. Plus `GardenStandRow` showing a label only when it sits wholly on screen and does not cover another station, and `Garden25DLabelTests` (+211 lines) | **Yes.** This is #280's fix. `StandLabel.cs` and `Garden25DLabelTests.cs` on `main` equal the backup's parent, so those two apply cleanly. `GardenStandRow.cs` has changed on `main` (+191/−43) and needs a hand merge. Check the text size against #280's Q6 rule (32/36): the backup uses 24 | **#280** |
| `decor_bon-hoa.png` defringe (outline colour bled into the semi-transparent edge; art director: pass) | Yes, if `main`'s `Garden25D/Stand/decor_bon-hoa.png` still shows the light edge. Compare the two images first | #280's PR, or a new 2.5D art issue |
| Rabbit shadow on the dark pad: station shadow cut under the rabbit's feet (decision (a)) | Probably. `GardenStand.cs` changed on `main` too, so check whether #275 already does this | New small issue under the 2.5D epic, unless #275 covers it |
| Re-drawn `Garden25D/Stand` decor and item PNGs, the `am-tra`/`gio-la`/`tra-sua` prefabs, `BillboardArt.cs` | Doubtful. `main` has newer phase-1 art for the same files (#273, #275) | Art director compares; otherwise drop |
| Deletes 9 `Art/Final` PNGs and re-points `gio-la.asset`/`tra-sua.asset` `Prop`/`Product` to `Garden25D/Stand` art | **No.** On `main`, `product_gio-la.png` and `prop_tra-sua.png` are still used by those station assets in the 2D game, so this would change the 2D garden's look | Drop |

### `VuonTraNam-252` (9 files): issue #252

A full fix for #252 (a corrupt save still sends a make-up letter, against `luu-vuon.md` §5):
- a new Core `FreshGarden.Begin` used by `GameRunner` for a missing or corrupt save, with no `Mailbox.Compensate`;
- `FreshGardenTests` (4 corrupt-save cases, corrupt equals empty, a good save keeps its make-up letter);
- `GiftCodeScreenTests` and `MailboxTests` adjusted;
- the GDD `nhiem-vu-ngay-tuan-thang.md` and ADR-0009 updated to say no letter.

**Done.** The owner chose "no letter" on 30 Nov (comment on #252), and #284 merged it (`07d9e7e2`). #284 took `FreshGardenTests`, `MailboxTests`, `GiftCodeScreenTests` and the GDD as they were in the backup. It changed `FreshGarden.Begin` to take a `GameState`, and rewrote ADR-0009 with the IO-error path. #252 is closed, so nothing is left in this backup.

### The rest

| Backup | Content | Verdict |
|---|---|---|
| `MoonRabbitTeaGarden-168` | Early #168 night-garden pass (vignette 0.2, grass tile, lantern glows, stone-ring pad, web background), "not yet checked in Unity" | Superseded by #185 (merged). Nothing to take |
| `MoonRabbitTeaGarden-196` | `design/ux/sheet-man-thap.md` + one mockup for #196 (sheets on short screens). Same as `origin/do-hoa-196` | Useful design spec; open a docs PR for #196 from `do-hoa-196` when #196 is planned |
| `VuonTraNam-rig` | Old rig repo (`rig/main` line, 832 behind `main`) + 61 uncommitted files: `Assets/Cream` rig, breed PSBs (`BrownLop`), `Bake_Roll.anim`, `tools/pack_cream.py` | Experiments for #164 (2.5D breeds, lop ears). Keep the backup; a #164 builder reads it. Nothing to merge |
| `VuonTraNam-tho4` | Same commit as `backup/mac-2026-11-27/branch/tho-4-kieu` (Kem rig) | Already backed up on 27 Nov. Nothing new |

## Unity checks owed (exact commands)

All through the gate, on a `D:` worktree, outside the sandbox, with `UNITY_GATE_MAX_WAIT=1800`:

#269, #260, #261 and #262 merged with their own evidence, so their rows are done.

- #286 (#253): `tools/test.sh --changed`
- #266: `tools/test.sh --changed`; `tools/shot.sh 169-cap-2-vi … 169-cap-7-en` (12 frames in group `early-garden`) and the `115-phut-15` vi/en frames
- #271: `tools/test.sh --changed`; `tools/shot.sh 270-den-1200` … `270-den-0700`
- Before each merge of a `Game`/`Editor` change: `tools/verify.sh --fast`
