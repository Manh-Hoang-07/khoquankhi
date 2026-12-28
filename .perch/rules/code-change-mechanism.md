# Cơ chế sửa / thêm code — STMAnNinh (ràng buộc)

Chi tiết đầy đủ: `STMAnNinh/CODE_CHANGE_MECHANISM.md`. Rule này là bản tóm tắt bắt buộc, áp dụng cho mọi thay đổi trong `STMAnNinh/` (WinForms .NET Framework 4.8, old-style `.csproj`) và `STMAnNinh/Web/`.

## Quy tắc bắt buộc

1. **Designer trước, code-behind sau.** Mọi giao diện (thêm/xóa/đổi vị trí, kích thước, `Text`, `TabIndex`, `Enabled`, `Visible` khởi tạo, gắn event, group/panel/split/tab, columns) làm trong Designer. Chỉ tạo control trong code khi Designer không làm được: (a) số lượng động theo dữ liệu, (b) phải tạo sau `InitializeComponent()`, (c) phụ thuộc điều kiện runtime, (d) cần dữ liệu thật trước khi gán, (e) layout động không biểu diễn bằng `Dock`/`Anchor`. Khi tạo trong code, bắt buộc comment `// Designer không làm được: <lý do>`.

2. **Giao diện sửa qua Designer, không sửa trực tiếp text file `*.Designer.cs` / `*.resx`.** Mở code-behind trong Visual Studio, kéo thả / Properties / Events / Resources, để Designer tự sinh file. Chỉ khi không mở được Designer mới được sửa text file theo ngoại lệ mục 2.3 của chuẩn đầy đủ: chỉ sửa dòng thuộc control cần đổi, giữ nguyên khung `SuspendLayout()`/`ResumeLayout()`, `Name` và khai báo `private`, không viết lại cả file hay sinh lại bằng script. Sau khi sửa, báo rõ "cần mở lại trong Visual Studio để xác nhận layout". Không khẳng định đã kiểm tra trực quan khi chưa mở được.

3. **Phân tầng.** Form không viết SQL, không tự mở kết nối DB, không gọi HTTP/đọc file nặng trên luồng UI. Luồng: `Form → Repository (Data/Repository) → Pg (Data/Pg)`. Logic nghiệp vụ vào `Core/`; không tham chiếu UI trong `Core/`/`Data/`; không `MessageBox` trong `Core/`/`Data/`. Ghi log qua `AppLog.Add(LogType, LogModule, ...)`. Lỗi người dùng qua `UserError.Text(ex)`. Không `async void` ngoài event handler. Form lớn dùng partial theo chủ đề: `<Form>.<ChủĐề>.cs`, cùng namespace, cùng class `partial`.

4. **Namespace = RootNamespace + đường dẫn thư mục.** `STM_AnNinh` (Processing), `STM_CanhBao` (AlertClient/AlertServer), `STM_Monitor` (Monitor), `STM_KhaiThac_AnNinh` (Reporting). Giữ nguyên ngoại lệ: `Pg`/`Pg.Crud` ở `Data/Pg/`, `STM.Shared.Security` ở `Core/Security/Shared/`. File = tên class. Form: `frm...`; control dùng chung: `uc...` hoặc tên mô tả trong `Controls/<Chủ đề>/`; repository: `<Entity>Repository`. Không tạo `Helper.cs`/`Utils.cs`/`Misc.cs`.

5. **Prefix control (Designer):** `lbl`, `btn`, `txt`, `cbx` (không dùng `cbo`), `dtp`, `num`, `pnl`, `grp`, `dgv`, `col`, `pic`, `chk`, `rdo`, `flp`, `splt`, `tmr`, `ts`, `mi`, `tab`. Tên đọc được ý nghĩa, không `button1`/`textBox1`.

6. **Biến/method tiếng Việt có dấu:** public PascalCase (`KetQuaCuoi`, `ChuKyGiay`, `enum KetQuaCho`), private field camelCase (`soLanThu`, `dangThu`), hằng số PascalCase (không `UPPER_SNAKE`). Động từ: `Hien...`, `Tai...`, `Luu...`, `Xoa...`, `KiemTra...`, `Bat...`/`Tat...`, `Doc...`, `Ghi...`. Event handler: `<control>_<sự kiện>` (`btnLuu_Click`, `timerDemNguoc_Tick`).

7. **File mới phải đăng ký thủ công vào `.csproj`** (old-style, không tự nhận): `<Compile Include="...">`; Designer thêm `<DependentUpon>` trỏ về code-behind. File chưa đăng ký = không được biên dịch.

8. **Đổi ít nhất có thể, một thay đổi một tầng.** Không trộn sửa giao diện + truy vấn + đổi tên trong cùng một lần. Không refactor hàng loạt, không đổi namespace `Pg`/`STM.Shared`, không đổi tên public mà chưa soát hết tham chiếu.

9. **Build là bắt buộc, đúng Platform của từng app.** Sau mỗi thay đổi: MSBuild Release, `-p:Platform` lấy từ `Build/Apps/Build-*.ps1` / `PropertyGroup Condition` trong `.csproj` — `x64` cho AvigilonPlate/FireSmoke (`STM_AnNinh`, kèm `-p:Edition=Plate|FireSmoke`) và KhaiThac (`STM_ANNINH_BaoCao`); `x86` cho AlertClient, AlertServer, Monitor. Không mặc định `x86` cho mọi app. Sửa nhiều project thì dùng `Build/build-all-apps.ps1`. Chạm `Data/` hoặc `Core/Security`: chạy `STMAnNinh/Processing/Tests/chay_test.ps1`. Bàn giao nêu rõ file đã sửa, tầng, Platform và kết quả build/test thật. Không bàn giao khi chưa build.

10. **Cấm sửa:** `packages/`, `bin/`, `obj/`, `node_modules/`, `Installer/Protected/`, `*.exe`, file cài đặt. Không đưa quyết định kiến trúc vào thay đổi nhỏ — đề xuất trước, sửa sau.

11. **Web (`STMAnNinh/Web/`):** route mới vào `routes/` (không nhét vào `app.js`); không sửa `node_modules/`; không commit `.env`; sau khi sửa chạy `node --check` và chạy thử server.
