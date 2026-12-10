# Cấu trúc thư mục và quy ước đặt tên (STM_KhaiThac_AnNinh_BTLTĐ)

Phần mềm **khai thác / báo cáo an ninh** (client giám sát), WinForms .NET Framework 4.8, x64, assembly `CMS-AIS_Client.exe`, namespace gốc `STM_KhaiThac_AnNinh`. Dùng chung CSDL PostgreSQL với Avigilon (nhận dạng), CanhBao Server/Client và WebAnNinh.

Chuẩn thư mục giống Avigilon (`STM_AnNinh_Chay_KM_Avigilon/docs/CAU_TRUC_THU_MUC.md`), chuẩn hóa ngày 2026-12-07.

## 1. Thư mục gốc

```
STM_KhaiThac_AnNinh_BTLTĐ/
├─ STM_ANNINH_BaoCaoDEV.sln      1 project: STM_ANNINH_BaoCao
├─ FaceRecognition/              project chính (STM_ANNINH_BaoCao.csproj)
├─ References/                   DLL ngoài (Release_X64, FFmpeg, SilverSea.*), tham chiếu bằng HintPath
├─ packages/                     gói NuGet đã restore (không đưa vào git)
├─ Installer/                    CMS-AIS_Client.iss (Inno Setup, dùng ..\icon.ico)
├─ SampleFile/                   BaoCaoBienSo/BaoCaoKhuonMat.xlsx (mẫu xuất Excel, chép ra cạnh exe), FileMau_*.xlsx (gửi khách)
├─ docs/                         tài liệu
├─ *.nrproj, NCR3/               cấu hình bộ làm rối mã
└─ AI_icon_KT.*, icon.*          icon
```

## 2. Cây thư mục `FaceRecognition/`

```
FaceRecognition/
├─ Program.cs · App.config · app.manifest · STM_ANNINH_BaoCao.csproj · packages.config
├─ AI_icon_KT.ico (ApplicationIcon) · baocao.json (chép ra thư mục chạy)
├─ Properties/            Resources, Settings do Visual Studio sinh
├─ Resources/             ảnh, icon nhúng vào app
│
├─ Core/                  lõi dùng chung
│  ├─ Configuration/      class Configuration (partial), mỗi nhóm việc một file
│  ├─ AppState.cs         kho cấu hình dùng chung: AppState.configs
│  └─ Enums · StaticPool (+ ComboLoc) · Win32 · PrintDGV_Direct_ThongKe
├─ Data/
│  ├─ Pg/                 thư viện kết nối PostgreSQL (giống các app khác) + Migrator
│  ├─ Repository/         toàn bộ SQL: Entities, RepoMap, các repository đọc/ghi bảng
│  └─ Migrations/         script Vnnn__ten.sql nhúng vào exe
├─ Models/                đối tượng dữ liệu (không có logic giao diện)
│  ├─ CauHinhJson.cs      DTO cấu hình, kết quả, lựa chọn (nhiều class nhỏ)
│  ├─ AI/                 AiKhuonMat, AiCanhBao: dữ liệu nhận/gửi máy chủ AI
│  ├─ Results/            BienSo: bản ghi biển số lưu ElasticSearch
│  ├─ Domain/             NhanVien, Vehicle, DiemGS, DiemGiamSat, LichMoCua, TuKyThuat (+ Collection)
│  ├─ Users/              User, Role (+ Collection)
│  └─ Mqtt/               MqttMessages
├─ Integration/
│  └─ Mqtt/               MqttServer, MqttClient_Subscriber/Publisher: cảnh báo thời gian thực
├─ Controls/              control dùng lại được: panel*, CameraControl, MayTinhControl_Client,
│                         TuKyThuatControl_Client, CustomControl (ButtonZ, MinMaxButton...), PermissionMatrix, hộp thoại SilverSea*
└─ Forms/                 các cửa sổ, mỗi nhóm một thư mục
   ├─ Main/               MainForm, frmHome và hộp thoại chung (frmMessage, frmQuestion, frmThongBao, frmCheckbox, frmDelayStartLane)
   ├─ Admin/              đăng nhập, người dùng, vai trò, đổi mật khẩu, About
   ├─ Setup/              frmOption, frmCauHinhPostgreSQL, frmCauHinhThongBao (email/Zalo), frmEmail, frmIODevice, frmImageSetting
   ├─ Reports/            báo cáo khuôn mặt/biển số/an ninh/đối chiếu/cập nhật/log, giám sát trực tiếp, trạng thái thiết bị
   ├─ Analysis/           tổng hợp, bản đồ số, phân tích video, tìm người tiếp xúc
   ├─ Records/            dữ liệu hệ thống, điểm giám sát, lịch mở cửa, xác nhận cảnh báo, hộp thoại ThongTin*
   ├─ Employees/          danh sách/chi tiết người cần chú ý, thêm/chọn ảnh khuôn mặt, kiểm duyệt, import, mở khóa
   ├─ Vehicles/           danh sách/chi tiết xe cần chú ý
   └─ CameraView/         xem camera 1/4/9/16
```

Mỗi form gồm `.cs` + `.Designer.cs` + `.resx` (có thể thêm `.vi.resx`, `.en-US.resx`), cùng thư mục.

## 3. Namespace = đường dẫn thư mục

| File nằm ở | Namespace |
|---|---|
| `Forms/Reports/` | `STM_KhaiThac_AnNinh.Forms.Reports` |
| `Models/Domain/` | `STM_KhaiThac_AnNinh.Models.Domain` |
| `Data/Repository/` | `STM_KhaiThac_AnNinh.Data.Repository` |
| `Core/` và `Core/Configuration/` | `STM_KhaiThac_AnNinh.Core` (thư mục `Configuration` không tạo namespace) |
| `Integration/Mqtt/` | `STM_KhaiThac_AnNinh.Integration.Mqtt` |

Ngoại lệ có chủ đích:
- `Program.cs` giữ `STM_KhaiThac_AnNinh`, `Properties/` giữ `STM_KhaiThac_AnNinh.Properties`.
- `Data/Pg/` giữ namespace `Pg`, `Pg.Crud` (thư viện giống hệt ở các app).
- File partial cùng một class phải cùng namespace (`Configuration.*.cs` theo `Configuration.cs`).
- Mỗi file chỉ `using` đúng các namespace nó cần (C# 7.3 không có `global using`).
- `Win32` và `frmViewCamera` trùng tên kiểu trong thư viện SilverSea (`SilverSea.Untilities`, `SilverSea.Video.Tools`). File nào `using` cả hai thì thêm alias: `using Win32 = STM_KhaiThac_AnNinh.Core.Win32;`, `using frmViewCamera = STM_KhaiThac_AnNinh.Forms.CameraView.frmViewCamera;`.

Tên resource nhúng của form là `Namespace.TenLop[.vanhoa].resources`, nên đổi namespace thì tên resource đổi theo (tự động khi build). Riêng migration dùng `LogicalName` cố định `Migrations.Vnnn__ten.sql`, không phụ thuộc thư mục.

## 4. Đặt tên

- Thư mục (mọi cấp): tiếng Anh, theo vai trò.
- **Phần mới (thư mục, file, class, hàm, biến): đặt tên tiếng Anh** (ví dụ `AppState`, không dùng `DungChung`).
- Tên file/class tiếng Việt không dấu đang có (`frmBCBienSo`, `NhanVien`, `Configuration.DoiTuong`...) giữ nguyên, không đổi hàng loạt; chỉ đổi khi viết lại phần đó.
- Tiền tố: `frm` = Form, `panel` / `uc` = UserControl. Collection đặt `XxxCollection`.
- Class lớn chia bằng partial `Lop.ChucNang.cs`, cùng thư mục với file chính, khai báo `<DependentUpon>` trong csproj.
- **Không đặt thư mục trùng tên kiểu** (thư mục là namespace): dùng `CameraView` chứ không `Camera` (kiểu của SilverSea), `Setup` chứ không `Settings` (che `Properties.Settings`), `Admin` chứ không `System` (che namespace `System`).
- Một file nên dưới khoảng 500-700 dòng; quá thì tách theo chức năng. Hiện còn vượt (không tính Designer):
  `frmBCBienSo` (~2800), `MainForm` (~2350), `frmBCKhuonMat` (~1700), `frmDuLieuHeThong` (~1500), `frmTimNguoiTiepXuc` (~1400),
  `frmBCKhuonMatDoiChieu` (~1300), `frmDanhSachNguoiCB` (~1250), `CustomControl` (~1200, nhiều control: nên mỗi control một file),
  `frmBCBienSoAnh` (~1150), `frmBCAnNinh` (~1100), `Configuration.DoiTuong` (~1100), `Configuration.Media` (~950).

## 5. File mới nên đặt ở đâu

| Là gì | Đặt |
|---|---|
| Cửa sổ mới | `Forms/<nhóm>/` |
| Control tự vẽ, panel hiển thị dùng lại | `Controls/` |
| Class chỉ chứa dữ liệu | `Models/<nhóm>/` |
| Câu lệnh SQL / đọc ghi bảng | `Data/Repository/` (tên cột lấy từ `LegacyColumns`, giá trị luôn là tham số) |
| Thêm bảng/cột | `Data/Migrations/Vnnn__ten.sql`, nhúng vào csproj với `LogicalName` `Migrations.Vnnn__ten.sql`, chạy `CMS-AIS_Client.exe --migrate`; không sửa script đã áp dụng |
| Gọi hệ thống ngoài (MQTT, HTTP...) | `Integration/` |
| Hàm tiện ích, cấu hình, trạng thái chung | `Core/` |

csproj kiểu cũ (không tự quét file): thêm file mới phải thêm `<Compile Include="...">`; form/control có `.Designer.cs`, `.resx` phải có `<DependentUpon>`.

## 6. Hướng phụ thuộc

Mong muốn: `Forms → Controls / Integration → Core → Data → Models`. Tầng dưới không `using` tầng trên.

Kho cấu hình dùng chung là `AppState.configs` (`Core/AppState.cs`), không nằm trong `MainForm`. Vì vậy `Data`, `Models`, `Integration` không `using` lên `Forms`.

Còn 7 file mở thẳng một cửa sổ nên cần `using` lên `Forms` (chủ ý): `Configuration.cs` hiện `frmMessage`; `panelAnNinh`, `panelBienSo`, `panelKhuonMat1Anh`, `panelKhuonMat2Anh`, `FaceInfoPanel_AnNinh` mở hộp thoại `ThongTin*` (`Forms.Records`); `CameraControl` mở `frmViewCamera`. Muốn bỏ hẳn thì để các lớp này phát sự kiện, `Forms` đăng ký mở cửa sổ.

## 7. Luồng dữ liệu

```
Forms --> AppState.configs (Configuration: bộ đệm + nghiệp vụ) --> Data/Repository (SQL tham số hóa) --> Pg.Db --> PostgreSQL
                                   \--> Integration/Mqtt (cảnh báo thời gian thực)
                                   \--> Elasticsearch/NEST (biển số, đối chiếu khuôn mặt)
                                   \--> CSDL ghi hình ViewPro/VMS (mục vmsDatabase trong connections.json): chỉ tra file video khi bấm "Xem video"
```
- File cấu hình trong `configFile` (JSON, lớp tương ứng ở `Models/Settings`):
  - `connections.json`: mọi kết nối: `database` (PostgreSQL chính), `vmsDatabase` (ViewPro/VMS, có thể null), `elasticsearch`, `mainServerIp`, `faceServerIp`. Tài khoản/mật khẩu lưu mã hóa: CSDL ghi bằng form cấu hình PostgreSQL (`Configuration.SaveDatabaseConnection`), Elasticsearch ghi bằng `Tools\DatTaiKhoanElastic.ps1`.
  - `appsettings.json`: thiết lập của máy (mức log, đếm ngược khởi động, thư mục ảnh, camera/IO, xóa dữ liệu, VLC, tài khoản VMS, ghi nhớ đăng nhập). Chưa có thì phần mềm tự tạo với giá trị mặc định.
  - `features.json`: bật/tắt nhóm báo cáo; chưa có thì phần mềm tự tạo (bật hết).
  - File cũ (`database_AnNinh.config`, `database_Cam.config`, `dbelasticsearch.json`, `setting_BaoCao.config`) được tự chuyển sang hai file trên ở lần chạy đầu (`Core/LegacyConfigMigration.cs`) rồi đổi đuôi thành `.bak`.
- Quyền: theo vai trò (`tbl_roles` -> `tbl_role_permissions`), mã quyền dạng `employee.update`; module của app: `common`, `giamsat`.
  Mã quyền dùng trong code khai báo ở `Core/PermissionGuard.cs`: `Demand(code)` kiểm tra khi bấm nút, `ApplyTo(form)` ẩn nút xuất dữ liệu / xem video theo tên control.
  Ngoài quyền xem/sửa/xóa còn: `alert.view` (nhận cảnh báo trực tiếp: Báo cáo cập nhật, Trạng thái thiết bị), `report.export` (xuất Excel/PDF/in), `video.view` (xem video, camera).
  Vai trò mẫu (V004): `admin`, `khaithac` (Khai thác), `caidat` (Cài đặt), `sudung` (Sử dụng), `chixem` (Chỉ xem), `nhancanhbao` (Chỉ nhận cảnh báo); chỉnh quyền từng vai trò ở Hệ thống > Quản trị người dùng.
  Đổi người dùng (đăng nhập/đăng xuất) thì các màn báo cáo đang mở được đóng lại để nút hiện đúng theo quyền người mới.
- Sự kiện: khuôn mặt ở `tbl_face_events`, cảnh báo AI chung `tbl_events` phân biệt bằng `event_type`; cả hai partition theo tháng (`event_time`), truy vấn theo khoảng thời gian.
- Migrate theo version, module riêng `khaithac`, không giẫm lên Avigilon/CanhBao dùng chung DB.
- Thông báo email/Zalo: form chỉ cấu hình và xếp hàng (`tbl_notify_*`); việc gửi do CMS-AIS (Avigilon) đảm nhận.

## 8. Phụ thuộc chính (NuGet)

Npgsql + Dapper (DB), MQTTnet, NEST/Elasticsearch.Net, CefSharp, GMap.NET, LiveCharts, EPPlus, iTextSharp, Serilog, SSH.NET, RestSharp, Newtonsoft.Json, FontAwesome.Sharp, RJControls. Thư viện nội bộ SilverSea.* (giấy phép, video, IO, CryptorEngine) ở `References/`.

## 9. Còn lại, chưa làm

1. Form lớn (mục 4) trộn giao diện và nghiệp vụ; tách partial theo chức năng khi có việc sửa.
2. `Configuration` vẫn là một lớp giữ bộ đệm + nghiệp vụ; tách thành service riêng làm dần.
3. `ComboLoc` (control) đang nằm trong `Core/StaticPool.cs`; nên chuyển sang `Controls/` (phải sửa tên đầy đủ trong 3 file Designer).
4. Gói NuGet `EntityFramework`, `System.Data.SqlClient`, `System.Data.SQLite*` không còn được mã nguồn dùng nhưng chưa gỡ (DLL SilverSea.* có thể phụ thuộc).
5. `MayTinhControl_Client`, `TuKyThuatControl_Client` copy từ CanhBao Client, dễ lệch nhau.
6. Collection kiểu `CollectionBase`; nên chuyển `List<T>` khi sửa từng nơi.
7. Các form bản cũ có hậu tố `2`/`3` (`frmChonAnhKhuonMat2/3`, `ThongTinBienSo2`, `ThongTinKhuonMatKhac2`, `frmBaoCaoVuViecTracking2`, `frmPhanTichVideo2`) vẫn đang được dùng; nên đặt lại tên khi gộp.
