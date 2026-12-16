# #169 / PR #266: heavy run, not yet run

Run only after Home has released the heavy slot. Everything below is PENDING until then. WSL git only, outside the Claude Code sandbox, on `D:` worktrees. The images already in this folder are from the old Mac head `37aeb1e`; they are not evidence for the adopted head.

## 0. Before starting

```sh
tools/unity-gate.sh status
```

Go on only if it prints no `HOLD:` line. Under `GENTLE:` only `tools/test.sh` and `tools/verify.sh --fast` start; the shots wait for `free`.

## 1. Worktrees (same seed: the preview frames pin hour, garden and view in `PreviewShot`)

```sh
M=/mnt/d/Projects/moon-rabbit-tea-garden
git -C $M fetch origin
git -C $M worktree add --detach /mnt/d/Projects/mrtg-wt/adopt-266 origin/KaneNguyen03/issue-169-early-layout
git -C $M worktree add --detach /mnt/d/Projects/mrtg-wt/adopt-main origin/main
```

`adopt-main` is the before. #271 uses the same worktree; skip the second line if it exists.

## 2. Tests and verify (PR head)

```sh
cd /mnt/d/Projects/mrtg-wt/adopt-266
export UNITY_GATE_MAX_WAIT=1800
tools/ci/core-tests.sh
tools/test.sh --changed
tools/test.sh 'GardenDressingTests|EarlyGardenLayoutScreenTests|GardenLightScreenTests|GardenScreenTests'
tools/verify.sh --fast
```

`EarlyGardenLayoutScreenTests` holds the numbers in the story: 45 % opening, locked band ≤ 360 and ≤ 1/4, cluster spacing, ≤ 100 past the edge, rim lanterns hidden only when cut, one pad size.

## 3. Shots, before and after

```sh
export UNITY_GATE_MAX_WAIT=1800
COMMON="115-phut-15-vi 115-phut-15-en 11-garden-en 21-ban-ngay 21-hoang-hon 146-ngay 146-dem"

cd /mnt/d/Projects/mrtg-wt/adopt-266
tools/shot.sh early-garden $COMMON
mkdir -p docs/anh/po-169/pc/sau && cp Logs/shot/169-cap-*.png docs/anh/po-169/pc/sau/ && for f in $COMMON; do cp Logs/shot/$f.png docs/anh/po-169/pc/sau/; done

cd /mnt/d/Projects/mrtg-wt/adopt-main
tools/shot.sh $COMMON
mkdir -p /mnt/d/Projects/mrtg-wt/adopt-266/docs/anh/po-169/pc/truoc && for f in $COMMON; do cp Logs/shot/$f.png /mnt/d/Projects/mrtg-wt/adopt-266/docs/anh/po-169/pc/truoc/; done
```

| Hour | 2D | 2.5D |
|---|---|---|
| Day | `115-phut-15-vi/en`, `11-garden-en`, `21-ban-ngay`, `169-cap-2..7-vi/en` (early-garden, after only) | `146-ngay` |
| Afternoon | `21-hoang-hon` (18:00) | **no frame exists** |
| Night | **no early-garden frame exists** | `146-dem` |

Gaps to settle with the owner or QA before the run:
- The `169-cap-*` frames exist only on this branch: their preview needs `GardenDressing` and `OpeningSpot`, which `main` does not have. The before for these levels is the shared frames above, plus the old `*-truoc-sau.png` sheets as a reference.
- No 2.5D afternoon frame and no 2D night frame of the early garden exist. Adding them is an Editor change (`RenderStandsShots`, `RenderEarlyGarden`).
- With 2.5D on, the 2D street is hidden; `146-ngay`/`146-dem` check that the 2.5D island did not change. They do not test the 2.5D lantern cut reported on #169 on 29 Nov.

After each Unity run, in each worktree: `git status`, then `git checkout --` each file Unity rewrote that is not part of the change (list in CLAUDE.md).

## 4. QA

Independent Opus QA takes its own shots into `docs/anh/qa/169/` and runs `visual-critic-gate` on levels 2, 4 and 7 (vi/en), checking no empty area larger than a quarter of the screen, no object cut by the screen edge, and pads within ± 10 %. Design signs the Art director line in `docs/anh/po-169/VERDICT.md`.
