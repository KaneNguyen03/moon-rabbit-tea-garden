# Pha 0 lượt 3: cổng nét và visual-critic-gate

Lượt 2 (`../luot2/README.md`) chỉ có trạm ấm trà qua. Sau QA của PR #267, đèn đá chấm lại là REJECTED vì vân nứt (`docs/anh/qa/pha0-ab/luot3/README.md`). Lượt này sửa đèn đá và cây theo cùng cách B (SDXL rồi Qwen thin trace), chấm bằng `docs/anh/asset-spec/cong-cu/do_net.py`.

| Vật | Bảng | Ảnh chọn | Cổng nét | visual-critic-gate |
|---|---|---|---|---|
| TRAM-01 trạm ấm trà | [`bang-pha0-luot3_tram-am-tra.png`](bang-pha0-luot3_tram-am-tra.png) | B 141003 | ĐẠT: 3,0 px, phủ 78 % | APPROVED |
| DEN-02 đèn đá | [`bang-pha0-luot3_den-da.png`](bang-pha0-luot3_den-da.png) | B 143001, đá đổi màu bằng Qwen (seed 75003) | ĐẠT: 2,98 px, phủ 94 % | **REJECTED** khi chấm lại: vân nứt trên mái và đế (`quy-trinh.md` §3); màu và nét đúng |
| CN-01 cây (2,8 thỏ) | [`bang-pha0-luot3_cay.png`](bang-pha0-luot3_cay.png) | B 142109, tán đổi màu bằng script | ĐẠT: 4,0 px, phủ 73 % | APPROVED |

Ảnh chọn ở `chon/`:
- ảnh, kèm `.txt` (prompt, seed, cách làm), `.workflow_api.json` và `.do_net.json` (kết quả cổng);
- đèn đá có thêm workflow của lượt trace (`_trace`);
- cây có thêm tệp của ảnh SDXL (`cay_A_142109`).

Gate: `docs/anh/qa/pha0-ab/luot3/`.

## Đèn đá: màu đá

SDXL cho đá xám ô liu dù prompt có viết gì:

| Cách | Kết quả |
|---|---|
| Có chữ "lilac" | đá tím |
| Không có chữ "lilac" | đá xám xanh |

Cách làm được: một lượt Qwen đổi màu chỉ phần đá, chạy trên ảnh đã trace ("light cool grey with a faint violet tint, like #A79FB0…", câu đầy đủ ở `den-va-anh-sang.md` DEN-02). Rồi ghép có mặt nạ: chỉ lấy điểm Qwen bên trong vật, co 4 px. Nét ngoài đã qua cổng vì thế giữ nguyên.

| | 143001 | 143002 |
|---|---|---|
| Seed Qwen đã thử | 75001, 75002, 75003 | 75001, 75002 |
| Qua cổng sau đổi màu | 3/3 | 1/2 |
| Màu trung bình | (171–174, 154–163, 174–183) | |

Mục tiêu `#A79FB0` là (167, 159, 176). Chọn seed 75003 vì giữ nhiều mảng sáng tối màu nước nhất.

## Cây: 2,8 thỏ

Theo coordinator, cây mẫu cao **2,8 thỏ = 1254 px** (nguồn 1256, bội số 4). 2,8 vẫn trong khoảng 2,8–3,2 của art bible mục 15. Lý do và hướng 1344 px sau này đã ghi ở art bible mục 15 và `canh-nen.md` CN-01.

1. **Thu cũ về 1254 không đủ.** Khoảng 70 lần trace cây của lượt 2 thu về 1254: 0 qua cổng. Hầu hết có viền sticker, không chỉ sai cỡ.
2. **Trace ở khung 896×1536**, chính khung SDXL. Prompt cũ: 2/20 seed qua (142011, 142014), nhưng tán màu kaki (119, 116, 85), hỏng màu ở gate.
3. **Prompt lá xanh** (`fresh moss green leaves` + âm `khaki, olive, beige…`): 5/10 seed qua cổng (142102, 142103, 142106, 142108, 142109). Tán vẫn xanh xám (khoảng 122, 133, 103).
4. **Đổi màu tán bằng Qwen có mặt nạ:** Qwen vẽ thêm viền xám quanh tán, 5/5 ảnh hỏng cổng vì viền sticker. Bỏ.
5. **Đổi màu tán bằng script** (`../scripts/recolour_script.py --trunk-from=0.79`):
   - điểm lá (sắc 33–170°, không phải nét) về dải `#6FBF8A` → `#2E5E49` theo độ sáng;
   - phần dưới 79 % chiều cao về sắc gỗ ấm;
   - điểm nét không đổi, nên cổng vẫn qua.

   142109 sau đổi màu: tán (88, 119, 94), thân (108, 91, 79).

   Giới hạn: mức `--trunk-from` chọn bằng mắt cho từng cây. Đoạn thân giữa hai cụm tán vẫn hơi xanh.

## Chạy lại

Từ `D:\AI\poc-2026-11-28\13-pha0-ab\`:
- `scripts/gen3.py recolour` cho đèn đá;
- `scripts/gen3.py tree` cho cây ở khung 896×1536;
- khối lá xanh chạy bằng lệnh trong log của lượt này, prompt ở `canh-nen.md`;
- `scripts/recolour_script.py --trunk-from=0.79 <ảnh>_src.png` đổi màu tán;
- `scripts/board3.py scripts/do_net.py` dựng bảng.

Ảnh thô ở `r3/`.
