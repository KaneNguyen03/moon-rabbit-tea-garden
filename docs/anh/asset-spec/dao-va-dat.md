# Đảo, mặt đất, lối đi, ao

Loại B (nằm đất) và C (ô lặp) trong `quy-trinh.md`. Chuẩn: art bible mục 5, 8, 15, 16, 18. Mật độ hình nằm đất: **300 px mỗi mét** (1 thỏ = 1,15 m = 345 px). Camera nghiêng 40° tự làm phối cảnh, nên mọi hình ở đây **vẽ thẳng từ trên xuống**.

## DAT-01 — Mặt cỏ đảo (ô lặp)

| | |
|---|---|
| Loại | C |
| Issue | #146 (mặt đất 2.5D), #168 (cỏ lốm đốm) |
| Cỡ | 1024×1024 cho 3,4 m (như ô #129) |
| Lặp | 4 cạnh, Wrap Repeat |
| Thay cho | `Art/Ground/bg_grass.png` |
| Tên tệp | `Art/Ground/bg_grass.png` (giữ tên) |

Dương:

```text
{STYLE}, a seamless tileable painted watercolor lawn texture filling the whole square, base grass colour #3D8369 with very soft large patches of #44896F and #367A62, sparse small brush-stroke grass blades in moss #6FBF8A, at most 6 tiny cream specks, low contrast, calm, {VIEWTOP}
```

Âm: `{NEG}, flowers, stones, objects, high frequency noise, dots, speckles, seams, tiles visible, bright spots`

Kiểm: trung bình trên màn trong ± 10 % độ sáng và bão hoà của `#3D8369`; ghép 3×3 không thấy mối, không thấy lặp ở zoom xa.

## DAT-02 — Vách đảo (dải lặp ngang)

| | |
|---|---|
| Loại | C |
| Issue | #146 |
| Cỡ | 2048×256, lặp trái-phải |
| Màu | art bible mục 8: môi cỏ `#366F62`, khe tối `#2A2449`, vách sáng `#60424A`, vách tối `#453448`, đáy `#212047` |
| Tên tệp | `Art/Ground/bg_vach-dao.png` |

Dương:

```text
{STYLE}, straight side view of the thick earth edge of a floating grass island, seamless horizontally, filling the whole image, at the top a rounded grass lip #366F62 overhanging slightly with a dark gap #2A2449 under it, layered soft earth strata from #60424A to #453448 with a few embedded rounded stones and tiny root tendrils, fading to #212047 at the bottom edge
```

Âm: `{NEG}, brick, red brown, bright highlights, grass on top surface, sky, objects`

## DAT-03 — Mặt dưới đảo

Không vẽ: màu đặc `#212047` trên mesh (art bible mục 8). Ghi ở đây để không ai sinh nó.

## DAT-04 — Vành đất khoá và đất khoá ngoài vành

Không vẽ: màu dữ liệu trên mesh (`#31605C`, `#23374E`, art bible mục 5 và 8). Không sương, không vân mây.

## DAT-05 … DAT-08 — Lối đi (bộ mảnh ghép)

| Mã | Mảnh | Cỡ ảnh | Mép nối |
|---|---|---|---|
| DAT-05 | thẳng, dài 1 m | 300×200 (rộng lối 0,5 thỏ = 0,575 m = 172 px, cộng mép cỏ lấn) | hai đầu trái-phải ở giữa cạnh |
| DAT-06 | cong 90° | 300×300 | một đầu cạnh trái, một đầu cạnh dưới |
| DAT-07 | ngã ba | 300×300 | trái, phải, dưới |
| DAT-08 | đầu cụt tròn (trước đế trạm) | 200×200 | một đầu cạnh trái |

| | |
|---|---|
| Loại | B (mặt nạ trước, rồi img2img) |
| Issue | #146, #187 (lối tối thành chuỗi ban ngày) |
| Pivot | Center |
| Tên tệp | `Art/Ground/loi_<thang|cong|ba|cut>.png` |

Dương (img2img trên mặt nạ tô `#B98C66`, denoise 0,6):

```text
{STYLE}, a soft packed earth footpath, warm earth #B98C66 in the middle to #8A6352 at the edges, a few tiny lilac-grey pebbles #A79FB0, small grass tufts creeping over the soft edges, gentle watercolor texture, {VIEWTOP}
```

Âm: `{NEG}, perspective, road, bricks, stepping stones, straight hard edges, tree trunk, wood planks`

Kiểm: ghép 6 mảnh thành một vòng trên ô cỏ DAT-01 (script): không thấy mối, lối không đọc như thân cây (VERDICT spike), ban ngày và mưa cùng tông với nền (#187, cần Unity).

## DAT-09 — Ao có bờ

| | |
|---|---|
| Loại | B |
| Issue | #137 |
| Cỡ | 2,5 × 1,6 thỏ = 2,9 × 1,8 m → 864×552 |
| Lớp | (1) mặt nước + bờ đá (nằm đất); (2) lau sậy và lá sen là hình đứng loại A riêng (CN-12) để có chiều cao; gợn nước là hạt (HAT-07) |
| Pivot | Center |
| Tên tệp | `decor_pond.png` (giữ tên) |

Dương:

```text
{STYLE}, a small round-ish garden pond seen from above, deep night water #2F4A6E to #1E2C52, a soft cream reflection of the moon #FFF4E0 as a gentle smudge, a ring of flat rounded lilac-grey stones #A79FB0 #6E6680 around the edge, two lily pads in #6FBF8A, {VIEWTOP}
```

Âm: `{NEG}, bright saturated blue, cyan, fish, waves, perspective, reeds sticking up`
