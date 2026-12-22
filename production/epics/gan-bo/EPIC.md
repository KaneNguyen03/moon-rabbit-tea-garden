# Epic: Gắn bó và gameplay

> **Layer**: Feature
> **GDD**: design/gdd/tho-va-so-suu-tam.md, design/gdd/nhiem-vu-ngay-tuan-thang.md, design/gdd/chuyen-dem-qua.md, design/gdd/am-thanh-va-rung.md (hai GDD sau ở #217)
> **Architecture Module**: Core (luật, mô phỏng) + Game (màn hình); mỗi tính năng có test Core và mô phỏng nhịp
> **Status**: In Progress
> **Stories**: 5; 2 trong sprint 2 (story-173, story-252), 2 đã gộp trước sprint, chờ `/story-done`; story-172 viết 22/12, chờ `/sprint-plan update` kéo vào sprint

## Overview

Đợt gắn bó lấy ý từ nghiên cứu `docs/nghien-cuu-cats-and-soup-vong-3.md`: làm cho mỗi lần quay lại và mỗi bé thỏ có lý do để nhớ, mà không phá nhịp kinh tế. Bảy issue nhãn `cats-and-soup`:

| Issue | Tính năng | Trạng thái |
|---|---|---|
| #174 | Chuyện đêm qua | gộp (PR #186) — GDD `chuyen-dem-qua.md` |
| #178 | Sáu tiếng thu thật | gộp (PR #194) — GDD `am-thanh-va-rung.md` |
| #175 | Dời thẻ giới thiệu khỏi 10 phút đầu | PR #183 mở |
| #176 | Tính cách, món thích, 3 câu nói mỗi loài | PR #190 mở |
| #173 | Gọi thỏ ưu tiên loài chưa gặp, đèn may mắn | PR #180 mở |
| #172 | Viên "Việc tiếp theo" | PR #265 nháp (Core xong, viên chờ Unity) |
| #177 | Điều ước của thỏ | chưa làm |

## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|------------------|-------------|
| ADR-0001: Core thuần C# | Luật và mô phỏng ở Core, test không cần Unity | LOW |
| ADR-0002: ScriptableObject data | Loài thỏ, trạm, câu nói từ dữ liệu | LOW |

## GDD Requirements

Chưa có TR-ID. Mỗi story phải giữ luật nhịp đã ghim trong mô phỏng (`EconomySimulationTests`): cấp 10, 12 ô đất, lượt gọi vàng tuần, Tuần đầu đủ 28 việc.

## Stories

| Story | Issue | Title | Type | Status |
|-------|-------|-------|------|--------|
| [story-175](story-175-the-gioi-thieu.md) | #175 | Thẻ giới thiệu rời 10 phút đầu | Logic | In Review |
| [story-176](story-176-tinh-cach-tho.md) | #176 | Mỗi loài một tính cách, món thích, 3 câu nói | Logic | In Review |
| [story-173](story-173-goi-tho-loai-moi.md) | #173 | Gọi thỏ ưu tiên loài chưa gặp, đèn may mắn | Logic | In Review |
| [story-252](story-252-save-hong-khong-thu-bu.md) | #252 | Save hỏng bắt đầu vườn mới, không gửi thư bù | Integration | Complete |
| [story-172](story-172-viec-tiep-theo.md) | #172 | Viên "Việc tiếp theo" kèm thanh tiến độ | UI | In Progress |

#177 chưa có story file; tạo bằng `/create-stories gan-bo` khi vào sprint.

## Definition of Done

- Test Core và mô phỏng (Slow) theo tiêu chí issue; bảng trước/sau mô phỏng trong comment PR
- GDD của hệ thống bị chạm được sửa trong cùng PR (luật mới, hằng số mới, test mới ở mục Acceptance Criteria)
- QA Opus độc lập `Verdict: APPROVED`; `python3 -I tools/conventions.py` không tăng baseline
