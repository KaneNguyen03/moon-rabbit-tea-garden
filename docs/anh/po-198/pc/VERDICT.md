# #198 on the PC, after main was merged in (30 Nov 2026)

Frames from `tools/shot.sh` on the PC through the gate: `truoc` is `main` at `07d9e7e2`, `sau` is this branch at `8728f52b`.

- `truoc-sau-mua.png`: daytime and night rain, 2D (`62-mua-ngay`, `62-mua-dem`) and 2.5D (`146-mua-ngay`, `146-mua-dem`)
- `truoc-sau-quang.png`: clear night and day, 2D (`2-garden`, `21-ban-ngay`) and 2.5D (`146-ngay`, `146-dem`); these should not change
- `crop-200.png`: the grass under daytime rain at 200 %

## Colour samples

Grass is the median of x 480–620, y 1120–1220 in 2D, and x 60–600, y 1380–1500 on the 2.5D lawn. S is the share of `#3D8369`'s saturation.

| Frame | main | this branch | Against clear day at the same hour |
|---|---|---|---|
| 2D clear day 10:30 (`62-quang-ngay`) | not shot: `main` has no `62-quang-ngay`, which this PR adds | `#869A7B` (S 38 %) | reference. This PR leaves the clear-day wash alone, as the clear-day frame `21-ban-ngay` shows: `#86967A` on both |
| 2D daytime rain 10:30 (`62-mua-ngay`) | `#80947E` (S 28 %) | `#809578` (S 36 %) | S −26.2 % → −3.3 % |
| 2D night rain 22:00 (`62-mua-dem`) | `#3B7463` | `#3B7463` | unchanged |
| 2D clear night (`2-garden`), clear 13:00 (`21-ban-ngay`) | `#537C63`, `#86967A` | identical | unchanged |
| 2.5D clear day 12:00 (`146-ngay`) | `#849B7D` | `#849B7D` | reference |
| 2.5D daytime rain (`146-mua-ngay`) | `#7E9581` (S 29 %) | `#7E967A` (S 35 %) | S −20 % → −3.6 % |
| 2.5D night, night rain (`146-dem`, `146-mua-dem`) | `#3C8167`, `#387666` | identical | unchanged |

Estimated batches on the 2.5D frames: 41 before and after.

## visual-critic-gate

```
VERDICT: APPROVED
1. pass - no sprite, part or seam changes; only the colour and alpha of the rain wash
2. pass - every element sits where it did on main in all eight frames
3. pass - daytime rain keeps the clear day's grass within 3.3 % saturation (2D) and 3.6 % (2.5D), shifted toward grass instead of grey-blue; night rain identical; no black. The milky cast left on the clear day is the daylight wash, story-212 (#262), not the rain
4. pass - no halo or fringe; the wash is a flat full-screen layer
5. pass - nothing baked; rain streaks are the existing layer
6. pass - sizes and contact shadows unchanged
7. pass - HUD identical to main
```

Graded by the builder; QA grades its own shots in `docs/anh/qa/198/`.
