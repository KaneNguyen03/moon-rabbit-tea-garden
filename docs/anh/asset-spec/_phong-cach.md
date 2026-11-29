# Khối phong cách chung (dán vào mọi prompt)

Người thiết kế sửa khối này **một lần**; mọi spec trong thư mục này dẫn tới nó bằng `{STYLE}`, `{NEG}` (hoặc `{NEG_UI}` cho khung giao diện). Chuẩn: `docs/art-bible.md` mục 13–22. Thỏ B (`_chuan/tho-b.png`) là chuẩn phong cách.

**Thỏ B ra đời qua hai bước**, không phải SDXL một mình: (1) SDXL + LoRA + IP-Adapter (`_chuan/tho-b-sinh.workflow_api.json`, seed 72003) cho một ảnh màu nước gần như không nét; (2) Qwen-Image-Edit (`_chuan/tho-b-sach.workflow_api.json`, seed 74001) bỏ vũng nước, **vẽ thêm nét mảnh nâu mận hơi đứt** và hai chấm sáng ở mắt. Pha 0 làm A/B nét (`docs/ke-hoach-ui-art.md` §4 pha 0) để biết SDXL một mình có đủ không. Màu nét nâu mận là đề xuất chờ Q1.

## Cài đặt sinh mặc định (ComfyUI trên PC)

Lấy từ lần sinh thỏ B (`_chuan/tho-b-sinh.workflow_api.json`). Đổi cài đặt ở đây, không đổi riêng trong từng spec, trừ khi spec ghi rõ.

| | |
|---|---|
| Mô hình | SDXL base 1.0 + LoRA màu nước `watercolor_v1_sdxl` 0,75 (model và clip; [ostris/watercolor_style_lora_sdxl](https://huggingface.co/ostris/watercolor_style_lora_sdxl), Apache-2.0, không cần từ kích hoạt) |
| Giữ phong cách | IP-Adapter Plus SDXL ViT-H, `style transfer`, trọng số 0,55, ảnh tham chiếu `_chuan/style-ref.png` (pha 0 dựng: thỏ B cắt nền + các hình đã duyệt, xem `quy-trinh.md` §1). Thỏ B được sinh với `_chuan/v6_style_ref.png`; chép tệp này vào `ComfyUI/input/` trước khi nạp lại workflow |
| Lấy mẫu | 32 bước, CFG 6, `dpmpp_2m` `karras`, 1024×1024 (hình cao: 832×1216; dải ngang: 1536×640) |
| Ghi lại | mỗi ảnh ra có `<tên>_<seed>.txt` (prompt, seed, thời gian) và `<tên>_<seed>.workflow_api.json` cạnh nó |
| Số ảnh mỗi lượt | 4 seed mỗi hình; người thiết kế chọn 1 hoặc bảo sinh lại |

## `{STYLE}` — prompt dương chung

```text
hand-painted watercolor and gouache storybook illustration on textured paper, soft wet-on-wet washes, visible paper grain inside the shapes, (thin warm brown-plum ink line:1.2), slightly broken delicate linework, soft painterly shading for volume, 2-3 gentle value steps, light from the upper left, chubby rounded huggable shapes, no sharp corners, muted warm colours, cozy children's book
```

## `{VIEW34}` — góc nhìn cho hình đứng

```text
three-quarter view from slightly above, about 35 degrees, top surfaces visible, (single object centered, whole object visible, plain flat {BG} background:1.3), generous empty margin, nothing else
```

## `{VIEWTOP}` — góc nhìn cho hình nằm đất

```text
seen straight from above, top-down orthographic, no perspective, a perfect circle stays a circle, (plain flat {BG} background:1.3), nothing else
```

Phong cách đi qua IP-Adapter, nên `{STYLE}` không nhắc tới "bunny" hay "reference": bộ mã hoá văn bản không biết ảnh tham chiếu, nó chỉ thấy chữ "bunny" và sẽ vẽ tai thỏ lên ấm trà.

SDXL gần như bỏ qua mã hex trong prompt; tên màu bằng chữ ("celadon teal", "lilac-grey") mới có tác dụng. Mã hex trong các spec để người và công cụ kiểm màu đọc, cứ để cạnh tên màu.

`{BG}` là nền sinh. Luật: **sinh trên màu mà hình sẽ đứng** để màu mép lẫn vào nền nào cũng không lộ (art bible mục 21):
- Hình thế giới đứng trên cỏ: `muted dark green #2E5E49`.
- Thỏ và đồ màu kem: `muted blue-grey #8C96A8` (cắt kem khỏi nền kem là chỗ BiRefNet hay hỏng; pilot Wan 11 dùng nền xanh xám).
- Biểu tượng UI (loại H): `muted blue-grey #8C96A8`, như thỏ, vì nhiều biểu tượng có phần kem.
- Khung UI màu kem (loại G): **không cắt bằng BiRefNet**; vẽ bằng script hoặc sinh trên `#8C96A8` rồi cắt theo mặt nạ hình chữ nhật bo góc (như loại B). Cắt kem khỏi nền kem là chỗ hỏng.

## `{NEG}` — prompt âm chung

```text
thick outline, uniform outline, black outline, dark purple outline, sticker, sticker border, white border, die-cut, clip art, flat vector, icon style, cel shading, glossy plastic highlights, gradient sticker, 3d render, photo, realistic, pixel art, neon, oversaturated, ground shadow, cast shadow, drop shadow, puddle, steam, smoke, sparkles, glow halo, falling leaves, scenery, landscape, background painting, frame, border, text, letters, watermark, signature, cropped, multiple objects, blurry, muddy, dirty colours
```

## `{NEG_UI}` — prompt âm cho khung giao diện (loại G)

Như `{NEG}` nhưng bỏ `frame, border` (khung UI chính là một cái khung có viền) và bỏ `icon style`:

```text
thick outline, uniform outline, black outline, dark purple outline, sticker, white border, die-cut, clip art, flat vector, cel shading, glossy plastic highlights, gradient sticker, 3d render, photo, realistic, pixel art, neon, oversaturated, drop shadow, steam, sparkles, glow halo, scenery, landscape, text, letters, watermark, signature, cropped, multiple objects, blurry, muddy
```

## Khi dùng Qwen-Image-Edit

Qwen dùng để **sửa nội dung** từ một ảnh đã duyệt (thêm trạng thái: nắp mở, có thỏ cầm ấm; bỏ vũng nước dưới chân; đổi màu lông theo giống). **Không** dùng prompt kiểu "làm sạch" (clean up, redraw outlines) của thỏ v6: lần đó biến hình thành sticker viền tím dày.

**Bước "Qwen thin trace" (chờ A/B nét ở pha 0):** đây là bước đã cho thỏ B nét của nó. Nếu A/B chọn nó, mọi hình loại A chạy bước này sau khi chọn seed, với đúng câu dưới, rồi đo nét:

```text
Keep exactly this painting: same shapes, same soft watercolor texture and paper grain, same colours. Only make these changes: remove any paint puddle and any shadow under the object; trace the object with a very thin, delicate warm brown-plum ink line that is slightly broken in places, thinner than a pencil line, never a thick sticker outline. Plain flat {BG} background, nothing else.
```

Câu bắt buộc cuối mọi prompt Qwen:

```text
Keep exactly this painting: same shapes, same soft watercolor texture and paper grain, same colours, same thin warm brown-plum ink line that is slightly broken in places, never a thick sticker outline, no white border. Plain flat {BG} background, nothing else, no shadow.
```

Cài đặt: Qwen-Image-Edit-2511 fp8mixed + LoRA Lightning 4 bước, `euler`/`simple`, CFG 1, shift 3 (`_chuan/tho-b-sach.workflow_api.json`).

Mỗi ảnh Qwen ra phải qua phép đo nét (`quy-trinh.md` §3, bước "Kiểm nét"): nét ngoài dày hơn 1,5 lần nét của ảnh gốc thì bỏ.

## Bảng màu cho prompt

Chỉ dùng màu ở art bible mục 2 và 14. Khi cần nêu màu trong prompt, chép từ đây:

| Vật liệu | Sáng | Tối |
|---|---|---|
| Lông thỏ, giấy đèn | cream `#FFF4E0` | warm cream `#F2D8A8` |
| Gỗ | `#A8714F` | `#6E4A44` |
| Đá | lilac-grey `#A79FB0` | `#6E6680` |
| Đất, lối đi | `#B98C66` | `#8A6352` |
| Tán lá | moss `#6FBF8A` | deep leaf `#2E5E49` |
| Gốm men | celadon teal `#4FA79A` | `#2F6E6C` |
| Nước | `#2F4A6E` | `#1E2C52` |
| Rơm, đồng (pha `#FFC866` với gỗ) | straw `#C9A26E` | brass `#C9A25A` |
| Điểm nhỏ | carrot `#FF9B4A`, blush `#F6A5B8`, lantern `#FFC866` | |
| Nét | warm brown-plum `#7E3F3C` (đo từ thỏ B) | |
