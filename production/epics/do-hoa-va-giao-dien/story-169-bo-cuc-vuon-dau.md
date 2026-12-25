# Story 169: Bố cục vườn đầu game

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#169
> **Epic**: Đồ hoạ và giao diện
> **Status**: In Progress
> **Layer**: Presentation
> **Type**: Visual/Feel
> **Estimate**: M (1 ngày, chưa gồm hàng Unity)
> **Manifest Version**: none — control manifest chưa có
> **Last Updated**: 2026-12-01

## Context

**GDD**: `design/gdd/mo-rong-vuon-va-ban-do.md`; `docs/art-bible.md`.
**Requirement**: #169; TR-do-hoa-??? — registry chưa có.
**ADR Governing Implementation**: ADR-0001, ADR-0002 (Accepted).
**ADR Version**: 2026-11-26
**ADR Decision Summary**: Core giữ bảng bố cục thuần C#; Game đọc bảng và hình từ catalog, không chuyển dữ liệu Unity vào Core.
**Engine**: Unity 6000.6.10f1 | **Risk**: MEDIUM
**Engine Notes**: Kiểm tra uGUI trong Unity; CI không biên dịch Game/Editor.
**Control Manifest Rules**: theo CLAUDE.md; không thêm comment, Update, tìm scene hay toán hoạt ảnh trong Game; không tăng baseline.

## Acceptance Criteria

Cơ sở: [quyết định trên PR #266](https://github.com/KaneNguyen03/moon-rabbit-tea-garden/pull/266#issuecomment-7250564810).

- [ ] Cấp 2–7: tâm cụm trạm ở 45% chiều cao, dải đất khoá ≤360 và ≤1/4 vùng chơi; không vùng trống liền lớn hơn 1/4 màn ở zoom mặc định.
- [ ] Cụm đèn gồm 2–3 món, cách nhau ≤180, mép bãi cỏ inset 120, lấn đất khoá tối đa 100; đèn viền chỉ ẩn khi bị cắt ở khung mở đầu, giữ đèn nằm trọn. Không đổi thứ tự mở đất hoặc bắt ô khoá kế tiếp ở dải dưới.
- [ ] Đế chung 0,7 × FloorSize, chênh cỡ ≤10%, cùng bóng và họ độ sáng; preview cấp 6–7 không bị thẻ lên cấp che.
- [ ] Core, test vùng, fast verify và smoke xanh; ảnh trước/sau cùng seed/giờ 2D và 2.5D ngày/chiều/đêm, cấp 2/4/7 vi/en và 115-phut-15; QA độc lập visual-critic-gate APPROVED trước gộp.

## Implementation Notes

PR #266 nhận main và phần C# hữu ích từ backup VuonTraNam-169. MoonRabbitTeaGarden-169g bằng head cũ, không thêm gì. Không lấy LocalizationSettings.asset hay Garden.unity do Unity ghi lại. Giữ sửa XP sau dựng trạm/thỏ. Không lấy logger 169-metrics.txt: cần đánh giá hình thực và không thêm đường I/O chỉ để adoption; đo ảnh sau khi được cấp lượt.

## Out of Scope

Nhãn 2.5D #280; HUD/sheet #192/#195; thay art hoặc đổi tint toàn đèn (#277/#278); gameplay mở đất. #275 đã gộp, 2D ẩn khi bật 2.5D nên phải chụp hồi quy, không suy ra PASS từ code. Đèn 2.5D bị cắt theo comment #169 ngày 29/11 vẫn cần kiểm tra, không tuyên bố đã sửa bằng bố cục 2D.

## Files

- Assets/VuonTra/Core/GardenDressing.cs
- Assets/VuonTra/Game/UI/GardenScreen.Dressing.cs
- Assets/VuonTra/Game/UI/GardenScreen.cs
- Assets/VuonTra/Editor/PreviewShot.EarlyGarden.cs
- Assets/VuonTra/Editor/PreviewShot.Stands25D.cs
- tools/shot-names.txt
- Assets/Tests/EditMode/GardenDressingTests.cs
- Assets/Tests/EditMode/EarlyGardenLayoutScreenTests.cs
- Assets/Tests/EditMode/GardenLightScreenTests.cs

## QA Test Cases

*N/A — no qa-lead specs at this tier; implement against the Acceptance Criteria above.*

## Test Evidence

PENDING: Unity, ảnh trước/sau mới, smoke và QA (Core: CI xanh trên head). Ảnh Mac cũ không chứng minh head mới. Lệnh chạy nặng ghi đủ ở [docs/anh/po-169/HEAVY-RUN.md](../../../docs/anh/po-169/HEAVY-RUN.md), theo `main` `c05e4d9c` (#288): test (gồm `TextAndTouchSizeTests`), `verify --fast` chạy tách khỏi lệnh gọi, ảnh trước/sau cùng seed 2D và 2.5D ở ngày/chiều/đêm. Đã thêm frame `169-dem-cap-2/4/7-vi` (22:00) và `146-chieu` (2.5D, 17:00). Chỉ chạy khi Home nhả heavy slot.

## Dependencies

- Depends on: None
- Unlocks: None
