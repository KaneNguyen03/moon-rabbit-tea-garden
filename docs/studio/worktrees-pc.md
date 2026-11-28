# Worktree trên PC

Dùng git của WSL, không git Windows. Không chạy `git worktree prune` từ Windows; nó không hiểu đường dẫn `/mnt/d`. Helper không gọi Unity và không đụng save hay PlayerPrefs.

```bash
python3 -I tools/worktree.py new issue-204 --branch task/issue-204 --from origin/main
python3 -I tools/worktree.py new qa-204 --from origin/task/issue-204 --warm
python3 -I tools/worktree.py clean
python3 -I tools/worktree.py clean --yes
```

Mặc định tạo dưới `/mnt/d/Projects/mrtg-wt`. Trên Mac tạo ở `mrtg-wt` cạnh checkout chính; `MRTG_WT_ROOT` thay chỗ này. Tên chỉ gồm chữ, số, `_`, `-`. `new` fetch origin trước, ép `core.autocrlf=false` cho checkout; không sửa cấu hình Git chung. Không ghi đè thư mục đã có. `--branch` dùng nhánh có sẵn hoặc tạo nhánh từ `--from`; không có `--branch` thì detached HEAD, hợp cho QA.

## Library ấm

Chỉ `--warm` mới chép Library. Chọn checkout Git gần nhất có Library và cùng `m_EditorVersion`, không có `Temp/UnityLockfile`. Chép độc lập, không symlink/hardlink hai Library với nhau. Unity vẫn phải kiểm và có thể import lại khi assets/packages đổi; chưa đo mức tiết kiệm trên PC. Không dùng nguồn khác hệ điều hành hoặc nguồn đang có người sắp mở Unity; kiểm tra với người đang giữ checkout trước. Lockfile là kiểm tra bảo thủ, không phải khoá đồng bộ với Editor.

Không chạy `--warm` lúc chủ project chơi game (chép vài GB). Có cờ `UNITY_GATE_BUSY` hoặc `/mnt/d/Projects/.pc-busy` thì helper từ chối trước khi tạo worktree. Khi không có nguồn phù hợp, tạo checkout lạnh và nói rõ. Library được chép vào `Library.partial` rồi mới đổi tên; chép lỗi thì xoá bản dở, checkout vẫn còn (lạnh).

## Dọn

`clean` chỉ liệt kê, không xoá. `--yes` mới xoá bằng `git worktree remove`, không dùng `--force`, không xoá branch. Chỉ xét checkout dưới root; `--all` liệt kê thêm checkout ngoài root nhưng không bao giờ đánh dấu xong một workspace Orca (`~/orca/workspaces`, đổi bằng `MRTG_ORCA_WORKSPACES`): workspace Orca chỉ đóng trong Orca. Không bao giờ xoá checkout chính hay checkout đang chạy helper.

Điều kiện: HEAD là tổ tiên của origin/main (fallback main khi repo không có origin/main), không file thay đổi/untracked, không `git worktree lock`, không Unity lockfile, không dùng gần đây (mtime HEAD/index/Logs/Temp tối thiểu 12 giờ). `--min-age-hours` đổi khoảng này. Không đánh dấu xong khi có tiến trình WSL đang đứng trong checkout (đọc `/proc/*/cwd`), hoặc HEAD/nhánh là đầu một PR đang mở (`gh pr list`); `gh` lỗi thì giữ tất cả. File Unity và IDE tự sinh lại được coi là cache: `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/`, `*.csproj`, `*.sln(x)`, `TestResults*.xml`, `.vscode/`, `.idea/`, `.vs/`, `__pycache__/`, `tools/ci/bin/`, `tools/ci/obj/`. File ignored khác (key, `Build/`, ảnh chứng, link.xml của Addressables) giữ checkout lại và được in tên. Helper kiểm lại ngay trước khi xoá; Git vẫn có thể từ chối nếu checkout vừa đổi.

**Merged không có nghĩa session đã xong.** Trước `--yes`, hỏi bên giữ checkout, sao lưu bằng chứng trong Logs nếu cần, và kiểm danh sách dry-run. Session còn giữ checkout nên `git worktree lock <path>`; unlock khi bàn giao xong. Worktree squash-merged không có HEAD trong ancestry được giữ lại, không đoán đã merge. Không xoá worktree hiện hữu trong light mode; cờ PC bận cũng chặn `clean --yes`.

## Kiểm chứng sau light mode

Chỉ khi PC rảnh, tạo hai checkout cùng commit (một lạnh, một `--warm`) rồi ở từng checkout chạy:

```bash
export UNITY=/mnt/d/Unity/Editors/6000.6.10f1/Editor/Unity.exe
export UNITY_GATE_MAX_WAIT=1800
tools/test.sh SaveStoreTests
```

So sánh dòng thời gian Unity và log import, không tính thời gian xếp hàng. Sau đó chạy `tools/verify.sh --fast` trên checkout ấm, kiểm save không đổi và trả riêng từng file Unity ghi lại không thuộc thay đổi. Không tuyên bố cache nhanh hơn trước khi có số đo. Test helper không cần Unity: `python3 -I tools/test_worktree.py` (repo nhỏ trong thư mục tạm).
