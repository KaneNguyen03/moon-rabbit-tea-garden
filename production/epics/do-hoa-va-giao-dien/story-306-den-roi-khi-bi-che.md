# Story 306: Đèn hướng dẫn chỉ đường ra khi thứ cần chạm bị che

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#306
> **Epic**: Đồ hoạ và giao diện
> **Status**: In Progress
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: S (0,5 ngày, chưa gồm hàng Unity)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-12-26

Builder viết tay như story-221, theo lệnh của coordinator ngày 26/12 (issue chưa có story). Dòng trong `production/sprint-status.yaml` chờ coordinator thêm bằng `/sprint-plan update`.

## Context

**GDD**: `docs/anh/asset-spec/ui-khung.md` UI-K-18
**Requirement**: (chưa cấp TR-ID — `docs/architecture/tr-registry.yaml` chưa dựng)
**ADR Governing Implementation**: ADR-0001: Core thuần C#
**ADR Decision Summary**: Chỉ `Game/UI` đổi; sáu bước trong `Core/Tutorial.cs` không đổi.
**Engine**: Unity 6000.6.10f1 | **Risk**: LOW
**Control Manifest Rules**: theo CLAUDE.md; không comment, không `Update()` mới, không tăng baseline.

## Acceptance Criteria

*Từ thân issue #306:*

- [ ] AC-1: Ở bước 6, dù tấm hay thẻ nào đang mở, đèn chỉ vào thứ mà chạm vào thì người chơi đi tiếp: nút đóng trước, rồi tấm đệm
- [ ] AC-2: Các bước khác cũng vậy khi người chơi mở tấm hay thẻ khác giữa chừng
- [ ] AC-3: Có test đi từ bước 5 sang bước 6 khi tấm Thỏ còn mở, và chạm đúng chỗ đèn chỉ

## Implementation Notes

- `GardenScreen.GuideAim` hỏi "có gì đang che không" trước `GuideTarget`. Thẻ vẽ dưới đèn (chi tiết thỏ, chọn đồ, chọn thỏ, nâng tất cả): chỉ nút đóng của thẻ trên cùng. Đang bày vườn: chỉ nút "Xong".
- Tấm dưới đáy: chỉ nút đóng khi mép dưới của trạm hay tấm đệm thấp hơn mép trên của tấm; tab không bị tấm che nên vẫn chỉ tab.
- Bước 6, thẻ chọn thỏ của trạm trống: chỉ nút xếp của bé đang nghỉ. Trạm đã có thỏ thì chỉ nút đóng, vì đổi thỏ không làm xong bước này.
- Thẻ trạm không bao giờ tự đóng: khi nó che chỗ đầu ngón tay thì tắt đèn, giữ dòng chữ của bước (QA trả bản 97f475ab vì thẻ tự đóng).
- Thẻ chọn thỏ: khi nút xếp của bé đang nghỉ bị cuộn ra khỏi danh sách thì tắt đèn, cuộn lại thì đèn sáng lại.
- Thẻ đổi tên, thẻ chọn bản lưu và thẻ lúc vắng nhà vẽ trên đèn: tắt đèn, giữ dòng chữ của bước.
- `RabbitDetailView` không còn tự nhảy lên trên cùng khi mở: trước đây thẻ chọn đồ và thẻ đổi tên mở từ thẻ thỏ bị chính thẻ thỏ che, và đèn trên nút đóng của nó cũng bị che.
- Màn thấp và rộng (4:3): tấm đệm không bị tấm che nên đèn chỉ thẳng vào nó.
- Các thẻ khác vẽ trên đèn (cửa hàng, đơn khách, ao...) không đổi: chúng che luôn đèn, và chạm ra ngoài thẻ thì đóng.

## Out of Scope

- Thứ cần chạm bị kéo ra ngoài màn; tab con "Sổ thỏ" trong tấm Thỏ ở bước 5 (ghi thành việc sau ở issue #306); đổi sáu bước hay chữ hướng dẫn.

## Files

- Assets/VuonTra/Game/UI/GardenScreen.cs, TutorialView.cs, WorkerPickerView.cs, ItemPickerView.cs, RabbitDetailView.cs, UpgradeAllView.cs, AwayView.cs
- Assets/Tests/EditMode/TextAndTouchSizeTests.Guide306.cs, TextAndTouchSizeTests.Guide221.cs, GardenScreenTests.cs
- Assets/VuonTra/Editor/PreviewShot.Guide221.cs, tools/shot-names.txt

## QA Test Cases

- **AC-1, AC-3**: `The_Guide_Leads_From_The_Open_Rabbits_Sheet_To_The_Last_Step_By_Taps_On_Its_Light` ở ba cỡ màn; ảnh `221-1920-6-dong-tam`, `221-1920-6-xep-tho`, `221-2400-6-dong-tam`, `221-2400-6-xep-tho`
- **AC-2**: `At_Every_Step_Taps_On_The_Light_Clear_Whatever_The_Player_Opened` ở 1080×1920 và 1080×2400; ba ca `The_Guide_Puts_Its_Light_Out_*`; `A_Card_Opened_From_The_Rabbit_Card_Is_On_Top_Of_It`

## Test Evidence

**Status**: test và ảnh dưới đây chạy trên c8f4f833 ngày 26/12. Visual gate, `tools/test.sh --changed` và `tools/verify.sh --fast`: NOT ASSESSED.

| Lệnh | Exit | Kết quả |
|---|---|---|
| `tools/test.sh 'The_Guide_\|The_Guidance_\|At_Every_Step_Taps_On\|A_Card_Opened_From\|AllocationTests'` | 0 | 38/38 |
| `tools/shot.sh guide-221` | 0 | 23 ảnh; sáu ảnh bước 6 ở `docs/anh/po-306/` |
| `tools/test.sh 'GardenScreenTests\|CardFramesTests\|StationSoundTests\|RecipeBookScreenTests\|AwaySheetFeelTests'` | 0 | 329/329 |
| Ba ca Slow của `AccessibilityTests` | 0 | 3/3 |

Trên 56fa0420 lệnh đầu ra exit 1 (31/36). `A_Card_Opened_From_The_Rabbit_Card_Is_On_Top_Of_It` chạy với code cũ thì hỏng cả hai ca (0/2), đúng như mong đợi.

## Dependencies

- Depends on: #221 (PR #302, trong PR #271)
- Unlocks: không
