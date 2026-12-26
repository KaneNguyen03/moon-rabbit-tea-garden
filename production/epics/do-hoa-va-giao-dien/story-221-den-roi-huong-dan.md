# Story 221: Khung hướng dẫn: đèn rọi tròn và vòng sáng thở

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#221
> **Epic**: Đồ hoạ và giao diện
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: M (1 ngày)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-12-26

Một story = một issue: thảo luận, ảnh và nghiệm thu ở issue và PR; acceptance criteria sửa ở file này ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Builder viết tay như story-222, theo lệnh của coordinator ngày 26/12 (issue chưa có story).

## Context

**GDD**: `docs/anh/asset-spec/ui-khung.md` UI-K-18 đến UI-K-20; art bible mục 13 (thỏ B); quyết định Q7 ở `docs/ke-hoach-ui-art.md` §3
**Requirement**: (chưa cấp TR-ID — `docs/architecture/tr-registry.yaml` chưa dựng)

**ADR Governing Implementation**: ADR-0001: Core thuần C#
**ADR Decision Summary**: Chỉ `Game/UI`, dữ liệu catalog và công cụ Editor đổi; sáu bước trong `Core/Tutorial.cs` không đổi.

**Engine**: Unity 6000.6.10f1, URP 17.6 | **Risk**: LOW
**Engine Notes**: `GuideLight` là một `Graphic` vẽ lưới 4×4 từ một ảnh `Clamp`: mép ảnh đặc nên phần ngoài lỗ tối đều tới hết màn, một graphic thay bốn.

**Control Manifest Rules (this layer)** — tạm lấy từ `CLAUDE.md`:
- Required: phản hồi UI bằng DOTween
- Forbidden: comment trong code; `Mathf.Sin`/`Lerp` trong `Game`; `Update()` mới; workaround
- Guardrail: `python3 -I tools/conventions.py` không tăng baseline

---

## Acceptance Criteria

*Từ thân issue #221, comment của art director, quyết định Q7 (29/11) và brief ngày 26/12:*

- [x] AC-1: Một ảnh đèn rọi mép mềm thay bốn hình chữ nhật: `Palette.Night` alpha 0,55; đèn tròn cho trạm, tấm đệm và tab, chữ nhật bo góc mềm rộng hơn 40 đơn vị cho nút; thứ cần chạm sáng trọn, hàng xóm vẫn tối (coordinator bỏ giới hạn elip 1,4:1 ngày 26/12 theo lỗi QA tìm ra)
- [x] AC-2: Vòng `#FFC866` trên mép lỗ, nhịp thở bằng DOTween, không thêm `Update()`; Giảm chuyển động tắt nhịp thở, cả khi bật giữa chừng
- [x] AC-4: Nút "Bỏ qua" có vùng chạm ≥ 126 × 126 (`UiKit.MinTouch`; con số 112 của issue đã cũ)
- [x] AC-5: Chạm vẫn tới đúng chỗ như trước: đèn, vòng, bàn tay không nhận chạm; chỉ "Bỏ qua" nhận
- [x] AC-6: Mọi bước đúng chỗ ở 1080×1920, 1080×2400 và 4:3, kể cả thứ cần chạm sát mép; vòng và bàn tay không ra ngoài màn, không che tên hay số đếm của thứ cần chạm
- [x] AC-7: `tools/shot.sh 30-buoc-1 30-buoc-2 30-buoc-3` trước/sau; `visual-critic-gate` APPROVED do QA chấm
- [x] AC-8: Test hướng dẫn hiện có xanh; `tools/conventions.py` không tăng baseline; `tools/verify.sh --fast` xanh trên head cuối

AC-3 (bàn tay thỏ theo thỏ B thay `icon_hand`) đã chuyển sang [#305](https://github.com/KaneNguyen03/moon-rabbit-tea-garden/issues/305): coordinator quyết định ngày 26/12, vì hai vòng vẽ, 12 hình, không hình nào đạt. Game vẫn dùng hình giữ chỗ như hiện nay, nay luôn nằm trong màn. Các AC còn lại giữ nguyên số.

---

## Implementation Notes

- `Assets/VuonTra/Game/UI/TutorialView.cs`: mỗi loại thứ cần chạm có một `Look` (lề, góc, chỗ đặt ngón tay); `RimFor`, `HandFor` là hàm thuần để test đo được; `Breathe` giữ hai tween. `GuideLight.cs` vẽ lớp tối và lỗ.
- Hai ảnh trắng có alpha do `docs/anh/asset-spec/cong-cu/den_roi.py` vẽ, game tô màu.
- Khi một tấm vừa mở, đèn có thể lệch đúng một khung rồi tự về chỗ: `UpdateGuide` chạy trước khi Unity xếp các hàng mới (đọc code, chưa đo trong game; main cũng đọc vị trí ở chỗ này). Test và ảnh chụp chờ thêm một khung nên không thấy khung đó.
- Trước đây bốn tấm tối cũng không chặn chạm (test cũ: "but nothing is locked"); giữ nguyên.
- Bàn tay (việc của #305): `docs/anh/po-221/scripts/ban_tay.py`; chép ảnh chọn vào `Assets/VuonTra/Art/Final/icon_hand.png`, seeder tự lấy.

- ComfyUI chạy bằng `docs/anh/po-221/scripts/mo_comfy.py`: tự thoát khi có tệp dừng, khi có `.pc-busy`, hoặc sau 20 phút; mọi thứ nó ghi nằm ngoài bản cài.
- WebGL và DOTween (đọc code, chưa build): `VuonTra.Game.asmdef` tham chiếu `DOTween.Modules`, `DOTween.dll` tự tham chiếu và nhập cho mọi nền tảng; define WebGL chỉ có `DOTWEEN`, không có `DOTWEEN_NO*`; `DOSizeDelta`, `DOAnchorPos` gọi thẳng nên linker giữ lại, hàm duy nhất DOTween gọi qua reflection (`DOTweenModuleUtils.Init`) có `[Preserve]`. Không đổi sang clip.

---

## Out of Scope

- Đổi sáu bước hướng dẫn, chữ, hay chặn chạm ngoài lỗ.
- Vẽ bàn tay thỏ (UI-K-20): [#305](https://github.com/KaneNguyen03/moon-rabbit-tea-garden/issues/305).

---

## Files

- Assets/VuonTra/Game/UI/TutorialView.cs, GuideLight.cs, GardenScreen.cs, StationActorView.cs; Assets/VuonTra/Game/Data/GameCatalog.cs
- Assets/VuonTra/Editor/FinalArt.cs, MetaSeeder.cs, PreviewShot.Guide221.cs, PreviewShot.Select.cs
- Assets/VuonTra/Art/Ui/; Assets/VuonTra/Content/GameCatalog.asset
- Assets/Tests/EditMode/TextAndTouchSizeTests.Guide221.cs, GardenScreenTests.cs

---

## QA Test Cases

- **AC-1, AC-2, AC-4, AC-5, AC-6**
  - Setup: canvas 1080×1920, 1080×2400, 1536×2048; vi và en, chữ lớn
  - Verify: `TextAndTouchSizeTests` các ca `The_Guide_*`; khung `guide-221`
  - Pass condition: xanh; vòng nằm trên mép lỗ, bàn tay trong màn
- **AC-7**
  - Setup: `30-buoc-1` đến `30-buoc-3` trên main và trên head
  - Pass condition: `visual-critic-gate` APPROVED; nét vẽ của bàn tay thuộc #305

---

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: test EditMode; ảnh builder ở `docs/anh/po-221/`, ảnh QA ở `docs/anh/qa/221/`

**Lệnh Unity** (qua gate, khi có lượt):
- `tools/test.sh --changed` (gồm cả `DOTweenInstallTests`, `CardFramesTests`, `AnalyticsRunnerTests`)
- Slow, `--changed` và `verify --fast` đều bỏ qua: `tools/test.sh 'Every_State_The_Game_Data_Makes_Fits_And_Covers_Nothing|AccessibilityTests.*(No_Decoration_On_Any_Tile_By_A_Station|After_Any_Station_Move|No_Decoration_On_Any_Droppable_Tile)'`. Ba ca `AccessibilityTests` chạy khi hướng dẫn đang mở ở bước 1; ca `TextAndTouchSizeTests` chạy khi hướng dẫn đã xong, nên chỉ kiểm phần còn lại của màn hình.
- Bản web: mở và nhìn vòng thở.

**Đã chạy ngày 26/12** (Unity trên PC, qua gate):
- Test hướng dẫn, `DOTweenInstallTests`, `CardFramesTests`, `AnalyticsRunnerTests`, `AllocationTests`, `TutorialTests`, `GardenScreenTests` ở a254858b: 338/342. Bốn ca đỏ là test từng bước đo trước khi hàng trong tấm được xếp chỗ; sửa test ở 589c5c7a, chạy lại nhóm hướng dẫn: 25/25.
- Các ca Slow ở trên, ở 802e91b7: 11/11 (1661 s).
- QA không duyệt hình ở 32139291: bước 2 rọi cả nút khoá và thanh tab, vòng ở ba bước tab cắt tên và bàn tay che số. Sửa ở 072c55ea:
  - Test hướng dẫn và `AllocationTests`: 34/34, gồm ba ca hướng dẫn của `GardenScreenTests`.
  - Thử ngược: đặt lại tạm các lỗi cũ (không commit) thì ca từng bước đỏ ở cả bốn cỡ và `The_Guide_Ring_Stays_On_The_Screen` đỏ. Elip quá rộng ở nút của thẻ trạm lọt qua, nên ca hình đèn nay kiểm cả `CardButton`.
  - `30-buoc-1..3` và `guide-221`: 22 khung, builder xem hết. Ca Slow, `GardenScreenTests` đầy đủ và `--changed` chưa chạy lại trên bản sửa.
- Ảnh: trước ở `docs/anh/po-221/truoc/` (acb63ddc), sau ở `docs/anh/po-221/sau/` (072c55ea).

**Bàn tay**: hai vòng, 12 hình, không hình nào dùng được: sáu hình là cả con thỏ, sáu hình là bàn tay người có móng (`docs/anh/po-221/bang-ban-tay.png`). Làm tiếp ở #305.

**Status**: [x] Đủ: `verify --fast` chung trên main `32d16a2d` (cùng cây với `1723c9c2`), QA và `visual-critic-gate` APPROVED, bản web xem trong Edge.

## Đối chiếu tiêu chí khi đóng (26/12, PR #302 gộp, main `32d16a2d`)

| Tiêu chí | Bằng chứng | Kết luận |
|---|---|---|
| AC-1 | Ca `The_Guide_*` của `TextAndTouchSizeTests` (hình đèn kiểm cả `CardButton`) xanh trong `verify --fast` trên `32d16a2d`: thoát 0, 2573 qua, 0 đỏ, 22 Slow bỏ qua. QA @ 047d6ad7 mục 1 và 7 của gate: đèn theo nút cả góc, hàng xóm tối. Bản web `1723c9c2` trong Edge, DPR 2 và 3: tròn trên thỏ và ba tab, chữ nhật mềm trên "Nâng +1", "Mở 120", "Nhận" và "Gọi · 1" | Đạt |
| AC-2 | `Breathe` dùng `DOSizeDelta` yoyo 0,6 s, không thêm `Update()` (QA, conventions xanh). Bản web: bán kính vòng 158–162 px, đỉnh cách nhau khoảng 1,1–1,2 s; bật Giảm chuyển động trong cài đặt khi hướng dẫn đang mở thì vòng đứng ở 158 px suốt 30 khung trong 2,7 s | Đạt |
| AC-4 | Ca vùng chạm "Bỏ qua" ≥ 126 trong `TextAndTouchSizeTests`, xanh trong `verify --fast`; "Bỏ qua" chạy trên web ở cả hai chiều cao | Đạt |
| AC-5 | `GuideLight` không nhận chạm (QA). Trên web mỗi chạm tới đúng chỗ qua sáu bước: lên cấp 2, mở trạm thứ hai, nhận nhiệm vụ, gọi thỏ, chạm đệm mở bảng chọn thỏ | Đạt |
| AC-6 | Test từng bước ở 1080×1920, 1080×2400 và 1536×2048, vòng trong màn, bàn tay không che chữ hay huy hiệu; QA @ 047d6ad7 mục 2 và 7 | Đạt |
| AC-7 | Trước `docs/anh/po-221/truoc/`, sau `docs/anh/po-221/sau/`; QA `VERDICT: APPROVED` @ 047d6ad7 trên 22 khung của builder | Đạt |
| AC-8 | `verify --fast` trên `32d16a2d` thoát 0 (gồm `TutorialTests` và test hướng dẫn); `tools/conventions.py` xanh trên CI. Ba ca Slow `AccessibilityTests` chạy khi hướng dẫn mở ở bước 1 (`No_Decoration_On_Any_Tile_By_A_Station`, `After_Any_Station_Move`, `No_Decoration_On_Any_Droppable_Tile`) chạy lại sau bản sửa: 3/3, thoát 0, 342 s trong Unity, trên `b1e0a91b`, có #302 ở 047d6ad7; sau đó #302 chỉ thêm một dòng vào danh sách view của test (276788a2). Log `D:\Projects\mrtg-wt\heavy-266\joint-slow.log` và `joint-slow.exit`; lịch sử gate 26/12 19:01:31, worktree `adopt-266` | Đạt |

Ảnh bản web: `/mnt/d/Projects/mrtg-wt/sizes222-tools/web1723/report/` trên PC (không đưa vào repo), và bản đang chạy kiểm lại trên https://kanenguyen03.github.io/moon-rabbit-tea-garden/ ở gh-pages `c0293d0b`.

Còn lại, không chặn đóng story:
- Bước 6 rọi đệm nằm dưới tấm Thỏ còn mở: [#306](https://github.com/KaneNguyen03/moon-rabbit-tea-garden/issues/306), có từ trước #302.
- Bàn tay thỏ: [#305](https://github.com/KaneNguyen03/moon-rabbit-tea-garden/issues/305).
- Không có `docs/anh/qa/221/`: QA chấm trên ảnh của builder; tiêu chí không đòi. Smoke check của cây này ghi ở [production/qa/smoke-2026-12-26.md](../../../production/qa/smoke-2026-12-26.md) (NOT ASSESSED vì vài mục chưa ai kiểm; tiêu chí của story này không đòi smoke).

## Completion Notes
**Completed**: 2026-12-26
**Criteria**: 7/7 passing (AC-3 chuyển sang #305)
**Deviations**: Bỏ giới hạn elip 1,4:1 (coordinator, 26/12); AC-3 sang #305
**Test Evidence**: `Assets/Tests/EditMode/TextAndTouchSizeTests.Guide221.cs`, `GardenScreenTests.cs`; `docs/anh/po-221/`
**Reviewed by**: Opus QA (PR #302 @ 047d6ad7 APPROVED, visual gate APPROVED, điều kiện `verify --fast` chung đã xanh)

---

## Dependencies

- Depends on: #222 (`UiKit.MinTouch` 126, đã gộp)
- Unlocks: không
