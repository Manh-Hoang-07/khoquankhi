-- Du lieu RBAC mac dinh cho cac ung dung STM (quyen, vai tro, tai khoan). Chay SAU 01_rbac.sql.
--
-- Dung cho ca hai truong hop:
--   * DB moi            : tao_db.ps1 tu nap file nay.
--   * DB dang chay      : psql -f 05_rbac_seed.sql  (tu them cot module neu thieu)
-- Chay lai nhieu lan van an toan.
--
-- CANH BAO: file nay XOA SACH nguoi dung, vai tro, quyen hien co roi tao lai bo mac dinh.
--   Quyen (13)  : xem cot module trong 01_rbac.sql
--   Vai tro     : admin (toan quyen), khaithac (khai thac/client giam sat), canhbao (canh bao)
--   Tai khoan   : admin, khaithac, canhbao - mat khau deu la 123456 (nen doi sau khi cai dat)
-- Gia tri login/mat khau la ban ma hoa dung nhu ung dung luu (CryptorEngine, khoa "STM - 2011 - 1";
-- cot web_* dung AES cua NodeJSWebEncrypt).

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
 ('camera.manage',         'camera',           'manage', 'giamsat_server', 'Thiet lap camera (server giam sat)')
ON CONFLICT (code) DO UPDATE
   SET resource = EXCLUDED.resource, action = EXCLUDED.action,
       module = EXCLUDED.module, description = EXCLUDED.description;

-- xoa moi quyen cu khong thuoc bo tren
DELETE FROM tbl_permissions WHERE code NOT IN
 ('user.manage','system.manage','log_report.view',
  'employee.view','employee.create','employee.update','employee.delete',
  'event_report.view','event_report.update','event_report.delete',
  'thumbnail_report.view','match_report.view',
  'camera.manage');

-- 3. Vai tro --------------------------------------------------------------------------------
INSERT INTO tbl_roles (code, name, description, is_system, module) VALUES
 ('admin',    'Quản trị hệ thống', 'Toàn quyền',                                              true,  'common'),
 ('khaithac', 'Khai thác',         'Khai thác giám sát (client): dữ liệu, báo cáo, tùy chọn', false, 'giamsat'),
 ('canhbao',  'Cảnh báo',          'Vận hành cảnh báo: tùy chọn, báo cáo cảnh báo',          false, 'canhbao');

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

-- 4. Tai khoan (mat khau 123456) ----------------------------------------------------------------
WITH u AS (
  INSERT INTO tbl_users (name, login, password_hash, description, web_login, web_password_hash) VALUES
   ('Quản trị viên', '6uRO5VyzSfY=',            'IUDD2dMFHhQ=', 'Tài khoản quản trị (admin)',
                     'qyHKsTv73l3SeD3eGfNseQ==', '2zU98UgrW3rPC/4PZbkBMw=='),
   ('Khai thác',     'AzlIr67YU1uhAaL5TUkmlw==', 'IUDD2dMFHhQ=', 'Tài khoản khai thác (khaithac)',
                     'UjH29cdhAhQcx6m8O0B/DA==', '2zU98UgrW3rPC/4PZbkBMw=='),
   ('Cảnh báo',      'pFIzfFy8rvc=',             'IUDD2dMFHhQ=', 'Tài khoản cảnh báo (canhbao)',
                     'qvTTcUDRoszeTYUyVSJoqQ==', '2zU98UgrW3rPC/4PZbkBMw==')
  RETURNING id, login
)
INSERT INTO tbl_user_roles (user_id, role_id)
SELECT u.id, r.id
FROM u JOIN tbl_roles r ON r.code = CASE u.login
        WHEN '6uRO5VyzSfY='             THEN 'admin'
        WHEN 'AzlIr67YU1uhAaL5TUkmlw==' THEN 'khaithac'
        WHEN 'pFIzfFy8rvc='             THEN 'canhbao' END;

-- 5. Kiem tra: admin = 13 quyen, khaithac = 11, canhbao = 2 -----------------------------------------
SELECT u.name, r.code AS vai_tro, count(rp.permission_id) AS so_quyen
FROM tbl_users u
JOIN tbl_user_roles ur ON ur.user_id = u.id
JOIN tbl_roles r ON r.id = ur.role_id
LEFT JOIN tbl_role_permissions rp ON rp.role_id = r.id
GROUP BY u.id, u.name, r.code ORDER BY u.id;

COMMIT;
