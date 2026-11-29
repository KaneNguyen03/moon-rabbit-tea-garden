# Story 204: Tạo worktree có Library ấm và dọn worktree đã xong

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#204
> **Epic**: Harness làm game
> **Status**: In Review
> **Layer**: Tooling
> **Type**: Logic
> **Estimate**: S (0,5 ngày QA)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-11-28

Một story = một issue: thảo luận, ảnh và nghiệm thu ở issue và PR; acceptance criteria sửa ở file này ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Tạo bằng `/create-stories` cho sprint 2 (#218). PR: PR #209.

## Context

**GDD**: không áp dụng
**Requirement**: (chưa cấp TR-ID — `docs/architecture/tr-registry.yaml` chưa dựng)

**ADR Governing Implementation**: không có
**ADR Decision Summary**: —

**Engine**: Unity 6000.6.10f1, URP 17.6 | **Risk**: LOW
**Engine Notes**: Library chép từ worktree ấm cùng phiên bản trong `ProjectVersion.txt`, bỏ qua checkout Unity đang giữ.

**Control Manifest Rules (this layer)** — không áp dụng cho `tools/`; luật ở `CLAUDE.md` (không comment trong file viết hay sửa), `docs/save-va-test.md` (chỉ chạy Unity qua gate, không chạm save người chơi).

---

## Acceptance Criteria

*Từ thân issue #204:*

- [ ] Lệnh tạo worktree bằng git WSL dưới `/mnt/d/Projects/mrtg-wt/<tên>`, tuỳ chọn chép Library ấm
- [ ] Lệnh dọn liệt kê worktree đã xong (HEAD trong `origin/main`, sạch, lâu không dùng); mặc định chỉ in; không bao giờ xoá checkout main hay checkout hiện tại
- [ ] Test Python không cần Unity, dùng repo git tạm, xanh
- [ ] Kiểm bằng Unity sau (lệnh ghi trong PR): import với Library ấm nhanh hơn import lạnh, test vẫn xanh

---

## Implementation Notes

- PR #209 đã mở (`tools/worktree.py`, `docs/studio/worktrees-pc.md`).

---

## Out of Scope

- —

---

## Files

*Dự kiến; `/dev-story` thay bằng danh sách thật.*

- tools/worktree.py
- tools/test_worktree.py
- docs/studio/worktrees-pc.md

---

## QA Test Cases

*Review mode `lean`: QL-STORY-READY bỏ qua; ca dưới lấy từ tiêu chí của issue. Kế hoạch đầy đủ: `production/qa/qa-plan-sprint-002-2026-11-28.md`.*

- **AC-2**
  - Setup: repo tạm có worktree gộp và chưa gộp
  - Verify: lệnh dọn không `--yes`
  - Pass condition: chỉ in, không xoá

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `python3 -I tools/test_worktree.py`; AC-4 cần Unity

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: Không
- Unlocks: Không
