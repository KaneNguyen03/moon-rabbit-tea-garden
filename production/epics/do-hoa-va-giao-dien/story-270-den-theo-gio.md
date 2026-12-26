# Story 270: Đèn bật dần lúc chiều, tắt dần lúc sáng

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#270
> **Epic**: Đồ hoạ và giao diện
> **Status**: In Progress
> **Layer**: Presentation
> **Type**: Visual/Feel
> **Estimate**: S (0,5 ngày, chưa gồm hàng Unity)
> **Manifest Version**: none — control manifest chưa có
> **Last Updated**: 2026-12-02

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

- [ ] Giá trị: mức ban ngày 0,10; đường chiều 16:00 → 17:30, mỗi đèn lệch 0–20 phút; đường sáng 05:30 → 07:30 giữ; bề ngang vũng × (0,85 + 0,25 × mức đèn); `LanternPoolAlpha` 0,45 giữ.
- [ ] Đo trên màn, cùng seed và chỗ nhìn: vũng lúc 18:00 sáng hơn 15:00 ≥ 25%, lúc 17:00 ≥ 12%. Mức đèn trung bình 17:00 và 07:00 lệch nhau ≥ 0,25 (test Core).
- [ ] Lúc 12:00 cỏ giữ `#508164` ±10%, vũng vẫn thấy nhẹ; giảm chuyển động giữ mức theo giờ, chỉ bỏ nhấp nháy.
- [ ] Test EditMode cho mức đèn ở các mốc giờ, độ lệch giữa các đèn và độ rộng vũng; ảnh trước/sau cùng seed ở 2D và 2.5D (ngày, chiều, đêm) và các mốc 12:00, 15:00, 17:00, 18:00, 19:00, 06:00, 07:00; `visual-critic-gate` APPROVED và dòng Art director; conventions không tăng baseline, `tools/test.sh --changed` xanh.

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

## Dependencies

- Depends on: None
- Unlocks: None
