# #146 visual gate, round 10 (29/11), graded against docs/art-bible.md

Tree: AC-1 (a prefab per station), AC-2 (World Space labels) and AC-3 (station prop loops) on main b1d1fcb; in one gate turn on 28/11: seed ok, `tools/test.sh --changed` 909 passed / 22 skipped / 0 failed, `tools/verify.sh --fast` RESULT GREEN, then `PreviewShot.RenderAll146`. Evidence: `docs/anh/po-146/146-sau.png`, `146-sau-200.png`, `146-sau-gan.png`, `146-sau-gan-200.png`, `146-sau-xam-25.png`, `146-truoc-sau.png`, `146-4-nhip.png`, `146-am-tra-4-nhip.gif`, `146-gio-la-4-nhip.gif`, `146-tra-sua-4-nhip.gif`.

```
VERDICT: REJECTED
1. pass - Ears, heads, arms and held tools (cup, shaker, leaf bunch, small teapot) stay attached in the 7 frames sampled from each loop; no gaps or floating limbs. Station props (teapot on stove, bush on soil, stall on stone ring) sit flush.
2. pass - The stalls and stove do not move between frames (awning match 1.00 in every frame). The rabbit drifts 3–9 px at the GIF's 360 px size, which reads as an intended lean toward the station rather than jitter. Prop swaps (dark steeping teapot, lid-open teapot, picked bush) keep the same anchor.
3. pass - No pure #000000 anywhere: 0 pixels at or below 8 in both full frames. Outline ink is #39294B on the rabbits and #392938 on the stall, against #3A2A4D in the bible. Strokes measure 2–3 px at default zoom on rabbits, bushes, mortar and stall. Island edge matches: underside #222047 (bible #212047), cliff #5F424A (bible #60424A). Minor: grass measures #43785D against #3D8369.
4. fail - Both flower planters have a 1 px light rim outside their outline. Main frame: outline #6A425F / #683F57, then #808388 / #767178, then grass #3E5454. Close frame: #3A2C3B, then #698D78 / #779284, then grass #43785C. The rabbits, stall roof and basket edges are clean.
5. pass - The source sprites (prop_am-tra*, prop_gio-la_hai, item_gio-la_day, product_gio-la, prop_tra-sua) have no steam, sparkles or dust painted in. In the loops the steam puff, cup steam and the star by the milk-tea cup come and go between frames, so they are separate particles. The moon and star pattern on the teapot is surface decoration, not VFX.
6. fail - Scale is fine: rabbits are about half the stall's height and similar across the five stations. But none of the station rabbits has a visible contact ellipse, even with contrast boosted. Close frame: the stone under the feet is luma 128–135 against 140–148 nearby, with no ellipse. Main frame (teapot station): the pad beside the feet is 95–100 with no shadow shape. The basket (#242C34 under it) and the stalls do have shadows.
7. fail - In the close frame the "Cấp N" level labels are flat #2E2649 rectangles about 330×85 px, and the screen edge cuts three of them ("p 12", "Cấp", "9"). In the loop crops they also sit over the neighbouring stations ("ấp 4" under the teapot). That breaks art-bible rule 7 (labels small and few). The HUD, bottom bar and "Bản đồ" pill are readable, unclipped and well above 44 pt.
Greyscale: rabbits brightest yes - In the 25% greyscale all five station rabbits reach a p95 of 247–251. The next brightest things are the Map pill (231), the right stall's awning (215), the cup stack (about 193–207), the white stones (197) and the path (about 190).
```

Critic fix notes:
- 4 [art]: re-cut the two flower-planter sprites: defringe or erode alpha by 1 px, or bleed the edge colour into the transparent pixels, so no light pixels remain outside the #6A425F outline.
- 6 [placement/render]: give every station rabbit the `shadow_elip` contact shadow from art-bible rule 10 (1.3× body width, anchored between the feet, about 35% in front of the lowest pixel); on the dark pad cap it at pad + 50% ink so it shows without becoming a solid ink patch.
- 7 [placement/render]: make the near-zoom level labels small cream cards, or hide labels for stations off-screen or near the edge; clamp the rest inside the safe area and offset them so a label never covers a neighbouring station.

## Phân loại (agent-146, 29/11)

Kỹ thuật, của #146 (chưa sửa, làm tiếp sau commit này):
- 7: nhãn "Cấp N" ở zoom gần bị mép màn hình cắt và nằm đè lên trạm bên cạnh. Nhãn chỉ được xếp lại khi đổi bậc zoom hoặc đổi trạng thái trạm, chưa theo lúc kéo; cần ẩn nhãn không nằm trọn trong màn hình và nhãn đè lên hình trạm khác, xếp lại khi camera dời. Màu và hình tấm nhãn (`Palette.Ink` pha Night) là của UX/design.
- 6: bóng thỏ có (test kiểm vị trí, kích thước, neo §10), nhưng trên đế tối và vòng đá gần như không thấy vì alpha bóng trên đế bị giới hạn (`padShadowAlpha` 0,45, để bóng trạm chồng bóng thỏ vẫn không tối quá đế pha 50 % mực). Muốn bóng thỏ rõ hơn mà vẫn giữ mức trần cần bỏ phần bóng trạm nằm dưới chỗ thỏ đứng, hoặc design nới mức trần; hỏi design.

Art, của design: 4, viền sáng 1 px ngoài nét hai chậu hoa (`decor_bon-hoa`).
