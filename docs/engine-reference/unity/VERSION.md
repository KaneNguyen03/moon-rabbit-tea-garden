# Unity — Version Reference

| Field | Value |
|-------|-------|
| **Engine Version** | 6000.6.10f1 |
| **Project Pinned** | 2026-11-26 |
| **Installed at pin time** | 6000.6.10f1 (`/Applications/Unity/Hub/Editor/6000.6.10f1`, khớp `ProjectSettings/ProjectVersion.txt`, revision 40e81493c67d) |
| **Installed on PC (28/11)** | 6000.6.10f1 tại `D:\Unity\Editors\6000.6.10f1\Editor\Unity.exe` (`/mnt/d/Unity/Editors/6000.6.10f1/Editor/Unity.exe` từ WSL; chỉ kiểm tệp có mặt, không chạy) |
| **Last Docs Verified** | 2026-11-28 (`/setup-engine refresh`, issue #229) |
| **LLM Knowledge Cutoff** | 2026-06 |
| **Risk Level** | MEDIUM — 6.5 và 6.6 ra sau mốc dữ liệu của model (6000.6.0f1 ngày 31/8/2026, 6000.6.10f1 ngày 19/11/2026); đã tra upgrade guide chính thức 28/11, xem ba tệp dưới |

## Gói đang dùng (từ `Packages/manifest.json`)

| Gói | Phiên bản |
|-----|-----------|
| com.unity.render-pipelines.universal | 17.6.0 |
| com.unity.2d.animation | 16.0.1 |
| com.unity.2d.psdimporter | 15.0.1 |
| com.unity.inputsystem | 1.20.1 |
| com.unity.purchasing | 4.15.0 |
| com.unity.mobile.notifications | 2.5.0 |
| com.unity.localization | 1.5.14 |
| com.unity.analytics | 3.8.2 |
| com.unity.test-framework | 1.8.0 |
| com.unity.timeline | 6.6.0 |
| com.unity.ugui | 2.6.0 |
| com.unity.ai.navigation | 2.0.16 |
| com.google.play.games | v2.3.0 (git) |

DOTween không có trong bảng trên. Nó thường được cài như plugin dưới `Assets/` chứ không qua manifest, nên muốn biết nhánh đang đứng đã có nó chưa thì chạy `git grep -l -i dotween -- Assets Packages/manifest.json`: không ra dòng nào là chưa cài.

DOTween 1.3.045 nằm ở `Assets/Plugins/Demigiant/DOTween`, là tệp `DOTween_1_3_045.zip` chính thức sau khi đã chạy "Setup DOTween..." của chính DOTween. Setup xoá ba tệp `Editor/DOTweenUpgradeManager.dll`, `.dll.mdb`, `.XML` (cùng `.meta`), ghi `Assets/Resources/DOTweenSettings.asset`, thêm define `DOTWEEN` cho mọi nhóm nền tảng và giữ `Modules/DOTween.Modules.asmdef` (`createASMDEF: 1`). Vì vậy thư mục này cố ý thiếu ba tệp đó so với tệp zip: còn chúng thì mỗi lần mở Editor, kể cả chạy test batch, đều bật cửa sổ "New Version of DOTween Imported". `DOTweenInstallTests` kiểm tra điều này. Khi nâng cấp DOTween, chép tệp zip mới đè lên, mở Editor một lần, chạy Setup, rồi commit cả việc xoá ba tệp.

## Dòng thời gian sau mốc dữ liệu

| Phiên bản | Ngày | Nguồn | Rủi ro với game này |
|---|---|---|---|
| 6.5 (6000.5) | trước 6.6 | [Upgrade to Unity 6.5](https://docs.unity.com/en-us/engine/6000.6/manual/upgrade-guides/upgrade-guide-unity65) | LOW cho code (grep 28/11 không thấy API bị gỡ); MEDIUM cho bản Android (#41): API 26, AGP 9, edge-to-edge |
| 6.6 (6000.6.0f1) | 31/8/2026 | [Upgrade to Unity 6.6](https://docs.unity.com/en-us/engine/6000.6/manual/upgrade-guides/upgrade-guide-unity66) | LOW cho code; MEDIUM cho Android (ES 3.1, chỉ icon Adaptive) và build dev (Managed Code Variant) |
| 6000.6.10f1 | 19/11/2026 | [Release notes](https://unity.com/releases/editor/whats-new/6000.6.10f1) | LOW; known issue Android back gesture UUM-159613, URP Forward+ sửa lỗi đèn |

Chi tiết: [breaking-changes.md](breaking-changes.md), [deprecated-apis.md](deprecated-apis.md), [current-best-practices.md](current-best-practices.md).

## Chưa tra nguồn

- NOT SOURCEABLE — giới hạn đèn Forward+ trên mobile và WebGL/WebGPU cho 6000.6: [Light limits in URP](https://docs.unity.com/en-us/engine/6000.6/manual/lighting-overview/lighting/light-limits-in-urp) chỉ cho số của Forward (desktop 256, mobile 32, OpenGL ES 3.0 trở xuống 16 đèn phụ mỗi camera); không ghi số Forward+ theo nền tảng. Đọc lúc chạy bằng `UniversalRenderPipeline.maxVisibleAdditionalLights` (story-149).
- NOT SOURCEABLE — bóng sprite alpha clip trên mobile (story-147): không có trang 6000.6 nào nói riêng.
- NOT SOURCEABLE — hành vi WebGPU của bản web (#167, #200): upgrade guide 6.6 chỉ có mục Android, không có Web.
