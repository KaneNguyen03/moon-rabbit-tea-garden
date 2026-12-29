# Story 169: Bố cục vườn đầu game

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#169
> **Epic**: Đồ hoạ và giao diện
> **Status**: Complete
> **Layer**: Presentation
> **Type**: Visual/Feel
> **Estimate**: M (1 ngày, chưa gồm hàng Unity)
> **Manifest Version**: none — control manifest chưa có
> **Last Updated**: 2026-12-29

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

- [x] Cấp 2–7: tâm cụm trạm ở 45% chiều cao, hoặc thấp hơn nơi dải đất khoá sẽ quá 360; dải đất khoá ≤360 và ≤1/4 vùng chơi; không vùng trống liền lớn hơn 1/4 màn ở zoom mặc định. *(Sửa 26/12/2026: ở zoom mặc định, khay trống, cấp 1–5, 45% và 360 không thể cùng đúng; dải đất khoá trên mép thanh tab vẽ ra (186) cao khoảng 469 và quầy tiệm nằm dưới thẻ trên cùng; khung mở đầu vì thế hạ khoảng 109, tâm cụm trạm khoảng 50,7%, cấp 6–7 không đổi ([phiếu visual-critic-gate ở PR #301](../../../docs/anh/qa/169/VERDICT.md)). Coordinator quyết định theo sự đồng ý chung của chủ dự án cho phần hình của vườn, và báo lại cho chủ dự án.)*
- [x] Cụm đèn gồm 2–3 món, cách nhau ≤180, mép bãi cỏ inset 120, lấn đất khoá tối đa 100; đèn viền chỉ ẩn khi bị cắt ở khung mở đầu, giữ đèn nằm trọn. Không đổi thứ tự mở đất hoặc bắt ô khoá kế tiếp ở dải dưới.
- [x] Đế chung 0,7 × FloorSize, chênh cỡ ≤10%, cùng bóng và họ độ sáng; preview cấp 6–7 không bị thẻ lên cấp che.
- [x] Core, test vùng, fast verify và smoke xanh; ảnh trước/sau cùng seed/giờ 2D và 2.5D ngày/chiều/đêm, cấp 2/4/7 vi/en và 115-phut-15; QA độc lập visual-critic-gate APPROVED trước gộp.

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

PC 25/12 trên `bbbaa738`, chi tiết và ảnh ở [docs/anh/po-169/pc](../../../docs/anh/po-169/pc/README.md): Core 1099/1099 (thoát 0); test vùng gồm `TextAndTouchSizeTests` 550/550 (thoát 0, trên `98737128`, sau khi đổi enum Core thành `DressingKind` vì trùng class `DressingPiece` của #275 làm nhánh không biên dịch); `verify --fast` GREEN 2485/2507, bỏ Slow (thoát 0); ảnh trước (main `c05e4d9c`) và sau cùng seed 2D, 2.5D ngày/chiều/đêm, 1080x2340 và 1080x2400 (thoát 0). `bbbaa738` sửa thẻ lên cấp còn che ảnh preview cấp 3–7. Lệnh ở [HEAVY-RUN.md](../../../docs/anh/po-169/HEAVY-RUN.md). PENDING: smoke và QA độc lập.

## Đối chiếu tiêu chí khi đóng (26/12, PR #266 gộp ở main 8459d3ff)

Story chưa đóng: hai tiêu chí chưa đủ bằng chứng, nên Status giữ nguyên và không ô nào được tick.

| Tiêu chí | Bằng chứng | Kết luận |
|---|---|---|
| Cấp 2–7: tâm 45 %, dải đất khoá ≤360 và ≤1/4, không vùng trống > 1/4 | `EarlyGardenLayoutScreenTests.The_Opening_Frame_Puts_The_Bought_Stations_Middle_At_45_Percent_And_Shows_At_Most_A_Quarter_Of_Locked_Land` xanh trong `verify --fast` trên 3ed20e80. Nhưng QA đo khung mở đầu thật của ván mới ở PR #266 @ d1512c5a: cấp 2 và 4, khay trống, dải khoá cao 459, quá 360 và quá 1/4 (391); main cũ là 408. QA không coi đó là blocker vì cụm đèn sáng phía trên | **Chưa đạt**: số đo của QA vượt ngưỡng; cần sửa khung mở đầu hoặc chủ dự án đổi ngưỡng |
| Cụm đèn 2–3 món, cách ≤180, inset 120, lấn ≤100; đèn viền chỉ ẩn khi bị cắt; không đổi thứ tự mở đất | `GardenDressingTests` (cụm 2–3 món ≤180, ≤100 qua mép, chỗ trang trí) và `EarlyGardenLayoutScreenTests` (đèn viền, nhường trạm và đồ trang trí) xanh; QA @ d1512c5a: không cụm nào chồng trạm, đồ trang trí hay chỗ ngồi ở cấp 2, 4, 7, 20; thứ tự mở đất không đổi (`The_Early_Garden_Opens_Its_Land_At_Levels_Three_And_Six`) | Đạt |
| Đế chung 0,7 × FloorSize, chênh ≤10 %, cùng bóng và độ sáng; preview cấp 6–7 không bị thẻ lên cấp che | `Every_Station_Stands_On_One_Pad_Style_Whatever_Its_Kind_Or_Size`; `docs/anh/po-169/VERDICT.md` (đế ±10 %, APPROVED); `bbbaa738` sửa thẻ lên cấp che preview (`docs/anh/po-169/pc/README.md`) | Đạt |
| Core, test vùng, fast verify, smoke xanh; ảnh trước/sau; QA độc lập `visual-critic-gate` APPROVED trước gộp | Core xanh trên CI; test vùng xanh (`docs/anh/po-169/pc/README.md`); `verify --fast` trên 3ed20e80 thoát 0 (2539/2561, bỏ Slow); ảnh trước/sau ở `docs/anh/po-169/pc/`. QA ở PR #266: FAIL @ d1512c5a, rồi PASS WITH CONDITIONS @ 3ed20e80, một lượt đọc nhẹ không chạy Unity | **Chưa đạt**: không có `/smoke-check` ghi lại, không có `docs/anh/qa/169/`, và chưa có phiếu `visual-critic-gate` APPROVED của QA độc lập cho bố cục |

## Đối chiếu tiêu chí lần hai (26/12, sau PR #303, main `32d16a2d`)

Story chưa đóng: smoke check của tiêu chí 4 đã ghi nhưng là NOT ASSESSED, nên Status giữ nguyên. Ba tiêu chí đầu nay đạt và được tick.

| Tiêu chí | Bằng chứng | Kết luận |
|---|---|---|
| Tâm 45 % hoặc thấp hơn nơi dải đất khoá sẽ quá 360; dải ≤360 và ≤1/4; không vùng trống > 1/4 | `The_Opening_Frame_Puts_The_Bought_Stations_Middle_At_45_Percent_Or_Lower_Where_The_Locked_Land_Would_Pass_360` đỏ trên game của main (469,3 > 361) và xanh trên `de83e51d`; đo trong Unity: cấp 1–5 tâm 50,7 %, dải 360,0 (trước 469,3), cấp 6–7 tâm 45,0 %, dải 327,7 ([docs/anh/po-169/mo-dau-303](../../../docs/anh/po-169/mo-dau-303/README.md)). QA `visual-critic-gate` APPROVED @ e37c84cb ([VERDICT-e37c84cb.md](../../../docs/anh/qa/169/VERDICT-e37c84cb.md)). `verify --fast` trên `32d16a2d` thoát 0. Bản web: quầy tiệm lộ trọn dưới thẻ trên cùng ở 412×732 và 412×915, DPR 2 và 3 | Đạt |
| Cụm đèn 2–3 món, cách ≤180, inset 120, lấn ≤100; đèn viền; thứ tự mở đất | Như lần đối chiếu đầu; #303 không đổi phần này, test xanh lại trong `verify --fast` trên `32d16a2d` | Đạt |
| Đế chung, chênh ≤10 %; preview cấp 6–7 không bị thẻ che | Như lần đối chiếu đầu; cấp 6–7 không đổi theo QA (so từng điểm ảnh) | Đạt |
| Core, test vùng, fast verify, smoke; ảnh trước/sau 2D và 2.5D, cấp 2/4/7 vi/en, 115-phut-15; QA `visual-critic-gate` APPROVED trước gộp | Core xanh trên CI; danh sách test vùng trên `de83e51d` thoát 0 (507/529, 22 bỏ qua theo thiết kế); `verify --fast` trên `32d16a2d` thoát 0 (2573 qua, 0 đỏ); ảnh ở `docs/anh/po-169/pc/` và `docs/anh/po-169/mo-dau-303/`; QA xem cấp 2/4/7, đêm, en, chữ to, 2.5D chiều và đêm, phút 15; gate APPROVED @ e37c84cb trước khi gộp | **Chưa đạt**: smoke check ghi ở [production/qa/smoke-2026-12-26.md](../../../production/qa/smoke-2026-12-26.md) trên `1723c9c2` cho kết quả NOT ASSESSED, không phải xanh. Tự động đạt (A1, A2, A4 `verify --fast` thoát 0); chưa ai kiểm: B1.3 lưu và mở lại, B2.2 zoom, B2.3 quay lại sau khi vắng, B2.4 tiệm, mưa trong B2.5, mục 1–4 của phạm vi sprint 2, và A5 `tools/verify.sh` đầy đủ |

Việc sau, không thuộc tiêu chí ở 1080×1920: 4:3 và 1080×2400 có hàng ([#304](https://github.com/KaneNguyen03/moon-rabbit-tea-garden/issues/304)); thanh hướng dẫn che thân quầy trong lúc hướng dẫn (QA: không chặn).

## Đối chiếu tiêu chí lần ba (29/12, main `c760b909`)

Tiêu chí 4 nay đạt; ba tiêu chí đầu đã đạt ở lần hai.

| Phần còn thiếu ở lần hai | Bằng chứng | Kết luận |
|---|---|---|
| Smoke check xanh | [smoke-2026-12-26.md](../../../production/qa/smoke-2026-12-26.md), lượt ba, Verdict PASS. B1.3, B2.2, B2.4, mưa và phạm vi sprint 1, 3, 4 đạt ở lượt hai trên `b5e9eeaf`; B2.3 và phạm vi 2 đỏ ở lượt hai, sửa ở #312, đạt ở lượt ba trên bản web đang chạy | Đạt |
| A5 `tools/verify.sh` đầy đủ | Trên `c760b909`: thoát 0, GREEN; 2673 qua, 0 đỏ, 22 bỏ qua trên 2695; Slow 46/46; tiến trình play-mode 7/7; 2318 khung preview. Chưa ai xem các khung của lượt này | Đạt |

## Completion Notes
**Completed**: 2026-12-29
**Criteria**: 4/4 passing (bằng chứng ở ba bảng đối chiếu phía trên)
**Deviations**: Lưu ý, không chặn: không có chữ ký art director, phiếu `visual-critic-gate` của QA độc lập đứng thay; #266 gộp khi QA mới cho PASS WITH CONDITIONS, phiếu APPROVED có ở #303 trước khi #303 gộp; chưa ai xem các khung preview của lượt verify đầy đủ trên `c760b909`. Việc sau: #304 (4:3 và 1080×2400)
**Test Evidence**: `Assets/Tests/EditMode/EarlyGardenLayoutScreenTests.cs`, `GardenDressingTests.cs`, `GardenLightScreenTests.cs`; `docs/anh/po-169/`, `docs/anh/qa/169/`; `production/qa/smoke-2026-12-26.md`
**Reviewed by**: Opus QA (PR #266 @ 3ed20e80 PASS WITH CONDITIONS; PR #303 @ e37c84cb visual gate APPROVED). Gộp ở `8459d3ff` (#266) và `d1e9f067` (#303). Worker làm theo các bước của `/story-done`; coordinator duyệt việc đóng ngày 29/12

## Calls beyond the design
- Khung mở đầu cấp 1–5 hạ khoảng 109, tâm cụm trạm khoảng 50,7 % thay vì 45 % (`GardenScreen.OpeningSpotAt`) · coordinator quyết ngày 26/12, đã ghi vào tiêu chí 1

## Dependencies

- Depends on: None
- Unlocks: None
