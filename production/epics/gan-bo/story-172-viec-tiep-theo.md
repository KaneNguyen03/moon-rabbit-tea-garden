# Story 172: Viên "Việc tiếp theo", lúc nào cũng có một mục tiêu nhìn thấy, kèm thanh tiến độ

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#172
> **Epic**: Gắn bó và gameplay
> **Status**: In Progress
> **Layer**: Feature
> **Type**: UI
> **Estimate**: M (Core xong; còn lượt Unity: test màn hình, ảnh vi/en, visual gate)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-12-22

Một story = một issue: thảo luận, ảnh và nghiệm thu ở issue và PR; acceptance criteria sửa ở file này ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Viết theo khuôn `/create-stories gan-bo` khi #172 vào sprint 2. PR: PR #265 (nháp; gộp sau PR #288 của #222).

## Context

**GDD**: `design/gdd/nhiem-vu-ngay-tuan-thang.md` (Tuần đầu, nhiệm vụ ngày), `design/gdd/tho-va-so-suu-tam.md` (bộ sổ thỏ); vùng HUD ở `design/ux/hud.md` §3, §4
**Requirement**: (chưa cấp TR-ID — `docs/architecture/tr-registry.yaml` chưa dựng)

**ADR Governing Implementation**: ADR-0001: Core thuần C#
**ADR Decision Summary**: Chọn mục tiêu (`NextGoal.Pick`), điều kiện đạt (`NextGoal.Reached`), nhịp giữ 1,5 giây (`GoalWatch`) và sự kiện phễu ở Core, test không cần Unity; viên chỉ đọc kết quả.

**Engine**: Unity 6000.6.10f1, URP 17.6 | **Risk**: LOW
**Engine Notes**: Không có API engine mới; viên dựng bằng code như các chip HUD hiện có, không đụng scene.

**Control Manifest Rules (this layer)** — `docs/architecture/control-manifest.md` chưa có; tạm lấy từ `CLAUDE.md`:
- Required: dữ liệu từ ScriptableObject; phản hồi UI bằng tween sẵn có; chữ phụ ≥ 24 đơn vị canvas; vùng chạm ≥ 88
- Forbidden: comment trong code; toán hoạt ảnh `Mathf.Sin`/`Lerp` trong `Game`; `GameObject.Find`/`FindObjectOfType`; `Update()` mới; workaround (deferred frame, `Invoke` theo tên, `SendMessage`, `catch {}` rỗng, tắt cảnh báo)
- Guardrail: `python3 -I tools/conventions.py` không tăng baseline; không đổi kinh tế (viên không thưởng)

---

## Acceptance Criteria

*Từ thân issue #172:*

- [ ] Test Core: save mới trả bước hướng dẫn; xong hướng dẫn trả việc Tuần đầu; save cấp 7 có 6 thỏ trả "cấp vườn 10" với tiến độ đúng `XpForLevel`; save đã mở hết đất trả bộ sổ gần đủ nhất
- [ ] Test Core: `NextGoal.Pick` luôn trả một mục tiêu với 17 seed của mô phỏng, ở mọi phút của 30 phút đầu và mỗi giờ trong 7 ngày
- [ ] Test Core: thứ tự ưu tiên giữ đúng khi nhiều mục cùng thoả (7 mục của issue, rồi điều ước đang mở, cấp vườn kế, nghỉ)
- [ ] Test màn hình: viên không che chữ HUD và không đè chip sự kiện (tối đa 2 chip, theo #170 và `hud.md` §3.2); chữ ≥ 24 đơn vị canvas
- [ ] Test màn hình: chạm viên "trạm kế" thì camera tới trạm đó; chạm "đoạn đất" thì tới biển mở rộng
- [ ] Analytics: `goal_shown`, `goal_tapped`, `goal_done` (qua `Analytics.cs`)
- [ ] Ảnh trước/sau vi/en (`tools/shot.sh`), qua `visual-critic-gate`

---

## Implementation Notes

- Thứ tự: hướng dẫn → việc Tuần đầu → trạm kế (≤ 120 giây thu nhập) → điều kiện đoạn đất thiếu nhiều nhất → bộ sổ gần đủ → mốc trạm thu nhiều nhất → nhiệm vụ ngày → điều ước đang mở (#177) → cấp vườn kế → nghỉ. Đèn may mắn (#173) không là mục tiêu: nó an ủi lượt gọi trùng, chỉ vào nó là bảo người chơi tiêu cỏ.
- Viên ở partial `Game/UI/GardenScreen.NextGoal.cs`; `GardenScreen.cs` chỉ có hai dòng móc. Không đụng `UiKit.cs` (PR #288 đang sửa); sau khi #288 gộp, nhánh này lấy main và đổi sang hằng số chữ và vùng chạm của #288.
- Vùng B: mép phải thẳng chip sự kiện, đỉnh -146 hoặc dưới chip sự kiện cuối 8; đáy thấp nhất -372, trên thẻ quà của #170 (đỉnh -471).

---

## Unity Run Order (one slot, one pass)

Chạy theo thứ tự trong một lượt gate, trên worktree `D:` (`/mnt/d/Projects/mrtg-wt/<tên>`), ngoài sandbox; sau mỗi bước `git status` rồi `git checkout --` các file Unity tự ghi lại (CLAUDE.md, "Files Unity rewrites").

1. `UNITY_GATE_MAX_WAIT=1800 tools/test.sh "NextGoalScreenTests|NextGoalTests|AnalyticsTests|L10nTests|NewcomerScreenTests|WelcomeBackScreenTests|WishScreenTests|AccessibilityTests|AllocationTests"`
2. `UNITY_GATE_MAX_WAIT=1800 tools/test.sh --changed`
3. `tools/shot.sh --seed` — ba bảng chữ viết tay phải ra y nguyên (`git diff --exit-code Assets/Localization/Tables`)
4. Ảnh trước/sau: trên `main` và trên nhánh này, `L10n` vi rồi en, `tools/shot.sh <khung vườn>` (`tools/shot.sh --list` cho tên khung), gồm một khung có chip khách và Tuần đầu cùng hiện; ghép tấm trước/sau rồi `visual-critic-gate`, lưu ở `docs/anh/qa/172/`
5. `UNITY_GATE_MAX_WAIT=1800 tools/verify.sh --fast`

Không mô phỏng Slow nào bị chạm (kinh tế không đổi).

---

## Size Rules After #288

Áp dụng khi PR #288 (#222) đã gộp; **chưa đổi hằng số** trước đó. Khi đó nhánh này lấy main và:

- Vùng chạm của viên ≥ 126 đơn vị (hiện 88), chữ ≥ 32 (hiện 26, tối thiểu 24); dùng hằng số chữ và vùng chạm của #288, không đặt số riêng trong `GardenScreen.NextGoal.cs`.
- Viên không đè thẻ cà rốt (purse) và thanh trà lực ở bề ngang 720 và 750 px, và ở 1080×2340, 1080×2400; thêm các cỡ này vào `NextGoalScreenTests` (ca che chữ HUD) và vào ảnh của bước 4.
- Kiểm lại đáy viên vẫn trên thẻ quà của #170 sau khi cao lên.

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
- Assets/Tests/EditMode/NextGoalTests.cs, NextGoalScreenTests.cs, AnalyticsTests.cs
- design/ux/hud.md, tools/test-areas.tsv

---

## QA Test Cases

*Review mode `lean`: QL-STORY-READY bỏ qua; ca dưới lấy từ tiêu chí của issue.*

- **AC-1..3**
  - Setup: `tools/ci/core-tests.sh` (không cần Unity)
  - Verify: `NextGoalTests`
  - Pass condition: không ca nào hỏng
- **AC-4, AC-5**
  - Setup: `tools/test.sh NextGoalScreenTests` (qua gate)
  - Verify: viên dưới chip sự kiện, không che chữ HUD, chữ ≥ 24 ở vi/en và Chữ to; chạm trạm/đất thì camera tới đó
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

**Status**: [ ] Not yet created (Core đã có và xanh trên CI; test màn hình và ảnh chờ lượt Unity)

---

## Dependencies

- Depends on: #288 (#222) gộp trước; #170 không chặn (viên đã chừa chỗ)
- Unlocks: Không
