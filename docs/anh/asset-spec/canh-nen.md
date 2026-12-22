# Cảnh nền: cây, bụi, hàng rào, nấm, đá, đồ nhỏ, viền rừng, trời

Loại A trong `quy-trinh.md` (trừ trời là script). Chuẩn: art bible mục 13–17. Issue: #137 (cảnh nền), #163 (cụm cây viền đảo, ASSET-016), #148 (trời và viền xa), #169 (bố cục nửa dưới trống).

Mẫu chung: nền sinh `#2E5E49`, pivot Bottom Center, bóng `shadow_elip` (art bible mục 10), mỗi loại 2–3 biến thể để lặp không lộ. Dương `<NỘI DUNG>, {VIEW34}, {STYLE}` (nội dung trước, `_phong-cach.md`); âm `{NEG}, ground patch, grass under it, rabbit`. Sau SDXL là Qwen thin trace và cổng `cong-cu/do_net.py`. Không vẽ lá rơi, đom đóm, lấp lánh (hạt).

| Mã | Vật | Cao (thỏ) → px | Biến thể | Tên tệp | Issue | `<NỘI DUNG>` |
|---|---|---|---|---|---|---|
| CN-01 | Cây tán tròn | 2,8 → 1256 (3,0 → 1344 chờ trace từng mảnh, xem dưới bảng) | 3 dáng (tròn, hai tán, nghiêng) | `decor_tree`, `_b`, `_c` | #137, #163 | xem dưới bảng |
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

**CN-01, sau pha 0 lượt 3** (`docs/anh/pha0/luot3/`). **Cây mẫu cao 2,8 thỏ = 1256 px nguồn** (2,8 × 448 = 1254, làm tròn lên bội số 4), không phải 3,0. 2,8 vẫn trong khoảng 2,8–3,2 của art bible mục 15.

Vì sao không 1344: trace cả cây ở cỡ đủ cho 1344 px (khung Qwen 1088×1856 đến 1216×2112) cho nét không ổn định. Trên khoảng 45 lần trace:
- nét 1–15 px theo seed SDXL, seed Qwen và cỡ khung;
- khoảng một nửa có viền sticker;
- không ảnh nào qua cổng `do_net.py`.

Trace ở chính khung SDXL 896×1536 (gần cỡ Qwen quen, khoảng 1,4 MP) cho cây cao khoảng 1300–1500 px, thu về 1256 không phóng to. 2/20 seed qua cổng với prompt cũ, 5/10 với prompt lá xanh dưới.

**Giữ 1344 px làm hướng sau:** trace từng mảnh (tán, thân) ở khoảng 1 MP rồi ghép, khi cần cây cao hơn.

- SDXL 896×1536, `<NỘI DUNG>`: `(one single chubby round storybook tree:1.3), (a big soft round cloud-like canopy of fresh moss green leaves, light mint-moss green in the light and deep leaf green in the shadows:1.35) lit upper-left, (a short sturdy warm plum-brown wooden trunk standing directly on the ground:1.2), a few tiny blush pink blossoms, the whole tree from the canopy top to the trunk base filling the picture height`
- Âm thêm: `ground ball, earth ball, floating, roots, root ball, pot, mound, island, several trees, forest, bonsai, cream canopy, beige canopy, pink canopy, (khaki, olive, beige, tan, yellow leaves, brown leaves, autumn, dry, sepia:1.3)`
- Qwen trace (câu ở `_phong-cach.md`) trên ảnh SDXL gốc, khung 896×1536. Thu về 1256 px (bội số 4 của 1254). Cổng: `do_net.py --rabbits 2.8`.
- **Đổi màu tán bằng script** (✅ không GPU, `docs/anh/pha0/scripts/recolour_script.py`). Prompt lá xanh vẫn cho tán xanh xám (122, 133, 103), vì LoRA và IP-Adapter làm nhạt màu. Script đưa điểm lá (sắc 33–170°, không phải nét) về dải `#6FBF8A` → `#2E5E49` theo độ sáng. Phần dưới mức `--trunk-from` về sắc gỗ ấm. Điểm nét giữ nguyên, nên cổng vẫn qua.
- Đã thử đổi màu tán bằng Qwen có mặt nạ: Qwen vẽ thêm viền xám quanh tán, 5/5 ảnh hỏng cổng vì viền sticker. Không dùng.
- Pha 0 lượt 3: ảnh chọn 142109, sau đổi màu tán (88, 119, 94), thân (108, 91, 79). Nét 4,0 px, phủ 73 %. Gate APPROVED.

**CN-02, sau pha 1** (`docs/anh/pha1/`). SDXL không ra bụi:
- txt2img ra sen đá, cây, hay khối phẳng;
- img2img trên khối màu ra khối nhẵn không lá.

Cách làm được: Qwen sửa từ cây CN-01 đã trace (pha 0 142109, trước khi đổi màu tán):
- câu: `Turn this tree into one small low round flowering garden bush in exactly the same painting style: no trunk and no branches showing, just one chubby rounded mound made of the same soft clusters of leaves, a little wider than tall, sitting directly on the ground, lit from the upper left, with a few tiny blush pink and cream flowers dotted on it. Leave plenty of empty background around it.` cộng câu bắt buộc;
- 2/6 seed qua cổng;
- tán đổi màu bằng `recolour_script.py` như cây (giờ không đụng cánh hoa).

Ảnh chọn seed 78005. Biến thể `_b`, `_c` ở pha 2 làm cùng cách với seed khác.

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
