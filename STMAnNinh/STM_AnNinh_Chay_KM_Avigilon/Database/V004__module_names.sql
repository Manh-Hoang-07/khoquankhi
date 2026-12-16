-- Đồng nhất tên module của quyền và vai trò với tên module phần mềm ghi vào tbl_logs:
--   common = mọi phần mềm; <sản phẩm> = cả hai app của sản phẩm; <sản phẩm>_xuly / <sản phẩm>_khaithac = riêng một app.
-- Chỉ đổi giá trị cột module; mã quyền, mã vai trò và quyền của từng vai trò giữ nguyên.
-- Không đụng tbl_schema_versions.module (khóa lịch sử migrate).
-- Phần mềm bản cũ lọc quyền, vai trò theo tên cũ: cần cập nhật các phần mềm trước hoặc cùng lúc với khi script này chạy.

UPDATE tbl_permissions SET module = CASE module
        WHEN 'giamsat'        THEN 'anninh'
        WHEN 'giamsat_server' THEN 'anninh_xuly'
        WHEN 'canhbao_server' THEN 'canhbao_xuly'
    END
WHERE module IN ('giamsat', 'giamsat_server', 'canhbao_server');

UPDATE tbl_roles SET module = CASE module
        WHEN 'giamsat'        THEN 'anninh'
        WHEN 'giamsat_server' THEN 'anninh_xuly'
        WHEN 'canhbao_server' THEN 'canhbao_xuly'
    END
WHERE module IN ('giamsat', 'giamsat_server', 'canhbao_server');
