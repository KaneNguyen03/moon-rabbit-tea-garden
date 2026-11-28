# Story 191: Test dùng kho PlayerPrefs riêng, không dùng chung giữa các checkout

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#191
> **Epic**: Harness làm game
> **Status**: In Review
> **Layer**: Tooling
> **Type**: Integration
> **Estimate**: S (0,5 ngày QA)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-11-28

Một story = một issue: thảo luận, ảnh và nghiệm thu ở issue và PR; acceptance criteria sửa ở file này ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Tạo bằng `/create-stories` cho sprint 2 (#218). PR: PR #199.

## Context

**GDD**: không áp dụng; `docs/save-va-test.md`
**Requirement**: (chưa cấp TR-ID — `docs/architecture/tr-registry.yaml` chưa dựng)

**ADR Governing Implementation**: ADR-0001: Core thuần C#
**ADR Decision Summary**: Cài đặt đọc qua một kho thay được để test không chạm PlayerPrefs thật.

**Engine**: Unity 6000.6.10f1, URP 17.6 | **Risk**: LOW
**Engine Notes**: Trên Windows, PlayerPrefs của Editor nằm trong registry, chung mọi checkout và mọi lượt chạy song song.

**Control Manifest Rules (this layer)** — `docs/architecture/control-manifest.md` chưa có; tạm lấy từ `CLAUDE.md`:
- Required: dữ liệu từ ScriptableObject; hoạt ảnh bằng Animator; hiệu ứng bằng Shuriken; phản hồi UI bằng DOTween
- Forbidden: comment trong code; toán hoạt ảnh `Mathf.Sin`/`Lerp` trong `Game`; `GameObject.Find`/`FindObjectOfType`; `Update()` mới; workaround (deferred frame, `Invoke` theo tên, `SendMessage`, `catch {}` rỗng, tắt cảnh báo)
- Guardrail: `python3 -I tools/conventions.py` không tăng baseline

---

## Acceptance Criteria

*Từ thân issue #191:*

- [ ] Test không phụ thuộc PlayerPrefs thật: ghim giá trị hoặc dùng kho lưu riêng cho test
- [ ] Chạy 20 lần cả nhóm (`StationSoundTests`, `AccessibilityTests` và nhóm đọc cài đặt) đều đạt, trong lúc một lượt khác ghi `vol.station`

---

## Implementation Notes

- PR #199 gộp ngày 28/11 (`a8622c3`), issue #191 đã đóng; AC-2 (20 lượt qua gate) chưa chạy, nên story còn `In Review` tới khi QA ghi 20/20 và `/story-done` đóng. #188 (PR #197) là đầu mối các test đỏ trước đó.

---

## Out of Scope

- Test phụ thuộc giờ thật (#166, #179).

---

## Files

*Dự kiến; `/dev-story` thay bằng danh sách thật.*

- Assets/VuonTra/Game/Audio/Sfx.cs
- Assets/VuonTra/Game/Audio/Haptics.cs
- Assets/Tests/EditMode/*

---

## QA Test Cases

*Review mode `lean`: QL-STORY-READY bỏ qua; ca dưới lấy từ tiêu chí của issue. Kế hoạch đầy đủ: `production/qa/qa-plan-sprint-002-2026-11-28.md`.*

- **AC-2**
  - Setup: hai lượt `tools/test.sh StationSoundTests` song song qua gate
  - Verify: kết quả 20 lần
  - Pass condition: 20/20 đạt

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `TestResults.xml` của 20 lần chạy (đường dẫn log trong comment PR); cần Unity

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: Không
- Unlocks: Mọi story có test màn hình (QA tin được kết quả)
