# Khối phong cách chung (dán vào mọi prompt)

Người thiết kế sửa khối này **một lần**; mọi spec trong thư mục này dẫn tới nó bằng `{STYLE}` và `{NEG}`. Chuẩn: `docs/art-bible.md` mục 13–22. Thỏ B (`_chuan/tho-b.png`) là chuẩn phong cách.

## Cài đặt sinh mặc định (ComfyUI trên PC)

Lấy từ lần sinh thỏ B (`_chuan/tho-b-sinh.workflow_api.json`). Đổi cài đặt ở đây, không đổi riêng trong từng spec, trừ khi spec ghi rõ.

| | |
|---|---|
| Mô hình | SDXL base 1.0 + LoRA màu nước `watercolor_v1_sdxl` 0,75 (model và clip) |
| Giữ phong cách | IP-Adapter Plus SDXL ViT-H, `style transfer`, trọng số 0,55, ảnh tham chiếu `_chuan/style-ref.png` (pha 0 dựng: thỏ B cắt nền + các hình đã duyệt, xem `quy-trinh.md` §1) |
| Lấy mẫu | 32 bước, CFG 6, `dpmpp_2m` `karras`, 1024×1024 (hình cao: 832×1216; dải ngang: 1536×640) |
| Ghi lại | mỗi ảnh ra có `<tên>_<seed>.txt` (prompt, seed, thời gian) và `<tên>_<seed>.workflow_api.json` cạnh nó |
| Số ảnh mỗi lượt | 4 seed mỗi hình; người thiết kế chọn 1 hoặc bảo sinh lại |

## `{STYLE}` — prompt dương chung

```text
hand-painted watercolor and gouache storybook illustration on textured paper, soft wet-on-wet washes, visible paper grain inside the shapes, (thin warm brown-plum ink line:1.2), slightly broken delicate linework, soft painterly shading for volume, 2-3 gentle value steps, light from the upper left, chubby rounded huggable shapes, no sharp corners, muted warm colours, cozy children's book, same style as the reference bunny
```

## `{VIEW34}` — góc nhìn cho hình đứng

```text
three-quarter view from slightly above, about 35 degrees, top surfaces visible, (single object centered, whole object visible, plain flat {BG} background:1.3), generous empty margin, nothing else
```

## `{VIEWTOP}` — góc nhìn cho hình nằm đất

```text
seen straight from above, top-down orthographic, no perspective, a perfect circle stays a circle, (plain flat {BG} background:1.3), nothing else
```

`{BG}` là nền sinh. Luật: **sinh trên màu mà hình sẽ đứng** để màu mép lẫn vào nền nào cũng không lộ (art bible mục 21):
- Hình thế giới đứng trên cỏ: `muted dark green #2E5E49`.
- Thỏ và đồ màu kem: `muted blue-grey #8C96A8` (cắt kem khỏi nền kem là chỗ BiRefNet hay hỏng; pilot Wan 11 dùng nền xanh xám).
- Hình UI nằm trên thẻ kem: `pale cream paper #FFF4E0`.

## `{NEG}` — prompt âm chung

```text
thick outline, uniform outline, black outline, dark purple outline, sticker, sticker border, white border, die-cut, clip art, flat vector, icon style, cel shading, glossy plastic highlights, gradient sticker, 3d render, photo, realistic, pixel art, neon, oversaturated, ground shadow, cast shadow, drop shadow, puddle, steam, smoke, sparkles, glow halo, falling leaves, scenery, landscape, background painting, frame, border, text, letters, watermark, signature, cropped, multiple objects, blurry, muddy, dirty colours
```

## Khi dùng Qwen-Image-Edit

Qwen chỉ dùng để **sửa nội dung** từ một ảnh đã duyệt (thêm trạng thái: nắp mở, có thỏ cầm ấm; bỏ vũng nước dưới chân; đổi màu lông theo giống). **Không** dùng Qwen để "làm sạch" hay "vẽ lại nét" cả hình: lần đó biến hình thành sticker viền tím dày.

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
