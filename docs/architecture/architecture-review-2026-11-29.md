# Architecture Review Report

Date: 2026-11-29
Mode: full
Workflow: standard
Engine: Unity 6000.6.10f1 (URP 17.6)
GDDs Reviewed: 12 (11 GDD hệ thống + `game-concept.md`; `systems-index.md` đọc làm chỉ mục)
ADRs Reviewed: 7 (ADR-0001 … ADR-0006 Accepted, ADR-0008 Proposed; ADR-0007 không có trên `main`)
Issue: #231

Reviewed-Content-Hash: docs/architecture/adr-0001-core-thuan-csharp.md 1f96b4c1673f270f80b8a0b685d37c9468b40fd6
Reviewed-Content-Hash: docs/architecture/adr-0002-scriptableobject-data.md 4da30808692f62b0663d96af8e1ed9ecd72c5c3c
Reviewed-Content-Hash: docs/architecture/adr-0003-seam-storefront-ads-analytics.md 88539084f1bbd59ffb1ad7c19ac843d32f04018c
Reviewed-Content-Hash: docs/architecture/adr-0004-co-monetization.md a796b8ff717ce7b9a12eda3b9081bc55ad443866
Reviewed-Content-Hash: docs/architecture/adr-0005-huong-2-5d.md 732dc096d579cf799cd29e2ad993ce5265907c3a
Reviewed-Content-Hash: docs/architecture/adr-0006-camera-va-renderer-vuon-2-5d.md f16826feef0e7643aba216cf9bcf34bb30e42852
Reviewed-Content-Hash: docs/architecture/adr-0008-hinh-2-5d-theo-tho-b.md 2622df55089c323acceb5fa6c704795a72a980b9
Reviewed-Content-Hash: design/gdd/am-thanh-va-rung.md e6d3335deb0b939c80e2c6723bb840931e04f8e0
Reviewed-Content-Hash: design/gdd/chuyen-dem-qua.md 9a03ede95a3b7cbdb9ef871b5de33a67ea73dde1
Reviewed-Content-Hash: design/gdd/co-kiem-tien.md 135f542a336739c2555278681796c849ef23d668
Reviewed-Content-Hash: design/gdd/di-vang.md 463b33b8b0f26de68061a19a73d2d7e4df4915c7
Reviewed-Content-Hash: design/gdd/game-concept.md cd03d6f7c0c2ce19d0c58ac5ea8cea1f6f1ce0e0
Reviewed-Content-Hash: design/gdd/luu-vuon.md 39827805b2ba7d835e51d9d92282fd97a2ad5f05
Reviewed-Content-Hash: design/gdd/mo-rong-vuon-va-ban-do.md 96bdbbb6c8d568651a2b2710445b7d8bc16834b3
Reviewed-Content-Hash: design/gdd/mua-va-le-hoi.md efa4f1d26ed1e8b54cec0e9ebb8e498157c238d3
Reviewed-Content-Hash: design/gdd/nhiem-vu-ngay-tuan-thang.md 993c91d63604fe863832f831073541ed9d4fafa0
Reviewed-Content-Hash: design/gdd/systems-index.md 762ee6abc0d689a165e27c5110257abcabfc5c9b
Reviewed-Content-Hash: design/gdd/tho-va-so-suu-tam.md d500e277a12d8951311dffb857d6abb528a8fa1c
Reviewed-Content-Hash: design/gdd/tiem-va-ca-rot-vang.md c0d5285446ea615a53bc0bf1dd3034b1ce80a324
Reviewed-Content-Hash: design/gdd/tram-va-thu-nhap.md 449cc8013c869b7fb9b18c8dc2dfcc8ae40858dd
Reviewed-Content-Hash: design/gdd/tro-choi-nho.md 55d95a61556044eb90dbb4bb3c1a1d08fa53afc0
Reviewed-Content-Hash: docs/architecture/tr-registry.yaml f504d34c84572d5d53e25ffbf81a0590ea9e3bea
Reviewed-Content-Hash: docs/architecture/architecture.md 16a537bb19ab622500a25ddeea222d357f0ba07b
Reviewed-Content-Hash: docs/engine-reference/unity/VERSION.md fa9a8dcdd864ee3b3ea6ecc11a1915c619bf8fc8
Reviewed-Content-Hash: docs/engine-reference/unity/breaking-changes.md 10af72bf0a6bd9cd2de1a5657d367f9c7df917db
Reviewed-Content-Hash: docs/engine-reference/unity/current-best-practices.md 8f4f1630bf0a2454b5bea56a6fe2c0856afeb6f9
Reviewed-Content-Hash: docs/engine-reference/unity/deprecated-apis.md e106cddd5246d25e1e0b88378b2b94ac9d27bc7c
review-receipts: matched no file: docs/engine-reference/unity/modules/*.md
Reviewed-Content-Hash: project.yaml 44656297af8742c051ae30e462ccb7d438bbd474
Reviewed-Content-Hash: .claude/docs/technical-preferences.md 3b8b85b33534a031e00be90154970ef6780163a5
Reviewed-Content-Hash: .claude/skills/architecture-review/SKILL.md 8c1dd9d6f27f396e3b769b939de27d780d7c486a
Reviewed-Content-Hash: .claude/skills/architecture-review/references/1-load.md 9a65759ebdbb2cb1f9744775bfed18cb25e76347
Reviewed-Content-Hash: .claude/skills/architecture-review/references/2-extract-requirements.md d08ea0b0e9ab9760b0d8bfe0cd9115f0bc40f8e2
Reviewed-Content-Hash: .claude/skills/architecture-review/references/3-traceability.md bb7b6b65c5e5e5b8869fa692413aa831615dede7
Reviewed-Content-Hash: .claude/skills/architecture-review/references/4-conflicts.md 0d30f8173b23248a32523a365b606dd1ce9642ab
Reviewed-Content-Hash: .claude/skills/architecture-review/references/5-engine.md 9a0de3ccca214e473e9433450462e0c6e57f9de2
Reviewed-Content-Hash: .claude/skills/architecture-review/references/6-document-coverage.md dcce78482ec2ce60048989b6f9d1f797dd0a9a0e
Reviewed-Content-Hash: .claude/skills/architecture-review/references/7-report.md a43e17378df952791974dab5f10d7a98c16156fe
Reviewed-Content-Hash: .claude/skills/architecture-review/references/8-write.md bf6d8946fc7b9e19eda7f65503a5c8f593a0d2b1
Reviewed-Content-Hash: .claude/skills/architecture-review/references/9-handoff.md ade419da14b200ae3bc8d00ed3f2c04707a6275b
Reviewed-Content-Hash: .claude/skills/architecture-review/references/lens-engine.md d7770f2737d185cf51a338aaf550fa01b773fb07

Freshness check: `RECEIPT: NONE`, chưa có báo cáo trước; đây là lần đầu, có dấu.

---

### Traceability Summary

Total requirements: 42 (đăng ký mới ở [tr-registry.yaml](tr-registry.yaml), tất cả `active`)
✅ Covered: 23
🟡 Covered (Proposed): 1
⚠️ Partial: 10
❌ Gaps: 8

Ma trận đầy đủ: [requirements-traceability.md](requirements-traceability.md). Story chưa trích TR-ID nào (`registry.sh validate`: 23 tệp trong `production/epics`, `tr_unknown 0`); `/create-stories` lần sau ghi TR-ID vào dòng `Requirement`.

### Coverage Gaps (no ADR exists)

  ❌ TR-luu-001: luu-vuon.md → Lưu vườn → save JSON có phiên bản, nâng cấp tiến, chỉ đọc khi save mới hơn
     Suggested ADR: "/architecture-decision Định dạng save và nâng cấp phiên bản"
     Domain: Persistence · Engine Risk: LOW (Core thuần, `System.IO` ở Game)
  ❌ TR-luu-002: luu-vuon.md → Lưu vườn → ghi qua `save.tmp` rồi đổi tên; giữ `save.bad.json`
     Suggested ADR: cùng ADR trên · Domain: Persistence · Engine Risk: LOW
  ❌ TR-chuyendem-002: chuyen-dem-qua.md → Chuyện đêm qua → khối `"overnight"` trong save
     Suggested ADR: cùng ADR trên (luật thêm khối mới) · Domain: Persistence · Engine Risk: LOW
  ❌ TR-divang-002: di-vang.md → Đi vắng → nguồn thời gian tiêm được, chống lùi đồng hồ
     Suggested ADR: "/architecture-decision Nguồn thời gian" · Domain: Timing · Engine Risk: LOW. `DateTime.Now` được gọi 5 lần trong 2 tệp (`Game/Audio/Sfx.cs` 2, `Game/UI/GardenScreen.cs` 3); `DateTimeOffset.Now` được đọc thẳng ở `GardenScreen.cs` dòng 1285 và 4329, `GameRunner.Offers.cs` dòng 17 và `GameRunner.PlanReminders` (`GameRunner.cs` dòng 1283). Test chập chờn theo giờ: #166 đến từ `PlanReminders`, #179 từ `GardenScreen.cs` (ADR-0010); sửa ở #253.
  ❌ TR-amthanh-003: am-thanh-va-rung.md → Âm thanh → cài đặt trong PlayerPrefs
     Suggested ADR: một mục của ADR save · Domain: Persistence · Engine Risk: MEDIUM trên PC (PlayerPrefs của Editor nằm trong registry Windows, dùng chung mọi checkout: #188, #191)
  ❌ TR-tronho-003: tro-choi-nho.md → Trò nhỏ → màn uGUI dựng bằng code
     Suggested ADR: "/architecture-decision UI dựng bằng code với uGUI" · Domain: UI · Engine Risk: LOW
  ❌ TR-nentang-001: game-concept.md → Nền tảng → màn dọc, vùng an toàn, vi/en, phông có dấu
     Suggested ADR: "/architecture-decision Chữ và bản địa hoá" · Domain: Platform/Localization · Engine Risk: LOW
  ❌ TR-nentang-002: game-concept.md → Nền tảng → bản web WebGPU/WebGL 2, DPR
     Suggested ADR: "/architecture-decision Bản web" · Domain: Platform · Engine Risk: HIGH (NOT SOURCEABLE trong engine reference)

Partial (⚠️), lý do chung: quyết định có trong code nhưng ADR chỉ phủ một phần. ADR-0003 vẽ `IStorefront`, `IRewardedAds`, `IAnalytics`, `ICloudSave` và có luật chung "seam mới must theo cùng mẫu", nhưng không kể `IAccountService`, `IReviewPrompt`, `IHapticMotor`, thông báo, và không nói luật chọn bản mây (TR-kiemtien-004, TR-luu-003, TR-amthanh-002, TR-divang-003): thêm các seam đó vào bảng GDD Requirements của ADR-0003 là đủ. ADR-0002 ghi ngoại lệ "bảng loài thỏ, gói, lễ hội là mảng tĩnh Core" nhưng không quyết (TR-tho-002, TR-tiem-004): chờ câu 12 trong `docs/studio/cau-hoi-cho-chu.md` (PR #242). TR-tram-003 (một nhịp, không `Update()` mới) là luật của `CLAUDE.md` và `tools/conventions.py`, chưa có ADR. TR-mua-002 phụ thuộc ADR nguồn thời gian. TR-nentang-003 dựa vào số đo #149 và ADR-0008 (Proposed).

### Cross-ADR Conflicts

## Conflict: ADR-0008 vs ADR-0005, ADR-0006
Type: Pattern / State
ADR-0005 claims: thỏ là PSB rig + Animator; dùng lại hình màu nước hiện có.
ADR-0006 claims: `CameraSpec.DefaultDistance` 35 m (Decision 1, 3).
ADR-0008 claims (Proposed): thỏ là khung sprite từ video; vẽ lại mọi hình; khoảng cách mặc định 23–26 m.
Impact: hai bên không cùng Accepted nên chưa vỡ gì; story đọc ADR-0005/0006 sẽ làm theo bản cũ tới khi ADR-0008 được duyệt. ADR-0008 đã khai báo `Amends` đúng cách.
Resolution options:
  1. Chủ project trả lời Q1, Q2, Q5 (`docs/ke-hoach-ui-art.md`), `/architecture-decision accept ADR-0008`, rồi ghi "Amended by ADR-0008" vào ADR-0005/0006.
  2. Bác ADR-0008, giữ ADR-0005/0006.

## Conflict: ADR-0008 vs `CLAUDE.md` luật 2
Type: Pattern
ADR-0008 mục 4(b) đề xuất đổi màu lông bằng shader theo dữ liệu thay vì `SpriteLibrary` + `SpriteResolver` cho mỗi giống. Ghi trong chính ADR; cần chủ project duyệt và sửa luật 2 nếu chọn (Q5).

Không có xung đột sở hữu dữ liệu: `GameState` là chủ duy nhất, mọi ADR gọi vào qua hàm tĩnh Core (ADR-0001).

### ADR Dependency Order

`bash .claude/scripts/adr-dep-graph.sh`: 7 ADR, 12 cạnh, không chu trình; mọi ADR có mục Depends On.

Foundation (no dependencies):
  1. ADR-0001: Core thuần C#
Depends on Foundation:
  2. ADR-0002: Dữ liệu ScriptableObject (requires ADR-0001)
  3. ADR-0003: Seam storefront/ads/analytics (requires ADR-0001)
  4. ADR-0004: Cờ kiếm tiền (requires ADR-0001, ADR-0003)
  5. ADR-0005: Hướng 2.5D (requires ADR-0001, ADR-0002)
  6. ADR-0006: Camera và renderer 2.5D (requires ADR-0001, ADR-0005)
Presentation:
  7. ADR-0008: Hình 2.5D theo thỏ B (requires ADR-0002, ADR-0005, ADR-0006, ADR-0007)

⚠️ ADR-0008 depends on ADR-0007 — ADR-0007 không có trên `main` (chỉ ở nhánh `backup/agent-146-wip`, `da226fb`). ADR-0008 không thể duyệt an toàn tới khi ADR-0007 lên `main` hoặc nội dung của nó gộp vào ADR-0008 (architecture.md Required ADR #4).
⚠️ ADR-0008 is Proposed; không ADR nào phụ thuộc nó.

### GDD Revision Flags

None — all GDD assumptions consistent with verified engine behaviour. Không phát hiện engine nào mức HIGH chạm luật GDD; rủi ro HIGH duy nhất (bản web) không có GDD nào thiết kế quanh nó.

### Engine Compatibility Issues

Engine: Unity 6000.6.10f1
ADRs with Engine Compatibility section: 7 / 7
Deprecated API References: không ADR nào nhắc API trong [deprecated-apis.md](../engine-reference/unity/deprecated-apis.md).
Stale Version References:
  - ADR-0005 (Knowledge Risk) và ADR-0006 (Knowledge Risk) ghi `VERSION.md` "NOT SOURCEABLE cho Forward+ trên mobile và cho 6000.4 → 6000.6". Sau #229 (PR #240), 6.5/6.6 đã có nguồn; chỉ số đèn Forward+ theo nền tảng còn NOT SOURCEABLE. Sửa câu Knowledge Risk khi ADR được động tới tiếp.
Post-Cutoff API Conflicts: không. ADR-0006 dùng `SubmitRenderRequest` (URP 17), ADR-0008 ghi không dùng API sau mốc.

### Engine Specialist Findings

Đọc theo `references/lens-engine.md` mục Unity:
- **Forward+ cho vườn 2.5D (ADR-0006 Decision 6):** Unity 6000.6 khuyên Forward trên mobile khi ít đèn ([current-best-practices.md](../engine-reference/unity/current-best-practices.md)). ADR-0006 đã ghi "nếu không thì dùng Forward" trong Verification Required; giữ, nhưng #149 phải đo cả hai. Đồng ý với audit, mức MEDIUM.
- **Managed Code Variant (6.6):** bản Development mặc định không còn Frame Debugger/Rendering Debugger. #149 đo hiệu năng cần đặt variant Checked trong `Editor/BuildScript`; chưa ADR nào nói. Mức MEDIUM, ghi vào ADR bản web/hiệu năng khi viết.
- **Wiring:** không ADR nào dùng `Find`/`FindObjectOfType`/`SendMessage`; `tools/conventions.py` chặn ở Game. UI không giữ trạng thái chơi (architecture.md, API Boundaries).
- **`Resources.Load` vs Addressables:** ADR-0008 Performance để mở "Addressables hay `Resources` theo trạm" tới #149. Lens Unity ưu tiên Addressables; gói chưa có trong manifest. Ghi là câu hỏi mở, không chặn.
- **`DontDestroyOnLoad` / thứ tự khởi tạo:** một scene, một `GameRunner` gốc; không vấn đề.

### Architecture Document Coverage

[architecture.md](architecture.md) (PR #241) có mặt.
- Hệ thống 1–14 của `systems-index.md` đều có chỗ trong bảng tầng hoặc Module Ownership. Hàng 11 (Hướng dẫn và người mới) chỉ nằm trong dòng "Feature … Newcomer, Intros"; hàng 15–16 chưa có code, đúng là chưa có module.
- Data Flow phủ các luồng chéo hệ thống của GDD (đi vắng → chuyện đêm qua, lưu, mây, nội dung). Chưa có: luồng thông báo (Notifications) khi đi/về — thêm một dòng ở lần sửa sau.
- API Boundaries phủ seam, cờ, save, nội dung. Không có kiến trúc mồ côi.

---

### Verdict: FAIL

Hai yêu cầu tầng Foundation không có ADR (định dạng save TR-luu-001/002, nguồn thời gian TR-divang-002). Code đã có hai quyết định này và chạy đúng; FAIL ở đây nghĩa là **chưa ghi thành ADR**, không phải code sai. Không có xung đột chặn giữa các ADR Accepted.

### Blocking Issues (must resolve before PASS)

1. Viết ADR "Định dạng save và nâng cấp phiên bản" (phủ TR-luu-001, TR-luu-002, TR-chuyendem-002, TR-amthanh-003) và đưa về Accepted.
2. Viết ADR "Nguồn thời gian" (phủ TR-divang-002, TR-mua-002) và đưa về Accepted.
3. Sau đó vẫn là CONCERNS cho tới khi: ADR-0003 thêm các seam còn thiếu vào bảng; ADR-0007 lên `main` hoặc gộp vào ADR-0008; ADR-0008 được duyệt hoặc bác.

### Required ADRs

1. Foundation — Định dạng save và nâng cấp phiên bản
2. Foundation — Nguồn thời gian
3. Presentation — UI dựng bằng code với uGUI
4. Presentation — ADR-0007 lên `main` (hoặc gộp vào ADR-0008)
5. Platform — Chữ và bản địa hoá
6. Platform — Bản web (sau khi #200 kiểm bằng trình duyệt)

Pre-gate checklist (Phase 9): ✅ `Assets/Tests/EditMode/` · ❌ `Assets/Tests/PlayMode/` · ❌ `.github/workflows/tests.yml` (CI ở `checks.yml`) · ❌ `design/accessibility-requirements.md` · ✅ `design/ux/interaction-patterns.md`. Re-run `/architecture-review` sau mỗi ADR mới.
