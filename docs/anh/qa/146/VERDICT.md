# visual-critic-gate: #146 pha 1 vào cảnh 2.5D (29/11)

Người chấm: builder tự chấm theo `.claude/skills/visual-critic-gate` (đọc ảnh trực tiếp; task không cho helper agent). QA riêng chấm lại trên ảnh của mình.

Bằng chứng (`docs/anh/po-146/`, chụp bằng `tools/shot.sh --seed stands-25d` qua `tools/unity-gate.sh` ở `/mnt/d/Projects/mrtg-wt/issue-146`):
- `146-canh-bang-pha1.png`: bảng pha 1 (ghép bằng script) cạnh khung Unity đêm 22:00 và ngày 12:00, 1080×1920.
- `146-4x3.png`, `146-dem-4x3.png`, `146-ngay-4x3.png`: 1440×1920.
- `146-dem-day-du.png`: vườn đủ 16 trạm, có đèn lồng cột sáng và vũng đèn.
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

Ảnh xám 25 %: ô 7×7 sáng nhất (trung bình 246,5) ở (316, 1292) trên khung 1080×1920, là thỏ ở trạm.
