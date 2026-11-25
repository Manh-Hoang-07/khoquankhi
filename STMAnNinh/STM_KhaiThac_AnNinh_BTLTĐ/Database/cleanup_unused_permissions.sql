-- Xóa các quyền không có màn hình nào của KhaiThac_AnNinh sử dụng.
-- tbl_role_permissions có ON DELETE CASCADE nên các vai trò đang gán quyền này tự được gỡ.
-- Chạy trong 1 giao dịch; kiểm tra kết quả rồi mới COMMIT.

BEGIN;

DELETE FROM tbl_permissions
WHERE code IN (
    'statistic_report.view',   -- không có màn hình Báo cáo thống kê
    'web_report.view',         -- không có màn hình Báo cáo web
    'thumbnail_report.update', -- báo cáo ảnh chỉ có quyền Xem
    'thumbnail_report.delete',
    'match_report.update',     -- báo cáo đối chiếu chỉ có quyền Xem
    'match_report.delete'
);

-- Còn lại 12 quyền: user.manage, system.manage, log_report.view, employee.(view|create|update|delete),
-- event_report.(view|update|delete), thumbnail_report.view, match_report.view
SELECT id, code FROM tbl_permissions ORDER BY id;

COMMIT;
