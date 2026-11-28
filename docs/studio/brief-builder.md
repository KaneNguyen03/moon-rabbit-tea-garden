# Mẫu brief builder

Điều phối điền các ô `<…>` rồi giao nguyên brief. Luật hiện hành ở `CLAUDE.md`; mẫu này không thay thế luật. Một issue/một PR, không gom việc tiện tay.

## Việc được giao

- Issue: `<URL #n>`; story nếu có: `<production/epics/...>`.
- Base SHA: `<SHA>`; branch: `<branch>`; checkout: `<path>`.
- Kết quả người chơi cần thấy: `<một câu>`.
- Phạm vi được sửa: `<files/systems>`.
- Không sửa: `<PR đang mở, files bên khác giữ>`.
- Chế độ PC: `<LIGHT hoặc NORMAL, do chủ project/điều phối xác nhận>`.
- Tiêu chí: `<dẫn tới Acceptance Criteria của story; nếu chưa có story dùng issue, không tạo nguồn tiêu chí thứ hai>`.

## Cách làm

1. Đọc CLAUDE.md và `docs/studio/HUONG-DAN-STUDIO.md`. Dùng `/story-readiness` nếu có story; thiếu quyết định thật sự thì hỏi điều phối, không đoán. Chọn skill phù hợp hệ thống (Unity, UI, art, animation); không dùng `/start` để reset dự án đã có. `/help` của studio đã chuyển sang `/next-step`; `/gate-check` chỉ dùng khi chuyển giai đoạn, không thay cho review PR.
2. Mở issue tiếng Việt trước khi code nếu chưa có. Giữ đúng một issue/một PR, `Refs #n`, không tự đóng issue hay merge. Không thêm comment code, không tăng conventions baseline.
3. Lưu SHA nền và bằng chứng trước khi sửa. Với hình: `tools/shot.sh <frame>` trên base và head, cùng size, ngôn ngữ, clock/seed/prefs; giữ ảnh của builder ở `docs/anh/po-<n>/` (ảnh của QA nằm riêng ở `docs/anh/qa/<n>/`). Chạy `visual-critic-gate`, ghi ai chấm và nguồn ảnh; tự chấm không thay QA độc lập.
4. Test hẹp theo bảng CLAUDE.md rồi mở rộng theo phạm vi. Ghi output thật, exit code, SHA, môi trường, đường dẫn log/XML; không biến “chưa chạy” thành PASS. Thiếu SDK: nói rõ và dùng CI, không cài/chạy build nặng trong light mode.
5. Xem `git diff` và `git status` sau mỗi lần Unity. Chỉ restore file Unity tự ghi khi đã chắc không phải thay đổi có chủ ý; không dùng reset/clean toàn checkout. Không ghi save người chơi hay PlayerPrefs thật để chữa test.
6. Push bằng credential helper `gh`, mở PR, ghi phần chưa kiểm và bàn giao QA. Không nhờ QA tin số liệu/ảnh của builder thay cho kiểm độc lập.

## PC và light mode

Dùng WSL git và checkout Unity trên D:, theo mục PC trong CLAUDE.md. Không Windows git/prune. Normal mode đặt:

```bash
export UNITY=/mnt/d/Unity/Editors/6000.6.10f1/Editor/Unity.exe
export UNITY_GATE_MAX_WAIT=1800
```

LIGHT: không Unity/gate runs, build, Core compile, ComfyUI, browser render, chép Library lớn. Chỉ đọc/sửa/git/gh và test Python nhỏ. Cờ PC bận chặn lượt mới nhưng không dừng lượt đã giữ; không xóa cờ để chạy cho kịp. PR visual còn thiếu ảnh phải ghi **NOT ASSESSED**, không báo hoàn thành. Hết light mode mới chạy lệnh để lại.

## Nội dung PR

- `Refs #n`, phạm vi và điều thay đổi; nếu stacked thì ghi base PR và thứ tự merge.
- Bảng `AC | file:line / bằng chứng | PASS / FAIL / NOT ASSESSED`.
- Bảng `Lệnh thật | SHA/môi trường | exit/output | log/XML/ảnh`.
- Known failures: issue, full test name, output, đã tái hiện trên base cùng môi trường hay chưa. #166/#179 (clock), #191/PR #199 (prefs) là đầu mối để kiểm tra trạng thái hiện tại, không miễn trừ lỗi mới.
- Với visual: ảnh trước/sau, frame/size/vi-en/clock, verdict và giới hạn của builder; QA sẽ chấm lại độc lập.
- Lệnh Unity chưa chạy, đúng filter/frame và biến môi trường để QA dùng sau.
- Không có thay đổi ngoài phạm vi, không asset rewrite vô tình, save không bị chạm; chỉ khẳng định khi có bằng chứng.
- Kết thúc bằng dòng attribution PR theo session hiện hành.
