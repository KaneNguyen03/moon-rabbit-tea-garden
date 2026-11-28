# Unity — Breaking Changes sau mốc dữ liệu

> **Last verified**: 2026-11-28 (#229). Mỗi dòng có nguồn đã mở trong lần tra này. Cột "Game này" là kết quả grep `Assets/VuonTra`, `Assets/Tests`, `ProjectSettings` ngày 28/11 trên `efd7a87`; không chạy Unity.

## 6.4 → 6.5

Nguồn: [Upgrade to Unity 6.5](https://docs.unity.com/en-us/engine/6000.6/manual/upgrade-guides/upgrade-guide-unity65)

| Rủi ro | Thay đổi | Game này |
|---|---|---|
| HIGH | `InstanceID` bị gỡ, thay bằng `EntityId` 8 byte (`go.GetEntityId()`); ép về `int` mất nửa phiên bản | không dùng (`GetInstanceID`: 0 file) |
| HIGH | Gỡ thuộc tính tắt `renderer`, `camera`, `audio`, `collider`… trên `GameObject`/`Component`; gỡ `AddComponent(string)`, `SampleAnimation` trên GameObject | không thấy |
| MEDIUM | `Editor.log` mặc định nằm ở `<Project>/Logs/Editor.log`; `-useGlobalLog` để giữ kiểu cũ | tool truyền `-logFile` riêng (`tools/test.sh`, `verify.sh`, `shot.sh`, `build.sh`): không ảnh hưởng |
| MEDIUM | Android: API tối thiểu 26, bỏ x86-64, Gradle 9.1.0 / AGP 9.0.0; SDK bên thứ ba phải hỗ trợ AGP 9 | `AndroidMinSdkVersion: 26` đã đúng; Google Play Games plugin 2.3 cần kiểm với AGP 9 khi build Android (#41) |
| MEDIUM | Android edge-to-edge: `Screen.fullScreen` không còn tác dụng; `startInFullscreen` bỏ; `renderOutsideSafeArea` chỉ còn điều khiển vùng khuyết | không gọi các API này; kiểm vùng an toàn trên máy thật |
| LOW | RP Core không còn kéo theo uGUI (thêm `com.unity.ugui` nếu dựa vào gián tiếp) | manifest có `com.unity.ugui 2.6.0` trực tiếp |
| LOW | Built-In RP deprecated | dự án dùng URP |
| LOW | iOS: ReplayKit bị gỡ | không dùng |
| LOW | Base Class Library có sẵn `System.Text.Json`, `System.Collections.Immutable`…; bản tự mang theo bị bỏ khi build | không mang theo |

## 6.5 → 6.6

Nguồn: [Upgrade to Unity 6.6](https://docs.unity.com/en-us/engine/6000.6/manual/upgrade-guides/upgrade-guide-unity66)

| Rủi ro | Thay đổi | Game này |
|---|---|---|
| MEDIUM | `UNITY_64`, `DEVELOPMENT_BUILD` deprecated (cảnh báo UAC0008/UAC0009, lỗi ở 6.8); thêm **Managed Code Variant** (Release/Instrumented/Checked/Debug). Với Release mặc định, bản Development **không còn** Rendering Debugger, Frame Debugger, Render Graph Viewer… | không dùng hai define; muốn công cụ chẩn đoán trên bản dev thì đặt variant **Checked** (story-149 đo hiệu năng) |
| MEDIUM | Android: OpenGL ES tối thiểu 3.1 (máy chỉ ES 3.0 không Vulkan bị lọc khỏi Play Store); `openGLRequireES31` no-op; tuỳ chọn mới "Use OpenGL ES 3.0 shaders" | `openGLRequireES31: 0` trong ProjectSettings: dự án chưa từng bật Require ES3.1 nên bản nâng cấp **tự bật "Use OpenGL ES 3.0 shaders"** (shader dùng `SHADER_API_GLES30`, giữ trần 16 đèn thấy được; tắt nó thì lên GLES31 và 32 đèn). Không gọi `PlayerSettings.openGLRequireES31` (getter luôn `true`, setter no-op, cảnh báo obsolete). Xem lại danh sách máy tối thiểu (Snapdragon 665 có Vulkan) |
| MEDIUM | Android: chỉ còn icon Adaptive; icon Legacy/Round bị loại khỏi build | kiểm Player > Android > Icon trước #41 |
| MEDIUM | Bỏ dynamic batching | không dựa vào nó; story-149 dùng SRP Batcher |
| LOW | YAML không ngắt dòng; bỏ "Reduce Version Control Noise" — tệp asset có thể đổi dù không sửa | giải thích thêm cho các tệp Unity tự ghi trong `CLAUDE.md` "Files Unity rewrites" |
| LOW | Rendering Debugger cũ (`DebugState`, `DebugUIDrawer`) thành lỗi biên dịch | không dùng |
| LOW | Cinemachine 3 và Performance Testing là gói lõi | không dùng |
| LOW | UI Toolkit: gỡ UXML Factory/Traits, `SetRuntimeInputBackend` | game dùng uGUI |
| LOW | Progressive CPU Lightmapper deprecated | không bake lightmap |
| INFO | `[SerializeField] Dictionary<K,V>` được serialize sẵn | không có trường như vậy |

## 6000.6.10f1

Nguồn: [Release notes](https://unity.com/releases/editor/whats-new/6000.6.10f1)

- Known issue Android: bật cả "Run In Background" và "Predictive Back Support" thì cử chỉ Back đóng app sau khi quay lại từ nền (UUM-159613). Kiểm khi build Android (#41).
- Known issue SRP (Android): lỗi RenderPass ghi vào Logcat khi xoay máy (UUM-157974). Game khoá màn dọc.
- URP Forward+: bỏ qua đèn ngoài mặt phẳng xa; sửa đèn spot/point biến mất gần mép màn (UUM-146356, UUM-154016, UUM-159132). Liên quan đèn lồng story-147.
- uGUI: Content Size Fitter (Clamped) với Layout Group giữ kích thước lớn hơn khi Control Child Size tắt (UUM-159240). Có thể đổi số đo trong test bố cục sheet.
- Android: NDK API 26, OpenJDK 17.0.21+9, khoá Keystore Manager mới RSA 4096.
- Localization 1.5.14 (manifest đã ở 1.5.14).
