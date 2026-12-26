using System;
using System.Drawing;
using System.Globalization;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Reports;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_Shared.Reports
{
    /// <summary>Phần riêng của ứng dụng mà bộ xuất báo cáo dùng chung (thư mục Shared/Reports) cần đến.</summary>
    static class ReportHost
    {
        public static string T(string vi, string en) { return ReportText.T(vi, en); }
        public static CultureInfo Vi { get { return ReportText.Vi; } }
        public static string Period(DateTime from, DateTime to) { return new DateRange(from, to).ToString(); }
        public static string DialogTitle { get { return StaticPool.Information; } }
        public static string UserName { get { return AccessManager.currentUser != null ? AccessManager.currentUser.Name : ""; } }
        /// <summary>Ghi nhật ký hoạt động khi đã xuất báo cáo ra file.</summary>
        public static void Exported(string title, ExportFormat f, int rows, string path) { STM_KhaiThac_AnNinh.Core.Logging.ActivityLog.RecordExport(title, f.ToString(), rows, path); }
        public static Bitmap LoadThumbnail(string path, int maxW, int maxH) { return ReportImages.LoadThumbnail(path, maxW, maxH); }
        public static byte[] Jpeg(Image image, long quality) { return ReportImages.Jpeg(image, quality); }
        public static byte[] Png(Image image) { return ReportImages.Png(image); }
    }
}
