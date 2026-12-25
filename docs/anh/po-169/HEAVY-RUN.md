# #169 / PR #266: heavy run, not yet run

Run only after Home has released the heavy slot. Everything below is PENDING until then. Written against `main` `c05e4d9c` (#288 merged). WSL git only, outside the Claude Code sandbox, on `D:` worktrees. The images already in this folder are from the old Mac head `37aeb1e`; they are not evidence for the adopted head.

## 0. Before starting

```sh
tools/unity-gate.sh status
```

Go on only if it prints no `HOLD:` line. Under `GENTLE:` only `tools/test.sh` and `tools/verify.sh --fast` start; the shots wait for `free`.

Traps from #288:
- `tools/test.sh` reads an unknown option (`--help`, a typo) as "run everything". Pass only a filter or `--changed`/`--fast`.
- `tools/verify.sh --fast` now takes about 2 h 20 min. A tool call stopped at its 2-hour limit leaves Unity running and holding the project (#291). Start every long run detached, with its log and exit code in files, as `detached` below does, and read the files later.

```sh
LOGS=/mnt/d/Projects/mrtg-wt/heavy-266
mkdir -p $LOGS
detached() { local name=$1 dir=$2; shift 2; setsid nohup bash -c 'cd "$1" && shift && export UNITY_GATE_MAX_WAIT=1800 && "$@"; echo $? > "'$LOGS'/'$name'.exit"' _ "$dir" "$@" > $LOGS/$name.log 2>&1 < /dev/null & }
```

`cat $LOGS/<name>.exit` (missing while it runs, then the exit code) and `tail $LOGS/<name>.log`. Run one Unity job at a time per worktree: Unity cannot open the same project twice.

## 1. Worktrees (same seed: the preview frames pin garden, view and hour in `PreviewShot`)

```sh
M=/mnt/d/Projects/moon-rabbit-tea-garden
git -C $M fetch origin
git -C $M worktree add --detach /mnt/d/Projects/mrtg-wt/adopt-266 origin/KaneNguyen03/issue-169-early-layout
git -C $M worktree add --detach /mnt/d/Projects/mrtg-wt/adopt-main origin/main
```

`adopt-main` is the before. #271 uses the same worktree; skip the second line if it exists and run `git -C /mnt/d/Projects/mrtg-wt/adopt-main checkout --detach origin/main` so it matches the merged `main`.

## 2. Tests and verify (PR head)

```sh
A=/mnt/d/Projects/mrtg-wt/adopt-266
detached core $A tools/ci/core-tests.sh
detached changed $A tools/test.sh --changed
detached layout $A tools/test.sh 'GardenDressingTests|EarlyGardenLayoutScreenTests|GardenLightScreenTests|GardenScreenTests|TextAndTouchSizeTests'
detached verify $A tools/verify.sh --fast
```

Start each after the one before has written its `.exit`.

- `EarlyGardenLayoutScreenTests` holds the numbers in the story: 45 % opening, locked band ≤ 360 and ≤ 1/4, cluster spacing, ≤ 100 past the edge, rim lanterns hidden only when cut, one pad size.
- `TextAndTouchSizeTests` (#288) is in the run because this PR moves the opening view and scales the station floors. Its pad-sign, plate and touch cases (`A_Tap_Anywhere_On_A_Pad_Sign_Or_Its_Plus_Opens_The_Rabbit_Picker`, `Garden_Pad_Labels_Keep_Clear_Of_Station_Plates`, `Every_Text_Reads_At_Least_The_Floor_Size`) must stay green. That includes the tea power card above the tab bar on phones taller than 16:9.

## 3. Shots, before and after

```sh
COMMON="115-phut-15-vi 115-phut-15-en 11-garden-en 21-ban-ngay 21-hoang-hon 146-ngay 146-chieu 146-dem 222b-n2340-vi-vuon 222b-n2400-vi-vuon"
detached shot-after $A tools/shot.sh early-garden $COMMON
detached shot-before /mnt/d/Projects/mrtg-wt/adopt-main tools/shot.sh 115-phut-15-vi 115-phut-15-en 11-garden-en 21-ban-ngay 21-hoang-hon 146-ngay 146-dem 222b-n2340-vi-vuon 222b-n2400-vi-vuon
```

`146-chieu` does not exist on `main`; it is new on this branch and on #271. Its before is `146-ngay`/`146-dem` on `main`, and its after on #271's head.

Then copy the pictures:

```sh
mkdir -p $A/docs/anh/po-169/pc/sau $A/docs/anh/po-169/pc/truoc
cp $A/Logs/shot/169-*.png $A/docs/anh/po-169/pc/sau/
for f in $COMMON; do cp $A/Logs/shot/$f.png $A/docs/anh/po-169/pc/sau/; done
for f in $COMMON; do [ -f /mnt/d/Projects/mrtg-wt/adopt-main/Logs/shot/$f.png ] && cp /mnt/d/Projects/mrtg-wt/adopt-main/Logs/shot/$f.png $A/docs/anh/po-169/pc/truoc/; done
```

| Hour | 2D | 2.5D |
|---|---|---|
| Day | `115-phut-15-vi/en`, `11-garden-en`, `21-ban-ngay` (13:00) | `146-ngay` (12:00) |
| Afternoon | `21-hoang-hon` (18:00) | `146-chieu` (17:00, new) |
| Tall phones (1080×2340, 1080×2400; #288 moved the tea power card above the tab bar there) | `169-cap-2/4/7-vi-n2340`, `169-cap-2/4/7-vi-n2400` (new, after only); `222b-n2340-vi-vuon`, `222b-n2400-vi-vuon` (#288's garden, before and after) | — |
| Night | `169-dem-cap-2/4/7-vi` (22:00, new, pinned); `169-cap-2..7-vi/en` (the shared screen's hour, 22:00 when the group opens its scene) | `146-dem` (22:00) |

- The `169-*` frames exist only on this branch: their preview needs `GardenDressing` and `OpeningSpot`, which `main` does not have. The before for these levels is the shared frames above, plus the old `*-truoc-sau.png` sheets as a reference.
- Fair before/after of the opening (`early-opening` group, `169-mo-cap-2/4/7-vi` and `-khay` with three goods in the tray): each frame opens the scene fresh, starts from the title and lets the new-game glide play, as a player sees it. `Assets/VuonTra/Editor/PreviewShot.EarlyOpening.cs` compiles on `main` too, so the before run copies it there for the run and removes it after:

```sh
M=/mnt/d/Projects/mrtg-wt/adopt-main
cp $A/Assets/VuonTra/Editor/PreviewShot.EarlyOpening.cs $A/Assets/VuonTra/Editor/PreviewShot.EarlyOpening.cs.meta $M/Assets/VuonTra/Editor/
sed -i '/new Group("first-session", RenderFirstSession)/a\            new Group("early-opening", RenderEarlyOpening) { Standalone = true },' $M/Assets/VuonTra/Editor/PreviewShot.Select.cs
grep "^early-opening" $A/tools/shot-names.txt >> $M/tools/shot-names.txt
detached opening-after $A tools/shot.sh early-opening
detached opening-before $M tools/shot.sh early-opening
git -C $M checkout -- Assets/VuonTra/Editor/PreviewShot.Select.cs tools/shot-names.txt && rm $M/Assets/VuonTra/Editor/PreviewShot.EarlyOpening.cs $M/Assets/VuonTra/Editor/PreviewShot.EarlyOpening.cs.meta
```

- With 2.5D on, the 2D street is hidden. The `146-*` frames check that the 2.5D island did not change. They do not test the 2.5D lantern cut reported on #169 on 29 Nov.

After each Unity run, in each worktree: `git status`, then `git checkout --` each file Unity rewrote that is not part of the change (list in CLAUDE.md).

## 4. QA

Independent Opus QA takes its own shots into `docs/anh/qa/169/` and runs `visual-critic-gate` on levels 2, 4 and 7 (vi/en and the night frames). It checks no empty area larger than a quarter of the screen, no object cut by the screen edge, pads within ± 10 %, and #288's pad signs, plates and tea power card unchanged. Design signs the Art director line in `docs/anh/po-169/VERDICT.md`.
