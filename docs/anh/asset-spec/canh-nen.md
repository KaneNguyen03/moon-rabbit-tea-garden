# Cảnh nền: cây, bụi, hàng rào, nấm, đá, đồ nhỏ, viền rừng, trời

Loại A trong `quy-trinh.md` (trừ trời là script). Chuẩn: art bible mục 13–17. Issue: #137 (cảnh nền), #163 (cụm cây viền đảo, ASSET-016), #148 (trời và viền xa), #169 (bố cục nửa dưới trống).

Mẫu chung: nền sinh `#2E5E49`, pivot Bottom Center, bóng `shadow_elip` (art bible mục 10), mỗi loại 2–3 biến thể để lặp không lộ. Dương `<NỘI DUNG>, {VIEW34}, {STYLE}` (nội dung trước, `_phong-cach.md`); âm `{NEG}, ground patch, grass under it, rabbit`. Sau SDXL là Qwen thin trace và cổng `cong-cu/do_net.py`. Không vẽ lá rơi, đom đóm, lấp lánh (hạt).

| Mã | Vật | Cao (thỏ) → px | Biến thể | Tên tệp | Issue | `<NỘI DUNG>` |
|---|---|---|---|---|---|---|
| CN-01 | Cây tán tròn | 3,0 → 1344 | 3 dáng (tròn, hai tán, nghiêng) | `decor_tree`, `_b`, `_c` | #137, #163 | xem dưới bảng |
| CN-02 | Bụi hoa | 0,8 → 360 | 3 | `decor_bush`, `_b`, `_c` | #137, #163 | `a round soft shrub #6FBF8A #2E5E49 with a few tiny blush #F6A5B8 and cream flowers` |
| CN-03 | Hàng rào thẳng | 0,6 → 272 | 1 | `decor_fence` | #137 | `a short low wooden picket fence section #A8714F, three rounded posts joined by two rails, slightly crooked` |
| CN-04 | Hàng rào góc | 0,6 → 272 | 1 | `decor_fence_goc` | #137 | `a low wooden fence corner, two short sections meeting at a rounded post` |
| CN-05 | Cổng rào nhỏ | 0,9 → 404 | 1 | `decor_fence_cong` | #137 | `a tiny wooden garden gate with a rounded top arch between two posts, closed` |
| CN-06 | Nấm | 0,3 → 136 | 2 (một cây, cụm ba) | `decor_mushrooms`, `_b` | #137 | `a little cluster of round-capped mushrooms, muted carrot caps with cream spots, cream stems` |
| CN-07 | Đá nhỏ | 0,3 → 136 | 2 | `decor_stones`, `_b` | #137 | `two or three smooth rounded lilac-grey stones #A79FB0 #6E6680 with a little moss` |
| CN-08 | Gốc cây | 0,4 → 180 | 1 | `decor_stump` | #137 | `a short round tree stump #A8714F with visible rings on top and a small moss patch` |
| CN-09 | Bàn trà gốc cây | 0,6 → 272 | 1 | `decor_teatable` | #137 | `a low tree-stump table with a tiny teapot and two cups on top, two small stump stools` |
| CN-10 | Bồn hoa | 0,5 → 224 | 2 | `decor_bon-hoa`, `_b` | #137 | `a low wooden planter box #A8714F full of small lavender and blush flowers` |
| CN-11 | Giỏ, khay, đồ dùng quanh trạm | 0,3–0,5 → 136–224 | 4 (giỏ, khay, bao, chổi) | `decor_do-<tên>` | #146 (ô đất "đầy") | `a small <giỏ đan / khay gỗ / bao vải / chổi rơm>` |
| CN-12 | Lau sậy và lá sen bên ao | 0,6 → 272 | 2 | `decor_lau`, `decor_la-sen` | #137 | `a clump of soft reeds and cattails`, `two round lily pads with one closed blush bud` |

**CN-01, sau pha 0 lượt 2** (`docs/anh/pha0/`). Cây chưa qua cổng nét: 0 trên khoảng 45 lần trace. Prompt dưới cho đúng dáng, màu và cao 1344 px; nét Qwen thì chưa ổn định.
- SDXL 896×1536, `<NỘI DUNG>`: `(one single chubby round storybook tree:1.3), (a big soft round cloud-like canopy of moss green and deep leaf green:1.3) lit upper-left, (a short sturdy warm plum-brown wooden trunk standing directly on the ground:1.2), a few tiny blush pink blossoms, the whole tree from the canopy top to the trunk base filling the picture height`
- Âm thêm: `ground ball, earth ball, floating, roots, root ball, pot, mound, island, several trees, forest, bonsai, cream canopy, beige canopy, pink canopy`
- Qwen trace trên ảnh SDXL gốc (không cắt), đặt vừa khung 1152×1984. Cây cao 1300–1700 px trong khung, nên thu về 1344 không phải phóng to. Khung 832×1216 cũ chỉ cho cây cao 1044–1152 px.

## CN-20 … CN-22 — Viền rừng ba lớp (phía sau đảo)

| Mã | Lớp | Cỡ | Màu | Ghi chú |
|---|---|---|---|---|
| CN-20 | gần: cụm cây CN-01 đặt thành hàng | dùng lại CN-01 | như CN-01 | đặt theo mép sau đảo |
| CN-21 | giữa: dải khối tán lặp ngang | 2048×512 | `#2E5E49`, ít chi tiết | loại C, lặp ngang |
| CN-22 | xa: bóng rừng và đồi | 2048×512 | `#1B1E45` pha 40 % `#2E5E49`, không nét | loại C, lặp ngang; thay `bg_trees`, `bg_hills` |

Dương CN-21: `{STYLE}, a seamless horizontal band of soft rounded tree canopies in deep leaf #2E5E49, simple shapes, no trunks visible, low detail, straight side view`.
Dương CN-22: `{STYLE}, a seamless horizontal band of distant rolling hills and soft forest silhouettes in night blue #2A3550, no outline, very low contrast, straight side view`.
Âm: `{NEG}, individual detailed trees, houses, sky, moon`.

## CN-30 … CN-32 — Trời (ASSET-014 đã spec)

Giữ spec `design/assets/specs/troi-hud-25d-assets.md` ASSET-014: trời là gradient script (✅ chế độ nhẹ), trăng 512×512 và tấm sao 1024 lặp. Sửa duy nhất: nét trăng theo thỏ B (không nét, mép màu nước mềm).
