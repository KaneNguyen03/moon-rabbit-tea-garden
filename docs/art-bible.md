# Art bible — Vườn Trà Thỏ Trăng

Mục 1–7 là luật chung (cập nhật 28/11 cho thỏ B ở mục 1, 2, 7). Mục 8–12 đến từ PR #171 (backup `MoonRabbitTeaGarden-sua146`, quyết định design 27/11). Mục 13–22 là chuẩn 2.5D theo **thỏ B**, viết lại từ mục 13–19 của PR #171; chỗ khác nhau ghi ở cuối tệp. Kế hoạch dùng các mục này: `docs/ke-hoach-ui-art.md`; spec từng hình: `docs/anh/asset-spec/`. Chỗ lệch ADR-0005/0006/0007 và luật 2 của `CLAUDE.md`: [ADR-0008](architecture/adr-0008-hinh-2-5d-theo-tho-b.md) (Accepted 29/11).

> **Q1 đã chốt (29/11):** nét của hình thế giới và đồ là nâu mận `#7E3F3C` (mục 1, 2, 9, 13, 22); mực tím `#3A2A4D` giữ cho chữ, khung UI, bóng. Mọi gate (`visual-critic-gate`, skill `cozy-watercolor-art`, `docs/kiem-dinh-do-hoa.md`) chấm hình 2.5D mới theo nâu mận; hình 2D cũ đang phát hành giữ nét mực tím của nó. Mục 11: hình 2.5D mới nhập có mipmap + Trilinear (ADR-0008 mục 5, Accepted 29/11); A/B ở pha 0 chỉ quay về Bilinear không mipmap nếu ảnh xấu hơn.

1. **Phong cách** (nét: Q1, chốt 29/11)**:** Sách tranh màu nước đêm trăng: hình tròn mũm mĩm như bánh mochi, nét mảnh nâu mận ấm hơi đứt quãng, mảng màu loang mềm trên giấy có vân. Giao diện là những tấm thẻ giấy kem có "gờ" dày như nút kẹo, chữ mực tím.
2. **Bảng màu** (mọi màu trong game lấy từ `Palette.cs`):
   - `#1B1E45` trời đêm — nền trời, lớp phủ tối
   - `#3D8369` cỏ — mặt đất khu vườn
   - `#FFF4E0` giấy kem — thẻ giao diện, lông thỏ
   - `#3A2A4D` mực tím — chữ, khung UI, bóng đổ
   - `#7E3F3C` mực ấm (nâu mận, đo từ thỏ B) — nét vẽ của mọi hình thế giới và đồ sưu tầm. Chủ dự án chốt 29/11 (Q1 của `docs/ke-hoach-ui-art.md`)
   - `#F6A5B8` má hồng — điểm nhấn phụ, tai thỏ
   - `#6FBF8A` rêu — tiến độ, điều tích cực
   - `#FFC866` ánh đèn lồng — quầng sáng, tiêu đề
   - **Nhấn:** `#FF9B4A` cà rốt — tiền tệ, nút bấm, mọi thứ "bấm được"
3. **Ánh sáng:** Trăng và đèn lồng giấy: những vũng sáng hổ phách ấm trên nền đêm xanh lam mát.
4. **Độ trong của cảnh:** Ảnh phải sắc, không mờ đục. Không chồng quá 2 lớp phủ toàn màn hình (vignette, vân giấy). Lớp phủ nào trong suốt hẳn thì tắt đi. Không dùng alpha để vẽ vật đặc (đá, lối đi, đạo cụ khoá): dùng màu đặc pha sẵn.
5. **Vùng chưa mở: không có sương.** Chủ dự án bỏ sương ngày 25/11 vì nhìn đau mắt. Đất chưa mở chỉ là cỏ chìm trong bóng đêm: một lớp tối đều, mềm, màu `#1B1E45` pha 1/4 `#3D8369`, mép mềm, không vân mây, không mảng sáng, không viền. Không dùng trắng, kem hay xám sáng cho vùng khoá.
6. **Vân giấy:** chỉ làm tối (mực tím), độ đậm 6–8%. uGUI không có chế độ Multiply, nên vân màu kem sẽ phủ một lớp sữa lên cả cảnh.
7. **Điểm nhấn:** màu kem sáng nhất dành cho thỏ, đèn lồng và thẻ giao diện. Thỏ đang làm việc là điểm sáng nhất của cảnh (ảnh xám thu 25 %). Nhãn trong vườn nhỏ, ít, không cạnh tranh với thỏ. Hướng thẩm mỹ đầy đủ: `docs/nghien-cuu-thiet-ke-do-hoa.md` mục 4.
8. **Đảo 2.5D** (quyết định design 27/11; gate chấm theo đúng các màu này, không theo Night mặc định):
   - Đất đã mở: cỏ `#3D8369` với ô cỏ (spec DAT-01).
   - Vành đất khoá ngay quanh đất đã mở: `#31605C` (cỏ pha 35% Night), rộng khoảng 1,5 m ở hai bên và 2,5 m ở phía sau để vẫn đọc được khi nhìn xiên. Vành chỉ nằm trên mặt đảo, không vượt qua mép đảo: phía trước mép trước là vách đất rồi mặt dưới đảo `#212047` kéo tới đáy màn hình.
   - Đất khoá ngoài vành: `#23374E`, đúng màu "Night pha 1/4 cỏ" ở mục 5. Màu đo trên màn hình được phép lệch tới khoảng `#2A3C52` do ánh trăng; nếu sáng hơn thì sửa ánh sáng, không đổi màu này.
   - Mép đảo nhuộm về Night như mọi bóng: môi cỏ `#366F62`, vách đất phía sáng `#60424A`, vách đất phía tối `#453448`, khe tối dưới môi cỏ `#2A2449`, mặt dưới đảo `#212047`. Không dùng nâu gạch.
   - Hình đảo: góc bo bán kính ≥ 4 m, mép trước lượn nhẹ ±0,4 m; camera không cuộn quá mép trước.
9. **Độ dày nét** (thay mục 9 của #171; màu chốt ở Q1 29/11; cách vẽ nét chốt ở A/B nét pha 0, 29/11: nét do bước Qwen thin trace vẽ, đo bằng `docs/anh/asset-spec/cong-cu/do_net.py`): nét theo thỏ B, mảnh. Ở mật độ nguồn 448 px mỗi chiều cao thỏ (mục 16): viền ngoài **2,5–4,5 px** (tối đa 1,5 lần nét thỏ B, đo được 3,0 px; cổng `docs/anh/asset-spec/cong-cu/do_net.py`, mục 21), nét trong 1,5–2,5 px. Trên màn 1080×1920 ở zoom mặc định nét ngoài khoảng 1–1,5 px; hình đọc được nhờ tương phản mảng màu với nền, không nhờ viền dày. Nét có thay đổi độ dày, hơi đứt quãng; màu là mực ấm `#7E3F3C` (mục 2), không đen, không mực tím đặc, không viền trắng kiểu sticker. Tay, chân, dụng cụ trước thân là nét trong.
10. **Bóng tiếp xúc:** elip `shadow_elip` (mực, tâm 60%, mép mềm), vẽ bằng alpha blend chứ không alpha clip, tint trắng, rộng 1,3 lần bề ngang thân hoặc đế.
   - Điểm neo là tâm đế đứng của vật: với thỏ là điểm giữa hai chân; với hình vẽ 3/4 là giữa vùng chân hoặc đế vẽ, tức lùi sau pixel đục thấp nhất khoảng nửa bề sâu đế.
   - Từ điểm neo, đẩy tâm elip về phía camera sao cho khoảng 35% bề sâu elip ló ra trước pixel đáy. Vật không bao giờ lơ lửng trên bóng của nó.
   - Mọi vật đứng trên cỏ hoặc trên đế đều có bóng. Trên đế tối, bóng không tối hơn đế pha 50% mực.
11. **Lọc ảnh** (thay mục 11 của #171 và ADR-0007 mục 11 theo ADR-0008 mục 5, Accepted 29/11; A/B ở pha 0 kiểm lại): hình đứng và UI **bật mipmap, Trilinear**, sau khi tràn màu mép 8 px vào vùng trong suốt. Lý do: ở zoom mặc định hình 448 px hiện khoảng 110 px (thu khoảng 4 lần, ADR-0007 mục 2) và nét thỏ B dưới 1 px trên màn, nên không mipmap sẽ chập chờn khi kéo camera; bản web thu UI thêm 0,4–0,56 lần (#200). Viền răng cưa tối mà A/B 27/11 thấy ở Trilinear đến từ màu nền chưa tràn ra mép. Pha 0 chụp lại ba cách (`docs/anh/asset-spec/quy-trinh.md` §5) và sửa mục này theo ảnh.
12. **Hình cũ chờ thay (#131):** giữ như #171 cho tới khi hình mới vào game: nồi hồng đặt scale theo chiều cao, cao khoảng 1,0 thỏ; tấm lưng xám sáng của tiệm và cục trắng trên cối tint dữ liệu 0,8.
13. **Một phong cách cho mọi hình 2.5D: thỏ B là chuẩn** (28/11; thay thỏ Kem của #171). Ảnh chuẩn: `docs/anh/asset-spec/_chuan/tho-b.png`; chủ dự án chọn nó trên bảng `_chuan/bang-so-sanh-tho.png` (cột "Mới B: mochi màu nước").
   - Màu nước ướt-trên-ướt pha gouache kiểu sách thiếu nhi: khối tròn mũm mĩm như mochi, 2–3 bậc sáng tối mềm, mép màu loang nhẹ, vân giấy thấy rõ trong hình.
   - Nét mảnh nâu mận (mục 9), hơi đứt quãng.
   - Mắt thỏ đen có hai chấm sáng trắng; má hồng loang; tai trong hồng.
   - Góc nhìn 3/4 từ trên khoảng 35° cho hình đứng; thẳng từ trên cho hình nằm đất (mục 18).
   - Không dùng: vector phẳng tô đều, viền dày đều kiểu sticker hay viền trắng cắt dán (kết quả của bước "làm sạch" Qwen cũ, cột "v6 trong Unity" của bảng so sánh), highlight trắng bóng như nhựa, gradient sticker, viền đen, bóng vẽ dưới chân, hơi, khói, lấp lánh, lá rơi vẽ sẵn (Shuriken), chữ.
   - Nét của thỏ B do Qwen vẽ thêm sau SDXL (`_chuan/tho-b-sach.workflow_api.json`), không phải SDXL tự ra. A/B nét ở pha 0: SDXL một mình không cho nét (0/12 ảnh qua phép thử). **Chủ dự án chọn SDXL + "Qwen thin trace" ngày 29/11**, kèm cổng nét bắt buộc (mục 21). Bảng: `docs/anh/pha0/`.
   - Một hình đạt khi đặt cạnh thỏ B ở cỡ thật trên cỏ không ai đoán là hai người vẽ.
14. **Màu vật liệu 2.5D.** Mọi màu lấy từ mục 2 hoặc pha từ chúng; cặp sáng/tối (giữ từ #171, thêm rơm và đồng):
   | Vật liệu | Sáng | Tối | Ghi chú |
   |---|---|---|---|
   | Gỗ | `#A8714F` | `#6E4A44` | tối pha về mực, không nâu đỏ |
   | Đá | `#A79FB0` | `#6E6680` | xám ngả tím |
   | Đất, lối đi | `#B98C66` | `#8A6352` | tối hơn kem rõ rệt |
   | Tán lá | `#6FBF8A` | `#2E5E49` | thân `#3D8369` |
   | Gốm men | `#4FA79A` | `#2F6E6C` | như ấm trà |
   | Giấy đèn, lông thỏ | `#FFF4E0` | `#F2D8A8` | sáng nhất cảnh |
   | Nước | `#2F4A6E` | `#1E2C52` | ánh trăng phản chiếu `#FFF4E0` |
   | Rơm, đồng | `#C9A26E` | `#C9A25A` | pha đèn lồng với gỗ |
   - Độ sáng: chỉ thỏ, giấy đèn và thẻ giao diện được tới kem. Trạm, đồ, đá, đế có độ sáng trung bình thấp hơn lông thỏ B ít nhất 15 % (ảnh xám).
   - Cà rốt và má hồng chỉ là điểm nhỏ. Không mảng lớn bão hoà.
   - Không vẽ tối hình cho "ra đêm": hình vẽ ở ánh sáng trung tính hơi ấm, cảnh làm ra đêm.
15. **Bảng tỉ lệ 2.5D** (thỏ = 1 = 1,15 m = `rabbitMetres`; chiều cao từ chân tới đỉnh, gồm tai):
   | Vật | Cao (thỏ) | Ghi chú |
   |---|---|---|
   | Thỏ | 1,0 | khoảng 110 px trên màn 1080×1920 ở zoom mặc định (ADR-0007 mục 2: 1,15 m ở 35 m, co `cos 40°`; test `Garden25DStandTests`, hiện chỉ có trên nhánh `backup/agent-146-wip`); đề xuất 150–170 px (Q2, ADR-0008 mục 3) |
   | Trạm nhỏ | 0,7–1,3 | bảng `tram.md` |
   | Đồ cầm tay, giỏ, khay | 0,3–0,5 | |
   | Quầy, tiệm | 1,8–2,0 | đỉnh mái |
   | Đèn lồng cột | 1,5 | đèn ngang tầm tai thỏ |
   | Đèn đá | 0,8 | |
   | Bụi | 0,7–0,9 | |
   | Nấm, đá nhỏ | 0,25–0,4 | |
   | Cây | 2,8–3,2 | cây mẫu CN-01 dùng 2,8 (1256 px nguồn: 2,8 × 448 = 1254, làm tròn lên bội số 4) vì trace Qwen cả cây ở 1344 px cho nét không ổn định (pha 0 lượt 3, `docs/anh/asset-spec/canh-nen.md`); 1344 px chờ cách trace từng mảnh |
   | Đế trạm (nằm đất) | rộng 1,6 | mọi đế cùng cỡ ± 10 % (#169) |
   | Chiếu xếp thỏ (nằm đất) | rộng 0,8 | |
   | Lối đi (nằm đất) | rộng 0,5 | |
   | Ao (nằm đất) | 2,5 × 1,6 | |
   - Gate đo bằng bounds trong cảnh, sai số ± 15 % (#146).
   - Thỏ to hơn trên màn đạt bằng giảm khoảng cách camera mặc định, tức **sửa ADR-0006** (Decision 3, ADR-0008 mục 3), không bằng đổi `rabbitMetres`, để bảng này và lưới ô 1 m giữ nguyên.
16. **Độ phân giải.** Cùng mật độ điểm ảnh cho mọi hình đứng:
   - Hình đứng: **448 px nguồn mỗi một thỏ chiều cao** (giữ từ #171). Ở 110 px trên màn, hình thu khoảng 4 lần; ở 170 px khoảng 2,6 lần. Thỏ B 941 px thu về 448. Cao nguồn = chiều cao theo thỏ × 448, làm tròn lên bội số 4.
   - Hình nằm đất: 300 px mỗi mét.
   - UI: vẽ ở 2× đơn vị canvas, `Pixels Per Unit` 200.
   - Ngoại lệ: khung hoạt ảnh của thỏ (loại E) là **256 px mỗi chiều cao thỏ**, vì 200 khung ở 448 px quá nặng cho máy yếu (ADR-0008, Performance). 256 vẫn trên cỡ hiện 150–170 px nên không phóng to. Hình thỏ đứng yên và chân dung giữ 448.
   - Không bao giờ phóng to một hình nhỏ hơn cỡ trên: sinh lại. Thu nhỏ bằng Lanczos thì được.
   - Nhập: bảng `docs/anh/asset-spec/quy-trinh.md` §5 (PPU 390 cho hình đứng, 300 cho hình nằm đất; pivot chân cho hình đứng; cạnh bội số 4, tối đa 2048; ASTC 4×4 cho thỏ và UI, 6×6 cho phần còn lại).
17. **Ánh sáng vẽ trong hình và ánh sáng cảnh** (giữ từ #171):
   - Trăng trên-trái: mảng sáng trên-trái, mảng tối dưới-phải, một hướng cho mọi hình.
   - Không vẽ bóng đổ dưới chân (mục 10).
   - Chỉ giấy đèn và than bếp được vẽ "tự sáng", ở lớp riêng; đèn đá phát ánh `#FFC866`, không xanh lá.
   - Đèn lồng hắt vũng sáng xuống cỏ: hình nằm đất cộng màu, tâm `#FFF4E0` ra `#FFC866`, alpha tâm ≤ 45 %, bán kính 1,5 thỏ (#147). Mọi đèn có vũng, kể cả đèn đá viền rừng (#187).
   - Bóng và mặt tối nhuộm về Night, không đen. Vignette ≤ 0,22 màu Night: đúng số đã qua gate ở PR #185 (`SceneOverlays.VignetteStrength = 0.22`); 2.5D dùng chung (#148).
18. **Hình nằm đất** (đế, lối đi, ao, vũng sáng, mặt đảo) vẽ thẳng từ trên xuống; camera tự làm phối cảnh. Đế: một họ, cùng đường kính, cùng độ sáng trung bình ± 8 %. Lối đi: mảnh thẳng, cong, ngã ba, đầu cụt, dựng từ mặt nạ để nối khớp. Mặt đảo: ô cỏ lặp, ít chấm sáng (#168).
19. **Quy trình và gate cho mỗi hình mới:** prompt, seed và workflow nằm cạnh hình; prompt người thiết kế sửa nằm ở `docs/anh/asset-spec/`. Gate: bảng duyệt (`quy-trinh.md` §4), một khung cảnh 2.5D cỡ thật cạnh thỏ B, `visual-critic-gate` `APPROVED`; nguồn ghi trong `design/assets/asset-manifest.md`.
20. **Hoạt ảnh** (mới; sửa ADR-0005 "thỏ chỉ là PSB + Animator" qua ADR-0008 mục 1, chờ duyệt): không cắt mảnh rig từ thỏ vẽ (chủ dự án: "Vẽ kiểu đó là chết"). Thỏ và đồ động đi đường image-to-video (Wan 2.2, khung đầu = khung cuối cho vòng lặp) rồi cắt thành khung sprite 8–12 khung mỗi động tác, 8–10 fps. Trong Unity mỗi động tác là một `.anim` đổi sprite trong Animator; không di chuyển tay chân bằng C#. Hơi, lá, sao là hạt Shuriken. Chi tiết: `quy-trinh.md` loại E, `tho.md`.
21. **Sinh và làm sạch** (mới): sinh trên màu nền mà hình sẽ đứng (`#2E5E49` cho đồ thế giới, `#8C96A8` cho thỏ, đồ màu kem và mọi hình UI; khung UI cắt theo mặt nạ bo góc, không BiRefNet, vì cắt kem khỏi nền kem là chỗ hỏng). Cắt nền bằng BiRefNet, gỡ màu nền ở mép theo alpha, tràn màu mép. Qwen-Image-Edit sửa nội dung (trạng thái, đổi màu lông). Không bao giờ dùng prompt "làm sạch" kiểu thỏ v6. Bước "Qwen thin trace" (prompt đã cho thỏ B nét của nó, `docs/anh/asset-spec/_phong-cach.md`) là bước bắt buộc của mọi hình loại A (chủ dự án chọn 29/11, A/B nét pha 0). Mọi ảnh Qwen qua cổng `python3 -I docs/anh/asset-spec/cong-cu/do_net.py <ảnh> --rabbits <cao>` trước khi tới người thiết kế. Cổng đạt khi nét ngoài 2,5–4,5 px ở 448 px/thỏ (tối đa 1,5 lần thỏ B; thỏ B đo được 3,0 px), phủ ít nhất 60 % viền, không viền sticker (dải sáng hay nét đôi sát nét ngoài) trên quá 30 % viền, ảnh đủ cao nguồn. Không qua thì bỏ, không sửa tay. Mọi mô hình phải có giấy phép cho dùng thương mại (`quy-trinh.md` §6).
22. **Giao diện** (mới): thẻ giấy kem có gờ, nút cà rốt nổi, như mục 1. Khung 9-slice vẽ tay có vân giấy nhẹ và nét mép nâu mận mảnh, phần giữa gần như đặc để chữ đạt 4,5:1. Chữ là mực tím `#3A2A4D` (Baloo 2 cho tiêu đề và số, Nunito cho thân, PR #160). Biểu tượng vẽ như đồ thế giới ở cỡ nhỏ, không viền sticker. Cỡ chữ, vùng chạm, safe area: `docs/anh/asset-spec/ui-chu-va-bo-cuc.md`.

## Khác với PR #171

| Mục | PR #171 | Bản này | Vì sao |
|---|---|---|---|
| 1 | "viền mực tím đậm" | nét mảnh nâu mận, mochi màu nước | chủ dự án chọn thỏ B ngày 28/11 |
| 2 | nét là mực tím `#3A2A4D` | thêm mực ấm `#7E3F3C` cho nét hình; mực tím giữ cho chữ, khung UI, bóng | màu nét đo từ thỏ B (Q1, chốt 29/11) |
| 9 | viền ngoài 2–3 px trên màn, 6–8 px nguồn | 1–1,5 px trên màn, 2,5–4,5 px nguồn | nét thỏ B mảnh (0,64 % chiều cao); nét dày là kiểu sticker chủ dự án không chọn |
| 11 | Bilinear, không mipmap | Trilinear + mipmap sau khi tràn màu mép, chờ A/B | nét 1 px thu 3 lần không mipmap sẽ chập chờn; #200; ADR-0008 mục 5 |
| 13 | chuẩn là thỏ Kem | chuẩn là thỏ B; thêm luật mắt, má; cấm viền trắng cắt dán | lựa chọn của chủ dự án; bài học Qwen |
| 14 | 7 vật liệu | thêm rơm, đồng | đế chiếu, tổ ong, khoá |
| 15 | thỏ 142 px (124 px/m × 1,15 m, chưa trừ co `cos 40°`) | khoảng 110 px theo ADR-0007 mục 2; đề xuất 150–170 px bằng khoảng cách camera (sửa ADR-0006); thêm chiếu xếp thỏ | VERDICT spike: thỏ quá nhỏ |
| 17 | vignette ≤ 0,2 | ≤ 0,22 | số đã gộp và qua gate ở PR #185 |
| 16 | chỉ hình đứng và nằm đất | thêm UI 2×, PPU cụ thể, ASTC theo loại | phủ cả UI |
| 18 | lối cong và thẳng | thêm ngã ba, đầu cụt, dựng từ mặt nạ | để mảnh nối khớp |
| 19 | prompt cạnh hình (`docs/anh/2-5d-mau/*.prompt.md`, Antigravity) | prompt ở `docs/anh/asset-spec/` cho ComfyUI tại máy | Antigravity hết hạn mức tới 02/12; chuyển sang sinh tại máy |
| 20–22 | không có | hoạt ảnh, sinh và làm sạch, giao diện | phạm vi kế hoạch UI art |
| 8, 10, 12 | | giữ nguyên ý (sửa câu chữ nhỏ) | |
