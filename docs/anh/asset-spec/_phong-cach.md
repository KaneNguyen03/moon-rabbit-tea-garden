# Khối phong cách chung (dán vào mọi prompt)

Người thiết kế sửa khối này **một lần**; mọi spec trong thư mục này dẫn tới nó bằng `{STYLE}`, `{NEG}` (hoặc `{NEG_UI}` cho khung giao diện). Chuẩn: `docs/art-bible.md` mục 13–22. Thỏ B (`_chuan/tho-b.png`) là chuẩn phong cách.

**Thỏ B ra đời qua hai bước**, không phải SDXL một mình: (1) SDXL + LoRA + IP-Adapter (`_chuan/tho-b-sinh.workflow_api.json`, seed 72003) cho một ảnh màu nước gần như không nét; (2) Qwen-Image-Edit (`_chuan/tho-b-sach.workflow_api.json`, seed 74001) bỏ vũng nước, **vẽ thêm nét mảnh nâu mận hơi đứt** và hai chấm sáng ở mắt.

**Mọi hình loại A đi đúng hai bước đó (chủ dự án chọn B ở A/B nét pha 0, 29/11):** SDXL vẽ mảng màu, rồi bước "Qwen thin trace" (dưới) vẽ nét, rồi `cong-cu/do_net.py` chấm nét. SDXL một mình không cho nét (0/12 ảnh qua phép thử, `docs/anh/pha0/README.md`). Màu nét nâu mận `#7E3F3C` (Q1).

## Cài đặt sinh mặc định (ComfyUI trên PC)

Lấy từ lần sinh thỏ B (`_chuan/tho-b-sinh.workflow_api.json`). Đổi cài đặt ở đây, không đổi riêng trong từng spec, trừ khi spec ghi rõ.

| | |
|---|---|
| Mô hình | SDXL base 1.0 + LoRA màu nước `watercolor_v1_sdxl` 0,75 (model và clip; [ostris/watercolor_style_lora_sdxl](https://huggingface.co/ostris/watercolor_style_lora_sdxl), Apache-2.0, không cần từ kích hoạt) |
| Giữ phong cách | IP-Adapter Plus SDXL ViT-H, **`style transfer precise`, trọng số 0,5, `start_at` 0,4** (chỉ áp từ 40 % số bước: chữ quyết hình và màu, IP-Adapter chỉ thêm nét vẽ và vân giấy). Ảnh tham chiếu `_chuan/style-ref.png`: thỏ B cắt nền trên xanh xám `#8C96A8`. **Không** dùng 0,55 từ bước đầu như lần sinh thỏ B: lông kem của thỏ tràn vào mọi vật (ấm trà ra kem, không có bếp; pha 0). Tham chiếu nền cỏ làm mọi vật ngả xanh, tham chiếu nền giấy kem làm mọi vật ra kem. Thỏ B được sinh với `_chuan/v6_style_ref.png` |
| Lấy mẫu | 32 bước, CFG 6, `dpmpp_2m` `karras`, 1024×1024 (hình cao: 896×1536; dải ngang: 1536×640) |
| Thứ tự prompt | **`<NỘI DUNG>, {VIEW34}, {STYLE}`**: nội dung đi trước. `{STYLE}` dài khoảng 70 token; để nó trước thì nội dung rơi vào khúc sau và bị yếu (pha 0: ấm trà mất bếp). Ý chính của nội dung có trọng số `(…:1.3)` |
| Ghi lại | mỗi ảnh ra có `<tên>_<seed>.txt` (prompt, seed, thời gian) và `<tên>_<seed>.workflow_api.json` cạnh nó |
| Số ảnh mỗi lượt | 4 seed mỗi hình; người thiết kế chọn 1 hoặc bảo sinh lại |

## `{STYLE}` — prompt dương chung

```text
hand-painted watercolor and gouache storybook illustration on textured paper, soft wet-on-wet washes, visible paper grain inside the shapes, matte unvarnished paint, soft painterly shading for volume, 2-3 gentle value steps, light from the upper left, chubby rounded huggable shapes, no sharp corners, muted warm colours, cozy children's book
```

## `{VIEW34}` — góc nhìn cho hình đứng

```text
three-quarter view from slightly above, about 35 degrees, top surfaces visible, (single object centered, whole object visible, plain flat {BG} background:1.3), generous empty margin, nothing else
```

## `{VIEWTOP}` — góc nhìn cho hình nằm đất

```text
seen straight from above, top-down orthographic, no perspective, a perfect circle stays a circle, (plain flat {BG} background:1.3), nothing else
```

Nét không còn nằm trong `{STYLE}`: SDXL không vẽ được nét (pha 0), bước Qwen thin trace vẽ nó. `matte unvarnished paint` cùng nhóm bóng trong `{NEG}` giữ men gốm và đá không bóng như sứ thật.

Phong cách đi qua IP-Adapter, nên `{STYLE}` không nhắc tới "bunny" hay "reference": bộ mã hoá văn bản không biết ảnh tham chiếu, nó chỉ thấy chữ "bunny" và sẽ vẽ tai thỏ lên ấm trà.

SDXL gần như bỏ qua mã hex trong prompt; tên màu bằng chữ ("celadon teal", "lilac-grey") mới có tác dụng. Mã hex trong các spec để người và công cụ kiểm màu đọc, cứ để cạnh tên màu.

`{BG}` là nền sinh. Luật: **sinh trên màu mà hình sẽ đứng** để màu mép lẫn vào nền nào cũng không lộ (art bible mục 21):
- Hình thế giới đứng trên cỏ: `muted dark green #2E5E49`.
- Thỏ và đồ màu kem: `muted blue-grey #8C96A8` (cắt kem khỏi nền kem là chỗ BiRefNet hay hỏng; pilot Wan 11 dùng nền xanh xám).
- Biểu tượng UI (loại H): `muted blue-grey #8C96A8`, như thỏ, vì nhiều biểu tượng có phần kem.
- Khung UI màu kem (loại G): **không cắt bằng BiRefNet**; vẽ bằng script hoặc sinh trên `#8C96A8` rồi cắt theo mặt nạ hình chữ nhật bo góc (như loại B). Cắt kem khỏi nền kem là chỗ hỏng.

## `{NEG}` — prompt âm chung

```text
thick outline, uniform outline, black outline, dark purple outline, sticker, sticker border, white border, die-cut, clip art, flat vector, icon style, cel shading, (glossy, shiny, specular highlights, reflections, porcelain shine, glazed shine, varnish:1.3), gradient sticker, 3d render, photo, realistic, pixel art, neon, oversaturated, ground shadow, cast shadow, drop shadow, puddle, steam, smoke, sparkles, glow halo, falling leaves, scenery, landscape, background painting, frame, border, text, letters, watermark, signature, cropped, multiple objects, blurry, muddy, dirty colours, table, shelf, wall, floor, plinth, pedestal, paper edge, hills, sky, animal, rabbit, cream colored object
```

Từ `table` trở đi là thêm ở pha 0: SDXL với LoRA màu nước hay vẽ cả bàn, kệ, đồi, trời quanh vật; `rabbit` vì IP-Adapter từng đặt một con thỏ vào đèn đá.

## `{NEG_UI}` — prompt âm cho khung giao diện (loại G)

Như `{NEG}` nhưng bỏ `frame, border` (khung UI chính là một cái khung có viền) và bỏ `icon style`:

```text
thick outline, uniform outline, black outline, dark purple outline, sticker, white border, die-cut, clip art, flat vector, cel shading, glossy plastic highlights, gradient sticker, 3d render, photo, realistic, pixel art, neon, oversaturated, drop shadow, steam, sparkles, glow halo, scenery, landscape, text, letters, watermark, signature, cropped, multiple objects, blurry, muddy
```

## Khi dùng Qwen-Image-Edit

Qwen dùng để **sửa nội dung** từ một ảnh đã duyệt (thêm trạng thái: nắp mở, có thỏ cầm ấm; bỏ vũng nước dưới chân; đổi màu lông theo giống). **Không** dùng prompt kiểu "làm sạch" (clean up, redraw outlines) của thỏ v6: lần đó biến hình thành sticker viền tím dày.

**Bước "Qwen thin trace" (bắt buộc cho loại A, chủ dự án chọn 29/11):** đây là bước đã cho thỏ B nét của nó. Mọi hình loại A chạy bước này trên ảnh SDXL, với đúng câu dưới (câu của thỏ B thêm một câu cấm nét trong hình), seed 74001, cỡ khung Qwen ghi ở spec của hình:

```text
Keep exactly this painting: same shapes, same soft watercolor texture and paper grain, same colours. Only make these changes: remove any paint puddle and any shadow under the object; trace the object with a very thin, delicate warm brown-plum ink line that is slightly broken in places, thinner than a pencil line, never a thick sticker outline. Do not add any other lines inside the shapes, no cracks. Plain flat {BG} background, nothing else.
```

Những gì pha 0 học được (`docs/anh/pha0/README.md`, lượt 2):
- **Đưa Qwen ảnh SDXL gốc**, không đưa ảnh đã cắt đặt trên nền phẳng: ảnh cắt sắc mép trên nền phẳng làm Qwen vẽ viền sticker (nét, dải trắng, nét). Ngoại lệ là hình cần Qwen thêm phần (TRAM-01 thêm bếp), vẫn qua cổng như mọi hình.
- **Đừng thêm chữ về viền vào câu trace** ("no pale band, no white border, no halo…"): pha 0 thử, dải sáng nhiều hơn chứ không ít đi.
- **Độ dày nét theo seed**, từ 1 đến 15 px ở 448 px/thỏ. Không chỉnh được bằng prompt hay cỡ khung; chỉ lọc được. Sinh 6 seed, giữ seed qua cổng.

**Cổng nét (bắt buộc):** mọi ảnh Qwen, sau khi cắt nền và thu về cỡ nguồn, chạy `python3 -I docs/anh/asset-spec/cong-cu/do_net.py <ảnh>.png --rabbits <cao theo thỏ>`. Mã ra 0 mới được đưa người thiết kế; mã 1 là bỏ ảnh. Cổng đo nét ngoài theo đúng cách đã đo thỏ B (`_chuan/tho-b-448.png` đo được 3,0 px): 2,5–4,5 px ở 448 px/thỏ (tối đa 1,5 lần thỏ B), phủ ít nhất 60 % viền, không có dải sáng hay nét đôi sát nét ngoài trên quá 30 % viền (viền sticker), ảnh đủ cao nguồn. Test của nó: `python3 -I docs/anh/asset-spec/cong-cu/test_do_net.py` (chạy trong CI).

Câu bắt buộc cuối mọi prompt Qwen:

```text
Keep exactly this painting: same shapes, same soft watercolor texture and paper grain, same colours, same thin warm brown-plum ink line that is slightly broken in places, never a thick sticker outline, no white border. Plain flat {BG} background, nothing else, no shadow.
```

Cài đặt: Qwen-Image-Edit-2511 fp8mixed + LoRA Lightning 4 bước, `euler`/`simple`, CFG 1, shift 3 (`_chuan/tho-b-sach.workflow_api.json`).

Mỗi ảnh Qwen ra phải qua cổng nét `cong-cu/do_net.py` (trên), kể cả ảnh chỉ sửa nội dung.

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
