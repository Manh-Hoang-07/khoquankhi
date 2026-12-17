# STM_CanhBao_Client

Phần mềm **quản lý trạng thái thiết bị**, bản Client (xem trạng thái tủ kỹ thuật, máy tính giám sát; nhận cảnh báo qua MQTT). WinForms .NET Framework 4.8, x86, assembly `CMS-AIS_TT_ThietBi_Client.exe`, namespace gốc `STM_CanhBao`.

**Cây thư mục giống hệt `STM_CanhBao_Server`** (xem `STM_CanhBao_Server/README.md` cho quy ước đầy đủ). Mục tiêu: file dùng chung nằm cùng đường dẫn ở hai project, `diff -r` giữa hai bên chỉ ra phần khác thật. Chuẩn hóa ngày 2026-12-07.

## Cài đặt và chạy

- **Cần trước:** CSDL đã được CMS-AIS tạo. Chạy cùng Cảnh báo Server để nhận trạng thái qua MQTT.
- **Build:** `STM_CanhBao.sln`, Release|x86, restore NuGet trước; DLL ngoài ở `References/`.
- **Kết nối:** `%ProgramData%\Silver Sea Software\CMS-AIS_AlertClient\connections.json` (mật khẩu mã hóa DPAPI theo máy, chép sang máy khác phải nhập lại). Chưa có file thì phần mềm mở form nhập; không kết nối được thì hiện màn hình chờ tự kết nối lại, có nút **Cấu hình CSDL**. Không có mục menu: muốn đổi máy chủ khi máy cũ còn chạy thì xóa hoặc sửa file rồi mở lại.
- **Thiết lập:** `configFile\appsettings.json` cạnh file `.exe`. Máy còn `setting.config` của bản trước thì lần chạy đầu tự chuyển sang rồi đổi tên thành `setting.config.bak`.
- **Cập nhật máy đã cài:** kết nối CSDL phải nhập lại một lần (`database.config` cũ không được đọc nữa).
- **Đóng gói:** `Installer\Setup.iss` (Inno Setup 6). Chạy `Installer\Build-Package.ps1`: bảo vệ file chạy bằng .NET Reactor (cần license) rồi đóng gói.
- **Hướng dẫn cho người dùng:** [file Word](../../docs/user-guides).

## 1. Thư mục gốc

```
STM_CanhBao_Client/
├─ STM_CanhBao.sln          1 project: STM_CanhBao
├─ STM_CanhBao/             project chính (STM_CanhBao.csproj)
├─ References/              DLL ngoài, tham chiếu bằng HintPath (giống Server):
│                           Advantech.* (+ .xml), AnalogClockControl, AutoUpdater.NET, log4net,
│                           SilverSea.Registration/Untilities (+ en-US/, vi/), vnConvert,
│                           log4netsetting.config (build tự chép ra cạnh exe)
├─ packages/                gói NuGet đã restore (không đưa vào git)
├─ Installer/               Setup.iss (Inno Setup, đóng gói bin\x86\Release) + defaults/
└─ ITS_KeyCung*.UKEnv       chưa rõ công dụng, giữ lại chờ xác nhận
```

## 2. Khác với Server

| | Server | Client |
|---|---|---|
| `Controls/` | `MayTinhControl`, `TuKyThuatControl` | `MayTinhControl_Client`, `TuKyThuatControl_Client` |
| `Integration/IoModuleHub.cs` | có (đọc bộ IO Advantech) | không |
| Alias trùng tên | `Configuration` ở MayTinhControl, IoModuleHub; `Win32` ở frmBaoCaoCanhBao | `Configuration` ở MayTinhControl_Client; `Win32` ở frmBaoCaoCanhBao |

Các file khác cùng đường dẫn với Server; nội dung một số file còn lệch (MainForm, Configuration, Enums, StaticPool, frmUsers, frmOption, Program...). Phần dùng chung chưa gộp.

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
| `Controls/Devices/` | `DiskListView`, `MayTinhControl_Client`, `TuKyThuatControl_Client` |
| `Forms/Setup/Devices/` · `General/` | bộ IO, máy tính giám sát, tủ kỹ thuật · `frmOption` |
| `Forms/Reports/Security/` | `frmBaoCaoCanhBao` |

## 3. Đã dọn (2026-12-07)

- Dời file vào `Core / Data / Models / Integration / Controls / Forms`, namespace theo thư mục, `RootNamespace` `STM_CanhBao1` → `STM_CanhBao`, thêm `Core/AppState.cs` (thay `MainForm.configs`).
- Bỏ `STM_CanhBao/.resx`: file resx mồ côi (dữ liệu mẫu `Name1`, `Color1`...), sinh ra resource `STM_CanhBao1..resources` không ai đọc.
- Bỏ tham chiếu `SilverSea.Video.Tools` trỏ ra ngoài repo (`..\..\..\SilverSea.Lib_2013\...`, không tồn tại, code không dùng).
- `Reference/` → `References/`: bỏ 203 file không được build dùng. Ở gốc bỏ `.cr/`, `*.smm`, ảnh/icon trùng `STM_CanhBao/Resources/`. Trong project bỏ `CrystalReport*.rpt`, `Settings.ico` thừa và các mục csproj trỏ vào file không tồn tại.
- Build sau khi dọn cho ra đúng các file như trước (DLL giống từng byte), thêm `log4netsetting.config`.

## Việc còn tồn

- Nhiều file cùng đường dẫn với Server còn lệch nội dung, chưa gộp phần dùng chung.
- `ITS_KeyCung*.UKEnv`: chưa rõ công dụng, giữ lại chờ xác nhận.
- File hướng dẫn sử dụng còn ghi mật khẩu mặc định và màn hình của bản cũ.
