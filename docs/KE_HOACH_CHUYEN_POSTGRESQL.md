# Kế hoạch chuyển CSDL từ SQL Server sang PostgreSQL

- **Phạm vi chung:** toàn bộ các project trong `kho_qk`.
- **Giai đoạn 1 (tài liệu này làm chi tiết):** `STMAnNinh\STM_AnNinh_Chay_KM_Avigilon` (solution `STM_ANNINH_DEV.sln`).
- **Ngày lập:** 16/11/2026
- **Trạng thái:** kế hoạch, chưa sửa code nào. Đã review và bổ sung ngày 16/11/2026 (kiến trúc connection đa luồng, kiểu trả về runtime, repository giới hạn, xử lý partition DEFAULT, bảng tạm, quay lui vs đánh số lại ID, vận hành sau chuyển đổi).

> Các số liệu bên dưới lấy từ việc đọc mã nguồn (grep/đối chiếu), **chưa chạy thử với CSDL thật**.
> Mục nào cần xác nhận với CSDL SQL Server đang chạy được đánh dấu **[CẦN XÁC NHẬN]**.

---

## 0. Mục tiêu và tiêu chí thành công

**Lý do chuyển:** **[CẦN XÁC NHẬN với chủ dự án]** (ví dụ: chi phí giấy phép, giới hạn dung lượng bản SQL Server Express, hiệu năng bảng event, chuẩn hạ tầng). Cần ghi rõ ở đây vì nó quyết định thước đo "đạt" và điều kiện quay lui.

**Tiêu chí thành công (đề xuất, chốt cùng chủ dự án):**
1. Mọi chức năng ở mục 6 chạy đúng, số liệu khớp bản SQL Server.
2. Ghi event liên tục theo số camera thật không chậm hơn bản SQL Server đáng kể, không có lỗi "command already in progress" (xem mục 2.6).
3. Truy vấn event theo ID, theo khoảng ngày, mới nhất theo camera đều có partition pruning và dùng index.
4. Có quy trình backup/restore và giám sát PostgreSQL vận hành được (Giai đoạn 9).
5. Quay lui được trong thời gian đã thống nhất (mục 10, câu 7).

---

## 1. Tóm tắt hiện trạng của STM_AnNinh_Chay_KM_Avigilon

### 1.1 Cấu trúc project
| Thành phần | Vai trò | Dính SQL Server |
|---|---|---|
| `FaceRecognition\STM_AnNinh.csproj` | Ứng dụng chính (nhận dạng khuôn mặt, cảnh báo, Elasticsearch, MQTT...). Khoảng 106 file `.cs` ngoài designer | Có |
| `DatabaseConfig\DatabaseConfigServer.csproj` | Công cụ cấu hình kết nối CSDL, backup/restore, chạy query, tạo login | Có (SMO của SQL Server) |
| `References\Release_X64\SilverSea.DatabasesX64.dll` | DLL **đóng nguồn** bao các lệnh truy cập CSDL (v3.0.1.1, ~16 KB) | Có (bên trong dùng `System.Data.SqlClient`) |

### 1.2 Điểm quan trọng nhất: đã có lớp trừu tượng `IConnection`
Toàn bộ code của ứng dụng gọi CSDL qua `SilverSea.Databases.IConnection`, không gọi `SqlConnection` trực tiếp.
Biến dùng chung: `Configuration.databaseConnection` (`FaceRecognition\Configuration.cs:65`), khởi tạo ở dòng 300 bằng `new SqlServerConnection()`.

Các phương thức mà ứng dụng dùng (giao diện của `IConnection`):

`Open`, `Close`, `State`, `GetTable`, `GetDataSet`, `GetValue`, `ExecuteCommand` (4 overload, trong đó 3 overload có tham số `byte[]` cho ảnh/blob), `GetNumberOfRecords` (2 overload), `GetServerDateTime`, `BulkCopy` (2 overload), `IsTableExist`, `IsColumnExist`, các thuộc tính `ServerName/DatabaseName/Authentication/UserName/Password/EnableMARS`, và sự kiện `DatabaseConnectionErrorEvent`.

**Hệ quả:** có thể viết một lớp `PostgreSqlConnection : IConnection` bằng Npgsql, rồi thay `new SqlServerConnection()` bằng nó. Không phải sửa từng chỗ gọi `ExecuteCommand/GetTable`. Phần phải sửa chủ yếu là **nội dung các câu SQL** (cú pháp T-SQL) và **file mẫu tạo bảng**.

Phần chỉ có ở `SqlServerConnection` mà **không** nằm trong `IConnection` (`GetReader` trả `SqlDataReader`, `GetSqlDataReaderBySP`, `ExecuteStoredProcedure`, `ExecuteCommand(..., SqlDbType[])`): trong project Avigilon grep không thấy chỗ nào dùng (0 kết quả cho `SqlDbType`, `SqlParameter`, `GetReader`, `BulkCopy`, `sp_`, `exec`). **[CẦN XÁC NHẬN lại bằng build]**.

### 1.3 Các tệp mã nguồn có gọi CSDL (17 file)
`Configuration.cs` (nhiều nhất, ~66 điểm gọi), `Program.cs`, `FormGiaoDien\MainForm.cs`, `ObjectControl\ucCamera.cs`, `RestClass\RESTServer.cs`, `FormDuLieu\{frmDuLieuHeThong, frmHienAnhGomNhom, frmTTXuLyKhuonMat, ThongTinChiTietCanhBao, ThongTinKhuonMatGiong, ThongTinKhuonMatKhac}.cs`, `FormDuLieuNhanVien\{frmChonAnhKhuonMat, frmDanhSachNguoiCB, frmThemAnhKhuonMat}.cs`, `FormDuLieuXe\frmDanhSachXeCB.cs`, `FormHeThong\frmXoaNhomNguoiDung.cs`, `frmThongTinSinhVien.cs`.

### 1.4 Các bảng đang dùng (theo tên trong code)
- **Bảng cố định:** `tblOption`, `tblCompanyInfo`, `tblUser`, `tblNhomUser`, `tblNhanVien`, `tbldoituong`, `tblVehicle`, `tblLichMoCua`, `tblDiemGS`, `tblLog`.
- **Bảng sự kiện theo tháng hiện tại (sinh tự động, tạo trước 12 tháng):**
  `tblEvent_yyyy_MM`, `tblEventDamDong_yyyy_MM`, `tblEventVungCam_yyyy_MM`, `tblEventDanhNhau_yyyy_MM`, `tblEventKhoiChay_yyyy_MM`, `tblEventNga_yyyy_MM` (dạng cũ `tblEventRL_`, `tblEventBS_`, `tblEventVuKhi_` chỉ còn trong chú thích).
  **Yêu cầu mới (xem mục 3A): trên PostgreSQL mỗi loại event chỉ còn 1 bảng cha chuẩn: `tblEvent`, `tblEventDamDong`, `tblEventVungCam`, `tblEventDanhNhau`, `tblEventKhoiChay`, `tblEventNga`; chia partition theo tháng, có index.**
- `tbleventbs_yyyy_MM` là **index Elasticsearch**, không phải bảng SQL; `tblEvent_Oto`, `tblEvent_Xemay_DiBo` là mã bãi xe cũ không còn được gọi (mục 3A).
- **Bảng tạm theo ngày:** `tblEventTempDamDong`, `tblEventTempVungCam`, `tblEventTempKhoiChay`, `tblEventTempDanhNhau`, `tblEventTempNga` (xóa dữ liệu trước 0h mỗi ngày).
- Bảng `tblTenBang`: có 18 chỗ tham chiếu trong code nhưng đó là biến C# chứa tên bảng tháng, **không** phải bảng thật.

### 1.5 Mức độ dùng cú pháp riêng của SQL Server (ước lượng từ grep)
| Mẫu | Mức độ trong project | Ghi chú |
|---|---|---|
| `;SELECT SCOPE_IDENTITY()` để lấy ID vừa chèn | 9 chỗ / 3 file (`Configuration.cs`, `frmDuLieuHeThong.cs`, `ucCamera.cs`) | Cần cơ chế tương đương |
| `SELECT TOP n` | 2 chỗ (`frmTTXuLyKhuonMat.cs`, `ThongTinChiTietCanhBao.cs`) | → `LIMIT n` |
| `GETDATE()` | 1 chỗ trong chú thích | Ít, nhưng `GetServerDateTime()` phải có bản PG |
| Chuỗi `N'...'` (unicode) | ~234 dòng / 14 file | PostgreSQL chấp nhận cú pháp `N'...'`; cần kiểm tra thực tế |
| Ghép chuỗi tạo SQL (`"... " + biến + " ..."`) | ~935 dòng / 46 file (phạm vi 46 file là toàn `kho_qk` hay chỉ Avigilon? **[CẦN XÁC NHẬN]**, vì mục 1.3 chỉ liệt kê 17 file) | Không phải lỗi chuyển đổi nhưng là rủi ro (xem mục 7) |
| `CONVERT/CAST`, `DATEADD/DATEDIFF`, `ISNULL`, `OFFSET/ROW_NUMBER`, `CREATE/ALTER TABLE` trong code | Không thấy trong `.cs` của Avigilon | `CREATE TABLE` nằm trong file mẫu `.txt` (mục 1.6) |
| Stored procedure / SqlParameter / SqlBulkCopy | Không thấy | |
| `net start MSSQL$...` | `Configuration.cs:4507-4511` (`CheckDatabaseConnection`) | Phải đổi sang tên service PostgreSQL |

> Lưu ý: kết quả đếm `len(`/`substring(` (63 dòng) phần lớn là hàm C# (`Substring`), không phải T-SQL. Khi sửa phải đọc từng chỗ.

### 1.6 Schema CSDL
- **Trong repo không có script tạo các bảng cố định** (`tblOption`, `tblNhanVien`...). Chỉ có:
  - Sáu file mẫu T-SQL tạo bảng sự kiện theo tháng: `FaceRecognition\bin\x64\Release\taobangsql_{KM,DamDong,VungCam,DanhNhau,KhoiChay,Nga}.txt`.
  - Một script phụ `update\create table tblGetMonetSetting.sql` (của dự án bãi xe cũ, `USE [PARKINGDB_XeMay_Full_Trigger]`, có thể không còn dùng) **[CẦN XÁC NHẬN]**.
  - Bốn file `STMAnNinh\tbl*.sql` (CanhBaoMayTinh, CanhBaoTu, MayTinhGiamSat, TuKiThuat): thuộc nhóm project CanhBao/Monitor (giai đoạn sau), CSDL `DBSTMANNINH`.
- Vì vậy **bước đầu tiên là xuất schema thực tế từ SQL Server đang chạy** (xem Giai đoạn 0).

### 1.7 Cấu hình kết nối
File XML (đường dẫn `Configuration.databaseConfigFile`), đọc ở `Configuration.LoadAppSettingFile/LoadDatabaseConfigFile` (khoảng `Configuration.cs:4325-4400`). Có các node: `databaseType` (hiện đã được đọc, rất có thể dùng để phân biệt loại CSDL **[CẦN XÁC NHẬN]**), `Server(server)`, `Database(database)`, `Authentication`, `UserName`, `Password` (mã hóa), `EnableMARS`. Chưa có `port`.

---

## 2. Quyết định thiết kế

1. **Viết một thư viện chung** `STM.Databases.PostgreSql` (project mới, .NET Framework 4.8, x64) chứa `PostgreSqlConnection : IConnection` dùng **Npgsql**. Các project khác (QuetAnNinh, KhaiThac, CanhBao, Monitor) sẽ dùng lại ở giai đoạn sau, vì nhóm này cũng dùng `SilverSea.Databases` (QuetAnNinh 28 file, KhaiThac 16, CanhBao 5+5, Monitor 2).
2. **Chạy song song hai loại CSDL trong thời gian chuyển đổi** nhờ node `databaseType` trong file cấu hình: một giá trị cho SQL Server (giữ `SqlServerConnection`), một giá trị cho PostgreSQL. Cho phép quay lui nhanh mà không phải build lại.
3. **Không viết lại ứng dụng sang ORM, không đổi logic.** Mỗi câu SQL được viết lại cho PostgreSQL và **tham số hóa ngay trong đợt này** (Dapper, xem 2.7) để không phải nâng cấp thêm lần nữa.
4. **Quy ước đặt tên PostgreSQL:** chuyển toàn bộ tên bảng/cột về chữ thường, không dùng dấu ngoặc kép (ví dụ `tblEvent_2026_11` được lưu là `tblevent_2026_11`, cột `eventdatetime`; trong code C# vẫn viết `tblEvent...`, `EventDateTime` như hiện nay). Code C# đọc `row["EventDateTime"]` vẫn chạy vì tra cột trong `DataTable`/`DataRow` không phân biệt hoa thường. Phải kiểm tra các chỗ so khớp tên cột bằng chuỗi hoặc dùng `Dictionary` để chắc chắn.
   **Chú ý thêm:** tên cột chữ thường còn ảnh hưởng mọi nơi **serialize `DataTable`/đối tượng ra ngoài** (JSON gửi qua `RESTServer`, document ghi lên Elasticsearch, dữ liệu `WebAnNinh` đọc bằng JavaScript phân biệt hoa/thường). Với các truy vấn có kết quả đi ra ngoài, dùng alias có ngoặc kép (`AS "EventDateTime"`) hoặc ánh xạ lại tên trường ở lớp trung gian. Rà các nơi này ở Giai đoạn 0 (bước 0.9).
5. **Phiên bản:** PostgreSQL 16 trở lên (bản Windows installer). **Gói Npgsql:** chọn bản có hỗ trợ `.NET Framework 4.8` (dòng 4.1.x/6.0.x theo kiểm tra thực tế khi cài, vì các bản 7 trở lên bỏ hỗ trợ .NET Framework) **[CẦN XÁC NHẬN khi cài NuGet]**. Lưu ý Npgsql 6 trở lên: ghi `DateTime` có `Kind = Utc` vào `timestamp` (không múi giờ) sẽ báo lỗi trừ khi bật `Npgsql.EnableLegacyTimestampBehavior`; chuẩn hóa `Kind` ở lớp kết nối hoặc bật công tắc này (xem 1.9).
6. **Connection phải an toàn đa luồng (không còn MARS).** `Configuration.databaseConnection` là một đối tượng dùng chung, trong khi `ucCamera` có nhiều luồng ghi cùng lúc. SQL Server chạy được nhờ MARS; `NpgsqlConnection` thì **không** thread-safe và không có MARS, hai luồng dùng chung một connection sẽ lỗi "A command is already in progress". Quyết định: `PostgreSqlConnection` **không giữ một connection mở cố định**, mà mỗi lời gọi (`GetTable`, `ExecuteCommand`...) lấy một `NpgsqlConnection` từ pool của Npgsql, chạy xong trả lại. `Open/Close/State` được hiện thực lại theo nghĩa "kiểm tra có kết nối được tới server không" và duy trì cờ trạng thái cho `DatabaseConnectionErrorEvent`. Cách thay thế (kém hơn): một connection duy nhất bọc `lock`, đơn giản nhưng nghẽn khi nhiều camera ghi. Phải kiểm thử tải đa luồng sớm (mục 6, Giai đoạn 1.10).
7. **Phạm vi: chỉ viết lại SQL, giữ nguyên logic code, tên bảng và tên cột. Không thêm tầng service, không làm repository cho các bảng cố định.**
   - Giữ nguyên tên bảng/cột (`tblUser`, `tblNhanVien`, `EventDateTime`...). PostgreSQL tự đổi thành chữ thường khi không dùng ngoặc kép, nên không phải đổi tên gì ở phía C#.
   - Các bảng cố định tiếp tục truy cập qua `Configuration.databaseConnection` như hiện nay; chỉ sửa nội dung câu SQL tại chỗ.
   - **Ngoại lệ duy nhất:** bảng event (6 loại) đổi cấu trúc (bảng tháng → bảng cha partition, mọi `WHERE ID` phải kèm điều kiện thời gian, `RETURNING id`). Gom phần này vào một lớp tĩnh nhỏ `EventTables` (tên bảng, đoạn điều kiện thời gian, tạo partition) để không còn chuỗi `"tblEvent_" + yyyy_MM` rải rác. Đây không phải repository đầy đủ, chỉ là hàm hỗ trợ.
   - Cùng với đó là `DbHelper` nhỏ: `InsertAndGetId`, định dạng ngày giờ chuẩn.
   - **Dùng Dapper cho truy vấn có tham số.** `PostgreSqlConnection` dùng Npgsql + Dapper bên trong, và có thêm các overload nhận tham số (ví dụ `GetTable(sql, new { id, from, to })`, `ExecuteCommand(sql, param)`) đặt trong một interface riêng của dự án (không sửa được `IConnection` vì nằm trong DLL đóng nguồn). Các hàm cũ nhận chuỗi SQL giữ nguyên chữ ký để 146 điểm gọi không phải đổi.
   - **Tham số hóa toàn bộ câu SQL trong đợt này** (không còn ghép giá trị vào chuỗi SQL): mỗi câu viết lại cho PostgreSQL thì dùng luôn `@tham_so` (khoảng 935 dòng ghép chuỗi, 17 file ở mục 1.3). Chỉ phần **tên bảng/cột động** (ví dụ tên bảng event) mới được ghép chuỗi, và phải lấy từ danh sách cố định trong `EventTables`, không nhận từ người dùng. Lợi ích: hết lỗi ngày giờ theo vùng (nên bỏ luôn việc chuẩn hóa `DateTime` thành chuỗi ở 3.7), hết lỗi ký tự `'`, hết SQL injection, `byte[]` truyền thẳng, và log được câu SQL kèm tham số khi debug.
   - Cách làm cho gọn: mỗi file/nhóm hàm sửa theo thứ tự "đổi cú pháp + tham số hóa + test" cùng lúc, không chia hai lượt.
   - Không dùng EF Core, không làm repository cho bảng cố định.

---

## 3. Bảng quy đổi T-SQL → PostgreSQL áp dụng cho project

### 3.1 Kiểu dữ liệu
| SQL Server | PostgreSQL | Ghi chú |
|---|---|---|
| `bigint IDENTITY(1,1)` | `bigint GENERATED BY DEFAULT AS IDENTITY` | Dùng `BY DEFAULT` vì code có chèn `ID` tường minh (`tblUser`, `tblNhomUser`) → **phải `setval` lại sequence sau khi nhập dữ liệu** |
| `int` | `integer` | |
| `datetime` | `timestamp` (không múi giờ) | Giữ nguyên ngữ nghĩa; không dùng `timestamptz` |
| `nvarchar(n)` | `varchar(n)` | PG lưu UTF-8 mặc định, không cần tiền tố N |
| `nvarchar(max)` | `text` | Cột `ChiTietJson`, `TraLoiFullAI`, `ListRecCanhBao` |
| `bit` | `boolean` | Xem mục 5.3 (đây là điểm dễ lỗi) |
| `float` | `double precision` | |
| `image`/`varbinary(max)` | `bytea` | Cột ảnh logo, khuôn mặt |
| `DEFAULT ((0))` | `DEFAULT 0` | |
| `[dbo].[tbl]` | `tbl` (schema `public`) | |
| `CONSTRAINT ... PRIMARY KEY CLUSTERED` | `PRIMARY KEY` | Index khác (nếu có) tạo lại thủ công |

### 3.2 Cú pháp câu lệnh
| SQL Server | PostgreSQL |
|---|---|
| `SELECT TOP 1 ...` | `SELECT ... LIMIT 1` |
| `INSERT ...;SELECT SCOPE_IDENTITY()` | `INSERT ... RETURNING id` hoặc `SELECT lastval()` trong cùng kết nối/phiên |
| `GETDATE()` | `now()` / `localtimestamp` |
| `N'chuỗi'` | `'chuỗi'` (PG cũng hiểu `N'...'`, vẫn nên bỏ dần) |
| `LEN(x)` / `x + y` (nối chuỗi) | `length(x)` / `x \|\| y` |
| So sánh chuỗi không phân biệt hoa thường (mặc định của SQL Server) | PG **có** phân biệt hoa thường → dùng `ILIKE`, `lower(...)` hoặc kiểu `citext` cho cột đăng nhập, tên, tìm kiếm |
| Sắp xếp tiếng Việt | Tạo CSDL với collation ICU, ví dụ `vi-x-icu` |
| Hàm của SQL Server `ISNULL`, `DATEADD`, `CONVERT` | `coalesce`, `+ interval`, `::cast` (hiện không thấy trong `.cs` của Avigilon) |
| So sánh `=` bỏ qua dấu cách cuối chuỗi (SQL Server) | PG **không** bỏ qua dấu cách cuối với `varchar`/`text` → `trim()` khi so sánh (đăng nhập, mã), hoặc làm sạch dữ liệu lúc nhập |

### 3.3 Khác biệt kiểu dữ liệu lúc chạy (phía C#)
Cùng một câu SQL, kiểu `object` mà `DataTable`/`GetValue` trả về khác nhau, và code có ép kiểu cứng sẽ lỗi `InvalidCastException`:

| Biểu thức | SQL Server trả | PostgreSQL (Npgsql) trả | Xử lý |
|---|---|---|---|
| `count(*)` | `int` | `bigint` (`long`) | Dùng `Convert.ToInt32/ToInt64` thay `(int)` |
| `sum(...)`, `avg(...)` | `int`/`decimal`/`float` tùy cột | `bigint`/`numeric` (`decimal`) | `Convert.*` |
| `SCOPE_IDENTITY()` | `decimal` | `long` (`RETURNING id`/`lastval()`) | `Convert.ToInt64` |
| cột `bit` | `bool` | `bool` | Giống nhau; so sánh `= 1` trong SQL phải đổi |
| cột `datetime` | `DateTime` | `DateTime` (Kind phụ thuộc cấu hình Npgsql) | Chuẩn hóa `Kind` |
| cột `int` identity | `int` | `integer` hoặc `bigint` (nếu chọn `bigint`) | Thống nhất kiểu cột ở 2.1 |

Biện pháp: (1) grep mọi ép kiểu cứng `(int)`, `(long)`, `(bool)`, `(DateTime)` trên `row[...]`/`GetValue(...)` ở các file mục 1.3 (bước 0.9); (2) trong `PostgreSqlConnection`, chuẩn hóa kiểu trả về của `GetValue` khi có thể (ví dụ quy `bigint` nhỏ về `int` chỉ khi hành vi cũ trả `int`; ghi rõ quy tắc đã chọn).

---

## 3A. Thiết kế bảng event: 1 bảng, partition theo tháng, có index

**Yêu cầu:** chạy event trên một bảng, chia partition theo tháng, đánh index.

**Cách hiểu và quyết định** (xin xác nhận ở mục 10): mỗi loại event có cột khác nhau (khuôn mặt, đám đông, vùng cấm, đánh nhau, khởi chạy, ngã), nên gộp tất cả vào một bảng duy nhất sẽ có rất nhiều cột rỗng. Do đó áp dụng **mỗi loại event một bảng cha (partitioned table)**, mỗi tháng một partition con. Sáu bảng cha:

**Tên chuẩn: giữ nguyên tên gốc của từng loại event, bỏ hậu tố tháng** (`tblEvent`, `tblEventNga`, ...). Trong C# viết đúng như vậy (PostgreSQL tự đổi thành chữ thường vì không dùng dấu ngoặc kép). Partition con đặt tên = tên bảng cha + `_yyyy_MM`, nên trùng đúng tên các bảng tháng cũ.

| Loại event | Bảng cha chuẩn | Partition con (mỗi tháng) | Bảng tháng cũ (SQL Server) | Bảng tạm theo ngày (giữ nguyên, bảng thường) |
|---|---|---|---|---|
| Khuôn mặt (file `taobangsql_KM.txt`) | `tblEvent` | `tblEvent_2026_11` | `tblEvent_yyyy_MM` | không có |
| Đám đông | `tblEventDamDong` | `tblEventDamDong_2026_11` | `tblEventDamDong_yyyy_MM` | `tblEventTempDamDong` |
| Vùng cấm | `tblEventVungCam` | `tblEventVungCam_2026_11` | `tblEventVungCam_yyyy_MM` | `tblEventTempVungCam` |
| Đánh nhau | `tblEventDanhNhau` | `tblEventDanhNhau_2026_11` | `tblEventDanhNhau_yyyy_MM` | `tblEventTempDanhNhau` |
| Khởi chạy | `tblEventKhoiChay` | `tblEventKhoiChay_2026_11` | `tblEventKhoiChay_yyyy_MM` | `tblEventTempKhoiChay` |
| Ngã | `tblEventNga` | `tblEventNga_2026_11` | `tblEventNga_yyyy_MM` | `tblEventTempNga` |

Ghi chú (kết quả dò lại toàn bộ project, tìm mọi tên `tblEvent*` trong `.cs` và file mẫu):
- **`tbleventbs_yyyy_MM` KHÔNG phải bảng SQL.** Đó là tên **index của Elasticsearch** (`Configuration.cs:328, 345`, `ucCamera.cs:2007`). Không chuyển sang PostgreSQL, không đổi tên.
- **`tblEvent_Oto` và `tblEvent_Xemay_DiBo`** (`Configuration.cs:6194, 6204`, có cột `CardNumber`) là mã bãi xe cũ. Hai hàm `DeleteEvent_IN_Oto` và `DeleteEvent_IN_Xemay_Dibo` **không có chỗ nào gọi** (dò toàn bộ project) → coi là mã chết, **không tạo bảng**; xác nhận lại trong CSDL thật rồi xóa hai hàm này khi sửa code.
- **`tblEventRL_`, `tblEventBS_`, `tblEventVuKhi_`, `tblEventTempVuKhi`, `tblEventTempCamChe`** chỉ còn nằm trong chú thích (`//`) → **không chuyển** nếu CSDL thật không còn dữ liệu cần giữ **[CẦN XÁC NHẬN ở bước 0.3]**.
- Trong CSDL còn thể có các bảng tháng của loại cũ đã sinh trước đây; bước 0.3 liệt kê đủ bảng `tblEvent*` thật để đối chiếu với bảng trên.
- **Cẩn thận `Replace("tblEvent", ...)`:** `RESTServer.cs:950` thay mọi chuỗi con `tblEvent` bằng `tenBangTrungTam`. Vì mọi tên bảng mới đều bắt đầu bằng `tblEvent`, nếu máy gửi truyền `tenBangTrungTam` khác tên gốc thì sẽ làm hỏng tên như `tblEventNga`. Với tên chuẩn mới, máy gửi nên truyền đúng tên bảng cha (hoặc bỏ lệnh `Replace` khi `tenBangTrungTam` rỗng). Xem 3A.2 mục 3.

### 3A.1 Khóa phân vùng và khóa chính
- `PARTITION BY RANGE (eventdatetime)`. Cột này phải `NOT NULL DEFAULT now()` (hiện schema SQL Server cho phép `NULL`; dòng `NULL` không có partition để chứa → kiểm tra dữ liệu cũ ở bước 0.3).
- PostgreSQL **bắt buộc khóa chính/unique phải chứa cột phân vùng** → `PRIMARY KEY (id, eventdatetime)`.
- `id`: một sequence chung cho cả bảng cha: `bigint GENERATED BY DEFAULT AS IDENTITY`. (Trước đây mỗi bảng tháng có identity riêng bắt đầu từ 1, nên cùng một `ID` lặp lại ở các tháng khác nhau.)

### 3A.2 Hệ quả với code (đã grep được)
Hiện code luôn tự ghép tên bảng theo tháng của sự kiện (`"tblEvent_" + ngay.ToString("yyyy_MM")`) và tra theo `ID` trong đúng bảng tháng đó. Khi gộp:
1. **Tất cả chỗ ghép tên bảng tháng chuyển thành tên bảng cha chuẩn** (không còn hậu tố tháng). Các vị trí cần sửa (đã dò, bỏ chú thích và Elasticsearch):

   | File | Dòng | Hiện tại → mới |
   |---|---|---|
   | `ucCamera.cs` | 2309 | `"tblEvent_" + yyyy_MM` → `tblEvent` |
   | `ucCamera.cs` | 2883 | `"tblEventDamDong_" + ...` → `tblEventDamDong` |
   | `ucCamera.cs` | 3796 | `"tblEventVungCam_" + ...` → `tblEventVungCam` |
   | `ucCamera.cs` | 4122 | `"tblEventKhoiChay_" + ...` → `tblEventKhoiChay` |
   | `ucCamera.cs` | 4614 | `"tblEventNga_" + ...` → `tblEventNga` |
   | `ThongTinKhuonMatKhac.cs` | 71, 532 | `"tblEvent_" + ...` → `tblEvent` |
   | `ThongTinKhuonMatGiong.cs` | 75, 362 | `"tblEvent_" + ...` → `tblEvent` |
   | `frmHienAnhGomNhom.cs` | 54 | `"tblEvent_" + dtFrom...` → `tblEvent` |
   | `frmTTXuLyKhuonMat.cs` | 38 | `"tblEvent_" + DateTime.Now...` → `tblEvent` |
   | `MainForm.cs` | 1292 | `"tblEvent_" + DateTime.Now...` → `tblEvent` |
   | `Configuration.cs` | 541-546 | 6 dòng `TaoBangSQL(...)` → thay bằng gọi hàm tạo partition (mục 3A.4) |
   | `Configuration.cs` | 503-527 | `delete from tblEventTemp*` giữ nguyên (bảng tạm vẫn là bảng thường) |
   | `ucCamera.cs` | 2893, 3807, 4138, 4624 | `insert into tblEventTemp*` giữ nguyên |
   | `ThongTinChiTietCanhBao.cs` | 30, 108, 283 | `tblTenBang` nhận từ ngoài (qua `FaceInfoPanel_AnNinh.cs:79,196`): đổi giá trị truyền vào thành `tblEvent` kèm `EventDateTime` |

   Cùng lúc **xóa mã chết** `DeleteEvent_IN_Oto`, `DeleteEvent_IN_Xemay_Dibo` (`Configuration.cs:6192-6210`, `tblEvent_Oto`/`tblEvent_Xemay_DiBo`). Các dòng `tbleventbs_` (Elasticsearch) giữ nguyên.
2. **Mọi câu `WHERE ID = x` / `ID >= x AND ID <= y` phải kèm điều kiện thời gian** (`eventdatetime >= đầu tháng AND eventdatetime < đầu tháng sau`, hoặc khoảng thời gian chính xác của sự kiện). Nếu không, PostgreSQL phải quét mọi partition. Hầu hết chỗ gọi đã có sẵn `EventDateTime` của sự kiện (ví dụ `objectKM.EventDateTime`), chỉ cần thêm vào câu SQL. Cụ thể: các `update ... where ID = ...` (cập nhật `TrangThaiKiemDuyet`) và `select ... where ID >= (IdEvent-30) and ID <= (IdEvent+30) and ListRec = ...`.
3. **`RESTServer.cs:950`** (và bản sao y hệt trong `QuetAnNinh\STM_AnNinh\...\RESTServer.cs:950`) nhận SQL đã mã hóa từ máy khác và `Replace("tblEvent", request.tenBangTrungTam)`. Máy gửi vẫn ghép tên bảng tháng vào `tenBangTrungTam`; khi bảng đã gộp thì cần để máy nhận dùng đúng tên bảng cha (`tblEvent`, `tblEventNga`...), nếu không câu SQL sẽ trỏ vào bảng tháng không còn tồn tại. Phải sửa **cả phía gửi lẫn phía nhận cùng lúc** (hai phía có thể là hai project khác nhau). **[CẦN XÁC NHẬN với phía gọi]**
4. `ThongTinChiTietCanhBao.tblTenBang` và `thongTinObjectKhongHienThi.bangEvent` hiện chứa tên bảng tháng và được truyền qua nhiều form: đổi thành tên bảng cha, nhưng phải truyền kèm `EventDateTime` để lọc partition.
5. Câu truy vấn báo cáo theo khoảng ngày (`frmDuLieuHeThong.cs`) hiện có thể phải duyệt nhiều bảng tháng; sẽ đơn giản hơn thành một câu có `eventdatetime BETWEEN ...`, partition pruning tự bỏ các tháng không liên quan.
6. `ID` mới là duy nhất toàn bảng, nhưng **dữ liệu cũ phải xử lý trùng ID giữa các tháng** (xem mục 3A.5).

### 3A.3 Index đề xuất (khởi điểm, chốt sau khi chạy EXPLAIN trên dữ liệu thật)
Index khai báo trên bảng cha, PostgreSQL tự tạo trên từng partition.

| Index | Phục vụ truy vấn | Áp cho |
|---|---|---|
| `PRIMARY KEY (id, eventdatetime)` | tra theo ID, cập nhật kiểm duyệt | cả 6 bảng |
| `(eventdatetime)` hoặc BRIN trên `eventdatetime` nếu bảng rất lớn | lọc khoảng thời gian cho báo cáo | cả 6 bảng |
| `(indexcamera, eventdatetime DESC)` | lấy sự kiện mới nhất theo camera (`where indexCamera = x ... order by id desc`) | cả 6 bảng |
| `(listrec)` hoặc `(listrec, id)` | tra theo `ListRec` (nhóm khuôn mặt giống) | `tblEvent` |
| `(idnhanvien, eventdatetime)` | tra lịch sử theo nhân viên | `tblEvent` |
| `(trangthaikiemduyet, eventdatetime)` (có thể partial `WHERE trangthaikiemduyet = 0`) | lọc sự kiện chưa kiểm duyệt | các loại có cột này |
| Partial index `(indexcamera, id DESC) WHERE chitietjson IS NOT NULL` | truy vấn trong `frmTTXuLyKhuonMat.cs:40` | `tblEvent` |
| `(masodiemgs, eventdatetime)` | lọc theo điểm giám sát | `tblEventNga` và loại có `MaSoDiemGS` |

Nguyên tắc: không tạo thừa index (mỗi index làm chậm ghi, mà app ghi event liên tục); chỉ giữ những index trùng với `WHERE`/`ORDER BY` thực tế ở bước 0.7.

### 3A.4 Quản lý partition (thay cho `TaoBangSQL`)
- Tạo partition tháng sau trước thời điểm cần: thay `TaoBangSQL`/`taobangsql_*.txt` bằng hàm PG `tao_partition_event(ten_bang, thang)` (hoặc dùng `pg_partman`); app gọi hàng ngày trong `taoBangLuuDuLieu`, tạo trước 12 tháng như hiện nay, lệnh `CREATE TABLE IF NOT EXISTS ... PARTITION OF ... FOR VALUES FROM ('2026-11-01') TO ('2026-12-01')`.
- Tạo **partition `DEFAULT`** để tránh lỗi ghi sự kiện khi quên tạo tháng; có cảnh báo khi partition default có dữ liệu.
  **Bẫy:** nếu partition `DEFAULT` đã chứa dòng thuộc khoảng của tháng sắp tạo thì `CREATE TABLE ... PARTITION OF` báo lỗi. Hàm `tao_partition_event` phải xử lý: trong một transaction, `DETACH`/chuyển các dòng thuộc khoảng đó ra bảng tạm, tạo partition, rồi chèn lại (hoặc tạo bảng rời rồi `ATTACH PARTITION`). Tạo partition vào giờ thấp điểm vì thao tác này khóa bảng cha trong thời gian ngắn.
- Tên partition quy ước `<bảng cha>_yyyy_MM`, ví dụ `tblEvent_2026_11`, `tblEventNga_2026_11` (giống tên bảng tháng cũ để dễ đối chiếu/backup; PostgreSQL lưu chữ thường).
- Hàm tạo partition nhận tên bảng cha chuẩn (`tblEvent`, `tblEventDamDong`, `tblEventVungCam`, `tblEventDanhNhau`, `tblEventKhoiChay`, `tblEventNga`) và tháng.
- **Xóa/lưu trữ dữ liệu cũ** bằng `DETACH PARTITION` rồi `DROP` hoặc dump (nhanh, không để lại bloat), thay cho `DELETE` hàng loạt. Cần rà `RecycleController.cs` và các chỗ xóa theo ngày **[CẦN XÁC NHẬN]**.
- **Bảng tạm theo ngày (`tblEventTemp*`) bị xóa mỗi ngày:** `DELETE` hàng loạt trong PostgreSQL để lại dòng chết (bloat), index phình. Dùng `TRUNCATE` thay cho `delete from tblEventTemp*` (`Configuration.cs:503-527`) nếu không có luồng nào đọc lúc đó, hoặc đặt `autovacuum_vacuum_scale_factor` thấp riêng cho các bảng này. Tương tự rà `tblLog` (tăng liên tục).
- Index tạo trên bảng cha áp tự động cho partition mới; thời gian tạo index khi nhập dữ liệu lịch sử: nhập xong rồi mới tạo index để nhanh.
- `IsTableExist` trong `IConnection` tiếp tục dùng cho partition; thêm hàm `IsPartitionExist`/kiểm tra qua `pg_inherits` nếu cần.

### 3A.5 Dữ liệu cũ khi gộp các bảng tháng
Vì `ID` đang lặp lại giữa các tháng, có hai cách:

| Cách | Mô tả | Ưu | Nhược |
|---|---|---|---|
| **A (khuyến nghị)** | Nhập lại với `ID` mới liên tục theo thời gian; thêm cột `idcu bigint` và giữ tên bảng/tháng gốc nếu cần tra ngược | Khóa duy nhất, code mới đơn giản | Các nơi lưu `ID` sự kiện cũ (Elasticsearch, báo cáo, hệ thống khác, cột liên kết như `IsSuKienLienKet`) phải ánh xạ lại |
| B | Giữ nguyên `ID` cũ; khóa `(id, eventdatetime)`; luôn tra bằng cả hai | Không đổi ID đã lưu ở nơi khác | `ID` không còn duy nhất, mọi truy vấn bắt buộc kèm thời gian; `ID` mới dễ đụng ID cũ nếu không chỉnh sequence |

Chọn A hay B **sau khi xác nhận ở bước 0.4/0.8** nơi nào đang lưu ID sự kiện (Elasticsearch, WebAnNinh, trung tâm qua `RESTServer`).

**Liên hệ với quay lui (Giai đoạn 8):** cách A đánh số lại ID nên gần như **không thể** xuất ngược dữ liệu phát sinh từ PostgreSQL về SQL Server theo ID cũ. Hai lựa chọn, phải chốt cùng lúc chọn A/B (mục 10):
1. Chấp nhận quay lui **về điểm cắt chuyển** và mất dữ liệu phát sinh sau đó (chỉ khả thi nếu khung thời gian rủi ro ngắn).
2. Dùng cách B (giữ ID cũ) hoặc A kèm cột `idcu` + bảng ánh xạ, để có thể xuất ngược. Hoặc chạy **ghi kép** (SQL Server vẫn nhận bản sao event) trong 2–4 tuần đầu, đơn giản về dữ liệu nhưng tốn công ở tầng ứng dụng.

---

## 4. Các giai đoạn thực hiện

### Giai đoạn 0 — Chuẩn bị và khảo sát (không sửa code)
| # | Việc | Kết quả cần có |
|---|---|---|
| 0.1 | Dựng PostgreSQL 16 trên máy dev (và máy test giống triển khai thật) | Server chạy, tạo database `dbstmanninh_pg` (UTF8, collation `vi-x-icu`) |
| 0.2 | Xuất schema đầy đủ từ SQL Server đang chạy (SSMS: *Generate Scripts*, hoặc `sqlcmd`/SMO), cả bảng cố định và bảng tháng đã tồn tại | File `schema_sqlserver.sql` lưu trong `docs\db\` |
| 0.3 | Liệt kê: kích thước từng bảng, số dòng, bảng lớn nhất, index, trigger, view, stored procedure, job SQL Agent | Bảng thống kê; xác nhận project Avigilon **không** có trigger/SP/view |
| 0.4 | Xác nhận CSDL này có **chương trình nào khác cùng đọc/ghi** (QuetAnNinh, WebAnNinh dùng `mssql/tedious`, KhaiThac...) | Danh sách app phải chuyển cùng thời điểm hoặc trỏ tới bản sao |
| 0.5 | Xác nhận ý nghĩa node `databaseType` trong file cấu hình và giá trị đang dùng | Quy ước giá trị cho PG |
| 0.6 | Sao lưu `.bak` đầy đủ làm điểm quay lui, kiểm tra restore thử được | File `.bak` + biên bản |
| 0.7 | Đếm chính xác các câu SQL cần sửa bằng cách tìm trong code (grep danh sách ở mục 5.1) và bằng log: bật Serilog ghi các câu SQL chạy thực tế trong 1–2 ngày | Danh sách câu SQL thực tế + tần suất |
| 0.8 | Khảo sát nơi lưu/tham chiếu `ID` sự kiện (Elasticsearch, `WebAnNinh`, trung tâm qua `RESTServer`, cột liên kết sự kiện) và kiểm tra dữ liệu `EventDateTime` null ở các bảng event | Quyết định cách A hay B (mục 3A.5) |
| 0.9 | Rà phía C#: (a) ép kiểu cứng `(int)/(long)/(bool)/(DateTime)` trên kết quả truy vấn (mục 3.3); (b) nơi serialize `DataTable`/đối tượng ra JSON, Elasticsearch, `RESTServer`, `WebAnNinh` (tên cột chữ thường); (c) nơi nhiều luồng dùng chung `Configuration.databaseConnection` | Danh sách vị trí cần sửa, đầu vào cho thiết kế 2.6 |
| 0.10 | Ghi lại collation hiện tại của DB nguồn (CI/AI, có phân biệt dấu không) và kiểm tra dữ liệu có dấu cách cuối chuỗi ở các cột dùng để so khớp (đăng nhập, mã) | Quyết định `citext`/`ILIKE`/collation ICU và việc `trim` khi nhập |

### Giai đoạn 1 — Thư viện kết nối `PostgreSqlConnection`
| # | Việc | Chi tiết |
|---|---|---|
| 1.1 | Tạo project `STM.Databases.PostgreSql` (net48, x64) và thêm tham chiếu `SilverSea.DatabasesX64.dll`, Npgsql | Dùng lại `IConnection`, `DatabaseConnectionErrorEventHandler` |
| 1.2 | Hiện thực các thuộc tính và `Open/Close/State` **theo kiến trúc ở mục 2.6** (mỗi lời gọi lấy connection từ pool, không giữ một connection chung) | Chuỗi kết nối: `Host`, `Port`, `Database`, `Username`, `Password`, `Pooling`, `Maximum Pool Size`, `Timeout`, `Command Timeout`. `EnableMARS` bỏ qua (PG không có MARS). `State`/`DatabaseConnectionErrorEvent` giữ ngữ nghĩa cũ |
| 1.3 | `GetTable`, `GetDataSet`, `GetValue`, `GetNumberOfRecords` | Dùng `NpgsqlDataAdapter`; bắt lỗi → gọi `DatabaseConnectionErrorEvent` giống bản cũ. Chuẩn hóa kiểu trả về theo mục 3.3 (count/sum/identity) |
| 1.4 | `ExecuteCommand(string)` và 3 overload có `byte[]` | Tham số `@Ten` → `NpgsqlParameter` kiểu `bytea`. Giữ nguyên chữ ký để code không phải đổi. Thêm overload nhận tham số (Dapper `DynamicParameters`/đối tượng ẩn danh) trong interface riêng (quyết định 2.7); nhận `DataTable` bằng `DataTable.Load(reader)` |
| 1.5 | Xử lý `;SELECT SCOPE_IDENTITY()` | Trong `GetValue`, nếu chuỗi kết thúc bằng mẫu này thì bỏ phần đó, chạy câu `INSERT` kèm `RETURNING` (hoặc `lastval()`) trong **cùng một lệnh/phiên**. Phải kiểm thử vì `ExecuteScalar` của Npgsql chỉ lấy kết quả đầu tiên. **Chỉ là lưới an toàn tạm thời:** cách chính là `InsertAndGetId` ở 3.4 / `DbHelper` ở 3.13 viết thẳng `INSERT ... RETURNING id`, vì `lastval()` chỉ đúng khi cùng connection và cùng lệnh (mục 2.6 dùng pool nên không được tách hai lệnh) |
| 1.6 | `IsTableExist`, `IsColumnExist`, `GetServerDateTime` | Truy vấn `information_schema.tables/columns` với tên đã `lower()`; `select now()` |
| 1.7 | `BulkCopy(DataTable, tên bảng)` | Dùng `COPY ... FROM STDIN (FORMAT BINARY)` (Npgsql `BeginBinaryImport`) |
| 1.8 | Tự động chuyển cú pháp tối thiểu trong lớp kết nối (tùy chọn, bật/tắt): `TOP n`→`LIMIT`, bỏ `N'`, `GETDATE()`→`now()` | Chỉ là lưới an toàn; vẫn phải sửa gốc ở mục 5 |
| 1.9 | Thiết lập phiên: `SET DateStyle = 'ISO, DMY'`, `SET TimeZone` theo máy, `SET standard_conforming_strings = on` | Tránh sai ngày/tháng khi code ghép `DateTime` thành chuỗi. Đồng thời chuẩn hóa `DateTime.Kind` khi truyền tham số (xem lưu ý Npgsql 6 ở 2.5) |
| 1.10 | Unit test với PostgreSQL thật (xem mục 6) | Bộ test cho từng phương thức, **kèm test tải đa luồng** (nhiều luồng gọi đồng thời `ExecuteCommand`/`GetTable`/insert-lấy-ID, mô phỏng số camera thật), pool hết kết nối, mất kết nối giữa chừng |

### Giai đoạn 2 — Schema PostgreSQL
| # | Việc |
|---|---|
| 2.1 | Chuyển `schema_sqlserver.sql` sang PG theo bảng ở mục 3 (kiểu dữ liệu, identity, default, khóa) và tạo index tương ứng |
| 2.2 | Tạo **6 bảng cha event có partition theo tháng** theo mục 3A (thay cho 6 file mẫu `taobangsql_*.txt`): kiểu cột theo mục 3.1, `eventdatetime NOT NULL`, `PRIMARY KEY (id, eventdatetime)`, `PARTITION BY RANGE (eventdatetime)`, partition `DEFAULT`, hàm `tao_partition_event(...)` và các index ở mục 3A.3. Lưu script ở `docs\db\pg\` |
| 2.2b | Script tạo partition cho các tháng đã có dữ liệu và 12 tháng tới; script xác minh số partition/index |
| 2.3 | Viết script khởi tạo dữ liệu mặc định (bản ghi `tblOption ID=0`, `tblCompanyInfo ID=0`, nhóm/người dùng admin mặc định) lấy từ SQL Server |
| 2.4 | Tạo role ứng dụng (quyền tối thiểu), role quản trị; không dùng `postgres` cho ứng dụng |

### Giai đoạn 3 — Sửa code ứng dụng `STM_AnNinh`
| # | Việc | Vị trí |
|---|---|---|
| 3.1 | Thêm lớp tạo kết nối theo `databaseType` (factory) thay cho `new SqlServerConnection()` | `Configuration.cs:300` và `Configuration.cs:4516` (`CheckDatabaseConnection`), cùng chỗ tạo ở `MainForm`, `RESTServer`, `Program.cs` nếu có |
| 3.2 | Thêm `databasePort` vào đọc/ghi file cấu hình XML (mặc định 5432) | `Configuration.cs` ~4325-4400; tương ứng `DatabaseConfig\frmMainFormDBConfig.cs` |
| 3.3 | `CheckDatabaseConnection`: thay `net start MSSQL$...`/`mssqlserver` bằng khởi động service PostgreSQL (ví dụ `postgresql-x64-16`) | `Configuration.cs:4500-4535` |
| 3.4 | Thay 9 chỗ `;SELECT SCOPE_IDENTITY()` bằng cơ chế đã làm ở 1.5. Cách sạch nhất: thêm hàm `InsertAndGetId(sql)` trong `Configuration`, gọi ở cả 3 file | `Configuration.cs:374, 5111`; `frmDuLieuHeThong.cs:913`; `ucCamera.cs:2313, 2885, 3799, 4130, 4616` |
| 3.5 | Đổi `SELECT TOP 1` → `LIMIT 1` | `frmTTXuLyKhuonMat.cs:40`; `ThongTinChiTietCanhBao.cs:108` |
| 3.6 | Rà từng nhóm `insert/update/select` (14 file ở mục 1.3) theo checklist mục 5.2 | |
| 3.7 | Sửa các chỗ ghép `DateTime` thành chuỗi theo định dạng văn hóa (ví dụ `'" + DateTime.Now + "'`, `'" + ... + "'`) sang `yyyy-MM-dd HH:mm:ss` | Nhiều chỗ trong `Configuration.cs`, `ucCamera.cs`... |
| 3.8 | **Chuyển từ bảng tháng sang bảng cha partition** (mục 3A.2): bỏ ghép `yyyy_MM` vào tên bảng ở các vị trí đã liệt kê; thêm điều kiện `eventdatetime` vào mọi `where ID...`; thay `TaoBangSQL`/`taobangsql_*.txt` bằng gọi hàm `tao_partition_event`. Gom việc đặt tên bảng event vào lớp `EventTables` (mục 3.12, quyết định 2.7), không để chuỗi tên bảng rải rác | `Configuration.cs` ~328, 345, 478-600; `ucCamera.cs`; `ThongTinKhuonMat*.cs`; `frmHienAnhGomNhom.cs`; `frmTTXuLyKhuonMat.cs`; `MainForm.cs:1292`; `ThongTinChiTietCanhBao.cs` |
| 3.8b | Rà `RESTServer.cs:950` (`Replace("tblEvent", tenBangTrungTam)`) và luồng gửi tên bảng từ/đến trung tâm | `RestClass\RESTServer.cs` |
| 3.8c | Giữ nhánh SQL Server cũ (bảng theo tháng) chạy được theo `databaseType` cho đến khi bỏ hẳn SQL Server: dùng một lớp tên bảng trả về tên theo từng loại CSDL | cùng các file trên |
| 3.9 | Bỏ tham chiếu EF SqlServer, `System.Data.SqlClient` nếu không còn dùng (ứng dụng không có DbContext) | `STM_AnNinh.csproj`, `App.config` (`entityFramework`, `providers`) |
| 3.10 | Thêm tham chiếu Npgsql (kèm `System.Threading.Tasks.Extensions`, `System.Memory`... đã có) và cập nhật `bindingRedirect` trong `App.config` | |
| 3.11 | Lưu ý `Configuration.databaseName` mặc định ở dòng 77 là đường dẫn `.mdb` Access cũ: đảm bảo luôn được ghi đè từ file cấu hình | `Configuration.cs:76-77` |
| 3.12 | Tạo lớp tĩnh `EventTables` (mục 2.7): tên bảng cha theo loại event, đoạn điều kiện thời gian theo tháng, hàm tạo partition. Các vị trí ở bảng mục 3A.2 gọi lớp này thay vì tự ghép chuỗi. **Không** làm repository đầy đủ, không thêm tầng service | Thư mục/lớp mới trong `STM_AnNinh`; thay các vị trí ở 3A.2 |
| 3.13 | `DbHelper`: `InsertAndGetId`, định dạng ngày giờ chuẩn; thay 9 chỗ `SCOPE_IDENTITY` ở 3.4 bằng hàm này | `Configuration.cs` hoặc lớp tiện ích mới |
| 3.14 | Sửa các ép kiểu cứng và chỗ serialize tên cột theo danh sách bước 0.9 | Các file mục 1.3 và nơi serialize |
| 3.15 | **Tham số hóa toàn bộ** câu SQL trong 17 file mục 1.3 bằng overload có tham số (Dapper), kết hợp luôn với việc đổi cú pháp ở 3.4–3.8. Thứ tự gợi ý: `tblUser`/đăng nhập → bảng event (`EventTables`, `ucCamera.cs`) → `Configuration.cs` → các form còn lại. Chỉ tên bảng/cột động được ghép chuỗi, lấy từ danh sách cố định (quyết định 2.7) | 17 file ở mục 1.3 |

### Giai đoạn 4 — Công cụ `DatabaseConfig` (đang phụ thuộc SMO)
Công cụ này dùng `Microsoft.SqlServer.Management.Smo` để liệt kê server, liệt kê database, tạo login, **backup/restore `.bak`**, chạy query (`frmExecuteQuery`). SMO không dùng được với PostgreSQL → phải viết lại phần này:
| Chức năng hiện tại | Thay bằng |
|---|---|
| Tìm SQL Server trong mạng (`EnumAvailableSqlServers`) | Nhập tay `host:port` (PG không có cơ chế dò) |
| Liệt kê database | `select datname from pg_database` |
| Tạo login/user (`frmNewLogin`) | `CREATE ROLE ... LOGIN PASSWORD ...` + `GRANT` |
| Backup/Restore (`SQLServerManegement.cs:228-306`) | Gọi `pg_dump` / `pg_restore` (đường dẫn `bin` của PostgreSQL) hoặc `COPY`; kèm kiểm tra kết quả |
| Chạy query (`frmExecuteQuery`) | Dùng `NpgsqlCommand` |
| Lưu cấu hình XML | Thêm `databaseType`, `port` |

Có thể tách thành project mới `DatabaseConfigPg` để không phá bản SQL Server trong thời gian song song.

### Giai đoạn 5 — Di chuyển dữ liệu
1. **Chọn công cụ:** dùng **công cụ tự viết bằng C#** đọc từ SQL Server và ghi vào PG bằng `BulkCopy`/`BeginBinaryImport` (mục 1.7). Không chọn `pgloader`: công cụ này thực tế chạy trên Linux và hỗ trợ nguồn MSSQL trên Windows kém ổn định. Công cụ tự viết kiểm soát tốt kiểu dữ liệu `bit`, ảnh `bytea`, ngày giờ.
2. **Thứ tự nhập:** bảng cố định trước (`tblOption`, `tblCompanyInfo`, `tblNhomUser`, `tblUser`, `tblNhanVien`...), sau đó các bảng sự kiện theo tháng (từ tháng cũ đến mới) **vào bảng cha partition tương ứng** (6 bảng ở mục 3A), cuối cùng bảng tạm (có thể bỏ qua vì bị xóa hằng ngày).
   - Trước khi nhập: tạo đủ partition cho mọi tháng có dữ liệu (nếu thiếu, dòng rơi vào partition `DEFAULT`).
   - Nhập từng tháng một (mỗi bảng nguồn → một partition), tạo index **sau khi** nhập xong, rồi `ANALYZE`.
   - Dòng có `EventDateTime` null: xử lý riêng theo quyết định ở bước 0.3.
   - Xử lý trùng `ID` giữa các tháng theo cách A hoặc B ở mục 3A.5.
3. **Chuyển ID tường minh:** sau khi nhập, chạy `SELECT setval(pg_get_serial_sequence('tbl','id'), max(id))` cho mọi bảng identity (với bảng event: một sequence cho mỗi bảng cha).
4. **Dữ liệu lớn:** bảng sự kiện theo tháng có thể rất lớn **[CẦN XÁC NHẬN dung lượng ở bước 0.3]**. Phương án: chuyển cả dữ liệu cũ trước (ngoài giờ), rồi chuyển phần chênh lệch (delta) lúc cắt chuyển.
5. **Ảnh và file:** các cột `FileAnh*` chỉ lưu tên file (nvarchar) nên không đụng tới thư mục ảnh; các cột `bytea` (logo, khuôn mặt nếu có) phải kiểm tra checksum.
6. **Đối chiếu sau nhập:** số dòng từng bảng, tổng `ID`, `min/max(EventDateTime)`, băm MD5 của một số cột, mẫu 100 dòng ngẫu nhiên so sánh từng ô.

### Giai đoạn 6 — Kiểm thử
Xem mục 6.

### Giai đoạn 7 — Triển khai và cắt chuyển
1. Chọn khung giờ ít cảnh báo; thông báo người dùng.
2. Dừng ứng dụng (và mọi chương trình khác ghi vào cùng CSDL).
3. Sao lưu SQL Server lần cuối; chuyển dữ liệu delta sang PG; chạy kiểm tra đối chiếu.
4. Cập nhật file cấu hình (`databaseType`, `server`, `port`, `database`, `username`, `password`) và bộ cài (`bin\x64\Release`: thêm `Npgsql.dll`, DLL liên quan, file mẫu PG, bản `DatabaseConfig` mới).
5. Chạy ứng dụng, theo dõi log `logs\` và log Serilog trong 24–48 giờ.
6. **Giữ SQL Server nguyên trạng ít nhất 2–4 tuần** để quay lui.

### Giai đoạn 8 — Quay lui
Điều kiện quay lui: lỗi SQL liên tục, mất dữ liệu, hiệu năng kém, hoặc lỗi nghiệp vụ không sửa được trong khung giờ. Cách làm: dừng app → đổi `databaseType` và thông tin kết nối về SQL Server → dữ liệu phát sinh trên PG (nếu có) được xuất ngược bằng công cụ delta ở chiều PG → SQL Server. Nên **chạy thử quy trình quay lui trước khi cắt chuyển thật**.

**Lưu ý:** khả năng xuất ngược phụ thuộc quyết định A/B ở mục 3A.5. Nếu chọn A mà không có `idcu`/bảng ánh xạ, quay lui chỉ về điểm cắt chuyển (dữ liệu phát sinh sau đó có thể mất) hoặc phải chạy ghi kép. Chốt trước khi cắt chuyển.

### Giai đoạn 9 — Vận hành PostgreSQL sau chuyển đổi
| # | Việc |
|---|---|
| 9.1 | Lịch backup: `pg_dump` định kỳ (hoặc `pg_basebackup` + lưu WAL nếu cần khôi phục theo thời điểm); chạy thử restore |
| 9.2 | Giám sát: dung lượng đĩa, số partition và partition `DEFAULT` có dữ liệu, số connection, truy vấn chậm (`pg_stat_statements`), bloat bảng tạm |
| 9.3 | Cấu hình: `shared_buffers`, `work_mem`, `max_connections` khớp `Maximum Pool Size` của ứng dụng (đặc biệt nếu app và DB cùng một máy Windows); autovacuum cho `tblEventTemp*` và `tblLog` |
| 9.4 | Chính sách lưu/xóa partition cũ (`DETACH` rồi `DROP` hoặc dump) theo câu hỏi 10 ở mục 10 |
| 9.5 | Tài liệu vận hành cho điểm triển khai: cài PG, `pg_hba.conf`, cấp role, xử lý sự cố thường gặp |

---

## 5. Danh sách việc chi tiết ở mức câu SQL

### 5.1 Mẫu cần tìm và thay (trong 14–17 file ở mục 1.3)
- `SCOPE_IDENTITY`, `@@IDENTITY`, `IDENT_CURRENT`
- `TOP (n)`, `SELECT TOP`
- `GETDATE()`, `GETUTCDATE()`, `SYSDATETIME()`
- `ISNULL(`, `CONVERT(`, `DATEADD(`, `DATEDIFF(`, `DATEPART(`
- `LEN(`, `CHARINDEX(`, `+` để nối chuỗi **trong chuỗi SQL**
- `[tên]` (dấu ngoặc vuông), `dbo.`
- `= 1` / `= 0` / `<> 1` áp lên cột `bit`
- `LIKE` có mong đợi không phân biệt hoa thường
- `ORDER BY` trên cột tiếng Việt (collation)
- `INSERT ... (ID, ...)` có chèn ID tường minh (xem sequence)
- `DELETE ... WHERE` theo ngày dạng chuỗi
- So sánh chuỗi mà dữ liệu có thể có dấu cách cuối (SQL Server bỏ qua, PG không)
- Ép kiểu cứng phía C# trên kết quả `count/sum/SCOPE_IDENTITY` (mục 3.3)

### 5.2 Các nhóm rủi ro cao
1. **`bit` ↔ `boolean`:** SQL Server chấp nhận `'True'`, `'1'`, `1`; PostgreSQL chấp nhận `'t'/'true'/'1'` dạng chuỗi nhưng **không** chấp nhận so sánh `boolean = 1`. Code đang ghép nhiều giá trị `bool` thành chuỗi (`'" + isXoaTam + "'`) → thường chạy được, còn so sánh số cần sửa.
2. **Ngày giờ ghép chuỗi:** nếu có `DateTime` ghép thẳng (`'" + DateTime.Now + "'`) thì kết quả phụ thuộc cấu hình vùng của máy; SQL Server và PostgreSQL có thể hiểu ngày/tháng khác nhau. Chuẩn hóa về `yyyy-MM-dd HH:mm:ss`.
3. **Kiểu trả về lúc chạy:** `count(*)` là `long`, `sum` là `decimal`...; ép kiểu `(int)` trên kết quả sẽ lỗi (mục 3.3).
4. **Tên cột chữ thường khi serialize** ra JSON/Elasticsearch/`WebAnNinh` (mục 2.4).
5. **Truy cập đa luồng** vào một connection dùng chung (mục 2.6).

### 5.3 Quy tắc code
- Mọi sửa đổi nên đi qua hàm dùng chung (`Configuration.ExecuteCommand`, `InsertAndGetId`, helper ngày giờ) thay vì rải rác.
- Không đổi nghiệp vụ trong đợt này.
- Code event đi qua `EventTables` (mục 2.7, 3.12); phần còn lại đi qua `Configuration`/`DbHelper`, không thêm chuỗi tên bảng mới rải rác.

---

## 6. Kế hoạch kiểm thử

| Mức | Nội dung | Tiêu chí đạt |
|---|---|---|
| Đơn vị (lớp kết nối) | Từng phương thức `IConnection` với PG thật: insert/update/select/xóa; blob `byte[]`; `SCOPE_IDENTITY`; `IsTableExist` với tên có hoa/thường; ngày giờ; Unicode tiếng Việt (có dấu); lỗi mất kết nối và tự kết nối lại | Mọi test qua |
| Schema | So sánh số bảng/cột/kiểu giữa bản sao SQL Server và PG | Không thiếu cột, kiểu đúng |
| Dữ liệu | Đối chiếu số dòng, checksum, mẫu ngẫu nhiên (mục Giai đoạn 5.6) | Khớp 100% |
| Chức năng (thủ công) | Đăng nhập/đổi mật khẩu; tạo/sửa/xóa người dùng và nhóm; thêm nhân viên và ảnh khuôn mặt; nhập Excel (`frmImportDataDSNhanVien`); nhận sự kiện từ camera → ghi `tblEvent_*`, xem chi tiết cảnh báo; tìm kiếm báo cáo theo ngày; lịch mở cửa; cấu hình hệ thống (`tblOption`); thông tin công ty (logo blob); xem log | Không lỗi, số liệu hiển thị khớp bản SQL Server |
| Partition event | Đổi giờ máy sang ngày đầu tháng; `taoBangLuuDuLieu` tạo đủ partition 12 tháng tới, chạy lặp lại không lỗi; ghi sự kiện vào tháng chưa có partition → rơi vào `DEFAULT` và có cảnh báo; `DETACH/DROP` partition cũ | Partition đúng khoảng, không mất sự kiện |
| Hiệu năng event | Dùng `EXPLAIN (ANALYZE, BUFFERS)` trên các truy vấn thật (tra theo ID kèm ngày, báo cáo theo khoảng ngày, mới nhất theo camera, theo `ListRec`) với dữ liệu cỡ thật; xác nhận **partition pruning** (chỉ quét tháng cần) và có dùng index | Không còn `Seq Scan` trên bảng lớn; truy vấn không chậm hơn bản SQL Server |
| Đối chiếu event | Số dòng từng tháng bảng cũ = số dòng partition tương ứng; tổng theo camera/ngày khớp | Khớp 100% |
| Tải | Ghi sự kiện liên tục theo số camera thật; đo độ trễ chèn, kích thước pool kết nối, CPU/RAM | Không chậm hơn bản SQL Server đáng kể |
| Độ bền | Ngắt/mở lại service PG khi app đang chạy; hết kết nối; khóa | App phục hồi, không treo |
| Tiếng Việt | Tên có dấu, tìm không phân biệt hoa thường, sắp xếp theo thứ tự tiếng Việt | Giống bản cũ |
| Quay lui | Diễn tập quay lui trên môi trường test | Hoàn tất trong thời gian cho phép |
| Đa luồng | Nhiều luồng (số camera thật) cùng ghi event và đọc danh sách; không còn lỗi "command already in progress"; pool không cạn | Không lỗi, độ trễ chấp nhận được |
| Kiểu trả về | Chạy các chức năng có `count`/`sum`/`insert lấy ID`; xác nhận không có `InvalidCastException` | Không ngoại lệ |
| Dữ liệu đi ra ngoài | JSON gửi `RESTServer`, document Elasticsearch, `WebAnNinh` giữ đúng tên trường như bản SQL Server | Khớp tên trường |
| Partition DEFAULT | Cố ý ghi event vào tháng chưa có partition rồi chạy hàm tạo partition cho tháng đó | Dòng được chuyển đúng partition, không lỗi |

---

## 7. Rủi ro và lưu ý

| Rủi ro | Mức | Giảm thiểu |
|---|---|---|
| `SilverSea.DatabasesX64.dll` đóng nguồn: các phương thức ẩn bên trong (ví dụ cách `ExecuteCommand` bắt lỗi, trả giá trị khi lỗi) khó đoán | Cao | Dùng công cụ dịch ngược (ILSpy/dnSpy) để đọc cách hiện thực của `SqlServerConnection`, tái hiện hành vi (thời gian chờ, cách báo lỗi, xử lý `null`, thử lại). Kiểm tra giấy phép sử dụng của DLL trước |
| Phân biệt hoa/thường của chuỗi (đăng nhập, tìm kiếm) | Cao | Dùng `citext`/`ILIKE`, test tiếng Việt |
| `bit`/`boolean` và so sánh `=1` | Trung bình | Grep và sửa, test chức năng có cờ |
| Ngày giờ ghép chuỗi theo vùng | Trung bình | Chuẩn hóa định dạng, `DateStyle` |
| Chuỗi SQL ghép bằng nối chuỗi (khoảng 935 dòng): **nguy cơ SQL injection có sẵn** và dễ vỡ cú pháp khi nội dung có ký tự `'` | Trung bình (an toàn) | **Xử lý ngay trong đợt này** bằng tham số hóa toàn bộ (mục 2.7, 3.15); thêm kiểm tra cuối cùng bằng grep không còn `"... " + biến` trong câu SQL (trừ tên bảng/cột lấy từ danh sách cố định) |
| Quên chạy `setval` sau khi nhập dữ liệu → trùng khóa chính khi chèn | Trung bình | Bước kiểm tra bắt buộc ở Giai đoạn 5 |
| Bảng sự kiện lớn, thời gian chuyển dài | Trung bình | Chuyển trước dữ liệu cũ, delta lúc cắt chuyển |
| Gộp bảng tháng → bảng partition: `ID` từng lặp giữa các tháng; các nơi lưu `ID` sự kiện (Elasticsearch, web, trung tâm) có thể trỏ sai | Cao | Chọn cách A/B ở 3A.5 sau khi khảo sát; có cột `idcu`; kiểm thử liên kết |
| Truy vấn theo `ID` mà thiếu điều kiện thời gian → quét mọi partition, chậm | Trung bình | Bắt buộc kèm `eventdatetime`; rà bằng log và `EXPLAIN` |
| Quên tạo partition tháng mới → ghi lỗi hoặc rơi vào `DEFAULT` | Trung bình | Tạo trước 12 tháng, partition `DEFAULT`, cảnh báo khi `DEFAULT` có dữ liệu |
| Khóa chính phải gồm cột phân vùng `(id, eventdatetime)`, `eventdatetime` bắt buộc `NOT NULL` | Thấp | Làm sạch dữ liệu `NULL` trước khi nhập |
| Index thừa làm chậm ghi event liên tục; index thiếu làm chậm báo cáo | Trung bình | Chốt index theo truy vấn thật (bước 0.7) và `EXPLAIN` |
| Chương trình khác (QuetAnNinh, WebAnNinh, KhaiThac) cùng dùng CSDL | Cao | Làm rõ ở bước 0.4; chuyển đồng bộ hoặc dùng bản sao |
| `Npgsql` và .NET Framework 4.8 (phiên bản gói cho phép) | Thấp | Xác nhận khi cài, chốt phiên bản ở Giai đoạn 1 |
| Bảo mật: mật khẩu CSDL lưu trong XML (đã mã hóa); chuẩn xác thực PG (`scram-sha-256`), `pg_hba.conf` | Thấp | Cấu hình `pg_hba.conf` chỉ cho các IP cần thiết; không mở ra mạng ngoài |
| **Đa luồng:** không còn MARS, `NpgsqlConnection` không thread-safe, mà `Configuration.databaseConnection` dùng chung nhiều luồng (`ucCamera`) | **Cao** | Kiến trúc mục 2.6 (lấy connection từ pool theo từng lời gọi), test tải đa luồng sớm ở 1.10 |
| Kiểu trả về khác (`count`→`long`, `sum`→`decimal`) gây `InvalidCastException` | Trung bình | Bước 0.9, mục 3.3, chuẩn hóa ở lớp kết nối |
| Tên cột chữ thường làm vỡ JSON/Elasticsearch/`WebAnNinh` | Trung bình | Alias có ngoặc kép hoặc ánh xạ tên trường; bước 0.9 |
| So sánh chuỗi: PG phân biệt hoa/thường và dấu cách cuối, SQL Server thì không | Trung bình | Bước 0.10, `trim()`, `citext`/`ILIKE` |
| Quay lui mâu thuẫn với đánh số lại ID (cách A) | Cao | Chốt A/B cùng phương án quay lui (3A.5, mục 10) |
| Partition `DEFAULT` đã có dòng thì không tạo được partition tháng đó | Thấp | Hàm `tao_partition_event` xử lý chuyển dòng (3A.4) |
| Bảng tạm bị xóa hằng ngày gây bloat | Thấp | `TRUNCATE` hoặc autovacuum riêng (3A.4, 9.3) |
| Phạm vi phình ra thành viết lại ứng dụng (thêm tầng service/repository) | Trung bình | Giữ phạm vi theo mục 2.7: chỉ viết lại SQL, giữ logic và tên bảng; chỉ `EventTables` + `DbHelper` là mã mới |
| Bản quyền/cài đặt tại điểm triển khai | Thấp | Chuẩn bị bộ cài PG và hướng dẫn |

---

## 8. Mốc công việc và ước lượng (rất sơ bộ)

> Ước lượng chỉ để lập lịch; sẽ chính xác hơn sau Giai đoạn 0.

| Giai đoạn | Nội dung | Ước lượng |
|---|---|---|
| 0 | Chuẩn bị, khảo sát, xuất schema | 2–3 ngày |
| 1 | Thư viện `PostgreSqlConnection` (gồm kiến trúc connection đa luồng, chuẩn hóa kiểu trả về) và test tải | 6–9 ngày |
| 2 | Schema PG, 6 bảng cha partition + hàm tạo partition + index, dữ liệu mặc định | 3–5 ngày |
| 3 | Sửa code `STM_AnNinh` (gồm `EventTables`, chuyển sang bảng event đơn, thêm điều kiện thời gian, sửa ép kiểu/serialize) | 14–20 ngày (đã gồm tham số hóa toàn bộ; ước lượng thô, sẽ chính xác hơn sau khi đếm số câu SQL ở bước 0.7) |
| 4 | Viết lại `DatabaseConfig` | 3–5 ngày |
| 5 | Công cụ và diễn tập di chuyển dữ liệu | 3–5 ngày (tùy dung lượng) |
| 6 | Kiểm thử đầy đủ | 5–7 ngày |
| 7–8 | Cắt chuyển, theo dõi, quay lui | 2–3 ngày + theo dõi 2–4 tuần |
| 9 | Vận hành: backup, giám sát, tuning, tài liệu | 2–3 ngày |

Tổng sơ bộ khoảng 38–57 ngày công (chưa tính theo dõi sau cắt chuyển và các project giai đoạn sau).

---

## 9. Thứ tự mở rộng sang các project khác (sau khi giai đoạn 1 ổn định)

Dùng lại thư viện `STM.Databases.PostgreSql` và quy tắc ở mục 3, 5.

| Thứ tự | Project | Số file dùng SQL Server (ước lượng) | Ghi chú |
|---|---|---|---|
| 2 | `STM_CanhBao_Client`, `STM_CanhBao_Server` | 5 + 5 | Cùng nhóm CSDL `DBSTMANNINH`; có schema `tbl*.sql` sẵn trong `STMAnNinh\`. Nên chuyển cùng `STM_Monitor_MayTinh` |
| 3 | `STM_Monitor_MayTinh` | 2 | Cần chốt bản nào làm chuẩn trước (xem báo cáo so sánh bản gốc/`STMAnNinh`) |
| 4 | `QuetAnNinh` | 34 (28 qua `SilverSea.Databases`) | Lớn nhất, khảo sát riêng |
| 5 | `STM_KhaiThac_AnNinh_BTLTĐ` | 18 (16 qua `SilverSea.Databases`) | |
| 6 | `WebAnNinh` (Node.js, gói `mssql`/`tedious`) | 20 | Đổi sang `pg`; **phải cùng thời điểm** với app ghi vào CSDL dùng chung |
| — | `Adam60XXDIO` | 0 | Không dùng SQL Server, không cần chuyển |
| — | `TuKyThuat\*` | — | Bản cũ của CanhBao; chỉ chuyển nếu còn dùng |

---

## 10. Việc cần quyết định / xác nhận trước khi bắt đầu

1. Có được dịch ngược/tái hiện hành vi `SilverSea.DatabasesX64.dll` không (bản quyền DLL).
2. Có cần chạy song song SQL Server + PostgreSQL lâu dài (cấu hình `databaseType`) hay cắt hẳn?
3. Dung lượng thực tế CSDL và bảng sự kiện lớn nhất.
4. Chương trình nào khác đọc/ghi cùng CSDL này (mục 0.4).
5. Môi trường triển khai thật: số máy, điểm triển khai, hệ điều hành, có sẵn quyền cài PostgreSQL không.
6. Khung thời gian dừng hệ thống cho phép khi cắt chuyển.
7. Mức chấp nhận khi quay lui (thời gian, mất dữ liệu tối đa).
8. **"Một bảng event"** hiểu là *mỗi loại event một bảng partition* (6 bảng cha, mục 3A), hay *đúng một bảng duy nhất cho mọi loại event* (khi đó phải gom cột chung và đưa phần riêng vào cột `jsonb`, làm đổi nhiều code hơn)?
9. Với `ID` sự kiện cũ: dùng cách A (đánh số lại) hay B (giữ nguyên)? (mục 3A.5)
10. Dữ liệu event giữ bao lâu (để đặt chính sách `DETACH/DROP` partition)?
11. Lý do chuyển và tiêu chí thành công (mục 0) đã được chủ dự án thống nhất chưa?
12. Chấp nhận kiến trúc connection ở mục 2.6 (pool theo từng lời gọi) không? Có chỗ nào ứng dụng giữ transaction/trạng thái trên một connection xuyên nhiều lời gọi không (cần rà ở bước 0.9)?
13. Phương án quay lui: chấp nhận mất dữ liệu phát sinh sau cắt chuyển, hay cần xuất ngược/ghi kép (ràng buộc việc chọn A/B ở câu 9)?
14. Xác nhận phạm vi (mục 2.7): chỉ viết lại SQL, giữ logic và tên bảng/cột, không thêm tầng service/repository; chỉ `EventTables` + `DbHelper` là mã mới. Còn muốn chạy song song SQL Server/PG qua `databaseType` (mục 2.2) hay cắt hẳn sang PG (khi đó bỏ nhánh 3.8c và lưới an toàn 1.5/1.8)?
