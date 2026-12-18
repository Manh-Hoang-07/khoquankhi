# STM_KhaiThac_AnNinh_BTLTĐ

Phần mềm **khai thác / báo cáo an ninh** (client giám sát), WinForms .NET Framework 4.8, x64, assembly `CMS-AIS_Client.exe`, namespace gốc `STM_KhaiThac_AnNinh`. Dùng chung CSDL PostgreSQL với Avigilon (nhận dạng), CanhBao Server/Client và WebAnNinh.

Chuẩn thư mục giống Avigilon (`STM_AnNinh_Chay_KM_Avigilon/README.md`), chuẩn hóa ngày 2026-12-07.

## Cài đặt và chạy

- **Cần trước:** CSDL đã được CMS-AIS tạo.
- **Build:** `STM_ANNINH_BaoCaoDEV.sln`, Release|x64, restore NuGet trước; DLL ngoài ở `References/`.
- **Kết nối:** `%ProgramData%\Silver Sea Software\CMS-AIS_Reporting\connections.json`, sửa ở Hệ thống > Cấu hình CSDL (chi tiết ở mục 7).
- **Tài liệu API:** menu Hệ thống > Tài liệu API (`Forms/Setup/General/frmApiDocs`) mở trang `/api-docs` (Swagger UI) của WebAnNinh trong trình duyệt nhúng. Không có ô địa chỉ: dùng `WebUrl` trong `configFile/appsettings.json` nếu có, không thì máy chủ ảnh (hoặc CSDL) ở Cấu hình CSDL, cổng 5100, trang tài liệu công khai, không cần đăng nhập.
- **Đóng gói:** `Installer\CMS-AIS_Client.iss` (Inno Setup 6). Chạy `Installer\Build-Package.ps1`: bảo vệ file chạy bằng .NET Reactor (cần license) rồi đóng gói.

## 1. Thư mục gốc

```
STM_KhaiThac_AnNinh_BTLTĐ/
├─ STM_ANNINH_BaoCaoDEV.sln      1 project: STM_ANNINH_BaoCao
├─ FaceRecognition/              project chính (STM_ANNINH_BaoCao.csproj)
├─ References/                   DLL ngoài (Release_X64, FFmpeg, SilverSea.*), tham chiếu bằng HintPath
├─ packages/                     gói NuGet đã restore (không đưa vào git)
├─ Installer/                    CMS-AIS_Client.iss (Inno Setup, dùng ..\icon.ico)
├─ SampleFile/                   BaoCaoBienSo/BaoCaoKhuonMat.xlsx (mẫu xuất Excel, chép ra cạnh exe), FileMau_*.xlsx (gửi khách)
├─ *.nrproj, NCR3/               cấu hình bộ làm rối mã
└─ AI_icon_KT.*, icon.*          icon
```

## 2. Cây thư mục `FaceRecognition/`

```
FaceRecognition/
├─ Program.cs · App.config · app.manifest · STM_ANNINH_BaoCao.csproj · packages.config
├─ AI_icon_KT.ico (ApplicationIcon)
├─ Properties/            Resources, Settings do Visual Studio sinh
├─ Resources/             ảnh, icon nhúng vào app
│
├─ Core/                  lõi dùng chung
│  ├─ Configuration/      class Configuration (partial), mỗi nhóm việc một file
│  ├─ Stores/ · Startup/ · Reports/ ...  (xem bảng nhóm thư mục con)
│  └─ Common/             AppState (AppState.configs), Enums, StaticPool (+ ComboLoc), Win32
├─ Data/
│  ├─ Pg/                 thư viện kết nối PostgreSQL (giống các app khác)
│  ├─ Repository/         toàn bộ SQL: Entities, RepoMap, các repository đọc/ghi bảng
├─ Models/                đối tượng dữ liệu (không có logic giao diện)
│  ├─ JsonCauHinh.cs      DTO cấu hình, kết quả, lựa chọn (nhiều class nhỏ)
│  ├─ AI/                 AiKhuonMat, AiCanhBao: dữ liệu nhận/gửi máy chủ AI
│  ├─ Results/            BienSo: bản ghi biển số lưu ElasticSearch
│  ├─ Domain/             NhanVien, Vehicle, DiemGS, DiemGiamSat, LichMoCua, TuKyThuat (+ Collection)
│  ├─ Users/              User, Role (+ Collection)
│  └─ Mqtt/               MqttMessages
├─ Integration/
│  └─ Mqtt/               MqttServer, MqttClient_Subscriber/Publisher: cảnh báo thời gian thực
├─ Controls/              control dùng lại được: panel*, CameraControl, MayTinhControl_Client,
│                         TuKyThuatControl_Client, CustomizeControls (ButtonZ, MinMaxButton...), PermissionMatrix, hộp thoại SilverSea*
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

### Nhóm thư mục con (dùng chung cho Avigilon và Khai thác)

Cùng tên thư mục, cùng cách phân loại ở cả hai app. App không có file thuộc nhóm nào thì không tạo thư mục rỗng.

| Thư mục | Chứa |
|---|---|
| `Core/Common/` | `AppState`, `Enums`, `StaticPool`, `Win32`, `Edition` (không để file lẻ ở gốc `Core/`) |
| `Core/Storage/` | dọn thư mục lưu trữ: `RecycleController` |
| `Cameras/` | `ucCamera.cs` + Designer; `Analytics/` các partial AI (giữ namespace `...Cameras`); `Support/` khởi động, relay RTSP, vẽ nhanh |
| `Integration/` | `Api/` · `Servers/` (chạy tiến trình ngoài) · `Io/` · `Mqtt/` · `Notify/` |
| `Models/` | `AI/` · `Domain/` · `Users/` · `Mqtt/` · `Results/` · `Settings/` (DTO cấu hình) · `Files/` |
| `Core/Configuration/` | `Configuration.cs` (partial, chỉ chứa các mảnh của class `Configuration`) |
| `Core/Configuration/General/` | `Settings`, `Options` |
| `Core/Services/` | nghiệp vụ và danh sách đang dùng: `EmployeeService`, `VehicleService`, `MonitorPointService`, `DoorScheduleService` |
| `Core/Security/` | `AccessManager` (người dùng, vai trò, quyền, đăng nhập), `TextCrypto` |
| `Core/Logging/` | `AppLog` (log kỹ thuật), `ActivityLog` (nhật ký thao tác) |
| `Data/Connection/` (`AppDatabase`) | kết nối CSDL |
| `Core/Storage/` (thêm) | `DiskCleanup`: kiểm tra dung lượng, dọn ổ đĩa |
| `Core/Imaging/` | `ImageService`: lưu, tải, cắt ảnh |
| `Core/Services/` (thêm) | `IoModuleService` |
| `Integration/Elastic/` · `Integration/Mqtt/` · `Core/Video/` | `ElasticConnection` · `EventSubscription` · `VideoPlayback` |
| `Core/Stores/` | đọc ghi file cấu hình: kết nối, tính năng, appsettings |
| `Core/Startup/` | việc chạy lúc khởi động: nâng cấp CSDL, chuyển cấu hình cũ |
| `Core/Live/` · `Core/Ui/` · `Core/Security/` | cảnh báo trực tiếp · tiện ích giao diện · kiểm tra quyền |
| `Core/Reports/` · `Core/Video/` · `Core/Localization/` | báo cáo, xuất file · phát video · dịch giao diện |
| `Controls/Common/` | control cơ bản, theme, bảng quyền |
| `Controls/Panels/` · `Dialogs/` · `Devices/` · `Reports/` | thẻ hiển thị · hộp thoại · control thiết bị · control báo cáo |
| `Forms/Records/Details/` · `Sites/` · `Schedules/` · `Alerts/` | hộp thoại chi tiết · điểm giám sát · lịch mở cửa · xử lý cảnh báo |
| `Forms/Setup/AI/` · `Notifications/` · `Devices/` · `General/` | cấu hình AI · thông báo · thiết bị · hệ thống, CSDL |
| `Forms/Reports/Common/` · `Face/` · `Plate/` · `Security/` · `Operations/` | màn dùng chung · khuôn mặt · biển số · an ninh · nhật ký, trạng thái, giám sát trực tiếp |

Namespace của các thư mục con = đường dẫn (ví dụ `Forms/Records/Details` -> `...Forms.Records.Details`). Riêng mọi thư mục dưới `Core/Configuration/` giữ namespace `...Core` vì đều là mảnh của một class. `Core/Localization/Lang.cs` giữ namespace gốc để mọi nơi gọi được.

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
- File partial cùng một class phải cùng namespace (các file trong `Core/Configuration/` theo `Configuration.cs`).
- Mỗi file chỉ `using` đúng các namespace nó cần (C# 7.3 không có `global using`).
- `Win32` và `frmViewCamera` trùng tên kiểu trong thư viện SilverSea (`SilverSea.Untilities`, `SilverSea.Video.Tools`). File nào `using` cả hai thì thêm alias: `using Win32 = STM_KhaiThac_AnNinh.Core.Common.Win32;`, `using frmViewCamera = STM_KhaiThac_AnNinh.Forms.CameraView.frmViewCamera;`.

Tên resource nhúng của form là `Namespace.TenLop[.vanhoa].resources`, nên đổi namespace thì tên resource đổi theo (tự động khi build).

## 4. Đặt tên

- Thư mục (mọi cấp): tiếng Anh, theo vai trò.
- **Phần mới (thư mục, file, class, hàm, biến): đặt tên tiếng Anh** (ví dụ `AppState`, không dùng `DungChung`).
- Tên file/class tiếng Việt không dấu đang có (`frmBCBienSo`, `NhanVien`...) giữ nguyên, không đổi hàng loạt; chỉ đổi khi viết lại phần đó.
- Tiền tố: `frm` = Form, `panel` / `uc` = UserControl. Collection đặt `XxxCollection`.
- Class lớn chia bằng partial `Lop.ChucNang.cs`, cùng thư mục với file chính và khai báo `<DependentUpon>`; `ucCamera` chia vào thư mục con nên không khai báo. Riêng `Configuration`: các file trong thư mục con của `Core/Configuration/` chỉ đặt tên theo chức năng (`Options.cs`), không lặp tên class.
- **Không đặt thư mục trùng tên kiểu** (thư mục là namespace): dùng `CameraView` chứ không `Camera` (kiểu của SilverSea), `Setup` chứ không `Settings` (che `Properties.Settings`), `Admin` chứ không `System` (che namespace `System`).
- Một file nên dưới khoảng 500-700 dòng; quá thì tách theo chức năng. Hiện còn vượt (không tính Designer):
  `frmBCBienSo` (~2800), `MainForm` (~2350), `frmBCKhuonMat` (~1700), `frmDuLieuHeThong` (~1500), `frmTimNguoiTiepXuc` (~1400),
  `frmBCKhuonMatDoiChieu` (~1300), `frmDanhSachNguoiCB` (~1250), `CustomizeControls` (~1200, nhiều control: nên mỗi control một file),
  `frmBCBienSoAnh` (~1150), `frmBCAnNinh` (~1100), `Configuration.Media` (~950).

## 5. File mới nên đặt ở đâu

| Là gì | Đặt |
|---|---|
| Cửa sổ mới | `Forms/<nhóm>/` |
| Control tự vẽ, panel hiển thị dùng lại | `Controls/` |
| Class chỉ chứa dữ liệu | `Models/<nhóm>/` |
| Câu lệnh SQL / đọc ghi bảng | `Data/Repository/` (tên cột lấy từ `LegacyColumns`, giá trị luôn là tham số) |
| Gọi hệ thống ngoài (MQTT, HTTP...) | `Integration/` |
| Hàm tiện ích, cấu hình, trạng thái chung | `Core/` |

csproj kiểu cũ (không tự quét file): thêm file mới phải thêm `<Compile Include="...">`; form/control có `.Designer.cs`, `.resx` phải có `<DependentUpon>`.

## 6. Hướng phụ thuộc

Mong muốn: `Forms → Controls / Integration → Core → Data → Models`. Tầng dưới không `using` tầng trên.

Kho cấu hình dùng chung là `AppState.configs` (`Core/Common/AppState.cs`), không nằm trong `MainForm`. Vì vậy `Data`, `Models`, `Integration` không `using` lên `Forms`.

Còn 7 file mở thẳng một cửa sổ nên cần `using` lên `Forms` (chủ ý): `Configuration.cs` hiện `frmMessage`; `panelAnNinh`, `panelBienSo`, `panelKhuonMat1Anh`, `panelKhuonMat2Anh`, `FaceInfoPanel_AnNinh` mở hộp thoại `ThongTin*` (`Forms.Records`); `CameraControl` mở `frmViewCamera`. Muốn bỏ hẳn thì để các lớp này phát sự kiện, `Forms` đăng ký mở cửa sổ.

## 7. Luồng dữ liệu

```
Forms --> AppState.configs (Configuration: bộ đệm + nghiệp vụ) --> Data/Repository (SQL tham số hóa) --> Pg.Db --> PostgreSQL
                                   \--> Integration/Mqtt (cảnh báo thời gian thực)
                                   \--> Elasticsearch/NEST (biển số, đối chiếu khuôn mặt)
                                   \--> CSDL ghi hình ViewPro/VMS (mục vms.database trong connections.json): chỉ tra file video khi bấm "Xem video"
```
- File cấu hình trong `configFile` (JSON, lớp tương ứng ở `Models/Settings`):
  - `%ProgramData%\Silver Sea Software\CMS-AIS_Reporting\connections.json` (không nằm trong `configFile`): mọi kết nối hạ tầng: `database` (PostgreSQL chính), `vms` (`database` ghi hình và `server` máy VMS), `elasticsearch`, `imageServer`; có `version`. Mật khẩu lưu dạng `dpapi:...` theo máy (gõ tay dạng rõ thì lần đọc đầu tự mã hóa). Sửa ở menu Hệ thống > Cấu hình CSDL (`Core/Stores/ConnectionStore.cs`). File cấu trúc cũ tự chuyển, bản cũ giữ ở `connections.json.bak`.
  - `appsettings.json`: thiết lập của máy (mức log, đếm ngược khởi động, thư mục ảnh, camera/IO, xóa dữ liệu, VLC, tài khoản VMS, ghi nhớ đăng nhập). Chưa có thì phần mềm tự tạo với giá trị mặc định.
  - `features.json`: bật/tắt nhóm báo cáo; chưa có thì phần mềm tự tạo (bật hết).
  - File cũ (`database_AnNinh.config`, `database_Cam.config`, `dbelasticsearch.json`, `setting_BaoCao.config`) được tự chuyển sang hai file trên ở lần chạy đầu (`Core/Startup/LegacyConfigMigration.cs`) rồi đổi đuôi thành `.bak`.
- Quyền: theo vai trò (`tbl_roles` -> `tbl_role_permissions`), mã quyền dạng `employee.update`; module của app: `common`, `giamsat`.
  Mã quyền dùng trong code khai báo ở `Core/Security/PermissionGuard.cs`: `Demand(code)` kiểm tra khi bấm nút, `ApplyTo(form)` ẩn nút xuất dữ liệu / xem video theo tên control.
  Ngoài quyền xem/sửa/xóa còn: `alert.view` (nhận cảnh báo trực tiếp: Báo cáo cập nhật, Trạng thái thiết bị), `report.export` (xuất Excel/PDF/in), `video.view` (xem video, camera).
  Vai trò mẫu: `admin`, `khaithac` (Khai thác), `caidat` (Cài đặt), `sudung` (Sử dụng), `chixem` (Chỉ xem), `nhancanhbao` (Chỉ nhận cảnh báo); chỉnh quyền từng vai trò ở Hệ thống > Quản trị người dùng.
  Đổi người dùng (đăng nhập/đăng xuất) thì các màn báo cáo đang mở được đóng lại để nút hiện đúng theo quyền người mới.
- Sự kiện: khuôn mặt ở `tbl_face_events`, cảnh báo AI chung `tbl_events` phân biệt bằng `event_type`; cả hai partition theo tháng (`event_time`), truy vấn theo khoảng thời gian.

## 8. Phụ thuộc chính (NuGet)

Npgsql + Dapper (DB), MQTTnet, NEST/Elasticsearch.Net, CefSharp, GMap.NET, LiveCharts, EPPlus, iTextSharp, Serilog, SSH.NET, RestSharp, Newtonsoft.Json, FontAwesome.Sharp, RJControls. Thư viện nội bộ SilverSea.* (giấy phép, video, IO, CryptorEngine) ở `References/`.

## 9. Việc còn tồn

1. Form lớn (mục 4) trộn giao diện và nghiệp vụ; tách partial theo chức năng khi có việc sửa.
2. `Configuration` vẫn là một lớp giữ bộ đệm + nghiệp vụ; tách thành service riêng làm dần.
3. `ComboLoc` (control) đang nằm trong `Core/Common/StaticPool.cs`; nên chuyển sang `Controls/` (phải sửa tên đầy đủ trong 3 file Designer).
4. Gói NuGet `EntityFramework`, `System.Data.SqlClient`, `System.Data.SQLite*` không còn được mã nguồn dùng nhưng chưa gỡ (DLL SilverSea.* có thể phụ thuộc).
5. `MayTinhControl_Client`, `TuKyThuatControl_Client` copy từ CanhBao Client, dễ lệch nhau.
6. Collection kiểu `CollectionBase`; nên chuyển `List<T>` khi sửa từng nơi.
7. Các form bản cũ có hậu tố `2`/`3` (`frmChonAnhKhuonMat2/3`, `ThongTinBienSo2`, `ThongTinKhuonMatKhac2`, `frmBaoCaoVuViecTracking2`, `frmPhanTichVideo2`) vẫn đang được dùng; nên đặt lại tên khi gộp.
