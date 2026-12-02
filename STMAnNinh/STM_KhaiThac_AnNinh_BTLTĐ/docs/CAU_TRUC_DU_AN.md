# Cấu trúc dự án STM_KhaiThac_AnNinh_BTLTĐ

Ghi lại hiện trạng (2026-12-02, nhánh `postgresql-migration`): phần mềm **khai thác / báo cáo an ninh** (client giám sát), WinForms .NET Framework 4.8, x64, namespace `STM_KhaiThac_AnNinh`, assembly `CMS-AIS_Client.exe`. Dùng chung CSDL PostgreSQL với Avigilon (nhận dạng), CanhBao Server/Client và WebAnNinh.

## 1. Thư mục gốc

```
STM_KhaiThac_AnNinh_BTLTĐ\
  STM_ANNINH_BaoCaoDEV.sln       1 project: STM_ANNINH_BaoCao
  FaceRecognition\               project chính (STM_ANNINH_BaoCao.csproj) - toàn bộ mã nguồn ứng dụng
  References\                   DLL thư viện ngoài (Release_X64, FFmpeg...), tham chiếu bằng HintPath
  packages\                     gói NuGet đã restore (không đưa vào git)
  NCR3\, *.nrproj               cấu hình bộ làm rối mã
  docs\                         tài liệu (KE_HOACH_CHUYEN_POSTGRESQL.md, tệp này)
  SampleFile\                 file mẫu: BaoCaoBienSo/BaoCaoKhuonMat.xlsx (mẫu xuất Excel, được copy ra cạnh exe), FileMau_*.xlsx (gửi khách)
  logo, icon
```

## 2. Project chính `FaceRecognition\`

```
Program.cs            điểm vào: chạy 1 bản duy nhất (Mutex), kiểm tra quyền Admin, giấy phép, đọc cấu hình, kiểm tra kết nối DB
                      (lỗi -> form frmCauHinhPostgreSQL, thử lại), chạy MainForm; tham số --migrate chỉ nâng cấp CSDL rồi thoát
Configuration.cs      LỚP TRUNG TÂM, chia thành partial class. File này là lõi: trường tĩnh, cấu hình kết nối DB,
                      khởi tạo, Try, thiết bị (bộ IO, tủ kỹ thuật, máy tính giám sát)
Config\               phần còn lại của Configuration, theo chức năng:
  Configuration.Settings.cs   camera (8 camera nạp bằng vòng lặp) + file cài đặt ứng dụng
  Configuration.Options.cs    tùy chọn (tbl_options), thông tin đơn vị, file cấu hình CSDL (đọc/ghi)
  Configuration.Rbac.cs       người dùng, vai trò, quyền, mật khẩu (PBKDF2)
  Configuration.DoiTuong.cs   nhân viên/đối tượng, điểm giám sát, lịch mở cửa, xe
  Configuration.Media.cs      ảnh, video, thư mục lưu ảnh, ổ đĩa
  Configuration.Ui.cs         âm thanh, đặt giá trị control an toàn luồng
  Configuration.Services.cs   mã hóa khóa API/Elasticsearch, video View100, MQTT
Enums.cs              chỉ còn các enum
Models\               DTO tách theo nhóm: CauHinhJson, AiKhuonMat, AiCanhBao, BienSo, MqttMessages
StaticPool.cs         trạng thái toàn cục: ngôn ngữ, giấy phép, màu giao diện, ghi log
PrintDGV_Direct_ThongKe.cs   in lưới dữ liệu

Pg\                   LỚP TRUY CẬP POSTGRESQL (độc lập, copy từ Avigilon/Server)
  Db.cs               Npgsql + Dapper: Query/Scalar/Execute/GetTable/InTransaction (+ Async), sự kiện Error để ghi log
  PgOptions.cs, PgSetup.cs   chuỗi kết nối, khởi tạo Npgsql
  Migrator.cs         migrate theo version, module 'khaithac' (khóa tư vấn, checksum, 1 giao dịch)
  Crud\               EntityMap/EntityRepository: CRUD chung theo thực thể

Repository\           TẤT CẢ SQL NẰM Ở ĐÂY (form không viết SQL)
  Repositories.cs     gom các repository: Log, Employee, Vehicle, DoorSchedule, MonitoringPoint, Camera...
  RbacRepository.cs   người dùng / vai trò / quyền (tbl_users, tbl_roles, tbl_permissions...)
  PasswordHasher.cs   băm mật khẩu PBKDF2-SHA256 (tbl_users.login là chữ thường, tbl_users.password là chuỗi băm)
  ReportRepository.cs truy vấn báo cáo sự kiện/nhật ký/chấm công; trả DataTable với TÊN CỘT CŨ
  LegacyColumns.cs    ánh xạ tên cột cũ (tiếng Việt) <-> cột mới (snake_case); chỉ tên trong bảng này được vào SQL
  EventRepository.cs, KhaiThacRepositories.cs (camera, file ghi hình VMS), ConfigRepository.cs (tbl_options, thông tin đơn vị)
  CabinetRepositories.cs, CabinetEntities.cs, CabinetMap.cs   tủ kỹ thuật, máy tính giám sát, bộ IO (chỉ đọc)
  Entities.cs, RepoMap.cs    bản ghi (record) <-> đối tượng giao diện (NhanVien, Vehicle, User...)

Migrations\           script SQL nhúng vào exe (V001 file ghi hình, V002 thông báo, V003 gộp đăng nhập web/app)
MQTT\                 MqttServer, MqttClient_Subscriber/Publisher: nhận cảnh báo AI/thiết bị theo thời gian thực
ObjectClass\          đối tượng nghiệp vụ + Collection (User, Role, NhanVien, Vehicle, DiemGS, LichMoCua, TuKyThuat...)
ObjectControl\        control tự vẽ: panelKhuonMat/AnNinh/BienSo, CameraControl, MayTinhControl_Client, TuKyThuatControl_Client...

Form* \  (theo chức năng, mỗi form = .cs + .Designer.cs + .resx [+ .vi/.en-US.resx])
  FormGiaoDien\       MainForm (menu chính, ~2.350 dòng), frmHome, hộp thoại chung
  FormHeThong\        đăng nhập, người dùng, vai trò, đổi mật khẩu, ma trận quyền
  FormThietLapCauHinh\ frmOption, frmCauHinhPostgreSQL, frmCauHinhThongBao (email/Zalo), frmEmail/SMS/IODevice/ImageSetting
  FormDuLieu\         danh sách đối tượng (người/xe cần chú ý), điểm giám sát, lịch mở cửa, import, xem camera 1/4/9/16
  FormBaoCao\         báo cáo khuôn mặt/biển số/an ninh/đối chiếu/cập nhật/log + màn hình giám sát trực tiếp, trạng thái thiết bị
  FormBaoCaoKhac\     tổng hợp, bản đồ số, phân tích video, tìm người tiếp xúc
Resources\            ảnh/icon/âm thanh nhúng        Properties\   AssemblyInfo, Settings
```

Lưu ý: csproj kiểu cũ, file mới phải được thêm tay vào `STM_ANNINH_BaoCao.csproj` (`<Compile Include=...>`).

## 3. Luồng dữ liệu

```
Form (FormXxx) --> Configuration (bộ nhớ đệm + nghiệp vụ) --> Repository (SQL, tham số hóa) --> Pg.Db --> PostgreSQL
                                                 \--> MQTT (cảnh báo thời gian thực)     \--> Elasticsearch/NEST (biển số, đối chiếu khuôn mặt)
                                                 \--> CSDL ghi hình ViewPro/VMS (database_Cam.config): chỉ tra file video khi bấm "Xem video"
```
- Cấu hình kết nối: `configFile\database_AnNinh.config` (tài khoản/mật khẩu mã hóa), ghi bằng `Configuration.SaveDatabaseConfigFile`.
- Quyền: theo vai trò (`tbl_roles` -> `tbl_role_permissions`), mã quyền dạng `employee.update`; module của app: `common`, `giamsat`.
- Sự kiện: khuôn mặt ở `tbl_face_events`, cảnh báo AI (đám đông, vùng cấm, khói lửa, đánh nhau, ngã, vũ khí, che camera) chung `tbl_events` phân biệt bằng `event_type`; cả hai là bảng cha partition theo tháng (`event_time`), truy vấn theo khoảng thời gian chứ không theo tên bảng tháng.
- Thông báo email/Zalo: form chỉ cấu hình và xếp hàng (`tbl_notify_*`); việc gửi do CMS-AIS (Avigilon) trên máy được chọn.

## 4. Phụ thuộc chính (NuGet)
Npgsql + Dapper (DB), MQTTnet, NEST/Elasticsearch.Net, CefSharp (trình duyệt nhúng), GMap.NET (bản đồ), LiveCharts, EPPlus (Excel), iTextSharp (PDF), Serilog (log), SSH.NET, RestSharp, Newtonsoft.Json, FontAwesome.Sharp, RJControls. Thư viện nội bộ SilverSea.* (đăng ký giấy phép, video, IO, CryptorEngine) nằm ở `References\`.

## 5. Đánh giá
**Hợp lý**
- Tách lớp dữ liệu rõ: `Pg` (kết nối) -> `Repository` (toàn bộ SQL, tham số hóa, danh sách cột/bảng cố định chặn SQL injection) -> form không viết SQL.
- Migrate có version, module riêng (`khaithac`), không giẫm lên Avigilon/CanhBao dùng chung DB.
- Form chia theo chức năng; dữ liệu bảng cũ giữ tên cột cũ nên form báo cáo ít phải sửa.
- `Configuration` và DTO đã được tách file theo chức năng (không đổi logic).

**Đã dọn (2026-12-02):** bỏ project `DatabaseConfig` (SQL Server) và các file nén thừa; xóa 2 DTO cũ không dùng (`KetQuaObjectAI_old2`, `KetQuaKhuonMat_old`); tách `Enums.cs` và `Configuration.cs`; gộp 8 khối nạp camera giống hệt thành vòng lặp; bỏ 2 dòng `using` thừa.

**Còn lại, cố ý chưa làm (rủi ro cao hoặc cần quyết định)**
1. `Configuration` vẫn là một lớp (partial) giữ bộ đệm + nghiệp vụ; chuyển thành các service riêng cần sửa mọi form gọi `MainForm.configs.X`. Làm dần theo từng chức năng khi có việc sửa.
2. Form lớn 1.000-2.800 dòng (frmBCBienSo, MainForm, frmBCKhuonMat...) trộn giao diện và nghiệp vụ; chưa có test nên không tách hàng loạt.
3. Gói NuGet `EntityFramework`, `System.Data.SqlClient`, `System.Data.SQLite*` không còn được mã nguồn dùng nhưng chưa gỡ: các DLL SilverSea.* ở `References\` có thể phụ thuộc; chỉ gỡ sau khi chạy thử đầy đủ.
4. `MayTinhControl_Client`, `TuKyThuatControl_Client` copy từ CanhBao Client (mỗi project một bản, theo chủ trương độc lập), dễ lệch nhau.
5. Collection kiểu `CollectionBase` trong `ObjectClass`; nên chuyển `List<T>` khi sửa từng nơi.

## 6. Quy ước khi sửa
- Thêm bảng/cột: viết script `Migrations\Vnnn__ten.sql`, nhúng vào csproj (LogicalName `Migrations.Vnnn__ten.sql`), chạy `CMS-AIS_Client.exe --migrate`; không sửa script đã áp dụng.
- Truy vấn mới: thêm vào `Repository\`, tên cột lấy từ `LegacyColumns`, giá trị luôn là tham số.
- Không ghi mật khẩu/khóa vào code; mật khẩu người dùng chỉ ở dạng băm.
