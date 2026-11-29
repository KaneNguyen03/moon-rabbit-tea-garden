# Thỏ: chuẩn phong cách, góc nhìn, giống, hoạt ảnh

Loại D (tĩnh) và E (hoạt ảnh) trong `quy-trinh.md`. Chuẩn: art bible mục 13, 15, 16, 20. Issue: #146 (thỏ dựng đứng), #164 (giống khác), #132 và #139–#141 (vòng làm việc), #220 (thỏ B và hoạt ảnh Wan).

Đường thỏ ở đây (khung sprite thay rig PSB, giống thỏ đổi màu theo dữ liệu, thỏ to hơn) lệch ADR-0005, ADR-0007 và luật 2 cũ của `CLAUDE.md`; phần sửa nằm ở [ADR-0008](../../architecture/adr-0008-hinh-2-5d-theo-tho-b.md), Accepted 29/11. Giống (Q5, chốt 29/11): dùng chung hoạt ảnh thỏ B, lông đổi màu theo dữ liệu; giống có bóng dáng khác rõ (ví dụ tai cụp) có clip riêng theo #164; phụ kiện qua `SpriteLibrary`; chân dung UI (THO-03) vẽ riêng từng giống.

Thỏ B là **chuẩn phong cách cho mọi hình** (thay thỏ Kem của PR #171 mục 13). Ảnh gốc: `_chuan/tho-b.png` (đã sạch, nền kem), `_chuan/tho-b-cat.png` (đã cắt nền), bảng so sánh chủ dự án chọn: `_chuan/bang-so-sanh-tho.png`.

## Số đo của thỏ B (đo 28/11 trên `tho-b.png` 1024×1024)

| | |
|---|---|
| Cao (đỉnh tai tới chân) | 941 px trong khung 1024 |
| Nét ngoài | khoảng 6 px ở 941 px cao (0,64 % chiều cao) |
| Màu nét | nâu mận ấm, trung bình khoảng `#7E3F3C` (cụm màu nhiều nhất `#84423C`, `#7E3C36`) |
| Ở mật độ 448 px/thỏ | nét khoảng 2,9 px nguồn |
| Trên màn 1080×1920, zoom mặc định | thỏ khoảng 110 px (ADR-0007 mục 2) → nét khoảng 0,7 px; nếu thỏ 170 px → khoảng 1,1 px (đề xuất Q2) |

## THO-01 — Thỏ B nhìn trước (gốc)

| | |
|---|---|
| Loại | D |
| Cao | 1,0 thỏ → **448 px** nguồn, ảnh 448×448 (thu từ 941 px, Lanczos) |
| Pivot / bóng | Bottom Center, điểm giữa hai chân. Bóng là `shadow_elip` của engine (art bible mục 10), rộng 1,3 × bề ngang thân |
| Lớp | một lớp. Không tách mảnh rig |
| Hoạt ảnh | THO-10 trở đi |
| Tên tệp | `Art/Rabbit25D/B/tho-b_truoc.png` |
| Trạng thái | **Đã có**. Việc còn lại: thu về 448, tràn màu mép, nhập |

Không có prompt: không sinh lại. Thỏ B ra đời qua hai bước: `_chuan/tho-b-sinh.workflow_api.json` (SDXL + LoRA màu nước 0,75 + IP-Adapter 0,55 với `_chuan/v6_style_ref.png`, seed 72003) cho ảnh màu nước gần như không nét; rồi `_chuan/tho-b-sach.workflow_api.json` (Qwen-Image-Edit, seed 74001) bỏ vũng nước, **vẽ thêm nét mảnh nâu mận hơi đứt** và hai chấm sáng ở mắt. Vì vậy nét của thỏ B là nét Qwen; pha 0 làm A/B để biết đồ vật có cần cùng bước đó không.

## THO-02 — Thỏ B góc 3/4 (quay trái; phải là lật gương)

| | |
|---|---|
| Loại | D |
| Cao | 448 px, cùng cao tai như THO-01 |
| Pivot / bóng | như THO-01 |
| Hoạt ảnh | dùng cho đi dạo (THO-12) |
| Tên tệp | `tho-b_34.png` |

Prompt Qwen-Image-Edit, đầu vào `tho-b-cat.png` trên nền `#8C96A8`:

```text
Turn this bunny to a three-quarter view facing the viewer's left: the body turned about 40 degrees, the far ear slightly hidden behind the near ear, the face still visible with both eyes, the round cotton tail peeking out on the right. Same chubby mochi proportions, head and body about the same size, same tiny feet. Keep exactly this painting: same soft watercolor texture and paper grain, same colours, same thin warm brown-plum ink line that is slightly broken in places, never a thick sticker outline, no white border. Plain flat muted blue-grey background, nothing else, no shadow.
```

Kiểm thêm: cao tai, bề ngang thân lệch THO-01 ≤ 5 %; mắt, má, chóp mũi cùng màu.

## THO-03 — Chân dung giống (sổ thỏ, thẻ thỏ, gọi thỏ)

| | |
|---|---|
| Loại | D |
| Số lượng | 76 giống (`kind_<id>.png` hiện có làm tham chiếu màu) |
| Cỡ | 512×512, nền trong suốt, thỏ cao 448 |
| Dùng ở | UI (thẻ thỏ, sổ thỏ, thẻ gọi thỏ). Trong vườn dùng THO-01/02 + đổi màu (Q5) |
| Issue | #164 (3 giống đầu: tai cụp, đốm xám, tím), phần còn lại theo pha 7 |
| Tên tệp | giữ `kind_<id>.png` để không vỡ `ContentSeeder` |

Prompt Qwen, đầu vào `tho-b-cat.png`, thay `<MÔ TẢ GIỐNG>` theo bảng giống (người thiết kế viết một dòng mỗi giống):

```text
Change only the fur of this bunny: <MÔ TẢ GIỐNG, ví dụ: soft dove-grey fur with a few round darker grey spots on the back and one ear, cream tummy>. Keep the same pose, same face, same eyes and blush, same ear shape unless told, same size and position. Keep exactly this painting: same soft watercolor texture and paper grain, same thin warm brown-plum ink line that is slightly broken in places, never a thick sticker outline, no white border. Plain flat muted blue-grey background, nothing else, no shadow.
```

Âm (khi chạy bằng SDXL img2img thay cho Qwen): `{NEG}, different pose, different face, long thin arms, skinny, tall, extra limbs, extra ears`.

Giống tai cụp cần sửa dáng tai: thêm "the ears hang down softly beside the cheeks (lop ears)" và chấp nhận đổi dáng tai; kiểm cao không tai bằng THO-01.

## THO-04 — Thỏ cầm dụng cụ (khung đầu cho hoạt ảnh)

| | |
|---|---|
| Loại | D, đầu vào cho E |
| Số lượng | 16 trạm × 1 tư thế (bảng ở `tram.md`, cột "Thỏ làm gì") |
| Cỡ | 512×640 (cỡ pilot Wan), nền `#8C96A8` |
| Ví dụ đã có | `D:\AI\poc-2026-11-28\11-wan-video\inputs\B_teapot_81001.png` (thỏ B ôm ấm trà) |

Prompt Qwen, đầu vào `tho-b-cat.png`:

```text
The bunny now <ĐỘNG TÁC, ví dụ: holds a small round teapot in both front paws in front of its tummy, the spout pointing to the viewer's right>. The <DỤNG CỤ> is small, about the size of the bunny's head, painted in the same watercolor style with the same thin brown-plum ink line. Keep exactly the same bunny: same pose of body, head, ears and feet, same face, same eyes, same blush, same colours, same size and position in the image. Keep exactly this painting: same soft watercolor texture and paper grain, never a thick sticker outline, no white border. Plain flat muted blue-grey background, nothing else, no shadow.
```

## THO-10 … THO-14 — Hoạt ảnh cơ bản (loại E)

| Mã | Động tác | Khung | Độ dài | Lặp | Prompt Wan (dòng nội dung) |
|---|---|---|---|---|---|
| THO-10 | Đứng thở, chớp mắt | 8 | 1,6 s | có | `the bunny breathes softly, its tummy rises a little, it blinks once, ears sway very slightly` |
| THO-11 | Làm việc (mỗi trạm một clip) | 10–12 | 1,2–1,5 s | có | theo `tram.md` cột "Thỏ làm gì" |
| THO-12 | Đi dạo 3/4 | 8 | 0,8 s | có | đầu vào THO-02: `the bunny hops forward slowly in place, small soft hops, feet leave the ground a little` |
| THO-13 | Ngủ (zzz là hạt, không vẽ) | 6 | 2 s | có | `the bunny sits, eyes closed, sleeping, breathing slowly` |
| THO-14 | Vui khi nhận thưởng | 10 | 0,8 s | không | `the bunny bounces once happily with paws up, then lands` |

Prompt âm chung cho Wan:

```text
camera movement, zoom, pan, cut, lighting change, background change, extra characters, deformation, melting, extra limbs, flicker, text, watermark
```

Cài đặt: Wan 2.2 I2V 14B fp8 + LoRA lightx2v 4 bước, 512×640, 33 khung, `WanFirstLastFrameToVideo` (khung đầu = khung cuối) cho clip lặp; THO-14 chỉ khung đầu. Hậu kỳ theo `quy-trinh.md` loại E. Unity: `.anim` đổi sprite, Animator tham số `Work` như `RabbitActor` hiện có.

Gate riêng cho hoạt ảnh: xem chậm 8 khung cạnh nhau trên một tấm; mặt, mắt, màu lông không trôi; vân màu nước không nhấp nháy khi chạy lặp 10 lần (GIF xem trước, ✅ chế độ nhẹ).
