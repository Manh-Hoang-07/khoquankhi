-- V003: BỔ SUNG QUYỀN CHO MENU MỚI (phần mềm Khai Thác / Reporting).
--
-- Khảo sát: các form dưới đây đã có sẵn trong code nhưng không có menu nào mở ra được,
-- hoặc có menu nhưng chưa gắn quyền. V003 chỉ thêm quyền và gán quyền, không sửa
-- V001/V002 đã phát hành (Migrator kiểm checksum). Chạy lại an toàn.
--
-- Quyền mới (module anninh_khaithac, chỉ phần mềm Khai Thác thấy):
--   summary_report.view : Báo cáo tổng hợp (Forms/Analysis/frmBaoCaoTongHop)
--   video_analysis.view : Phân tích video (Forms/Analysis/frmPhanTichVideo2)
--   contact_search.view : Tìm người tiếp xúc (Forms/Analysis/frmTimNguoiTiepXuc)
--   device_status.view  : Trạng thái thiết bị (Forms/Reports/Operations/frmTrangThaiThietBi)
-- Bộ IO (Forms/Setup/Devices/frmBoIO) tái dùng quyền cũ device.manage, không tạo quyền mới.
-- Báo cáo cảnh báo thiết bị (Forms/Reports/Security/frmBaoCaoCanhBao) dùng quyền cũ
-- device_alert_report.view; form đó nằm trong app Cảnh báo nên không gắn menu ở đây.
--
-- Gán quyền: owner nhận mọi quyền mới; admin nhận mọi quyền mới TRỪ device_status.view
-- (menu trạng thái thiết bị thuộc nhóm giám sát, theo đúng danh sách trừ nhạy cảm
-- đã chốt ở V002). Các vai trò nghiệp vụ nhận đúng quyền trong phạm vi của chúng:
-- khaithac, sudung, chixem, nhancanhbao. caidat và canhbao không nhận quyền mới.

-- 1. Quyền mới
INSERT INTO tbl_permissions (code, resource, action, module, description) VALUES
 ('summary_report.view', 'summary_report', 'view', 'anninh_khaithac', 'Báo cáo tổng hợp (Khai Thác)'),
 ('video_analysis.view', 'video_analysis', 'view', 'anninh_khaithac', 'Phân tích video (Khai Thác)'),
 ('contact_search.view', 'contact_search', 'view', 'anninh_khaithac', 'Tìm người tiếp xúc (Khai Thác)'),
 ('device_status.view',  'device_status',  'view', 'anninh_khaithac', 'Trạng thái thiết bị (Khai Thác)')
ON CONFLICT (code) DO NOTHING;

-- 2. Quyền của vai trò mặc định (chỉ các quyền mới ở trên)
INSERT INTO tbl_role_permissions (role_id, permission_id)
SELECT r.id, p.id
FROM tbl_roles r
JOIN tbl_permissions p
  ON p.code IN ('summary_report.view', 'video_analysis.view', 'contact_search.view', 'device_status.view')
WHERE (r.code = 'owner')
   OR (r.code = 'admin' AND p.code <> 'device_status.view')
   OR (r.code, p.code) IN (
        ('khaithac', 'summary_report.view'), ('khaithac', 'video_analysis.view'),
        ('khaithac', 'contact_search.view'), ('khaithac', 'device_status.view'),
        ('sudung', 'summary_report.view'), ('sudung', 'video_analysis.view'),
        ('sudung', 'contact_search.view'), ('sudung', 'device_status.view'),
        ('chixem', 'summary_report.view'), ('chixem', 'video_analysis.view'),
        ('chixem', 'contact_search.view'), ('chixem', 'device_status.view'),
        ('nhancanhbao', 'device_status.view'))
ON CONFLICT DO NOTHING;
