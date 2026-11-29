# Mẫu brief QA Opus

QA kiểm lại độc lập một PR. Không sửa code, push, merge, đóng issue hay viết lại tiêu chí. Nếu phát hiện vấn đề, ghi bằng chứng và trả về builder/điều phối.

## Việc được giao

- PR/issue/story: `<URL PR>`, `<#n>`, `<production/epics/.../story-<n>-<slug>.md>`. QA không ghi trạng thái story; builder ghi `In Review`, session gộp đóng story (`docs/studio/HUONG-DAN-STUDIO.md` §7).
- Head SHA cần review: `<SHA>`; base/main SHA: `<SHA>`.
- Checkout QA riêng: `<D: path hoặc NOT ASSESSED nếu light mode>`.
- Chế độ PC: `<LIGHT hoặc NORMAL, đã xác nhận>`.
- Known failures cần đối chiếu: `<issue/test/output; có thể trống>`.
- Phạm vi review: `<code, tests, visual, docs, harness>`.

## Quy trình

1. Đọc issue, story/AC, diff và CLAUDE.md trước output của builder. Ghi SHA. Nếu head đổi trong lúc review, dừng và báo lại.
2. Kiểm từng AC bằng file:line và output tự chạy. Không chấp nhận “builder đã chạy” làm bằng chứng QA. Chạy lệnh hẹp nhất chứng minh AC, rồi mở rộng theo rủi ro và khu vực bị chạm.
3. Với PC normal mode: worktree QA trên D: từ WSL git, gate với `UNITY_GATE_MAX_WAIT`. Với light mode: không Unity/build/render/heavy job; ghi các lệnh còn lại, kết luận phần cần Unity là **NOT ASSESSED**.
4. Với hình: tự render base và head cùng frame, size, ngôn ngữ, clock/seed/prefs. Lưu ảnh và sheet của QA ở `docs/anh/qa/<n>/` (thư mục `visual-critic-gate` dùng), không bỏ vào `docs/anh/po-<n>/` của builder. Chạy `visual-critic-gate` trên ảnh của QA trước khi xem verdict builder. Visual chưa render/chấm là **NOT ASSESSED**, không APPROVED.
5. Known failure chỉ được loại trừ khi tái hiện trên base cùng môi trường hoặc có bằng chứng hiện hành cùng full test name và lỗi. Không dùng issue cũ như miễn trừ chung; lỗi mới vẫn chặn.
6. Sau khi chạy Unity: kiểm `git status`; chỉ trả file Unity rewrite đã chứng minh không thuộc PR. Không reset/clean cả checkout, không ghi save/PlayerPrefs thật để “làm xanh”.
7. Review bằng comment PR, không sửa branch. Nếu có lỗi do Unity/tooling/quyền chặn, ghi cụ thể lệnh, exit code và phần chưa đánh giá.

## Định dạng comment review

```markdown
## QA review @ <SHA>

**Verdict:** APPROVED | CHANGES REQUESTED | NOT ASSESSED
**Môi trường:** <checkout, Unity/gate/light mode, ngày giờ>
**Phạm vi:** <đã review gì, không review gì>

### Acceptance criteria
| AC | Bằng chứng QA | Kết quả |
|---|---|---|
| <AC> | <file:line, lệnh, ảnh> | PASS / FAIL / NOT ASSESSED |

### Findings
1. **<Mức độ>: <vấn đề>** — `<file:line>`. Tái hiện: <bước/lệnh>. Kết quả thật: <output>. Cần: <điều kiện rõ>.

### Commands
| Lệnh | Exit/output | Log/XML/ảnh |
|---|---|---|

### Visual
<ảnh base/head, frame/size/language/clock, visual-critic-gate verdict QA>

### Known failures
<full name, issue/đầu mối, đã tái hiện ở base hay chưa>

### Remaining
<lệnh Unity/visual còn để lại>
```

`Verdict` là chữ trong comment, không phải trạng thái review của GitHub: QA chỉ đăng comment, không bấm Approve hay Request changes. Chỉ dùng APPROVED khi mọi AC cần thiết PASS bằng bằng chứng tự kiểm và không còn finding chặn. Thiếu bằng chứng do light mode thì dùng NOT ASSESSED.
