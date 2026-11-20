# Kế hoạch chuyển STM_Monitor_MayTinh sang PostgreSQL (chỉ project này) — bản 2

Soạn lại 2026-11-19. DB **dùng chung với STM_CanhBao_Server** (`dbstmanninh_test`). Phạm vi: **chỉ `STM_Monitor_MayTinh\STM_Monitor`**: agent chạy trên từng máy được giám sát, ghi trạng thái và cảnh báo vào DB để Server hiển thị. Không liên quan giao thông.

## Trạng thái
| Phần | Trạng thái |
|---|---|
| Hạ tầng `Pg`, NuGet, `Configuration`, bỏ `SilverSea.Databases` | **đã làm** |
| `MonitorRepository` (cập nhật trạng thái, thêm cảnh báo), nối vào `MainForm` | **đã làm** |
| `GetRecentStatus` ở Server/Client/KhaiThac so với đồng hồ DB | **đã làm** |
| Biên dịch thử toàn bộ project (net48 x86): 0 lỗi | **đã làm** |
| Build Visual Studio, thử trên máy giám sát thật, role PG, triển khai | **còn lại** (do bạn chạy) |
Chi tiết đã thực hiện: mục 7.

## 1. Hiện trạng (đã đo)
- Phần mềm **chạy trên từng máy tính được giám sát** (agent): đo CPU, RAM, mạng, ổ đĩa, trạng thái phần mềm, rồi **ghi vào DB** để `STM_CanhBao_Server` hiển thị (Server đọc bảng này, không nhận từ agent qua MQTT). WinForms .NET Framework 4.8, x86/x64, ~5 500 dòng (`MainForm.cs` 2 219, `RecycleController.cs`, `Configuration.cs` 867).
- **Chỉ 2 câu SQL** và 1 kết nối (`SilverSea.Databases.SqlServerConnection`, `Configuration.cs:40` `connectionDD`):
  | Việc | Vị trí | SQL hiện tại |
  |---|---|---|
  | Cập nhật trạng thái máy mỗi chu kỳ | `MainForm.cs:1562-1565` | `update top(1) tblMayTinhGiamSat set ThoiGianUpdate = '<DateTime.Now>', TrangThaiCPU..TrangThaiOdata, TenPM1..3, TrangThaiPM1..3 where MaSo = <masoMayTinh>` |
  | Ghi cảnh báo phần cứng/phần mềm (khi đổi trạng thái hoặc mỗi phút nếu còn lỗi) | `MainForm.cs:1553-1558` | `insert into tblCanhBaoMayTinh (NgayGio, IPMayTinh, MaSo, TenMayTinh, HuongGS, CanhBaoPhanCung, GiaiThichCBPhanCung, CanhBaoPhanMem, GiaiThichCBPhanMem) values (...)` |
- Kết nối: cấu hình `configFile\database.config` đọc ở `Configuration.cs:127-255` (mật khẩu mã hóa `CryptorEngine`), mở ở `MainForm.cs:62-69` (`KetNoiSQL`, `:231`), kiểm tra/mở lại ở `databaseWorker_DoWork` (`:1942-1975`, `IsRLDatabaseConnected/OpenRLDatabaseConnection/CloseRLDatabaseConnection`); `Configuration.cs:270-350` còn `ExecuteCommand` kèm nhánh `tblCommandString` (đồng bộ với C67, không còn dùng).
- Khi mất DB: agent bỏ qua ghi (`isKetNoiSQL_OK = false`) và thử nối lại; không có hàng đợi.
- Không dùng MQTT, không có form sửa cấu hình DB (`frmOption` không có phần DB).

### Bảng cũ → bảng đích (đã có sẵn trong DB dùng chung)
| Bảng cũ | Bảng đích | Cột |
|---|---|---|
| `tblMayTinhGiamSat` (chỉ **UPDATE**; dòng do STM_CanhBao_Server/Client thêm) | `tbl_monitored_computers` | `computer_code` (khóa tra cứu, cũ `MaSo`), `updated_at`, `cpu_status`, `ram_status`, `download_status`, `upload_status`, `ssd_disk_status`, `data_disk_status`, `software1_name`, `software1_status`, `software2_name`, `software2_status`, `software3_name`, `software3_status` |
| `tblCanhBaoMayTinh` (chỉ **INSERT**) | `tbl_computer_alerts` | `alert_time`, `computer_ip`, `computer_code`, `computer_name`, `direction_description`, `is_hardware_alert`, `hardware_alert_reason`, `is_software_alert`, `software_alert_reason`, `is_ip_alert`, `ip_alert_reason` |
| `tblCommandString` | (bỏ) | nhánh chết trong `ExecuteCommand` |

Trigger `trg_computer_alerts_keep_last` (giữ 50 000 dòng cuối) đã có ở DB; không cần làm ở app.

### Vấn đề đã thấy (xử lý trong lúc chuyển)
1. **Lệch đồng hồ**: `ThoiGianUpdate` ghi bằng `DateTime.Now` của **máy giám sát**, còn Server (`ComputerRepository.GetRecentStatus`) so với đồng hồ **máy Server** (`DateTime.Now.AddSeconds(-10)`). Máy giám sát lệch giờ > 10 s thì Server luôn báo "mất kết nối". Mặc định: agent ghi `updated_at = localtimestamp` (giờ của máy chủ PostgreSQL), và sửa `GetRecentStatus` của Server so với `localtimestamp` của DB (sửa nhỏ ở Server, cùng lần triển khai).
2. Ngày ghép chuỗi theo văn hóa máy; bool ghi dạng chuỗi `'True'`; `update top(1)` không hợp lệ ở PostgreSQL → dùng tham số và `where computer_code = @code`.
3. Insert cảnh báo không điền `is_ip_alert/ip_alert_reason` (Server/báo cáo đọc `Convert.ToBoolean(...)` → lỗi khi NULL): ghi `is_ip_alert = false`, `ip_alert_reason = ''`.
4. `update` không báo kết quả: nếu máy chưa được khai báo trong `tbl_monitored_computers` (0 dòng được cập nhật) agent im lặng. Ghi log cảnh báo "chưa khai báo máy mã N" (không tự insert, tránh tạo trùng với Server).
5. Mỗi chu kỳ gọi DB từ luồng nền (`Task`); `Open()` trước đây có thể chặn lâu khi mạng/DB chết: cần timeout ngắn.

## 2. Cấu trúc đích
```
STM_Monitor\
  Pg\                 copy từ Server: Db.cs, PgOptions.cs, PgSetup.cs (Crud\ không cần)
  Repository\
    MonitorRepository.cs   2 hàm: UpdateStatus(code, status) và InsertAlert(alert); không biết bảng nào khác
  Configuration.cs    chỉ còn: đọc database.config, kết nối (Db, Ping, db_Error, lastDbError), Try(...)
```
- Chỉ phụ thuộc NuGet: Npgsql 8.0.8, Dapper 2.1.35 (+ Bcl.HashCode 1.1.1, Extensions.DependencyInjection.Abstractions 8.0.0, Extensions.Logging.Abstractions **8.0.0** (đang 3.1.32), Collections.Immutable 8.0.0, Threading.Channels 8.0.0; DiagnosticSource nâng **8.0.0** (đang 5.0.0); Bcl.AsyncInterfaces 8.0.0, Encodings.Web 8.0.0, Text.Json 8.0.5 đã có). Binding redirect như `STM_CanhBao_Server\App.config`. Bỏ `SilverSea.Databases.dll`; giữ `SilverSea.Registration/Untilities` (CryptorEngine).
- `PgOptions`: `Timeout`/`CommandTimeout` ngắn (vài giây), pool nhỏ (`MaxPoolSize` 2): hàng chục máy giám sát cùng nối một PG.
- Quyền DB: tài khoản riêng cho agent chỉ `UPDATE (cột trạng thái) tbl_monitored_computers` và `INSERT tbl_computer_alerts` (+ `USAGE` sequence); không dùng tài khoản quản trị.

## 3. Các bước
### Bước 0 — Chuẩn bị
1. Nhánh git riêng. Xác nhận DB đích có `tbl_monitored_computers` (máy đã được khai báo ở Server/Client) và `tbl_computer_alerts`; tạo role cho agent theo mục 2.
2. Chốt quyết định mục 4 (đồng hồ, tài khoản DB).

### Bước 1 — Hạ tầng kết nối
1. Copy `Pg\` từ Server; thêm `Compile Include`, NuGet + `HintPath` + binding redirect (mục 2), bỏ `SilverSea.Databases`.
2. `Configuration`: thay `connectionDD` bằng `Db db`; đọc `database.config` → `PgOptions { Host = databaseServerName (host hoặc host:port), Database = databaseName, Username, Password }`; giữ đọc/ghi đủ thuộc tính cũ để không đổi định dạng file; mặc định `localhost`/`dbstmanninh_test`. `OpenDatabase/IsDatabaseConnected/Try/db_Error/lastDbError` copy từ Server.
3. `MainForm.cs:62-69,231`: `db.Ping(out err)` (báo lỗi thật vào log/thanh trạng thái), nhãn `tsMainDatabaseStatus` = `host\database` giữ nguyên; `databaseWorker_DoWork` chỉ `Ping` để cập nhật trạng thái xanh/đỏ (kết nối lấy từ pool theo từng lệnh).
4. Xóa `ExecuteCommand(IConnection,...)` + `tblCommandString`, `using SilverSea.Databases`, tham chiếu `.dll`.

### Bước 2 — Ghi trạng thái và cảnh báo
1. `MonitorRepository.UpdateStatus(int computerCode, ComputerStatus s)`: `update tbl_monitored_computers set updated_at = localtimestamp, cpu_status = @cpu, ... where computer_code = @code`; trả số dòng.
2. `MonitorRepository.InsertAlert(...)`: `insert into tbl_computer_alerts (alert_time, computer_ip, computer_code, computer_name, direction_description, is_hardware_alert, hardware_alert_reason, is_software_alert, software_alert_reason, is_ip_alert, ip_alert_reason) values (localtimestamp, @ip, @code, @name, '', @hw, @hwReason, @sw, @swReason, false, '')`.
3. `MainForm.cs:1553-1565` thay bằng hai hàm trên trong `Try` (lỗi ghi log, không làm treo vòng giám sát); bỏ nhánh `if (isKetNoiSQL_OK)` tự quản bằng `Try`; log "chưa khai báo máy mã N" khi 0 dòng.
4. Điểm dừng: chạy agent với PG thật: dòng `tbl_monitored_computers` của máy cập nhật mỗi chu kỳ; Server hiển thị đúng; cảnh báo ghi đúng và báo cáo Server/Client đọc được.

### Bước 3 — Dọn dẹp và kiểm tra tĩnh
- Grep không còn: `tbl[A-Z]`, `top(`, `N'`, `IConnection`, `SqlServerConnection`, `connectionDD`, `SilverSea.Databases`, `ExecuteCommand(`.
- Biên dịch thử toàn bộ project bằng project SDK `net48` tạm (x86 và x64, nạp mọi `<Compile>`/`<Reference>` trong `.csproj`): 0 lỗi mới (cách đã dùng ở các project trước).
- Đối chiếu tên bảng/cột trong `MonitorRepository` với `02_tables.sql`.
- Cập nhật `configFile\database.config` mẫu (host, DB PG, tài khoản mã hóa); tham chiếu `..\abc.ps1`, `xoafile.ps1` không liên quan DB.

### Bước 4 — Kiểm thử (cần Visual Studio + PG; nên thử trên 1 máy thật trước)
| Chức năng | Cách kiểm |
|---|---|
| Kết nối | sai host/mật khẩu → trạng thái đỏ + log lý do; ngắt PG rồi bật lại → tự phục hồi, không treo giao diện |
| Cập nhật trạng thái | `updated_at` mới mỗi chu kỳ; Server hiển thị xanh; tắt agent > 10 s → Server báo mất kết nối |
| Lệch đồng hồ | chỉnh giờ máy giám sát lệch vài phút: Server vẫn hiển thị đúng (nhờ `localtimestamp` của DB) |
| Cảnh báo | gây lỗi CPU/ổ đĩa/phần mềm → có dòng `tbl_computer_alerts` (không NULL ở `is_ip_alert`); lặp mỗi phút khi lỗi kéo dài; báo cáo Server/Client lọc đúng |
| Máy chưa khai báo | `computer_code` không có trong bảng → log cảnh báo, không lỗi/không crash |
| Nhiều máy | 20-50 agent cùng ghi: không quá `max_connections`, độ trễ ổn |
| Hồi quy | xóa file video (`RecycleController`), đổi độ phân giải, khởi động lại máy, đăng nhập/đổi mật khẩu: không đổi |

### Bước 5 — Triển khai
1. Server/Client đã chuyển PG và `--migrate` xong; máy giám sát đã được khai báo trong `tbl_monitored_computers`.
2. Từng máy: dừng agent, chép bản build mới (kèm Npgsql/Dapper), sửa `configFile\database.config`, chạy thử xem dòng DB cập nhật.
3. Rollback: giữ bản build cũ + SQL Server vài ngày; trả `database.config` và exe cũ (trạng thái ghi lúc chạy PG không có ở SQL Server).

## 4. Quyết định mặc định (đổi nếu bạn muốn)
1. Agent ghi `updated_at = localtimestamp` (đồng hồ DB), kèm sửa `GetRecentStatus` của Server cho cùng cách so sánh. Phương án khác: giữ `DateTime.Now` của máy giám sát và yêu cầu đồng bộ NTP cho mọi máy.
2. **Không tự insert** dòng `tbl_monitored_computers`: máy phải được khai báo ở Server/Client trước.
3. Tài khoản PostgreSQL riêng, quyền tối thiểu cho agent.
4. Bỏ `tblCommandString`; không còn mã SQL ngoài `MonitorRepository`.
5. Npgsql 8.0.8 (cùng các project khác); build x86 và x64 như hiện tại.

## 5. Rủi ro
- **Npgsql 8 trên máy giám sát cũ** (nếu Windows 7/8, .NET 4.8 + TLS): chưa thử; kiểm trên đúng loại máy đang dùng trước khi triển khai hàng loạt. Nếu cần, hạ bản Npgsql theo kết quả spike chung.
- Mạng yếu giữa máy giám sát và PG: ghi có timeout ngắn nên có thể mất vài chu kỳ; không có hàng đợi/buffer (như hiện tại).
- Sửa Server (`GetRecentStatus`) phải triển khai đồng thời, nếu không máy lệch giờ vẫn bị báo mất kết nối.
- Máy này không build/chạy được app .NET Framework: dùng project biên dịch thử, giao diện và dữ liệu thật do bạn kiểm bằng Visual Studio.

## 6. Ước lượng
| Bước | Công |
|---|---|
| 0-1 chuẩn bị + `Pg` + kết nối | 0,5 ngày |
| 2 ghi trạng thái/cảnh báo + sửa `GetRecentStatus` ở Server | 0,5 ngày |
| 3 dọn dẹp + biên dịch thử | 0,25 ngày |
| 4-5 kiểm thử + triển khai (do bạn chạy; tùy số máy) | 0,5-1 ngày |
| **Tổng** | **~2 ngày** |

## 7. Đã thực hiện (2026-11-19)
- **Bước 1:** copy `Pg\` (Db, PgOptions, PgSetup) từ Server; Npgsql 8.0.8, Dapper 2.1.35 (+ HashCode, DI.Abstractions, Logging.Abstractions 8.0.0, Immutable, Channels, DiagnosticSource 8.0.0) trong `packages.config`/`.csproj`/`App.config`; bỏ `SilverSea.Databases`. `Configuration`: `Db` (pool 2, timeout kết nối 5 s, lệnh 10 s), `OpenDatabase`, `IsDatabaseConnected`, `Try`, `db_Error`, `lastDbError`; mặc định `localhost`/`dbstmanninh_test`; xóa `ExecuteCommand`/`tblCommandString` và các hàm `*RLDatabase*/*SPDatabase*`. `MainForm`: `KetNoiSQL` và `databaseWorker` dùng `OpenDatabase()`.
- **Bước 2:** `Repository\MonitorRepository.cs`: `UpdateStatus(computerCode, status)` (`updated_at = localtimestamp`, tham số, `where computer_code`) và `InsertAlert(...)` (`is_ip_alert = false`); `MainForm` ghi qua `Try` (lỗi chỉ ghi log), log cảnh báo khi 0 dòng được cập nhật (máy chưa khai báo). **Server/Client/KhaiThac:** `GetRecentStatus` so với `localtimestamp` của DB thay `DateTime.Now`, tránh lệch giờ giữa máy giám sát và máy Server.
- **Bước 3:** biên dịch thử toàn bộ project bằng project SDK tạm (net48 x86, mọi `<Compile>` trong `.csproj`): **0 lỗi**.
- **Chưa làm / cần bạn:** build bằng Visual Studio (khôi phục NuGet), thử trên 1 máy giám sát thật với PostgreSQL (Bước 4), tạo role PG quyền tối thiểu cho agent, cập nhật `configFile\database.config` tại từng máy; thử Npgsql 8 trên đúng loại máy giám sát (Windows cũ/TLS); build lại Server/Client/KhaiThac vì `GetRecentStatus` đổi.
