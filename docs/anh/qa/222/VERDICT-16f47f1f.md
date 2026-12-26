# visual-critic-gate, #222, PR #294 @ 16f47f1f

Copied from QA's review on PR #294 (https://github.com/KaneNguyen03/moon-rabbit-tea-garden/pull/294#pullrequestreview-6510057013), submitted 25 Dec 2026. PR #294 merged into main as 8ca25c54.

**PR #294: Verdict: APPROVED (PASS).** Nothing blocks the merge.
**#222 visual gate: APPROVED** on frames I rendered myself on this head. The live web still needs a look at DPR 2 and 3 after republishing; my live shots are from main c05e4d9c.

### The three blockers from my light review
| Finding | On 16f47f1f | On main c05e4d9c |
|---|---|---|
| A locked sign loses its amount | Fixed. "Còn thiếu / 184K" shows whole at 1080x1920, 1080x2400 and 4:3, and every amount I tried from 5 to 12.3M is drawn in full | Has it: the PR's sign test fails 10 of 10 there |
| Rename pencil on the rabbit's ear | Fixed. It sits in the portrait's lower-left corner, off the rabbit | Not there. Main has the older fault, where rename and close share touch area |
| Profile scroll cue over the close button | Fixed. It starts below the circle | Not there |

The gate's faults A to F are fixed: the PR's gate tests pass 7 of 7 here and fail 7 of 7 with main's game code. Redeem lines up under Copy, and both Large lines of "Đèn may mắn" fit in the card.

### The coordinator's three points
1. **Sign amount:** fixed, as above. The plate grows downwards and upwards and covers no neighbouring sign in the frames.
2. **Pencil:** the face is still 64 units, but its touch area is 126 and no longer meets close.
3. **Docked tea power card at 1080x2400:** the player is not stuck. The card covers "Xây · 2,40M" in the first view, and panning brings the sign well clear of it (`222g-2400-vi-large-vuon-bien`, moved within the player's own pan limits). My pan test also passes at three tall sizes, but its garden has three stations, so the frame is the proof for this sign. Main docks the card the same way.

Changing `The_Hud_Purse_And_Energy_Are_Separated` was right. The middle spot it allowed no longer exists, and the new check is stricter.

### My Unity runs
| Run | Result | Exit |
|---|---|---|
| Full `GardenScreenTests` and `AllocationTests`, 16f47f1f | 281 of 281 passed | 0 |
| New tests, tea power card, part of the fit and cover sweeps, my two probes, 16f47f1f | 57 of 63 passed; all 54 PR tests passed | 1 |
| New tests and my probes with main's game code | 18 of 59 passed; the failures are the faults this PR fixes, plus the probe error below | 1 (expected) |
| `tools/shot.sh gate-222`, 16f47f1f | 793 frames | 0 |

The six failures on this head come from my own sign probe, not the game. It also read the "Cấp 1" label of an open station, which is fully transparent while the plate is only a progress bar. No locked sign was cut in any of the six cases.

**The builder's runs** cover the final head. The last game code commit is 78ed427c, and 16f47f1f adds only two pictures. The sweeps, closes and rabbit list ran on 78ed427c. The sign and gift code groups ran earlier, but the code they test has not changed since. I reran the sign, close, rename, gate and tea power tests on 16f47f1f. I did not rerun `GiftCodeScreenTests` or `AccessibilityTests`.

### Visual gate
VERDICT: APPROVED
1. pass - pencil, cue, signs and close buttons no longer overlap anything they should not
2. pass - sign words are centred in their plates; Redeem and Copy share a right edge
3. pass - colours match the rest of the game
4. pass - no halos on the changed parts at 200 %
5. pass - this PR bakes in no effects; the painted glints and steam are older art
6. pass - signs and stations stay grounded and in scale
7. pass - no cut text in the frames I viewed; touch areas are 126 units and kept apart

I viewed frames mostly in Large, in vi and some in en: garden, rabbit sheet and profile at 1080x1920, 1080x2400 and 4:3; the four tabs, gift card, shop, pause and first week at 1080x1920. I did not open all 793.

### Follow-ups, none block
- "Build · 2.40M" in Large breaks after the dot and leaves "Build ·" on its own line. New in this PR, cosmetic.
- The star under the rabbit's portrait sits on a square patch that cuts across its feet. Main has the same star code.
- The first view at 1080x2400 opens with a build sign under the docked card. Main has it.
- `cameraDown` and `HudCompactRowY` only matter on canvases under about 811 wide, which no supported screen reaches.

### Not checked
Real phones, and a web build of this head.
