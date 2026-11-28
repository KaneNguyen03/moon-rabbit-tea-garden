# Sprint 002 — 2026-11-30 đến 2026-12-06

> `/sprint-plan new` (issue #218). Gate PR-SPRINT: bỏ qua (review mode `lean`). QA plan: [qa-plan-sprint-002-2026-11-28.md](../qa/qa-plan-sprint-002-2026-11-28.md). Smoke: [smoke-tests.md](../qa/smoke-tests.md).
> Không có `production/milestones/` — lập theo backlog story. Không có `production/risk-register/` — rủi ro đánh giá từ nội dung sprint.
> Sprint 1 (`sprint-001.md`, 26/11–3/12) đóng sớm khi sprint 2 bắt đầu (ghi 28/11): 1/5 story xong (145); bốn story còn lại sang Carryover.

## Sprint Goal

Đưa việc đang chạy về quy trình studio và gộp nó: đợt gắn bó và harness PC đang chờ QA đi qua `/code-review` + QA Opus rồi gộp, hai lỗi lớp phủ làm vườn 2D trắng đục được sửa có ảnh chứng, bản web hết mờ ở phần template; #146 sẵn sàng tiếp tục khi hình 2.5D theo kế hoạch #215 tới.

## Goal Prerequisites

| Needed to show the goal | Status |
|-------------------------|--------|
| Scene vườn `Assets/VuonTra/Scenes/Garden.unity` | exists |
| Khung ảnh `21-ban-ngay`, `21-hoang-hon`, `62-mua-ngay`, `62-mua-dem` (`tools/shot.sh --list`) | exists |
| PR mở cho story đang In Review: #183, #190, #180, #199, #201, #208–#211, #214 | exists |
| Một lượt Unity khi PC rảnh (gate, `UNITY_GATE_MAX_WAIT=1800`) cho test màn hình và ảnh | **missing** khi chủ project chơi (light mode); không story nào tạo ra nó |
| Bản build web và trình duyệt để chụp story-200 | **missing** trong light mode |

Hai dòng **missing** là điều kiện máy, không phải việc: copy vào Risks. Cách xử lý mở cho chủ project: (a) để PC rảnh một khung giờ trong tuần cho hàng QA Unity, (b) chấp nhận story Visual/Feel và UI ở `NOT ASSESSED` tới khi có lượt, (c) đổi goal chỉ hứa phần Logic.

## Capacity

- Total days: 7 (một PC, một hàng Unity tối đa 3 lượt cùng lúc; builder và QA Opus là agent, không giới hạn số phiên đọc/sửa, nhưng mọi test màn hình và ảnh đi qua gate)
- Buffer (20%): 1,5 ngày cho light mode (chủ project chơi), hàng gate dài (QA 18–30 phút mỗi lượt), test chập chờn (#166, #179)
- Available: 5,5 ngày Unity-gate

`story_granularity: balanced` (6–10 story). Sprint có 12 story vì 6 story harness đã ở PR và chỉ còn QA (0,25–0,5 ngày mỗi story); số việc mới là 6.

## Tasks

### Must Have (Critical Path)
| ID | Task | Agent/Owner | Est. Days | Dependencies | Acceptance Criteria |
|----|------|-------------|-----------|-------------|-------------------|
| harness-191 | Test dùng kho PlayerPrefs riêng (#191, PR #199) | builder #199 + QA Opus | 0,5 | — | story-191: 2 tiêu chí; 20 lần xanh |
| harness-205 | Mẫu brief builder và QA (#205, PR #210) | builder #210 + QA Opus | 0,25 | — | story-205: 3 tiêu chí |
| gan-bo-175 | Thẻ giới thiệu rời 10 phút đầu (#175, PR #183) | builder eng-175 + QA Opus | 1 | — | story-175: 6 tiêu chí |
| gan-bo-176 | Tính cách, món thích, 3 câu nói (#176, PR #190) | builder eng-176 + QA Opus | 1 | — | story-176: 7 tiêu chí |
| do-hoa-212 | Lớp sáng ban ngày (#212) | builder + QA Opus | 1 | — | story-212: 5 tiêu chí; `visual-critic-gate` APPROVED |
| do-hoa-198 | Lớp mưa ban ngày (#198) | builder (đọc nhánh `agent-198`) + QA Opus | 0,5 | do-hoa-212 | story-198: 5 tiêu chí; `visual-critic-gate` APPROVED |

### Should Have
| ID | Task | Agent/Owner | Est. Days | Dependencies | Acceptance Criteria |
|----|------|-------------|-----------|-------------|-------------------|
| gan-bo-173 | Gọi thỏ ưu tiên loài chưa gặp (#173, PR #180) | builder eng-173 + QA Opus | 1 | — | story-173: 7 tiêu chí |
| web-200 | Bản web sắc (#200, PR #201 phần template) | builder + QA Opus | 1 | — | story-200: 5 tiêu chí (trình duyệt) |
| harness-213 | `project.yaml` chạy trên PC (#213, PR #214) | builder #214 + QA Opus | 0,5 | — | story-213: 3 tiêu chí |
| harness-203 | Cờ PC đang bận (#203, PR #208) | builder #208 + QA Opus | 0,5 | — | story-203: 4 tiêu chí |

### Nice to Have
| ID | Task | Agent/Owner | Est. Days | Dependencies | Acceptance Criteria |
|----|------|-------------|-----------|-------------|-------------------|
| harness-204 | Worktree Library ấm, dọn worktree (#204, PR #209) | builder #209 + QA Opus | 0,5 | — | story-204: 4 tiêu chí |
| harness-206 | Lịch sử gate (#206, PR #211) | builder #211 + QA Opus | 0,25 | harness-203 | story-206: 3 tiêu chí |

## Carryover from Previous Sprint

| Task | Reason | New Estimate |
|------|--------|-------------|
| 2.5d-146 Trạm, đồ, thỏ dựng đứng (#146) | WIP chưa commit ở worktree `VuonTraNam-146` (sao lưu `origin/backup/agent-146-wip`); chờ hình 2.5D và quyết định của chủ project có tách story không (comment #146 ngày 27/11); hình theo kế hoạch UI art #215 | 2 khi có hình |
| 2.5d-147 Ánh sáng và bóng (#147) | Chờ 146 | 1 |
| 2.5d-148 Hậu kỳ, trời, HUD (#148) | Chờ 147 và UX HUD (#215) | 1,5 |
| 2.5d-149 Hiệu năng mobile (#149) | Chờ 148 | 1,5 |

## Risks

| Risk | Probability | Impact | Mitigation |
|------|------------|--------|------------|
| Light mode kéo dài: không lượt Unity cho test màn hình, ảnh, build web | Cao | Cao | Builder và QA ghi lệnh Unity còn lại trong PR; story Visual/Feel/UI để `NOT ASSESSED`, không gộp khi chưa có ảnh của QA; cờ PC bận (story-203) để không ai chạy nhầm |
| Hàng gate dài (QA 18–30 phút), nhiều PR cùng chờ | Cao | Trung bình | Thứ tự ưu tiên theo Must Have; `tools/unity-gate.sh status`/`history` |
| Test chập chờn theo PlayerPrefs và giờ thật (#191, #166, #179) làm QA đỏ giả | Trung bình | Trung bình | story-191 trước; QA ghi đúng tên test và tái hiện trên base trước khi loại trừ |
| PR gắn bó đổi nhịp kinh tế | Trung bình | Cao | Mô phỏng Slow theo tiêu chí; bảng trước/sau trong PR |
| 212 và 198 cùng sửa một hàm | Cao | Thấp | Làm nối tiếp hoặc chung một nhánh, hai PR theo issue |
| Hình 2.5D (#215) trễ, 146–149 đứng | Cao | Trung bình | Không chặn sprint này; carryover |

## Dependencies on External Factors

- Chủ project: khung giờ PC rảnh cho Unity; quyết định tách #146; duyệt ở các issue `cần-chủ-project`.
- Worker UI art (#215): kế hoạch và spec hình 2.5D.
- CI GitHub (`checks`): conventions + Core tests cho mọi PR.

## Definition of Done for this Sprint

- [ ] All Must Have tasks completed
- [ ] All tasks pass acceptance criteria
- [x] QA plan exists (`production/qa/qa-plan-sprint-002-2026-11-28.md`)
- [ ] All Logic/Integration stories have passing unit/integration tests
- [ ] Smoke check passed (`/smoke-check sprint`, theo `production/qa/smoke-tests.md`)
- [ ] QA sign-off report: APPROVED or APPROVED WITH CONDITIONS (`/team-qa sprint`)
- [ ] No S1 or S2 bugs in delivered features
- [ ] Design documents updated for any deviations
- [ ] Code reviewed and merged

> **Scope check:** sprint gồm story của bốn epic mới cộng carryover của Vườn 2.5D; chạy `/scope-check gan-bo` nếu #172 hoặc #177 bị kéo vào giữa sprint.
