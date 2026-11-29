# #212 — Lớp sáng theo giờ của vườn 2D

Ngày 29/11. Ảnh `tools/shot.sh 62-quang-ngay 62-hoang-hon 62-binh-minh 62-mua-ngay 62-mua-dem` 1080×1920, cùng chỗ nhìn: `truoc-*` là agent-212 `789a9d6` (đã có #198), `sau-*` là bản sửa. Bảng ghép `truoc-sau-ngay.png` (trời quang và mưa ngày), `truoc-sau-sang-chieu.png` (hoàng hôn 18 h, bình minh 6 h), cắt 200 % `crop-200-quang-ngay.png`. Cỏ đo là trung vị vùng (480–620, 1120–1220), bão hoà và độ sáng HSV so với `#3D8369` (S 0,534, V 0,514).

Giá trị: ban ngày `Palette.Lantern` alpha 0,03 (design chọn phương án b ngày 28/11); hoàng hôn `Palette.Carrot` tối đa 0,03 × lift; bình minh `Mix(Blush, (0,62; 0,77; 1), 0,5)` tối đa 0,06 × lift. Hai mức trần 0,10 của issue đã hạ theo yêu cầu "cỏ ≥ 70 % bão hoà ở lift cao nhất", tính bằng mô hình trộn trong không gian tuyến tính trên hai nền cỏ (`Palette.Grass` và cỏ trên màn `#407F64`):

| Lớp, lift 1 | 0,10 | Trần chọn | Bão hoà cỏ ở trần chọn |
|---|---|---|---|
| Hoàng hôn Carrot | 44 % / 47 % | 0,03 | 77 % / 71 % |
| Bình minh Blush + xanh | 65 % / 59 % | 0,06 | 77 % / 71 % |

| Khung | Trước | Sau |
|---|---|---|
| Trời quang 10,5 h | `#869A7B`, S 38 %, V +18 % | `#508164`, S 71 %, V −1,6 % |
| Mưa ngày 10,5 h | `#809478`, S 35 %, V +13 % | `#4D7E63`, S 73 %, V −4 %; so với trời quang S +2 % |
| Hoàng hôn 18 h | `#6D8262`, S 46 % | `#497F64`, S 80 % |
| Bình minh 6 h | `#5C8579`, S 58 % | `#4A816A`, S 80 % |
| Mưa đêm 22 h | `#3C7463` | `#3C7463` |

## Visual critic gate

```
VERDICT: REJECTED
1. pass - The sprites are the same as in the old build, and no joints have opened or overlapped: the rabbits' ears and the teapot, mortar, signposts and lanterns all sit together cleanly.
2. pass - Stations, labels, number badges and pills sit in the same places in every new frame, matching the old build.
3. fail - The milky look is fixed: the clear-day grass sample is #508164 (old #869A7B), close to the bible's #3D8369, and there are no pure #000000 pixels. But the hour wash is almost gone. Dusk (#497F64) and dawn (#4A806A) are within about 7 RGB of clear day, and the whole-frame difference from day is only about 1–7 per channel (old build: about 20–34). Dusk has lost its warm tint and is slightly cooler than day, and night rain (#3C7363) reads as a slightly darker day.
4. pass - No white or grey halos, fringes or leftover background around the sprites at full size or in the 200 % crop.
5. pass - No sparkles, steam or leaves are painted into sprites. The steam puff and rain look like separate effects.
6. pass - Sizes match their neighbours. Stations sit on earth plates, and the lanterns and stone lamps cast light pools on the grass.
7. pass - The HUD and nav-bar text is readable, nothing is clipped, and the buttons in the top bar and nav bar look at least 44 pt.
```

Mục 3 chờ design chọn giữa màu riêng của từng giờ và mức 70 % bão hoà cho hoàng hôn, bình minh. Mưa đêm không đổi so với trước (lớp đêm và mưa đêm không nằm trong #212).
