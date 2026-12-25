# Các thẻ QA trên a4b36ac4 chỉ ra, và các thẻ mới vào sweep

Mỗi ảnh: trái là a4b36ac4 (mã game của lần QA trước), phải là đầu nhánh #222. Cả hai cùng nhóm khung `views-222` (`tools/shot.sh views-222`, file `Assets/VuonTra/Editor/PreviewShot.Views222.cs`). Tên ảnh `222v-<cao>-<kiểu>-<cảnh>`: `<cao>` là 1920 (máy 1080x1920) hoặc 2400 (máy 1080x2400). `vi-` là tiếng Việt chữ thường, `en-large-` là tiếng Anh Chữ Lớn.

Dữ liệu dài: thỏ "Bánh Trôi Bé" (12 ký tự) cấp 50 ở ấm trà, tên vườn "Vườn Trà Thỏ Mây" (16 ký tự), mã "THO-WMWMWM", Trăng 3, khay đầy chồng hàng. Dòng thu nhập là "+2,08K/giây".

| Cảnh | Thẻ | Trước | Sau |
|---|---|---|---|
| `vuon` | Vườn, bảng tên, khay | Bảng tên ghi "Bánh Trôi…", mất sao. Ở 2400 khay chạy ra ngoài mép trái | "Bánh… ☆5". Khay nằm gọn trong màn hình |
| `ho-so`, `ho-so-cuoi` | Hồ sơ (đầu và cuối, cuộn) | Thống kê đè ô mã. Ghi chú liên kết in đè nút và dòng mây. Dòng hỗ trợ mất email | Thẻ cuộn trong vùng an toàn, mỗi dòng đủ chỗ hai dòng chữ, email hiện đủ |
| `thu-nhap` | Thu nhập | Số trên một dòng ở chữ thường | Số co cho vừa một dòng, kể cả Chữ Lớn và số dài nhất định dạng in ra được |
| `chon-may` | Chọn bản mây | Tiêu đề, phụ đề và các dòng in đè nhau | Thẻ cao thêm 120, mỗi dòng có chỗ |
| `chup-anh` | Chụp ảnh | Gợi ý chạm các nút chọn | Gợi ý có dải riêng, nút chọn nâng lên |
| `sap-xep` | Sắp xếp | Gợi ý rộng 1010 trên màn 966, mất chữ | Gợi ý theo bề rộng màn, đủ hai dòng |
| `gia`, `gia-ket-qua`, `hung-la`, `hung-la-ket-qua`, `dom-dom`, `dom-dom-ket-qua` | Ba trò chơi nhỏ và kết quả | Gợi ý, điểm, giờ và điểm kết quả cao hơn hộp ở Chữ Lớn | Mỗi dòng co cho vừa một dòng, gợi ý theo bề rộng màn |
| `tho-moi` | Thỏ mới | Chữ "Mới!" ra khỏi nhãn nghiêng | Nhãn lớn hơn |
| `trang-moi` | Trăng mới | Phụ đề cao hơn hộp ở Chữ Lớn | Hộp đủ hai dòng |
| `huong-dan` | Hướng dẫn | Bảng thấp hơn hai dòng chữ ở Chữ Lớn | Bảng cao thêm 16 |

Sweep trên a4b36ac4: `../sweep-moi-tren-a4b36ac4.txt` (19 test, 0 đạt). Sweep giữa chừng, khi hồ sơ, thu nhập, bảng tên và hai gợi ý đã sửa: `../sweep-moi-giua-chung.txt`.

Mặt trăng mới chụp ở 0,3 giây, lúc màn tối đang kéo xuống, nên nửa dưới tối hơn. Ngày tháng trên khung ảnh xuống dòng "Moon 3" ở cả hai bên, đã ghi vào #290.
