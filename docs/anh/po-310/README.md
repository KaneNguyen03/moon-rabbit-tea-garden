# #310 và #311: tấm "Mừng bạn quay lại" và dòng mô tả trạm

## #310
Trên bản web, chữ tải chậm: `GameRunner.Awake` tắt mình đi và chờ chữ. Khi được bật lại, `GameRunner.Start` tính thời gian vắng và báo ra trước khi `GardenScreen.Start` kịp nghe, nên cà rốt vẫn được trả mà không ai mở tấm. Log trên mã cũ: `GameRunner.Start … listeners 0 paid 62073`, rồi mới tới `GardenScreen.Start`.

Nay `GameRunner` giữ báo cáo cho tới khi màn hình lấy (`AwayWaiting`, `SeeAway`). Màn hình chỉ lấy sau khi màn tiêu đề đã tan. Không còn phụ thuộc thứ tự chạy script.

## #311
Mô tả dài hai dòng bị hàng ảnh món và hàng ×1/×10 đè lên. Nay thẻ cao thêm đúng phần mô tả cần.

| Ảnh | Nội dung |
|---|---|
| `311-truoc-sau-1920-vi.jpg`, `311-truoc-sau-2400-vi.jpg` | Giàn nho trăng, chữ thường. Trái: trước. Phải: sau |
| `311-truoc-sau-1920-en-chu-lon.jpg`, `311-truoc-sau-2400-en-chu-lon.jpg` | Moon Grape Trellis, chữ lớn. Trái: trước. Phải: sau |

Chụp lại: `tools/shot.sh return-310` và `tools/shot.sh card-311`.

Hai lỗi còn thấy trong ảnh, đã có trên `main`, không sửa ở đây: nút "Về tiệm trà" đè lên hàng dưới của thẻ trạm; ở chữ lớn, tấm "Mừng bạn quay lại" có hai dòng "Đêm qua" chạm nhau và nút "Nhận cà rốt" chạm nút "Nhận ×2".
