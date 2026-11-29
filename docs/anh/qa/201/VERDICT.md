# QA #201: độ nét bản web (29/11/2026)

Build: `tools/build-webgl.sh` trên commit `de4bd95` (cây file giống hệt `7758182` của nhánh PR), Unity 6000.6.10f1 Windows. Trình duyệt: Edge 158.0.4370.45 headless trên Windows 11, RTX 4070, cửa sổ 430×860, **tỉ lệ thiết bị thật** `--force-device-scale-factor=1|2|3` (không dùng giả lập DevTools, xem dưới). So sánh A/B: cùng `data`/`wasm`/`framework`, chỉ khác trang: `before.html` là template của `main`, `index.html` là template của PR.

## Kích thước bộ đệm canvas (vườn, sau khi chạm vào game)

| DPR | Ô pixel thiết bị của khung | Template cũ | PR #201 |
|---|---|---|---|
| 1 | 431,44 × 767 | 431 × 767 | 432 × 767 |
| 2 | 862,88 × 1534 | 863 × 1534 | 862 × 1534 |
| 3 | 1294,31 × 2301 | **863 × 1534** (phóng 1,5×) | 1294 × 2301 |

WebGPU và WebGL 2 (Edge `--disable-features=WebGPUService,WebGPU`, trang báo `WebGL 2 (fallback)`) cho đúng các số trên. Không có lỗi console ở cả 12 case.

Đổi cỡ cửa sổ sang 517×933 với PR: canvas 472×840 / 945×1680 / 1417×2520 ở DPR 1/2/3, khớp ô pixel; trả về 430×860 thì về lại số ban đầu. Chạm (touch giả lập CDP) vào nút bánh răng ở DPR 1, 2, 3, cả hai renderer: mở đúng màn Tạm dừng (`screens-and-touch.png`).

## Độ nét (phương sai Laplacian trên ảnh chụp, cao hơn là nét hơn)

| Vùng | DPR 1 cũ → PR | DPR 2 cũ → PR | DPR 3 cũ → PR |
|---|---|---|---|
| Thanh tab | 1731 → 2555 | 943 → 1388 | 183 → 828 |
| HUD trên (WebGPU) | 3559 → 4016 | 1510 → 1765 | 566 → 1146 |

Ở DPR 1 và 2 canvas chỉ khác 1 px nhưng ảnh vẫn nét hơn: với template cũ, bộ đệm 431 px bị kéo lên khung 431,44 px CSS nên trình duyệt nội suy lại cả khung (vạch ngăn mảnh cạnh "Arrange" mất hẳn, `dpr1-webgpu-200.png`). Bằng mắt: DPR 1 thấy rõ, DPR 2 rất nhỏ, DPR 3 rất rõ.

## Lỗi tìm thấy và đã sửa trong PR
Ở canvas 1294 px (DPR 3), nhãn "Tea power 100" bị cắt còn "Tea power" (cả WebGPU lẫn WebGL 2): best fit của `UnityEngine.UI.Text` có xuống dòng + cắt dòng, với font `DejaVuSans` của bản web, ở scale ≥ 1,2. Test mới `The_Tea_Bar_Name_Shows_Its_Whole_Number_At_Every_Screen_Scale` đỏ 3/7 trước khi sửa, xanh sau khi sửa; build lại hiện đủ "Tea power 100" (`tea-power-label.png`).

## Chưa đo được / giới hạn
- **FPS:** chỉ đo được nhịp `requestAnimationFrame` trong Edge headless: 141–165 Hz ở mọi case, cũ và PR như nhau; không phải số đo tải GPU thật. Khoảng 1 trên 4 lượt đo bị renderer headless treo tạm (gặp ở cả hai template, kèm cửa sổ không đổi cỡ được); chạy lại thì qua. FPS trên điện thoại DPR 3 thật: **chưa đo**.
- **Thu phóng trình duyệt (Ctrl +) và kéo sang màn khác DPR:** chưa kiểm được. Giả lập DevTools (`Emulation.setDeviceMetricsOverride`) không đổi `devicePixelContentBoxSize` của canvas theo DPR giả lập, nên canvas giữ số cũ; không kết luận được gì từ cách này. Lượt đầu dùng giả lập cho canvas 430×764 ở "DPR 2/3" với PR, sai vì lý do đó; với `--force-device-scale-factor` thì đúng.
- Safari (nhánh làm tròn `contentRect × devicePixelRatio`), Chrome Android, iPhone thật: chưa kiểm.

## Visual critic gate

```
VERDICT: REJECTED
1. pass - không có khớp nối nào đổi; cùng asset, chỉ đổi độ phân giải
2. pass - bố cục khớp giữa cũ và PR ở mọi DPR; nhãn "Tea power 100" giữ một dòng sau khi sửa
3. pass - bảng màu không đổi
4. pass - không thấy viền trắng/xám mới; mép chữ và icon sắc hơn ở DPR 1 và 3
5. pass - không liên quan
6. pass - tỉ lệ không đổi
7. fail - ở DPR 1 (khung 431 px) các nhãn nhỏ như "Tea power 100", "Still need 111", "Build · 1.40K", tên thỏ chỉ cao khoảng 7 px, không đọc được; có ở cả template cũ, PR không làm tệ hơn và không sửa (#200, cỡ chữ tối thiểu)
```

PR làm ảnh nét hơn và không gây lỗi nào còn lại trong các case đã chạy, nhưng màn chơi ở khung hẹp DPR 1 vẫn chưa đạt mục 7.
