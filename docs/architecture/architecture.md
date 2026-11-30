# Vườn Trà Thỏ Trăng — Master Architecture

## Document Status
- Version: 1
- Last Updated: 2026-11-29 (`/create-architecture`, issue #230; `workflow: standard`, `docs.density: balanced`)
- Engine: Unity 6000.6.10f1, URP 17.6, C# ([docs/engine-reference/unity/VERSION.md](../engine-reference/unity/VERSION.md))
- GDDs Covered: 9 GDD trên main (`tram-va-thu-nhap`, `tho-va-so-suu-tam`, `mo-rong-vuon-va-ban-do`, `di-vang`, `co-kiem-tien`, `nhiem-vu-ngay-tuan-thang`, `tiem-va-ca-rot-vang`, `tro-choi-nho`, `mua-va-le-hoi`) + 3 viết ngược ở PR #225 (`chuyen-dem-qua`, `am-thanh-va-rung`, `luu-vuon`); `game-concept.md` làm nền
- ADRs Referenced: ADR-0001 … ADR-0006, ADR-0008 (Accepted); ADR-0007 (Proposed, trên main từ PR #248)
- Kiểu tài liệu: **viết từ code đang chạy** (dự án brownfield, 200 file C# trong `Assets/VuonTra` ngày 29/11). Tài liệu ghi kiến trúc đang có, không đặt luật mới; luật máy vẫn là `tools/conventions.py`
- TD-ARCHITECTURE: 2026-11-28 — skipped — lean mode
- LP-FEASIBILITY: 2026-11-28 — skipped — lean mode

## Engine Knowledge Gap Summary

Nguồn: [breaking-changes.md](../engine-reference/unity/breaking-changes.md), [deprecated-apis.md](../engine-reference/unity/deprecated-apis.md), [current-best-practices.md](../engine-reference/unity/current-best-practices.md) (tra 28/11, #229).

| Mức | Miền | Ý nghĩa cho game |
|---|---|---|
| MEDIUM | Rendering (URP Forward+ trên mobile, bóng sprite) | Vườn 2.5D (ADR-0005, ADR-0006). Unity khuyên Forward trên mobile khi ít đèn; số đèn Forward+ theo nền tảng là NOT SOURCEABLE → story-149 đo trên máy thật trước khi khoá |
| MEDIUM | Platform Android | API 26, AGP 9, OpenGL ES ≥ 3.1, chỉ icon Adaptive, edge-to-edge; known issue Back gesture UUM-159613. Chạm khi làm bản Android (#41) |
| MEDIUM | Build chẩn đoán | Managed Code Variant: bản Development mặc định Release không còn Frame Debugger/Rendering Debugger |
| LOW | Core, UI (uGUI), Audio, Localization, Input | Grep 28/11 không thấy API bị gỡ ở 6.5/6.6; Core không tham chiếu engine |
| NOT SOURCEABLE | Web (WebGPU/WebGL 2) | Upgrade guide 6.6 không có mục Web; bản web (#167, #200) dựa trên kiểm bằng trình duyệt |

## System Layer Map

```
┌──────────────────────────────────────────────────────────────────────┐
│ Presentation  VuonTra.Game/UI (uGUI dựng bằng code: GardenScreen,     │
│               UiKit, sheet, thẻ), Garden25D, Rabbit25D, Audio (Sfx),  │
│               Text (L10n → Unity Localization)                        │
├──────────────────────────────────────────────────────────────────────┤
│ Feature       Core: Away, Overnight, Quests, Newcomer, Intros, Shop/  │
│               Offers, Fishing, Aquarium, Fairs, Seasons, MoonJars…    │
├──────────────────────────────────────────────────────────────────────┤
│ Core          Core: GameState, Simulation, Economy, BigNum, Garden,   │
│               GardenGrid, Plots, Rabbits, RabbitKinds, Recipes        │
├──────────────────────────────────────────────────────────────────────┤
│ Foundation    Core: SaveCodec, CloudSave/Profile, Features (cờ),      │
│               seam IStorefront/IRewardedAds/IAnalytics/ICloudSave;    │
│               Game: GameRunner (vỏ Unity), SaveStore, Platform/*,     │
│               Store/UnityStorefront, Data/* (ScriptableObject)        │
├──────────────────────────────────────────────────────────────────────┤
│ Platform      Unity 6000.6 · URP 17.6 · uGUI · Input System ·         │
│               Localization · DOTween · IAP · Notifications · PGS      │
└──────────────────────────────────────────────────────────────────────┘
Tooling (ngoài game): VuonTra.Editor (seeder nội dung, BuildScript, PreviewShot),
tools/*.sh|py (gate Unity, test, ảnh, worktree), .github/workflows/checks.yml
```

Ranh giới cứng nhất là **assembly** (bảng hướng phụ thuộc và kiểm CI `tools/layers.py`: [docs/architecture.md](../architecture.md), [ADR-0011](adr-0011-assembly-layers-enforced.md)): `VuonTra.Core` có `noEngineReferences: true` và không tham chiếu gì (ADR-0001). `VuonTra.Game` tham chiếu Core và các gói Unity; `VuonTra.Editor` tham chiếu cả hai, chỉ chạy trong Editor. Test EditMode (`VuonTra.Core.Tests`) tham chiếu cả ba; tệp test không có tham chiếu Unity chạy ngoài Unity bằng `tools/ci/core-tests.sh` (CI).

Tầng trong Core là quy ước, không có assembly riêng: tầng trên gọi tầng dưới qua hàm tĩnh trên `GameState`; tầng dưới không biết tầng trên.

## Module Ownership

| Module | Sở hữu (trạng thái/quyết định) | Ở đâu | Ai gọi vào |
|---|---|---|---|
| Trạng thái vườn | `GameState` (mọi số liệu người chơi) | `Core/GameState.cs` | mọi hệ thống Core qua hàm tĩnh |
| Nhịp thời gian | `Simulation.Tick`, `Simulation.ClaimAway` | `Core/Simulation.cs` | `GameRunner.Update` |
| Dữ liệu nội dung | `*Def` thuần (Core) ← ScriptableObject `*Data` (Game) qua `GameCatalog` | `Game/Data`, `Content/**/*.asset`, seeder `Editor/ContentSeeder` | `GameRunner.Catalog` (ADR-0002) |
| Lưu | `SaveCodec` (JSON v14), `SaveStore` (tệp), `CloudSync` | `Core/SaveCodec.cs`, `Game/SaveStore.cs`, `Core/CloudSave.cs` | `GameRunner.Save()` mỗi 5 giây và sau sự kiện ([luu-vuon.md](../../design/gdd/luu-vuon.md)) |
| Kiếm tiền | `Features.Monetization` (mặc định tắt), seam `IStorefront`, `IRewardedAds` | `Core/Features.cs`, `Game/Store` | màn Tiệm, ×2 vắng mặt (ADR-0003, ADR-0004) |
| Analytics, mây, tài khoản | seam `IAnalytics`, `ICloudSave`, `IAccountService` | Core interface; `Game/Platform/*` adapter | `GameRunner` |
| Vỏ Unity | `GameRunner` (một MonoBehaviour gốc: nạp, tick, lưu, phát sự kiện) | `Game/GameRunner*.cs` (partial theo hệ thống) | scene `Garden.unity` |
| Màn hình | `GardenScreen` (partial theo màn), `UiKit`, view riêng | `Game/UI` (68 tệp) | nghe sự kiện `GameRunner` |
| Vườn 2.5D | camera, mặt đất, chạm, bản đồ; khung hình thuần ở Core | `Game/Garden25D`, `Core/GardenFraming.cs` (ADR-0006) | `GardenScreen` khi cờ 2.5D bật |
| Thỏ 2.5D | `RabbitActor` | `Game/Rabbit25D`, `Editor/Rabbit25D` | Garden25D (ADR-0005, sửa bởi ADR-0008) |
| Âm thanh, rung | `Sfx` (tĩnh), `SoundBank` (SO), `StationLoopPlayer`, `Haptics` | `Game/Audio` | UI ([am-thanh-va-rung.md](../../design/gdd/am-thanh-va-rung.md)) |
| Chữ | `L10n` → bảng "Game" của Unity Localization | `Game/Text/L10n.cs`, `Assets/Localization` | UI |

## Data Flow

**Khởi động.** `GameRunner.Awake` → `SaveStore.Load` → `SaveCodec.Decode` (Ok / Empty / Corrupt / NewerVersion) → `Modifiers.From` → `Away.Claim` (tiền vắng mặt + `Overnight.Roll`) → `Start` phát `AwayClaimed`.

**Mỗi khung.** `GameRunner.Update` (một trong 3 `Update()` của Game; luật không thêm cái mới) → `Simulation.Tick(defs, state, dt, mods)` → sự kiện `Payout`, `ProductMade`… → `StateChanged`. Khung dài hơn 2 giây thì đi đường `ClaimAway` thay vì `Tick`.

**Người chơi chạm.** UI (uGUI `IPointerClickHandler`; 2.5D qua `PhysicsRaycaster` + `GardenFraming.TileAt`) → gọi hàm public của `GameRunner` (ví dụ `ClaimStory`, mua, nâng cấp) → hàm tĩnh Core đổi `GameState` → `GameRunner` ghi analytics, `Save()`, phát `StateChanged` → UI vẽ lại phần liên quan; phản hồi bằng DOTween, `Sfx`, `Haptics`, Shuriken.

**Lưu.** `Save()` → `SaveCodec.Encode` → `save.tmp` → đổi tên `save.json`. Đồng bộ mây (khi có tài khoản) qua `CloudSync.Sync(reason)` → phong bì có tóm tắt → `SaveSync.Choose`.

**Nội dung.** Bảng hàng trong `Editor/ContentSeeder` → `Content/**/*.asset` (ScriptableObject) → `GameCatalog` → `GameRunner` dựng `*Def` thuần cho Core. Sửa số liệu là sửa seeder rồi seed lại (`tools/verify.sh` có bước seed).

**Thời gian.** Core nhận `now` (giây Unix) làm tham số; `GameRunner` cung cấp giờ thật. Game còn đọc giờ trực tiếp: `DateTime.Now` được gọi 5 lần trong 2 tệp (`Game/Audio/Sfx.cs` 2, `Game/UI/GardenScreen.cs` 3); `DateTimeOffset.Now` được đọc thẳng ở `GardenScreen.cs` dòng 1285 và 4329, `GameRunner.Offers.cs` dòng 17 và `GameRunner.PlanReminders` (`GameRunner.cs` dòng 1283). Test chập chờn theo giờ: #166 đến từ `PlanReminders`, #179 từ `GardenScreen.cs` ([ADR-0010](adr-0010-nguon-thoi-gian.md)); sửa ở #253.

## API Boundaries

| Ranh giới | Hợp đồng | Không được |
|---|---|---|
| Core ↔ Game | Game gọi hàm tĩnh Core với `GameState`, `defs`, `now`; Core trả struct kết quả (`AwayReport`, `StoryClaim`…) | Core tham chiếu `UnityEngine`; Game sửa trường `GameState` mà không qua hàm Core (trừ nạp/khởi tạo trong `GameRunner`) |
| GameRunner ↔ UI | UI nghe `event` của `GameRunner` và gọi hàm public của nó | UI giữ trạng thái chơi riêng; UI tìm đối tượng bằng `Find`/`FindObjectOfType` |
| Seam nền tảng | `IStorefront`, `IRewardedAds`, `IAnalytics`, `ICloudSave`, `IAccountService`, `IHapticMotor`, `IReviewPrompt` (interface ở `Core/`): getter tự tạo bản an toàn (Fake/No/LocalOnly), setter `null` quay về bản an toàn (ADR-0003) | Gọi SDK trực tiếp từ Core hoặc UI |
| Cờ kiếm tiền | mọi chỗ bán đọc `Features.Monetization` (ADR-0004) | cờ thứ hai cho từng phần |
| Nội dung | `GameCatalog` là gốc duy nhất (ADR-0002) | hằng nội dung viết cứng trong UI |
| Save | `SaveCodec.CurrentVersion` tăng khi định dạng đổi; khoá mới có mặc định khi vắng | đổi nghĩa khoá cũ; đọc `save.json` ngoài `SaveStore` |
| Tool ↔ Unity | mọi lần chạy Unity qua `tools/unity-gate.sh` | mở `Unity.exe` trực tiếp; ghi save người chơi |

## ADR Audit

| ADR | Status | Engine Compatibility | ADR Dependencies | GDD Requirements | Ghi chú |
|---|---|---|---|---|---|
| 0001 Core thuần C# | Accepted | có | none | có | khớp code (`noEngineReferences: true`) |
| 0002 ScriptableObject data | Accepted | có | 0001 | có | khớp (`GameCatalog`, seeder) |
| 0003 Seam storefront/ads/analytics | Accepted | có | 0001 | có | khớp; SDK quảng cáo/analytics chủ project chưa chọn |
| 0004 Cờ monetization | Accepted | có | 0003, 0001 | có | khớp |
| 0005 Hướng 2.5D | Accepted | có | 0001, 0002 | có | dòng Status có chữ sau "Accepted"; ADR-0008 (Accepted 29/11) sửa phần thỏ và hình |
| 0006 Camera và renderer 2.5D | Accepted | có | 0001, 0005 | có | khớp `Core/GardenFraming.cs`; ADR-0008 mục 3 sửa khoảng cách camera (số chờ Q2) |
| 0007 Billboard đứng 2.5D | Proposed | có | 0005, 0006 | có | lên main ở PR #248; design duyệt một phần 26/11, chủ project chưa trả lời; mục 2, 9, 11 thay bởi ADR-0008 |
| 0008 Hình 2.5D theo thỏ B | Accepted (29/11) | có (thêm ở PR #234) | 0002, 0005, 0006, 0007 (chỉ mục design đã duyệt) | một phần (`docs/anh/asset-spec` THO-11, qua `docs/ke-hoach-ui-art.md`) | mục 1, 2, 4, 5 có hiệu lực (mục 4 theo Q5); mục 3 duyệt hướng, số chờ Q2; ngoại lệ phụ thuộc ADR-0007 ghi trong Status, #258 |

Các trường cần cho `/story-readiness` và `/architecture-review` có đủ ở 0001–0006. Engine Compatibility của 0001–0006 ghi 6000.6.10f1 nhưng viết trước lần tra nguồn 28/11; không mục nào trong `breaking-changes.md` mâu thuẫn chúng.

## Required ADRs

Quyết định đang chạy trong code mà chưa có ADR, xếp theo tầng:

| # | Tầng | Quyết định cần ghi | Vì sao cần | Skill |
|---|---|---|---|---|
| 1 | Foundation | **Định dạng save và nâng cấp phiên bản** (JSON viết tay, `CurrentVersion`, tệp tạm, chỉ đọc khi bản mới hơn, không mã hoá) | mọi hệ thống thêm khối save; GDD `luu-vuon.md` đề xuất | `/architecture-decision` |
| 2 | Foundation | **Nguồn thời gian** (Core nhận `now`; Game cấp giờ; tiêm đồng hồ cho test) | Game còn đọc giờ trực tiếp (`DateTime.Now` 5 lần trong 2 tệp, `DateTimeOffset.Now` ở 4 chỗ); #166 từ `PlanReminders`, #179 từ `GardenScreen.cs`; nay là ADR-0010 (Proposed), sửa ở #253 | `/architecture-decision` |
| 3 | Presentation | **UI dựng bằng code với uGUI** (nay là [ADR-0013](adr-0013-code-built-ugui-screens.md), Proposed) (không UI Toolkit, không prefab màn hình; `GardenScreen` partial theo màn) | 68 tệp UI và `GardenScreen.cs` 8 984 dòng theo mô hình này; kế hoạch UI art (#215) cần biết khung thẻ, 9-slice đi vào đâu | `/architecture-decision` |
| 4 | Presentation | **Đưa ADR-0007 lên main** (tỉ lệ billboard và khoảng cách camera của #146) hoặc gộp nội dung vào ADR-0008 | ADR-0008 sửa một ADR không có trên main | chủ project + B |
| 5 | Platform | **Bản web**: WebGPU với dự phòng WebGL 2, DPR và kích thước canvas (#167, #200) | engine reference không có nguồn cho Web | `/architecture-decision` sau khi #200 kiểm bằng trình duyệt |
| 6 | Presentation | **Chữ và bản địa hoá** (nay là [ADR-0014](adr-0014-text-through-l10n.md), Proposed): `L10n` bọc Unity Localization, phông có dấu (#142) | `/localize` và story chữ đọc từ đây | `/architecture-decision` |

## Architecture Principles

1. **Luật ở Core, Unity chỉ là vỏ.** Mọi số và luật nằm trong `VuonTra.Core`, kiểm được bằng test chạy không cần Unity; Game chỉ nạp, vẽ, nghe chạm (ADR-0001).
2. **Nội dung là dữ liệu.** Thêm trạm, thỏ, nhiệm vụ là thêm hàng seeder và asset, không thêm nhánh code (ADR-0002, `CLAUDE.md` luật 2).
3. **Mỗi dịch vụ ngoài là một seam có bản an toàn mặc định**, và mọi thứ bán hàng nằm sau một cờ tắt sẵn (ADR-0003, ADR-0004).
4. **Sự kiện thay cho thăm dò.** `GameRunner.Update` là nhịp duy nhất của luật; UI nghe sự kiện, phản hồi bằng DOTween/Animator/Shuriken; không thêm `Update()`, không toán hoạt ảnh (`CLAUDE.md`, `tools/conventions.py`).
5. **Một máy, một hàng Unity.** Mọi lần chạy Unity qua gate; save người chơi không bao giờ bị test chạm (`docs/save-va-test.md`).

## Open Questions

1. Forward+ hay Forward cho vườn 2.5D trên mobile: ADR-0006 chọn Forward+; Unity khuyên Forward khi ít đèn. Quyết sau số đo story-149 (Snapdragon 665, iPhone 11). Chặn: Presentation, trước M2.
2. ADR-0007 vắng trên main (Required ADR #4). Chặn: story-146.
3. ADR-0008 Accepted 29/11; còn Q2 (số px thỏ, `DefaultDistance`, sau khung Unity) trong `docs/ke-hoach-ui-art.md`. Chặn: số đo thỏ pha 1.
4. `GardenScreen.cs` 8 984 dòng: tách theo màn khi chuyển 2.5D (story-148) hay giữ partial? Không chặn Foundation/Core.
5. SDK quảng cáo và analytics thật (ADR-0003): chủ project chưa chọn. Chặn: M2 phát hành mềm.

Không có câu hỏi mở nào ở tầng Foundation hay Core chặn việc đang làm; hai ADR Foundation còn thiếu (#1, #2) ghi lại quyết định đã có trong code.
