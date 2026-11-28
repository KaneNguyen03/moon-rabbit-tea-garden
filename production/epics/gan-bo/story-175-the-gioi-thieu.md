# Story 175: Thẻ giới thiệu rời 10 phút đầu, lấp quãng phút 15–40 và ngày 2

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#175
> **Epic**: Gắn bó và gameplay
> **Status**: In Review
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: M (1 ngày QA + sửa)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-11-28

Một story = một issue: thảo luận, ảnh và nghiệm thu ở issue và PR; acceptance criteria sửa ở file này ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Tạo bằng `/create-stories` cho sprint 2 (#218). PR: PR #183.

## Context

**GDD**: `design/gdd/tro-choi-nho.md`, `design/gdd/nhiem-vu-ngay-tuan-thang.md` (Tuần đầu), hàng 11 của `systems-index.md`
**Requirement**: (chưa cấp TR-ID — `docs/architecture/tr-registry.yaml` chưa dựng)

**ADR Governing Implementation**: ADR-0001: Core thuần C#
**ADR Decision Summary**: Lịch thẻ và mốc mở trò nhỏ ở Core (`Intros`, `CardPacer`, `Leaves`, `Fireflies`, `MoonJars`), test và mô phỏng không cần Unity.

**Engine**: Unity 6000.6.10f1, URP 17.6 | **Risk**: LOW
**Engine Notes**: Không có API engine mới.

**Control Manifest Rules (this layer)** — `docs/architecture/control-manifest.md` chưa có; tạm lấy từ `CLAUDE.md`:
- Required: dữ liệu từ ScriptableObject; hoạt ảnh bằng Animator; hiệu ứng bằng Shuriken; phản hồi UI bằng DOTween
- Forbidden: comment trong code; toán hoạt ảnh `Mathf.Sin`/`Lerp` trong `Game`; `GameObject.Find`/`FindObjectOfType`; `Update()` mới; workaround (deferred frame, `Invoke` theo tên, `SendMessage`, `catch {}` rỗng, tắt cảnh báo)
- Guardrail: `python3 -I tools/conventions.py` không tăng baseline

---

## Acceptance Criteria

*Từ thân issue #175:*

- [ ] Test Core (`IntrosTests`): không thẻ nào ngoài Tiệm hiện khi `PlaySeconds < 600`; thẻ câu cá chờ đoạn đất 1
- [ ] Test Core: hằng số cấp mới của `Leaves`, `Fireflies`, `MoonJars.ShowLevel` được ghim; save cũ đã mở trò nhỏ vẫn giữ quyền chơi
- [ ] Mô phỏng (Slow) `FirstSessionReport`: khoảnh khắc phút 0–5 ≤ 18 (trung vị); phút 20–25 và 25–30 ≥ 7 mỗi khoảng; quãng trống dài nhất ≤ 171 giây trung vị, ≤ 200 giây p90; mốc 5/15/30 phút vẫn ≥ 15/17 hạt
- [ ] Mô phỏng: cấp 5, cấp 10, 12 ô đất và lượt gọi vàng tuần không đổi quá 5 %; Tuần đầu vẫn nhận đủ 28 việc
- [ ] Bảng trước/sau 17 hạt trong comment PR
- [ ] GDD `tro-choi-nho.md` ghi mốc mở mới trong cùng PR

---

## Implementation Notes

- PR #183 đã mở; QA Opus kiểm theo `docs/studio/brief-qa.md`.

---

## Out of Scope

- Viên Việc tiếp theo (#172).

---

## Files

*Dự kiến; `/dev-story` thay bằng danh sách thật.*

- Assets/VuonTra/Core/Intros.cs
- Assets/VuonTra/Core/CardPacer.cs
- Assets/VuonTra/Core/{Leaves,Fireflies,MoonJars}.cs

---

## QA Test Cases

*Review mode `lean`: QL-STORY-READY bỏ qua; ca dưới lấy từ tiêu chí của issue. Kế hoạch đầy đủ: `production/qa/qa-plan-sprint-002-2026-11-28.md`.*

- **AC-1**
  - Setup: save mới, `PlaySeconds` 0–599
  - Verify: danh sách thẻ được phép
  - Pass condition: chỉ thẻ Tiệm
- **AC-3**
  - Setup: `tools/test.sh FirstSession` (Slow, qua gate)
  - Verify: báo cáo 17 hạt
  - Pass condition: đúng các ngưỡng

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: test Core trong `Assets/Tests/EditMode/` (chạy bằng `tools/ci/core-tests.sh` và CI) + mô phỏng Slow

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: Không
- Unlocks: Không
