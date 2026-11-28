# Adoption Plan

> **Generated**: 2026-11-28 (`/adopt full`, issue #216; chạy theo `.claude/skills/adopt/` và các phase trong `references/`)
> **Project phase**: Production (`project.stage: Production`; heuristic khớp: 65 file trong `Assets/VuonTra/Core`, mỗi tuần nhiều PR gộp)
> **Engine**: Unity 6000.6.10f1 (URP 17.6, C#)
> **Template version**: Claude Code Game Studios 1.3.0, rigor `standard`, automation `guided`, review mode `lean`
> **Lần trước**: [adoption-plan-2026-11-26.md](adoption-plan-2026-11-26.md). Bản này đọc lại trạng thái thật, không so từng dòng với bản trước.

Làm theo thứ tự. Đánh dấu từng mục khi xong. Chạy lại `/adopt` sau Bước 3.

Mọi kiểm ở đây chỉ đọc file và chạy script của studio (`artifact-check.sh`, `gdd-structure-check.sh`, `adr-status.sh`, `story-facts.sh`, `project-coherence.sh`). Không chạy Unity hay Core tests: chủ project đang dùng PC (light mode). Kết quả CI trên main `efd7a87`: `checks` thành công (conventions + Core tests).

---

## Kết luận

**Tương thích với skill studio: có, không còn khoảng trống BLOCKING.** Định dạng tài liệu đạt: 9 GDD đủ cả 8 mục, 6 ADR đủ 5 mục cần và `Status: Accepted`, 5 story đọc được Status và AC. Khoảng trống còn lại là **cách làm**, không phải định dạng: từ 26/11 hầu hết việc (gắn bó #172–#178, lỗi hình #168–#212, bản web #200, harness PC #202–#213) chạy bằng issue và PR mà không có story, epic hay sprint. Ba hệ thống có code mà chưa có GDD, và tài liệu kiến trúc tổng vẫn chưa có.

```
## Adoption Audit Summary
Phase detected: Production
Engine: configured (Unity 6000.6.10f1)
GDDs audited: 9 (9 đủ 8 mục; 0 đã /design-review)
ADRs audited: 6 (6 đủ mục)
Stories audited: 5 (1 Complete, 4 Ready; file story-146 lệch với sprint-status)

Gap counts:
  BLOCKING: 0
  HIGH:     7
  MEDIUM:   9
  LOW:      4
```

Review mode resolves to `lean` — từ `modes.rigor: standard`, không có gì ghim nó.

## Kết quả kiểm theo phase

| Kiểm | Kết quả |
|---|---|
| 2a GDD | `gdd-structure-check.sh` từng file: 9/9 có Overview, Player Fantasy, Detailed Rules, Formulas, Edge Cases, Dependencies, Tuning Knobs, Acceptance Criteria; header `> **Status**: Implemented` (giá trị hợp lệ). Không có `PLACEHOLDER`. |
| 2a GDD còn thiếu | Code không có GDD: `Core/Overnight.cs` (Chuyện đêm qua, #174), `Game/Audio/*` + `Core/HapticMotor.cs` (âm thanh, rung; #178, #124, #63), `Core/SaveCodec.cs` + `Game/SaveStore.cs` + `Core/CloudSave.cs` (lưu vườn). Ba hàng 10, 11, 13 của systems-index là `Not Started` dù code đã chạy. |
| 2b ADR | `adr-status.sh`: 6 accepted, 0 no_status. Cả 6 có `## ADR Dependencies`, `## Engine Compatibility`, `## GDD Requirements Addressed`, `## Performance Implications`. ADR-0005 có chữ sau "Accepted" ở dòng Status; script vẫn đọc đúng `Accepted`. |
| 2c systems-index | Không có giá trị Status trong ngoặc. Giá trị hợp lệ (`In Review`, `Not Started`, `In Progress`). **Thiếu cột Layer** (có Category, Priority, Status). Chưa có hàng cho các tính năng gắn bó (#172, #173, #175, #176, #177). |
| 2d Story | 5/5 có Status, AC dạng `- [ ]`, ADR. 0/5 có TR-ID (chưa có registry). `Manifest Version: none`. story-146: file ghi `Ready`, `sprint-status.yaml` ghi `in-progress`, thực tế WIP dừng ở worktree `VuonTraNam-146` chờ hình và quyết định tách (comment #146 ngày 27/11). |
| 2e Hạ tầng | Có: `production/sprint-status.yaml`, `project.stage`, `docs/engine-reference/unity/VERSION.md`. Thiếu: `docs/architecture/tr-registry.yaml`, `control-manifest.md`, `requirements-traceability.md`, `architecture.md`. VERSION.md còn "NOT SOURCEABLE" cho breaking changes 6000.4 → 6000.6. |
| 2f Config | `project.yaml` có engine, naming, performance, commands. `engine.path` và `commands.build` chỉ chạy trên Mac: PR #214 (#213) đang sửa, không sửa ở đây. |
| 2g v1.0 | Không phải dự án v1.0 (`project.yaml` có sẵn, `stage.txt` khớp). Không cần `migrate-v1-config.sh`. |
| `artifact-check.sh` | NO_CHECK 25/49. ABSENT: `gdd-cross-review-*`, `architecture.md`, `architecture-review-*`, `control-manifest.md`, `accessibility-requirements.md`, `.github/workflows/tests.yml` (dự án dùng `checks.yml`), `entity-inventory.md`, vertical slice, `production/qa/playtests/*`, `production/security/*`. SHORT: `design/ux/*.md` 2/3. |
| `project-coherence.sh` | 3 MATCH, 0 DIFFERS, 2 NOT CHECKED (không có editor Mac trên PC; Unity không có một file dự án duy nhất). |

---

## Step 1: Fix Blocking Gaps

Không có khoảng trống BLOCKING.

---

## Step 2: Fix High-Priority Gaps

- [ ] **2.1 Ba hệ thống có code mà không có GDD.** `/create-stories` không sinh được story cho chúng và `/propagate-design-change` không thấy chúng. Sửa: `/reverse-document design Assets/VuonTra/Core/Overnight.cs`, `… Assets/VuonTra/Game/Audio`, `… Assets/VuonTra/Core/SaveCodec.cs`. **Ai:** điều phối, issue #217. **Unity:** không. **Thời gian:** 1 phiên.
- [ ] **2.2 Việc đang chạy không có epic và story.** 4 luồng việc (đồ hoạ và giao diện, bản web, gắn bó, harness) có hơn 30 issue mở mà không có story file; sprint 1 chỉ có epic Vườn 2.5D. Sửa: `/create-epics` cho bốn luồng, `/create-stories` cho issue vào sprint 2, `/sprint-plan new`. **Ai:** điều phối, issue #218. **Unity:** không. **Thời gian:** 1 phiên.
- [ ] **2.3 `CLAUDE.md` chưa nói quy trình studio khớp với cách agent thật sự làm** (builder, QA Opus độc lập, gộp khi CI xanh và QA đạt). Agent đọc `CLAUDE.md` trước nên bỏ qua `/dev-story`, `/story-done`. Sửa: mục "Studio workflow on this project" trong `CLAUDE.md` và bảng ánh xạ trong `HUONG-DAN-STUDIO.md`, khớp mẫu brief của PR #210. **Ai:** điều phối, issue #219. **Unity:** không. **Thời gian:** 30 phút.
- [ ] **2.4 Không có `docs/architecture/architecture.md`.** Là blocker của gate vào Production (xem [gate 28/11](../../production/gate-checks/2026-11-28-pre-production-to-production.md)). Sửa: `/create-architecture`, đọc 6 ADR và `Assets/VuonTra/{Core,Game}`. **Ai:** session kỹ thuật. **Unity:** không. **Thời gian:** 1 phiên.
- [ ] **2.5 Engine reference 6000.6 chưa tra nguồn** (VERSION.md: "NOT SOURCEABLE"). Story-146–149 dựa vào Forward+ và bóng sprite. Sửa: `/setup-engine refresh` (cần mạng, không cần Unity). **Thời gian:** 30 phút.

---

## Step 3: Bootstrap Infrastructure

### 3a. Register existing requirements (creates tr-registry.yaml)
Chạy `/architecture-review` sau 2.1 và 2.4: dựng TR registry từ 12 GDD và 6 ADR.
**Time**: 1 session · **Unity**: không
- [ ] `docs/architecture/tr-registry.yaml` created

### 3b. Create control manifest
Chạy `/create-control-manifest` từ 6 ADR Accepted. Luật đầu tiên phải là luật của `CLAUDE.md` và `tools/conventions.py` (không comment, không toán hoạt ảnh trong `Game`, không `Update()` mới, không workaround); manifest không thêm luật trái với checker.
**Time**: 30 min · **Unity**: không
- [ ] `docs/architecture/control-manifest.md` created

### 3c. Create sprint tracking file
`production/sprint-status.yaml` đã có từ sprint 1. Sprint 2 (30/11–6/12) do issue #218 ghi bằng `/sprint-plan new`; từ đó chỉ `/dev-story` và `/story-done` sửa file này.
- [x] `production/sprint-status.yaml` có
- [ ] sprint 2 ghi đè sprint 1, carryover #146–#149

### 3d. Set authoritative project stage
`project.stage: Production` được đặt 26/11 bằng `set-stage.sh`, không qua gate. `/gate-check production` chạy lại ngày 28/11: **FAIL** (thiếu `architecture.md`, GDD hệ thống Lưu vườn MVP). Stage giữ `Production`; gate không hạ stage. Chạy lại gate sau 2.1, 2.4.
- [x] Gate chạy và ghi báo cáo
- [ ] Gate PASS hoặc CONCERNS được chủ project chấp nhận

---

## Step 4: Medium-Priority Gaps

- [ ] **4.1 systems-index thiếu cột Layer và hàng cho tính năng gắn bó.** Sửa trong issue #217. 5 phút.
- [ ] **4.2 Trạng thái story-146 lệch ba nơi.** Khi sprint 2 ghi `sprint-status.yaml`, ghi `blocked` với lý do (chờ hình #146 và quyết định tách story của chủ project); file story đổi `Status` qua `/dev-story` khi B nhận lại, không sửa tay. Issue #218.
- [ ] **4.3 Không có danh sách smoke và báo cáo smoke.** `/smoke-check` lấy đường chơi từ `production/qa/smoke-tests.md` (issue #218). Báo cáo `production/qa/smoke-<ngày>.md` cần một lần chạy: Core tests (CI hoặc dotnet của Unity) và phần Unity qua gate khi PC rảnh.
- [ ] **4.4 0/9 GDD qua `/design-review` (12 sau #217).** Chủ project trả lời các dòng `INTENT UNKNOWN`, rồi `/design-review design/gdd/<file>.md` từng file, `systems-index` đổi sang `Approved`; sau đó `/review-all-gdds`.
- [ ] **4.5 Chưa có playtest ghi lại.** `/playtest-report` sau một lượt chơi tay của chủ project (bản Mac, bản web hoặc PC). Gate vào Production (khuyến nghị) và gate Polish (bắt buộc) cần nó.
- [ ] **4.6 UX spec.** `design/ux/hud.md`, `interaction-patterns.md` ở `Draft`, chưa `/ux-review`; thiếu spec màn vườn, `design/accessibility-requirements.md`. Kế hoạch UI art của worker khác ở #215 lo phần art bible và asset spec; spec UX dùng `/ux-design` sau khi #215 chốt.
- [ ] **4.7 Không có milestone file.** Viết `production/milestones/m1-vertical-slice-2-5d.md` và `m2-phat-hanh-mem-android.md` từ `.claude/docs/templates/milestone-definition.md`, dẫn tới `docs/de-xuat-2-5d.md` §6 và `docs/phat-hanh/LO-TRINH-KIEM-TIEN.md`.
- [ ] **4.8 AD-ART-BIBLE ở CONCERNS.** Hai việc cuối `design/art/art-bible.md`; nằm trong phạm vi #215.
- [ ] **4.9 Hai tính năng gắn bó đã gộp chưa có trong GDD** ngoài 2.1: #174 (thuộc 2.1) và #178 (thuộc 2.1). Ba PR mở #180, #183, #190 phải sửa GDD liên quan trước khi gộp (AC trong story của sprint 2).

---

## Step 5: Optional Improvements

- [ ] **5.1** Story chưa có TR-ID; tự có sau 3a, không sinh lại story đang làm.
- [ ] **5.2** `design/registry/entities.yaml` chưa có mục nào: `/consistency-check` sau 2.1.
- [ ] **5.3** `.claude/docs/technical-preferences.md` đã điền (Forbidden Patterns lặp luật `CLAUDE.md`, Allowed Libraries), nhưng "Architecture Decisions Log" dừng ở ADR-0005; thêm ADR-0006 khi sửa file này lần tới.
- [ ] **5.4** `artifact-check.sh` tìm CI ở `.github/workflows/tests.yml`; dự án dùng `checks.yml`. Ghi "có, khác tên" trong báo cáo gate thay vì đổi tên CI.

---

## What to Expect from Existing Stories

5 story của Vườn 2.5D tiếp tục chạy với mọi skill studio. Kiểm TR-ID và Manifest Version tự qua khi trường đó vắng. Không sinh lại story-145 (Complete) hay story-146 (đang dở).

---

## Ai làm gì, cần Unity hay không

| Mục | Ai | Skill | Unity |
|---|---|---|---|
| 2.1, 4.1 | điều phối (#217) | `/reverse-document` | không |
| 2.2, 3c, 4.2, 4.3 (danh sách) | điều phối (#218) | `/create-epics`, `/create-stories`, `/sprint-plan`, `/qa-plan` | không |
| 2.3 | điều phối (#219) | — | không |
| 2.4, 3a, 3b | session kỹ thuật | `/create-architecture`, `/architecture-review`, `/create-control-manifest` | không |
| 2.5 | session kỹ thuật | `/setup-engine refresh` | không |
| 4.3 (báo cáo) | QA | `/smoke-check sprint` | có, qua gate khi PC rảnh |
| 4.4 | chủ project rồi điều phối | `/design-review`, `/review-all-gdds` | không |
| 4.5 | chủ project chơi, QA ghi | `/playtest-report` | bản build có sẵn |
| 4.6, 4.8 | design (#215) | `/ux-design`, `/ux-review`, `/art-bible` | ảnh chứng thì có |
| 4.7 | điều phối | mẫu milestone | không |

## Re-run

Chạy lại `/adopt` sau Bước 3, rồi `/gate-check production`.
