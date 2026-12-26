# visual-critic-gate, round 3 (QA FAIL at ddeb9c0a), frames at a063e720

Self-graded by the builder. This is not an independent grade: the PR stays a draft until a separate QA grades its own frames.

The frames come from `tools/shot.sh sizes-222 round-two-large-text 68-hop-thu`. That is 168 frames: 3 canvases (1080×1920, 1536×2048, 1200×1920) × vi/en × Large Text off/on, covering garden, station card, 4 tabs, gift card, shop, pause, first week, month pass, mail and income.
"Before" is the merge base 4ec210fe, rendered with the same group. The sheets are in this folder (14 chosen ones) and in `Logs/sheets-288/` (all 156).
Web: Edge 158 headless on the WebGL build of e1133ce3, at DPR 2 and 3, in WebGPU and in the WebGL 2 fallback.

```
VERDICT: APPROVED
1. pass - no text runs under a neighbour: mail letters sit on their own plates, the first-week subtitle is clear of Close, the Quests "18" badge is one line inside its disc
2. pass - rows align on their pitch at every canvas; the pause rows end in the middle of a row, beside a scrollbar
3. pass - palette and outlines unchanged from the base
4. pass - no halos or fringes in the 200% crops
5. pass - no effects baked into sprites
6. pass - larger text stays in proportion with the art; the shop tiles and income rows grew to hold it
7. pass - in Large Text en and vi: first-week rewards, counters and subtitle whole; month-pass amounts whole; shop item names on 1–3 lines; the daily gift line whole; the income total visible; all 9 settings reachable, with a visible scroll cue
```

QA findings 1–5 at ddeb9c0a, and where each is now:
1. Large Text en first week: `truoc-sau-*-large-tuan-dau.png`, `cat-200-tuan-dau.png`.
2. Month pass amounts: `truoc-sau-*-large-ve-thang.png`.
3. Quests badge "17"/"18": `cat-200-badge.png`.
4. Pause fold: `truoc-sau-*-tam-dung.png`, `web-edge-*-pause.png`.
5. Shop names and mail overlap: `truoc-sau-phone-vi-tiem.png`, `truoc-sau-4x3-en-large-tiem.png`, `cat-200-ten-mu.png`, `truoc-sau-*-hop-thu.png`.

Minor, not fixed in this round:
- Station level badge "3" overlaps the top-left of the "Mây" pill in the garden (QA minor 7).
- The shop visitor card has an empty red tag; it is the same on the base.
- The claimed daily-gift line wraps before its "·" in Large Text en.
