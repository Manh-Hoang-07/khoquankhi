# Processing .NET 10

Project WinForms tại FaceRecognition/STM_AnNinh.csproj nhắm Windows x64, framework-dependent. Phạm vi làm việc mặc định là bản chung Full. Từ nay chỉ build, chạy, kiểm thử và publish bản Full. Các edition Plate và FireSmoke được giữ nguyên trong mã, chỉ xử lý khi có yêu cầu cụ thể. SDK được pin trong global.json. Chạy lệnh từ STMAnNinh/Processing để CLI sử dụng đúng SDK.

## Chạy bằng Visual Studio

1. Dùng Visual Studio 18.0 trở lên với workload .NET desktop development. SDK đang pin là 10.0.405, cho phép bản vá mới hơn trong dòng 10.0.4xx. Nên dùng Visual Studio tương thích với SDK 10.0.4xx.
2. Cài SDK phù hợp bằng Visual Studio Installer hoặc bộ cài .NET SDK chính thức. Khởi động lại Visual Studio sau khi cài.
3. Mở STMAnNinh/Processing/STM_ANNINH_DEV.sln. Nếu cần, chọn STM_AnNinh làm Startup Project và chọn cấu hình Debug | x64.
4. Nhấn Start hoặc F5. Khi không truyền Edition, project tự chọn Full. Không cần sửa đường dẫn source, DLL hay output để chạy.

Máy hiện tại có SDK 10.0.405 cục bộ tại %LOCALAPPDATA%\Codex\dotnet10. Thư mục .dotnet trong Processing là junction trỏ tới SDK này và được Git bỏ qua. global.json tìm SDK tại .dotnet trước, sau đó tìm trong cài đặt hệ thống. Đã kiểm tra dotnet --version và build Debug x64 thành công qua dotnet hệ thống. Hãy đóng và mở lại Visual Studio để thử Start. Chưa xác nhận trực tiếp phiên Visual Studio.

Trên máy khác, cài SDK 10.0.405 hoặc bản vá mới hơn thuộc 10.0.4xx ở cấp hệ thống. Nếu muốn dùng SDK cục bộ, tạo junction .dotnet trỏ tới thư mục cài SDK trước khi mở solution. Không cần sửa đường dẫn source hay DLL.

Khi chạy lần đầu, ứng dụng có thể cần quyền quản trị, cấu hình PostgreSQL và bản quyền hợp lệ. Kết quả build thành công chưa xác nhận các tích hợp và giao diện hoạt động trên máy thực tế.

## Build và kiểm thử

Cài .NET 10 SDK x64. Máy chạy cần .NET 10 Windows Desktop Runtime x64.

~~~powershell
dotnet --version
dotnet restore .\FaceRecognition\STM_AnNinh.csproj
dotnet build .\FaceRecognition\STM_AnNinh.csproj -c Release -p:Platform=x64
dotnet test .\Tests\STM.Data.Tests\STM.Data.Tests.csproj
~~~

Build Release mặc định nằm trong FaceRecognition/bin/x64/Release. Test PostgreSQL cần STM_TEST_PG trỏ đến máy chủ thử nghiệm với tài khoản được phép tạo/xóa database tạm. Khi không thiết lập, các test cần PostgreSQL được bỏ qua. Không dùng thông tin kết nối sản xuất.

Máy hiện tại có SDK 10.0.405 cài cục bộ tại %LOCALAPPDATA%\Codex\dotnet10\dotnet.exe. Có thể gọi trực tiếp đường dẫn này khi SDK chưa có trong PATH.

## Publish và bộ cài

~~~powershell
.\Installer\Publish-Net10.ps1 -Edition Full -OutputDirectory .\FaceRecognition\bin\publish-full
.\Installer\build_all.ps1 -Edition Full -AboutFile C:\path\to\approved\about.txt
~~~

Thư mục publish phải trống. -AboutFile hoặc biến môi trường STM_PROCESSING_ABOUT_FILE cung cấp thông tin about và bản quyền được phép dùng cho bản phát hành. Khi thiếu, script cảnh báo và không tự tạo khóa bản quyền. Kiểm tra metadata của từng edition trước khi đóng gói.

Bộ cài cần Inno Setup 6, các bộ Visual C++ trong Prerequisites, và Installer/key/master.key do quản trị viên cung cấp. Các tệp này được giữ ngoài Git. .NET Reactor được dùng để bảo vệ CMS-AIS.dll và nhúng SilverSea. Apphost CMS-AIS.exe được giữ nguyên. Có thể dùng -NoProtect cho bộ cài thử. Bộ cài kiểm tra Windows Desktop Runtime 10 x64 và hiển thị hướng dẫn cài nếu thiếu.

Bản cập nhật cần toàn bộ payload publish, gồm DLL, deps, runtimeconfig và native assets. Kiểm tra quy trình cập nhật trên máy thử trước khi phát hành.

## Tệp runtime

Build Release hiện dùng .NET 10 tại `bin/x64/Release`. Đã bỏ khai báo trực tiếp `Microsoft.IO.RecyclableMemoryStream`; EPPlus vẫn yêu cầu và NuGet sẽ tự lấy. Đã bỏ sao chép `Cntk.Composite-2.5.1.dll` vì không tìm thấy tham chiếu trong mã và các tệp runtime đã kiểm tra. DLL nguồn được giữ để các project khác có thể sử dụng.

Các DLL SDK camera, thiết bị và codec có thể được nạp động. Chỉ loại bỏ thêm sau khi kiểm tra trên thiết bị tương ứng.

### Resource của SilverSea.Video.ToolsX64

DLL gốc chứa resource WinForms kiểu BinaryFormatter, gây lỗi khi mở thiết lập camera trên .NET 10. Bản chuyển đổi nằm trong `References/Release_X64/net10`. DLL gốc và satellite gốc được giữ nguyên. Công cụ `Build/Tools/UpgradeVideoResources` đọc dữ liệu NRBF và chuyển các kiểu designer đã biết sang resource dùng TypeConverter, không bật BinaryFormatter.

Hiện project đang dùng DLL gốc để thử nghiệm với `EnableUnsafeBinaryFormatterSerialization` và package `System.Runtime.Serialization.Formatters` 10.0.0. Cấu hình này có rủi ro bảo mật và chỉ dùng tạm khi kiểm thử. Để quay về bản chuyển đổi, đổi HintPath sang thư mục `net10` và bỏ flag cùng package tương thích.

Khi thay DLL gốc, chạy từ thư mục gốc repository với SDK .NET 10 và kiểm tra kết quả trước khi cập nhật bản chuyển đổi.

~~~powershell
dotnet run --project .\Build\Tools\UpgradeVideoResources -c Release -- .\STMAnNinh\Processing\References\Release_X64\SilverSea.Video.ToolsX64.dll .\STMAnNinh\Processing\References\Release_X64\net10\SilverSea.Video.ToolsX64.dll
dotnet run --project .\Build\Tools\UpgradeVideoResources -c Release -- .\STMAnNinh\Processing\References\Release_X64\vi\SilverSea.Video.ToolsX64.resources.dll .\STMAnNinh\Processing\References\Release_X64\net10\vi\SilverSea.Video.ToolsX64.resources.dll
~~~

Resource ActiveX của VMSSDKPlayer được giữ nguyên vì có định dạng lưu trạng thái riêng. Màn hình sử dụng resource này vẫn cần được kiểm thử và có thể cần DLL từ nhà cung cấp tương thích .NET 10. Kiểm tra quyền sửa đổi và phân phối thư viện trước khi phát hành.

FaceRecognition/RuntimeFiles.props ánh xạ native SDK và tài nguyên từ References/Release_X64 sang thư mục build/publish. Các tệp bổ sung đã được lấy từ bản x64 cũ và lưu trong References/Release_X64. SHA-256 của chúng nằm trong runtime-recovered.sha256. Kiểm tra quyền phân phối và xuất xứ với nhà cung cấp trước khi phát hành.

Thư mục AvigilonRedist của bản cũ chưa được đưa vào danh mục publish. Nếu triển khai camera cần SDK này, lấy bộ runtime được cấp phép và xác nhận phiên bản phù hợp trên máy thử. Các thư mục chứa log, cache, cấu hình máy và khóa bản quyền của bản cũ không được đưa vào publish.

## Kết quả và việc còn lại

Ba edition đã build và publish với SDK 10.0.405. Test không dùng PostgreSQL đã chạy thành công. Assembly publish nạp được kiểu và có đủ ba resource Migrations.*. Đã thử .NET Reactor với DLL ứng dụng và thử nhúng SilverSea bằng một chương trình kiểm tra nhỏ. Inno Setup đã kiểm tra biên dịch script ở chế độ không tạo bộ cài.

Cần kiểm thử ứng dụng thực tế, bản đã bảo vệ và cài đè trên máy sạch. Các luồng camera, thiết bị, bản quyền, PostgreSQL, Elasticsearch, MQTT, bản đồ, Excel, PDF và biểu đồ cần môi trường thử nghiệm phù hợp. PDFsharp-MigraDoc-gdi và clipper_library còn cảnh báo NU1701. Các API HTTP và mã hóa cũ còn cảnh báo obsolete; cần đánh giá hành vi trước khi thay đổi.
