# Epic: Harness làm game

> **Layer**: Tooling (không phải module của game; nhóm việc hạ tầng để mọi agent làm game an toàn trên một máy)
> **GDD**: không áp dụng; luật ở `CLAUDE.md`, `docs/save-va-test.md`, `docs/studio/HUONG-DAN-STUDIO.md`
> **Architecture Module**: `tools/` (gate Unity, test, ảnh, worktree), `.githooks`, `.github/workflows/checks.yml`, `docs/studio/`
> **Status**: In Progress
> **Stories**: 6; 1 trong sprint 2 (story-191), 5 đã gộp trước sprint, chờ `/story-done`

## Overview

Mọi checkout dùng chung một PC (Windows 11 + WSL2, một RTX 4070) và một hàng Unity (`tools/unity-gate.sh`), trong khi chủ project chơi game trên chính máy đó. Epic này gom việc làm cho việc đó an toàn và đo được: luật PC (#202, gộp ở PR #207), cờ "PC đang bận" (#203), worktree có Library ấm và dọn worktree (#204), mẫu brief builder/QA (#205), lịch sử chờ gate (#206), `project.yaml` chạy được trên PC (#213), test không dùng chung PlayerPrefs (#191, #188 gộp ở PR #197), test chập chờn theo giờ thật (#166, #179), verify đầy đủ quá dài (#161), và đưa quy trình studio thành chuẩn (#216–#219).

## Governing ADRs

Không có ADR; luật máy là `tools/conventions.py` + baseline, luật Unity là `docs/save-va-test.md`.

## Stories

| Story | Issue | Title | Type | Status |
|-------|-------|-------|------|--------|
| [story-191](story-191-kho-prefs-cho-test.md) | #191 | Test dùng kho PlayerPrefs riêng | Integration | In Review |
| [story-205](story-205-mau-brief.md) | #205 | Mẫu brief builder và QA Opus | Config/Data | In Review |
| [story-203](story-203-co-pc-ban.md) | #203 | Cờ "PC đang bận" cho gate Unity | Logic | In Review |
| [story-213](story-213-project-yaml-pc.md) | #213 | `project.yaml` chạy được trên Mac và PC | Config/Data | In Review |
| [story-204](story-204-worktree-am.md) | #204 | Worktree có Library ấm, dọn worktree đã xong | Logic | In Review |
| [story-206](story-206-lich-su-gate.md) | #206 | Lịch sử chờ và giữ gate Unity | Logic | In Review |
| [story-253](story-253-dong-ho-thay-duoc.md) | #253 | Mọi lần đọc giờ trong Game đi qua đồng hồ thay được | Integration | In Progress |

## Definition of Done

- Test Python của tool (`tools/test_*.py`) xanh, chạy được không cần Unity; CI `checks` xanh
- Lệnh cần Unity ghi trong PR để chạy khi PC rảnh, không đánh dấu PASS khi chưa chạy
- QA Opus độc lập `Verdict: APPROVED`
