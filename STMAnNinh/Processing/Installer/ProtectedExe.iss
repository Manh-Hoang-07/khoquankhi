; Dùng chung cho các bộ cài: chọn file chạy đưa vào bộ cài (AppExe).
; Cần định nghĩa trước: Goc, FileChay, ProtectedDir.
; Mặc định lấy bản đã qua .NET Reactor (Protect-Exe.ps1). ISCC /DNoProtect = đóng gói bản chưa bảo vệ (chỉ để thử).
#ifdef NoProtect
  #define AppAssembly Goc + "\CMS-AIS.dll"
  #pragma warning "Đóng gói file chạy CHƯA được bảo vệ (/DNoProtect)"
#else
  #define AppAssembly ProtectedDir + "\CMS-AIS.dll"
  #if !FileExists(AppAssembly)
    #error Chưa có file chạy đã bảo vệ: chạy Build-Package.ps1 (hoặc Protect-Exe.ps1) trước.
  #endif
  #if GetFileDateTimeString(AppAssembly, "yyyymmddhhnnss", "", "") < GetFileDateTimeString(Goc + "\CMS-AIS.dll", "yyyymmddhhnnss", "", "")
    #error File đã bảo vệ cũ hơn bản build: bảo vệ lại trước khi đóng gói.
  #endif
#endif

; Thư viện SilverSea đã được nhúng vào file chạy (Protect-Exe.ps1): không đưa file nào của nó vào bộ cài,
; và xóa file của bản cài trước khi cài đè. SsExclude dùng ở đầu Excludes của từng bộ cài.
; Bản thử /DNoProtect không nhúng gì nên vẫn giữ các file.
#ifdef NoProtect
  #define SsExclude ""
  #define SsLocaleDirExclude ""
#else
  #define SsExclude "*SilverSea*,"
  #define SsLocaleDirExclude "\en-US,\vi,"
[InstallDelete]
Type: files; Name: "{app}\*SilverSea*"
Type: files; Name: "{app}\en-US\*SilverSea*"
Type: files; Name: "{app}\vi\*SilverSea*"
Type: files; Name: "{app}\vi-VN\*SilverSea*"
#endif

; Thư viện cũ có CVE mà phần mềm không dùng tới: DotNetZip (CVE-2024-48510), log4net 1.2.10 (CVE-2018-1285),
; iTextSharp 5.5.13.0. Không đưa vào bộ cài, và xóa file của bản cài trước để quét an ninh không còn thấy.
#define UnusedExclude "Ionic.Zip.*,log4net.*,log4netsetting.config,itextsharp.*,LiveX.exe,FingerTec_Ingressus_SDK_*.exe,regocx_Ingressus.bat,AXISMediaControlSDK_redist.exe,RestartOnCrash.exe,\Resources\logs,\Text0.txt,\Text1.txt,\oemLogo - Copy.jpg,\oemLogo - Mobile.jpg,\oeminfo -Mobile.txt,\Release Notes.txt,\SetDoPhanGiai\SetDoPhanGiai.bat,"
[InstallDelete]
Type: files; Name: "{app}\Ionic.Zip.dll"
Type: files; Name: "{app}\Ionic.Zip.xml"
Type: files; Name: "{app}\log4net.dll"
Type: files; Name: "{app}\log4net.xml"
Type: files; Name: "{app}\log4netsetting.config"
Type: files; Name: "{app}\itextsharp.dll"
Type: files; Name: "{app}\itextsharp.xml"

; Bộ cài driver / SDK thiết bị (GeoVision LiveX, FingerTec, Axis) để riêng ở Dist\Drivers, máy nào cần thì cài tay.
; RestartOnCrash không phần mềm nào dùng.
Type: files; Name: "{app}\LiveX.exe"
Type: files; Name: "{app}\FingerTec_Ingressus_SDK_*.exe"
Type: files; Name: "{app}\regocx_Ingressus.bat"
Type: files; Name: "{app}\AXISMediaControlSDK_redist.exe"
Type: files; Name: "{app}\RestartOnCrash.exe"

; Log cũ và file để lại từ máy phát triển. SetDoPhanGiai.bat không dùng nữa (Monitor gọi thẳng QRes.exe).
Type: files; Name: "{app}\Resources\logs\image_processing_logs_201*.txt"
Type: files; Name: "{app}\Text0.txt"
Type: files; Name: "{app}\Text1.txt"
Type: files; Name: "{app}\oemLogo - Copy.jpg"
Type: files; Name: "{app}\oemLogo - Mobile.jpg"
Type: files; Name: "{app}\oeminfo -Mobile.txt"
Type: files; Name: "{app}\Release Notes.txt"
Type: files; Name: "{app}\SetDoPhanGiai\SetDoPhanGiai.bat"
