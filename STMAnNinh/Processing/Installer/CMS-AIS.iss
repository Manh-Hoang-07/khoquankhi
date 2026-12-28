; Bộ cài phần mềm An Ninh (CMS-AIS), bản x64.
; Build phần mềm ở Release|x64 trước, rồi biên dịch file này bằng Inno Setup 6.
; File ra: Installer\Output\CMS-AIS_<PlateRecognition|FireSmokeDetection|Processing>_Setup.exe

; Goc có thể truyền từ dòng lệnh: ISCC /DGoc=<thư mục>
#ifndef Goc
  #define Goc "..\FaceRecognition\bin\publish-net10\Full"
#endif
; Bản cài: ISCC /DEdition=Plate (biển số) | /DEdition=FireSmoke (khói cháy); không truyền = bản gộp (như cũ).
; Phải build phần mềm cùng bản: msbuild /p:Edition=Plate|FireSmoke (xem build_all.ps1).
#ifndef Edition
  #define Edition ""
#endif
#if Edition == "Plate"
  #define TenPM "CMS-AIS - Nhận diện biển số"
  #define TenCu "CMS-AIS An Ninh - Nhận diện biển số"
  #define TenFile "PlateRecognition"
  #define IdPM "{{6F0B7C1E-3D0A-4C57-9B6E-2A9D4E51C7B4}"
  #define ThuMuc "{commonpf64}\Silver Sea Software\CMS-AIS_PlateRecognition"
  #define HauTo "_Plate"
#elif Edition == "FireSmoke"
  #define TenPM "CMS-AIS - Nhận dạng khói, cháy"
  #define TenCu "CMS-AIS An Ninh - Cảnh báo cháy, khói"
  #define TenFile "FireSmokeDetection"
  #define IdPM "{{6F0B7C1E-3D0A-4C57-9B6E-2A9D4E51C7B5}"
  #define ThuMuc "{commonpf64}\Silver Sea Software\CMS-AIS_FireSmokeDetection"
  #define HauTo "_FireSmoke"
#else
  #define TenPM "CMS-AIS - Xử lý"
  #define TenCu "CMS-AIS An Ninh"
  #define TenFile "Processing"
  #define IdPM "{{6F0B7C1E-3D0A-4C57-9B6E-2A9D4E51C7B3}"
  #define ThuMuc "{commonpf64}\Silver Sea Software\CMS-AIS_Processing"
  #define HauTo ""
#endif
; thư mục cấu hình trong ProgramData, phải khớp Edition.ConfigDir trong code
#if Edition == ""
  #define ThuMucCH "{commonappdata}\STM\STM_AnNinh_KM"
#else
  #define ThuMucCH "{commonappdata}\Silver Sea Software\CMS_AIS_AnNinh_" + Edition
#endif
#define FileChay "CMS-AIS.exe"
#define PhienBan GetVersionNumbersString(Goc + "\" + FileChay)
; file chạy đóng gói là bản đã qua .NET Reactor
#define ProtectedDir "Protected" + HauTo
#include "ProtectedExe.iss"

[Setup]
AppId={#IdPM}
AppName={#TenPM}
AppVersion={#PhienBan}
AppPublisher=Silver Sea Software
AppCopyright=Copyright © Silver Sea Software 2010 - 2026
VersionInfoVersion={#PhienBan}
; máy cài đè: tạo nhóm Start Menu theo tên mới, lối tắt tên cũ xóa ở [InstallDelete]
UsePreviousGroup=no
UsePreviousTasks=no
; Phần mềm ghi cấu hình và log vào chính thư mục của nó (chạy bằng quyền quản trị); user thường chỉ đọc, xem LockInstallDir.iss
DefaultDirName={#ThuMuc}
DefaultGroupName={#TenPM}
DisableProgramGroupPage=yes
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=Output
OutputBaseFilename=CMS-AIS_{#TenFile}_Setup
SetupIconFile=..\icon.ico
UninstallDisplayIcon={app}\{#FileChay}
Compression=lzma2
SolidCompression=yes
LZMAUseSeparateProcess=yes
WizardStyle=modern

[InstallDelete]
Type: filesandordirs; Name: "{commonprograms}\{#TenCu}"
Type: files; Name: "{autodesktop}\{#TenCu}.lnk"

[Languages]
Name: "vi"; MessagesFile: "Vietnamese.isl"

[Tasks]
Name: "desktopicon"; Description: "Tạo biểu tượng ngoài Desktop"

[Dirs]
Name: "{app}"
Name: "{app}\configFile"
Name: "{app}\logs"

[InstallDelete]
; TeamViewer của bản cũ: cài đè thì xóa luôn
Type: files; Name: "{app}\TeamViewerQS_vi.exe"

[Files]
; Toàn bộ thư mục Release, bỏ cấu hình của máy build, log, cache, file tạm và file thử
; Bỏ luôn đồ thừa còn nằm trong Release: công cụ cấu hình cũ, script SQL Server, bản build cũ dưới tên khác
Source: "{#Goc}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; \
  Excludes: "{#SsExclude}{#UnusedExclude}TeamViewer*.exe,\{#FileChay},\CMS-AIS.dll,\configFile,\key,\logs,\DuLieuAnh,\cache,\GPUCache,\tmp,\sdk_log,\update,*_Secure,*.pdb,*.vshost.*,\debug.log,\tmp.rar,\view100_bak.json,\14_58_55_PM_KhuonMat.jpgKM.jpg,\aa,\bin,\ug,\en-UM,\x86,\XemAnh,\Test*.exe,\Test*.exe.config,\DatabaseConfig.*,\Start SQL Server.bat,\sql64.bat,\CMS-AIS_FACE&CROWD.*,\Quan Ly CSDL.*,\TBVISION AI.*,\ViewPro_KM.*"
Source: "{#Goc}\{#FileChay}"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#AppAssembly}"; DestDir: "{app}"; DestName: "CMS-AIS.dll"; Flags: ignoreversion
; Không chép sẵn cấu hình kết nối: lần chạy đầu phần mềm mở form để nhập rồi tự tạo connection.json
; File thiết lập mặc định (chỉ những mục không lưu trong CSDL); không ghi đè khi cài lại, không xóa khi gỡ
; Máy đang dùng bản cũ còn setting.config thì không chép, để phần mềm tự chuyển sang appsettings.json
Source: "defaults\appsettings.json"; DestDir: "{app}\configFile"; Flags: onlyifdoesntexist uninsneveruninstall; \
  Check: not FileExists(ExpandConstant('{app}\configFile\setting.config'))
Source: "defaults\logging.json"; DestDir: "{app}\configFile"; Flags: onlyifdoesntexist uninsneveruninstall
; Chức năng AI bật sẵn theo bản: features.json (gộp), features_Plate.json, features_FireSmoke.json
; Máy còn features.json của bản trước trong ProgramData thì không chép, để phần mềm tự chuyển sang
Source: "defaults\features{#HauTo}.json"; DestDir: "{app}\configFile"; DestName: "features.json"; Flags: onlyifdoesntexist uninsneveruninstall; \
  Check: not FileExists(ExpandConstant('{#ThuMucCH}\features.json'))
Source: "..\Database\*"; DestDir: "{app}\Database"; Excludes: "08_du_lieu_test_canhbao.sql"; Flags: ignoreversion

; Gói Visual C++ (x86 và x64), kèm sẵn để cài được trên máy không có mạng
Source: "..\Prerequisites\Visual C++ 2005 SP1\vcredist_x86.exe"; DestDir: "{tmp}"; DestName: "vc2005_x86.exe"; Flags: deleteafterinstall
Source: "..\Prerequisites\Visual C++ 2005 SP1\vcredist_x64.exe"; DestDir: "{tmp}"; DestName: "vc2005_x64.exe"; Flags: deleteafterinstall
Source: "..\Prerequisites\Visual C++ 2008 SP1\vcredist_x86.exe"; DestDir: "{tmp}"; DestName: "vc2008_x86.exe"; Flags: deleteafterinstall
Source: "..\Prerequisites\Visual C++ 2008 SP1\vcredist_x64.exe"; DestDir: "{tmp}"; DestName: "vc2008_x64.exe"; Flags: deleteafterinstall
Source: "..\Prerequisites\Visual C++ 2010 SP1\vcredist_x86.exe"; DestDir: "{tmp}"; DestName: "vc2010_x86.exe"; Flags: deleteafterinstall
Source: "..\Prerequisites\Visual C++ 2010 SP1\vcredist_x64.exe"; DestDir: "{tmp}"; DestName: "vc2010_x64.exe"; Flags: deleteafterinstall
Source: "..\Prerequisites\Visual C++ Redistributable for Visual Studio 2012\vcredist_x86.exe"; DestDir: "{tmp}"; DestName: "vc2012_x86.exe"; Flags: deleteafterinstall
Source: "..\Prerequisites\Visual C++ Redistributable for Visual Studio 2012\vcredist_x64.exe"; DestDir: "{tmp}"; DestName: "vc2012_x64.exe"; Flags: deleteafterinstall
Source: "..\Prerequisites\Visual C++ Redistributable for Visual Studio 2013\vcredist_2013u5_x86.exe"; DestDir: "{tmp}"; DestName: "vc2013_x86.exe"; Flags: deleteafterinstall
Source: "..\Prerequisites\Visual C++ Redistributable for Visual Studio 2013\vcredist_2013u5_x64.exe"; DestDir: "{tmp}"; DestName: "vc2013_x64.exe"; Flags: deleteafterinstall
Source: "..\Prerequisites\Visual C++ Redistributable for Visual Studio 2015-2019\VC_redist.x86.exe"; DestDir: "{tmp}"; DestName: "vc2019_x86.exe"; Flags: deleteafterinstall
Source: "..\Prerequisites\Visual C++ Redistributable for Visual Studio 2015-2022\VC_redist.x64.exe"; DestDir: "{tmp}"; DestName: "vc2022_x64.exe"; Flags: deleteafterinstall

[Icons]
Name: "{group}\{#TenPM}"; Filename: "{app}\{#FileChay}"; WorkingDir: "{app}"
Name: "{group}\Thư mục cấu hình"; Filename: "{app}\configFile"
Name: "{group}\Gỡ cài đặt {#TenPM}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#TenPM}"; Filename: "{app}\{#FileChay}"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{tmp}\vc2005_x86.exe"; Parameters: "/q"; StatusMsg: "Đang cài Visual C++ 2005 (x86)..."; Flags: waituntilterminated
Filename: "{tmp}\vc2005_x64.exe"; Parameters: "/q"; StatusMsg: "Đang cài Visual C++ 2005 (x64)..."; Flags: waituntilterminated
Filename: "{tmp}\vc2008_x86.exe"; Parameters: "/q"; StatusMsg: "Đang cài Visual C++ 2008 (x86)..."; Flags: waituntilterminated
Filename: "{tmp}\vc2008_x64.exe"; Parameters: "/q"; StatusMsg: "Đang cài Visual C++ 2008 (x64)..."; Flags: waituntilterminated
Filename: "{tmp}\vc2010_x86.exe"; Parameters: "/q /norestart"; StatusMsg: "Đang cài Visual C++ 2010 (x86)..."; Flags: waituntilterminated
Filename: "{tmp}\vc2010_x64.exe"; Parameters: "/q /norestart"; StatusMsg: "Đang cài Visual C++ 2010 (x64)..."; Flags: waituntilterminated
Filename: "{tmp}\vc2012_x86.exe"; Parameters: "/install /quiet /norestart"; StatusMsg: "Đang cài Visual C++ 2012 (x86)..."; Flags: waituntilterminated
Filename: "{tmp}\vc2012_x64.exe"; Parameters: "/install /quiet /norestart"; StatusMsg: "Đang cài Visual C++ 2012 (x64)..."; Flags: waituntilterminated
Filename: "{tmp}\vc2013_x86.exe"; Parameters: "/install /quiet /norestart"; StatusMsg: "Đang cài Visual C++ 2013 (x86)..."; Flags: waituntilterminated
Filename: "{tmp}\vc2013_x64.exe"; Parameters: "/install /quiet /norestart"; StatusMsg: "Đang cài Visual C++ 2013 (x64)..."; Flags: waituntilterminated
Filename: "{tmp}\vc2019_x86.exe"; Parameters: "/install /quiet /norestart"; StatusMsg: "Đang cài Visual C++ 2015-2019 (x86)..."; Flags: waituntilterminated
Filename: "{tmp}\vc2022_x64.exe"; Parameters: "/install /quiet /norestart"; StatusMsg: "Đang cài Visual C++ 2015-2022 (x64)..."; Flags: waituntilterminated

[Code]
// .NET lưu đăng ký Windows Desktop Runtime x64 trong registry view 32-bit.
function InitializeSetup(): Boolean;
var
  Versions: TArrayOfString;
  I: Integer;
begin
  Result := False;
  if RegGetValueNames(HKLM32, 'SOFTWARE\dotnet\Setup\InstalledVersions\x64\sharedfx\Microsoft.WindowsDesktop.App', Versions) then
    for I := 0 to GetArrayLength(Versions) - 1 do
      if Pos('10.0.', Versions[I]) = 1 then
      begin
        Result := True;
        Exit;
      end;
  MsgBox('Cần cài .NET 10 Windows Desktop Runtime x64 trước khi cài CMS-AIS. Tải tại https://dotnet.microsoft.com/download/dotnet/10.0', mbError, MB_OK);
end;
#include "LockInstallDir.iss"
