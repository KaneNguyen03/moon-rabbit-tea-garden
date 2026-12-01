# Pha 1: lát mẫu

Kế hoạch: `docs/ke-hoach-ui-art.md` §4 "Pha 1". Chủ dự án duyệt pha 0 và cho bắt đầu pha 1 ngày 29/11. Đường làm là cách B của pha 0:
- SDXL base 1.0 + LoRA màu nước `watercolor_v1_sdxl` 0,75 + IP-Adapter Plus `style transfer precise` 0,5 từ 40 % số bước (thỏ B làm ảnh phong cách);
- rồi Qwen-Image-Edit-2511 "thin trace" nâu mận;
- mọi ảnh Qwen qua cổng `docs/anh/asset-spec/cong-cu/do_net.py`, mọi ảnh chọn qua `visual-critic-gate`.

## Bảng

| Bảng | Nội dung |
|---|---|
| [`bang/bang-pha1_lat-mau.png`](bang/bang-pha1_lat-mau.png) | **Bảng chung:** mọi ảnh chọn cùng thỏ B trên đảo, cỡ thật (thỏ 110 px), ban ngày và ban đêm (lớp giấy sáng + vũng sáng), và ô phóng 200 % |
| [`bang/bang_TRAM-01_am-tra.png`](bang/bang_TRAM-01_am-tra.png) | TRAM-01, ba trạng thái |
| [`bang/bang_DE-03_de-da.png`](bang/bang_DE-03_de-da.png) | DE-03 đế vòng đá |
| [`bang/bang_DAT-01_co.png`](bang/bang_DAT-01_co.png) | DAT-01 ô cỏ, ghép 3×3 |
| [`bang/bang_DAT-02_vach.png`](bang/bang_DAT-02_vach.png) | DAT-02 vách đảo, kiểm mối lặp |
| [`bang/bang_DAT-05-06_loi.png`](bang/bang_DAT-05-06_loi.png) | DAT-05, DAT-06 lối đi, vòng 10 mảnh ghép thử |
| [`bang/bang_DEN-01_den-long.png`](bang/bang_DEN-01_den-long.png) | DEN-01 đèn lồng cột, lớp tắt và lớp giấy sáng |
| [`bang/bang_CN-01_cay.png`](bang/bang_CN-01_cay.png) | CN-01 cây (ảnh pha 0) |
| [`bang/bang_CN-02_bui.png`](bang/bang_CN-02_bui.png) | CN-02 bụi hoa |
| [`bang/bang_THO-10_tho-b_tho.png`](bang/bang_THO-10_tho-b_tho.png) | THO-10 thỏ B thở |
| [`bang/bang_THO-11_am-tra.png`](bang/bang_THO-11_am-tra.png) | THO-11 thỏ B làm việc ở trạm ấm trà |

Mỗi bảng hình đứng có:
- ảnh chọn trên ô cờ, cỏ `#3D8369`, nền tối `#2B2420`;
- mép phóng 400 %;
- cỡ thật cạnh thỏ B và bản ×2;
- các ảnh ứng viên.

Bảng chung dựng bằng script, với camera 2.5D xấp xỉ: nghiêng 40°, mặt đất co theo sin 40°, hình đứng 110/448. Đây không phải cảnh Unity của #146. Chụp trong `Stands25D` và bốn cỡ máy là việc của #146 sau PR này.

## 12 hình và 2 clip

Ảnh chọn ở `chon/`. Mỗi ảnh có:
- `.txt`: chuỗi bước, seed, và tệp nào ở `buoc/` giữ prompt đầy đủ;
- `.do_net.json`: kết quả cổng nét, với ảnh có bước Qwen.

`buoc/` giữ `.txt` (prompt, prompt âm, seed, cài đặt, thời gian) và `.workflow_api.json` của từng bước ComfyUI, cùng các khối màu dựng bằng script.

| # | Mã | Tệp | Cỡ | Cách làm | Cổng nét | Gate |
|---|---|---|---|---|---|---|
| 1 | TRAM-01 nắp đóng | `prop_am-tra.png` | 340×452 | ảnh pha 0 141003, đặt vào khung chung | 2,99 px, phủ 77 %, rim 21 % | APPROVED |
| 2 | TRAM-01 nắp mở | `prop_am-tra_mo.png` | 340×452 | Qwen sửa từ 141003, seed 76002 | 2,99 px, 76 %, 19 % | APPROVED |
| 3 | TRAM-01 đang ngâm | `prop_am-tra_ngam.png` | 340×452 | Qwen sửa từ 141003, seed 76003 | 2,99 px, 76 %, 22 % | APPROVED |
| 4 | DE-03 | `pad_vong-da.png` | 576×576 (tròn 552) | khối màu, SDXL img2img 155003, cắt theo mặt nạ | không có Qwen | APPROVED |
| 5 | DAT-01 | `bg_grass.png` | 1024×1024 | SDXL 153003, inpaint mối, làm phẳng mảng lớn | không có Qwen | APPROVED (lượt 2) |
| 6 | DAT-02 | `bg_vach-dao.png` | 2048×256 | khối màu theo art bible mục 8, SDXL img2img 154012, inpaint mối | không có Qwen | APPROVED |
| 7 | DAT-05 | `loi_thang.png` | 300×200 | khối màu, SDXL img2img 156002, inpaint mối | không có Qwen | APPROVED (lượt 2) |
| 8 | DAT-06 | `loi_cong.png` | 300×300 | ánh xạ cực từ DAT-05 | không có Qwen | APPROVED (lượt 2) |
| 9 | DEN-01 lớp tắt | `decor_lantern.png` | 204×672 | khối màu, SDXL img2img 151022, Qwen trace, giấy đổi màu bằng script | 3,0 px, 74 %, 28 % | APPROVED (lượt 2) |
| 10 | DEN-01 lớp sáng | `decor_lantern_sang.png` | 204×672 | Qwen 77002 trên ảnh trace, ghép khớp, tách giấy | ảnh Qwen 4,0 px, 70 %, 25 %; ảnh ghép 4,01 px, 71 %, 24 % | APPROVED |
| 11 | CN-01 | `decor_tree.png` | 836×1256 | ảnh pha 0 142109 | 4,0 px, 73 %, 21 % | APPROVED (pha 0) |
| 12 | CN-02 | `decor_bush.png` | 436×360 | Qwen sửa từ cây pha 0, seed 78005, tán đổi màu bằng script | 3,98 px, 89 %, 26 % | APPROVED |
| clip | THO-10 thở | `clip/THO-10_tho-b_tho/` | 12 khung 164×264, 12 fps, 1,0 s | clip Wan đã duyệt `idle_14b_94003`, thu về 256 px/thỏ | | APPROVED |
| clip | THO-11 ấm trà | `clip/THO-11_am-tra/` | 16 khung 416×312, 12 fps, 1,33 s | Wan 2.2 I2V 14B từ ảnh trạm, seed 98001 | | APPROVED (lượt 2) |

Ghi chú bảng:
- "rim" là phần viền có dải sáng hay nét đôi sát nét ngoài; cổng cho tối đa 30 %.
- DEN-02 đèn đá (`decor_den-da.png`, ảnh pha 0 143001) không thuộc danh sách pha 1. **Ảnh này REJECTED ở pha 0** (vân nứt; manifest). Nó chỉ lấp chỗ trong cảnh lát mẫu. **#146 không được nhập nó.** DEN-02 vẽ lại ở pha 2.
- Lời chấm từng hình: `docs/anh/qa/pha1/README.md`.

Mọi ảnh thô, ứng viên, lượt bỏ, log và GIF, WebP đủ cỡ nằm ở `D:\AI\poc-2026-11-28\14-pha1\` trên PC.

## Đã làm gì khác pha 0

1. **Khối màu trước, rồi img2img** cho DEN-01, DE-03, DAT-02, DAT-05:
   - DEN-01 txt2img cho 12/12 ảnh sai: đèn bão kim loại, quả cầu treo trên cành, không có cột cong.
   - DAT-02 txt2img cho 4/4 ảnh không có lớp đất.
   - Script vẽ khối màu đúng hình, rồi SDXL img2img vẽ lại thành màu nước (denoise 0,55–0,7). Đây là bước "mặt nạ trước" của loại B, dùng cả cho DEN-01 loại A.
2. **CN-02 bụi hoa sửa từ cây pha 0.** SDXL cho bụi ra sen đá, khối phẳng, hay cây. Qwen sửa từ cây 142109 đã trace ("turn this tree into one small low round flowering garden bush…"). Cách này giữ được vân lá và nét của cây đã duyệt: 2/6 seed qua cổng. Tán đổi màu bằng script như cây (bài học pha 0). Script giờ không đụng tới cánh hoa (sáng, ít bão hoà).
3. **Trạng thái trạm** là Qwen sửa nội dung trên ảnh trace 141003. Cả 8/8 ảnh qua cổng ở 2,99 px, vì nét ngoài giữ nguyên. Ba trạng thái được đặt vào một khung 340×452 với cùng tỉ lệ và cùng pivot (giữa đáy).
4. **Lớp giấy sáng DEN-01.** Lượt Qwen làm sáng giấy dịch giấy đi vài điểm ảnh và co lại (×1,02, ×1,04). Ghép thẳng thì ra nét đôi quanh giấy. Script ghép khớp khung giấy sáng vào khung giấy tắt, rồi chỉ lấy phần giấy co 3 px. Lớp ra là cộng màu, cùng khung với lớp tắt.
5. **Giấy đèn đổi màu bằng script.** Giấy SDXL có mảng hồng lớn (art bible mục 14: không mảng hồng lớn). Script đưa điểm giấy (không phải nét, không phải đáy đèn) về dải `#FFF4E0` → `#F2D8A8` theo độ sáng. Nét không đổi, cổng vẫn qua.
6. **Ô lặp.** Lệch nửa ô, SDXL inpaint một dải 192 px ngang mối, ghép qua mặt nạ mờ. Cỏ còn được làm phẳng mảng lớn (high-pass), vì ghép 3×3 lộ một mảng sáng lặp lại. Trung bình đưa đúng về `#3D8369`.
7. **Lối cong là ánh xạ cực của lối thẳng.** Lối thẳng lặp trái-phải, nên đầu lối cong có đúng mặt cắt của đầu lối thẳng. Vòng 10 mảnh trên bảng không thấy mối. Alpha tính có quấn biên. Lượt 1 tính không quấn, nên hai đầu lối thẳng có dải mờ 1–2 px và thấy vạch ở mỗi mối.
8. **THO-11 từ ảnh trạm.**
   - Khung đầu 832×640: thỏ B (400 px), trạm TRAM-01 cùng tỉ lệ thỏ, chén của clip rót đã duyệt.
   - Wan 2.2 I2V 14B + lightx2v 4 bước, khung đầu = khung cuối, 33 khung.
   - Cả 4 seed đều nghiêng ấm trên bếp và rót vào chén. 98002 có hơi bốc lên sau đó, bỏ. 98001 sạch nhất.
   - Khung thô 22 có vệt nước bắn trông như hơi. Bảng chọn khung bỏ khung đó (khung thô 0, 2 … 20, 21, 25 … 31). Giọt rời được xoá bằng lọc mảnh alpha nhỏ (dưới 1 %).

## Cỡ (art bible mục 15, 16)

Hình đứng 448 px mỗi thỏ. Hình nằm đất 300 px mỗi mét. Khung hoạt ảnh 256 px mỗi thỏ, nên thỏ 400 px của clip × 0,64. Cạnh bội số 4, tối đa 2048. Tấm sprite THO-11 là lưới 4×4, 1664×1248.

## Chưa làm, cần người thiết kế hay việc sau

- **#146:** đặt vào cảnh `Stands25D`, chụp 1080×1920 và bốn cỡ máy. PR này không nhập Unity và không đổi code.
- **TRAM-01:** than chưa tách thành lớp "tự sáng" riêng (`tram.md`, "Lớp" (2)). Men ấm còn vệt sáng mềm như ảnh pha 0 đã duyệt.
- **THO-11 có cả trạm và chén trong khung.** Khi thỏ làm việc, trạm tĩnh phải ẩn, hoặc clip thay sprite trạm. Đây là quyết định của #132 và #146. Ấm được vẽ lại nhẹ khi nghiêng (quai, nắp). Mỗi trạm sau cần một clip riêng như thế (pha 2, pha 5).
- **THO-11 có 16 khung (1,33 s), trong khi `tho.md` ghi 10–12.** Khung 416×312 có cả trạm, to hơn khung chỉ có thỏ mà ADR-0008 tính ngân sách. #146 bỏ bớt còn 12 khung, hoặc ghi ngoại lệ vào `tho.md` và đo ở #149.
- **THO-10:** spec ghi 8 khung 1,6 s. Clip đã duyệt có 12 khung ở 12 fps (1,0 s). Giữ clip đã duyệt.
- **CN-02:** nhiều hoa hơn "a few" của spec, và mép lá răng cưa đều, hơi "đồ hoạ" hơn cây. Cần người thiết kế xem ở cỡ thật.
- **DEN-01:** vài vân nứt mảnh trên cột và giấy (Qwen). Ở cỡ game không thấy, ở ×2 thấy.
- **DE-03:** nét mép do script vẽ (nâu mận 2–3 px, đứt quãng), không phải Qwen trace, để cả họ đế DE-01…04 có cùng nét mép. Ba đế còn lại là pha 2.
- **DAT-02:** vách khá phẳng, có một viên đá trông như chảy.
- **Bảng chung:** đây là ảnh ghép bằng script. Mối giữa hai mảnh lối dọc có vạch 1 px do làm tròn vị trí khi ghép; vòng ghép ở cỡ nguồn không có vạch.

## Chạy lại

Script ở `scripts/` (chép từ `D:\AI\poc-2026-11-28\14-pha1\scripts\`). Chạy bằng Python của ComfyUI (`D:\AI\ComfyUI_windows_portable\python_embeded\python.exe`), với ComfyUI ở `127.0.0.1:8188`:
- `pha1.py i2i den-long 0.7 <seed…>`: SDXL img2img trên khối màu của `blockout.py`;
- `pha1.py b den-long <seed…>`: Qwen trace;
- `pha1.py tram 76001 76002 76003 76004`: các trạng thái TRAM-01;
- `pha1.py bush-tree <seed…>`: bụi từ cây;
- `pha1.py lit 151022 <seed…>`: giấy sáng;
- `finish.py <thỏ> <ảnh…>`: cắt, gỡ màu nền ở mép, tràn màu mép, thu về cỡ nguồn;
- `layers.py 151022 77002 672`: tách lớp giấy sáng;
- `recolour_paper.py`, `recolour_script.py`: đổi màu giấy đèn, tán bụi;
- `ground.py gen <co|vach|de-da|loi>`: sinh hình mặt đất;
- `ground.py seam <khoá> <seed> <x|xy>`: inpaint mối;
- `post_ground.py 153003 154012 156002 155003`: thu cỡ, màu, mặt nạ, lối cong;
- `states.py`: khung chung TRAM-01;
- `wan/startframe.py`, `wan/wan.py 14b tram <seed> w=832 h=640`, `wan/post.py … full <khung>`, `wan/export.py`: clip;
- `boards.py`: mọi bảng.

Thời gian GPU (RTX 4070):
- SDXL 9–17 s mỗi ảnh;
- Qwen 16–28 s mỗi ảnh;
- Wan 14B 832×640×33 khung 67–78 s mỗi clip.

Cả pha dùng GPU khoảng 25 phút.
