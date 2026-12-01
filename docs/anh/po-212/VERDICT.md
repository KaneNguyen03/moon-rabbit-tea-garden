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

## Vòng 2 — design chốt hoàng hôn 0,06, bình minh 0,08 (29/11)

Giá trị: hoàng hôn `Palette.Carrot` tối đa **0,06 × lift**, bình minh `Mix(Blush, (0,62; 0,77; 1), 0,5)` tối đa **0,08 × lift**; trời quang (`Lantern` 0,03) và mưa ngày giữ nguyên. Ảnh `chot-*` chụp bằng `tools/shot.sh 62-quang-ngay 62-mua-ngay 62-hoang-hon 62-binh-minh 62-mua-dem 62-hoang-hon-17h 62-binh-minh-7h`, cùng chỗ nhìn với vòng 1. Hai khung mới `62-hoang-hon-17h` (17:00, lift 1) và `62-binh-minh-7h` (06:59, lift ≈ 1) để đo tiêu chí 17 h và 07 h. Bảng ghép `chot-gio.png` (8 khung, ô cuối là hoàng hôn 18 h của `b4ca5d4`), cắt 200 % `chot-crop-200.png`. Cỏ đo như vòng 1: trung vị vùng (480–620, 1120–1220).

| Khung | Cỏ | Bão hoà so với `#3D8369` | V so với `#3D8369` | Sắc | Lệch sắc so với trời quang |
|---|---|---|---|---|---|
| Trời quang 10,5 h | `#508164` | 71 % | −1,5 % | 144,5° | — |
| Hoàng hôn 17 h | `#5B8163` | 55 % | −1,5 % | 132,6° | −11,9° (về cam) |
| Hoàng hôn 18 h | `#508063` | 70 % | −2,3 % | 143,8° | −0,7° |
| Bình minh 06:59 | `#568374` | 64 % | 0 % | 160,0° | +15,5° (về xanh nhạt) |
| Bình minh 6 h | `#4C816C` | 77 % | −1,5 % | 156,2° | +11,7° |
| Mưa ngày 10,5 h | `#4D7E63` | 73 % | −3,8 % | 146,9° | +2,4° |
| Mưa đêm 22 h | `#3C7463` | 90 % | −11,5 % | 161,8° | +17,3° |

Design dự đoán 53–59 % ở hoàng hôn và 65–71 % ở bình minh; đo được 55 % và 64 % (bình minh thấp hơn dự đoán 1 điểm, vẫn trên sàn 50 %).

### Visual critic gate

```
VERDICT: REJECTED
1. pass - No joints have opened or overlapped. The rabbits' ears, the teapot, the mortar, the signposts and the lanterns sit together cleanly in all 8 frames.
2. pass - Stations, labels ("Còn thiếu 120", "Xây · 1,40K"), number badges, the HUD pills and the nav bar are in the same place in every frame.
3. fail - (a) pass: clear-day grass #508164 has S 71 % and V -1.5 %. (b) pass: S is 55 % at 17:00 and 64 % at 06:59. (c) pass: 17:00 is 11.9° lower in hue. (d) pass: 06:59 moves 15.5° toward teal/pale blue, and it shows in the 200 % crop. (f) pass: rain-day S is +2.4 % against clear day. (e) fails. Next to each other, 18:00 "dusk" cannot be told from 10:30 day: #508063 against #508164, a hue gap of 0.7°, S 70 % against 71 %, and a whole-frame mean difference of 2.1/255. 06:00 is close to day too (difference 4.2). The hour tint is stronger at 17:00 and 06:59 than at 18:00 and 06:00, so it fades as you get nearer to sunset and sunrise. That is backwards. 17:00 itself looks grey-olive, like an overcast day, with no warm or golden feel (whole-frame difference 4.0). Only 06:59 reads as a different time of day. No pure #000000 pixels.
4. pass - No white or grey halos, fringes or stray pixels around the sprites at full size or in the 200 % crops.
5. pass - No sparkles, steam or leaves are painted into the sprites. The steam puff, the rain and the lantern glow are separate layers.
6. pass - Sizes match their neighbours. Stations sit on earth plates, and the lanterns and stone lamps cast light pools on the grass.
7. pass - The HUD and nav-bar text is readable, nothing is clipped, and the nav and top-bar buttons look at least 44 pt.
```

Năm tiêu chí số của design (a, b, c, d, f) đều đạt. Gate trượt ở mục 3(e), "giờ phải đọc được là giờ khác", và lý do nằm ở hình dạng `× lift` mà design giữ trong quyết định: lớp tô đậm nhất ở 17 h và 07 h (lift 1) rồi nhạt dần về 18 h và 6 h. Ở 18 h lớp đêm bắt đầu kéo cỏ về xanh lam và triệt tiêu màu cam còn lại (0,03), nên khung 18 h gần như giống ban ngày. Ở 17 h, cam phủ lên xanh lá làm cỏ xám ô liu chứ không ấm. Bản này không đổi hình dạng lift vì đó là quyết định của design. Design chọn: giữ như vậy và ký, hoặc đổi đường cong (chẳng hạn đỉnh tô ở giữa hoàng hôn/bình minh) trong một vòng sau.

Art director: đạt cho #212 (29/11). Lớp màu theo giờ đạt mọi tiêu chí số: ngày S 71%, V −1,5%; 17:00 S 55%, hue −11,9°; 06:59 S 64%, hue +15,5°; mưa ngày +2,4%. Mục 3(e) 'giờ đọc ra khác nhau' tồn tại, chuyển issue #270: một lớp phủ toàn màn hình không làm được chiều ấm vì uGUI không có Multiply, nên giờ sẽ đọc ra bằng ánh sáng (đèn bật dần lúc chiều, tắt dần lúc sáng).
