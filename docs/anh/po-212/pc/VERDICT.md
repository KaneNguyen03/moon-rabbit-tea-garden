# #212 on the PC, after main and #198 were merged in (30 Nov 2026)

Frames from `tools/shot.sh` on the PC through the gate: `truoc` is #261's branch at `8728f52b` (main plus #198, so the old daylight wash), `sau` is this branch at `3ba77d25`.

- `truoc-sau-ngay.png`: clear day and daytime rain, 2D (`62-quang-ngay`, `62-mua-ngay`) and 2.5D (`146-ngay`, `146-mua-ngay`)
- `truoc-sau-dem.png`: clear night and night rain, 2D (`2-garden`, `62-mua-dem`) and 2.5D (`146-dem`, `146-mua-dem`); these should not change
- `sau-gio.png`: the hours on this branch: 06:00, 06:59, 10:30, 17:00, 18:00, the main group's 18:00, night, daytime rain
- `crop-200.png`: the clear-day grass at 200 %, 2D and 2.5D

## Colour samples

Grass is the median of x 480–620, y 1120–1220 in 2D, and x 60–600, y 1380–1500 on the 2.5D lawn. S is the share of `#3D8369`'s saturation; V is brightness against `#3D8369` (51.4 %).

| Frame | Before | After | Criterion |
|---|---|---|---|
| 2D clear day 10:30 | `#869A7B` (S 38 %) | `#508264` (S 72 %, V −0.8 %) | S ≥ 70 %, V −2…+20 %: pass |
| 2D 17:00 | — | `#5B8163` (S 55 %, hue −11.4° toward orange) | S ≥ 50 %, ≥ 6° toward orange: pass |
| 2D 06:59 | — | `#568474` (S 65 %, hue +15.1° toward blue) | S ≥ 50 %, visible shift: pass |
| 2D 18:00, 06:00 | — | `#508063` (S 70 %), `#4B826C` (S 79 %) | S ≥ 50 %: pass |
| 2D daytime rain 10:30 | `#809578` | `#4D7E63`, S +1.1 % against clear | within ±15 %: pass |
| 2D night rain, clear night | `#3B7463`, `#537C63` | identical | unchanged |
| 2.5D clear day 12:00 | `#849B7D` (S 36 %) | `#4D8467` (S 78 %) | toward the bible's open grass `#3D8369` |
| 2.5D daytime rain | `#7E967A` | `#4B8066`, S −0.6 % against clear | within ±15 % |
| 2.5D night, night rain | `#3C8167`, `#387666` | identical | unchanged |
| 2.5D sky above the trees, 12:00 | `#6E7970` | `#4A525B` (night `#42525B`) | see item 3 below |

Estimated batches on the 2.5D frames: 41 before and after.

## visual-critic-gate

```
VERDICT: REJECTED
1. pass - no sprite, part or seam changes
2. pass - every element sits where it did before, at every hour
3. fail - 2D: the grass meets every number above and the milky cast is gone. 2.5D: the lawn is green, but the sky above the island is now almost the night sky by day (#4A525B against #42525B), so day and night no longer differ by sky colour (design/art/art-bible.md:37). The old milky wash used to hide this: the 2.5D camera clears to Palette.Night at every hour
4. pass - no halo or fringe
5. pass - nothing baked
6. pass - sizes and contact shadows unchanged
7. pass - HUD identical
```

Item 3's 2.5D sky is deferred, not fixed. The coordinator chose to ship #212 for the 2D garden and moved the hourly sky over the 2.5D island to #148 ("trời phía trên đảo"). The 2.5D island is off by default (`Features.Garden25DByDefault = false`), and #276 turns it on only after #147–#149. The earlier gate's item 3(e), hours reading apart, stays with #270 (the art director's line in `../VERDICT.md`).

Graded by the builder; QA grades its own shots in `docs/anh/qa/212/`.
