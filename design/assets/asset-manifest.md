# Asset Manifest

> Last updated: 2026-11-29

> **28/11:** kế hoạch làm lại toàn bộ hình theo thỏ B (`docs/ke-hoach-ui-art.md`, #215). Spec mới ở `docs/anh/asset-spec/` với mã THO-, DAT-, DE-, TRAM-, CN-, DEN-, HAT-, UI-K-, UI-B- (khoảng 280 hình tĩnh, 20 clip). Mỗi hình nhận ghi vào bảng dưới cùng mã mới, seed, workflow, giấy phép, người duyệt. ASSET-001…018 bên dưới là lịch sử; hình nào bị thay ghi mã mới bên cạnh.

## Progress Summary

| Total | Needed | In Progress | Done | Approved |
|-------|--------|-------------|------|----------|
| 18 | 1 | 0 | 17 | 0 |

## Assets by Context

### System: Ba trạm mẫu và thỏ billboard (#146)
| Asset ID | Name | Category | Status | Spec File |
|----------|------|----------|--------|-----------|
| ASSET-001 | Thỏ Cream billboard (rig 2D) | Sprite | Done | design/assets/specs/tram-mau-25d-assets.md |
| ASSET-002 | Quầy trà sữa trăng (một hình, bỏ trạng thái) | Sprite | Done (docs/anh/po-146) | design/assets/specs/tram-mau-25d-assets.md |
| ASSET-003 | Món trà sữa | Sprite | Done (đã có Art/Final) | design/assets/specs/tram-mau-25d-assets.md |
| ASSET-004 | Luống chè và giỏ: trạng thái | Sprite | Done (docs/anh/po-146) | design/assets/specs/tram-mau-25d-assets.md |
| ASSET-005 | Bó lá chè | Sprite | Done (docs/anh/po-146) | design/assets/specs/tram-mau-25d-assets.md |
| ASSET-006 | Ấm trà sương: trạng thái (thay bản có hơi vẽ chết) | Sprite | Done (docs/anh/po-146) | design/assets/specs/tram-mau-25d-assets.md |
| ASSET-007 | Chén trà trên đĩa | Sprite | Done (đã có Art/Final) | design/assets/specs/tram-mau-25d-assets.md |
| ASSET-008 | Hạt ba trạm (Shuriken) | VFX | Done (docs/anh/po-146) | design/assets/specs/tram-mau-25d-assets.md |

### System: Ánh sáng và bóng (#147)
| Asset ID | Name | Category | Status | Spec File |
|----------|------|----------|--------|-----------|
| ASSET-009 | Đèn lồng cột (tắt + lớp giấy sáng) | Sprite | Done (docs/anh/po-147) | design/assets/specs/anh-sang-25d-assets.md |
| ASSET-010 | Quầng sáng đèn | VFX | Done (docs/anh/po-147) | design/assets/specs/anh-sang-25d-assets.md |
| ASSET-011 | Vũng sáng đèn trên cỏ | VFX | Done (docs/anh/po-147) | design/assets/specs/anh-sang-25d-assets.md |
| ASSET-012 | Bóng elip dưới chân | Sprite | Done (docs/anh/po-147) | design/assets/specs/anh-sang-25d-assets.md |
| ASSET-013 | Đèn đá | Sprite | Done (đã có Art/Final/decor_den-da.png) | design/assets/specs/anh-sang-25d-assets.md |

### System: Trời, viền xa và HUD (#148)
| Asset ID | Name | Category | Status | Spec File |
|----------|------|----------|--------|-----------|
| ASSET-014 | Bầu trời đêm (ba lớp) | Environment | Done (docs/anh/po-148) | design/assets/specs/troi-hud-25d-assets.md |
| ASSET-015 | Dải rừng và đồi xa | Environment | Done (docs/anh/po-148) | design/assets/specs/troi-hud-25d-assets.md |
| ASSET-016 | Cây cụm viền đảo (dùng chung #137, #146) | Sprite | Needed | design/assets/specs/troi-hud-25d-assets.md |
| ASSET-017 | Vân giấy (Multiply) | VFX | Done (docs/anh/po-148) | design/assets/specs/troi-hud-25d-assets.md |
| ASSET-018 | Dải tối sau HUD | UI | Done (docs/anh/po-148) | design/assets/specs/troi-hud-25d-assets.md |

## Mô hình AI dùng để sinh hình (giấy phép, kiểm 29/11/2026)

Mọi hình 2.5D mới (`docs/anh/asset-spec/`) sinh bằng các tệp dưới, trên PC ở `D:\AI\downloads\models\`. Mỗi tệp được so tên và số byte với tệp trong kho phát hành trên Hugging Face. Giấy phép đọc từ thẻ mô hình của kho đó. Mọi giấy phép dưới cho dùng thương mại. Đây là cách đọc của nhóm, không phải tư vấn pháp lý; chi tiết và trích dẫn ở `docs/anh/asset-spec/quy-trinh.md` §6.

- **SDXL** theo CreativeML Open RAIL++-M:
  - Dùng thương mại được, nhưng không được dùng cho 11 mục cấm ở Attachment A (cuối [`LICENSE.md`](https://huggingface.co/stabilityai/stable-diffusion-xl-base-1.0/blob/main/LICENSE.md)). Mục 8 (khai thác điểm yếu của người chơi nhỏ tuổi) là mục cần soi khi hình dùng cho cửa hàng, quà và ưu đãi.
  - Về ảnh sinh ra, Stability không đòi quyền (đoạn 6). Người dùng chịu trách nhiệm về ảnh và mọi cách dùng sau đó, và không cách dùng nào được trái giấy phép. Giấy phép không xác nhận ai có quyền tác giả với ảnh.
- **LoRA màu nước và IP-Adapter SDXL:** tệp LoRA là Apache-2.0, nhưng cả hai là mô hình phái sinh của SDXL. Mọi lượt sinh qua SDXL, có hay không có chúng, đều chịu Attachment A.
- **Không phân phối trọng số:** game không phát hành trọng số mô hình, nên điều kiện khi phân phối (đoạn 4 và câu cuối đoạn 5) hiện không áp dụng.
 Công cụ chạy: ComfyUI portable 0.46, nút `ComfyUI_IPAdapter_plus`, `ComfyUI_BiRefNet_ll`. Chi tiết quy trình: `docs/anh/asset-spec/quy-trinh.md` §6.

| Tệp (dưới `models/`) | Byte | Kho phát hành | Tệp khớp trong kho | Giấy phép |
|---|---|---|---|---|
| `checkpoints/sd_xl_base_1.0.safetensors` | 6938078334 | `stabilityai/stable-diffusion-xl-base-1.0` | `sd_xl_base_1.0.safetensors` | CreativeML Open RAIL++-M |
| `loras/watercolor_v1_sdxl.safetensors` | 11860808 | `ostris/watercolor_style_lora_sdxl` | `watercolor_v1_sdxl.safetensors` | Apache-2.0 (tệp); dùng cùng SDXL nên chịu Attachment A |
| `ipadapter/ip-adapter-plus_sdxl_vit-h.safetensors` | 847517512 | `h94/IP-Adapter` | `sdxl_models/ip-adapter-plus_sdxl_vit-h.safetensors` | Apache-2.0 |
| `clip_vision/CLIP-ViT-H-14-laion2B-s32B-b79K.safetensors` | 2528373448 | `h94/IP-Adapter` | `models/image_encoder/model.safetensors` (CLIP gốc `laion/CLIP-ViT-H-14-laion2B-s32B-b79K`, MIT) | Apache-2.0 |
| `BiRefNet/General.safetensors` | 444473596 | `ZhengPeng7/BiRefNet` | `model.safetensors` | MIT |
| `diffusion_models/qwen_image_edit_2511_fp8mixed.safetensors` | 20533762817 | `Comfy-Org/Qwen-Image-Edit` | `split_files/diffusion_models/qwen_image_edit_2511_fp8mixed.safetensors` (gốc `Qwen/Qwen-Image-Edit-2511`, Apache-2.0) | Apache-2.0 |
| `text_encoders/qwen_2.5_vl_7b_fp8_scaled.safetensors` | 9384670680 | `Comfy-Org/Qwen-Image` | `split_files/text_encoders/qwen_2.5_vl_7b_fp8_scaled.safetensors` (gốc `Qwen/Qwen2.5-VL-7B-Instruct`, Apache-2.0) | Apache-2.0 |
| `vae/qwen_image_vae.safetensors` | 253806246 | `Comfy-Org/Qwen-Image` | `split_files/vae/qwen_image_vae.safetensors` | Apache-2.0 |
| `loras/Qwen-Image-Edit-2511-Lightning-4steps-V1.0-bf16.safetensors` | 849608296 | `lightx2v/Qwen-Image-Edit-2511-Lightning` | cùng tên | Apache-2.0 |
| `diffusion_models/wan2.2_i2v_high_noise_14B_fp8_scaled.safetensors` | 14294742832 | `Comfy-Org/Wan-2.2` | `split_files/diffusion_models/` cùng tên (gốc `Wan-AI/Wan2.2-I2V-A14B`, Apache-2.0) | Apache-2.0 |
| `diffusion_models/wan2.2_i2v_low_noise_14B_fp8_scaled.safetensors` | 14294742832 | `Comfy-Org/Wan-2.2` | `split_files/diffusion_models/` cùng tên | Apache-2.0 |
| `diffusion_models/wan2.2_ti2v_5B_fp16.safetensors` | 9999658848 | `Comfy-Org/Wan-2.2` | `split_files/diffusion_models/` cùng tên (gốc `Wan-AI/Wan2.2-TI2V-5B`, Apache-2.0) | Apache-2.0 |
| `loras/wan2.2_i2v_lightx2v_4steps_lora_v1_high_noise.safetensors` | 1226977424 | `Comfy-Org/Wan-2.2` | `split_files/loras/` cùng tên (gốc `lightx2v/Wan2.2-Lightning`, Apache-2.0) | Apache-2.0 |
| `loras/wan2.2_i2v_lightx2v_4steps_lora_v1_low_noise.safetensors` | 1226977424 | `Comfy-Org/Wan-2.2` | `split_files/loras/` cùng tên | Apache-2.0 |
| `text_encoders/umt5_xxl_fp8_e4m3fn_scaled.safetensors` | 6735906897 | `Comfy-Org/Wan-2.2` | `split_files/text_encoders/` cùng tên (gốc `google/umt5-xxl`, Apache-2.0) | Apache-2.0 |
| `vae/wan2.2_vae.safetensors` | 1409400960 | `Comfy-Org/Wan-2.2` | `split_files/vae/` cùng tên | Apache-2.0 |
| `vae/wan_2.1_vae.safetensors` | 253815318 | `Comfy-Org/Wan-2.2` | `split_files/vae/` cùng tên | Apache-2.0 |

## Hình mẫu pha 0 (A/B nét, chưa nhập vào `Assets/`)

Ảnh, prompt, seed, workflow và kết quả cổng nét nằm cạnh nhau ở `docs/anh/pha0/luot3/chon/`. Người duyệt: chủ dự án (bảng lượt 3, 29/11). Nguồn: AI sinh (SDXL + LoRA + IP-Adapter, rồi Qwen-Image-Edit thin trace, cắt bằng BiRefNet), theo các mô hình ở bảng trên.

| Mã | Tệp | Cỡ | Cổng nét | visual-critic-gate | Ghi chú |
|---|---|---|---|---|---|
| TRAM-01 | `tram-am-tra_B_141003.png` | 448 px (1,0 thỏ) | PASS 3,0 px, phủ 78 % | APPROVED | bếp do Qwen thêm |
| DEN-02 | `den-da_B_143001_recolour_75003.png` | 360 px (0,8 thỏ) | PASS 2,98 px, phủ 94 % | REJECTED (vân nứt, `quy-trinh.md` §3) | đá đổi màu bằng Qwen có mặt nạ; vẽ lại ở pha 2 |
| CN-01 | `cay_B_142109_xanh.png` | 1256 px (2,8 thỏ) | PASS 4,0 px, phủ 73 % | APPROVED | tán đổi màu bằng script |
