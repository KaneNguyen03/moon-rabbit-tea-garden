# visual-critic-gate, #169, PR #303 @ e37c84cb

Independent review, 26 Dec 2026. I did not build #303. I ran no Unity, browser or GPU work: this grades the builder's full-size frames, their logs and the code. The game code is de83e51d; nothing under `Assets`, `tools`, `ProjectSettings` or `Packages` changes after it.

```
VERDICT: APPROVED
1. pass - clusters, pads and rabbits join as before; nothing is cut or split by the lower view
2. pass - at 1080x1920 the locked strip is 360 at levels 1 to 5 and 327.7 at levels 6 and 7, within the 360 limit
3. pass - no art or colour changed
4. pass - no new halo; the shop stall's pale rim is older art
5. pass - no effect is painted into a sprite
6. pass - sizes and grounding are unchanged; levels 6 and 7 do not move
7. pass - at 1080x1920 the whole stall and its "!" badge are clear of the top cards, in Vietnamese, English and Large text
```

**Before merging:** the joint `tools/verify.sh --fast` must be green. `GardenScreenTests`, `TextAndTouchSizeTests` and `AllocationTests` have no recorded run on this code.

![Level 1 before and after](vong-2-truoc-sau.jpg)

## Measurements at 1080x1920, empty tray

| Levels | Stations' middle | Locked strip (limit 360) | Stall showing | Badge below the card |
|---|---|---|---|---|
| 1 to 5, before | 45 % | 469.3 | 79.9 of 174.3 | covered |
| 1 to 5, #303 | 50.7 % | 360.0 | 174.3 of 174.3 | 5.5 clear |
| 6 and 7, #303 | 45.0 % | 327.7 | 174.3 of 174.3 | 37.8 clear |

These come from the builder's Unity logs. I read levels 3 to 7 in `meas-303.xml`; levels 1 and 2 are from the README in `docs/anh/po-169/mo-dau-303/`. The "before" row is level 1 in `m303main.xml`. The frames agree with them.

The bottom of the garden now reads as a margin, not as unused space. The badge's 5.5 gap is small but visible at 200 %:

![Stall at 200 %](vong-2-cat-200.jpg)

## What is left

![What is left](vong-2-con-lai.jpg)

| What | Blocks? | Why |
|---|---|---|
| **4:3:** the stall is still behind the top cards and the moon tank's top is cut | No | Main is worse, the player can pan to it, and the story measures at 1080x1920. Needs a follow-up issue. By calculation, the strip there is also over a quarter of the play area (360 against about 329). |
| **First screen:** the tutorial bar covers most of the stall | No | The bar is temporary and can be skipped, #303 does not move it, and none of its six steps uses the stall. The roof and badge still show. |
| **1080x2400 with goods, levels 1 to 5** (not in the builder's list): the tea power card now covers most of the left cluster's mushrooms and reaches the lantern's foot | No | Only decoration is covered. Level 7 already has more of it covered and does not move. It is clear with an empty tray. It can go in the same follow-up issue. |

The follow-up issue should cover screens that are not 9:16: at 4:3 the top is crowded, and at 1080x2400 the docked card sits on the cluster.

## Code and tests
- The three blocking findings from my review of e662b119 are fixed. The opening view uses the drawn bar's top (`TabBarTop()`), the test ignores a hidden tab disc, and the stall test leaves the title screen and checks against the real top cards.
- On main's game code the two new checks fail for the right reasons: a strip of 469.3, and a stall covered by the tea power card.
- The recorded test list on de83e51d has 529 tests: 507 passed, 0 failed, 22 skipped. CI is green on e37c84cb.

## Frames
- **After:** 59 frames in `sizes222-tools/shots-303-after`. The log says "shot: ok (59 frames)", and the checkout was at de83e51d.
- **Not the after frames:** `sizes-222/Logs/shot`, the folder named in the brief, holds five "before" frames.
- **Viewed one by one (11):** levels 1, 2, 4 and 7 at 1080x1920, between them covering an empty tray, goods, night, English and Large text; level 4 at 1080x2400 with goods and at 4:3; the first screen; and minute 15.
- **Viewed in reduced sheets:** levels 1, 2 and 7 at 1080x2400, levels 3, 5 and 6, levels 4 and 7 at night, 2.5D in the afternoon and at night, and four later-session frames.
- **Compared by pixel:** level 7 is the same before and after, and 2.5D is the same as at 98737128 (largest difference 1 of 255).

## Not checked
- The rest of the 59 frames, which I did not open.
- A real phone, and the web build of this code.

## Seen, but older than #303
- The rabbits' small tools are flat white shapes with no outline.
- At level 7 the outer stations are cut by the screen's sides.
- In English the three-line "Needs garden level 6" sign covers the top of a lamp.
- In later-session frames an orange "new" dot covers the stall's "!" badge.
