-- Tài khoản PostgreSQL chỉ-đọc cho WebAnNinh (web chỉ đọc, trừ đổi mật khẩu của tài khoản đăng nhập).
-- Chạy bằng tài khoản quản trị, trong đúng database của hệ thống (đổi tên database ở dòng GRANT CONNECT nếu khác).
-- Sau đó đặt biến môi trường PGUSER=webanninh và PGPASSWORD (xem .env.example); mật khẩu không nằm trong file cấu hình.

-- 1) tạo tài khoản (đổi mật khẩu); bỏ dòng này nếu đã có
CREATE ROLE webanninh LOGIN PASSWORD 'DOI_MAT_KHAU_O_DAY' NOSUPERUSER NOCREATEDB NOCREATEROLE;

-- 2) quyền
GRANT CONNECT ON DATABASE dbstmanninh TO webanninh;
GRANT USAGE ON SCHEMA public TO webanninh;

-- đăng nhập web, xe cần chú ý, đối tượng khuôn mặt, sự kiện cảnh báo AI (mọi loại), sự kiện khuôn mặt
-- (quyền trên bảng cha partition đủ cho truy vấn qua bảng cha; partition tháng mới tạo không cần cấp lại)
GRANT SELECT ON tbl_users, tbl_vehicles, tbl_employees, tbl_events, tbl_face_events TO webanninh;
-- đổi mật khẩu trên web: chỉ được ghi hai cột này của tài khoản
GRANT UPDATE (password, updated_at) ON tbl_users TO webanninh;
-- phân quyền (bắt buộc, thiếu thì web không khởi động) và danh sách camera cho ô chọn
GRANT SELECT ON tbl_roles, tbl_permissions, tbl_role_permissions, tbl_user_roles TO webanninh;
-- điểm giám sát dùng làm fallback tra camera VMS
GRANT SELECT ON tbl_monitoring_points TO webanninh;
-- camera: chỉ ba cột web dùng; settings_json có tài khoản camera
GRANT SELECT (id, name, enable) ON tbl_cameras TO webanninh;

-- Video VMS: web cần IP của camera sinh sự kiện để lấy đúng video khi nhiều camera chung một địa điểm.
-- video_source có thể chứa tài khoản camera nên chỉ mở qua view đã bỏ "giao thức://", "tài khoản:mật khẩu@", cổng và đường dẫn.
-- Hệ thống đã tạo tài khoản web từ trước: chỉ cần chạy đoạn này. Chưa chạy thì web vẫn tìm video theo điểm giám sát như cũ.
CREATE OR REPLACE VIEW v_camera_hosts AS
SELECT id,
       coalesce(substring(regexp_replace(regexp_replace(trim(video_source), '^[A-Za-z][A-Za-z0-9+.-]*://', ''), '^[^/]*@', '') FROM '^[^/:?#@]+(?=(:[0-9]+)?([/?#]|$))'), '') AS host,
       coalesce(nullif(trim(settings_json), '')::json ->> 'laneLocation', '') AS location
FROM tbl_cameras;
GRANT SELECT ON v_camera_hosts TO webanninh;
