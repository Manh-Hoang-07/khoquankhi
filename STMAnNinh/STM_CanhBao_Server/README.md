# STM_CanhBao_Server

Phần mềm **quản lý trạng thái thiết bị** (tủ kỹ thuật, bộ IO, máy tính giám sát), bản Server. WinForms .NET Framework 4.8, x86, assembly `CMS-AIS_TT_ThietBi.exe`, namespace gốc `STM_CanhBao`. Dùng chung CSDL PostgreSQL với Avigilon, KhaiThac, CanhBao Client và WebAnNinh.

Chuẩn thư mục giống Avigilon (`STM_AnNinh_Chay_KM_Avigilon/README.md`), chuẩn hóa ngày 2026-12-07 (giai đoạn 1: chỉ dời file, đổi namespace, không đổi logic).

## Cài đặt và chạy

- **Cần trước:** CSDL đã được CMS-AIS tạo.
- **Build:** `STM_CanhBao.sln`, Release|x86, restore NuGet trước; DLL ngoài ở `References/`.
- **Kết nối:** `%ProgramData%\Silver Sea Software\CMS-AIS_AlertServer\connections.json` (mật khẩu mã hóa DPAPI theo máy, chép sang máy khác phải nhập lại). Chưa có file thì phần mềm mở form nhập; không kết nối được thì hiện màn hình chờ tự kết nối lại, có nút **Cấu hình CSDL**. Không có mục menu: muốn đổi máy chủ khi máy cũ còn chạy thì xóa hoặc sửa file rồi mở lại.
- **Thiết lập:** `configFile\appsettings.json` cạnh file `.exe`. Máy còn `setting.config` của bản trước thì lần chạy đầu tự chuyển sang rồi đổi tên thành `setting.config.bak`.
- **Cập nhật máy đã cài:** kết nối CSDL phải nhập lại một lần (`database.config` cũ không được đọc nữa).
- **Đóng gói:** `Installer\Setup.iss` (Inno Setup 6). Chạy `Installer\Build-Package.ps1`: bảo vệ file chạy bằng .NET Reactor (cần license) rồi đóng gói.
- **Hướng dẫn cho người dùng:** [file Word](../../docs/user-guides).

## 1. Thư mục gốc

```
STM_CanhBao_Server/
├─ STM_CanhBao.sln          1 project: STM_CanhBao
├─ STM_CanhBao/             project chính (STM_CanhBao.csproj)
├─ References/              DLL ngoài, tham chiếu bằng HintPath (chỉ giữ thứ build thật sự dùng):
│                           Advantech.* (+ .xml), AnalogClockControl, AutoUpdater.NET, log4net,
│                           SilverSea.Registration/Untilities (+ en-US/, vi/ bản ngôn ngữ), vnConvert,
│                           log4netsetting.config (build tự chép ra cạnh exe)
├─ packages/                gói NuGet đã restore (không đưa vào git)
├─ Installer/               Setup.iss (Inno Setup, đóng gói bin\x86\Release) + defaults/ (file cấu hình mẫu)
├─ Tools/
│  └─ CanhBaoSim/           giả lập thiết bị khi không có phần cứng: bộ IO Modbus TCP (kiểu ADAM, cổng 502)
│                           và MQTT broker (cổng 1883) để test Server/Client
├─ SPM2016_Reactor.nrproj   cấu hình bộ làm rối mã (trỏ vào STM_CanhBao\bin\x86\Release)
└─ ITS_KeyCung*.UKEnv       chưa rõ công dụng, giữ lại chờ xác nhận
```

Đã dọn ngày 2026-12-07: bỏ khỏi `Reference/` cũ (đổi tên thành `References/`) 203 file không được build dùng (web ASP.NET cũ `report/`, `Report_`, `Doc`, `Crystall_Report`, ffmpeg, AForge, Emgu, `configFile` mẫu SQL Server cũ, `starting.vshost.*`...). Ở gốc bỏ `.cr/` (CodeRush), `*.smm` (Smart Install Maker cũ, đã thay bằng Inno Setup), ảnh/icon trùng với `STM_CanhBao/Resources/`. Build sau khi dọn cho ra đúng các file như trước. Cần lại thì lấy từ lịch sử git.

Lưu ý: thư mục `bin\x86\Release` trên máy dev còn nhiều file cũ chép tay từ trước (Emgu, SqlServer SMO, ffmpeg, font...), bộ cài đóng gói cả thư mục nên cũng mang theo chúng. Build sạch (xóa `bin` rồi build) chỉ còn đúng các file cần.

## 2. Cây thư mục `STM_CanhBao/`

```
STM_CanhBao/
├─ Program.cs · App.config · app.manifest · STM_CanhBao.csproj · packages.config
├─ Properties/            Resources, Settings do Visual Studio sinh
├─ Resources/             ảnh, icon nhúng vào app
│
├─ Core/                  lõi dùng chung
│  ├─ Configuration/      class Configuration: chỉ cấu hình (đọc / ghi file, giá trị đang dùng)
│  ├─ AppState.cs         kho cấu hình dùng chung: AppState.configs
│  └─ Enums (+ DTO MQTT) · StaticPool · Win32 · ExtensionMethod · RowIcons · PrintDGV_Direct* · PrintInfo
├─ Data/
│  ├─ Pg/                 thư viện kết nối PostgreSQL (giống các app khác)
│  ├─ Repository/         toàn bộ SQL: Entities, RepoMap, Repositories, RbacRepository, PasswordHasher
├─ Models/                đối tượng dữ liệu (không có logic giao diện)
│  ├─ Domain/             TuKyThuatObject (IoModuleObject, AlarmPointObject, CabinetCameraObject, MayTinhObject),
│  │                      DiemGiamSat và các Collection
│  └─ Users/              User, UserCollection
├─ Integration/
│  ├─ Mqtt/               MqttServer, MqttClient_Subscriber/Publisher
│  └─ IoModuleHub.cs      đọc trạng thái bộ IO Advantech (chỉ có ở Server)
├─ Controls/              AnalogClockNew, MayTinhControl, TuKyThuatControl, PermissionMatrix
└─ Forms/
   ├─ Main/               MainForm và hộp thoại chung (frmMessage, frmQuestion, frmDelayStartLane)
   ├─ Admin/              frmLogin, frmUser(s), frmDoiMatKhau, frmAbout
   ├─ Setup/              frmOption, frmBoIO(Edit), frmTuKyThuat(s), frmMayTinhGiamSat(s)
   └─ Reports/            frmBaoCaoCanhBao
```

Mỗi form gồm `.cs` + `.Designer.cs` + `.resx` (nếu có), cùng thư mục.

### Nhóm thư mục con

Cùng tên thư mục và cách phân loại với Avigilon / Khai thác. Namespace = đường dẫn thư mục (ví dụ `Core/Common/` -> `...Core.Common`); `Core/Configuration/` giữ `...Core`. Sơ đồ cây bên trên chỉ ghi mức thư mục chính, vị trí từng file theo bảng này.

| Thư mục | Chứa |
|---|---|
| `Core/Common/` | `AppState`, `Enums`, `StaticPool`, `Win32` |
| `Core/Common/` (thêm) | `ErrorReporter`: tầng xử lý báo lỗi qua đây |
| `Core/Security/` | `AccessManager`: người dùng, vai trò, mật khẩu |
| `Core/Services/` | `IoModuleService`, `CabinetService`, `ComputerService` |
| `Core/Ui/` (thêm) · `Integration/Mqtt/` (thêm) | `UiHelper` · `MqttClientId` |
| `Data/Connection/` | `AppDatabase`: kết nối chính, dùng qua `AppState.Database` |
| `Core/Ui/` | `ExtensionMethod`, `RowIcons` |
| `Core/Reports/` | `PrintDGV_Direct`, `PrintDGV_Direct_ThongKe`, `PrintInfo` |
| `Controls/Common/` | `AnalogClockNew`, `AppTheme`, `PermissionMatrix` |
| `Controls/Devices/` | `DiskListView`, `MayTinhControl`, `TuKyThuatControl` |
| `Forms/Setup/Devices/` · `General/` | bộ IO, máy tính giám sát, tủ kỹ thuật · `frmOption` |
| `Forms/Reports/Security/` | `frmBaoCaoCanhBao` |
| `Integration/Io/` · `Mqtt/` | `IoModuleClient`, `IoModuleHub` · MQTT |

## 3. Namespace = đường dẫn thư mục

| File nằm ở | Namespace |
|---|---|
| `Forms/Admin/` | `STM_CanhBao.Forms.Admin` |
| `Models/Domain/` | `STM_CanhBao.Models.Domain` |
| `Data/Repository/` | `STM_CanhBao.Data.Repository` |
| `Core/` và `Core/Configuration/` | `STM_CanhBao.Core` (thư mục `Configuration` không tạo namespace) |
| `Integration/Mqtt/` | `STM_CanhBao.Integration.Mqtt` |

Ngoại lệ có chủ đích:
- `Program.cs` giữ `STM_CanhBao`, `Properties/` là `STM_CanhBao.Properties` (trước đây `STM_CanhBao1.Properties`; `RootNamespace` của csproj cũng đã đổi thành `STM_CanhBao`).
- `Data/Pg/` giữ namespace `Pg`, `Pg.Crud` (thư viện giống hệt ở các app).
- Mỗi file chỉ `using` đúng các namespace nó cần (C# 7.3 không có `global using`).
- Trùng tên kiểu với thư viện ngoài, file nào `using` cả hai thì thêm alias:
  - `Configuration` trùng `Advantech.Adam.Configuration`: `using Configuration = STM_CanhBao.Core.Configuration;` (MayTinhControl, IoModuleHub).
  - `Win32` trùng `SilverSea.Untilities.Win32`: `using Win32 = STM_CanhBao.Core.Common.Win32;` (frmBaoCaoCanhBao).

## 4. File mới nên đặt ở đâu

| Là gì | Đặt |
|---|---|
| Cửa sổ mới | `Forms/<nhóm>/` |
| Control dùng lại | `Controls/` |
| Class chỉ chứa dữ liệu | `Models/<nhóm>/` |
| Câu lệnh SQL / đọc ghi bảng | `Data/Repository/` |
| Gọi hệ thống ngoài (MQTT, bộ IO, HTTP) | `Integration/` |
| Tiện ích, cấu hình, trạng thái chung | `Core/` |

Phần mới đặt tên tiếng Anh; tên tiếng Việt đang có giữ nguyên. csproj kiểu cũ: thêm file mới phải thêm `<Compile Include="...">`, form/control có `<DependentUpon>`.

## 5. Hướng phụ thuộc

Mong muốn: `Forms → Controls / Integration → Core → Data → Models`.

Kho cấu hình dùng chung là `AppState.configs` (Core), không còn `MainForm.configs`, nên `Controls`, `Integration`, `Models` không phải `using` lên `Forms`.

Còn lại (chủ ý, sẽ xử lý dần):
- `Forms/Admin/frmLogin`, `Forms/Setup/frmBoIO`, `frmMayTinhGiamSats`, `frmTuKyThuats` dùng `frmMessage`/`frmQuestion` ở `Forms.Main` (cùng tầng Forms, hợp lệ).
- `Models/Domain` (DiemGiamSat) `using` `Core` vì enum `TenLoaiGiamSat` nằm trong `Core/Common/Enums.cs`.
- `Enums.cs` còn chứa các DTO MQTT (`MQTT_TuKyThuat_Object`...). Giai đoạn sau tách ra `Models/Mqtt/` (DTO) và để enum ở `Models`, khi đó `Models` không còn phụ thuộc `Core`.

## 6. Kiểm tra sau khi đổi cấu trúc

1. Build Release|x86 không lỗi.
2. So `GetManifestResourceNames()` trước/sau: chỉ được đổi tiền tố namespace, và mỗi `X.resources` phải ứng với một kiểu `X` trong assembly.
3. CSDL do CMS-AIS tạo (`STM_AnNinh_Chay_KM_Avigilon\Database\Vxxx__*.sql`: cấu trúc ở V001, dữ liệu khởi tạo ở V002); phần mềm này không tự tạo / sửa bảng.

## Công cụ giả lập

`Tools\CanhBaoSim` (chỉ trên máy phát triển) giả lập bộ IO Modbus và MQTT broker để thử khi không có phần cứng.

## Việc còn tồn

- `ITS_KeyCung*.UKEnv`: chưa rõ công dụng, giữ lại chờ xác nhận.
- File hướng dẫn sử dụng còn ghi mật khẩu mặc định và màn hình của bản cũ.
