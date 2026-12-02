# visual-critic-gate: pha 0 lượt 3

Bằng chứng: `preview_qa_sheet_<vật>_B_<ảnh>.png` (ô cờ, cỏ `#3D8369`, tối `#2B2420`, mép 400 %). Cảnh cỡ thật cạnh thỏ B: `docs/anh/pha0/luot3/bang-pha0-luot3_<vật>.png`. Chấm theo `.claude/skills/visual-critic-gate/SKILL.md` ngày 29/11/2026, sau cổng `do_net.py`. Mục 7 (UI) không áp dụng. Mục 6: bóng là `shadow_elip` trong cảnh (art bible mục 10), có trên bảng.

## TRAM-01 `tram-am-tra_B_141003`

Như lượt 2 (`../luot2/README.md`): **APPROVED**. Cổng chạy lại trên ảnh của lượt trace chung: 3,0 px, phủ 78 %, dải sáng 21 %.

## DEN-02 `den-da_B_143001_recolour_75003`

```
VERDICT: REJECTED (chấm lại sau QA #267, kiểm vân nứt bằng mắt theo `quy-trinh.md` §3)
1. pass - mái, cột, đế khớp nhau
2. pass
3. fail - đá xám lạnh hơi tím (171,154,174), gần #A79FB0 (167,159,176), bóng ngả #6E6680; nét nâu mận 2,98 px @448, phủ 94 %, dải sáng 21 % (dưới 30 %); nhưng có vân nứt rõ: hai đường gấp khúc chạy ngang mái (bên trái và giữa), một đường chạy dọc mặt đế. Vân nứt không theo mép khối nào, nên theo §3 là lỗi; mục này fail
4. pass - không quầng, không điểm rời
5. pass - ô cửa tối, không vẽ sáng sẵn
6. pass - cao 360 = 0,8 thỏ; vũng sáng DEN-04 trên bảng
```

Lần chấm đầu (lượt 3) cho mục 3 pass dù thấy vân nứt; QA của PR #267 chỉ ra điều đó trái với `quy-trinh.md` §3. Cổng `do_net.py` không phân biệt vân nứt với nét trong, nên vân nứt giờ là bước kiểm bằng mắt bắt buộc ghi trong §3. Màu đá và nét của ảnh này vẫn đúng. DEN-02 cần vẽ lại (seed khác hoặc lượt trace khác) trước khi dùng; DEN-02 thuộc pha 2 theo `docs/ke-hoach-ui-art.md`, không chặn pha 1.

## CN-01 `cay_B_142109_xanh` (2,8 thỏ)

```
VERDICT: APPROVED
1. pass - tán, cành, thân liền; không còn khối cầu đất
2. pass
3. pass - tán (88,119,94) trong dải #6FBF8A → #2E5E49, thân gỗ ấm (108,91,79); nét 4,0 px @448, phủ 73 %, dải sáng 21 %
4. pass
5. pass - không lá rơi, không lấp lánh
6. pass - cao 1254 = 2,8 thỏ (art bible mục 15 cho 2,8–3,2)
```

Ghi chú cho người thiết kế: đoạn thân giữa hai cụm tán vẫn hơi xanh. Màu tán là màu đổi bằng script, mảng màu nước phẳng hơn ảnh gốc một chút.
