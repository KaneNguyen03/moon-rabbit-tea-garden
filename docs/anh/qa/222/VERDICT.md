# #222 visual gate

| Round | Head | Verdict | Grade |
|---|---|---|---|
| 1 | main c05e4d9c (PR #288 merged) | REJECTED | [VERDICT-c05e4d9c.md](VERDICT-c05e4d9c.md), from draft PR #293, with `loi-200.png`, `khung-1080.png` and `web-song.png` |
| 2 | PR #294 @ 16f47f1f, merged as 8ca25c54 | APPROVED | [VERDICT-16f47f1f.md](VERDICT-16f47f1f.md), QA's review on PR #294 |

The current verdict is round 2, APPROVED. Round 1's faults A to F are fixed in PR #294. Its frames are in `docs/anh/po-222/vong-gate/`.

Nothing is open for #222. The green `tools/verify.sh --fast` ran on 3ed20e80, whose tree is the same as main 8459d3ff (#299 and #266 merged): exit 0, GREEN, 2539 of 2561 passed, 0 failed, 22 Slow tests skipped. The log and exit code are in `D:\Projects\mrtg-wt\heavy-266\verify-final.log` and `verify-final.exit`.

## Live web build of 8ca25c54 (gh-pages ad7e2f51), 26 Dec 2026
Checked in headless Edge 159 with WebGPU, using a fresh temporary profile with sync and extensions off, and deleted afterwards. Phone views were 412x915 and 412x732 at DPR 2 and 3. Pictures are in `web-8ca25c54.jpg`.
- **The live site serves this build.** `Build/WebGL.data.unityweb` and `Build/WebGL.wasm.unityweb` match ad7e2f51 byte for byte, and both differ from the previous build 5a8e78e.
- **No page errors** and no console errors or warnings in any of the four runs.
- **A locked sign shows its amount**: "Still need / 106" and "Still need / 113" on a new garden, on two lines inside the pill.
- **The rename pencil** is in the portrait's lower-left corner, clear of the rabbit, the hat slot and close, at DPR 2 and 3.
- **The profile's scroll cue** starts below the close button's circle (checked at DPR 3 at full size), and Redeem lines up under Copy.
- **The tea power card** is in the top row at 16:9.
- **Not reachable on the web: the docked card on a taller screen.** The web player keeps its canvas at 9:16 (412x732 inside a 412x915 page), so a taller phone shows the same 16:9 layout with bars above and below. The docked layout is covered by the Unity frames at 1080x2400 and by `The_Tea_Power_Card_Is_Only_Ever_In_The_Top_Row_Or_Docked`.

## Live web build of 8459d3ff (gh-pages 611b44f4), 26 Dec 2026
Checked in headless Edge 159 with WebGPU, using fresh temporary profiles with sync and extensions off, and deleted afterwards. The views were 412x915 at DPR 2 and 3. The pictures are in `web-8459d3ff.jpg`: the DPR 2 station card, the DPR 2 garden, the DPR 3 garden and the DPR 3 shop.
- **The live site serves this build.** `WebGL.data.unityweb`, `WebGL.wasm.unityweb`, `WebGL.framework.js.unityweb` and `WebGL.loader.js` match 611b44f4 byte for byte, and all four differ from ad7e2f51.
- **No page errors**, and no console errors or warnings, in all three runs.
- **The garden's lower half** shows two stone lantern clusters with planters and mushrooms.
- **The teapot rabbit stands on its base.** It was not seen speaking: in about 25 s of watching it dozed ("z z z"), and the first tutorial steps were showing.
- **The open teapot card** (DPR 2) shows the rabbit, teapot and cup strip ending left of the ×1 pill, clear of the buy modes.
- **The locked sign** reads "Still need 87–111" on one or two lines. No grass stands beside it.
- **Not reachable on the web: the golden packs card.** The web shop has no buy-more entry (no store), so Restore and the status box cannot be seen there. `MoonPassScreenTests` covers them, and `docs/anh/qa/298/106-tiem-ve-trang-chu-to.jpg` shows them.
