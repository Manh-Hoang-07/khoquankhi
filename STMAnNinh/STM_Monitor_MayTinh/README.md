# STM_Monitor_MayTinh

Phần mềm **giám sát máy tính** (CPU/RAM/ổ đĩa, giám sát phần mềm, dọn file/video theo dung lượng, backup ElasticSearch, đồng bộ giờ camera, bật/tắt hồng ngoại, khởi động lại theo lịch). WinForms .NET Framework 4.8, build Release|x86, assembly `CMS-AIS_Monitor.exe`, namespace gốc `STM_Monitor`.

Chuẩn thư mục giống Avigilon (`STM_AnNinh_Chay_KM_Avigilon/README.md`), chuẩn hóa ngày 2026-12-07 (giai đoạn 3a: dời file, đổi namespace, tách class model; không đổi logic).

## Cài đặt và chạy

- **Cần trước:** CSDL đã được CMS-AIS tạo. Mỗi máy được giám sát có một mã số, khai trùng ở Cảnh báo Server.
- **Build:** `STM_Monitor.sln`, Release|x86, restore NuGet trước; DLL ngoài ở `References/`.
- **Kết nối:** `%ProgramData%\Silver Sea Software\CMS-AIS_Monitor\connections.json` (mật khẩu mã hóa DPAPI theo máy, chép sang máy khác phải nhập lại). Chưa có file thì phần mềm mở form nhập; không kết nối được thì hiện màn hình chờ tự kết nối lại, có nút **Cấu hình CSDL**. Không có mục menu: muốn đổi máy chủ khi máy cũ còn chạy thì xóa hoặc sửa file rồi mở lại.
- **Thiết lập:** `configFile\appsettings.json` cạnh file `.exe`. Máy còn `setting.config` của bản trước thì lần chạy đầu tự chuyển sang rồi đổi tên thành `setting.config.bak`.
- **Mật khẩu:** chưa đổi lần nào thì là `12345`. Mật khẩu vạn năng (mặc định không có): đóng phần mềm, gõ vào `"masterPassword"` trong `appsettings.json`; lần mở sau phần mềm tự mã hóa thành `dpapi:...`.
- **Cập nhật máy đã cài:** kết nối CSDL và ElasticSearch phải nhập lại một lần (`database.config`, `dbelasticsearch.json` cũ không được đọc nữa).
- **Đóng gói:** `Installer\Setup.iss` (Inno Setup 6). Chạy `Installer\Build-Package.ps1`: bảo vệ file chạy bằng .NET Reactor (cần license) rồi đóng gói.
- **Hướng dẫn cho người dùng:** [file Word](../../docs/user-guides).

## 1. Thư mục gốc

```
STM_Monitor_MayTinh/
├─ STM_Monitor.sln          1 project: STM_Monitor
├─ STM_Monitor/             project chính (STM_Monitor.csproj)
├─ References/              DLL ngoài, tham chiếu bằng HintPath, và các DLL phụ thuộc mà build tự chép theo:
│                           SilverSea.* (+ en-US/, vi/), Rebex.*, MyTactics.blogspot.com, AForge.*,
│                           Interop/AxInterop (Axis, LiveX, IPROPS), LibVlcWrapper, Declarations, Implementation, NLog
├─ packages/                gói NuGet đã restore (không đưa vào git)
├─ Installer/               Setup.iss (Inno Setup, đóng gói bin\x86\Release, icon ..\monitor.ico) + defaults/
├─ Restart.lnk              shortcut khởi động lại máy; MainForm chạy "Restart.lnk" ở thư mục chạy,
│                           chép tay vào bin trên máy cài (bộ cài loại trừ file này)
└─ monitor.ico              icon bộ cài
```

## 2. Cây thư mục `STM_Monitor/`

```
STM_Monitor/
├─ Program.cs · App.config · app.manifest · STM_Monitor.csproj · packages.config
├─ monitor.ico (ApplicationIcon)
├─ Properties/            Resources, Settings do Visual Studio sinh
├─ Resources/             ảnh nhúng (LOGO_BB_1, ASE201E, ASM200E)
│
├─ Core/
│  ├─ Configuration/      class Configuration: chỉ cấu hình (đọc / ghi file, giá trị đang dùng)
│  ├─ AppState.cs         kho cấu hình dùng chung: AppState.configs
│  └─ Win32 · RecycleController · LogColor
├─ Data/
│  ├─ Pg/                 thư viện kết nối PostgreSQL (namespace Pg, giống các app khác)
│  └─ Repository/         MonitorRepository
├─ Models/                LPR_Info, LinkCGIAxis, AppSettings, BienSoLuuES_CoTimeZone, ObjectDongBoThoiGianCam
│                         (4 class sau trước đây nằm cuối MainForm.cs / Configuration.cs)
└─ Forms/
   ├─ Main/               MainForm (~1990 dòng, sẽ chia partial ở giai đoạn 3b)
   ├─ Admin/              frmLogin, frmChangePassword, frmAbout
   └─ Setup/              frmOption
```

`frmLogin`, `frmChangePassword`, `frmOption` có thêm `.vi.resx`, `.en-US.resx` (bản ngôn ngữ, build thành `vi/`, `en-US/CMS-AIS_Monitor.resources.dll`).

### Nhóm thư mục con

Cùng tên thư mục và cách phân loại với Avigilon / Khai thác. Namespace = đường dẫn thư mục (ví dụ `Core/Common/` -> `...Core.Common`); `Core/Configuration/` giữ `...Core`. Sơ đồ cây bên trên chỉ ghi mức thư mục chính, vị trí từng file theo bảng này.

| Thư mục | Chứa |
|---|---|
| `Core/Common/` | `AppState`, `Win32` |
| `Core/Common/` (thêm) | `ErrorReporter`: tầng xử lý báo lỗi qua đây |
| `Core/Monitoring/` | `ProcessMonitor`: kiểm tra phần mềm đang chạy / bị treo |
| `Core/Storage/` · `Ui/` (thêm) | `DiskHelper` · `UiHelper` |
| `Integration/Camera/` | `InfraredControl`: bật / tắt đèn hồng ngoại |
| `Data/Connection/` | `AppDatabase`: kết nối chính, dùng qua `AppState.Database` |
| `Core/Storage/` · `Ui/` · `Machine/` | `RecycleController` · `LogColor` · `MachineHardware` |
| `Models/Results/` | `LPR_Info`, `BienSoLuuES_CoTimeZone` |
| `Models/Settings/` | `LinkCGIAxis`, `AppSettings`, `ObjectDongBoThoiGianCam` |
| `Forms/Setup/General/` | `frmOption` |

## 3. Namespace = đường dẫn thư mục

`Core/` và `Core/Configuration/` → `STM_Monitor.Core`; `Models/` → `STM_Monitor.Models`; `Forms/Admin/` → `STM_Monitor.Forms.Admin`... `Program.cs` giữ `STM_Monitor`, `Data/Pg/` giữ `Pg`.

- `Win32` trùng `SilverSea.Untilities.Win32`: `Program.cs` dùng alias `using Win32 = STM_Monitor.Core.Common.Win32;`.
- Mỗi file chỉ `using` đúng các namespace nó cần.

## 4. Lưu ý mã hóa file

- `Forms/Admin/frmLogin.cs` và `Forms/Setup/General/frmOption.cs` là **UTF-16**; grep/sed thông thường không tìm thấy nội dung trong đó. Khi sửa hàng loạt phải xử lý riêng (hoặc chuyển sang UTF-8 khi viết lại).
- `Core/Common/Win32.cs` là **ANSI (Windows-1252)**, có ký tự `ñ` trong một tên biến. Đọc/ghi như UTF-8 sẽ làm hỏng file.

## 5. Đã dọn (2026-12-07)

- `Ref/` → `References/`: bỏ 193 file không được build dùng (giữ đúng 37 file có trong output build).
- `LOGO_BB_1.png` chuyển vào `Resources/` (sửa đường dẫn trong `Resources.resx`, tên resource không đổi). Bỏ `system_config_boot.ico` (không dùng) và `monitor.png` ở gốc (không dùng).
- Build sau khi dọn cho ra đúng các file như trước (DLL giống từng byte); resource chính và bản ngôn ngữ đổi tiền tố namespace, khớp với class.

## 6. Hướng phụ thuộc

Mong muốn: `Forms → Core → Data → Models`. Phần logic dọn file, backup ES, đồng bộ giờ camera đang nằm trong `MainForm`; giai đoạn 4 tách sang `Core/` và `Integration/`.

## Việc còn tồn

- Chưa có ghi nhận đã thử trên máy giám sát thật.
- File hướng dẫn sử dụng còn ghi mật khẩu mặc định và màn hình của bản cũ.
