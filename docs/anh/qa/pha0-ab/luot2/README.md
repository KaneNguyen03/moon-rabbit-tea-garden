# visual-critic-gate: pha 0 lượt 2 (B, sau sửa prompt)

Bằng chứng: `preview_qa_sheet_<vật>_B_<seed>.png` (nền ô cờ, cỏ `#3D8369`, tối `#2B2420`, mép phóng 400 % ở cỡ nguồn). Cảnh cỡ thật cạnh thỏ B nằm trên `docs/anh/pha0/luot2/bang-pha0-luot2_<vật>.png`. Chấm theo `.claude/skills/visual-critic-gate/SKILL.md` ngày 29/11/2026, sau khi ảnh qua (hoặc không qua) cổng `docs/anh/asset-spec/cong-cu/do_net.py`. Mục 7 (UI) không áp dụng. Mục 6: bóng chạm đất là `shadow_elip` trong cảnh (art bible mục 10), không vẽ trong hình; bảng có bóng đó.

## TRAM-01 `tram-am-tra_B_141003`

```
VERDICT: APPROVED
1. pass - ấm ngồi trong miệng bếp, không hở, không chồng sai
2. pass - một hình, không khung
3. pass - nét nâu mận mảnh 4,0 px @448, phủ 77 % (số đo ở ảnh của lượt trace cũ; ảnh đã commit, lượt trace chung, đo 3,0 px, phủ 78 %: `docs/anh/pha0/luot3/chon/tram-am-tra_B_141003.do_net.json`), không viền sticker; men celadon mờ, không bóng sứ; bếp đá xám pha mauve (165,150,149), ấm hơn #A79FB0 (kênh xanh dương thấp hơn 27); cả vật tối hơn lông thỏ B 34 %
4. pass - không quầng, không điểm rời trên ô cờ, cỏ và nền tối
5. pass - chỉ có than hồng trong miệng bếp (art bible mục 17 cho phép than tự sáng); không hơi, không khói
6. pass - cao 448 = 1,0 thỏ; đứng cạnh thỏ B ở 110 px đọc đúng cỡ
```

Ghi chú cho người thiết kế: quai ấm là quai xách bằng dây, không phải quai cầm bên. Than vẽ thành ngọn lửa nhỏ nhọn. Nếu muốn quai bên, chọn seed khác rồi sinh lại.

## DEN-02 `den-da_B_143001`

```
VERDICT: REJECTED
1. pass - mái, cột, đế khớp nhau
2. pass
3. fail - đá xám ô liu (124,119,108), không phải lilac-grey #A79FB0/#6E6680 (art bible mục 14); còn vài vân nứt trên mái và đế. Nét 3,0 px, phủ 79 %, không viền sticker: đạt
4. pass
5. pass - cửa tối, không vẽ sáng sẵn
6. pass - cao 360 = 0,8 thỏ; vũng sáng DEN-04 trên bảng
```

Vì sao chưa qua: prompt SDXL không ra được lilac-grey (`docs/anh/pha0/luot2/README.md`). Việc tiếp: một lượt Qwen đổi màu đá rồi qua cổng nét lại.

## CN-01 `cay_B_142004`

```
VERDICT: REJECTED
1. pass - tán, thân, rễ liền
2. pass
3. fail - nét ngoài 2,0 px @448 (dưới 2,5) và có dải hồng đào bên trong nét trên 99 % viền (viền sticker); cổng do_net.py không qua
4. pass
5. pass
6. pass - cao 1344 = 3,0 thỏ
```

Vì sao chưa qua: trên khoảng 45 lần trace cây, không ảnh nào vừa đủ cao 1344 px vừa có nét 2,5–4,5 px không viền. Chi tiết và hai hướng tiếp: `docs/anh/pha0/luot2/README.md`.
