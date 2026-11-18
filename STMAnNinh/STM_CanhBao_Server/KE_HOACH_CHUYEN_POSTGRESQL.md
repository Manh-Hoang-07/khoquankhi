# Kế hoạch chuyển STM_CanhBao_Server từ SQL Server sang PostgreSQL

Soạn 2026-11-18, dựa trên code hiện tại của `STM_CanhBao_Server` và tài liệu/DDL của `STM_AnNinh_Chay_KM_Avigilon` (đã chuyển xong: `KE_HOACH_CHUYEN_DB.md`, `DB_CAU_TRUC_POSTGRESQL.md`, thư mục `Database/`).

**Nguyên tắc chốt:** dùng chung DB PostgreSQL với Avigilon (`dbstmanninh_test`, sau này là DB thật). Không tạo schema riêng; dùng tên bảng/cột mới của Avigilon.

## 1. Hiện trạng STM_CanhBao_Server
- WinForms .NET Framework 4.8, `x86`, ~15k dòng. Phần chạm DB gọn: **8 file, ~84 chỗ**.
- Kết nối qua `SilverSea.Databases.SqlServerConnection` (DLL đóng, giao diện `IConnection`): `Configuration.connectionDD` (`Configuration.cs:75`), mở ở `MainForm.cs:39-45`, kiểm tra/mở lại ở `MainForm.cs:286-291`.
- `Connection.cs` (OleDb/Jet `.mdb`) không còn nơi nào dùng (đã grep) → xóa.
- `database.config` đọc ở `Configuration.cs:100+` (server/database/username/password mã hóa `CryptorEngine`), khớp định dạng Avigilon.
- Không dùng ORM, toàn bộ là SQL ghép chuỗi (có `N'...'`, `top(1)`, ngày `'" + DateTime.Now + "'` phụ thuộc văn hóa máy).

### Bảng đang dùng → bảng đích (đã có sẵn trong `Database/02_tables.sql`)
| Bảng cũ | Bảng đích | Nơi dùng trong code |
|---|---|---|
| `tblTuKyThuat` | `tbl_technical_cabinets` | `Configuration.cs` LoadTuKyThuat/Add/Edit/Delete + `LoadTuKyThuat` thứ 2 (dòng ~586, 655, 682, 706, 727) |
| `tblMayTinhGiamSat` | `tbl_monitored_computers` | `Configuration.cs` (~798-919), `MayTinhControl.cs:274` |
| `tblCanhBaoTu` | `tbl_cabinet_alerts` | insert `TuKyThuatControl.cs:748`, báo cáo `frmBaoCaoCanhBao.cs:459` |
| `tblCanhBaoMayTinh` | `tbl_computer_alerts` | insert `MayTinhControl.cs:204`, báo cáo `frmBaoCaoCanhBao.cs:633` |
| `tblUser` | `tbl_users` + `tbl_user_roles` + `tbl_roles` + `tbl_role_permissions` | `Configuration.cs:1009-1227`, `frmLogin`, `frmUser(s)`, `frmDoiMatKhau`, `MainForm.cs:125-184,320,425,438` |
| `tblCommandString` | `tbl_command_strings` | chỉ trong nhánh `update top (1)` ở `Configuration.cs:315-318` (không câu lệnh nào của app sinh ra chuỗi đó → code chết) |

Trigger "giữ 50 000 dòng cuối" của hai bảng cảnh báo đã có trong `Database/04_triggers.sql` → không phải làm lại.

### Phát hiện cần xử lý
1. **Lỗi sẵn có:** `MayTinhControl.cs:204` ghi cột `IDMayTinh`, nhưng bảng `tblCanhBaoMayTinh` chỉ có `IPMayTinh` → insert này đang lỗi trên SQL Server. Khi chuyển sang `computer_ip` sẽ tự hết lỗi; cần báo cho người dùng biết cảnh báo máy tính trước đây không được lưu.
2. `LoadTuKyThuat` dùng `Convert.ToInt32(dtr["InputIOBaoDong3"].ToString())` không kiểm NULL (bảng gốc cho phép NULL) → dễ ném lỗi; sửa khi viết lại.
3. Code ghi cảm biến 1-5, DB có `alarm_unit1..6` → thêm đọc/ghi cột 6 hoặc để NULL (ghi rõ quyết định).
4. Quyền người dùng ở app này chỉ dùng 3 cờ: `QuanLyNguoiDung`, `CauHinhHeThong`, `BaoCaoLog`. `AddUser` đang suy ra `IdNhomUser = 0` nếu đủ 3 quyền, ngược lại 1; `DeleteUser` chặn xóa `IdNhomUser == 0` hoặc login `admin`. Logic này không còn đúng khi dùng RBAC chung.
5. `STM_CanhBao_Server` là `x86` và dùng `packages.config` kiểu cũ. Npgsql và Dapper thêm qua NuGet; chọn bản Npgsql ít DLL phụ trên .NET Framework 4.8 (xem mục 2b), không dùng bước chép DLL thủ công như Avigilon.

## 2. Các dự án khác đụng cùng bảng (đổi tên là thay đổi phá vỡ → làm đồng bộ)
| Dự án | File | Việc |
|---|---|---|
| `STM_CanhBao_Client` | `Configuration.cs`, `frmBaoCaoCanhBao.cs` | cùng bảng, cần chuyển cùng đợt (gần như bản sao của Server) |
| `STM_Monitor_MayTinh` | `Configuration.cs`, `MainForm.cs` | **ghi** trạng thái CPU/RAM/... vào `tblMayTinhGiamSat` mỗi vài giây; Server đọc lại với điều kiện `ThoiGianUpdate >= now-10s` → bắt buộc chuyển cùng Server, nếu không Server báo mất kết nối |
| `STM_KhaiThac_AnNinh_BTLTĐ` | `Configuration.cs`, `FormBaoCao/frmBaoCaoCanhBao.cs` | đọc bảng cảnh báo cho báo cáo |
| `QuetAnNinh/*` | bản sao cũ của các dự án trên | xác nhận còn dùng không; nếu không thì bỏ qua |
| `WebAnNinh` | (chưa kiểm) | grep thêm nếu có đọc các bảng này |

## 2b. Thư viện truy cập PostgreSQL mới (dùng chung, viết lại, không kế thừa `Databases.PostgreSql`)

**Mục tiêu:** một thư mục vài file `.cs`, copy sang project khác là chạy. Thư viện chỉ biết "kết nối, chạy SQL, truyền tham số, trả kết quả"; **không biết bảng nào, không chứa câu lệnh nào**. SQL và repository của từng bảng nằm ở app.

**Đóng gói:** thư mục `Pg/` gồm các file nguồn `.cs` thêm thẳng vào project (Add Existing Item). Không có `.csproj`, không DLL riêng, không đa nền (net48 là đủ). Phụ thuộc duy nhất: 2 gói NuGet `Npgsql` và `Dapper`.

| File | Nội dung | Dòng ước |
|---|---|---|
| `PgOptions.cs` | host/port/database/user/password/timeout/pool → chuỗi kết nối; hoặc nhận thẳng chuỗi kết nối | ~50 |
| `Db.cs` | lớp `Db` (+ `IDb`): mọi hàm truy vấn đồng bộ và async, giao dịch, sự kiện lỗi | ~200 |
| `PgSetup.cs` | khởi tạo một lần: Dapper `MatchNamesWithUnderscores = true`, handler `DateTime` cho `timestamp` | ~30 |

**API (đều nhận `sql` + `param` tùy chọn, param là object ẩn danh hoặc `DynamicParameters`):**
```csharp
var db = new Db(new PgOptions { Host = "...", Database = "...", User = "...", Password = "..." });
db.Ping();                                                    // true/false, kiểm tra kết nối
List<T> rows   = db.Query<T>("select * from tbl_x where id > @id", new { id = 5 });
T one          = db.QueryFirstOrDefault<T>("... limit 1", new { ... });
DataTable t    = db.GetTable("select ...", new { ... });      // cho DataGridView/báo cáo
T value        = db.Scalar<T>("insert ... returning id", new { ... });   // lấy id mới: tự viết RETURNING
int n          = db.Execute("update ... where id = @id", new { ... });
db.InTransaction(tx => { tx.Execute(...); tx.Execute(...); });          // commit nếu không lỗi, rollback nếu lỗi
await db.QueryAsync<T>(...); await db.ExecuteAsync(...);      // bản async tương ứng
```
**Quy ước:**
- Mỗi lệnh mượn kết nối từ pool của Npgsql rồi trả ngay; một `Db` dùng chung nhiều luồng được; không giữ kết nối mở.
- **Chỉ một hành vi lỗi: ném exception** (lỗi của Npgsql, không bọc). App `catch` ở nơi cần; `Db.Error` là sự kiện (sql + exception) để ghi log tập trung. Bỏ chế độ `ThrowOnError = false` kiểu cũ.
- Không tự thêm `RETURNING`, không tự quote tên bảng/cột, không hàm kiểu cũ (`GetNumberOfRecords`...).
- Cột `snake_case` ánh xạ sang thuộc tính `PascalCase` của lớp (`alert_time` → `AlertTime`).
- Đọc `database.config` + giải mã `CryptorEngine` là việc của app (đổ vào `PgOptions`), không nằm trong thư viện.

**Bỏ khỏi thư viện cũ:** `IdentifierQuoter`, `Compat`, `BulkCopy` (viết khi thật cần, theo yêu cầu), `PgException` tự chế, đa nền `net8.0`.

**Repository ở app:** mỗi nhóm bảng một lớp thường (ví dụ `CabinetRepository`, `ComputerRepository`, `AlertRepository`) nhận `Db` qua constructor; chỉ chứa SQL tham số hóa và gọi `Query/Execute`. Nhóm user/vai trò (dùng chung nhiều app vì chung DB) là một thư mục tùy chọn `Rbac/` copy kèm, chỉ phụ thuộc `Db`.

**Kiểm thử:** vài test nhỏ cho thư viện (truy vấn, tham số, giao dịch rollback, kiểu `timestamp`, ánh xạ `snake_case`) trên PG tạm; không cần `DbMigrator` hay `Tests` khổng lồ như Avigilon.

**Avigilon:** không bị động tới trong đợt này (code Avigilon đang dựa vào API cũ với ~555 chuỗi SQL). Sau khi thư viện mới ổn ở Server có thể chuyển dần Avigilon sang, nhưng là việc riêng.

## 3. Quyết định cần bạn chốt trước khi code
1. **Giao diện phân quyền ở `frmUser`:** (khuyến nghị) đổi 3 checkbox thành **combobox Vai trò** lấy từ `tbl_roles`, đúng RBAC "mỗi người 1 vai trò" của Avigilon. Phương án khác: giữ 3 checkbox và ánh xạ sang vai trò có sẵn tổ hợp `user.manage` + `system.manage` + `log_report.view` (khó khớp, dễ tạo thêm vai trò rác).
2. **Quyền cho app này:** dùng chung 3 mã `user.manage`, `system.manage`, `log_report.view`, hay thêm mã riêng (`alert.view`, `cabinet.manage`...)? Khuyến nghị: giữ 3 mã sẵn có, chưa thêm.
3. **Mật khẩu:** Avigilon vẫn lưu mã hóa đảo ngược bằng `CryptorEngine` trong `password_hash` → Server làm đúng như vậy cho đồng bộ; băm một chiều làm sau cho cả hai app cùng lúc.
4. **`tblCommandString`:** xóa nhánh `update top (1)` (khuyến nghị, vì code chết) hay giữ bằng cú pháp PG?
5. **DB nguồn thật của Server** có đúng là `DBSTMANNINH_KhoQuanKhi` (cùng DB đã migrate cho Avigilon) không, hay còn một DB `DBSTMANNINH` riêng (script `tbl*.sql` ghi cả hai tên)? Nếu riêng thì cần chạy `DbMigrator` thêm cho DB đó.
6. Có chuyển `STM_Monitor_MayTinh` và `STM_CanhBao_Client` cùng đợt này không (khuyến nghị: có, thành 3 giai đoạn ở mục 4).
7. Bản **Npgsql** cho .NET Framework 4.8: ưu tiên bản ít DLL phụ (dòng 4.1.x hoặc 6.x, sẽ thử và chốt lúc làm Giai đoạn 1), thay vì Npgsql 8 của Avigilon.
8. Không có thư mục chung: mỗi project độc lập, Server tự copy `Pg/` và `Rbac/` từ Avigilon vào project của mình (sửa riêng, không đồng bộ ngược).

## 4. Các bước thực hiện

### Giai đoạn 0 — Chuẩn bị (không sửa code)
- Chốt mục 3 và xác nhận DB nguồn/đích (hỏi người vận hành chạy Server: `database.config` thực tế).
- Đối chiếu bảng liên quan đã có đủ trong PostgreSQL chung: chạy `psql` kiểm tra `tbl_technical_cabinets`, `tbl_monitored_computers`, `tbl_cabinet_alerts`, `tbl_computer_alerts`, `tbl_users`, `tbl_roles`, trigger `trg_*_keep_last`. Số dòng sau migrate phải khớp nguồn (nguồn: `tblCanhBaoTu` 490, `tblUser` 3).
- Tạo nhánh git riêng cho Server; sao lưu DB SQL Server và PostgreSQL trước khi thử.

### Giai đoạn 1 — Hạ tầng kết nối (nhỏ, build được ngay)
1. **Lấy thư viện `Pg/`** (và `Rbac/`) từ `STM_AnNinh_Chay_KM_Avigilon\FaceRecognition` (copy sang, project độc lập), được viết khi làm gọn Avigilon (`..\STM_AnNinh_Chay_KM_Avigilon\KE_HOACH_GON_PG.md`, Bước 1); không viết lại ở đây. Thêm NuGet `Npgsql` + `Dapper` vào `STM_CanhBao.csproj` (packages.config), thêm binding redirect cần thiết trong `App.config`; thử chạy x86 thật.
2. `Configuration.connectionDD` (`IConnection`/`SqlServerConnection`) → `Db db` (chỉ một đối tượng dùng chung). Đọc `database.config` đổ vào `PgOptions`; sửa `MainForm.cs:36-58` (mở/kiểm tra bằng `db.Ping()`), `:286-291` (bỏ đóng/mở lại: pool tự lo), `:410`; bỏ `EnableMARS`, `Authentication`. Gắn `db.Error` ghi log Serilog.
3. `database.config`: giữ định dạng; `server` = `host` hoặc `host:port`, `database` = `dbstmanninh_test`, `username/password` mã hóa `CryptorEngine` (dùng `Tools\MaHoaMatKhauDB.ps1` của Avigilon). Cập nhật file mẫu `Reference\configFile\database*.config`.
4. Xóa `Connection.cs` (OleDb). Bỏ `using SilverSea.Databases` ở 4 file; bỏ tham chiếu `SilverSea.Databases.dll` nếu không còn dùng.
5. Điểm dừng: app mở được kết nối PG, báo lỗi rõ khi sai cấu hình.

### Giai đoạn 2 — Chuyển SQL cho 4 bảng nghiệp vụ
Với mỗi hàm: đổi tên bảng/cột theo `DB_CAU_TRUC_POSTGRESQL.md` (mục 4, bảng `tbl_technical_cabinets` ... `tbl_cabinet_alerts`), **dùng tham số `@ten`** thay vì ghép chuỗi (đồng thời hết SQL injection và lỗi ngày giờ theo văn hóa), bỏ `N'`, `top(1)` → `limit 1`.
1. `tbl_technical_cabinets`: `LoadTuKyThuat`, `AddTuKyThuat` (dùng `InsertAndGetId` nếu cần ID), `EditTuKyThuat`, `DeleteTuKyThuat`, `LoadTuKyThuat` thứ 2; đổi `dtr["MaTu"]` → `dtr["cabinet_code"]`, ... (có thể dùng `column_map.tsv` của `Tools/DbMigrator` để tra bảng ánh xạ). Xử lý NULL an toàn.
2. `tbl_monitored_computers`: `Load/Add/Edit/Delete` + `MayTinhControl.cs:274` (`select ... where id=@id and updated_at >= @t order by id desc limit 1`, `@t = DateTime.Now.AddSeconds(-10)`).
3. `tbl_cabinet_alerts`: insert ở `TuKyThuatControl.cs:748`; `isLoiBaoDong`/`isLoiKetNoiIP` truyền bool thật.
4. `tbl_computer_alerts`: insert ở `MayTinhControl.cs:204` → cột `computer_ip` (sửa lỗi `IDMayTinh`).
5. Báo cáo `frmBaoCaoCanhBao.cs:459,633`: `where alert_time >= @from and alert_time <= @to`, `order by cabinet_code, alert_time`; kiểm tra `dateFrom/dateTo` đang là chuỗi hay DateTime; đổi mọi `row["NgayGio"]`, `row["MaTu"]`... sang tên cột mới (grep toàn file, hai báo cáo + in `PrintDGV_Direct*`).
6. `Configuration.ExecuteCommand(IConnection, string)`: xóa hẳn, gọi `db.Execute` trong repository; xóa nhánh `update top (1)` / `tblCommandString` (theo quyết định 3.4).
7. Tách SQL ra `CabinetRepository`, `ComputerRepository`, `AlertRepository`; `Configuration` chỉ giữ danh sách trong bộ nhớ và gọi repository.
7. Điểm dừng: thêm/sửa/xóa tủ kỹ thuật và máy tính giám sát, hai báo cáo hiển thị đúng dữ liệu đã migrate.

### Giai đoạn 3 — Người dùng và phân quyền (RBAC)
1. `LoadUser`/`AddUser`/`EditUser`/`DeleteUser`/`ChangePassword` (`Configuration.cs:1009-1227`) → đọc/ghi `tbl_users` + `tbl_user_roles` (cột `login`, `password_hash`, `name`, `description`). Viết `Rbac/UserRepository` + `RoleRepository` mới trên `Db` (tham khảo logic và SQL của `STM.Data.RbacRepository` của Avigilon, không tham chiếu DLL đó); project khác cùng DB cần thì tự copy sang. `login`/`password_hash` vẫn mã hóa `CryptorEngine` (mục 3.3).
2. Nạp quyền lúc đăng nhập: vai trò → tập mã quyền; ánh xạ `user.manage`→`QuanLyNguoiDung`, `system.manage`→`CauHinhHeThong`, `log_report.view`→`BaoCaoLog` để các form và `MainForm.cs:125-184,320,425,438` không phải sửa.
3. `frmUser`: thay 3 checkbox bằng combobox vai trò (nếu chọn 3.1); bỏ suy luận `IdNhomUser = 0/1`. `DeleteUser`: chặn xóa vai trò hệ thống `admin`/login `admin` theo vai trò thay vì `IdNhomUser == 0`.
4. Không đưa bất kỳ cột quyền cũ nào trở lại; không sửa quyền riêng từng người dùng (theo quyết định đã chốt của Avigilon).
5. Điểm dừng: đăng nhập bằng 3 tài khoản đã migrate (`Admin`, `quantri`, `thanh`), kiểm đúng quyền từng người, thêm/sửa/xóa/đổi mật khẩu user, tài khoản tạo ở Server đăng nhập được ở Avigilon và ngược lại.

### Giai đoạn 4 — Dọn dẹp và kiểm tra tĩnh
- Grep đối chiếu toàn dự án để không sót tên cũ: `tbl[A-Z]`, `N'`, `top(`, `IConnection`, `SqlServerConnection`, `OleDb`.
- Đối chiếu tự động tên bảng/cột trong mọi chuỗi SQL với schema PG thật (cách đã làm ở Avigilon: 0 lỗi) và mọi `dtr["..."]` có cột tương ứng.
- Dọn `using` thừa, cập nhật README/hướng dẫn cài đặt (`Hướng dẫn cài đặt PM QL CB trạng thái thiết bị.docx`: phần cài SQL Server → PostgreSQL).

### Giai đoạn 5 — Kiểm thử (máy có VS, PostgreSQL bản sao)
Ghi chú: máy này không có MSBuild .NET Framework, cần build bằng Visual Studio.
| Chức năng | Cách kiểm |
|---|---|
| Kết nối | sai mật khẩu/host → thông báo lỗi, không treo; PG dừng giữa chừng → tự mở lại (`MainForm.cs:286`) |
| Tủ kỹ thuật | thêm/sửa/xóa; ghi cảnh báo mất kết nối IP và báo động; xuất hiện dòng trong `tbl_cabinet_alerts` |
| Máy tính giám sát | chạy kèm `STM_Monitor_MayTinh` bản PG; trạng thái cập nhật; ngắt Monitor >10s → ghi `tbl_computer_alerts` |
| Báo cáo | lọc theo khoảng ngày, theo tủ, sắp xếp; in; dữ liệu cũ 490 dòng hiển thị đủ |
| Trigger | chèn >50 000 dòng thử trên bản sao → chỉ còn 50 000 dòng cuối |
| Người dùng | như giai đoạn 3; chặn xóa admin |
| MQTT | `isDaySuKienLenMQTT` bật: bản tin gửi đúng, client nhận (không đổi, chỉ kiểm hồi quy) |
| Chạy ngầm/mutex | mở 2 bản → thông báo đang chạy (không đổi) |

### Giai đoạn 6 — Các dự án đi kèm
- `STM_Monitor_MayTinh`: đổi ghi `tbl_monitored_computers` (cùng kỹ thuật như Giai đoạn 1-2).
- `STM_CanhBao_Client`: áp dụng lại bộ thay đổi của Server (hai dự án gần giống nhau, có thể sao chép các file đã sửa rồi so sánh).
- `STM_KhaiThac_AnNinh_BTLTĐ`: đổi riêng truy vấn bảng cảnh báo trong `FormBaoCao/frmBaoCaoCanhBao.cs`, `Configuration.cs` (nếu đã có bản PG của dự án này thì chỉ đối chiếu).

### Giai đoạn 7 — Triển khai
1. Hẹn khung giờ dừng: dừng mọi app đọc/ghi các bảng trên (Server, Client, Monitor, BTLTĐ) vì bảng cũ đã đổi tên.
2. Sao lưu SQL Server và PG; chạy lại `DbMigrator` cho dữ liệu phát sinh sau lần migrate trước (cảnh báo tủ/máy mới, tài khoản mới).
3. Cập nhật `database.config` từng máy (`MaHoaMatKhauDB.ps1`), chép bản build mới + DLL Npgsql.
4. Bật lần lượt: Monitor → Server → Client; theo dõi `logs\` và `tbl_*_alerts`.
5. Rollback: giữ SQL Server nguyên bản ít nhất vài ngày, giữ bản build cũ; muốn lùi chỉ cần trả `database.config` và exe cũ (dữ liệu phát sinh trong lúc chạy PG sẽ không có ở SQL Server — nêu rõ với người vận hành).

## 5. Rủi ro
- Đổi tên bảng là thay đổi phá vỡ: Monitor/Client/BTLTĐ phải cùng đợt (mục 2).
- SQL ghép chuỗi dễ sót tên cũ → bắt buộc bước đối chiếu tự động ở Giai đoạn 4.
- Hành vi lỗi: thư viện mới luôn ném exception; các `catch` hiện nuốt lỗi, nên phải ghi log qua `db.Error` và trong `catch` để không "chạy mà không ghi gì" (như lỗi `IDMayTinh` hiện tại). Việc ném lỗi thay vì trả null/false làm các chỗ đang nuốt lỗi lộ ra, cần rà từng `catch` ở Giai đoạn 2.
- Npgsql bản cũ trên .NET Framework 4.8/x86 cần thử thực tế ở Giai đoạn 1 trước khi viết tiếp.
- Cảnh báo cũ trong `tblCanhBaoMayTinh` có thể rỗng vì lỗi `IDMayTinh`; đừng xem là lỗi migrate.
- Dữ liệu NULL ở các cột số của `tbl_technical_cabinets` (`alarm_unit*_input_io`) → kiểm khi chuyển kiểu.
- Mật khẩu vẫn đảo ngược được (chung với Avigilon), chấp nhận tạm thời.

## 6. Ước lượng
| Giai đoạn | Công |
|---|---|
| 0-1 chuẩn bị + thư viện `Pg/` + test + kết nối | 1-1,5 ngày |
| 2 bốn bảng nghiệp vụ + báo cáo | 1-1,5 ngày |
| 3 RBAC + frmUser | 1 ngày |
| 4-5 dọn dẹp + kiểm thử | 1-1,5 ngày |
| 6 Monitor/Client/BTLTĐ | 1-1,5 ngày |
| 7 triển khai | 0,5 ngày |
| **Tổng** | **~5-6 ngày** (Server riêng: ~3,5-4 ngày) |
