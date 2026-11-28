# Control Manifest

> **Engine**: Unity 6000.6.10f1 (URP 17.6, C#)
> **Last Updated**: 2026-11-29
> **Manifest Version**: 2026-11-29
> **ADRs Covered**: ADR-0001, ADR-0002, ADR-0003, ADR-0004, ADR-0005, ADR-0006
> **Status**: Active — regenerate with `/create-control-manifest update` when ADRs change

`Manifest Version` là ngày tạo manifest này. Story ghi nó vào lúc viết; `/story-readiness` so với số ở đây để tìm story viết theo luật cũ.

Đây là bảng tra nhanh cho người viết code, rút từ các ADR Accepted, `CLAUDE.md`, `.claude/docs/technical-preferences.md` và engine reference. Muốn biết lý do của một luật thì đọc ADR của nó.

**Luật máy đứng trước.** `tools/conventions.py` kiểm các luật đánh dấu ⚙ dưới đây trên mọi lần sửa, pre-commit và CI, so với `tools/conventions.baseline` (chỉ được giảm). Manifest không thêm luật nào trái checker.

**Không có trong manifest:** ADR-0008 (Proposed, chờ Q1/Q2/Q5 ở `docs/ke-hoach-ui-art.md`); ADR-0007 (không có trên `main`). `/architecture-review` ngày 29/11 cho FAIL vì định dạng save và nguồn thời gian chưa có ADR; hai mục đó dưới đây ghi theo `architecture.md` (cách code đang làm), chưa phải luật ADR, và sẽ thành luật khi hai ADR được duyệt.

---

## Foundation Layer Rules

*Applies to: khởi động `GameRunner`, lưu, seam nền tảng, cờ tính năng, nội dung*

### Required Patterns
- **Mọi luật chơi và dữ liệu luật nằm trong `VuonTra.Core`; `VuonTra.Game` là vỏ Unity** — source: ADR-0001
- **Luật mới đi kèm test không tham chiếu Unity**, để `tools/ci/core-tests.sh` tự nhặt — source: ADR-0001
- **Test cần Unity (màn hình, asset) để ở tệp riêng**; một tệp có `UnityEngine` bị loại khỏi CI nhanh cả tệp — source: ADR-0001
- **Mỗi loại nội dung có hai lớp: ScriptableObject ở `Game` và `*Def` thuần ở Core**; `GameCatalog` là gốc duy nhất, nhận qua `GameRunner.Catalog` — source: ADR-0002
- **Trường số liệu mới có ở cả ScriptableObject và `*Def`, và `ToDef()` chép nó** — source: ADR-0002
- **Đổi số liệu trạm, nâng cấp, nhiệm vụ, vật phẩm thì sửa `ContentSeeder`/`MetaSeeder`, rồi seed lại** — source: ADR-0002
- **Mỗi dịch vụ ngoài là một seam: interface Core, bản giả Core, adapter Game**; thuộc tính seam trên `GameRunner` không bao giờ trả `null`, setter `null` quay về bản an toàn — source: ADR-0003
- **SDK bên thứ ba chỉ được tham chiếu trong `Game/Store` hoặc `Game/Platform`, sau `#if` của define gói** — source: ADR-0003
- **Dịch vụ gửi dữ liệu ra ngoài mặc định tắt trong bản build người chơi** (`AdsInPlayerBuilds`, `AnalyticsInPlayerBuilds`, `Features.Monetization`) — source: ADR-0003
- **Lưu (tạm, chờ ADR):** đổi định dạng thì tăng `SaveCodec.CurrentVersion`; khoá mới có mặc định khi vắng; ghi qua `save.tmp` rồi đổi tên; chỉ `SaveStore` đọc/ghi `save.json` — source: `architecture.md` (API Boundaries), [luu-vuon.md](../../design/gdd/luu-vuon.md)
- **Thời gian (tạm, chờ ADR):** Core nhận `now` làm tham số; `GameRunner` cấp giờ thật — source: `architecture.md` (Data Flow)

### Forbidden Approaches
- **Never tham chiếu `UnityEngine`, `UnityEditor` hay `VuonTra.Game` từ `Assets/VuonTra/Core`** — Core có `noEngineReferences: true` và chạy không cần Unity — source: ADR-0001
- **Never đưa `ScriptableObject`, `Sprite` hay `Color` vào Core** — source: ADR-0002
- **Never sửa tay `.asset` nội dung** thay cho seeder — lần seed sau ghi đè — source: ADR-0002
- **Never gọi SDK từ Core hoặc UI**; Core chỉ thấy interface — source: ADR-0003
- **Never đọc `save.json` ngoài `SaveStore`, never đổi nghĩa một khoá save cũ** — source: `architecture.md` (API Boundaries)
- **Never chạm save của người chơi từ test hay tool** — source: `CLAUDE.md`, `docs/save-va-test.md`

### Performance Guardrails
- **`Simulation.Tick`**: một lần mỗi khung, không cấp phát — source: ADR-0001
- **`ToDef()`**: chạy một lần ở `Init`; `GameCatalog` giữ mọi sprite chung, nạp khi scene mở — source: ADR-0002
- **SDK**: chỉ nạp khi adapter được tạo; `UnityPurchasing.Initialize` chỉ chạy khi cờ bật — source: ADR-0003, ADR-0004

---

## Core Layer Rules

*Applies to: kinh tế, trạm, thỏ, vườn, cờ kiếm tiền*

### Required Patterns
- **Mọi chỗ hiện giá, mua, video hay gói mới kiểm `Features.Monetization`**; một cờ, không cờ thứ hai cho từng phần — source: ADR-0004
- **Sự kiện analytics mới liên quan mua thêm vào `AnalyticsEvents.Monetization`** — source: ADR-0004
- **Test cần cờ bật dùng `[MonetizationOn]`**, không đặt cờ trực tiếp mà không trả lại — source: ADR-0004
- **Khung hình vườn 2.5D tính ở Core** (`GardenFraming`, `CameraSpec`): biên, zoom, quán tính, `TileAt`, `Map` là hàm thuần có test — source: ADR-0006
- **Đơn vị vườn:** một bước lục giác theo q là 1 m; một hàng là 4/3 m; hàng lên trên màn 2D là xa camera hơn (+Z) — source: ADR-0006
- **Zoom là khoảng cách camera** (`distance = DefaultDistance × 0,83 / zoom2D`), giữ FOV và góc nghiêng — source: ADR-0006

### Forbidden Approaches
- **Never tạo adapter cửa hàng hay quảng cáo thật khi cờ tắt** — source: ADR-0004
- **Never thu hồi quyền lợi đã trả khi tắt cờ** — source: ADR-0004
- **Never đặt cờ trong ScriptableObject cấu hình** — Core không đọc được ScriptableObject — source: ADR-0004 (Alternative 1)
- **Never zoom bằng đổi FOV** — méo billboard ở mép, lệch FOV ~25° — source: ADR-0006 (Alternative 2)

### Performance Guardrails
- **Khung hình vườn**: vài phép tính `double` mỗi lần có input, 0 byte cấp phát (struct) — source: ADR-0006

---

## Feature Layer Rules

*Applies to: đi vắng, nhiệm vụ, tiệm, trò nhỏ, mùa và lễ hội, chuyện đêm qua*

### Required Patterns
- **Luật tính năng ở Core, gọi qua hàm tĩnh với `GameState`, `defs`, `now`; trả struct kết quả** (`AwayReport`, `StoryClaim`…) — source: ADR-0001, `architecture.md` (API Boundaries)
- **`GameRunner` chỉ chuyển lệnh và thời gian vào Core rồi phát `event`** — source: ADR-0001
- **Video thưởng đi qua `IRewardedAds` theo chỗ (`Ads.AwayDouble`, `Ads.ExtraRound`); khi cờ tắt truyền provider `null`** — source: ADR-0003, ADR-0004

### Forbidden Approaches
- **Never tính luật trong View hay trong `GameRunner`** — source: ADR-0001
- **Never giữ trạng thái chơi riêng trong UI** — source: `architecture.md` (API Boundaries)

---

## Presentation Layer Rules

*Applies to: UI, vườn 2.5D, thỏ, âm thanh, hiệu ứng, chữ*

### Required Patterns
- **Vườn 2.5D: scene camera phối cảnh; billboard quay quanh trục dọc, không ngả theo góc nghiêng, pivot ở chân** — source: ADR-0005
- **Chuyển động thỏ đi qua Animator và `.anim` clip; `RabbitActor` chỉ đặt tham số** — source: ADR-0005, `CLAUDE.md` luật 1
- **Chạm dùng `PhysicsRaycaster` + `IPointerClickHandler`**; mặt đảo có `MeshCollider`, đổi điểm chạm sang ô bằng `GardenFraming.TileAt`; vật gần camera thắng — source: ADR-0005, ADR-0006
- **Dữ liệu cảnh lấy từ `GameState` và `Strolls`; Core không đổi vì 2.5D** — source: ADR-0005
- **Kéo/chụm từ sự kiện con trỏ** (`IDragHandler`, `IBeginDragHandler`, `IEndDragHandler`) hoặc tick input có sẵn; quán tính bằng tween hoặc tick input — source: ADR-0006
- **Renderer:** `Renderer2D` ở chỉ số 0 là mặc định và giữ cho tới khi 2.5D thay được bản 2D; camera 2.5D gọi `SetRenderer(1)` (`Garden25DRenderer`, Forward+) — source: ADR-0005, ADR-0006
- **Bản đồ #91:** camera trực giao `enabled = false`, render một lần vào `RenderTexture` khi mở bản đồ hoặc khi số đoạn đổi; đóng thì trả texture — source: ADR-0006
- **Cảnh 2.5D sau cờ `Features.Garden25D`, mặc định tắt** — source: ADR-0006
- **Hình mới cho trạm hoặc thỏ gắn qua asset hoặc `GameCatalog`** — source: ADR-0002
- **Phản hồi chạm bằng DOTween, tiếng đổi cao độ và Shuriken; da thỏ bằng `SpriteLibrary` + `SpriteResolver` + `SortingGroup`** — source: `CLAUDE.md` luật 2–4

### Forbidden Approaches
- **Never vẽ lại hình trạm, đồ, thỏ thành mesh 3D** — chủ project bác 3D ("xấu xấu. 2.5D thôi") — source: ADR-0005 (Alternative 1)
- **Never raycast trong `Update()`** — source: ADR-0005
- **Never tự tính biên, zoom hay quán tính trong `Game`**; gọi `GardenFraming` — source: ADR-0006
- **Never dùng Cinemachine cho camera vườn** — không test được ngoài Unity, khó ép ba mức zoom — source: ADR-0006 (Alternative 1)
- **Never đổi `UniversalRenderPipelineAsset` lúc chạy cho 2.5D**; dùng renderer thứ hai trong cùng asset — source: ADR-0006 (Alternative 3)
- **Never bật camera bản đồ thường trực hay render bản đồ mỗi khung** — source: ADR-0006 (Decision 7, Alternative 4)
- **Never nạp hình bằng đường dẫn trong View** — source: ADR-0002
- **Never nhân bản prefab cho mỗi da; never vẽ sẵn lấp lánh, bụi, hơi nước, lá vào PNG** — source: `CLAUDE.md` luật 2–3, technical-preferences.md

### Performance Guardrails
- **Bản đồ**: một `RenderTexture` cỡ pixel của `RawImage` bản đồ, chỉ khi bản đồ mở — source: ADR-0006
- **Vườn 2.5D**: culling và bóng chưa đo; Forward+ phải chạy trên máy yếu nhất (#149), không thì dùng Forward — source: ADR-0005, ADR-0006 (Verification Required)

---

## Global Rules (All Layers)

### Naming Conventions
| Element | Convention | Example | Source |
|---------|-----------|---------|--------|
| Classes | PascalCase | `GardenFraming` | `naming.classes` in project.yaml |
| Variables | camelCase (trường private camelCase) | `lastSeen` | `naming.variables` in project.yaml; technical-preferences.md |
| Signals/Events | C# event đặt theo việc đã xảy ra, PascalCase | `StateChanged`, `AwayClaimed` | technical-preferences.md; xem Unresolved |
| Files | PascalCase trùng tên lớp | `GardenFraming.cs` | `naming.files` in project.yaml |
| Constants | PascalCase | `CurrentVersion` | `naming.constants` in project.yaml |
| Scenes/Prefabs | PascalCase | `Garden.unity` | `naming.scenes` in project.yaml |

### Performance Budgets
| Target | Value | Source |
|--------|-------|--------|
| Framerate | 60 | `performance.target_framerate` in project.yaml |
| Frame budget | 16,67 ms | `performance.frame_budget_ms` in project.yaml |
| Draw calls | chưa đặt; đo trên máy ở #149 | technical-preferences.md |
| Memory ceiling | chưa đặt; 0 rác mỗi khung khi vườn đầy (#123) | technical-preferences.md |

### Approved Libraries / Addons
- DOTween — approved for chuyển cảnh UI và phản hồi chạm — source: technical-preferences.md
- Unity IAP 4.15 — approved for cửa hàng, sau `Features.Monetization`, mặc định tắt — source: technical-preferences.md
- Unity Mobile Notifications 2.5 — approved for thông báo đi vắng/quay lại — source: technical-preferences.md
- Unity Localization 1.5 — approved for chữ vi/en — source: technical-preferences.md
- Unity 2D Animation và PSD Importer — approved for rig thỏ — source: technical-preferences.md
- Google Play Games plugin 2.3 — approved for seam lưu mây — source: technical-preferences.md

### Forbidden APIs (Unity 6000.6.10f1)
Bỏ hoặc gỡ ở 6.5/6.6; chỉ ghi mục áp dụng cho game này:
- `GetInstanceID()`, kiểu `InstanceID`, ép `EntityId` về `int` → `GetEntityId()` — gỡ ở 6.5
- Thuộc tính tắt `gameObject.renderer`, `.camera`, `.audio`, `.collider`, `.rigidbody` → `GetComponent<T>()` — gỡ ở 6.5
- `GameObject.AddComponent(string)` → `AddComponent<T>()` — gỡ ở 6.5
- `GameObject.SampleAnimation`, `PlayAnimation`, `StopAnimation` → `AnimationClip.SampleAnimation`, Animator — gỡ ở 6.5
- `Screen.fullScreen` (Android), `PlayerSettings.Android.startInFullscreen` → window insets — 6.5
- `#if UNITY_64` → `IntPtr.Size == 8` — deprecated 6.6
- `#if DEVELOPMENT_BUILD` → `UNITY_ENABLE_CHECKS`, `UNITY_INCLUDE_INSTRUMENTATION`, `Debug.isDebugBuild` — deprecated 6.6
- `BuildOptions.ForceEnableAssertions`, `CoreBuildData.developmentBuild` → `PlayerSettings.SetManagedCodeVariant(…, Checked)`, `useDiagnosticChecks` — 6.6
- `PlayerSettings.openGLRequireES31` → không cần (ES 3.1 là tối thiểu) — 6.6
- Dynamic batching → SRP Batcher, GPU instancing — bỏ ở 6.6
- `DebugState*`, `DebugUIDrawer` → `ISerializedDebugDisplaySettings`, `DebugUI.Widget.Create()` — lỗi biên dịch ở 6.6
- Source: [deprecated-apis.md](../engine-reference/unity/deprecated-apis.md)

### Forbidden Patterns (copied from technical-preferences.md)
- ⚙ Code comments of any kind (CLAUDE.md, tools/conventions.py)
- ⚙ Procedural animation math in C# (Mathf.Sin/Lerp on limbs or props); use Animator and .anim clips
- ⚙ GameObject.Find / FindObjectOfType and other scene searches in Game
- ⚙ New per-frame Update() outside input or physics
- ⚙ Workarounds: deferred frames, Invoke by name, SendMessage, empty catch, disabled warnings
- Sparkles, dust, steam or leaves baked into PNGs; use Shuriken
- A duplicated prefab per skin; use SpriteLibrary and SpriteResolver

### Required Patterns (engine reference)
- Bản dev cần Frame Debugger/Rendering Debugger thì đặt Managed Code Variant **Checked** trong build script; dữ liệu nhạy cảm kiểm bằng `Debug.isDebugBuild`, không dựa vào `UNITY_ENABLE_CHECKS` — source: [current-best-practices.md](../engine-reference/unity/current-best-practices.md)
- Tool batch truyền `-logFile` riêng (6.5 ghi `Logs/Editor.log` trong dự án) — source: current-best-practices.md

### Cross-Cutting Constraints
- **Mọi lần chạy Unity qua `tools/unity-gate.sh`**; không mở `Unity.exe` trực tiếp; kiểm `status` trước việc nặng (cờ PC bận) — source: `CLAUDE.md`
- **Sự kiện thay cho thăm dò:** UI nghe `event` của `GameRunner` và gọi hàm public của nó — source: ADR-0001, `architecture.md`
- **Bản 2D giữ là bản phát hành tới khi 2.5D thay được** (`Renderer2D` mặc định, cờ `Features.Garden25D` tắt) — source: ADR-0005, ADR-0006

### Unresolved
- `naming.signals` trong `project.yaml` là `on_event_name`, còn `technical-preferences.md` và code (`GameRunner.StateChanged`) dùng PascalCase. Manifest theo code; sửa `project.yaml` bằng `/setup-engine` hoặc `/project-settings`.
- Bỏ khỏi danh sách API cấm vì không áp dụng: UXML Factory/Traits (game dùng uGUI), `ReplayKit`, `LowLevelPhysics2D`, `AndroidAssetPacks`, Progressive CPU Lightmapper (không bake), Shader Graph Reflection Probe Node (chưa có Shader Graph nào dùng).
- Luật lưu và thời gian ở tầng Foundation là tạm cho tới khi có ADR (`architecture-review-2026-11-29.md`, Required ADR 1–2).

TD-MANIFEST skipped — Lean mode.
