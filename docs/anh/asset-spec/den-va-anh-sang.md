# Đèn, vũng sáng, bóng

Chuẩn: art bible mục 10, 17. Issue: #147 (ánh sáng và bóng 2.5D), #168 (đèn không hắt sáng, đèn đá xanh lá), #187 (đèn đá viền rừng chưa có vũng sáng), #169 (đèn đá bị mép cắt).

## DEN-01 — Đèn lồng cột

| | |
|---|---|
| Loại | A, nền `#2E5E49` |
| Cao | 1,5 thỏ → 672 px; đèn treo ngang tầm tai thỏ |
| Lớp | (1) cột + khung đèn, giấy ở trạng thái tắt; (2) lớp giấy sáng riêng (cộng màu, tâm `#FFF4E0` ra `#FFC866`), bật theo giờ bằng dữ liệu, không bằng C# tween |
| Pivot / bóng | Bottom Center; bóng elip 1,3 × đế cột |
| Tên tệp | `decor_lantern.png`, `decor_lantern_sang.png` |

```text
{STYLE}, a slender wooden lantern post #6E4A44 with a small curved arm, a round paper lantern #FFF4E0 #F2D8A8 hanging from it at the top, a tiny moon motif on the paper, the lantern unlit, {VIEW34}
```

Âm: `{NEG}, glow, light rays, flame visible, metal pole, street lamp`

Lớp sáng: Qwen trên ảnh đã duyệt "make only the paper lantern glow softly warm from inside, cream centre to #FFC866 edge, no light rays, no halo outside the paper" rồi tách phần giấy bằng hiệu ảnh (✅ script).

**Pha 1** (`docs/anh/pha1/`). SDXL txt2img không ra đèn này: 12/12 ảnh ra đèn bão kim loại, hoặc quả cầu treo trên cành. Cách làm được:
- **Khối màu trước:** script vẽ cột cong và quả giấy (`docs/anh/pha1/scripts/blockout.py`).
- **SDXL img2img** denoise 0,7, nội dung đi trước, khung 896×1536: `(a tall slender warm plum-brown wooden garden post bent at the top into a small hook like a shepherd's crook:1.35), (one round soft paper lantern, a chubby paper ball lantern, hanging on a short cord from the hook:1.3), pale warm cream paper with soft honey-beige shading and thin bamboo ribs, a tiny crescent moon painted on the paper, (the lantern unlit:1.2), the post stands straight up directly on the ground`.
- Âm thêm: `(metal lantern, oil lamp, hurricane lamp, glass, iron, brass, cage lantern, pagoda lantern, roof:1.3), tree, branch`.
- **Qwen trace** trên ảnh img2img: 2/3 seed qua cổng.
- **Giấy đổi màu bằng script** về `#FFF4E0` → `#F2D8A8`, giữ nét (`recolour_paper.py`): giấy SDXL có mảng hồng.
- **Lớp sáng:** Qwen (câu `LIT` trong `pha1.py`) rồi ghép khớp khung giấy, vì Qwen dịch giấy vài điểm ảnh (`layers.py`). Ảnh chọn 151022 + 77002.

## DEN-02 — Đèn đá

| | |
|---|---|
| Loại | A |
| Cao | 0,8 thỏ → 360 px |
| Lớp | thân đá + lớp ô cửa sáng `#FFC866` riêng. **Không ánh xanh lá** (hình hiện có `decor_den-da` sai mục 17) |
| Tên tệp | `decor_den-da.png`, `decor_den-da_sang.png` |
| Dùng thêm | ô màu đèn trong cửa hàng (PR #154 tô màu theo đèn đá này), nên lớp thân phải đọc được ở 64 px |

```text
(a small chubby japanese stone garden lantern carved from lilac-grey granite:1.35), cool grey stone with a faint lilac tint, (no green on the stone:1.2), (a little dark square window in the top part, unlit, dark inside:1.25), a rounded stone cap, short and squat, {VIEW34}, {STYLE}
```

Âm: `{NEG}, lit window, glowing window, light inside, candle, flame, fire, metal lantern, glass, cream stone, beige stone, sandstone, wooden lantern, pagoda roof, tall pagoda, green glow, moss, green stone, jade, cracks, sharp corners`

Qwen trace trên ảnh SDXL gốc, khung 1024×1024 (pha 0 lượt 2: 3/6 seed qua cổng nét). SDXL cho đá xám ô liu (124, 119, 108), không phải lilac-grey `#A79FB0`. Có chữ "lilac" thì đá tím; bỏ đi thì đá xám xanh. Không dùng chữ "lilac" trong prompt SDXL.

**Bước đổi màu đá (sau trace, bắt buộc cho DEN-02 đến khi SDXL tự ra đúng màu).** Một lượt Qwen trên ảnh trace với câu dưới, seed 75001–75003. Sau đó ghép có mặt nạ: lấy điểm Qwen chỉ bên trong alpha của ảnh trace co 4 px, nên nét ngoài đã qua cổng giữ nguyên. Rồi qua cổng `do_net.py` lại. Pha 0 lượt 3: ảnh chọn 143001 + seed 75003 ra (171, 154, 174), gần `#A79FB0`; nét 2,98 px, phủ 94 %; gate APPROVED (`docs/anh/pha0/luot3/`).

```text
Change only the colour of the stone: paint all of the stone a light cool grey with a faint violet tint, like #A79FB0 in the light and #6E6680 in the shadows, with no green and no olive. Keep exactly everything else: the same shapes, the same thin warm brown-plum ink lines, the same soft watercolor washes and paper grain, the dark unlit window, and the same plain flat muted dark green #2E5E49 background.
```

## DEN-03 — Đèn lồng dây (treo giữa hai cột, tuỳ chọn)

| | |
|---|---|
| Loại | A |
| Cỡ | dải 2 thỏ rộng → 896×336 |
| Lớp | dây + 4 đèn tắt; lớp giấy sáng riêng |
| Ghi chú | chỉ làm nếu bố cục #169 cần lấp khoảng trên lối đi; quyết định ở pha 4 |

## DEN-04 — Vũng sáng đèn trên cỏ

Đã có (làm bằng script, không AI): `docs/anh/2-5d-mau/vung-sang-den.png` trên nhánh PR #171 (512×512, cộng màu, tâm `#FFF4E0` ra `#FFC866`, alpha tâm ≤ 45 %, bán kính 1,5 thỏ). Pha 0 chép vào `Art/Garden25D/Light/`. Mỗi đèn lồng, đèn đá (kể cả đèn đá viền rừng, #187) và ô chưa xây "xây được" (DE-05b, bán kính 0,8 thỏ) có một vũng.

## DEN-05 — Bóng elip dưới chân

Đã có (ASSET-012, `shadow_elip`). Giữ art bible mục 10. Màu bóng nhuộm về Night, không đen.

## DEN-06 — Quầng đèn (billboard cộng màu quanh giấy đèn)

Đã có (ASSET-010). Kiểm lại cỡ sau DEN-01 mới: quầng không lớn hơn 1,2 × bề ngang lồng đèn, để vũng sáng trên cỏ mới là thứ đọc được (#147).
