# Unity — API không dùng nữa (6.5, 6.6)

> **Last verified**: 2026-11-28 (#229). Nguồn: [Upgrade to Unity 6.5](https://docs.unity.com/en-us/engine/6000.6/manual/upgrade-guides/upgrade-guide-unity65), [Upgrade to Unity 6.6](https://docs.unity.com/en-us/engine/6000.6/manual/upgrade-guides/upgrade-guide-unity66). Agent không đề xuất API ở cột trái.

| Không dùng | Dùng thay | Từ |
|---|---|---|
| `GetInstanceID()`, kiểu `InstanceID`, `EntityId` ép về `int` | `GetEntityId()`, giữ nguyên kiểu `EntityId` (cả làm khoá Dictionary) | 6.5 |
| `gameObject.renderer`, `.camera`, `.audio`, `.collider`, `.rigidbody`… | `GetComponent<T>()` | 6.5 |
| `GameObject.AddComponent(string)` | `AddComponent<T>()` | 6.5 |
| `GameObject.SampleAnimation`, `PlayAnimation`, `StopAnimation` | `AnimationClip.SampleAnimation`, `Animation.Play/Stop` | 6.5 |
| `Screen.fullScreen` (Android), `PlayerSettings.Android.startInFullscreen` | `AndroidApplication.currentWindowInsets.Show/Hide`, `PlayerSettings.Android.requestedVisibleInsets` | 6.5 |
| `AndroidAssetPacks.RequestToUseMobileDataAsync` | `AndroidAssetPacks.ShowConfirmationDialogAsync` | 6.5 |
| `ReplayKit` | plugin iOS gốc | 6.5 |
| `LowLevelPhysics2D` | `Unity.U2D.Physics` (`PhysicsCore2D`) | 6.5 |
| Shader Graph Reflection Probe Node | Custom Function `SHADERGRAPH_REFLECTION_PROBE` | 6.5 |
| `#if UNITY_64` | `IntPtr.Size == 8` lúc chạy | 6.6 |
| `#if DEVELOPMENT_BUILD` | `UNITY_ENABLE_CHECKS` (kiểm), `UNITY_INCLUDE_INSTRUMENTATION` (đo), `Debug.isDebugBuild` (lúc chạy) | 6.6 |
| `BuildOptions.ForceEnableAssertions` | `PlayerSettings.SetManagedCodeVariant(target, ManagedCodeVariant.Checked)` | 6.6 |
| `CoreBuildData.developmentBuild` | `CoreBuildData.useDiagnosticChecks` | 6.6 |
| `PlayerSettings.openGLRequireES31` | không cần (ES 3.1 là tối thiểu); tuỳ chọn "Use OpenGL ES 3.0 shaders" thay "Require ES3.1" và tự bật khi dự án chưa từng bật Require ES3.1; `openGLRequireES31AEP`, `openGLRequireES32` để đòi cao hơn | 6.6 |
| Dynamic batching | SRP Batcher, GPU instancing | 6.6 |
| `DebugState*`, `DebugUIDrawer` | `ISerializedDebugDisplaySettings`, `DebugUI.Widget.Create()` | 6.6 |
| UXML `UxmlFactory`/`UxmlTraits` | `[UxmlElement]`, `[UxmlAttribute]` | 6.6 |
| Progressive CPU Lightmapper | Unity Compute Light Baker hoặc Progressive GPU | 6.6 |
| `-androidChainedSignalHandlerBehavior legacy` | bỏ cờ | 6.6 |

Grep 28/11: code của game không dùng mục nào ở cột trái.
