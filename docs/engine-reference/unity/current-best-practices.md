# Unity — Thực hành hiện hành cho game này (6000.6)

> **Last verified**: 2026-11-28 (#229). Chỉ ghi điều có nguồn mở trong lần tra; điều suy ra ghi rõ là suy ra.

## Rendering (URP 17.6)

- **Chọn rendering path:** Unity khuyên Forward mặc định khi ít đèn hoặc trên mobile/máy yếu; Forward+ khi nhiều đèn và Deferred quá chậm, hoặc cần trộn hơn 2 reflection probe. Forward+ không giới hạn đèn mỗi vật, giới hạn mỗi camera "tới 256 tuỳ nền tảng"; nếu GPU không hỗ trợ path đã chọn, Unity rơi về path khác. Nguồn: [Choose a rendering path in URP](https://docs.unity.com/en-us/engine/6000.6/manual/render-pipelines/universal-render-pipeline/introduction/urp-concepts/rendering-paths/comparison).
  - Suy ra cho game này: ADR-0006 chọn Forward+ cho vườn 2.5D vì đèn lồng nhiều; với ít đèn, Forward thường đủ trên mobile. story-149 nên đo cả hai trên Snapdragon 665 trước khi khoá.
- **Giới hạn đèn Forward:** 9 đèn mỗi vật (1 chính + 8 phụ); đèn phụ mỗi camera: desktop 256, mobile 32, OpenGL ES 3.0 trở xuống 16. Đọc lúc chạy: `UniversalRenderPipeline.maxVisibleAdditionalLights`. Nguồn: [Light limits in URP](https://docs.unity.com/en-us/engine/6000.6/manual/lighting-overview/lighting/light-limits-in-urp).
- **Batching:** dynamic batching đã bị bỏ ở 6.6; dùng SRP Batcher/instancing ([Upgrade to Unity 6.6](https://docs.unity.com/en-us/engine/6000.6/manual/upgrade-guides/upgrade-guide-unity66), Graphics).

## Build và chẩn đoán

- **Managed Code Variant:** Release để phát hành; Checked khi cần Rendering Debugger/Frame Debugger trên bản dev; đặt trong build script bằng `PlayerSettings.SetManagedCodeVariant`. Không dựa vào `UNITY_ENABLE_CHECKS` cho dữ liệu nhạy cảm vì bản không-dev vẫn có thể là Checked; dùng `Debug.isDebugBuild`. Nguồn: [Upgrade to Unity 6.6](https://docs.unity.com/en-us/engine/6000.6/manual/upgrade-guides/upgrade-guide-unity66), Programming.
- **Log Editor:** 6.5 ghi `Logs/Editor.log` trong dự án; tool batch vẫn nên truyền `-logFile` như hiện tại ([Upgrade to Unity 6.5](https://docs.unity.com/en-us/engine/6000.6/manual/upgrade-guides/upgrade-guide-unity65)).

## Android (#41)

- API tối thiểu 26, chỉ arm64/armv7, AGP 9.0, OpenGL ES ≥ 3.1 hoặc Vulkan, chỉ icon Adaptive, edge-to-edge qua window insets. Nguồn: hai upgrade guide trên.
- Known issue 6000.6.10f1: không bật đồng thời "Run In Background" và "Predictive Back Support" (UUM-159613) ([release notes](https://unity.com/releases/editor/whats-new/6000.6.10f1)).

## Máy làm việc

| Máy | Editor | Ghi chú |
|---|---|---|
| Mac | `/Applications/Unity/Hub/Editor/6000.6.10f1` | bảng thời gian trong `CLAUDE.md` đo ở đây |
| PC (WSL2) | `/mnt/d/Unity/Editors/6000.6.10f1/Editor/Unity.exe` | `tools/unity.sh --which` tự chọn khi `UNITY` trống (PR #214, #165); chỉ chạy dự án trên ổ `D:`; Core tests dùng `Editor/Data/DotNetSdk/dotnet.exe` |

Mọi lần chạy đi qua `tools/unity-gate.sh`.
