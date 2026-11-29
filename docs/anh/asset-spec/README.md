# Spec hình cho bản 2.5D

Mỗi tệp là một nhóm hình; mỗi hình có mã, loại (quy trình A–I), cỡ, pivot và bóng, lớp, hoạt ảnh, issue, prompt dương và âm. Kế hoạch và thứ tự: `docs/ke-hoach-ui-art.md`. Luật: `docs/art-bible.md` mục 13–22.

| Tệp | Mã | Nội dung | Số hình (ước) |
|---|---|---|---|
| `_phong-cach.md` | — | khối prompt chung `{STYLE}`, `{NEG}`, `{VIEW34}`, `{VIEWTOP}`, cài đặt ComfyUI, câu bắt buộc cho Qwen, bảng màu | — |
| `quy-trinh.md` | — | quy trình theo loại hình A–I, kiểm, bảng duyệt, cài đặt nhập Unity, giấy phép | — |
| `_chuan/` | — | thỏ B (chuẩn phong cách), bảng so sánh chủ dự án chọn, workflow sinh | — |
| `tho.md` | THO-01…14 | thỏ B trước và 3/4, 76 chân dung giống, khung đầu cầm dụng cụ, hoạt ảnh | 2 + 76 + 16 khung đầu, 20 clip |
| `dao-va-dat.md` | DAT-01…09 | mặt cỏ, vách đảo, lối đi 4 mảnh, ao | 8 |
| `de-va-o-dat.md` | DE-01…07 | họ 4 đế, ô chưa xây, ô khoá, chiếu xếp thỏ | 14 |
| `tram.md` | TRAM-01…16, món | 16 trạm và trạng thái, 16 món | 32 + 16 |
| `canh-nen.md` | CN-01…32 | cây, bụi, hàng rào, nấm, đá, đồ nhỏ, viền rừng, trời | 27 |
| `den-va-anh-sang.md` | DEN-01…06 | đèn lồng cột, đèn đá, đèn dây, vũng sáng, bóng, quầng | 6 |
| `hat.md` | HAT-01…12 | một tấm kết cấu Shuriken | 1 tấm |
| `ui-chu-va-bo-cuc.md` | — | phông, cỡ chữ, vùng chạm, tương phản, safe area, tỉ lệ máy, bố cục màn vườn | — |
| `ui-khung.md` | UI-K-01…20 | thẻ, sheet, nút, ô, thanh, HUD, chip, tab, toast, thẻ quà, viên tên, bong bóng, khung hướng dẫn | 20 |
| `ui-bieu-tuong.md` | UI-B-01…21 | tiền, tab, nút HUD, trạng thái, nghề, đồ sưu tầm | 24 + khoảng 36 đồ sưu tầm |

## Cách dùng một spec

1. Lấy khối `{STYLE}`, `{NEG}`, `{VIEW34}` hoặc `{VIEWTOP}` từ `_phong-cach.md`, thay vào prompt của hình; thay `{BG}` theo luật nền sinh.
2. Sinh 4 seed theo cài đặt mặc định; ghi `<tên>_<seed>.txt` và `.workflow_api.json` cạnh ảnh.
3. Làm theo loại hình trong `quy-trinh.md`; kiểm §3; dựng bảng duyệt §4.
4. Người thiết kế trả lời theo mẫu `OK / SỬA / BỎ` (`docs/ke-hoach-ui-art.md` §8).

## Hình đã spec trước đây

`design/assets/specs/` (ASSET-001…018: ba trạm mẫu, ánh sáng, trời và HUD cho #146–#148) vẫn là lịch sử. Khi một hình ở đây thay một ASSET cũ, spec ở đây thắng; mục tương ứng trong `design/assets/asset-manifest.md` ghi mã mới.
