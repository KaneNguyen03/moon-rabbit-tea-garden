# Before and after: the fixes for QA on ece47cf2 (#222)

Each picture is two frames side by side: left is the game code and string tables of `ece47cf2`, right is `adb9fab9`. Both were drawn by the same preview group, `tools/shot.sh fix-222` (`Assets/VuonTra/Editor/PreviewShot.Fix222.cs`), at 1080x1920 and 1080x2400, in Vietnamese and in English with Large Text, each view filled with its longest message.

| Scene | What it shows |
|---|---|
| `ho-so-ma-sai` | Profile after a wrong gift code: the note has two lines of room and no longer prints over Redeem or Backup |
| `chup-anh-trang-12` | Photo frame at moon 12: the date stays on one line under the picture |
| `cua-hang-mua` | Shop after the first tap on a hat, with a full moon-jar shelf: "Mua?"/"Buy?" and "Đầy"/"Full" fit the price chips |
| `thu-nhap-hu` | Income card with a full jar: the jar label shrinks to its box |
| `so-cong-thuc` | Recipe book at moon 12: the leaves line ends before Close |
| `tho-may-man` | Lucky lanterns tab: the summon row clears the card edge |
| `goi-vang-xong` | Golden carrot packs after the moon pass is bought: the status fits above Restore purchases |
| `uu-dai-cho` | Level pack offer while a purchase waits: the status sits clear of Buy |
| `trang-moi-bat-dau` | New moon with seven seasons passed: the Begin label shrinks to the button |
| `tam-nghi-xoa` | Pause card after the first tap on reset: the reset label fits its button (also on main, fixed here because it is small) |
| `gia-ket-qua-them` | Mooncake result with every extra line: the lines stay above Done (also on main, small) |
| `dom-dom-ket-qua-them` | Fireflies result with every extra line (also on main, small) |

In `222f-1920-vi-cua-hang-mua` the shop sheet is still sliding up when the frame is taken, so it sits lower than in the other frames; the chips are the same.
