-- Chạy MỘT lần cho CSDL đã chạy V002 cũ (17 quyền) để có bộ quyền mới trong V002 (22 quyền).
-- Giữ nguyên dữ liệu, tài khoản và vai trò tự tạo. CSDL tạo mới không cần file này.
-- Sau khi chạy phải dùng bản phần mềm mới build: bản cũ sẽ báo sai checksum V002.
-- Chạy:  psql -h <máy chủ> -U postgres -d dbstmanninh -v ON_ERROR_STOP=1 -f update_rbac.sql

\encoding UTF8
BEGIN;

DO $$ BEGIN
  IF NOT EXISTS (SELECT 1 FROM tbl_schema_versions WHERE module = 'anninh_xuly' AND version = 2) THEN
    RAISE EXCEPTION 'CSDL này chưa chạy V002 (module anninh_xuly): không cần cập nhật, dừng.';
  END IF;
END $$;

-- 4. Quyền: đúng các mã phần mềm kiểm tra
INSERT INTO tbl_permissions (code, resource, action, module, description) VALUES
 ('user.manage',            'user',              'manage', 'common',         'Quản trị người dùng, vai trò'),
 ('system.option',          'system',            'option',     'common',     'Tùy chọn hệ thống'),
 ('system.connection',      'system',            'connection', 'giamsat_server', 'Cấu hình CSDL, danh mục máy xử lý'),
 ('notify.manage',          'notify',            'manage', 'giamsat',        'Cài đặt Email / SMS / Zalo, người nhận cảnh báo'),
 ('system_log.view',        'system_log',        'view',   'giamsat',        'Báo cáo nhật ký hệ thống'),
 ('checkpoint.manage',      'checkpoint',        'manage', 'giamsat',        'Điểm giám sát, dữ liệu hệ thống (địa điểm, lịch)'),
 ('device_alert_report.view', 'device_alert_report', 'view', 'canhbao',      'Báo cáo cảnh báo thiết bị'),
 ('device.manage',          'device',            'manage', 'canhbao',        'Khai báo bộ IO, tủ kỹ thuật, máy tính giám sát'),
 ('employee.view',          'employee',          'view',   'giamsat',        'Xem dữ liệu người / xe'),
 ('employee.create',        'employee',          'create', 'giamsat',        'Thêm người / xe'),
 ('employee.update',        'employee',          'update', 'giamsat',        'Sửa người / xe'),
 ('employee.delete',        'employee',          'delete', 'giamsat',        'Xóa người / xe'),
 ('event_report.view',      'event_report',      'view',   'giamsat',        'Xem báo cáo sự kiện, báo cáo cập nhật'),
 ('event_report.update',    'event_report',      'update', 'giamsat',        'Xử lý cảnh báo, sửa sự kiện'),
 ('event_report.delete',    'event_report',      'delete', 'giamsat',        'Xóa sự kiện'),
 ('thumbnail_report.view',  'thumbnail_report',  'view',   'giamsat',        'Xem báo cáo ảnh'),
 ('match_report.view',      'match_report',      'view',   'giamsat',        'Xem báo cáo đối chiếu'),
 ('statistics_report.view', 'statistics_report', 'view',   'giamsat',        'Xem báo cáo thống kê (ngày, tuần, tháng, quý, năm, biển số)'),
 ('alert.view',             'alert',             'view',   'giamsat',        'Nhận cảnh báo trực tiếp (báo cáo cập nhật, trạng thái thiết bị, âm thanh)'),
 ('report.export',          'report',            'export', 'giamsat',        'Xuất dữ liệu: Excel, PDF, in báo cáo / danh sách'),
 ('video.view',             'video',             'view',   'giamsat',        'Xem video ghi hình, camera trực tiếp'),
 ('camera.manage',          'camera',            'manage', 'giamsat_server', 'Thiết lập camera, bộ IO, loa (CMS-AIS)')
ON CONFLICT (code) DO NOTHING;


-- Vai trò tự tạo: đổi quyền cũ sang mã mới tương ứng
INSERT INTO tbl_role_permissions (role_id, permission_id)
SELECT rp.role_id, n.id
FROM tbl_role_permissions rp
JOIN tbl_permissions o ON o.id = rp.permission_id
JOIN (VALUES ('system.manage', 'system.option'), ('system.manage', 'system.connection'), ('system.manage', 'notify.manage'),
             ('log_report.view', 'system_log.view'), ('log_report.view', 'device_alert_report.view'),
             ('employee.update', 'checkpoint.manage')) m(old_code, new_code) ON m.old_code = o.code
JOIN tbl_permissions n ON n.code = m.new_code
ON CONFLICT DO NOTHING;

-- Vai trò mặc định: đặt lại đúng bộ quyền mới
DELETE FROM tbl_role_permissions WHERE role_id IN
    (SELECT id FROM tbl_roles WHERE code IN ('khaithac', 'caidat', 'sudung', 'chixem', 'nhancanhbao', 'canhbao'));

-- Đổi tên vai trò (chỉ khi còn tên mặc định cũ)
UPDATE tbl_roles SET name = 'Quản lý khai thác' WHERE code = 'khaithac' AND name = 'Khai thác';
UPDATE tbl_roles SET name = 'Trực ban'          WHERE code = 'sudung'   AND name = 'Sử dụng';
UPDATE tbl_roles SET name = 'Giám sát thiết bị' WHERE code = 'canhbao'  AND name = 'Cảnh báo';

-- 5. Vai trò mặc định
INSERT INTO tbl_roles (code, name, description, is_system, module) VALUES
 ('admin',       'Quản trị hệ thống', 'Toàn quyền',                                                                                     true,  'common'),
 ('khaithac',    'Quản lý khai thác', 'Quản lý dữ liệu người / xe, điểm giám sát; xử lý, xóa sự kiện; mọi báo cáo, xuất dữ liệu',        false, 'giamsat'),
 ('caidat',      'Cài đặt',           'Cấu hình CSDL, máy xử lý, camera; tùy chọn, thông báo; khai báo người / xe, điểm giám sát',   false, 'giamsat'),
 ('sudung',      'Trực ban',          'Nhận và xử lý cảnh báo, xem báo cáo và video; không xuất, không xóa, không khai báo dữ liệu',  false, 'giamsat'),
 ('chixem',      'Chỉ xem',           'Xem báo cáo, dữ liệu, video và nhận cảnh báo; không sửa, xóa, xuất dữ liệu',                  false, 'giamsat'),
 ('nhancanhbao', 'Chỉ nhận cảnh báo', 'Chỉ màn hình cảnh báo trực tiếp (báo cáo cập nhật, trạng thái thiết bị)',                     false, 'giamsat'),
 ('canhbao',     'Giám sát thiết bị', 'Báo cáo cảnh báo thiết bị, khai báo thiết bị, tùy chọn (phần mềm Cảnh báo)',                  false, 'canhbao')
ON CONFLICT (code) DO NOTHING;

-- 6. Quyền của vai trò mặc định (admin: mọi quyền)
INSERT INTO tbl_role_permissions (role_id, permission_id)
SELECT r.id, p.id
FROM tbl_roles r
JOIN tbl_permissions p ON r.code = 'admin'
   OR (r.code, p.code) IN (
        ('khaithac', 'alert.view'), ('khaithac', 'video.view'),
        ('khaithac', 'employee.view'), ('khaithac', 'employee.create'), ('khaithac', 'employee.update'), ('khaithac', 'employee.delete'),
        ('khaithac', 'checkpoint.manage'),
        ('khaithac', 'event_report.view'), ('khaithac', 'event_report.update'), ('khaithac', 'event_report.delete'),
        ('khaithac', 'thumbnail_report.view'), ('khaithac', 'match_report.view'), ('khaithac', 'statistics_report.view'),
        ('khaithac', 'report.export'), ('khaithac', 'system.option'), ('khaithac', 'notify.manage'), ('khaithac', 'system_log.view'),

        ('caidat', 'alert.view'), ('caidat', 'video.view'),
        ('caidat', 'employee.view'), ('caidat', 'employee.create'), ('caidat', 'employee.update'), ('caidat', 'employee.delete'),
        ('caidat', 'checkpoint.manage'), ('caidat', 'system.option'), ('caidat', 'notify.manage'), ('caidat', 'system.connection'),
        ('caidat', 'camera.manage'), ('caidat', 'system_log.view'),

        ('sudung', 'alert.view'), ('sudung', 'video.view'), ('sudung', 'employee.view'),
        ('sudung', 'event_report.view'), ('sudung', 'event_report.update'),
        ('sudung', 'thumbnail_report.view'), ('sudung', 'match_report.view'), ('sudung', 'statistics_report.view'),

        ('chixem', 'alert.view'), ('chixem', 'video.view'), ('chixem', 'employee.view'),
        ('chixem', 'event_report.view'), ('chixem', 'thumbnail_report.view'), ('chixem', 'match_report.view'), ('chixem', 'statistics_report.view'),

        ('nhancanhbao', 'alert.view'),

        ('canhbao', 'system.option'), ('canhbao', 'device_alert_report.view'), ('canhbao', 'device.manage'))
ON CONFLICT DO NOTHING;

-- Bỏ quyền cũ (tự gỡ khỏi các vai trò)
DELETE FROM tbl_permissions WHERE code IN ('system.manage', 'log_report.view');
UPDATE tbl_permissions SET description = 'Thiết lập camera, bộ IO, loa (CMS-AIS)' WHERE code = 'camera.manage';

-- Khớp checksum với file V002 mới
UPDATE tbl_schema_versions SET checksum = 'b12af524aa7d576e966263d920d385fe8c3220df5dc4309d132f015bd5b4b533' WHERE module = 'anninh_xuly' AND version = 2;

COMMIT;

SELECT r.code, r.name, count(rp.permission_id) AS so_quyen
FROM tbl_roles r LEFT JOIN tbl_role_permissions rp ON rp.role_id = r.id
GROUP BY r.id ORDER BY r.id;
