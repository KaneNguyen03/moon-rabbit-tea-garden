# Story 222: Cỡ chữ và vùng chạm theo pt thật

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#222
> **Epic**: Đồ hoạ và giao diện
> **Status**: In Progress
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: L (3 ngày)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-11-29

Một story = một issue: thảo luận, ảnh và nghiệm thu ở issue và PR; acceptance criteria sửa ở file này ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Builder viết tay theo các bước của `/create-stories`, theo lệnh của coordinator ngày 29/11 (issue chưa có story). PR: chưa có PR.

## Context

**GDD**: `design/ux/hud.md` §4, §10; luật UI `docs/anh/asset-spec/ui-chu-va-bo-cuc.md` §1–3, §5; quyết định Q6 ở `docs/ke-hoach-ui-art.md` §3
**Requirement**: (chưa cấp TR-ID — `docs/architecture/tr-registry.yaml` chưa dựng)

**ADR Governing Implementation**: ADR-0001: Core thuần C#
**ADR Decision Summary**: Chỉ `Game/UI` và `Game/Garden25D` (nhãn thế giới) đổi; luật trò chơi trong `Core` không đổi.

**Engine**: Unity 6000.6.10f1, URP 17.6 | **Risk**: MEDIUM
**Engine Notes**: uGUI `Text`, `CanvasScaler` 1080×1920, `matchWidthOrHeight = 0.5`: một đơn vị nhỏ nhất (0,38 dp) trên máy 16:9, nên mọi ngưỡng đo ở canvas 1080×1920.

**Control Manifest Rules (this layer)** — `docs/architecture/control-manifest.md` chưa có; tạm lấy từ `CLAUDE.md`:
- Required: dữ liệu từ ScriptableObject; phản hồi UI bằng DOTween
- Forbidden: comment trong code; toán hoạt ảnh `Mathf.Sin`/`Lerp` trong `Game`; `GameObject.Find`/`FindObjectOfType`; `Update()` mới; workaround (deferred frame, `Invoke` theo tên, `SendMessage`, `catch {}` rỗng, tắt cảnh báo)
- Guardrail: `python3 -I tools/conventions.py` không tăng baseline

---

## Acceptance Criteria

*Từ thân issue #222 và quyết định Q6 của chủ dự án (29/11):*

- [ ] Mọi chữ trong game ≥ 32 đơn vị canvas (sàn), chữ thân và dòng sheet 36, số HUD (cà rốt, tốc độ) 48, tiêu đề thẻ và sheet 48, tiêu đề khoảnh khắc (thẻ quà) 56, nút chính 40; nhãn thế giới (tên thỏ, "Còn thiếu", biển trạm, "Xếp thỏ +") ≥ 32 ở zoom mặc định
- [ ] Mọi nút bấm được có vùng chạm ≥ 126 × 126 đơn vị (`UiKit.MinTouch`), kể cả viên tên, "Trà lực", biển trạm, "Xếp thỏ +", thẻ quà, sheet, tab, nút đóng
- [ ] Chữ không còn vừa thì xuống dòng, rút gọn hoặc bố trí lại, không thu nhỏ dưới sàn; không best-fit dưới sàn
- [ ] Bố cục của #182 (làn số nổi), #192 (dải thẻ quà), #195 (sheet trên tablet) giữ nguyên: không chồng nhau, các test của chúng xanh
- [ ] Test EditMode đi qua mọi chữ và mọi nút ở canvas 1080×1920, 4:3 và 16:10, hỏng khi chữ dưới sàn hoặc vùng chạm dưới 126; ngoại lệ có lý do liệt kê rõ trong test
- [ ] Dòng quà tiếng Việt không còn ngắt giữa cụm từ
- [ ] Ảnh trước/sau `tools/shot.sh` của vườn, HUD, sheet mở, thẻ quà, tab và cửa hàng ở 1080×1920 và 4:3, kèm cắt 200 %; kiểm bản web trong Edge ở DPR 2 và 3 (WebGPU); `visual-critic-gate` APPROVED
- [ ] `python3 -I tools/conventions.py` không tăng baseline; `tools/verify.sh --fast` xanh

---

## Implementation Notes

- Hằng số ở `Assets/VuonTra/Game/UI/UiKit.cs`: `TextSmall` → sàn 32, `TextBody` 36, `TextTitle` 48, thêm vai số HUD 48, khoảnh khắc 56, nút chính 40; `MinTouch` 126 (vùng chạm vô hình quanh hình nhỏ đã có trong `UiKit.Touchable`).
- Số viết thẳng trong các view (18, 20, 22, 24…) đổi sang vai trong `UiKit`; `FitOneLine(..., least)` không nhận `least` dưới sàn.
- Nhãn thế giới: `Garden25D/StandLabel.TextUnits`, `GardenScreen.WorldLabels.PlaysChipText`.
- Hai vùng chạm cách nhau ≥ 21 đơn vị (`ui-chu-va-bo-cuc.md` §3).

---

## Out of Scope

- Khung UI vẽ tay mới (pha 6, Q3); sheet hai cột cho tablet (#196); đổi bước Chữ Lớn 1,2 → 1,25.

---

## Files

*Dự kiến; `/dev-story` thay bằng danh sách thật.*

- Assets/VuonTra/Game/UI/UiKit.cs và các view trong `Assets/VuonTra/Game/UI/`
- Assets/VuonTra/Game/Garden25D/StandLabel.cs
- Assets/Tests/EditMode/ (test sàn chữ và vùng chạm ở ba cỡ canvas)

---

## QA Test Cases

*Review mode `lean`: QL-STORY-READY bỏ qua; ca dưới lấy từ tiêu chí của issue.*

- **AC-1, AC-2, AC-5**
  - Setup: canvas 1080×1920, 1536×2048 (4:3), 1200×1920 (16:10); vi và en; vườn, bốn tab, cửa hàng, ao, tạm dừng
  - Verify: test EditMode sàn chữ và vùng chạm
  - Pass condition: không chữ nào dưới 32, không nút nào dưới 126, trừ ngoại lệ liệt kê
- **AC-4**
  - Setup: `FeelLaneScreenTests`, các test sheet và thẻ quà
  - Pass condition: xanh
- **AC-7**
  - Setup: khung `tools/shot.sh` vườn, sheet, thẻ quà, cửa hàng ở 1080×1920 và 4:3
  - Verify: không chữ cắt, không chồng nhau; cắt 200 % đọc rõ
  - Pass condition: `visual-critic-gate` APPROVED

---

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: test EditMode tự động; ảnh builder ở `docs/anh/po-222/`, ảnh và sheet của QA ở `docs/anh/qa/222/`; `visual-critic-gate` APPROVED do QA chấm

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: PR #160 (phông, đã gộp)
- Unlocks: #170 (biển "Xếp thỏ +"), #196 (spec sheet tablet theo cỡ mới)
