-- Nhật ký hoạt động: bổ sung cột có cấu trúc cho tbl_logs (dòng cũ giữ nguyên, các cột mới để NULL).
-- Cả CMS-AIS và Khai thác cùng ghi vào bảng này; phần mềm nào cũng ghi được cả khi chưa có các cột mới
-- (bản ghi cũ dùng description), nên thứ tự nâng cấp CSDL và cập nhật phần mềm không quan trọng.

ALTER TABLE tbl_logs
    ADD COLUMN IF NOT EXISTS module     varchar(50),    -- phần mềm ghi: anninh_xuly (CMS-AIS), anninh_khaithac (Khai thác)
    ADD COLUMN IF NOT EXISTS role_code  varchar(50),    -- vai trò của người thao tác tại thời điểm ghi (tbl_roles.code), giữ nguyên dù sau đó đổi vai trò
    ADD COLUMN IF NOT EXISTS role_name  varchar(200),   -- tên vai trò tại thời điểm ghi
    ADD COLUMN IF NOT EXISTS category   varchar(50),    -- nhóm: auth, app, user, role, employee, vehicle, point, camera, config, data, report ...
    ADD COLUMN IF NOT EXISTS action     varchar(100),   -- mã hành động dạng <resource>.<action> như tbl_permissions.code: auth.login, report.export ...
    ADD COLUMN IF NOT EXISTS permission varchar(100),   -- mã quyền đã kiểm tra cho thao tác (tbl_permissions.code); NULL nếu thao tác không qua kiểm tra quyền
    ADD COLUMN IF NOT EXISTS target     varchar(255),   -- đối tượng tác động: tên camera, tên báo cáo, tài khoản ...
    ADD COLUMN IF NOT EXISTS result     varchar(20) NOT NULL DEFAULT 'ok',   -- ok | fail | denied
    ADD COLUMN IF NOT EXISTS detail     text;           -- JSON: bộ lọc, giá trị trước / sau, phiên bản phần mềm ...

-- description là câu mô tả tiếng Việt cho người đọc; thay đổi nhiều trường có thể dài hơn 255 ký tự
ALTER TABLE tbl_logs ALTER COLUMN description TYPE text;

CREATE INDEX IF NOT EXISTS ix_tbl_logs_login_logged_at    ON tbl_logs (login_name, logged_at);
CREATE INDEX IF NOT EXISTS ix_tbl_logs_category_logged_at ON tbl_logs (category, logged_at);

-- Số tháng giữ nhật ký; NULL / <= 0 = giữ mãi (giống event_retention_months)
ALTER TABLE tbl_options ADD COLUMN IF NOT EXISTS log_retention_months integer DEFAULT 12;
