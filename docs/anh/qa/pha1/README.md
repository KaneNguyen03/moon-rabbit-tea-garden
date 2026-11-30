# visual-critic-gate: pha 1

Bằng chứng là các bảng ở `docs/anh/pha1/bang/`. Mỗi bảng có ảnh chọn trên ô cờ, cỏ `#3D8369` và nền tối `#2B2420`, mép phóng 400 %, và cỡ thật cạnh thỏ B. Clip có thêm tấm khung, khung ở cỡ game và GIF.

Chấm theo `.claude/skills/visual-critic-gate/SKILL.md` ngày 29/11/2026, sau cổng `docs/anh/asset-spec/cong-cu/do_net.py` với mọi ảnh có bước Qwen. Hai mục chung cho mọi hình:
- Mục 7 (UI) không áp dụng.
- Mục 6, bóng chạm đất: bóng là `shadow_elip` trong cảnh (art bible mục 10), có trên bảng cảnh; không vẽ trong hình.

## TRAM-01 (ba trạng thái)

```
VERDICT: APPROVED
1. pass - ấm ngồi trong miệng bếp; nắp mở tựa vào thân ấm và vành bếp, ở x2 đọc là đang tựa, không lơ lửng
2. pass - ba trạng thái cùng khung 340x452, bếp trùng điểm ảnh, pivot giữa đáy
3. pass - men celadon, bếp xám pha mauve, nét nâu mận 2,99 px @448, phủ 76-77 %, như ảnh pha 0 đã duyệt
4. pass - không quầng trên ô cờ và nền tối; mép 400 % sạch
5. pass - không hơi; ánh than chỉ trong miệng bếp (art bible mục 17)
6. pass - cao 1,0 thỏ
```

Ghi chú: than chưa tách thành lớp tự sáng riêng. Men có vệt sáng mềm như ảnh pha 0.

## DE-03 `pad_vong-da`

```
VERDICT: APPROVED
1. pass - đá ghép kín, rêu trong khe
2. pass - tròn 552 px trong 576, tâm giữa
3. pass - đá trung bình (147,140,148), gần #A79FB0; độ sáng 143 nằm giữa cỏ (107) và kem (245); nét mép nâu mận 2-3 px, đứt quãng
4. pass - mép mềm 4 px, không viền cỏ cũ
5. pass
6. pass - 1,6 thỏ; trạm TRAM-01 đứng giữa đế trên bảng
```

## DAT-01 `bg_grass`

Lượt 1: **REJECTED**, mục 2. Ghép 3×3 lộ một mảng sáng chéo lặp lại (spec: "không thấy lặp ở zoom xa"). Sửa: làm phẳng mảng lớn bằng script (high-pass sigma 90, quấn biên), rồi đưa trung bình về `#3D8369` lại.

Lượt 2:
```
VERDICT: APPROVED
1. pass - không thấy mối khi ghép 3x3
2. pass - nét cỏ đều, mảng lớn đã phẳng; còn vài nét tối nhỏ lặp nếu cố tìm
3. pass - trung bình đúng (61,131,105) = #3D8369; tương phản thấp
4. pass - ô lặp đặc, không alpha
5. pass - không hoa, đá, chấm sáng (0 điểm sáng hơn luma 170)
6. pass - 1024 px cho 3,4 m (300 px/m)
```

## DAT-02 `bg_vach-dao`

```
VERDICT: APPROVED
1. pass - nối trái-phải không thấy mối (chênh 0,58)
2. pass
3. pass - môi cỏ (59,112,101) gần #366F62, khe tối #2A2449, vách (92,67,80) giữa #60424A và #453448, đáy (49,49,81) về #212047; không nâu gạch
4. pass - dải đặc
5. pass
6. pass - 2048x256
```

Ghi chú: các lớp đất khá phẳng; một viên đá ở đáy trông như chảy.

## DAT-05, DAT-06 `loi_thang`, `loi_cong`

Lượt 1: **REJECTED**, mục 1. Hai đầu lối thẳng có dải alpha mờ 1–2 px, vì phép mở/đóng hình coi biên ảnh là trống, nên mỗi mối thấy một vạch. Sửa: tính alpha có quấn biên (lối lặp trái-phải).

Lượt 2:
```
VERDICT: APPROVED
1. pass - vòng 10 mảnh (thẳng, cong, xoay) trên DAT-01 không thấy mối
2. pass - mọi đầu cùng mặt cắt (chênh alpha hai đầu 0,48/255)
3. pass - đất (161,121,91) giữa #B98C66 và #8A6352; sỏi nhỏ; không giống thân cây
4. pass - mép cỏ mềm, không viền
5. pass
6. pass - lối rộng 172 px = 0,5 thỏ
```

## DEN-01 `decor_lantern` + `decor_lantern_sang`

Lượt 1: **REJECTED**, mục 3. Giấy có mảng hồng lớn (art bible mục 14; giấy cần `#FFF4E0` / `#F2D8A8`). Sửa: đổi màu giấy bằng script, giữ nét. Cổng chạy lại: 3,0 px, phủ 74 %, rim 28 %.

Lượt 2:
```
VERDICT: APPROVED
1. pass - cột cong, dây, đèn liền nhau
2. pass - lớp sáng cùng khung 204x672, giấy sáng nằm đúng trong nét giấy (ghép khớp)
3. pass - cột gỗ nâu mận, giấy kem ấm, nét nâu mận; lớp sáng tâm kem ra #FFC866
4. pass - không quầng ở lớp tắt; lớp sáng chỉ phủ giấy
5. pass - không tia sáng, không quầng ngoài giấy
6. pass - 1,5 thỏ, đèn ngang tầm đầu và tai thỏ B
```

Ghi chú: vài vân nứt mảnh trên cột và giấy, chỉ thấy ở ×2. Đáy đèn còn một đốm sáng nhỏ.

## CN-01 `decor_tree`

Ảnh pha 0, APPROVED ở `docs/anh/qa/pha0-ab/luot3/README.md`. Không đổi.

## CN-02 `decor_bush`

```
VERDICT: APPROVED
1. pass - một khối bụi liền, không thân
2. pass
3. pass - tán trong dải #6FBF8A -> #2E5E49; hoa hồng phấn và kem nhỏ; nét (89,55,47) cùng họ nâu mận với cây và đèn; 3,98 px @448, phủ 89 %
4. pass
5. pass - không lá rơi, không lấp lánh
6. pass - 0,8 thỏ
```

Ghi chú: nhiều hoa hơn "a few" của spec. Mép lá răng cưa đều, hơi đồ hoạ hơn cây.

## THO-10 `clip/THO-10_tho-b_tho`

```
VERDICT: APPROVED
1. pass
2. pass - chân cùng chỗ mọi khung; vòng lặp khép (khung đầu = khung cuối)
3. pass - như clip đã duyệt idle_14b_94003; nét nâu mận giữ
4. pass - mép 400 % sạch
5. pass
6. pass - 256 px mỗi thỏ (art bible mục 16, loại E)
```

## THO-11 `clip/THO-11_am-tra`

Lượt 1: **REJECTED**, mục 5. Khung 11 (khung thô 22) có vệt nước bắn xanh trắng trên chén, trông như hơi vẽ sẵn. Sửa:
- chọn khung thô 21 thay khung 22, và 25, 27, 29, 31 cho đoạn về;
- xoá mảnh alpha rời nhỏ hơn 1 % (giọt nước).

Lượt 2:
```
VERDICT: APPROVED
1. pass - tay thỏ chạm quai ấm; ấm luôn trên bếp
2. pass - bếp và chén không đổi chỗ; ấm vẽ lại nhẹ khi nghiêng (quai, nắp)
3. pass - lông thỏ lệch tối đa 5,6 mức; nét thỏ B giữ
4. pass - mép mềm 3,9-4,4 % mọi khung, không quầng
5. pass - không hơi, không giọt rời
6. pass - thỏ và trạm cùng tỉ lệ 256 px mỗi thỏ (khác 448 px mỗi thỏ của sprite trạm tĩnh)
```

Ghi chú: clip có cả trạm và chén trong khung. Cách ghép với sprite trạm tĩnh là việc của #132 và #146.

## DEN-02 `decor_den-da`

Không chấm ở pha 1. Ảnh pha 0 này **REJECTED** (vân nứt, manifest). Nó chỉ lấp chỗ trên bảng chung; #146 không nhập nó.

## Bảng chung `bang-pha1_lat-mau.png`

Bảng này cho chủ dự án duyệt toàn cảnh (`docs/ke-hoach-ui-art.md` §4: người thiết kế duyệt từng hình, chủ dự án duyệt khung toàn cảnh). Nó không thay cho ảnh chụp Unity của #146.
