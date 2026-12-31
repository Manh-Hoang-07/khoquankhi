using System.Collections.Generic;
using System.Windows.Forms;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Core.Security
{
    /// <summary>
    /// Mã quyền (tbl_permissions.code) dùng trong ứng dụng và kiểm tra quyền ở giao diện.
    /// Quyền đi theo vai trò của người dùng đang đăng nhập (AccessManager.currentUser).
    /// Gắn Demand() ở đầu handler mở form và ApplyTo() ở form mới để không phụ thuộc
    /// duy nhất vào việc menu đã bị ẩn ở Login().
    /// </summary>
    public static class PermissionGuard
    {
        public const string UserManage = "user.manage";
        public const string RoleManage = "role.manage";
        public const string SystemOption = "system.option";
        /// <summary>Cấu hình kết nối CSDL và máy chủ.</summary>
        public const string SystemConnection = "system.connection";
        public const string SystemBackup = "system.backup";
        public const string SystemRestore = "system.restore";
        public const string MachineManage = "machine.manage";
        public const string NotifyManage = "notify.manage";
        public const string SystemLogView = "system_log.view";
        public const string CheckpointManage = "checkpoint.manage";
        /// <summary>Menu Dữ liệu hệ thống: nhóm, ghi chú xử lý cảnh báo.</summary>
        public const string SystemDataManage = "system_data.manage";
        /// <summary>Thiết lập camera, bộ IO, kênh ra cảnh báo.</summary>
        public const string CameraManage = "camera.manage";
        public const string EmployeeView = "employee.view";
        public const string EventReportView = "event_report.view";
        public const string ThumbnailReportView = "thumbnail_report.view";
        public const string StatisticsReportView = "statistics_report.view";
        /// <summary>Xuất dữ liệu: Excel, PDF, in báo cáo / danh sách.</summary>
        public const string ReportExport = "report.export";
        /// <summary>Xem video ghi hình, camera trực tiếp.</summary>
        public const string VideoView = "video.view";

        // nút xuất dữ liệu / xem video / truy vết theo tên control; ẩn khi người dùng không có quyền
        static readonly Dictionary<string, string> ButtonPermissions = new Dictionary<string, string>
        {
            { "btnXuatExcell", ReportExport },
            { "btnExcel", ReportExport },
            { "btnExcelTatCa", ReportExport },
            { "btnExport", ReportExport },
            { "btnPDF", ReportExport },
            { "btnPrintPreview", ReportExport },
            { "btnVmsVideo", VideoView },
            { "btnAlertVideo", VideoView },
            { "btnXemCamera", VideoView },
            { "btnTrace", EventReportView },
        };

        static bool En { get { return StaticPool.language == "en-US"; } }

        /// <summary>Người dùng đang đăng nhập có quyền này không.</summary>
        public static bool Has(string code)
        {
            return AccessManager.Can(code);
        }

        /// <summary>Kiểm tra quyền trước khi làm một thao tác; không có quyền thì báo và trả false.</summary>
        public static bool Demand(string code)
        {
            if (Has(code)) return true;
            ActivityLog.Record("auth", "permission.denied", "Không có quyền: " + Label(code), target: Label(code), permission: code, result: ActivityLog.Denied);
            MessageBox.Show(
                (En ? "Your account does not have permission: " : "Tài khoản không có quyền: ") + Label(code),
                En ? "Message" : "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        /// <summary>Ẩn các nút xuất dữ liệu / xem video (theo tên control) mà người dùng không có quyền. Gọi sau InitializeComponent.</summary>
        public static void ApplyTo(Control root)
        {
            if (root == null) return;
            foreach (Control c in root.Controls)
            {
                string code;
                if (c.Name != null && ButtonPermissions.TryGetValue(c.Name, out code) && !Has(code))
                    c.Visible = false;
                if (c.HasChildren) ApplyTo(c);
            }
        }

        /// <summary>Tên quyền để hiển thị cho người dùng.</summary>
        public static string Label(string code)
        {
            switch (code)
            {
                case UserManage: return En ? "Account management" : "Quản trị tài khoản";
                case RoleManage: return En ? "Role management" : "Quản trị vai trò";
                case SystemOption: return En ? "System options" : "Tùy chọn hệ thống";
                case SystemConnection: return En ? "Database settings" : "Cấu hình CSDL";
                case SystemBackup: return En ? "Database backup" : "Sao lưu CSDL";
                case SystemRestore: return En ? "Database restore" : "Phục hồi CSDL";
                case MachineManage: return En ? "Processing machines" : "Máy xử lý";
                case NotifyManage: return En ? "Notifications & recipients" : "Thông báo, người nhận";
                case SystemLogView: return En ? "System log report" : "Báo cáo nhật ký hệ thống";
                case CheckpointManage: return En ? "Monitoring points" : "Điểm giám sát";
                case SystemDataManage: return En ? "System data" : "Dữ liệu hệ thống";
                case CameraManage: return En ? "Camera setup" : "Thiết lập camera";
                case EmployeeView: return En ? "People / vehicle data" : "Dữ liệu người, xe";
                case EventReportView: return En ? "Event reports" : "Báo cáo sự kiện";
                case ThumbnailReportView: return En ? "Image reports" : "Báo cáo ảnh";
                case StatisticsReportView: return En ? "Statistics report" : "Báo cáo thống kê";
                case ReportExport: return En ? "Export data (Excel, PDF, print)" : "Xuất dữ liệu (Excel, PDF, in)";
                case VideoView: return En ? "View video / camera" : "Xem video, camera";
                default: return code;
            }
        }
    }
}
