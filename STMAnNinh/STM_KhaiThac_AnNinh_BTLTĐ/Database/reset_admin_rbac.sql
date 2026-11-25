-- Tạo lại bộ quyền + vai trò admin + tài khoản admin cho STM_KhaiThac_AnNinh.
--   Tài khoản: admin / 123456
-- XÓA SẠCH dữ liệu RBAC cũ (mọi người dùng, vai trò, quyền không thuộc bộ mới) rồi tạo lại.
-- Sau khi chạy chỉ còn: 12 quyền, vai trò admin, tài khoản admin. Chạy lại nhiều lần vẫn an toàn.
-- Chỉ chạy khi chắc chắn muốn bỏ hết tài khoản và vai trò hiện có.
--
-- Giá trị login/mật khẩu bên dưới là bản mã hóa đúng như ứng dụng lưu
-- (CryptorEngine, khóa "STM - 2011 - 1"; cột web_* dùng AES của NodeJSWebEncrypt).

BEGIN;

-- 0. Xóa dữ liệu cũ: gán vai trò, người dùng, vai trò (giữ lại vai trò admin để tạo lại bên dưới)
DELETE FROM tbl_user_roles;
DELETE FROM tbl_users;
DELETE FROM tbl_roles WHERE code <> 'admin';

-- 1. Bộ quyền (12 quyền ứng dụng thực sự kiểm tra) ---------------------------------
INSERT INTO tbl_permissions (code, resource, action, description) VALUES
 ('user.manage',           'user',             'manage', 'Quan tri nguoi dung / vai tro'),
 ('system.manage',         'system',           'manage', 'Tuy chon he thong, cau hinh'),
 ('log_report.view',       'log_report',       'view',   'Bao cao log he thong'),
 ('employee.view',         'employee',         'view',   'Xem du lieu nguoi/xe, menu Du lieu'),
 ('employee.create',       'employee',         'create', 'Them nguoi/xe'),
 ('employee.update',       'employee',         'update', 'Sua nguoi/xe'),
 ('employee.delete',       'employee',         'delete', 'Xoa nguoi/xe'),
 ('event_report.view',     'event_report',     'view',   'Xem bao cao su kien, bao cao cap nhat'),
 ('event_report.update',   'event_report',     'update', 'Xu ly canh bao / sua su kien'),
 ('event_report.delete',   'event_report',     'delete', 'Xoa su kien'),
 ('thumbnail_report.view', 'thumbnail_report', 'view',   'Xem bao cao anh'),
 ('match_report.view',     'match_report',     'view',   'Xem bao cao doi chieu')
ON CONFLICT (code) DO UPDATE
   SET resource = EXCLUDED.resource, action = EXCLUDED.action, description = EXCLUDED.description;

-- xóa mọi quyền cũ không thuộc bộ 12 quyền trên (kể cả quyền thừa như statistic_report.view, web_report.view...)
DELETE FROM tbl_permissions WHERE code NOT IN
 ('user.manage','system.manage','log_report.view',
  'employee.view','employee.create','employee.update','employee.delete',
  'event_report.view','event_report.update','event_report.delete',
  'thumbnail_report.view','match_report.view');

-- 2. Vai trò admin (hệ thống, không xóa được) + toàn bộ quyền ------------------------
INSERT INTO tbl_roles (code, name, description, is_system)
VALUES ('admin', 'Quản trị hệ thống', 'Toàn quyền', true)
ON CONFLICT (code) DO UPDATE
   SET name = EXCLUDED.name, description = EXCLUDED.description, is_system = true;

DELETE FROM tbl_role_permissions WHERE role_id = (SELECT id FROM tbl_roles WHERE code = 'admin');
INSERT INTO tbl_role_permissions (role_id, permission_id)
SELECT r.id, p.id FROM tbl_roles r CROSS JOIN tbl_permissions p WHERE r.code = 'admin';

-- 3. Tài khoản admin / 123456 (xóa bản cũ nếu có rồi tạo lại) --------------------------
DELETE FROM tbl_users
 WHERE login = '6uRO5VyzSfY='            -- "admin"
    OR web_login = 'qyHKsTv73l3SeD3eGfNseQ==';

WITH u AS (
  INSERT INTO tbl_users (name, login, password_hash, description, web_login, web_password_hash)
  VALUES ('Quản trị viên', '6uRO5VyzSfY=', 'IUDD2dMFHhQ=', 'Tài khoản quản trị',
          'qyHKsTv73l3SeD3eGfNseQ==', '2zU98UgrW3rPC/4PZbkBMw==')
  RETURNING id
)
INSERT INTO tbl_user_roles (user_id, role_id)
SELECT u.id, r.id FROM u, tbl_roles r WHERE r.code = 'admin';

-- 4. Kiểm tra: admin phải có đủ 12 quyền -------------------------------------------
SELECT u.id AS user_id, u.name, r.code AS role, count(rp.permission_id) AS so_quyen
FROM tbl_users u
JOIN tbl_user_roles ur ON ur.user_id = u.id
JOIN tbl_roles r ON r.id = ur.role_id
LEFT JOIN tbl_role_permissions rp ON rp.role_id = r.id
WHERE u.login = '6uRO5VyzSfY='
GROUP BY u.id, u.name, r.code;

COMMIT;
