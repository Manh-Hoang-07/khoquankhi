# Thiết kế lại bộ quyền, vai trò, tài khoản cho menu mới (Processing + Reporting)

## 0. Trạng thái hiện tại (đã rà trong code, không phải suy đoán)

- **Một CSDL chung, một bảng quyền.** `tbl_users`, `tbl_roles`, `tbl_permissions`, `tbl_role_permissions`, `tbl_user_roles` ở `STMAnNinh/Processing/Database/V001__initial_schema.sql` (dòng 21-70). Seed ở `V002__initial_data.sql`: **28 quyền, 8 vai trò, 8 tài khoản** (mỗi vai trò một tài khoản, login = mã vai trò). V001/V002 chỉ được nhúng trong `STM_AnNinh.csproj` (Processing, x64). Reporting (SDK-style, net10.0-windows, x64) **không nhúng migration** — dùng chung CSDL do Processing tạo. Vì vậy mọi thay đổi dữ liệu phân quyền chỉ làm ở `Processing/Database/` rồi đăng ký EmbeddedResource.
- **Một người dùng một vai trò.** `tbl_user_roles` cho phép N-N ở schema, nhưng `RbacRepository.UserSelect` lấy `limit 1`, `UpdateUser` xóa hết rồi chèn một vai trò duy nhất. `AccessManager` hai app đều theo mô hình này.
- **Quyền đi theo vai trò, không theo người.** `AccessManager.Can(code)` / `User.Has(code)`. Module lọc theo app: Processing thấy `common, anninh, anninh_xuly, giamsat, giamsat_server`; Reporting thấy `common, anninh, anninh_khaithac, giamsat`. Vai trò tạo mới trong cả hai app đều gán `OwnModule = "anninh"`.
- **Enforce hiện tại là "ẩn menu", chưa đủ.** Processing: `MainForm.Menu.cs` hàm `Login()` dùng `ShowIf(...)` ẩn các `icb*`/`mi*` theo quyền, báo cáo ở `MainForm.Reports.cs` (`ApplyReportPermissions`), nhưng nhiều handler mở form không kiểm tra lại (ví dụ `miOperator_Click`, `miConfiguration_Click`, `MoCauHinhCSDL`, `MoDanhMucMayXuLy` chỉ dựa vào việc menu đã ẩn). Reporting tốt hơn: có `Core/Security/PermissionGuard.cs` với `Demand(code)` (ghi log `permission.denied`) và `ApplyTo(Control)` (ẩn nút xuất/video theo tên control) — nhưng Processing **không có** lớp này.
- **`PermissionMatrix`** (ma trận phân quyền trong form vai trò) có bảng `ResourceInfo` hard-code ánh xạ resource → nhóm menu (system/data/report) + nhãn + mô tả. Hai bản Processing/Reporting đã **phân kỳ** (hash khác nhau). Resource mới không có case sẽ rơi vào nhóm "KHÁC" với nhãn thô.
- **Lỗ hổng đã thấy trong `Login()`:** menu Dữ liệu dùng `employee.view` cho cả Điểm giám sát và Người nhận cảnh báo, trong khi quyền riêng `checkpoint.manage` và `notify.manage` đã tồn tại nhưng không được dùng để mở menu. Sửa trong Phase 5.
- **`tbl_users.is_active` đã có ở V001 nhưng không được đọc ở đâu** trong Processing; không có cờ bắt buộc đổi mật khẩu. `RbacTests.cs` đang assert đúng 28 quyền và owner/admin (admin thiếu đúng 6 quyền: `role.manage`, `system.connection`, `machine.manage`, `system.backup`, `system.restore`, `system_data.manage`).
- **Blocker đầu vào:** `git status` hiện không có thay đổi menu nào (chỉ 5 file về lưu ảnh/CSDL đang dở). Danh sách menu mới chưa xác định được từ code — Phase 0 phải chốt trước khi viết migration.

## 1. Nguyên tắc thiết kế (không làm lại từ đầu)

1. Giữ nguyên mô hình `permission = resource.action`, quyền gắn vai trò, một người dùng một vai trò. Không chuyển sang multi-role: chi phí là phải sửa `UserSelect`, `LoadUsers`, `SyncUserPermissions`, `VisibleUsers`, `ManageableUsers` ở cả hai app và nguy cơ gãy đăng nhập. Khi cần tổ hợp quyền, tạo vai trò tổ hợp mới.
2. **Mỗi mục menu = một quyền `view`.** Quyền `view` chỉ quyết định mở được menu; các hành động bên trong form vẫn kiểm tra riêng: `update`/`delete` cho xử lý/xóa, `report.export` cho xuất/in, `video.view` cho xem video, `event_report.view` cho truy vết.
3. Hiển thị menu = **quyền + cờ tính năng** (vd. `isCoKhuonMat`, `isCoBienSo`) — giữ đúng pattern hiện có.
4. Hai lớp bảo vệ bắt buộc: (a) ẩn menu khi đăng nhập, (b) `Demand()` ở đầu handler mở form và ở nút thao tác. Chỉ ẩn menu thì ai gọi được form qua đường khác vẫn vào được.
5. Một thay đổi một tầng, đúng chuẩn `code-change-mechanism.md`: migration → repository → AccessManager → giao diện quản trị → menu/enforce. Không sửa V001/V002 đã phát hành (Migrator kiểm checksum), mọi bổ sung ở file mới.

## 2. Phase 0 — Khảo sát menu mới (không viết code)

Liệt kê mọi mục menu mới ở cả hai app vào bảng chốt:

| App | Nhóm menu | Tên mục | Control (icb*/mi*) | Form mở ra | Quyền đề xuất | Module | Cờ tính năng | Hành động trong form cần kiểm tra |
|---|---|---|---|---|---|---|---|---|
| Processing | Báo cáo | *(chốt sau khi có danh sách)* |  |  | `*.view` | `anninh` / `anninh_xuly` | `isCo...` | update / delete / export / video |
| Reporting | Báo cáo | *(chốt sau khi có danh sách)* |  |  | `*.view` | `anninh` / `anninh_khaithac` | `isCo...` | update / delete / export / video |

Cách gán quyền đề xuất cho các form đã tồn tại nhưng chưa chắc đã có menu trực tiếp (chỉ áp dụng nếu Phase 0 xác nhận chúng thành menu): tái sử dụng quyền hiện có thay vì tạo mới tràn lan — truy vết (`frmTraceRange`/`frmJourney`) dùng `event_report.view`, thêm nhanh từ camera (`QuickAddForm`) dùng `employee.create`, bản đồ số dùng `digital_map.view`. Chỉ tạo mã quyền mới khi form có phạm vi khác hẳn (ví dụ kiểm duyệt khuôn mặt cần quyền riêng `face_review.view`/`face_review.update`, báo cáo tổng hợp cần `summary_report.view`, phân tích video cần `video_analysis.view`).

**Đầu ra Phase 0:** danh sách quyền mới (số lượng, mã, resource, action, module, mô tả) và danh sách vai trò cần gán. Không vào Phase 1 khi bảng này chưa chốt.

## 3. Phase 1 — Dữ liệu: migration `V003__rbac_menu_redesign.sql` (mới)

- Thêm quyền mới theo bảng Phase 0 (`INSERT ... ON CONFLICT (code) DO NOTHING`).
- Gán quyền mới cho `owner` (mọi quyền). `admin` nhận quyền mới trừ các quyền thuộc nhóm nhạy cảm tương tự hiện tại (quản trị vai trò, CSDL, máy xử lý, sao lưu/phục hồi, dữ liệu hệ thống) — danh sách trừ được liệt kê tường minh trong SQL, không dùng `NOT IN` mờ.
- Thêm vai trò mới nếu Phase 0 cần (đề xuất mặc định: `kiemduyet` — kiểm duyệt, chỉ sửa/không xóa/không xuất; `phantich` — phân tích, xem + xuất, không sửa/xóa dữ liệu). Các vai trò hiện có (`khaithac`, `caidat`, `sudung`, `chixem`, `nhancanhbao`) giữ nguyên mã, chỉ điều chỉnh ma trận quyền trong V003 khi menu mới thuộc phạm vi của chúng. Vai trò chỉ dùng ở một app thì đặt `module = anninh_xuly` (Processing) hoặc `anninh_khaithac` (Reporting), không để `anninh` chung.
- Thêm cột `tbl_users.must_change_password boolean NOT NULL DEFAULT false` và đặt `true` cho 8 tài khoản mặc định (login = mã vai trò). Cột `is_active` đã có, giữ mặc định `true`.
- Đăng ký EmbeddedResource `V003` trong `STM_AnNinh.csproj` với `LogicalName Migrations.V003__rbac_menu_redesign.sql`. Không sửa V001/V002.
- Cập nhật `Processing/Tests/STM.Data.Tests/RbacTests.cs`: số quyền 28 → số mới, owner vẫn có toàn bộ, admin thiếu đúng danh sách đã chốt.
- Build Processing (Release, x64, Edition Plate và FireSmoke) và chạy `Processing/Tests/chay_test.ps1`.

## 4. Phase 2 — Data layer (hai app, thay đổi đối xứng)

Sửa `Data/Repository/RbacRepository.cs` ở cả Processing (`STM_AnNinh`) và Reporting (`STM_KhaiThac_AnNinh`) — hiện hai file gần như giống hệt nhau:

- `UserRecord`: thêm `IsActive`, `MustChangePassword`.
- `UserSelect`/`UserRow`: chọn thêm `is_active`, `must_change_password`.
- `AddUser`/`UpdateUser`: ghi hai cột mới; thêm `SetUserActive(id, bool)`, `SetMustChangePassword(id, bool)`.
- Không đổi chữ ký `AddUser`/`UpdateUser` hiện có nếu làm gãy các form quản trị; ưu tiên thêm phương thức riêng.

## 5. Phase 3 — `AccessManager` (hai app)

- `Authenticate`: từ chối đăng nhập khi `!IsActive` (cả hai app). Sau khi đăng nhập thành công, nếu `MustChangePassword` thì mở thẳng `frmChangePassword` và không cho vào làm việc cho tới khi đổi xong.
- Thêm phương thức kiểm tra dùng chung cho giao diện: `Require(code)` tương đương `PermissionGuard.Demand` của Reporting (ghi `ActivityLog permission.denied`, hiện thông báo, trả `false`), để Processing không còn phụ thuộc duy nhất vào việc menu đã ẩn.
- Khi sửa vai trò, tải lại quyền của người đang đăng nhập (đã có cơ chế trong Processing `EditNhomUser` — kiểm tra Reporting có tương đương, nếu chưa thì bổ sung; sau khi migrate, người dùng cần đăng nhập lại vì quyền được nạp vào bộ nhớ ở `LoadUsers`).

## 6. Phase 4 — Giao diện quản trị người dùng / vai trò

- `Controls/Common/PermissionMatrix.cs` (cả hai app): thêm case `ResourceInfo` cho từng resource mới (nhóm menu, nhãn, mô tả phạm vi) để không rơi vào "KHÁC". Đây là điểm bắt buộc để quyền mới tick được trong form phân quyền.
- `Forms/Admin/frmUser.cs`, `frmRoleManagement.cs`, `frmAccountManagement.cs` (cả hai app): Designer trước, code-behind sau. Thêm: checkbox `Hoạt động` (is_active), checkbox `Bắt buộc đổi mật khẩu`, chặn vô hiệu hóa/xóa tài khoản thuộc vai trò `owner` và tài khoản đang đăng nhập, chặn xóa vai trò hệ thống (đã có ở repository — chỉ cần kiểm tra form có hiển thị đúng).
- `AccessManager.ManageableRoles`/`ManageableUsers` giữ nguyên quy tắc: chỉ `owner` thấy và gán được vai trò `owner`.

## 7. Phase 5 — Menu và enforce (điểm chính của việc này)

- **Processing:** `Forms/Main/MainForm.Menu.cs` (`Login()`) và `MainForm.Reports.cs` (`ApplyReportPermissions`): thêm `ShowIf` cho từng menu mới theo quyền + cờ tính năng; sửa hai điểm sai hiện tại: `icbDL_DSDiemGS` theo `checkpoint.manage` thay vì `employee.view`, `icbDL_NguoiNhanCB` theo `notify.manage` thay vì `emp && nm`. Bổ sung `FitSubMenu` cho panel mới nếu có. Tạo mới `Core/Security/PermissionGuard.cs` (bản Processing, namespace `STM_AnNinh`) và gắn `Demand()` ở đầu mọi handler mở form mới, `ApplyTo()` ở các form báo cáo mới. Đăng ký file mới vào `.csproj`.
- **Reporting:** `Forms/Main/MainForm.cs` hàm `Login()`: thêm `ShowIf` cho menu mới; sửa `icbDL_DSDiemGS` theo `checkpoint.manage` và `icbDL_NguoiNhanCB` theo `notify.manage`. Mở rộng `PermissionGuard` (thêm hằng mã quyền mới, thêm tên nút mới vào `ButtonPermissions` nếu form mới dùng tên nút khác) và gắn `Demand()`/`ApplyTo()` ở handler và form mới.
- Kiểm tra chéo: mọi menu mới phải có cả hai lớp (ẩn + Demand). Không để menu mới chỉ dựa vào `ShowIf`.

## 8. Phase 6 — Kiểm thử và bàn giao

- Build: Processing Release x64 (Edition Plate và FireSmoke), Reporting Release x64. Chạy `Processing/Tests/chay_test.ps1`.
- Ma trận kiểm tra thủ công với từng tài khoản vai trò mặc định (owner, admin, khaithac, caidat, sudung, chixem, nhancanhbao + vai trò mới): menu nào hiện/ẩn, bấm handler có bị chặn đúng quyền không, nút xuất/video bị ẩn đúng không, thao tác bị từ chối có ghi log `permission.denied` không.
- Kiểm tra tài khoản: vô hiệu hóa một tài khoản → đăng nhập bị từ chối; tài khoản mặc định đăng nhập lần đầu → bị bắt đổi mật khẩu.
- Bàn giao nêu rõ file đã sửa, tầng, Platform, kết quả build/test thật. **Không bàn giao khi chưa build.**

## 9. Triển khai

- Sao lưu CSDL trước khi chạy V003. Chạy thử trên bản sao CSDL. Sau migrate, khởi động lại cả hai app để nạp lại quyền/tài khoản (quyền nằm trong bộ nhớ, không tự làm tươi khi đổi vai trò từ app khác). Tài khoản mặc định phải đổi mật khẩu ngay khi đăng nhập lần đầu sau nâng cấp.
- Kiểm tra thêm đường đăng nhập của Web (cùng bảng `tbl_users`, cùng định dạng mật khẩu PBKDF2 theo chú thích V001) để xác nhận Web không cần đổi khi thêm cột `must_change_password`.

## 10. Quyết định cần bạn chốt trước khi làm

1. Danh sách menu mới cụ thể ở Processing và Reporting (tên mục + form) — Phase 0.
2. Giữ một người dùng một vai trò (đề xuất: giữ) hay cho nhiều vai trò?
3. Có cần vai trò mới `kiemduyet` và `phantich`, hay gán menu mới vào vai trò hiện có?
4. Vai trò mới thuộc app nào (`anninh` dùng chung, `anninh_xuly` chỉ Processing, `anninh_khaithac` chỉ Reporting)?