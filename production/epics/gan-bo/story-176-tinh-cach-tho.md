# Story 176: Mỗi loài thỏ một tính cách, một món thích và 3 câu nói riêng

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#176
> **Epic**: Gắn bó và gameplay
> **Status**: In Review
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: M (1 ngày QA + sửa)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-11-28

Một story = một issue: thảo luận, ảnh và nghiệm thu ở issue và PR; acceptance criteria sửa ở file này ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Tạo bằng `/create-stories` cho sprint 2 (#218). PR: PR #190.

## Context

**GDD**: `design/gdd/tho-va-so-suu-tam.md`
**Requirement**: (chưa cấp TR-ID — `docs/architecture/tr-registry.yaml` chưa dựng)

**ADR Governing Implementation**: ADR-0002: ScriptableObject data
**ADR Decision Summary**: Tính cách và món thích là dữ liệu loài thỏ; câu nói qua bảng L10n.

**Engine**: Unity 6000.6.10f1, URP 17.6 | **Risk**: LOW
**Engine Notes**: Không có API engine mới.

**Control Manifest Rules (this layer)** — `docs/architecture/control-manifest.md` chưa có; tạm lấy từ `CLAUDE.md`:
- Required: dữ liệu từ ScriptableObject; hoạt ảnh bằng Animator; hiệu ứng bằng Shuriken; phản hồi UI bằng DOTween
- Forbidden: comment trong code; toán hoạt ảnh `Mathf.Sin`/`Lerp` trong `Game`; `GameObject.Find`/`FindObjectOfType`; `Update()` mới; workaround (deferred frame, `Invoke` theo tên, `SendMessage`, `catch {}` rỗng, tắt cảnh báo)
- Guardrail: `python3 -I tools/conventions.py` không tăng baseline

---

## Acceptance Criteria

*Từ thân issue #176:*

- [ ] Test Core: mọi loài trong `RabbitKinds.Table` có đúng một tính cách và một món thích là trạm Brew có thật; asset thiếu loài thì test đỏ
- [ ] Test Core: `Chatter.KeysFor` có câu tính cách cho thỏ đang làm và đang nghỉ; câu 3 tim chỉ có khi tim ≥ 3
- [ ] Test Core: vuốt lần đầu trong ngày ở trạm món thích cộng `PetPoints + 2`; ở trạm khác cộng `PetPoints`
- [ ] `L10nTests`: mọi khoá mới có cả vi và en; câu en ≤ 1,3 lần độ dài câu vi
- [ ] Test màn hình: dòng tính cách trên tấm chi tiết không tràn với tên loài dài nhất, ở chữ to
- [ ] Mô phỏng: thời điểm 10 tim và thu nhập ngày 7 không đổi quá 3 %
- [ ] GDD `tho-va-so-suu-tam.md` ghi tính cách, món thích và công thức điểm vuốt mới trong cùng PR

---

## Implementation Notes

- PR #190 đã mở.

---

## Out of Scope

- Điều ước của thỏ (#177).

---

## Files

*Dự kiến; `/dev-story` thay bằng danh sách thật.*

- Assets/VuonTra/Core/RabbitKinds.cs
- Assets/VuonTra/Core/Chatter.cs
- Assets/VuonTra/Core/Rabbits.cs
- Assets/Localization/Tables/*

---

## QA Test Cases

*Review mode `lean`: QL-STORY-READY bỏ qua; ca dưới lấy từ tiêu chí của issue. Kế hoạch đầy đủ: `production/qa/qa-plan-sprint-002-2026-11-28.md`.*

- **AC-3**
  - Setup: một thỏ ở trạm món thích, ngày mới
  - Verify: điểm sau lần vuốt đầu
  - Pass condition: `PetPoints + 2`
- **AC-5**
  - Setup: `tools/test.sh --changed` (vùng `text`, `ui`)
  - Verify: dòng tính cách ở chữ to
  - Pass condition: không tràn

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: test Core + `L10nTests`; UI phụ: ảnh tấm chi tiết chữ to vi/en ở `docs/anh/po-176/` và QA `docs/anh/qa/176/`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: Không
- Unlocks: story-177 (điều ước dùng tính cách)
