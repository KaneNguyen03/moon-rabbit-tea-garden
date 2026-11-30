# Story 253: Mọi lần đọc giờ trong Game đi qua đồng hồ thay được

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#253
> **Epic**: Harness làm game
> **Status**: In Progress
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: S (0,5 ngày)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-12-01

Một story = một issue ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Coordinator cho phép builder viết story này làm commit đầu của PR (01/12). Tiếp nối PR #260 (đã gộp, ghim giờ cho #166 và #179). Code lấy từ bản lưu `backup/mac-2026-11-30/VuonTraNam-166` (commit `698701c3`, 15 file), theo `docs/studio/adopt-mac-prs-2026-11-30.md` (PR #283).

## Context

**GDD**: [di-vang.md](../../../design/gdd/di-vang.md), [mua-va-le-hoi.md](../../../design/gdd/mua-va-le-hoi.md)
**Requirement**: TR-divang-002 (nguồn thời gian tiêm được, chống lùi đồng hồ), TR-mua-002

**ADR Governing Implementation**: ADR-0010: Nguồn thời gian
**ADR Version**: 2026-11-29
**ADR Decision Summary**: Core không đọc đồng hồ, nhận giây Unix UTC hoặc số ngày làm tham số. Trong `Game`, mọi chỗ cần giờ đọc qua một trường `Func<…>` thay được trong test; số ngày đi qua `Seasons.Clamp` nên không lùi. Test phụ thuộc giờ phải đặt trường đồng hồ, không dựa vào giờ chạy test.

**ADR status exception**: ADR-0010 còn `Proposed`. Coordinator cho phép làm story này theo Implementation Guidelines hiện có của ADR như một ngoại lệ được ghi lại cho bước 2 của `/dev-story` (01/12); chủ project đã quyết phần ý định liên quan ở #166 (mùa lễ thắng lời "nhớ bạn") và #252 (save hỏng không gửi thư bù). Story này không đổi ADR-0010 sang `Accepted`.

**Engine**: Unity 6000.6.10f1 | **Risk**: LOW
**Engine Notes**: chỉ `System.DateTimeOffset`; không API mới.
**Performance**: no performance impact expected — mỗi lần cần giờ vẫn là một lần đọc `DateTimeOffset.Now` qua một delegate như trước; `Sfx.Attach` chạy một lần khi mở vườn; không thêm cấp phát mỗi khung.

**Control Manifest Rules (this layer)** — manifest chưa có; tạm lấy từ `CLAUDE.md`:
- Forbidden: comment trong code; workaround; `Update()` mới
- Guardrail: `python3 -I tools/conventions.py` không tăng baseline

---

## Acceptance Criteria

*Từ thân issue #253:*

- [ ] AC-1: Mọi chỗ đọc giờ trong `Assets/VuonTra/Game` đi qua một đồng hồ thay được trong test (`GameRunner.WallClock`, mặc định `DeviceClock.Now`); ngoài `DeviceClock.cs` không còn `DateTime.Now`, `DateTimeOffset.Now`, `UtcNow` hay `Today`.
- [ ] AC-2: Test của #166 và #179 ghim giờ, không phụ thuộc ngày chạy; chạy 20 lần đều đạt.
- [ ] AC-3: `tools/conventions.py` có quy tắc `wall-clock` cấm đọc đồng hồ máy trực tiếp trong `Game` và `Core`, chỉ trừ `DeviceClock.cs`; test của checker phủ nó.
- [ ] AC-4: Có mô phỏng tất định đổi giờ máy và đổi múi giờ: cùng một thời điểm ở múi khác cho cùng giây Unix, số ngày của máy đổi nhưng `TodayNumber` không lùi; lùi đồng hồ không mở lại ngày.
- [ ] AC-5: Nhạc chọn theo giờ của lần mở vườn hiện tại (`Sfx._lastHour` đặt lại mỗi lần `Attach`), không giữ giờ của lần trước.

---

## Implementation Notes

- `DeviceClock.Now` là chỗ duy nhất đọc đồng hồ máy. `DayClock`, `SessionClock`, `FishingClock`, `LocalClock`, `OfferWallClock` mặc định suy ra từ `WallClock`; test vẫn thay riêng từng cái được.
- `Sfx.Attach(host, hour, season)` nhận giờ từ `GardenScreen.ClockHours()`.
- Cập nhật danh sách đồng hồ trong ADR-0010 (thêm `WallClock`, `DeviceClock`) và `tools/test-areas.tsv`.

---

## Out of Scope

- Đổi trạng thái ADR-0010.
- Đọc giờ trong `Editor` và test (không phải code chạy trong game).

---

## Files

*Dự kiến; `/dev-story` thay bằng danh sách thật.*

- Assets/VuonTra/Game/DeviceClock.cs
- Assets/VuonTra/Game/GameRunner*.cs
- Assets/VuonTra/Game/Audio/Sfx.cs
- Assets/VuonTra/Game/UI/GardenScreen.cs
- Assets/Tests/EditMode/WallClockScreenTests.cs
- tools/conventions.py, tools/test_conventions.py, tools/test-areas.tsv
- docs/architecture/adr-0010-*.md

---

## QA Test Cases

- **AC-1**: `git grep -nE 'DateTime(Offset)?\s*\.\s*(Now|UtcNow|Today)\b' -- Assets/VuonTra/Game Assets/VuonTra/Core` chỉ ra `DeviceClock.cs`.
- **AC-2**: `tools/test.sh 'MapViewScreenTests|RemindersTests|GardenScreenTests'` 20 lần qua gate, 20/20 đạt.
- **AC-3**: `python3 -I tools/test_conventions.py` xanh.
- **AC-4, AC-5**: `tools/test.sh WallClockScreenTests` xanh.
- Hồi quy: `tools/test.sh 'StationSoundTests|PrefsIsolationTests|SeasonSoundTests'` xanh.

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- `Assets/Tests/EditMode/WallClockScreenTests.cs`, `tools/test_conventions.py`; kết quả `tools/test.sh --changed` và `tools/verify.sh --fast` trong PR

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: PR #260 (đã gộp)
- Unlocks: test theo giờ hết chập chờn (#166, #179)
