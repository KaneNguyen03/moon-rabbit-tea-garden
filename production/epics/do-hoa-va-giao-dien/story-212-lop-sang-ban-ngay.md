# Story 212: Lớp sáng ban ngày không làm vườn 2D trắng đục

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#212
> **Epic**: Đồ hoạ và giao diện
> **Status**: Ready
> **Layer**: Presentation
> **Type**: Visual/Feel
> **Estimate**: S (1 ngày)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-11-28

Một story = một issue: thảo luận, ảnh và nghiệm thu ở issue và PR; acceptance criteria sửa ở file này ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Tạo bằng `/create-stories` cho sprint 2 (#218). PR: chưa có PR.

## Context

**GDD**: `design/gdd/mua-va-le-hoi.md` (ngày đêm, thời tiết); chuẩn hình `design/art/art-bible.md` mục 4
**Requirement**: (chưa cấp TR-ID — `docs/architecture/tr-registry.yaml` chưa dựng)

**ADR Governing Implementation**: ADR-0001: Core thuần C#
**ADR Decision Summary**: Luật ngày đêm (`Core/Daylight.cs`) không đổi; chỉ lớp màu trong `Game/UI` đổi.

**Engine**: Unity 6000.6.10f1, URP 17.6 | **Risk**: LOW
**Engine Notes**: uGUI không có Multiply; lớp phủ trộn trong không gian tuyến tính.

**Control Manifest Rules (this layer)** — `docs/architecture/control-manifest.md` chưa có; tạm lấy từ `CLAUDE.md`:
- Required: dữ liệu từ ScriptableObject; hoạt ảnh bằng Animator; hiệu ứng bằng Shuriken; phản hồi UI bằng DOTween
- Forbidden: comment trong code; toán hoạt ảnh `Mathf.Sin`/`Lerp` trong `Game`; `GameObject.Find`/`FindObjectOfType`; `Update()` mới; workaround (deferred frame, `Invoke` theo tên, `SendMessage`, `catch {}` rỗng, tắt cảnh báo)
- Guardrail: `python3 -I tools/conventions.py` không tăng baseline

---

## Acceptance Criteria

*Từ thân issue #212:*

- [ ] Trời quang ban ngày, cỏ đo trên màn giữ bão hoà ≥ 70% của `#3D8369`, độ sáng trong khoảng +0% tới +20% so với `#3D8369`
- [ ] Mưa ban ngày (#198) vẫn giữ bão hoà trong ±15% so với trời quang cùng giờ
- [ ] Test EditMode đo alpha và màu lớp ngày, hoàng hôn, bình minh, và độ bão hoà màu cỏ cuối cùng
- [ ] Ảnh trước/sau bằng `tools/shot.sh` ở giờ ngày, hoàng hôn, bình minh và mưa ngày; `visual-critic-gate` APPROVED
- [ ] `python3 -I tools/conventions.py` không tăng baseline; `tools/test.sh --changed` xanh

---

## Implementation Notes

- Giá trị đích do design chốt trong issue: ban ngày `Palette.Lantern` không pha trắng, alpha 0,06; hoàng hôn `Palette.Carrot` alpha tối đa 0,10 × lift; bình minh `Palette.Mix(Blush, (0.62, 0.77, 1), 0.5)` alpha tối đa 0,10 × lift.
- Không thêm lớp phủ thứ ba (`SceneOverlays.Budget = 2`); ban đêm giữ nguyên (đạt ở #168).
- Chỗ sửa: `Assets/VuonTra/Game/UI/GardenScreen.cs` `UpdateDaylight`.

---

## Out of Scope

- Lớp mưa (story-198); vườn 2.5D (epic Vườn 2.5D).

---

## Files

*Dự kiến; `/dev-story` thay bằng danh sách thật.*

- Assets/VuonTra/Game/UI/GardenScreen.cs
- Assets/Tests/EditMode/ (test lớp ngày)

---

## QA Test Cases

*Review mode `lean`: QL-STORY-READY bỏ qua; ca dưới lấy từ tiêu chí của issue. Kế hoạch đầy đủ: `production/qa/qa-plan-sprint-002-2026-11-28.md`.*

- **AC-1**
  - Setup: khung `21-ban-ngay` 1080×1920, giờ và seed cố định
  - Verify: trung vị màu cỏ vùng (480–620, 1120–1220)
  - Pass condition: bão hoà ≥ 70% `#3D8369`, sáng +0…+20%
- **AC-2**
  - Setup: khung `62-mua-ngay` và khung trời quang cùng giờ
  - Verify: bão hoà cỏ hai khung
  - Pass condition: chênh trong ±15%

---

## Test Evidence

**Story Type**: Visual/Feel
**Required evidence**:
- Visual/Feel: ảnh builder ở `docs/anh/po-212/`, ảnh và sheet của QA ở `docs/anh/qa/212/`; `visual-critic-gate` APPROVED do QA chấm

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: Không
- Unlocks: story-198 (cùng hàm lớp phủ; làm 212 trước hoặc cùng nhánh)
