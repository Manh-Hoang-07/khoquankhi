# Bảng cần thêm / cột cần thêm trong PostgreSQL (`dbstmanninh`)

Đối chiếu 2026-11-19, cập nhật 2026-11-20: `DBSTMANNINH_KhoQuanKhi`, `DB_AnNinh_DakLak`, `View100DB` (SQL Server, chỉ đọc) với `STM_AnNinh_Chay_KM_Avigilon\Database\02_tables.sql`. Quy ước tên: `snake_case`, bảng `tbl_<số nhiều>`, bool `is_...`; `datetime` → `timestamp`; `nvarchar(n)` → `varchar(n)`; `bit` → `boolean`; `float` → `double precision`.

## A–C. Sự kiện cảnh báo AI: gộp vào `tbl_events`
Các bảng riêng `tbl_fire_smoke_events`, `tbl_crowd_events`, `tbl_restricted_area_events`, `tbl_fight_events`, `tbl_fall_events`, các `tbl_temp_*_events`, cùng loại mới **vũ khí** (`tblEventVuKhi_`) và **camera bị che** (`tblEventCamChe_`) được gộp thành:
- `tbl_event_types` (mã loại `smallint`: 1 khói lửa, 2 đám đông, 3 vùng cấm, 4 đánh nhau, 5 ngã, 6 vũ khí, 7 camera bị che; 8–9 dự phòng, 10 khuôn mặt)
- `tbl_events` (partition tháng theo `event_time`, cột `event_type`, cột riêng của từng loại vào `extra jsonb`)
- `tbl_temp_events` (không partition)

Thiết kế đầy đủ (DDL, partition, index, ánh xạ, các bước thực hiện): xem **`KE_HOACH_GOP_BANG_SU_KIEN.md`**.

**Không thêm 7 cột DakLak** (`is_alert`, `is_camera_alert_config`, `alert_schedule_id`, `alert_schedule_detail`, `limit_polygon`, `limit_area_name`, `track_id`): không project nào trong `STMAnNinh` ghi hoặc đọc. Khi cần thì thêm bằng `ALTER TABLE tbl_events ADD COLUMN ...` (cột NULL, chỉ ghi metadata). Độ rộng cột ảnh nâng lên `varchar(255)`, `alert_content` `varchar(200)`, `reviewer` `varchar(100)`, `monitoring_limit_area` `varchar(200)`.

## B'. Bảng khác cần thêm
| Bảng mới | Thay cho | Cột |
|---|---|---|
| `tbl_recording_files` (đã làm ở KhaiThac, migrate `khaithac` V001) | `tblRecordingFile` | `id bigint identity PK, camera_id integer, created_at timestamp, last_write_time timestamp, location varchar(255), video_size integer, is_protected boolean, description varchar(1000), recording_server_id integer` |

## D. Khuôn mặt: giữ nguyên `tbl_face_events`
Không gộp vào `tbl_events`. Báo cáo xem chung dùng view `vw_all_events` (xem kế hoạch gộp, mục 7 và 9). Nếu sau này nhận dữ liệu `tblEvent_` của DakLak vào `tbl_face_events` (DakLak lệch ~90 cột so với KhoQuanKhi) thì quyết định riêng; cột DakLak-only gồm thông tin nhân sự (`HoTen, MaNhanSu, MaPhongBan, ChucDanh, CCCD, MaThe...`), xử lý (`NguoiXuLy, ThoiGianXuLy, NoiDungXuLy...`), điểm (`DetectionFaceScore, BestFaceScore...`), liên kết (`TrackID, FaceEventID, ANPREventID, AIEventID...`), cờ (`IsCanhBao, IsDoiTuongLa, XacNhanXoa, CameraID...`). Kèm `tbl_face_video_events` (`tblEventVideo_*`, 0 dòng) nếu cần.

## E. Bảng VMS của DakLak (0 dòng, tùy chọn)
| Bảng PG đề xuất | Bảng DakLak | Cột (snake_case) |
|---|---|---|
| `tbl_ai_events` | `tblAIEvent` | `id bigint, event_time, camera_id, ai_type integer, ai_region varchar(500), image_path varchar(500), detection_info text, description varchar(500), server_ip varchar(50), video_event varchar(255)` |
| `tbl_anpr_events` | `tblANPREvent` | `id, gate_id, lane_id, lane_direction, lane_location, lane_description, lane_gps, camera_id, camera_name, event_time, plate_number, vehicle_image_path, owner_image_path, owner_image_path2, description, user_id, user_name, event_type, card_number, confidence double, plate_location, plate_locations, vehicle_location, vehicle_locations, recognize_time, is_black_on_white, vehicle_id, vehicle_name, vehicle_plate_number, vehicle_tel, vehicle_address, vehicle_id_card, vehicle_load_capacity, vehicle_weight, cargo_weight double, weight_unit, vehicle_type_id, vehicle_type_name, company_id, company_name, company_tel, company_address, sync_id, cargo_type, unit_price double, total_amount double, is_match_success, subject_id bigint, subject_name, subject_address, subject_note, contact_officer, position, unit, phone, server_ip` |
| `tbl_object_face_trackings` | `tblObjectFaceTracking(1)` | `id bigint, camera_id integer, event_time timestamp, object_face text` |

## F. Giao thông: không thuộc phạm vi
Hệ thống này không liên quan giao thông nên **không thêm** bảng đèn đỏ, vượt đường cấm, đè vạch, ngược chiều, dừng đỗ, mũ bảo hiểm, quá số người, tốc độ, tai nạn, lưu lượng và `tblTaoFileBangChung*`. Mã giao thông còn sót ở web (`WebAnNinh`) và KhaiThac được gỡ khỏi build/menu (đã ghi trong kế hoạch của hai project đó).

## G. Thứ tự đề xuất
1. Gộp nhóm cảnh báo AI vào `tbl_events` (kế hoạch riêng, ~7–9 ngày công).
2. `tbl_recording_files` (đã có).
3. Mục D/E khi có yêu cầu.
