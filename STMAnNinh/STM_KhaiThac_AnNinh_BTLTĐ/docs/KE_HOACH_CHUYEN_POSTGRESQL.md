# Kế hoạch chuyển STM_KhaiThac_AnNinh_BTLTĐ sang PostgreSQL (chỉ project này)

Soạn 2026-11-18, theo khung đã làm xong ở `STM_AnNinh_Chay_KM_Avigilon` (thư viện `Pg` + `Repository`, form không viết SQL), `STM_CanhBao_Server` và `STM_CanhBao_Client`. Phạm vi: **chỉ `STM_KhaiThac_AnNinh_BTLTĐ\FaceRecognition`** (project `STM_ANNINH_BaoCao.csproj`, x64, namespace `STM_KhaiThac_AnNinh`).

**Nguyên tắc**
- **Dùng chung DB PostgreSQL với STM_CanhBao_Server / Avigilon** (`dbstmanninh_test`, sau là DB thật). Không tạo schema riêng; dùng đúng bảng/cột trong `STM_AnNinh_Chay_KM_Avigilon\Database\02_tables.sql` và `DB_CAU_TRUC_POSTGRESQL.md` (cộng bảng do Server thêm bằng migrate nếu cần).
- Mỗi project độc lập: **copy** mã từ Avigilon/Server vào đây rồi sửa riêng, không tham chiếu project khác.
- Không viết SQL trong form/`Configuration`; mọi truy cập DB đi qua `Repository`.
- **Schema nền do Avigilon (`Database\*.sql`) và Server (`--migrate`) quản; KhaiThac chỉ sở hữu các bảng bổ sung của mình** qua migrate riêng (module `khaithac`, mục 2.0), không sửa bảng của project khác.

## 1. Hiện trạng (đã đo)
- Phần mềm **khai thác/báo cáo** (~63 000 dòng C#, 5 522 dòng ở `Configuration.cs`), WinForms .NET Framework, **x64**, chung gốc mã với Avigilon. Kết nối qua `SilverSea.Databases` (`SilverSea.DatabasesX64.dll`, `SqlServerConnection`, `IConnection`).
- **Hai kết nối**: `databaseConnection` (CSDL "AN NINH", `database_AnNinh.config`) và `databaseConnection_Cam` (CSDL **ViewPro**, `database_Cam.config`, chỉ để tra `tblRecordingFile` khi bấm Xem video). `Configuration.cs:249-290` mở cả hai lúc khởi tạo, lỗi thì thoát chương trình; `CheckDatabaseConnection` (`:2580`) còn gọi `net start MSSQL$...`.
- Chỗ truy cập DB: `Configuration.cs` ~77 điểm (`GetTable`, `ExecuteCommand`, `GetValue`; đóng gói ở `:308-351`), ~25 file form ~120 điểm gọi `MainForm.configs.GetTable/ExecuteCommand/GetValue` hoặc `databaseConnection[_Cam].GetTable`. Nhiều nơi 4 kiểu: ghép chuỗi `N'...'`, `top(1)`, `DateTime` ghép chuỗi theo văn hóa máy, và **tên bảng ghép theo tháng** (`"tblEvent_" + ngay.ToString("yyyy_MM")`, lặp từng tháng trong khoảng tìm kiếm).
- Có file dự phòng cũ được compile trong `.csproj` (`frmDanhSachNguoiCB_bak`, `frmChiTietNguoiCB_bak`, `FormHeThong\SystemConfiguration_Bak`); project `DatabaseConfig` (công cụ SQL Server SMO) nằm trong `.sln`.
- Quyền: dùng `tblUser` + `tblNhomUser` (9 cột quyền lặp ở cả hai bảng), mật khẩu mã hóa đảo ngược `CryptorEngine`.

### Bảng cũ → bảng đích (chỉ các bảng đang dùng thật, bỏ qua dòng bị comment)
| Bảng cũ | Bảng đích | Nơi dùng |
|---|---|---|
| `tblOption`, `tblCompanyInfo` | `tbl_options`, `tbl_company_infos` | `Configuration` (6+3), `MainForm` (5), `frmOption` |
| `tblUser`, `tblNhomUser` | `tbl_users` + `tbl_roles` + `tbl_permissions` + `tbl_role_permissions` + `tbl_user_roles` | `Configuration.cs:2663-2980`, `frmUsers/frmUser/frmNhomUser`, `frmXoaNhomNguoiDung` |
| `tblLog` | `tbl_logs` | ghi nhật ký ở ~25 nơi `Configuration`, `frmDuLieuHeThong`, `frmXoaNhomNguoiDung`; đọc `frmBCLogHeThong` |
| `tblNhanVien`, `tblVehicle`, `tblLichMoCua`, `tblDiemGS` (+ `tblDiemGiamSat` gộp) | `tbl_employees`, `tbl_vehicles`, `tbl_door_schedules`, `tbl_monitoring_points` | `Configuration`, `frmDanhSachNguoiCB`, `frmDanhSachXeCB`, `frmDuLieuHeThong`, danh sách điểm GS |
| `tblEvent_yyyy_MM` (khuôn mặt) | `tbl_face_events` (partition theo tháng) | `frmBCKhuonMat*`, `frmBCKhuonMatDoiChieu`, `ThongTinKhuonMat*`, `frmBCCapNhat`, `frmLiveMonitor`, `frmTimNguoiTiepXuc`, `frmBaoCaoTongHop`, `frmHienAnhGomNhom`, `ThongTinDoiTuongKhac` |
| `tblEventDamDong_`, `VungCam_`, `KhoiChay_`, `DanhNhau_` | `tbl_crowd_events`, `tbl_restricted_area_events`, `tbl_fire_smoke_events`, `tbl_fight_events` | `frmBCAnNinh`, `frmBCAnNinhAnh` |
| `tblCanhBaoTu`, `tblCanhBaoMayTinh`, `tblTuKyThuat`, `tblMayTinhGiamSat` | `tbl_cabinet_alerts`, `tbl_computer_alerts`, `tbl_technical_cabinets` (+ `tbl_io_modules`, `tbl_cabinet_alarm_points`, `tbl_cabinet_cameras`), `tbl_monitored_computers` | `frmBaoCaoCanhBao` (đọc báo cáo), `Configuration:441,503` (tải danh sách), `frmTrangThaiThietBi` |
| `tblCamera` | `tbl_cameras` (Avigilon tự tạo `IF NOT EXISTS`) | `Configuration:3327` |

### Dữ liệu **chưa có trong PostgreSQL** và cách xử lý (đã đối chiếu với SQL Server `DB_AnNinh_DakLak`, 2026-11-18)
Lưu ý: `DB_AnNinh_DakLak` là **thế hệ schema mới hơn** (gộp cả phần VMS/ViewPro; `tblEvent` lệch ~90 cột so với `DBSTMANNINH_KhoQuanKhi`: `HoTen/MaNhanSu/ChucDanh...` thay `TenNhanVien/MaSoNhanVien/ChucVu...`; `tblUser`, `tblLog`, `tblOption`, `tblNhanVien` cũng khác; không có `tblDiemGS`, `tblCompanyInfo`). KhaiThac đọc cột kiểu `DBSTMANNINH_KhoQuanKhi` (đúng schema PG hiện có), nên DakLak **chỉ dùng để tham khảo cấu trúc các bảng còn thiếu**, không dùng làm schema đích.

| Bảng cũ (đang dùng) | Dùng ở | Tham chiếu DakLak | Quyết định |
|---|---|---|---|
| `tblEventBS_yyyy_MM` / `tblEventKhongBS_` (biển số) | `frmBCBienSo*`, `ThongTinBienSo*`, `frmBCAnNinh` | không có | **Không phải bảng SQL**: toàn bộ truy vấn biển số đi qua **Elasticsearch** (`clientES`, NEST), `tblEventBS_...` chỉ là tên index. Không thêm bảng PG; giữ nguyên Elasticsearch, không thuộc phạm vi chuyển DB. (Chuỗi `DBBienSoLienTuc.dbo...` ở `Enums.cs:1797` chỉ là giá trị mặc định cũ.) |
| `tblEventVideo_yyyy_MM` (khuôn mặt từ video) | `ThongTinDoiTuongKhac`, chỉ khi tên file ảnh chứa "Video" (mở từ `frmBaoCaoVuViecTracking2`) | có ở DakLak | **Không thêm**: app không ghi bảng này, DB nguồn `DBSTMANNINH_KhoQuanKhi` cũng không có; nhánh này chỉ chạy với dữ liệu kiểu DakLak. Giữ nhánh `tbl_face_events`, bỏ nhánh `Video_` |
| `tblRecordingFile` (ViewPro) | nút "Xem video" ở 7 nơi (`frmBCAnNinh`, `frmBCBienSo`, `frmBCKhuonMat`, `ThongTinAnNinh`, `ThongTinBienSo`, `ThongTinKhuonMatGiong/Khac2`), qua `databaseConnection_Cam`: **đang dùng thật** | có (`tblRecordingFile`, nằm cùng DB trong DakLak) | **Thêm duy nhất** `tbl_recording_files` (xem 2.2); cần chốt ai ghi dữ liệu (mục 4.2) |
| `tblEventRL_/VC_/DV_/NC_/DD_/MBH_/SoNguoi_` (vi phạm giao thông) | `frmBaoCaoThongKeTinhHinhGiaoThong`, `frmBaoCaoCacDiemPhatHienViPhamGT` | không có | **Không thêm**: form chỉ được mở bởi `btnBCTinhHinhGiaoThong_Click` (`MainForm.cs:1194`), nhưng **không có nút nào gắn với handler này** (không có trong designer) nên không thể mở từ giao diện: mã chết |
| `tblEventLuuLuong_` (lưu lượng, ùn tắc) | `frmBanDoCanhBaoLuuLuong`, `frmBaoCaoUnTacChiTiet` | không có | **Không thêm**: chỉ mở được từ form thống kê giao thông ở trên (mã chết) |
| `tblEventVuViecTracking` | `frmBaoCaoVuViecTracking2` (chỉ nhánh biển số) | có `tblObjectFaceTracking*` (JSON, 0 dòng, khác mục đích) | Không thêm: nhánh biển số đi qua Elasticsearch; nhánh khuôn mặt dùng `tbl_face_events` |
| `tblEvent_Oto`, `tblEvent_Xemay_DiBo` (`Configuration:4132,4142`) | `DeleteEvent_IN_Oto/Xemay_Dibo` | không có | Không thêm: **mã chết** (không nơi nào gọi), xóa hàm |
| `tblEventCamChe_`, `tblEventVuKhi_` (monthly) | chỉ trong mã đã comment | có (cùng dạng các họ AI) | Chưa thêm; làm đợt sau nếu form cần (xem 2.5) |

## 2. Cấu trúc đích
```
FaceRecognition\
  Pg\            copy từ Avigilon: Db.cs, PgOptions.cs, PgSetup.cs, Crud\EntityMap.cs, Crud\EntityRepository.cs
  Repository\
    Entities.cs          copy từ Avigilon (Option, CompanyInfo, Log, Employee, Vehicle, DoorSchedule, MonitoringPoint, Camera, các event record) rồi bỏ phần không dùng
    ConfigRepository.cs  copy Avigilon (tbl_options, tbl_company_infos)
    RbacRepository.cs    copy Avigilon (users/roles/permissions)
    Repositories.cs      Log, Employee(+EmployeeFilter), Vehicle, DoorSchedule, MonitoringPoint, Camera, Cabinet/Computer(+alert, chỉ đọc)
    EventRepository.cs   copy từ Avigilon, thêm phần đọc/tìm kiếm cho báo cáo (ReportRepository bên dưới)
    ReportRepository.cs  MỚI: truy vấn báo cáo (khoảng thời gian, điểm GS, trạng thái duyệt, phân trang) trả DataTable/record với tên cột mới
    RepoMap.cs           chuyển Record <-> lớp đối tượng giao diện hiện có (NhanVien, Vehicle, DiemGiamSat, User, NhomUser...)
  Configuration.cs       chỉ còn: đọc/ghi database_AnNinh.config, kết nối (Db, Ping, db_Error, lastDbError), danh sách trong bộ nhớ, Try(...)
```
- NuGet bổ sung (cùng bản Server/Avigilon): **Npgsql 8.0.8, Dapper 2.1.35, Microsoft.Bcl.AsyncInterfaces 8.0.0, Microsoft.Bcl.HashCode 1.1.1, Microsoft.Extensions.DependencyInjection.Abstractions 8.0.0, Microsoft.Extensions.Logging.Abstractions 8.0.0, System.Collections.Immutable 8.0.0, System.Text.Encodings.Web 8.0.0, System.Text.Json 8.0.5** (+ binding redirect như `STM_AnNinh_Chay_KM_Avigilon\FaceRecognition\app.config`; x64 như Avigilon, đã chạy được). Bỏ `SilverSea.DatabasesX64` (nếu ViewPro giữ SQL Server, xem 4.2).
- **Truy vấn sự kiện theo khoảng thời gian, không theo tên bảng tháng**: các bảng sự kiện là bảng cha partition (`event_time`), nên thay vòng lặp "mỗi tháng một bảng" bằng một truy vấn `where event_time >= @from and event_time < @to`. Cặp `(bangEvent, idEvent)` đang dùng để tham chiếu một bản ghi (`HienThiDTGrid.bangEvent`) đổi thành `(loại sự kiện, id, event_time)` (PK `(id, event_time)`, để tận dụng partition pruning).
- Repository ném exception khi lỗi (theo `Pg\Db`); `Configuration.Try(...)`/`Try<T>(...)` bắt lỗi ở luồng giao diện cần chạy tiếp (lỗi đã ghi log qua `db_Error`).


### 2.0 Cách thêm bảng: migrate theo version (module `khaithac`)
Giống `STM_CanhBao_Server`: copy `Pg\Migrator.cs` từ Server, script nằm ở `Migrations\V001__...sql` (nhúng vào exe), lịch sử trong `tbl_schema_versions` với `module = 'khaithac'` (tách khỏi `canhbao`, không giẫm nhau). Chạy bằng `STM_KhaiThac.exe --migrate` (khóa tư vấn, checksum, một giao dịch, chỉ tiến); khởi động chỉ kiểm tra `MinSchemaVersion`. Bảng nền của Avigilon (`tbl_face_events`, `fn_create_month_partitions`...) là điều kiện tiên quyết; script `V001` kiểm tra có đủ, thiếu thì dừng với thông báo rõ. Không sửa `Database\*.sql` của Avigilon. Sau này nếu Avigilon muốn dùng các bảng này thì chuyển script sang `Database\`.

### 2.1 `tbl_recording_files` (cũ `tblRecordingFile`) — `V001` (bảng duy nhất cần thêm)
Theo `DB_AnNinh_DakLak.tblRecordingFile` (KhaiThac chỉ đọc `Location`, `CreationTime`, `LastWriteTime` theo `CameraID`):
| Cột mới | Cột cũ | Kiểu | Ghi chú |
|---|---|---|---|
| `id` | `ID` | `bigint` identity, PK | |
| `camera_id` | `CameraID` | `integer` | tham chiếu mềm `tbl_monitoring_points.point_code` hoặc `tbl_cameras` (chốt khi viết) |
| `created_at` | `CreationTime` | `timestamp` | |
| `last_write_time` | `LastWriteTime` | `timestamp` | |
| `location` | `Location` | `varchar(255)` | đường dẫn file video |
| `video_size` | `VideoSize` | `integer` | |
| `is_protected` | `IsProtected` | `boolean` | |
| `description` | `Description` | `varchar(1000)` | |
| `recording_server_id` | `RecordingServerID` | `integer` | |
Index `(camera_id, created_at desc)` cho truy vấn "bản ghi gần nhất trước thời điểm sự kiện". **Khác `tbl_recordings`** (từ `tblRecGhiHinh` của Avigilon, giữ 1000 dòng cuối), không dùng chung.
Lưu ý quan trọng: ở DakLak ViewPro/VMS ghi trực tiếp vào cùng DB; với PG, **bảng chỉ có dữ liệu khi phần mềm ghi hình (ViewPro) ghi vào PG** hoặc có công cụ đồng bộ (xem 4.2).

### 2.2 Bảng **không** thêm (đã kiểm tra mức sử dụng trong project hiện tại)
- **Giao thông / lưu lượng** (`tblEventRL/VC/DV/NC/DD/MBH/SoNguoi_`, `tblEventLuuLuong_`): `frmBaoCaoThongKeTinhHinhGiaoThong` chỉ mở từ `btnBCTinhHinhGiaoThong_Click`, mà handler này không gắn vào nút/menu nào (grep: chỉ có chính hàm, không có trong designer); `frmBaoCaoCacDiemPhatHienViPhamGT`, `frmBanDoCanhBaoLuuLuong`, `frmBaoCaoUnTacChiTiet` chỉ mở từ form đó. Không thể mở từ giao diện nên không tạo bảng; **loại các form này khỏi build** cùng các file `_bak` (hoặc để nguyên nhưng không chuyển SQL; chọn lúc làm Bước 1).
- **`tblEventVideo_`**: chỉ đọc khi tên file ảnh chứa "Video"; app không ghi bảng, DB nguồn hiện tại không có. Bỏ nhánh này, đọc `tbl_face_events`.
- **Biển số**: Elasticsearch, không phải bảng SQL. **Tracking vụ việc, `Oto/Xemay_DiBo`**: nhánh biển số/mã chết.
- Họ AI `CamChe`/`VuKhi` (DakLak có): chỉ nhắc trong mã đã comment; chỉ thêm nếu sau này làm báo cáo (cấu trúc theo họ AI đã có + cột riêng).

## 3. Các bước

### Bước 0 — Chuẩn bị
1. Nhánh git riêng; sao lưu DB.
2. Xác nhận DB đích đã có: các bảng ở mục 1 (kể cả `tbl_users/roles/...`, 6 bảng sự kiện + partition của tháng đang tìm), `tbl_cameras`, và **dữ liệu cũ đã migrate** (bằng `Tools\DbMigrator` của Avigilon) cho các bảng này.
3. Chốt ở mục 4.2: ai ghi dữ liệu vào `tbl_recording_files`; phạm vi Bước 5 phụ thuộc việc này.
4. Lập danh sách điểm gọi DB làm "checklist" (grep `connectionDD|databaseConnection|configs.GetTable|configs.ExecuteCommand|configs.GetValue|tbl[A-Z]`) và dùng lại ở Bước 7.

### Bước 1 — Hạ tầng kết nối (một kết nối chính)
1. Copy `Pg\` từ Avigilon; thêm `Compile Include` vào `STM_ANNINH_BaoCao.csproj`; NuGet + `HintPath` + binding redirect (xem mục 2).
2. `Configuration`: thay `databaseConnection`/`databaseConnection_Cam` bằng `Db db`; đọc `database_AnNinh.config` → `PgOptions { Host = databaseServerName, Database = databaseName, Username, Password }` (`host` hoặc `host:port`; mật khẩu giải mã bằng `CryptorEngine`, như Avigilon). Mặc định `localhost` / `dbstmanninh_test`. `OpenDatabase`, `IsDatabaseConnected`, `db_Error`, `lastDbError`, `Try` copy từ Server/Avigilon. Giữ nguyên định dạng file `.config` (vẫn đọc/ghi các trường không dùng như `Authentication`, `EnableMARS`).
3. Constructor (`:249-290`): dùng `db.Ping(out err)`, lỗi thì hiện `frmMessage` kèm lý do (không `Application.Exit()` ngay khi chỉ lỗi ViewPro). Bỏ `CheckDatabaseConnection` gọi `net start MSSQL$...`; thay bằng `Ping`.
4. `CheckSchemaVersion` (copy từ Client): kiểm schema nền (có `tbl_face_events`, `tbl_users`...) và module `khaithac` >= `MinSchemaVersion` (đặt ở Bước 5); thiếu thì báo hướng dẫn, không sửa gì khi khởi động.
5. Xóa `using SilverSea.Databases`, tham chiếu `SilverSea.DatabasesX64`, `IConnection` khỏi toàn project; gỡ project `DatabaseConfig` khỏi `.sln`; loại các file `_bak` và `SystemConfiguration_Bak` khỏi `.csproj` (hoặc xóa).
6. Điểm dừng: app khởi động, kết nối PG, sai cấu hình báo lỗi rõ.

### Bước 2 — Cấu hình, nhật ký, danh mục (đọc/ghi qua repository)
1. Copy `Repository\` từ Avigilon (Entities, ConfigRepository, Repositories, RepoMap, RbacRepository), cắt phần không dùng; chỉnh `RepoMap` cho lớp đối tượng của project này.
2. `Configuration.cs`: viết lại `tblOption` (`:1885-2017`), `tblCompanyInfo` (`:2181-2235`), `tblDiemGS`/`tblDiemGiamSat` (`:2037,2109,3362-3582,5144`), `tblLichMoCua` (`:3598`), `tblNhanVien` (`:2995-3308`), `tblVehicle` (`:3736-4107`), `tblCamera` (`:3327`), `tblTuKyThuat`/`tblMayTinhGiamSat` (`:441,503`) dùng repository; giữ chữ ký và kiểu trả về cũ để form không đổi. Hàm ghi `tblLog` (~25 chỗ) thành một hàm `WriteLog(...)` → `Repo.Logs.Add`, thời gian lấy `DateTime.Now`/`now()` của PG.
3. `GetDateTimeFromServer()` (`:403`) → `select now()` qua repository (một chỗ).
4. `ExecuteCommand(.., ref id)` dùng `returning id`; `DELETE top(1)` / `... order by id desc` ở `:4132,4142` (nhánh `tblEvent_Oto`/`Xemay_DiBo`) theo quyết định mục 4.
5. Điểm dừng: danh sách nhân viên/xe/điểm GS/lịch mở cửa/tùy chọn/công ty hiện đúng; thêm/sửa/xóa lưu đúng; nhật ký ghi được.

### Bước 3 — Người dùng và phân quyền (RBAC)
Như Server/Client Bước 3: `Repo.Rbac`; `LoadUser/AddUser/EditUser/DeleteUser/ChangePassword` (`Configuration.cs:2825-2980`) và nhóm người dùng (`:2663-2800`: `NhomUser` → vai trò) viết lại qua repository. Quyền hiện là 9 cờ (`QuanLyNguoiDung`, `CauHinhHeThong`, `BaoCaoLog`, `BaoCaoThongKe`, `BaoCaoWeb`, `QuanLyNhanVien`, `BCSuKien`, `BCAnhThumbnail`, `BCDoiChieu`): ánh xạ từ mã quyền `tbl_permissions` (kiểm tra danh sách mã Avigilon đã khai báo trong `01_rbac.sql`; thiếu mã nào thì **chỉ thêm vào seed ở Avigilon/DB**, không tự tạo riêng ở project này). Mật khẩu/đăng nhập giữ mã hóa `CryptorEngine`. `frmUsers`, `frmUser`, `frmNhomUser`, `frmXoaNhomNguoiDung`, `frmLogin`, `frmChangePassword`: copy các form đã chuyển của Avigilon nếu giống nhau, nếu khác thì chỉnh tay. Chặn xóa người dùng đang đăng nhập và vai trò hệ thống `admin` (`IsSystem`).
Điểm dừng: đăng nhập `Admin`, `quantri`, `thanh` đúng quyền; tài khoản tạo ở đây đăng nhập được ở Avigilon/Server và ngược lại.

### Bước 4 — Báo cáo sự kiện (phần lớn công việc)
1. `ReportRepository`: mỗi báo cáo một hàm trả `DataTable` (hoặc record) với tên cột mới, **tham số hóa mọi điều kiện** (`DateTime`, điểm GS, trạng thái duyệt `review_status`, `is_temp_deleted`, nhân viên, phân trang `limit/offset`). Thay các `select top(...)`/`order by` ghép chuỗi bằng `limit`.
2. Khuôn mặt: `frmBCKhuonMat`, `frmBCKhuonMatAnh`, `frmBCKhuonMatDoiChieu`, `ThongTinKhuonMatGiong/Khac2`, `frmBCCapNhat`, `frmLiveMonitor`, `frmTimNguoiTiepXuc`, `frmBaoCaoTongHop`, `frmHienAnhGomNhom`, `ThongTinDoiTuongKhac`, `ThongTinChiTietCanhBao`: một truy vấn theo khoảng thời gian trên `tbl_face_events`; bỏ vòng "mỗi tháng một bảng" (`listDateTimeTimKiems`) hoặc giữ danh sách để chia khoảng nhưng gọi cùng bảng cha. Đổi tên cột khi đọc `DataRow` (`EventDateTime→event_time`, `TenNhanVien→employee_name`, `MaSoNhanVien→employee_code`, `PhongBan→department`, `ChucVu→position`, `MaKhongMoCua→door_not_open_code`, `TenCam→camera_name`, `NamSinh→birth_year`, `BietDanh→alias`, `VuViec→case_name`, `DonViCanCanhBao→alert_unit`, `IsMoCua→is_door_opened`, `TrangThaiKiemDuyet→review_status`, `GhiChuKiemDuyet→review_note`, `FileAnh→image_file`, `FileAnhTrungKhop→matched_image_file`, `IPMayXuLy→processing_ip`, `ListRec→rec_list_json` ...; bảng đầy đủ: `STM_AnNinh_Chay_KM_Avigilon\Tools\DbMigrator\column_map.tsv`). Cột `bit` đọc ra là `bool` thật, không còn `"True"/"False"` dạng chuỗi.
3. An ninh (đám đông, vùng cấm, cháy, đánh nhau): `frmBCAnNinh`, `frmBCAnNinhAnh`, `ThongTinAnNinh`: chọn bảng theo loại sự kiện từ `tbl_*_events` (ánh xạ loại → bảng đặt trong `ReportRepository`, không nối chuỗi ở form).
4. Cập nhật duyệt (`EventRepository.SetReview`), xóa tạm (`is_temp_deleted`), `Update/Insert` sự kiện nếu form có ghi.
5. Báo cáo cảnh báo thiết bị `frmBaoCaoCanhBao` (`tbl_cabinet_alerts`, `tbl_computer_alerts`): như Server/Client (tên cột mới, `bool` thật).
6. Nhật ký `frmBCLogHeThong`: `tbl_logs` (`logged_at` ...), `frmDuLieuHeThong` (xóa/dọn dữ liệu): viết lại qua repository, chú ý các lệnh xóa hàng loạt dùng khoảng ngày tham số.
7. Điểm dừng: từng báo cáo cho kết quả khớp với DB cũ trên cùng khoảng ngày (so số dòng và vài dòng mẫu); lọc/sắp xếp/phân trang/in đúng.

### Bước 5 — Bảng `tbl_recording_files` và nút "Xem video" (migrate module `khaithac`)
1. Copy `Pg\Migrator.cs` từ Server; thêm `Migrations\V001__recording_files.sql` (nhúng vào exe); `CheckSchemaVersion` kiểm `MinSchemaVersion = 1` của module `khaithac`; tham số `--migrate` trong `Program.cs` như Server.
2. Chạy thử migrate trên bản sao PG (áp dụng, chạy lại không đổi, checksum, script lỗi rollback).
3. `RecordingFileRepository.GetLatestBefore(cameraId, time)` thay 7 truy vấn `tblRecordingFile` (`select * ... where camera_id = @id and created_at <= @t order by created_at desc limit 1`); đổi đọc cột `Location/CreationTime/LastWriteTime` → `location/created_at/last_write_time` ở `frmBCAnNinh`, `frmBCBienSo`, `frmBCKhuonMat`, `ThongTinAnNinh`, `ThongTinBienSo`, `ThongTinKhuonMatGiong`, `ThongTinKhuonMatKhac2`.
4. Loại khỏi build (hoặc xóa) các form giao thông/lưu lượng không mở được từ giao diện (mục 2.2), hàm `DeleteEvent_IN_Oto/Xemay_Dibo`, nhánh `tblEventVideo_` của `ThongTinDoiTuongKhac`.
5. Biển số (Elasticsearch): không đổi; chỉ nút Xem video đi qua `RecordingFileRepository`.
6. Điểm dừng: migrate xong; "Xem video" tìm đúng file khi có dữ liệu `tbl_recording_files`, báo rõ khi không có.

### Bước 6 — Dọn dẹp và kiểm tra tĩnh
- Grep không còn ngoài `Repository`/`Pg`: `tbl[A-Z]` (tên cũ), `N'`, `top(`/`top (`, `IConnection`, `SqlServerConnection`, `connectionDD`, `databaseConnection`, `SilverSea.Databases`, `GetTable(`/`ExecuteCommand(`/`GetValue(` gọi trực tiếp từ form, `GetDateTimeFromServer` ghép chuỗi vào SQL.
- Biên dịch thử toàn bộ project bằng project SDK `net48` tạm (x64; nạp mọi `<Compile>`/`<Reference HintPath>` + PackageReference Npgsql/Dapper, bỏ lỗi do thiếu DLL môi trường bằng stub): 0 lỗi mới (cách đã dùng ở Server/Client).
- Đối chiếu tên bảng/cột trong mọi chuỗi SQL của `Repository` với `information_schema` (như `SourceSqlTests`/`MigrationCheck` của Server).
- Cập nhật `configFile\database_AnNinh.config` mẫu: `Server` = host hoặc `host:port`, `Database` = tên DB PG, `UserName`/`Password` mã hóa; bỏ `database_Cam.config` nếu ViewPro bị bỏ.

### Bước 7 — Kiểm thử (cần Visual Studio + PostgreSQL bản sao có dữ liệu thật)
| Chức năng | Cách kiểm |
|---|---|
| Kết nối | sai host/mật khẩu → báo lỗi, không treo; ngắt PG rồi bật lại → tự phục hồi |
| Kiểm tra version | DB chưa nâng cấp → báo hướng dẫn, không sửa DB |
| Người dùng/quyền | như Bước 3; chặn xóa admin/chính mình; mỗi vai trò thấy đúng menu |
| Nhân viên, xe, điểm GS, lịch cửa, tùy chọn | thêm/sửa/xóa/nhập Excel (`frmImportDataBlackList`, `frmImportSiteData`); dữ liệu lưu đúng, tên tiếng Việt, ảnh `bytea` |
| Báo cáo khuôn mặt | lọc ngày (cùng tháng, qua nhiều tháng, qua năm), điểm GS, nhân viên, trạng thái duyệt; xem ảnh, đối chiếu, duyệt/xóa tạm; kết quả khớp DB cũ |
| Báo cáo an ninh | 4 loại sự kiện; phân trang; ảnh |
| Cảnh báo thiết bị | `frmBaoCaoCanhBao`, `frmTrangThaiThietBi` |
| Nhật ký | ghi đủ khi thêm/sửa/xóa; `frmBCLogHeThong` lọc ngày |
| Hiệu năng | tháng dữ liệu lớn (vd 1 triệu dòng): truy vấn có `event_time`, dùng index `(camera_index, event_time DESC)`; không tải toàn bộ vào bộ nhớ |
| Dùng chung DB | Avigilon + Server + Client + KhaiThac cùng DB: duyệt sự kiện ở KhaiThac thấy được ở Avigilon, không khóa/treo |

### Bước 8 — Triển khai
1. Server `--migrate` xong và Avigilon đã tạo partition tháng; dừng KhaiThac; sao lưu PG.
2. Chép bản build mới (kèm Npgsql/Dapper và DLL phụ); cập nhật `configFile\database_AnNinh.config` (mật khẩu mã hóa `CryptorEngine`).
3. Chạy thử; theo dõi `logs\`. Rollback: giữ bản build cũ và SQL Server vài ngày; chỉ cần trả `database_*.config` và exe cũ (dữ liệu phát sinh trong lúc chạy PG, như duyệt sự kiện, không có ở SQL Server).

## 4. Quyết định (đổi nếu bạn muốn)
1. **ĐÃ CHỐT: thêm bảng, nhưng chỉ bảng đang được dùng**: sau khi kiểm tra mức sử dụng trong project, chỉ `tbl_recording_files` (nút Xem video, tham chiếu `DB_AnNinh_DakLak.tblRecordingFile`) là cần thêm. Bảng giao thông/lưu lượng/video-khuôn-mặt không có luồng nào mở được từ giao diện hoặc không được app ghi nên không thêm (mục 2.2); nếu sau này cần thì thêm bằng một version migrate mới.
2. **ViewPro (`tblRecordingFile`)**: đọc từ `tbl_recording_files` trong PG. **Cần chốt ai ghi dữ liệu vào bảng này**: (a) ViewPro/VMS chuyển ghi vào PG (như DakLak gộp một DB); (b) công cụ đồng bộ từ SQL Server ViewPro sang PG định kỳ (viết riêng, ngoài phạm vi project này); (c) tạm giữ kết nối SQL Server chỉ đọc cho nút Xem video (`ViewProRepository`). Mặc định lập trình theo (a)/(b); nếu chọn (c) thì thêm lớp đọc SQL Server nhỏ và giữ `System.Data.SqlClient`.
3. Phân quyền theo vai trò (RBAC) như Server/Client; 9 cờ quyền cũ ánh xạ từ mã quyền; mật khẩu giữ mã hóa `CryptorEngine`.
4. Truy vấn sự kiện theo khoảng `event_time` trên bảng cha (không còn tên bảng theo tháng).
5. **KhaiThac sở hữu migrate module `khaithac`** cho các bảng bổ sung (như Server), chạy bằng `--migrate`; bảng nền (Avigilon) và mã quyền thiếu thì bổ sung ở DB nền, không tạo riêng.
6. Loại file `_bak`, `SystemConfiguration_Bak`, project `DatabaseConfig` khỏi build.
7. Npgsql 8.0.8 (cùng Server/Avigilon).

## 5. Rủi ro
- **Khối lượng lớn nhất là báo cáo** (~25 form, nhiều truy vấn ghép chuỗi, nhiều đọc cột theo tên cũ: `frmBCKhuonMat` 109, `frmBaoCaoUnTacChiTiet` 71, `frmBaoCaoThongKeTinhHinhGiaoThong` 66...). Đổi tên cột sót sẽ ném lỗi chỉ khi chạy: cần grep tên cột cũ (`column_map.tsv`) và kiểm thử từng báo cáo.
- Cột chuỗi/`bit` đổi kiểu: `Convert.ToBoolean(dtr["..."].ToString())` vẫn chạy với `bool`, nhưng so sánh `== "True"`/`"1"` sẽ sai; cột số NULL → `DBNull` không còn như `int` mặc định; rà `Convert.ToInt32(dtr[...])` thiếu kiểm NULL.
- Thời gian: dữ liệu `timestamp` không múi giờ; tìm kiếm theo khoảng ngày cần `>= from and < to` với `DateTime` (không ghép chuỗi theo văn hóa máy) và quy ước giờ cục bộ như Avigilon.
- Partition: tháng chưa có partition thì rơi vào `*_default`; truy vấn xuyên nhiều tháng chậm nếu thiếu `event_time` trong điều kiện.
- `tbl_recording_files` rỗng nếu chưa có bên ghi (quyết định 4.2): nút Xem video báo "không có bản ghi".
- DakLak là thế hệ schema mới: **không copy tên cột từ DakLak** cho các bảng đã có (`tbl_face_events`, `tbl_employees`...), chỉ tham chiếu cho bảng còn thiếu.
- Lỗi DB luôn ném exception (không còn trả null/false): bọc `Try` ở luồng giao diện; rà các `catch` rỗng trong `Configuration` và form; luồng nền (timer, MQTT) có try/catch ở vòng lặp.
- Máy này không build/chạy được app .NET Framework: dùng project biên dịch thử ở Bước 6, giao diện và dữ liệu thật do bạn kiểm bằng Visual Studio.
- Dữ liệu thật cần ở PG để so sánh báo cáo; nếu DB đích chỉ có dữ liệu mẫu thì Bước 4/7 chỉ kiểm được cấu trúc.

## 6. Ước lượng
| Bước | Công |
|---|---|
| 0-1 chuẩn bị + `Pg` + kết nối (+ gỡ SilverSea.Databases, `DatabaseConfig`, `_bak`) | 1 ngày |
| 2 cấu hình, nhật ký, danh mục qua repository | 1,5-2 ngày |
| 3 RBAC + form người dùng/nhóm | 1 ngày |
| 4 báo cáo khuôn mặt + an ninh + cảnh báo + nhật ký | 3-4 ngày |
| 5 `tbl_recording_files` (Migrator + V001 + test migrate) + `RecordingFileRepository` + 7 nơi Xem video + loại form chết | 1-1,5 ngày |
| 6 dọn dẹp + biên dịch thử | 0,5 ngày |
| 7-8 kiểm thử + triển khai (do bạn chạy) | 1,5-2 ngày |
| **Tổng** | **~10-11 ngày** (thêm CamChe/VuKhi hoặc bảng giao thông nếu sau này cần: +1 ngày mỗi nhóm) |

## 7. Đã thực hiện (2026-11-19)
- **Bước 1:** `Pg\` (Db, PgOptions, PgSetup, Crud, Migrator) và `Repository\` copy từ Avigilon/Server; Npgsql 8.0.8, Dapper 2.1.35 (+ phụ thuộc, DiagnosticSource 8.0.0) trong `packages.config`/`.csproj`/`App.config`; bỏ `SilverSea.DatabasesX64`. `Configuration` dùng `Db`/`Repo`/`Try`/`GhiLog`; một kết nối duy nhất (bỏ kết nối ViewPro); khởi động chỉ kiểm version (`CheckSchemaVersion`: module `khaithac` >= 1, `canhbao` >= 3).
- **Bước 2-3:** tùy chọn, công ty, người dùng/vai trò (RBAC, `frmXoaNhomNguoiDung` copy từ Avigilon), nhân viên, xe, điểm giám sát (gộp `tblDiemGiamSat` vào `tbl_monitoring_points`), lịch mở cửa, nhật ký: qua repository. Tủ kỹ thuật/máy tính/bộ IO: `CabinetRepositories`, `TuKyThuatControl_Client` vẽ động, MQTT theo danh sách `boIO/baoDong/cam`.
- **Bước 4:** `ReportRepository` (+ `LegacyColumns` sinh từ `column_map.tsv`): truy vấn sự kiện theo khoảng `event_time` trên bảng cha partition, điều kiện luôn là tham số, trả DataTable **tên cột cũ** nên form giữ nguyên cách đọc. Đã chuyển: `frmBCKhuonMat*`, `frmBCAnNinh*`, `frmBCCapNhat`, `frmLiveMonitor`, `ThongTin*`, `frmTimNguoiTiepXuc`, `frmBaoCaoTongHop`, `frmHienAnhGomNhom`, `frmBCLogHeThong`, `frmBaoCaoCanhBao`, `frmDanhSachNguoiCB`, `frmDanhSachXeCB`, `frmDuLieuHeThong`. Biển số (Elasticsearch) giữ nguyên.
- **Bước 5:** `Migrations\V001__recording_files.sql` (module `khaithac`, `tbl_recording_files`), `RecordingFileRepository.GetLatestBefore` cho 7 nơi "Xem video", `--migrate` trong `Program.cs`.
- **Bước 6:** loại khỏi build (file vẫn còn trên đĩa) các form giao thông/lưu lượng và `_bak`; xóa handler `btnBCTinhHinhGiaoThong_Click`, hàm Oto/Xe máy. Biên dịch thử toàn bộ project (SDK net48 x64, mọi `<Compile>` trong `.csproj`): **không còn lỗi nào liên quan DB**; chỉ còn 6 lỗi `Microsoft.Office.Interop.Excel` do project tạm không có `COMReference` (không liên quan). Tên bảng/cột trong SQL mới đối chiếu với `02_tables.sql`: khớp.
- **Chưa làm / cần bạn:** build bằng Visual Studio (khôi phục NuGet), chạy `--migrate` rồi thử từng báo cáo với PostgreSQL có dữ liệu thật do Avigilon ghi; **chốt ai ghi `tbl_recording_files`** (mục 4.2), nếu không nút Xem video báo không có bản ghi; cập nhật `configFile\database_AnNinh.config` (host, DB PG, tài khoản mã hóa); xóa hẳn file form đã loại khỏi build nếu muốn gọn; `ghKetQua`/camera filter dùng tên camera từ `tbl_cameras` (thay `tblCamera` của VMS) nên danh sách có thể khác trước.

## 8. Cập nhật 2026-11-20: sự kiện cảnh báo AI gộp vào `tbl_events`

Các bảng `tbl_crowd_events`, `tbl_restricted_area_events`, `tbl_fire_smoke_events`, `tbl_fight_events`, `tbl_fall_events` (và `tbl_temp_*`) đã gộp thành `tbl_events` / `tbl_temp_events` (cột `event_type`; thiết kế: `docs\KE_HOACH_GOP_BANG_SU_KIEN.md`). Khuôn mặt vẫn `tbl_face_events`.
- `EventTables`: `Face` là bảng thật; `Crowd`, `RestrictedArea`, `FireSmoke`, `Fight`, `Fall` (và `Weapon`, `CameraTamper`) là **khóa loại**, qua `EventTables.Source()` / `TypeFilter()` thành `tbl_events ... and event_type = N`.
- `LegacyColumns`: cột chung giống trước; cột riêng đọc từ `extra` (`SoNguoi`, `TraLoiFullAINguoi`, `RecCropImage`, `GocTrai/GocPhai/GocGioiHan`...); chỉ đọc/lọc được, `UpdateEvent` từ chối ghi các cột này.
- `Configuration.MinSchemaCanhBao = 4` (cần chạy `--migrate` của STM_CanhBao_Server, V004).
- Các form báo cáo không đổi.
