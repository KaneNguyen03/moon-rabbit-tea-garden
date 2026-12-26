# Sprint 002 — 2026-11-30 đến 2026-12-06

> `/sprint-plan new` (issue #218). Gate PR-SPRINT: bỏ qua (review mode `lean`). QA plan: [qa-plan-sprint-002-2026-11-28.md](../qa/qa-plan-sprint-002-2026-11-28.md). Smoke: [smoke-tests.md](../qa/smoke-tests.md).
> Không có `production/milestones/` — lập theo backlog story. Không có `production/risk-register/` — rủi ro đánh giá từ nội dung sprint.
> Sprint 1 (`sprint-001.md`, 26/11–3/12) đóng sớm khi sprint 2 bắt đầu (ghi 28/11): 1/5 story xong (145); bốn story còn lại sang Carryover.

## Sprint Goal

Năm việc còn lại của tuần, và cả năm đều cần Unity hoặc trình duyệt: test dùng kho PlayerPrefs riêng chạy 20 lần xanh (#191), hai lớp phủ làm vườn 2D trắng đục được sửa có ảnh QA (#212, #198), gọi thỏ ưu tiên loài chưa gặp qua QA và gộp (#173), bản web hết nhoè chữ và ảnh UI (#200). Không có lượt Unity hay trình duyệt khi PC rảnh thì sprint không giao được story nào.

> **Lập lại ngày 29/11** sau QA của #226: bảy story ghi In Review trong bản đầu (175, 176, 203, 204, 205, 206, 213) đã gộp trước khi sprint bắt đầu, nên không còn là việc của sprint. Chúng chỉ chờ `/story-done` (mục "Đóng sổ" dưới).

## Goal Prerequisites

| Needed to show the goal | Status |
|-------------------------|--------|
| Scene vườn `Assets/VuonTra/Scenes/Garden.unity` | exists |
| Khung ảnh `21-ban-ngay`, `21-hoang-hon`, `62-mua-ngay`, `62-mua-dem` (`tools/shot.sh --list`) | exists |
| PR #180 (story-173) mở; PR #199 (story-191) và PR #201 (story-200 mục 1–2) đã gộp | exists |
| Lượt Unity khi PC rảnh (qua gate, `UNITY_GATE_MAX_WAIT=1800`) cho test màn hình, ảnh, 20 lượt test và build web | **missing** khi chủ project chơi (light mode); không story nào tạo ra nó |
| Trình duyệt trên PC để đo và chụp bản web (story-200) | **missing** trong light mode |

Hai dòng **missing** là điều kiện máy, không phải việc: copy vào Risks. Chủ project chọn: (a) để PC rảnh vài khung giờ trong tuần cho hàng Unity, (b) chấp nhận story ở `NOT ASSESSED` và không gộp tới khi có lượt.

## Capacity

- Total days: 7 lịch, nhưng giới hạn thật là **giờ PC rảnh**, không phải số agent. Mọi việc dưới đây cần ít nhất một lượt Unity hoặc trình duyệt.
- Gate Unity cho tối đa 3 lượt cùng lúc, tuỳ máy (xem `tools/unity-gate.sh status`); một lượt QA giữ gate 18–30 phút (#185–#197).
- Buffer (20%): 1,5 ngày cho light mode, hàng gate dài và test chập chờn (#166, #179)
- Available: 5,5 ngày việc; ước lượng 5 ngày cho năm story

`story_granularity: balanced` (6–10 story). Sprint có 5 story, dưới khoảng đó, có chủ ý: cả năm đều chờ cùng một hàng Unity, nên thêm story (#172, #177) chỉ làm hàng dài hơn. Kéo #172 vào khi ba story Must Have đã gộp và còn giờ PC rảnh; khi đó chạy `/scope-check gan-bo`.

### Luật máy khi làm sprint này

- **Light mode (PC bận):** khi có `D:\Projects\.pc-busy` (chủ project bấm `tools/windows/pc-busy.cmd`, hoặc `tools/unity-gate.sh busy <lý do>`), không mở Unity, ComfyUI, build, render trình duyệt hay việc GPU/CPU nặng, kể cả qua gate. `tools/unity-gate.sh status` in `HOLD:`. Đọc, sửa, git, `gh`, test Python của tool và đẩy cho CI chạy vẫn được.
- Xem `tools/unity-gate.sh status` trước **mọi** việc nặng, không chỉ Unity.
- Việc Unity bị bỏ qua thì ghi vào PR thành lệnh chạy được về sau, và story ở `NOT ASSESSED`, không PASS.
- Mọi lần chờ có giới hạn (`UNITY_GATE_MAX_WAIT=1800`). Sau mỗi lượt Unity, trả lại các file Unity tự ghi theo `CLAUDE.md` (`git status`, rồi `git checkout -- <file>`).

## Tasks

Mỗi dòng ghi phần cần máy. "Unity" nghĩa là một lượt qua `tools/unity-gate.sh`.

### Must Have (Critical Path)
| ID | Task | Agent/Owner | Est. Days | Dependencies | Acceptance Criteria | Cần máy |
|----|------|-------------|-----------|-------------|-------------------|---------|
| harness-191 | Test dùng kho PlayerPrefs riêng (#191; PR #199 đã gộp, issue đã đóng) | QA Opus | 0,5 | — | story-191 AC-2: 20/20 lần xanh khi một lượt khác ghi `vol.station` | Unity: `UNITY_GATE_MAX_WAIT=1800 tools/test.sh StationSoundTests` ×20, hai lượt song song |
| do-hoa-212 | Lớp sáng ban ngày không làm vườn 2D trắng đục (#212) | builder + QA Opus | 1 | — | story-212: 5 tiêu chí; `visual-critic-gate` APPROVED | Unity: `tools/test.sh --changed`, `tools/shot.sh 21-ban-ngay 21-hoang-hon`, `tools/verify.sh --fast` trước gộp |
| do-hoa-198 | Lớp mưa ban ngày không làm vườn 2D trắng đục (#198) | builder (đọc nhánh `agent-198`) + QA Opus | 0,5 | do-hoa-212 | story-198: 5 tiêu chí; `visual-critic-gate` APPROVED | Unity: `tools/test.sh --changed`, `tools/shot.sh 62-mua-ngay 62-mua-dem`, `tools/verify.sh --fast` trước gộp |

### Should Have
| ID | Task | Agent/Owner | Est. Days | Dependencies | Acceptance Criteria | Cần máy |
|----|------|-------------|-----------|-------------|-------------------|---------|
| gan-bo-173 | Gọi thỏ ưu tiên loài chưa gặp, đèn may mắn (#173, PR #180 mở) | builder eng-173 + QA Opus | 1 | — | story-173: 7 tiêu chí; PR sửa GDD `tho-va-so-suu-tam.md` trước khi gộp | Unity: `tools/test.sh --changed`, `tools/test.sh EconomySimulation` (Slow), ảnh tab Thỏ vi/en |
| gan-bo-252 | Save hỏng bắt đầu vườn mới, không gửi thư bù (#252; chủ dự án quyết 30/11, thêm vào sprint ngày 30/11) | builder + QA Opus | 0,5 | — | story-252: 4 tiêu chí | Unity: `tools/test.sh 'SaveStoreTests\|GiftCodeScreenTests\|MailboxTests\|FreshGardenTests'`, `tools/verify.sh --fast` trước gộp |
| web-200 | Bản web sắc: ảnh UI mipmap, chữ đậm thật, chữ nhỏ đọc được (#200; PR #201 đã gộp mục 1–2) | builder + QA Opus | 1,5 | — | story-200 AC-3 đến AC-5 | Unity build web: `UNITY_GATE_MAX_WAIT=1800 tools/build.sh webgl`; trình duyệt Edge ở DPR 1/2/3, WebGPU và WebGL 2; `tools/test.sh 'WebGraphicsTests\|BuildSettingsTests'` |

### Nice to Have

Không có. #172 (Việc tiếp theo) chỉ vào khi Must Have đã gộp (xem Capacity).

## Đóng sổ: story đã gộp trước sprint (không tính công)

Bảy story này đã gộp trên `main` trước 30/11. File story vẫn ghi `In Review`, đúng trạng thái trước `/story-done`. Ghi `Complete` là việc của `/story-done`: skill này có `disable-model-invocation: true` nên agent không tự gọi được, và nó chỉ đóng story khi người dùng trả lời "yes". Chủ project hoặc session điều phối gõ từng dòng dưới, trả lời "yes" khi skill hỏi:

| Story | PR gộp | Commit gộp | Lệnh |
|---|---|---|---|
| story-175 Thẻ giới thiệu | #183 | `fe9a964` | `/story-done production/epics/gan-bo/story-175-the-gioi-thieu.md` |
| story-176 Tính cách thỏ | #190 | `3b0358a` | `/story-done production/epics/gan-bo/story-176-tinh-cach-tho.md` |
| story-203 Cờ PC bận | #208 | `c5b256f` | `/story-done production/epics/harness/story-203-co-pc-ban.md` |
| story-204 Worktree ấm | #209 | `8e03457` | `/story-done production/epics/harness/story-204-worktree-am.md` |
| story-205 Mẫu brief | #210 | `3bebec0` | `/story-done production/epics/harness/story-205-mau-brief.md` |
| story-206 Lịch sử gate | #211 | `b1d1fcb` | `/story-done production/epics/harness/story-206-lich-su-gate.md` |
| story-213 project.yaml trên PC | #214 | `792dc7d` | `/story-done production/epics/harness/story-213-project-yaml-pc.md` |

`/story-done` ghi `Status: Complete`, `Last Updated` và mục `## Completion Notes` vào file story, rồi ô Status trong bảng của `EPIC.md`. Các story này không còn trong `production/sprint-status.yaml` của sprint 2, nên bước cập nhật sprint-status của skill bỏ qua chúng. Story-175 và story-176 có tiêu chí "GDD … trong cùng PR"; PR #183 và #190 gộp mà không sửa `design/`, và GDD được viết lại sau ở PR #225. Chạy hai lệnh này sau khi #225 gộp; `/story-done` ghi chỗ lệch đó trong Completion Notes.

## Carryover from Previous Sprint

| Task | Reason | New Estimate |
|------|--------|-------------|
| 2.5d-146 Trạm, đồ, thỏ dựng đứng (#146) | WIP chưa commit ở worktree `VuonTraNam-146` (sao lưu `origin/backup/agent-146-wip`); chờ hình 2.5D và quyết định của chủ project có tách story không (comment #146 ngày 27/11); hình theo [ke-hoach-ui-art.md](../../docs/ke-hoach-ui-art.md) (#215 đã đóng). `blocked` chỉ ghi trong `sprint-status.yaml`; file story giữ `Ready` vì không skill nào ghi trạng thái đó | 2 khi có hình |
| 2.5d-147 Ánh sáng và bóng (#147) | Chờ 146 | 1 |
| 2.5d-148 Hậu kỳ, trời, HUD (#148) | Chờ 147 và UX HUD theo [ke-hoach-ui-art.md](../../docs/ke-hoach-ui-art.md) | 1,5 |
| 2.5d-149 Hiệu năng mobile (#149) | Chờ 148 | 1,5 |

## Risks

| Risk | Probability | Impact | Mitigation |
|------|------------|--------|------------|
| Light mode kéo dài: không lượt Unity hay trình duyệt trong tuần | Cao | **Cao: không story nào giao được.** Cả năm story cần máy; sprint này không có việc chỉ cần đọc/sửa để bù | Chủ project chọn khung giờ PC rảnh (Goal Prerequisites); builder và QA ghi lệnh Unity còn lại trong PR; story ở `NOT ASSESSED`, không gộp khi chưa có ảnh của QA |
| Hàng gate dài: 191 cần 20 lượt, 212/198/173 mỗi story một lượt QA 18–30 phút và `tools/verify.sh --fast` trước gộp, 200 cần build web | Cao | Trung bình | Thứ tự: 191 trước (để QA tin kết quả test), rồi 212 → 198, rồi 173, 200; `tools/unity-gate.sh status`/`history` |
| Test chập chờn theo giờ thật (#166, #179) làm QA đỏ giả | Trung bình | Trung bình | QA ghi đúng tên test và tái hiện trên base trước khi loại trừ |
| PR #180 đổi nhịp kinh tế | Trung bình | Cao | Mô phỏng Slow theo tiêu chí; bảng trước/sau trong PR |
| 212 và 198 cùng sửa một hàm | Cao | Thấp | Làm nối tiếp hoặc chung một nhánh, hai PR theo issue |
| Story-200 mục chữ nhỏ cần quyết định cỡ chữ (Q6 của `docs/ke-hoach-ui-art.md`, chốt 29/11: sàn 32, thân 36, số HUD 48, chạm 126) | Trung bình | Thấp | Làm mipmap và phông đậm trước; cỡ chữ theo Q6 ở #222 |
| Hình 2.5D trễ, 146–149 đứng | Cao | Trung bình | Không chặn sprint này; carryover |

## Dependencies on External Factors

- Chủ project: khung giờ PC rảnh cho Unity; quyết định tách #146; duyệt ở các issue `cần-chủ-project`.
- Hình 2.5D theo [ke-hoach-ui-art.md](../../docs/ke-hoach-ui-art.md) và ADR-0008 (Accepted 29/11).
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

> **Scope check:** sprint gồm 5 story của bốn epic mới cộng carryover của Vườn 2.5D; chạy `/scope-check gan-bo` nếu #172 hoặc #177 bị kéo vào giữa sprint.

## Adoption bổ sung 01/12: #169

Coordinator yêu cầu nhận PR #266, story [169](../epics/do-hoa-va-giao-dien/story-169-bo-cuc-vuon-dau.md), Should Have, 1 ngày chưa gồm hàng Unity; giữ nguyên các story khác. PR-SPRINT bỏ qua (lean); QA plan hiện có, AC của story là đầu vào QA. Chỉ đọc/sửa/git khi QA #288 giữ heavy slot; ảnh và Unity PENDING. Không cam kết hoàn tất trong sprint nếu Home chưa nhả lượt.

## Adoption bổ sung 02/12: #270

Coordinator yêu cầu nhận PR #271, story [270](../epics/do-hoa-va-giao-dien/story-270-den-theo-gio.md), Should Have, 0,5 ngày chưa gồm hàng Unity; giữ nguyên các story khác. Tiêu chí theo comment design trên #270 ngày 29/11. PR-SPRINT bỏ qua (lean). Unity và ảnh PENDING tới khi Home nhả heavy slot.
