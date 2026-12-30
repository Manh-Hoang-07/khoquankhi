# Kế hoạch: hiện lỗi lên màn hình cho app Processing

Ngày lập: 2026-12-29
Phạm vi: `STMAnNinh\Processing\FaceRecognition` (namespace `STM_AnNinh`, net10.0-windows, Full, x64)
Loại: kế hoạch thực hiện (chưa sửa code; chờ duyệt)

---

## 1. Yêu cầu

### 1.1 Yêu cầu của người dùng

- Khi có lỗi trong app Processing, người dùng phải **thấy** lỗi đó: một hộp thoại với câu tiếng người đọc được.
- **Log thật vẫn ghi ra file log như bình thường**: nguyên exception, stack trace, inner exception — không được mất chỉ tiết kỹ thuật.
- Áp dụng cho **tất cả** chỗ đang nuốt lỗi (142 khối `catch` trong `Forms\` không gọi `MessageBox`/`ErrorReporter`/`UserError`), không chỉ khung chương trình.
- Sửa ít nhất có thể, không đổi giao diện, không đổi tầng.

### 1.2 Ràng buộc từ `CODE_CHANGE_MECHANISM.md`

- Không thêm `MessageBox` / `Form` vào `Core/`, `Data/`. Mọi chỗ hiện lỗi đi qua `ErrorReporter.Show` gán ở `Program.Main`.
- Câu người dùng đọc được phải qua `UserError.Text(ex)`, không phơi `ex.Message`/`ex.ToString()` thô lên UI.
- Không sửa `*.Designer.cs` / `*.resx` trong kế hoạch này (không có thay đổi giao diện).
- `STM_AnNinh.csproj` là SDK-style: file `.cs` mới tự được biên dịch, không cần `<Compile Include>`.
- Build Release `-p:Platform=x64`, cả `-p:Edition=Plate` và `-p:Edition=FireSmoke` sau mỗi thay đổi.
- Chạm `Core/` thì chạy `STMAnNinh\Processing\Tests\chay_test.ps1`.
- Bàn giao nêu rõ file đã sửa, tầng, Platform, kết quả build/test thật.

---

## 2. Mục tiêu

### 2.1 Mục tiêu chính

1. Một cửa duy nhất để hiện lỗi: `ErrorReporter.HienLoi(Exception ex, string boiCanh = null)` trong `Core/Common/ErrorReporter.cs`.
2. Mọi khối `catch` đang nuốt lỗi được phân loại và xử lý: người dùng thao tác mà lỗi → hộp thoại; luồng nền / vòng lặp → hiện trên thanh trạng thái `tsStatus` của `MainForm` (không bắn popup liên tục).
3. Có ngưỡng chống ngập cho hộp thoại: cùng một lỗi, cùng bối cảnh, chỉ hiện 1 lần trong 60 giây.
4. Log vẫn nguyên vẹn: mỗi lần hiện lỗi đều đi kèm một dòng `AppLog.Add(LogType.Error, ..., ex)`.
5. Ba chỗ đang phơi `ex.Message` thô (`frmTraCuuNguoi.cs`) chuyển sang `UserError.Text(ex)`.

### 2.2 Không nằm trong mục tiêu (giữ nguyên)

- Giữ nguyên 30 khối `catch` bắt loại cụ thể là bảo vệ bình thường: `ObjectDisposedException`, `InvalidOperationException when (IsDisposed || Disposing)`, `OperationCanceledException`, `JsonReaderException`.
- Giữ nguyên `catch { }` trong đường nóng: `MachineHealthTracker.EventProcessed()`, `IoAlertRelayDriver.AllOff()`.
- `CurrentDomain_UnhandledException` giữ nguyên chỉ ghi log: tiến trình đang sập, không show hộp thoại an toàn.
- Không đổi namespace, không refactor hàng loạt, không sửa giao diện.

---

## 3. Hiện trạng đã đo

| Hạng mục | Số liệu | Nguồn |
|---|---|---|
| Khối `catch` trong `Forms\` không gọi `MessageBox`/`ErrorReporter`/`UserError` | 142 khối trên 35 file | quét file |
| Trong đó đi qua helper `ShowError` cục bộ (đã hiện, chỉ là không đếm được) | 16 | `frmBackup.cs:285`, `EventReportForm.cs:292`, `ImageReportForm.cs:144`, `StatisticsReportForm.cs:349` |
| Thực sự im lặng | 126 | ~88 là `catch (Exception ex)` / `catch (Exception)`, 30 khối loại cụ thể |
| File nặng nhất | `MainForm.HangDoiGiaoDien.cs` (15), `frmDanhSachNguoiCB.cs` (11), `MainForm.Workers.cs` (11), `MainForm.HienThiCanhBao.cs` (11) | quét file |
| Phơi `ex.Message` thô lên nhãn | 3 chỗ | `frmTraCuuNguoi.cs:143, 190, 206` |
| `ErrorReporter` có sẵn `Show` + `Report` nhưng 0 chỗ dùng | 0 | `Core/Common/ErrorReporter.cs` |
| Chống ngập cho hộp thoại | chưa có (`UserError.Log` chỉ chống ngập cho log) | `Core/Common/UserError.cs` |
| `MessageBox.Show` trong `Forms\` | 205 (122 dùng `UserError.Text`) | quét file |
| `Core/` / `Data/` có `MessageBox` | 6 (`DatabaseBootstrap.cs` 2, `AlertVideoPlayer.cs` 2, `EventVideoPlayer.cs` 2) — ngoài phạm vi kế hoạch này | quét file |

Cơ chế đã có, dùng đúng:

- `UserError.Text(ex)` ghi nguyên lỗi vào `AppLog` rồi trả câu người dùng đọc được: map `PostgresException` theo `SqlState`, `SocketException`/`WebException` → "Không kết nối được máy chủ...", `IOException` → "Không đọc hoặc ghi được file...", `OutOfMemoryException` → "Máy tính không đủ bộ nhớ...", lỗi lạ → "Đã xảy ra lỗi...". Nó đã tự ghi log (có khoá chống ngập 1 phút cho log).
- `Program.Main:52` gán `ErrorReporter.Show = message => MessageBox.Show(...)`.

---

## 4. Kế hoạch thực hiện

Thứ tự bắt buộc: 1 → 2 → 3 → 4 → 5 → 6. Mỗi bước build lại; không gộp bước.

### Bước 1. Core — thêm `ErrorReporter.HienLoi`

Sửa `STMAnNinh\Processing\FaceRecognition\Core\Common\ErrorReporter.cs`:

```csharp
public static void HienLoi(Exception ex, string boiCanh = null)
```

- Gọi `UserError.Text(ex)` để ghi log + lấy câu.
- Chống ngập cho hộp thoại: khoá theo chuỗi `boiCanh + "|" + câu`, bỏ qua hộp thoại trùng trong 60 giây.
- Đúng luồng UI: nếu đang ở luồng khác thì `BeginInvoke` lên form đang mở; không có form nào thì thôi (log đã ghi).
- `boiCanh` để chỗ gọi nói đang làm gì ("Chưa lưu được camera", "Không lấy được dữ liệu báo cáo").
- `ErrorReporter.Report(string)` giữ nguyên (tương thích ngược).

Build + `chay_test.ps1` để chắc tầng Core sạch. Không sửa chỗ gọi nào ở bước này.

### Bước 2. Khung chương trình — 2 chỗ

- `Program.Application_ThreadException`: gọi `ErrorReporter.HienLoi(e.Exception, "Lỗi trên luồng giao diện")` (hiện tại chỉ ghi log).
- `Program.Main`, nhánh `catch` khởi động: hiện `MessageBox` câu đã `UserError.Text(ex)` rồi thoát (hiện tại thoát im lặng, người vận hành không biết vì sao).
- `CurrentDomain_UnhandledException`: giữ nguyên chỉ ghi log.

### Bước 3. Nhóm A — catch trong sự kiện người dùng

`btn*_Click`, `*_Load`, `OnLoad`, `OnFormClosed`, các `Task` sinh ra từ thao tác người dùng.

- Thay `AppLog.Add(...)` bằng `ErrorReporter.HienLoi(ex, "<việc>")` (vì nó đã ghi log, không cần giữ cả hai).
- Làm **từng file một**, mỗi lần một file để dễ lui.
- Dự kiến các file: `frmDanhSachNguoiCB.cs` (11), `frmChiTietNguoiCB.cs` (8), `ThongTinChiTietCanhBao.cs` (7), `EventReportForm.cs` (7), `MainForm.cs` (6), `ThongTinKhuonMatKhac.cs` (5), `ImageReportForm.cs` (4), `frmBackup.cs` (4), `frmDanhSachXeCB.cs` (3), `ThongTinBienSo.cs` (3), `ThongTinKhuonMatGiong.cs` (3), `StatisticsReportForm.cs` (3), `frmImageSetting.cs` (3), `frmTraCuuNguoi.cs` (3), `frmThemAnhKhuonMat.cs` (3), `NotifyConfigStore.cs` (3), `frmSystemConfiguration.cs` (3), `frmDuLieuHeThong.cs` (3), `ActivityLogReportForm.cs` (2), `QuickAddForm.cs` (2), `frmTTXuLyKhuonMat.cs` (2), và các file 1 khối còn lại.
- Chỗ nào phát hiện lỗi đó là bình thường trong luồng (ví dụ camera chưa sẵn sàng): để nguyên, ghi lại lý do trong bàn giao.
- Mỗi file: build Release x64 để chắc chắn sau khi sửa.

### Bước 4. Nhóm B — luồng nền và vòng lặp

Các file: `MainForm.HangDoiGiaoDien.cs` (15), `MainForm.Workers.cs` (11), `MainForm.HienThiCanhBao.cs` (11), `MainForm.Mqtt.cs` (4), `MainForm.StartStop.cs` (4).

- Các chỗ này chạy hàng trăm lần mỗi phút → **không** dùng hộp thoại.
- Ghi lỗi lên thanh trạng thái: label `tsStatus` có sẵn trên `statusStrip1` của `MainForm`.
- Chỉ những lỗi ở mức thao tác của người dùng trong các file này mới lên hộp thoại.
- Dự kiến thêm một hàm trên `MainForm` để đặt `tsStatus.Text` đúng luồng UI.

### Bước 5. Chuẩn hoá helper cục bộ (16 chỗ)

Bốn form tự viết `ShowError` riêng — chuyển về `ErrorReporter.HienLoi`, giữ nguyên câu bối cảnh:

- `frmBackup.cs:285` (`ShowError(string what, Exception ex)`)
- `EventReportForm.cs:292`, `ImageReportForm.cs:144`, `StatisticsReportForm.cs:349`

Chỉ làm sau khi bước 3–4 xong, để không trộn "sửa cơ chế" với "sửa chỗ gọi".

### Bước 6. Ba chỗ phơi `ex.Message` thô

`Forms\Records\frmTraCuuNguoi.cs` dòng 143, 190, 206:

```csharp
// trước
lblTong.Text = "Lỗi: " + ex.Message;
// sau
lblTong.Text = "Lỗi: " + UserError.Text(ex);
```

---

## 5. Kết quả mong đợi

### 5.1 Hành vi sau khi xong

| Khi nào | Trước | Sau |
|---|---|---|
| Người dùng bấm nút / mở form mà lỗi | Im lặng (nhiều chỗ) | Hộp thoại `UserError.Text` + log đầy đủ |
| Lỗi trên luồng giao diện | Chỉ ghi log | Hộp thoại + log |
| Lỗi khởi động chương trình | Thoát im lặng | Hộp thoại lý do + log rồi thoát |
| Lỗi luồng nền / camera / hàng đợi | Chỉ ghi log | Dòng đỏ trên `tsStatus` + log |
| Lỗi lặp lại 60 giây | — | Không bắn lại hộp thoại trùng |
| Lỗi CSDL, mất mạng, sai mật khẩu | — | Câu tiếng Việt đã map, không stack trace |
| Tra cứu người bị lỗi | `ex.Message` thô lên nhãn | Câu `UserError.Text` |

### 5.2 Sản phẩm bàn giao

- Danh sách file đã sửa theo từng bước, kèm tầng (`Core`, `Forms`).
- Số khối `catch` đã xử lý / còn lại, lý do các chỗ để nguyên.
- Kết quả build thật (Release x64, Edition `Plate` và `FireSmoke`).
- Kết quả `chay_test.ps1` sau bước 1.
- Ghi chú hướng dẫn chạy thử: thấy hộp thoại, thấy dòng trạng thái, kiểm file log có đủ stack trace.

### 5.3 Tiêu chí chấp nhận

- Không còn khối `catch (Exception ex)` nào trong `Forms\` chỉ ghi log mà không hiện lỗi, trừ danh sách bỏ qua có chủ đích.
- Không có `ex.Message`/`ex.ToString()` nào mới đi thẳng lên giao diện.
- Build Release x64 xanh cho cả hai Edition.
- `chay_test.ps1` xanh.
- Không file `*.Designer.cs` nào bị sửa.

---

## 6. Rủi ro

- **Người dùng thấy nhiều hộp thoại hơn trước** — đó là mục đích, nhưng phải xem lại sau khi chạy thử một ngày. Chỗ nào bật lên quá thường xuyên thì chuyển chỗ đó sang thanh trạng thái, **không hạ ngưỡng chống ngập**.
- **Một số `catch (Exception ex)` nuốt lỗi vì lỗi đó là bình thường trong luồng** (ví dụ camera chưa sẵn sàng). Khi rà từng file ở bước 3, chỗ nào thuộc loại này thì để nguyên và ghi lại lý do trong bàn giao.
- **Luồng không phải UI**: `HienLoi` phải marshal lên UI, nếu không sẽ ném `InvalidOperationException` chéo luồng. Kiểm tra ở bước 1 trước khi áp cho luồng nền.
- **Mất log**: vì `UserError.Text` đã ghi log, thay `AppLog.Add` bằng `HienLoi` là an toàn; nhưng phải kiểm tra `UserError.Log` khoá chống ngập 1 phút có làm mất các lỗi khác nhau trong cùng phút hay không (nó khoá theo loại + message + base message).

---

## 7. Ghi chú phạm vi

- 6 chỗ `MessageBox.Show` trong `Core\` và `Data\` (`DatabaseBootstrap.cs` đã dùng `UserError.Text` đúng chuẩn; `AlertVideoPlayer.cs:76,82`, `EventVideoPlayer.cs:159,203` chưa rà) — không nằm trong kế hoạch này, có thể làm kế hoạch sau.
- App Processing dùng SDK-style csproj, nên file mới không cần đăng ký `<Compile Include>`. Nếu thêm file `.cs` mới, phải đặt đúng namespace = `STM_AnNinh` + đường dẫn thư mục.
