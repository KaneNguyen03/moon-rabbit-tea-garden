# Story 252: Save hỏng bắt đầu vườn mới, không gửi thư bù

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#252
> **Epic**: Gắn bó và gameplay
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: S (0,5 ngày)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-12-01

Một story = một issue: thảo luận, ảnh và nghiệm thu ở issue và PR; acceptance criteria sửa ở file này ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Tạo theo các bước của `/create-stories` (làm tay) ngày 30/11 khi #252 vào sprint 2. PR: PR #284. Epic: hộp thư (`Mailbox`) thuộc GDD `nhiem-vu-ngay-tuan-thang.md` của epic này; lưu vườn là hệ thống Foundation không có epic riêng (`production/epics/index.md`).

## Context

**GDD**: `design/gdd/luu-vuon.md` §5 và §8 (tệp hỏng); `design/gdd/nhiem-vu-ngay-tuan-thang.md` §3.5 (hộp thư)
**Requirement**: (chưa cấp TR-ID — `docs/architecture/tr-registry.yaml` chưa dựng)

**ADR Governing Implementation**: ADR-0001: Core thuần C#
**ADR Decision Summary**: Luật "vườn mới" ở Core, test không cần Unity. ADR-0009 (định dạng save, Proposed) ghi hành vi save hỏng và lỗi IO khi đọc; sửa cho khớp trong cùng PR.
**ADR Version**: 2026-11-26

**Engine**: Unity 6000.6.10f1, URP 17.6 | **Risk**: LOW
**Engine Notes**: Không có API engine mới.

**Control Manifest Rules (this layer)** — `docs/architecture/control-manifest.md` chưa có; tạm lấy từ `CLAUDE.md`:
- Required: luật thuần ở Core; test chạm save dùng thư mục riêng (`TestSaveFolder`) và kho prefs riêng (`TestPrefs`, #199)
- Forbidden: comment trong code; `GameObject.Find`/`FindObjectOfType`; `Update()` mới; workaround (deferred frame, `Invoke` theo tên, `SendMessage`, `catch {}` rỗng, tắt cảnh báo)
- Guardrail: `python3 -I tools/conventions.py` không tăng baseline

---

## Acceptance Criteria

*Từ thân issue #252 và quyết định của chủ dự án ngày 30/11/2026 (comment trên issue): save hỏng không gửi thư đền bù.*

- [x] Save hỏng do nội dung (`Decode` → `Corrupt`): vườn mới như khi chưa có save, có thỏ đầu tiên, hộp thư trống, `save.bad.json` được giữ
- [x] Lỗi IO khi đọc (`save.json` có mà không đọc được): vườn mới, hộp thư trống, phiên chỉ đọc (không ghi), `save.json` cũ còn nguyên
- [x] Save tốt vẫn giữ thư của nó, kể cả thư `MakeUp` có sẵn; save từ bản mới hơn vẫn bị từ chối và chỉ đọc
- [x] GDD `luu-vuon.md`, `nhiem-vu-ngay-tuan-thang.md` và ADR-0009 khớp code trong cùng PR

---

## Implementation Notes

- Bản sửa có sẵn ở nhánh sao lưu `backup/mac-2026-11-30/VuonTraNam-252` (9 tệp); lấy lại phần đúng lên nhánh mới từ `main`, không gộp nhánh sao lưu.
- `Mailbox.Compensate` và `LetterKind.MakeUp` giữ nguyên: số `LetterKind` cố định trong save, save cũ có thể còn thư này.

---

## Out of Scope

- Báo người chơi khi save hỏng và mời khôi phục `save.backup.json` (câu 24 trong `docs/studio/cau-hoi-cho-chu.md`).
- Đọc `save.tmp` khi `save.json` vắng (câu 25).

---

## Files

*Dự kiến; `/dev-story` thay bằng danh sách thật.*

- Assets/VuonTra/Core/FreshGarden.cs
- Assets/VuonTra/Game/GameRunner.cs
- Assets/Tests/EditMode/FreshGardenTests.cs, SaveStoreTests.cs, GiftCodeScreenTests.cs, MailboxTests.cs
- design/gdd/luu-vuon.md, design/gdd/nhiem-vu-ngay-tuan-thang.md, docs/architecture/adr-0009-dinh-dang-save.md

---

## QA Test Cases

*Review mode `lean`: QL-STORY-READY bỏ qua; ca dưới lấy từ tiêu chí của issue.*

- **AC-1**
  - Setup: `save.json` là JSON hỏng hoặc thiếu `version`
  - Verify: mở game
  - Pass condition: một thỏ, không thư, `save.bad.json` tồn tại; vườn giống hệt vườn khi không có save
- **AC-2**
  - Setup: `save.json` bị khoá độc quyền khi game đọc
  - Verify: mở game rồi lưu
  - Pass condition: không thư, `Save` không ghi, `save.json` còn nội dung cũ
- **AC-3**
  - Setup: save tốt có một thư `MakeUp`; save có `version` lớn hơn bản game
  - Verify: đọc lại
  - Pass condition: thư còn và nhận được; bản mới hơn chỉ đọc

---

## Test Evidence

**Story Type**: Integration (`SaveStore` đọc tệp, `GameRunner` dựng vườn, hộp thư)
**Required evidence**:
- Integration: `SaveStoreTests` và `GiftCodeScreenTests` (Unity EditMode, `TestResults.xml` trong comment PR); phần luật thuần: `FreshGardenTests` (Core, chạy không cần Unity)

**Status**: [x] Created: FreshGardenTests, SaveStoreTests (+4), GiftCodeScreenTests; Unity 63/63 tại `c0ab8ce6` (PR #284)

---

## Dependencies

- Depends on: story-191 (kho prefs và thư mục save riêng cho test, PR #199 đã gộp)
- Unlocks: Không

## Completion Notes
**Completed**: 2026-12-01
**Criteria**: 4/4 passing (builder's evidence on PR #284: `tools/test.sh 'SaveStoreTests|GiftCodeScreenTests|MailboxTests|FreshGardenTests|TestSaveFolderTests|SaveCodecTests'` → `ok (63/63)`; CI Core tests green; merged as `07d9e7e2` on 30 Nov 2026)
**Deviations**: Advisory: PR #284 carries no `## QA review` comment from an Opus QA, only CodeRabbit's reviews and the builder's evidence; the merging session merged it on that. CodeRabbit's finding that an IO read failure now looks like a first run is the owner's decision of 30 Nov on #252 (question 24 in `docs/studio/cau-hoi-cho-chu.md` stays open)
**Test Evidence**: `Assets/Tests/EditMode/FreshGardenTests.cs`, `SaveStoreTests.cs`, `GiftCodeScreenTests.cs`, `MailboxTests.cs`
**Reviewed by**: CodeRabbit (PR #284), no Opus QA comment found; closed by the coordinator's delegate following `/story-done`'s phases by hand

## Calls beyond the design
- none beyond the design
