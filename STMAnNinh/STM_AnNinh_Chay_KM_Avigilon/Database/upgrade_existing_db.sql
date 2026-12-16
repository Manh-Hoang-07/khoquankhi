-- Chạy TAY, MỘT LẦN, trên CSDL đã tạo bằng V001 + V002 bản cũ (trước 16/12/2026) để khớp với phần mềm mới.
-- CSDL tạo mới KHÔNG cần file này. CMS-AIS và tao_db.ps1 không tự chạy file này (tên không theo dạng Vxxx__*.sql).
--
-- Trước khi chạy: sao lưu CSDL, tắt CMS-AIS và các phần mềm đang dùng CSDL này.
-- Cách chạy: pgAdmin > chọn đúng CSDL > Query Tool > mở file này > Execute.
-- Toàn bộ nằm trong một khối DO: lỗi ở bất kỳ bước nào thì không có gì thay đổi. Chạy lại lần nữa cũng an toàn.
-- Dữ liệu sự kiện, người, xe, camera, tài khoản, nhật ký giữ nguyên.

DO $$
DECLARE
    v001_new constant text := '3ff670b0b47372b04766d6fd8c15cdfc4513cdffdca8c022c3563e9c90fcaeca';
    v002_new constant text := '2d5a71b96d87d3b1b3077952ed146656fe65700ec80cd946f4585990a93d8a87';
    v001_known constant text[] := ARRAY[
        '36b0dcd30140cb1a1c3f1635aed99690977b7277cf860b14a525f632c770f4db',   -- bản 12/12/2026
        '493ba9a28575244f10bd97b785c113a4f2be822fb49a2c4e0633eb961371f139',   -- bản gộp 16/12, còn log_retention_months
        '3ff670b0b47372b04766d6fd8c15cdfc4513cdffdca8c022c3563e9c90fcaeca'];  -- bản mới
    v002_known constant text[] := ARRAY[
        '93a92177ace6f2fa7cc4e7a4abfa8b00c37ec7bcf8a0671e1550e2f4de7430e2',   -- bản 12/12/2026
        '2d5a71b96d87d3b1b3077952ed146656fe65700ec80cd946f4585990a93d8a87'];  -- bản mới
    cur1 text;
    cur2 text;
BEGIN
    -- 0. Chỉ chạy trên CSDL đang ở bản đã biết
    SELECT checksum INTO cur1 FROM tbl_schema_versions WHERE module = 'anninh_xuly' AND version = 1;
    SELECT checksum INTO cur2 FROM tbl_schema_versions WHERE module = 'anninh_xuly' AND version = 2;
    IF cur1 IS NULL OR NOT cur1 = ANY (v001_known) OR cur2 IS NULL OR NOT cur2 = ANY (v002_known) THEN
        RAISE EXCEPTION 'CSDL này không ở bản V001/V002 mà script biết, chưa thay đổi gì. V001 = %, V002 = %',
            coalesce(cur1, '(chưa chạy)'), coalesce(cur2, '(chưa chạy)');
    END IF;

    -- 1. Nhật ký hoạt động
    ALTER TABLE tbl_logs
        ADD COLUMN IF NOT EXISTS module     varchar(50),
        ADD COLUMN IF NOT EXISTS role_code  varchar(50),
        ADD COLUMN IF NOT EXISTS role_name  varchar(200),
        ADD COLUMN IF NOT EXISTS category   varchar(50),
        ADD COLUMN IF NOT EXISTS action     varchar(100),
        ADD COLUMN IF NOT EXISTS permission varchar(100),
        ADD COLUMN IF NOT EXISTS target     varchar(255),
        ADD COLUMN IF NOT EXISTS result     varchar(20) NOT NULL DEFAULT 'ok',
        ADD COLUMN IF NOT EXISTS detail     text;
    ALTER TABLE tbl_logs ALTER COLUMN description TYPE text;
    CREATE INDEX IF NOT EXISTS ix_tbl_logs_login_logged_at    ON tbl_logs (login_name, logged_at);
    CREATE INDEX IF NOT EXISTS ix_tbl_logs_category_logged_at ON tbl_logs (category, logged_at);
    ALTER TABLE tbl_options DROP COLUMN IF EXISTS log_retention_months;

    -- 2. Tên module của quyền và vai trò
    UPDATE tbl_permissions SET module = CASE module
            WHEN 'giamsat' THEN 'anninh' WHEN 'giamsat_server' THEN 'anninh_xuly' WHEN 'canhbao_server' THEN 'canhbao_xuly' END
        WHERE module IN ('giamsat', 'giamsat_server', 'canhbao_server');
    UPDATE tbl_roles SET module = CASE module
            WHEN 'giamsat' THEN 'anninh' WHEN 'giamsat_server' THEN 'anninh_xuly' WHEN 'canhbao_server' THEN 'canhbao_xuly' END
        WHERE module IN ('giamsat', 'giamsat_server', 'canhbao_server');

    -- 3. Quyền Dữ liệu hệ thống, gán cho owner
    INSERT INTO tbl_permissions (code, resource, action, module, description)
        VALUES ('system_data.manage', 'system_data', 'manage', 'anninh', 'Dữ liệu hệ thống: nhóm, ghi chú xử lý cảnh báo')
        ON CONFLICT (code) DO NOTHING;
    INSERT INTO tbl_role_permissions (role_id, permission_id)
        SELECT r.id, p.id FROM tbl_roles r, tbl_permissions p
        WHERE r.code = 'owner' AND p.code = 'system_data.manage'
        ON CONFLICT DO NOTHING;

    -- 4. Mô tả (chỉ đổi nếu còn là mô tả mặc định cũ)
    UPDATE tbl_permissions SET description = 'Điểm giám sát'
        WHERE code = 'checkpoint.manage' AND description = 'Điểm giám sát, dữ liệu hệ thống (địa điểm, lịch)';
    UPDATE tbl_roles SET description = 'Mọi quyền trừ vai trò, cấu hình CSDL và dữ liệu hệ thống'
        WHERE code = 'admin' AND description = 'Mọi quyền trừ vai trò và cấu hình CSDL';
    UPDATE tbl_roles SET description = 'Tất cả quyền, gồm vai trò, cấu hình CSDL và dữ liệu hệ thống'
        WHERE code = 'owner' AND description = 'Tất cả quyền, gồm vai trò và cấu hình CSDL';

    -- 5. Lịch sử migrate: ghi nhận V001, V002 bản mới; V003, V004 không còn
    UPDATE tbl_schema_versions SET checksum = v001_new WHERE module = 'anninh_xuly' AND version = 1;
    UPDATE tbl_schema_versions SET checksum = v002_new WHERE module = 'anninh_xuly' AND version = 2;
    DELETE FROM tbl_schema_versions WHERE module = 'anninh_xuly' AND version IN (3, 4);

    RAISE NOTICE 'Xong: CSDL đã khớp với phần mềm mới.';
END $$;
