# visual-critic-gate: ảnh chọn của A/B nét (pha 0)

Bằng chứng: `preview_qa_sheet_<vật>_<A|B>_<seed>.png` (nền ô cờ, cỏ `#3D8369`, tối `#2B2420`, mép phóng 400 % ở cỡ nguồn). Cảnh cỡ thật cạnh thỏ B (có bóng elip, vũng sáng cho đèn đá) nằm trên bảng `docs/anh/pha0/bang-ab-net_<vật>.png`. Chấm theo danh sách của `.claude/skills/visual-critic-gate/SKILL.md`, ngày 29/11/2026. Mục 7 (UI) không áp dụng.

Cả sáu ảnh **REJECTED**. Gate chấm hình như một hình sẵn để nhập, nên nó loại cả hai cách vì lỗi của ảnh SDXL nền (nội dung, màu, độ bóng). Câu hỏi về nét vẫn trả lời được: xem cột "nét" dưới đây và `docs/anh/pha0/README.md`.

| Ảnh | Verdict | 1 nối | 2 căn | 3 màu, nét | 4 alpha | 5 vẽ sẵn | 6 cỡ, chạm đất |
|---|---|---|---|---|---|---|---|
| `tram-am-tra_A_131002` | REJECTED | pass | pass | **fail**: không có nét ngoài (phủ viền 6–30 %); men bóng kiểu sứ thật, không phải màu nước sách tranh | pass | pass | **fail**: thiếu bếp đá của TRAM-01, chỉ có ấm |
| `tram-am-tra_B_131002` | REJECTED | pass | pass | nét nâu mận mảnh liền quanh ấm (3 px theo cách đo "nét ấm", 5 px theo màu `#7E3F3C`, sát giới hạn 4,5); **fail** vì men vẫn bóng | pass | pass | **fail**: thiếu bếp đá |
| `cay_A_132002` | REJECTED | **fail**: tán nổi trên một khối cầu đất, rễ lơ lửng | pass | **fail**: không nét; đỉnh tán be nhạt, không phải `#6FBF8A` | pass | pass | **fail**: 1044 px, dưới 1344 px cần có (không được phóng to) |
| `cay_B_132002` | REJECTED | **fail**: như A | pass | nét hồng nâu nhạt hơn `#7E3F3C`, phủ 46 %; thêm vân nứt trên tán; **fail** | pass | pass | **fail**: 1068 px |
| `den-da_A_133002` | REJECTED | pass | pass | **fail**: không nét; đá màu kem, không phải lilac-grey `#A79FB0` | **fail**: dải tối sót dưới đế | **fail**: ô cửa vẽ sáng sẵn (DEN-02 cần thân tắt, lớp sáng riêng) | pass |
| `den-da_B_133002` | REJECTED | pass | pass | nét nâu mận 3 px, phủ 80 %, đúng chuẩn thỏ B; **fail** vì đá màu kem và có vân nứt ở mái | pass | **fail**: ô cửa sáng sẵn | pass |

Việc phải làm trước lượt sinh thật (pha 1): sửa prompt nền (bếp cho TRAM-01, gỗ/đá đúng màu, không đế đất cho cây), sinh cây ở khung đủ cao cho 1344 px, rồi chấm lại.
