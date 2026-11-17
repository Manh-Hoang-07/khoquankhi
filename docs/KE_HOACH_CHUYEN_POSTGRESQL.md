# Chuyển CSDL SQL Server → PostgreSQL: kế hoạch và tiến độ

- **Project thực hiện:** `STMAnNinh\STM_AnNinh_Chay_KM_Avigilon` (solution `STM_ANNINH_DEV.sln`). Các project khác của `kho_qk` làm sau (mục 8).
- **Cập nhật:** 16/11/2026, nhánh git `postgresql-migration`.
- **Cập nhật 16/11/2026 (tên bảng/cột giữ đúng hoa/thường):** script schema đã sinh lại với tên trong ngoặc kép (`tblEvent`, `EventDateTime`...), thư viện tự đặt ngoặc kép cho câu SQL trong code. Đã chạy lại trên PostgreSQL thật: script 01–04 chạy sạch, 21 phép thử câu SQL kiểu app (insert/update/delete/`RETURNING`/bảng tạm/tham số từ điển/`ILIKE`/tiếng Việt) đều đạt, tên cột trả về đúng hoa/thường; quét 90 đoạn SQL trong code không còn tên bảng/cột nào bị bỏ sót.
- **Trạng thái:** code đã chuyển xong và biên dịch được. Trước khi gỡ bộ test (theo yêu cầu), đã chạy 16/16 test trên PostgreSQL 18 thật (script schema, partition, bẫy DEFAULT, tham số, 24 luồng ghi cùng lúc đều đạt); danh sách cột của 5 câu INSERT event + 4 câu INSERT bảng tạm đã đối chiếu với bảng thật. **Chưa chạy chính ứng dụng** với PostgreSQL. Xem mục 5 để biết việc còn lại.

---

## 1. Quyết định đã chốt

| # | Quyết định |
|---|---|
| 1 | **Chỉ viết lại SQL**, giữ nguyên logic ứng dụng, **giữ tên bảng/cột đúng chữ hoa/chữ thường như SQL Server** (`tblEvent`, `tblUser`, `EventDateTime`, `indexCamera`...). Trong PostgreSQL các tên này được tạo **trong ngoặc kép** (`"tblEvent"`, `"EventDateTime"`) nên phân biệt hoa/thường và hiển thị đúng trong pgAdmin. Không thêm tầng service/repository. |
| 1b | **Câu SQL trong code C# không cần viết ngoặc kép.** `PgConnection` tự đặt ngoặc kép đúng tên cho mọi bảng/cột (class `IdentifierQuoter`): lúc mở kết nối nó đọc danh sách bảng/cột thật từ `information_schema`, rồi duyệt câu SQL, từ nào trùng tên (không phân biệt hoa/thường, vì SQL Server không phân biệt và code cũ viết lẫn lộn `ID`/`id`/`tblevent`) thì thay bằng tên đúng trong ngoặc kép. Bỏ qua chuỗi `'...'`, tên đã có ngoặc kép, tham số `@ten`, kiểu sau `::`, chú thích, và tên đứng trước `(` (lời gọi hàm). Câu SQL đã gửi đi xem ở `LastSql`. Muốn chạy câu SQL của code trong pgAdmin thì copy từ `LastSql` (hoặc log lỗi), không copy nguyên văn từ code. Tên bảng/cột **mới** thêm vào DB phải gọi `RefreshIdentifiers()` (hoặc `Open()`) thì app mới biết. |
| 2 | **Cắt hẳn sang PostgreSQL**, không chạy song song hai CSDL (không còn `databaseType` để chọn). Quay lui = chạy lại bản build cũ với SQL Server. |
| 3 | **Tham số hóa toàn bộ câu SQL** (Dapper + Npgsql), không ghép giá trị vào chuỗi SQL. Chỉ tên bảng/cột lấy từ danh sách cố định (`EventTables`) mới được ghép. Việc này cũng loại bỏ vấn đề ngày giờ theo vùng (mục 3.7 cũ): `DateTime` truyền thẳng làm tham số, không còn `ToString("yyyy-MM-dd ...")`. |
| 4 | **Mỗi loại event một bảng cha, chia partition theo tháng** theo `EventDateTime`: `tblEvent`, `tblEventDamDong`, `tblEventVungCam`, `tblEventDanhNhau`, `tblEventKhoiChay`, `tblEventNga`. Partition con tên `<bảng cha>_yyyy_MM`, có partition `DEFAULT`. Khóa chính `(ID, EventDateTime)`; `ID` dùng chung một sequence cho cả bảng cha. 5 bảng tạm theo ngày (`tblEventTemp*`) giữ là bảng thường. |
| 5 | **Mọi truy vấn event theo `ID` phải kèm khoảng thời gian của tháng** (`EventDateTime >= @thangTu AND < @thangDen`) để PostgreSQL chỉ quét đúng partition. |
| 6 | **Kết nối an toàn đa luồng:** `PgConnection` lấy `NpgsqlConnection` từ pool cho từng lời gọi rồi trả lại (PostgreSQL không có MARS, `ucCamera` có nhiều luồng ghi). |
| 7 | Dùng lại `IConnection` của `SilverSea.DatabasesX64.dll` để các chỗ gọi cũ giữ nguyên chữ ký; thêm interface `IPgConnection` có overload nhận tham số. |

---

## 2. Hiện trạng CSDL nguồn (đọc từ SQL Server cục bộ `DBSTMANNINH_KhoQuanKhi`)

- Collation `SQL_Latin1_General_CP1_CI_AS` (không phân biệt hoa/thường). PostgreSQL có phân biệt → tìm kiếm dùng `ILIKE`.
- Bảng cố định chỉ có index khóa chính, không có khóa ngoại, view, stored procedure.
- Có 3 trigger, **đều ở bảng của project khác** (`tblCanhBaoTu`, `tblCanhBaoMayTinh`, `tblRecGhiHinh`), không thuộc Avigilon.
- Có bảng không được Avigilon dùng (không chuyển): `tblCommandString`, `tblDiemGiamSat`, `tblRecGhiHinh`, `tblXoaFile`, `tblEventLogVideo*`, `tblEventChupAnhTemp*`, `tblCanhBaoMayTinh`, `tblCanhBaoTu`, `tblMayTinhGiamSat`, `tblTuKyThuat`.
- Dữ liệu rất ít: bảng event đều 0 dòng; `tblOption` 1, `tblCompanyInfo` 1, `tblUser` 3, `tblNhomUser` 1, `tblDiemGS` 17, `tblLichMoCua` 2, `tblLog` 3. Vì vậy phần di chuyển dữ liệu nhỏ và việc "đánh số lại ID event" (cách A/B cũ) không còn là vấn đề.

---

## 3. Đã làm

### 3.1 Mã mới
| Thành phần | Nội dung |
|---|---|
| `STM.Databases.PostgreSql\PgConnection.cs` | Thay `SqlServerConnection`: Npgsql + Dapper, pool theo từng lời gọi, `GetTable/GetValue/ExecuteCommand` (cả bản có tham số, tham số dạng đối tượng ẩn danh hoặc `Dictionary`), `ExecuteCommand(sql, param, blobName, byte[])`, `InsertAndGetId` (`INSERT ... RETURNING ID`, thay `SCOPE_IDENTITY`), `IsTableExist/IsColumnExist/GetServerDateTime/BulkCopy`. Lỗi: trả `null`/`false`/`-1` và bắn `DatabaseConnectionErrorEvent` như bản cũ. Chuẩn hóa `DateTime.Kind` (Npgsql 6+). |
| `STM.Databases.PostgreSql\IPgConnection.cs` | Interface mở rộng `IConnection` (thêm `LastError`, `LastSql`, `RefreshIdentifiers()`). |
| `STM.Databases.PostgreSql\IdentifierQuoter.cs` | Tự đặt ngoặc kép đúng chữ hoa/thường cho tên bảng/cột (quyết định 1b). Nhớ kết quả theo từng câu SQL nên không tốn thêm khi câu lặp lại. |
| `STM.Databases.PostgreSql\EventTables.cs` | Tên 6 bảng event cha, 5 bảng tạm, hàm `KhoangThang(ngày)`. |

### 3.2 Script PostgreSQL (`docs\db\pg\`)
Mọi tên bảng/cột trong script đều đặt trong ngoặc kép để giữ đúng hoa/thường. `00_database.sql` (role, database, ICU tiếng Việt: để sẵn dạng chú thích), `01_tables.sql` (10 bảng cố định + 5 bảng tạm), `02_event_tables.sql` (6 bảng cha partition + partition DEFAULT), `03_event_partitions.sql` (hàm `tao_partition_event`, `tao_partition_event_tat_ca(n)`, `dem_dong_partition_default()`; xử lý bẫy DEFAULT chứa dòng của tháng sắp tạo), `04_event_indexes.sql`. Schema sinh trực tiếp từ CSDL SQL Server thật nên kiểu cột khớp (`bit`→`boolean`, `nvarchar`→`varchar/text`, `image`→`bytea`, `datetime`→`timestamp(3)`, identity → `GENERATED BY DEFAULT AS IDENTITY`).

### 3.3 Sửa ứng dụng `STM_AnNinh` (14 file + csproj)
- `Configuration.cs`: dùng `PgConnection`; thêm `ExecuteCommand/GetTable/GetValue` có tham số, `InsertGetId`, `GhiLog(mota)` (thay ~27 câu INSERT `tblLog` ghép chuỗi), `FloatToDouble`; viết lại SQL tham số hóa cho `tblOption`, `tblCompanyInfo`, `tblNhomUser`, `tblUser`, `tblNhanVien`, `tblDiemGS`, `tblVehicle`; `taoBangLuuDuLieu` gọi `tao_partition_event_tat_ca(12)` thay `TaoBangSQL`/`taobangsql_*.txt`; `CheckDatabaseConnection` khởi động service `postgresql*` thay `net start MSSQL$...`; xóa mã chết `DeleteEvent_IN_Oto/Xemay_Dibo`.
- `ucCamera.cs`: 5 chỗ ghi event (khuôn mặt, đám đông, vùng cấm, khởi chạy, ngã) dùng `INSERT ... RETURNING ID` vào bảng cha; bảng tạm ghi bằng `INSERT ... SELECT` theo `ID` + tháng; cập nhật cảm xúc/khẩu trang kèm khoảng thời gian.
- `MainForm.cs` (cập nhật `MaUID`), `ThongTinKhuonMatGiong/Khac`, `ThongTinChiTietCanhBao`, `frmHienAnhGomNhom`, `frmTTXuLyKhuonMat` (bỏ `TOP 1` → `LIMIT 1`), `frmDuLieuHeThong` (lịch mở cửa), `frmDanhSachNguoiCB`, `frmDanhSachXeCB` (tìm kiếm động tham số hóa, `LIKE` → `ILIKE`), `frmXoaNhomNguoiDung`, `frmThongTinSinhVien`.
- Cấu hình kết nối: **không đổi định dạng file XML**; cổng đặt trong `server` dạng `host:port` (mặc định 5432).

### 3.4 Điểm khác SQL Server đã xử lý trong code
| Vấn đề | Cách xử lý |
|---|---|
| `SCOPE_IDENTITY` | `INSERT ... RETURNING ID` (`InsertAndGetId`/`InsertGetId`) |
| `SELECT TOP 1` | `LIMIT 1` |
| `LIKE` không phân biệt hoa/thường | `ILIKE` |
| `bit` ghép chuỗi `'True'`/`'0'` | tham số `bool`; điều kiện `= false/true` |
| `DiemDoiChieu` (cột int) nhận số thực | ép `(int)` để giữ cách cắt phần thập phân của SQL Server |
| `float` → `double` | `FloatToDouble` giữ giá trị thập phân hiển thị |
| `count(*)` trả `long` (SQL Server trả `int`) | chỗ dùng hiện chuyển bằng `Convert.ToInt32(ob.ToString())` nên không lỗi |
| Tên bảng/cột phân biệt hoa/thường khi có ngoặc kép | `IdentifierQuoter` (quyết định 1b); tên cột trong `DataTable` trả về đúng hoa/thường như SQL Server (`ID`, `EventDateTime`), nên các chỗ serialize JSON giữ nguyên tên trường |
| Ngày giờ ghép chuỗi theo vùng | tham số `DateTime` |
| Dấu cách cuối chuỗi, hoa/thường khi so sánh `=` | **chưa xử lý riêng**; dữ liệu đăng nhập được nạp vào bộ nhớ rồi so sánh ở C# nên ít ảnh hưởng |

### 3.5 Kết quả kiểm tra đã làm
- Build `STM_AnNinh` (x64, Release) bằng MSBuild: máy này thiếu 2 thư viện **không liên quan thay đổi** (`CrystalDecisions`, `Microsoft.Web.Administration`) nên build đầy đủ báo đúng 2 lỗi đó, giống hệt trước khi sửa. Để lộ lỗi bị che, đã tạm vô hiệu hai dòng `using` đó: **0 lỗi** (đã hoàn lại hai dòng).
- DLL cần chạy (`Npgsql`, `Dapper`, ...) được copy vào thư mục output.
- Chạy thử chương trình nạp `PgConnection` với đúng file cấu hình của app: Npgsql nạp được trên .NET Framework 4.8.
- Rà lại toàn bộ project: không còn câu SQL ghép giá trị vào chuỗi (chỉ còn ghép tên bảng cố định và điều kiện tìm kiếm dạng `@tham_số`).

---

## 5. Việc còn lại

| # | Việc | Ghi chú |
|---|---|---|
| 1 | ~~Chạy kiểm thử tích hợp~~ **Đã chạy, 16/16 đạt** (script schema 00–04 chạy đúng; partition, bẫy DEFAULT, tham số, 24 luồng ghi cùng lúc đều đạt). Còn lại: chạy chính ứng dụng với PostgreSQL và kiểm thử thủ công (mục 6). | |
| 2 | Tạo database + role thật, chạy `00..04` | Bỏ chú thích và đổi mật khẩu trong `00_database.sql`. |
| 3 | **Dữ liệu mặc định/di chuyển** | Cần `tblOption` (ID=0), `tblCompanyInfo` (ID=0), `tblNhomUser`, `tblUser` (tài khoản quản trị), `tblDiemGS`, `tblLichMoCua`. Chưa có script nhập; dữ liệu ít nên viết công cụ nhỏ đọc SQL Server rồi `BulkCopy`/`INSERT` (lưu ý đặt lại identity bằng `setval` cho `tblNhanVien`, `tblDiemGS`, `tblLichMoCua`, `tblLog`, `tblVehicle`). |
| 4 | **`DatabaseConfig`** (công cụ cấu hình, backup/restore) | Vẫn dùng SMO của SQL Server, chưa chuyển. Tạm thời có thể sửa file `configFile\database.config` (user/password mã hóa bằng `CryptorEngine`). |
| 5 | **`RESTServer.cs` (hai chỗ, dòng ~568 và ~950)** | Nhận câu SQL đã mã hóa từ máy gửi khác rồi thực thi nguyên văn (có `Replace("tblEvent", tenBangTrungTam)`). Câu SQL do máy gửi tạo vẫn là T-SQL và tên bảng tháng cũ; phải sửa phía gửi (project khác) hoặc bỏ tính năng. **Chưa đụng vào.** |
| 6 | Hiệu năng: `EXPLAIN (ANALYZE, BUFFERS)` các truy vấn event trên dữ liệu cỡ thật; chỉnh index ở `04_event_indexes.sql` | Index hiện chỉ là khởi điểm. |
| 7 | Backup/giám sát PostgreSQL, chính sách giữ partition (`DETACH`/`DROP`) | Chưa có. |
| 8 | ~~Thêm hai project mới vào `STM_ANNINH_DEV.sln`~~ **Đã làm** (cần để Visual Studio tự restore/build; thiếu thì báo "Metadata file ...bin\Debug\net48\STM.Databases.PostgreSql.dll could not be found"). Đã bỏ tham chiếu `System.Diagnostics.DiagnosticSource 5.0.0` (Npgsql cần 8.0.0), bật `AutoGenerateBindingRedirects` và thêm redirect `System.Text.Json` vào `App.config`. Đã chạy thử chương trình nạp `PgConnection` với đúng `CMS-AIS_ANPR.exe.config`: Npgsql nạp được và báo lỗi kết nối đúng. Gói cài đặt cần copy cả thư mục output (có `Npgsql.dll`, `Dapper.dll`, `System.Text.Json.dll`, ...). | |
| 9 | Kiểm thử chức năng thủ công (danh sách ở mục 6) | |

---

## 6. Danh sách kiểm thử thủ công (sau khi có PostgreSQL chạy)
Đăng nhập; thêm/sửa/xóa nhóm người dùng và người dùng (kể cả xóa nhóm chuyển tài khoản); đổi mật khẩu; thêm/sửa/xóa nhân viên (cả ảnh khuôn mặt và đồng bộ Elasticsearch); tìm kiếm nhân viên theo từng ô (hoa/thường, tiếng Việt có dấu); thêm/sửa/xóa điểm giám sát (ảnh bản đồ), biển số (xe), lịch mở cửa; lưu/đọc `tblOption` và `tblCompanyInfo` (logo); nhận sự kiện từ camera cho cả 5 loại và kiểm tra bản ghi + bảng tạm; mở chi tiết cảnh báo và xác nhận xử lý (cập nhật `TrangThaiKiemDuyet`); gom nhóm khuôn mặt (cập nhật `MaUID`); qua tháng/chạy `taoBangLuuDuLieu`; ngắt rồi mở lại service PostgreSQL khi app đang chạy.

---

## 7. Rủi ro còn lại
| Rủi ro | Mức | Ghi chú |
|---|---|---|
| Script và mã chưa chạy trên PostgreSQL thật | **Cao** | Làm mục 5.1 trước khi làm việc khác. |
| `RESTServer` nhận T-SQL từ máy khác | Trung bình | Mục 5.5. |
| Nhiều luồng ghi event cùng lúc | Thấp | Kiến trúc pool theo lời gọi; đã thử 24 luồng × 40 lần ghi không lỗi, ID không trùng. |
| `count(*)`/`sum` trả `long`/`decimal` ở chỗ code khác | Thấp | Các chỗ hiện có đã dùng `Convert`/`ToString`. |
| Hiệu năng truy vấn event | Chưa đo | Mục 5.6. |
| Các project khác cùng dùng CSDL (QuetAnNinh, KhaiThac, WebAnNinh) | Cao nếu cùng chạy | Chúng đọc/ghi bảng tháng kiểu cũ trên SQL Server; phải chuyển cùng hoặc dùng CSDL riêng. |

---

## 8. Mở rộng sang các project khác
Dùng lại `STM.Databases.PostgreSql` và quy ước ở mục 1. Thứ tự đề xuất: `STM_CanhBao_*` (có trigger cần viết lại bằng PL/pgSQL) cùng `STM_Monitor_MayTinh`, rồi `QuetAnNinh`, `STM_KhaiThac_AnNinh_BTLTĐ`, cuối cùng `WebAnNinh` (Node.js: đổi `mssql` sang `pg`, và phải cùng thời điểm với app ghi CSDL dùng chung).
