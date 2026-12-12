# Cấu trúc thư mục và quy ước đặt tên (STM_AnNinh)

Chuẩn này áp dụng cho `FaceRecognition/`. Các project khác (KhaiThac, CanhBao Server/Client) làm theo cùng quy ước.

## 1. Cây thư mục

```
FaceRecognition/
├─ Program.cs · app.config · app.manifest · STM_AnNinh.csproj · packages.config
├─ Properties/            Resources, Settings do Visual Studio sinh
├─ Resources/             ảnh, icon (Resources/Icons) nhúng vào app
├─ Sound/                 âm thanh cảnh báo, chép ra thư mục chạy
│
├─ Core/                  lõi dùng chung
│  ├─ Configuration/      class Configuration (partial), mỗi nhóm việc một file
│  ├─ Stores/ · Startup/ · Reports/ ...  (xem bảng nhóm thư mục con)
│  └─ Common/ · Storage/
├─ Cameras/               mọi thứ của MỘT camera: ucCamera (+ AI từng loại), khởi động, relay RTSP, vẽ nhanh
├─ Data/
│  ├─ Pg/                 thư viện kết nối PostgreSQL (giống hệt ở mọi app, xem mục 3)
│  └─ Repository/         Entities + các repository đọc/ghi bảng
├─ Models/                đối tượng dữ liệu (không có logic giao diện)
│  ├─ AI/                 yêu cầu / trả lời gửi và nhận từ máy chủ AI, HieuUngAI
│  ├─ Results/            kết quả nhận dạng, bản ghi lưu ElasticSearch
│  ├─ Domain/             NhanVien, Vehicle, DiemGS, LichMoCua và các Collection
│  ├─ Users/              User, NhomUser và các Collection
│  └─ Mqtt/               đối tượng gửi qua MQTT
├─ Integration/           giao tiếp với bên ngoài
│  └─ Api/ · Servers/ · Io/ · Mqtt/ · Notify/
├─ Controls/              control dùng lại được: panel*, uc* (trừ ucCamera), nút, hộp thoại, PermissionMatrix
└─ Forms/                 các cửa sổ, mỗi nhóm một thư mục
   ├─ Main/               MainForm (+ partial) và frmMessage, frmQuestion, frmDelayStartLane
   ├─ Admin/              đăng nhập, người dùng, nhóm quyền, đổi mật khẩu, About
   ├─ Setup/              cấu hình hệ thống, camera, từng loại AI
   ├─ Records/            tra cứu dữ liệu, cảnh báo, điểm giám sát
   ├─ Employees/          danh sách, import, thêm ảnh khuôn mặt
   └─ Vehicles/           danh sách, import, chi tiết xe
```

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
| `Core/Configuration/General/` | `Database`, `Crypto`, `Settings`, `MachineSettings`, `Options`, `Ui`, `Rbac` |
| `Core/Configuration/Devices/` | `CameraConfig`, `Media`, `Motion`, `LuuTru` |
| `Core/Configuration/Business/` | `NhanVien`, `Xe`, `DiemGS`, `LichMoCua`, `KiemTraBienSo` |
| `Core/Configuration/Services/` | `ElasticSearch`, `Services` |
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

## 2. Namespace = đường dẫn thư mục

| File nằm ở | Namespace |
|---|---|
| `Cameras/` | `STM_AnNinh.Cameras` |
| `Forms/Setup/` | `STM_AnNinh.Forms.Setup` |
| `Models/Domain/` | `STM_AnNinh.Models.Domain` |
| `Core/` và `Core/Configuration/` | `STM_AnNinh.Core` (thư mục `Configuration` không tạo namespace) |
| `Integration/Mqtt/` | `STM_AnNinh.Integration.Mqtt` |

Ngoại lệ có chủ đích:
- `Program.cs` giữ `STM_AnNinh`, `Properties/` giữ `STM_AnNinh.Properties`.
- `Data/Pg/` giữ nguyên namespace `Pg`, `Pg.Crud`: thư viện này giống hệt ở các app và project test link thẳng vào nó.
- Các file partial cùng một class phải cùng namespace. `MainForm.*.cs`, `ucCamera.*.cs`, `Configuration.*.cs` theo file chính.
- Mỗi file chỉ `using` đúng các namespace nó cần. Từ C# 7.3 (.NET Framework 4.8) không có `global using`.

## 3. Đặt tên

- Thư mục (mọi cấp): tiếng Anh, theo vai trò.
- **Phần mới (thư mục, file, class, hàm, biến): đặt tên tiếng Anh** (ví dụ `AppState`, không dùng `DungChung`).
- Tên file/class tiếng Việt không dấu đang có (`ucCamera.BienSo`, `NhanVien`, `frmDanhSachNguoiCB`...) giữ nguyên, không đổi hàng loạt; chỉ đổi khi viết lại phần đó.
- Tiền tố loại: `frm` = Form, `uc` / `panel` = UserControl. Collection đặt `XxxCollection`.
- Class lớn chia bằng partial: `Lop.ChucNang.cs` (ví dụ `ucCamera.BienSo.cs`, `Configuration.Rbac.cs`), cùng thư mục với file chính và khai báo `<DependentUpon>`; riêng `Configuration` và `ucCamera` chia vào thư mục con nên không khai báo.
- Một file nên dưới khoảng 500-700 dòng; quá thì tách theo chức năng, không theo số dòng.
  Hiện còn vượt: `frmDuLieuHeThong` (~1300), `CustomizeControls` (~1200, gồm nhiều control, nên mỗi control một file), `frmDanhSachNguoiCB` (~1170), `ucCamera.cs` (~1130), `frmImageSetting` (~1060), `RESTServer` (~980).
- Thư mục là namespace nên **không đặt trùng tên kiểu**: trong namespace `STM_AnNinh.*`, tên thư mục `Camera` che mất kiểu `Camera` của SilverSea, `Process` che `System.Diagnostics.Process`, `NhanVien` che class `NhanVien`. Vì vậy dùng `Cameras`, `Models/Domain` (không đặt thư mục `NhanVien`), và đặt `AIServer` / `NodeJSServer` trong `Integration/Servers/`. Tương tự: `Forms/Setup` chứ không `Forms/Settings` (che `Properties.Settings`), `Forms/Admin` chứ không `Forms/System` (che namespace `System`).

## 4. File mới nên đặt ở đâu

| Là gì | Đặt |
|---|---|
| Cửa sổ mới | `Forms/<nhóm>/` |
| Control tự vẽ, panel hiển thị dùng lại | `Controls/` |
| Xử lý một loại AI của camera | `Cameras/Analytics/ucCamera.<Loai>.cs` |
| Class chỉ chứa dữ liệu, không logic UI | `Models/<nhóm>/` |
| Câu lệnh SQL / đọc ghi bảng | `Data/Repository/` |
| Gọi hệ thống ngoài (HTTP, MQTT, tiến trình) | `Integration/` |
| Hàm tiện ích, cấu hình, trạng thái chung | `Core/` |

csproj kiểu cũ (không tự quét file): thêm file mới phải thêm `<Compile Include="...">`; form/control có `.Designer.cs` và `.resx` phải có `<DependentUpon>` trỏ về file chính.

## 5. Hướng phụ thuộc

Mong muốn: `Forms → Cameras / Controls / Integration → Core → Data → Models`. Tầng dưới không được `using` tầng trên.

Kho cấu hình và bộ dọn thư mục dùng chung nằm ở `Core/Common/AppState.cs` (`AppState.configs`, `AppState.recycleController`), không nằm trong `MainForm`. Vì vậy `Data`, `Models`, `Integration` không còn `using` lên `Forms`.

Còn lại 9 file (1 ở Cameras, 7 ở Controls, 1 ở Core) mở thẳng một cửa sổ nên cần `using` lên `Forms` (chủ ý, không phải lỗi thiết kế): `ucCamera.cs` mở `frmImageSetting`, 7 panel trong `Controls/` mở hộp thoại `ThongTin*` (`Forms.Records`), `Configuration.cs` hiện `frmMessage`. Muốn bỏ hẳn thì để các lớp này phát sự kiện, `Forms` đăng ký mở cửa sổ.

Công tắc tính năng đặt bằng hằng số trong code (ví dụ `VeNhanhOCamera.BatVeNhanh`), không đọc từ file ngoài.

## 6. Làm theo ở project khác

1. Chuyển file vào các thư mục theo mục 1 (dùng `git mv` để giữ lịch sử), sửa đường dẫn trong csproj.
2. Đổi `namespace` theo mục 2, thêm `using` cho đúng chỗ cần. Có thể dựa vào lỗi build để tìm chỗ thiếu.
3. Kiểm tra tên thư mục không trùng tên kiểu (mục 3).
4. Form có `.resx`: resource nhúng tên theo `Namespace.Class`. Sau khi build, so danh sách `GetManifestResourceNames()` trước và sau, chỉ được đổi tiền tố namespace.
5. Project test link file nguồn của app (`Tests/STM.Data.Tests`): sửa đường dẫn link và `GlobalUsings.cs`.
