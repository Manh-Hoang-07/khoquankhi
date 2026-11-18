# Kế hoạch chuyển STM_CanhBao_Server sang PostgreSQL (chỉ project này)

Soạn 2026-11-18, theo cách Avigilon đã làm xong (commit `ce7fe72`): thư viện `Pg` + thư mục `Repository`, form không viết SQL. Phạm vi: **chỉ `STM_CanhBao_Server\STM_CanhBao`**; các project khác tự lo.

**Nguyên tắc**
- Dùng chung DB PostgreSQL với Avigilon (`dbstmanninh_test`, sau là DB thật). Không tạo schema riêng; dùng đúng tên bảng/cột mới trong `STM_AnNinh_Chay_KM_Avigilon\Database\02_tables.sql` và `DB_CAU_TRUC_POSTGRESQL.md`.
- Mỗi project độc lập: **copy** mã từ Avigilon vào đây rồi sửa riêng, không tham chiếu project khác.
- Không viết SQL trong form/`Configuration`/control; mọi truy cập DB đi qua `Repository`.

## 1. Hiện trạng
- WinForms .NET Framework 4.8, `x86`, `packages.config`. Kết nối qua `SilverSea.Databases.SqlServerConnection` (DLL đóng, `IConnection`): `Configuration.connectionDD` (`Configuration.cs:75`), mở ở `MainForm.cs:36-58`, kiểm tra/mở lại ở `MainForm.cs:286-291`, đóng ở `:410`.
- `Connection.cs` (OleDb/Jet) không còn nơi nào dùng. `database.config` đọc ở `Configuration.cs:100+` (đúng định dạng Avigilon; mật khẩu mã hóa `CryptorEngine`).
- Toàn bộ SQL là chuỗi ghép (`N'...'`, `top(1)`, ngày `'" + DateTime.Now + "'` phụ thuộc văn hóa máy). Chỉ ~84 chỗ trong 8 file.

### Bảng đang dùng → bảng đích (đã có sẵn trong `02_tables.sql`, trigger giữ 50 000 dòng cuối đã có trong `04_triggers.sql`)
| Bảng cũ | Bảng đích | Nơi dùng hiện tại |
|---|---|---|
| `tblTuKyThuat` | `tbl_technical_cabinets` (28 cột) | `Configuration.cs` Load/Add/Edit/Delete (~586, 655, 682, 706, 727) |
| `tblMayTinhGiamSat` | `tbl_monitored_computers` (17 cột) | `Configuration.cs` (~798, 857, 877, 897, 918), `MayTinhControl.cs:274` |
| `tblCanhBaoTu` | `tbl_cabinet_alerts` | ghi `TuKyThuatControl.cs:748`, báo cáo `frmBaoCaoCanhBao.cs:459` |
| `tblCanhBaoMayTinh` | `tbl_computer_alerts` | ghi `MayTinhControl.cs:204`, báo cáo `frmBaoCaoCanhBao.cs:633` |
| `tblUser` | `tbl_users` + `tbl_user_roles` + `tbl_roles` + `tbl_role_permissions` | `Configuration.cs:1009-1227`, `frmLogin`, `frmUser(s)`, `frmDoiMatKhau`, `MainForm.cs:125-184,320,425,438` |
| `tblCommandString` | (bỏ) | chỉ ở nhánh `update top (1)` `Configuration.cs:308-324`, không câu lệnh nào sinh ra → code chết, xóa |

### Phát hiện cần xử lý trong quá trình chuyển
1. **Lỗi sẵn có:** `MayTinhControl.cs:204` ghi cột `IDMayTinh` không tồn tại (bảng chỉ có `IPMayTinh`) → cảnh báo máy tính hiện không được lưu. Chuyển sang `computer_ip` sẽ hết lỗi.
2. `LoadTuKyThuat` dùng `Convert.ToInt32(dtr["InputIOBaoDong3"].ToString())` không kiểm NULL → ném lỗi nếu cột NULL; entity (NULL → 0) tránh được.
3. Code ghi cảm biến 1-5, DB có `alarm_unit1..6` → thêm cột 6 vào entity/đối tượng (hoặc để NULL, ghi rõ).
4. Phân quyền: Server chỉ dùng 3 cờ `QuanLyNguoiDung`, `CauHinhHeThong`, `BaoCaoLog`; `AddUser` suy ra `IdNhomUser = 0/1` theo đủ 3 quyền, `DeleteUser` chặn `IdNhomUser == 0` hoặc login `admin` → logic này không còn đúng với RBAC.
5. `ExecuteCommand(IConnection, string)` nuốt lỗi; cần ghi log lỗi DB tập trung để không còn "chạy mà không ghi gì" (như lỗi `IDMayTinh`).

## 2. Cấu trúc đích
```
STM_CanhBao\
  Pg\                    <- copy từ Avigilon: Db.cs, PgOptions.cs, PgSetup.cs, Crud\EntityMap.cs, Crud\EntityRepository.cs (không biết bảng nào)
  Repository\
    Entities.cs          CabinetRecord, MonitoredComputerRecord, CabinetAlertRecord, ComputerAlertRecord ([Table] + thuộc tính PascalCase)
    Repositories.cs      CabinetRepository, ComputerRepository, AlertRepository (CRUD tổng quát + truy vấn riêng)
    RbacRepository.cs    copy từ Avigilon, đổi namespace sang STM_CanhBao
    RepoMap.cs           class Repositories (gom repo, tạo 1 lần) + chuyển Record ↔ TuKyThuatObject/MayTinhGiamSat
  Configuration.cs       chỉ còn: đọc/ghi database.config, kết nối (Db, Ping, db_Error), danh sách trong bộ nhớ, Try(...)
```
- Chỉ phụ thuộc NuGet: Npgsql 8.0.8 + Dapper 2.1.35 (+ các gói phụ). Bỏ tham chiếu `SilverSea.Databases.dll`.
- Repository (ném exception khi lỗi, theo `Pg\Db`):
  - `CabinetRepository : EntityRepository<CabinetRecord>`; `GetAll()` (sắp xếp theo `id`), `GetAllByCode()` cho nơi cần sắp theo `cabinet_code`.
  - `ComputerRepository : EntityRepository<MonitoredComputerRecord>`; `GetAllByCode()`, `GetRecentStatus(id, seconds)` (`... where id = @id and updated_at >= @t order by id desc limit 1`, `@t = DateTime.Now.AddSeconds(-seconds)`).
  - `AlertRepository`: `AddCabinetAlert(record)`, `AddComputerAlert(record)`, `GetCabinetAlerts(from, to, cabinetId?, orderByCabinet)`, `GetComputerAlerts(from, to)` trả `DataTable` cho báo cáo. Khoảng ngày luôn là tham số `DateTime`.
  - `RbacRepository`: như Avigilon (`GetUsers/AddUser/UpdateUser/DeleteUser/ChangePassword/GetRoles...`).
- `Configuration.Try(Func<bool>)`/`Try<T>(Func<T>, T)`: bắt lỗi ở luồng giao diện cần chạy tiếp khi DB lỗi (lỗi đã ghi log qua `db_Error`), như Avigilon.

## 3. Các bước

### Bước 0 — Chuẩn bị
1. Nhánh git riêng. Sao lưu DB.
2. Xác nhận DB đích đã có các bảng ở mục 1 và dữ liệu cũ (nguồn: `tblCanhBaoTu` 490 dòng, `tblUser` 3 dòng); trigger `trg_cabinet_alerts_keep_last`, `trg_computer_alerts_keep_last` tồn tại (`psql` hoặc `Database\tao_db.ps1` của Avigilon để tạo DB thử).

### Bước 1 — Hạ tầng kết nối
1. Copy `Pg\` từ `STM_AnNinh_Chay_KM_Avigilon\FaceRecognition\Pg` (bỏ `README.md` nếu không cần); thêm `Compile Include` vào `STM_CanhBao.csproj`.
2. Thêm NuGet vào `packages.config` + `HintPath` trong `.csproj` (Server đã có Buffers, DiagnosticSource 8.0.1, Memory, Numerics.Vectors, Unsafe 6.0.0, Threading.Channels 8.0.0, Tasks.Extensions): **Npgsql 8.0.8, Dapper 2.1.35, Microsoft.Bcl.AsyncInterfaces 8.0.0, Microsoft.Bcl.HashCode 1.1.1, Microsoft.Extensions.DependencyInjection.Abstractions 8.0.0, Microsoft.Extensions.Logging.Abstractions 8.0.0, System.Collections.Immutable 8.0.0, System.Text.Encodings.Web 8.0.0, System.Text.Json 8.0.5**. `HintPath` theo bản đã dùng ở Avigilon (`lib\netstandard2.0` cho Npgsql, `lib\net462` cho các gói 8.0.x, `lib\net461` cho Dapper/HashCode).
3. `App.config`: thêm binding redirect như `STM_AnNinh_Chay_KM_Avigilon\FaceRecognition\App.config` (DiagnosticSource — Server dùng 8.0.1 nên redirect tới `8.0.0.1`, Immutable, Text.Json `8.0.0.5`, Encodings.Web, Bcl.AsyncInterfaces, Channels, Logging.Abstractions).
4. `Configuration`: thay `IConnection connectionDD = new SqlServerConnection()` bằng `Db db`. Đọc `database.config` đổ vào `PgOptions { Host = databaseServerName, Database = databaseName, Username, Password }` (`host` hoặc `host:port`); gắn `db.Error` ghi Serilog + nhớ `lastDbError`. Bỏ `databaseAuthentication`/`EnableMARS` khỏi logic kết nối (vẫn đọc/ghi file để không đổi định dạng). Đặt giá trị mặc định hợp lý (`localhost`, `dbstmanninh_test`).
5. `MainForm.cs:36-58`: `db.Ping(out err)` thay `Open()`, báo lỗi rõ khi sai cấu hình; `:286-291` (kiểm tra/mở lại) → chỉ `Ping`; `:410` bỏ `Close()` (pool tự lo).
6. Xóa `Connection.cs` và `using SilverSea.Databases` (4 file); bỏ `<Reference SilverSea.Databases>` khỏi `.csproj`. Giữ `SilverSea.Registration/Untilities` (CryptorEngine, đăng ký bản quyền).
7. Điểm dừng: app khởi động, kết nối được PG, sai cấu hình báo lỗi rõ.

### Bước 2 — Entity + repository cho tủ kỹ thuật, máy tính, cảnh báo
1. `Repository\Entities.cs`: bốn record theo `DB_CAU_TRUC_POSTGRESQL.md` mục `tbl_technical_cabinets`, `tbl_monitored_computers`, `tbl_cabinet_alerts`, `tbl_computer_alerts`. Tên thuộc tính PascalCase tự ánh xạ `snake_case` (ví dụ `AlarmUnit1InputIo` ↔ `alarm_unit1_input_io`, `Camera1Ip` ↔ `camera1_ip`, `IoAdamIp` ↔ `io_adam_ip`).
2. `Repository\Repositories.cs` và `RepoMap.cs`: như mục 2. `RepoMap.ToObject/ToRecord` chuyển giữa record và `TuKyThuatObject`, `MayTinhGiamSatObject` (giữ nguyên các lớp đối tượng giao diện để form không phải đổi).
3. `Configuration.cs`: viết lại `LoadTuKyThuat/AddTuKyThuat/EditTuKyThuat/DeleteTuKyThuat` và 4 hàm tương ứng của máy tính giám sát dùng `Repo.Cabinets`/`Repo.Computers` (có `Try`, giữ chữ ký và hành vi trả `bool` cũ). Hàm Load thứ hai (`order by MaTu`) → `GetAllByCode()`.
4. `TuKyThuatControl.cs:748`: `Repo.Alerts.AddCabinetAlert(new CabinetAlertRecord { AlertTime = DateTime.Now, TechnicalCabinetId = ..., CabinetCode = ..., Location = ..., IsAlarmUnitAlert = isLoiBaoDong, AlarmUnitAlertReason = ..., IsIpAlert = isLoiKetNoiIP, IpAlertReason = ... })` trong `Try`.
5. `MayTinhControl.cs:204`: `AddComputerAlert(... ComputerIp = mayTinhGSObject.IPMayTinh ...)` (sửa lỗi `IDMayTinh`); `:274`: `Repo.Computers.GetRecentStatus(id, 10)` rồi đọc `cpu_status`, `ram_status`, `download_status`, `upload_status`, `ssd_disk_status`, `data_disk_status`, `software1..3_status`.
6. Báo cáo `frmBaoCaoCanhBao.cs:459,633`: gọi `GetCabinetAlerts/GetComputerAlerts`; đổi tên cột khi đọc `DataRow` và khi gắn lưới/in (`PrintDGV_Direct*`):
   - Tủ: `NgayGio→alert_time`, `IDTuKyThuat→technical_cabinet_id`, `MaTu→cabinet_code`, `ViTri→location`, `HuongGS→direction_description`, `CanhBaoBoBaoDong→is_alarm_unit_alert`, `GiaiThichCBBaoDong→alarm_unit_alert_reason`, `CanhBaoIP→is_ip_alert`, `GiaiThichCBIP→ip_alert_reason`.
   - Máy tính: `NgayGio→alert_time`, `IPMayTinh→computer_ip`, `MaSo→computer_code`, `TenMayTinh→computer_name`, `HuongGS→direction_description`, `CanhBaoPhanCung→is_hardware_alert`, `GiaiThichCBPhanCung→hardware_alert_reason`, `CanhBaoPhanMem→is_software_alert`, `GiaiThichCBPhanMem→software_alert_reason`, `CanhBaoIP→is_ip_alert`, `GiaiThichCBIP→ip_alert_reason`.
   Cột bit đọc ra là `bool` thật (không còn `"True"`/`"False"` dạng chuỗi): kiểm lại chỗ so sánh/hiển thị.
7. Xóa `Configuration.ExecuteCommand(IConnection, string)` và nhánh `tblCommandString`.
8. Điểm dừng: thêm/sửa/xóa tủ kỹ thuật và máy tính; cảnh báo được ghi; hai báo cáo lọc ngày/tủ/sắp xếp đúng; dữ liệu cũ hiển thị đủ.

### Bước 3 — Người dùng và phân quyền (RBAC)
1. Copy `Repository\RbacRepository.cs` từ Avigilon, đổi `namespace`; `Repo.Rbac` trong `Repositories`.
2. `Configuration.cs:1009-1227` viết lại: `LoadUser` đọc `Repo.Rbac.GetUsers()` (giải mã `Login`/`PasswordHash` bằng `CryptorEngine` như hiện tại), nạp quyền từ vai trò vào 3 cờ `QuanLyNguoiDung` ← `user.manage`, `CauHinhHeThong` ← `system.manage`, `BaoCaoLog` ← `log_report.view` để `MainForm.cs:125-184,320,425,438` không phải sửa. `AddUser/EditUser/DeleteUser/ChangePassword` gọi repo trong `Try`; mật khẩu/đăng nhập vẫn mã hóa `CryptorEngine` (đồng bộ với Avigilon, DB dùng chung).
3. `frmUser`: thay 3 checkbox (`chkQuanLyNguoiDung`, `chkCauHinhHeThong`, `chkXemBaoCao`) bằng combobox **Vai trò** nạp từ `Repo.Rbac.GetRoles()`; người dùng đúng 1 vai trò, không chỉnh quyền riêng. Bỏ suy luận `IdNhomUser = 0/1`; `User.IdNhomUser` giữ làm id vai trò.
4. Chặn xóa: không cho xóa người dùng đang đăng nhập, và người dùng có vai trò hệ thống `admin` (`RoleRecord.IsSystem`/`Code`) thay vì `IdNhomUser == 0` hoặc login `admin`.
5. Điểm dừng: đăng nhập bằng 3 tài khoản đã migrate (`Admin`, `quantri`, `thanh`), mỗi người đúng quyền; thêm/sửa/xóa/đổi mật khẩu; tài khoản tạo ở đây đăng nhập được ở phần mềm dùng chung DB và ngược lại.

### Bước 4 — Dọn dẹp và kiểm tra tĩnh
- Grep không còn: `tbl[A-Z]` (tên cũ), `N'`, `top(`, `IConnection`, `SqlServerConnection`, `OleDb`, `connectionDD`, `SilverSea.Databases`, `ExecuteCommand(`, `GetTable(` ngoài `Repository`/`Pg`.
- **Biên dịch thử toàn bộ bằng project tạm** (không cần MSBuild .NET Framework): tạo project SDK `net48` ở thư mục tạm, nạp mọi `<Compile>` và `<Reference HintPath>` trong `STM_CanhBao.csproj` + `PackageReference` Npgsql/Dapper; bỏ lỗi do thiếu DLL môi trường (Crystal Reports...) bằng file stub. Mục tiêu: 0 lỗi biên dịch mới. (Avigilon đã làm đúng cách này, script mẫu `gen.ps1` nằm trong thư mục scratchpad của phiên làm việc đó; viết lại cho Server nếu cần.)
- Đối chiếu tên bảng/cột trong mọi chuỗi SQL của `Repository` với schema thật (`information_schema`), như `SourceSqlTests` của Avigilon.
- Cập nhật `Reference\configFile\database*.config` mẫu: `Server` = `host` hoặc `host:port`, `Database` = tên DB PG, `UserName`/`Password` mã hóa; thêm ghi chú trong `.csproj` nếu cần.

### Bước 5 — Kiểm thử (cần Visual Studio + PostgreSQL bản sao)
| Chức năng | Cách kiểm |
|---|---|
| Kết nối | sai mật khẩu/host → thông báo lỗi, không treo; ngắt PG giữa chừng rồi bật lại (`MainForm.cs:286`) → tự phục hồi |
| Tủ kỹ thuật | thêm/sửa/xóa; ngắt IP, báo động → có dòng `tbl_cabinet_alerts` |
| Máy tính giám sát | thêm/sửa/xóa; trạng thái đọc đúng khi cột `updated_at` mới (<10 giây) và báo mất kết nối khi quá hạn → có dòng `tbl_computer_alerts` |
| Báo cáo | lọc ngày, theo tủ, sắp xếp, in; dữ liệu cũ 490 dòng hiển thị đủ |
| Trigger | chèn >50 000 dòng thử trên bản sao → chỉ còn 50 000 dòng cuối |
| Người dùng | như Bước 3; chặn xóa admin/chính mình |
| MQTT, mutex, đồng hồ | hồi quy (không đổi) |

### Bước 6 — Triển khai (máy cài project này)
1. Dừng phần mềm; sao lưu PG; (nếu còn dữ liệu mới trên SQL Server chưa chuyển thì chạy lại công cụ migrate của Avigilon cho các bảng ở mục 1).
2. Chép bản build mới (kèm Npgsql/Dapper và DLL phụ trong thư mục chạy; NuGet tự chép khi build).
3. Cập nhật `configFile\database.config` tại máy (mật khẩu mã hóa `CryptorEngine`).
4. Chạy thử; theo dõi `logs\` (Serilog). Rollback: giữ SQL Server và bản build cũ vài ngày; chỉ cần trả `database.config` và exe cũ (dữ liệu phát sinh trong lúc chạy PG sẽ không có ở SQL Server).

## 4. Quyết định đã chọn mặc định (đổi nếu bạn muốn)
1. `frmUser` dùng combobox Vai trò (không giữ 3 checkbox).
2. Giữ 3 mã quyền có sẵn (`user.manage`, `system.manage`, `log_report.view`), không thêm mã riêng cho Server.
3. Mật khẩu giữ mã hóa đảo ngược `CryptorEngine` như Avigilon (băm một chiều để làm sau cho cả hai).
4. Xóa hẳn nhánh `tblCommandString`.
5. Npgsql 8.0.8 (cùng bản đã chạy ở Avigilon).

## 5. Rủi ro
- Server chạy `x86`, Avigilon `x64`: chưa thử Npgsql 8 trên x86 thật; kiểm ở Bước 1 trước khi viết tiếp.
- Lỗi DB luôn ném exception (không còn trả null/false): hàm bọc `Try` ở luồng giao diện; rà các `catch` rỗng trong `Configuration`, `MayTinhControl`, `TuKyThuatControl`.
- Máy này không build được app .NET Framework: dùng project biên dịch thử ở Bước 4, build thật bằng Visual Studio.
- Cảnh báo máy tính trước đây có thể rỗng do lỗi `IDMayTinh`; đừng xem đó là lỗi migrate.
- Cột số `alarm_unit*_input_io` có thể NULL: entity NULL → 0, kiểm lại ý nghĩa "0" khi hiển thị.

## 6. Ước lượng
| Bước | Công |
|---|---|
| 0-1 chuẩn bị + `Pg` + kết nối | 0,5 ngày |
| 2 entity/repository + 4 bảng + báo cáo | 1 ngày |
| 3 RBAC + `frmUser` | 0,5-1 ngày |
| 4 dọn dẹp + biên dịch thử | 0,5 ngày |
| 5-6 kiểm thử + triển khai (do bạn chạy) | 0,5-1 ngày |
| **Tổng** | **~3-4 ngày** |

## 7. Đã thực hiện (2026-11-18)
- **Bước 1:** copy `Pg\` từ Avigilon; thêm NuGet Npgsql 8.0.8, Dapper 2.1.35 (+ phụ thuộc) vào `packages.config`/`.csproj`; binding redirect trong `App.config`; `Configuration` dùng `Db` (`OpenDatabase`, `IsDatabaseConnected`, `db_Error`, `lastDbError`, `Try`); `MainForm` kiểm tra/mở lại bằng `Ping`; xóa `Connection.cs`, `SilverSea.Databases.dll` khỏi tham chiếu.
- **Bước 2:** `Repository\` gồm `Entities.cs`, `Repositories.cs` (`Cabinets`, `Computers`, `CabinetAlerts`, `ComputerAlerts`), `RepoMap.cs`, `RbacRepository.cs`. Cảnh báo tủ/máy tính ghi qua repository (lỗi `IDMayTinh` đã hết), `MayTinhControl` đọc trạng thái bằng `GetRecentStatus(id, 10)`, hai báo cáo dùng `Search(...)` và đọc cột mới. `TuKyThuatObject` thêm bộ báo động 6.
- **Bước 3:** người dùng đọc/ghi qua `Repo.Rbac`; `User.IsSystemRole` thay `IdNhomUser == 0` khi chặn xóa; `frmUser` có combobox **Vai trò** (3 ô quyền chỉ hiển thị quyền của vai trò). `RbacRepository.UpdateUser` ở project này đổi vai trò khi `roleId >= 0` (vai trò id 0 hợp lệ).
- **Bước 4:** grep sạch tên bảng cũ/`SqlServerConnection`/`OleDb`; biên dịch thử toàn bộ project bằng project tạm (SDK, net48, x86, mọi `<Compile>` trong `.csproj`): 0 lỗi. Tên cột của 4 entity đã đối chiếu với `02_tables.sql`: khớp.
- **Chưa làm / cần bạn:** build bằng Visual Studio (khôi phục NuGet), chạy thử Bước 5 với PostgreSQL thật, cập nhật `configFile\database.config` (server/database/user/mật khẩu mã hóa) tại máy chạy. `LoadtblOption` (hàm rỗng toàn comment) giữ nguyên, có thể xóa.

## 8. Giai đoạn 2 — Quản lý bộ IO riêng (không giới hạn số lượng) + migrate DB theo version
Yêu cầu: (1) DB cũ quản lý báo động với số bộ IO cố định (`alarm_unit1..6`, `camera1..6` trong `tbl_technical_cabinets`) → thiết kế lại, **quản lý danh sách bộ IO riêng** để linh hoạt, không giới hạn; (2) **migrate database theo version**.

### 8.1 Mô hình dữ liệu mới
Tên bảng tránh trùng `tbl_io_devices` (Avigilon dùng cho thiết bị IO của camera theo máy).

| Bảng | Cột chính | Ý nghĩa |
|---|---|---|
| `tbl_io_modules` | `id`, `name`, `ip`, `port` (mặc định 502), `module_type` (vd `adam6060`), `channel_count`, `is_active`, `note` | **Danh sách bộ IO** quản lý riêng (độc lập với tủ) |
| `tbl_cabinet_alarm_points` | `id`, `cabinet_id` → `tbl_technical_cabinets.id` (ON DELETE CASCADE), `io_module_id` → `tbl_io_modules.id` (RESTRICT), `input_channel`, `name`, `sort_order` | Điểm báo động của tủ: tên + kênh input trên 1 bộ IO. Một tủ dùng nhiều bộ IO; một bộ IO phục vụ nhiều tủ |
| `tbl_cabinet_cameras` | `id`, `cabinet_id` (CASCADE), `name`, `ip`, `sort_order` | Camera của tủ, số lượng tùy ý |
| `tbl_technical_cabinets` | giữ `id`, `cabinet_code`, `location` | các cột `io_adam_ip`, `alarm_unit*`, `camera*` giữ nguyên ở giai đoạn này (không phá DB dùng chung), đánh dấu **deprecated**, xóa ở version sau khi mọi nơi đã chuyển |
| `tbl_schema_versions` | `module` ('canhbao'), `version`, `name`, `checksum`, `applied_at` (PK `module, version`) | Lịch sử migrate (xem 8.3) |

Ràng buộc: `unique (io_module_id, input_channel)` không cần (cho phép nhiều tủ cùng đọc 1 kênh), nhưng `unique (cabinet_id, io_module_id, input_channel)`; `unique (ip, port)` cho `tbl_io_modules`.

### 8.2 Thay đổi code
1. **Entity/Repository:** `IoModuleRecord`, `AlarmPointRecord`, `CabinetCameraRecord`; `IoModuleRepository` (CRUD, đếm tủ đang dùng để chặn xóa), `CabinetRepository` đọc/ghi tủ kèm danh sách điểm báo động và camera trong **một giao dịch** (`GetAllWithDevices()` gom bằng 3 truy vấn, không N+1).
2. **Đối tượng giao diện:** `TuKyThuatObject` thay các trường `TenBoBaoDong1..6`, `InputIOBaoDong1..6`, `IPCam1..6`, `TenCam1..6`, `IPIOAdam` bằng `List<AlarmPoint> AlarmPoints` (`Name`, `IoModule`, `Channel`) và `List<CabinetCamera> Cameras`. `RepoMap` chuyển đổi.
3. **Form mới `frmBoIO` (Quản lý bộ IO):** danh sách bộ IO với nút **Thêm / Sửa / Xóa**; form sửa nhập tên, IP, cổng, loại, số kênh, ghi chú; có nút kiểm tra kết nối (ping + Modbus) khi thêm. Thêm mục menu mở form này.
4. **Form `frmTuKyThuat`:** bỏ 22 ô cố định; hai lưới: **Điểm báo động** (cột: tên, bộ IO chọn từ danh sách, kênh input) và **Camera** (tên, IP), mỗi lưới có nút **Thêm / Xóa dòng**. `frmTuKyThuats` (danh sách tủ) hiển thị tóm tắt (số điểm báo động, số camera) thay các cột cố định.
5. **`TuKyThuatControl`:** thay các khối lặp 1-5 và 1-6 bằng vòng lặp; tạo động label/biểu tượng cho từng điểm báo động và camera trong panel tự co giãn (chiều cao tủ theo số lượng). Đọc Modbus **theo bộ IO**, không theo tủ: mỗi bộ IO một kết nối và một lần `ReadCoilStatus` mỗi chu kỳ (dùng chung giữa các tủ qua `IoModuleReader` có cache theo bộ IO); trạng thái mất kết nối gắn theo bộ IO và lan tới các điểm báo động của nó. Bỏ `Adam6060` cứng: số kênh lấy từ `channel_count`/`module_type`.
6. **MQTT (`MQTT_TuKyThuat_Object`):** các trường `trangThaiBaoDong1..5`, `trangThaiCam1..6`, `trangThaiAdam` đổi thành danh sách trạng thái (điểm báo động, camera, bộ IO). Định dạng bản tin đổi → nơi nhận cần cập nhật (ngoài phạm vi project này, ghi vào ghi chú phát hành).
7. **Cảnh báo (`tbl_cabinet_alerts`):** giữ nguyên cột; nội dung `alarm_unit_alert_reason` ghi tên điểm báo động và bộ IO như hiện tại (không đổi báo cáo).

### 8.3 Migrate database theo version
Thư viện `Pg` thêm `Migrator` (độc lập, không biết bảng nào), script nằm ở app.
- **Script:** thư mục `Migrations\` (embedded resource) tên `V001__ten_ngan.sql`, `V002__...sql`, tăng dần, mỗi file là một bước **chỉ tiến** (không viết file down; lùi bằng khôi phục sao lưu).
- **Bảng lịch sử:** `tbl_schema_versions(module, version, name, checksum, applied_at)`; `module = 'canhbao'` để các phần mềm cùng DB có lịch sử riêng, không giẫm nhau.
- **Chạy khi người dùng yêu cầu** (đã chốt: không tự chạy khi khởi động; tham số `--migrate`) (`Migrator.Run(db, module, scripts)`): lấy `pg_advisory_lock` (nhiều máy cùng khởi động không chạy trùng) → tạo `tbl_schema_versions` nếu chưa có → so các version đã áp dụng (báo lỗi nếu **checksum** một script đã áp dụng bị sửa) → chạy từng script chưa áp dụng **trong một giao dịch** (PostgreSQL hỗ trợ DDL trong giao dịch; lỗi thì rollback, dừng, ghi log, không chạy tiếp) → ghi vào `tbl_schema_versions`.
- **Quyền:** tài khoản DB của app cần quyền tạo bảng; nếu không muốn cấp, chạy bằng tham số dòng lệnh `--migrate` hoặc công cụ riêng rồi app chỉ **kiểm tra** version tối thiểu (`MinSchemaVersion`) và báo lỗi rõ nếu DB cũ hơn.
- **Danh sách version đầu tiên:**
  - `V001__io_modules_va_camera.sql`: tạo `tbl_io_modules`, `tbl_cabinet_alarm_points`, `tbl_cabinet_cameras` (+ chỉ mục, ràng buộc).
  - `V002__chuyen_du_lieu_tu_cot_cu.sql`: từ mỗi tủ, tạo (hoặc dùng lại) bộ IO theo `io_adam_ip` (`name = 'Adam ' || ip`, `module_type = 'adam6060'`, `channel_count = 6`), chuyển `alarm_unit1..6` (tên khác rỗng) thành điểm báo động `(cabinet_id, io_module_id, input_channel = alarm_unitN_input_io, name, sort_order = N)`, chuyển `camera1..6` (IP khác rỗng, khác `127.0.0.1`) thành camera. Chạy **idempotent** (`insert ... where not exists`).
  - `V003__danh_dau_cot_cu_deprecated.sql`: chỉ `comment on column` đánh dấu cột cũ; **xóa cột cũ để version sau**, sau khi mọi phần mềm dùng chung DB đã chuyển.
- **Baseline:** schema nền (`tbl_technical_cabinets`, `tbl_users`...) do `Database\*.sql` của Avigilon tạo, không thuộc migrate của Server; Migrator của Server chỉ quản lý phần mình thêm (từ V001). Nếu sau này muốn mọi phần mềm dùng chung một cơ chế, tách `Pg\Migrator` thành bản dùng chung và đưa schema nền vào `V000`.
- **Kiểm thử migrate:** chạy trên bản sao DB có dữ liệu tủ thật: số tủ, số điểm báo động và camera sau migrate khớp số cột khác rỗng trước đó; chạy lại lần 2 không đổi gì (idempotent); sửa checksum một script đã áp dụng thì app từ chối chạy.

### 8.4 Các bước thực hiện (giai đoạn 2)
| Bước | Việc | Ước lượng |
|---|---|---|
| 8-0 | `Pg\Migrator` + `tbl_schema_versions` + test với PG tạm (áp dụng, bỏ qua đã áp dụng, lỗi rollback, checksum, khóa tư vấn) | 0,5 ngày |
| 8-1 | `V001`-`V003`; chạy thử trên bản sao dữ liệu thật | 0,5 ngày |
| 8-2 | Entity/repository/`TuKyThuatObject`/`RepoMap` | 0,5 ngày |
| 8-3 | `frmBoIO` + sửa `frmTuKyThuat`/`frmTuKyThuats` | 1 ngày |
| 8-4 | `TuKyThuatControl` động + đọc Modbus theo bộ IO + MQTT | 1-1,5 ngày |
| 8-5 | Kiểm thử, biên dịch thử, tài liệu | 0,5 ngày |
| **Tổng** | | **~4-4,5 ngày** |

### 8.5 Rủi ro
- Đọc Modbus theo bộ IO thay theo tủ là thay đổi hành vi lõi: cần thử với Adam thật (thời gian đọc, số kết nối đồng thời, timeout 1 giây hiện tại).
- Định dạng MQTT đổi: nơi nhận ngoài project phải cập nhật.
- Giữ cột cũ đến version sau: dữ liệu có thể lệch nếu một phần mềm khác vẫn ghi cột cũ trong lúc chuyển (chỉ Server này được ghi sau khi chuyển; ghi rõ khi triển khai).
- `V002` giả định `io_adam_ip` + `alarm_unitN_input_io` nhất quán; dữ liệu bẩn (IP rỗng, kênh trùng) cần báo cáo thay vì bỏ qua im lặng (script ghi vào bảng tạm/`raise notice` các dòng bị bỏ).

## 9. Đã thực hiện giai đoạn 2 (2026-11-18)
Khác với bản thiết kế ở mục 8 theo yêu cầu bổ sung:
- `tbl_io_modules` chỉ gồm `id, name, ip, port (mặc định 502), module_type (nhập tự do), channel_count`; không có cột trạng thái. `unique (ip, port)`.
- Form **Bộ IO** là mục riêng trong menu **Khai báo** (trước Tủ kỹ thuật): danh sách có biểu tượng Sửa/Xóa trên mỗi dòng (vẽ bằng GDI+, `RowIcons.cs`), nút **+ Thêm mới** phía trên mở form thêm mới (`frmBoIOEdit`: tên, IP, loại, số kênh). Xóa bộ IO đang có báo động dùng bị chặn kèm lý do.
- Form **Tủ kỹ thuật** (`frmTuKyThuat`) chỉ chọn bộ IO từ danh sách (lưới điểm báo động: bộ IO, input, tên; lưới camera), có nút Thêm/Xóa dòng, kiểm tra thiếu dữ liệu và trùng (bộ IO, kênh).

Mã nguồn:
- `Pg\Migrator.cs`: migrate theo version (module `canhbao` trong `tbl_schema_versions`, khóa tư vấn, checksum, tất cả bước chưa áp dụng trong MỘT giao dịch). `Migrations\V001..V003` nhúng vào exe; phần mềm **không tự migrate**: `MainForm_Load` chỉ kiểm tra version (`Configuration.CheckSchemaVersion`) và cảnh báo nếu CSDL cũ hơn script nhúng; nâng cấp bằng `STM_CanhBao.exe --migrate` (chạy `Migrator.Run` rồi thoát) hoặc chạy tay các script trong `Migrations`.
- `Repository`: `IoModuleRecord`, `AlarmPointRecord`, `CabinetCameraRecord`, `IoModuleRepository`, `CabinetRepository.GetAllWithDevices()` (3 truy vấn) và `Save()` (giao dịch). `CabinetRecord` chỉ còn `id, cabinet_code, location`: các cột cũ không còn đọc/ghi.
- `IoModuleHub`: mỗi bộ IO một luồng nền (ping, kết nối Modbus, đọc `channel_count` kênh mỗi 0,5 giây, tự nối lại); nhiều tủ dùng chung. `TuKyThuatControl` vẽ động bộ IO, điểm báo động, camera và chỉ đọc ảnh chụp trạng thái, không còn đọc Modbus trên luồng giao diện.
- MQTT `MQTT_TuKyThuat_Object`: thêm danh sách `boIO`, `baoDong`, `cam` (tên, ip, trạng thái) và giữ các trường cũ (`trangThaiBaoDong1..5`, `trangThaiCam1..6`, `trangThaiAdam`) để nơi nhận cũ vẫn đọc được.

Kiểm tra:
- Biên dịch thử toàn bộ project (SDK net48 x86): 0 lỗi.
- `Tools\MigrationCheck`: chạy trên PostgreSQL 18 thật (cụm tạm tự dựng, schema nền Avigilon + 5 tủ mẫu có dữ liệu cột cũ): 37/37 kiểm tra đạt (V001-V003 áp dụng đúng số dòng, chạy lại không đổi, script đã áp dụng bị sửa bị từ chối, script lỗi rollback, module khác có lịch sử riêng, repository thêm/sửa/xóa tủ và bộ IO, khóa ngoại chặn xóa bộ IO đang dùng, cảnh báo, máy tính giám sát).
- Chưa làm được: chạy giao diện WinForms và đọc Adam thật (máy này không build/chạy app .NET Framework, không có Adam).

### Cập nhật: migrate không tự chạy
- Khởi động app chỉ **kiểm tra** version (`Configuration.CheckSchemaVersion`: version hiện tại của module `canhbao` so với version cao nhất trong `Migrations\`); CSDL cũ hơn thì hiện thông báo hướng dẫn, không sửa gì.
- Nâng cấp CSDL: chạy `STM_CanhBao.exe --migrate` (tài khoản PostgreSQL trong `database.config` cần quyền tạo bảng; hiện hộp thoại kết quả rồi thoát, không mở giao diện chính), hoặc chạy tay `V001`, `V002`, `V003` theo thứ tự bằng `psql` (khi chạy tay cần tự ghi vào `tbl_schema_versions`, nên khuyến nghị dùng `--migrate`).
