# Cơ sở dữ liệu (PostgreSQL)

Một CSDL dùng chung cho mọi phần mềm. Định nghĩa bảng, cột, index, hàm, trigger **chỉ có ở** `STMAnNinh/STM_AnNinh_Chay_KM_Avigilon/Database/`; tài liệu này chỉ tóm tắt.

## Quản lý phiên bản

| File | Nội dung |
|---|---|
| `V001__initial_schema.sql` | Cấu trúc |
| `V002__initial_data.sql` | Quyền, vai trò, tài khoản, danh mục, cấu hình |
| `V003__split_permissions_owner_role.sql` | Tách quyền, thêm vai trò Chủ sở hữu |

- CMS-AIS nhúng các file này và tự chạy; `tao_db.ps1` chạy cùng file khi dựng tay. Lịch sử ở `tbl_schema_versions` (module `anninh_xuly`).
- **Không sửa file đã phát hành** (kiểm tra checksum). Thay đổi mới đặt ở file `Vxxx__*.sql` tiếp theo và khai `<EmbeddedResource>` trong `STM_AnNinh.csproj`.
- Phần mềm khác không tạo, không sửa bảng.

## Quy ước

- Bảng `tbl_<số nhiều>`, cột `snake_case`, không dùng ngoặc kép; khóa chính `id`; boolean `is_` / `has_` / `can_`.
- Thời gian là `timestamp` giờ cục bộ; cột JSON để `text` (riêng `tbl_events.extra` là `jsonb`).

## Nhóm bảng

| Nhóm | Bảng |
|---|---|
| Tài khoản, phân quyền | `tbl_users`, `tbl_roles`, `tbl_permissions`, `tbl_role_permissions`, `tbl_user_roles` |
| Cấu hình chung | `tbl_options`, `tbl_company_infos`, `tbl_logs` |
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

Tài khoản → vai trò → quyền. Mã quyền dạng `<đối tượng>.<hành động>` (ví dụ `employee.update`). Vai trò `owner` có mọi quyền; `admin` có mọi quyền trừ `role.manage` và `system.connection`. Quyền thêm ở phiên bản sau phải gán cho `owner` trong chính script thêm quyền.

Mật khẩu lưu dạng băm PBKDF2-SHA256, mọi phần mềm và web dùng chung. Chưa có khóa tài khoản khi nhập sai nhiều lần, chưa bắt đổi mật khẩu mặc định.
