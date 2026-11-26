# Kế hoạch làm gọn lớp PostgreSQL của STM_AnNinh_Chay_KM_Avigilon

Soạn 2026-11-18. Làm **trước** khi chuyển `STM_CanhBao_Server` (kế hoạch: `..\STM_CanhBao_Server\KE_HOACH_CHUYEN_POSTGRESQL.md`, mục 2b). Thư viện viết ở đây sẽ là bản gốc dùng chung cho cả hai app.

## 1. Hiện trạng (đã đo)
| Thành phần | Quy mô | Nhận xét |
|---|---|---|
| `Databases.PostgreSql` | 14 file, ~1300 dòng, `net48;net8.0` | bọc Npgsql theo API cũ (`GetTable`, `ExecuteCommand`, `InsertAndGetId`, `GetValue`, `GetNumberOfRecords`...), có `IdentifierQuoter`, `Compat`, `BulkCopy`, `ThrowOnError` hai chế độ, `PgException` riêng |
| `STM.Data` | 4 file, ~600 dòng, project riêng | `EntityMap` + `EntityRepository<T>` (CRUD sinh từ attribute), `Entities`, `RbacRepository` |
| Nơi gọi trong `FaceRecognition` | 43 chỗ `databaseConnection.*` + `CameraRepository` (495 dòng) + `RepoMap` + `ThongTinChiTietCanhBao` | dùng: `ExecuteCommand` 14, `GetTable` 12, `GetValue` 6, `ExecuteTransaction` 1, `LastError` 5, `ThrowOnError` 2, `Open/Close` |
| Npgsql 8 trên .NET Framework | 8 binding redirect trong `app.config`, target `CopyPostgreSqlDependencies` trong `STM_AnNinh.csproj:1449+` | phần phức tạp nhất |
| `Tests/STM.Data.Tests` | 7 file, net10, xunit, chạy PG thật | phụ thuộc `STM.Data` |
| `Tools/DbMigrator` | độc lập (tự dùng SqlClient + Npgsql), không tham chiếu `Databases.PostgreSql` | giữ, không đụng |
| `DatabaseConfig` | công cụ quản trị SQL Server (SMO), code chính không gọi | bỏ được |

## 2. Đích
```
(không có thư mục chung: mỗi project độc lập, project nào cần thì tự copy `Pg\`, `Rbac\` vào)
  Pg\        PgOptions.cs, Db.cs, PgSetup.cs         (~280 dòng, không biết bảng nào)
  Pg\Crud\   EntityMap.cs, EntityRepository.cs       (tùy chọn: CRUD tổng quát theo attribute, đổi sang Db)
  Rbac\      RbacRepository.cs + record user/role    (bảng tbl_users/roles/permissions, dùng chung mọi app cùng DB)

STM_AnNinh_Chay_KM_Avigilon\FaceRecognition\
  Pg\ Rbac\ Data\                       <- bản copy các thư mục trên + Data\ (Entities của app, Repositories)
```
- **Bỏ project:** `Databases.PostgreSql` và `STM.Data` (không còn DLL riêng, chỉ là thư mục file nguồn trong `FaceRecognition`).
- **Chỉ còn phụ thuộc NuGet:** `Npgsql`, `Dapper`.
- API và quy ước của `Pg/`: đúng như mục 2b của kế hoạch Server (`Query<T>`, `QueryFirstOrDefault<T>`, `GetTable`, `Scalar<T>`, `Execute`, `InTransaction`, async; param là object/`DynamicParameters`; luôn ném exception; sự kiện `Db.Error`; `Ping(out string error)`; không tự thêm `RETURNING`; không quote tự động).
- Bỏ: `IdentifierQuoter`, `Compat`, `BulkCopy` (viết lại khi cần), `PgException`, `net8.0`, `ThrowOnError`.

## 3. Các bước

### Bước 0 — Chuẩn bị
1. Nhánh git riêng; chạy `Tests\chay_test.ps1` lấy mốc "xanh" hiện tại (nếu có PG).
2. **Spike Npgsql** (nửa ngày, quyết định chung cho Avigilon và Server): thử bản Npgsql nào chạy sạch trên .NET Framework 4.8 với ít DLL phụ và ít binding redirect nhất (so 4.1.x / 6.x / 8.x), cả x86 (Server) và x64 (Avigilon). Chốt một bản cho cả hai app.
3. Chốt các quyết định ở mục 5.

### Bước 1 — Viết `Pg` mới (trong FaceRecognition)
1. `PgOptions` (host, port, database, user, password, timeout, pool; hoặc chuỗi kết nối thô), `Db`, `PgSetup` (Dapper `MatchNamesWithUnderscores`, handler `DateTime` cho `timestamp`).
2. Chuyển `EntityMap`/`EntityRepository<T>` sang `Pg\Crud` dùng `Db` (SQL sinh từ attribute, mọi giá trị là tham số; `Count` thành `Scalar<long>`). Giữ riêng vì 3 bảng lớn (`tbl_employees` 37 cột, `tbl_vehicles` 29, `tbl_monitoring_points` 24) viết tay rất dài và dễ sai; Server cũng dùng được cho `tbl_technical_cabinets` (28 cột).
3. Test mới `Tests\Pg.Tests` (xunit, PG tạm như `DbFixture` hiện tại): truy vấn/tham số, `timestamp`, ánh xạ `snake_case`, `Scalar` + `returning`, `InTransaction` commit/rollback, `Ping` sai mật khẩu, `Error` được bắn, CRUD tổng quát.
4. Biên dịch và chạy test bằng `dotnet` (thư viện + test không cần MSBuild .NET Framework).

### Bước 2 — Nối vào `FaceRecognition`
1. `STM_AnNinh.csproj`: bỏ 2 `ProjectReference` (`Databases.PostgreSql`, `STM.Data`) và target `CopyPostgreSqlDependencies`; thêm `Compile Include` cho `Pg\`, `Rbac\`, `Data\`; thêm Npgsql + Dapper vào `packages.config` + `HintPath`.
2. `app.config`: giữ đúng binding redirect mà bản Npgsql đã chốt cần, xóa phần dư.

### Bước 3 — Đổi code gọi (Avigilon)
Ánh xạ:
| Cũ | Mới |
|---|---|
| `databaseConnection.ExecuteCommand(sql[, param])` (bool) | `db.Execute(sql, param)` (số dòng) |
| `GetTable(sql[, param])` (null khi lỗi) | `db.GetTable(sql, param)` (ném khi lỗi) |
| `GetValue(sql[, param])` | `db.Scalar<object>` / kiểu cụ thể |
| `ExecuteCommand(..., ref id)` / `GetValue(sql + " RETURNING id")` (`Configuration.cs:378,440`) | `db.Scalar<long>("... returning id", param)` |
| `ExecuteTransaction` | `db.InTransaction(...)` |
| `LastError`, `ThrowOnError` | `Ping(out error)`; `db.Error` ghi log |
| `IPgConnectionCompat` ở `CameraRepository`, `RepoMap`, `ThongTinChiTietCanhBao` | `Db` |

Chỗ cần suy nghĩ: hiện app chạy với `ThrowOnError = false` nên nhiều nơi dựa vào "lỗi → false/null". Quy tắc: trong `Configuration` chỉ giữ vài hàm bọc ngắn (`TryExecute`, `TryGetTable`: bắt lỗi, ghi log, trả false/null) ở các luồng giao diện cần chạy tiếp khi lỗi; còn lại để exception đi lên hàm đã có `try/catch` hiện hữu. Rà từng `catch` (rỗng/nuốt lỗi) bằng grep; luồng nền (camera, AI, REST) phải có try/catch ở vòng lặp để không sập tiến trình.
Các điểm cụ thể: constructor `Configuration.cs:296-317` (mở kết nối, thoát nếu lỗi), `CheckDatabaseConnection` (~`Configuration.cs:1784`), `Configuration.cs:545` (`fn_create_all_event_partitions`), `Repositories` (`Configuration.cs:67`).

### Bước 4 — Gộp `STM.Data` vào thư mục
- `Entities.cs` (bản ghi theo bảng) → `FaceRecognition\Data\`; các repository mỏng (`Logs`, `Employees`, `Points`, `Vehicles`) → `Data\Repositories.cs` dùng `Pg\Crud`.
- `RbacRepository` + record user/role → `FaceRecognition\Rbac`; đổi sang `Db`. Server sẽ copy đúng thư mục này.
- Xóa project `STM.Data` khỏi sln.

### Bước 5 — Tests
- Đổi `Tests\STM.Data.Tests` thành `Tests\Db.Tests`: `Compile Include` các thư mục `Pg`, `Rbac`, `Data` thay vì ProjectReference; cập nhật `DbFixture` và các test (`RbacTests`, `RepositoryTests`, `EventTests`, `SchemaTests`, `MappingTests`, `SourceSqlTests`).
- `SourceSqlTests` (đối chiếu tên bảng/cột trong mọi câu SQL của code với schema) giữ nguyên tác dụng, cập nhật đường dẫn nếu cần: đây là lưới an toàn chính cho việc đổi 43 chỗ gọi.
- `Tests\chay_test.ps1` cập nhật tên project.

### Bước 6 — Dọn dẹp
1. Xóa `Databases.PostgreSql\`, `STM.Data\`, và (nếu đồng ý) `DatabaseConfig\` cùng tham chiếu trong `STM_ANNINH_DEV.sln`; grep không còn `Databases.PostgreSql`, `IPgConnection`, `STM.Data`, `DatabaseConfig`.
2. Cập nhật `KE_HOACH_CHUYEN_DB.md` (mục 6 Tiến độ) và `DB_CAU_TRUC_POSTGRESQL.md` (mục tham chiếu `Databases.PostgreSql`, `STM.Data`).
3. Thêm `Pg\README.md` ngắn: cách dùng, quy ước, cách copy sang app khác.

### Bước 7 — Kiểm tra
- Tự động (làm được trên máy này): biên dịch `Pg` + `Rbac` + `Data` bằng `dotnet`, chạy toàn bộ test trên PG tạm, `SourceSqlTests` = 0 lỗi, grep tên API cũ = 0.
- **Build app `FaceRecognition` cần Visual Studio** (máy này không có MSBuild .NET Framework): bạn build, tôi hỗ trợ sửa lỗi biên dịch.
- Chạy thử thật: đăng nhập; quản lý người dùng/vai trò/quyền; nhân viên (thêm/sửa/xóa/import); xe; điểm giám sát; lịch mở cửa; ghi từng loại sự kiện (kiểm partition); báo cáo; tải/lưu camera (`CameraRepository`); REST/AI server; thử ngắt PG giữa chừng rồi bật lại (app không sập, tự phục hồi nhờ pool).

## 4. Rủi ro
- **Đổi hành vi lỗi** (từ trả `false/null` sang ném exception) là rủi ro lớn nhất ở app 3000+ dòng `Configuration`; giảm bằng hàm `Try*` ở luồng giao diện, rà `catch`, và test.
- **Npgsql cũ hơn bản 8** có thể thiếu tính năng/đúng với kiểu dữ liệu đang dùng (ví dụ `bytea`, `timestamp`, `jsonb`): spike ở Bước 0 và test kiểu dữ liệu ở Bước 1.
- **Không build được app tại chỗ**: sai sót biên dịch chỉ lộ khi bạn build; giữ commit nhỏ theo từng bước để dễ dò.
- Sửa nhiều chỗ trong `Configuration.cs` rất lớn: làm theo từng nhóm hàm và chạy `SourceSqlTests` sau mỗi nhóm.

## 5. Đã chốt (2026-11-18)
1. **Bản Npgsql:** chọn sau spike ở Bước 0.
2. **Chia sẻ `Pg/`:** **copy file** vào từng app (không Add as Link); đầu `Db.cs` ghi số phiên bản để biết app nào lệch.
3. **Giữ `Pg\Crud`** (CRUD tổng quát theo attribute).
4. **Xóa `DatabaseConfig`:** đồng ý.
5. **`Tests`:** giữ trong lúc làm gọn để kiểm; **kiểm xong thì xóa** (`Tests\` và tham chiếu trong sln). Vì vậy Bước 6 thêm việc xóa `Tests\`, và `Tests` chỉ cần chạy được đến hết Bước 7, không cần chỉnh cho đẹp.

## 6. Ước lượng
| Bước | Công |
|---|---|
| 0 chuẩn bị + spike Npgsql | 0,5 ngày |
| 1 viết `Pg` + `Crud` + test | 1 ngày |
| 2 nối csproj/app.config | 0,25 ngày |
| 3 đổi code gọi + `Try*` + rà `catch` | 1-1,5 ngày |
| 4 gộp `STM.Data` + `Rbac` | 0,5 ngày |
| 5 chỉnh Tests | 0,5 ngày |
| 6-7 dọn dẹp + kiểm tra (không tính chạy thử trên máy bạn) | 0,5-1 ngày |
| **Tổng** | **~4-5 ngày** |

Sau khi xong, Giai đoạn 1 của kế hoạch Server rút thành: copy thư mục `Pg` và `Rbac` từ Avigilon sang project Server, thêm NuGet đúng bản đã chốt.

## 7. Cập nhật cấu trúc (2026-11-18, sau khi làm xong)
- Không có `Shared`. Mỗi project độc lập, project nào cần thì tự copy.
- `FaceRecognition\Pg\` = thư viện kết nối (Db, PgOptions, PgSetup, `Crud\`). `FaceRecognition\Repository\` = mọi repository: `Entities.cs` + `Repositories.cs` (5 bảng dùng CRUD tổng quát), `RbacRepository.cs`, `CameraRepository.cs`, `RepoMap.cs`. Không còn thư mục `Data` và `Rbac`; mọi file đều dùng namespace `STM_AnNinh`.
- Project khác (Server...) muốn dùng RBAC thì copy `Pg\` + `Repository\RbacRepository.cs` vào thư mục repository của project đó và đổi namespace.

## 8. Gom toàn bộ SQL vào Repository (2026-11-18)
Quy tắc: **form, `Configuration`, `ucCamera`, `MainForm`, `RESTServer` không viết SQL**; mọi truy cập CSDL đi qua `Configuration.Repo.<Nhóm>` (thư mục `Repository\`). `Configuration` chỉ còn quản lý kết nối (`db`, `Ping`, `db_Error`) và hàm `Try(...)` bắt lỗi cho luồng giao diện. Các hàm `ExecuteCommand/GetTable/GetValue` và `P(...)` đã xóa.

| Nhóm | Repository | Việc |
|---|---|---|
| Nhân viên, xe, điểm giám sát, lịch mở cửa, nhật ký | `Repo.Employees/Vehicles/Points/Schedules/Logs` (`Repositories.cs`, CRUD tổng quát `Pg\Crud`) | thêm `GetAllTable`, `Search/Count` theo `EmployeeFilter` (nhân viên) hoặc biển số/chủ xe (xe), `GetFaceInfoForSync`, `GetTableById`, `DeactivateAll`, `RenameValue`, `SetFaceInfo` |
| Cấu hình, đơn vị sử dụng | `Repo.Options`, `Repo.Company` (`ConfigRepository.cs`) | đọc 1 dòng, `Update(cột→giá trị)` (tên cột kiểm tra chặt), `Touch`, `GetUpdateTimes/GetUpdatedAt` |
| Sự kiện (6 loại + bảng tạm) | `Repo.Events` (`EventRepository.cs`) | `Insert/Update(bảng, cột→giá trị)`, `GetTableById`, `SetReview`, `SetUid`, `CleanTempBefore`, `CreatePartitions`, truy vấn khuôn mặt (`GetFaceGroup`, `GetLatestFaceWithDetail`, `GetFacesInSameFrame`); tên bảng phải khớp `tbl_(temp_)?*_events` |
| Người dùng/vai trò/quyền | `Repo.Rbac` | như cũ |
| Camera, thiết bị IO | `CameraRepository` | như cũ |
| Lệnh SQL do máy trạm gửi qua REST | `Repo.Raw` (`RawSqlRepository`) | cổng SQL thô, chỉ dùng cho `RESTServer`; code ứng dụng không được viết SQL mới qua đây |

Ghi chú:
- `frmThongTinSinhVien.cs` (form sinh viên cũ, truy vấn view `vwStudent` không có trong DB) không nằm trong `STM_AnNinh.csproj` nên không biên dịch; giữ nguyên, nên xóa khi dọn code cũ.
- Hành vi lỗi: các chỗ gọi repository ở luồng giao diện dùng `Configuration.Try(...)` để trả false/null như trước; `LoadOptions`/`LoadCompanyInfo` nay hiện thông báo khi đọc lỗi (trước đây im lặng).
- Kiểm tra: toàn bộ ứng dụng được biên dịch thử bằng một project tạm (SDK, net48, mọi file `.cs` trong `STM_AnNinh.csproj`) — không còn lỗi trừ 2 lỗi do máy này thiếu Excel Interop (`frmImportDataDSNhanVien`, `frmImportDataDSXe`). Test thêm: `ConfigAndEventRepositoryTests.cs`.
