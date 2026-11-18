# Kế hoạch chuyển STM_CanhBao_Client sang PostgreSQL (chỉ project này)

Soạn 2026-11-18, theo khung đã làm xong ở `STM_CanhBao_Server\KE_HOACH_CHUYEN_POSTGRESQL.md` (commit `37d55db`) và Avigilon (`ce7fe72`): thư viện `Pg` + thư mục `Repository`, form không viết SQL. Phạm vi: **chỉ `STM_CanhBao_Client\STM_CanhBao`**.

**Nguyên tắc**
- **Dùng chung DB PostgreSQL với STM_CanhBao_Server** (và Avigilon): cùng `dbstmanninh_test`, sau là DB thật. Không tạo schema riêng; dùng đúng bảng/cột trong `STM_AnNinh_Chay_KM_Avigilon\Database\02_tables.sql` + các bảng Server đã thêm bằng migrate (`tbl_io_modules`, `tbl_cabinet_alarm_points`, `tbl_cabinet_cameras`, `tbl_schema_versions`).
- Mỗi project độc lập: **copy** mã từ Server vào đây rồi sửa riêng, không tham chiếu project khác.
- Không viết SQL trong form/`Configuration`/control; mọi truy cập DB qua `Repository`.
- **Client không sở hữu schema**: không chạy migrate, chỉ kiểm tra version (Server `--migrate` trước).

## 1. Hiện trạng Client
- Client là bản **trước khi chuyển** của Server (cùng mã Configuration/form), khác ở chỗ **không đọc Adam trực tiếp**: trạng thái tủ/máy tính nhận qua MQTT (`TuKyThuatControl_Client` đọc `listDataMQTT`, `MayTinhControl_Client` tương tự). Client **không ghi bảng cảnh báo** (chỉ Server ghi), chỉ đọc cho báo cáo.
- WinForms .NET Framework 4.8, `packages.config` (đã có Buffers, DiagnosticSource 8.0.1, Memory, Numerics.Vectors, Unsafe 6.0.0, Threading.Channels 8.0.0, Tasks.Extensions, MQTTnet 3.1.2, Newtonsoft.Json, Serilog).
- Kết nối qua `SilverSea.Databases.SqlServerConnection` (DLL đóng): `Configuration.connectionDD` (`Configuration.cs:75`); mở ở `MainForm.cs:39-45`, đóng ở `:402-403`; kiểm tra/mở lại `Configuration.cs:333-378`; `frmBaoCaoCanhBao.cs:473,647` gọi `connectionDD.GetTable` trực tiếp.
- `Connection.cs` (OleDb/Jet, mật khẩu cứng) không còn nơi dùng → xóa. `database.config` đọc ở `Configuration.cs:143+`, mặc định `Microsoft.Jet.OLEDB.4.0` (`:51`) → đổi mặc định.
- SQL là chuỗi ghép: `Configuration.cs` (tủ 581-727, máy tính 790-918, user 1009-1227, `ExecuteCommand` 305-324), `frmBaoCaoCanhBao.cs:459,633`. Ngày ghép chuỗi theo văn hóa máy.

### Bảng cũ → bảng đích
| Bảng cũ | Bảng đích | Nơi dùng ở Client |
|---|---|---|
| `tblTuKyThuat` | `tbl_technical_cabinets` (chỉ còn `id, cabinet_code, location`) + `tbl_io_modules` + `tbl_cabinet_alarm_points` + `tbl_cabinet_cameras` | `Configuration.cs` Load/Add/Edit/Delete, `frmTuKyThuat(s)`, `TuKyThuatControl_Client`, `MainForm` (subscribe theo `MaTu`) |
| `tblMayTinhGiamSat` | `tbl_monitored_computers` | `Configuration.cs`, `frmMayTinhGiamSat(s)`, `MainForm` (subscribe theo `MaSo`) |
| `tblCanhBaoTu` | `tbl_cabinet_alerts` | chỉ đọc: `frmBaoCaoCanhBao.cs:459` |
| `tblCanhBaoMayTinh` | `tbl_computer_alerts` | chỉ đọc: `frmBaoCaoCanhBao.cs:633` |
| `tblUser` | `tbl_users` + `tbl_user_roles` + `tbl_roles` + `tbl_role_permissions` | `Configuration.cs:1009-1227`, `frmLogin`, `frmUser(s)`, `frmDoiMatKhau`, `MainForm` |
| `tblCommandString` | (bỏ) | nhánh `update top (1)` ở `Configuration.cs:305-324`: code chết, xóa |

### Điểm khác so với Server (quan trọng)
1. **Mô hình tủ đã đổi ở Server (giai đoạn 2)**: DB không còn 5 báo động/6 camera cố định mà danh sách bộ IO/điểm báo động/camera không giới hạn. Client đang cứng `TenBoBaoDong1..5`, `IPCam1..6`, `lblBaoDong1..5`, `picCam1..6` (`TuKyThuatControl_Client.cs` ~500 dòng toàn khối lặp) → **bắt buộc đổi theo mô hình mới**, nếu không Client không đọc được cấu hình tủ.
2. **MQTT**: Server nay gửi `boIO`, `baoDong`, `cam` (tên, ip, trạng thái) và vẫn giữ trường cũ (`trangThaiBaoDong1..5`, `trangThaiCam1..6`) cho nơi nhận cũ. `MQTT_TuKyThuat_Object` ở Client (`Enums.cs:44`) chưa có 3 danh sách → cần cập nhật; **khóa ghép trạng thái với cấu hình** (xem 2.4).
3. Client có sửa cấu hình (tủ, máy tính, người dùng) nên cũng **ghi** DB chung: phải theo đúng ràng buộc của Server (`unique (ip, port)`, `unique (cabinet_id, io_module_id, input_channel)`, FK RESTRICT bộ IO).
4. Client không đọc Modbus → không có `IoModuleHub`; không có migrate.

## 2. Cấu trúc đích
```
STM_CanhBao\
  Pg\                    <- copy từ Server: Db.cs, PgOptions.cs, PgSetup.cs, Crud\*  (KHÔNG copy Migrator.cs nếu chỉ kiểm tra version; xem 2.3)
  Repository\
    Entities.cs          copy từ Server (CabinetRecord, MonitoredComputerRecord, IoModuleRecord, AlarmPointRecord, CabinetCameraRecord, Cabinet/ComputerAlertRecord)
    Repositories.cs      copy từ Server (Cabinets, Computers, IoModules, CabinetAlerts, ComputerAlerts)
    RbacRepository.cs    copy từ Server
    RepoMap.cs           copy + chỉnh cho Client (đối tượng giao diện của Client)
  Configuration.cs       chỉ còn: đọc/ghi database.config, kết nối, danh sách trong bộ nhớ, Try(...)
```
- NuGet bổ sung (cùng bản Server): **Npgsql 8.0.8, Dapper 2.1.35, Microsoft.Bcl.AsyncInterfaces 8.0.0, Microsoft.Bcl.HashCode 1.1.1, Microsoft.Extensions.DependencyInjection.Abstractions 8.0.0, Microsoft.Extensions.Logging.Abstractions 8.0.0, System.Collections.Immutable 8.0.0, System.Text.Encodings.Web 8.0.0, System.Text.Json 8.0.5**. Bỏ tham chiếu `SilverSea.Databases.dll`; giữ `SilverSea.Registration/Untilities` (CryptorEngine).
- 2.3 **Kiểm tra version thay vì migrate**: copy `Configuration.CheckSchemaVersion` của Server (đọc `tbl_schema_versions` module `canhbao`) nhưng so với **hằng `MinSchemaVersion = 3`** (V003) cố định trong Client thay vì đếm script nhúng. DB cũ hơn → báo "Hãy chạy `STM_CanhBao.exe --migrate` của Server trước" và **không mở giao diện cấu hình**. Không nhúng `Migrations\` vào Client để hai bên không lệch script.
- 2.4 **Đối tượng giao diện**: `TuKyThuatObject` thay trường cố định bằng `List<AlarmPoint> AlarmPoints`, `List<CabinetCamera> Cameras` (copy từ Server). `listDataMQTT` giữ. Ghép MQTT ↔ cấu hình: theo **thứ tự `sort_order`** như Server gửi (cùng sắp xếp trong `GetAllWithDevices()`); kiểm tra cả `ten`/`ip` trong bản tin trùng với cấu hình, lệch thì log cảnh báo và hiển thị theo bản tin.

## 3. Các bước

### Bước 0 — Chuẩn bị
1. Nhánh git riêng. Sao lưu DB.
2. Xác nhận trên DB đích: Server đã `--migrate` (có `tbl_schema_versions` version ≥ 3, các bảng io/alarm_points/cameras có dữ liệu) và có tài khoản `Admin`, `quantri`, `thanh` trong RBAC.
3. **Thứ tự triển khai**: Server → Client. Client đời cũ (SQL Server) và Client mới (PG) không chạy lẫn trên cùng hệ thống.

### Bước 1 — Hạ tầng kết nối
1. Copy `Pg\` từ `STM_CanhBao_Server\STM_CanhBao\Pg` (bỏ `Migrator.cs`); thêm `Compile Include` vào `STM_CanhBao.csproj`.
2. `packages.config` + `HintPath` trong `.csproj` + binding redirect `App.config` đúng như Server (Server và Client cùng bộ gói nền nên chép nguyên).
3. `Configuration`: thay `IConnection connectionDD = new SqlServerConnection()` bằng `Db db`; `OpenDatabase`, `IsDatabaseConnected`, `Try`, `db_Error`, `lastDbError` copy từ Server. Đọc `database.config` → `PgOptions` (`server` = `host` hoặc `host:port`; mật khẩu giải mã bằng `CryptorEngine`). Mặc định thay `Microsoft.Jet...` bằng `localhost` / `dbstmanninh_test`. File `database.config` vẫn đọc/ghi đủ thuộc tính (không đổi định dạng).
4. `MainForm.cs:39-45`: `db.Ping(out err)`, báo lỗi rõ khi sai cấu hình; `:402-403` bỏ `Close()`; thay nhánh `IsRLDatabaseConnected/OpenRLDatabaseConnection` (Configuration 333-378) bằng `Ping`.
5. Xóa `Connection.cs`, các `using SilverSea.Databases` (`Configuration.cs:17`, `MainForm.cs:9`, `Program.cs:8`, `frmBaoCaoCanhBao.cs:12`) và `<Reference SilverSea.Databases>`.
6. Điểm dừng: app khởi động, kết nối PG, sai cấu hình báo lỗi rõ; kiểm tra Npgsql 8 trên **x86** (Client x86 như Server) trước khi viết tiếp.

### Bước 2 — Entity + repository, tủ kỹ thuật và máy tính
1. Copy `Repository\Entities.cs`, `Repositories.cs`, `RepoMap.cs` từ Server; chỉnh `RepoMap` cho `TuKyThuatObject`/`MayTinhObject` của Client (Client có `MayTinhObject` + `trangThai*` MQTT).
2. `Configuration.cs`: viết lại `LoadTuKyThuat/Add/Edit/Delete` (dùng `Cabinets.GetAllWithDevices()` và `Save()` giao dịch) và 4 hàm máy tính giám sát (`Repo.Computers`), giữ chữ ký, `Try`, trả `bool` cũ. Hàm load thứ hai `order by MaTu`/`MaSo` → `GetAllByCode()`.
3. Xóa `ExecuteCommand(IConnection,...)` và nhánh `tblCommandString`; `LoadtblOption` (rỗng) xóa luôn.
4. Điểm dừng: nạp danh sách tủ/máy tính từ PG; thêm/sửa/xóa lưu đúng; dữ liệu `ThoiGianUpdate` không còn ghi chuỗi ngày theo văn hóa máy.

### Bước 3 — Giao diện tủ kỹ thuật theo mô hình mới
1. **Quyết định cần chốt** (xem mục 4): Client có tự quản lý Bộ IO/Tủ không, hay chỉ xem.
2. Nếu giữ quản lý: copy `frmBoIO`, `frmBoIOEdit`, `RowIcons.cs`, `frmTuKyThuat` (lưới điểm báo động + camera), `frmTuKyThuats` (cột tóm tắt) từ Server, bỏ nút kiểm tra Modbus (Client không nối Adam); thêm mục menu **Bộ IO**.
3. `TuKyThuatControl_Client`: thay các khối lặp báo động 1-5/camera 1-6 bằng **vòng lặp** tạo động label/biểu tượng cho từng điểm báo động và camera (copy cách vẽ từ Server `TuKyThuatControl`), chiều cao theo số lượng. Ẩn bộ IO khi tủ không có điểm báo động (thay điều kiện `IPIOAdam == "127.0.0.1" || ""`) và camera IP `127.0.0.1`/rỗng như hiện tại.
4. MQTT: `Enums.cs` thêm `MQTT_TrangThaiThietBi` và `boIO/baoDong/cam` vào `MQTT_TuKyThuat_Object` (copy từ Server; **không** copy `DongBoTruongCu`). Xử lý bản tin theo danh sách; bản tin cũ (không có danh sách) → dùng `trangThaiBaoDong1..5/Cam1..6` làm dự phòng. Mã trạng thái giữ: 0 chưa biết, 1 cảnh báo, 2 bình thường.
5. `MainForm.cs` subscribe theo `MaTu`/`MaSo` giữ nguyên; kiểm tra các `Subscribe` lặp ở `:113,:124` (đăng ký lại mỗi bản tin).
6. Điểm dừng: hiển thị đủ số điểm báo động/camera theo cấu hình, trạng thái cập nhật theo bản tin Server thật; tủ mới thêm ở Server hiện ra sau khi mở lại Client.

### Bước 4 — Báo cáo cảnh báo
`frmBaoCaoCanhBao.cs:459,473,633,647` → `Repo.CabinetAlerts.Search(...)`/`ComputerAlerts.Search(...)` (như Server), khoảng ngày là tham số `DateTime`. Đổi tên cột đọc/gắn lưới/in (`PrintDGV_Direct*`) giống bảng ở Server mục 2.6:
- Tủ: `NgayGio→alert_time`, `IDTuKyThuat→technical_cabinet_id`, `MaTu→cabinet_code`, `ViTri→location`, `HuongGS→direction_description`, `CanhBaoBoBaoDong→is_alarm_unit_alert`, `GiaiThichCBBaoDong→alarm_unit_alert_reason`, `CanhBaoIP→is_ip_alert`, `GiaiThichCBIP→ip_alert_reason`.
- Máy tính: `NgayGio→alert_time`, `IPMayTinh→computer_ip`, `MaSo→computer_code`, `TenMayTinh→computer_name`, `HuongGS→direction_description`, `CanhBaoPhanCung→is_hardware_alert`, `GiaiThichCBPhanCung→hardware_alert_reason`, `CanhBaoPhanMem→is_software_alert`, `GiaiThichCBPhanMem→software_alert_reason`, `CanhBaoIP→is_ip_alert`, `GiaiThichCBIP→ip_alert_reason`.
Cột bit đọc ra là `bool` thật (không còn chuỗi `"True"/"False"`): kiểm các chỗ so sánh/hiển thị.

### Bước 5 — Người dùng và phân quyền (RBAC)
Giống Server Bước 3: copy `RbacRepository.cs`, `Repo.Rbac`; `LoadUser/AddUser/EditUser/DeleteUser/ChangePassword` qua repo trong `Try`; 3 cờ `QuanLyNguoiDung` ← `user.manage`, `CauHinhHeThong` ← `system.manage`, `BaoCaoLog` ← `log_report.view`; `frmUser` dùng combobox **Vai trò**; chặn xóa người dùng đang đăng nhập và vai trò hệ thống `admin` (`User.IsSystemRole`). Mật khẩu/đăng nhập vẫn mã hóa `CryptorEngine` (đồng bộ DB dùng chung). Lưu ý `Client` còn `frmLogin` với `rememberLogin`: giữ.
Điểm dừng: đăng nhập `Admin`, `quantri`, `thanh` đúng quyền; tài khoản tạo ở Client đăng nhập được ở Server/Avigilon và ngược lại.

### Bước 6 — Dọn dẹp và kiểm tra tĩnh
- Grep không còn: `tbl[A-Z]` (tên cũ), `N'`, `top(`, `IConnection`, `SqlServerConnection`, `OleDb`, `connectionDD`, `SilverSea.Databases`, `ExecuteCommand(`, `GetTable(` ngoài `Repository`/`Pg`; `TenBoBaoDong\d`, `IPCam\d`, `IPIOAdam` không còn trong code (trừ chỗ đọc bản tin MQTT cũ).
- Biên dịch thử bằng project SDK `net48` x86 ở thư mục tạm (nạp mọi `<Compile>`/`<Reference>` + PackageReference Npgsql/Dapper, stub DLL môi trường như Crystal Reports): 0 lỗi biên dịch mới (Server đã làm đúng cách này).
- Đối chiếu tên bảng/cột trong mọi SQL của `Repository` với `information_schema` (như `SourceSqlTests`/`MigrationCheck` của Server).
- Cập nhật `Reference\configFile\database*.config` mẫu như Server.

### Bước 7 — Kiểm thử (cần Visual Studio + PostgreSQL bản sao + Server chạy)
| Chức năng | Cách kiểm |
|---|---|
| Kết nối | sai host/mật khẩu → báo lỗi, không treo; ngắt PG rồi bật lại → tự phục hồi |
| Kiểm tra version | DB chưa migrate (version < 3) → báo hướng dẫn chạy Server `--migrate`, không sửa DB |
| Tủ kỹ thuật | hiển thị đúng số điểm báo động/camera; thêm/sửa/xóa (nếu giữ quản lý); trạng thái theo MQTT Server; tủ nhiều hơn 5 báo động/6 camera hiện đủ |
| Máy tính giám sát | thêm/sửa/xóa; trạng thái từ MQTT |
| Báo cáo | lọc ngày, theo tủ, sắp xếp, in; dữ liệu cũ 490 dòng hiển thị đủ |
| Người dùng | như Bước 5; chặn xóa admin/chính mình |
| MQTT, mutex, đồng hồ, AutoUpdater | hồi quy (không đổi) |
| Song song | Server + 2 Client cùng DB: sửa cấu hình ở một nơi, nơi kia thấy sau khi mở lại; không khóa/treo |

### Bước 8 — Triển khai
1. Server đã `--migrate` và chạy ổn. Dừng Client; sao lưu PG.
2. Chép build mới (kèm Npgsql/Dapper và DLL phụ).
3. Cập nhật `configFile\database.config` tại từng máy Client (mật khẩu mã hóa `CryptorEngine`).
4. Chạy thử; theo dõi `logs\` (Serilog). Rollback: giữ bản build cũ + SQL Server vài ngày, trả `database.config` và exe cũ (Client cũ sẽ không hiện được tủ theo mô hình mới nếu đã migrate; chỉ dùng được với SQL Server).

## 4. Quyết định mặc định (đổi nếu bạn muốn)
1. **ĐÃ CHỐT (giữ như hiện tại): Client vẫn tự quản lý Tủ kỹ thuật và Máy tính giám sát** (Client đang có `frmTuKyThuat(s)`, `frmMayTinhGiamSat(s)` và `Add/Edit/Delete` trong `Configuration`). Vì form tủ giờ phải chọn bộ IO từ danh sách, Client **thêm form Bộ IO** (`frmBoIO`, `frmBoIOEdit`) copy từ Server để thêm/sửa/xóa bộ IO, nếu không không thể tạo tủ mới. Mục "chỉ xem" bỏ; ước lượng lấy mức ~5-6 ngày.
2. Ghép trạng thái MQTT ↔ cấu hình **theo `sort_order`** và kiểm tên/IP; không đổi định dạng bản tin Server.
3. **Không chạy migrate ở Client**; `MinSchemaVersion = 3` cố định.
4. Dùng `frmUser` combobox Vai trò, 3 mã quyền có sẵn, mật khẩu `CryptorEngine` như Server.
5. Xóa hẳn `tblCommandString`, `Connection.cs`, `LoadtblOption`.
6. Npgsql 8.0.8 (cùng bản Server/Avigilon).

## 5. Rủi ro
- **Lệch mô hình/MQTT với Server**: nếu Server chưa phát bản tin mới hoặc cấu hình tủ thay đổi giữa hai lần mở Client, ghép theo thứ tự có thể lệch → kiểm tên/IP và log, cho phép Client tự nạp lại cấu hình khi phát hiện lệch.
- Ghi đồng thời từ nhiều Client/Server vào `tbl_cabinet_alarm_points`, `tbl_cabinet_cameras`: `Save()` dùng giao dịch; lỗi ràng buộc (trùng IP/cổng, bộ IO đang dùng) phải hiển thị thông báo rõ, không nuốt.
- Lỗi DB luôn ném exception (không còn trả null/false): bọc `Try` ở luồng giao diện; rà `catch` rỗng trong `Configuration`, `MayTinhControl_Client`, `TuKyThuatControl_Client`.
- Npgsql 8 trên x86 chưa thử trên máy thật; máy này không build/chạy được app .NET Framework nên chạy giao diện và MQTT thật do bạn kiểm bằng Visual Studio.
- Số Client có thể nhiều: mỗi máy giữ pool kết nối nhỏ (mặc định của `PgOptions`), kiểm `max_connections` PG; Client chỉ truy vấn khi mở form, không thăm dò liên tục.
- Cột số `alarm_unit*_input_io` cũ đã deprecated: không đọc/ghi lại.

## 6. Ước lượng
| Bước | Công |
|---|---|
| 0-1 chuẩn bị + `Pg` + kết nối | 0,5 ngày |
| 2 entity/repository + tủ + máy tính | 0,5-1 ngày (copy từ Server) |
| 3 giao diện tủ theo mô hình mới + MQTT (+ `frmBoIO`) | 1,5-2 ngày (còn ~1 ngày nếu chỉ xem) |
| 4 báo cáo | 0,5 ngày |
| 5 RBAC + `frmUser` | 0,5 ngày |
| 6 dọn dẹp + biên dịch thử | 0,5 ngày |
| 7-8 kiểm thử + triển khai (do bạn chạy) | 1 ngày |
| **Tổng** | **~5-6 ngày** (~4 ngày nếu Client chỉ xem) |

## 7. Đã thực hiện (2026-11-18)
- **Bước 1:** copy `Pg\` (Db, PgOptions, PgSetup, Crud; không có Migrator), NuGet Npgsql 8.0.8/Dapper 2.1.35 (+ phụ thuộc) trong `packages.config`/`.csproj`, binding redirect trong `App.config`; `Configuration` dùng `Db` (`OpenDatabase`, `IsDatabaseConnected`, `Try`, `db_Error`, `lastDbError`); `MainForm` khởi động bằng `OpenDatabase` + `CheckSchemaVersion` (`MinSchemaVersion = 3`, cảnh báo nếu CSDL chưa được Server `--migrate`), kiểm tra/mở lại bằng `Ping`. Xóa `Connection.cs`, tham chiếu `SilverSea.Databases`, `LoadtblOption`.
- **Bước 2-3:** copy `Repository\` từ Server; `Configuration` đọc/ghi bộ IO, tủ (kèm điểm báo động, camera), máy tính qua repository; thêm `frmBoIO`, `frmBoIOEdit`, `RowIcons`, `frmTuKyThuat(s)` mới và menu **Khai báo > Bộ IO**. `TuKyThuatControl_Client` vẽ động bộ IO/điểm báo động/camera, nhận trạng thái MQTT theo danh sách `boIO`/`baoDong`/`cam` của Server (ghép theo thứ tự, kiểm IP, lệch cấu hình thì ghi log); bản tin cũ dùng trường `trangThaiBaoDong1..5`/`trangThaiCam1..6`.
- **Bước 4:** `frmBaoCaoCanhBao` dùng `CabinetAlerts.Search`/`ComputerAlerts.Search` và cột mới.
- **Bước 5:** người dùng/vai trò qua `Repo.Rbac`; `frmUser` có combobox **Vai trò**; chặn xóa theo `User.IsSystemRole`.
- **Bước 6:** grep sạch tên bảng cũ/`SqlServerConnection`/`OleDb`/`connectionDD`; biên dịch thử toàn bộ project bằng project tạm (SDK net48 x86, mọi `<Compile>` trong `.csproj`): 0 lỗi.
- **Chưa làm / cần bạn:** build bằng Visual Studio (khôi phục NuGet), chạy thử Bước 7 với PostgreSQL thật và Server đang phát MQTT, cập nhật `configFile\database.config` tại máy chạy (server/database/user/mật khẩu mã hóa), chạy `STM_CanhBao.exe --migrate` của Server trước khi mở Client. `Reference\configFile\database*.config` mẫu chưa sửa.
