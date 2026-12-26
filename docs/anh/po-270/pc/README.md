# #270 trên PC, 26/12/2026

Chạy theo [HEAVY-RUN.md](../HEAVY-RUN.md) trên Windows 11 + WSL2, Unity 6000.6.10f1, qua `tools/unity-gate.sh`, từng lệnh một, tách khỏi lệnh gọi. Code của head là `72680f1c`; `9e5f91f9` sau nó chỉ đổi tài liệu và script đo.

## Lệnh và mã thoát

| Lệnh | Cây | Thoát | Kết quả |
|---|---|---|---|
| `tools/test.sh` 24 lớp ánh sáng, đèn, ngày đêm, cụm đèn, 2.5D và danh sách của QA (HEAVY-RUN §2) | `72680f1c` | 0 | 860/860, 2866 s trong Unity, chạy lúc 11:40–12:28 giờ thật (ban ngày) |
| `tools/shot.sh '270-den-*' 21-ban-ngay 21-hoang-hon 62-quang-ngay 146-ngay 146-chieu 146-dem 169-cap-4-vi 169-dem-cap-4-vi` (sau) | `72680f1c` | 0 | 17 khung, 149 s |
| `tools/shot.sh '270-den-*'` (giá trị cũ, `446c622c` đảo ngược) | `72680f1c` − retune | 0 | 9 khung, 245 s |
| `tools/shot.sh 21-ban-ngay 21-hoang-hon 62-quang-ngay 146-ngay 146-chieu 146-dem 169-cap-4-vi 169-dem-cap-4-vi` (main) | `8459d3ff` | 0 | 8 khung, 183 s |
| `tools/test.sh TextAndTouchSizeTests` | `72680f1c` | 0 | 262/262, 4685 s trong Unity |
| `tools/test.sh --changed` | — | chưa chạy | `verify --fast` trên head cuối phủ nó |

## Đo vũng sáng (luật ở HEAVY-RUN §4, ghi trước khi đọc số)

Chân hai cụm đèn ở (814, 1291) và (266, 1291). Hộp 3 và 4 bị bỏ khỏi số quyết định vì nấm đỏ và tím của mỗi cụm nằm trên đầu phải hộp ở mọi giờ; số quyết định dựa trên hộp 1 và 2. Vũng `#258` bị mép phải cắt, `#261` bị mép trái cắt, nên không vào phần vũng.

| So với 15:00 | Tiêu chí | `sau` | `truoc` (giá trị cũ) |
|---|---|---|---|
| 18:00, số quyết định (hộp 1, 2) | ≥ +25 % | **+28,1 %**, đạt | +15,8 % |
| 17:00, số quyết định (hộp 1, 2) | ≥ +12 % | **+16,6 %**, đạt | +6,0 % |
| 18:00 / 17:00, cả bốn hộp | | +24,0 % / +15,4 % | +13,7 % / +5,9 % |
| 18:00 / 17:00, một phần ba giữa vũng | | +27,7 % / +18,9 % | +16,2 % / +7,1 % |
| 18:00 / 17:00, nửa giữa vũng | | +20,5 % / +13,9 % | +11,7 % / +5,6 % |
| 18:00 / 17:00, cả vũng | | +7,8 % / +6,5 % | +3,8 % / +3,4 % |

Kết quả phụ thuộc vùng đo: số quyết định và một phần ba giữa đạt cả hai mốc; bốn hộp hụt mốc 18:00 0,9 điểm; nửa giữa đạt 17:00 nhưng hụt 18:00; cả vũng hụt cả hai, vì mép vũng mờ dần ra cỏ. Không chỉnh giá trị nào theo số này.

Các tiêu chí còn lại: mức đèn ban ngày 0,10 (`By_Day_Every_Lamp_Burns_Low_At_A_Tenth`, 6 ca) và mức 17:00 hơn 07:00 ít nhất 0,25 (`At_Five_In_The_Evening_The_Lamps_Burn_At_Least_A_Quarter_Brighter_Than_At_Seven_In_The_Morning`) qua trong lần chạy 860 test. Cỏ lúc 12:00, trung vị (480–620, 1120–1220): `#508264` trên `sau/62-quang-ngay` và `sau/270-den-1200`, lệch `#508164` 0,8 % ở kênh xanh lá.

## Ảnh

- `../2d-den-truoc.jpg`, `../2d-den-sau.jpg`: 12:00, 15:00, 17:00, 18:00, 19:00, 06:00; trên giá trị cũ, dưới giá trị mới, cùng vườn và chỗ nhìn.
- `../main-sau-2d.jpg`: từng cặp main rồi #271: `21-ban-ngay`, `21-hoang-hon`, `169-dem-cap-4-vi`.
- `../main-sau-25d.jpg`: 2.5D `146-ngay`, `146-chieu`, `146-dem`, main rồi #271: giống nhau, đúng vì đổi đèn chỉ ở 2D.
- `../cum-den-main-sau.jpg`: cụm đèn của #266, `169-cap-4-vi` và `169-dem-cap-4-vi`, main rồi #271. Hai khung này cho cùng một độ sáng ở cả hai bên (ô đo vũng cụm 125,0 trên main, 127,3 trên #271 ở cả hai khung), nên chúng không so được giờ; cụm đèn mờ ban ngày và sáng lúc chiều tối thấy ở các khung `270-den-*`, nơi vũng cụm (một phần ba giữa) sáng thêm 27,6 % và 28,0 % lúc 18:00 so với 15:00.
- `sau/`, `truoc/`: khung gốc `270-den-*` (PNG, để đo lại) và tệp `.pools.txt` của từng giờ; các khung khác là JPG.

## Nhìn bằng mắt

- Ban ngày (12:00, 15:00) đèn và vũng dịu hơn giá trị cũ; lúc 17:00 bắt đầu sáng, 18:00 và 19:00 sáng rõ; 06:00 còn sáng, 07:00 dịu lại.
- Cụm đèn đá của #266 theo cùng đường cong như đèn khác trong khung `270-den-*`.
- Ban đêm tên trạm, biển "Còn thiếu 120", "Xây · 1,40K" và chip đọc rõ.
- 2.5D không đổi.
