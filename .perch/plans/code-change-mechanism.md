# Bản kế hoạch: Cơ chế sửa / thêm code cho STMAnNinh

> Ngày lập: 28/12/2026. Nhánh hiện tại: `postgresql-migration`.
> Tài liệu chuẩn chi tiết: `STMAnNinh/CODE_CHANGE_MECHANISM.md` (đã ghi kèm kế hoạch này).
> Mục tiêu: mọi thay đổi code (sửa file, thêm file, thêm form, thêm tính năng) đều đi theo một cơ chế cố định, đặc biệt là quy tắc "Designer trước, code-behind sau, logic ra khỏi form", cùng chuẩn đặt tên hàm/biến/namespace. Không làm lại toàn bộ codebase — chỉ áp dụng cho thay đổi mới và chỗ đang sửa.

---

## 1. Hiện trạng đã khảo sát (bằng chứng)

- 5 project WinForms old-style `.csproj` (ToolsVersion 12.0, `.NET Framework 4.8`, `WinExe`): `Processing/FaceRecognition/STM_AnNinh.csproj`, `AlertClient/STM_CanhBao/STM_CanhBao.csproj`, `AlertServer/STM_CanhBao/STM_CanhBao.csproj`, `Monitor/STM_Monitor/STM_Monitor.csproj`, `Reporting/FaceRecognition/STM_ANNINH_BaoCao.csproj`.
- 979 file `.cs` (loại trừ `packages/`, `bin/`, `obj/`, `node_modules/`), trong đó 264 file `*.Designer.cs` và 272 file `*.resx`. Phần lớn form đã là cặp `frmXxx.cs` + `frmXxx.Designer.cs`.
- Namespace theo đường dẫn thư mục đã là chuẩn thực tế: `STM_AnNinh.Forms.Setup.General`, `STM_CanhBao.Data.Repository`, `STM_CanhBao.Core.Common`...; ngoại lệ cần giữ nguyên: `Pg`/`Pg.Crud` ở `Data/Pg/`, `STM.Shared.Security` ở `Core/Security/Shared/`.
- Cấu trúc thư mục đồng nhất giữa các project: `Forms/`, `Controls/`, `Core/`, `Data/`, `Models/`, `Integration/`, `Properties/`, `Resources/`. `Processing` có thêm `Cameras/` (luồng AI/camera).
- Chưa có `.editorconfig`, `Directory.Build.props`, `PERCH.md`, `AGENTS.md` nào trong repo.
- Có mẫu code tốt để làm chuẩn: `MainForm.HangDoiGiaoDien.cs` (hàng đợi UI, không chặn luồng camera, đo Invoke ≥ 50 ms), `frmChoKetNoiCSDL.cs` (form retry kết nối, không `async void` ngoài handler, lỗi qua `UserError.Text`), pattern partial `MainForm.*.cs` (8 file theo chủ đề).
- Build: `Build/build-all-apps.ps1` (qua `Build-All.bat`) và `Build/build-updates.ps1`. MSBuild Framework64 v4.0.30319 có sẵn trên máy. Test: `STMAnNinh/Processing/Tests/chay_test.ps1` — test tích hợp PostgreSQL thật, tự tạo/xóa database tạm (`net10.0-windows`, xUnit).
- Web: `STMAnNinh/Web/` là Express + EJS (`app.js`, `routes/`, `models/`, `views/`, `public/`), `package.json` có `pkg` để đóng exe. Chưa có script test.

## 2. Quyết định đã chốt

1. **Không refactor hàng loạt.** Cơ chế áp dụng cho thay đổi mới; chỉ sửa theo chuẩn ở chỗ đang đụng. Đổi tên hàng loạt, đổi namespace `Pg` hay `STM.Shared` bị cấm (rủi ro vỡ build, lợi ích thấp).
2. **Designer là nguồn sự thật cho giao diện.** Code-behind chỉ được tạo control khi Designer không làm được (5 trường hợp) và phải ghi comment lý do.
3. **Chuẩn đặt tên bám hiện trạng** (prefix `frm`, `lbl/btn/txt/cbx/dtp/num/pnl/grp/dgv/col/pic/chk/rdo/flp/splt/tmr/ts/mi/tab`; namespace = RootNamespace + đường dẫn thư mục; biến tiếng Việt có dấu PascalCase/camelCase). Không áp đặt PascalCase cho mọi thứ nếu mâu thuẫn với mẫu tốt hiện có.
4. **Cấm cứng** ghi trong chuẩn (mục 6 của `CODE_CHANGE_MECHANISM.md`) là ràng buộc cho cả người và agent.

## 3. Phạm vi

### Trong phạm vi

- Tài liệu chuẩn `STMAnNinh/CODE_CHANGE_MECHANISM.md` (đã tạo).
- Rule ràng buộc cho agent: `.perch/rules/code-change-mechanism.md` (đã đăng ký).
- Áp dụng cơ chế cho mọi thay đổi tiếp theo trong `STMAnNinh/`.
- Hướng dẫn kiểm chứng: MSBuild Release đúng Platform của từng app (`x64` cho AvigilonPlate/FireSmoke và KhaiThac, `x86` cho AlertClient/AlertServer/Monitor); `chay_test.ps1` khi chạm `Data/`/`Core/Security`; mở form trong Visual Studio khi đụng Designer.

### Ngoài phạm vi (chưa làm, cần phê duyệt riêng)

- Viết `.editorconfig` / `Directory.Build.props` bắt buộc style (repo đang không có; việc này có thể đổi hàng loạt file khi format).
- Refactor hàng loạt: đổi namespace `Pg`, đổi tên biến, tách form lớn, chuẩn hóa `async`.
- Thay đổi Installer, `Protected/`, hay đóng gói exe.
- Viết test mới cho Web (chưa có khung test).

## 4. Các giai đoạn

### Giai đoạn 0 — Chốt chuẩn (đã xong trong lượt này)

- [x] Khảo sát: 5 project, 979 file `.cs`, 264 Designer, namespace, prefix control, mẫu code tốt.
- [x] Ghi `STMAnNinh/CODE_CHANGE_MECHANISM.md`.
- [x] Ghi bản kế hoạch này.
- [x] Đăng ký rule `.perch/rules/code-change-mechanism.md` để agent áp dụng ngay từ thay đổi tiếp theo.

**Tiêu chí hoàn thành:** chuẩn + kế hoạch đã lưu trong repo, rule đã đăng ký; không sửa bất kỳ file code nào.

### Giai đoạn 1 — Thử nghiệm trên một thay đổi thật (tiếp theo, khi có yêu cầu sửa code)

- Áp cơ chế cho đúng một thay đổi thực tế (ví dụ: sửa một form hoặc thêm một form nhỏ).
- Thực hiện theo checklist: xác định tầng → Designer trước → đăng ký `.csproj` nếu thêm file → build MSBuild Release đúng Platform của app → mở form trong Visual Studio nếu đụng Designer → báo kết quả thật.
- Ghi lại vào cuối `CODE_CHANGE_MECHANISM.md` mục "Bài học / ngoại lệ" nếu gặp trường hợp Designer không làm được ngoài 5 mục đã liệt kê.

**Tiêu chí hoàn thành:** thay đổi build được, không vi phạm mục 6, và có ghi nhận nếu cần bổ sung chuẩn.

### Giai đoạn 2 — Áp dụng rộng và rà soát tuân thủ

- Mọi thay đổi mới trong `STMAnNinh/` đi qua cơ chế; mỗi lần bàn giao nêu rõ tầng đã sửa, cách build/test.
- Rà soát định kỳ (theo yêu cầu, không tự động): tìm code-behind tạo control trái quy tắc, file `.cs` chưa đăng ký trong `.csproj`, namespace lệch đường dẫn thư mục. Chỉ báo cáo trước, sửa khi được yêu cầu.
- Khi cần thêm chủ đề mới (ví dụ: tính năng AI mới), bổ sung mục tương ứng vào chuẩn trước khi viết code.

**Tiêu chí hoàn thành:** các thay đổi mới đều tuân thủ; không phát sinh vi phạm mới.

### Giai đoạn 3 — Bổ sung công cụ (tùy chọn, cần phê duyệt riêng)

- `.editorconfig` cho C# (indent, charset UTF-8) — chỉ áp dụng cho file mới/sửa, không chạy format hàng loạt.
- Template form mới (`.cs` + `.Designer.cs` + `.resx`) đúng chuẩn namespace/prefix.
- Checklist kiểm chứng tự động: script build từng project + chạy `chay_test.ps1` khi chạm `Data/`.

**Tiêu chí hoàn thành:** phê duyệt riêng trước khi làm; không gộp vào giai đoạn 1–2.

## 5. Rủi ro và cách giảm thiểu

| Rủi ro | Cách giảm thiểu |
|---|---|
| Agent sửa trực tiếp text file `*.Designer.cs` rồi khẳng định đã kiểm tra layout | Chuẩn mục 2.3: giao diện sửa qua Designer là bắt buộc; chỉ sửa text file khi không mở được Designer, giữ nguyên khung Designer sinh, và phải báo "cần mở lại trong Visual Studio để xác nhận"; cấm viết lại cả file Designer |
| Thêm file `.cs` mới mà quên đăng ký `.csproj` (old-style) → không được biên dịch, "sửa xong" nhưng không có hiệu lực | Chuẩn mục 3.5 + bước 4 của quy trình; build là bước bắt buộc |
| Đổi namespace `Pg` / `STM.Shared.Security` vỡ hàng trăm `using` | Cấm cứng trong quyết định 1; giữ nguyên ngoại lệ đã ghi |
| Sửa Designer bằng script làm hỏng `SuspendLayout`/`ResumeLayout` | Chuẩn mục 2.3: chỉ sửa phần `InitializeComponent()` tương ứng, giữ nguyên khung |
| Chuẩn quá cứng khiến việc sửa nhỏ bị chậm | Chuẩn mục 0.2: đổi ít nhất có thể, sửa đúng một tầng trong một commit |

## 6. Câu hỏi mở (cần trả lời khi thực hiện, không chặn giai đoạn 0)

1. Có muốn thêm `.editorconfig` ngay trong giai đoạn 1 hay chờ giai đoạn 3?
2. Khi rà soát tuân thủ (giai đoạn 2), phạm vi là toàn bộ 5 project hay chỉ `Processing` trước?
3. Có muốn viết test cho Web (`STMAnNinh/Web/`) không, hay giữ nguyên trạng thái chưa có test?

## 7. Việc bàn giao sau khi duyệt kế hoạch

- Chạy `Build/build-all-apps.ps1` (hoặc build từng project bằng MSBuild Release đúng Platform của app) để xác nhận chuẩn/rule không làm thay đổi hành vi code (chỉ thêm tài liệu và rule, không đụng mã nguồn).
- Từ thay đổi tiếp theo: áp cơ chế và báo cáo theo chuẩn mục 4, bước 8.
