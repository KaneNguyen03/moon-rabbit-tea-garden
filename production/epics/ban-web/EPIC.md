# Epic: Bản web

> **Layer**: Platform
> **GDD**: không có GDD riêng; bản web chạy cùng luật và màn hình như bản Mac/mobile
> **Architecture Module**: `Assets/WebGLTemplates/VuonTra`, `ProjectSettings`, cấu hình ảnh (`.meta`), `Game/UI` (CanvasScaler, phông chữ)
> **Status**: In Progress
> **Stories**: 1 trong sprint 2

## Overview

Bản web ở GitHub Pages (https://kanenguyen03.github.io/moon-rabbit-tea-garden/) là nơi chủ project và người chơi thử mở nhanh nhất. Đã gộp: WebGPU kèm dự phòng WebGL 2 (#167), trang dự phòng cho trình duyệt cũ (#181). Đang mở: bản web mờ (#200, PR #201 sửa phần template). Việc tiếp theo của epic: ảnh UI có mipmap, chữ nhỏ nhất ≥ 12 px CSS, phông đậm thật, bỏ nén ảnh còn dùng (các mục còn lại của #200).

## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|------------------|-------------|
| ADR-0001: Core thuần C# | Bản web không có luật riêng | LOW |

Chưa có ADR cho nền tảng web (WebGPU/WebGL 2, DPR, kích thước canvas). `/architecture-decision` nên ghi quyết định DPR và canvas sau khi PR #201 được kiểm bằng trình duyệt.

## Stories

| Story | Issue | Title | Type | Status |
|-------|-------|-------|------|--------|
| [story-200](story-200-ban-web-mo.md) | #200 | Bản web sắc: canvas khớp pixel, DPR thật, UI không nhoè | Visual/Feel | In Progress |

## Definition of Done

- Ảnh chụp bản web thật trên trình duyệt (WebGPU và WebGL 2) trước/sau, cùng kích thước khung; `visual-critic-gate` APPROVED do QA chấm
- `tools/test.sh 'WebGraphicsTests|BuildSettingsTests'` xanh (filter vùng `web` của `tools/test-areas.tsv`); `python3 -I tools/conventions.py` không tăng baseline
- Bản build web dựng bằng `tools/build.sh webgl` (qua gate) hoặc `tools/verify.sh --build`, không dựng tay
