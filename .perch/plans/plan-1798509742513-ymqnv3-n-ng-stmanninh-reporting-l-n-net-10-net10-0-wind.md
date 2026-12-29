# Nâng STMAnNinh\Reporting lên .NET 10 (net10.0-windows, x64)

Phạm vi: chỉ `STMAnNinh/Reporting/FaceRecognition/STM_ANNINH_BaoCao.csproj` (WinForms, Assembly `CMS-AIS_Client`, RootNamespace `STM_KhaiThac_AnNinh`). Không sửa UI, không sửa SQL/logic nghiệp vụ, không nâng package major trong pha chuyển đổi. Mẫu tham chiếu: `STMAnNinh/Processing` đã chuyển thành công (SDK-style, `net10.0-windows`, `x64`, framework-dependent).

## Đã kiểm chứng (2026-12-29)

- Reporting còn là **old-style `.csproj` .NET Framework 4.8** (`ToolsVersion="12.0"`, `TargetFrameworkVersion v4.8`, 1710 dòng), dùng `packages.config` (45 package) + `Reference` có `HintPath` + 3 `COMReference`. Processing đã là SDK-style `net10.0-windows`.
- Quy mô: **351 file `.cs`**, 117 `EmbeddedResource`, 108 `None` (Resources), 8 `Content`. Không có `Tests/` riêng (Processing có `Tests/STM.Data.Tests`).
- DLL native **SilverSea giống hệt Processing**: `SilverSea.Video.ToolsX64.dll` cùng SHA256 `0C0DECBA...`. Nghĩa là bộ DLL native này đã chạy được trên net10 ở Processing — đây là điểm an toàn nhất của việc nâng.
- SDK trên máy: system `dotnet` là **11.0.101**; SDK 10.0.405 cài ở `%LOCALAPPDATA%\Codex\dotnet10` (đúng bản Processing pin trong `global.json`). Mọi build/publish phải dùng bản 10.0.405, không dùng system dotnet.
- Installer: `CMS-AIS_Client.iss` hiện kiểm tra **.NET Framework 4.8** (release >= 528040) và `Build-Package.ps1` bảo vệ exe bằng .NET Reactor trước khi đóng gói.

## Rủi ro đã rà trong code (351 file)

| Hạng mục | Số lần | Xử lý |
|---|---|---|
| `SilverSea.*` | 60 file | Giữ `Reference` HintPath `References\Release_X64`, không đổi DLL |
| `RestSharp` | 77 | Giữ bản 106.12.0 như Processing; thay bằng `HttpClient` là việc tách riêng, không làm trong pha này |
| `ServiceController` | 18 | Thêm `System.ServiceProcess.ServiceController` 10.0.0 (như Processing) |
| `EPPlus` | 14 | Nâng 5.8.2 -> 8.0.1 (đồng bộ Processing), soát API/license |
| `WebClient` | 3 chỗ | Thay bằng `HttpClient` (deprecated từ .NET 6) |
| `System.Web` / `System.Web.UI.WebControls` | 2 chỗ | Bỏ `using`; kiểm tra `ThongTinBienSo2.cs`, `ImageService.cs` |
| `ConfigurationManager` | 2 chỗ | Thêm `System.Configuration.ConfigurationManager` 10.0.0 |
| `DataVisualization` | 4 | Giữ package prerelease như Processing |
| `System.Data.SQLite` | 0 lần dùng trong code | Xóa package + `DbProviderFactories` trong `app.config` |
| `Thread.GetDomain()` | `Program.cs` | API bị xóa trong .NET Core -> `AppDomain.CurrentDomain` |
| `BinaryFormatter` | 0 | Giữ `EnableUnsafeBinaryFormatterSerialization` tạm (SilverSea), tắt sau khi kiểm thử thiết bị thật |
| WPF (`Presentation*`, `WindowsFormsIntegration`) | 0 | Không có; số "156" trước đó là khớp nhầm `System.Windows.Forms` |

## Pha 0: Baseline và sao lưu

- Build Release `x64` bản net48 hiện tại bằng MSBuild của Visual Studio, lưu cảnh báo/lỗi làm mốc. Xác nhận chạy được: khởi động, đăng nhập, xem camera, 1 báo cáo PDF/Excel.
- Sao lưu `STM_ANNINH_BaoCao.csproj` + `packages.config` + `app.config` thành bản `.bak-net48` (hoặc branch/tag nếu repo có git) trước khi đụng.
- Tạo `STMAnNinh/Reporting/global.json` pin SDK `10.0.405`, `rollForward: latestPatch`, `paths: [".dotnet", "$host$"]` — sao chép đúng mẫu `Processing/global.json`.

## Pha 1: Chuyển sang SDK-style `net10.0-windows`

- Viết `STM_ANNINH_BaoCao.csproj` mới theo mẫu `Processing/FaceRecognition/STM_AnNinh.csproj`: `TargetFramework net10.0-windows`, `UseWindowsForms`, `PlatformTarget x64`, `RuntimeIdentifier win-x64`, `SelfContained false`, `Platforms x64`, `OutputPath bin\x64\$(Configuration)\`, `AppendTargetFrameworkToOutputPath false`, `GenerateAssemblyInfo false`, `GenerateResourceUsePreserializedResources true`, `EnableUnsafeBinaryFormatterSerialization true`, `ApplicationIcon AI_icon_KT.ico`, `ApplicationManifest app.manifest`, `RootNamespace STM_KhaiThac_AnNinh`, `AssemblyName CMS-AIS_Client`.
- `EnableDefaultItems true`, `EnableDefaultNoneItems false`, `EnableDefaultEmbeddedResourceItems false`; xử lý `.resx`/`.designer.cs` bằng khối `Compile Update` + `EmbeddedResource Update` (giữ `DependentUpon`) như Processing — đặc biệt các file tên lệch hoa/thường (`frmBCNguoi.designer.cs`, `frmBCBienSoAnh.Designer.cs`...). Không sửa tay `*.Designer.cs`/`*.resx`.
- Chuyển 45 package trong `packages.config` sang `PackageReference`, đồng bộ version với Processing khi an toàn:

| Package | net48 hiện tại | net10 |
|---|---|---|
| CefSharp.Common/WinForms | 158.0.70 | `CefSharp.WinForms.NETCore` 158.0.70 |
| NEST / Elasticsearch.Net | 7.17.4 | 7.17.5 |
| EPPlus | 5.8.2 | 8.0.1 |
| FontAwesome.Sharp | 6.3.0 | 6.6.0 |
| GMap.NET.Core/WinForms | 2.1.7 | 2.3.1 |
| Newtonsoft.Json | 13.0.1 | 13.0.4 |
| Dapper | 2.1.35 | 2.1.100 |
| Npgsql | 8.0.8 | 11.0.0 (chỉ chốt sau smoke test PostgreSQL thật) |
| Serilog / Serilog.Sinks.File | 2.11.0 / 5.0.0 | 4.4.2 / 8.0.0 |
| MQTTnet / Extensions.ManagedClient | 3.1.2 | Giữ 3.1.2 (không nhảy 5.x trong pha này) |
| PDFsharp-MigraDoc-gdi | 1.50.5147 | 6.5.1 |
| RestSharp | 106.11.7 | 106.12.0 |
| SSH.NET | 2020.0.2 | Giữ (netstandard2.0) |
| BouncyCastle.Cryptography | 2.4.0 | Giữ |
| Xabe.FFmpeg | 5.0.2 | Giữ (netstandard2.0) |
| System.* shim (Buffers, Memory, ValueTuple...) | nhiều | Xóa — framework đã có |
| Microsoft.CSharp | 4.6.0 | Xóa |
| Stub/System.Data.SQLite | 1.0.115.5 | Xóa (0 lần dùng trong code) |

- Thêm package framework mới: `System.ServiceProcess.ServiceController` 10.0.0, `System.Configuration.ConfigurationManager` 10.0.0, `System.Windows.Forms.DataVisualization` (prerelease như Processing).
- COM: bỏ `Microsoft.Office.Core` và `VBIDE` (đã xác nhận chưa dùng ở code); `Microsoft.Office.Interop.Excel` chuyển sang `PackageReference 15.0.4795.1001` như Processing (dùng ở `frmImportDataBlackList.cs` + `frmBCBienSo.cs`).
- Kiểm tra đặc biệt: `LiveCharts 0.9.7` (net45) và `RJCodeAdvance.RJControls 1.0.0` (net45) — xác định file nào dùng; nếu thực sự dùng thì thử build, không build được thì thay bằng `DataVisualization`/control thuần trước khi sang Pha 2.
- `app.config`: bỏ `startup/supportedRuntime`, `assemblyBinding` (NuGet tự sinh `deps.json`/`runtimeconfig.json`), `system.data/DbProviderFactories` (SQLite); giữ lại phần còn ý nghĩa, nếu không giữ thì xóa file và bỏ `<AppConfig>`.

## Pha 2: Sửa lỗi biên dịch net10

- `Program.cs`: `Thread.GetDomain()` -> `AppDomain.CurrentDomain`; kiểm tra khởi tạo CefSharp (nếu có chỗ khác) dùng bản NETCore.
- Thay 3 chỗ `WebClient` bằng `HttpClient` dùng chung; bỏ `System.Web.UI.WebControls` ở `ThongTinBienSo2.cs`.
- Build Release `x64` bằng SDK 10.0.405, sửa lỗi theo từng nhóm (framework API đã xóa, package API đổi). Không gộp sửa giao diện trong pha này.
- Mục tiêu: build sạch (hoặc chỉ còn cảnh báo đã chấp nhận như NU1701/GDI, WFO1000) và chạy được trên máy có runtime .NET 10.

## Pha 3: Publish và Installer

- Tạo `STMAnNinh/Reporting/Installer/Publish-Net10.ps1` theo mẫu `Processing/Installer/Publish-Net10.ps1`: publish `Release`, `win-x64`, framework-dependent, `-p:Platform=x64`, thư mục đích phải trống, kiểm tra tồn tại `CMS-AIS_Client.exe`, `.dll`, `.deps.json`, `.runtimeconfig.json`, `libcef.dll`.
- Cập nhật `CMS-AIS_Client.iss`: thay kiểm tra .NET Framework 4.8 bằng kiểm tra runtime .NET 10 (hoặc cài đặt kèm Desktop Runtime 10), rà các dòng `Source:` copy DLL native (SilverSea, FFmpeg `x64`, `SQLite.Interop.dll` nếu còn) và `Help/**`. Giữ nguyên phần VC++ Redist.
- Cập nhật `Build-Package.ps1` trỏ đúng thư mục publish net10. Kiểm thử trước với `-NoProtect`; chỉ bật .NET Reactor khi đã xác nhận Reactor xử lý được apphost `.exe` + `.dll` của net10.

## Pha 4: Kiểm thử thực tế (bắt buộc, Reporting không có test tự động)

- Smoke test trên máy thật với PostgreSQL thật: khởi động/đăng nhập, xem camera trực tiếp (SilverSea + FFmpeg), báo cáo PDF/Excel, import blacklist XLS -> XLSX, MQTT nhận sự kiện, Elasticsearch, bản đồ GMap, web map CefSharp.
- So sánh với baseline Pha 0. Chạm `Data/` hoặc `Core/Security` thì phải có kiểm thử PostgreSQL thật trước khi bàn giao.

## Pha 5: Nâng package major (tách riêng, không gộp với Pha 1-2)

- MQTTnet 3.1.2 -> 5.x (và ManagedClient 4.x), Npgsql 11.0.0 chốt, EPPlus 8.x soát license — mỗi đợt một package, build + smoke test lại.

## Ràng buộc chung

- Designer trước, code-behind sau; không sửa tay `*.Designer.cs`/`*.resx` ngoài ngoại lệ đã quy định.
- Không sửa `packages/`, `bin/`, `obj/`, `References/` (DLL native) và `Installer/Protected/`.
- Không refactor hàng loạt, không đổi namespace `STM_KhaiThac_AnNinh`.
- Bàn giao phải nêu file đã sửa, Platform `x64`, kết quả build Release và smoke test thật. Không bàn giao khi chưa build.