# #222 visual gate

| Round | Head | Verdict | Grade |
|---|---|---|---|
| 1 | main c05e4d9c (PR #288 merged) | REJECTED | [VERDICT-c05e4d9c.md](VERDICT-c05e4d9c.md), from draft PR #293, with `loi-200.png`, `khung-1080.png` and `web-song.png` |
| 2 | PR #294 @ 16f47f1f, merged as 8ca25c54 | APPROVED | [VERDICT-16f47f1f.md](VERDICT-16f47f1f.md), QA's review on PR #294 |

The current verdict is round 2, APPROVED. Round 1's faults A to F are fixed in PR #294. Its frames are in `docs/anh/po-222/vong-gate/`.

Still open for #222:
- A green `tools/verify.sh --fast` on main.

## Live web build of 8ca25c54 (gh-pages ad7e2f51), 26 Dec 2026
Checked in headless Edge 159 with WebGPU, using a fresh temporary profile with sync and extensions off, and deleted afterwards. Phone views were 412x915 and 412x732 at DPR 2 and 3. Pictures are in `web-8ca25c54.jpg`.
- **The live site serves this build.** `Build/WebGL.data.unityweb` and `Build/WebGL.wasm.unityweb` match ad7e2f51 byte for byte, and both differ from the previous build 5a8e78e.
- **No page errors** and no console errors or warnings in any of the four runs.
- **A locked sign shows its amount**: "Still need / 106" and "Still need / 113" on a new garden, on two lines inside the pill.
- **The rename pencil** is in the portrait's lower-left corner, clear of the rabbit, the hat slot and close, at DPR 2 and 3.
- **The profile's scroll cue** starts below the close button's circle (checked at DPR 3 at full size), and Redeem lines up under Copy.
- **The tea power card** is in the top row at 16:9.
- **Not reachable on the web: the docked card on a taller screen.** The web player keeps its canvas at 9:16 (412x732 inside a 412x915 page), so a taller phone shows the same 16:9 layout with bars above and below. The docked layout is covered by the Unity frames at 1080x2400 and by `The_Tea_Power_Card_Is_Only_Ever_In_The_Top_Row_Or_Docked`.
