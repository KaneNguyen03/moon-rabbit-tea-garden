# Thẻ trà lực trên máy dài hơn 16:9

Mỗi ảnh: trái là `main` (f5a01829), phải là nhánh #222, cùng khung `dock-222` (`tools/shot.sh dock-222`) ở 1080x2400. `vi-*` là tiếng Việt chữ thường, `en-large-*` là tiếng Anh Chữ Lớn.

| Ảnh | Cảnh |
|---|---|
| `vuon` | Vườn, đủ chip (Trăng 12, cà rốt vàng, lọ trăng, lá, vé trăng, hội chợ ×2, khách, Mừng về), khay có món |
| `bang-qua` | Băng quà đang hiện |
| `tab0` | Tấm Trạm mở |
| `the-tram` | Thẻ trạm mở |
| `huong-dan-0`, `-2`, `-4` | Hướng dẫn các bước 1, 3, 5 |
| `sap-xep` | Chế độ sắp xếp |

Ở canvas hẹp hơn hàng trên (966 và 978 đơn vị) và cao ít nhất 16:9, thẻ đứng ngay trên thanh tab, hoặc trên khay khi khay hiện, cách 21. Thẻ ẩn khi một tấm hay thẻ trạm mở. Ở 1080x1920 trở lên thẻ vẫn ở hàng trên. Test: `TextAndTouchSizeTests.On_A_Tall_Phone_The_Tea_Power_Card_Stands_Above_The_Tab_Bar_Clear_Of_Everything` (720x1600, 1080x2340, 1080x2400, vi/en, thường/Chữ Lớn, đủ chip, có và không có khay, băng quà, sáu bước hướng dẫn, bốn tấm, thẻ trạm, sắp xếp, vùng an toàn dưới 48).
