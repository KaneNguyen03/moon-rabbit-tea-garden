# Pha 0 lượt 2: sửa prompt, sinh lại theo B, cổng nét

Chủ dự án chọn B ngày 29/11: SDXL + LoRA + IP-Adapter, rồi Qwen thin trace, với phép thử nét bắt buộc. Lượt này làm ba việc:
- sửa chỗ làm mọi ảnh chọn ở lượt 1 hỏng gate (màu kem, thiếu bếp, men bóng, cây thấp);
- sinh lại ba vật bằng B, mỗi vật 6 seed (cây 10), giữ A để so;
- biến phép thử nét thành cổng có script: `docs/anh/asset-spec/cong-cu/do_net.py`, test `test_do_net.py` chạy trong CI.

## Bảng

| Vật | Bảng | Ảnh chọn | Cổng nét | visual-critic-gate |
|---|---|---|---|---|
| TRAM-01 trạm ấm trà | [`bang-pha0-luot2_tram-am-tra.png`](bang-pha0-luot2_tram-am-tra.png) | B 141003 | ĐẠT: 4,0 px, phủ 77 % | **APPROVED** |
| DEN-02 đèn đá | [`bang-pha0-luot2_den-da.png`](bang-pha0-luot2_den-da.png) | B 143001 | ĐẠT: 3,0 px, phủ 79 % | **REJECTED**: màu đá |
| CN-01 cây | [`bang-pha0-luot2_cay.png`](bang-pha0-luot2_cay.png) | B 142004 | KHÔNG ĐẠT: 2,0 px, viền sticker | **REJECTED**: nét |

Ảnh chọn ở `chon/`:
- ảnh B và ảnh A cùng seed (A của cây chỉ có trên PC vì nặng);
- `.txt` ghi prompt, seed và cài đặt;
- `.workflow_api.json` là workflow ComfyUI;
- `.do_net.json` là kết quả cổng.

Mọi ảnh thô, ảnh đầu vào Qwen, các lượt thử bị bỏ (`r2/_old/`) và log ở `D:\AI\poc-2026-11-28\13-pha0-ab\r2\`. Gate: `docs/anh/qa/pha0-ab/luot2/`.

## Đã sửa gì (đã đưa vào `docs/anh/asset-spec/`)

1. **IP-Adapter:** `style transfer precise` 0,5, chỉ áp từ 40 % số bước (`start_at` 0,4). Ảnh tham chiếu là thỏ B cắt nền trên xanh xám (`_chuan/style-ref.png`). Đã thử:

   | Cách | Kết quả |
   |---|---|
   | 0,55 từ đầu (như thỏ B) | mọi vật màu kem |
   | 0,30 | vẫn kem |
   | tham chiếu thỏ B tô xám (chỉ giữ nét) | mọi vật xám |
   | tham chiếu nền cỏ | mọi vật ngả xanh |
   | áp muộn (từ 40 % số bước) | chữ quyết màu và hình, IP-Adapter chỉ thêm nét vẽ |

2. **Thứ tự prompt:** nội dung đi trước `{STYLE}`. Ý chính có trọng số; màu vật liệu gọi bằng chữ (matte celadon teal glaze, grey stone, plum-brown trunk).
3. **Hết bóng:** thêm `matte unvarnished paint` vào `{STYLE}` và nhóm `(glossy, shiny, specular…:1.3)` vào `{NEG}`. Men ấm trà giờ mờ.
4. **TRAM-01 có bếp:** SDXL không đặt được ấm lên bếp. Chữ "stove" ra lò sắt có lửa; chữ "brazier" ra cái bát. Nên SDXL vẽ ấm một mình, rồi Qwen thêm bếp đá trong cùng lượt trace. Chữ "lilac" làm bếp tím đậm; "grey with a barely visible mauve cast" cho trung bình (165, 150, 149), ấm hơn mục tiêu `#A79FB0` (kênh xanh dương thấp hơn 27), tối hơn lông thỏ B 27 %.
5. **Cây cao 1344 px:** SDXL 896×1536, Qwen trace ở khung 1152×1984. Cây ra cao 1300–1700 px, thu về 1344 không phóng to. Không còn khối cầu đất. Tán xanh rêu, thân nâu.
6. **Câu trace:** câu của thỏ B thêm "Do not add any other lines inside the shapes, no cracks." Vân nứt giảm, chưa hết hẳn trên đá.

## Cổng nét

`python3 -I docs/anh/asset-spec/cong-cu/do_net.py ảnh.png --rabbits <cao theo thỏ>`, mã ra 0 là đạt. Cổng viết bằng Python thuần, không cần numpy hay Pillow, nên CI chạy được. Nó quét từng hàng và cột từ mép vào và đo nét ngoài như đã đo thỏ B (`_chuan/tho-b-448.png` = 3,0 px). Đạt khi đủ cả bốn điều kiện:
1. nét 2,5–4,5 px ở 448 px/thỏ;
2. phủ ít nhất 60 % viền;
3. dải sáng hay nét đôi sát nét ngoài trên tối đa 30 % viền (thỏ B 15 %);
4. ảnh đủ cao nguồn.

Điều kiện 3 có ở lượt này vì Qwen hay vẽ **viền sticker**: nét, dải trắng, nét. Ảnh lượt 1 và lượt 2 đều có, và phép đo cũ không bắt được.

Test (`test_do_net.py`, dưới 1 s) kiểm:
- khung nét 3 px đạt; không nét, nét 1 px, nét 7 px, nét nửa viền đều hỏng;
- dải sáng và nét đôi bị bắt;
- ảnh thấp hơn cỡ nguồn bị bắt;
- độ rộng được quy về 448 px/thỏ;
- đọc PNG đủ năm bộ lọc;
- thỏ B đạt ở 3,0 px;
- mã ra 0, 1, 2.

Thử nới giới hạn trên và tắt kiểm viền: test hỏng 4 ca, nghĩa là test bắt được lỗi thật.

## Kết quả

| Vật | Seed B qua cổng nét | Ghi chú |
|---|---|---|
| Trạm ấm trà | 1/6 (141003) | Các seed khác: dải sáng 39–44 % hoặc nét 2 px |
| Đèn đá | 3/6 (143001, 143002, 143004) | |
| Cây | 0/10 (khoảng 45 lần trace cả lượt) | |

## Vì sao đèn đá và cây chưa qua

**Đèn đá 143001:** nét và mép đạt; gate loại vì màu. Đá trung bình (124, 119, 108), tức xám ô liu ngả xanh. Art bible mục 14 cần lilac-grey `#A79FB0` / `#6E6680`. Có chữ "lilac" thì đá tím; bỏ đi thì đá xám xanh. Việc tiếp, chưa thử: một lượt Qwen đổi màu ("make the stone a light lilac-grey #A79FB0, keep everything else") rồi qua cổng lại.

**Cây:**
- Ở cỡ cần cho cây (cao ≥ 1344 px trong khung Qwen), nét Qwen không ổn định: 1–15 px theo seed SDXL, seed Qwen và cỡ khung. Trên khoảng một nửa số ảnh còn có dải sáng hồng đào bên trong nét.
- Ảnh gần nhất là 142001 ở khung 1984 (3,05 px, phủ 90 %, không viền), nhưng cao 1324 px, thiếu 20 px.
- Đã thử, không cứu được:
  - khung 1216×2112: nét 1–14 px;
  - hai seed Qwen khác: 1 px và 12–15 px;
  - cắt ảnh rồi đặt trên nền phẳng: viền sticker.
- Việc tiếp, chưa thử:
  - trace cây theo từng mảnh (tán, thân) ở 1 MP rồi ghép;
  - hoặc chấp nhận cây 2,8 thỏ (1254 px, art bible mục 15 cho 2,8–3,2), để khung 1984 cho seed như 142001 qua cổng.

## Chạy lại

Chạy từ `D:\AI\poc-2026-11-28\13-pha0-ab\` bằng Python của ComfyUI:
- `scripts/gen2.py a` vẽ phần SDXL;
- `scripts/gen2.py b` chạy Qwen trace;
- `scripts/process2.py` cắt và thu cỡ;
- `scripts/board2.py <đường dẫn do_net.py>` dựng bảng.

Script ở `../scripts/`. Prompt trong `gen2.py` là bản đã chép vào spec.
