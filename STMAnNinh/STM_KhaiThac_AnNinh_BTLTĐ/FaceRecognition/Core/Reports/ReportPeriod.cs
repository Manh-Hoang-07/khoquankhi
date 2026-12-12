using System;
using System.Collections.Generic;
using System.Globalization;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Core.Reports
{
    /// <summary>Kỳ báo cáo: chọn theo kỳ hoặc gom số liệu thống kê theo kỳ.</summary>
    public enum PeriodKind { Day, Week, Month, Quarter, Year, Custom }

    /// <summary>Các nút chọn nhanh thời gian trên báo cáo.</summary>
    public enum QuickRange { Today, Yesterday, Last3Days, ThisWeek, ThisMonth }

    /// <summary>Khoảng thời gian [From, To] (To tính cả giây cuối).</summary>
    public struct DateRange
    {
        public DateTime From;
        public DateTime To;

        public DateRange(DateTime from, DateTime to) { From = from; To = to; }

        public override string ToString()
        {
            return From.ToString("dd/MM/yyyy HH:mm:ss") + " → " + To.ToString("dd/MM/yyyy HH:mm:ss");
        }
    }

    /// <summary>Tính mốc thời gian cho chọn nhanh, chọn theo kỳ và gom nhóm theo kỳ. Tuần bắt đầu từ thứ Hai.</summary>
    public static class ReportPeriod
    {
        /// <summary>Thứ Hai đầu tuần chứa ngày t (00:00).</summary>
        public static DateTime WeekStart(DateTime t)
        {
            int diff = ((int)t.DayOfWeek + 6) % 7;   // Monday = 0
            return t.Date.AddDays(-diff);
        }

        /// <summary>23:59:59 của ngày d.</summary>
        public static DateTime EndOf(DateTime d) { return d.Date.AddDays(1).AddSeconds(-1); }

        public static DateRange Quick(QuickRange q, DateTime now)
        {
            DateTime today = now.Date;
            switch (q)
            {
                case QuickRange.Today: return new DateRange(today, EndOf(today));
                case QuickRange.Yesterday: return new DateRange(today.AddDays(-1), EndOf(today.AddDays(-1)));
                case QuickRange.Last3Days: return new DateRange(today.AddDays(-2), EndOf(today));
                case QuickRange.ThisWeek: return Of(PeriodKind.Week, now);
                default: return Of(PeriodKind.Month, now);
            }
        }

        /// <summary>Trọn kỳ chứa mốc anchor (Custom: chỉ ngày của anchor).</summary>
        public static DateRange Of(PeriodKind kind, DateTime anchor)
        {
            DateTime start = BucketStart(kind == PeriodKind.Custom ? PeriodKind.Day : kind, anchor);
            DateTime next = NextBucket(kind == PeriodKind.Custom ? PeriodKind.Day : kind, start);
            return new DateRange(start, next.AddSeconds(-1));
        }

        /// <summary>Đầu kỳ chứa t.</summary>
        public static DateTime BucketStart(PeriodKind kind, DateTime t)
        {
            switch (kind)
            {
                case PeriodKind.Week: return WeekStart(t);
                case PeriodKind.Month: return new DateTime(t.Year, t.Month, 1);
                case PeriodKind.Quarter: return new DateTime(t.Year, (t.Month - 1) / 3 * 3 + 1, 1);
                case PeriodKind.Year: return new DateTime(t.Year, 1, 1);
                default: return t.Date;
            }
        }

        public static DateTime NextBucket(PeriodKind kind, DateTime start)
        {
            switch (kind)
            {
                case PeriodKind.Week: return start.AddDays(7);
                case PeriodKind.Month: return start.AddMonths(1);
                case PeriodKind.Quarter: return start.AddMonths(3);
                case PeriodKind.Year: return start.AddYears(1);
                default: return start.AddDays(1);
            }
        }

        /// <summary>Danh sách đầu kỳ phủ [from, to] (kể cả kỳ không có dữ liệu).</summary>
        public static List<DateTime> Buckets(PeriodKind kind, DateTime from, DateTime to)
        {
            var list = new List<DateTime>();
            for (DateTime b = BucketStart(kind, from); b <= to; b = NextBucket(kind, b))
                list.Add(b);
            return list;
        }

        /// <summary>Nhãn hiển thị của một kỳ: 08/12/2026, Tuần 50/2026 (07/12 - 13/12), 12/2026, Quý 4/2026, 2026.</summary>
        public static string BucketLabel(PeriodKind kind, DateTime start)
        {
            switch (kind)
            {
                case PeriodKind.Week:
                    int week = ISOWeek(start);
                    return ReportText.T("Tuần ", "Week ") + week + "/" + start.AddDays(3).Year
                        + " (" + start.ToString("dd/MM") + " - " + start.AddDays(6).ToString("dd/MM") + ")";
                case PeriodKind.Month: return start.ToString("MM/yyyy");
                case PeriodKind.Quarter: return ReportText.T("Quý ", "Q") + ((start.Month - 1) / 3 + 1) + "/" + start.Year;
                case PeriodKind.Year: return start.Year.ToString();
                default: return start.ToString("dd/MM/yyyy");
            }
        }

        public static string KindName(PeriodKind kind)
        {
            switch (kind)
            {
                case PeriodKind.Day: return ReportText.T("Ngày", "Day");
                case PeriodKind.Week: return ReportText.T("Tuần", "Week");
                case PeriodKind.Month: return ReportText.T("Tháng", "Month");
                case PeriodKind.Quarter: return ReportText.T("Quý", "Quarter");
                case PeriodKind.Year: return ReportText.T("Năm", "Year");
                default: return ReportText.T("Tùy chọn", "Custom");
            }
        }

        /// <summary>Mức gom hợp lý cho một khoảng thời gian (dùng làm mặc định cho thống kê).</summary>
        public static PeriodKind SuggestGrouping(DateTime from, DateTime to)
        {
            double days = (to - from).TotalDays;
            if (days <= 62) return PeriodKind.Day;
            if (days <= 400) return PeriodKind.Month;
            return PeriodKind.Year;
        }

        static int ISOWeek(DateTime monday)
        {
            // .NET Framework không có System.Globalization.ISOWeek: thứ Năm của tuần quyết định tuần thuộc năm nào
            DateTime thursday = monday.AddDays(3);
            return (thursday.DayOfYear - 1) / 7 + 1;
        }
    }

    /// <summary>Chọn chuỗi theo ngôn ngữ giao diện (giống cách các form cũ làm với StaticPool.language).</summary>
    public static class ReportText
    {
        /// <summary>Đang dùng tiếng Anh (luôn tiếng Việt trong trình thiết kế của Visual Studio).</summary>
        public static bool En { get { return StaticPool.language == "en-US" && System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime; } }

        public static string T(string vi, string en) { return En ? en : vi; }

        public static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");
    }
}
