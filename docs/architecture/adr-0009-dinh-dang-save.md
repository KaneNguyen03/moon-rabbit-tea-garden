# ADR-0009: Định dạng save: JSON viết tay có số phiên bản, đọc theo khoá có mặc định, ghi qua tệp tạm, cài đặt máy ở PlayerPrefs

> **Reverse-documented** từ code ở `main` ngày 2026-11-29 (#246). Ghi điều code đang làm; lý do không có trong docs ghi INTENT UNKNOWN.

## Status

Proposed

## Date

2026-11-29

## Last Verified

2026-11-30

## Decision Makers

Viết ngược từ code (agent, #246). Chưa ai duyệt; chủ project duyệt bằng `/architecture-decision accept ADR-0009`.

## Summary

Mọi hệ thống ghi trạng thái người chơi vào một `GameState`; cần một quyết định chung về cách nó thành tệp, cách save cũ đọc được ở bản mới và cách tệp không hỏng khi mất điện. Code dùng một JSON viết tay trong Core (`SaveCodec`, `CurrentVersion = 14`), đọc từng khoá với giá trị mặc định khi vắng, từ chối save của bản mới hơn, và `SaveStore` ở Game ghi `save.tmp` rồi đổi tên thành `save.json`; cài đặt của máy (tiếng, rung) nằm ngoài save, trong PlayerPrefs.

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6000.6.10f1 |
| **Domain** | Core (lưu trữ) |
| **Layer** | Foundation |
| **Knowledge Risk** | LOW — Core thuần C# (`System.Text`, `System.Globalization`); Game chỉ dùng `System.IO`, `Application.persistentDataPath`, `PlayerPrefs`, không API nào đổi ở 6.5/6.6 (`docs/engine-reference/unity/breaking-changes.md`, PR #240) |
| **References Consulted** | `docs/engine-reference/unity/VERSION.md`, `breaking-changes.md`, `deprecated-apis.md` |
| **Post-Cutoff APIs Used** | None |
| **Verification Required** | Đổi tên tệp nguyên tử trên Android, iOS và WebGL (IndexedDB) chưa đo; PlayerPrefs của Editor trên Windows nằm trong registry, dùng chung mọi checkout (#188, #191) |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-0001 (luật và `GameState` ở Core), ADR-0003 (seam `ICloudSave`) |
| **Enables** | ADR-0010 (thời gian lưu trong save: `LastSeenUnixSeconds`, `MaxDaySeen`) |
| **Blocks** | None — code đã chạy; story thêm khối save mới đọc ADR này |
| **Ordering Note** | Viết sau `/architecture-review` 29/11 (PR #243), phủ TR-luu-001, TR-luu-002, TR-chuyendem-002, TR-amthanh-003 |

## Context

### Problem Statement

`/architecture-review` ngày 29/11 cho FAIL vì yêu cầu lưu tầng Foundation không có ADR, dù code đã làm. Mỗi tính năng mới (chuyện đêm qua, điều ước của thỏ #177) thêm một khối vào save; không có luật viết ra thì mỗi người thêm một kiểu.

### Constraints

- Core không tham chiếu Unity (ADR-0001), nên bộ mã hoá không dùng `JsonUtility` hay `JsonConvert` của gói Unity.
- Save phải đọc được mọi bản cũ (bản phát hành 2D đang có người chơi), và không bao giờ bị test ghi đè (`docs/save-va-test.md`).
- Đồng bộ mây (ADR-0003) gửi đúng chuỗi save, nên định dạng mây và máy là một.

### Requirements

- Đọc save cũ thiếu khoá mà không lỗi; bỏ qua id trạm không còn trong dữ liệu.
- Không mất save khi mất điện giữa lúc ghi; giữ lại tệp hỏng để xem.
- Không ghi đè save do bản mới hơn tạo (người chơi quay về bản cũ).

## Decision

### Định dạng

`Core/SaveCodec.cs` mã hoá `GameState` thành một đối tượng JSON bằng `StringBuilder`, số theo `CultureInfo.InvariantCulture`, số thực `"R"`. Khoá đầu là `"version"` (`SaveCodec.CurrentVersion`, hiện 14). Trạm và nâng cấp ghi theo `id`, không theo chỉ số. Đọc bằng bộ đọc JSON riêng trong cùng tệp (`Reader`).

### Đọc và nâng cấp

`SaveCodec.Decode` trả `LoadResult { Status, State }`:

- chuỗi rỗng → `Empty`, vườn mới;
- không phân tích được, không có `version` hoặc `version < 1` → `Corrupt`, vườn mới;
- `version > CurrentVersion` → `NewerVersion`, `SaveStore` vào chế độ chỉ đọc và không ghi nữa;
- còn lại → `Ok`. Mọi khoá đọc bằng `TryNumber`/`TryGetValue`; khoá vắng lấy mặc định, giá trị lạ bị làm sạch (`Bad_Values_Are_Sanitized`, `Wrong_Field_Types_Do_Not_Throw`). Save cũ nâng cấp bằng mặc định riêng khi khoá vắng (`LegacyFirstDay`, `LegacyStartingRadius`, `LegacySegments`), không có bước chuyển theo từng số phiên bản: `version` chỉ dùng để nhận ra save hỏng và save mới hơn.

### Ghi

`Game/SaveStore.cs`, thư mục `Application.persistentDataPath` (đổi được qua `SaveStore.DefaultDirectory` cho test):

```
Save(): save.tmp ← Encode(state); xoá save.json; đổi tên save.tmp → save.json
Load(): đọc save.json; lỗi IO khi đọc → Corrupt + chỉ đọc (không chép tệp)
        Decode Corrupt → chép thành save.bad.json; NewerVersion → chỉ đọc
Backup(): save.json → save.backup.json   (trước khi lấy bản mây, ReplaceWithCloud)
```

**Lỗi IO khi đọc** (tệp có mà `File.ReadAllText` ném lỗi): `SaveStore.Load` trả `Corrupt` và đặt `ReadOnly`, nên cả phiên chơi đó dùng vườn mới mà **không ghi gì** (`Save` trả `false`); `save.json` cũ còn nguyên cho lần mở sau, và không có `save.bad.json` vì tệp chưa đọc được (`SaveStoreTests.A_Save_That_Cannot_Be_Read_Gives_A_Fresh_Garden_And_A_Session_That_Never_Writes`). Khác với save hỏng do nội dung (`Decode` → `Corrupt`), lúc đó store vẫn ghi được và vườn mới đè lên `save.json` ở lần tự lưu đầu tiên, chỉ còn bản `save.bad.json` (`SaveStoreTests.A_Save_With_Broken_Content_Is_Kept_Aside_And_The_Store_Still_Writes`).

`GameRunner.Save()` đặt `LastSeenUnixSeconds` rồi ghi: mỗi `AutosaveSeconds` = 5 giây, sau các sự kiện chơi, khi app vào nền (`OnApplicationPause`) và khi thoát. Save hỏng lúc mở game, do nội dung hay do lỗi IO: vườn mới và thỏ đầu tiên (`FreshGarden.Begin`), giống hệt khi chưa có save; **không** gửi thư bù (`luu-vuon.md` §5; chủ dự án quyết ngày 30/11/2026, #252). `Mailbox.Compensate` và `LetterKind.MakeUp` vẫn còn: số `LetterKind` cố định trong save, và save cũ có thể còn thư này (`FreshGardenTests`, `SaveStoreTests.A_Runner_That_Cannot_Read_Its_Save_Starts_A_New_Garden_Without_A_Letter_And_Keeps_The_Old_Save`, `GiftCodeScreenTests.A_Save_That_Cannot_Be_Read_Starts_A_New_Garden_Without_A_Make_Up_Letter`).

### Cài đặt của máy

Âm lượng, rung, bài nhạc chọn và các cờ giao diện nằm trong PlayerPrefs qua `Game/Prefs.cs` (`IPrefsStore`, thay được cho test qua `Prefs.Store`), không vào save, không lên mây.

### Key Interfaces

- `SaveCodec.Encode(defs, state, upgrades) -> string`, `SaveCodec.Decode(defs, json, upgrades) -> LoadResult`, `SaveCodec.CurrentVersion`
- `SaveStore.Load`, `Save`, `Backup`, `ReadBackup`, `DeleteAll`, `ReadOnly`
- `Prefs.Store : IPrefsStore`

### Implementation Guidelines

- Khối save mới must đọc được khi vắng (mặc định an toàn) và must có test round-trip cùng test "save cũ không có khoá này" trong `SaveCodecTests`.
- Đổi nghĩa hay kiểu của một khoá đã có must never xảy ra; muốn đổi thì thêm khoá mới.
- `CurrentVersion` must tăng khi bản mới ghi một khoá mà bản cũ hiểu sai (để bản cũ dừng ở `NewerVersion` thay vì ghi đè); thêm khoá mà bản cũ chỉ bỏ qua thì không cần tăng.
- Chỉ `SaveStore` must đọc hoặc ghi tệp save; test must dùng thư mục tạm qua `SaveStore.DefaultDirectory` hoặc hàm dựng, never thư mục thật của người chơi.
- Trạng thái chơi must vào `GameState` và save; cài đặt của máy must vào `Prefs`, never ngược lại.
- Test đọc hay ghi pref must thay `Prefs.Store` bằng bản trong bộ nhớ.

## Alternatives Considered

Không có phương án nào được ghi lại khi chọn JSON viết tay. Các phương án hiển nhiên và lý do suy ra từ ràng buộc:

### Alternative 1: `JsonUtility` của Unity

- **Pros**: có sẵn.
- **Cons**: là API Unity, Core không gọi được (ADR-0001); không đọc được `Dictionary`, kiểu đa hình.
- **Rejection Reason**: INTENT UNKNOWN; ràng buộc ADR-0001 đủ để loại.

### Alternative 2: Newtonsoft JSON hoặc `System.Text.Json`

- **Pros**: ít code; `System.Text.Json` có sẵn trong Base Class Library từ 6.5.
- **Cons**: thêm phụ thuộc cho Core và `tools/ci/CoreTests.csproj`; khó giữ đúng số `"R"` và cách làm sạch giá trị như hiện tại.
- **Rejection Reason**: INTENT UNKNOWN. Có thể cân nhắc lại vì 6.5 đã có `System.Text.Json`.

### Alternative 3: Bước chuyển theo từng phiên bản (migration chain)

- **Pros**: chuyển đổi rõ ràng.
- **Cons**: mỗi phiên bản thêm một hàm.
- **Rejection Reason**: không ghi; code chọn mặc định theo khoá vắng, đủ cho 14 phiên bản tới nay.

## Consequences

### Positive

- Save đọc được mọi bản cũ và chịu được giá trị rác (21 test trong `SaveCodecTests`).
- Core chạy và test không cần Unity; mây và máy dùng cùng chuỗi.

### Negative

- `SaveCodec.cs` dài 1 448 dòng, mỗi trường viết tay hai lần (ghi và đọc).
- Save không mã hoá, không ký: người chơi sửa được.
- PlayerPrefs của Editor trên Windows dùng chung mọi checkout, nên test đụng pref thật chập chờn (#188, #191).

### Neutral

- Cài đặt máy không theo người chơi sang máy mới.

## Risks

| Risk | Mitigation |
|---|---|
| Mất điện giữa "xoá `save.json`" và "đổi tên" để lại chỉ `save.tmp`; `Load` không đọc `save.tmp` | Đọc `save.tmp` khi `save.json` vắng (câu 25 trong `docs/studio/cau-hoi-cho-chu.md`, PR #242) hoặc dùng `File.Replace` |
| Quên tăng `CurrentVersion` khi đổi nghĩa khoá, bản cũ ghi đè save mới | Luật "không đổi nghĩa khoá cũ" ở trên; review |
| Save hỏng: người chơi không được báo gì (không còn thư bù từ #252), không được mời khôi phục `save.backup.json` | Câu 24 trong `cau-hoi-cho-chu.md` |
| Lỗi IO lúc đọc: cả phiên không lưu, mọi tiến độ phiên đó mất khi thoát, người chơi không được báo; vườn mới như save hỏng, không thư bù | Có test từ #252; báo người chơi nằm chung câu 24 |

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| [luu-vuon.md](../../design/gdd/luu-vuon.md) | TR-luu-001: save JSON có phiên bản, nâng cấp tiến, chỉ đọc khi save mới hơn | Định dạng; Đọc và nâng cấp |
| [luu-vuon.md](../../design/gdd/luu-vuon.md) | TR-luu-002: ghi qua `save.tmp` rồi đổi tên; giữ `save.bad.json` | Ghi |
| [chuyen-dem-qua.md](../../design/gdd/chuyen-dem-qua.md) | TR-chuyendem-002: khối `"overnight"` trong save | Luật khối save mới |
| [am-thanh-va-rung.md](../../design/gdd/am-thanh-va-rung.md) | TR-amthanh-003: cài đặt tiếng và rung trong PlayerPrefs, ngoài save | Cài đặt của máy |

## Performance Implications

- **CPU**: một lần `Encode` mỗi 5 giây và sau sự kiện; chuỗi dựng bằng `StringBuilder(256)`, chưa đo trên máy yếu.
- **Memory**: một chuỗi save mỗi lần ghi (rác ngắn hạn mỗi 5 giây, không mỗi khung).
- **Load Time**: một lần `Decode` khi mở game.
- **Network**: chỉ khi đồng bộ mây (ADR-0003), cùng chuỗi.

## Migration Plan

Không cần: ADR ghi điều code đang làm. Khi duyệt, câu 23–25 của `cau-hoi-cho-chu.md` có thể sinh story sửa riêng.

## Validation Criteria

- `SaveCodecTests` (21 test) và `SaveStoreTests` (10 test), `FreshGardenTests` (6 test) xanh; đặc biệt `Empty_Starts_Fresh`, `Corrupt_Starts_Fresh`, `Newer_Version_Is_Refused`, `A_Save_That_Cannot_Be_Read_Gives_A_Fresh_Garden_And_A_Session_That_Never_Writes`, `A_Corrupt_Save_Starts_The_Same_Garden_As_No_Save`, `Unknown_And_Missing_Ids_Are_Tolerated`, `Wrong_Field_Types_Do_Not_Throw`.
- `CloudSaveTests` cho đường mây cùng định dạng.

## Related

- [luu-vuon.md](../../design/gdd/luu-vuon.md), `docs/save-va-test.md`
- ADR-0001, ADR-0003, ADR-0010
- `docs/architecture/architecture-review-2026-11-29.md` (PR #243)

### INTENT UNKNOWN

1. Vì sao JSON viết tay thay vì thư viện; có muốn chuyển sang `System.Text.Json` khi 6.5 có sẵn không. Không đổi hành vi, không hỏi chủ project.
2. Save không mã hoá, không ký: chấp nhận được không. Đã có là câu 23 trong `cau-hoi-cho-chu.md`.
3. `save.tmp` không được đọc khi `save.json` vắng. Đã có là câu 25.
4. Save hỏng không báo người chơi, không mời khôi phục bản sao lưu. Đã có là câu 24. Thư bù khi save hỏng đã bỏ theo GDD `luu-vuon.md` §5 (chủ dự án quyết 30/11/2026, #252).
5. Cài đặt máy không theo người chơi sang máy mới (GDD `am-thanh-va-rung.md` câu mở 3). Không thêm câu: không phải `INTENT UNKNOWN` trong GDD và chỉ đổi code nếu chủ project muốn lưu cài đặt lên mây.
6. Lỗi IO khi đọc làm cả phiên chỉ đọc: chủ ý (giữ `save.json` cũ an toàn) nhưng người chơi không biết tiến độ phiên đó không được lưu. Không thêm câu: hướng sửa (báo người chơi) nằm chung câu 24.
