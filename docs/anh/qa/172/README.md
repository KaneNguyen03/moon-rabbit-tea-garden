# #172 Việc tiếp theo: ảnh trước/sau

Mỗi tấm `<khung>-truoc-sau.png` ghép "trước" (trái, `origin/main` eb996320) và "sau" (phải, head a14155f6). Cả hai bên đều chạy cùng bản sửa công cụ chụp `PreviewShot.SayUntil` (c13f92a7): bên main áp cục bộ, không commit. Bên sau chạy `tools/shot.sh --seed`, rồi `git diff --exit-code Assets/Localization/Tables` ra exit 0.

Lệnh, cho cả hai bên:
`tools/shot.sh '222b-phone-*' '222b-w720-*' '222b-n2340-*' '222b-n2400-*' '169g-cap-1-*' '222d-*-vuon' '222d-*-huong-dan-*' 102-vien 102-vien-en 108-vien-ngay-3-7 108-vien-ngay-3-7-en`
Mỗi bên 80 khung. Bên sau: `shot: ok (80 frames, Unity ran 501s)`.

## Visual critic gate

Bảng kiểm: viên không che chữ hay chip HUD nào; không che khách đang chờ ở quầy, quầy tiệm, thẻ Trà lực hay thanh tab; chữ ≥ 32, không bị cắt, tối đa hai dòng; ẩn suốt hướng dẫn; màu và khung giống các viên sự kiện; vi/en, chữ thường/chữ to.

| Khung | Kết quả |
|---|---|
| 222b-phone-vi-tat-ca, 222b-w720-vi-tat-ca, 222b-n2400-en-large-tat-ca | Viên ở ô dưới "Tuần đầu", hai dòng, không che gì |
| 222b-phone-en-large-quay-lai, 222b-w720-en-large-quay-lai, 222b-n2340-vi-quay-lai, 222b-n2400-vi-quay-lai | Viên xuống dưới khách đang chờ và bong bóng ×3 (lượt chụp ở c13f92a7 che hai thứ này ở 2400 và 720; a14155f6 đã sửa) |
| 169g-cap-1-trong-1920, 169g-cap-1-khay-2400 | Quầy tiệm của khung mở đầu vẫn trống |
| 222d-vi-vuon | Thẻ Trà lực nằm dưới, viên ở cột phải, không chạm |
| 222d-en-large-huong-dan-2 | Hướng dẫn đang chạy: không có viên, đèn và thẻ hướng dẫn y như main |
| 102-vien, 108-vien-ngay-3-7-en | Viên Tuần đầu/Mừng về như main; viên mục tiêu nằm dưới |

"Nâng Ấm trà lên cấp 25 · 25/25" là việc Tuần đầu đã đủ nhưng chưa nhận quà. QA cuối @ bba7ff17 (C1) yêu cầu đổi chỗ này. Từ 22adf534 viên ghi "Việc Tuần đầu đã xong"/"First-week task done", ô số ghi "Nhận!"/"Claim!", thanh màu Lantern, và chạm vào thì mở Tuần đầu ở ngày của việc đó.

## Chụp lại sau C1 (head 22adf534)

Ba tấm `222b-phone-vi-tat-ca`, `102-vien`, `222b-n2400-en-large-tat-ca` được ghép lại. Bên trái là nửa "trước" giữ nguyên từ bba7ff17, bên phải là khung mới chụp trên 22adf534:
`tools/shot.sh --seed 222b-phone-vi-tat-ca 102-vien 222b-n2400-en-large-tat-ca` cho `shot: ok (3 frames, Unity ran 438s)`, sau đó `git diff --exit-code Assets/Localization/Tables` ra exit 0.

| Khung | Kết quả |
|---|---|
| 222b-phone-vi-tat-ca, 102-vien | "Việc Tuần đầu / đã xong", hai dòng, không còn chữ nào nằm một mình ở dòng cuối; "Nhận!" vừa hàng số; thanh Lantern |
| 222b-n2400-en-large-tat-ca | "First-week task done" một dòng, "Claim!", thanh Lantern; không che chip nào |

Bong bóng ×3 của khách nằm sát mép dưới viên "Mừng về" thì main cũng vậy, không do #172.

Kết quả: **APPROVED**.
