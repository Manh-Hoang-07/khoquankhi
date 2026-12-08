-- khaithac V004: phân quyền nhiều cấp.
--  * 3 quyền mới (module giamsat):
--      alert.view     Nhận cảnh báo trực tiếp (Báo cáo cập nhật, trạng thái thiết bị, âm thanh cảnh báo)
--      report.export  Xuất dữ liệu: Excel, PDF, in báo cáo / danh sách
--      video.view     Xem video ghi hình và camera trực tiếp
--  * Vai trò (module common, giamsat) đang có quyền tương ứng trước đây được cấp quyền mới để không mất chức năng đang dùng:
--      có event_report.view hoặc thumbnail_report.view -> alert.view, video.view
--      có bất kỳ quyền xem báo cáo / dữ liệu            -> report.export
--  * 4 vai trò mẫu (chỉ tạo nếu chưa có mã vai trò này; đã có thì giữ nguyên quyền đang chỉnh):
--      caidat       Cài đặt               cấu hình hệ thống, khai báo dữ liệu người/xe/điểm giám sát, báo cáo log
--      sudung       Sử dụng               nhận và xử lý cảnh báo, xem báo cáo, xem video (không xuất, không xóa, không khai báo)
--      chixem       Chỉ xem               xem báo cáo, dữ liệu, video, nhận cảnh báo; không sửa/xóa/xuất
--      nhancanhbao  Chỉ nhận cảnh báo     chỉ màn hình cảnh báo trực tiếp
--    Vai trò khaithac (Khai thác) và admin có đủ 3 quyền mới.

INSERT INTO tbl_permissions (code, resource, action, module, description) VALUES
 ('alert.view',    'alert',  'view',   'giamsat', 'Nhan canh bao truc tiep (bao cao cap nhat, trang thai thiet bi, am thanh)'),
 ('report.export', 'report', 'export', 'giamsat', 'Xuat du lieu: Excel, PDF, in bao cao / danh sach'),
 ('video.view',    'video',  'view',   'giamsat', 'Xem video ghi hinh, camera truc tiep')
ON CONFLICT (code) DO NOTHING;

-- Giữ chức năng cũ cho các vai trò đang có -----------------------------------------------------------
INSERT INTO tbl_role_permissions (role_id, permission_id)
SELECT DISTINCT rp.role_id, p.id
FROM tbl_role_permissions rp
JOIN tbl_roles rr ON rr.id = rp.role_id AND rr.module IN ('common', 'giamsat')   -- chỉ vai trò của app khai thác
JOIN tbl_permissions old ON old.id = rp.permission_id AND old.code IN ('event_report.view', 'thumbnail_report.view')
CROSS JOIN tbl_permissions p
WHERE p.code IN ('alert.view', 'video.view')
ON CONFLICT DO NOTHING;

INSERT INTO tbl_role_permissions (role_id, permission_id)
SELECT DISTINCT rp.role_id, p.id
FROM tbl_role_permissions rp
JOIN tbl_roles rr ON rr.id = rp.role_id AND rr.module IN ('common', 'giamsat')   -- chỉ vai trò của app khai thác
JOIN tbl_permissions old ON old.id = rp.permission_id
     AND old.code IN ('event_report.view', 'thumbnail_report.view', 'match_report.view', 'log_report.view', 'employee.view')
CROSS JOIN tbl_permissions p
WHERE p.code = 'report.export'
ON CONFLICT DO NOTHING;

-- admin, khaithac: đủ 3 quyền mới
INSERT INTO tbl_role_permissions (role_id, permission_id)
SELECT r.id, p.id
FROM tbl_roles r CROSS JOIN tbl_permissions p
WHERE r.code IN ('admin', 'khaithac') AND p.code IN ('alert.view', 'report.export', 'video.view')
ON CONFLICT DO NOTHING;

-- Vai trò mẫu ------------------------------------------------------------------------------------------
CREATE TEMP TABLE tmp_new_roles (code varchar(50) PRIMARY KEY) ON COMMIT DROP;

WITH ins AS (
  INSERT INTO tbl_roles (code, name, description, is_system, module)
  SELECT v.code, v.name, v.description, false, 'giamsat'
  FROM (VALUES
    ('caidat',      'Cài đặt',           'Cấu hình hệ thống, khai báo dữ liệu người/xe/điểm giám sát, báo cáo log'),
    ('sudung',      'Sử dụng',           'Nhận và xử lý cảnh báo, xem báo cáo và video; không xuất, không xóa, không khai báo dữ liệu'),
    ('chixem',      'Chỉ xem',           'Xem báo cáo, dữ liệu, video và nhận cảnh báo; không sửa, xóa, xuất dữ liệu'),
    ('nhancanhbao', 'Chỉ nhận cảnh báo', 'Chỉ màn hình cảnh báo trực tiếp (Báo cáo cập nhật, trạng thái thiết bị)')
  ) AS v (code, name, description)
  WHERE NOT EXISTS (SELECT 1 FROM tbl_roles r WHERE r.code = v.code)
  RETURNING code
)
INSERT INTO tmp_new_roles (code) SELECT code FROM ins;

-- quyền của vai trò mẫu: chỉ gán cho vai trò vừa tạo ở trên
INSERT INTO tbl_role_permissions (role_id, permission_id)
SELECT r.id, p.id
FROM tbl_roles r
JOIN tmp_new_roles n ON n.code = r.code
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
JOIN tbl_permissions p ON p.code = m.perm_code
ON CONFLICT DO NOTHING;
