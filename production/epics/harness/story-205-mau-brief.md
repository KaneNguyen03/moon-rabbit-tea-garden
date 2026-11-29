# Story 205: Mẫu brief cho builder và QA Opus

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#205
> **Epic**: Harness làm game
> **Status**: In Review
> **Layer**: Tooling
> **Type**: Config/Data
> **Estimate**: S (0,25 ngày QA)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-11-28

Một story = một issue: thảo luận, ảnh và nghiệm thu ở issue và PR; acceptance criteria sửa ở file này ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Tạo bằng `/create-stories` cho sprint 2 (#218). PR: PR #210.

## Context

**GDD**: không áp dụng
**Requirement**: (chưa cấp TR-ID — `docs/architecture/tr-registry.yaml` chưa dựng)

**ADR Governing Implementation**: không có
**ADR Decision Summary**: —

**Engine**: Unity 6000.6.10f1, URP 17.6 | **Risk**: LOW
**Engine Notes**: Không chạm engine.

**Control Manifest Rules (this layer)** — không áp dụng cho `tools/`; luật ở `CLAUDE.md` (không comment trong file viết hay sửa), `docs/save-va-test.md` (chỉ chạy Unity qua gate, không chạm save người chơi).

---

## Acceptance Criteria

*Từ thân issue #205:*

- [ ] Tệp mẫu `docs/studio/brief-builder.md` và `docs/studio/brief-qa.md`; `docs/studio/HUONG-DAN-STUDIO.md` trỏ tới
- [ ] Mẫu nói một issue một PR, `Refs #n`, AC kèm output thật, ảnh trước/sau bằng `tools/shot.sh`, QA tự chạy `visual-critic-gate`, lỗi đã biết, định dạng comment review, luật PC
- [ ] Mục "Studio workflow" của `CLAUDE.md` (#219) khớp mẫu

---

## Implementation Notes

- PR #210 đã mở.

---

## Out of Scope

- Công cụ sinh brief tự động.

---

## Files

*Dự kiến; `/dev-story` thay bằng danh sách thật.*

- docs/studio/brief-builder.md
- docs/studio/brief-qa.md
- docs/studio/HUONG-DAN-STUDIO.md

---

## QA Test Cases

*Review mode `lean`: QL-STORY-READY bỏ qua; ca dưới lấy từ tiêu chí của issue. Kế hoạch đầy đủ: `production/qa/qa-plan-sprint-002-2026-11-28.md`.*

- **AC-2**
  - Setup: đọc hai mẫu
  - Verify: từng mục trong AC
  - Pass condition: có đủ

---

## Test Evidence

**Story Type**: Config/Data
**Required evidence**:
- Config/Data: đọc tài liệu; `python3 -I tools/conventions.py` xanh

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: Không
- Unlocks: story của #219 (ánh xạ quy trình dẫn tới mẫu)
