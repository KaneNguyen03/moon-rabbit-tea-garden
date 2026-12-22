# Pha 0: A/B nét

> **Quyết định 29/11:** chủ dự án chọn **B**, kèm phép thử nét bắt buộc. Phép thử đó giờ là cổng `docs/anh/asset-spec/cong-cu/do_net.py`. Lượt 2 (sửa prompt, sinh lại theo B, kết quả gate) ở [`luot2/README.md`](luot2/README.md). Phần dưới là lượt 1, giữ để so.

Kế hoạch: `docs/ke-hoach-ui-art.md` §4 "Pha 0", ý kiến QA C2. Câu hỏi: nét của thỏ B do Qwen vẽ thêm. Vậy hình thế giới có cần bước đó không?

- **(A)** SDXL base 1.0 + LoRA màu nước `watercolor_v1_sdxl` 0,75 + IP-Adapter Plus (thỏ B làm ảnh phong cách), không Qwen.
- **(B)** ảnh A đó, rồi Qwen-Image-Edit-2511 "thin trace" nâu mận, đúng câu ở `docs/anh/asset-spec/_phong-cach.md`, seed 74001 như thỏ B.

Ba vật theo asset-spec: TRAM-01 trạm ấm trà, CN-01 cây, DEN-02 đèn đá với vũng sáng DEN-04. Mỗi vật 4 seed mỗi cách, cắt nền BiRefNet `General`, gỡ màu nền ở mép, tràn màu mép 8 px, thu về cỡ art bible (448 px mỗi thỏ: 448, 1344, 360 px).

## Bảng (người thiết kế chọn ở đây)

| Vật | Bảng |
|---|---|
| TRAM-01 trạm ấm trà | [`bang-ab-net_tram-am-tra.png`](bang-ab-net_tram-am-tra.png) |
| CN-01 cây | [`bang-ab-net_cay.png`](bang-ab-net_cay.png) |
| DEN-02 đèn đá + vũng sáng | [`bang-ab-net_den-da.png`](bang-ab-net_den-da.png) |

Mỗi bảng có:
- ảnh chọn A và B ở cỡ nguồn thật cạnh thỏ B 448 px, trên cỏ `#3D8369`;
- cảnh cỡ thật trong game (thỏ 110 px, art bible mục 15) có bóng elip, và bản ×2;
- mép phóng 400 %;
- 4 seed mỗi cách, mỗi seed có số đo nét.

Ảnh chọn ở `chon/`: mỗi ảnh có prompt và seed (`.txt`), workflow ComfyUI (`.workflow_api.json`) và số đo (`.metrics.json`). Mọi ảnh khác (ảnh thô, ảnh cắt, các lượt thử) nằm ở `D:\AI\poc-2026-11-28\13-pha0-ab\` trên PC, mỗi ảnh có tệp đi kèm như trên.

## Đo nét

`scripts/process.py` quét từng hàng và cột từ mép hình vào trong, rồi đếm số điểm nét liền nhau. Có hai cách nhận điểm nét:
- **màu `#7E3F3C`**: gần màu nét của thỏ B;
- **nét ấm bất kỳ**: đỏ hơn và tối hơn phần bên trong, trong 6 px đầu. Cách này bắt được nét Qwen nhạt hơn, như ở cây.

Thỏ B đo được 3,0 px, phủ 96–97 % viền, khớp con số khoảng 2,9 px của art bible. Phép thử nét (art bible mục 9 và 21): 2,5–4,5 px ở 448 px/thỏ (tối đa 1,5 lần thỏ B) **và** phủ ít nhất 60 % viền, theo ít nhất một trong hai cách đo. Sai số khoảng ±1 px, nên mép phóng 400 % trên bảng mới là chỗ quyết.

| | A: phủ viền | A: đạt | B: nét, phủ viền | B: đạt |
|---|---|---|---|---|
| Ấm trà (4 seed) | 6–43 % | 0/4 | 3–7 px, 59–91 % | 2/4 (131003, 131004) |
| Cây (4 seed) | 3–23 % | 0/4 | 1,3–5,8 px, 1–82 % | 0/4 |
| Đèn đá (4 seed) | 0–44 % | 0/4 | 2–4 px, 45–97 % | 2/4 (133001, 133002) |

Ở cỡ thật (thỏ 110 px), nét thỏ B còn khoảng 0,74 px. Nét B còn 0,5–1,7 px. Độ tối của mép so với phần trong (tỉ lệ sáng mép/trong ở cỡ game, càng nhỏ mép càng rõ):
- thỏ B: 0,61;
- B: 0,43–0,88 trên ấm trà và đèn đá; 0,76–1,19 trên cây, vì nét nhạt;
- A: 0,68–0,94 trên ấm trà; 0,92–1,03 trên cây và đèn đá, tức mép gần như không tối hơn.

Art bible mục 9 ghi "trên màn khoảng 1–1,5 px". Con số đó chỉ đúng khi thỏ hiện 170 px (đề xuất Q2). Ở 110 px hiện nay, 2,5–4 px nguồn còn 0,6–1,0 px.

## Đề xuất: B, với điều kiện

**Chọn B ("Qwen thin trace" thành bước có tên của loại A).** Lý do:
1. A không cho nét. Trên 12 ảnh, nét ngoài phủ tối đa 44 % viền, không ảnh nào qua phép thử. Ở cỡ game, mép A lẫn vào cỏ. Thỏ B có nét liền mảnh, nên đặt cạnh nhau người xem sẽ thấy hai người vẽ.
2. B cho đúng kiểu nét của thỏ B (nâu mận, mảnh, hơi đứt) trên 4/12 ảnh, và gần đạt trên vài ảnh khác. Ở cỡ game, B đọc giống thỏ B nhất.
3. Bước B còn bỏ được nền thừa (đồi, bàn, đế đá) mà SDXL hay vẽ.

Điều kiện, vì B không ổn định:
- **Độ dày dao động theo seed (2–7 px).** Phép đo nét phải là cổng bắt buộc sau Qwen, như art bible mục 21 đã ghi: dày hơn 4,5 px thì bỏ. Hiện khoảng một nửa số ảnh qua.
- **Qwen vẽ thêm vân nứt trong hình** (tán cây, thân ấm, mái đèn). Cần thêm vào câu trace "do not add any lines inside the shapes, no cracks". Câu này chưa thử.
- **Phóng ảnh trước khi trace làm nét dày hơn, không mảnh hơn.** Thử B2 trên ấm trà: cắt sát vật, phóng lên khoảng 900 px rồi mới trace. Nét ra 6–8 px, nhiều vân nứt hơn, có quầng hồng. Bỏ cách này. Ảnh ở `D:\AI\poc-2026-11-28\13-pha0-ab\B2\`.
- **Qwen bỏ luôn phần đế/bếp** (với câu "remove any shadow under the object").

## Điều phát hiện thêm (không thuộc câu hỏi nét, cần người thiết kế xem)

- **Prompt theo `_phong-cach.md` nguyên văn cho ảnh hỏng.** IP-Adapter `style transfer` 0,55 với thỏ B làm tham chiếu kéo màu kem của lông thỏ vào mọi vật: ấm trà ra màu kem, không có bếp. Thứ tự prompt `{STYLE}` đi trước làm phần nội dung bị yếu. Lượt này dùng:
  - IP-Adapter `style transfer precise` 0,30;
  - nội dung đặt trước `{STYLE}`, các ý chính có trọng số `(…:1.3)`;
  - thêm prompt âm `table, shelf, wall, fruit, cup, hills, sky…`.

  Lượt thử nằm ở `D:\AI\poc-2026-11-28\13-pha0-ab\_trial\`. Cần sửa `_phong-cach.md` trước pha 1.
- **Ảnh tham chiếu `_chuan/style-ref.png`** (việc của pha 0): lượt này dùng thỏ B cắt nền đặt trên cỏ `#2E5E49`. Đặt trên giấy kem thì mọi ảnh ra nền kem.
- **Nội dung vẫn sai** ở cả hai cách (gate REJECTED cả sáu, xem `docs/anh/qa/pha0-ab/README.md`):
  - TRAM-01 không có bếp;
  - đèn đá màu kem, ô cửa sáng sẵn;
  - cây có khối cầu đất dưới gốc.
- **CN-01 cần 1344 px.** Khung SDXL 832×1216 chỉ cho cây cao 1044–1152 px. Cần sinh khung cao hơn hoặc thêm bước tăng độ phân giải; art bible cấm phóng to.

## Thời gian (RTX 4070)

SDXL 11–14 s mỗi ảnh, Qwen trace 20 s mỗi ảnh (lần đầu 26 s, gồm nạp mô hình). Toàn bộ lượt này dùng GPU dưới 15 phút.

## Chạy lại

Chạy từ `D:\AI\poc-2026-11-28\13-pha0-ab\` bằng Python của ComfyUI, với ComfyUI chạy ở `127.0.0.1:8188`:
- `scripts/gen.py a` sinh A;
- `scripts/gen.py b` chạy trace cho B;
- `scripts/gen_b2.py tram-am-tra` chạy thử B2;
- `scripts/process.py` cắt, thu cỡ và đo;
- `scripts/board.py` dựng bảng;
- `scripts/qa_sheet.py` dựng tấm gate.

`ref/style-ref.png` là `_chuan/tho-b-cat.png` đặt trên `#2E5E49`. `ref/vung-sang-den.png` lấy từ PR #171 (commit `1e52f53`).
