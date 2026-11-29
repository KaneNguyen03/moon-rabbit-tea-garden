# Story 213: `project.yaml` chạy được trên cả Mac và PC

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#213
> **Epic**: Harness làm game
> **Status**: In Review
> **Layer**: Tooling
> **Type**: Config/Data
> **Estimate**: S (0,5 ngày QA)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-11-28

Một story = một issue: thảo luận, ảnh và nghiệm thu ở issue và PR; acceptance criteria sửa ở file này ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Tạo bằng `/create-stories` cho sprint 2 (#218). PR: PR #214.

## Context

**GDD**: không áp dụng
**Requirement**: (chưa cấp TR-ID — `docs/architecture/tr-registry.yaml` chưa dựng)

**ADR Governing Implementation**: không có
**ADR Decision Summary**: —

**Engine**: Unity 6000.6.10f1, URP 17.6 | **Risk**: LOW
**Engine Notes**: Chọn editor theo máy: `UNITY`, rồi `D:\Unity\Editors\<phiên bản>\Editor\Unity.exe` trong WSL, rồi Mac.

**Control Manifest Rules (this layer)** — không áp dụng cho `tools/`; luật ở `CLAUDE.md` (không comment trong file viết hay sửa), `docs/save-va-test.md` (chỉ chạy Unity qua gate, không chạm save người chơi).

---

## Acceptance Criteria

*Từ thân issue #213:*

- [ ] `engine.path` trỏ tới launcher trong repo (`tools/unity.sh`) tự chọn editor theo máy và đi qua gate
- [ ] `commands.build` không mở bản Mac trên PC; `commands.test`/`smoke` tìm `dotnet` trên PC (dotnet của Unity) và Mac
- [ ] `tools/test_unity_env.py` xanh; `bash .claude/scripts/project-coherence.sh` không có `[DIFFERS]`

---

## Implementation Notes

- PR #214 đã mở; sửa `CLAUDE.md`, `project.yaml`, `tools/ci/core-tests.sh`, `tools/verify.sh`.

---

## Out of Scope

- —

---

## Files

*Dự kiến; `/dev-story` thay bằng danh sách thật.*

- project.yaml
- tools/unity.sh
- tools/unity-env.sh
- tools/ci/core-tests.sh
- tools/verify.sh

---

## QA Test Cases

*Review mode `lean`: QL-STORY-READY bỏ qua; ca dưới lấy từ tiêu chí của issue. Kế hoạch đầy đủ: `production/qa/qa-plan-sprint-002-2026-11-28.md`.*

- **AC-3**
  - Setup: `python3 -I tools/test_unity_env.py`
  - Verify: kết quả
  - Pass condition: xanh

---

## Test Evidence

**Story Type**: Config/Data
**Required evidence**:
- Config/Data: test Python + `project-coherence.sh`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: Không
- Unlocks: smoke list (`production/qa/smoke-tests.md`) dùng `commands.smoke` sau khi gộp
