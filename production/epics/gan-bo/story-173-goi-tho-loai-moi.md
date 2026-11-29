# Story 173: Gọi thỏ ưu tiên loài chưa gặp, thêm đèn may mắn bảo đảm loài mới

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#173
> **Epic**: Gắn bó và gameplay
> **Status**: In Review
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: M (1 ngày QA + sửa)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-11-28

Một story = một issue: thảo luận, ảnh và nghiệm thu ở issue và PR; acceptance criteria sửa ở file này ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Tạo bằng `/create-stories` cho sprint 2 (#218). PR: PR #180.

## Context

**GDD**: `design/gdd/tho-va-so-suu-tam.md` (gọi thỏ, tỉ lệ bậc)
**Requirement**: (chưa cấp TR-ID — `docs/architecture/tr-registry.yaml` chưa dựng)

**ADR Governing Implementation**: ADR-0001: Core thuần C#
**ADR Decision Summary**: Bảng tỉ lệ và bộ đếm `DupStreak` ở Core, lưu trong save.

**Engine**: Unity 6000.6.10f1, URP 17.6 | **Risk**: LOW
**Engine Notes**: Không có API engine mới.

**Control Manifest Rules (this layer)** — `docs/architecture/control-manifest.md` chưa có; tạm lấy từ `CLAUDE.md`:
- Required: dữ liệu từ ScriptableObject; hoạt ảnh bằng Animator; hiệu ứng bằng Shuriken; phản hồi UI bằng DOTween
- Forbidden: comment trong code; toán hoạt ảnh `Mathf.Sin`/`Lerp` trong `Game`; `GameObject.Find`/`FindObjectOfType`; `Update()` mới; workaround (deferred frame, `Invoke` theo tên, `SendMessage`, `catch {}` rỗng, tắt cảnh báo)
- Guardrail: `python3 -I tools/conventions.py` không tăng baseline

---

## Acceptance Criteria

*Từ thân issue #173:*

- [ ] Test Core: với 10.000 lần quay, loài chưa gặp ra nhiều gấp khoảng 3 lần loài đã gặp cùng bậc (sai số ±5 %)
- [ ] Test Core: sau 8 lần trùng liên tiếp, lần thứ 9 luôn là loài chưa gặp ở bậc ≤ 3; gặp loài mới thì `DupStreak` về 0; bậc 5 đã đủ loài không làm đèn kẹt
- [ ] Test Core: `DupStreak` qua save/load giữ nguyên; save cũ đọc ra 0
- [ ] Test Core: tỉ lệ bậc sau 100.000 lần gọi vẫn khớp `Rabbits.Odds` ±0,5 điểm %
- [ ] Mô phỏng (Slow): loài đã gặp cuối ngày 7 của người thong thả ≥ 45 (trung vị 17 hạt); cấp 10, 12 ô đất và lượt gọi vàng tuần không đổi; thưởng bộ sổ không làm thu nhập ngày 7 tăng quá 10 %
- [ ] Ảnh tab Thỏ có đèn may mắn vi/en
- [ ] GDD `tho-va-so-suu-tam.md` và `luu-vuon.md` (khối save mới) cập nhật trong cùng PR

---

## Implementation Notes

- PR #180 đã mở ("từ cấp vườn 10").

---

## Out of Scope

- Tính cách thỏ (story-176).

---

## Files

*Dự kiến; `/dev-story` thay bằng danh sách thật.*

- Assets/VuonTra/Core/Rabbits.cs
- Assets/VuonTra/Core/SaveCodec.cs
- Assets/VuonTra/Game/UI/ (tab Thỏ)

---

## QA Test Cases

*Review mode `lean`: QL-STORY-READY bỏ qua; ca dưới lấy từ tiêu chí của issue. Kế hoạch đầy đủ: `production/qa/qa-plan-sprint-002-2026-11-28.md`.*

- **AC-2**
  - Setup: 8 lần gọi trùng liên tiếp
  - Verify: lần thứ 9
  - Pass condition: loài chưa gặp, bậc ≤ 3
- **AC-3**
  - Setup: save có `DupStreak = 5`, save cũ không có khoá
  - Verify: đọc lại
  - Pass condition: 5 và 0

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: test Core + mô phỏng Slow; UI phụ: ảnh tab Thỏ vi/en ở `docs/anh/po-173/`, QA `docs/anh/qa/173/`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: Không
- Unlocks: Không
