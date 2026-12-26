# Story 270: Đèn bật dần lúc chiều, tắt dần lúc sáng

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#270
> **Epic**: Đồ hoạ và giao diện
> **Status**: Complete
> **Layer**: Presentation
> **Type**: Visual/Feel
> **Estimate**: S (0,5 ngày, chưa gồm hàng Unity)
> **Manifest Version**: none — control manifest chưa có
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/mua-va-le-hoi.md` (ngày đêm); `docs/art-bible.md` §17 (vũng sáng, tâm ≤ 45%).
**Requirement**: #270; TR-do-hoa-??? — registry chưa có.
**ADR Governing Implementation**: ADR-0001 (Accepted).
**ADR Version**: 2026-11-26
**ADR Decision Summary**: Mức đèn theo giờ là luật thuần trong `Core/Daylight.cs`, có test không cần Unity; `Game/UI` chỉ đọc giá trị trong `UpdateDaylight`.
**Engine**: Unity 6000.6.10f1 | **Risk**: LOW
**Engine Notes**: uGUI; alpha và `localScale` của `Image`, không thêm `Update()`.
**Control Manifest Rules**: theo CLAUDE.md; không comment, không `Update()` mới, không toán hoạt ảnh tay chân; không tăng baseline.

## Acceptance Criteria

Cơ sở: [comment của design trên #270, 29/11](https://github.com/KaneNguyen03/moon-rabbit-tea-garden/issues/270#issuecomment-7252055642), viết sau gate REJECTED của PR #271. Comment này thay tiêu chí "+25% lúc 17:30" trong thân issue.

- [x] Giá trị: mức ban ngày 0,10; đường chiều 16:00 → 17:30, mỗi đèn lệch 0–20 phút; đường sáng 05:30 → 07:30 giữ; bề ngang vũng × (0,85 + 0,25 × mức đèn); `LanternPoolAlpha` 0,45 giữ.
- [x] Đo trên màn, cùng seed và chỗ nhìn: vũng lúc 18:00 sáng hơn 15:00 ≥ 25%, lúc 17:00 ≥ 12%. Mức đèn trung bình 17:00 và 07:00 lệch nhau ≥ 0,25 (test Core).
- [x] Lúc 12:00 cỏ giữ `#508164` ±10%, vũng vẫn thấy nhẹ; giảm chuyển động giữ mức theo giờ, chỉ bỏ nhấp nháy.
- [x] Test EditMode cho mức đèn ở các mốc giờ, độ lệch giữa các đèn và độ rộng vũng; ảnh trước/sau cùng seed ở 2D và 2.5D (ngày, chiều, đêm) và các mốc 12:00, 15:00, 17:00, 18:00, 19:00, 06:00, 07:00; `visual-critic-gate` APPROVED và dòng Art director; conventions không tăng baseline, `tools/test.sh --changed` xanh.

## Implementation Notes

Bản retune lấy từ backup `VuonTraNam-198` (nhánh `agent-270`): `LampLow` 0,25 → 0,10, `LampRiseEnd` 18,5 → 17,5, `Daylight.LampPoolScale(level)`, `Lamp.PaintPool` đặt `localScale`, và test tương ứng. Bản này chưa từng được chụp hay chấm. Không nhuộm cả đèn và không đổi quầng màu: #277/#278 (chỉ nhuộm giấy, quầng theo màu) là việc riêng.

## Out of Scope

Lớp màu toàn màn (#212, xong); ánh sáng 2.5D (#147); quầng đèn màu (#277); art đèn treo (#278).

## Files

- Assets/VuonTra/Core/Daylight.cs
- Assets/VuonTra/Game/UI/GardenScreen.cs
- Assets/Tests/EditMode/DaylightTests.cs
- Assets/Tests/EditMode/GardenLightScreenTests.cs
- Assets/VuonTra/Game/UI/GardenScreen.Dressing.cs
- Assets/VuonTra/Editor/PreviewShot.cs
- Assets/Tests/EditMode/GardenScreenTests.cs
- Assets/Tests/EditMode/RainScreenTests.cs
- tools/shot-names.txt

## QA Test Cases

*N/A — no qa-lead specs at this tier; implement against the Acceptance Criteria above.*

## Test Evidence

Đo trên PC 26/12, code `72680f1c` (chi tiết và lệnh ở [docs/anh/po-270/pc/README.md](../../../docs/anh/po-270/pc/README.md)): số quyết định (hộp 1, 2 theo luật HEAVY-RUN §4) 18:00 +28,1 %, 17:00 +16,6 % so với 15:00, đạt; giá trị cũ +15,8 % và +6,0 %. Bốn hộp cho 18:00 +24,0 %, nửa giữa vũng +20,5 %, cả vũng +7,8 %: kết quả phụ thuộc vùng đo. Test 860/860 và `TextAndTouchSizeTests` 262/262 thoát 0; `verify --fast` chờ head cuối sau QA. Quyết định của coordinator ngày 26/12 trên PR #271 (theo uỷ quyền chung của chủ dự án về đồ hoạ vườn, không phải chữ ký art director): chấp nhận vùng đo, hộp chỉ tính khi không gì che vũng ở mọi giờ, tức +28,1 % và +16,6 %; bốn hộp còn cả nấm cho +24,0 % lúc 18:00, dưới mốc 25 %. Hai câu hỏi (vũng giãn cả chiều cao; quầng và đèn nhỏ của trạm hạng 3, dây cờ, hũ đom đóm giữ một mức) giữ như đã làm. QA: PASS WITH CONDITIONS ở `e7706c06`, cổng hình duyệt.

## Đối chiếu tiêu chí khi đóng (26/12, PR #271 gộp ở main `32d16a2d`)

Cả bốn tiêu chí đạt; tiêu chí 4 đạt theo quyết định, không theo chữ ký (xem "Thay cho dòng Art director" dưới bảng).

| Tiêu chí | Bằng chứng | Kết luận |
|---|---|---|
| Giá trị: ban ngày 0,10; chiều 16:00 → 17:30, lệch 0–20 phút; sáng 05:30 → 07:30; bề ngang vũng × (0,85 + 0,25 × mức); `LanternPoolAlpha` 0,45 | `Core/Daylight.cs` (`LampLow` 0,10, `LampRiseStart` 16, `LampRiseEnd` 17,5, `LampFallStart` 5,5, `LampFallEnd` 7,5, `LampStagger` 20/60, `LampPoolScale` = 0,85 + 0,25 × mức; `SceneOverlays.LanternPoolAlpha` 0,45); `DaylightTests` xanh (860/860 trên `72680f1c`, [docs/anh/po-270/pc](../../../docs/anh/po-270/pc/README.md)) và trong `verify --fast` trên `32d16a2d` | Đạt |
| Vũng 18:00 ≥ +25 %, 17:00 ≥ +12 % so với 15:00; mức 17:00 và 07:00 lệch ≥ 0,25 | +28,1 % và +16,6 % theo luật đo ghi trước khi chụp; QA tính lại ra +28,2 % và +16,6 %, cả bốn hộp chỉ bỏ nấm +26,3 %. [Quyết định của coordinator trên PR #271](https://github.com/KaneNguyen03/moon-rabbit-tea-garden/pull/271) lúc 07:09 ngày 26/12 chấp nhận vùng đo, theo uỷ quyền chung của chủ dự án, không phải chữ ký art director. Test Core 17:00/07:00 xanh | Đạt, theo vùng đo đã quyết |
| 12:00 cỏ `#508164` ±10 %, vũng thấy nhẹ; giảm chuyển động giữ mức, bỏ nhấp nháy | Cỏ trung vị `#508264` (QA); vũng 12:00 cao hơn cỏ 2–5 mức; `Under_Reduced_Motion_The_Lamps_Keep_The_Hours_Brightness_And_Only_The_Flicker_Goes` xanh | Đạt |
| Test EditMode; ảnh trước/sau 2D và 2.5D ở các mốc giờ; `visual-critic-gate` APPROVED và dòng Art director; conventions; `tools/test.sh --changed` | Test và ảnh ở `docs/anh/po-270/` và `docs/anh/po-270/pc/`; QA gate APPROVED @ e7706c06; conventions xanh; `verify --fast` trên `32d16a2d` thoát 0 (phủ `--changed`). Bản web `1723c9c2`: chỉ đổi múi giờ của trình duyệt, 13:04 đèn mờ, 20:03 đèn sáng có vũng ấm | Đạt theo quyết định của coordinator, không có chữ ký art director (xem dưới) |

### Thay cho dòng Art director

Không art director nào ký. Thay cho dòng đó là quyết định của coordinator ngày 26/12 (lúc 07:09 trên [PR #271](https://github.com/KaneNguyen03/moon-rabbit-tea-garden/pull/271)): chấp nhận hình và vùng đo, theo sự đồng ý chung của chủ dự án cho đồ hoạ của vườn ngày 28/11 (làm code ngay, không cần duyệt thêm, QA Opus trước khi gộp). Coordinator nêu sự đồng ý đó; file này không trích được lời gốc. Bên cạnh quyết định:
- QA `visual-critic-gate` APPROVED @ e7706c06, bảy mục đạt.
- Cả bốn hộp, kể cả nấm, cho 18:00 +24,0 %, dưới mốc 25 %. Luật đo viết trước khi chụp bỏ hộp có vật che, cho +28,1 %; QA bỏ riêng nấm trong cả bốn hộp ra +26,3 %.

Dòng `Art director:` trong `docs/anh/po-270/VERDICT.md` để trống và trỏ về đây.

Smoke check của cây này: [production/qa/smoke-2026-12-26.md](../../../production/qa/smoke-2026-12-26.md), NOT ASSESSED; tiêu chí của story này không đòi smoke. QA gợi ý một lượt Unity ngắn kiểm đèn giữ mức thấp ban ngày sau khi dựng lại màn, mưa hay mở đất; không bắt buộc.

## Completion Notes
**Completed**: 2026-12-26
**Criteria**: 4/4 passing (tiêu chí 4 theo quyết định của coordinator thay cho chữ ký art director)
**Deviations**: Vùng đo +25 % do coordinator quyết; không có chữ ký art director
**Test Evidence**: `Assets/Tests/EditMode/DaylightTests.cs`, `GardenLightScreenTests.cs`; `docs/anh/po-270/`
**Reviewed by**: Opus QA (PR #271 @ e7706c06 PASS WITH CONDITIONS, visual gate APPROVED; `verify --fast` chung trên `1723c9c2` thoát 0)

## Dependencies

- Depends on: None
- Unlocks: None
