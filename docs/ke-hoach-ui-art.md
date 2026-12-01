# Kế hoạch UI art cho bản 2.5D

28/11/2026, issue #215. Chủ dự án hỏi: "lập kế hoạch làm UI art". Tài liệu này là kế hoạch; chưa hình nào được vẽ. Luật hình: `docs/art-bible.md` (mục 13–22 mới, theo thỏ B). Những chỗ kế hoạch lệch ADR-0005, ADR-0006, ADR-0007 và luật 2 của `CLAUDE.md` nằm ở [ADR-0008](architecture/adr-0008-hinh-2-5d-theo-tho-b.md) (Proposed, chờ duyệt).

**Trạng thái quyết định (29/11):** chủ dự án chốt Q1 (nét nâu mận `#7E3F3C` cho hình thế giới và đồ; mực tím cho chữ, khung UI, bóng), Q6 (sàn 32, thân 36, số HUD 48, vùng chạm 126) và Q7 (đèn rọi tròn + vòng sáng + bàn tay thỏ), Q5 (các giống dùng chung hoạt ảnh thỏ B, đổi màu lông theo dữ liệu; giống tai cụp có clip riêng ở #164), và duyệt ADR-0008. Q4 (giấy phép LoRA) đã đóng. Q2, Q3 còn mở. Spec từng hình và prompt: `docs/anh/asset-spec/`. Quy trình theo loại hình: `docs/anh/asset-spec/quy-trinh.md`.

## 0. Tóm tắt

Thỏ B (thỏ mochi màu nước chủ dự án chọn ngày 28/11) thành chuẩn phong cách cho mọi hình. Mọi hình thế giới và UI được làm lại theo nét mảnh nâu mận của nó, sinh tại máy bằng ComfyUI, cắt nền không qua bước "làm sạch" của Qwen, nhập vào Unity với mipmap. Hoạt ảnh là khung sprite cắt từ video Wan 2.2. Làm một **lát mẫu** (một trạm đầy đủ, đất, đèn, cây, thỏ có hoạt ảnh) và để chủ dự án duyệt trước, rồi mới làm hàng loạt.

| Pha | Việc | Hình tĩnh (ước) | Clip | Issue | Chế độ nhẹ |
|---|---|---|---|---|---|
| 0 | Chốt chuẩn, công cụ, giấy phép, A/B lọc ảnh | 2 | 0 | #215 | phần lớn được |
| 1 | Lát mẫu: ấm trà trên đế, cỏ, vách, lối, đèn, cây, bụi, thỏ B đứng và làm việc | 12 | 2 | #146, #220 | không (cần GPU) |
| 2 | Thế giới lõi: 3 trạm mẫu còn lại, họ đế, ô chưa xây, ô khoá, chiếu thỏ, đèn đá, cây và bụi biến thể | 25 | 3 | #146, #163, #169, #138, #147 | không |
| 3 | 12 trạm còn lại và 16 món | 40 | 0 | #131, #141 | không |
| 4 | Cảnh nền: hàng rào, nấm, đá, đồ nhỏ, ao, viền rừng, trăng, sao | 22 | 0 | #137, #148 | không |
| 5 | Hoạt ảnh: vòng làm việc 12 trạm còn lại, đi, ngủ, vui | 15 khung đầu | 15 | #132, #139–#141, #220 | không |
| 6 | UI: khung 9-slice, thanh HUD, tab, chip, toast, thẻ quà, viên tên, khung hướng dẫn, biểu tượng | 44 | 0 | #142, #143, #170, #196, #221, #222 | khung vẽ bằng script: được |
| 7 | Giống thỏ và đồ sưu tầm: 76 chân dung, bùa, mũ, cá, đồ đặt | 112 | 0 | #164, #220 | không |
| 8 | Hạt Shuriken: một tấm 12 ô | 1 tấm (2 ô AI) | 0 | #136 | phần script: được |
| 9 | Toàn cảnh, hiệu năng, bản web | 0 | 0 | #148, #149, #200 | không |
| | **Tổng** | **khoảng 280** | **khoảng 20 (≈ 200 khung)** | | |

Mỗi hình sinh 4 seed, có hình phải sinh lại: khoảng 1 100 ảnh SDXL (12 s mỗi ảnh trên RTX 4070, tức khoảng 4 giờ GPU), khoảng 200 lần sửa Qwen (30–60 s), 20 clip Wan. Giới hạn thật là số vòng duyệt của người thiết kế và giờ PC rảnh, không phải thời gian sinh.

## 1. Mục tiêu (`game-designer-thinking`)

Năm câu hỏi của skill, trả lời cho việc làm lại hình:

1. **Ai và khi nào:** người chơi ngày 1 trong 10 giây đầu mở game trên điện thoại dọc, rồi người chơi ngày 7 ghé một phút để thu và nâng cấp.
2. **Cảm giác:** **ấm**. Mở game thấy một trang sách tranh đêm trăng, mắt dừng ngay ở con thỏ đang pha trà dưới đèn lồng.
3. **Vòng chơi:** vòng 30 giây (chạm, thu, nâng cấp) cần biết bấm vào đâu; vòng ghé thăm cần thấy điều mới (trạm mới, giống mới, đồ mới đẹp đến mức muốn sưu tầm). Hình đẹp phục vụ vòng dài: sưu tầm nhẹ (P4) và "vườn của mình" (P2).
4. **Chi phí cho người chơi:** mỗi nhãn, lớp phủ, viền dày là sự chú ý bị tiêu. Kế hoạch bỏ trước khi thêm: bỏ đĩa trống trên khay, bỏ khung vuông hướng dẫn, bỏ viền sticker.
5. **Bằng chứng:** ảnh qua phép thử xám 25 % (thỏ sáng nhất), `visual-critic-gate` `APPROVED`, chữ đo được ≥ sàn trên bốn cỡ máy, và một câu "đẹp" của chủ dự án trên lát mẫu.

**Ấm, yên, đọc được trên điện thoại nghĩa là** (đo được, dùng làm tiêu chí của mọi pha):

| Ý | Tiêu chí |
|---|---|
| Ấm | đèn lồng hắt vũng sáng thấy rõ trên cỏ; bóng nhuộm Night, không đen; giấy và lông kem là chỗ sáng nhất |
| Yên | tối đa 2 lớp phủ toàn màn; không mảng sữa đục; vignette ≤ 0,22 (`SceneOverlays.VignetteStrength`, đã qua gate ở PR #185); cảnh đứng yên khi người chơi không làm gì, trừ thỏ thở và vài hạt |
| Một tay vẽ | mọi hình đặt cạnh thỏ B không lộ là hai người vẽ; nét mảnh nâu mận, không viền sticker |
| Đọc được | chữ ≥ 12 sp cả trên máy 16:9 (32 đơn vị canvas); vùng chạm ≥ 48 dp (126 đơn vị); chữ 4,5:1; tối đa 4 nhãn trong vườn ở zoom mặc định |
| Thỏ là tâm | thỏ ở trạm là điểm sáng nhất trong ảnh xám 25 %; thỏ đủ to (đề xuất 150–170 px trên màn 1080×1920, hiện khoảng 110 px theo ADR-0007 mục 2) |
| Sắc nét | bản web khớp pixel thiết bị (#200/PR #201); hình có mipmap, không chập chờn khi kéo |

## 2. Hiện trạng (`game-design-review`)

Hai ảnh, cả hai là vườn 2D (vườn 2.5D còn sau cờ `Features.Garden25D`):
- **Ảnh 1**, chủ dự án chụp trên điện thoại ngày 28/11 ([chu-du-an-28-11.png](anh/ke-hoach-ui-art/chu-du-an-28-11.png)): bản build của PR #167 (WebGL 2), **trước** PR #185 (vignette 0,22, vũng sáng dưới đèn lồng, gộp 27/11 23:53) và PR #189 (lối đi, vũng đèn đá viền rừng, gộp 28/11 01:41). Theo #168, ảnh này đo được vignette 0,62.
- **Ảnh 2**, bản web WebGPU ([ban-web-webgpu.png](anh/ke-hoach-ui-art/ban-web-webgpu.png), 430×860, bước hướng dẫn 1/6), chụp từ worktree `republish-web` ở `fb21c25`, **sau** #185 và #189.

Phát hiện nào chỉ có ở ảnh 1 và đã sửa trên `main` thì ghi "đã sửa".

| # | Nguyên tắc | Thấy gì | Nguyên nhân | Sửa ở |
|---|---|---|---|---|
| 1 | N1 thứ bậc sáng | Chỗ sáng nhất là thẻ quà "Gift: Silver Bell" giữa màn và các thẻ HUD kem, không phải thỏ | thẻ quà đặt ở 70 % chiều cao (`FeelLayer`); thỏ nhỏ | #170; pha 6 (toast), Q2 (thỏ to hơn) |
| 2 | N4 đục mờ | Ảnh 1: cả cảnh tối, nửa dưới đục, viền đen dày. Ảnh 2: sáng hơn nhưng vẫn nhoè | ảnh 1: vignette 0,62 và quá 2 lớp phủ, **đã sửa** ở PR #185 (0,22, hai lớp). Ảnh 2: phần nhoè là #200 | #200 / PR #201; 2.5D theo #148 |
| 3 | Một tay vẽ | Thỏ màu nước cạnh nồi hồng vector viền dày, thỏ tím "Gạo" kiểu sticker, cỏ chấm như pixel | hình placeholder và hình nhiều đợt | pha 1–4, 7 |
| 4 | Đế đồng bộ | Hai trạm hai loại đế khác cỡ, khác độ tối | `pad_dat` và `pad_vong-da` | pha 2 (DE-01…04), #169 |
| 5 | N7 cỡ chữ | "Tea power 100", "Still need 10.2K", "Add a rabbit +", tên thỏ "Đậu", "Gạo" nhỏ hơn sàn | cỡ 22–26 đơn vị ≈ 9–10 pt; biển thu theo zoom | Q6, pha 6, #170 |
| 6 | Xoá thừa | Khay 5 đĩa gỗ trống nằm trên thanh tab: hai dải chiếm khoảng 20 % màn | khay luôn hiện | pha 6 (ẩn đĩa trống) |
| 7 | Ô khoá có chủ đích | Ô chưa xây là biển placeholder + viên "Still need" + bóng thỏ mờ: đọc như gỡ lỗi | `plot_sign` placeholder | pha 2 (DE-05, DE-06), #138 |
| 8 | Ánh sáng | Đèn đá phát ánh xanh lá (cả hai ảnh). Ảnh 1 chưa có vũng sáng dưới đèn | ánh xanh nằm trong hình `decor_den-da`, còn. Vũng sáng **đã sửa** ở PR #185 (đèn lồng) và PR #189 (đèn đá viền rừng) cho vườn 2D | pha 2 (DEN-02); vũng 2.5D ở #147 |
| 9 | Nhãn ≤ 4 | "zzz", "Đậu", "Gạo", nốt nhạc, "Still need", "Add a rabbit", "Guest!", "First week": hơn 4 nhãn | mỗi hệ thống tự thêm nhãn | pha 6 (viên UI-K-08 thống nhất); luật ba bậc của #135 (đã đóng) |
| 10 | Biểu tượng một kiểu | Tab "Rabbits" là hình thỏ minh hoạ chi tiết cạnh các biểu tượng phẳng | biểu tượng nhiều nguồn | pha 6 (UI-B-07…11) |
| 11 | Sắc nét | Bản WebGPU nhoè đều: chữ, sprite, HUD | canvas không khớp pixel, DPR khoá 2, UI thu nhỏ không mipmap | #200 / PR #201; mipmap ở `quy-trinh.md` §5 |
| 12 | Hướng dẫn | Chỗ được chỉ là một ô vuông cứng màu xanh (lỗ của bốn hình chữ nhật tối) | `TutorialView.cs:33` | pha 6 (UI-K-18…20), #221 |
| 13 | Khung web | Hai dải xanh đêm trên dưới khung 9:16 trên điện thoại dài | `style.css` ép 9:16 | ghi vào #200 (ngoài phạm vi hình) |
| 14 | Điểm nhấn | Màu cam chữ tiêu đề trên kem khó đọc (2,04:1) | `Carrot` trên `Card` | PR #160 |

Kết luận: ba lỗi lớn nhất là **lẫn phong cách** (3), **nhoè** (2, 11) và **chữ nhỏ** (5). Phần tối đục đã sửa bằng cảnh ở #185; phần nhoè còn lại là #200. Lỗi 3 cần làm lại hình theo một chuẩn, đó là lý do của kế hoạch này. Lỗi 5 cần một quyết định về cỡ chữ (Q6) trước khi vẽ khung UI, vì khung phải chứa chữ to hơn.

## 3. Quyết định cần chủ dự án và người thiết kế (làm trước)

| # | Câu hỏi | Đề xuất | Ai | Chặn |
|---|---|---|---|---|
| Q1 | Màu nét của mọi hình: giữ nâu mận của thỏ B (`#7E3F3C`) hay ép về mực tím `#3A2A4D` của art bible cũ? | **Đã chốt 29/11: nâu mận `#7E3F3C`** cho hình thế giới và đồ; mực tím `#3A2A4D` giữ cho chữ, khung UI, bóng. Gate (`cozy-watercolor-art`, `docs/kiem-dinh-do-hoa.md`, `visual-critic-gate`) chấm hình thế giới theo nâu mận. Lưu ý: nét của thỏ B do Qwen vẽ thêm (bước "thin trace", xem pha 0 A/B nét), không phải SDXL tự ra | chủ dự án | mọi pha |
| Q2 | Thỏ cao bao nhiêu trên màn ở zoom mặc định? | Đề xuất **150–170 px** (hiện khoảng 110 px theo ADR-0007 mục 2 và test `Garden25DStandTests`, hiện chỉ có trên nhánh `backup/agent-146-wip`; số 142 px của PR #171 là phép tính 124 px/m × 1,15 m, chưa trừ co `cos 40°`, nên bỏ). Đạt bằng giảm khoảng cách camera mặc định, tức sửa ADR-0006 (ADR-0008 mục 3), không đổi `rabbitMetres`. Cần khung Unity (lệnh §9) | chủ dự án, sau khung | pha 1 |
| Q3 | Khung UI vẽ tay đến đâu? | Thẻ kem có gờ như cũ + vân giấy nhẹ + nét mép nâu mận mảnh; không mép xé răng cưa | chủ dự án + người thiết kế | pha 6 |
| Q4 | Giấy phép LoRA màu nước `watercolor_v1_sdxl` | **Đã đóng 28/11:** tệp là của [ostris/watercolor_style_lora_sdxl](https://huggingface.co/ostris/watercolor_style_lora_sdxl), giấy phép **Apache-2.0** (cho dùng thương mại). Tệp trên PC: `D:\AI\downloads\models\loras\watercolor_v1_sdxl.safetensors`, 11 860 808 byte | — | không |
| Q5 | 76 giống thỏ trong vườn động thế nào? | **Đã chốt 29/11 ("Đồng ý (đề xuất)"):** các giống dùng chung hoạt ảnh của thỏ B, đổi màu lông theo dữ liệu (shader + mặt nạ lông); giống có bóng dáng khác rõ (ví dụ tai cụp) có clip riêng theo #164; phụ kiện vẫn qua `SpriteLibrary`; chân dung UI riêng từng giống bằng Qwen. Luật 2 của `CLAUDE.md` đã sửa cho phần lông; ADR-0008 mục 4 | chủ dự án | pha 5, 7 |
| Q6 | Cỡ chữ và vùng chạm | **Đã chốt 29/11:** sàn 32, thân 36, số HUD 48, vùng chạm 126 (bảng `ui-chu-va-bo-cuc.md` §2–3; đạt 12 sp và 48 dp cả trên máy 16:9). Code: #222 | chủ dự án | pha 6 |
| Q8 | Nét hình thế giới: SDXL một mình hay SDXL rồi Qwen "thin trace" (A/B nét pha 0)? | **Đã chốt 29/11: SDXL rồi Qwen thin trace**, kèm phép thử nét bắt buộc (`docs/anh/asset-spec/cong-cu/do_net.py`: 2,5–4,5 px ở 448 px/thỏ, phủ ≥ 60 % viền, không viền sticker). SDXL một mình không cho nét (0/12 ảnh qua). Bảng `docs/anh/pha0/` | chủ dự án | mọi hình loại A |
| Q7 | Hướng dẫn: đèn rọi tròn + vòng sáng + bàn tay thỏ thay ô vuông | **Đã chốt 29/11: có**, thay ô vuông (`ui-khung.md` UI-K-18 đến UI-K-20). Code: #221 | chủ dự án | pha 6 |

## 4. Các pha

Mỗi pha xong khi: hình qua kiểm `quy-trinh.md` §3, người thiết kế duyệt trên bảng, có khung Unity cỡ thật, `visual-critic-gate` `APPROVED`, nguồn ghi vào `design/assets/asset-manifest.md`.

### Pha 0 — Chốt chuẩn và công cụ

- Chủ dự án trả lời Q1, Q6, Q7: **xong 29/11** (Q2 sau khung Unity; Q4 đã đóng).
- **Duyệt ADR-0008** (hoặc từng mục): mục 1–3 trước pha 1, mục 4 trước pha 5. Viết lại #164 theo hướng mới (đã làm 28/11).
- **A/B nét: xong 29/11, chủ dự án chọn (b) SDXL rồi "Qwen thin trace"** (Q8). Nét của thỏ B là do Qwen vẽ thêm (`_chuan/tho-b-sach.workflow_api.json`). Kết quả:
  - SDXL một mình không cho nét: 0/12 ảnh qua phép thử.
  - "Qwen thin trace" giờ là bước bắt buộc của loại A (`quy-trinh.md` bước 3), gác bằng cổng `docs/anh/asset-spec/cong-cu/do_net.py`, có test trong CI.
  - Ba vật mẫu: ấm trà (TRAM-01), cây (CN-01, 2,8 thỏ) và **đèn đá DEN-02 thay cho đế**. Đế là hình loại B nằm đất: dựng từ mặt nạ, không cắt BiRefNet, không có viền ngoài để trace. Phép thử nét chỉ áp cho hình đứng loại A, nên dùng một hình đứng thứ ba có vũng sáng DEN-04 để thử luôn cảnh đèn.
  - Bảng: `docs/anh/pha0/`, lượt 1–3.
- Đổi tài liệu gate theo Q1: **xong 29/11** ở skill `cozy-watercolor-art` (§1, §4), `docs/kiem-dinh-do-hoa.md` (dòng `cozy-watercolor-art`), `design/art/art-bible.md` §4, §7, §8. Hình 2.5D mới chấm theo nét nâu mận và nhập có mipmap + Trilinear (ADR-0008 mục 5); hình 2D cũ giữ mực tím và Bilinear.
- Chép công cụ từ PR #171 (`cong-cu/*.py`, `vung-sang-den.png`) vào `docs/anh/asset-spec/cong-cu/` và `Art/Garden25D/Light/`; thêm phép đo nét theo thỏ B.
- Dựng `_chuan/style-ref.png` cho IP-Adapter.
- THO-01 thu về 448, THO-02 (3/4).
- A/B lọc ảnh trong Unity (§9 lệnh 2): chốt mục 11 art bible.
- **Chế độ nhẹ:** mọi bước trừ THO-02 và A/B nét (GPU), A/B lọc (Unity).
- Ra: 2 hình, khoảng 6 ảnh A/B nét, một quyết định nét (xong: B), một quyết định lọc, công cụ. Giấy phép mọi mô hình đã kiểm 29/11 (`quy-trinh.md` §6, `design/assets/asset-manifest.md`).

### Pha 1 — Lát mẫu (#146 trước)

Một góc vườn đầy đủ để chủ dự án nói "đẹp" hay "chưa" trước khi làm 270 hình còn lại.

- TRAM-01 ấm trà (3 trạng thái), DE-03, DAT-01, DAT-02, DAT-05, DAT-06, DEN-01 (2 lớp), CN-01, CN-02: 12 hình.
- THO-10 (thở), THO-11 ấm trà (pilot Wan ở `D:\AI\poc-2026-11-28\11-wan-video\` đang chạy): 2 clip.
- Đặt vào cảnh 2.5D của #146 (`Stands25D`, nhánh `backup/agent-146-wip`), chụp 1080×1920 và bốn cỡ máy.
- **Phụ thuộc:** pha 0 (gồm ADR-0008 mục 1–3 đã duyệt); phần code billboard của #146 để chụp. #146 và ADR-0007 hiện ở nhánh `backup/agent-146-wip`, chưa vào `main`: đây là rủi ro lịch lớn nhất.
- **Người duyệt:** người thiết kế (từng hình), chủ dự án (khung toàn cảnh).
- Nếu chủ dự án chê: sửa khối `_phong-cach.md` và lặp lại pha 1, không đi tiếp.

### Pha 2 — Thế giới lõi

- TRAM-02 giỏ lá (3), TRAM-07 quầy trà sữa, TRAM-03 nồi mứt (2, #163).
- DE-01, DE-02, DE-04 (cùng họ DE-03), DE-05 ô chưa xây (5 tệp), DE-06 ô khoá, DE-07 chiếu thỏ (2), DAT-07, DAT-08.
- DEN-02 đèn đá (2 lớp, hết ánh xanh lá), vũng sáng cho mọi đèn (#187).
- CN-01, CN-02 thêm hai biến thể mỗi loại (#163 ASSET-016).
- THO-11 cho ba trạm mẫu (3 clip).
- Khoảng 25 hình. Song song với pha 6 và pha 8.

### Pha 3 — Trạm còn lại và món

- 12 trạm TRAM-04…06, 08…16, mỗi trạm 1–2 trạng thái: khoảng 24 hình.
- 16 món: 9 vẽ lại, 7 mới (#141): 16 hình.
- Theo nhóm vòng làm việc: bếp (#139), sao và nước (#140), hái lượm (#141), để pha 5 làm hoạt ảnh theo đúng nhóm.

### Pha 4 — Cảnh nền và viền

- CN-03…12 (17 hình), CN-21, CN-22 (2 dải), DAT-09 ao, trăng, sao: 22 hình.
- Bố cục nửa dưới khung mở đầu (#169): đồ nhỏ CN-11 quanh trạm làm "ô đất đầy".

### Pha 5 — Hoạt ảnh

- THO-04 khung đầu cho 12 trạm còn lại + đi, ngủ, vui: 15 khung đầu, 15 clip, khoảng 150 khung sprite.
- **Phụ thuộc:** kết quả pilot Wan ở pha 1; hạ tầng Animator `StationWork` (#132, code); Q5 và ADR-0008 mục 4 (chốt 29/11).

### Pha 6 — UI

- Khung UI-K-01…20: khoảng 20 tệp, trong đó khoảng 9 làm bằng script (✅ chế độ nhẹ).
- Biểu tượng UI-B-01…21 (24 hình với 4 nghề).
- Khung hướng dẫn đèn rọi (UI-K-18…20).
- Cỡ chữ và vùng chạm (Q6) là một PR code riêng sau PR #160.
- **Phụ thuộc:** pha 0 (Q1, Q3, Q6); PR #160 (phông) và PR #154 (chỗ trống khung) gộp trước khi nhập hình. Có thể chạy song song với pha 1–4.

### Pha 7 — Giống thỏ và đồ sưu tầm

- 76 chân dung giống (THO-03), bắt đầu bằng 3 giống của #164; bùa 4, mũ 6 (+6 bản đội trên thỏ B), cá 6, đồ đặt khoảng 14.
- Khoảng 112 hình, chia nhiều lượt theo thứ tự người chơi gặp.

### Pha 8 — Hạt

- Một tấm 4×4 (`hat.md`), 10 ô bằng script (✅ chế độ nhẹ), 2 ô sinh AI (lá, cánh hoa). Prefab Shuriken là việc code của #136.

### Pha 9 — Toàn cảnh và kiểm

- Khung vườn đầy đủ có HUD, tab, hạt, ánh sáng, hậu kỳ (#148); bốn cỡ máy; vi, en, Chữ Lớn.
- Hiệu năng mobile với atlas mới (#149): ASTC, mipmap, draw call.
- Bản web sau PR #201: so sánh khung trước/sau trên cùng điện thoại.

## 5. Thứ tự và phụ thuộc

```
Q1 Q6 Q7 ─► Pha 0 ─► Pha 1 (lát mẫu, cần code #146) ─► chủ dự án duyệt ─┬─► Pha 2 ─► Pha 3 ─► Pha 5 (cần #132, Q5)
                  │                                                       ├─► Pha 4
                  │                                                       └─► Pha 7 (cần Q5)
                  ├─► Pha 6 UI (cần PR #160, PR #154 gộp)  ───────────────────────────┐
                  └─► Pha 8 hạt (script, bất cứ lúc nào)                               ├─► Pha 9
PR #201 (web nét) gộp trước khi chấm bất kỳ ảnh nào chụp từ bản web ───────────────────┘
```

ADR-0008 (mục 1–3) phải được duyệt trước pha 1, mục 4 trước pha 5, để code không làm theo kế hoạch mà lệch ADR-0005/0006/0007.

#146 đứng đầu vì nó dựng cảnh 2.5D để mọi hình được chụp ở cỡ thật; không có nó thì không duyệt được tỉ lệ và nét.

## 6. PR #171

**Nên thay (supersede), không cập nhật.** Lý do: mục 13 của nó lấy thỏ Kem làm chuẩn và mục 9, 11 (nét dày 2–3 px, không mipmap) đi ngược thỏ B; prompt của nó viết cho Antigravity (hết hạn mức tới khoảng 02/12) chứ không cho ComfyUI tại máy. Phần còn giá trị: mục 8, 10, 12, 14, 15, 17, 18 đã được giữ trong `docs/art-bible.md` của PR này; bảng kiểm kê và tấm "trước" vẫn đúng làm mốc; ba công cụ Python và `vung-sang-den.png` dùng lại ở pha 0. Đề xuất: sau khi PR này gộp, chép công cụ và vũng sáng sang (pha 0), rồi đóng #171 với một bình luận dẫn tới đây. PR này không sửa nhánh của #171.

## 7. Issue

Issue đã có, mỗi issue có bình luận dẫn tới spec của nó:

| Issue | Spec | Pha |
|---|---|---|
| #146 | `tram.md` TRAM-01, 02, 07; `dao-va-dat.md`; `de-va-o-dat.md` DE-01…04; `tho.md` | 1, 2 |
| #131 | `tram.md` TRAM-04…16 | 3 |
| #132, #139, #140, #141 | `tho.md` THO-04, THO-11; `tram.md` cột "Thỏ làm gì"; món | 3, 5 |
| #136 | `hat.md` | 8 |
| #137 | `canh-nen.md`, `dao-va-dat.md` DAT-09 | 4 |
| #138 | `de-va-o-dat.md` DE-05…07 | 2 |
| #142 | `ui-chu-va-bo-cuc.md` | 6 |
| #143 | `ui-khung.md`, `ui-bieu-tuong.md` | 6 |
| #147 | `den-va-anh-sang.md` | 2 |
| #148 | `canh-nen.md` CN-21, 22, trời | 4, 9 |
| #149 | `quy-trinh.md` §5 (nén, mipmap) | 9 |
| #163 | `tram.md` TRAM-03, `canh-nen.md` CN-01, 02 | 2 |
| #164 | `tho.md` THO-03 | 7 |
| #168 | `dao-va-dat.md` DAT-01, art bible mục 17 | 2, 9 |
| #169 | `de-va-o-dat.md` DE-01…04, `canh-nen.md` CN-11 | 2, 4 |
| #170 | `ui-khung.md` (toast, thẻ quà), `de-va-o-dat.md` DE-07 | 6 |
| #187 | `dao-va-dat.md` DAT-05…08, `den-va-anh-sang.md` DEN-04 | 2 |
| #196 | `ui-chu-va-bo-cuc.md` §1, §6 | 6 |
| #200 | `quy-trinh.md` §5 | 9 |

Issue mới (chỉ cho chỗ thật sự chưa có issue):
- **#220 Thỏ B làm chuẩn và đường hoạt ảnh Wan** (THO-01…14): chưa issue nào sở hữu việc thay thỏ Kem bằng thỏ B và đường image-to-video.
- **#221 Khung hướng dẫn đèn rọi** (UI-K-18…20): khung vuông của `TutorialView` chưa có issue.
- **#222 Cỡ chữ và vùng chạm theo pt thật** (`ui-chu-va-bo-cuc.md` §1–3): #142 lo phông và tương phản, #196 lo tablet; chưa issue nào lo việc 26 đơn vị chỉ là 10 pt trên điện thoại.

## 8. Người thiết kế làm việc với chúng ta thế nào

**Sửa prompt ở đâu.**
- Phong cách chung (một chỗ cho mọi hình): `docs/anh/asset-spec/_phong-cach.md`, các khối `{STYLE}`, `{NEG}`, `{VIEW34}`, `{VIEWTOP}` và cài đặt sinh.
- Nội dung từng hình: khối `text` của hình đó trong `docs/anh/asset-spec/<nhóm>.md` (ví dụ dòng `TRAM-05` trong `tram.md`).
- Sửa thẳng trên GitHub (nút bút chì, "Create a new branch" rồi mở PR nhỏ), hoặc bình luận đề xuất câu mới trong issue của pha. Worker gộp các PR prompt nhỏ, không cần Unity.

**Duyệt thế nào.**
- Mỗi lượt sinh, worker đính một bảng duyệt (ảnh đính trong bình luận, không commit: 4 seed mỗi hình trên cỏ, một ô cỡ thật cạnh thỏ B, một ô phóng 400 % ở mép) vào issue của pha.
- Người thiết kế trả lời **một dòng mỗi hình** theo mẫu:
  ```
  TRAM-05 seed 3: OK
  TRAM-06: SỬA — mái tổ ong to quá, nhỏ lại 20 %, bớt vàng
  CN-07: BỎ — dùng lại đá cũ
  ```
  `OK` = nhận seed đó; `SỬA` = ghi điều cần đổi bằng lời thường (worker chuyển thành prompt); `BỎ` = không làm hình này.
- Chủ dự án chỉ duyệt khung toàn cảnh ở cuối pha 1 và cuối mỗi pha (một câu "đẹp" hoặc điều chê).

**Phản hồi tới worker thế nào.**
- Bình luận có mẫu trên trong issue của pha là đầu vào. **Không có gì tự đọc bình luận**: người thiết kế (hoặc chủ dự án) báo cho điều phối Orca một câu "đã duyệt lượt <tên> ở #<issue>". Điều phối giao cho một worker: sửa khối prompt trong spec (commit ghi mã hình), sinh lại, đăng bảng mới trong cùng issue.
- Mỗi hình nhận ghi vào `design/assets/asset-manifest.md`: mã, seed, prompt, workflow, giấy phép, người duyệt, ngày.
- Điều gì người thiết kế nói lặp lại hai lần (ví dụ "bớt vàng") thì đưa vào `_phong-cach.md`, không sửa từng hình.
- Khi người thiết kế và luật art bible khác nhau: ghi cả hai vào issue; chủ dự án chọn; câu trả lời ghi vào art bible (`game-designer-thinking` §5).

## 9. Lệnh Unity để chạy khi PC rảnh (không chạy trong chế độ nhẹ)

Chạy ngoài sandbox Claude Code, từ một worktree trên ổ D. Trước hết xem gate có đang giữ không (cờ PC bận hiện `HOLD:`):

```bash
tools/unity-gate.sh status
```


```bash
export UNITY=/mnt/d/Unity/Editors/6000.6.10f1/Editor/Unity.exe
export UNITY_GATE_MAX_WAIT=1800
git -C /mnt/d/Projects/moon-rabbit-tea-garden worktree add --detach /mnt/d/Projects/mrtg-wt/uiart origin/main
cd /mnt/d/Projects/mrtg-wt/uiart
```

1. Mốc hiện trạng (2D và 2.5D), trước khi đổi hình:
   ```bash
   tools/shot.sh 115-phut-15-en 145-sau 30-buoc-1 105-tiem-goi
   ```
2. A/B lọc ảnh (pha 0): trên nhánh của pha 0, đổi `.meta` của ba hình thử theo ba cách ở `quy-trinh.md` §5, mỗi cách một lần:
   ```bash
   tools/shot.sh 145-sau
   ```
   Ghép ba ảnh `Logs/shot/145-sau.png` thành một tấm, phóng 200 % ở mái quầy và nét thỏ.
3. Lát mẫu (pha 1): cần cảnh `Stands25D` của #146 (nhánh `backup/agent-146-wip` hoặc khi #146 gộp); khung chụp do PR của pha 1 thêm vào `PreviewShot`, rồi `tools/shot.sh <khung>`.
4. Năm cỡ canvas cho UI (pha 6, #196, #222): 966×2147 (điện thoại hẹp nhất), 1080×1920 (16:9), 1138×1821 (tablet 16:10), 1200×1727 (iPad 10), 1247×1663 (iPad 4:3); khung chụp do PR của pha 6 thêm; chạy bằng `tools/shot.sh <khung>`.
5. Sau mỗi lần chạy: `git status`, rồi `git checkout -- ProjectSettings/ProjectSettings.asset Assets/Localization/LocalizationSettings.asset Assets/Settings/UniversalRenderPipelineGlobalSettings.asset Assets/VuonTra/Scenes/Garden.unity` và các `Assets/VuonTra/Art/Placeholder/bg_*.png.meta` nếu nhánh không cố ý đổi chúng.
6. Mỗi PR có hình mới: `tools/test.sh --changed`, rồi `tools/verify.sh --fast` trước khi gộp (`CLAUDE.md`).

## 10. Rủi ro

| Rủi ro | Dấu hiệu | Giảm |
|---|---|---|
| SDXL không giữ được phong cách thỏ B cho đồ vật | hình mới trông như ảnh minh hoạ khác | IP-Adapter với style-ref; lát mẫu duyệt trước; thêm hình đã duyệt vào style-ref |
| Nét mảnh mất ở cỡ điện thoại | thỏ và trạm nhoè vào cỏ | Q2 (thỏ to hơn); mipmap; tương phản mảng màu; nếu vẫn mất thì tăng nét lên 4–5 px nguồn bằng cách sinh lại, không bằng Qwen |
| Video Wan trôi mặt, nhấp nháy vân màu | khung lệch, màu chập chờn | khung đầu = khung cuối, clip ngắn, 8–10 fps, khử nhấp nháy; nếu pilot không đạt: trạng thái đồ vật đổi sprite + thỏ thở, bỏ động tác chi tiết |
| 76 giống quá nhiều | pha 7 kéo dài | đổi màu bằng shader (Q5); chân dung làm theo thứ tự người chơi gặp |
| Code làm theo kế hoạch mà lệch ADR đã duyệt | PR #146/#220 dựng thỏ khác ADR-0005/0007 | ADR-0008 duyệt trước pha 1 và pha 5; QA đối chiếu ADR |
| SDXL một mình không ra nét như thỏ B | A/B nét (a) không có nét | dùng bước "Qwen thin trace" đã đo; nếu cả hai hỏng thì xem lại Q1 |
| Chữ to hơn làm vỡ bố cục | test `TextFit` đỏ | PR riêng sau #160; chụp bốn cỡ máy |
| PC bận (chế độ nhẹ) nhiều giờ | không sinh, không chụp được | dồn việc script, prompt, duyệt vào giờ bận; GPU và Unity vào giờ rảnh |
