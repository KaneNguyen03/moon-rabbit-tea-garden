# Giao diện: biểu tượng (tiền, tab, nút HUD, trạng thái) và đồ sưu tầm

Loại H trong `quy-trinh.md`. Chuẩn: art bible mục 22; `design/art/art-bible.md` §7 (biểu tượng tròn, chiếm 65–70 % ô). Issue: #143 (thanh tab, HUD), #142 (cỡ chữ cạnh biểu tượng).

## Thông số chung

| | |
|---|---|
| Nguồn | 256×256, vật chiếm 65–70 % ô, nền trong suốt |
| Hiện ở | 48–128 đơn vị (vẽ ở 2× cho ô 128) |
| Nền sinh | `#8C96A8` xanh xám (biểu tượng có phần kem; không cắt kem khỏi nền kem). Hiện trên thẻ kem |
| Đọc được | ở 48 px và ảnh xám 25 % vẫn nhận ra; tối đa 3 mảng màu chính |
| Nét | nâu mận mảnh như thỏ B, không viền trắng sticker |
| Tên tệp | giữ tên hiện có nếu đã có (`icon_*`, `carrot.png`…), không đổi để không vỡ `ContentSeeder`/`MetaSeeder` |

Dương (thay `<VẬT>`):

```text
{STYLE}, one small <VẬT>, simple readable silhouette, at most 3 colour areas, chubby rounded, centered, plain flat muted blue-grey background
```

Âm:

```text
{NEG}, many objects, scene, text, numbers, letters, circle badge background, app icon frame
```

## Tiền và tài nguyên

| Mã | Biểu tượng | Tệp hiện có | `<VẬT>` |
|---|---|---|---|
| UI-B-01 | Cà rốt | `Final/carrot.png` | `carrot #FF9B4A with two soft green leaves` |
| UI-B-02 | Cà rốt vàng | `Final/icon_ca-rot-vang.png` | `golden carrot in warm lantern gold #FFC866 with soft leaves` |
| UI-B-03 | Hũ trăng | `Final/icon_hu-trang.png` | `small round glass jar with a cream crescent moon glowing softly inside, cork lid` |
| UI-B-04 | Cỏ bốn lá | `Placeholder/icon_clover.png` | `four-leaf clover in moss #6FBF8A` |
| UI-B-05 | Trà lực | mới | `small steaming teacup with a tiny lightning-leaf mark` (hơi nước vẽ được ở biểu tượng UI vì không phải cảnh) |
| UI-B-06 | Cấp vườn | `Final/icon_cap-vuon.png` | `round wooden badge with a sprouting tea leaf` |

## Thanh tab (5) và nút HUD (3)

| Mã | Biểu tượng | `<VẬT>` |
|---|---|---|
| UI-B-07 | Bố trí | `small potted flower with a tiny trowel` |
| UI-B-08 | Trạm | `celadon teapot #4FA79A with a cream crescent moon` (cùng ấm TRAM-01, bản đơn giản) |
| UI-B-09 | Bùa | `crescent moon charm with a small blush tassel` |
| UI-B-10 | Nhiệm vụ | `small rolled paper scroll with a ribbon` (thay `icon_quest` dạng bảng ghi chú) |
| UI-B-11 | Thỏ | `head of the cream bunny B, front view, simple` (thay hình thỏ minh hoạ chi tiết hiện có) |
| UI-B-12 | Máy ảnh | `small round wooden camera` |
| UI-B-13 | Tìm | `round magnifying glass with a wooden handle` |
| UI-B-14 | Cài đặt | `round wooden cog with soft rounded teeth` (thay `gear.png`) |

## Trạng thái và hành động

| Mã | Biểu tượng | `<VẬT>` |
|---|---|---|
| UI-B-15 | Xếp thỏ (thay "+" ở DE-07) | `bunny head with a tiny plus sign leaf` |
| UI-B-16 | Khoá | `small round brass padlock` |
| UI-B-17 | Hộp quà | `small cream gift box with a blush ribbon` (`icon_hop-qua`) |
| UI-B-18 | Nâng cấp | `small upward leaf arrow in moss` (thay `icon_up`) |
| UI-B-19 | Đóng | `small round soft cross mark in ink` (script, không AI) |
| UI-B-20 | Quảng cáo thưởng | `small film-roll ticket with a carrot` |
| UI-B-21 | Bốn nghề (Pha, Hái, Bếp, Ngắm sao) | 4 hình: `teapot`, `leaf basket`, `rolling pin`, `small telescope` (thay `icon_trade_*`) |

## Đồ sưu tầm (dùng chung khung UI, vẽ theo nét thỏ B)

| Nhóm | Số | Tệp | Issue | Ghi chú |
|---|---|---|---|---|
| Món | 16 | `product_*` | #131, #141 | spec ở `tram.md` (MON-xx) |
| Bùa | 4 | `bua_*` | #143 | |
| Mũ, phụ kiện | 6 | `hat_*` | #164 | cũng là lớp đặt lên thỏ trong vườn: vẽ thêm bản đặt trên đầu thỏ B (cùng khung 448) |
| Cá | 6 | `fish_*` | #137 | trò câu cá |
| Đồ đặt (`item_*`, `decor_*` trang trí mua được: cổng Tết, Trung thu, Giáng sinh, ghế nằm, xích đu, thảm picnic, vòng hoa) | khoảng 14 | `item_*`, `decor_*` | #137 | đứng trong vườn: loại A theo `canh-nen.md`, cao theo bảng tỉ lệ |
