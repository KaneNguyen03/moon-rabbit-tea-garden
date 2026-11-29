# Câu hỏi cho chủ project

Cập nhật 29/11/2026 (#233). Đây là mọi chỗ ghi `INTENT UNKNOWN` trong `design/gdd/` và `docs/architecture/` trên `main`, cộng câu tách #146. Tài liệu viết ngược từ code ghi điều game **đang làm**; các câu dưới hỏi điều đó có **đúng ý chủ project** không.

**Cách trả lời:** gửi số câu và chữ cái, ví dụ `1A, 7B, 30A`. Không gửi gì cho câu nào thì giữ **Đề xuất**. Muốn khác hẳn thì viết vài chữ sau số câu.

Sau khi có câu trả lời, session điều phối sửa GDD/ADR, chạy `/design-review` từng tệp và đổi trạng thái sang `Approved`.

**Đã quyết, không cần trả lời:**
- Hướng đồ hoạ **2.5D** (chủ project duyệt 26/11; [ADR-0005](../architecture/adr-0005-huong-2-5d.md)). Bản 2D vẫn là bản phát hành tới khi 2.5D thay được.
- **Thỏ B** là chuẩn phong cách cho mọi hình (chủ project chọn 28/11; [ke-hoach-ui-art.md](../ke-hoach-ui-art.md), [art-bible.md](../art-bible.md) mục 13). Cách làm chi tiết là ADR-0008 (Accepted 29/11); Q1 (nét nâu mận) và Q5 (giống đổi màu lông) đã chốt, còn Q2.
- Giấy phép LoRA màu nước (Q4): đã đóng 28/11, Apache-2.0, cho dùng thương mại.

---

## 1. Hướng game

**1. Cảm xúc chính và người chơi mục tiêu.** Tài liệu tạm xếp: thư giãn > cảm giác đẹp (hình, tiếng) > tưởng tượng (tiệm trà của thỏ) > khám phá (sưu tầm) > thể hiện (bày vườn) > thử thách.
- A. Đúng thứ tự này; người chơi là người thích game nhẹ, chơi vài phút mỗi lần.
- B. Đưa khám phá/sưu tầm lên thứ 2.
- C. Khác (viết thứ tự).
- **Đề xuất: A.**
- Nguồn: [game-concept.md](../../design/gdd/game-concept.md) dòng 71, 154.

## 2. Thu nhập, trạm, trang trí

**2. Nâng cấp hàng loạt dồn cấp vào trạm đang cất kho.** Kế hoạch "Tối đa / Tới mốc" có thể tính cả trạm đang nằm trong kho.
- A. Là lỗi: bỏ trạm trong kho khỏi kế hoạch.
- B. Cố ý, giữ.
- **Đề xuất: A.**
- Nguồn: [tram-va-thu-nhap.md](../../design/gdd/tram-va-thu-nhap.md) dòng 131.

**3. "Tối đa" vẫn mua 1 cấp khi phần "giữ lại" không đủ.** Ví đủ tiền nhưng ngân sách để dành thì không, game vẫn mua 1 cấp.
- A. Giữ: người chơi bấm là muốn mua ít nhất 1.
- B. Không mua, báo "đang giữ lại tiền".
- **Đề xuất: A.**
- Nguồn: [tram-va-thu-nhap.md](../../design/gdd/tram-va-thu-nhap.md) dòng 132.

**4. Thuyền trà (trạm cuối) không được trạm nào tiếp sức.**
- A. Cố ý: trạm cuối là đích, giữ.
- B. Cho một trạm nguyên liệu tiếp sức nó.
- **Đề xuất: A.**
- Nguồn: [tram-va-thu-nhap.md](../../design/gdd/tram-va-thu-nhap.md) dòng 137.

**5. Trang trí chỉ để đẹp, không tăng thu nhập.**
- A. Đúng, giữ chỉ để đẹp.
- B. Cho mỗi món một lợi ích nhỏ.
- **Đề xuất: A.**
- Nguồn: [mo-rong-vuon-va-ban-do.md](../../design/gdd/mo-rong-vuon-va-ban-do.md) dòng 83.

**6. Cà rốt vàng chủ yếu đổi ra đồ sưu tầm** (thỏ, mũ, đèn, màu), không đổi ra sức mạnh thu nhập, trừ hũ trăng.
- A. Đúng ý, giữ.
- B. Thêm món tăng thu nhập bằng vàng.
- **Đề xuất: A.**
- Nguồn: [tiem-va-ca-rot-vang.md](../../design/gdd/tiem-va-ca-rot-vang.md) dòng 26.

## 3. Đi vắng, giờ, mùa

**7. Máy giật 2–30 giây thì mất thu nhập quãng đó.** Khung hình dài hơn 2 giây đi đường "đi vắng", mà đi vắng dưới 30 giây trả 0.
- A. Lỗi nhỏ: trả bình thường quãng đó.
- B. Chấp nhận.
- **Đề xuất: A.**
- Nguồn: [di-vang.md](../../design/gdd/di-vang.md) dòng 115.

**8. Khay đầy khi đi vắng không tính tăng tốc**, còn tiền đi vắng thì có tính.
- A. Sửa cho khớp: khay cũng tính tăng tốc.
- B. Cố ý, giữ.
- **Đề xuất: A.**
- Nguồn: [di-vang.md](../../design/gdd/di-vang.md) dòng 116.

**9. Đổi múi giờ giữa ngày có thể thấy cơn mưa của ngày khác.**
- A. Chấp nhận (hiếm, vô hại).
- B. Sửa.
- **Đề xuất: A.**
- Nguồn: [mua-va-le-hoi.md](../../design/gdd/mua-va-le-hoi.md) dòng 130.

**10. Mọi người chơi có cùng lịch mưa trong một ngày.**
- A. Giữ: bạn bè cùng thấy mưa, dễ kiểm.
- B. Mỗi vườn một lịch riêng.
- **Đề xuất: A.**
- Nguồn: [mua-va-le-hoi.md](../../design/gdd/mua-va-le-hoi.md) dòng 131.

**11. Bắt đầu mùa trăng mới trả lại đủ lượt trò chơi nhỏ trong ngày** (tối đa 7 lần cả đời save).
- A. Giữ như một món quà khi về đầu vườn.
- B. Không trả lượt.
- **Đề xuất: A.**
- Nguồn: [tro-choi-nho.md](../../design/gdd/tro-choi-nho.md) dòng 127, 187.

## 4. Thỏ, sổ thỏ, chuyện đêm qua

**12. Bảng loài thỏ, các gói (cà rốt vàng, ưu đãi) và bảng lễ hội, hội chợ là hằng số trong code, không phải ScriptableObject**, trái luật 2 "dữ liệu là asset" trong `CLAUDE.md`.
- A. Giữ cả ba trong Core (để test chạy không cần Unity); ghi ngoại lệ vào luật 2.
- B. Chuyển cả ba sang ScriptableObject như trạm và nhiệm vụ.
- C. Chỉ chuyển bảng loài thỏ (hay đổi nhất); gói và lễ hội giữ trong Core.
- **Đề xuất: A.**
- Nguồn: [tho-va-so-suu-tam.md](../../design/gdd/tho-va-so-suu-tam.md) dòng 36, 231; [ADR-0002](../architecture/adr-0002-scriptableobject-data.md) dòng 100.

**13. Tính cách gán theo loài**: hai con cùng loài nói giống nhau.
- A. Giữ theo loài lúc này; theo từng con để cho #176.
- B. Làm theo từng con ngay.
- **Đề xuất: A.**
- Nguồn: [tho-va-so-suu-tam.md](../../design/gdd/tho-va-so-suu-tam.md) dòng 237.

**14. Đồ "tăng tốc vườn" và "thu nhập đi vắng" không có tác dụng khi thỏ đeo đang nghỉ.**
- A. Giữ, nhưng ghi rõ trên thẻ đồ "chỉ khi thỏ làm việc".
- B. Cho đồ luôn có tác dụng.
- **Đề xuất: A.**
- Nguồn: [tho-va-so-suu-tam.md](../../design/gdd/tho-va-so-suu-tam.md) dòng 162.

**15. Cổng mở đất đếm cả loài mùa và Thỏ Trăng Non**, còn sổ thỏ thì không.
- A. Giữ (dễ cho người chơi hơn).
- B. Đếm giống sổ thỏ.
- **Đề xuất: A.**
- Nguồn: [mo-rong-vuon-va-ban-do.md](../../design/gdd/mo-rong-vuon-va-ban-do.md) dòng 124 và câu mở 4.

**16. Chuyện "thân nhau" không xảy ra nếu nó đẩy thỏ qua mốc 5 hay 10 tim**, để người chơi tự thấy khoảnh khắc nhận quà tim.
- A. Đúng ý, giữ.
- B. Cho xảy ra.
- **Đề xuất: A.**
- Nguồn: [chuyen-dem-qua.md](../../design/gdd/chuyen-dem-qua.md) dòng 78.

**17. Chuyện "ngủ gật" (25 %) không có quà.**
- A. Giữ: chuyện để đọc, không phải phần thưởng.
- B. Thêm quà nhỏ.
- **Đề xuất: A.**
- Nguồn: [chuyen-dem-qua.md](../../design/gdd/chuyen-dem-qua.md) dòng 124.

**18. Chuyện thứ ba bị đẩy ra là mất hẳn**, có thể mất quà, trái tinh thần "không phạt khi đi vắng".
- A. Chuyện bị đẩy tự nhận quà vào ví rồi mới nhường chỗ.
- B. Giữ như cũ.
- C. Cho chứa nhiều chuyện hơn.
- **Đề xuất: A.**
- Nguồn: [chuyen-dem-qua.md](../../design/gdd/chuyen-dem-qua.md) dòng 125.

## 5. Nhiệm vụ

**19. Một loại điểm nuôi cả ba thanh ngày, tuần, tháng** (mỗi nhiệm vụ ngày 10 điểm).
- A. Đúng ý, giữ.
- B. Tách điểm riêng cho từng thanh.
- **Đề xuất: A.**
- Nguồn: [nhiem-vu-ngay-tuan-thang.md](../../design/gdd/nhiem-vu-ngay-tuan-thang.md) dòng 31.

**20. Nhận nhiệm vụ đôi khi tặng thêm một món đồ ngẫu nhiên**, chưa tài liệu nào nói tới.
- A. Giữ, ghi vào GDD.
- B. Bỏ.
- **Đề xuất: A.**
- Nguồn: [nhiem-vu-ngay-tuan-thang.md](../../design/gdd/nhiem-vu-ngay-tuan-thang.md) dòng 184.

## 6. Kiếm tiền, lưu vườn, lưu mây

**21. Bật cờ kiếm tiền giữa lúc chơi không tạo lại cửa hàng thật**; chỉ test và ảnh preview đổi cờ lúc chạy.
- A. Chấp nhận: cờ chỉ đổi khi mở game.
- B. Sửa để đổi lúc chạy.
- **Đề xuất: A.**
- Nguồn: [co-kiem-tien.md](../../design/gdd/co-kiem-tien.md) dòng 117.

**22. Lưu mây (iCloud) đang chạy trong bản iOS, không nằm sau cờ kiếm tiền.**
- A. Đúng: lưu mây giúp người chơi, không phải bán hàng; giữ ngoài cờ.
- B. Đưa vào sau cờ tới khi làm #39/#40.
- **Đề xuất: A.**
- Nguồn: [co-kiem-tien.md](../../design/gdd/co-kiem-tien.md) dòng 170.

**23. Save không mã hoá, không ký**: người chơi sửa tay được save trên máy mình.
- A. Chấp nhận (game offline, không bảng xếp hạng); vẫn chạy `/security-audit` trước Polish.
- B. Ký save để chống sửa.
- **Đề xuất: A.**
- Nguồn: [luu-vuon.md](../../design/gdd/luu-vuon.md) dòng 112.

**24. Save hỏng thì game lặng lẽ bắt đầu vườn mới**, người chơi tưởng mất vườn.
- A. Báo nhẹ và cho khôi phục bản sao lưu.
- B. Giữ như cũ.
- **Đề xuất: A.**
- Nguồn: [luu-vuon.md](../../design/gdd/luu-vuon.md) dòng 70.

**25. Mất điện đúng lúc ghi có thể chỉ còn `save.tmp`, mà game không đọc tệp đó.**
- A. Đọc `save.tmp` khi `save.json` vắng.
- B. Chấp nhận.
- **Đề xuất: A.**
- Nguồn: [luu-vuon.md](../../design/gdd/luu-vuon.md) dòng 72.

## 7. Âm thanh và tên gọi

**26. Tiếng mưa theo thanh Hiệu ứng, còn tiếng nền thường theo thanh Nhạc.**
- A. Giữ (mưa là hiệu ứng).
- B. Mưa theo thanh Nhạc.
- **Đề xuất: A.**
- Nguồn: [am-thanh-va-rung.md](../../design/gdd/am-thanh-va-rung.md) dòng 128.

**27. Tên code `MistSegment` còn chữ "sương"** dù vùng chưa mở không còn sương.
- A. Không đổi (chỉ là tên trong code).
- B. Đổi tên.
- **Đề xuất: A.**
- Nguồn: [mo-rong-vuon-va-ban-do.md](../../design/gdd/mo-rong-vuon-va-ban-do.md) dòng 175.

**28. Đoạn đất 7–9 có sẵn nhưng 16 trạm hiện tại không tới được.**
- A. Giữ cho trạm tương lai.
- B. Bỏ cho gọn.
- **Đề xuất: A.**
- Nguồn: [mo-rong-vuon-va-ban-do.md](../../design/gdd/mo-rong-vuon-va-ban-do.md) dòng 176.

## 8. Kiến trúc (chỉ để ghi lý do)

**29. Lý do cũ của hai quyết định kiến trúc**: lúc chọn "luật game ở Core thuần C#" (ADR-0001) có cân nhắc đặt luật trong MonoBehaviour không; và vì sao cờ kiếm tiền là hằng số trong Core thay vì tệp cấu hình (ADR-0004).
- A. Không nhớ / không quan trọng: ghi "không có phương án khác được cân nhắc".
- B. Có lý do (viết vài chữ).
- **Đề xuất: A.**
- Nguồn: [ADR-0001](../architecture/adr-0001-core-thuan-csharp.md) dòng 100; [ADR-0004](../architecture/adr-0004-co-monetization.md) dòng 107.

## 9. Việc đang làm

**30. Tách #146 (trạm, đồ, thỏ đứng 2.5D) thành hai story?** Phần code đã chạy một phần; phần hình bị gate thị giác chê và phải vẽ lại theo thỏ B (đã chọn 28/11; cách làm ở ADR-0008, Accepted 29/11, còn Q2 ở [ke-hoach-ui-art.md](../ke-hoach-ui-art.md)).
- A. Tách: **146A code** (billboard cho mọi thứ còn thiếu: cây, bể cá, cối, tiệm; nhãn World Space ba bậc; đổi trạng thái đồ bằng SpriteResolver; test) và **146B hình** (hình theo thỏ B, qua `visual-critic-gate`), 146B chờ ADR-0008.
- B. Giữ một story, đợi hình xong mới đóng.
- C. Tách nhưng cho 146A đóng ngay với phần đã làm, phần còn thiếu thành story mới.
- **Đề xuất: A.** 146A làm tiếp được không cần chờ hình; 146B đi theo kế hoạch UI art.
- Nguồn: [#146](https://github.com/KaneNguyen03/moon-rabbit-tea-garden/issues/146), bình luận ngày 27/11; [story-146](../../production/epics/vuon-2-5d/story-146-dung-dung-billboard.md).

---

Câu hỏi khác đang chờ chủ project nhưng không ghi `INTENT UNKNOWN` (để biết, không cần trả lời ở đây): Q2, Q3 ở [ke-hoach-ui-art.md](../ke-hoach-ui-art.md) (Q4 đã đóng; Q1, Q5, Q6, Q7 chốt 29/11); các mục "cần PO quyết" trong [bao-cao-po.md](../bao-cao-po.md); mục Open Questions cuối mỗi GDD.
