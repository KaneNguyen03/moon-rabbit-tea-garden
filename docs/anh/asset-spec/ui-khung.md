# Giao diện: khung 9-slice, thanh HUD, chip, nút, thanh tab, toast, viên tên, khung hướng dẫn

Loại G trong `quy-trinh.md`. Luật chữ, vùng chạm, tương phản: `ui-chu-va-bo-cuc.md`. Chuẩn: art bible mục 22, `design/art/art-bible.md` §3 và §7, `design/ux/hud.md`. Issue: #143 (khung, PR #154 đã có sáu chỗ trống `CardFrame`, `ButtonFrame`, `SlotFrame`, `BarFrame`, `HudFrame`, `TabFrame` trong `GameCatalog.FrameArt`), #170 (thẻ quà, "Xếp thỏ +"), #196 (tablet), #221 (khung hướng dẫn).

## Hướng nhìn chung

- Giữ nhận diện đã duyệt: **thẻ giấy kem có gờ đậm như nút kẹo**, nút cà rốt nổi. Thêm chất sách tranh: giấy có vân màu nước rất nhẹ, mép bo vẽ tay hơi không đều nhưng **sạch** (không mép xé răng cưa ở cỡ nhỏ), nét mép mảnh màu nâu mận như thỏ B (đề xuất, chờ Q1 và Q3).
- UI vẫn phẳng hơn thế giới để đọc nhanh: phần giữa mỗi khung gần như đặc, vân giấy ≤ 4 % độ sáng.
- Không viền sticker trắng, không gradient bóng nhựa, không bóng đổ đen dưới thẻ; "gờ" là một dải màu đặc `CardLip`, không phải bóng mờ.

## Thông số chung

| | |
|---|---|
| Vẽ ở | 2× đơn vị canvas, `Pixels Per Unit` 200 (canvas 100) |
| Nền sinh | `#8C96A8` (xanh xám) cho mọi khung; không sinh kem trên kem. Cắt theo mặt nạ bo góc vẽ bằng script, không BiRefNet (`quy-trinh.md` loại G) |
| Mép 9-slice | góc giữ nguyên, cạnh giữa trơn để kéo giãn; ghi border (trái, dưới, phải, trên) bằng px nguồn |
| Tô màu | khung có màu sẵn, vẽ không tint (PR #154: khi chỗ trống có sprite thì vẽ không tint và bỏ gờ phẳng) |
| Tên tệp | `Art/Ui/khung_<tên>.png` |

Dương chung (thay `<KHUNG>`):

```text
{STYLE}, a game UI frame: <KHUNG>, clean soft hand-painted edges, very subtle watercolor paper grain only in the middle, flat even middle area for text, thin warm brown-plum edge line, seen straight on, centered, plain flat muted blue-grey background
```

Âm chung (dùng `{NEG_UI}`, không dùng `{NEG}` vì `{NEG}` cấm "frame, border"):

```text
{NEG_UI}, torn jagged edges, ragged border, ornate, filigree, gold trim, bevel, emboss, glossy, drop shadow, text, icons inside, perspective
```

Nhiều khung đơn giản (thanh, chip, viên) làm bằng script nhanh và chắc hơn sinh AI: vẽ hình bo góc, phủ vân giấy lấy từ một ảnh SDXL đã duyệt, thêm nét mép. Cột "Cách" ghi cách đề xuất.

## Bảng khung

| Mã | Khung | Chỗ trống PR #154 | Ảnh nguồn | Border (px) | Cách | `<KHUNG>` |
|---|---|---|---|---|---|---|
| UI-K-01 | Thẻ (card, sheet) | `CardFrame` | 256×256 | 64,80,64,64 (gờ dưới dày hơn) | SDXL rồi cắt | `a rounded rectangle cream paper card #FFF4E0 with a thick soft darker cream lip along the bottom edge like a candy button` |
| UI-K-02 | Đầu sheet (tay kéo) | — | 256×96 | 64,0,64,48 | script | tay nắm bo tròn `CardLip` trên mép thẻ |
| UI-K-03 | Nút chính (cà rốt) | `ButtonFrame` | 256×128 | 56,64,56,48 | SDXL rồi cắt | `a chunky rounded pill button in carrot orange #FF9B4A with a lighter top edge and a darker carrot-ink lip along the bottom` |
| UI-K-04 | Nút phụ (kem) | `ButtonFrame` biến thể | 256×128 | như UI-K-03 | Qwen đổi màu UI-K-03 sang kem | |
| UI-K-05 | Nút tắt (chưa đủ) | biến thể | 256×128 | như UI-K-03 | script: UI-K-04 pha `Off` | chữ trên nó dùng `Ink`, không xám (#142) |
| UI-K-06 | Ô vật phẩm | `SlotFrame` | 160×160 | 40,40,40,40 | SDXL | `a small rounded square woven bamboo mat tile, light warm straw colour` |
| UI-K-07 | Thanh tiến độ (rãnh + ruột) | `BarFrame` | 256×48 ×2 | 24,0,24,0 | script | rãnh `Track`, ruột `Moss` có vân giấy; đốt tre nhẹ chia 4 |
| UI-K-08 | Viên tên, viên nhãn tối | — | 128×64 | 32,0,32,0 | script | viên bo tròn `Ink` 85 %, chữ `Paper`; dùng cho tên thỏ, "Còn thiếu…", nhãn World Space (#135) |
| UI-K-09 | Thanh HUD trên | `HudFrame` | 512×160 | 64,64,64,48 | SDXL | `a long rounded cream paper bar with a soft lip, wide and short` |
| UI-K-10 | Chip tiền / chip sự kiện | — | 192×80 | 40,0,40,0 | script từ UI-K-09 | chip kem có chỗ biểu tượng bên trái 64 đơn vị |
| UI-K-11 | Thanh tab | `TabFrame` | 512×192 | 80,64,80,64 | SDXL | `a wide rounded cream paper tab bar with a soft lip` |
| UI-K-12 | Đĩa tab đang mở | — | 160×160 | không cắt | SDXL | `a round raised cream paper disc with a carrot-orange thin rim, like a pressed candy` |
| UI-K-13 | Chấm đếm | — | 64×64 | không cắt | script | tròn `Carrot`, chữ `Ink` |
| UI-K-14 | Toast | — | 256×96 | 48,40,48,40 | script từ UI-K-01 | thẻ kem thấp |
| UI-K-15 | Thẻ quà / khoảnh khắc | — | 512×256 + ruy băng 512×96 | 80,64,80,96 | SDXL | `a cream paper card with a soft blush pink #F6A5B8 ribbon banner across the top, ribbon tails folded` |
| UI-K-16 | Bong bóng thỏ (zzz, nốt nhạc, gọi món) | — | 128×112 | 40,48,40,32 | SDXL | `a small round cream speech bubble with a short soft tail at the bottom left` |
| UI-K-17 | Lớp tối (scrim) | — | không ảnh | — | màu `Palette.Scrim` | |
| UI-K-18 | Khung hướng dẫn: đèn rọi tròn | — | 512×512 | không cắt | script `cong-cu/den_roi.py` | xem dưới |
| UI-K-19 | Khung hướng dẫn: vòng sáng | — | 256×256 | không cắt | script `cong-cu/den_roi.py` | vòng trắng mép mềm, game tô `#FFC866`; nét mảnh có quầng để không thành viền sticker trên lỗ lớn; nhịp thở bằng DOTween |
| UI-K-20 | Bàn tay chỉ | — | 256×256 | — | SDXL loại H | `a chubby cream bunny paw pointing with one soft finger, watercolor` (thay `icon_hand` placeholder) |

## UI-K-18 — Đèn rọi hướng dẫn (thay khung vuông hiện tại; chủ dự án chốt 29/11, Q7)

Hiện tại (`TutorialView.cs:33`) lớp tối là **bốn hình chữ nhật** quanh một lỗ vuông, nên chỗ được chỉ là một ô vuông cứng (ảnh `docs/anh/ke-hoach-ui-art/ban-web-webgpu.png`, quanh thỏ ở ấm trà). Đã chốt (Q7, code ở #221):

- Một sprite mặt nạ tròn mềm: tâm trong suốt, mép mềm 40 % bán kính, ngoài là `Palette.Night` 55 % (art director, #221). Hình theo thứ cần chạm (coordinator quyết định ngày 26/12 sau khi QA trả PR #302: elip 1,4:1 quanh nút rộng rọi luôn nút khoá bên trên và thanh tab, vòng cắt qua tên tab):
  - Trạm, tấm đệm, tab: giữ đèn **tròn**. Tab rọi cả hình lẫn tên và số đếm (đường kính 224); trạm rộng thêm 22 × 100, tấm đệm (kể cả dấu +) thêm 100 đơn vị.
  - Nút: chữ nhật bo góc mềm (góc 50), rộng hơn nút 40 đơn vị; bỏ giới hạn 1,4:1.
  - Thứ cần chạm sáng trọn; vòng luôn nằm trong màn; đầu ngón tay nằm trên thứ cần chạm, bàn tay không che tên hay số đếm. Ở tab, bàn tay ở phía trên bên trái.
  - Thứ cần chạm bị tấm hay thẻ che (#306): đèn tròn chỉ nút đóng, rộng hơn nút 30 đơn vị, bàn tay ở phía dưới bên trái; mở đường rồi mới chỉ thứ cần chạm.
- Vòng sáng UI-K-19 trên mép lỗ, nở đều 6 đơn vị mỗi phía, nhịp thở 1,2 s (DOTween, tắt khi Giảm chuyển động).
- Bàn tay UI-K-20 thay `icon_hand`: lưu `Art/Final/icon_hand.png` (seeder tự lấy thay hình giữ chỗ), đầu ngón trỏ ở (0,62; 0,97) của ô 256×256, ngón thẳng lên; game nghiêng 30° về phía lỗ. Lệnh sinh: `docs/anh/po-221/scripts/ban_tay.py`. **Đã thử hai vòng ngày 26/12, chưa hình nào đạt** (`docs/anh/po-221/bang-ban-tay.png`): vòng 1 (SDXL) vẽ ra cả con thỏ; vòng 2 (Qwen tô lên hình bàn tay vẽ sẵn) đúng dáng và qua cổng nét, nhưng là bàn tay người có móng, không có lông thỏ B. Game còn dùng hình giữ chỗ; vẽ tiếp ở [#305](https://github.com/KaneNguyen03/moon-rabbit-tea-garden/issues/305).
- Ra: `Art/Ui/huong-dan_den-roi.png` 512×512 (script, ✅ chế độ nhẹ), `huong-dan_vong.png`.
- Code: thay bốn `_dim` bằng một `GuideLight` phủ màn: lưới chín ô từ cùng một ảnh đèn, góc giữ độ mềm, mép ảnh (đặc) kéo ra tới hết màn; không thêm `Update()`.

## Toast và thẻ quà (#170)

- Toast (UI-K-14): ngay trên khay món hoặc trên mép sheet đang mở, không ở giữa vùng chơi; chữ thân 36; tự tắt 3 s (tin không quan trọng), có thể vuốt bỏ.
- Thẻ quà (UI-K-15): tiêu đề trên ruy băng hồng là `Ink` (không cam trên kem, 2,04:1); vào 0,35 s, ở 1,5 s, ra 0,2 s như #170.
