# #198 — Mưa ban ngày

Ngày 28/11. Ảnh `tools/shot.sh 62-quang-ngay 62-mua-ngay 62-mua-dem` 1080×1920: `truoc-*` là code cũ (main `fb21c25`), `sau-*` là commit `cdda52d`. Bảng ghép `truoc-sau-mua.png` (trước trời quang, trước mưa ngày, sau mưa ngày, sau mưa đêm), cắt 200 % `crop-200-mua-ngay.png`. Cỏ đo là trung vị vùng (480–620, 1120–1220), bão hoà HSV.

| Khung | Trước | Sau |
|---|---|---|
| Trời quang 10,5 h `62-quang-ngay` | `#869A7B`, S 0,201 | `#869A7B`, S 0,201 |
| Mưa ngày `62-mua-ngay` | `#80947F`, S 0,142, −30 % so với trời quang | `#809478`, S 0,189, −6 % so với trời quang |
| Mưa đêm `62-mua-dem` | `#3C7463` | `#3C7463` |

Lớp mưa ban ngày: alpha 0,1615 → 0,10; màu xám xanh (0,46; 0,56; 0,68) → `Mix(Night, Grass, 0,5)`.

## Visual critic gate

```
VERDICT: REJECTED
1. pass - Rabbits, hats, ears, the teapot, mortar and pestle, and the lanterns have no gaps, overlaps or floating parts; nothing differs from the old build.
2. pass - Stations, signs, labels and lamps sit where they do in the old build; nothing has moved.
3. fail - The daytime rain frame is still milky. The sampled grass is #7f9478 with saturation 0.12, against the bible's grass #3D8369 (saturation 0.36). The new build only brings rain back to the old clear day (#859a7b, saturation 0.13), and that frame is milky too. The night frame (#3b7363, saturation 0.32) is crisp and unchanged. No pure black lines; outlines are consistent.
4. pass - Rain streaks are thin and clean, sprites have no new halo or fringe, and the change leaves no stray pixels.
5. pass - Rain, steam and sparkles are separate effects, not painted into sprites; this change adds none to them.
6. pass - Stone lanterns and lamp posts have warm light pools, the rabbit stands on its dirt pad, and sizes match their neighbours.
7. pass - The HUD and bottom bar are readable and unclipped, and their touch targets look at least 44 pt. The "Rương đang mở" pill is the smallest text but still readable.
```

## Art director

Art director: đạt cho #198 (28/11). Lớp mưa ngày Mix(Night, Grass, 0,5) alpha 0,10, cỏ dưới mưa ngày −6% bão hoà so với trời quang cùng giờ, trong ±15%. Phần trắng đục còn lại do lớp sáng ban ngày, chuyển issue #212.
