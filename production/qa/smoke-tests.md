# Smoke Tests — Vườn Trà Thỏ Trăng

> **Owner**: QA (issue #218). `/smoke-check` lấy mục "Smoke Test Scope" của QA plan sprint trước, rồi mới tới file này. Vì vậy mục đó trong QA plan phải ghi rõ "Checklist = smoke-tests.md A1–A5, B1–B3, cộng …"; QA plan sprint 2 ghi như vậy.
> **Last Updated**: 2026-11-28
> **Luật**: không thêm script mới. Mọi bước dưới đây dùng lệnh có sẵn: `python3 -I tools/conventions.py`, `tools/ci/core-tests.sh`, `tools/test.sh`, `tools/shot.sh`, `tools/verify.sh`, `tools/unity-gate.sh`. Lệnh Unity tự xếp hàng qua gate; không bao giờ mở `Unity.exe` cách khác.

Smoke check là cổng giữa "builder xong" và "giao QA Opus". Một PR không qua smoke thì chưa giao QA.

## 0. Môi trường

| Máy | Đặt trước khi chạy |
|---|---|
| PC (WSL2) | worktree trên `D:` (`/mnt/d/Projects/mrtg-wt/<tên>`), `export UNITY=/mnt/d/Unity/Editors/6000.6.10f1/Editor/Unity.exe`, `export UNITY_GATE_MAX_WAIT=1800`, chạy ngoài sandbox Claude Code |
| PC, Core tests | `DOTNET=/mnt/d/Unity/Editors/6000.6.10f1/Editor/Data/DotNetSdk/dotnet.exe tools/ci/core-tests.sh` (WSL không có .NET SDK); hoặc để CI chạy khi push |
| Mac | như `CLAUDE.md` "Checking Your Work" |
| **Light mode** (chủ project đang chơi) | chỉ chạy bước A1 và đọc kết quả CI của A2. Mọi bước cần Unity ghi `NOT RUN — light mode` kèm đúng lệnh; verdict tổng là **NOT ASSESSED**, không PASS |

Kiểm trước khi bắt đầu: `tools/unity-gate.sh status` (ai đang giữ, ai chờ, cờ PC bận nếu PR #208 đã gộp).

## A. Tự động (Phase 2 của `/smoke-check`)

| Bước | Lệnh | Cần Unity | Đạt khi |
|---|---|---|---|
| A1 Luật | `python3 -I tools/conventions.py` | không | `conventions: ok`, số vi phạm không tăng so với baseline |
| A2 Core tests | `commands.test` = `tools/ci/core-tests.sh` (hoặc CI `checks` trên đúng SHA) | không (dotnet) | dòng cuối `Passed! … Failed: 0`; số test không giảm so với main |
| A3 Test của vùng đổi | `tools/test.sh --changed` | có, qua gate | mọi test của vùng `tools/test-areas.tsv` map tới file đổi đều xanh; ghi vùng và số giây Unity nó in ra |
| A4 Trước khi gộp (Game/Editor/asset) | `tools/verify.sh --fast` | có, qua gate | seed nội dung, compile mọi assembly, EditMode không Slow xanh, save người chơi không đổi |
| A5 Sau một đợt gộp trên main | `tools/verify.sh` | có, qua gate | như A4 + ảnh preview + test Slow |

Sau mỗi bước Unity trên PC: `git status`, rồi `git checkout -- <file>` cho các file Unity tự ghi mà nhánh không cố ý đổi (`ProjectSettings/ProjectSettings.asset`, `Assets/Localization/LocalizationSettings.asset`, `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`, `Assets/VuonTra/Scenes/Garden.unity`, `Assets/VuonTra/Art/Placeholder/bg_*.png.meta`, `Assets/VuonTra/Art/Garden25D/Stations/gio-la.prefab`, `Assets/VuonTra/Art/Rabbit25D/B/RabbitB.controller`).

Lỗi đã biết, chỉ loại trừ khi tái hiện trên base cùng môi trường với đúng tên test: PlayerPrefs dùng chung (#191, PR #199), giờ thật (#166 `GardenScreenTests`, #179 `MapViewScreenTests(4,Default)`).

## B. Đường chơi chính (Phase 4 của `/smoke-check`)

Ảnh lấy bằng `tools/shot.sh <khung>` (vào `Logs/shot/<khung>.png`); tên khung có trong `tools/shot.sh --list` (không cần Unity). Chơi tay dùng bản build có sẵn hoặc bản web.

### Batch 1 — Ổn định (luôn chạy)

| # | Kiểm | Cách | Đạt khi |
|---|---|---|---|
| B1.1 | Bản build mở được | mở bản build hiện có (Mac, PC hoặc web) | tới màn vườn không lỗi, `Player.log` không có exception |
| B1.2 | Màn mở đầu và vườn | `tools/shot.sh 1-title 2-garden` | đúng bố cục, chữ đọc được |
| B1.3 | Lưu và mở lại | đóng app, mở lại; test `SaveStoreTests` (A3 vùng `save`) | vườn còn nguyên; không tạo `save.bad.json` |

### Batch 2 — Vòng chơi và thay đổi của sprint (luôn chạy)

| # | Kiểm | Cách | Đạt khi |
|---|---|---|---|
| B2.1 | Chạm trạm, thu, nâng cấp | `tools/shot.sh 3-moment 32-income 49-bac-tram` | số tăng, tiếng và rung có (`JuiceTests`) |
| B2.2 | Zoom ba mức | `tools/shot.sh z1-far z2-default z3-near` | ở gần nghe tiếng trạm (`StationSoundTests`) |
| B2.3 | Quay lại sau khi vắng | `tools/shot.sh 69-di-vang` | tấm "Mừng bạn quay lại" có số và, khi vắng ≥ 30 phút, thẻ "Đêm qua…" (`OvernightScreenTests`) |
| B2.4 | Tiệm | `tools/shot.sh 44-tiem` | mở được, giá đúng, không nút mua thật khi cờ kiếm tiền tắt |
| B2.5 | Ngày đêm và mưa | `tools/shot.sh 21-ban-ngay 21-hoang-hon 62-mua-ngay 62-mua-dem` | cảnh sắc, không trắng đục (art bible mục 4; story-212, story-198) |
| B2.6 | Thay đổi của từng story trong sprint | khung và test ghi trong `production/qa/qa-plan-sprint-<NN>-*.md` | như QA plan |

### Batch 3 — Dữ liệu và hiệu năng (bỏ qua khi `quick`)

| # | Kiểm | Cách | Đạt khi |
|---|---|---|---|
| B3.1 | Save cũ vẫn mở | `SaveCodecTests` (A2) | xanh |
| B3.2 | Nhịp kinh tế | `tools/test.sh EconomySimulation` (Slow, chỉ khi story đổi kinh tế) | ngưỡng của story giữ |
| B3.3 | Rác bộ nhớ ở vườn đầy | `AllocationTests` (vùng `ui`) | 0 byte mỗi khung (#123) |
| B3.4 | 2.5D (khi cờ 2.5D bật) | vùng `garden25d` | xanh; số fps chỉ ghi khi đo trên máy thật (story-149) |

### Nền tảng (`--platform mobile`)

Chỉ khi có bản Android/iOS (#41): chạm hai ngón zoom, màn dọc, vùng an toàn, tạm dừng khi vào nền rồi quay lại đúng thu nhập vắng mặt.

## C. Báo cáo

`/smoke-check` ghi `production/qa/smoke-<ngày>.md` với nguồn checklist ("Checklist source: `production/qa/smoke-tests.md`"), SHA, máy, từng bước PASS / FAIL / NOT RUN kèm lệnh, đường dẫn log (`Logs/`, `TestResults.xml`) và ảnh. Builder dán tóm tắt vào PR; QA Opus tự chạy lại phần mình cần theo `docs/studio/brief-qa.md`.
