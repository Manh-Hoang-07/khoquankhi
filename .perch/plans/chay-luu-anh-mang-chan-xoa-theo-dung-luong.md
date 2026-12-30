# Lưu và lấy ảnh qua mạng (UNC) + chặn xóa theo dung lượng

## Kết luận trước

Không cần checkbox "lưu qua mạng" và không cần code tải ảnh lên HTTP. Ghi qua mạng dùng đường dẫn UNC `\\MáyKhác\Share\DuLieuAnh` qua chính API file của Windows (SMB) — `Bitmap.Save`, `FileStream`, `Directory.CreateDirectory` đã chạy được trên UNC. "Server lưu ảnh" hiện tại (`IPMayChu` + cổng 85) chỉ phục vụ đọc, không phải nơi ghi.

Ba việc phải làm cùng nhau: (1) cho phép thêm thư mục UNC, (2) đảm bảo lấy ảnh lại được qua 2 kênh (trực tiếp qua UNC và qua HTTP cổng 85), (3) chặn chế độ xóa theo dung lượng khi có thư mục UNC, vì `DriveInfo` không đọc được UNC nên nhánh xóa không bao giờ chạy.

Giả định xuyên suốt: share mạng truy cập được bằng tài khoản đang chạy phần mềm (không lưu credential riêng trong app). Share cần quyền ghi cho tài khoản đó, tường lửa mở SMB 445. Nếu share bắt buộc tài khoản riêng thì dừng ở đây và làm riêng phase credential (WNetAddConnection2 + DPAPI) — không đưa vào kế hoạch này.

## A. Phần dùng chung — helper nhận diện và thử ghi

Trong `Core/Storage/DiskCleanup.cs`, lớp `StorageFolders`:

- `LaDuongDanMang(folder)`: `Path.GetPathRoot` của đường dẫn chuẩn hóa bắt đầu bằng `\\`.
- `CoThuMucMang(folders)`: true nếu có bất kỳ thư mục nào là UNC.
- `LaThuMucTrongShare(folder)`: UNC và nằm *bên trong* share (`\\server\share\DuLieuAnh` được, `\\server\share` bị chặn); ổ local thì phải sâu hơn `X:\`.
- `KiemTraGhiDuoc(folder)`: `Directory.CreateDirectory` rồi ghi + đọc lại + xóa một file probe (`.stm_write_test_<guid>.tmp`). Trả về lỗi rõ ràng thay vì ném ngoại lệ. Dùng chung cho `frmOption` và `frmKetNoiCSDL`.
- `Normalize` giữ nguyên: `Path.GetFullPath` đã xử lý UNC đúng (đã kiểm chứng), không sửa.

## B. Ghi qua mạng

1. **`frmOption.cs` — `StorageFolderProblem`**: bỏ điều kiện "gốc phải đúng dạng `X:\`"; dùng `LaThuMucTrongShare`. Giữ nguyên kiểm tra trùng và lồng thư mục. `FolderBrowserDialog` có thể chọn được thư mục mạng qua nút Network; nếu thử tay không ra UNC thì mới thêm ô nhập tay bằng Designer (điều này phải làm trong Visual Studio, không sửa text `*.Designer.cs`).
2. **`frmOption.cs` — `ApplyStorageFolders()`**: với mỗi thư mục mới (kể cả thư mục mặc định mới) gọi `KiemTraGhiDuoc` trước khi lưu; ghi/đọc thử thất bại thì hiện thông báo và hủy lưu, không lưu đường dẫn không tới được. Thứ tự hiện tại: `btnSave_Click` gán `CheDoXoaDuLieu` (dòng 568–573) → `ApplyStorageFolders()` (dòng 706) → `SaveAppSettingFile()` (dòng 709), nên mọi chặn sửa cấu hình phải nằm sau `ApplyStorageFolders()`.
3. **`frmKetNoiCSDL.cs` — `btnLuu_Click`**: ngoài kiểm tra không rỗng, thêm kiểm tra `LaThuMucTrongShare` cho `txtThuMucAnh`. Thử ghi thật để ở `ApplyStorageFolders` / lần chụp đầu; form này chỉ chặn sai định dạng.
4. **Lỗi ở lúc chụp — `Cameras/ucCamera.cs` (dòng 1085)**: nếu `ImageService.CreateImageFolder` trả `""` (không tạo được thư mục, kể cả UNC mất mạng) thì bỏ qua khung hình đó. Hiện code ghép `"" + "\\<tên>.jpg"` thành đường dẫn vô nghĩa. `StorageFolders.Resolve` giữ hành vi cũ: thư mục đã chọn không tới được thì rơi về thư mục mặc định + log throttled 10 phút/lần (đã có).
5. **Không sửa gì khác ở đường ghi**: `ImageService.SaveImage`, `LuuKhungHinh`, các hàm AI đọc file đều dùng đường dẫn file thuần, chạy được trên UNC nguyên trạng.

## C. Lấy dữ liệu qua mạng

Có hai kênh đọc, cả hai đều đã có sẵn, chỉ cần kiểm chứng và cấu hình đúng:

1. **Kênh trực tiếp qua UNC** (máy Processing đang chạy): `LoadPreferLocal`, `LoadThumbnail` đọc thẳng `File.ReadAllBytes` / `FileStream`, AI đọc `anhGoc` trực tiếp. Không sửa code.
2. **Kênh HTTP cổng 85** (`ReportImages.Locate` → `http://{IPMayChu}:85/...`): `RelativeToImageRoot` đã nhận dạng UNC nhờ regex `yyyy_Thang_MM` và tìm `\DuLieuAnh\`, nên không sửa. Người phục vụ là `Tools/ServeAnh.ps1`, đã chấp nhận nhiều thư mục cách nhau bởi `;` và `File.Exists` được trên UNC.
   - Chạy `ServeAnh.ps1` trên máy làm `IPMayChu`, liệt kê **tất cả** thư mục lưu, kể cả UNC: `-Folder "D:\DuLieuAnh;\\MáyẢnh\Share\DuLieuAnh"`. Máy `IPMayChu` chính là máy phục vụ, chưa chắc là máy chứa ảnh — điểm này phải ghi rõ trong hướng dẫn cài.
   - `IPMayChu` rỗng/`127.0.0.1` thì code tự lấy máy chủ CSDL làm máy chủ ảnh (đã có trong `ImageServerHost`); chỉ cần nhớ đặt `IPMayChu` trỏ đúng máy đang chạy `ServeAnh`.
   - Nút `btnTestImageServer` hiện chỉ kiểm tra máy chủ trả lời ở trang gốc. Giữ nguyên, cộng thêm bước kiểm chứng tay: mở một ảnh sự kiện thật qua `ReportImages.Load` khi `IPMayChu` trỏ máy khác.
   - `HttpClient` timeout 6 giây + cache "host chết 30 giây" đã có trong `ReportImages.Download`; `LocalFileOfWebUrl` quét `StorageFolders.All()` bằng `File.Exists` trên UNC được — không sửa.

Giới hạn đã biết: một `IPMayChu` duy nhất nên mô hình này giả định một máy phục vụ duy nhất liệt kê mọi thư mục. Nếu mỗi máy ảnh tự phục vụ và không có máy trung tâm, cần ánh xạ "thư mục → máy chủ ảnh" riêng — ngoài phạm vi, chỉ làm khi user xác nhận mô hình đó.

## D. Chặn xóa theo dung lượng khi có thư mục UNC

Quy tắc: bất kỳ thư mục nào trong `StorageFolders.All()` là UNC → cấm chế độ 2, ép dùng xóa theo ngày (chế độ 1 quét `StorageFolders.All()` chỉ liệt kê/xóa thư mục, chạy được trên UNC). Ổ map chữ cái (`Z:`) tính là local, giữ nguyên.

1. **Giao diện** — `frmOption.cs` `ShowStorageFolders()`: gọi `CapNhatCheDoXoaTheoMang()` — có UNC thì `radXoaTran.Enabled = false`, đang chọn thì chuyển sang `radXoaTheoNgay`. Gọi ở đây để nạp form, thêm và xóa thư mục đều cập nhật. `FreeSpaceText`: UNC thì hiện "Mạng" khi `Directory.Exists`, ngược lại "Không thấy thư mục" (không đo dung lượng bằng `DriveInfo`).
2. **Lúc Lưu** — sau `ApplyStorageFolders()` thành công trong `btnSave_Click`: nếu `CheDoXoaDuLieu == 2` và `CoThuMucMang(StorageFolders.All())` thì ép về 1, hiện thông báo + ghi log. Chặn này phòng radio còn trạng thái cũ.
3. **Chạy nền** — `Forms/Main/MainForm.Workers.cs` `TuDongXoaDuLieuWorker_DoWork`: chế độ 2 nhưng có UNC thì chạy nhánh theo ngày thay vì `DeleteOldestOnFullDrives`, kèm log cảnh báo. Lớp cuối cho cấu hình cũ đã lưu hoặc sửa tay trong CSDL.

## Không làm

- Không sửa `DeleteOldestOnFullDrives`/`DriveInfo` để đo dung lượng qua mạng (`SHGetDiskFreeSpaceEx`) — tính năng riêng, không thuộc "chặn".
- Không thêm credential, không thêm code tải ảnh lên HTTP, không đụng vào chế độ xóa theo ngày, `RecycleController`, `MachineHealthTracker` (chỉ soát khi kiểm chứng, không cam kết sửa).
- Không sửa `*.Designer.cs` bằng text; nếu cần thêm ô nhập tay thì làm trong Visual Studio và báo rõ "cần mở lại trong Visual Studio để xác nhận layout".

## Thứ tự thực hiện

1. Helper ở A (chỉ tầng Storage).
2. B.1–B.3 (cho phép + thử ghi), rồi B.4 (guard khung hình).
3. D.1–D.3 (chặn chế độ 2, 3 lớp).
4. C: kiểm chứng kênh đọc + hướng dẫn chạy `ServeAnh.ps1` trên máy `IPMayChu` với mọi thư mục.
5. Build + thử tay.

## Kiểm chứng

- Build: MSBuild Release, `Platform=x64`, `Edition=Plate` và `FireSmoke` trên `FaceRecognition\STM_AnNinh.csproj`. `Tests\chay_test.ps1` chỉ phủ repository trên PostgreSQL, không phủ Storage/UI nên không chạy.
- Thử tay: (a) thêm `\\MáyKhác\DuLieuAnh` → ghi được ảnh, AI đọc được ảnh, dọn theo ngày xóa được thư mục quá hạn; (b) radio "Xóa theo dung lượng" bị khóa, lưu xong mở lại vẫn vậy; cấu hình cũ chế độ 2 thì lượt dọn nền vẫn xóa theo ngày + log cảnh báo; (c) tắt share → chụp bỏ khung, log cảnh báo, không ghi vào đường dẫn vô nghĩa; (d) `ServeAnh.ps1` với thư mục UNC trả ảnh thật qua `http://{IPMayChu}:85/...`; (e) máy local không có UNC vẫn hoạt động như trước.
- Bàn giao nêu rõ file đã sửa, tầng, Platform và kết quả build thật; không bàn giao khi chưa build.