# Sheet trên màn hình thấp (tablet 4:3, 16:10) — #196

> **Status**: Ready (session design; 28/11/2026, cập nhật 29/11 theo Q6: sàn chữ 32, thân 36, số HUD 48, vùng chạm 126; `docs/ke-hoach-ui-art.md` §3). Áp cho mọi bottom sheet của vườn 2D (Trạm, Bùa, Nhiệm vụ, Thỏ). Chuẩn chung: `design/ux/hud.md` (vùng A cao khoảng 150, vùng D, lề an toàn 24; theo Q6 29/11 thay hud.md: sàn chữ 32, thân 36, vùng chạm 126).

## 1. Vấn đề
Trên 4:3 sheet 60% chỉ hiện khoảng 1,5 dòng nhiệm vụ, kéo hết cỡ khoảng 2,5 dòng (QA #195). Nguyên nhân: dòng cao 176, phần đầu sheet (tay kéo, tiêu đề, các dòng ghi chú) chiếm khoảng 730 đơn vị, và một số chỗ còn tính theo `ScreenH = 1920`.

## 2. Hình học (đơn vị canvas, CanvasScaler khớp 0,5)
| Màn | Canvas | Sheet 60% | Sheet kéo hết | Cột | Dòng thấy trọn ở 60% | Dòng thấy trọn khi kéo hết |
|---|---|---|---|---|---|---|
| Điện thoại 9:16 | 1080×1920 | 1152 | 1539 | 1 | 4 | 6 |
| 16:10 | 1138×1821 | 1093 | 1440 | 1 | **3** | **6** |
| 4:3 | 1247×1663 | 998 | 1282 | 2 | **6** (3 hàng × 2) | **10** (5 × 2) |

- Sheet 60% = `0,6 × CanvasHeight` (không dùng `ScreenH`).
- Sheet kéo hết = `CanvasHeight − HudGainFoot (321) − SheetUnderLane (12) − safe area trên`, như #193; không bao giờ lấn làn số nổi.
- **N chốt:** ở 60% ít nhất 3 dòng, kéo hết ít nhất 5 dòng trên mọi màn có `CanvasHeight` từ 1600 trở lên. Test đếm dòng đo bằng viewport thật của ScrollRect, không đo bằng 1920.

## 3. Mật độ dòng (mọi màn, theo Q6)
Dòng gọn áp cho mọi màn, vì nút Nhận cao 126 đã quyết định chiều cao dòng:
| Phần | Giá trị |
|---|---|
| Dòng nhiệm vụ (`QuestRowView`) | cao 156: tên một dòng 36 đậm ở trên, thanh tiến độ cao 22 ở dưới, nút Nhận 192×126 bên phải (chữ 36 đậm) |
| Khoảng cách giữa dòng | 12 |
| Dòng ghi chú (cỏ 3 lá, lá công thức) | gộp vào một chip cao 64, chữ 32 |
| Tiêu đề nhóm ("Hôm nay", "Thành tựu") | cao 56, chữ 36 đậm |
| Phần đầu sheet (tay kéo + tiêu đề + chip ghi chú + đệm) | ≤ 200 tính từ mép trên sheet tới dòng đầu |

**Hai cột** khi `CanvasWidth ≥ 1200` (4:3): mỗi cột rộng `(CanvasWidth − 40 − 48 − 24) / 2`, cách nhau 24. Dòng sắp theo hàng (trái rồi phải), thứ tự như `OrderQuestRows`. Lưới thỏ đã nhiều cột thì chỉ tăng số cột theo bề ngang, không đổi cỡ thẻ.

Chữ to (`UiKit.LargeText`) tắt chế độ hai cột; dòng cao lên theo chữ, N ở mục 2 không áp cho Chữ to.

## 4. Hành vi kéo
- Mở ở 60%. Kéo lên quá điểm giữa (60% và kéo hết) thì bật lên kéo hết; kéo xuống dưới 80% của 60% thì đóng (như hiện tại).
- Trên màn thấp, nếu nội dung dài hơn khung 60%: khi mở lần đầu, dòng thứ N+1 ló ra nửa dòng (66) để báo còn nữa, không cần mũi tên.
- Không có mức kéo thứ ba.

## 5. Phần code (B hoặc Orca)
1. `GardenScreen.cs`: `SheetHalf` dùng `CanvasHeight` (bỏ `Mathf.Min(ScreenH, …)`); kiểm mọi chỗ còn dùng `ScreenH` cho chiều cao sheet, `SafeInsets()` lấy từ `Screen.safeArea` đổi ra đơn vị canvas.
2. `QuestRowView.cs`: cao 156, nút 192×126, bố cục như bảng ở mục 3 (dùng hằng số cỡ chữ mới của #222).
3. Danh sách nhiệm vụ: `GridLayoutGroup` hai cột khi `CanvasWidth ≥ 1200` và không bật Chữ to; một cột trong mọi trường hợp khác.
4. Gộp hai dòng ghi chú thành một chip cao 64.
6. Làm sau PR #160 (phông) và cùng lúc hoặc sau #222 (hằng số cỡ chữ và vùng chạm), để đo dòng bằng phông và cỡ thật.
5. Test EditMode: ở 1536×2048 và 1600×2560, đếm dòng nằm trọn trong viewport của ScrollRect ở 60% và kéo hết, so với bảng mục 2; mép trên sheet kéo hết không vượt `CanvasHeight − HudGainFoot`.

## 6. Bằng chứng
Mockup: `docs/anh/po-196/mockup-4-3-16-10.png`. Ảnh trước/sau trong game bằng `tools/shot.sh` sau phần code, qua `visual-critic-gate`.
