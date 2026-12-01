# Giao diện: phông, cỡ chữ, vùng chạm, tương phản, safe area, tỉ lệ màn

Không phải hình để sinh mà là luật cho mọi spec `ui-*.md` và cho code UI. Nguồn: `game-ui-ux` (skill dự án), `ui-ux-pro-max` (Touch Target Size: 44 pt iOS, 48 dp Android; khoảng cách giữa vùng chạm ≥ 8; tương phản 4,5:1; toast tự tắt), `design/ux/hud.md`, `docs/nghien-cuu-thiet-ke-do-hoa.md` N6–N8. Issue: #142 (PR #160), #143 (PR #154), #170, #196, #200, #222 (cỡ chữ và vùng chạm theo pt thật).

## 1. Một đơn vị canvas bằng bao nhiêu trên máy thật

Canvas tham chiếu 1080×1920, `matchWidthOrHeight = 0.5` (`GardenScreen.cs:1246-1247`). Với match 0,5, canvas giữ diện tích, nên **chiều rộng canvas đổi theo máy**: điện thoại dài hẹp hơn 1080, tablet rộng hơn. Tính bằng `s = sqrt(W/1080 × H/1920)`:

| Máy (dọc) | Canvas (đơn vị) | 1 đơn vị | Chữ 26 | Chữ 32 | Chữ 36 | Vùng 88 | Vùng 126 |
|---|---|---|---|---|---|---|---|
| iPhone 15 (393×852 pt) | 978 × 2120 | 0,40 pt | 10,4 pt | 12,9 pt | 14,5 pt | 35 pt | 51 pt |
| Android 412×915 dp | 966 × 2147 | 0,43 dp | 11,1 dp | 13,6 dp | 15,4 dp | 38 dp | 54 dp |
| 16:9 (1080×1920, khoảng 411 dp) | 1080 × 1920 | 0,38 dp | 9,9 dp | 12,2 dp | 13,7 dp | 34 dp | 48,0 dp |
| Tablet 16:10 (1200×1920) | 1138 × 1821 | 0,53 dp | 13,7 dp | 16,9 dp | 19,0 dp | 46 dp | 66 dp |
| iPad 10 (820×1180 pt) | 1200 × 1727 | 0,68 pt | 17,8 pt | 21,9 pt | 24,6 pt | 60 pt | 86 pt |
| iPad 4:3 (768×1024 pt) | 1247 × 1663 | 0,62 pt | 16,0 pt | 19,7 pt | 22,2 pt | 54 pt | 78 pt |

Máy 16:9 (1080×1920 px, khoảng 411 dp ngang) là trường hợp xấu nhất: một đơn vị nhỏ nhất (0,38 dp). Mọi ngưỡng dưới đây chọn để đạt cả trên máy này.
| Bản web (khung ép 9:16) | 1080 × 1920 | tuỳ cửa sổ | | | | |

Hệ quả:
- Chữ thân hiện tại (`UiKit.TextBody = 26`) là khoảng 10 pt trên điện thoại, chữ phụ (`TextSmall = 22`) khoảng 9 pt: dưới mức tối thiểu 11 pt của Apple và 12 sp của Material. Đây là lý do "Tea power 100", "Still need 10.2K", "Add a rabbit +" khó đọc trong ảnh chủ dự án (#170).
- Vùng chạm `UiKit.MinTouch = 88` là khoảng 35 pt: dưới 44 pt / 48 dp.
- Bố cục giả định rộng 1080 sẽ tràn hai bên trên điện thoại (rộng 966–978). Bố cục giả định cao 1920 sẽ tràn dưới trên tablet (cao 1663–1821, #196).

## 2. Cỡ chữ (chủ dự án chốt 29/11, Q6)

| Vai | Hiện tại | Chốt (đơn vị canvas) | Trên iPhone 15 | Phông |
|---|---|---|---|---|
| Sàn tuyệt đối (mọi chữ, kể cả nhãn trong vườn ở zoom mặc định) | 22 | **32** | 12,9 pt (16:9: 12,2 sp) | Nunito Bold |
| Chữ thân, dòng trong sheet, toast | 26 | **36** | 14,5 pt | Nunito Regular/Bold |
| Số HUD (cà rốt, tốc độ) | — | **48** | 19 pt | Baloo 2 Bold |
| Tiêu đề thẻ, sheet | 36 | **48** | 19 pt | Baloo 2 Bold |
| Tiêu đề khoảnh khắc (thẻ quà) | 52 | **56** | 22,5 pt | Baloo 2 Bold |
| Nút chính | — | **40** | 16 pt | Baloo 2 Bold |

- Chữ Lớn (cài đặt) nhân 1,25; phóng 200 % không mất nội dung (`game-ui-ux`).
- Chừa 30 % chiều dài cho tiếng Anh; không best-fit nhỏ hơn sàn.
- Nhãn World Space trên trạm (#135, ba bậc) cũng theo sàn 32 ở zoom mặc định; biển "Xếp thỏ +" đổi thành biểu tượng UI-B-15 cộng chữ ≥ 32 (#170).
- Đổi số này chạm `TextFit` và test chữ của PR #160; làm sau khi #160 gộp, một PR riêng.

## 3. Vùng chạm (chủ dự án chốt 29/11, Q6)

- Vùng chạm ≥ **126** đơn vị (51 pt trên iPhone 15, 48 dp trên máy 16:9; 112 đơn vị chỉ đạt trên máy 19,5:9, còn 16:9 là 42,7 dp). Hình có thể nhỏ hơn: `UiKit` đã mở rộng vùng chạm vô hình quanh hình nhỏ (`UiKit.cs:116`), chỉ cần đổi `MinTouch`.
- Nút chính ở nửa dưới màn (vùng ngón cái): cao 126.
- Hai vùng chạm cách nhau ≥ 21 đơn vị (8 dp trên máy 16:9).
- Nút "Bỏ qua" của hướng dẫn, nút đóng thẻ: cũng ≥ 126, dù hình nhỏ.

## 4. Tương phản

- Chữ mang thông tin ≥ **4,5:1**. Ngưỡng 3:1 của WCAG chỉ cho chữ lớn: 18 pt (24 px CSS) hoặc đậm 14 pt (18,7 px), tức **≥ 63 đơn vị, hoặc đậm ≥ 49** trên máy 16:9 (60 và 47 trên iPhone 15). Đơn giản hơn và theo `game-ui-ux`: giữ 4,5:1 cho mọi chữ mang thông tin, chỉ chữ trang trí mới dùng 3:1. PR #160 đã đưa các cặp `Carrot`/`Card` (2,04:1), `OffInk`/`Off` (1,96:1) lên đạt và có test quét.
- Khung vẽ tay (UI-K-xx) phải giữ phần giữa đủ phẳng để tương phản đo trên màu trung bình của phần giữa vẫn đạt; vân giấy trong phần giữa ≤ 4 % độ sáng.
- Chữ trên cảnh vườn (nhãn, viên tên, số nổi) luôn có nền viên riêng (UI-K-08), không đặt thẳng trên cỏ.
- Không dùng màu làm tín hiệu duy nhất (`design/art/art-bible.md` §4).

## 5. Safe area và lề

- HUD trên và thanh tab neo vào `Screen.safeArea`, tính lại khi đổi kích thước, không mỗi khung (`game-ui-ux`). Tai thỏ (notch) khoảng 120–150 đơn vị trên iPhone; thanh home khoảng 85 đơn vị dưới.
- Lề ngang tối thiểu 32 đơn vị. Không phần tử nào đặt bằng toạ độ tuyệt đối theo 1080 hay 1920 (#196: bỏ `ScreenH = 1920` ở `GardenScreen.cs:25`).
- Hình trang trí (dải tối sau HUD ASSET-018, mép khung) được tràn ra ngoài safe area; chữ và nút thì không.

## 6. Bố cục màn vườn dọc

```
┌──────── safe area ────────┐
│ [Cấp][Cà rốt 48][Trà lực][⚙]│  HUD A: một dải, cao 140, chip thu gọn
│                  [chip ×2] │  B: chip sự kiện, tối đa 2, mép phải
│                            │
│      VƯỜN: thỏ làm việc    │  C: không phần tử UI nào che thỏ ở trạm
│      là điểm sáng nhất     │     đang chọn; toast không ở đây (#170)
│                            │
│ [toast / thẻ quà]          │  toast: ngay trên khay hoặc tab
│ [khay món ○○○○○]           │  khay: chỉ hiện khi có món (bỏ 5 đĩa trống)
│ [Bố trí][Trạm][Bùa][NV][Thỏ]│  D: tab, cao 170, biểu tượng 72
└────────────────────────────┘
```

- Tối đa 4 nhãn trong vườn cùng lúc ở zoom mặc định (`game-design-review` §2).
- Khay món với 5 đĩa gỗ trống (ảnh chủ dự án) đọc như chỗ trống chưa làm; đề xuất ẩn đĩa trống, chỉ hiện đĩa có món (việc code nhỏ, ghi trong #143).
- Tablet 4:3 và 16:10: PR #195 đã gộp cách sheet dừng dưới HUD. Mật độ dòng và bố cục hai cột là thiết kế mới, không thuộc spec hình: đề xuất (sheet hai cột khi canvas rộng ≥ 1138; N = 4 dòng nhiệm vụ ở sheet 60 %) ghi ở #196 để chốt ở đó.

## 7. Phông

Baloo 2 (tiêu đề, số) + Nunito (thân), SIL OFL, đủ dấu tiếng Việt, đóng gói trong PR #160 (`Assets/VuonTra/Fonts/`); ký hiệu lấy Noto Sans Symbols tập con. Màu chữ: `Ink #3A2A4D` trên thẻ kem; `Paper` trên viên tối. Nét chữ không đổi theo thỏ B: UI giữ `Ink` vì tương phản (art bible mục 22).

## 8. Kiểm (khi PC rảnh, lệnh ở `docs/ke-hoach-ui-art.md` §9)

Chụp màn vườn, sheet trạm, thẻ quà, hướng dẫn ở năm cỡ canvas: 966×2147 (điện thoại hẹp nhất), 1080×1920 (16:9, đơn vị nhỏ nhất), 1138×1821 (16:10), 1200×1727 (iPad 10), 1247×1663 (iPad 4:3); vi, en, Chữ Lớn. Không chữ nào cắt, không phần tử chồng nhau, không chữ dưới sàn.
