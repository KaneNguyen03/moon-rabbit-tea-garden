# #270 / PR #271: heavy run, not yet run

Run only after Home has released the heavy slot. Everything below is PENDING until then. WSL git only, outside the Claude Code sandbox, on `D:` worktrees.

## 0. Before starting

```sh
tools/unity-gate.sh status
```

Go on only if it prints no `HOLD:` line. Under `GENTLE:` only `tools/test.sh` and `tools/verify.sh --fast` start; the shots wait for `free`.

## 1. Worktrees (same seed: the preview frames pin hour, garden and view in `PreviewShot`)

```sh
M=/mnt/d/Projects/moon-rabbit-tea-garden
git -C $M fetch origin
HEAD271=$(git -C $M rev-parse origin/KaneNguyen03/issue-270-lamps)
git -C $M worktree add --detach /mnt/d/Projects/mrtg-wt/adopt-271 $HEAD271
git -C $M worktree add --detach /mnt/d/Projects/mrtg-wt/adopt-271-old $HEAD271
git -C /mnt/d/Projects/mrtg-wt/adopt-271-old checkout 76bd512a -- Assets/VuonTra/Core/Daylight.cs Assets/VuonTra/Game/UI/GardenScreen.cs Assets/Tests/EditMode/DaylightTests.cs Assets/Tests/EditMode/GardenLightScreenTests.cs
git -C $M worktree add --detach /mnt/d/Projects/mrtg-wt/adopt-main origin/main
```

- `adopt-271`: the PR head, with the new values (day 0.10, rise 16:00 to 17:30, pool × (0.85 + 0.25 × level)).
- `adopt-271-old`: the same tree with the four retune files from `76bd512a` (main merged, before the retune: 0.25, rise to 18:30, fixed pool). This is the before for the lamp frames, which do not exist on `main`.
- `adopt-main`: `main`, the before for the frames shared with `main`. #266 can reuse it.

## 2. Tests and verify (PR head)

```sh
cd /mnt/d/Projects/mrtg-wt/adopt-271
export UNITY_GATE_MAX_WAIT=1800
tools/ci/core-tests.sh
tools/test.sh --changed
tools/test.sh 'DaylightTests|GardenLightScreenTests|RainScreenTests|GardenScreenTests'
tools/verify.sh --fast
```

## 3. Shots, before and after

```sh
export UNITY_GATE_MAX_WAIT=1800
cd /mnt/d/Projects/mrtg-wt/adopt-271
tools/shot.sh '270-den-*' 21-ban-ngay 21-hoang-hon 62-quang-ngay 146-ngay 146-dem
mkdir -p docs/anh/po-270/pc/sau && cp Logs/shot/{270-den-*,21-ban-ngay,21-hoang-hon,62-quang-ngay,146-ngay,146-dem}.png docs/anh/po-270/pc/sau/

cd /mnt/d/Projects/mrtg-wt/adopt-271-old
tools/shot.sh '270-den-*'
mkdir -p /mnt/d/Projects/mrtg-wt/adopt-271/docs/anh/po-270/pc/truoc && cp Logs/shot/270-den-*.png /mnt/d/Projects/mrtg-wt/adopt-271/docs/anh/po-270/pc/truoc/

cd /mnt/d/Projects/mrtg-wt/adopt-main
tools/shot.sh 21-ban-ngay 21-hoang-hon 62-quang-ngay 146-ngay 146-dem
mkdir -p /mnt/d/Projects/mrtg-wt/adopt-271/docs/anh/po-270/pc/main && cp Logs/shot/{21-ban-ngay,21-hoang-hon,62-quang-ngay,146-ngay,146-dem}.png /mnt/d/Projects/mrtg-wt/adopt-271/docs/anh/po-270/pc/main/
```

| Hour | 2D | 2.5D |
|---|---|---|
| Day | `270-den-1200`, `270-den-1500`, `21-ban-ngay`, `62-quang-ngay` | `146-ngay` |
| Afternoon | `270-den-1700`, `270-den-1730`, `270-den-1800`, `21-hoang-hon` (18:00) | **no frame exists** |
| Night | `270-den-1900` | `146-dem` |
| Dawn | `270-den-0530`, `270-den-0600`, `270-den-0700` | — |

No 2.5D afternoon frame exists (`stands-25d` has `146-ngay`, `146-dem`, `146-mua-*`). One needs an Editor change (a new frame at 17:00 in `RenderStandsShots`), which the owner or QA decides before the run. The lamp change is 2D only, so the 2.5D frames check for regressions; they do not measure the criterion.

After each Unity run, in each worktree: `git status`, then `git checkout --` each file Unity rewrote that is not part of the change (list in CLAUDE.md).

## 4. Measurement (the 29 Nov criteria)

The boxes are the four pools measured on 29 Nov. Before using them, open `pc/sau/270-den-1900.png` and check that each box sits on a pool. If the view has moved, pick the boxes again on that frame and write the new ones here.

```sh
cd /mnt/d/Projects/mrtg-wt/adopt-271
for side in truoc sau; do echo "== $side"; python3 -I - docs/anh/po-270/pc/$side <<'PY'
import sys
from pathlib import Path
from PIL import Image
folder = Path(sys.argv[1])
boxes = [(340, 860, 440, 900), (100, 1020, 190, 1060), (570, 1440, 710, 1470), (150, 1500, 300, 1525)]
def pool(hour):
    im = Image.open(folder / f"270-den-{hour}.png").convert("L")
    return sum(sum(im.crop(b).getdata()) / ((b[2] - b[0]) * (b[3] - b[1])) for b in boxes) / len(boxes)
base = pool("1500")
for hour in ("1200", "1500", "1700", "1730", "1800", "1900", "0530", "0600", "0700"):
    print(hour, round(pool(hour), 1), f"{(pool(hour) / base - 1) * 100:+.1f}%")
PY
done
```

| Criterion (comment on #270, 29 Nov) | Pass when |
|---|---|
| Pool at 18:00 vs 15:00 | `sau` row `1800` ≥ +25.0 % |
| Pool at 17:00 vs 15:00 | `sau` row `1700` ≥ +12.0 % |
| Lamp level 17:00 vs 07:00 ≥ 0.25 | Core test `At_Five_In_The_Evening_The_Lamps_Burn_At_Least_A_Quarter_Brighter_Than_At_Seven_In_The_Morning` passes |
| 12:00 grass `#508164` ± 10 %, pool faintly visible | median colour of (480–620, 1120–1220) in `sau/62-quang-ngay.png` and `sau/270-den-1200.png`; pool box at 12:00 above the grass beside it |

Write the numbers into `production/epics/do-hoa-va-giao-dien/story-270-den-theo-gio.md` and the PR. If a row fails, report it with its number: do not retune without design.

## 5. QA

Independent Opus QA takes its own shots into `docs/anh/qa/270/` and runs `visual-critic-gate`. The Art director line is design's. The builder does not grade its own shots.
