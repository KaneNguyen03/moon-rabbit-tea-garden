# #169 trên PC, 25/12/2026

Chạy theo [HEAVY-RUN.md](../HEAVY-RUN.md) trên Windows 11 + WSL2, Unity 6000.6.10f1, qua `tools/unity-gate.sh`, mỗi lệnh dài chạy tách và chạy lần lượt.

## Lệnh và mã thoát

| Lệnh | Head | Thoát | Kết quả |
|---|---|---|---|
| `tools/ci/core-tests.sh` | `2ea753b9` | 0 | 1099/1099 |
| `tools/test.sh 'GardenDressingTests\|EarlyGardenLayoutScreenTests\|GardenLightScreenTests\|GardenScreenTests\|TextAndTouchSizeTests'` | `2ea753b9` | 1 | 21 lỗi CS0117: enum `DressingPiece` của Core trùng tên class `DressingPiece` của #275 trong `VuonTra.Game`; nhánh không biên dịch từ lần nhận main đầu |
| như trên | `98737128` (đổi enum thành `DressingKind`) | 0 | 550/550, 7933 s trong Unity |
| `tools/shot.sh early-garden $COMMON` (sau) | `98737128` | 0 | 31 khung |
| `tools/shot.sh $COMMON` không có `146-chieu` (trước, main `c05e4d9c`) | `c05e4d9c` | 0 | 9 khung |
| `tools/shot.sh early-garden` (sau, chụp lại) | `bbbaa738` | 0 | 21 khung |
| `tools/verify.sh --fast` | `bbbaa738` | 0 | GREEN: rules, areas, seed, compile ok; test 2485/2507 (bỏ Slow); save không đụng; 15:40–17:15 |
| `tools/test.sh 'EarlyGardenLayoutScreenTests\|GardenDressingTests\|LayoutModeTests\|GardenScreenTests'` (sau sửa của QA) | `06014233` | 1 | 308/311: cụm đèn chỉ xếp lại khi mở đất, nên không tránh trạm hay chỗ trang trí vừa dời |
| như trên | `b378a73d` | 1 | 310/311: lúc bố trí, biển cấp vẫn giữ độ lệch từ lần dựng |
| như trên | `c7f458d2` | 0 | 311/311, 1112 s trong Unity |
| `tools/shot.sh early-garden early-opening` (sau) | `c7f458d2` | 1 | 21 khung early-garden; early-opening lỗi null vì runner chưa Init |
| `tools/shot.sh early-opening` (sau) | `a20962ab` | 0 | 6 khung |
| `tools/shot.sh early-opening` (trước, main `c05e4d9c` + file preview chép tạm) | `c05e4d9c` | 0 | 6 khung |
| `tools/test.sh 'EarlyGardenLayoutScreenTests\|GardenDressingTests\|LayoutModeTests\|GardenScreenTests\|GardenLightScreenTests'` (sau luật chỗ trang trí) | `3490b6dd` | 0 | 351/351, 1189 s trong Unity |
| `tools/shot.sh early-garden early-opening` (sau khi nhận main `8ca25c54`) | `20bf357b` | 0 | 27 khung, 151 s trong Unity |
| `tools/test.sh MapViewScreenTests` | `adb4a24b` | 0 | 43/43, 229 s trong Unity |
| `tools/test.sh 'PhotoAsksTests\|WishScreenTests\|RestSpotsTests\|RainScreenTests\|ChatterTests\|PersonalityTests\|AccessibilityTests\|GardenScreenTests'` | `adb4a24b` | 0 | 461/461, 1616 s trong Unity |
| `tools/shot.sh teapot-speaks` (sau) | `c3333c6d` + preview hai lượt | 0 | 1 khung, Bông nói ở góc nhìn (0; 0,5) |
| `tools/shot.sh teapot-speaks` (trước, `d1512c5a` + file preview chép tạm) | `d1512c5a` | 0 | 1 khung, Bông im ở cả 25 góc nhìn |

## Ảnh

Trái là main `c05e4d9c`, phải là #266, cùng seed và giờ: `*-truoc-sau.png`. Chỉ có ảnh sau: `169-ngay-sau.png` (cấp 2, 4, 7 vi và cấp 7 en, 1080x1920), `169-dem-sau.png` (22:00, cấp 2, 4, 7 và cấp 6 ban ngày), `169-cao-sau.png` (1080x2340 cấp 2, 4, 7 và 1080x2400 cấp 7, cắt cho cùng cao), `146-ngay-chieu-dem-sau.png` (2.5D 12:00, 17:00, 22:00).

Sau khi nhận main `8ca25c54` (#294), head `20bf357b`: `169-gop-main-vi.jpg` (cấp 2–7 vi), `169-gop-main-mo.jpg` (mở vườn cấp 2, 4, 7, không khay và có khay), `169-gop-main-dem.jpg` (22:00 cấp 2, 4, 7), `169-gop-main-tall.jpg` (1080x2400 cấp 2, 4, 7). Mọi cụm đèn ở chỗ nhà như test mới; không cụm nào che trạm, thỏ, đế, biển hay khay hàng. Thẻ Trà lực nằm ở hàng trên cùng ở 1080x1920 và nằm sát trên thanh dưới ở 1080x2400, không còn nổi giữa vườn.

## Nhìn từng cặp

- #266 gây ra và đã sửa: thẻ "Vườn lên cấp N!" che bãi cỏ dưới và cụm đèn ở ảnh cấp 3–7, ảnh đêm và ảnh máy cao, vì `_shownGardenLevel` giữ qua `runner.Init` và preview chụp sau 0,6 s trong khi thẻ sống khoảng 1,75 s. `bbbaa738` cho preview chờ 2,8 s; ảnh chụp lại không còn thẻ.
- Đế, biển, cụm đèn và chip của #266 không che nhau. Cụm đèn dưới dời lên gần bồn hoa, không đè đế. Ở 1080x2340 và 2400, đèn đá dưới không còn bị thẻ Trà lực che như trên main.
- 2.5D ngày, chiều, đêm giống main (#266 không đổi 2.5D ngoài khung `146-chieu`).
- Main đã có: thẻ "Trà lực 100 / Tăng tốc!" nổi giữa màn ở 1080x1920 khi không tăng tốc, che tên trạm (`115-phut-15` trên main che tên Bông, ảnh cấp 2 ban ngày của #266 cũng vậy). Chip "◀ 1" che tên Khoai ở `11-garden-en` cả hai bên. Ở cấp 7 trạm trái ("răng") và trạm Lam bị cắt ở mép màn vì khung mở đầu canh ngang theo trạm 0 như main (`CenterOn(StationSpot(0))`); chip "1 ▶" báo còn trạm ngoài màn.
- Ảnh trước `115-phut-15` của main không giống game thật: preview của main nhìn vào `StationSpot(0) + (0, -120)` (`PreviewShot.FirstSession.cs` trên `c05e4d9c`), còn game của main mở ở `CenterOn(StationSpot(0))`. Vì vậy vườn trong ảnh trước nằm thấp hơn game thật 120 đơn vị vườn, và cặp `115-phut-15-*-truoc-sau.png` không so được vị trí dọc. QA nêu điều này khi đọc `6b3b11c7`. Để so công bằng, nhóm preview `early-opening` mở vườn như một ván mới (màn tiêu đề, bấm bắt đầu, camera trượt xuống) ở cấp 2, 4, 7, có và không có khay hàng; nó chạy được cả trên main, lệnh ở [HEAVY-RUN.md](../HEAVY-RUN.md) mục 3. Đã chụp ngày 26/12 (dòng `early-opening` trong bảng trên).
- Mở vườn như ván mới (`169-mo-cap-2/4/7-vi[-khay]-truoc-sau.png`, trái main, phải #266): thỏ ở ấm trà đứng trên đế 0,7. Trên main đế ấm trà còn cỡ 1,0 nên thỏ đứng gọn trong đế; chỉ #266 trước `442238fb` mới để thỏ trên mép trái đế đã thu nhỏ. Cụm đèn cách trạm, thỏ, biển và khay hàng ở cả ba cấp, có và không có khay. Thẻ Trà lực nổi giữa vườn là lỗi preview #294 sửa. Trạm dời xuống hàng dưới: test quét mọi ô ở cấp 2–7 và một lần thả trong chế độ bố trí đều qua; chưa có ảnh riêng.
- QA đọc `0c95169b` (chưa chạy Unity) thấy cụm đèn tránh chỗ trang trí hàng 3 dù chỉ chạm: đỉnh đèn và chân chỗ trang trí cùng ở -600, luật cũ đòi cách 29 nên cụm dời hoặc ẩn khi có món trang trí chưa đặt hay đặt ở chỗ mặc định. Sửa: với chỗ trang trí, cụm được đứng trước đường chân của nó nhưng không được nhô vào phần đứng trên chân (món đã đặt, dấu "+", ô chạm); với trạm, biển, ghế thỏ và cụm khác vẫn cách 29. Phần lấn dưới chân chỉ là vệt bóng và mép bầu dục của dấu "+" (tới -616) và ô chạm (tới -606), nằm sau cụm theo chiều sâu; hình cụm không nhận chạm nên chỗ trang trí vẫn bấm được. Đã biên dịch và chạy trong Unity ở `3490b6dd`: `tools/test.sh` năm lớp bố trí và đèn 351/351, ảnh `early-garden` và `early-opening` ở `20bf357b` thoát 0.
- QA đọc `d1512c5a`: `MapViewScreenTests.Across_The_Views_Whole_Range_...` ca `(0,Default)` và `(4,Default)` hỏng vì thỏ ấm trà không nói. Thỏ đứng ở x -56,5 trên đế 0,7 thay vì -72, theo QA đọc code (chưa chứng minh bằng một lần chạy), mọi chỗ thử của lời thoại dời theo 15,5 sang phải và chạm một biển. Sửa: lời thoại, bong bóng ảnh và bong bóng ước đo từ chỗ thỏ quen của trạm (x -72, như main), thỏ và cụm đèn không dời. Đã chạy ở `adb4a24b`: `MapViewScreenTests` 43/43 và các lớp lời thoại, ghế, ảnh, ước 461/461. Nhóm preview `teapot-speaks` dựng vườn của ca `(0,Default)` (lượt thứ hai của test dời gio-la sang ô (4,-3)), quét 25 góc nhìn và hỏi Bông một câu: chỗ duy nhất không chạm biển là cao 240 trên đầu, mép phải lời thoại ở 2638 với #266 mới và 2654 với `d1512c5a`, còn biển gio-la bắt đầu ở 2651,26. `169-tho-am-tra-noi-truoc-sau.jpg`: trái `d1512c5a` im, phải #266 nói. Ở góc nhìn này lời thoại nằm dưới chip "Tuần đầu" của HUD: `ChatRoom` chỉ chừa 160 trên cùng; chuyện này có từ main, không do #266.
