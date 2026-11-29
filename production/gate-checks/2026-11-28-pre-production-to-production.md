## Gate Check: Pre-Production → Production

**Date**: 2026-11-28
**Checked by**: gate-check skill (issue #216), `workflow: standard`, `qa.level: standard`, `performance.enforce: warn`, `project.stage: Production`
**Why this gate**: `project.stage: Production` được đặt 26/11 bằng `set-stage.sh`, không qua gate. Bước 3d của `/adopt` yêu cầu chạy gate vào giai đoạn dự án đang ở. Gate Production → Polish đã chạy 26/11 ([FAIL](2026-11-26-production-to-polish.md)) và chưa có gì đổi cho các blocker của nó (smoke report, playtest).
**Director Panel**: bỏ qua — chạy với `--review solo`. Lý do: phiên này là worker không được sinh subagent; `review_mode` của dự án vẫn là `lean`, nên lần chạy sau (sau khi xong các blocker) phải chạy panel 2 người theo `workflow: standard` (`technical-director`, `producer`). Creative và Art không thuộc panel ở mức này; muốn đủ 4 thì đặt `modes.rigor: full`.

`artifact-check.sh --phase pre-production` và `--phase technical-setup` chạy trên `efd7a87`. Không chạy Unity hay Core tests trong phiên này (chủ project đang dùng PC). Kết quả test lấy từ CI: workflow `checks` (conventions + Core tests) thành công trên main `efd7a87`.

### Required Artifacts (mức `standard`): 4/6

- [x] **Sprint plan đầu tiên** — `production/sprints/sprint-001.md`, dẫn tới story file thật trong `production/epics/vuon-2-5d/`.
- [~] **Epics, có epic Foundation và Core** — có 1 epic (`vuon-2-5d`, Presentation). Không có epic Foundation/Core: các hệ thống đó (Lưu vườn, Trạm và thu nhập, Thỏ…) làm xong trước khi dùng studio và không còn việc mở. Ghi CONCERNS, không blocker. Issue #218 thêm epic cho bốn luồng việc đang chạy.
- [ ] **Mọi GDD hạng MVP đủ** — 5 GDD MVP (Trạm và thu nhập, Thỏ và sổ, Mở rộng vườn, Đi vắng, Cờ kiếm tiền) đủ 8 mục theo `gdd-structure-check.sh`. Hệ thống MVP "Save và mã hoá save" (hàng 10 systems-index) **không có GDD** dù code chạy. Blocker; issue #217 viết ngược.
- [ ] **`docs/architecture/architecture.md`** — ABSENT. Blocker.
- [x] **≥ 3 ADR Foundation** — ADR-0001, ADR-0002, ADR-0003 (`adr-status.sh`: layer Foundation).
- [x] **ADR Foundation và Core đều Accepted** — 6/6 Accepted, 0 Proposed.

Khuyến nghị ở mức `standard` (thiếu → CONCERNS):
- [x] Art bible đủ 9 mục, chủ project duyệt; ký AD-ART-BIBLE ghi `CONCERNS` (cuối `design/art/art-bible.md`).
- [ ] Control manifest — ABSENT.
- [ ] UX spec cho màn chính, HUD, tạm dừng — có `design/ux/hud.md`, `interaction-patterns.md`, cả hai `Draft`, chưa `/ux-review`; không có spec màn vườn hay màn tạm dừng.
- [ ] Entity inventory `design/assets/entity-inventory.md` — ABSENT (có `asset-manifest.md` và 3 spec 2.5D).
- [ ] Vertical slice có REPORT.md, đã chơi, có playtest — không có. Slice 2.5D đang dựng (story-145 xong, 146 dừng). Theo luật gate: chưa dựng → CONCERNS, không FAIL.

### Quality Checks: 4/10 passing

- [x] Mọi ADR có `## Engine Compatibility` ghi phiên bản engine.
- [x] Mọi ADR có `## ADR Dependencies`.
- [x] Sprint plan dẫn tới story file thật (`production/epics/vuon-2-5d/story-14[5-9]-*.md`).
- [x] Test Logic: CI `checks` xanh trên `efd7a87` (Core tests, không cần Unity). `testing.strict` mặc định `true`.
- [?] Test Integration (EditMode cần Unity) — NOT ASSESSED trong phiên này: light mode. Lệnh khi PC rảnh: `export UNITY=/mnt/d/Unity/Editors/6000.6.10f1/Editor/Unity.exe UNITY_GATE_MAX_WAIT=1800; tools/verify.sh --fast` trên một worktree `D:`.
- [ ] Core loop vui đã được xác nhận bằng playtest — không có playtest report. Theo luật gate, chưa ai chơi slice → NOT ASSESSED, không phải NO.
- [ ] Kiến trúc không còn câu hỏi mở ở Foundation/Core — không có tài liệu kiến trúc để kiểm.
- [ ] GDD + kiến trúc + epic nhất quán — chưa chạy `/review-all-gdds`, `/architecture-review`.
- [ ] UX spec phủ mục UI của GDD MVP; accessibility tier — `design/accessibility-requirements.md` ABSENT.
- [?] Hiệu năng — `performance.target_framerate: 60`, không có số đo (story-149 chưa làm). `enforce: warn` nên chỉ là CONCERNS.

Cross-reference: 9 GDD đều có code tương ứng trong `Assets/VuonTra/Core`; ngược lại, `Core/Overnight.cs`, `Game/Audio/*`, `Core/SaveCodec.cs` có code mà không có GDD (#217). Test framework: dự án dùng `.github/workflows/checks.yml`, không phải `tests.yml` mà `artifact-check.sh` tìm — có, khác tên.

### Blockers

1. **Không có `docs/architecture/architecture.md`** — chạy `/create-architecture` (đọc 6 ADR và `Assets/VuonTra/{Core,Game}`), rồi `/architecture-review`.
2. **Hệ thống MVP Lưu vườn không có GDD** — `/reverse-document design Assets/VuonTra/Core/SaveCodec.cs` (issue #217).
3. **NOT ASSESSED: test EditMode cần Unity** — không chạy trong light mode; lệnh ở trên.

### Recommendations

- Sau #217 và `/create-architecture`: `/create-control-manifest`, rồi chạy lại `/gate-check production` có panel `lean`.
- Một playtest ghi lại (`/playtest-report`) trên bản build hiện có trước khi M1 xong; đây là khuyến nghị ở gate này và bắt buộc ở gate Polish.
- Không đổi stage: dự án vẫn là `Production`; gate FAIL không hạ stage, chỉ ghi rằng hồ sơ chưa đủ để chứng minh nó.

### Verdict: FAIL

Hai artefact bắt buộc ở mức `standard` vắng (tài liệu kiến trúc tổng, GDD hệ thống Lưu vườn MVP) và test cần Unity chưa chạy. `project.stage` giữ `Production` (không ghi gì vào `project.yaml` hay `production/stage.txt`).
