## Mục tiêu

Mọi `catch` trong app Processing hiện chỉ ghi log hoặc bỏ trống sẽ báo cho người dùng một câu đọc được (`UserError.Text`), còn log vẫn ghi nguyên lỗi như hiện tại. Có ngưỡng chống ngập để không bắn popup liên tục từ luồng nền.

## Hiện trạng đã đo

- 142 khối `catch` trong `Forms/` không gọi trực tiếp `MessageBox` / `ErrorReporter` / `UserError`; nằm trên 35 file.
- 16 trong số đó đi qua helper `ShowError` cục bộ (ví dụ `frmBackup.cs:285`, `EventReportForm.cs:292`) — thực tế **đã** hiện, chỉ là không đếm được bằng filter.
- 126 khối thực sự im lặng: ~88 là `catch (Exception ex)` / `catch (Exception)`, 30 khối bắt loại cụ thể (`ObjectDisposedException`, `InvalidOperationException`, `OperationCanceledException`, `JsonReaderException`...).
- Nặng nhất: `MainForm.HangDoiGiaoDien.cs` (15), `frmDanhSachNguoiCB.cs` (11), `MainForm.Workers.cs` (11), `MainForm.HienThiCanhBao.cs` (11).
- 3 chỗ phơi `ex.Message` thô lên nhãn: `frmTraCuuNguoi.cs:143, 190, 206`.
- Khung chương trình: `Program.Main` nuốt lỗi khởi động; `Application_ThreadException` và `CurrentDomain_UnhandledException` chỉ ghi log.
- `ErrorReporter` (Core/Common) có sẵn `Show` + `Report` nhưng **0 chỗ dùng**; `Program.Main:52` gán `ErrorReporter.Show` = `MessageBox.Show`.
- Chưa có chống ngập cho hộp thoại (`UserError.Log` chỉ chống ngập cho log, 1 phút/cùng lỗi).

## Thiết kế

Một cửa duy nhất trong `Core/Common/ErrorReporter.cs`:

```
public static void HienLoi(Exception ex, string boiCanh = null)
```

- `UserError.Text(ex)` → ghi nguyên lỗi vào log, lấy câu cho người dùng.
- Chống ngập: khoá theo chuỗi câu báo + `boiCanh`, bỏ qua hộp thoại trùng trong 60 giây (cùng cơ chế `gate` đang có ở `UserError`, nhưng cho hộp thoại).
- Đúng luồng UI: nếu không phải luồng UI thì `BeginInvoke` lên form đang mở; không có form nào thì thôi, log đã ghi.
- `boiCanh` để chỗ gọi nói đang làm gì ("Chưa lưu được camera", "Không lấy được dữ liệu báo cáo") thay vì một câu chung.

Không đụng `Core/` hay `Data/` thêm `MessageBox`: vẫn là `ErrorReporter.Show` gán ở `Program.Main`.

## Các bước

1. **Core — `ErrorReporter`**: thêm `HienLoi(Exception, string)` kèm chống ngập và marshal lên luồng UI. Không sửa chỗ gọi nào. Build + `chay_test.ps1` để chắc tầng Core sạch.
2. **Khung chương trình — 2 chỗ**: `Application_ThreadException` gọi `HienLoi`; `Program.Main` nhánh `catch` khởi động hiện `MessageBox` câu `UserError.Text(ex)` rồi thoát (hiện tại thoát im lặng, người vận hành không biết vì sao). `CurrentDomain_UnhandledException` **giữ nguyên chỉ ghi log**: tiến trình đang sập, không show được an toàn; ghi rõ trong bàn giao.
3. **Nhóm A — catch trong sự kiện người dùng**: `btn*_Click`, `*_Load`, `OnLoad`, `OnFormClosed`, các `Task` sinh ra từ thao tác người dùng. Thay `AppLog.Add(...)` bằng `AppLog.Add(...)` + `ErrorReporter.HienLoi(ex, "<việc>")`, hoặc gọn hơn: chỉ `HienLoi(ex, "<việc>")` vì nó đã ghi log. Từng file một, mỗi lần một file để dễ lùi.
4. **Nhóm B — luồng nền và vòng lặp**: `MainForm.HangDoiGiaoDien.cs`, `MainForm.Workers.cs`, `MainForm.HienThiCanhBao.cs`, `MainForm.Mqtt.cs`, `MainForm.StartStop.cs`. Các chỗ này chạy hàng trăm lần mỗi phút nên **không** dùng hộp thoại: ghi `tsStatus` trên thanh trạng thái (`statusStrip1` có sẵn `tsStatus`) thay vì `MessageBox`. Chỉ những lỗi ở mức thao tác của người dùng trong các file này mới lên hộp thoại.
5. **Chuẩn hoá helper cục bộ**: 16 chỗ qua `ShowError` (frmBackup, EventReportForm, ImageReportForm, StatisticsReportForm) chuyển sang `ErrorReporter.HienLoi`, giữ nguyên câu bối cảnh. Chỉ làm sau khi bước 3–4 xong, để không trộn sửa cơ chế với sửa chỗ gọi.
6. **Ba chỗ phơi `ex.Message` thô**: `frmTraCuuNguoi.cs:143, 190, 206` → `"Lỗi: " + UserError.Text(ex)`.

## Bỏ qua có chủ đích (không sửa)

- 30 khối bắt loại cụ thể là bảo vệ bình thường: `ObjectDisposedException`, `InvalidOperationException when (IsDisposed || Disposing)`, `OperationCanceledException`, `JsonReaderException`. Không phải lỗi người dùng.
- `catch { }` trong đường nóng: `MachineHealthTracker.EventProcessed()`, `IoAlertRelayDriver.AllOff()` — bọc an toàn, hiện lên chỉ gây nhiễu.

## Kiểm tra và bàn giao

- Mỗi bước: MSBuild Release, `-p:Platform=x64`, `-p:Edition=Plate` và `-p:Edition=FireSmoke` (`STM_AnNinh.csproj` là SDK-style, không cần đăng ký `<Compile Include>`).
- Chạm `Core/`: chạy `STMAnNinh\Processing\Tests\chay_test.ps1` sau bước 1.
- Không sửa file `*.Designer.cs` nào trong kế hoạch này — không có thay đổi giao diện.
- Bàn giao: danh sách file đã sửa theo từng bước, số catch đã xử lý / còn lại, kết quả build và test thật.

## Rủi ro

- Người dùng thấy nhiều hộp thoại hơn trước — đó là mục đích, nhưng phải xem lại sau khi chạy thử một ngày: nếu có chỗ bật lên quá thường xuyên thì chuyển chỗ đó sang thanh trạng thái, không hạ ngưỡng chống ngập.
- Một số `catch (Exception ex)` hiện nuốt lỗi vì lỗi đó là bình thường trong luồng (ví dụ camera chưa sẵn sàng). Khi rà từng file ở bước 3, chỗ nào thuộc loại này thì để nguyên và ghi lại lý do trong bàn giao.