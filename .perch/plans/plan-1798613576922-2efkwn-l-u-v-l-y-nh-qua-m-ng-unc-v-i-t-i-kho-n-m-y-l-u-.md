# Lưu và lấy ảnh qua mạng (UNC) với tài khoản máy lưu + chặn xóa theo dung lượng

## Quy tắc mới (thay giả định cũ)

Nhập `\\IP_MáyLưu\Share\DuLieuAnh` thì **bắt buộc nhập tài khoản và mật khẩu của máy lưu**. Phần mềm không dùng tài khoản đang đăng nhập Windows nữa: mỗi lần ghi (và đọc/xóa) vào thư mục UNC, app tự kết nối share bằng credential đã lưu cho share đó.

- Tài khoản có thể là `user` (máy lưu hiểu theo cách hiện hành) hoặc `MÁY_LƯU\user`.
- Mật khẩu mã hóa theo đúng cơ chế đã có trong app: `STM.Shared.Security.MasterKey` (cùng cách mật khẩu CSDL trong `connections.json`), không dùng `LocalSecret` (DPAPI theo user Windows) vì phần mềm có thể chạy dưới tài khoản khác người đăng nhập.
- Credential không bao giờ hiển thị lại dạng rõ; form chỉ hiện "đã lưu" / "chưa lưu" và nút "Đổi mật khẩu".

## Vấn đề đã xác nhận

- Ghi qua mạng dùng API file thuần (`Bitmap.Save`, `Directory.CreateDirectory` trong `ImageService.CreateImageFolder` → `StorageFolders.Resolve`, `ucCamera.LuuKhungHinh`), chạy được trên UNC nhưng chỉ khi share đã kết nối bằng đúng credential.
- `StorageFolderProblem` trong `frmOption.cs` chặn thêm thư mục mạng (gốc phải `X:\`); `FolderBrowserDialog` chưa chắc cho chọn UNC.
- `IPMayChu` + cổng 85 chỉ phục vụ **đọc** qua HTTP (`ReportImages.Locate` → `Tools/ServeAnh.ps1` trên máy `IPMayChu`), không phải nơi ghi. `RelativeToImageRoot` đã nhận dạng đường dẫn UNC nhờ regex `yyyy_Thang_MM`.
- Chế độ xóa theo dung lượng (`CheDoXoaDuLieu = 2`) chết trên UNC vì `new DriveInfo(root)` ném `ArgumentException`, code bắt lỗi trả `false`, nhánh xóa không bao giờ chạy. Chế độ theo ngày (`= 1`) quét `StorageFolders.All()` chỉ liệt kê/xóa thư mục, chạy được trên UNC.
- Thứ tự lưu: `btnSave_Click` gán `CheDoXoaDuLieu` (dòng 568–573) → `ApplyStorageFolders()` (dòng 706) → `SaveAppSettingFile()` (dòng 709). Mọi chặn phải đặt sau `ApplyStorageFolders()`.
- Thư mục mặc định (`Configuration.imageFolder`) nằm ở mục `machine` trong `configFile/appsettings.json` (đọc/ghi qua `ConnectionConfigStore.ReadMachine`/`WriteMachine`), các thư mục thêm nằm trong `tbl_machine_settings` khóa `storageFolders`.

## A. Lớp nền — helper UNC và quản lý credential

Trong `Core/Storage/DiskCleanup.cs` (lớp `StorageFolders`):

- `LaDuongDanMang(folder)`: `Path.GetPathRoot` của đường dẫn chuẩn hóa bắt đầu bằng `\\`.
- `CoThuMucMang(folders)`: true nếu có bất kỳ thư mục nào là UNC.
- `LaThuMucTrongShare(folder)`: UNC và nằm *bên trong* share (`\\server\share\DuLieuAnh` được, `\\server\share` bị chặn); ổ local thì phải sâu hơn `X:\`.
- `ChiaUNC(folder, out may, out share)`: tách `\\192.168.1.20\DuLieuAnh` → `may = 192.168.1.20`, `share = DuLieuAnh`.
- `KiemTraGhiDuoc(folder)`: `Directory.CreateDirectory` rồi ghi + đọc lại + xóa file probe (`.stm_write_test_<guid>.tmp`). Trả lỗi rõ ràng thay vì ném ngoại lệ.

Lớp mới `Core/Storage/UncCredentials.cs`:

- `struct TaiKhoanMang { string May; string TaiKhoan; string MatKhau; }`
- `TuMay(folder)` / `MayCua(folder)`: lấy phần `\\server` để tra credential.
- `KetNoi(folder, string may, string taiKhoan, string matKhau)` → `WNetAddConnection2` (`NETRESOURCE`, `RESOURCE_GLOBALNET`, `CONNECT_TEMPORARY | CONNECT_INTERACTIVE` tắt, `CONNECT_REDIRECT` không cần; chỉ `CONNECT_TEMPORARY`). Trả lỗi Win32 rõ ràng (1219 = đã có kết nối khác bằng tài khoản khác → phải ngắt trước, báo người dùng đổi tài khoản đang mở share).
- `NgatKetNoi(may)` → `WNetCancelConnection2(..., true)`. Gọi trước khi đổi credential của một máy.
- `DamBaoKetNoi(folder)`: tra credential đã lưu theo máy; nếu chưa có thì thử `Directory.Exists` (dùng phiên hiện tại), chỉ kết nối bằng credential khi cần.
- `GhiVaoFileProbe` dùng chung cho `KiemTraGhiDuoc`.

## B. Lưu credential — một cặp cho mỗi máy (share root)

Chọn theo **máy** (`\\IP` hoặc `\\TEN_MAY`), không theo từng thư mục, vì một máy thường chỉ có một tài khoản duy nhất và một lần kết nối phục vụ mọi thư mục trên máy đó.

1. **Thư mục mặc định** (`frmKetNoiCSDL.cs`): khi `txtThuMucAnh` là UNC, Designer thêm (trong Visual Studio, không sửa text `*.Designer.cs`): `txtTaiKhoanAnh` (TextBox), `txtMatKhauAnh` (TextBox, `UseSystemPasswordChar`), `chkLuuMatKhauAnh` (mặc định tick) và nút "Kiểm tra" (`btnTestThuMucAnh`). `BuildConfig()` gán vào `ConnectionConfig` (mục mới `ShareCredential` bên dưới); khi lưu, mật khẩu mã hóa qua `ConnectionConfig.Protect` và ghi vào mục `machine` trong `appsettings.json` (qua `WriteMachine`, cùng chỗ `imageFolder`).
2. **Thư mục thêm** (`frmOption.cs`): khi `btnAddStorageFolder_Click` chọn được thư mục UNC, Designer thêm hộp nhỏ nhập tài khoản/mật khẩu trước khi thêm (hoặc `InputBox` tạm thời nếu không muốn Designer); credential ghi vào `MachineSettings` khóa mới `shareCredentials` (JSON: `[{"may":"192.168.1.20","user":"user","passwordProtected":"..."}]`) qua cùng cơ chế `I(...)`/`S(...)` trong `MachineSettings.cs` như `storageFolders`.
3. **Model**: `ConnectionConfig` thêm `ShareCredential` (dành cho thư mục mặc định): `May`, `User`, `PasswordProtected` + `Password` qua `Protect`/`Unprotect` (cùng pattern `PassES`). `MachineSettings` thêm `shareCredentials` (chuỗi JSON, mật khẩu đã mã hóa trước khi ghi vào `tbl_machine_settings`).
4. **Không sửa `*.Designer.cs` bằng text**. Mọi control mới làm trong Visual Studio; sau khi sửa Designer, báo rõ "cần mở lại trong Visual Studio để xác nhận layout".

## C. Ghi qua mạng

1. **`frmOption.cs` — `StorageFolderProblem`**: bỏ điều kiện "gốc phải đúng dạng `X:\`"; dùng `LaThuMucTrongShare`. Giữ nguyên kiểm tra trùng và lồng thư mục. Nếu `FolderBrowserDialog` không ra UNC thì mới thêm ô nhập tay bằng Designer.
2. **`frmOption.cs` — `ApplyStorageFolders()`**: với mỗi thư mục UNC mới, gọi `DamBaoKetNoi` rồi `KiemTraGhiDuoc`; thất bại thì hiện thông báo và hủy lưu, không lưu đường dẫn không tới được. Thư mục mặc định UNC được thử ghi tại `frmKetNoiCSDL` nút "Kiểm tra" (chưa cần sửa `WriteMachine`).
3. **`frmKetNoiCSDL.cs` — `btnLuu_Click`**: ngoài kiểm tra không rỗng, thêm `LaThuMucTrongShare` cho `txtThuMucAnh` và bắt buộc có tài khoản + mật khẩu khi là UNC. `btnTestThuMucAnh` chạy `KetNoi` + `KiemTraGhiDuoc` ở luồng nền (pattern `RunTestAsync` đã có).
4. **Lỗi ở lúc chụp — `Cameras/ucCamera.cs` (dòng 1085)**: nếu `ImageService.CreateImageFolder` trả `""` thì bỏ qua khung hình đó. Hiện code ghép `"" + "\\<tên>.jpg"` thành đường dẫn vô nghĩa. `StorageFolders.Resolve` giữ hành vi cũ: thư mục đã chọn không tới được thì rơi về mặc định + log throttled 10 phút/lần.
5. **Không sửa gì khác ở đường ghi**: `ImageService.SaveImage`, `LuuKhungHinh`, các hàm AI đọc file đều dùng đường dẫn file thuần, chạy được trên UNC nguyên trạng.

## D. Lấy dữ liệu qua mạng

Có hai kênh đọc, cả hai đã có sẵn, chỉ cần kiểm chứng và cấu hình đúng:

1. **Kênh trực tiếp qua UNC** (máy Processing đang chạy): `LoadPreferLocal`, `LoadThumbnail` đọc thẳng `File.ReadAllBytes` / `FileStream`, AI đọc `anhGoc` trực tiếp. Không sửa code; chỉ cần `DamBaoKetNoi` đã chạy (theo B.2) trước khi đọc/xóa, vì `WNetAddConnection2` là kết nối tạm của tiến trình — tiến trình mới phải kết nối lại.
2. **Kênh HTTP cổng 85** (`ReportImages.Locate` → `http://{IPMayChu}:85/...`): `RelativeToImageRoot` đã nhận dạng UNC nhờ regex `yyyy_Thang_MM`. Người phục vụ là `Tools/ServeAnh.ps1`, đã chấp nhận nhiều thư mục cách nhau bởi `;` và `File.Exists` được trên UNC.
   - Chạy `ServeAnh.ps1` trên máy làm `IPMayChu`, liệt kê **tất cả** thư mục lưu, kể cả UNC: `-Folder "D:\DuLieuAnh;\\MáyẢnh\Share\DuLieuAnh"`. Máy `IPMayChu` chính là máy phục vụ, chưa chắc là máy chứa ảnh — điểm này phải ghi rõ trong hướng dẫn cài.
   - `IPMayChu` rỗng/`127.0.0.1` thì code tự lấy máy chủ CSDL làm máy chủ ảnh (đã có trong `ImageServerHost`); chỉ cần nhớ đặt `IPMayChu` trỏ đúng máy đang chạy `ServeAnh`.
   - Nút `btnTestImageServer` hiện chỉ kiểm tra máy chủ trả lời ở trang gốc. Giữ nguyên, cộng thêm bước kiểm chứng tay: mở một ảnh sự kiện thật qua `ReportImages.Load` khi `IPMayChu` trỏ máy khác.
   - `HttpClient` timeout 6 giây + cache "host chết 30 giây" đã có trong `ReportImages.Download`; `LocalFileOfWebUrl` quét `StorageFolders.All()` bằng `File.Exists` trên UNC được — không sửa.

Giới hạn đã biết: một `IPMayChu` duy nhất nên mô hình này giả định một máy phục vụ duy nhất liệt kê mọi thư mục. Nếu mỗi máy ảnh tự phục vụ và không có máy trung tâm, cần ánh xạ "thư mục → máy chủ ảnh" riêng — ngoài phạm vi, chỉ làm khi user xác nhận mô hình đó.

## E. Chặn xóa theo dung lượng khi có thư mục UNC

Quy tắc: bất kỳ thư mục nào trong `StorageFolders.All()` là UNC → cấm chế độ 2, ép dùng xóa theo ngày (chế độ 1 quét `StorageFolders.All()` chỉ liệt kê/xóa thư mục, chạy được trên UNC). Ổ map chữ cái (`Z:`) tính là local, giữ nguyên.

1. **Giao diện** — `frmOption.cs` `ShowStorageFolders()`: gọi `CapNhatCheDoXoaTheoMang()` — có UNC thì `radXoaTran.Enabled = false`, đang chọn thì chuyển sang `radXoaTheoNgay`. Gọi ở đây để nạp form, thêm và xóa thư mục đều cập nhật. `FreeSpaceText`: UNC thì hiện "Mạng" khi `Directory.Exists`, ngược lại "Không thấy thư mục" (không đo dung lượng bằng `DriveInfo`).
2. **Lúc Lưu** — sau `ApplyStorageFolders()` thành công trong `btnSave_Click`: nếu `CheDoXoaDuLieu == 2` và `CoThuMucMang(StorageFolders.All())` thì ép về 1, hiện thông báo + ghi log.
3. **Chạy nền** — `Forms/Main/MainForm.Workers.cs` `TuDongXoaDuLieuWorker_DoWork`: chế độ 2 nhưng có UNC thì chạy nhánh theo ngày thay vì `DeleteOldestOnFullDrives`, kèm log cảnh báo. Lớp cuối cho cấu hình cũ đã lưu hoặc sửa tay trong CSDL.

## Không làm

- Không sửa `DeleteOldestOnFullDrives`/`DriveInfo` để đo dung lượng qua mạng (`SHGetDiskFreeSpaceEx`) — tính năng riêng, không thuộc "chặn".
- Không thêm checkbox "lưu qua mạng", không thêm code tải ảnh lên HTTP, không đụng vào chế độ xóa theo ngày, `RecycleController`, `MachineHealthTracker`.
- Không sửa `*.Designer.cs` bằng text; mọi control mới làm trong Visual Studio.
- Không lưu mật khẩu dạng rõ trong `tbl_machine_settings` hay `appsettings.json`; không log mật khẩu.

## Thứ tự thực hiện

1. Helper ở A + lớp `UncCredentials` (tầng Core/Storage).
2. Model credential (B.3) và lưu/đọc (B.1–B.2) — cần Designer.
3. C.1–C.3 (cho phép + thử ghi), rồi C.4 (guard khung hình).
4. E.1–E.3 (chặn chế độ 2, 3 lớp).
5. D: kiểm chứng kênh đọc + hướng dẫn chạy `ServeAnh.ps1` trên máy `IPMayChu` với mọi thư mục.
6. Build + thử tay.

## Kiểm chứng

- Build: MSBuild Release, `Platform=x64`, `Edition=Plate` và `FireSmoke` trên `FaceRecognition\STM_AnNinh.csproj`. `Tests\chay_test.ps1` chỉ phủ repository trên PostgreSQL, không phủ Storage/UI nên không chạy.
- Thử tay: (a) thêm `\\IP_MáyLưu\Share\DuLieuAnh` kèm tk/mk đúng → ghi được ảnh, AI đọc được ảnh, dọn theo ngày xóa được thư mục quá hạn; tk/mk sai → nút Kiểm tra báo lỗi, lưu bị chặn; (b) radio "Xóa theo dung lượng" bị khóa, lưu xong mở lại vẫn vậy; cấu hình cũ chế độ 2 thì lượt dọn nền vẫn xóa theo ngày + log cảnh báo; (c) tắt share → chụp bỏ khung, log cảnh báo, không ghi vào đường dẫn vô nghĩa; (d) `ServeAnh.ps1` với thư mục UNC trả ảnh thật qua `http://{IPMayChu}:85/...`; (e) máy local không có UNC vẫn hoạt động như trước; (f) đổi mật khẩu → ghi lại được, file cấu hình không chứa mật khẩu dạng rõ.
- Bàn giao nêu rõ file đã sửa, tầng, Platform và kết quả build thật; không bàn giao khi chưa build.