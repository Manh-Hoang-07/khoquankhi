-- Du lieu RBAC mac dinh cho cac ung dung STM (quyen, vai tro, tai khoan). Chay SAU 01_rbac.sql.
--
-- Dung cho ca hai truong hop:
--   * DB moi            : tao_db.ps1 tu nap file nay.
--   * DB dang chay      : psql -f 05_rbac_seed.sql  (tu them cot module neu thieu)
-- Chay lai nhieu lan van an toan.
--
-- CANH BAO: file nay XOA SACH nguoi dung, vai tro, quyen hien co roi tao lai bo mac dinh.
--   Quyen (17)  : xem cot module trong 01_rbac.sql
--   Vai tro     : admin (toan quyen), khaithac (khai thac/client giam sat), canhbao (canh bao),
--                 vai tro mau cua khai thac: caidat, sudung, chixem, nhancanhbao (khong co tai khoan, gan khi tao nguoi dung)
--   Giong KhaiThac Data/Migrations/V004__permission_levels.sql va Avigilon V007 (statistics_report.view).
--   Tai khoan   : admin, khaithac, canhbao - mat khau deu la 123456 (nen doi sau khi cai dat)
-- login la chu thuong (admin, khaithac, canhbao); mat khau luu dang bam PBKDF2 (app C# va web dung chung).

BEGIN;

-- 0. Cot module (DB tao tu ban cu chua co) ---------------------------------------------
ALTER TABLE tbl_permissions ADD COLUMN IF NOT EXISTS module varchar(50) NOT NULL DEFAULT 'common';
ALTER TABLE tbl_roles       ADD COLUMN IF NOT EXISTS module varchar(50) NOT NULL DEFAULT 'common';

-- 1. Xoa du lieu cu --------------------------------------------------------------------
DELETE FROM tbl_user_roles;
DELETE FROM tbl_users;
DELETE FROM tbl_roles;

-- 2. Bo quyen ----------------------------------------------------------------------------
INSERT INTO tbl_permissions (code, resource, action, module, description) VALUES
 ('user.manage',           'user',             'manage', 'common',         'Quan tri nguoi dung / vai tro'),
 ('system.manage',         'system',           'manage', 'common',         'Tuy chon he thong, cau hinh'),
 ('log_report.view',       'log_report',       'view',   'common',         'Bao cao log / bao cao canh bao'),
 ('employee.view',         'employee',         'view',   'giamsat',        'Xem du lieu nguoi/xe, menu Du lieu'),
 ('employee.create',       'employee',         'create', 'giamsat',        'Them nguoi/xe'),
 ('employee.update',       'employee',         'update', 'giamsat',        'Sua nguoi/xe'),
 ('employee.delete',       'employee',         'delete', 'giamsat',        'Xoa nguoi/xe'),
 ('event_report.view',     'event_report',     'view',   'giamsat',        'Xem bao cao su kien, bao cao cap nhat'),
 ('event_report.update',   'event_report',     'update', 'giamsat',        'Xu ly canh bao / sua su kien'),
 ('event_report.delete',   'event_report',     'delete', 'giamsat',        'Xoa su kien'),
 ('thumbnail_report.view', 'thumbnail_report', 'view',   'giamsat',        'Xem bao cao anh'),
 ('match_report.view',     'match_report',     'view',   'giamsat',        'Xem bao cao doi chieu'),
 ('statistics_report.view','statistics_report','view',   'giamsat',        'Xem bao cao thong ke (theo ngay, tuan, thang, quy, nam, bien so)'),
 ('alert.view',            'alert',            'view',   'giamsat',        'Nhan canh bao truc tiep (bao cao cap nhat, trang thai thiet bi, am thanh)'),
 ('report.export',         'report',           'export', 'giamsat',        'Xuat du lieu: Excel, PDF, in bao cao / danh sach'),
 ('video.view',            'video',            'view',   'giamsat',        'Xem video ghi hinh, camera truc tiep'),
 ('camera.manage',         'camera',           'manage', 'giamsat_server', 'Thiet lap camera (server giam sat)')
ON CONFLICT (code) DO UPDATE
   SET resource = EXCLUDED.resource, action = EXCLUDED.action,
       module = EXCLUDED.module, description = EXCLUDED.description;

-- xoa moi quyen cu khong thuoc bo tren
DELETE FROM tbl_permissions WHERE code NOT IN
 ('user.manage','system.manage','log_report.view',
  'employee.view','employee.create','employee.update','employee.delete',
  'event_report.view','event_report.update','event_report.delete',
  'thumbnail_report.view','match_report.view','statistics_report.view',
  'alert.view','report.export','video.view',
  'camera.manage');

-- 3. Vai tro --------------------------------------------------------------------------------
INSERT INTO tbl_roles (code, name, description, is_system, module) VALUES
 ('admin',    'Quản trị hệ thống', 'Toàn quyền',                                              true,  'common'),
 ('khaithac', 'Khai thác',         'Khai thác giám sát (client): dữ liệu, báo cáo, tùy chọn', false, 'giamsat'),
 ('canhbao',  'Cảnh báo',          'Vận hành cảnh báo: tùy chọn, báo cáo cảnh báo',          false, 'canhbao'),
 ('caidat',      'Cài đặt',           'Cấu hình hệ thống, khai báo dữ liệu người/xe/điểm giám sát, báo cáo log',                   false, 'giamsat'),
 ('sudung',      'Sử dụng',           'Nhận và xử lý cảnh báo, xem báo cáo và video; không xuất, không xóa, không khai báo dữ liệu', false, 'giamsat'),
 ('chixem',      'Chỉ xem',           'Xem báo cáo, dữ liệu, video và nhận cảnh báo; không sửa, xóa, xuất dữ liệu',              false, 'giamsat'),
 ('nhancanhbao', 'Chỉ nhận cảnh báo', 'Chỉ màn hình cảnh báo trực tiếp (Báo cáo cập nhật, trạng thái thiết bị)',                false, 'giamsat');

-- admin: toan bo quyen
INSERT INTO tbl_role_permissions (role_id, permission_id)
SELECT r.id, p.id FROM tbl_roles r CROSS JOIN tbl_permissions p WHERE r.code = 'admin';

-- khaithac: toan bo quyen giam sat + tuy chon + bao cao log (khong quan tri nguoi dung, khong thiet lap camera)
INSERT INTO tbl_role_permissions (role_id, permission_id)
SELECT r.id, p.id FROM tbl_roles r JOIN tbl_permissions p
  ON p.module = 'giamsat' OR p.code IN ('system.manage', 'log_report.view')
WHERE r.code = 'khaithac';

-- canhbao: tuy chon + bao cao canh bao
INSERT INTO tbl_role_permissions (role_id, permission_id)
SELECT r.id, p.id FROM tbl_roles r JOIN tbl_permissions p
  ON p.code IN ('system.manage', 'log_report.view')
WHERE r.code = 'canhbao';

-- vai tro mau cua khai thac (phan quyen nhieu cap)
INSERT INTO tbl_role_permissions (role_id, permission_id)
SELECT r.id, p.id
FROM tbl_roles r
JOIN (VALUES
  ('caidat', 'system.manage'), ('caidat', 'log_report.view'), ('caidat', 'alert.view'),
  ('caidat', 'employee.view'), ('caidat', 'employee.create'), ('caidat', 'employee.update'), ('caidat', 'employee.delete'),

  ('sudung', 'alert.view'), ('sudung', 'video.view'),
  ('sudung', 'event_report.view'), ('sudung', 'event_report.update'),
  ('sudung', 'thumbnail_report.view'), ('sudung', 'match_report.view'), ('sudung', 'employee.view'),

  ('chixem', 'alert.view'), ('chixem', 'video.view'),
  ('chixem', 'event_report.view'), ('chixem', 'thumbnail_report.view'), ('chixem', 'match_report.view'),
  ('chixem', 'employee.view'), ('chixem', 'log_report.view'),

  ('nhancanhbao', 'alert.view')
) AS m (role_code, perm_code) ON m.role_code = r.code
JOIN tbl_permissions p ON p.code = m.perm_code;

-- 4. Tai khoan (mat khau 123456, luu dang bam PBKDF2; doi mat khau ngay sau khi cai dat) ----------------
WITH u AS (
  INSERT INTO tbl_users (name, login, password, description) VALUES
   ('Quản trị viên', 'admin',                   'pbkdf2$sha256$210000$SZ+dQwqnTNLEyDz3PMNqWw==$7AhVDMGvDQPjlwBNR+LjiPfVIyB5wDtgZ6p2Xxwx7Tw=', 'Tài khoản quản trị (admin)'),
   ('Khai thác',     'khaithac',                'pbkdf2$sha256$210000$SZ+dQwqnTNLEyDz3PMNqWw==$7AhVDMGvDQPjlwBNR+LjiPfVIyB5wDtgZ6p2Xxwx7Tw=', 'Tài khoản khai thác (khaithac)'),
   ('Cảnh báo',      'canhbao',                'pbkdf2$sha256$210000$SZ+dQwqnTNLEyDz3PMNqWw==$7AhVDMGvDQPjlwBNR+LjiPfVIyB5wDtgZ6p2Xxwx7Tw=', 'Tài khoản cảnh báo (canhbao)')
  RETURNING id, login
)
INSERT INTO tbl_user_roles (user_id, role_id)
SELECT u.id, r.id
FROM u JOIN tbl_roles r ON r.code = CASE u.login
        WHEN 'admin'                    THEN 'admin'
        WHEN 'khaithac'                 THEN 'khaithac'
        WHEN 'canhbao'                  THEN 'canhbao' END;

-- 5. Kiem tra: admin = 17 quyen, khaithac = 15, canhbao = 2 (vai tro mau khong co tai khoan nen khong hien) -----------------------------------------
SELECT u.name, r.code AS vai_tro, count(rp.permission_id) AS so_quyen
FROM tbl_users u
JOIN tbl_user_roles ur ON ur.user_id = u.id
JOIN tbl_roles r ON r.id = ur.role_id
LEFT JOIN tbl_role_permissions rp ON rp.role_id = r.id
GROUP BY u.id, u.name, r.code ORDER BY u.id;

COMMIT;
