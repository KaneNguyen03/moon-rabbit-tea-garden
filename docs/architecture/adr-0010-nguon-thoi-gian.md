# ADR-0010: Nguồn thời gian: Core nhận giờ làm tham số, GameRunner cấp giây Unix UTC và số ngày địa phương, ngày kẹp không lùi

> **Reverse-documented** từ code ở `main` ngày 2026-11-29 (#246). Ghi điều code đang làm; lý do không có trong docs ghi INTENT UNKNOWN.

## Status

Proposed

## Date

2026-11-29

## Last Verified

2026-11-29

## Decision Makers

Viết ngược từ code (agent, #246). Chưa ai duyệt; chủ project duyệt bằng `/architecture-decision accept ADR-0010`.

## Summary

Đi vắng, nhiệm vụ ngày, mùa lễ, mưa, quà tuần đầu và câu cá đều phụ thuộc giờ; cần một luật chung cho chỗ đọc đồng hồ, đơn vị thời gian và cách chống người chơi lùi giờ máy. Code để Core không bao giờ đọc đồng hồ: Core nhận `now` (giây Unix UTC) hoặc số ngày làm tham số, `GameRunner` đọc đồng hồ máy qua các trường `Func<long>` thay được trong test, và số ngày đi qua `Seasons.Clamp` nên không bao giờ lùi.

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6000.6.10f1 |
| **Domain** | Core (thời gian) |
| **Layer** | Foundation |
| **Knowledge Risk** | LOW — chỉ `System.DateTimeOffset` và `Time.unscaledDeltaTime`, không đổi ở 6.5/6.6 (`docs/engine-reference/unity/breaking-changes.md`, PR #240) |
| **References Consulted** | `docs/engine-reference/unity/VERSION.md`, `breaking-changes.md`, `deprecated-apis.md` |
| **Post-Cutoff APIs Used** | None |
| **Verification Required** | None cho engine; test theo giờ thật chập chờn (#166, #179) phải hết sau khi các chỗ đọc giờ trực tiếp đi qua đồng hồ tiêm được (#253) |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-0001 (Core thuần C#) |
| **Enables** | None |
| **Blocks** | None — code đã chạy |
| **Ordering Note** | Dùng các trường save của ADR-0009 (`lastSeen`, `maxDay`, `firstDay`). Phủ TR-divang-002, TR-mua-002 |

## Context

### Problem Statement

`/architecture-review` ngày 29/11 cho FAIL vì nguồn thời gian là yêu cầu tầng Foundation chưa có ADR. Game Unity còn đọc đồng hồ trực tiếp ở vài chỗ, và test qua những chỗ đó chập chờn theo giờ chạy: #166 từ `GameRunner.PlanReminders` (`GameRunner.cs` dòng 1283, `DateTimeOffset.Now` vào `Notifications.GoingAway`), #179 từ giờ thật trong `Game/UI/GardenScreen.cs`.

### Constraints

- Core không tham chiếu Unity và phải test được với giờ bất kỳ (ADR-0001).
- Game idle trả tiền theo thời gian thật, nên lùi hay tiến đồng hồ máy là cách gian lận rẻ nhất.
- Ngày, mùa và mưa theo lịch địa phương của người chơi; đi vắng theo giây thật.

### Requirements

- Một nguồn giây Unix UTC cho đi vắng, lưu, mây.
- Một số ngày địa phương không bao giờ lùi cho mọi hệ thống theo ngày.
- Test đặt được giờ mà không đụng đồng hồ máy.

## Decision

### Core không đọc đồng hồ

Không tệp nào trong `Assets/VuonTra/Core` gọi `DateTime.Now`, `DateTimeOffset.Now` hay `UtcNow`. Hàm Core nhận thời gian làm tham số:

- giây Unix UTC: `Simulation.ClaimAway(defs, s, nowUnixSeconds, …)`, `CloudSync(cloud, () => now)`;
- số ngày (ngày Unix theo lịch địa phương): `Seasons.SeasonOf(day)`, `Quests`, `MonthPass`, `Mailbox`…;
- giờ trong ngày (0–24) khi cần: mưa, nhạc theo giờ.

`Seasons.DateOf(day)` và `Trunk.LocalClock(DateTimeOffset)` chỉ đổi đơn vị một giá trị được truyền vào.

### GameRunner cấp giờ

```
DeviceClock.Now         = DateTimeOffset.Now                 (chỗ duy nhất đọc đồng hồ máy)
GameRunner.WallClock    : Func<DateTimeOffset> = DeviceClock.Now   (test thay)
GameRunner.WallNow      = WallClock() → giây Unix UTC
GameRunner.DayClock     : Func<long> = floor((WallNow + offset) / 86400)   (test thay)
GameRunner.TodayNumber  = Seasons.Clamp(State, DayClock())   (không lùi)
SessionClock, FishingClock : Func<long> = () => WallNow       (test thay)
LocalClock (Trunk), OfferWallClock : Func<long> = Trunk.LocalClock(WallClock())   (test thay)
GardenScreen.ClockHours : Func<double> = WallClock().TimeOfDay   (test thay)
Sfx.Attach(host, hour, season) : giờ lấy từ ClockHours, đặt lại mỗi lần mở vườn
```

### Ngày không lùi

`Seasons.Clamp(s, day)` nâng `GameState.MaxDaySeen` khi `day` lớn hơn và luôn trả `MaxDaySeen`; lần đầu đặt `FirstDaySeen`. Lùi đồng hồ máy cho cùng số ngày như trước, nên không mở lại hội, nhiệm vụ hay quà ngày (`The_Day_The_Game_Goes_By_Never_Goes_Back`, `Rolling_The_Clock_Back_Never_Reopens_An_Old_Fair`, `Turning_The_Clock_Back_Opens_No_Day`).

### Giây đi vắng

`ClaimAway` lấy `elapsed = now − LastSeenUnixSeconds` rồi đặt `LastSeenUnixSeconds = now`. `elapsed` dưới `AwayMinSeconds` (30 s, kể cả số âm khi lùi giờ) trả 0; trên thì kẹp ở trần `AwayCapSeconds`. Mỗi khung `GameRunner.Update` dùng `Time.unscaledDeltaTime`: dưới `LongFrameSeconds` (2 s) thì `Simulation.Tick`, trên thì đi đường `ClaimAway`; lúc Tạm nghỉ chỉ đặt `LastSeenUnixSeconds = Now`.

### Key Interfaces

- `DeviceClock.Now`, `GameRunner.WallClock` (`Func<DateTimeOffset>`)
- `GameRunner.DayClock`, `SessionClock`, `FishingClock`, `LocalClock`, `OfferWallClock` (`Func<long>`, mặc định suy ra từ `WallClock`), `GardenScreen.ClockHours` (`Func<double>`)
- `Seasons.Clamp(GameState, long) -> long`, `Seasons.DaysPlayed(GameState)`
- `Simulation.ClaimAway(defs, state, nowUnixSeconds, out counted, mods)`

### Implementation Guidelines

- Code trong Core must never đọc đồng hồ máy; must nhận giây Unix UTC, số ngày hoặc giờ trong ngày làm tham số.
- Hệ thống theo ngày must dùng `GameRunner.TodayNumber` (đã kẹp), never `Today` hay `DateTime.Now` trực tiếp.
- Chỗ mới trong `Game` cần giờ must đọc qua một trường `Func<…>` thay được trong test (như `DayClock`, `ClockHours`), never gọi `DateTime.Now` thẳng trong logic.
- Test phụ thuộc giờ must đặt các trường đồng hồ, never phụ thuộc giờ chạy test.
- Thời gian lưu trong save must là giây Unix UTC (`lastSeen`) hoặc số ngày đã kẹp (`maxDay`, `firstDay`), never chuỗi ngày giờ địa phương.

## Alternatives Considered

Không có phương án nào được ghi lại. Kẹp ngày chống lùi đồng hồ có trong `docs/de-xuat-8.md` mục "Chống lùi đồng hồ".

### Alternative 1: Giờ máy chủ (NTP hoặc backend)

- **Pros**: chống gian lận thật.
- **Cons**: cần mạng; game chơi offline; chưa có backend.
- **Rejection Reason**: INTENT UNKNOWN; game offline-first và không có máy chủ.

### Alternative 2: Một interface `IClock` tiêm vào Core

- **Pros**: một chỗ thay giờ cho mọi test.
- **Cons**: Core thêm phụ thuộc trạng thái; tham số `now` đã đủ cho hàm thuần.
- **Rejection Reason**: không ghi; code chọn tham số `now` ở Core và vài trường `Func` ở Game.

## Consequences

### Positive

- Luật theo giờ test được không cần Unity; lùi đồng hồ không mở lại phần thưởng ngày.
- Đi vắng không trả hai lần khi chỉnh giờ tới lui (`Moving_The_Clock_Forward_And_Back_Never_Makes_Two`).

### Negative

- Tiến đồng hồ máy vẫn trả đi vắng tới trần và mở ngày mới sớm; ngày đã nhảy tới thì không lùi lại được (`MaxDaySeen` giữ ngày tương lai).
- Đọc giờ trực tiếp trong Game đã hết (#253): mọi chỗ đi qua `GameRunner.WallClock`, chỉ `DeviceClock.cs` đọc đồng hồ máy; quy tắc `wall-clock` của `tools/conventions.py` cấm đọc lại ở `Game` và `Core`. Trước #253 chúng nằm ở `Sfx.cs`, `GardenScreen.cs`, `GameRunner.Offers.cs`, `GameRunner.Trunk.cs` và `GameRunner.cs` (`Now`, `Today`); #260 đã đưa `PlanReminders` (#166) và `ClockHours` (#179) qua `WallClock`.

### Neutral

- Số ngày cộng offset múi giờ, còn giờ trong ngày đọc riêng qua `ClockHours`: đổi múi giờ giữa ngày có thể lệch ngày và giờ (GDD `mua-va-le-hoi.md` dòng 130).

## Risks

| Risk | Mitigation |
|---|---|
| Người chơi tiến giờ rồi quay lại: ngày bị khoá ở tương lai, nhiệm vụ ngày không đổi tới khi giờ thật đuổi kịp | Chấp nhận (game offline); ghi trong GDD nhiệm vụ |
| Chỗ đọc `DateTime.Now` thẳng làm test chập chờn | Đưa qua trường `Func` theo Implementation Guidelines (#253, gốc của #166 và #179) |
| Khung giật 2–30 s mất thu nhập vì đi đường `ClaimAway` dưới `AwayMinSeconds` | Câu 7 trong `docs/studio/cau-hoi-cho-chu.md` (PR #242) |

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| [di-vang.md](../../design/gdd/di-vang.md) | TR-divang-002: nguồn thời gian tiêm được và chống lùi đồng hồ | Core không đọc đồng hồ; GameRunner cấp giờ; Ngày không lùi; Giây đi vắng |
| [mua-va-le-hoi.md](../../design/gdd/mua-va-le-hoi.md) | TR-mua-002: mưa theo giờ địa phương, lịch seed theo số ngày | Số ngày qua `TodayNumber`, giờ qua `ClockHours` |
| [nhiem-vu-ngay-tuan-thang.md](../../design/gdd/nhiem-vu-ngay-tuan-thang.md) | Ngày đã kẹp chống lùi giờ | `Seasons.Clamp`, `MaxDaySeen` |

## Performance Implications

- **CPU**: một lần đọc đồng hồ mỗi lần cần; `TodayNumber` tính lại mỗi lần gọi (81 chỗ dùng trong Game), rẻ.
- **Memory**: không đáng kể.
- **Load Time**: không đổi.
- **Network**: không có.

## Migration Plan

Không cần cho phần đã đúng. Các chỗ đọc giờ trực tiếp ở mục Consequences là việc riêng, không chặn duyệt ADR.

## Validation Criteria

- `SeasonTests`, `DaylightTests`, `WelcomeBackTests`, `CloudSaveTests` và test đi vắng xanh với giờ đặt qua tham số hoặc trường đồng hồ.
- `git grep -nE 'DateTime(Offset)?\s*\.\s*(Now|UtcNow|Today)\b' -- Assets/VuonTra/Core Assets/VuonTra/Game` chỉ ra `Assets/VuonTra/Game/DeviceClock.cs`; `python3 -I tools/conventions.py` giữ điều đó (quy tắc `wall-clock`).
- `WallClockScreenTests` mô phỏng đổi múi giờ và lùi đồng hồ không cần giờ thật.

## Related

- [di-vang.md](../../design/gdd/di-vang.md), [mua-va-le-hoi.md](../../design/gdd/mua-va-le-hoi.md), `docs/de-xuat-8.md`
- ADR-0001, ADR-0009
- `docs/architecture/architecture-review-2026-11-29.md` (PR #243)

### INTENT UNKNOWN

1. Không dùng giờ máy chủ: chủ ý offline-first hay chưa làm tới. Không đổi code hiện tại; không hỏi chủ project.
2. Hai đường đồng hồ (UTC cho giây, địa phương cho ngày và giờ) có lệch khi đổi múi giờ: đã có là câu 9 trong `cau-hoi-cho-chu.md`.
3. Khung giật 2–30 s không được trả: đã có là câu 7.
4. Không câu mới cho chủ project: các chỗ đọc `DateTime.Now` trực tiếp là việc kỹ thuật, không đổi hành vi người chơi thấy.
