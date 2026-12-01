# Project Stage Analysis

**Date**: 2026-11-28 (`/project-stage-detect`, issue #216; bản trước 2026-11-26 nằm trong lịch sử git của file này)
**Stage**: Production
**Stage Confidence**: CONCERNS — stage cấu hình (`Production`) khớp heuristic (65 file `.cs` trong `Assets/VuonTra/Core`, 108 trong `Game`, nhiều PR gộp mỗi ngày), nhưng stage được đặt bằng `set-stage.sh` chứ không qua gate, và gate vào Production chạy ngày 28/11 là FAIL ([báo cáo](gate-checks/2026-11-28-pre-production-to-production.md)). Tín hiệu vì thế không một chiều: code ở Production, hồ sơ kiến trúc còn ở Technical Setup.

`workflow: standard` (từ `modes.rigor: standard`). Chỉ các tài liệu bắt buộc ở mức này được tính là thiếu.

## Completeness Overview

- **Design**: 9 GDD đủ 8 mục, viết ngược từ code 26/11, 0 đã `/design-review`. Ba hệ thống có code mà chưa có GDD: Chuyện đêm qua (`Core/Overnight.cs`, #174), Âm thanh và rung (`Game/Audio`, #178), Lưu vườn (`Core/SaveCodec.cs`, `Game/SaveStore.cs`, `Core/CloudSave.cs`) — issue #217. Art bible 9 mục, chủ project duyệt, AD sign-off CONCERNS. UX: 2 spec `Draft`.
- **Code**: 196 file C# khoảng 48 400 dòng (Core 65 file / 12 300 dòng, Game 108 / 27 500, Editor 23 / 8 600). Thư mục lớn: `Game/UI`, `Game/Garden25D`, `Game/Rabbit25D`, `Game/Audio`, `Game/Store`, `Game/Platform`.
- **Architecture**: 6 ADR Accepted (Core thuần C#, ScriptableObject, seam Storefront/Ads/Analytics, cờ Monetization, hướng 2.5D, camera và renderer 2.5D). Thiếu `architecture.md`, `control-manifest.md`, `tr-registry.yaml`.
- **Production**: 1 epic (`vuon-2-5d`), 5 story (1 Complete, 1 dừng, 3 Ready). Sprint 1 (26/11–3/12) có 1/5 story xong. 61 issue mở; việc thật hai ngày qua (gắn bó #172–#178, lỗi hình #168–#212, bản web #200, harness PC #202–#213) chạy ngoài story và sprint — issue #218 đưa vào epic và sprint 2.
- **Tests**: 128 file test EditMode (41 400 dòng). CI `checks` (conventions + Core tests) thành công trên main `efd7a87`. Test cần Unity: không chạy trong lần này (light mode).

## Stage Classification Rationale

Mọi hệ thống của vòng chơi đã có code; vườn đang được làm lại sang 2.5D (epic `vuon-2-5d`) và đợt gắn bó đang gộp. Không có dấu hiệu Polish: chưa có smoke report, playtest, hay đo hiệu năng. Production là đúng; điều thiếu là bằng chứng gate cho Production, không phải code.

## Gaps Identified

1. **Việc không qua story.** Phần lớn PR từ 26/11 không có story file và không trong sprint. Hỏi: từ sprint 2 mọi issue nhận làm có story trước khi builder bắt đầu? (Đề xuất: có, issue #218 và #219.)
2. **Ba hệ thống có code mà không có GDD** (Chuyện đêm qua, Âm thanh, Lưu vườn). Đề xuất `/reverse-document design` (issue #217).
3. **Không có tài liệu kiến trúc tổng và control manifest** dù có 6 ADR. Hỏi: viết ngay để gate vào Production qua, hay chấp nhận rủi ro tới khi xong M1? Đề xuất `/create-architecture` rồi `/create-control-manifest`.
4. **Chưa ai chơi thử có ghi lại.** Gate cần ít nhất một playtest. Hỏi chủ project: lần chơi tay gần nhất là bản nào, có ghi chú không?
5. **Câu `INTENT UNKNOWN` trong GDD** chờ chủ project.

## Recommended Next Steps

1. Gộp bốn PR studio (#216–#219): kế hoạch di trú, GDD, epic + story + sprint 2, ánh xạ quy trình.
2. Builder nhận việc theo sprint 2 qua `/story-readiness` → `/dev-story`; QA Opus theo mẫu brief (PR #210).
3. Session kỹ thuật: `/create-architecture`, `/architecture-review`, `/create-control-manifest`, `/setup-engine refresh`.
4. Khi PC rảnh: `/smoke-check sprint` theo `production/qa/smoke-tests.md` và một playtest.

## Role-Specific Recommendations

- **Builder (code)**: chỉ làm issue có story; `/dev-story`, `/story-done`; `tools/test.sh --changed` qua gate.
- **QA Opus**: `/code-review` + kiểm AC theo `/qa-plan` + `visual-critic-gate` độc lập; comment theo mẫu `brief-qa.md`.
- **Design**: #215 (art bible, asset spec cho UI 2.5D), rồi `/ux-design`, `/ux-review`.
- **Điều phối**: `/sprint-plan`, `/sprint-status` giữa tuần, `/retrospective` cuối sprint 2.

## Follow-Up Skills to Run

`/reverse-document` · `/create-epics` · `/create-stories` · `/sprint-plan new` · `/qa-plan sprint` · `/create-architecture` · `/architecture-review` · `/create-control-manifest` · `/smoke-check sprint` · `/playtest-report` · `/gate-check production`

## Appendix: File Counts by Directory

| Thư mục | File |
|---|---|
| `Assets/VuonTra/Core` | 65 `.cs` |
| `Assets/VuonTra/Game` | 108 `.cs` |
| `Assets/VuonTra/Editor` | 23 `.cs` |
| `Assets/Tests/EditMode` | 128 `.cs` |
| `design/gdd` | 11 `.md` (9 GDD + concept + index) |
| `design/ux` | 2 |
| `docs/architecture` | 6 ADR |
| `production/epics` | 1 epic, 5 story |
| `production/sprints` | 1 |
| `production/qa` | 1 QA plan, 0 smoke, 0 playtest |
