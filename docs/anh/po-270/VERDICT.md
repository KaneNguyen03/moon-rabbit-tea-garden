# #270 — Đèn bật dần lúc chiều, tắt dần lúc sáng (vườn 2D)

> **Bản ghi cũ, đã bị thay (02/12).** Gate dưới đây chấm giá trị cũ (0,25 / 18:30) theo tiêu chí cũ "+25 % lúc 17:30". Tiêu chí hiện hành là [comment design trên #270 ngày 29/11](https://github.com/KaneNguyen03/moon-rabbit-tea-garden/issues/270#issuecomment-7252055642): mức ban ngày 0,10; vũng 18:00 ≥ +25 % so với 15:00; 17:00 ≥ +12 %; mức đèn 17:00 và 07:00 lệch ≥ 0,25. Số đo cho giá trị mới: PENDING (xem `production/epics/do-hoa-va-giao-dien/story-270-den-theo-gio.md`).

Ngày 29/11. Ảnh `tools/shot.sh 270-den-1200 270-den-1500 270-den-1700 270-den-1730 270-den-1800 270-den-1900 270-den-0530 270-den-0600 270-den-0700`, 1080×1920, cùng chỗ nhìn với bộ `62-*` của #212, chụp ở chế độ giảm chuyển động (không nhấp nháy) để đo ổn định. `truoc-*` là nhánh agent-270 với hệ số đèn chưa nối vào vườn (đèn sáng như nhau mọi giờ, như `0c3e169`); `sau-*` là bản sửa. Bảng ghép `sau-gio.png` (9 giờ), `truoc-sau-den.png` (cắt quanh hai đèn lồng, trên trước, dưới sau).

Giá trị: `Daylight.LampAt(giờ, đèn)` ở Core. Ban ngày 0,25; 16:00 → 18:30 tăng mượt (smoothstep) lên 1,0; đêm 1,0; 05:30 → 07:30 giảm mượt về 0,25. Mỗi đèn trễ cố định 0–20 phút (`LampDelay`, phần lẻ của `đèn × 0,618…` nhân 20 phút) nên đèn bật và tắt lần lượt. Hệ số nhân vào alpha quầng (`GardenScreen.LanternGlowAlpha` 0,6) và vũng sáng (`SceneOverlays.LanternPoolAlpha` 0,45) của mọi đèn lồng và đèn đá, tính lại ở `UpdateDaylight`; giảm chuyển động chỉ bỏ nhấp nháy.

## Đo

Độ sáng trung bình (Pillow "L") vùng vũng sáng dưới bốn đèn (đèn lồng giữa 340–440 × 860–900, đèn lồng trái 100–190 × 1020–1060, đèn đá phải 570–710 × 1440–1470, đèn đá trái 150–300 × 1500–1525), so với 15:00 cùng bản:

| Giờ | Trước | Sau |
|---|---|---|
| 12:00 | 134,7 (0 %) | 115,0 (0 %) |
| 15:00 | 134,7 | 115,0 |
| 17:00 | 135,7 (+0,7 %) | 121,8 (+6,0 %) |
| 17:30 | 134,7 (0 %) | 126,2 (**+9,8 %**) |
| 18:00 | 133,9 (−0,6 %) | 130,5 (+13,5 %) |
| 19:00 | 131,9 (−2,1 %) | 131,9 (+14,7 %) |
| 05:30 | 133,3 (−1,1 %) | 133,3 (+15,9 %) |
| 06:00 | 134,9 (+0,1 %) | 133,7 (+16,3 %) |
| 07:00 | 134,7 (0 %) | 121,2 (+5,4 %) |

Gate tự chọn khung vũng sáng khác và đo +6,9 % (113,9 → 121,7). Ô 30×20 sáng lên nhiều nhất toàn khung chỉ +20 % lúc 17:30 (vùng quầng, không phải vũng). Ngay cả ở 19:00 (hệ số 1,0) vũng sáng chỉ hơn 15:00 khoảng 15–20 %, vì vũng sáng là alpha 0,45 của một vệt mềm trên cỏ, còn cảnh tối dần về đêm cùng lúc. Với các hệ số hiện tại không thể đạt +25 % lúc 17:30.

Cỏ 12:00 (trung vị 480–620 × 1120–1220): `#508164`, bão hoà 71 % của `#3D8369`, V −1,5 %, giống hệt trước. Vũng sáng lúc 12:00 vẫn sáng hơn cỏ bên cạnh 4–6 L, không tắt hẳn.

## Visual critic gate

```
VERDICT: REJECTED
1. pass - No gaps, overlaps or floating parts. Lantern posts, stone lamps, planters and the island edges are clean in every frame.
2. pass - Static art stays in place across all 18 frames. The only differences are the light grade and the animated rabbit/"zzz". The HUD is untouched: pixel (300,60) and the tab bar stay #FFF4E0 at every hour.
3. fail - (a) fails: the mean of the lamp pools rises only +6.9 % from 15:00 to 17:30 in the new build (113.9 → 121.7 L). No pool passes on its own (+5.1 % to +8.6 %). Tight core boxes reach only +9 to +12 %, and the brightest single pixel gains +19 %. The previous build gained +0.0 %. (b) passes: at 12:00 the pools are faint but on, 4–6 L above the grass beside them. Grass is #508164, S 71 % of the reference, V −1.5 %; both builds give the same values. (c) passes: in the evening the upper-right lantern lights first at 17:00, then the others ramp in from 17:30 to 19:00. In the morning the glow falls from 05:30 to 06:00 to 07:00. (d) is weak: by lamplight 17:00 ≈ 07:00 (mean glow above the grass 8.7 vs 9.1 L) and 18:00 ≈ 06:00 (17.6 vs 18.8 L). Those pairs only read apart by the overall colour grade. No pure #000000 pixels in any frame.
4. pass - No white or grey halo, fringe or stray pixels on the lamps, the glow or the pools. The magenta box appears only in the montage `sau-gio.png`, not in the full-size frames.
5. pass - No sparkles, dust, steam or leaves painted into sprites. The firefly dots near the lanterns change from frame to frame, so they are live effects.
6. pass - Sizes match their neighbours. The pools sit at the lantern-post bases and under the stone lamps where they touch the ground.
7. pass - HUD and tab bar text is readable, nothing is clipped, and the targets look larger than 44 pt.
```

Gate cũng ghi: phần lớn độ tương phản ngày–đêm của bản mới đến từ việc làm mờ vũng sáng ban ngày, không phải làm sáng vũng sáng buổi chiều. 17:30 của bản mới (121,7) vẫn tối hơn 15:00 của bản cũ (127,5), còn ở 19:00 hai bản trùng nhau. Muốn đạt +25 % lúc 17:30 thì vũng sáng lúc đó phải khoảng 142 L, trong khi đến 19:00 cũng chỉ 124 L. Khung 12:00 và 15:00 giống hệt nhau (cùng hệ số 0,25), đúng như thiết kế.

Phần code làm đúng giá trị trong issue. Mục 3(a) và 3(d) là phần chọn lại hệ số của design: chẳng hạn hạ mức ban ngày dưới 0,25, tăng `LanternPoolAlpha` hoặc kích thước vũng sáng về đêm, hoặc bắt đầu tăng sớm hơn 16:00.

Art director:

Không art director nào ký dòng trên. Quyết định của coordinator thay cho nó ghi ở [story-270, mục "Thay cho dòng Art director"](../../../production/epics/do-hoa-va-giao-dien/story-270-den-theo-gio.md).
