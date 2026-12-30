# Mốc đo RAM / CPU — lưu ảnh qua mạng (UNC)

Ghi lại ngày 2026-12-30 để so sánh khi chuyển sang lưu local. Mốc này đo
trên build đã bỏ `PathImageAIObjBuffer` (commit `c572df31`, build
16:25:59), app chạy `CMS-AIS.exe` PID 33952 từ 16:26:04.

## Cấu hình đang chạy lúc đo

- `machine.imageFolder = \\192.168.1.106\Share` (UNC, thư mục gốc share)
- `machine.shareCredential.taiKhoan = ADMIN` (trần, chưa phải
  `DESKTOP-9UA4627\ADMIN`)
- Máy đo: 24 CPU, RAM tổng 31,69 GB, trống vật lý ~14,97 GB
- App: `bin\x64\Release\CMS-AIS.exe` (Release, x64, Edition=Full)

## Mẫu đo (3 mẫu, mỗi mẫu 10 giây)

| Mẫu | Giờ | WorkingSet | Private | CPU%* | Threads | Handles |
|---|---|---|---|---|---|---|
| 1 | 16:28:38 | 1.619 MB | 3.424 MB | 4,61% | 330 | 3.223 |
| 2 | 16:28:48 | 1.585 MB | 3.385 MB | 4,80% | 330 | 3.339 |
| 3 | 16:28:58 | 1.617 MB | 3.390 MB | 4,20% | 328 | 3.614 |

* CPU% tính theo tổng CPU của process chia cho 24 nhân vật lý, đo
delta `TotalProcessorTime` trên cửa sổ 10 giây. Tổng CPU tích lũy lúc
mẫu 3: 174,1 giây.

Ghi chú: VM (`VirtualMemorySize64`) ~2.274.470 MB, giá trị này của
.NET runtime không phải RAM thực — không dùng làm thước đo.

## Log `managedRamMb` (phát hiện giao diện đứng, trích `app_20261230.jsonl`)

| Giờ | managedRamMb | lastTask |
|---|---|---|
| 16:15:18 | 11 | |
| 16:20:10 | 11 | |
| 16:21:13 | 1.081 | HienThiBSLenGiaoDien |
| 16:23:20 | 11 | |
| 16:23:37 | 429 | HienThiBSLenGiaoDien |
| 16:23:47 | 581 | HienThiBSLenGiaoDien |
| 16:24:05 | 759 | HienThiBSLenGiaoDien |
| 16:26:28 | 11 | |

Đọc: `managedRamMb = 11` ở các dòng không có `lastTask` là điểm đo
trước khi hàng đợi hiển thị chạy (chưa có sự kiện vào giao diện).
Mẫu tăng 429 → 581 → 759 trong 28 giây, luôn gắn với
`HienThiBSLenGiaoDien`, là bằng chứng RAM phình theo sự kiện hiển thị,
không phải theo thời gian chạy.

## Cách so sánh khi thử local

1. Chuyển cấu hình sang thư mục local (ví dụ `D:\DuLieuAnh`), khởi động
   lại app, để chạy đến khi có sự kiện biển số/khuôn mặt.
2. Đo lại 3 mẫu 10 giây như trên: PID, WS_MB, Priv_MB, CPU_pct,
   Threads, Handles.
3. Lấy `managedRamMb` các dòng `lastTask=HienThiBSLenGiaoDien` trong
   log mới. Nếu vẫn tăng theo sự kiện, thì điểm nghẽn nằm ở hàng đợi
   thẻ/gom nhóm, không phải ở UNC.

## Mốc đo lại (local) — 2026-12-30 16:33–16:34

Chuyển sang local bằng tay, khởi động lại app: PID 3308 từ 16:32:56.
Cấu hình lúc đo: `machine.imageFolder = D:\DuLieuAnh`, ghi file thật
đã thấy (Cam4/Cam5 lúc 16:34:14). CPU% tính giống mốc UNC.

| Mẫu | Giờ | WorkingSet | Private | CPU% | Threads | Handles |
|---|---|---|---|---|---|---|
| 1 | 16:33:52 | 1.204 MB | 2.743 MB | 4,84% | 339 | 3.263 |
| 2 | 16:34:02 | 1.245 MB | 2.797 MB | 4,27% | 339 | 3.531 |
| 3 | 16:34:12 | 1.462 MB | 2.897 MB | 4,99% | 339 | 3.443 |

So sánh với mốc UNC (16:28–16:28:58): WS 1.585–1.619 MB, Private
3.385–3.424 MB, CPU 4,20–4,80%. Mốc local Private thấp hơn khoảng
0,5–0,6 GB trong ba mẫu đầu, nhưng mẫu 3 đã leo 2.897 MB và
`managedRamMb` 905 lúc 16:31:52 (task `HienThiBSLenGiaoDien`) chứng tỏ
phần phình vẫn tăng theo sự kiện khi ở local. CPU không đổi (4,2–5,0%
cả hai chế độ).

Dòng lỗi mới duy nhất (16:32:43, file lỗi lên 331 dòng):
`HttpRequestException: No connection could be made ... (192.168.1.117:85)`
— đường đọc qua cổng 85 vẫn còn gọi tới máy chủ ảnh 192.168.1.117 dù
đang ở local. Không liên quan trực tiếp tới mức RAM, nhưng nên kiểm
tra `ReportImages.ImageServerHost` đang lấy IP từ đâu.

## Vẫn chưa kiểm chứng

- Bản đo trên đã bỏ 8 lần `File.ReadAllBytes` vào `PathImageAIObjBuffer`
  (commit `c572df31`), nhưng các mẫu vẫn ở mức Private ~3,4 GB. Chưa có
  bằng chứng mức này là "bình thường" cho 5 camera; cần mốc local để
  tách hai nguyên nhân: đường đọc ảnh qua mạng so với hàng đợi thẻ.
- Cấu hình vẫn lưu tài khoản trần `ADMIN`. Nếu session Explorer không
  mở sẵn, `DamBaoKetNoi` sẽ lỗi và `Resolve()` rơi về
  `D:\DuLieuAnh` (fallback từ commit `d95d08f2`) — lúc đó bản đo không
  còn là "ghi thật qua UNC" nữa.
