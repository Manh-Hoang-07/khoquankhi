[Setup]
; luôn hiện trang chọn thư mục, kể cả khi cài đè: thư mục mang tên phần mềm được ghép vào ở NextButtonClick
DisableDirPage=no

[Files]
; master.key mẫu (<app>\Installer\key\master.key): chép vào <thư mục cài>\key. Máy đã có key thì không đè (để đổi tay được), gỡ cài không xóa.
Source: "key\master.key"; DestDir: "{app}\key"; Flags: onlyifdoesntexist uninsneveruninstall

[Code]
// Dùng chung cho các bộ cài: khóa thư mục cài.
// Phần mềm chạy bằng quyền quản trị, nên nếu user thường ghi được vào thư mục cài thì họ thay được exe/dll
// và chiếm quyền quản trị ở lần mở phần mềm tiếp theo. Sau khi cài:
//   Administrators, SYSTEM: toàn quyền (phần mềm vẫn ghi cấu hình, log vào thư mục của nó)
//   Users: chỉ đọc và chạy
// Cần định nghĩa trước: FileChay. Include ở cuối file .iss.
//
// Trả lại quyền cũ cho một máy (chạy bằng quyền quản trị):
//   icacls "<thư mục cài>" /grant *S-1-5-32-545:(OI)(CI)M

function IsSameDir(A, B: String): Boolean;
begin
  Result := CompareText(RemoveBackslashUnlessRoot(A), RemoveBackslashUnlessRoot(B)) = 0;
end;

// Người dùng chọn đâu cũng được: phần mềm luôn nằm trong một thư mục mang tên nó ở dưới chỗ đã chọn.
function NextButtonClick(CurPageID: Integer): Boolean;
var
  Dir, Name: String;
begin
  Result := True;
  if CurPageID <> wpSelectDir then exit;
  Name := ExtractFileName(ExpandConstant('{#SetupSetting("DefaultDirName")}'));
  Dir := RemoveBackslashUnlessRoot(WizardDirValue);
  if CompareText(ExtractFileName(Dir), Name) <> 0 then
    Dir := AddBackslash(Dir) + Name;
  WizardForm.DirEdit.Text := Dir;
end;

// Chốt chặn cuối trước khi khóa quyền: không để ổ đĩa hay thư mục hệ thống thành thư mục cài.
function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  Dir: String;
begin
  Result := '';
  Dir := RemoveBackslashUnlessRoot(ExpandConstant('{app}'));
  if (Length(Dir) <= 3) or IsSameDir(Dir, ExpandConstant('{win}')) or IsSameDir(Dir, ExpandConstant('{sys}'))
    or IsSameDir(Dir, ExpandConstant('{commonpf32}')) or (IsWin64 and IsSameDir(Dir, ExpandConstant('{commonpf64}')))
    or IsSameDir(Dir, ExpandConstant('{commonappdata}')) or IsSameDir(Dir, GetEnv('USERPROFILE')) then
  begin
    Result := 'Không cài vào "' + Dir + '". Hãy chọn một thư mục riêng cho phần mềm, ví dụ "D:\CMS-AIS".';
    exit;
  end;

end;

function RunIcacls(Params: String): Boolean;
var
  Code: Integer;
begin
  Result := Exec(ExpandConstant('{sys}\icacls.exe'), Params, '', SW_HIDE, ewWaitUntilTerminated, Code) and (Code = 0);
  Log('icacls ' + Params + ' -> ' + IntToStr(Code));
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  Dir: String;
  Ok: Boolean;
begin
  if CurStep <> ssPostInstall then exit;
  WizardForm.StatusLabel.Caption := 'Đang thiết lập quyền thư mục cài...';
  Dir := '"' + RemoveBackslashUnlessRoot(ExpandConstant('{app}')) + '"';
  // chủ sở hữu trước: file do user thường tạo từ trước thì họ là chủ và tự cấp lại quyền cho mình được
  Ok := RunIcacls(Dir + ' /setowner *S-1-5-32-544 /T /C /L /Q');
  // bỏ hết quyền cũ (kể cả users-modify của bản cài trước), rồi đặt đúng các quyền cần
  Ok := RunIcacls(Dir + ' /reset /Q') and Ok;
  Ok := RunIcacls(Dir + ' /inheritance:r /grant:r *S-1-5-32-544:(OI)(CI)F *S-1-5-18:(OI)(CI)F *S-1-5-32-545:(OI)(CI)RX *S-1-15-2-1:(OI)(CI)RX *S-1-15-2-2:(OI)(CI)RX /Q') and Ok;
  // file và thư mục con thừa hưởng từ thư mục cài
  Ok := RunIcacls('"' + AddBackslash(ExpandConstant('{app}')) + '*" /reset /T /C /L /Q') and Ok;
  // thư mục key: chỉ quản trị viên và SYSTEM đọc được
  Ok := RunIcacls('"' + AddBackslash(ExpandConstant('{app}')) + 'key" /inheritance:r /grant:r *S-1-5-32-544:(OI)(CI)F *S-1-5-18:(OI)(CI)F /Q') and Ok;
  if not Ok then
    SuppressibleMsgBox('Đã cài xong nhưng không khóa được quyền của thư mục cài (ổ đĩa có thể không phải NTFS). ' +
      'User thường có thể vẫn sửa được file của phần mềm.', mbInformation, MB_OK, IDOK);
end;
