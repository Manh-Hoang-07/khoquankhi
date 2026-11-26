# Kế hoạch chuyển DB SQL Server → PostgreSQL (STM An Ninh, kho quân khí)

Cấu trúc đích chi tiết: `DB_CAU_TRUC_POSTGRESQL.md`. DDL: thư mục `Database/` (01_rbac, 02_tables, 03_partitions, 04_triggers).
DB nguồn: SQL Server `DBSTMANNINH_KhoQuanKhi`. Đích: PostgreSQL `dbstmanninh_test`.

## 1. Đã chốt
- Tên bảng `tbl_<số_nhiều>`, cột `snake_case`. `tblNhanVien` → `tbl_employees`, `tblDiemGS` → `tbl_monitoring_points`.
- Phân quyền theo RBAC: `tbl_users`, `tbl_roles`, `tbl_permissions`, `tbl_role_permissions`, `tbl_user_roles` (thay `tblUser` + `tblNhomUser`).
- Sự kiện: mỗi loại một bảng (`tbl_face_events`, `tbl_crowd_events`, `tbl_restricted_area_events`, `tbl_fight_events`, `tbl_fire_smoke_events`, `tbl_fall_events`), mỗi bảng `PARTITION BY RANGE (event_time)`. Không còn bảng theo tháng do app tự tạo.
- Bảng tạm giữ riêng từng loại, không partition (`tbl_temp_*_events`).
- Kiểu: `datetime` → `timestamp`, `nvarchar` → `varchar`/`text` (cột JSON để `text`), `bit` → `boolean`, `image` → `bytea`.

## 2. Hiện trạng DB nguồn (đọc 2026-11-17)
- Sự kiện: các bảng tháng khuôn mặt/AI đều 0 dòng → không phải migrate dữ liệu sự kiện.
- Dữ liệu có thật: `tblUser` 3, `tblNhomUser` 1, `tblDiemGS` 17, `tblDiemGiamSat` 10, `tblLichMoCua` 2, `tblLog` 3, `tblOption` 1, `tblCompanyInfo` 1, `tblCommandString` 2646, `tblCanhBaoTu` 490.
- Không có khóa ngoại. 3 trigger (giữ số dòng cuối của `tblRecGhiHinh`, `tblCanhBaoTu`, `tblCanhBaoMayTinh`).
- Code C# thực tế chỉ dùng 9 bảng + 6 họ bảng sự kiện; còn lại là bảng của module khác dùng chung DB.
- `tblEvent_yyyy_MM` có 73 cột (code ghi ~45): thêm cột emotion, kính, khẩu trang, chất lượng ảnh, kiểm duyệt. Đã đưa vào DDL.

## 3. Các bước thực hiện
1. **Chốt điểm còn mở** (mục 4).
2. **Tạo schema PostgreSQL:** chạy `Database/*.sql`, và viết DDL cho các bảng còn lại theo `DB_CAU_TRUC_POSTGRESQL.md` (options, company_infos, logs, employees, vehicles, door_schedules, monitoring_points, temp_*, nhóm module khác nếu giữ). Gọi `SELECT fn_create_all_event_partitions(12);`. Chạy trước trên bản sao.
3. **Script migration** SQL Server → PostgreSQL (kèm rollback), chỉ cho bảng có dữ liệu:
   - `tblNhomUser`/`tblUser` → `tbl_roles`/`tbl_users`/`tbl_user_roles`/`tbl_role_permissions` (dịch cột boolean và chuỗi `Xem=True;Them=True;...` sang mã quyền).
   - `tblDiemGS` + `tblDiemGiamSat` → `tbl_monitoring_points` (gộp, bỏ `tblDiemGiamSat`).
   - `tblOption`, `tblCompanyInfo`, `tblLichMoCua`, `tblLog` và các bảng module khác nếu giữ.
   - Ép kiểu: `KinhDo`/`ViDo`/`SoNguoi` từ nvarchar sang số; kiểm tra các cột JSON hợp lệ trước khi vào `jsonb`.
   - Giữ id cũ bằng `OVERRIDING SYSTEM VALUE`, rồi `setval` cho sequence.
   - Trigger: chuyển 3 trigger sang plpgsql hoặc job dọn định kỳ (nếu giữ các bảng đó).
4. **Sửa code C#** (project `FaceRecognition`):
   - Đổi tên bảng/cột trong ~140 câu SQL: `Configuration.cs`, `ucCamera.cs`, `MainForm.cs`, các form `FormDuLieu*`, `RESTServer.cs`, `NodeJSServer.cs`, `AIServer.cs`.
   - `dtr["..."]` trong `LoadOptions`/`LoadCompanyInfo` và các ObjectClass (Dapper `MatchNamesWithUnderscores = true` hoặc map thủ công).
   - Sự kiện: bỏ ghép tên bảng theo tháng (`"tblEvent…_" + ToString("yyyy_MM")` ở `ucCamera.cs`, `MainForm.cs:1292`, `frmHienAnhGomNhom.cs:54`, `frmTTXuLyKhuonMat.cs:38`, `ThongTinKhuonMatGiong.cs`, `ThongTinKhuonMatKhac.cs`), `INSERT INTO tbl_<loại>_events`, xóa `TaoBangSQL` (`Configuration.cs:541-547`) và các file `taobangsql_*.txt`, `UPDATE` kèm `event_time`.
   - RBAC: nạp quyền lúc đăng nhập vào `currentUser.Permissions`; thay ~40 chỗ `.Contains("Sua=True")`, `user.QuanLyNguoiDung`, `user.CauHinhHeThong` bằng `Has("employee.update")`...; sửa `frmUsers`, `frmUser`, `frmNhomUser` thành quản lý user/role/quyền.
   - Sửa cú pháp SQL Server còn sót (`N'..'`, `top(1)`, `order by` trong `DELETE`), nên chuyển sang tham số `@ten` để tránh SQL injection.
   - Dọn code bãi xe cũ (`tblEvent_Oto`, `tblEvent_Xemay_DiBo`, không có trong DB).
5. **Kiểm thử** trên bản sao: đăng nhập từng vai trò, thêm/sửa/xóa nhân viên, ghi từng loại sự kiện (kiểm tra partition), báo cáo, import Excel, REST API.
6. **Triển khai:** sao lưu DB, chạy migration, cập nhật đồng bộ các project dùng chung DB (web, AI server, tool `DatabaseConfig`) vì đổi tên là thay đổi phá vỡ tương thích; giữ rollback sẵn sàng.

## 4. Điểm còn mở
1. Nhóm bảng của module khác (`tbl_cabinet_alerts`, `tbl_technical_cabinets`, `tbl_monitored_computers`, `tbl_command_strings`, `tbl_recordings`, `tbl_file_deletions`, `tbl_video_logs`, `tbl_plate_video_logs`, `tbl_temp_snapshot_events`): giữ, đổi tên hay bỏ; cần chủ các module đó xác nhận.
2. ĐÃ CHỐT: RBAC thuần, quyền theo vai trò, không có quyền riêng từng người dùng.
3. Mật khẩu: nguồn mã hóa đảo ngược bằng `CryptorEngine`; giải mã rồi băm một chiều (bcrypt/argon2) lúc migrate, hoặc buộc đặt lại mật khẩu.
4. Tách quyền `vehicle.*`, `monitoring_point.*`, `door_schedule.*` khỏi `employee.*` hay không.
5. Siết `NOT NULL`/`DEFAULT` sau khi migrate (hiện giữ NULL như nguồn).

## 5. Rủi ro
- Đổi tên là thay đổi phá vỡ: mọi project đọc cùng DB phải cập nhật cùng lúc.
- SQL nối chuỗi dễ sót khi đổi tên; nên có test hoặc grep đối chiếu toàn bộ tên cũ sau khi sửa.
- Ép kiểu `nvarchar → số` và JSON có thể lỗi ở dòng dữ liệu bẩn; chạy thử migration trên bản sao trước.

## 6. Tiến độ (cập nhật 2026-11-17)

### Đã xong và kiểm thử được (PostgreSQL 18 tạm, không đụng DB thật)
- `Database/01..04_*.sql`: schema 31 bảng + RBAC + partition + trigger, chạy liền mạch.
- `Tools/DbMigrator`: chép dữ liệu SQL Server → PostgreSQL, số dòng khớp ở mọi bảng. User có quyền riêng khác nhóm (`thanh`) được giữ bằng một vai trò riêng `legacy_user_<id>` (mỗi người dùng đúng 1 vai trò).
- Kiểm tra tự động: mọi tên bảng/cột trong các câu SQL của code C# đối chiếu với cột thật trong PostgreSQL: 0 lỗi; mọi `dtr["..."]` đều có cột tương ứng (trừ form sinh viên cũ); cú pháp C# của 13 file đã sửa hợp lệ (Roslyn).

### Đã sửa trong code C# (project `FaceRecognition`) – CHƯA build/chạy thử
- (Đã thay bằng `PgDb` — xem mục "Làm gọn lớp PG" bên dưới.) `Configuration` dùng `Db` (hàm bọc bắt lỗi, trả false/null cho giao diện), bỏ `net start MSSQL...`, tự bật dịch vụ `postgresql*` nếu DB ở máy này; `ExecuteCommand(..., ref id)` dùng `RETURNING id`.
- ~555 chuỗi SQL đổi tên bảng/cột + bỏ tiền tố `N'`; ~300 chỗ `dtr["..."]` đổi tên cột; ngày giờ trong SQL luôn định dạng ISO (`yyyy-MM-dd HH:mm:ss`) thay vì phụ thuộc văn hóa máy.
- Sự kiện: bỏ ghép tên bảng theo tháng (`tbl_face_events`, `tbl_crowd_events`, ...); xóa `TaoBangSQL`, thay bằng `select fn_create_all_event_partitions(12)`; `select top 1` → `limit 1`; xóa code bãi xe cũ (`tblEvent_Oto`...).
- RBAC: viết lại khối user/nhóm trong `Configuration` (đọc/ghi `tbl_users`, `tbl_roles`, `tbl_role_permissions`, `tbl_user_roles`), giữ các lớp `User`/`NhomUser` và các trường quyền kiểu cũ nên các form không phải đổi; **mỗi người dùng đúng 1 vai trò và quyền đi theo vai trò, không chỉnh riêng từng người dùng** (form Người dùng chỉ hiển thị quyền, sửa quyền ở form Vai trò); giao diện đổi "Nhóm người dùng" thành "Vai trò"; thêm `DeleteUsersOfGroup`, `MoveUsersToGroup` cho `frmXoaNhomNguoiDung`.

### Lưu ý / rủi ro cần xử lý khi build
- Phải build và chạy thử bằng Visual Studio (máy này không có MSBuild .NET Framework). Thư viện Npgsql 8 trên .NET Framework 4.8 có thể cần binding redirect.
- `longitude/latitude/person_count` giữ `varchar` như nguồn vì app ghi chuỗi (`person_count` dạng "3/10", tọa độ ghi bằng `double.ToString()` theo văn hóa máy).
- Truy vấn theo `ID` trên bảng sự kiện partition sẽ quét mọi partition (PK là `(id, event_time)`); chấp nhận được với ~12–24 partition, nên thêm `event_time` vào điều kiện khi có thể.
- `RESTServer.cs` (nhận câu SQL mã hóa từ máy trạm, `Replace("tblEvent", ...)`) và các form biển số/sinh viên cũ (`frmThongTinSinhVien`, `frmRevenuesReport`, nhánh `loaiBaoCao 9–11`) không thuộc DB này: chưa đổi; máy trạm gửi SQL kiểu cũ cần cập nhật riêng.
- Tool `DatabaseConfig` (quản trị SQL Server) đã xóa; `database.config` (server/DB/user/mật khẩu) cần trỏ sang PostgreSQL: `server` = `host` hoặc `host:port`, `username`/`password` vẫn mã hóa `CryptorEngine`.
- Mật khẩu vẫn mã hóa đảo ngược bằng `CryptorEngine` (cột `password_hash` chỉ là tên); băm một chiều để làm sau.

### Còn lại
1. Build bằng Visual Studio, sửa lỗi biên dịch nếu có, chạy thử: đăng nhập, quản lý user/nhóm/quyền, nhân viên, xe, điểm giám sát, lịch mở cửa, báo cáo, ghi từng loại sự kiện.
2. Chạy schema + `DbMigrator` trên `dbstmanninh_test` thật (cần tài khoản PostgreSQL).
3. Chốt các điểm mở ở mục 4.

### Làm gọn lớp PostgreSQL (2026-11-18, chi tiết: `KE_HOACH_GON_PG.md`)
- Bỏ project `Databases.PostgreSql` và `STM.Data`, xóa `DatabaseConfig`. Thay bằng thư mục nguồn trong `FaceRecognition\`: `Pg\` (Db, PgOptions, PgSetup, Crud), `Rbac\` (RbacRepository), `Data\` (Entities, Repositories). Mỗi project độc lập, không có thư mục chung: project khác cần thì tự copy `Pg\`, `Rbac\` sang.
- NuGet: Npgsql 8.0.8 + Dapper 2.1.35 (+ phụ thuộc) qua `packages.config`; bỏ target chép DLL.
- Lỗi DB nay luôn ném exception; `Configuration` giữ các hàm bọc (`ExecuteCommand/GetTable/GetValue/Try`) trả false/null cho giao diện, nguyên nhân ghi log qua `db_Error` và `lastDbError`.
- Chưa build trong Visual Studio; test `Tests\STM.Data.Tests` biên dịch được, chưa chạy với DB thật.
- Đã gom toàn bộ SQL của form/`Configuration`/`ucCamera`/`MainForm`/`RESTServer` vào `FaceRecognition\Repository` (chi tiết: `KE_HOACH_GON_PG.md` mục 8). Biên dịch thử toàn bộ ứng dụng bằng project tạm: sạch, trừ 2 lỗi thiếu Excel Interop trên máy này.

## Cập nhật 2026-11-20: gộp sự kiện cảnh báo AI vào `tbl_events`
Xem `docs\KE_HOACH_GOP_BANG_SU_KIEN.md` (mục 13: trạng thái). Mã ghi: `EventRepository.InsertEvent/InsertTemp(EventTypes.X, ...)`; DDL: `Database\02_tables.sql`, `03_partitions.sql`; chuyển dữ liệu: Server `Migrations\V004`; xóa bảng cũ: `Database\06_xoa_bang_su_kien_cu.sql`. `Tools\DbMigrator` (SQL Server → PostgreSQL) chưa đổi đích sang `tbl_events`.
