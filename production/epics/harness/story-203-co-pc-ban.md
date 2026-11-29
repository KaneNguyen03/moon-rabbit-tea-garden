# Story 203: Cờ "PC đang bận" để gate Unity giữ mọi lần chạy khi chủ project chơi game

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#203
> **Epic**: Harness làm game
> **Status**: In Review
> **Layer**: Tooling
> **Type**: Logic
> **Estimate**: S (0,5 ngày QA)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-11-28

Một story = một issue: thảo luận, ảnh và nghiệm thu ở issue và PR; acceptance criteria sửa ở file này ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Tạo bằng `/create-stories` cho sprint 2 (#218). PR: PR #208.

## Context

**GDD**: không áp dụng; `docs/save-va-test.md`
**Requirement**: (chưa cấp TR-ID — `docs/architecture/tr-registry.yaml` chưa dựng)

**ADR Governing Implementation**: không có
**ADR Decision Summary**: —

**Engine**: Unity 6000.6.10f1, URP 17.6 | **Risk**: LOW
**Engine Notes**: Không chạm engine.

**Control Manifest Rules (this layer)** — không áp dụng cho `tools/`; luật ở `CLAUDE.md` (không comment trong file viết hay sửa), `docs/save-va-test.md` (chỉ chạy Unity qua gate, không chạm save người chơi).

---

## Acceptance Criteria

*Từ thân issue #203:*

- [ ] `tools/unity-gate.sh` không cấp lượt mới khi có tệp cờ (mặc định `/mnt/d/Projects/.pc-busy`, `UNITY_GATE_BUSY` đổi đường dẫn); lượt đang chạy không bị dừng
- [ ] `tools/unity-gate.sh busy [lý do]` / `free`; `status` in cờ, từ lúc nào, lý do; bật/tắt được từ Windows
- [ ] `UNITY_GATE_MAX_WAIT` vẫn bỏ cuộc với mã 75
- [ ] Test mới trong `tools/test_unity_gate.py` xanh; trên Mac không đổi gì khi không có cờ

---

## Implementation Notes

- PR #208 đã mở.

---

## Out of Scope

- Lịch sử chờ (story-206).

---

## Files

*Dự kiến; `/dev-story` thay bằng danh sách thật.*

- tools/unity-gate.sh
- tools/test_unity_gate.py

---

## QA Test Cases

*Review mode `lean`: QL-STORY-READY bỏ qua; ca dưới lấy từ tiêu chí của issue. Kế hoạch đầy đủ: `production/qa/qa-plan-sprint-002-2026-11-28.md`.*

- **AC-1**
  - Setup: cờ có, gọi gate
  - Verify: lượt mới
  - Pass condition: chờ, không cấp
- **AC-4**
  - Setup: `python3 -I tools/test_unity_gate.py` (ngoài sandbox)
  - Verify: kết quả
  - Pass condition: xanh

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `python3 -I tools/test_unity_gate.py`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: Không
- Unlocks: story-206 (cùng tệp; gộp theo thứ tự PR)
