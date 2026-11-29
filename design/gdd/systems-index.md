# Systems Index: Vườn Trà Thỏ Trăng

> **Status**: Under Review
> **Created**: 2026-11-26
> **Last Updated**: 2026-11-29 (#217: cột Layer, GDD Lưu vườn, Âm thanh và rung, Chuyện đêm qua; hàng 14–16; GDD hàng 2 và 11 theo #175, #176 đã gộp)
> **Source Concept**: design/gdd/game-concept.md

---

## Overview

Game idle/cozy màn dọc: vòng 30 giây là chạm trạm, thu cà rốt, nâng cấp; vòng mỗi lần ghé là quay lại, nhận phần đi vắng, làm nhiệm vụ, gọi thỏ; vòng dài là mở rộng vườn, điền sổ thỏ, mùa lễ và trăng mới. Hàng 1–14 **đã chạy trong code**; GDD của chúng được viết ngược từ code (`/reverse-document`) ngày 26/11/2026, riêng Lưu vườn, Âm thanh và rung, Chuyện đêm qua ngày 28/11/2026 (#217). Hàng 15–16 là tính năng gắn bó chưa có code (epic `gan-bo`). Với hệ thống đã có code, Status tài liệu là `In Review` (GDD) hoặc `Not Started` (hệ thống chưa có GDD riêng) cho tới khi `/design-review` duyệt; nội dung còn câu `INTENT UNKNOWN` chờ chủ dự án. Bốn trụ P1–P4 ở [game-concept.md](game-concept.md).

---

## Systems Enumeration

| # | System Name | Layer | Category | Priority | Status | Design Doc | Depends On |
|---|-------------|-------|----------|----------|--------|------------|------------|
| 1 | Trạm và thu nhập | Core | Economy | MVP | In Review | design/gdd/tram-va-thu-nhap.md | Lưu vườn, Thỏ |
| 2 | Thỏ và sổ sưu tầm | Core | Progression | MVP | In Review | design/gdd/tho-va-so-suu-tam.md | Trạm và thu nhập, Mở rộng vườn |
| 3 | Mở rộng vườn và bản đồ | Core | Progression | MVP | In Review | design/gdd/mo-rong-vuon-va-ban-do.md | Trạm và thu nhập, Thỏ |
| 4 | Đi vắng | Feature | Economy | MVP | In Review | design/gdd/di-vang.md | Trạm và thu nhập |
| 5 | Cờ kiếm tiền | Foundation | Meta | MVP | In Review | design/gdd/co-kiem-tien.md | Storefront/Ads/Analytics seams (ADR-0003) |
| 6 | Nhiệm vụ ngày/tuần/tháng | Feature | Progression | Vertical Slice | In Review | design/gdd/nhiem-vu-ngay-tuan-thang.md | Trạm và thu nhập, Tiệm |
| 7 | Tiệm và cà rốt vàng | Feature | Economy | Vertical Slice | In Review | design/gdd/tiem-va-ca-rot-vang.md | Trạm và thu nhập, Thỏ, Cờ kiếm tiền |
| 8 | Trò nhỏ | Feature | Gameplay | Alpha | In Review | design/gdd/tro-choi-nho.md | Trạm và thu nhập, Mở rộng vườn |
| 9 | Mưa và lễ hội | Feature | Gameplay | Alpha | In Review | design/gdd/mua-va-le-hoi.md | Trạm và thu nhập, Thỏ, Tiệm, Nhiệm vụ |
| 10 | Lưu vườn | Foundation | Persistence | MVP | In Review | design/gdd/luu-vuon.md | — |
| 11 | Hướng dẫn và người mới (inferred) | Feature | Meta | Vertical Slice | Not Started | — (một phần trong nhiem-vu-ngay-tuan-thang.md: `Newcomer`; thẻ giới thiệu `Intros` trong các GDD trò nhỏ, mùa, tiệm; #175 (PR #183, đã gộp) giữ thẻ tới 420 s chơi, xem tro-choi-nho.md) | Nhiệm vụ |
| 12 | Cảnh vườn 2.5D | Presentation | UI | Vertical Slice | In Progress | — (chuẩn ở [docs/de-xuat-2-5d.md](../../docs/de-xuat-2-5d.md), ADR-0005, ADR-0006; epic `production/epics/vuon-2-5d`) | Mở rộng vườn và bản đồ |
| 13 | Âm thanh và rung | Presentation | Audio | Alpha | In Review | design/gdd/am-thanh-va-rung.md | Mưa và lễ hội, Trạm và thu nhập |
| 14 | Chuyện đêm qua | Feature | Progression | Vertical Slice | In Review | design/gdd/chuyen-dem-qua.md | Đi vắng, Thỏ, Lưu vườn |
| 15 | Việc tiếp theo (#172) | Feature | Meta | Vertical Slice | Not Started | — (chưa có code; epic `production/epics/gan-bo`) | Nhiệm vụ, Trạm và thu nhập |
| 16 | Điều ước của thỏ (#177) | Feature | Progression | Alpha | Not Started | — (chưa có code; epic `production/epics/gan-bo`) | Thỏ, Trạm và thu nhập |

Tính năng gắn bó mở rộng hệ thống có sẵn, không thêm hàng. Tính cách và món thích của từng loài (#176, PR #190, gộp ở `3b0358a`) thuộc hàng 2. Dời trò nhỏ và thẻ giới thiệu ra khỏi những phút đầu (#175, PR #183, gộp ở `fe9a964`) thuộc hàng 11 và các GDD có `Intros`. Hai PR này gộp ngày 28/11 mà không sửa `design/`, nên ngày 29/11 các GDD được viết lại theo code đã gộp: [tho-va-so-suu-tam.md](tho-va-so-suu-tam.md) mục 3.12 (tính cách) và 3.11 (cấp của việc Tuần đầu), [tro-choi-nho.md](tro-choi-nho.md) (Lá cấp 7, Đom đóm cấp 9, thẻ chờ 420 s), [tiem-va-ca-rot-vang.md](tiem-va-ca-rot-vang.md) (nút hũ cấp 6). Gọi thỏ ưu tiên loài chưa gặp kèm đèn may mắn (#173, PR #180) còn mở và thuộc hàng 2; PR đó sửa GDD hàng 2 trước khi gộp (tiêu chí trong story của sprint 2).
---

## Dependency Map

### Foundation Layer (no dependencies)
1. Lưu vườn — mọi hệ thống ghi trạng thái qua đây.
2. Cờ kiếm tiền — quyết định có tạo Storefront/Ads hay không, trước mọi màn bán hàng.

### Core Layer (depends on foundation)
1. Trạm và thu nhập — depends on: Lưu vườn
2. Thỏ và sổ sưu tầm — depends on: Trạm và thu nhập
3. Mở rộng vườn và bản đồ — depends on: Trạm và thu nhập, Thỏ

### Feature Layer (depends on core)
1. Đi vắng — depends on: Trạm và thu nhập
2. Nhiệm vụ ngày/tuần/tháng — depends on: Trạm và thu nhập
3. Tiệm và cà rốt vàng — depends on: Thỏ, Cờ kiếm tiền
4. Trò nhỏ — depends on: Trạm và thu nhập
5. Mưa và lễ hội — depends on: Thỏ, Tiệm, Nhiệm vụ
6. Chuyện đêm qua — depends on: Đi vắng, Thỏ
7. Việc tiếp theo, Điều ước của thỏ — chưa có code

### Presentation Layer (depends on features)
1. Cảnh vườn 2.5D — depends on: Mở rộng vườn và bản đồ
2. Âm thanh và rung — depends on: Mưa và lễ hội, Trạm và thu nhập

---

## Circular Dependencies

- Thỏ ↔ Mở rộng vườn: số thỏ và loài đã gặp là điều kiện mở đất, còn chỗ nghỉ và chỗ làm của thỏ đến từ đất đã mở. Đã giải trong code bằng cách Core đọc cả hai từ `GameState` mỗi lần tính; không cần đổi.

---

## High-Risk Systems

| System | Risk Type | Risk Description | Mitigation |
|--------|-----------|-----------------|------------|
| Cảnh vườn 2.5D | Technical | Forward+ và bóng sprite trên máy yếu (iPhone 11, Snapdragon 665) | story-149 đo từ story-145; `/setup-engine refresh` |
| Trạm và thu nhập | Design | Nhịp gãy ngày 2 và tuần 2–6 (#98, #99) | `/balance-check`, mô phỏng nhịp trong Core |
| Cờ kiếm tiền | Scope | Chưa có SDK quảng cáo thật; tài liệu nói AdMob, báo cáo #66 nói LevelPlay | chủ dự án chọn SDK (LO-TRINH-KIEM-TIEN "Chủ project cần quyết ngay") |

---

## Progress Tracker

| Metric | Count |
|--------|-------|
| Total systems identified | 16 |
| Design docs started | 12 |
| Design docs reviewed | 0 |
| Design docs approved | 0 |
