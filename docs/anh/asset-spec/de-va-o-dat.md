# Đế trạm, ô chưa xây, ô khoá, chiếu xếp thỏ

Loại B trong `quy-trinh.md` (trừ cọc và biển là loại A). Chuẩn: art bible mục 10, 15, 16, 18. Issue: #169 (đế không đồng bộ), #138 (ô chưa xây, ô khoá, "Xếp thỏ +"), #170 (chữ "Add a rabbit" quá nhỏ).

## DE-01 … DE-04 — Họ đế trạm

| Mã | Kiểu | Hợp với trạm | Thay cho |
|---|---|---|---|
| DE-01 | đất nện viền sỏi | trạm hái lượm (luống chè, cối, ruộng nếp) | `Final/pad_dat.png` |
| DE-02 | sàn gỗ tròn | quầy, tiệm, lò | `pad_san-go.png` |
| DE-03 | vòng đá phẳng | ấm, bình sao, đài sao | `pad_vong-da.png` |
| DE-04 | vòng cỏ hoa | suối, sen, tổ ong, giàn nho | `pad_hoa.png` |

| | |
|---|---|
| Loại | B |
| Cỡ | đường kính 1,6 thỏ = 1,84 m → **552 px**, ảnh 576×576 |
| Họ | đường kính lệch ≤ 10 %, độ sáng trung bình lệch ≤ 8 %, cùng nét mép, cùng độ sáng trung bình nằm giữa cỏ và kem |
| Pivot / bóng | Center, nằm đất. Không bóng (bóng thuộc vật đứng trên đế) |
| Mặt nạ | tròn 552 px, mép mềm 4 px |

Dương (img2img trên mặt nạ đã tô màu nền chính, denoise 0,6; đổi `<CHẤT LIỆU>`):

```text
{STYLE}, one round ground pad, a perfect circle, <CHẤT LIỆU>, the rim softly outlined with the thin warm brown-plum ink line, mid value: clearly darker than cream and clearly lighter than night, {VIEWTOP}
```

| Mã | `<CHẤT LIỆU>` |
|---|---|
| DE-01 | `packed warm earth #B98C66 in the centre to #8A6352 near the rim, ringed by small rounded lilac-grey pebbles #A79FB0, a few grass tufts creeping over the edge` |
| DE-02 | `a round deck of warm wooden planks #A8714F with darker gaps #6E4A44, a soft rounded rim board` |
| DE-03 | `flat rounded lilac-grey flagstones #A79FB0 #6E6680 fitted in a circle with moss #6FBF8A in the gaps` |
| DE-04 | `a soft patch of short moss #6FBF8A ringed with tiny blush #F6A5B8 and cream wildflowers` |

Âm: `{NEG}, ellipse, perspective, three-quarter view, objects on top, bright white stones, high contrast`

## DE-05 — Ô chưa xây (hai trạng thái)

| | |
|---|---|
| Loại | B (đất xới, nằm đất) + A (cọc, dây, bao, biển: hình đứng ghép trên) |
| Issue | #138 |
| Cỡ | đất xới: 552 px như đế. Cọc + dây: 0,6 thỏ → 272 px cao. Bao vật liệu: 0,4 thỏ → 180 px. Biển giá: 0,5 thỏ → 224 px |
| Trạng thái | (a) chưa đủ tiền: cọc trơn; (b) xây được: thêm ruy băng `#FF9B4A` trên cọc + vũng sáng DEN-04 nhỏ. Giá nằm trên biển treo cọc, chữ là UI (World Space), không vẽ |
| Pivot / bóng | đất: Center. Cọc, bao, biển: Bottom Center, bóng elip |
| Tên tệp | `plot_dat-xoi.png`, `plot_coc.png`, `plot_coc-ruy-bang.png`, `plot_bao.png`, `plot_bien.png` |

Dương đất xới (loại B):

```text
{STYLE}, a round patch of freshly tilled soft earth #8A6352 with gentle furrows, a few tiny pebbles, grass edge creeping in, {VIEWTOP}
```

Dương cọc (loại A, nền `#2E5E49`):

```text
{STYLE}, four short rounded wooden stakes #A8714F joined by a soft sagging twine rope, standing in a square, a small blank wooden sign board hanging from one stake, {VIEW34}
```

Bản (b): Qwen trên ảnh cọc đã duyệt: "add a small carrot-orange #FF9B4A ribbon bow tied on the front stake" + câu bắt buộc.

Âm: `{NEG}, letters on the sign, numbers, barbed wire, metal`

## DE-06 — Ô khoá (trong vùng chưa mở)

| | |
|---|---|
| Loại | A |
| Issue | #138 |
| Cỡ | biển gỗ thấp có ổ khoá, 0,6 thỏ → 272 px |
| Màu | vẽ ở ánh sáng trung tính; cảnh tối (vùng chưa mở `#23374E`) làm nó chìm. Không alpha, không làm mờ |
| Tên tệp | `plot_khoa.png` |

```text
{STYLE}, a small low wooden sign post #6E4A44 with a round brass padlock #C9A25A hanging on it, rounded chubby shapes, {VIEW34}
```

Âm: `{NEG}, chains, skull, text, glowing`

## DE-07 — Chiếu xếp thỏ (hai trạng thái)

| | |
|---|---|
| Loại | B |
| Issue | #138, #170 |
| Cỡ | đường kính 0,8 thỏ = 0,92 m → 276 px, ảnh 288×288 |
| Trạng thái | (a) trống; (b) có thỏ rảnh: viền sáng `#FFC866` nhịp thở bằng Animator trên lớp sáng riêng (không vẽ dính) |
| Biểu tượng | thay chữ "+" bằng biểu tượng UI-B-15 (đầu thỏ +) trên World Space, chữ cạnh nó ≥ 32 đơn vị trên màn ở zoom mặc định (đề xuất Q6) (#170, `ui-chu-va-bo-cuc.md` §2) |
| Tên tệp | `pad_chieu.png`, `pad_chieu_sang.png` (lớp sáng cộng màu) |

```text
{STYLE}, a small round woven straw mat #C9A26E with a soft braided rim, seen from above, cosy, {VIEWTOP}
```

Âm: `{NEG}, bamboo frame, pink border, dashed line, wireframe`
