# Story 172: Viên "Việc tiếp theo", lúc nào cũng có một mục tiêu nhìn thấy, kèm thanh tiến độ

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#172
> **Epic**: Gắn bó và gameplay
> **Status**: Complete
> **Layer**: Feature
> **Type**: UI
> **Estimate**: M (Core xong; còn lượt Unity: test màn hình, ảnh vi/en, visual gate)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-12-28

Một story = một issue: thảo luận, ảnh và nghiệm thu ở issue và PR; acceptance criteria sửa ở file này ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Viết theo khuôn `/create-stories gan-bo` khi #172 vào sprint 2. PR: PR #265 (nháp; #222 đã gộp ngày 26/12, PR giữ nháp tới khi qua lượt Unity).

## Context

**GDD**: `design/gdd/nhiem-vu-ngay-tuan-thang.md` (Tuần đầu, nhiệm vụ ngày), `design/gdd/tho-va-so-suu-tam.md` (bộ sổ thỏ); vùng HUD ở `design/ux/hud.md` §3, §4
**Requirement**: (chưa cấp TR-ID — `docs/architecture/tr-registry.yaml` chưa dựng)

**ADR Governing Implementation**: ADR-0001: Core thuần C#
**ADR Decision Summary**: Chọn mục tiêu (`NextGoal.Pick`), điều kiện đạt (`NextGoal.Reached`), nhịp giữ 1,5 giây (`GoalWatch`) và sự kiện phễu ở Core, test không cần Unity; viên chỉ đọc kết quả.

**Engine**: Unity 6000.6.10f1, URP 17.6 | **Risk**: LOW
**Engine Notes**: Không có API engine mới; viên dựng bằng code như các chip HUD hiện có, không đụng scene.

**Control Manifest Rules (this layer)** — `docs/architecture/control-manifest.md` chưa có; tạm lấy từ `CLAUDE.md`:
- Required: dữ liệu từ ScriptableObject; phản hồi UI bằng tween sẵn có; chữ ≥ 32 đơn vị canvas (`UiKit.TextFloor`); vùng chạm ≥ 126 (`UiKit.MinTouch`)
- Forbidden: comment trong code; toán hoạt ảnh `Mathf.Sin`/`Lerp` trong `Game`; `GameObject.Find`/`FindObjectOfType`; `Update()` mới; workaround (deferred frame, `Invoke` theo tên, `SendMessage`, `catch {}` rỗng, tắt cảnh báo)
- Guardrail: `python3 -I tools/conventions.py` không tăng baseline; không đổi kinh tế (viên không thưởng)

---

## Acceptance Criteria

*Từ thân issue #172:*

- [x] Test Core: save mới trả bước hướng dẫn; xong hướng dẫn trả việc Tuần đầu; save cấp 7 có 6 thỏ trả "cấp vườn 10" với tiến độ đúng `XpForLevel`; save đã mở hết đất trả bộ sổ gần đủ nhất
- [x] Test Core: `NextGoal.Pick` luôn trả một mục tiêu với 17 seed của mô phỏng, ở mọi phút của 30 phút đầu và mỗi giờ trong 7 ngày
- [x] Test Core: thứ tự ưu tiên giữ đúng khi nhiều mục cùng thoả (7 mục của issue, rồi điều ước đang mở, cấp vườn kế, nghỉ)
- [x] Test màn hình: viên không che chữ HUD và không đè chip sự kiện (tối đa 2 chip, theo #170 và `hud.md` §3.2); chữ ≥ 32, vùng chạm ≥ 126 (sàn của #222); không đè thẻ cà rốt, thẻ Trà lực (kể cả khi nằm trên thanh tab ở màn cao hơn 16:9), quầy tiệm của khung mở đầu (#303), ở 720×1600, 750×1334, 1080×2340, 1080×2400; ẩn suốt hướng dẫn nên không che chỗ đèn chỉ (#302)
- [x] Test màn hình: chạm viên "trạm kế" thì camera tới trạm đó; chạm "đoạn đất" thì tới biển mở rộng
- [x] Analytics: `goal_shown`, `goal_tapped`, `goal_done` (qua `Analytics.cs`)
- [x] Ảnh trước/sau vi/en (`tools/shot.sh`), qua `visual-critic-gate`


*Kết quả thật:*
- AC-1..3: `NextGoalTests` 20/20 pass trong `tools/verify.sh --fast` trên head 22adf534 (28/12): `tests ok (2613/2635, Slow skipped)`, `RESULT GREEN`; CI chạy lại Core tests (`tools/ci/core-tests.sh`) trên mỗi lần push.
- AC-4, AC-5: `NextGoalScreenTests` 10/10, `TextAndTouchSizeTests` 272/272, `L10nTests` 19/19 trong cùng lượt verify. Bảng chữ: `git diff --exit-code Assets/Localization/Tables` exit 0.
- AC-6: `AnalyticsTests` 7/7 trong cùng lượt verify.
- AC-7: 80 khung trước/sau ở bba7ff17, cộng 3 khung chụp lại trên 22adf534 (`tools/shot.sh --seed 222b-phone-vi-tat-ca 102-vien 222b-n2400-en-large-tat-ca` → `shot: ok (3 frames, Unity ran 438s)`, bảng chữ exit 0). `visual-critic-gate` APPROVED, xem `docs/anh/qa/172/README.md`.

---

## Implementation Notes

- Thứ tự: hướng dẫn → việc Tuần đầu → trạm kế (≤ 120 giây thu nhập) → điều kiện đoạn đất thiếu nhiều nhất → bộ sổ gần đủ → mốc trạm thu nhiều nhất → nhiệm vụ ngày → điều ước đang mở (#177) → cấp vườn kế → nghỉ. Đèn may mắn (#173) không là mục tiêu: nó an ủi lượt gọi trùng, chỉ vào nó là bảo người chơi tiêu cỏ.
- Viên ở partial `Game/UI/GardenScreen.NextGoal.cs`; `GardenScreen.cs` chỉ có hai dòng móc; `UiKit.cs` không đổi. Từ 26/12 dùng sàn của #222 (`UiKit.TextFloor` 32, `UiKit.MinTouch` 126, `UiKit.TouchGap` 21).
- Vùng B: cột viên bên phải (`NewcomerView.PillX`, rộng 370; chip trái dừng ở `PillZoneLeft`), ô `PillY − k·147`, ô đầu dưới viên sự kiện thấp nhất (khách, Tuần đầu, Mừng trở lại); bỏ ô chạm nút máy ảnh ở hàng gọn, thẻ Trà lực nằm dưới hay khay; hết ô thì ẩn.
- Ẩn suốt hướng dẫn: thẻ hướng dẫn (#302) trải ngang ngay dưới hàng chip và đã ghi bước, còn đèn chỉ vào thanh tab, thẻ trạm, nút trong bảng; viên không được che chỗ nào trong đó. Mục tiêu "bước hướng dẫn" vẫn ở Core (tiêu chí của issue) nhưng viên không hiện nó.
- Kiểm sẵn trong `TextAndTouchSizeTests`: `NextGoal` có trong `HudChildren` và `MustShow` cả ba trạng thái, nên `Every_Hud_Chip_Shows_Together_Clear_Of_The_Others` (6 cỡ × vi/en × chữ to) và `On_A_Tall_Phone_The_Tea_Power_Card_…` (720×1600, 1080×2340, 1080×2400) đo viên. Viên thuộc view `GardenScreen` (`^Canvas/Hud/` đã có trong `SweptViews`); không có lớp view mới nên `NotViews` không đổi. Viên không vào `ChipArea` vì chữ được xuống hai dòng.

---

## Unity Run Order (one slot, one pass)

Chạy theo thứ tự trong một lượt gate, trên worktree `D:` (`git -C /mnt/d/Projects/moon-rabbit-tea-garden worktree add --detach /mnt/d/Projects/mrtg-wt/pr265 origin/KaneNguyen03/issue-172-next-goal`), ngoài sandbox, đúng head cuối của PR. Sau mỗi bước: `git status`, rồi `git checkout --` các file Unity tự ghi lại (CLAUDE.md, "Files Unity rewrites").

1. Các nhóm test có thể vỡ, một lệnh:
   `UNITY_GATE_MAX_WAIT=1800 tools/test.sh "NextGoal|TextAndTouchSizeTests|AccessibilityTests|TutorialTests|FirstSession|EarlyGardenLayoutScreenTests|GardenScreenTests|FeelLaneScreenTests|LayoutModeTests|JuiceTests|L10nTests|AnalyticsTests|AnalyticsFunnelScreenTests|WishScreenTests|WishesTests|NewcomerScreenTests|WelcomeBackScreenTests|MoonPassScreenTests|AllocationTests|IntrosScreenTests|GardenLightScreenTests|Garden25DScreenTests|MapViewScreenTests|AwaySheetFeelTests|PreviewLanguageCheckTests"`
   (`NextGoal` gồm `NextGoalTests` và `NextGoalScreenTests`; `TextAndTouchSizeTests` gồm `Guide221`, `HudChips`, `Dock`, `Views`; `TutorialTests` và `FirstSession` là đèn hướng dẫn; `EarlyGardenLayoutScreenTests` là quầy tiệm #303; `GardenLightScreenTests`, `Garden25DScreenTests`, `MapViewScreenTests`, `AwaySheetFeelTests`, `PreviewLanguageCheckTests` đọc HUD hay chữ của khung xem trước.) Không chạy `tools/test.sh --changed`: với `GardenScreen*.cs` nó ra mọi `*ScreenTests`, mà `verify --fast` ở bước 3 đã chạy lại.
2. Ảnh trước/sau vi/en ở 4 cỡ. "Trước" trên worktree `origin/main` với lệnh dưới đây, "sau" trên head với cùng lệnh thêm `--seed` ngay sau `tools/shot.sh` (nạp lại nội dung và bảng chữ), rồi `git diff --exit-code Assets/Localization/Tables` (ba bảng chữ viết tay phải ra y nguyên):
   `tools/shot.sh '222b-phone-*' '222b-w720-*' '222b-n2340-*' '222b-n2400-*' '169g-cap-1-*' '222d-*-vuon' '222d-*-huong-dan-*' 102-vien 102-vien-en 108-vien-ngay-3-7 108-vien-ngay-3-7-en`
   (`phone` là 1080×1920, cùng canvas với 750×1334; `w720` là 720×1600; `n2340`, `n2400` là 1080×2340, 1080×2400; `222b-*-tat-ca` và `-quay-lai` có đủ viên sự kiện; `169g` là quầy tiệm; `222d` là thẻ Trà lực nằm dưới và hướng dẫn.) Ghép tấm trước/sau, chạy `visual-critic-gate`, lưu ở `docs/anh/qa/172/`.
3. `UNITY_GATE_MAX_WAIT=1800 tools/verify.sh --fast` trên đúng head cuối, sau mọi sửa của bước 1–2, rồi lại `git diff --exit-code Assets/Localization/Tables`.

Không mô phỏng Slow nào bị chạm (kinh tế không đổi).

---

## Size Rules (#222, áp dụng từ 26/12)

- Vùng chạm ≥ 126 (`UiKit.MinTouch`; viên cao 144), chữ ≥ 32 (`UiKit.TextFloor`; chữ chính 36 co tới 32 trong hộp 330×92, đủ hai dòng Nunito ở 32 (87); mọi câu `goal.*` vi/en ở 32 vừa hai dòng; số tiến độ 32; khi xong, ô số ghi "Xong!"/"Done!"; việc Tuần đầu đủ mà chưa nhận thì câu "Việc Tuần đầu đã xong"/"First-week task done", ô số "Nhận!"/"Claim!", thanh Lantern, chạm mở Tuần đầu ở ngày của việc; tên trạm trong "Mở trạm …" giữ trên một dòng, từ cuối câu đi cùng từ trước nó). Không có hằng số cỡ chữ riêng trong `GardenScreen.NextGoal.cs`.
- Không đè thẻ cà rốt, thẻ Trà lực (hàng trên ở 16:9, nằm trên thanh tab ở màn cao hơn) và quầy tiệm của khung mở đầu, ở 720×1600, 750×1334, 1080×2340, 1080×2400 (test bước 1, ảnh bước 2).
- Đáy viên ở ô 1 (dưới viên Tuần đầu) là −463, ở ô 2 là −610; thẻ quà #170 không bị viên chặn.

---

## Out of Scope

- Sửa số nổi và thẻ quà (#170); cỡ chữ và vùng chạm chung (#222).
- Thưởng cho mục tiêu (không đổi kinh tế).

---

## Files

- Assets/VuonTra/Core/NextGoal.cs
- Assets/VuonTra/Core/Analytics.cs
- Assets/VuonTra/Game/UI/GardenScreen.NextGoal.cs
- Assets/VuonTra/Game/UI/GardenScreen.cs (hai dòng móc)
- Assets/VuonTra/Editor/L10nStrings.cs, Assets/Localization/Tables/Game*.asset
- Assets/Tests/EditMode/NextGoalTests.cs, NextGoalScreenTests.cs, AnalyticsTests.cs, TextAndTouchSizeTests.HudChips.cs
- design/ux/hud.md, tools/test-areas.tsv

---

## QA Test Cases

*Review mode `lean`: QL-STORY-READY bỏ qua; ca dưới lấy từ tiêu chí của issue.*

- **AC-1..3**
  - Setup: `tools/ci/core-tests.sh` (không cần Unity)
  - Verify: `NextGoalTests`
  - Pass condition: không ca nào hỏng
- **AC-4, AC-5**
  - Setup: bước 1 của "Unity Run Order" (qua gate)
  - Verify: viên ẩn suốt hướng dẫn; dưới chip sự kiện, không che chữ HUD, thẻ cà rốt, thẻ Trà lực hay quầy tiệm, chữ ≥ 32 và chạm ≥ 126 ở vi/en, Chữ to và 4 cỡ; chạm trạm/đất thì camera tới đó
  - Pass condition: không ca nào hỏng
- **AC-7**
  - Setup: `tools/shot.sh` khung vườn, vi và en, trước (main) và sau; một khung có chip khách và Tuần đầu cùng hiện
  - Verify: `visual-critic-gate` trên ảnh của QA ở `docs/anh/qa/172/`
  - Pass condition: `APPROVED`

---

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: test Core `NextGoalTests` + test giao diện EditMode `NextGoalScreenTests` + ảnh trước/sau vi/en qua `visual-critic-gate` APPROVED

**Status**: [x] Created: `NextGoalTests`, `NextGoalScreenTests` xanh trong verify --fast @ 22adf534; ảnh ở `docs/anh/qa/172/` qua `visual-critic-gate` APPROVED

---

## Completion Notes
**Completed**: 2026-12-28
**Criteria**: 7/7 passing (kết quả thật ở mục Acceptance Criteria)
**Deviations**: None. Việc nhỏ QA để lại, không chặn: Chữ to không làm viên lớn lên; viên nhảy ô khi kéo vườn mà khách đang chờ nằm dưới nó; "Nhận!" nên dùng mực ấm hơn
**Test Evidence**: `Assets/Tests/EditMode/NextGoalTests.cs`, `NextGoalScreenTests.cs`; `docs/anh/qa/172/`; bản web chơi thật ở `docs/anh/qa/169/smoke-b5e9eeaf/`
**Reviewed by**: Opus QA (PR #265 @ bba7ff17 PASS WITH CONDITIONS, @ 32c14244 PASS sau khi đủ hai điều kiện). Gộp ở b5e9eeaf, `verify` đầy đủ trên b5e9eeaf GREEN, web chạy ở gh-pages f7d12a96

## Dependencies

- Depends on: #222 (đã gộp), #302 và #303 (đã gộp); #170 không chặn (viên đã chừa chỗ)
- Unlocks: Không
