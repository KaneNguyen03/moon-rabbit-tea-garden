# #270 / PR #271: heavy run, not yet run

Run only when the coordinator gives the heavy slot. Everything below is PENDING until then. Written against `main` `8459d3ff` (#288, #266 and #299 merged), merged into this branch by `d7d696ba`. `HEAD_271` below is the PR head when the run starts: `git -C /mnt/d/Projects/moon-rabbit-tea-garden rev-parse origin/KaneNguyen03/issue-270-lamps`. WSL git only, outside the Claude Code sandbox, on `D:` worktrees.

## 0. Before starting

```sh
tools/unity-gate.sh status
```

Go on only if it prints no `HOLD:` line. Under `GENTLE:` only `tools/test.sh` and `tools/verify.sh --fast` start; the shots wait for `free`.

Traps from #288:
- `tools/test.sh` reads an unknown option (`--help`, a typo) as "run everything". Pass only a filter or `--changed`/`--fast`.
- `tools/verify.sh --fast` now takes about 2 h 20 min. A tool call stopped at its 2-hour limit leaves Unity running and holding the project (#291). Start every long run detached, with its log and exit code in files, as `detached` below does, and read the files later.

```sh
LOGS=/mnt/d/Projects/mrtg-wt/heavy-271
mkdir -p $LOGS
detached() { local name=$1 dir=$2; shift 2; setsid nohup bash -c 'cd "$1" && shift && export UNITY_GATE_MAX_WAIT=1800 && "$@"; echo $? > "'$LOGS'/'$name'.exit"' _ "$dir" "$@" > $LOGS/$name.log 2>&1 < /dev/null & }
```

`cat $LOGS/<name>.exit` (missing while it runs, then the exit code) and `tail $LOGS/<name>.log`. Run one Unity job at a time per worktree: Unity cannot open the same project twice.

## 1. Worktrees (same seed: the preview frames pin garden, view and hour in `PreviewShot`)

```sh
M=/mnt/d/Projects/moon-rabbit-tea-garden
git -C $M fetch origin
for w in adopt-266 adopt-main; do git -C /mnt/d/Projects/mrtg-wt/$w checkout -q -- .; git -C /mnt/d/Projects/mrtg-wt/$w status --short; done
git -C /mnt/d/Projects/mrtg-wt/adopt-266 checkout --detach origin/KaneNguyen03/issue-270-lamps
git -C /mnt/d/Projects/mrtg-wt/adopt-main checkout --detach origin/main
git -C $M worktree add --detach /mnt/d/Projects/mrtg-wt/adopt-271-old origin/KaneNguyen03/issue-270-lamps
git -C $M show 446c622c --format= -- Assets | git -C /mnt/d/Projects/mrtg-wt/adopt-271-old apply -R
```

`adopt-266` and `adopt-main` already exist with a warm `Library` (#266's runs), so the PR head runs in `adopt-266`; only `adopt-271-old` imports from scratch (144–275 s). Check that `git log -1` in `adopt-266` prints `HEAD_271` and in `adopt-main` prints `8459d3ff` or later. The reverse apply of `446c622c` was checked on `HEAD_271` with `git apply -R --check`.

- `adopt-266` (as `A` below): the PR head, with the new values (day 0.10, rise 16:00 to 17:30, pool × (0.85 + 0.25 × level)).
- `adopt-271-old`: the same tree with the retune commit `446c622c` reversed: 0.25, rise to 18:30, fixed pool. #288 and everything else stay as they are. This is the before for the lamp frames, which do not exist on `main`. Do not check out whole files from `76bd512a`: that would undo #288 in `GardenScreen.cs`.
- `adopt-main`: `main`, the before for the frames shared with `main`. It already holds #266's lantern clusters, which this branch also turns into lamps (their pools now dim by day like every other pool, `GardenScreen.Dressing.cs`).

## 2. Tests and verify (PR head)

```sh
A=/mnt/d/Projects/mrtg-wt/adopt-266
detached lamps $A tools/test.sh 'DaylightTests|GardenLightScreenTests|RainScreenTests|WeatherTests|FirefliesTests|SeasonSoundTests|StationSoundTests|GardenScreenTests|GardenTouchTests|EarlyGardenLayoutScreenTests|GardenDressingTests|LayoutModeTests|MapViewScreenTests|LuckyLanternTests|Garden25D|ForestRingScreenTests|CardFramesTests|MonthPassScreenTests|MoonPassScreenTests|AllocationTests|AccessibilityTests|WallClockScreenTests|JuiceTests|WorldLabelTiersTests'
detached changed $A tools/test.sh --changed
detached text $A tools/test.sh TextAndTouchSizeTests
detached verify $A tools/verify.sh --fast
```

What each class covers:

| Classes | Why |
|---|---|
| `DaylightTests` | the lamp curve in Core: day 0.10, rise 16:00–17:30, fall 05:30–07:30, stagger, pool spread |
| `GardenLightScreenTests` | every glow and pool on the 2D screen at 12:00, 17:00, 19:00, 06:00; reduced motion; rim lantern pools |
| `RainScreenTests`, `WeatherTests` | rain brightens the lanterns a fifth (now at 22:00) |
| `FirefliesTests`, `SeasonSoundTests`, `StationSoundTests` | other things that follow the hour and the night |
| `GardenScreenTests`, `GardenTouchTests` | scenery sway and flicker (now at 22:00), the garden screen as a whole |
| `EarlyGardenLayoutScreenTests`, `GardenDressingTests`, `LayoutModeTests`, `MapViewScreenTests` | #266's lantern clusters and rim lanterns, whose pools are now lamps |
| `LuckyLanternTests` | the lucky lanterns, a different light on the same screen |
| `Garden25D` (all `Garden25D*Tests`) | the 2.5D garden: its lamp posts and pools keep their own night level; this PR must not move them |
| `ForestRingScreenTests`, `CardFramesTests`, `MonthPassScreenTests`, `MoonPassScreenTests`, `AllocationTests`, `AccessibilityTests`, `WallClockScreenTests`, `JuiceTests`, `WorldLabelTiersTests` | QA's list (2 Dec): the screens and checks around the garden that #299 and #266 touched last, the real clock, and per-frame allocations of the lamp loop |
| `tools/test.sh --changed` | the story's own area run; `verify --fast` on the final head covers it again |

The tests run at whatever real hour the PC has. A test that reads a lamp's glow or pool must pin its hour (`OverlaysAt(22.0, false)` or `screen.ClockHours`); `Every_Stone_Lantern_Of_The_Lawns_Edge_Stands_In_A_Cluster_In_Its_Own_Pool_Of_Light` from #266 did not and now does. Every other test that reads `LanternPool` or `LanternGlow` pins its hour or reads only position, size or whether it shows.

Start each after the one before has written its `.exit`. Verify runs once, on the final head, after QA has looked. `tools/ci/core-tests.sh` runs in CI on every push; run it here only if CI is red. `TextAndTouchSizeTests` (#288) is in the run because this PR changes the light behind world text: lamp glows and pools sit under station plates, pad signs and the forest sign. Its floor-size, plate and cover cases (`Every_Text_Reads_At_Least_The_Floor_Size`, `Garden_Pad_Labels_Keep_Clear_Of_Station_Plates`, `No_Text_Is_Covered_By_A_Chip_Button_Or_Badge_Or_Leaves_Its_Plate`) must stay green. It has no contrast case; QA judges text on lamplight in the shots.

## 3. Shots, before and after

```sh
detached shot-after $A tools/shot.sh '270-den-*' 21-ban-ngay 21-hoang-hon 62-quang-ngay 146-ngay 146-chieu 146-dem 169-cap-4-vi 169-dem-cap-4-vi
detached shot-old /mnt/d/Projects/mrtg-wt/adopt-271-old tools/shot.sh '270-den-*'
detached shot-main /mnt/d/Projects/mrtg-wt/adopt-main tools/shot.sh 21-ban-ngay 21-hoang-hon 62-quang-ngay 146-ngay 146-chieu 146-dem 169-cap-4-vi 169-dem-cap-4-vi
```

Then copy the pictures:

```sh
mkdir -p $A/docs/anh/po-270/pc/sau $A/docs/anh/po-270/pc/truoc $A/docs/anh/po-270/pc/main
cp $A/Logs/shot/270-den-*.png $A/docs/anh/po-270/pc/sau/
for f in 21-ban-ngay 21-hoang-hon 62-quang-ngay 146-ngay 146-chieu 146-dem 169-cap-4-vi 169-dem-cap-4-vi; do cp $A/Logs/shot/$f.png $A/docs/anh/po-270/pc/sau/; done
cp /mnt/d/Projects/mrtg-wt/adopt-271-old/Logs/shot/270-den-*.png $A/docs/anh/po-270/pc/truoc/
for f in 21-ban-ngay 21-hoang-hon 62-quang-ngay 146-ngay 146-chieu 146-dem 169-cap-4-vi 169-dem-cap-4-vi; do cp /mnt/d/Projects/mrtg-wt/adopt-main/Logs/shot/$f.png $A/docs/anh/po-270/pc/main/; done
```

| Hour | 2D | 2.5D |
|---|---|---|
| Day | `270-den-1200`, `270-den-1500`, `21-ban-ngay` (13:00), `62-quang-ngay` | `146-ngay` (12:00) |
| Afternoon | `270-den-1700`, `270-den-1730`, `270-den-1800`, `21-hoang-hon` (18:00) | `146-chieu` (17:00, new; also on #266, the same lines) |
| Night | `270-den-1900` | `146-dem` (22:00) |
| Lantern clusters (#266) | `169-cap-4-vi` (day), `169-dem-cap-4-vi` (22:00) | — |
| Dawn | `270-den-0530`, `270-den-0600`, `270-den-0700` | — |

The lamp change is 2D only, so the 2.5D frames check for regressions; they do not measure the criterion. `146-chieu` came to `main` with #266, so `main` is now its before too. The cluster frames show #266's stone lanterns: their pools are faint by day and full at night after this PR, full at both hours on `main`.

After each Unity run, in each worktree: `git status`, then `git checkout --` each file Unity rewrote that is not part of the change (list in CLAUDE.md, and `gio-la.prefab`, `RabbitB.controller`, `tools/shot-names.txt` seen on #266). In `adopt-271-old`, the reversed retune is the only intended change. A shot run rewrites `tools/shot-names.txt` for the groups it ran and may drop the `10-*` frames (#295): never commit it from a shot run.

## 4. Measurement (the 29 Nov criteria)

The rule is fixed here before any number is read (coordinator and QA, 2 Dec).

**The figure that decides** is the design's own method from 29 Nov: the mean grey of four boxes on lamp pools, at each hour against 15:00. Boxes 1 and 2 stay as they were: (340, 860, 440, 900) and (100, 1020, 190, 1060). Boxes 3 and 4 were on stone lanterns that #266 replaced with lantern clusters. Each keeps its size and its offset from its lamp's feet: old box 3 (570, 1440, 710, 1470) sat at (-70, -15, +70, +15) from feet at (640, 1455), old box 4 (150, 1500, 300, 1525) at (-75, -21, +75, +4) from feet at (225, 1521). On #266's frames the cluster lanterns' feet are at about (814, 1306) and (266, 1306) by QA's calculation, so box 3 is (744, 1291, 884, 1321) and box 4 is (191, 1285, 341, 1310). The feet are checked on `sau/270-den-1900.png` before measuring; if they stand elsewhere, the feet seen there are used and written here, still with the same offsets. The same four boxes serve every hour and the `truoc` frames. A box is dropped only if something covers it at any hour, and the report says which and what covers it.

**Beside it**, for every pool in view that nothing covers: the mean grey of its centre third, its centre half and the whole pool. `WriteLampPools` in `PreviewShot.LampPools.cs` writes each frame's pools as `Logs/shot/270-den-<hour>.pools.txt` (path, screen box in pixels from the top left, scale, alpha). The regions come from the 19:00 file of the head, where every pool is at its widest (scale 1.1), as ellipses with the same centre and a third, half or all of its width and height, so the same pixels are read at every hour and on `truoc`. Pools that something covers are named in the fourth argument and left out, with the reason in the report.

**The comparisons** are the design comment's: 18:00 against 15:00 at least +25 %, 17:00 against 15:00 at least +12 %. If the result depends on which area is measured, or misses, it is reported as it is. The rule does not change after the numbers are seen.

WSL's Python here has no PIL; `docs/anh/po-270/do_vung.py` reads grey pixels through `ffmpeg`:

```sh
cd $A
cp Logs/shot/270-den-1900.pools.txt docs/anh/po-270/pc/sau/
for side in truoc sau; do echo "== $side"; python3 -I docs/anh/po-270/do_vung.py docs/anh/po-270/pc/$side docs/anh/po-270/pc/sau/270-den-1900.pools.txt "814,1306;266,1306" ""; done
```

The third argument is the feet of boxes 3 and 4 (box 3 first), the fourth the pools to leave out, the fifth the boxes to drop from the deciding figure, each separated by `;`. The script prints the deciding figure and, beside it, the figure of all four boxes.

**Check on the head's 19:00 frame (26 Dec, before any number was read).** A pool is centred on its lantern's feet, and `270-den-1900.pools.txt` puts the two cluster pools' centres at (814, 1291) and (266, 1291): the feet are there, 15 above QA's estimate. So box 3 is (744, 1276, 884, 1306) and box 4 is (191, 1270, 341, 1295). Each cluster's red and purple mushrooms stand on the right end of its box at every hour (about x 855–905 and 305–357, y 1278–1313), so boxes 3 and 4 are dropped from the deciding figure, which rests on boxes 1 and 2; the four-box figure is reported beside it. The lantern's own stone base is part of the lamp, as on the old boxes, and does not count as a cover. In view with their whole box: the pools of the two lamp posts (`LanternPool#258`, `#259`) and of the two clusters; the third post's pool (`#261`) is cut by the left edge and left out. On each, what stands in it (post, planter, mushrooms, the picnic table's name plate over the top left of `#259`) stands there at every hour.

```sh
for side in truoc sau; do echo "== $side"; python3 -I docs/anh/po-270/do_vung.py docs/anh/po-270/pc/$side docs/anh/po-270/pc/sau/270-den-1900.pools.txt "814,1291;266,1291" "" "3;4"; done
```

| Criterion (comment on #270, 29 Nov) | Pass when |
|---|---|
| Daytime lamp level 0.10 | Core test `By_Day_Every_Lamp_Burns_Low_At_A_Tenth` passes |
| Pool at 18:00 vs 15:00 | `sau` decisive row `1800` ≥ +25.0 % |
| Pool at 17:00 vs 15:00 | `sau` decisive row `1700` ≥ +12.0 % |
| Lamp level 17:00 vs 07:00 ≥ 0.25 | Core test `At_Five_In_The_Evening_The_Lamps_Burn_At_Least_A_Quarter_Brighter_Than_At_Seven_In_The_Morning` passes |
| 12:00 grass `#508164` ± 10 %, pool faintly visible | median colour of (480–620, 1120–1220) in `sau/62-quang-ngay.png` and `sau/270-den-1200.png`; pool boxes at 12:00 above the grass beside them |

Write the numbers into `production/epics/do-hoa-va-giao-dien/story-270-den-theo-gio.md` and the PR. If a row fails, report it with its number: do not retune without design.

## 5. QA

Independent Opus QA takes its own shots into `docs/anh/qa/270/` and runs `visual-critic-gate`. The Art director line is design's. The builder does not grade its own shots.

## 6. Decisions (coordinator, 26 Dec)

The coordinator decided these on PR #271 under the owner's standing go-ahead for the garden's graphics; no design session was active, so this is the coordinator's decision, not an art director's signature.

- Measured area accepted: a box counts only where nothing covers the pool at any hour, which gives +28.1 % at 18:00 and +16.6 % at 17:00 against 15:00 (QA's own figure with all four boxes and only the mushrooms cut out: +26.3 % at 18:00). Beside it, the four boxes with the mushrooms left in give +24.0 % at 18:00, just under 25 %, because they partly measure mushrooms and not light.
- The two questions below stay as built; both can change later without touching saves.

The questions as they were raised:


- The pool grows in height as well as width (`Lamp.PaintPool` scales both by `Daylight.LampPoolScale`), while the 29 Nov comment names only the width.
- A rank 3 station's halo and its two small lanterns, the bunting and the firefly jar keep the same light at every hour; only the lanterns, their glows and their pools follow the lamp curve.
