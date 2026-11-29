# ADR-0008: Hình 2.5D làm lại theo thỏ B: thỏ là khung sprite từ video thay rig PSB, hình đứng có mipmap, thỏ to hơn bằng khoảng cách camera, giống thỏ đổi màu theo dữ liệu

## Status

Accepted

> Đề xuất 28/11 (kế hoạch UI art #215, PR #223). Chủ dự án duyệt ngày 29/11/2026, mục 9 của danh sách câu hỏi, nguyên văn: "Duyệt ADR-0008 (đổi các quyết định 2.5D cũ cho hợp kế hoạch mới)? → Duyệt". Cùng ngày chủ dự án chốt Q1, Q6, Q7 và Q5 ("Đồng ý (đề xuất)") của `docs/ke-hoach-ui-art.md` §3; Q2 chưa hỏi.
>
> **Ngoại lệ với bước 3 của `/architecture-decision accept`** (`.claude/skills/architecture-decision/references/0-accept.md`): bước đó không cho duyệt một ADR khi ADR nó phụ thuộc còn Proposed, và ADR-0007 vẫn Proposed. Duyệt vẫn an toàn vì: (1) ADR này thay chính mục 2, 9, 11 của ADR-0007, nên không dựa vào chúng; (2) nó chỉ dựa vào các mục design đã duyệt 26/11 (mục 3, 4, 6, 7, cách đặt chân của mục 11, mục 12); (3) chủ dự án duyệt trực tiếp, đúng quyền duyệt của `.claude/skills/architecture-decision/CONTRACT.md`. Việc còn lại: chủ dự án duyệt ADR-0007 (#258); khi đó bỏ đoạn ngoại lệ này.
> - **Có hiệu lực ngay:** mục 1 (khung sprite), mục 2 (vẽ lại), mục 5 (mipmap + Trilinear sau khi tràn màu mép 8 px; A/B pha 0 chỉ quay về ADR-0007 mục 11 nếu ảnh xấu hơn).
> - **Mục 3:** duyệt hướng (thỏ to hơn bằng giảm `DefaultDistance`, giữ FOV, nghiêng, `rabbitMetres`). Số px và `DefaultDistance` chốt ở Q2 sau khung Unity; tới lúc đó code giữ 35 m.
> - **Mục 4:** có hiệu lực từ 29/11 (Q5, chủ dự án: "Đồng ý (đề xuất)"): các giống dùng chung hoạt ảnh của thỏ B, lông đổi màu theo dữ liệu (shader + mặt nạ lông, phương án (b)); phụ kiện qua `SpriteLibrary` (phương án (a)); giống có bóng dáng khác rõ (ví dụ tai cụp) có clip riêng theo #164 (phương án (a)); chân dung UI vẽ riêng từng giống. Luật 2 của `CLAUDE.md` đã sửa cho khớp.
> - Mục nào chưa có hiệu lực thì ADR-0005, ADR-0006 và phần design đã duyệt của ADR-0007 vẫn áp dụng.

## Date

2026-11-28

## Decision Makers

Đề xuất: session kế hoạch UI art (#215). Duyệt: chủ dự án.

## Summary

Kế hoạch UI art (#215) đổi chuẩn phong cách sang thỏ B (thỏ mochi màu nước, chủ dự án chọn 28/11), làm lại khoảng 280 hình và thay hoạt ảnh rig PSB bằng khung sprite cắt từ video. Những việc đó đi ngược bốn chỗ đã chốt: ADR-0005 (thỏ chỉ là PSB + Animator; dùng lại toàn bộ hình màu nước hiện có), ADR-0006 (khoảng cách camera mặc định 35 m), ADR-0007 (mục 2: thỏ khoảng 110 px; mục 9: ánh xạ giống → rig; mục 11: hình đứng Bilinear không mipmap) và luật 2 của `CLAUDE.md` (đổi da bằng `SpriteLibrary` + `SpriteResolver`). ADR này ghi từng chỗ sửa, lý do và phương án thay thế, để không phần code nào (#146, #132, #220) làm theo kế hoạch mà lệch ADR đã duyệt.

ADR-0007 lên `main` nguyên văn từ bản `da226fb` của nhánh `backup/agent-146-wip` (#245, PR #248); code billboard nó mô tả vẫn chỉ ở nhánh đó. ADR này dẫn tới số mục của bản đó.

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6000.6.10f1, URP 17.6.0, `com.unity.2d.animation` 16.0.1 |
| **Domain** | Rendering (lọc ảnh, nén), Animation (clip đổi sprite), Camera |
| **Layer** | Presentation; `CameraSpec` ở Core (ADR-0006) |
| **Knowledge Risk** | MEDIUM: mipmap + Preserve Coverage với alpha clip trên billboard và ASTC 4×4/6×6 trên WebGL chưa thử trên bản này; `docs/engine-reference/unity/VERSION.md` không có nguồn cho 6000.6 |
| **Post-Cutoff APIs Used** | Không. `SpriteRenderer.sprite` theo khoá `.anim`, `TextureImporter` mipmap/filter/`mipMapsPreserveCoverage` là API cũ |
| **Verification Required** | A/B lọc ảnh ở pha 0 (`docs/ke-hoach-ui-art.md` §9 lệnh 2); khung đo thỏ sau khi đổi `DefaultDistance`; bộ nhớ và nén đo ở #149 |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-0002, ADR-0005, ADR-0006 (Accepted); ADR-0007 (Proposed, trên `main` từ PR #248) chỉ ở các mục design đã duyệt 26/11 (mục 3, 4, 6, 7, cách đặt chân của mục 11, mục 12). ADR này thay mục 2, 9, 11 của ADR-0007, nên không dựa vào phần chưa duyệt của nó |
| **Amends** | ADR-0005 mục Implementation Guidelines và Validation Criteria; ADR-0006 Decision 1 (`CameraSpec`: khoảng cách mặc định 35 m) và Decision 3 (zoom là khoảng cách, `distance = DefaultDistance × 0,83 / zoom2D`); ADR-0007 mục 2, 9, 11 |
| **Blocks** | Pha 1 của kế hoạch (code billboard thỏ B ở #146, #220) theo mục 1, 2, 5 từ 29/11; số đo thỏ chờ Q2 (mục 3); pha 5 và 7 (hoạt ảnh, giống) theo mục 4 từ 29/11 |

## Decision

1. **Thỏ là khung sprite, không phải rig PSB** (sửa ADR-0005 "thỏ chỉ là PSB + Animator", ADR-0007 mục 9). Chủ dự án bác việc cắt mảnh rig từ thỏ vẽ ("Vẽ kiểu đó là chết"). Mỗi động tác của thỏ là 8–12 sprite cắt từ video Wan 2.2. Unity: `SpriteRenderer` (vẫn như ADR-0007 mục 3) + Animator + `.anim` đổi `sprite` theo khoá. Luật 1 của `CLAUDE.md` vẫn giữ: không di chuyển tay chân bằng C#. Rig PSB Cream giữ cho tới khi thỏ B qua gate ở pha 1; xoá rig là một PR riêng.
2. **Vẽ lại thay vì dùng lại** (sửa ADR-0005 "dùng lại toàn bộ hình màu nước"). Hình hiện có lẫn nhiều kiểu nét (bảng kiểm kê của PR #171: nét 1,9–7,3 px, có hình vector). Mọi hình 2.5D vẽ lại theo `docs/art-bible.md` mục 13. Hình 2D cũ giữ cho bản 2D đang phát hành.
3. **Thỏ to hơn bằng khoảng cách camera** (sửa ADR-0006 Decision 1 và Decision 3, ADR-0007 mục 2, chờ Q2). Con số đổi là `DefaultDistance` trong `CameraSpec` (Decision 1, ScriptableObject cài đặt camera); công thức zoom của Decision 3 giữ, nên ba mức zoom đi theo khoảng cách mới. ADR-0007 mục 2 tính thỏ 1,15 m khoảng 110 px ở 35 m. Đề xuất 150–170 px, đạt bằng cách giảm khoảng cách mặc định (khoảng 23–26 m, tính lại khi có khung chụp), giữ FOV 25°, nghiêng 40°, `rabbitMetres` và bảng tỉ lệ. Hệ quả: khung nhìn hẹp hơn nên thấy ít ô đất hơn; ba mức zoom 2D và ngưỡng nhãn #135 phải tính lại trong `CameraSpec`; test `GardenFramingTests` (Core, trên `main`) và `Garden25DStandTests` (≈ 110 px; hiện chỉ có trên nhánh `backup/agent-146-wip`, cùng ADR-0007) đổi số. Phương án khác: giữ 35 m và chấp nhận 110 px (VERDICT spike chê thỏ quá nhỏ), hoặc tăng `rabbitMetres` (ADR-0007 mục 8 cho phép, nhưng thỏ lấn lưới 1 m).
4. **Giống thỏ** (lệch luật 2 cũ của `CLAUDE.md`; Q5 chốt 29/11, luật 2 đã sửa). Luật 2 đổi da bằng `SpriteLibrary` + `SpriteResolver`. Với khung sprite từ video, mỗi giống cần cả bộ khung của mọi động tác: 76 giống × khoảng 20 clip × 10 khung. Hai phương án:
   - (a) **Theo luật 2:** mỗi giống một `SpriteLibraryAsset` có cùng nhãn khung, `SpriteResolver` đổi theo giống. Đúng luật nhưng phải sinh khung cho từng giống; chỉ khả thi cho vài giống đầu (#164).
   - (b) **Đổi màu theo dữ liệu:** một bộ khung thỏ B + mặt nạ lông, shader tô màu lông theo bảng màu của giống (ScriptableObject, ADR-0002). Phụ kiện và mũ vẫn qua `SpriteLibrary`. Lệch luật 2 ở phần lông; cần chủ dự án duyệt và sửa luật 2 trong `CLAUDE.md` nếu chọn.
   - Đề xuất: (b) cho lông, (a) cho phụ kiện, và (a) cho giống có dáng khác hẳn (tai cụp). Chủ dự án đồng ý đề xuất này 29/11 (Q5). Giống tai cụp có video Wan và clip riêng ở #164 (mục 3 của issue đó); giống chỉ khác màu lông, đốm và phụ kiện không có video riêng.
5. **Lọc ảnh hình đứng** (sửa ADR-0007 mục 11; pha 0 chụp A/B để kiểm lại). Bật mipmap + Trilinear sau khi tràn màu mép 8 px vào vùng trong suốt. Lý do: nét thỏ B khoảng 1 px trên màn, hình thu hơn 3 lần, không mipmap sẽ chập chờn khi kéo; viền răng cưa tối của A/B 27/11 đến từ mép chưa tràn màu. Nếu A/B cho kết quả xấu hơn thì giữ ADR-0007 mục 11.

## Performance Implications

- **Memory (mipmap, mục 5):** chuỗi mipmap thêm khoảng 33 % bộ nhớ cho mỗi texture có mipmap (1 + 1/4 + 1/16 + … ≈ 4/3). Ước: một hình đứng 448×448 ASTC 6×6 (trạm, đồ) khoảng 88 KiB lên khoảng 117 KiB; một khung thỏ 448×448 ASTC 4×4 (thỏ và UI dùng 4×4, `docs/anh/asset-spec/quy-trinh.md` §5) 196 KiB lên khoảng 261 KiB; một atlas 2048×2048 ASTC 4×4 4 MiB lên khoảng 5,3 MiB. Ngân sách tổng đo ở #149.
- **Memory (khung sprite, mục 1):** khoảng 20 clip × 10 khung = 200 khung 448 px. Một atlas 2048 chứa 16 khung 448 px (ít hơn một chút nếu cần lề), nên cần **khoảng 10–13 atlas**: 40–52 MiB nếu tất cả nằm trong bộ nhớ không mipmap, 53–69 MiB có mipmap. Đó là quá nhiều cho máy yếu ở #149, nên hai cách giảm là bắt buộc:
  - **Nạp clip theo trạm:** mỗi trạm chỉ nạp clip làm việc của nó (THO-11) khi trạm hiện trên khung, cộng các clip chung (thở, đi, ngủ, vui). Một clip 10 khung 448 px khoảng 2,6 MiB có mipmap. Cách nạp (Addressables hay `Resources` theo trạm) chốt ở #149.
  - **Khung hoạt ảnh khoảng 256 px mỗi chiều cao thỏ** thay 448: vẫn trên cỡ hiện 150–170 px của Q2, nên không phóng to. Một atlas 2048 chứa 64 khung, 200 khung vừa 4 atlas, khoảng 17 MiB có mipmap cho cả bộ; một clip 10 khung khoảng 0,8 MiB. Hình thỏ đứng yên và chân dung giữ 448.
  - **Mặt nạ lông (mục 4b):** mỗi khung có một mặt nạ lông cùng vị trí. Mặt nạ đủ cỡ ASTC 4×4 nhân đôi bộ khung 256 px: khoảng **33 MiB** có mipmap cho cả bộ, khoảng 1,7 MiB mỗi clip 10 khung (hình + mặt nạ). Hai cách giảm: mặt nạ **nửa độ phân giải** (128 px mỗi chiều cao thỏ; lông là mảng lớn, mép mềm) thêm khoảng 4 MiB, tổng khoảng 21 MiB; hoặc **gói mặt nạ vào một kênh**: bốn khung mặt nạ chung một texture RGBA, mỗi khung một kênh, cũng thêm khoảng 4 MiB, nhưng có hai cái giá: ASTC nén chung bốn kênh trong một khối nên kênh này lem sang kênh kia (mép mặt nạ kém hơn nén một mặt nạ riêng), và mỗi sprite cần thêm dữ liệu cho shader biết kênh nào và toạ độ UV nào là mặt nạ của nó (vì khung màu và khung mặt nạ không còn cùng vị trí trong atlas). Gộp cả hai thì thêm khoảng 1 MiB. Cách chọn đo ở #149.
  - Đổi màu theo dữ liệu (mục 4b) giữ một bộ khung cho mọi giống; phương án (a) nhân các số trên theo số giống có clip riêng (tai cụp, #164).
- **GPU:** mipmap giảm cache miss và nhấp nháy khi hình thu nhỏ; Trilinear đắt hơn Bilinear một ít. Shader đổi màu lông thêm một lần đọc mặt nạ mỗi điểm ảnh của thỏ.
- **CPU:** clip đổi sprite qua Animator, không thêm `Update()`; không đổi so với rig.
- **Camera gần hơn (mục 3):** thấy ít ô đất hơn, ít billboard trong khung hơn, nên draw call không tăng.

## Alternatives Considered

- **Giữ mọi ADR, chỉ làm hình mới theo kiểu cũ (rig PSB, thỏ Kem):** không theo lựa chọn thỏ B của chủ dự án, và đường cắt mảnh rig đã bị bác.
- **Sửa ADR-0005/0007 trực tiếp:** lúc viết (28/11) ADR-0007 chưa vào `main` và các mục ở đây còn chờ quyết định; một ADR riêng cho phép duyệt từng mục và giữ ADR-0005/0006 nguyên văn đã duyệt.

## Consequences

- Code #146 và #220 phải đọc ADR này: mục 1, 3 đổi cách dựng thỏ và test.
- `GardenStandSettings.rigs` (ADR-0007 mục 9) thành ánh xạ giống → bộ khung + bảng màu lông (Q5 chọn (b)).
- Hai đường hình song song (2D cũ, 2.5D mới) cho tới khi 2.5D thay bản 2D.

## Validation Criteria

- Mỗi mục có một quyết định ghi trong `docs/ke-hoach-ui-art.md` §3 hoặc kết quả A/B ở `docs/anh/asset-spec/`.
- Khi mục 1 thực hiện: `grep -rE "Mathf\.(Sin|Lerp)" Assets/VuonTra/Game/Rabbit25D` rỗng; `tools/conventions.py` không tăng baseline.
- Khi mục 3 thực hiện: khung `145-sau` (hoặc khung pha 1) đo thỏ trong ± 10 % số đã chốt.

## Related

ADR-0005, ADR-0006, ADR-0007, `CLAUDE.md` luật 1–2, `docs/ke-hoach-ui-art.md`, `docs/art-bible.md` mục 11, 15, 20, #146, #164, #220.
