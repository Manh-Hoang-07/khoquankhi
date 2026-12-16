-- V003: quyền xem Bản đồ số (phần mềm Khai thác, menu Báo cáo > Bản đồ số).
-- Gán cho owner, admin và các vai trò vận hành đang xem được báo cáo và camera: khaithac, sudung, chixem.
-- Vai trò khác bật thêm trong Quản trị người dùng.

INSERT INTO tbl_permissions (code, resource, action, module, description) VALUES
 ('digital_map.view', 'digital_map', 'view', 'anninh', 'Xem bản đồ số: vị trí điểm giám sát, cảnh báo biển số')
ON CONFLICT (code) DO NOTHING;

INSERT INTO tbl_role_permissions (role_id, permission_id)
SELECT r.id, p.id
FROM tbl_roles r
JOIN tbl_permissions p ON p.code = 'digital_map.view'
WHERE r.code IN ('owner', 'admin', 'khaithac', 'sudung', 'chixem')
ON CONFLICT DO NOTHING;
