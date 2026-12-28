# Cơ sở dữ liệu (PostgreSQL)

Một CSDL dùng chung cho mọi phần mềm. Định nghĩa bảng, cột, index, hàm, trigger **chỉ có ở** `STMAnNinh/STM_AnNinh_Chay_KM_Avigilon/Database/`; tài liệu này chỉ tóm tắt.

## Quản lý phiên bản

| File | Nội dung |
|---|---|
| `V001__initial_schema.sql` | Cấu trúc |
| `V002__initial_data.sql` | Quyền, vai trò, tài khoản, danh mục, cấu hình |

- CMS-AIS nhúng các file này và tự chạy; `tao_db.ps1` chạy cùng file khi dựng tay. Lịch sử ở `tbl_schema_versions` (module `anninh_xuly`).
- Bảng sức khoẻ máy/camera (`tbl_machine_health`, `tbl_camera_status`) đã nằm trong V001. Chỉ hỗ trợ CSDL ở V001/V002; CSDL có version cao hơn bị chặn (`SchemaTooNewException`). CSDL cũ ở version cao hơn được nâng thủ công bằng cách xóa lịch sử migrate của module `anninh_xuly` rồi để app tự chạy lại V001/V002 (xem `STMAnNinh/Processing/Database/HUONG_DAN_GIU_DU_LIEU_NANG_CAP_V002.md`). Các thay đổi tiếp theo đặt ở file `Vxxx__*.sql` mới và khai `<EmbeddedResource>` trong `STM_AnNinh.csproj`.
- Phần mềm khác không tạo, không sửa bảng.

## Quy ước

- Bảng `tbl_<số nhiều>`, cột `snake_case`, không dùng ngoặc kép; khóa chính `id`; boolean `is_` / `has_` / `can_`.
- Thời gian là `timestamp` giờ cục bộ; cột JSON để `text` (riêng `tbl_events.extra` là `jsonb`).

## Nhóm bảng

| Nhóm | Bảng |
|---|---|
| Tài khoản, phân quyền | `tbl_users`, `tbl_roles`, `tbl_permissions`, `tbl_role_permissions`, `tbl_user_roles` |
| Cấu hình chung | `tbl_options`, `tbl_company_infos`, `tbl_encryption_info` |
| Nhật ký hoạt động | `tbl_logs` (xem mục cuối) |
| Đối tượng | `tbl_employees`, `tbl_vehicles`, `tbl_door_schedules`, `tbl_monitoring_points` |
| Máy xử lý, camera, IO | `tbl_processing_machines`, `tbl_cameras`, `tbl_io_devices`, `tbl_speaker_relays`, `tbl_machine_layouts`, `tbl_machine_settings` |
| Sự kiện | `tbl_event_types`, `tbl_events`, `tbl_face_events`, `tbl_temp_events`, `tbl_temp_snapshot_events` |
| Ghi hình | `tbl_recordings`, `tbl_recording_files` |
| Máy tính giám sát | `tbl_monitored_computers`, `tbl_computer_disks`, `tbl_computer_alerts` |
| Tủ kỹ thuật, bộ IO | `tbl_technical_cabinets`, `tbl_cabinet_alerts`, `tbl_cabinet_alarm_points`, `tbl_cabinet_cameras`, `tbl_io_module_types`, `tbl_io_modules` |
| Thông báo | `tbl_notify_*` (người nhận, hàng đợi, kênh, thiết lập, con trỏ đọc) |

## Sự kiện

- Cảnh báo AI chung một bảng `tbl_events`, phân biệt bằng `event_type`; cột riêng của từng loại nằm trong `extra`.

| `event_type` | Loại |
|---|---|
| 1 | Khói lửa |
| 2 | Đám đông |
| 3 | Xâm nhập vùng cấm |
| 4 | Đánh nhau |
| 5 | Ngã |
| 6 | Vũ khí |
| 7 | Camera bị che |

- Khuôn mặt ở bảng riêng `tbl_face_events`.
- `tbl_events` và `tbl_face_events` partition theo tháng của `event_time`; truy vấn nên kèm khoảng thời gian. Phần mềm tạo trước partition bằng `fn_create_all_event_partitions(12)` và xóa partition cũ theo số tháng lưu trữ bằng `fn_drop_old_event_partitions`.
- Một số bảng cảnh báo và ghi hình có trigger chỉ giữ các dòng mới nhất (`fn_keep_last_*`).

## Phân quyền

Tài khoản → vai trò → quyền. Mã quyền dạng `<đối tượng>.<hành động>` (ví dụ `employee.update`). Vai trò `owner` có mọi quyền; `admin` có mọi quyền trừ `role.manage`, `system.connection`, `system_data.manage`, `machine.manage`, `system.backup` và `system.restore`. `machine.manage`, `system.backup`, `system.restore` mặc định chỉ `owner` có. Quyền thêm ở phiên bản sau phải gán cho `owner` trong chính script thêm quyền.

Mật khẩu lưu dạng băm PBKDF2-SHA256, mọi phần mềm và web dùng chung. Chưa có khóa tài khoản khi nhập sai nhiều lần, chưa bắt đổi mật khẩu mặc định.

## Sao lưu và phục hồi

CMS-AIS > Hệ thống > **Sao lưu & phục hồi** (quyền `system.backup`; phục hồi cần thêm `system.restore`).

- Thiết lập theo từng máy, lưu ở `backup.json` cạnh `connections.json`. Chỉ bật tự động trên một máy. Lịch chạy khi CMS-AIS đang mở, lỡ giờ thì chạy bù.
- Sao lưu bằng `pg_dump -Fc`, đọc kiểm tra file rồi mới nhận. Chỉ bản tự động bị xoay vòng.
- Phục hồi nạp vào CSDL tạm, kiểm tra xong mới đổi tên vào chỗ CSDL đang dùng. CSDL cũ còn lại với tên `<csdl>_before_restore_<thời điểm>`, xóa tay khi không cần. Tài khoản kết nối cần quyền tạo, đổi tên CSDL và ngắt kết nối khác (ví dụ `postgres`).
- Cần `pg_dump`, `pg_restore`, `psql`, cùng hoặc mới hơn phiên bản máy chủ. Bộ cài không kèm các công cụ này: phần mềm lấy từ thư mục chọn ở tab Cài đặt (`PgToolsFolder` trong `backup.json`), để trống thì lấy bản mới nhất trong `C:\Program Files\PostgreSQL\*\bin`. Máy làm sao lưu phải cài PostgreSQL hoặc có bộ công cụ này.
- PostgreSQL 18 bản mới ghi tùy chọn cột `pg_attver` vào bản dump, bản cũ hơn không nhận. Phần phục hồi tự bỏ các dòng này; nếu phục hồi tay bằng `pg_restore` thì phải tự lọc.
- Không nằm trong bản sao lưu: key mã hóa (xuất riêng ở Cấu hình CSDL > Key mã hóa), ảnh và video, Elasticsearch.

## Nhật ký hoạt động (`tbl_logs`)

CMS-AIS và Khai thác cùng ghi vào bảng này; mỗi dòng là một thao tác của người dùng.

| Cột | Ý nghĩa |
|---|---|
| `module` | phần mềm ghi: `anninh_xuly` (CMS-AIS), `anninh_khaithac` (Khai thác) |
| `role_code`, `role_name` | vai trò của người thao tác tại thời điểm ghi (không đổi dù sau đó đổi vai trò) |
| `category` | nhóm thao tác (`auth`, `app`, `user`, `employee`, `report`...) |
| `action` | mã `<resource>.<action>` cùng quy ước `tbl_permissions.code` (`auth.login`, `report.export`...) |
| `permission` | mã quyền đã kiểm tra; NULL nếu thao tác không qua kiểm tra quyền |
| `target` | đối tượng tác động (camera, báo cáo, tài khoản...) |
| `result` | `ok`, `fail`, `denied` |
| `detail` | JSON lưu dạng text: bộ lọc, giá trị trước và sau, phiên bản phần mềm |
| `description` | câu mô tả tiếng Việt cho người đọc (có từ trước, dòng cũ chỉ có cột này) |

Nhật ký hoạt động được giữ vĩnh viễn, phần mềm không tự xóa.

## Giá trị module

Cột `module` của `tbl_permissions`, `tbl_roles` và `tbl_logs` dùng chung một bộ tên: `common` là mọi phần mềm, `<sản phẩm>` là cả hai app của sản phẩm, `<sản phẩm>_xuly` và `<sản phẩm>_khaithac` là riêng một app.

| Phần mềm | Module của app (ghi vào `tbl_logs`) | Thấy quyền, vai trò của module | Tên cũ còn nhận |
|---|---|---|---|
| CMS-AIS | `anninh_xuly` | `common`, `anninh`, `anninh_xuly` | `giamsat`, `giamsat_server` |
| Khai thác | `anninh_khaithac` | `common`, `anninh`, `anninh_khaithac` | `giamsat` |
| Cảnh báo Server | `canhbao_xuly` | `common`, `canhbao`, `canhbao_xuly` | `canhbao_server` |
| Cảnh báo Client | `canhbao_khaithac` | `common`, `canhbao`, `canhbao_khaithac` | |

- Mỗi app khai báo cứng `AppModule` và `AppModules` trong `Core/Security/AccessManager.cs`.
- Quyền và vai trò có thể mang tên sản phẩm (ví dụ `report.export` là `anninh`). Log luôn ghi tên app, không ghi `common` hay tên sản phẩm.
- `tbl_schema_versions.module` là khóa lịch sử migrate, không thuộc bộ tên này và không được đổi.
