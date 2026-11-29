# Trạm (16) và món

Loại A (trạm, đồ cầm) và H (món dùng trong UI) trong `quy-trinh.md`. Chuẩn: art bible mục 13–17. Issue: #146 (ba trạm mẫu: ấm trà, luống chè, trà sữa), #131 (vẽ lại các trạm còn lại), #163 (nồi hồng), #139–#141 (vòng làm việc), #132 (hạ tầng Animator).

Mọi trạm vẽ lại, kể cả 5 trạm đã có ở `Art/Final`: hình cũ có nét mực tím `#3A2A4D` dày 4–7 px trên màn (PR #171, bảng kiểm kê), còn chuẩn mới là nét nâu mận mảnh của thỏ B.

## Mẫu chung cho mọi trạm (TRAM-xx)

| | |
|---|---|
| Loại | A, nền sinh `#2E5E49` |
| Cao nguồn | chiều cao theo thỏ × 448, làm tròn lên bội số 4 (cột "Cao") |
| Pivot / bóng | Bottom Center ở tâm đế đứng; bóng `shadow_elip` 1,3 × bề ngang đế (art bible mục 10) |
| Lớp | (1) thân trạm; (2) lớp "tự sáng" riêng nếu có than, lửa, giấy đèn (cộng màu, để ánh sáng cảnh điều khiển); (3) trạng thái là ảnh riêng cùng khung, cùng pivot |
| Không vẽ | hơi, khói, bọt, sao bay, lấp lánh (hạt `hat.md`); bóng dưới chân; chữ |
| Hoạt ảnh | trạng thái đổi bằng clip đổi sprite; thỏ làm việc là THO-11 (`tho.md`) |
| Tên tệp | `Art/Garden25D/Stand/prop_<id>.png`, trạng thái `prop_<id>_<trạng thái>.png` (giữ tiền tố `prop_` cho `ContentSeeder`) |

Dương:

```text
<NỘI DUNG>, {VIEW34}, {STYLE}
```

Nội dung đi trước `{STYLE}` (`_phong-cach.md`, "Thứ tự prompt"). Sau SDXL là bước Qwen thin trace và cổng `cong-cu/do_net.py` như mọi hình loại A.

Âm:

```text
{NEG}, ground patch, pad, base plate, grass under it, rabbit, character, people
```

Trạng thái lấy bằng Qwen từ ảnh trạm đã duyệt (câu bắt buộc ở `_phong-cach.md`), không sinh lại từ đầu, để hình giữ nguyên khung và pivot.

Pha 1, TRAM-01 (`docs/anh/pha1/`): Qwen sửa trên ảnh trace 141003 (khung 1024), câu sửa + câu bắt buộc. 8/8 ảnh qua cổng ở 2,99 px.
- nắp mở (76002): `Take the lid off the teapot and lay it down flat on the stone stove's top rim, leaning against the teapot on the viewer's right; the open round mouth of the teapot shows a dark empty inside. The teapot, the stove and the embers stay exactly where they are.`
- đang ngâm (76003): `Set the teapot's lid slightly ajar, tilted a little up on one side, with a few fresh green tea leaves peeking out from the gap under the lid; the embers in the stove's opening glow a little brighter warm orange. No steam, no smoke. The teapot and the stove stay exactly where they are.`

Ba trạng thái đặt vào một khung chung (`states.py`): cùng tỉ lệ theo ảnh nắp đóng, cùng pivot giữa đáy.

## Bảng trạm

| Mã | Id | Tên | Cao (thỏ) → px | Đế | Trạng thái | Thỏ làm gì (prompt Wan THO-11) | Issue |
|---|---|---|---|---|---|---|---|
| TRAM-01 | `am-tra` | Ấm trà sương | 1,0 → 448 | DE-03 | nắp đóng, nắp mở, đang ngâm | `the bunny lifts the small teapot, pours tea into a cup, then sets it back` | #146 |
| TRAM-02 | `gio-la` | Giỏ lá trà | 0,9 → 404 | DE-01 | giỏ trống, nửa, đầy | `the bunny plucks a tea leaf tip and drops it into the basket` | #146 |
| TRAM-03 | `noi-mut` | Nồi mứt dâu | 1,0 → 448 | DE-02 | nắp đậy, mở có mứt | `the bunny stirs the pot slowly with a wooden ladle` | #163, #139 |
| TRAM-04 | `coi-hoa` | Cối giã hoa | 0,7 → 316 | DE-01 | cối có hoa, cối có bột | `the bunny pounds the pestle down into the mortar and lifts it` | #131, #141 |
| TRAM-05 | `lo-banh` | Lò bánh hạt dẻ | 1,3 → 584 | DE-02 | cửa đóng, cửa mở có bánh | `the bunny slides a small tray into the oven and closes the door` | #131, #139 |
| TRAM-06 | `to-mat` | Tổ mật ong | 1,1 → 496 | DE-04 | tổ đóng, khung sáp nhấc lên | `the bunny lifts a honeycomb frame and looks at it happily` | #131, #141 |
| TRAM-07 | `tra-sua` | Quầy trà sữa trăng | 2,0 → 896 | DE-02 | một hình | `the bunny shakes a small cup of milk tea behind the counter` | #146 |
| TRAM-08 | `binh-sao` | Bình ủ sao | 1,0 → 448 | DE-03 | bình tối, bình sáng (lớp tự sáng) | `the bunny sprinkles star dust into the jar with a tiny net` | #131, #140 |
| TRAM-09 | `gian-nho` | Giàn nho trăng | 1,8 → 808 | DE-04 | chùm chín, đã hái | `the bunny snips a grape bunch and puts it in a basket` | #131, #141 |
| TRAM-10 | `tiem-banh` | Tiệm bánh trung thu | 2,0 → 896 | DE-02 | khay sống, khay vàng | `the bunny presses dough into a wooden mooncake mould and taps it out` | #131, #139 |
| TRAM-11 | `suoi-hoa` | Suối khoáng hoa | 1,0 → 448 | DE-04 | mặt nước phẳng (gợn là hạt) | `the bunny scoops water with a coconut ladle and pours it into a bottle` | #131, #140 |
| TRAM-12 | `dai-sao` | Đài ngắm sao | 1,8 → 808 | DE-03 | kính quay trái, quay phải | `the bunny looks through the telescope, then writes in a small notebook` | #131, #140 |
| TRAM-13 | `ho-sen` | Vườn hoa sen | 1,0 → 448 | DE-04 | sen nụ, sen nở | `the bunny picks a lotus flower and holds it up` | #131, #140 |
| TRAM-14 | `lo-keo` | Lò kẹo mạch nha | 1,2 → 540 | DE-02 | nồi trống, nồi có kẹo | `the bunny pulls a ribbon of amber candy on a hook` | #131, #139 |
| TRAM-15 | `ruong-nep` | Ruộng lúa nếp | 0,9 → 404 | DE-01 | ruộng chín, đã gặt | `the bunny cuts a bundle of rice stalks with a small sickle` | #131, #141 |
| TRAM-16 | `thuyen-tra` | Thuyền trà đêm | 1,4 → 628 | mảnh nước tròn (DAT-09 thu nhỏ) | một hình, lớp đèn tự sáng | `the bunny pours tea from a small kettle on the boat` | #131, #140 |

## `<NỘI DUNG>` từng trạm

Người thiết kế sửa trực tiếp các dòng dưới. Màu giữ trong bảng `_phong-cach.md`.

- **TRAM-01** (pha 0 lượt 2; seed 141003 qua cổng và gate, `docs/anh/pha0/`). SDXL không đặt được ấm lên bếp: chữ "stove" ra lò sắt có lửa, chữ "brazier" ra cái bát. Nên SDXL vẽ ấm một mình, Qwen thêm bếp trong cùng bước trace.
  - SDXL `<NỘI DUNG>`: `(a round chubby teapot with matte celadon teal glaze:1.35), soft unglazed-looking matte surface, a tiny cream crescent moon painted on its side, lid closed, short spout, small loop handle, standing alone`
  - Âm thêm: `kettle, wire handle, metal handle, cup, saucer, tray, fruit, oranges, orange fruit, carrot, vase, jug, second teapot, chimney, brick oven, green stove, flowers, lilac flowers, bowls, (iron stove, oven, oven door, stove door, chimney pipe, flames, fire, metal:1.3)`
  - Qwen: câu dưới đặt **trước** câu trace của `_phong-cach.md`. Đầu vào Qwen là ảnh SDXL đã cắt (BiRefNet), gỡ màu nền ở mép, co alpha 2 px, đặt trên nền phẳng `#2E5E49` 1024×1024: `Place the teapot on top of a small round clay charcoal stove of soft muted cool grey stone (a light grey with a barely visible mauve cast, mostly grey), a little wider than the teapot and about as tall as the teapot, mottled uneven watercolor washes with paper grain like the teapot, darker slate grey on the lower right, a small arched opening at the front with a few dim glowing red-orange embers and no flames; the stove is painted in exactly the same loose soft matte watercolor style as the teapot, not flat, not purple, not lavender; the teapot and stove together are about as wide as tall.`
  - Chữ "lilac" làm bếp tím đậm như hoa oải hương; chữ "grey" một mình làm bếp xám xanh. "Grey with a barely visible mauve cast" cho trung bình (165, 150, 149): ấm hơn mục tiêu `#A79FB0` (167, 159, 176), kênh xanh dương thấp hơn 27; trên ảnh bếp đọc như kem có mảng mauve và xám.
- **TRAM-02:** `a low row of three round tea bushes #6FBF8A #2E5E49 with fresh pale tips, a small woven straw basket #C9A26E in front of them, empty`
- **TRAM-03:** `a chubby round clay cooking pot with a wooden lid on a small lilac-grey stone stove, a little bowl of strawberries beside it, red only on the berries, the pot mid value, no pink pot`
- **TRAM-04:** `a round lilac-grey stone mortar #A79FB0 with a chunky wooden pestle #A8714F resting in it, a few soft lilac petals inside`
- **TRAM-05:** `a small round domed clay oven #B98C66 #8A6352 with a little arched wooden door closed, a basket of chestnuts beside it, a tiny glow of carrot fire at the door seam`
- **TRAM-06:** `a cosy round straw beehive skep #C9A26E on a short wooden stand #A8714F, a small honey jar beside it`
- **TRAM-07:** `a small wooden tea stall #A8714F #6E4A44 with a rounded cloth awning in cream and muted soft blue stripes, a counter with two cups of milk tea, one small paper lantern hanging from the awning`
- **TRAM-08:** `a round glass jar on a small wooden stand, filled with a few soft golden star motes #FFC866 painted dim, a cork stopper, a tiny butterfly net leaning against it`
- **TRAM-09:** `a small arched wooden trellis #A8714F with leafy vines #6FBF8A and round muted lilac grapes hanging, a small basket at its foot`
- **TRAM-10:** `a tiny wooden bakery booth with a rounded roof #6E4A44, a tray of round golden mooncakes on the counter, a carved wooden mooncake mould`
- **TRAM-11:** `a small round lilac-grey stone spring basin #A79FB0 with dark clear water #2F4A6E, a bamboo spout pouring into it, a few blush petals floating`
- **TRAM-12:** `a small round wooden stargazing platform #A8714F with a chunky brass telescope on a tripod pointing up, a rolled star map beside it`
- **TRAM-13:** `a round lilac-grey stone tub of dark water with three lotus plants, round green leaves #6FBF8A and two closed pale blush lotus buds #F6A5B8`
- **TRAM-14:** `a small copper pot of amber malt candy on a clay stove, a wooden hook stand beside it, a tiny glow of coals`
- **TRAM-15:** `a small square paddy patch of golden sticky-rice stalks with soft drooping heads, a low earth rim around it`
- **TRAM-16:** `a small round wooden boat #A8714F floating, a tiny clay tea stove and kettle on board, one small paper lantern on a pole, the boat seen from the side and slightly above`

## Món (MON-xx), dùng trong UI và trên khay

| | |
|---|---|
| Loại | H, nền sinh `#8C96A8` (xanh xám) |
| Cỡ | 256×256 (vẽ ở 2× cho ô 128 đơn vị) |
| Có rồi, vẽ lại theo nét thỏ B | 9 món trạm pha chế: `product_am-tra, noi-mut, lo-banh, tra-sua, binh-sao, tiem-banh, dai-sao, lo-keo, thuyen-tra` |
| Chưa có | 7 món trạm nguyên liệu: `gio-la` (bó lá), `coi-hoa` (túi bột hoa), `to-mat` (hũ mật), `gian-nho` (thúng nho), `suoi-hoa` (chai nước hoa), `ho-sen` (bó sen), `ruong-nep` (bao nếp) (#141) |
| Tên tệp | `product_<id>.png` |

Dương: `{STYLE}, one small <MÓN>, simple readable silhouette, at most 3 colour areas, {VIEW34}` với nền `muted blue-grey`.

Âm: `{NEG}, plate, table, hands, rabbit`
