# Architecture Traceability Index

Last Updated: 2026-11-29 (`/architecture-review full`, issue #231)
Engine: Unity 6000.6.10f1 (URP 17.6)

ID cố định ở [tr-registry.yaml](tr-registry.yaml). Báo cáo đầy đủ: [architecture-review-2026-11-29.md](architecture-review-2026-11-29.md).

## Coverage Summary
- Total requirements: 42
- Covered: 23 (55 %) bởi ADR Accepted
- Covered (Proposed): 0
- Partial: 11 (TR-tho-004: ADR-0008 Accepted 29/11, phần đổi màu lông chờ Q5)
- Gaps: 8

## Full Matrix

| Requirement ID | GDD | System | Layer | Requirement | ADR Coverage | Status |
|---|---|---|---|---|---|---|
| TR-tram-001 | [tram-va-thu-nhap.md](../../design/gdd/tram-va-thu-nhap.md) | Trạm và thu nhập | Core | Giá, thu nhập, chu kỳ trạm và tăng cấp tính trong Core, kiểm được không cần Unity | ADR-0001 | ✅ |
| TR-tram-002 | [tram-va-thu-nhap.md](../../design/gdd/tram-va-thu-nhap.md) | Trạm và thu nhập | Core | Số liệu 16 trạm và 4 nâng cấp vườn là asset ScriptableObject, Core nhận Def thuần | ADR-0002 | ✅ |
| TR-tram-003 | [tram-va-thu-nhap.md](../../design/gdd/tram-va-thu-nhap.md) | Trạm và thu nhập | Core | Thu nhập chạy trong một nhịp duy nhất (Simulation.Tick gọi từ GameRunner.Update), không thêm Update() mới | ADR-0001 | ⚠️ Partial |
| TR-tram-004 | [tram-va-thu-nhap.md](../../design/gdd/tram-va-thu-nhap.md) | Trạm và thu nhập | Presentation | Trạm hiện đứng trên vườn 2.5D và chạm được | ADR-0005, ADR-0006 | ✅ |
| TR-tho-001 | [tho-va-so-suu-tam.md](../../design/gdd/tho-va-so-suu-tam.md) | Thỏ và sổ sưu tầm | Core | Luật thỏ (đến, ghép, tim, bộ sưu tập) nằm trong Core | ADR-0001 | ✅ |
| TR-tho-002 | [tho-va-so-suu-tam.md](../../design/gdd/tho-va-so-suu-tam.md) | Thỏ và sổ sưu tầm | Core | Bảng loài thỏ là dữ liệu; hiện là hằng C# RabbitKinds.Table (ngoại lệ chưa quyết) | ADR-0002 | ⚠️ Partial |
| TR-tho-003 | [tho-va-so-suu-tam.md](../../design/gdd/tho-va-so-suu-tam.md) | Thỏ và sổ sưu tầm | Presentation | Thỏ làm việc ở trạm và nghỉ tay bằng Animator/clip, không toán hoạt ảnh C# | ADR-0005 | ✅ |
| TR-tho-004 | [tho-va-so-suu-tam.md](../../design/gdd/tho-va-so-suu-tam.md) | Thỏ và sổ sưu tầm | Presentation | Thỏ là khung sprite cắt từ video; giống thỏ đổi màu lông theo dữ liệu | ADR-0008 | ⚠️ Partial |
| TR-vuon-001 | [mo-rong-vuon-va-ban-do.md](../../design/gdd/mo-rong-vuon-va-ban-do.md) | Mở rộng vườn và bản đồ | Core | Lưới vườn, đoạn đất, cổng mở và chế độ Bố trí tính trong Core (GardenGrid, Layout) | ADR-0001 | ✅ |
| TR-vuon-002 | [mo-rong-vuon-va-ban-do.md](../../design/gdd/mo-rong-vuon-va-ban-do.md) | Mở rộng vườn và bản đồ | Presentation | Camera nghiêng kéo/zoom trong giới hạn đảo, chạm ô qua GardenFraming.TileAt | ADR-0006 | ✅ |
| TR-vuon-003 | [mo-rong-vuon-va-ban-do.md](../../design/gdd/mo-rong-vuon-va-ban-do.md) | Mở rộng vườn và bản đồ | Presentation | Bản đồ vườn (#91) render theo yêu cầu vào RenderTexture | ADR-0005, ADR-0006 | ✅ |
| TR-divang-001 | [di-vang.md](../../design/gdd/di-vang.md) | Đi vắng | Feature | Trả bù đi vắng theo now − LastSeen có trần giờ, cùng đường cho khung dài hơn 2 giây | ADR-0001 | ✅ |
| TR-divang-002 | [di-vang.md](../../design/gdd/di-vang.md) | Đi vắng | Foundation | Nguồn thời gian tiêm được và chống lùi đồng hồ cho mọi hệ thống theo ngày/giờ | — | ❌ Gap |
| TR-divang-003 | [di-vang.md](../../design/gdd/di-vang.md) | Đi vắng | Feature | Thông báo đi vắng/quay lại qua Platform/Notifications | ADR-0003 | ⚠️ Partial |
| TR-divang-004 | [di-vang.md](../../design/gdd/di-vang.md) | Đi vắng | Feature | ×2 đi vắng qua video, trần 1/ngày, không có nhà cung cấp khi cờ tắt | ADR-0003, ADR-0004 | ✅ |
| TR-kiemtien-001 | [co-kiem-tien.md](../../design/gdd/co-kiem-tien.md) | Cờ kiếm tiền | Foundation | Một cờ Features.Monetization, mặc định tắt, giữ quyền lợi đã trả | ADR-0004 | ✅ |
| TR-kiemtien-002 | [co-kiem-tien.md](../../design/gdd/co-kiem-tien.md) | Cờ kiếm tiền | Foundation | Cửa hàng, quảng cáo, analytics đi qua seam có bản an toàn mặc định | ADR-0003 | ✅ |
| TR-kiemtien-003 | [co-kiem-tien.md](../../design/gdd/co-kiem-tien.md) | Cờ kiếm tiền | Foundation | Mỗi giao dịch trả đúng một lần; save nhớ 64 mã giao dịch | ADR-0003 | ✅ |
| TR-kiemtien-004 | [co-kiem-tien.md](../../design/gdd/co-kiem-tien.md) | Cờ kiếm tiền | Foundation | Lưu mây, tài khoản và xin đánh giá qua seam ICloudSave, IAccountService, IReviewPrompt | ADR-0003 | ⚠️ Partial |
| TR-nhiemvu-001 | [nhiem-vu-ngay-tuan-thang.md](../../design/gdd/nhiem-vu-ngay-tuan-thang.md) | Nhiệm vụ ngày/tuần/tháng | Feature | Nhiệm vụ ngày/tuần/tháng đổi trong Core theo ngày đã kẹp chống lùi | ADR-0001 | ✅ |
| TR-nhiemvu-002 | [nhiem-vu-ngay-tuan-thang.md](../../design/gdd/nhiem-vu-ngay-tuan-thang.md) | Nhiệm vụ ngày/tuần/tháng | Feature | 47 nhiệm vụ là asset QuestData | ADR-0002 | ✅ |
| TR-nhiemvu-003 | [nhiem-vu-ngay-tuan-thang.md](../../design/gdd/nhiem-vu-ngay-tuan-thang.md) | Nhiệm vụ ngày/tuần/tháng | Feature | Vé tháng chỉ còn hàng miễn phí khi cờ tắt | ADR-0004 | ✅ |
| TR-tiem-001 | [tiem-va-ca-rot-vang.md](../../design/gdd/tiem-va-ca-rot-vang.md) | Tiệm và cà rốt vàng | Feature | Ba gói cà rốt vàng và khôi phục giao dịch qua IStorefront | ADR-0003 | ✅ |
| TR-tiem-002 | [tiem-va-ca-rot-vang.md](../../design/gdd/tiem-va-ca-rot-vang.md) | Tiệm và cà rốt vàng | Feature | Không nút mua, không giá khi cờ tắt | ADR-0004 | ✅ |
| TR-tiem-003 | [tiem-va-ca-rot-vang.md](../../design/gdd/tiem-va-ca-rot-vang.md) | Tiệm và cà rốt vàng | Feature | Vật phẩm (mũ, bùa, đèn) là asset ItemData | ADR-0002 | ✅ |
| TR-tiem-004 | [tiem-va-ca-rot-vang.md](../../design/gdd/tiem-va-ca-rot-vang.md) | Tiệm và cà rốt vàng | Feature | Gói, ưu đãi, lễ hội là mảng tĩnh trong Core thay vì asset | ADR-0002 | ⚠️ Partial |
| TR-tronho-001 | [tro-choi-nho.md](../../design/gdd/tro-choi-nho.md) | Trò nhỏ | Feature | Luật trò nhỏ (lượt ngày, trần thưởng) nằm trong Core | ADR-0001 | ✅ |
| TR-tronho-002 | [tro-choi-nho.md](../../design/gdd/tro-choi-nho.md) | Trò nhỏ | Feature | Thêm lượt qua video (Ads.ExtraRound) | ADR-0003 | ✅ |
| TR-tronho-003 | [tro-choi-nho.md](../../design/gdd/tro-choi-nho.md) | Trò nhỏ | Presentation | Màn trò nhỏ là view uGUI dựng bằng code, mở trên GardenScreen | — | ❌ Gap |
| TR-mua-001 | [mua-va-le-hoi.md](../../design/gdd/mua-va-le-hoi.md) | Mùa và lễ hội | Feature | Mùa, lễ và hội chợ theo ngày trong Core, không mở lại khi lùi đồng hồ | ADR-0001 | ✅ |
| TR-mua-002 | [mua-va-le-hoi.md](../../design/gdd/mua-va-le-hoi.md) | Mùa và lễ hội | Feature | Mưa theo giờ địa phương, lịch seed theo số ngày | ADR-0001 | ⚠️ Partial |
| TR-luu-001 | [luu-vuon.md](../../design/gdd/luu-vuon.md) | Lưu vườn | Foundation | Save JSON có phiên bản (CurrentVersion), nâng cấp tiến, chỉ đọc khi save mới hơn bản game | — | ❌ Gap |
| TR-luu-002 | [luu-vuon.md](../../design/gdd/luu-vuon.md) | Lưu vườn | Foundation | Ghi an toàn qua save.tmp rồi đổi tên; giữ save.bad.json khi hỏng | — | ❌ Gap |
| TR-luu-003 | [luu-vuon.md](../../design/gdd/luu-vuon.md) | Lưu vườn | Foundation | Đồng bộ mây chọn bản theo tóm tắt và hỏi người chơi khi mây đi trước | ADR-0003 | ⚠️ Partial |
| TR-amthanh-001 | [am-thanh-va-rung.md](../../design/gdd/am-thanh-va-rung.md) | Âm thanh và rung | Presentation | Âm thanh qua Sfx tĩnh và SoundBank ScriptableObject; nhạc theo giờ và mùa | ADR-0002 | ⚠️ Partial |
| TR-amthanh-002 | [am-thanh-va-rung.md](../../design/gdd/am-thanh-va-rung.md) | Âm thanh và rung | Presentation | Rung qua seam IHapticMotor, bản giả đếm xung trong Editor | ADR-0003 | ⚠️ Partial |
| TR-amthanh-003 | [am-thanh-va-rung.md](../../design/gdd/am-thanh-va-rung.md) | Âm thanh và rung | Presentation | Cài đặt tiếng và rung nằm trong PlayerPrefs, ngoài save | — | ❌ Gap |
| TR-chuyendem-001 | [chuyen-dem-qua.md](../../design/gdd/chuyen-dem-qua.md) | Chuyện đêm qua | Feature | Chuyện đêm qua tung khi nhận đi vắng, trong Core, có seed | ADR-0001 | ✅ |
| TR-chuyendem-002 | [chuyen-dem-qua.md](../../design/gdd/chuyen-dem-qua.md) | Chuyện đêm qua | Feature | Khối "overnight" trong save, nhận một lần vào đúng ví | — | ❌ Gap |
| TR-nentang-001 | [game-concept.md](../../design/gdd/game-concept.md) | Nền tảng (game concept) | Platform | Màn dọc, vùng an toàn, chữ vi/en qua Unity Localization và phông có dấu | — | ❌ Gap |
| TR-nentang-002 | [game-concept.md](../../design/gdd/game-concept.md) | Nền tảng (game concept) | Platform | Bản web WebGPU với dự phòng WebGL 2, canvas khớp DPR | — | ❌ Gap |
| TR-nentang-003 | [game-concept.md](../../design/gdd/game-concept.md) | Nền tảng (game concept) | Platform | Vườn 2.5D đạt nhịp hình trên máy tối thiểu (Snapdragon 665, iPhone 11) trong ngân sách bộ nhớ hình | ADR-0006, ADR-0008 | ⚠️ Partial |

## Known Gaps

| TR-ID | Layer | Yêu cầu | ADR đề xuất |
|---|---|---|---|
| TR-luu-001, TR-luu-002, TR-chuyendem-002 | Foundation | Định dạng save, phiên bản, ghi an toàn, khối mới | `/architecture-decision "Định dạng save và nâng cấp phiên bản"` (architecture.md Required ADR #1) |
| TR-divang-002 | Foundation | Nguồn thời gian tiêm được, chống lùi đồng hồ | `/architecture-decision "Nguồn thời gian"` (#2) |
| TR-tronho-003 | Presentation | UI dựng bằng code với uGUI | `/architecture-decision "UI dựng bằng code với uGUI"` (#3) |
| TR-amthanh-003 | Presentation | Cài đặt người chơi trong PlayerPrefs | gộp vào ADR save (#1): PlayerPrefs dùng chung mọi checkout là nguồn test chập chờn #188, #191 |
| TR-nentang-001 | Platform | Màn dọc, chữ vi/en, phông có dấu | `/architecture-decision "Chữ và bản địa hoá"` (#6) |
| TR-nentang-002 | Platform | Bản web WebGPU/WebGL 2, DPR | `/architecture-decision "Bản web"` (#5) |

## Superseded Requirements

Chưa có (lần đầu dựng registry).
