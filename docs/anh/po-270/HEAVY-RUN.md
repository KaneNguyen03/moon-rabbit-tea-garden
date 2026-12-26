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
detached lamps $A tools/test.sh 'DaylightTests|GardenLightScreenTests|RainScreenTests|WeatherTests|FirefliesTests|SeasonSoundTests|StationSoundTests|GardenScreenTests|GardenTouchTests|EarlyGardenLayoutScreenTests|GardenDressingTests|LayoutModeTests|MapViewScreenTests|LuckyLanternTests|Garden25D'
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

Start each after the one before has written its `.exit`. `tools/ci/core-tests.sh` runs in CI on every push; run it here only if CI is red. `TextAndTouchSizeTests` (#288) is in the run because this PR changes the light behind world text: lamp glows and pools sit under station plates, pad signs and the forest sign. Its floor-size, plate and cover cases (`Every_Text_Reads_At_Least_The_Floor_Size`, `Garden_Pad_Labels_Keep_Clear_Of_Station_Plates`, `No_Text_Is_Covered_By_A_Chip_Button_Or_Badge_Or_Leaves_Its_Plate`) must stay green. It has no contrast case; QA judges text on lamplight in the shots.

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

The boxes are the four pools measured on 29 Nov on the Mac. #288 moved HUD pieces, and the view may have moved since. Before using the boxes, open `pc/sau/270-den-1900.png` and check that each box sits on a pool. If not, pick the boxes again on that frame, use the same boxes for `truoc` and `sau`, and write them here.

WSL's Python here has no PIL, so the measure reads grey pixels through `ffmpeg`:

```sh
cd $A
for side in truoc sau; do echo "== $side"; python3 -I - docs/anh/po-270/pc/$side <<'PY'
import subprocess, sys
from pathlib import Path
folder = Path(sys.argv[1])
boxes = [(340, 860, 440, 900), (100, 1020, 190, 1060), (570, 1440, 710, 1470), (150, 1500, 300, 1525)]
def pool(hour):
    raw = subprocess.run(["ffmpeg", "-loglevel", "error", "-i", str(folder / f"270-den-{hour}.png"), "-vf", "scale=1080:1920", "-f", "rawvideo", "-pix_fmt", "gray", "-"], check=True, capture_output=True).stdout
    means = [sum(sum(raw[y * 1080 + x0:y * 1080 + x1]) for y in range(y0, y1)) / ((x1 - x0) * (y1 - y0)) for x0, y0, x1, y1 in boxes]
    return sum(means) / len(means)
base = pool("1500")
for hour in ("1200", "1500", "1700", "1730", "1800", "1900", "0530", "0600", "0700"):
    print(hour, round(pool(hour), 1), f"{(pool(hour) / base - 1) * 100:+.1f}%")
PY
done
```

| Criterion (comment on #270, 29 Nov) | Pass when |
|---|---|
| Daytime lamp level 0.10 | Core test `By_Day_Every_Lamp_Burns_Low_At_A_Tenth` passes |
| Pool at 18:00 vs 15:00 | `sau` row `1800` ≥ +25.0 % |
| Pool at 17:00 vs 15:00 | `sau` row `1700` ≥ +12.0 % |
| Lamp level 17:00 vs 07:00 ≥ 0.25 | Core test `At_Five_In_The_Evening_The_Lamps_Burn_At_Least_A_Quarter_Brighter_Than_At_Seven_In_The_Morning` passes |
| 12:00 grass `#508164` ± 10 %, pool faintly visible | median colour of (480–620, 1120–1220) in `sau/62-quang-ngay.png` and `sau/270-den-1200.png`; pool boxes at 12:00 above the grass beside them |

Write the numbers into `production/epics/do-hoa-va-giao-dien/story-270-den-theo-gio.md` and the PR. If a row fails, report it with its number: do not retune without design.

## 5. QA

Independent Opus QA takes its own shots into `docs/anh/qa/270/` and runs `visual-critic-gate`. The Art director line is design's. The builder does not grade its own shots.
