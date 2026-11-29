# visual-critic-gate: #146 pha 1 vào cảnh 2.5D (29/11)

Người chấm: builder tự chấm theo `.claude/skills/visual-critic-gate` (đọc ảnh trực tiếp; task không cho helper agent). QA riêng chấm lại trên ảnh của mình.

Bằng chứng (`docs/anh/po-146/`, chụp bằng `tools/shot.sh --seed stands-25d` qua `tools/unity-gate.sh` ở `/mnt/d/Projects/mrtg-wt/issue-146`):
- `146-canh-bang-pha1.png`: bảng pha 1 (ghép bằng script) cạnh khung Unity đêm 22:00 và ngày 12:00, 1080×1920.
- `146-4x3.png`, `146-dem-4x3.png`, `146-ngay-4x3.png`: 1440×1920.
- `146-dem-day-du.png`: vườn đủ 16 trạm, có đèn lồng cột sáng và vũng đèn. Từ vòng QA 29/11, vườn 7 trạm (`146-dem.png`) cũng có một đèn sáng.
- `146-dem-gan.png`, `146-ngay-gan.png`: zoom gần trạm ấm trà.
- `146-dem-200.png` (trạm ấm trà, THO-11), `146-dem-200-tra-sua.png` (thỏ B ở quầy trà sữa), `146-dem-200-den.png` (đèn DEN-01 và vũng đèn): phóng 200 %, nearest.
- `146-dem-xam-25.png`: ảnh xám 25 %.
- `146-am-tra-vong.gif`, `146-gio-la-vong.gif`, `146-tra-sua-vong.gif` và `*-vong-khung.png`: vòng làm việc ba trạm mẫu, 12 fps.
- Số đo: `146-do.txt`, `146-do.json`.

```
VERDICT: APPROVED
1. pass - lối cong liền một dải, không hở ở chân trạm; ở trạm ấm trà chỉ có một ấm (hình tĩnh ẩn khi THO-11 chạy); đèn, giỏ, nấm không chồng lên thỏ.
2. pass - thỏ B đứng trên chân ở mọi khung của THO-10 và THO-12 (một chốt chân cho cả clip); clip THO-11 đứng đúng chân trạm; khung đầu và cuối của các vòng nối liền (1,000 s và 1,333 s, không lặp khung 0).
3. pass - cỏ đêm #4B8C74, ngày #8AA386 (đất nhận lớp màu ngày, vật đứng giữ nguyên màu); không có nét #000000; hình pha 1 và thỏ B cùng nét nâu mận. Ghi chú: quầy, quầy trà sữa, nồi hồng, cối và nấm là hình cũ nét tím dày hơn, chờ vẽ lại ở pha 2–3 (#163), không thuộc lần nhập này.
4. pass - ở 200 % không có viền trắng hay xám quanh đèn, ấm, thỏ; hình đứng cũ đã tràn màu mép 8 px trước khi bật mipmap.
5. pass - không có hơi, bụi, lá vẽ sẵn trong sprite; hơi ấm và lá chè là hạt Shuriken; than là lớp tự sáng riêng.
6. pass - thỏ 110,7–112,6 px ở 1080×1920 (công thức 109,0 px ở 35 m), trạm và đồ trong bảng tỉ lệ ±15 % (test); bóng tiếp xúc dưới thỏ, trạm, đèn và món; đế ấm trà rộng ra để thỏ của THO-11 đứng trên đế.
7. pass - HUD không đổi; ở zoom mặc định không có nhãn chữ đè nhau; nhãn cấp chỉ hiện ở zoom gần.
```

## Vòng 2 sau QA (29/11 tối): mưa, 16:10, đèn ở vườn đầu

Ảnh thêm, cùng lệnh `tools/shot.sh stands-25d`:
- `146-mua-dem.png`, `146-mua-ngay.png`, tấm ghép `146-mua.png`: mưa trên đảo 2.5D lúc 22:00 và 12:00 (`rain level 1.00` trong `146-do.txt`).
- `146-dem-16x10.png`, `146-ngay-16x10.png`, tấm ghép `146-16x10.png`: 1200×1920.
- `146-truoc-sau.png`, `146-truoc-gan.png`, `146-truoc-sau-gan.png`: trước (vườn 2D trên main) và sau, chụp lại từ nhánh này.
- `146-dem-200-den.png`: đèn ở vườn 7 trạm, 200 %.
- `preview_qa_sheet.png`: 16 hình pha 1 đã nhập (hình đứng, nằm đất, khung clip) trên ô cờ, cỏ `#3D8369`, `#2B2420`, và mép phóng 400 %.

Đã xoá 10 ảnh của PR nháp #263 (`146-sau*.png`, `146-vien-loc.png`, `146-4-nhip.png`, ba `*-4-nhip.gif`) và chụp lại `146-truoc-sau.png`, `146-truoc-gan.png`, `preview_qa_sheet.png`: chúng là cảnh rig Cream với cây chấm tròn cũ, không phải bản dựng này. Các thư mục `docs/anh/qa/146-vong7` … `146-vong10`, `vien-146-v5`, `bong-146`, `sua-146-asset` là lịch sử các vòng REJECTED của #263; ảnh `po-146` mà chúng nhắc tới không còn.

```
VERDICT: APPROVED
1. pass - mưa: vệt mưa phủ đều khung, không vệt nào dính vào hình đứng; lối, đế và đèn không hở, không chồng; ở 16:10 không vật nào bị cắt giữa chừng ngoài quầy ở mép phải (vườn kéo được).
2. pass - thỏ, trạm, đèn đứng đúng chỗ ở 1080, 1200 và 1440 px bề ngang; thỏ 110,7–112,6 px ở cả ba cỡ.
3. pass - mưa đêm: cỏ sẫm và xanh lam hơn, mưa ngày: cỏ xám xanh; vật đứng giữ màu (lớp mưa chỉ nhuộm đất, lối và đế); đèn chỉ sáng ban đêm. Hình cũ nét tím (#163) như vòng 1.
4. pass - bảng 16 hình: không viền trắng hay xám trên cỏ và nền tối; mép 400 % sạch, kể cả lớp than và lớp giấy sáng.
5. pass - mưa là lớp vệt của màn hình, không vẽ vào sprite.
6. pass - đèn ở vườn đầu đứng cạnh lối, cách mọi trạm ít nhất 1,8 m, không đứng trước nấm hay bồn hoa, có bóng và vũng sáng.
7. pass - HUD như cũ ở 16:10; không nhãn chữ ở zoom mặc định.
```

Ảnh xám 25 %: ô 7×7 sáng nhất (trung bình 246,5) ở (316, 1292) trên khung 1080×1920, là thỏ ở trạm.
