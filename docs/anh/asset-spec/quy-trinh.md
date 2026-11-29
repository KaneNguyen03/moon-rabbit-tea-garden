# Quy trình sản xuất hình theo loại

Từ ảnh sinh ra tới sprite trong Unity. Mỗi spec trong thư mục này ghi **loại** của nó (A–I); bước của loại đó ở đây. Chuẩn: `docs/art-bible.md` mục 13–22. Prompt chung: `_phong-cach.md`.

Cột "Nhẹ" cho biết bước đó chạy được khi chủ dự án đang chơi game trên PC (chế độ nhẹ: không Unity, không ComfyUI, không GPU). ✅ được, ❌ phải chờ PC rảnh.

## 1. Việc chuẩn bị một lần (pha 0)

| Bước | Ra | Nhẹ |
|---|---|---|
| Chép công cụ từ PR #171 (`docs/anh/2-5d-mau/cong-cu/cat-theo-chieu-cao.py`, `lam-lap.py`, `dung-bang.py`) vào `docs/anh/asset-spec/cong-cu/`, thêm phép đo nét theo thỏ B | công cụ cắt, làm lặp, dựng bảng | ✅ |
| Cài Pillow, numpy cho Python của WSL (hoặc dùng Python của ComfyUI) | chạy được công cụ | ✅ |
| Dựng `_chuan/style-ref.png`: thỏ B cắt nền ở giữa, sau này thêm 2–3 hình đã duyệt cùng mật độ | ảnh tham chiếu IP-Adapter | ✅ (ghép bằng script) |
| Kiểm giấy phép từng mô hình (bảng §6). **Xong 29/11** | ghi vào `design/assets/asset-manifest.md` | ✅ |
| A/B nét: chỉ SDXL so với SDXL + "Qwen thin trace" (`_phong-cach.md`) trên 3 vật. **Xong 29/11: chủ dự án chọn Qwen thin trace** (`docs/anh/pha0/`) | bước 3 của loại A, cổng `cong-cu/do_net.py` | ❌ |
| A/B cài đặt lọc ảnh trong Unity (§5, mục "Lọc") | quyết định mipmap | ❌ |

## 2. Các loại hình

### A. Hình đứng (trạm, đồ, cây, đèn, thỏ tĩnh)

1. **Sinh** (❌): SDXL theo `_phong-cach.md`, `<NỘI DUNG>, {VIEW34}, {STYLE}` (nội dung trước, xem "Thứ tự prompt" ở `_phong-cach.md`), nền `#2E5E49` (đồ thế giới) hoặc `#8C96A8` (thỏ, đồ màu kem). 6 seed, vì nét Qwen dao động theo seed và chỉ khoảng một nửa qua cổng nét (bước 6).
2. **Chọn** (✅): người thiết kế chọn trên bảng duyệt (§4).
3. **Qwen thin trace** (❌, bắt buộc, chủ dự án chọn 29/11): Qwen-Image-Edit vẽ nét nâu mận theo đúng câu ở `_phong-cach.md`, trên ảnh SDXL gốc. Sửa nội dung (thêm bếp, bớt chi tiết) đặt câu sửa trước câu trace trong cùng một lượt. Không bao giờ dùng prompt "làm sạch" của v6.
4. **Cắt nền** (❌, GPU nhẹ): BiRefNet `General` (workflow `_chuan` của thỏ B: `LoadRembgByBiRefNetModel` → `RembgByBiRefNet`).
5. **Gỡ màu nền ở mép** (✅): trừ màu nền theo alpha (`decontaminate` trong `D:\AI\poc-2026-11-28\11-wan-video\scripts\post.py`), xoá điểm alpha < 12/255, xoá lỗ kín, tràn màu mép 8 px vào vùng trong suốt (để mipmap không kéo màu đen vào mép).
6. **Thu về cỡ nguồn** (✅): Lanczos tới cao nguồn = chiều cao theo thỏ × 448 px, làm tròn lên bội số 4 (`cat-theo-chieu-cao.py ảnh.png ra.png <cao>`). Không bao giờ phóng to.
   - **Cổng nét** (✅, bắt buộc): `python3 -I docs/anh/asset-spec/cong-cu/do_net.py ảnh.png --rabbits <cao theo thỏ>`. Mã ra 1 là bỏ ảnh đó, lấy seed khác; không sửa nét bằng tay. Nét Qwen dao động 1–15 px theo seed, nên sinh 6 seed để có seed qua cổng.
7. **Kiểm** (✅): §3.
8. **Nhập** (❌ Unity): §5.

### B. Hình nằm đất (đế trạm, ô chưa xây, chiếu thỏ, lối đi, ao, vũng sáng)

1. **Dựng mặt nạ hình** (✅): script vẽ hình trắng-đen đúng cỡ (đế tròn 552 px; lối đi rộng 0,5 thỏ với mép nối ở đúng vị trí). Mặt nạ giữ cho các mảnh ghép khớp nhau, điều SDXL không tự làm được.
2. **Sinh** (❌): SDXL img2img trên mặt nạ đã tô màu nền phẳng (denoise 0,55–0,7), `{STYLE}, <nội dung>, {VIEWTOP}`. Hoặc inpaint trong mặt nạ.
3. **Cắt theo mặt nạ** (✅): alpha = mặt nạ làm mềm 3–6 px (mép đất mềm), không dùng BiRefNet cho hình phẳng.
4. **Kiểm** (✅): §3 cộng: mọi đế cùng họ lệch đường kính ≤ 10 %, độ sáng trung bình ≤ 8 %; mảnh lối nối không thấy mối khi ghép (dựng tấm ghép thử bằng script).
5. **Nhập** (❌): §5, pivot Center, 300 px/m.

### C. Ô lặp (mặt đảo, vách đảo, vân giấy)

1. **Sinh** (❌): SDXL 1024×1024 (vách: 1536×640 rồi cắt 2048×256 sau khi nối), `{VIEWTOP}`, thêm `seamless tileable texture`.
2. **Làm lặp** (✅): `lam-lap.py` (lệch nửa ô, hoà mối nối; vách thêm `ngang`).
3. **Kiểm** (✅): ghép 3×3 ô; ở cỡ màn hình mặc định không thấy lặp, không thấy chấm sáng nhiễu (#168).
4. **Nhập** (❌): Wrap Repeat, mipmap bật (mặt đất nhìn xiên cần mipmap), Aniso 4.

### D. Thỏ (chuẩn phong cách và các giống)

1. **Thỏ B gốc** đã có (`_chuan/tho-b.png`, `tho-b-cat.png`). Không sinh lại.
2. **Góc 3/4 trái** (❌): Qwen-Image-Edit từ thỏ B ("turn the bunny to a three-quarter view facing left…") + câu bắt buộc. Bên phải là lật gương.
3. **Giống khác** (❌): Qwen đổi màu lông, đốm, tai theo `kind_<id>.png` của giống, giữ dáng. Ảnh chân dung cho sổ thỏ (UI) và ảnh gốc cho hoạt ảnh.
4. **Không cắt mảnh rig** từ thỏ vẽ (chủ dự án: "Vẽ kiểu đó là chết"). Hoạt ảnh đi đường E.

### E. Hoạt ảnh (thỏ làm việc, đồ có trạng thái động)

Đường đang thử: image-to-video Wan 2.2, cắt thành khung sprite. Pilot ở `D:\AI\poc-2026-11-28\11-wan-video\` (ấm trà, thỏ B).

1. **Khung đầu** (❌): Qwen đặt thỏ B vào tư thế làm việc với dụng cụ (ví dụ `B_teapot_81001`), nền `#8C96A8`, 512×640.
2. **Sinh video** (❌): Wan 2.2 I2V 14B fp8 + LoRA lightx2v 4 bước, `WanFirstLastFrameToVideo` với khung đầu = khung cuối để vòng lặp khép kín, 33 khung. Prompt mô tả **một động tác nhỏ, chậm** ("the bunny gently tilts the teapot and pours, then returns"). Không lia máy, không đổi ánh sáng.
3. **Chọn khung** (✅): bỏ khung trùng, giữ 8–12 khung cho 1–1,5 s (8–10 fps đọc như sách tranh, ít nhấp nháy vân màu hơn 24 fps).
4. **Cắt nền từng khung** (❌): BiRefNet; rồi `decontaminate` (✅).
5. **Khử nhấp nháy** (✅): neo chân ở cùng toạ độ mọi khung (pivot chân), cùng khung cắt; so độ sáng trung bình từng khung với khung đầu, lệch > 3 % thì chỉnh mức hoặc bỏ khung.
6. **Mặt nạ lông** (✅): mỗi khung một mặt nạ lông, cắt từ chính khung đó. Lông thỏ B là mảng kem gần `#FFF4E0`, tách hẳn với nét nâu mận, mắt đen và má hồng, nên mặt nạ = điểm có alpha > 0 và màu trong khoảng lông của THO-01 (đo một lần trên thỏ B, dung sai theo độ sáng để giữ vân màu nước), trừ nét, mắt, má; xoá lỗ nhỏ, làm mềm mép 1 px. Kiểm nhấp nháy như bước 5: diện tích mặt nạ lệch > 3 % so với khung đầu thì sửa khung đó. Mặt nạ ra cùng toạ độ, cùng pivot với khung và thu về cỡ cùng khung ở bước 7; cỡ và cách gói (đủ cỡ, nửa cỡ, gói bốn khung vào bốn kênh) theo ADR-0008 Performance, chốt ở #149.
7. **Thu về cỡ** (✅): **256 px mỗi chiều cao thỏ** cho khung hoạt ảnh (448 cho hình đứng yên và chân dung), vì 200 khung ở 448 px cần 10–13 atlas 2048, 53–69 MiB có mipmap (ADR-0008, Performance); PPU đổi theo (256 px = 1,15 m → 223); đóng tấm sprite (atlas) bằng `img2game2d` hoặc script, cạnh ≤ 2048.
8. **Unity** (❌): mỗi động tác là một `.anim` đổi `SpriteRenderer.sprite` theo khóa; Animator Controller dùng chung `StationWork` + `AnimatorOverrideController` mỗi trạm (#132). Không đổi vị trí tay chân bằng C# (luật 1 của `CLAUDE.md`).
9. **Giống khác**: chốt 29/11 (Q5 trong `docs/ke-hoach-ui-art.md`, ADR-0008 mục 4): đổi màu lông bằng shader theo mặt nạ lông trên cùng bộ khung thỏ B; giống có bóng dáng khác rõ (ví dụ tai cụp) có clip riêng theo #164, các giống khác không có video riêng.

### F. Kết cấu hạt (Shuriken)

1. **Vẽ bằng script** (✅): chấm mềm, giọt hơi, lá, cánh hoa, sao 4 cánh, gợn nước. Một tấm 4×4 ô 128 px trắng xám để Shuriken tô màu theo bảng màu.
2. Lá và cánh hoa có thể sinh bằng SDXL (❌) theo loại A ở cỡ nhỏ rồi ghép vào tấm.
3. **Nhập** (❌): Default texture, Clamp, mipmap bật, alpha is transparency.

### G. Khung UI 9-slice (thẻ, sheet, nút, ô, thanh, chip, viên, toast)

1. **Sinh** (❌): SDXL trên nền `#8C96A8` (không sinh kem trên kem), hình chữ nhật bo góc vẽ tay, mép mềm nhưng sạch, prompt âm `{NEG_UI}`. Hoặc vẽ bằng script + phủ vân giấy (ổn định hơn, ưu tiên cho khung cần đúng tỉ lệ).
2. **Cắt theo mặt nạ** (✅): alpha = mặt nạ chữ nhật bo góc vẽ bằng script, không BiRefNet. **Đặt viền 9-slice** (✅): góc giữ nguyên, cạnh giữa phải lặp hoặc kéo giãn được mà không lộ (cạnh trơn, vân giấy chỉ ở phần giữa). Ghi `border` (trái, dưới, phải, trên) vào spec.
3. **Kiểm** (✅): kéo giãn thử ở 3 cỡ (nhỏ nhất, vừa, lớn nhất trong game) trên một tấm; chữ Ink trên nền khung đạt ≥ 4,5:1.
4. **Nhập** (❌): Sprite, Mesh Type Full Rect, border theo spec, vẽ ở 2× đơn vị canvas, `Pixels Per Unit` 200 (canvas 100) để viền vẽ đúng nửa cỡ ảnh, mipmap bật, Bilinear/Trilinear, Clamp. Gán vào chỗ trống của `GameCatalog.FrameArt` (PR #154).

### H. Biểu tượng UI (tiền, tab, nút HUD, khoá, quà…)

1. **Sinh** (❌): loại A ở 1024, nền `#8C96A8`, vật đơn giản, đọc được ở 48 px. Thêm vào prompt: `simple readable silhouette, one object, at most 3 colour areas`.
2. **Cắt** như loại A, thu về 256×256 (vẽ ở 2× cho ô lớn nhất 128 đơn vị).
3. **Kiểm** (✅): thu nhỏ 48 px và 25 % xám: vẫn nhận ra; hình chiếm 65–70 % ô (art bible §7 của `design/art/art-bible.md`).
4. **Nhập** (❌): Sprite, mipmap bật, Trilinear, `preserveAspect`.

### I. Phông chữ

Không sinh. Baloo 2 (tiêu đề, số) + Nunito (chữ thân), SIL OFL, có đủ dấu tiếng Việt, đã đóng gói trong PR #160 (`Assets/VuonTra/Fonts/`). Luật cỡ chữ: `ui-chu-va-bo-cuc.md`.

## 3. Kiểm mỗi hình trước khi đưa người thiết kế (✅ chế độ nhẹ)

| Kiểm | Đạt |
|---|---|
| Vân nứt | Kiểm bằng mắt, bắt buộc, sau cổng nét (cổng không phân biệt được vân nứt với nét trong). Xem ảnh ở cỡ nguồn phóng 200 %. Vân nứt là nét gấp khúc hay đứt đoạn chạy ngang một mặt phẳng (mái, thân, đế, tán) mà không theo mép một khối. Có một vân nứt nhìn thấy được là bỏ ảnh, lấy seed khác. Nét trong theo mép khối (mép mái, chân cột, nắp ấm) không phải vân nứt. Ghi kết quả vào ghi chú gate |
| Nét | Cổng `cong-cu/do_net.py` mã ra 0: nét ngoài 2,5–4,5 px ở 448 px/thỏ (thỏ B `_chuan/tho-b-448.png` đo được 3,0 px), phủ ≥ 60 % viền, không viền sticker, đủ cao nguồn. Mắt kiểm thêm: nét trong mảnh hơn nét ngoài, không vân nứt; màu nét gần `#7E3F3C`, không đen, không tím đậm |
| Sáng | Ảnh xám: độ sáng trung bình của vật (trừ thỏ, giấy đèn, UI) thấp hơn lông thỏ B ≥ 15 % |
| Màu | Không mảng lớn cà rốt hay hồng bão hoà; màu nằm trong bảng `_phong-cach.md` |
| Mép | 0 điểm màu nền cũ trên mép (ảnh phóng 400 %); không điểm alpha rời |
| Cỡ | Cao nguồn đúng bảng tỉ lệ (art bible mục 15–16); cạnh bội số 4; ≤ 2048 |
| Vẽ sẵn cấm | Không bóng dưới chân, không hơi, khói, lấp lánh, chữ |
| Cạnh thỏ | Đặt cạnh thỏ B ở cỡ thật trên cỏ `#3D8369`: không ai đoán là hai người vẽ |

## 4. Bảng duyệt

Mỗi lượt sinh dựng một tấm bảng duyệt (✅ script), **đính vào issue của pha** (không commit vào repo, để repo không phình; chỉ hình được nhận mới vào `Assets/`): mỗi hình 4 seed ở cỡ lớn trên cỏ `#3D8369`, một ô cỡ thật cạnh thỏ B, một ô phóng 400 % ở mép. Tên ô = mã spec + seed. Người thiết kế duyệt theo `docs/ke-hoach-ui-art.md` §8.

## 5. Cài đặt nhập Unity (❌, khi PC rảnh)

| Loại | Texture Type | PPU | Pivot | Lọc | Mipmap | Nén (mobile) | Wrap |
|---|---|---|---|---|---|---|---|
| A hình đứng | Sprite (Single) | 390 (448 px = 1,15 m = 1 thỏ) | Bottom Center | Trilinear | **Bật**, Kaiser, Preserve Coverage nếu alpha clip | ASTC 6×6; thỏ ASTC 4×4 | Clamp |
| B nằm đất | Sprite | 300 (300 px/m) | Center | Trilinear | Bật | ASTC 6×6 | Clamp |
| C ô lặp | Default | — | — | Trilinear, Aniso 4 | Bật | ASTC 6×6 | Repeat |
| E khung hoạt ảnh | Sprite (Multiple, atlas) | 223 (256 px = 1 thỏ, đề xuất); 390 nếu giữ 448 | chân, cùng toạ độ mọi khung | Trilinear | Bật | ASTC 4×4 | Clamp |
| F hạt | Default | — | — | Bilinear | Bật | ASTC 6×6 | Clamp |
| G khung UI | Sprite, Full Rect, border | 200 | Center | Trilinear | Bật | ASTC 4×4 | Clamp |
| H biểu tượng | Sprite | 200 | Center | Trilinear | Bật | ASTC 4×4 | Clamp |

**Lọc: khác PR #171.** #171 mục 11 chọn Bilinear không mipmap vì A/B ngày 27/11 cho Trilinear viền răng cưa tối ở mái quầy. Nhưng ở zoom mặc định một hình 448 px hiện còn khoảng 110 px (ADR-0007 mục 2), thu nhỏ khoảng 4 lần: không mipmap thì nét mảnh của thỏ B (dưới 1 px trên màn) sẽ chập chờn khi kéo camera, và bản web còn thu UI thêm 0,4–0,56 lần (#200). Viền tối ở A/B cũ đến từ màu nền chưa tràn ra vùng trong suốt (mip trung bình màu đen vào mép), nên bước 5 của loại A tràn màu mép 8 px. Pha 0 chụp lại A/B ba cách trên cùng khung (lệnh ở `docs/ke-hoach-ui-art.md` §9): (1) #171: Bilinear không mip; (2) Trilinear + mip sau khi tràn màu; (3) nguồn 300 px/thỏ không mip. Chọn bằng ảnh, ghi vào art bible mục 16.

Mọi PNG: cạnh bội số 4, ≤ 2048, sRGB, Alpha Is Transparency bật.

## 6. Giấy phép (kiểm ở pha 0, ghi vào manifest)

**Đã kiểm 29/11.** Mỗi tệp trên PC (`D:\AI\downloads\models\`) đã được so tên và số byte với tệp trong kho phát hành. Giấy phép đọc từ thẻ mô hình của chính kho đó (Hugging Face, trường `license`). Danh sách tệp đầy đủ ở `design/assets/asset-manifest.md`.

| Thành phần | Kho phát hành (tệp khớp tên và số byte) | Giấy phép | Thương mại |
|---|---|---|---|
| SDXL base 1.0 | `stabilityai/stable-diffusion-xl-base-1.0` | CreativeML Open RAIL++-M | Được, theo giới hạn sử dụng ở Attachment A. Giấy phép không trao quyền với ảnh sinh ra; xem ghi chú dưới bảng |
| LoRA `watercolor_v1_sdxl` | `ostris/watercolor_style_lora_sdxl` | Apache-2.0 cho tệp LoRA; là "Derivative of the Model" của SDXL nên vẫn chịu Attachment A | Được, theo Attachment A của SDXL |
| IP-Adapter Plus SDXL ViT-H và bộ mã hoá ảnh CLIP ViT-H | `h94/IP-Adapter` (`sdxl_models/ip-adapter-plus_sdxl_vit-h.safetensors`, `models/image_encoder/model.safetensors`); CLIP gốc `laion/CLIP-ViT-H-14-laion2B-s32B-b79K` là MIT | Apache-2.0 | Được; dùng cùng SDXL nên lượt sinh chịu Attachment A |
| BiRefNet `General` | `ZhengPeng7/BiRefNet` (`model.safetensors`) | MIT | Được |
| Qwen-Image-Edit-2511 fp8mixed | `Comfy-Org/Qwen-Image-Edit` (gốc `Qwen/Qwen-Image-Edit-2511`) | Apache-2.0 | Được |
| Bộ mã hoá chữ Qwen2.5-VL 7B fp8, VAE Qwen-Image | `Comfy-Org/Qwen-Image` (gốc `Qwen/Qwen2.5-VL-7B-Instruct`) | Apache-2.0 | Được |
| Qwen-Image-Edit-2511 Lightning 4 bước | `lightx2v/Qwen-Image-Edit-2511-Lightning` | Apache-2.0 | Được |
| Wan 2.2 I2V 14B, TI2V 5B, VAE, umT5-XXL, LoRA lightx2v 4 bước | `Comfy-Org/Wan-2.2` (gốc `Wan-AI/Wan2.2-I2V-A14B`, `Wan-AI/Wan2.2-TI2V-5B`, `lightx2v/Wan2.2-Lightning`) | Apache-2.0 | Được |
| Baloo 2, Nunito, Noto Sans Symbols | Google Fonts (PR #160) | SIL OFL 1.1 | Được, giữ tệp OFL |

**Cách chúng tôi đọc giấy phép SDXL** (CreativeML Open RAIL++-M, [`LICENSE.md` của SDXL base 1.0](https://huggingface.co/stabilityai/stable-diffusion-xl-base-1.0/blob/main/LICENSE.md), đọc 29/11/2026). Đây là cách đọc của nhóm, không phải tư vấn pháp lý.
- **Ảnh sinh ra (đoạn 6, "The Output You Generate"):** "Licensor claims no rights in the Output You generate using the Model. You are accountable for the Output you generate and its subsequent uses. No use of the output can contravene any provision as stated in the License."
  - Tức là Stability không đòi quyền gì với ảnh. Người dùng chịu trách nhiệm về ảnh và mọi cách dùng sau đó, và không cách dùng nào được trái giấy phép.
  - Giấy phép **không** trao hay xác nhận quyền tác giả với ảnh. Ảnh do AI sinh có được bảo hộ hay không là chuyện luật từng nước; phần người sửa tay có thể được. Khai báo nội dung AI (ví dụ Steam) chép đúng ý này, không ghi "ảnh thuộc chúng tôi".
- **Mô hình phái sinh:** giấy phép định nghĩa "Derivatives of the Model" gồm mọi bản sửa, mọi công trình dựa trên SDXL, và mọi mô hình học từ trọng số hay đầu ra của nó.
  - Lời đầu giấy phép: bản phái sinh "will always have to include - at minimum - the same use-based restrictions".
  - Đoạn 5 cấm dùng "the Model and the Derivatives of the Model" cho các mục ở Attachment A.
  - LoRA màu nước (huấn luyện trên SDXL) và IP-Adapter SDXL thuộc loại này. Apache-2.0 của tệp LoRA không gỡ giới hạn của SDXL. Mọi lượt sinh qua SDXL, có LoRA và IP-Adapter hay không, đều chịu Attachment A.
- **Attachment A** (cuối `LICENSE.md`) liệt kê 11 mục cấm. Mục cần để ý cho game này là **mục 8**: không dùng để "exploit any of the vulnerabilities of a specific group of persons based on their age … in order to materially distort the behavior of a person … in a manner that causes or is likely to cause that person or another person physical or psychological harm".
  - Mục này đáng soi khi hình AI dùng cho cửa hàng, quà, ưu đãi hay mua trong game nhắm người chơi nhỏ tuổi.
  - Các mục khác (luật, hại trẻ em, tin giả, dữ liệu cá nhân, phỉ báng, quyết định tự động, phân biệt đối xử, y tế, tư pháp, …) không chạm cách game dùng hình.
- **Không phân phối trọng số:** game chỉ phát hành ảnh, không phát hành mô hình. Vì vậy hai điều sau hiện không áp dụng:
  - điều kiện của đoạn 4 (kèm giới hạn và bản giấy phép khi phân phối mô hình);
  - câu cuối đoạn 5 (buộc người dùng của mình tuân giới hạn).

  Nếu sau này sinh ảnh ngay trong game, chạy dịch vụ cho người khác, hay cho mod dùng mô hình, hai điều đó sẽ áp dụng; khi ấy đọc lại.

Cửa hàng ứng dụng có thể hỏi về nội dung AI (ví dụ Steam). Ghi nguồn mọi hình trong `design/assets/asset-manifest.md`.
