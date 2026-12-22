; Gói cập nhật nhỏ: chỉ chép đè file chạy đã bảo vệ (kèm .exe.config, bản ngôn ngữ) lên bản đã cài.
; Dùng chung cho mọi phần mềm, được gọi từ build-updates.ps1. Không tạo mục gỡ cài đặt riêng.
; Cần truyền: AppGuid, AppName, AppVersion, ExeName, Stage, OutDir, OutName, Isl.

; hai giá trị dưới chỉ đổi khi chạy thử (không đụng HKLM, không cần quyền quản trị)
#ifndef RegRoot
  #define RegRoot "HKLM64"
#endif
#ifndef Privileges
  #define Privileges "admin"
#endif
#define BaseName Copy(ExeName, 1, Len(ExeName) - 4)

[Setup]
AppId={{{#AppGuid}}
AppName={#AppName} (cập nhật)
AppVersion={#AppVersion}
AppPublisher=Silver Sea Software
VersionInfoVersion={#AppVersion}
DefaultDirName={code:InstalledDir}
UsePreviousAppDir=no
DisableDirPage=yes
DisableProgramGroupPage=yes
DisableReadyPage=no
Uninstallable=no
CloseApplications=no
PrivilegesRequired={#Privileges}
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir={#OutDir}
OutputBaseFilename={#OutName}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "vi"; MessagesFile: "{#Isl}"

[Files]
Source: "{#Stage}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Run]
Filename: "{app}\{#ExeName}"; WorkingDir: "{app}"; Description: "Mở lại phần mềm"; Flags: postinstall shellexec runascurrentuser nowait skipifsilent

[Code]
function UninstallKey: String;
begin
  Result := 'SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\{' + '{#AppGuid}' + '}_is1';
end;

// Thư mục mà bộ cài đầy đủ đã cài vào; rỗng = máy chưa cài phần mềm này.
function InstalledDir(Param: String): String;
begin
  if not RegQueryStringValue({#RegRoot}, UninstallKey, 'Inno Setup: App Path', Result) then
    Result := '';
end;

function InitializeSetup(): Boolean;
var
  Dir, OldVersion: String;
  OldPacked, NewPacked: Int64;
  Found: TFindRec;
begin
  Result := False;
  Dir := InstalledDir('');
  if (Dir = '') or not FileExists(AddBackslash(Dir) + '{#ExeName}') then
  begin
    SuppressibleMsgBox('Máy này chưa cài "{#AppName}". Hãy chạy bộ cài đầy đủ.', mbError, MB_OK, IDOK);
    exit;
  end;
  // bản cài cũ còn DLL SilverSea rời: chúng sẽ được nạp thay cho bản đã nhúng trong file chạy mới
  if FindFirst(AddBackslash(Dir) + 'SilverSea*.dll', Found) then
  begin
    FindClose(Found);
    SuppressibleMsgBox('Bản đang cài quá cũ, không cập nhật bằng gói này được. Hãy chạy bộ cài đầy đủ.', mbError, MB_OK, IDOK);
    exit;
  end;
  if GetVersionNumbersString(AddBackslash(Dir) + '{#ExeName}', OldVersion)
    and StrToVersion(OldVersion, OldPacked) and StrToVersion('{#AppVersion}', NewPacked)
    and (ComparePackedVersion(OldPacked, NewPacked) > 0) then
    if SuppressibleMsgBox('Máy đang có phiên bản ' + OldVersion + ', mới hơn gói này ({#AppVersion}). Vẫn chép đè?',
      mbConfirmation, MB_YESNO or MB_DEFBUTTON2, IDNO) <> IDYES then
      exit;
  Result := True;
end;

// Mã tiến trình đang chạy đúng file của bản cài này (bản Biển số và Khói cháy trùng tên CMS-AIS.exe).
function RunningIds(ExePath: String): TArrayOfInteger;
var
  Locator, Service, List, Item: Variant;
  I, N: Integer;
begin
  SetArrayLength(Result, 0);
  try
    Locator := CreateOleObject('WbemScripting.SWbemLocator');
    Service := Locator.ConnectServer('.', 'root\CIMV2');
    List := Service.ExecQuery('SELECT ProcessId, ExecutablePath FROM Win32_Process WHERE Name = "{#ExeName}"');
    for I := 0 to List.Count - 1 do
    begin
      Item := List.ItemIndex(I);
      if VarIsNull(Item.ExecutablePath) then continue;
      if CompareText(Item.ExecutablePath, ExePath) <> 0 then continue;
      N := GetArrayLength(Result);
      SetArrayLength(Result, N + 1);
      Result[N] := Item.ProcessId;
    end;
  except
    Log('Không đọc được danh sách tiến trình: ' + GetExceptionMessage);
  end;
end;

procedure KillAll(Ids: TArrayOfInteger; Force: String);
var
  I, Code: Integer;
begin
  for I := 0 to GetArrayLength(Ids) - 1 do
    Exec(ExpandConstant('{sys}\taskkill.exe'), Force + '/PID ' + IntToStr(Ids[I]), '', SW_HIDE, ewWaitUntilTerminated, Code);
end;

// Đóng nhẹ trước, chờ 10 giây, còn chạy thì buộc đóng.
function CloseApp(ExePath: String): Boolean;
var
  I: Integer;
begin
  Result := True;
  if GetArrayLength(RunningIds(ExePath)) = 0 then exit;
  if SuppressibleMsgBox('"{#AppName}" đang chạy. Đóng phần mềm để cập nhật?', mbConfirmation, MB_YESNO, IDYES) <> IDYES then
  begin
    Result := False;
    exit;
  end;
  KillAll(RunningIds(ExePath), '');
  for I := 1 to 20 do
  begin
    if GetArrayLength(RunningIds(ExePath)) = 0 then exit;
    Sleep(500);
  end;
  KillAll(RunningIds(ExePath), '/F ');
  Sleep(1000);
  Result := GetArrayLength(RunningIds(ExePath)) = 0;
end;

// Sao lưu file sắp bị thay vào <thư mục cài>\backup\<thời điểm>, chép ngược lại là quay về bản cũ.
function BackupFile(Dir, BackupDir, Name: String): Boolean;
begin
  Result := True;
  if not FileExists(Dir + Name) then exit;
  ForceDirectories(ExtractFilePath(BackupDir + Name));
  Result := FileCopy(Dir + Name, BackupDir + Name, False);
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  Dir, BackupDir: String;
begin
  Result := '';
  Dir := AddBackslash(ExpandConstant('{app}'));
  if not CloseApp(Dir + '{#ExeName}') then
  begin
    Result := 'Phần mềm vẫn đang chạy. Hãy thoát phần mềm rồi chạy lại gói cập nhật.';
    exit;
  end;
  BackupDir := Dir + 'backup\' + GetDateTimeString('yyyymmdd_hhnnss', #0, #0) + '\';
  if not (BackupFile(Dir, BackupDir, '{#ExeName}')
    and BackupFile(Dir, BackupDir, '{#ExeName}.config')
    and BackupFile(Dir, BackupDir, 'en-US\{#BaseName}.resources.dll')
    and BackupFile(Dir, BackupDir, 'vi\{#BaseName}.resources.dll')
    and BackupFile(Dir, BackupDir, 'vi-VN\{#BaseName}.resources.dll')) then
    Result := 'Không sao lưu được bản đang dùng vào ' + BackupDir + '. Chưa thay đổi gì.';
end;

// Danh sách "Chương trình và tính năng" hiện đúng phiên bản sau khi cập nhật.
procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
    RegWriteStringValue({#RegRoot}, UninstallKey, 'DisplayVersion', '{#AppVersion}');
end;
