# Story 212: Lớp sáng ban ngày không làm vườn 2D trắng đục

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#212
> **Epic**: Đồ hoạ và giao diện
> **Status**: Complete
> **Layer**: Presentation
> **Type**: Visual/Feel
> **Estimate**: S (1 ngày)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-12-01

Một story = một issue: thảo luận, ảnh và nghiệm thu ở issue và PR; acceptance criteria sửa ở file này ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Tạo bằng `/create-stories` cho sprint 2 (#218). PR: #262 (đã gộp 30/11).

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

*Từ thân issue #212 và hai lần design chốt (28/11, 29/11):*

- [ ] Trời quang ban ngày (`Palette.Lantern` alpha 0,03), cỏ đo trên màn giữ bão hoà ≥ 70% của `#3D8369`, độ sáng trong khoảng −2% tới +20% so với `#3D8369`
- [ ] Hoàng hôn (`Palette.Carrot` 0,06 × lift) và bình minh (`Mix(Blush, (0.62, 0.77, 1), 0.5)` 0,08 × lift): ở đỉnh lift cỏ giữ bão hoà ≥ 50% của `#3D8369` (sàn 70% chỉ áp cho trời quang)
- [ ] Ở 17 h sắc cỏ lệch về cam ≥ 6° so với trời quang cùng chỗ; ở 07 h thấy rõ lệch về hồng/xanh nhạt
- [ ] Mưa ban ngày (#198) vẫn giữ bão hoà trong ±15% so với trời quang cùng giờ
- [ ] Test EditMode đo alpha và màu lớp ngày, hoàng hôn, bình minh, và độ bão hoà màu cỏ cuối cùng
- [ ] Ảnh trước/sau bằng `tools/shot.sh` ở giờ ngày, hoàng hôn (17 h, 18 h), bình minh (07 h, 6 h) và mưa ngày; `visual-critic-gate` APPROVED
- [ ] `python3 -I tools/conventions.py` không tăng baseline; `tools/test.sh --changed` xanh

---

## Implementation Notes

- Giá trị đích do design chốt trong issue: ban ngày `Palette.Lantern` không pha trắng, alpha 0,03; hoàng hôn `Palette.Carrot` alpha tối đa 0,06 × lift; bình minh `Palette.Mix(Blush, (0.62, 0.77, 1), 0.5)` alpha tối đa 0,08 × lift.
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
  - Pass condition: bão hoà ≥ 70% `#3D8369`, sáng −2…+20%
- **AC-2**
  - Setup: khung `62-mua-ngay` và khung trời quang cùng giờ
  - Verify: bão hoà cỏ hai khung
  - Pass condition: chênh trong ±15%
- **AC-3**
  - Setup: khung `62-hoang-hon-17h` (17 h) và `62-binh-minh-7h` (07 h), cùng chỗ nhìn với `62-quang-ngay`
  - Verify: trung vị màu cỏ vùng (480–620, 1120–1220)
  - Pass condition: bão hoà ≥ 50% `#3D8369` ở cả hai khung
- **AC-4**
  - Setup: ba khung `62-quang-ngay`, `62-hoang-hon-17h`, `62-binh-minh-7h`
  - Verify: sắc (hue) cỏ cùng vùng
  - Pass condition: 17 h lệch về cam ≥ 6° so với trời quang; 07 h lệch về hồng/xanh nhạt thấy được

---

## Test Evidence

**Story Type**: Visual/Feel
**Required evidence**:
- Visual/Feel: ảnh builder ở `docs/anh/po-212/`, ảnh và sheet của QA ở `docs/anh/qa/212/`; `visual-critic-gate` APPROVED do QA chấm

**Status**: [x] Created: `GardenLightScreenTests` (day, dusk, dawn and hue cases), `GardenScreenTests`; builder frames `docs/anh/po-212/` and `docs/anh/po-212/pc/` (builder's PC run and gate); QA frames `docs/anh/qa/212/` (PR #262)

---

## Dependencies

- Depends on: Không
- Unlocks: story-198 (cùng hàm lớp phủ; làm 212 trước hoặc cùng nhánh)

## Completion Notes
**Completed**: 2026-12-01
**Criteria**: 7/7 passing for the 2D garden (Opus QA `## QA review @ 8bd97722`, Verdict APPROVED, pass with conditions, on PR #262; merged as `e0eb06eb` on 30 Nov 2026)
**Deviations**: Advisory: QA condition 1: the 2.5D day sky stays nearly night-blue; it is out of this story's scope (2.5D epic) and tracked in #148, and #276 (2.5D on by default) must not merge before #148 colours the sky by hour. Gate item 3(e) (each hour reads differently) was moved to #270 by the art director's signature.
**Test Evidence**: `Assets/Tests/EditMode/GardenLightScreenTests.cs`; `docs/anh/po-212/`, `docs/anh/po-212/pc/` (builder); `docs/anh/qa/212/` (QA: `261-vs-262-day.png`, `261-vs-262-tablet-night.png`, `262-hours.png`, `crop-200-quang-ngay.png`)
**Reviewed by**: Opus QA (PR #262); closed by the coordinator's delegate following `/story-done`'s phases by hand

## Calls beyond the design
- none beyond the design
