# Story 200: Bản web sắc: canvas khớp pixel, DPR thật, UI không nhoè

> **GitHub**: KaneNguyen03/moon-rabbit-tea-garden#200
> **Epic**: Bản web
> **Status**: In Progress
> **Layer**: Platform
> **Type**: Visual/Feel
> **Estimate**: M (2 ngày)
> **Manifest Version**: none — `docs/architecture/control-manifest.md` chưa có
> **Last Updated**: 2026-11-28

Một story = một issue: thảo luận, ảnh và nghiệm thu ở issue và PR; acceptance criteria sửa ở file này ([docs/studio/HUONG-DAN-STUDIO.md](../../../docs/studio/HUONG-DAN-STUDIO.md) §3). Tạo bằng `/create-stories` cho sprint 2 (#218). PR: PR #201 (phần template).

## Context

**GDD**: không có GDD; bản web chạy cùng màn hình
**Requirement**: (chưa cấp TR-ID — `docs/architecture/tr-registry.yaml` chưa dựng)

**ADR Governing Implementation**: ADR-0001: Core thuần C#
**ADR Decision Summary**: Không đổi luật; chỉ template web, cấu hình ảnh và UI.

**Engine**: Unity 6000.6.10f1, URP 17.6 | **Risk**: MEDIUM
**Engine Notes**: `framework.js` của Unity đọc `getBoundingClientRect()` rồi nhân `devicePixelRatio`; WebGPU và WebGL 2 phải kiểm cả hai trên trình duyệt thật.

**Control Manifest Rules (this layer)** — `docs/architecture/control-manifest.md` chưa có; tạm lấy từ `CLAUDE.md`:
- Required: dữ liệu từ ScriptableObject; hoạt ảnh bằng Animator; hiệu ứng bằng Shuriken; phản hồi UI bằng DOTween
- Forbidden: comment trong code; toán hoạt ảnh `Mathf.Sin`/`Lerp` trong `Game`; `GameObject.Find`/`FindObjectOfType`; `Update()` mới; workaround (deferred frame, `Invoke` theo tên, `SendMessage`, `catch {}` rỗng, tắt cảnh báo)
- Guardrail: `python3 -I tools/conventions.py` không tăng baseline

---

## Acceptance Criteria

*Từ thân issue #200:*

- [ ] Khung game nằm ở toạ độ pixel nguyên và bộ đệm canvas bằng đúng kích thước pixel thiết bị của khung, ở 430×860 và cửa sổ cao 1080 (mục 1 của issue)
- [ ] `devicePixelRatio` theo thiết bị, không khoá ở 2, và cập nhật khi phóng to trình duyệt (mục 2)
- [ ] Ảnh UI thu nhỏ không răng cưa: mipmap + Trilinear cho ảnh UI, so trước/sau (mục 3)
- [ ] Chữ in đậm dùng phông đậm thật hoặc bỏ đậm ở chữ nhỏ (mục 4); chữ nhỏ nhất ≥ 12 px CSS ở khung 430 khi design duyệt
- [ ] Ảnh bản web thật trước/sau dưới WebGPU và WebGL 2 cùng khung; `visual-critic-gate` APPROVED; `tools/test.sh 'WebGraphicsTests|BuildSettingsTests'` xanh (filter vùng `web` của `tools/test-areas.tsv`)

---

## Implementation Notes

- PR #201 gộp ngày 28/11 (`a94fac8`): template cho mục 1 và 2, đo trong Edge ở DPR 1/2/3 trên WebGPU và WebGL 2 (`docs/anh/qa/201/VERDICT.md`); `visual-critic-gate` REJECTED ở mục chữ nhỏ (lỗi có từ trước). Chưa kiểm: thu phóng trình duyệt, Safari, điện thoại thật. Mục 3–6 chưa làm. Story xong khi mọi AC đạt, có thể qua nhiều PR (mỗi PR `Refs #200`).
- Phân tích nguyên nhân đầy đủ trong thân #200.

---

## Out of Scope

- Bố cục UI 2.5D (#215); hiệu năng web.

---

## Files

*Dự kiến; `/dev-story` thay bằng danh sách thật.*

- Assets/WebGLTemplates/VuonTra/index.html
- Assets/WebGLTemplates/VuonTra/TemplateData/style.css
- Assets/VuonTra/Art/**/*.meta (mipmap)
- Assets/VuonTra/Game/UI/UiKit.cs

---

## QA Test Cases

*Review mode `lean`: QL-STORY-READY bỏ qua; ca dưới lấy từ tiêu chí của issue. Kế hoạch đầy đủ: `production/qa/qa-plan-sprint-002-2026-11-28.md`.*

- **AC-1**
  - Setup: bản build web trên Chrome, khung 430×860
  - Verify: `canvas.width` so với `round(rect.width × dpr)`
  - Pass condition: bằng nhau, khung ở pixel nguyên
- **AC-5**
  - Setup: cùng khung trên WebGPU và WebGL 2
  - Verify: ảnh chữ HUD và thanh tab
  - Pass condition: không nhoè so với ảnh trước

---

## Test Evidence

**Story Type**: Visual/Feel
**Required evidence**:
- Visual/Feel: ảnh trình duyệt ở `docs/anh/po-200/` (builder) và `docs/anh/qa/200/` (QA); cần build web và trình duyệt — không làm trong light mode

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: Không
- Unlocks: Không
