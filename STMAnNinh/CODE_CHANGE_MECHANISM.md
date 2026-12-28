# Cơ chế sửa / thêm code — STMAnNinh

> Áp dụng cho mọi thay đổi code trong `STMAnNinh/` (WinForms .NET Framework 4.8) và phần `STMAnNinh/Web/` (Node/Express).
> Trạng thái hiện tại của repo: chưa có `.editorconfig`, `PERCH.md` hay `AGENTS.md` nào. Tài liệu này là chuẩn duy nhất, thay cho các quy ước ngầm.
> Bằng chứng nền: 5 project WinForms old-style `.csproj` (`<Project ToolsVersion="12.0">`, không phải SDK-style), 979 file `.cs` trong đó 264 file `*.Designer.cs` và 264 cặp file code-behind, mọi project dùng `TargetFrameworkVersion v4.8`. Dựng bằng MSBuild qua `Build/build-all-apps.ps1` và `Build/build-updates.ps1`.

---

## 0. Nguyên tắc nền

1. **Designer trước, code-behind sau, logic ra khỏi form.** Không bao giờ nhét logic vào Designer, và không bao giờ tạo bằng code thứ Designer làm được.
2. **Đổi ít nhất có thể.** Một thay đổi chạm đúng tầng nó thuộc. Sửa nhãn nút không được kéo theo đổi truy vấn, đổi tên biến không được refactor cả form.
3. **Namespace = đường dẫn thư mục.** Tên class khớp tên file. Không tạo file "nhà chung" (`Helper.cs`, `Utils.cs`, `Misc.cs`).
4. **Không sửa thư viện, không sửa mã sinh tự động ngoài luồng Designer.** Không sửa `packages/`, `bin/`, `obj/`, `node_modules/`, `Installer/Protected/`, `*.exe` cài đặt. Giao diện **bắt buộc** sửa trong Designer (kéo thả, Properties, Events, Resources) và để Visual Studio tự sinh `*.Designer.cs` / `*.resx`. Không viết tay, dán tay, sinh lại bằng script hay thay thế file `*.Designer.cs` — chỉ trong trường hợp ngoại lệ đã ghi ở mục 2.3, và vẫn giữ nguyên khung Designer sinh, sau đó phải mở lại trong Visual Studio để xác nhận. Đây là hai việc khác nhau: sửa *qua Designer* là bắt buộc; sửa *trực tiếp text file `*.Designer.cs`* mới là việc bị hạn chế.
5. **Mọi thay đổi phải build được.** Không bàn giao "xong, tự build thử nhé".

---

## 1. Phân tầng — mỗi loại thay đổi thuộc đúng một tầng

| Tầng | Thư mục | Chứa gì | Không chứa |
|---|---|---|---|
| Giao diện (Designer) | `Forms/**`, `Controls/**` — file `*.Designer.cs` + `*.resx` | Control, vị trí, kích thước, text mặc định, `InitializeComponent()` | Mọi logic, truy vấn, tính toán, gọi API |
| Code-behind | File `frmXxx.cs` cùng tên với Designer, `MainForm.xxx.cs` (partial) | Event handler, đọc/ghi control, điều phối UI, validation hiển thị | Truy vấn DB trực tiếp, truy cập file/HTTP nặng, logic nghiệp vụ tái dùng |
| Nghiệp vụ / hạ tầng | `Core/**` | Service, quản lý trạng thái, logging, cấu hình, startup | Tham chiếu control WinForms (`Button`, `Label`...) |
| Dữ liệu | `Data/Pg/**`, `Data/Repository/**`, `Models/Domain/**` | Truy vấn Postgres, mapping, model | Tham chiếu UI, `MessageBox`, `Form` |
| Tích hợp | `Integration/**` (MQTT, HTTP...) | Kết nối ngoài | UI, truy vấn DB trực tiếp |
| Camera / AI | `Cameras/**` | Xử lý luồng, nhận dạng | UI trực tiếp (đẩy sự kiện qua hàng đợi) |

Quy tắc xuyên tầng:

- Form **không** được tự mở kết nối DB, không được tự viết SQL. Luồng bắt buộc: `Form → Repository → Pg (Db)`. Mẫu sẵn có: `STM_CanhBao.Data.Repository` (10 file), `Data/Pg/Crud/EntityRepository.cs`.
- Ghi log qua `AppLog.Add(...)` với `LogType` / `LogModule` theo chuẩn sẵn có, không dùng `Console.WriteLine` hay `Debug.WriteLine` cho chuyện vận hành.
- Không gọi DB, HTTP, đọc file ảnh/video trên luồng giao diện. Work nặng làm trước, chỉ gán control trong `Invoke`/`BeginInvoke`. Mẫu sẵn có: `MainForm.HangDoiGiaoDien.cs` (`QueueRealtimeUi`, `ChayTrenGiaoDien` đo thời gian Invoke ≥ 50 ms thì cảnh báo).
- Lỗi người dùng đọc được phải qua `UserError.Text(ex)` (mẫu: `frmChoKetNoiCSDL.cs`), không phơi stack trace lên UI.
- Không `async void` trừ event handler. `async` method trả `Task`. Hủy bằng `CancellationToken` khi có vòng lặp nền.
- Tên biến/property theo chuẩn của repo (xem mục 3): tiếng Việt có dấu, PascalCase cho public, camelCase cho private field.

---

## 2. Designer — làm trong Designer, không thể mới làm trong code

Đây là quy tắc cứng nhất của cơ chế. Thứ tự bắt buộc:

### 2.1 Bắt buộc làm trong Designer (kéo thả / Properties)

- Thêm, xóa, đổi vị trí/kích thước control.
- Đổi `Text`, `Name`, `TabIndex`, `Enabled`, `Visible` (giá trị khởi tạo), `Dock`, `Anchor`.
- Gắn/bỏ event handler qua Properties → Events (Designer tự sinh stub `btnX_Click`).
- GroupBox, Panel, SplitContainer, TabPage, DataGridView columns, MenuStrip, ToolStrip, ComboBox items tĩnh, `AutoScaleMode`, `ClientSize`, `MinimumSize`.
- Thêm resource (icon, hình) vào `*.resx` qua cửa sổ Resources.

### 2.2 Chỉ được làm trong code khi Designer không làm được

Chỉ trong các trường hợp sau, và **bắt buộc ghi comment `// Designer không làm được: <lý do>`** ngay trên đoạn code:

1. Control được tạo động theo dữ liệu (số lượng không biết trước, ví dụ grid camera, danh sách thiết bị).
2. Control phải được tạo/bỏ sau khi `InitializeComponent()` chạy (phải đăng ký sau khi form đã dựng xong).
3. Tạo control sau khi kiểm tra điều kiện runtime (phiên bản, quyền, cấu hình máy).
4. Thiết lập cần đọc dữ liệu thật trước khi gán (ví dụ: điền ComboBox từ DB).
5. Tính toán layout động không biểu diễn được bằng `Dock`/`Anchor` (ví dụ: sắp xếp theo tỷ lệ màn hình).

**Cấm tuyệt đối:** tạo `new Button()` / `new Label()` trong code chỉ vì lười mở Designer; đặt `Text`, `Location`, `Size` trong code-behind thay vì Designer; thêm control rồi `Controls.Add()` mà không có lý do thuộc 5 mục trên.

### 2.3 Sửa Designer trong thực tế

Phân biệt rõ hai việc:

- **Sửa *qua Designer* — bắt buộc, là con đường chính.** Mở file code-behind `frmXxx.cs` trong Visual Studio, kéo thả control, sửa Properties, gắn event qua Events, thêm resource qua cửa sổ Resources, rồi `Save`. Visual Studio tự sinh lại `*.Designer.cs` và `*.resx`. Không bao giờ mở `*.Designer.cs` để sửa tay thay vì mở Designer.
- **Sửa *trực tiếp text file* `*.Designer.cs` — chỉ là ngoại lệ, không phải con đường chính.** Chỉ dùng khi không có Designer để thao tác (agent, công cụ không mở được Visual Studio) và không thể tránh khỏi. Khi đó vẫn phải sửa đúng kiểu Designer sinh, không được "viết lại theo ý mình": chỉ sửa đúng dòng thuộc control cần đổi; giữ nguyên thứ tự `SuspendLayout()` / `ResumeLayout()`, giữ nguyên cặp `this.<control>.Name = "<name>"` và khai báo `private <Type> <name>;` ở cuối file; không đổi kiểu control hay thêm/xóa control khi chưa kiểm chứng được trong Designer. Sau khi sửa, báo rõ "đã sửa Designer bằng tay, cần mở lại trong Visual Studio để xác nhận layout" — không khẳng định đã kiểm tra trực quan khi chưa mở được.
- **Không tạo file `*.designer.cs` (viết thường) lẫn `*.Designer.cs` (viết hoa) thành hai file khác nhau cho cùng một form.** Kiểm tra `DependentUpon` trong `.csproj` khớp đúng một file Designer.

### 2.4 Sửa file code-behind

- Chỉ sửa file `frmXxx.cs` (hoặc `MainForm.xxx.cs` cho partial lớn), không sửa `frmXxx.Designer.cs` để thêm logic.
- Event handler giữ đúng tên `<control>_<sự kiện>`: `btnLuu_Click`, `timerDemNguoc_Tick`, `frmX_Load`, `frmX_FormClosing`.
- Thêm method mới vào code-behind chỉ khi nó thuần UI (đọc/ghi control, cập nhật trạng thái nút). Logic nghiệp vụ phải vào `Core/` hoặc `Data/`.
- Form lớn dùng pattern partial theo chủ đề (đã có ở `MainForm`): `MainForm.cs`, `MainForm.HangDoiGiaoDien.cs`, `MainForm.HienThiCanhBao.cs`, `MainForm.LuoiCamera.cs`, `MainForm.Menu.cs`, `MainForm.Reports.cs`, `MainForm.StartStop.cs`, `MainForm.Workers.cs`. File mới theo chủ đề phải đặt tên `<Form>.<ChủĐề>.cs`, cùng namespace, cùng class `partial`, không tạo class mới.

---

## 3. Quy tắc đặt tên (naming) — bám đúng hiện trạng repo

### 3.1 Namespace

`namespace <RootNamespace>.<Đường dẫn thư mục từ gốc project>`

- `RootNamespace` lấy từ `.csproj` của project: `STM_AnNinh` (Processing), `STM_CanhBao` (AlertClient/AlertServer), `STM_Monitor` (Monitor), `STM_KhaiThac_AnNinh` (Reporting).
- Ví dụ: `Processing/FaceRecognition/Forms/Setup/General/frmChoKetNoiCSDL.cs` → `namespace STM_AnNinh.Forms.Setup.General`.
- `Data/Pg/**` dùng namespace `Pg` / `Pg.Crud` (hiện trạng, giữ nguyên, không đổi thành `STM_AnNinh.Data.Pg` vì sẽ vỡ hàng trăm `using`).
- `Core/Security/Shared/**` dùng `STM.Shared.Security` (dùng chung giữa các project, giữ nguyên).
- File mới **không** được dùng namespace khác với đường dẫn thư mục của nó.

### 3.2 File và class

- File `.cs` = tên class, viết hoa chữ cái đầu, mở rộng `.cs`.
- Form: prefix `frm` + tên mô tả bằng tiếng Việt không dấu hoặc tiếng Anh theo chủ đề: `frmKetNoiCSDL`, `frmChoKetNoiCSDL`, `frmBCAnNinhAnh`, `frmDanhSachNguoiCB`, `MainForm`. Không dùng `Form1`, `frmNew`, `frmTest`.
- Control dùng chung: `uc` + tên: `ucCamera`, `AnalogClockNew`, `MayTinhControl_Client`, `TuKyThuatControl_Client`. Class đặt trong `Controls/<Chủ đề>/`.
- Repository: `<Entity>Repository` trong `Data/Repository/`, đặt trong namespace `...Data.Repository`.
- Service/hạ tầng: danh động từ hoặc tên chức năng: `BackupService`, `RestoreService`, `DatabaseBootstrap`, `ConnectionConfig`. Không dùng hậu tố `Helper`, `Utils`, `Manager` trừ khi thực sự quản lý vòng đời.
- Partial file: `<Form>.<ChủĐề>.cs` (xem mục 2.4).

### 3.3 Control (trong Designer)

Prefix theo loại, tiếp theo là tên tiếng Việt có dấu viết tắt hoặc tiếng Anh ngắn, PascalCase sau prefix. Mẫu hiện trạng (655 control mẫu: `lbl*` 88, `pnl*` 63, `btn*`, `txt*`, `cbx*`, `dtp*`, `num*`, `col*`, `pic*`, `chk*`, `rdo*`, `grp*`, `flp*`, `splt*`, `tmr*`, `dgv*`, `ts*`...):

| Loại | Prefix | Ví dụ |
|---|---|---|
| Label | `lbl` | `lblDemNguoc`, `lblLoi` |
| Button | `btn` | `btnKetNoiLai`, `btnCauHinh` |
| TextBox | `txt` | `txtMaSo` |
| ComboBox | `cbx` | `cbxMayChu` (không dùng `cbo` nữa) |
| DateTimePicker | `dtp` | `dtpTuNgay` |
| NumericUpDown | `num` | `numSoLanThu` |
| Panel | `pnl` | `pnlThongTin` |
| GroupBox | `grp` | `grpKetNoi` |
| DataGridView | `dgv` | `dgvDanhSach` |
| DataGridView column | `col` | `colMaSo`, `colTen` |
| PictureBox | `pic` | `picCanhBao` |
| CheckBox | `chk` | `chkTuDong` |
| RadioButton | `rdo` | `rdoTuNgay` |
| FlowLayoutPanel | `flp` | `flpCamera` |
| SplitContainer | `splt` | `spltChiaManHinh` |
| Timer | `tmr` | `tmrDemNguoc` |
| ToolStrip | `ts` | `tsChucNang` |
| MenuItem | `mi` | `miTatCa` |
| TabPage | `tab` | `tabThietBi` |

Quy tắc: tên control phải đọc được ý nghĩa (không `button1`, `textBox1`, `panel2`); một form không được có hai control cùng tên; đổi tên control phải đổi cả khai báo Designer, `InitializeComponent()`, handler và mọi tham chiếu trong code-behind cùng một thay đổi.

### 3.4 Biến, property, method, hằng

- **Public property / public method / enum / constant:** PascalCase, tiếng Việt có dấu: `KetQuaCuoi`, `ThuKetNoi()`, `ChuKyGiay`, `enum KetQuaCho { DaKetNoi, MoCauHinh, Thoat }`.
- **Private field:** camelCase, tiếng Việt có dấu: `soLanThu`, `dangThu`, `hangDoiPopup`, `batDau`. Không dùng dấu `_` ở đầu tên.
- **Tham số method:** camelCase. **Local variable:** camelCase.
- **Hằng số:** PascalCase (không dùng `UPPER_SNAKE`): `ChuKyGiay = 10`, `GioiHanHangDoiGiaoDien = 64`.
- **Method động từ:** `Hien...` (hiển thị), `Tai...` (nạp), `Luu...` (lưu), `Xoa...` (xóa), `KiemTra...` (kiểm tra), `Dong...` (đóng), `Bat...`/`Tat...` (bật/tắt), `Doc...` (đọc), `Ghi...` (ghi), `Tim...` (tìm), `XuLy...` (xử lý). Không đặt tên chung chung: `DoSomething`, `Process`, `Handle`.
- **Không dùng từ viết tắt khó hiểu** trong tên public: `cfg` chỉ được dùng trong phạm vi constructor/field ngắn; public API dùng tên đầy đủ (`ConnectionConfig`).
- **String literal tiếng Việt:** giữ dấu, viết trong `Text`/`lbl.Text = ...` theo kiểu hiện tại (`"Máy chủ: "`), không hardcode tiếng Anh khi UI là tiếng Việt.

### 3.5 File và thư mục mới

- Thư mục mới chỉ được tạo khi nó là một chủ đề rõ ràng trong tầng tương ứng: `Forms/<Chủ đề>/`, `Core/<Chủ đề>/`, `Controls/<Chủ đề>/`. Không tạo thư mục `Temp`, `New`, `Other`.
- File `.cs` mới phải được **đăng ký thủ công trong `.csproj`** (old-style, không tự động nhận file): thêm `<Compile Include="...">`, và nếu là Designer thì thêm `<DependentUpon>` trỏ về file code-behind, `SubType` đúng loại. File mới không có trong `.csproj` = không được biên dịch = thay đổi không có hiệu lực.
- Thứ tự trong `.csproj` không quan trọng, nhưng giữ nhóm theo thư mục để dễ soát.

---

## 4. Quy trình sửa code (bắt buộc, theo thứ tự)

1. **Xác định tầng và phạm vi.** Đọc file liên quan trước (Designer + code-behind + repository/service gọi tới). Xác định đúng tầng cần sửa theo mục 1.
2. **Nếu đụng giao diện:** áp dụng mục 2 — Designer trước, code-behind chỉ khi thuộc 5 trường hợp ngoại lệ và ghi comment lý do.
3. **Sửa đúng một tầng trong một commit.** Không trộn "sửa giao diện + sửa truy vấn + đổi tên biến" trong cùng một lần.
4. **Đăng ký file mới** vào `.csproj` nếu có (mục 3.5).
5. **Build đúng Platform của app đã sửa — không dùng chung một Platform cho mọi app.** Platform lấy từ `Platform` khai báo trong `Build/Apps/Build-*.ps1` và từ `PropertyGroup Condition` trong `.csproj`, không đoán:

   | App | Project | Platform Release | Lưu ý |
   |---|---|---|---|
   | AvigilonPlate | `Processing/FaceRecognition/STM_AnNinh.csproj` | `x64` | Thêm `-p:Edition=Plate` (kiểu `Build-AvigilonPlate.ps1`) |
   | AvigilonFireSmoke | `Processing/FaceRecognition/STM_AnNinh.csproj` | `x64` | Cùng project, edition khác |
   | KhaiThac (báo cáo) | `Reporting/FaceRecognition/STM_ANNINH_BaoCao.csproj` | `x64` | |
   | AlertServer | `AlertServer/STM_CanhBao/STM_CanhBao.csproj` | `x86` | Chỉ có `Debug|x86` / `Release|x86` |
   | AlertClient | `AlertClient/STM_CanhBao/STM_CanhBao.csproj` | `x86` | Chỉ có `Debug|x86` / `Release|x86` |
   | Monitor | `Monitor/STM_Monitor/STM_Monitor.csproj` | `x86` | |

   Lệnh chuẩn (chỉ dùng khi cần build nhanh một project, không đóng gói): `& "C:\Program Files\Microsoft Visual Studio\18\Insiders\MSBuild\Current\Bin\MSBuild.exe" <csproj> -restore:false -nologo -v:q -clp:ErrorsOnly -p:Configuration=Release -p:Platform=<x64|x86 theo bảng>`. MSBuild của Visual Studio Insiders là đường dẫn mặc định trong các script `Build/`, ưu tiên dùng nó; MSBuild Framework64 `v4.0.30319` chỉ là dự phòng và có thể không đủ phiên bản cho một số tính năng. Sửa nhiều project thì chạy `Build/build-all-apps.ps1` (hoặc `Build-All.bat`); chỉ cần bản cập nhật thì `Build/build-updates.ps1`. Build sai Platform là build sai bản: `STM_AnNinh` và `STM_ANNINH_BaoCao` build `x86` sẽ qua biên dịch nhưng không khớp bản đóng gói `x64`.
6. **Nếu chạm `Data/` hoặc `Core/Security`:** chạy test `STMAnNinh/Processing/Tests/chay_test.ps1` (test tích hợp PostgreSQL thật, tự tạo/xóa database tạm).
7. **Kiểm tra trực quan nếu đụng Designer:** mở form trong Visual Studio, chạy thử với dữ liệu thật, kiểm tra TabIndex, trạng thái nút, không để sót `Visible`/`Enabled` sai.
8. **Bàn giao:** nêu rõ file đã sửa, tầng nào, build ra sao, test ra sao. Không khẳng định kiểm tra khi chưa chạy.

---

## 5. Quy trình thêm mới

### 5.1 Thêm form mới

1. Tạo file `Forms/<Chủ đề>/frmXxx.cs` + `frmXxx.Designer.cs` + `frmXxx.resx` bằng Visual Studio (Add → Form) để Designer sinh đúng khung `InitializeComponent()` và `DependentUpon`.
2. Đặt namespace theo đường dẫn thư mục (mục 3.1). Class `partial class frmXxx : Form`.
3. Dựng giao diện hoàn toàn trong Designer (mục 2.1). Chỉ thêm control tạo động khi thuộc 5 ngoại lệ.
4. Viết handler trong code-behind. Logic nghiệp vụ tách ra `Core/` hoặc `Data/Repository/`.
5. Đăng ký form vào menu/chỗ mở form qua `MainForm` (hoặc form cha) — không tự `Show()` từ các nơi tùy tiện.
6. Build + mở thử trong Visual Studio.

### 5.2 Thêm logic nghiệp vụ / hạ tầng

1. Đặt vào tầng đúng: `Core/<Chủ đề>/` cho service, `Data/Repository/` cho truy vấn, `Models/Domain/` cho model. Không đặt logic mới vào form.
2. Nếu dùng chung giữa hai project trở lên: đặt vào thư mục `Shared/` của `Core/` và namespace `STM.Shared.*` (mẫu: `Core/Security/Shared/`), rồi link vào các `.csproj` cần dùng — không copy-paste file giữa các project.
3. Đăng ký vào `.csproj`, build, và nếu liên quan dữ liệu thì chạy `chay_test.ps1`.

### 5.3 Thêm control dùng chung

1. Đặt trong `Controls/<Chủ đề>/`, tên class theo quy ước `uc...` hoặc tên mô tả.
2. Dựng trong Designer; expose property public có tên rõ ràng, không để form cha thao túng control con trực tiếp.
3. Thêm vào `Controls/` của cả hai project nếu cần dùng chung (hiện AlertClient và AlertServer đều có cùng cấu trúc `Controls/`).

### 5.4 Thêm tính năng Web (`STMAnNinh/Web/`)

- Tuân thủ cấu trúc hiện tại: `routes/`, `models/`, `views/`, `public/`, `utils/`, `middleware/`, `config.js`. Không đặt route mới vào `app.js` nếu đã có `routes/`.
- Không sửa `node_modules/`, không commit `.env`. Cấu hình mẫu trong `.env.example`.
- Sau khi sửa: `npm install` nếu thêm dependency, kiểm tra `node --check` cho file `.js` đã sửa, và chạy thử server để xác nhận route trả về đúng.

---

## 6. Cấm cứng (vi phạm = phải quay lại sửa)

- Sửa trực tiếp text file `*.Designer.cs` / `*.resx` thay vì sửa qua Designer; viết lại cả file `*.Designer.cs` bằng tay, sinh lại bằng script hoặc thay thế bằng file tự viết; sửa `InitializeComponent()` ngoài phạm vi cần thiết. Ngoại lệ ở mục 2.3 vẫn phải giữ nguyên khung Designer sinh và báo rõ cần mở lại trong Visual Studio.
- Tạo control trong code-behind mà không có comment "Designer không làm được".
- Viết SQL / mở kết nối DB trong form hoặc control.
- Gọi DB/HTTP/đọc file trên luồng UI; `Invoke` đồng bộ trong vòng lặp camera/AI.
- `MessageBox` / `Form` trong `Core/`, `Data/`.
- Thêm file `.cs` mới mà không đăng ký vào `.csproj`.
- Sửa `packages/`, `bin/`, `obj/`, `node_modules/`, `Installer/Protected/`, `*.exe`.
- Đổi tên namespace, tên class, tên control, tên method public mà không soát hết tham chiếu.
- Bàn giao khi chưa build (hoặc build lỗi mà không nêu rõ).

---

## 7. Quy tắc cho agent (Perch / công cụ tự động)

1. Đọc file liên quan trước khi sửa; xác định tầng theo mục 1.
2. Mọi thay đổi giao diện phải theo mục 2: Designer trước, code-behind chỉ khi Designer không làm được + ghi comment lý do.
3. Không tự sửa trực tiếp text file `*.Designer.cs` / `*.resx` nếu không được yêu cầu rõ ràng. Giao diện phải sửa qua Designer (kéo thả / Properties / Events / Resources) và để Visual Studio tự sinh file Designer; chỉ khi không mở được Designer mới được sửa text file theo ngoại lệ mục 2.3, và khi đó phải báo "cần mở lại trong Visual Studio để xác nhận layout".
4. Không tạo file mới mà không đăng ký `.csproj`; không dùng tên file/class ngoài chuẩn mục 3.
5. Build bằng MSBuild Release cho project đã sửa, dùng đúng Platform của app: `x64` cho AvigilonPlate/FireSmoke (`STM_AnNinh`, kèm `-p:Edition=Plate|FireSmoke`) và KhaiThac (`STM_ANNINH_BaoCao`); `x86` cho AlertClient, AlertServer và Monitor. Đọc `Platform` từ `Build/Apps/Build-*.ps1` / `PropertyGroup Condition` trong `.csproj` trước khi build, không mặc định `x86`. Sửa nhiều project thì dùng `Build/build-all-apps.ps1`.
6. Không đưa quyết định kiến trúc (tách tầng, đổi namespace, đổi pattern) vào thay đổi nhỏ. Đề xuất trước, sửa sau.
