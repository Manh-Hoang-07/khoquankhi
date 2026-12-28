# Kế hoạch nâng Processing lên .NET 10

## Phạm vi áp dụng từ hiện tại

Theo yêu cầu mới, mọi công việc tiếp theo mặc định chỉ thực hiện trên bản chung Full. Không cần build, chạy test hoặc publish Plate và FireSmoke trừ khi được yêu cầu cụ thể. Các phần khảo sát và kế hoạch bên dưới ghi lại phạm vi ban đầu. Hướng dẫn chạy Visual Studio và build hiện hành nằm trong STMAnNinh/Processing/NET10_BUILD.md.

## 1. Mục tiêu

Tạo bản Processing độc lập dùng WinForms .NET 10, Windows x64. Giữ nguyên chức năng và dữ liệu hiện có, ưu tiên tái sử dụng DLL SilverSea và các thư viện đang dùng. Bản .NET Framework 4.8 hiện tại được giữ nguyên để đối chiếu.

Thư mục đích của tài liệu là `D:\BienBac\Sources\khoquankhi`. Khi thực hiện, xác định rõ thư mục bản sao sẽ dùng trong repo đích trước khi sửa mã. Người dùng sẽ tự quản lý Git mới.

## 2. Kết quả khảo sát

- Project chính nằm tại `STMAnNinh/Processing/FaceRecognition/STM_AnNinh.csproj`, dùng .NET Framework 4.8, định dạng MSBuild cũ, `packages.config`, x64, đầu ra `CMS-AIS.exe`.
- Có 368 file C# trong thư mục source sau khi loại thư mục build, khớp 368 mục Compile. Có 96 file Designer và 114 mục EmbeddedResource trong project, bao gồm SQL liên kết từ ngoài thư mục source.
- Có ba chế độ Full (không truyền Edition), Plate và FireSmoke. Hai bản Plate và FireSmoke đã build thành công với MSBuild hiện tại, có cảnh báo xung đột System.ValueTuple. Đây là kiểm tra biên dịch, chưa phải kiểm thử vận hành.
- Máy khảo sát có SDK 11.0.101 và Windows Desktop Runtime 10.0.10, 10.0.16. Chưa thấy SDK 10 trong danh sách SDK đã cài.
- Có bộ test `STMAnNinh/Processing/Tests/STM.Data.Tests` nhắm .NET 10. Test này chỉ bao phủ một phần data và repository.
- Bộ cài dùng Inno Setup tại `STMAnNinh/Processing/Installer/CMS-AIS.iss`; script bảo vệ dùng .NET Reactor. Bộ cài hiện kiểm tra .NET Framework 4.8.
- Chưa build toàn bộ Processing trên .NET 10, chưa chạy ứng dụng trên thiết bị thật.

## 3. Kết quả kiểm tra SilverSea

Đã chạy chương trình thử nghiệm riêng nhắm `net10.0-windows`, x64, dùng thư mục `References/Release_X64` để phân giải dependency. Cả 15 DLL dưới đây đều load và trả về toàn bộ kiểu qua `GetTypes()`. Metadata cho thấy tất cả là AMD64, ILOnly.

| DLL SilverSea | Framework khai báo | P/Invoke trực tiếp |
| --- | --- | ---: |
| AccessControlX64 | 4.5 | 134 |
| BarcodeX64 | 4.5 | 0 |
| CameraSDK | 4.0 | 754 |
| DatabasesX64 | 4.5 | 0 |
| FFmpegVideoPlayer | 4.8 | 3 |
| GSMX64 | 4.5 | 0 |
| IODeviceX64 | 4.5 | 0 |
| LedControllerX64 | 4.5 | 0 |
| LPRProcessingX64 | 4.5 | 0 |
| MailX64 | 4.5 | 0 |
| RegistrationX64 | 4.5 | 1 |
| ScaleX64 | 4.5 | 0 |
| SocketsX64 | 4.5 | 0 |
| UntilitiesX64 | 4.8 | 30 |
| Video.ToolsX64 | 4.8 | 614 |
| VXVideoPlayer | 4.8 | 9 |

Kết quả cho phép thử tái sử dụng DLL hiện tại. Chương trình thử chỉ load và đọc kiểu, chưa gọi các hàm chức năng, chưa xác nhận JIT cho mọi phương thức hoặc hỗ trợ chính thức từ nhà cung cấp. Chưa tìm thấy project source của SilverSea trong workspace đã khảo sát.

Các phụ thuộc cần kiểm tra khi chạy gồm SDK native của thiết bị, FFmpeg, ActiveX, Vortice/SharpGen và các thư viện managed đi kèm. Ví dụ Video.ToolsX64 tham chiếu AxInterop.NVRMEDIACLIENTAXCTRLLib, VXVideoPlayer tham chiếu Vortice và FFmpeg.AutoGen, UntilitiesX64 tham chiếu itextsharp, EPPlus và ExcelDataReader. Một DLL không có P/Invoke trực tiếp vẫn có thể phụ thuộc gián tiếp vào DLL khác.

## 4. Quyết định kỹ thuật đề xuất

- Giữ DLL SilverSea và phiên bản NuGet hiện có ở lần thử đầu nếu có asset phù hợp. Nâng từng gói khi có lỗi xác định được.
- Thử `CefSharp.WinForms.NETCore` 158.0.70 trước. Gói có target net6.0-windows7.0, NuGet tính tương thích với net10.0-windows. Kiểm tra native runtime, bridge JavaScript và khởi tạo thực tế. Chỉ cân nhắc WebView2 khi có lý do kỹ thuật rõ ràng.
- Giữ NEST 7.17.5 trong đợt nâng nền tảng, kiểm thử với Elasticsearch đang vận hành. Việc nâng client/server được đánh giá riêng.
- Ưu tiên publish framework-dependent cho thử nghiệm. Máy đích cần .NET 10 Windows Desktop Runtime x64. Có thể đánh giá self-contained sau khi xác nhận runtime và đóng gói.
- Giữ cấu hình và định dạng dữ liệu tương thích bản cũ. Không đưa khóa, mật khẩu hay cấu hình môi trường thật vào repo mới.

## 5. Các bước thực hiện

### Bước 1 — Chuẩn bị bản sao độc lập

1. Xác định thư mục bản sao trong repo đích, giữ nguyên repo nguồn.
2. Sao chép source Processing cùng `References`, `Database`, `SampleFile`, installer defaults, test và các script thực sự cần dùng. Giữ cấu trúc tương đối ban đầu để giảm lỗi đường dẫn.
3. Kiểm kê DLL managed/native, tài nguyên, file license được phép phân phối và file runtime đang được script copy từ thư mục build cũ. Tạo danh mục file cần phát hành cùng đường dẫn đích và nguồn.
4. Loại `.git`, `.vs`, `bin`, `obj`, cache NuGet, log và cấu hình bí mật khỏi bản sao source. Trước khi bỏ `bin`, xác định đầy đủ file runtime đang chỉ tồn tại ở đó và đưa các file cần thiết vào thư mục đầu vào có quản lý.
5. Rà soát `.gitignore` mới. Repo hiện tại bỏ qua phần lớn Installer và Prerequisites, đồng thời một số file runtime không được Git theo dõi. Đảm bảo clone sạch có đủ đầu vào hoặc tài liệu lấy dependency hợp lệ.

### Bước 2 — SDK và baseline

1. Cài SDK .NET 10 x64, kiểm tra `dotnet --list-sdks` và `dotnet --list-runtimes`.
2. Tạo `global.json` pin phiên bản SDK 10 thực tế đã cài, chọn chính sách roll-forward phù hợp.
3. Lưu kết quả build .NET Framework 4.8 cho Full, Plate, FireSmoke và danh sách cảnh báo. Ghi nhận các chức năng đang hoạt động trên môi trường kiểm thử.

### Bước 3 — Chuyển project

1. Chuyển sang SDK-style với `TargetFramework=net10.0-windows`, `UseWindowsForms=true`, `OutputType=WinExe`, `PlatformTarget=x64`, `AllowUnsafeBlocks=true`.
2. Giữ AssemblyName, RootNamespace, icon, manifest và điều kiện `EDITION_PLATE` / `EDITION_FIRESMOKE`. Đặt `GenerateAssemblyInfo=false` nếu giữ Properties/AssemblyInfo.cs.
3. Chuyển `packages.config` sang PackageReference, loại các reference framework đã có sẵn và HintPath trỏ cache packages. Giữ reference DLL vendor với đường dẫn tương đối và kiểm tra Copy Local.
4. Kiểm tra tự động gom source và resx. Dùng `Update` cho item đã được SDK gom, giữ metadata Designer cần thiết. Giữ `LogicalName=Migrations.*` cho SQL ngoài project vì DatabaseBootstrap đọc theo tên này.
5. Kiểm tra resource ảnh, Settings và App.config. Giữ System.Configuration.ConfigurationManager nếu dùng Settings; kiểm tra runtimeconfig thay cho các thiết lập runtime cũ.
6. Thay COMReference Excel bằng reference Interop phù hợp để `dotnet build` không gặp MSB4803. Kiểm tra chức năng nhập XLS trên máy có Office. VBIDE chỉ bỏ sau khi xác nhận không dùng.
7. Xử lý System.Windows.Forms.DataVisualization tại StatisticsChart và StatisticsReportForm. Có thể thử package port 1.0.0-prerelease.20110.1, kiểm tra biểu đồ và cân nhắc phương án thay thế nếu cần. Repository port đã lưu trữ.
8. Kiểm tra System.ServiceProcess.ServiceController, System.Management và các dependency Windows thực sự cần.

### Bước 4 — Restore và build

1. Restore, xem cảnh báo tương thích NuGet và dependency trùng. Giữ RestSharp 106.12, EPPlus 5.8.2, GMap 2.1.7, FontAwesome.Sharp 6.3, MQTTnet 3.1 và NEST 7 nếu kiểm tra cho phép.
2. Kiểm tra API cũ, bao gồm RestSharp Execute đồng bộ, timeout và xử lý lỗi HTTP. Chỉ sửa call site khi cần.
3. Rà soát WebRequest trong ImageService và các file khác. Có thể chuyển dần sang HttpClient, giữ credentials, timeout, cách xử lý stream và hành vi UI. Rà soát cả ServicePointManager trong Program và NotifyChannels.
4. Build đủ ba edition, lưu lỗi và cảnh báo theo nhóm. Ví dụ sau khi project đã được chuyển, chạy từ thư mục chứa csproj

```powershell
dotnet restore .\STM_AnNinh.csproj
dotnet build .\STM_AnNinh.csproj -c Release -p:Platform=x64
dotnet build .\STM_AnNinh.csproj -c Release -p:Platform=x64 -p:Edition=Plate
dotnet build .\STM_AnNinh.csproj -c Release -p:Platform=x64 -p:Edition=FireSmoke
```

### Bước 5 — Kiểm thử runtime

- Khởi động, đăng nhập, đổi ngôn ngữ, đóng và mở lại ứng dụng.
- Đọc cấu hình cũ, master.key và database.config trên bản sao dữ liệu kiểm thử; kiểm tra ghi cấu hình và quyền thư mục.
- Kết nối PostgreSQL, chạy migration trên database thử nghiệm và bộ test STM.Data.Tests. Không chạy script tạo/xóa database trên môi trường sản xuất.
- Kiểm tra Elasticsearch, MQTT, các tích hợp AI và luồng xử lý lỗi khi dịch vụ không sẵn sàng.
- Kiểm tra bản đồ tải trang, chọn điểm, mở marker, phím Esc, hành trình và khởi động sẵn Chromium.
- Kiểm tra các chức năng SilverSea đang sử dụng trong Processing trên môi trường được phép, gồm bản quyền, camera/video và các thiết bị tích hợp liên quan. Ghi rõ kết quả từng chức năng, kiến trúc DLL, đường dẫn native và lỗi nạp nếu có.
- Kiểm tra xuất/nhập Excel, PDF tiếng Việt, biểu đồ và tài nguyên ảnh/âm thanh.
- Nếu có lỗi trong DLL vendor, xác định nguyên nhân và yêu cầu bản build .NET 10 hoặc source từ bên sở hữu khi cần. Không coi GetTypes thành công là bằng chứng chức năng đã chạy.

### Bước 6 — Publish và bộ cài

1. Publish riêng từng edition vào thư mục sạch, ví dụ

```powershell
dotnet publish .\STM_AnNinh.csproj -c Release -r win-x64 --self-contained false -p:Platform=x64 -p:Edition=Plate
```

2. Kiểm tra `CMS-AIS.exe` (apphost), `CMS-AIS.dll`, `.deps.json`, `.runtimeconfig.json`, tài nguyên và native DLL. Xác nhận cả Full và FireSmoke có output riêng.
3. Cập nhật Build/Apps/Build-AvigilonPlate.ps1, Build-AvigilonFireSmoke.ps1, Build/Helpers/Build-Common.ps1 và Installer/build_all.ps1 theo thư mục publish. Tránh bổ sung file từ bin cũ mà không có danh mục rõ ràng.
4. Kiểm tra phiên bản .NET Reactor có hỗ trợ bảo vệ assembly .NET 10 và quy trình nhúng SilverSea. Thử trên bản phát hành thử; xác minh ứng dụng sau bảo vệ chạy được. Không mặc định bảo vệ apphost EXE theo cách cũ.
5. Cập nhật CMS-AIS.iss để kiểm tra/cài Windows Desktop Runtime 10 x64 khi dùng framework-dependent. Giữ quy tắc bảo toàn cấu hình khi cài đè, gỡ cài và các prerequisite native cần thiết.
6. Thử cài mới và nâng cấp trên máy sạch. Kiểm tra bản đã bảo vệ, bản quyền, thiết bị và đường dẫn cấu hình. Kiểm tra cả khả năng quay về bản 4.8 với bản sao dữ liệu phù hợp.

## 6. Tiêu chí hoàn thành

- Clone sạch có thể restore, build và publish Full, Plate, FireSmoke bằng SDK đã pin.
- Các chức năng quan trọng đã được kiểm tra trên môi trường thực tế hoặc ghi rõ phần chưa kiểm thử.
- Bộ cài hoạt động trên máy sạch và khi cài đè, giữ dữ liệu và cấu hình cần thiết.
- Không phụ thuộc vào đường dẫn tuyệt đối của máy phát triển, cache hoặc thư mục bin cũ.
- Có danh sách dependency, cảnh báo còn lại và hướng dẫn build/phát hành trong repo mới.

## 7. Tài liệu tham khảo

- [CefSharp.WinForms.NETCore 158.0.70](https://www.nuget.org/packages/CefSharp.WinForms.NETCore/158.0.70)
- [RestSharp 106.12.0](https://www.nuget.org/packages/RestSharp/106.12.0)
- [MSBuild ResolveComReference](https://learn.microsoft.com/en-us/visualstudio/msbuild/resolvecomreference-task)
- [WinForms Data Visualization](https://github.com/dotnet/winforms-datavisualization)
- [AssemblyInfo do SDK sinh](https://learn.microsoft.com/en-us/dotnet/standard/assembly/set-attributes-project-file)
- [WebRequest obsolete](https://learn.microsoft.com/en-us/dotnet/fundamentals/syslib-diagnostics/syslib0014)
- [.NET publish](https://learn.microsoft.com/en-us/dotnet/core/deploying/)
