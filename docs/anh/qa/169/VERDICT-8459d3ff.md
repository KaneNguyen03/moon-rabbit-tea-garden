# visual-critic-gate, #169, PR #266 merged as main 8459d3ff

> **Corrected in round 2.** Two numbers below are wrong; the verdict does not change.
> - The drawn tab bar ends at 186, not 196, so the empty-tray strip at levels 2 to 5 is **469**, not 459. The other empty-tray strips in the table are also about 10 too small.
> - The view has to drop about **109**, not 99. At 99 the strip would still be about 370 and the stall's "!" badge would touch the tea power card.

Independent review, 26 Dec 2026. I neither built nor reviewed #266. I ran no Unity, browser or GPU work: this grades existing frames and reads the code.

```
VERDICT: REJECTED
1. pass - lanterns, planters, mushrooms, pads and rabbits join cleanly; no cluster touches a station, sign or the tray
2. fail - the opening view sits about 100 units too high at levels 2 to 5: with an empty tray the locked strip is 459, over both limits (360 and 391)
3. pass - the parts #266 placed match the garden's palette and outlines
4. pass - no halo on the clusters or pads at 200 %; at 400 % a faint light pixel rim shows on the older lantern art
5. pass - #266 paints no effect into a sprite; the light pools are separate images
6. pass - the four pads are about 232 to 248 wide, within 10 %; clusters are in scale and grounded
7. fail - at levels 2 to 5 the shop stall's roof and "!" badge are under the top cards, and only about 77 units of the stall can be tapped (the floor is 126)
```

Both failures have the same cause and the same fix: open the view about 100 units lower at levels 2 to 5. Level 7 passes in every frame I viewed.

![Locked strip](dai-dat-khoa.jpg)

Solid lines mark the measured strip, and the dashed line is where it would start at 360.

## The locked strip

| Level | Tray | Before #266 (8ca25c54) | #266 (d1512c5a) | Limits: 360 and a quarter of the play area |
|---|---|---|---|---|
| 2 and 4 | empty | 408 | **459** | 360 and 391: fails both |
| 2 and 4 | with goods | 274 | 325 | 360 and 357.5: passes |
| 7 | empty | 408 | 318 | 360 and 391: passes |
| 7 | with goods | 274 | 184 | 360 and 357.5: passes |

These are QA's measurements from `qa266.tsv`; the lines drawn from them match the frames. Levels 3 and 5 were not measured, but have the same land as level 4 and look the same in the 20bf357b sheet.

### Why the test is green
The test subtracts a tray that is not on screen.

- `EarlyGardenLayoutScreenTests.cs:92` sets `TrayTop` to the tray's position plus its height, 196 + 134 = 330, and never asks whether the tray is shown.
- `BuildAt` puts no goods in the tray and never leaves the title screen, so `TrayWanted` (`GardenScreen.cs:4474`) is false and the tray is hidden.
- The test therefore gets 655 - 330 = 325 and passes. The player sees down to the tab bar at 196: 655 - 196 = 459.
- It also compares with the wrong quarter, 357.5 instead of 391.

The test really checks "tray with goods". The empty tray, which is how every new game starts, is not covered.

### Does it look empty to a player?
**Yes, at levels 2 to 5 with an empty tray.** Below the mushrooms, about 360 units of plain dark grass cross the full width, 19 % of the screen, with one small rock, part of a dashed ring and a few cut edge pieces. It reads as unused space, not as land to open, because nothing there says it is locked.

- The lanterns make a good lower edge for the lawn, but they stand above the bare part and do not fill it.
- Before #266 two lone lanterns stood inside the strip and broke it up. #266 rightly gathered them into clusters, but also made the strip 51 taller, so this part looks barer than before (`cap-2-truoc-sau.jpg`).
- It stays under the story's other limit: no single empty area is over a quarter of the screen.
- With goods in the tray, or at level 7, it looks fine.

**It matters most at level 1.** `OnShellChanged` uses the opening view only when the save has no stored view: a new game, some old saves, and after a new moon. A new game starts with the same four plots as level 2, so it opens on this same frame. The live web pictures of 8459d3ff show the strip at level 1. After that the game returns to wherever the player last looked.

![Level 2 before and after](cap-2-truoc-sau.jpg)

### Smallest sensible fix
1. **Game code, one rule in `OpeningSpotAt`:** keep 45 %, but lower the view just enough that the strip above the tab bar is at most 360. By calculation:
   - Levels 2 to 5 move down 99 units and the stations' middle goes from 45 % to about 50 %. Levels 6 and 7 do not move.
   - The strip becomes 360 with an empty tray and 226 with goods. The clusters end about 126 above the tray, and the move is inside the view limits.
   - The shop stall and its badge come out from under the top cards, though only just, so check that in a frame.
   - Do not make the rule depend on the tray, or the opening view would differ with its contents.
2. **Test:** measure from the tray only when it is shown, otherwise from the tab bar, and run both cases. Expect 45 % only where the strip allows it.
3. **Story:** the 45 % line needs design's or the owner's yes to become "45 %, or lower where the strip would pass 360". **At the default zoom, 45 % and 360 cannot both hold at levels 2 to 5 with an empty tray.**

The tall frames suggest about 50 % looks right: at 1080x2400 the stations' middle is already at about 51 %.

I would not raise the limit to 459, because that keeps the bare strip and the covered stall. More props in the locked land would go against design's rule that clusters reach at most 100 past the lawn.

![Crops](cat-200-400.png)

## The shop stall
On 8ca25c54 about 129 units of the stall showed below the top cards at levels 2 and 4; now it is about 77. The "!" badge was already covered there before #266. At level 7 and at 1080x2400 the stall and badge are whole.

## Frames and their commits

| Frames | Commit | Size viewed |
|---|---|---|
| QA's openings, levels 2, 4 and 7 empty, level 4 with goods; 2.5D level 4 (`qa-266-tools/out-d1512c5a`) | d1512c5a | full size |
| The same empty-tray openings before #266 (`out-8ca25c54`) | 8ca25c54 | two thirds |
| `169-gop-main-vi`, `-mo`, `-dem`, `-tall` | 20bf357b | sheets only, 360 px a frame; no full-size copies found |
| Level 2 night, level 7 English, level 4 at 1080x2400 (`heavy-266/sau3`) | c7f458d2 | full size |
| Live web, level 1, English | 8459d3ff | sheet, and two full-size pictures |

No Unity frame comes from 8459d3ff itself. After d1512c5a, the game code changes are speech position, grass near signs, the station card's scene width and the golden packs card. None moves the opening view, pads or clusters, so I accept these frames for the layout.

## States with no usable frame, not assumed to pass
- Any Unity frame at 8459d3ff, and the web build at levels 2 to 7.
- Full-size frames of the merged state for levels 3, 5 and 6, for night and for 1080x2400.
- English after main was merged in: the frames were shot at 20bf357b, but I found no copy.
- `115-phut-15`, and 2.5D in the afternoon and at night, after main was merged in. The committed ones are from 98737128.
- 4:3 and Large text for this layout.

## Seen, but not counted against #266
- The rabbits' small tools (cup, spoon, pot) are flat white shapes with no outline. They look the same on 8ca25c54.
- The shop stall has a pale rim at 200 %. It is older art.
- At level 7 the outer stations are cut by the screen's sides, as on 8ca25c54.

## Next
Make the fix in its own PR, then grade again on full-size frames of levels 1, 2, 4 and 7, with the tray empty and with goods. #169 stays open.
