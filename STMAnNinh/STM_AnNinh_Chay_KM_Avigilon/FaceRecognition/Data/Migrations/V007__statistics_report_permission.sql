-- V007: quyen xem bao cao thong ke (menu Bao cao > Bao cao thong ke).
-- Vai tro nao dang xem duoc bao cao su kien thi duoc them quyen thong ke (giu nguyen cach phan quyen hien tai).
INSERT INTO tbl_permissions (code, resource, action, module, description) VALUES
 ('statistics_report.view', 'statistics_report', 'view', 'giamsat', 'Xem bao cao thong ke (theo ngay, tuan, thang, quy, nam, bien so)')
ON CONFLICT (code) DO NOTHING;

INSERT INTO tbl_role_permissions (role_id, permission_id)
SELECT rp.role_id, p.id
FROM tbl_role_permissions rp
JOIN tbl_permissions ev ON ev.id = rp.permission_id AND ev.code = 'event_report.view'
CROSS JOIN tbl_permissions p
WHERE p.code = 'statistics_report.view'
ON CONFLICT DO NOTHING;
