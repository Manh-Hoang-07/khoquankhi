using System.Collections.Generic;
using System.Windows.Forms;
using STM_Shared.Reports;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Core.Security
{
    /// <summary>
    /// Mã quyền (tbl_permissions.code) dùng trong ứng dụng và kiểm tra quyền ở giao diện.
    /// Quyền đi theo vai trò của người dùng đang đăng nhập (AccessManager.currentUser).
    /// </summary>
    public static class PermissionGuard
    {
        public const string UserManage = "user.manage";
        public const string SystemOption = "system.option";
        /// <summary>Cấu hình kết nối CSDL và máy chủ.</summary>
        public const string SystemConnection = "system.connection";
        public const string NotifyManage = "notify.manage";
        public const string SystemLogView = "system_log.view";
        public const string CheckpointManage = "checkpoint.manage";
        /// <summary>Menu Dữ liệu hệ thống: nhóm, ghi chú xử lý cảnh báo.</summary>
        public const string SystemDataManage = "system_data.manage";
        /// <summary>Menu Báo cáo &gt; Bản đồ số.</summary>
        public const string DigitalMapView = "digital_map.view";
        public const string EmployeeView = "employee.view";
        public const string EventReportView = "event_report.view";
        public const string ThumbnailReportView = "thumbnail_report.view";
        public const string MatchReportView = "match_report.view";

        /// <summary>Nhận cảnh báo trực tiếp: Báo cáo cập nhật, trạng thái thiết bị, âm thanh cảnh báo.</summary>
        public const string AlertView = "alert.view";
        /// <summary>Xuất dữ liệu: Excel, PDF, in báo cáo / danh sách.</summary>
        public const string ReportExport = "report.export";
        /// <summary>Xem video ghi hình và camera trực tiếp.</summary>
        public const string VideoView = "video.view";
        /// <summary>Bao cao tong hop (Forms/Analysis/frmBaoCaoTongHop).</summary>
        public const string SummaryReportView = "summary_report.view";
        /// <summary>Phan tich video (Forms/Analysis/frmPhanTichVideo2).</summary>
        public const string VideoAnalysisView = "video_analysis.view";
        /// <summary>Tim nguoi tiep xuc (Forms/Analysis/frmTimNguoiTiepXuc).</summary>
        public const string ContactSearchView = "contact_search.view";
        /// <summary>Trang thai thiet bi (Forms/Reports/Operations/frmTrangThaiThietBi).</summary>
        public const string DeviceStatusView = "device_status.view";

        // nút xuất dữ liệu / xem video / truy vết theo tên control (giống nhau ở các form); ẩn khi người dùng không có quyền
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
            var user = AppState.configs != null ? AccessManager.currentUser : null;
            return user != null && user.Has(code);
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
                case "event_report.delete": return En ? "Temporarily delete / restore events" : "Xóa tạm, khôi phục sự kiện";
                case AlertView: return En ? "Receive live alerts" : "Nhận cảnh báo trực tiếp";
                case ReportExport: return En ? "Export data (Excel, PDF, print)" : "Xuất dữ liệu (Excel, PDF, in)";
                case VideoView: return En ? "View video / camera" : "Xem video, camera";
                case SummaryReportView: return En ? "Summary report" : "Bao cao tong hop";
                case VideoAnalysisView: return En ? "Video analysis" : "Phan tich video";
                case ContactSearchView: return En ? "Contact search" : "Tim nguoi tiep xuc";
                case DeviceStatusView: return En ? "Device status" : "Trang thai thiet bi";
                case SystemOption: return En ? "System options" : "Tùy chọn hệ thống";
                case SystemConnection: return En ? "Database settings" : "Cấu hình CSDL";
                case NotifyManage: return En ? "Notifications & recipients" : "Thông báo, người nhận";
                case SystemLogView: return En ? "System log report" : "Báo cáo nhật ký hệ thống";
                case CheckpointManage: return En ? "Monitoring points" : "Điểm giám sát";
                case SystemDataManage: return En ? "System data" : "Dữ liệu hệ thống";
                case DigitalMapView: return En ? "Digital map" : "Bản đồ số";
                case UserManage: return En ? "Account management" : "Quản trị tài khoản";
                default: return code;
            }
        }
    }
}
