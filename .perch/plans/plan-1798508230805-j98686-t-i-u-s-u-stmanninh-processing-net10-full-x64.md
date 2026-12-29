# Tối ưu sâu STMAnNinh\Processing (net10.0-windows, Full, x64)

Phạm vi: chỉ bản Full, SDK pin 10.0.405, `FaceRecognition/STM_AnNinh.csproj`. Không đụng Plate/FireSmoke, không sửa `packages/`, `bin/`, `obj/`, native SDK khi chưa kiểm thử trên thiết bị thật.

## Đã kiểm chứng

- 371 file `.cs`. Nóng nhất: `Cameras/ucCamera.cs` (1369 dòng), `frmImageSetting.cs`, `frmDanhSachNguoiCB.cs`, `frmOption.cs`, `Forms/Main/MainForm.*`.
- `csproj` chưa có nhóm Release tường minh (`Optimize`, `TieredCompilation`, `PublishReadyToRun`, `ServerGarbageCollection`, `LangVersion`, `Nullable`). `EnableUnsafeBinaryFormatterSerialization` vẫn bật vì đang dùng DLL gốc `SilverSea.Video.ToolsX64`.
- Pg: `PgOptions.MaxPoolSize = 50`, `Db` mở `NpgsqlConnection` theo connection string mỗi lệnh, chưa dùng `NpgsqlDataSource` dùng chung. `DataTable` 84 lần.
- HTTP/AI: `Integration/Api/AiHttp.cs` đã dùng chung `HttpClient` + `SemaphoreSlim` (giữ). Còn `RestClient` 16 lần, `new HttpClient` 5 lần, `WebClient` 2 lần, `HttpGet` gọi `.GetAwaiter().GetResult()`.
- Ảnh: `Image.FromFile` 35 lần, `new Bitmap` 33, `new MemoryStream` 20. Nóng: `frmHienAnhGomNhom.cs`, `Core/Imaging/ImageService.cs`.
- `async void` 68, `BackgroundWorker` 76, `Task.Run` 79, `BeginInvoke` 29, `Thread.Sleep` 12, `GC.Collect` 3, `Span<` 0.
- JSON: `Newtonsoft` 96 lần, `JsonConvert` 86, `System.Text.Json` 0.
- `AppLog` đã dùng hàng đợi async + Serilog (giữ). Test hiện chỉ có `Tests/STM.Data.Tests` (PostgreSQL thật). Chưa có baseline hiệu năng.
- `dotnet list package --outdated` đã chạy thật, kết quả ở mục Package.

## Nguyên tắc

1. Designer trước, code-behind sau; không sửa tay `*.Designer.cs`/`*.resx` trừ ngoại lệ và phải báo cần mở lại Visual Studio.
2. `Form -> Repository -> Pg`. Form không viết SQL, không tự mở kết nối, không gọi HTTP/đọc file nặng trên luồng UI.
3. Một thay đổi một tầng. Sau mỗi thay đổi: build Release `x64` Full; chạm `Data/` hoặc `Core/Security` thì chạy `Tests/chay_test.ps1`. Không bàn giao khi chưa build.
4. Mọi phần trăm cải thiện đều là [CHƯA ĐO] cho đến khi có baseline Pha 0.

## Pha 0: Baseline

Đo: build Release x64 Full + cảnh báo; test `STM.Data.Tests`; startup tới MainForm và camera đầu tiên; camera 1/4/8/10 (FPS, frame drop, CPU, Working Set, GC Gen 0/1/2); Pg (pool thực tế, thời gian truy vấn, `GetTable`); AI/HTTP (p50/p95 `AiHttp`); ảnh (tải/resize/lưu, Bitmap không dispose, lock file). Lưu vào file baseline trong `Processing`. Không đo được trên máy thật thì ghi rõ, không chuyển Pha 2 trên giả định.

## Pha 1: Cấu hình build/runtime

Chỉ sửa `csproj`: chốt tường minh `Optimize`, `DebugType`, `TieredCompilation` cho Release; đánh giá `PublishReadyToRun` (đo startup/kích thước) và `ServerGarbageCollection` (mặc định không bật cho WinForms đơn tiến trình). Không bật `InvariantGlobalization`, không trim, không đổi sang self-contained. Tách riêng: chuyển `SilverSea.Video.ToolsX64` sang bản `net10` rồi tắt BinaryFormatter + bỏ package `System.Runtime.Serialization.Formatters`, chỉ khi có thiết bị camera để kiểm thử.

## Pha 2: Camera và hiển thị

`Cameras/ucCamera*`, `VeNhanhOCamera.cs`, `RtspQuaHttpRelay.cs`, `MainForm.HangDoiGiaoDien`, `MainForm.HienThiCanhBao`. Hồ sơ trước, rồi mới: pool `Bitmap`/`byte[]` qua `ArrayPool<T>`, tránh cấp phát trong vòng lặp frame; `DoubleBuffered`, giảm vẽ thừa; backpressure theo camera (bỏ frame cũ, giữ cơ chế claim `Interlocked` đã có); decode/xử lý nặng ra khỏi UI. Không viết lại `ucCamera` trong một lần.

## Pha 3: Ảnh và bộ nhớ

`ImageService.cs`, `frmHienAnhGomNhom.cs`, import/thêm ảnh, `ReportImages.cs`. `Image.FromFile` -> `FileStream` + `Image.FromStream` + dispose đúng; cache thumbnail LRU theo đường dẫn + mtime + kích thước đích; `SaveImage` qua stream với chất lượng JPEG cấu hình; rà 20 `new MemoryStream`; bỏ 3 `GC.Collect` thủ công nếu profile không cần.

## Pha 4: Pg / Npgsql / Dapper

`Data/Pg/*`, `Data/Repository/*`. Một `NpgsqlDataSource` dùng chung, giữ facade `Db` và API hiện tại; hạ `MaxPoolSize` 50 xuống mức đo được (đề xuất ban đầu 10-20, chỉ chốt sau baseline `pg_stat_activity`); truy vấn chặn UI chuyển sang async sẵn có; lưới/báo cáo thay `GetTable`/`DataTable` bằng danh sách kiểu mạnh + virtualization + `BeginUpdate`. Đánh giá bulk/COPY cho import chỉ sau khi đo số dòng thật. Không đổi namespace `Pg`.

## Pha 5: HTTP / AI / JSON

Giữ `AiHttp` dùng chung client. Chỉ đường AI nóng: `JsonConvert.SerializeObject` -> `System.Text.Json` sau khi so sánh payload với server AI. `HttpGet` chuyển async. Gộp `RestClient`/`WebClient`/`new HttpClient` về client dùng chung. Kiểm tra `HangGuiNen` có giới hạn/hủy/backpressure.

## Pha 6: UI và bất đồng bộ

`async void` chỉ giữ ở event handler, method nội bộ trả `async Task` + `CancellationToken`. `BackgroundWorker` (76) thay dần bằng `Task` + `IProgress<T>` qua Designer. Gom `BeginInvoke` qua `MainForm.HangDoiGiaoDien`. `Thread.Sleep` -> `Task.Delay`. DataGridView virtualization, không bind lại toàn bộ. Rà unsubscribe/dispose khi form/control đóng.

## Pha 7: Logging và cấu hình

Giữ hàng đợi async + Serilog. Guard mức log trước khi định dạng `Data`; cache cấu hình, chỉ nạp lại khi mtime thay đổi; không ghi byte ảnh lớn vào log.

## Pha 8: Package — nâng / thay / giữ / xóa (đã kiểm chứng bằng `dotnet list package --outdated` và grep)

Nâng patch/minor, gộp một đợt, build + test lại:
- `Newtonsoft.Json` 13.0.1 -> 13.0.4 (patch). Không bỏ Newtonsoft vội: 96 lần dùng; chỉ chuyển đường AI nóng sang `System.Text.Json` ở Pha 5.
- `Dapper` 2.1.35 -> 2.1.100; `Npgsql` 10.0.4 -> 11.0.0 chỉ sau `STM.Data.Tests` trên PostgreSQL thật.
- `FontAwesome.Sharp` 6.3.0 -> 6.6.0 (513 lần dùng nhưng chỉ icon enum, rủi ro thấp).
- `Ulid` 1.2.6 -> 2.0.1 (11 lần dùng, soát API trước).
- `PDFsharp-MigraDoc-gdi` 6.2.4 -> 6.5.1 (vẫn NU1701/GDI, chỉ nâng patch, chấp nhận cảnh báo).
- `GMap.NET.*` 2.1.7 -> 2.3.1, soát xem bản mới còn kéo `System.Data.SQLite` -> `EntityFramework` 6.4.4 transitive không.

Xóa (thừa, đã xác nhận bằng grep):
- `System.Data.SqlClient` 4.8.6: 0 lần dùng `SqlConnection` trong mã, xóa khỏi `csproj`, mất payload SNI native.
- File `packages.config` còn sót từ net48: không còn dùng vì project đã SDK-style `PackageReference`. Xóa sau khi xác nhận build không cần.

Thay thế, không nâng (nâng cũng vỡ API):
- `RestSharp` 106.12.0 -> bỏ, thay bằng `HttpClient` dùng chung theo mẫu `AiHttp`. Dùng đồng bộ `client.Execute(request)` ở 18 file: `EmployeeService`, `MainForm.HienThiCanhBao`, `ucCamera.KhoiChay`, `AIServer`, `NodeJSServer`, import, `FaceExtractionClient`, `PlateRecognitionClient`. Lợi ích: connection pooling, async, bỏ `GetAwaiter().GetResult()`.
- `Microsoft.Office.Interop.Excel` 15.0 -> chỉ dùng ở 2 chỗ chuyển XLS sang XLSX (`frmImportDataDSNhanVien`, `frmImportDataDSXe`), phụ thuộc máy phải có Excel, chạy COM chậm. Đánh giá thay bằng thư viện đọc XLS thuần .NET hoặc chặn XLS với thông báo rõ ràng. Không nâng lên 16.0.
- `EPPlus` 5.8.2 -> 8.7.4 là nhảy major: chỉ 3 file dùng (`frmImportDataDSNhanVien`, `frmImportDataDSXe`, `ExcelExporter`). Trước khi nâng phải xác nhận license/điều kiện bản 8.x và thay đổi API; đồng thời kiểm tra chain `Microsoft.Extensions.Configuration.Json` 5.0.0 bị EPPlus 5 kéo vào có bị loại bỏ không.

Nâng major có kiểm thử riêng, không gộp với đợt patch:
- `MQTTnet` 3.1.0 -> 5.2.0.1603 (và `MQTTnet.Extensions.ManagedClient` 3.1.0 -> 4.3.7.1207): chỉ tập trung ở `Integration/Mqtt/MqttClient_Publisher.cs`, soát API mới, kiểm thử broker thật.
- `Serilog` 2.11.0 -> 4.4.2, `Serilog.Sinks.File` 5.0.0 -> 8.0.0: chỉ `AppLog` (26 lần), kiểm thử định dạng/rotate file log.

Giữ nguyên có lý do:
- `NEST` 7.17.5: không có bản mới hơn (legacy), dùng `ElasticClient` ở `Configuration.cs:343,356`. Không nâng client khi server Elasticsearch vẫn ở bản 7; chỉ đổi client khi server lên bản mới.
- `CefSharp.WinForms.NETCore` 158.0.70: không có bản mới trong outdated, giữ. Cập nhật Chromium là việc nặng, chỉ làm khi cần.
- `VexTile.Clipper` 6.4.0: giữ; `NLog` 5.0.0 chỉ là transitive của Clipper, app không dùng NLog.
- `System.Windows.Forms.DataVisualization` prerelease: giữ (4 lần dùng).
- Package framework `System.IO.Ports`, `System.Management`, `System.ServiceProcess.ServiceController` giữ ở `10.0.0`: bản `11.0.1` dành cho .NET 11, không nâng khi target vẫn `net10.0-windows` và SDK pin 10.0.405. Tương tự `System.Runtime.Serialization.Formatters` 10.0.0 chỉ giữ tạm cho BinaryFormatter.

## Pha 9: Test và chống hồi quy

Test đơn vị cho logic thuần `Core/` (ánh xạ `Pg`, serialize AI, thumbnail/cache, hàng đợi); benchmark `BenchmarkDotNet` trong project riêng cho điểm đã tối ưu; kịch bản smoke lặp lại (khởi động, 1/4/8/10 camera, tra cứu, báo cáo, import) cùng định dạng baseline. Chạm `Data/` hoặc `Core/Security` chạy `Tests/chay_test.ps1`.

## Pha 10: Publish và bàn giao

`Installer/Publish-Net10.ps1 -Edition Full`, giữ framework-dependent. Bật ReadyToRun chỉ nếu Pha 1 chứng minh có lợi trên máy sạch. Mỗi pha bàn giao: file đã sửa, tầng, Platform `x64`, Edition `Full`, kết quả build Release và test thật, so với baseline.

Thứ tự: Pha 0 -> 1 -> 2 -> 3 -> 4 -> 5 -> 6 -> 7 -> 9 (song song từ Pha 2) -> 8 (đợt patch/minor ngay sau Pha 0, đợt major riêng) -> 10. Thiếu thời gian thì ưu tiên 0, 1, 2, 4.