# Story 198: Lớp mưa ban ngày không làm vườn 2D trắng đục

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#198
> **Epic**: Đồ hoạ và giao diện
> **Status**: Complete
> **Layer**: Presentation
> **Type**: Visual/Feel
> **Estimate**: S (1 ngày)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-12-01

Một story = một issue: thảo luận, ảnh và nghiệm thu ở issue và PR; acceptance criteria sửa ở file này ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Tạo bằng `/create-stories` cho sprint 2 (#218). PR: #261 (đã gộp 30/11).

## Context

**GDD**: `design/gdd/mua-va-le-hoi.md` (mưa); chuẩn hình `design/art/art-bible.md` mục 4
**Requirement**: (chưa cấp TR-ID — `docs/architecture/tr-registry.yaml` chưa dựng)

**ADR Governing Implementation**: ADR-0001: Core thuần C#
**ADR Decision Summary**: Mưa (`RainLevel`) do Core quyết; chỉ màu và alpha lớp mưa trong `Game/UI` đổi.

**Engine**: Unity 6000.6.10f1, URP 17.6 | **Risk**: LOW
**Engine Notes**: Như story-212: uGUI trộn tuyến tính, không Multiply.

**Control Manifest Rules (this layer)** — `docs/architecture/control-manifest.md` chưa có; tạm lấy từ `CLAUDE.md`:
- Required: dữ liệu từ ScriptableObject; hoạt ảnh bằng Animator; hiệu ứng bằng Shuriken; phản hồi UI bằng DOTween
- Forbidden: comment trong code; toán hoạt ảnh `Mathf.Sin`/`Lerp` trong `Game`; `GameObject.Find`/`FindObjectOfType`; `Update()` mới; workaround (deferred frame, `Invoke` theo tên, `SendMessage`, `catch {}` rỗng, tắt cảnh báo)
- Guardrail: `python3 -I tools/conventions.py` không tăng baseline

---

## Acceptance Criteria

*Từ thân issue #198:*

- [ ] Lớp mưa ban ngày alpha ≤ 0,10, màu `Palette.Mix(Palette.Night, Palette.Grass, 0.5f)`; mưa đêm giữ như hiện tại
- [ ] Cỏ dưới mưa ban ngày, đo trên màn, giữ bão hoà trong ±15% so với cùng giờ trời quang
- [ ] Test EditMode đo alpha và màu lớp mưa ngày (`RainTintAlpha` và màu) và độ bão hoà màu cỏ cuối cùng
- [ ] Ảnh trước/sau bằng `tools/shot.sh 62-mua-ngay 62-mua-dem` ở `docs/anh/po-198/`, `visual-critic-gate` APPROVED
- [ ] `python3 -I tools/conventions.py` không tăng baseline; `tools/test.sh --changed` xanh

---

## Implementation Notes

- Chỗ sửa: `GardenScreen.cs` màu mưa `Color.Lerp(...)`, alpha `Mathf.Lerp(0.13f, 0.22f, night) * RainLevel` (khoảng dòng 7171 trên `fb21c25`).
- Nhánh `agent-198` có commit `cdda52d` chưa mở PR; builder đọc nó trước khi bắt đầu lại.

---

## Out of Scope

- Lớp sáng ban ngày (story-212); lối đi theo thời tiết (#189 đã gộp).

---

## Files

*Dự kiến; `/dev-story` thay bằng danh sách thật.*

- Assets/VuonTra/Game/UI/GardenScreen.cs
- Assets/Tests/EditMode/ (RainScreenTests)

---

## QA Test Cases

*Review mode `lean`: QL-STORY-READY bỏ qua; ca dưới lấy từ tiêu chí của issue. Kế hoạch đầy đủ: `production/qa/qa-plan-sprint-002-2026-11-28.md`.*

- **AC-1**
  - Setup: khung `62-mua-ngay`
  - Verify: alpha và màu lớp mưa qua test
  - Pass condition: alpha ≤ 0,10, màu đúng
- **AC-2**
  - Setup: `62-mua-ngay` và trời quang cùng giờ
  - Verify: bão hoà cỏ
  - Pass condition: chênh trong ±15%

---

## Test Evidence

**Story Type**: Visual/Feel
**Required evidence**:
- Visual/Feel: `docs/anh/po-198/` (builder), `docs/anh/qa/198/` (QA); `visual-critic-gate` APPROVED do QA chấm

**Status**: [x] Created: `GardenLightScreenTests` (rain cases), `RainScreenTests`; builder frames `docs/anh/po-198/` and `docs/anh/po-198/pc/` (builder's PC run and gate); QA frames `docs/anh/qa/198/` (PR #261)

---

## Dependencies

- Depends on: story-212 nếu làm nối tiếp (đích bão hoà so với trời quang mới)
- Unlocks: Không

## Completion Notes
**Completed**: 2026-12-01
**Criteria**: 5/5 passing (Opus QA `## QA review @ 5e93c72b`, Verdict APPROVED, on PR #261; merged as `dd0f99c0` on 30 Nov 2026)
**Deviations**: Advisory: QA nit: the existing comment at `GardenScreen.cs` "A grey-blue wash by day" is stale; left as is, per CLAUDE.md
**Test Evidence**: `Assets/Tests/EditMode/GardenLightScreenTests.cs`, `RainScreenTests.cs`; `docs/anh/po-198/`, `docs/anh/po-198/pc/` (builder); `docs/anh/qa/198/` (QA: `main-vs-261-clear.png`, `main-vs-261-rain.png`, `crop-200-mua-ngay.png`)
**Reviewed by**: Opus QA (PR #261); closed by the coordinator's delegate following `/story-done`'s phases by hand

## Calls beyond the design
- none beyond the design
