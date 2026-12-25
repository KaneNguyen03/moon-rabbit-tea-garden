# visual-critic-gate, #222, main c05e4d9c

Independent grade by the QA session that reviewed PR #288. That PASS was not used here. It missed fault A below.

```
VERDICT: REJECTED
1. fail - on the rabbit sheet the rename button touches the close button, and the close button touches the tier band (A); on the photo card the three buttons overlap each other (D)
2. fail - sign text sits high in its pill (B); the profile code row is out of line and Copy hangs out of it (C); the first-week subtitle touches the day labels in Large (E)
3. pass - same cream, plum, orange and sage; no pure black seen in the UI
4. pass - no halo, fringe or stray pixels on the UI
5. fail, older than #222 - faint sparkles are painted into the golden carrot, and steam marks into the rabbit's cup
6. pass - text and controls are in proportion with the art; stations, lanterns and rabbits sit on the ground
7. fail - the profile is cut flat at the bottom with nothing to show that it scrolls (F); the rename touch area covers part of the close button (A); all text in these pictures is readable and whole
```

Items 1, 2 and 7 fail on faults that #222 caused, so the verdict does not depend on item 5.

## Faults (`loi-200.png`)

| | Fault | Seen in | Cause | From #222? |
|---|---|---|---|---|
| A | Rename and close buttons touch. Rename's invisible touch area also covers the left 36 of the close button's 126 units and lies on top, so a tap there should open rename | Rabbit sheet, all 8 combinations | `RabbitDetailView.cs:48` and `:160`: `MinTouch` went from 88 to 126, but the two positions stayed the same | Yes |
| B | "Still need 110" and "Build · 1.40K" sit in the top half of their pills | Garden, live, DPR 2 and 3, in every shot that shows a whole sign | Not traced. Before #222 the text was centred (`docs/anh/po-222/truoc-sau-4x3-vuon.png`) | Yes |
| C | "THO-…" starts left of its label "Player code". Copy is taller than its row and sticks out above and below | Profile, live, DPR 2 and 3 | `ProfileView.cs:120-126`: the row is 100 tall and the button is now 126. The label and code were already out of line | Copy: yes. Label: older |
| D | The three buttons overlap, and the two white ones are taller than Close | Photo card, all 8 combinations | `GardenScreen.cs:2158-2160` | Overlap: older. Heights: yes |
| E | The subtitle's second line touches the day labels | First week, Large | Larger text in the same space | Yes |
| F | The card is cut flat on a blank area, with no scroll bar visible. It looks finished, but it is 2488 units tall and privacy, support and delete-my-data are further down | Profile, live, DPR 2 and 3 | `ProfileView.cs:55-65`: the card now scrolls | Yes |

The touch overlap in A comes from reading the code. I did not tap it. The size tests check overlapping touch areas only on the HUD, so they do not catch it.

**To fix before the next grade:** A, B, C, E and F, and the button heights in D. A matters most. The overlap in D and item 5 are older and can be separate issues, but the next grader will still see them.

## What held up
- Trunk: purchase line, balance, jar and item pictures, in every combination.
- Rabbit sheet: feed points on one line.
- Photo card and first week: long lines are whole.
- Shop and pause, live: text whole and readable. The cut rows there are scrolling lists.

## No picture at this head
The acceptance criterion and the skill ask for these. I did not assume they pass:
- **4:3 (1536x2048):** every state. The ones in `docs/anh/po-222/` are from 1 Dec, before most of the later layout changes.
- **Gift card**, at any size.
- **The five tab-bar screens** (Arrange, Stations, Charms, Quests, Rabbits).
- **The whole garden and tab bar with nothing over them:** three live shots show the garden undimmed, but a "New" card covers the lower part and the top of the tab bar.
- **The shop, pause and profile outside the live page:** no Vietnamese, Large, or 1080x1920 and 1080x2400 frames.
- **Before/after pairs** at this head for those states.

The next grade needs new pictures of these as well as of the fixes.

## Graded
- 104 Unity frames at 2777027d: trunk, first week, rabbit sheet and photo card, in vi and en, normal and Large, 1080x1920 and 1080x2400. The code under `Assets` is the same on main c05e4d9c. I opened all of them again on contact sheets and cropped the doubtful spots at 200%. The green photo is a stand-in.
- 22 live page shots of main c05e4d9c in Edge with WebGPU, 15 at DPR 2 and 7 at DPR 3, English, normal text. I opened all of them: title, garden, tutorial, "New" card, shop, pause and profile.

Touch sizes cannot be measured from a picture. The 126-unit minimum rests on the size tests, which passed at 2777027d.

Pictures here: `loi-200.png` (faults at 200%), `khung-1080.png` (Unity frames), `web-song.png` (live page).
