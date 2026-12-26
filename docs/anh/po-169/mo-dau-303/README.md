# Khung mở đầu của PR #303, chạy trên PC ngày 26/12/2026

Mã của nhánh ở `de83e51d`. "Trước" là cùng khung preview đó nhưng `GardenScreen.cs` và `GardenScreen.Dressing.cs` lấy từ main `acb63ddc`. Ảnh 1080×1920 trừ khi tên ghi khác; ảnh JPEG lấy từ PNG đủ cỡ của `tools/shot.sh`.

## Số đo (Unity, canvas 1080×1920, sau khi game bắt đầu và lướt xong)

| Cấp | Tâm cụm trạm, trước → sau | Dải đất khoá trên thanh tab, trước → sau | Quầy tiệm lộ ra (cao 174,3), trước → sau | Đỉnh huy hiệu "!" dưới thẻ Trà lực, trước → sau |
|---|---|---|---|---|
| 1–5 | 45,0% → 50,7% | 469,3 → 360,0 | 79,9 → 174,3 | −103,8 (bị che) → 5,5 |
| 6–7 | 45,0% → 45,0% | 327,7 → 327,7 | 174,3 → 174,3 | 37,8 → 37,8 |

Thẻ thấp nhất che phía trên quầy ở mọi cấp là `Hud/Energy` (thẻ Trà lực).

## Lần chạy

| Lần chạy | Mã | Kết quả |
|---|---|---|
| `tools/test.sh 'EarlyGardenLayoutScreenTests\.(The_Opening_Frame_Puts\|The_Shop_Stall)'` | test của nhánh, game của main | thoát 1, 0/2: dải 469,3 > 361 ở cấp 1; quầy lộ 79,9 < 126, che bởi `Hud/Energy` |
| `tools/test.sh` danh sách thứ nhất (27 lớp) | `de83e51d` | thoát 0, 507/529, 22 bỏ qua là các ca `FeelLaneScreenTests(False)` tự bỏ qua theo thiết kế |
| `tools/shot.sh opening-grade early-garden first-session 146-chieu 146-dem` | `de83e51d` | thoát 0, 59 khung |

## Ảnh

- Trước/sau: [cấp 1 khay trống](cap-1-trong-truoc-sau.jpg), [cấp 1 có hàng](cap-1-khay-truoc-sau.jpg), [cấp 2 khay trống](cap-2-trong-truoc-sau.jpg), [cấp 2 có hàng](cap-2-khay-truoc-sau.jpg), [cấp 7 không đổi](cap-7-trong-truoc-sau.jpg).
- Sau, đủ cỡ: [cấp 1](169g-cap-1-trong-1920.jpg), [cấp 2](169g-cap-2-trong-1920.jpg), [cấp 4](169g-cap-4-trong-1920.jpg), [cấp 7](169g-cap-7-trong-1920.jpg), [cấp 7 có hàng 1080×2400](169g-cap-7-khay-2400.jpg), [cấp 2 đêm](169g-cap-2-dem.jpg), [cấp 4 chữ to](169g-cap-4-chu-to.jpg), [cấp 4 4:3](169g-cap-4-4x3.jpg), [màn đầu tiên thật của game mới](115-giay-0-vi.jpg), [2.5D chiều](146-chieu.jpg), [2.5D đêm](146-dem.jpg).

## Còn lại

- 4:3: quầy tiệm vẫn nằm sau thẻ trên cùng (main còn tệ hơn); người review ghi là việc sau, không chặn PR.
- Màn đầu tiên thật (`115-giay-0-vi`): huy hiệu "!" lộ ra, nhưng thanh hướng dẫn "1/6" che phần lớn thân quầy trong lúc hướng dẫn.
