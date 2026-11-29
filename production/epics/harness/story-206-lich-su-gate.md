# Story 206: Một chỗ xem thời gian chờ và giữ gate Unity

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#206
> **Epic**: Harness làm game
> **Status**: In Review
> **Layer**: Tooling
> **Type**: Logic
> **Estimate**: S (0,25 ngày QA)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-11-28

Một story = một issue: thảo luận, ảnh và nghiệm thu ở issue và PR; acceptance criteria sửa ở file này ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Tạo bằng `/create-stories` cho sprint 2 (#218). PR: PR #211 (stacked trên #208).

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

*Từ thân issue #206:*

- [ ] Gate ghi mỗi lần chạy (chờ bao lâu, giữ bao lâu, checkout, lệnh, mã thoát) vào nhật ký trong thư mục trạng thái
- [ ] `tools/unity-gate.sh history [số dòng]` in các lần gần nhất và tổng thời gian chờ
- [ ] Test trong `tools/test_unity_gate.py` xanh

---

## Implementation Notes

- PR #211 xếp chồng trên PR #208; builder đang sửa điều kiện QA.

---

## Out of Scope

- —

---

## Files

*Dự kiến; `/dev-story` thay bằng danh sách thật.*

- tools/unity-gate.sh
- tools/test_unity_gate.py

---

## QA Test Cases

*Review mode `lean`: QL-STORY-READY bỏ qua; ca dưới lấy từ tiêu chí của issue. Kế hoạch đầy đủ: `production/qa/qa-plan-sprint-002-2026-11-28.md`.*

- **AC-2**
  - Setup: nhật ký có 3 lần chạy
  - Verify: `history 2`
  - Pass condition: 2 dòng mới nhất và tổng chờ

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `python3 -I tools/test_unity_gate.py`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story-203 (PR #208 gộp trước)
- Unlocks: Không
