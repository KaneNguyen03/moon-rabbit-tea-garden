# Epic: Đồ hoạ và giao diện

> **Layer**: Presentation
> **GDD**: design/gdd/mo-rong-vuon-va-ban-do.md (cảnh vườn), design/gdd/mua-va-le-hoi.md (mưa, ngày đêm); chuẩn hình design/art/art-bible.md
> **Architecture Module**: Game (`Game/UI`, `GardenScreen`, `SceneOverlays`, khung thẻ, phông chữ); Core giữ nguyên
> **Status**: In Progress
> **Stories**: 3 trong sprint 2 — xem bảng Stories

## Overview

Làm cho vườn 2D hiện tại sắc, đọc rõ và đúng art bible trong khi cảnh 2.5D đang dựng, và chuẩn bị giao diện cho bản 2.5D. Gồm: lớp phủ theo giờ và thời tiết (#168, #187, #198, #212), chồng lấn HUD và sheet (#170, #184, #193, #196), bố cục vườn đầu game (#169), khung thẻ 9-slice và phông chữ (#142, #143), vẽ lại trạm và cảnh nền (#131–#141), hình 2.5D còn thiếu (#163, #164).

Kế hoạch UI art cho bản 2.5D (art bible theo thỏ B, spec từng hình, quy trình với người thiết kế) là [docs/ke-hoach-ui-art.md](../../../docs/ke-hoach-ui-art.md) (#215, gộp ở PR #223, cùng [ADR-0008](../../../docs/architecture/adr-0008-hinh-2-5d-theo-tho-b.md), Accepted 29/11); epic này **dẫn tới** kế hoạch đó, không chép. Cảnh 2.5D (đất, camera, billboard, ánh sáng, hậu kỳ, hiệu năng) ở epic riêng [Vườn 2.5D](../vuon-2-5d/EPIC.md).

## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|------------------|-------------|
| ADR-0005: Hướng 2.5D | Hình 2D màu nước giữ nguyên, đứng thẳng trên đất 3D | MEDIUM |
| ADR-0002: ScriptableObject data | Hình trạm, đồ lấy từ dữ liệu | LOW |
| ADR-0001: Core thuần C# | Luật không đổi khi đổi hình | LOW |

## GDD Requirements

Chưa có TR-ID (`docs/architecture/tr-registry.yaml` chưa dựng). Yêu cầu tạm lấy từ art bible mục 4 ("Ảnh phải sắc, không mờ đục"), `SceneOverlays.Budget = 2` (tối đa hai lớp phủ toàn màn) và tiêu chí của từng issue.

## Stories

| Story | Issue | Title | Type | Status |
|-------|-------|-------|------|--------|
| [story-212](story-212-lop-sang-ban-ngay.md) | #212 | Lớp sáng ban ngày không làm vườn 2D trắng đục | Visual/Feel | Complete |
| [story-198](story-198-lop-mua-ban-ngay.md) | #198 | Lớp mưa ban ngày không làm vườn 2D trắng đục | Visual/Feel | Complete |
| [story-222](story-222-co-chu-vung-cham.md) | #222 | Cỡ chữ và vùng chạm theo pt thật | UI | Complete |
| [story-169](story-169-bo-cuc-vuon-dau.md) | #169 | Bố cục vườn đầu game | Visual/Feel | In Progress |
| [story-270](story-270-den-theo-gio.md) | #270 | Đèn bật dần lúc chiều, tắt dần lúc sáng | Visual/Feel | Complete |
| [story-221](story-221-den-roi-huong-dan.md) | #221 | Khung hướng dẫn: đèn rọi tròn và vòng sáng thở | UI | Complete |
| [story-306](story-306-den-roi-khi-bi-che.md) | #306 | Đèn hướng dẫn chỉ đường ra khi thứ cần chạm bị che | UI | In Progress |

Issue còn lại của epic chưa có story file: chỉ tạo khi vào sprint (`docs/studio/HUONG-DAN-STUDIO.md` §3).

## Definition of Done

- Mỗi story qua `/story-done`; PR gộp khi CI xanh và QA Opus độc lập ghi `Verdict: APPROVED` (mẫu `docs/studio/brief-qa.md`, PR #210)
- Ảnh trước/sau của builder ở `docs/anh/po-<số issue>/`, của QA ở `docs/anh/qa/<số issue>/`; `visual-critic-gate` APPROVED do QA chấm
- `python3 -I tools/conventions.py` không tăng baseline; `tools/test.sh --changed` xanh
