-- V002: DỮ LIỆU KHỞI TẠO hệ thống STM An Ninh. Chạy sau V001__initial_schema.sql (cấu trúc).
--
-- Chỉ gồm dữ liệu hệ thống cần để phần mềm chạy được:
--   * một dòng cấu hình (tbl_options, tbl_company_infos, tbl_notify_settings; giá trị theo mặc định của cột)
--   * danh mục: loại sự kiện camera AI, mẫu bộ IO
--   * phân quyền: 17 quyền, 7 vai trò mặc định và quyền của từng vai trò
--   * tài khoản quản trị admin / 123456 (đổi ngay sau khi cài đặt)
-- Không có dữ liệu mẫu (camera, người, xe, thiết bị...): người dùng tự khai báo trong phần mềm.
--
-- Chạy lại an toàn: chỉ thêm khi chưa có, không ghi đè cấu hình / phân quyền đã chỉnh.
-- Không sửa file đã phát hành (Migrator kiểm checksum): bổ sung dữ liệu sau này đặt ở file Vxxx__*.sql mới.

-- 1. Cấu hình: một dòng, giá trị lấy theo mặc định của cột
INSERT INTO tbl_options (id) VALUES (0) ON CONFLICT (id) DO NOTHING;
INSERT INTO tbl_company_infos (id) VALUES (0) ON CONFLICT (id) DO NOTHING;
INSERT INTO tbl_notify_settings (id) VALUES (0) ON CONFLICT (id) DO NOTHING;

-- 2. Loại sự kiện camera AI
INSERT INTO tbl_event_types (code, key_name, display_name, extra_fields) VALUES
 (1, 'fire_smoke',      'Khói lửa',          NULL),
 (2, 'crowd',           'Đám đông',          'person_count'),
 (3, 'restricted_area', 'Xâm nhập vùng cấm', NULL),
 (4, 'fight',           'Đánh nhau',         'ai_person_response_json, rec_crop_image'),
 (5, 'fall',            'Ngã',               'left_angle, right_angle, limit_angle'),
 (6, 'weapon',          'Vũ khí',            'weapon_algorithm, matched_person_coordinates'),
 (7, 'camera_tamper',   'Camera bị che',     NULL)
ON CONFLICT (code) DO NOTHING;

-- 3. Mẫu bộ IO số Advantech ADAM dùng Modbus (thông số theo bảng Modbus mapping của Advantech):
--    đầu vào từ 00001, đầu ra (relay / DO) từ 00017, đọc coil (FC01).
--    Chỉ gồm loại có đầu vào (điểm báo động); loại chỉ có đầu ra (ADAM-6256/6260/4060/4068/4168...) khai báo tay.
--    Dòng ADAM-4000 (RS-485): chuyển giao thức sang Modbus RTU bằng ADAM Utility, địa chỉ thiết bị mặc định 1.
INSERT INTO tbl_io_module_types (model, connection_type, port, baud_rate, di_address, di_mode, di_count, do_address, do_count, note, sort_order) VALUES
 -- Modbus TCP (mạng)
 ('Adam-6060', 'tcp',    502, 9600, 1, 1, 6,  17, 6, '6 DI, 6 relay',                     10),
 ('Adam-6066', 'tcp',    502, 9600, 1, 1, 6,  17, 6, '6 DI, 6 relay công suất',           20),
 ('Adam-6050', 'tcp',    502, 9600, 1, 1, 12, 17, 6, '12 DI, 6 DO',                       30),
 ('Adam-6051', 'tcp',    502, 9600, 1, 1, 12, 17, 2, '12 DI (2 kênh đếm), 2 DO',          35),
 ('Adam-6052', 'tcp',    502, 9600, 1, 1, 8,  17, 8, '8 DI, 8 DO',                        40),
 ('Adam-6250', 'tcp',    502, 9600, 1, 1, 8,  17, 7, '8 DI, 7 DO',                        50),
 ('Adam-6251', 'tcp',    502, 9600, 1, 1, 16, 17, 0, '16 DI',                             60),
 ('Adam-6266', 'tcp',    502, 9600, 1, 1, 4,  17, 4, '4 DI, 4 relay',                     70),
 ('Adam-6050W', 'tcp',    502, 9600, 1, 1, 12, 17, 6, '12 DI, 6 DO (không dây)',           80),
 ('Adam-6051W', 'tcp',    502, 9600, 1, 1, 12, 17, 2, '12 DI, 2 DO (không dây)',           82),
 ('Adam-6055',  'tcp',    502, 9600, 1, 1, 18, 17, 0, '18 DI',                             84),
 ('Adam-6060W', 'tcp',    502, 9600, 1, 1, 6,  17, 6, '6 DI, 6 relay (không dây)',         86),
 ('Adam-6024',  'tcp',    502, 9600, 1, 1, 2,  17, 2, '2 DI, 2 DO (kèm analog)',           88),
 -- Module ADAM-5000 cắm trong bộ điều khiển ADAM-5000/TCP; địa chỉ theo khe 0 (khe n: cộng thêm 16 x n)
 ('Adam-5050',  'tcp',    502, 9600, 1, 1, 8,  9,  8, '5000/TCP khe 0: 8 DI + 8 DO (switch)', 90),
 ('Adam-5051',  'tcp',    502, 9600, 1, 1, 16, 17, 0, '5000/TCP khe 0: 16 DI',             92),
 ('Adam-5052',  'tcp',    502, 9600, 1, 1, 8,  17, 0, '5000/TCP khe 0: 8 DI',              94),
 ('Adam-5055',  'tcp',    502, 9600, 1, 1, 8,  9,  8, '5000/TCP khe 0: 8 DI + 8 DO',       96),
 -- Modbus RTU (RS-485 qua cổng COM)
 ('Adam-4050', 'serial', 502, 9600, 1, 1, 7,  17, 8, '7 DI, 8 DO (RS-485)',               110),
 ('Adam-4051', 'serial', 502, 9600, 1, 1, 16, 17, 0, '16 DI (RS-485)',                    120),
 ('Adam-4052',  'serial', 502, 9600, 1, 1, 8,  17, 0, '8 DI (RS-485)',                     122),
 ('Adam-4053',  'serial', 502, 9600, 1, 1, 16, 17, 0, '16 DI (RS-485)',                    124),
 ('Adam-4055', 'serial', 502, 9600, 1, 1, 8,  17, 8, '8 DI, 8 DO (RS-485)',               130),
 ('Adam-4150', 'serial', 502, 9600, 1, 1, 7,  17, 8, '7 DI, 8 DO (RS-485)',               140)
ON CONFLICT (model) DO NOTHING;

-- 4. Quyền: đúng các mã phần mềm kiểm tra
INSERT INTO tbl_permissions (code, resource, action, module, description) VALUES
 ('user.manage',            'user',              'manage', 'common',         'Quản trị người dùng, vai trò'),
 ('system.manage',          'system',            'manage', 'common',         'Tùy chọn hệ thống, cấu hình'),
 ('log_report.view',        'log_report',        'view',   'common',         'Báo cáo nhật ký, báo cáo cảnh báo thiết bị'),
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
 ('camera.manage',          'camera',            'manage', 'giamsat_server', 'Thiết lập camera (CMS-AIS)')
ON CONFLICT (code) DO NOTHING;

-- 5. Vai trò mặc định
INSERT INTO tbl_roles (code, name, description, is_system, module) VALUES
 ('admin',       'Quản trị hệ thống', 'Toàn quyền',                                                                                     true,  'common'),
 ('khaithac',    'Khai thác',         'Khai thác giám sát: dữ liệu, báo cáo, video, tùy chọn',                                          false, 'giamsat'),
 ('caidat',      'Cài đặt',           'Cấu hình hệ thống, khai báo dữ liệu người / xe, báo cáo nhật ký',                                false, 'giamsat'),
 ('sudung',      'Sử dụng',           'Nhận và xử lý cảnh báo, xem báo cáo và video; không xuất, không xóa, không khai báo dữ liệu',   false, 'giamsat'),
 ('chixem',      'Chỉ xem',           'Xem báo cáo, dữ liệu, video và nhận cảnh báo; không sửa, xóa, xuất dữ liệu',                     false, 'giamsat'),
 ('nhancanhbao', 'Chỉ nhận cảnh báo', 'Chỉ màn hình cảnh báo trực tiếp (báo cáo cập nhật, trạng thái thiết bị)',                       false, 'giamsat'),
 ('canhbao',     'Cảnh báo',          'Vận hành cảnh báo thiết bị: tùy chọn, báo cáo cảnh báo',                                         false, 'canhbao')
ON CONFLICT (code) DO NOTHING;

-- 6. Quyền của vai trò mặc định (admin: mọi quyền)
INSERT INTO tbl_role_permissions (role_id, permission_id)
SELECT r.id, p.id
FROM tbl_roles r
JOIN tbl_permissions p ON r.code = 'admin'
   OR (r.code = 'khaithac' AND (p.module = 'giamsat' OR p.code IN ('system.manage', 'log_report.view')))
   OR (r.code, p.code) IN (
        ('caidat', 'system.manage'), ('caidat', 'log_report.view'), ('caidat', 'alert.view'),
        ('caidat', 'employee.view'), ('caidat', 'employee.create'), ('caidat', 'employee.update'), ('caidat', 'employee.delete'),

        ('sudung', 'alert.view'), ('sudung', 'video.view'), ('sudung', 'employee.view'),
        ('sudung', 'event_report.view'), ('sudung', 'event_report.update'),
        ('sudung', 'thumbnail_report.view'), ('sudung', 'match_report.view'), ('sudung', 'statistics_report.view'),

        ('chixem', 'alert.view'), ('chixem', 'video.view'), ('chixem', 'employee.view'), ('chixem', 'log_report.view'),
        ('chixem', 'event_report.view'), ('chixem', 'thumbnail_report.view'), ('chixem', 'match_report.view'), ('chixem', 'statistics_report.view'),

        ('nhancanhbao', 'alert.view'),

        ('canhbao', 'system.manage'), ('canhbao', 'log_report.view'))
ON CONFLICT DO NOTHING;

-- 7. Tài khoản quản trị: admin / 123456 (băm PBKDF2). Đổi mật khẩu ngay sau khi cài đặt.
INSERT INTO tbl_users (name, login, password, description) VALUES
 ('Quản trị viên', 'admin', 'pbkdf2$sha256$210000$SZ+dQwqnTNLEyDz3PMNqWw==$7AhVDMGvDQPjlwBNR+LjiPfVIyB5wDtgZ6p2Xxwx7Tw=', 'Tài khoản quản trị hệ thống')
ON CONFLICT (login) DO NOTHING;

INSERT INTO tbl_user_roles (user_id, role_id)
SELECT u.id, r.id FROM tbl_users u JOIN tbl_roles r ON r.code = 'admin'
WHERE u.login = 'admin'
  AND NOT EXISTS (SELECT 1 FROM tbl_user_roles x WHERE x.user_id = u.id);
