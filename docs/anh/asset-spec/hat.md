# Kết cấu hạt (Shuriken)

Loại F trong `quy-trinh.md`. Chuẩn: luật 3 của `CLAUDE.md` (VFX chỉ bằng `ParticleSystem`), art bible mục 13 (không vẽ dính vào hình). Issue: #136. Danh sách hạt, màu, giới hạn số hạt: #136 (tối đa 12 hạt mỗi trạm, 150 cả màn).

Mọi kết cấu ở **một tấm** `Art/Vfx/hat_tam.png` 512×512, lưới 4×4 ô 128 px, màu trắng xám để Shuriken tô theo bảng màu (Texture Sheet Animation, chế độ Sprites hoặc Grid). Mép mềm, không viền. Hầu hết vẽ bằng script (✅ chế độ nhẹ); lá và cánh hoa có thể sinh bằng SDXL ở cỡ lớn rồi thu nhỏ.

| Mã | Ô | Hình | Cách làm | Màu Shuriken | Dùng ở |
|---|---|---|---|---|---|
| HAT-01 | 0 | giọt hơi mềm, loang màu nước | script (nhiễu + làm mờ) | `Paper` alpha 0,5 | ấm trà, nồi, lò |
| HAT-02 | 1 | chấm tròn mềm | script | `Paper`, `Lantern` | bụi bột, tàn lửa, đom đóm |
| HAT-03 | 2 | lá chè nhỏ | SDXL loại A, thu nhỏ | `#6FBF8A` | luống chè, gió |
| HAT-04 | 3 | cánh hoa tròn | SDXL loại A, thu nhỏ | `#F6A5B8` | cối hoa, sen, bụi hoa |
| HAT-05 | 4 | sao bốn cánh mềm | script | `#FFC866` | bình sao, đài sao, thưởng |
| HAT-06 | 5 | chữ "z" vẽ tay | vẽ bằng nét Baloo 2 rồi làm mềm (script) | `Paper` | thỏ ngủ (thay bong bóng "zzz" UI) |
| HAT-07 | 6 | vòng gợn nước | script | `Paper` alpha 0,4 | ao, suối, sen, thuyền |
| HAT-08 | 7 | bọt tròn | script | `#F6A5B8` pha `Paper` | nồi mứt |
| HAT-09 | 8 | khói mềm | script | `#A79FB0` alpha 0,4 | tổ ong (quạt khói), lò |
| HAT-10 | 9 | hạt thóc | script | `#E3C27A` | ruộng nếp |
| HAT-11 | 10 | nốt nhạc nhỏ | script | `Paper` | thỏ vui, chuông |
| HAT-12 | 11 | tim nhỏ | script | `#F6A5B8` | thỏ được vuốt, điều ước (#177) |

Nhập: Default, Clamp, mipmap bật, Alpha Is Transparency. Giảm chuyển động: Shuriken tắt hạt nền, giữ hạt phản hồi một nhịp.
