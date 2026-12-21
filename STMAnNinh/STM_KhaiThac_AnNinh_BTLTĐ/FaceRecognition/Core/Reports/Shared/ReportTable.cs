using System;
using System.Collections.Generic;
using System.Drawing;

namespace STM_Shared.Reports
{
    public enum ExportFormat { Excel, Pdf, Csv }

    public sealed class ReportColumn
    {
        public string Header;
        /// <summary>Độ rộng tương đối (PDF chia theo tỉ lệ; Excel dùng làm số ký tự gợi ý).</summary>
        public float Width = 1;
        public bool AlignRight;
        /// <summary>Ô là đường dẫn ảnh: Excel và PDF hiện ảnh trong ô, CSV (file chữ) ghi đường dẫn.</summary>
        public bool IsImage;

        public ReportColumn(string header, float width = 1, bool alignRight = false)
        {
            Header = header; Width = width; AlignRight = alignRight;
        }
    }

    /// <summary>
    /// Một bảng để xuất (một sheet Excel / một phần của PDF / một đoạn CSV). Ô có thể là chuỗi, số, DateTime,
    /// hoặc đường dẫn ảnh ở cột IsImage. Cả ba định dạng ghi đúng các cột và các dòng này.
    /// </summary>
    public sealed class ReportTable
    {
        public string Title = "";
        public string SheetName;
        /// <summary>Các dòng mô tả dưới tiêu đề (điều kiện lọc, thời điểm xuất...).</summary>
        public List<string> Info = new List<string>();
        public List<ReportColumn> Columns = new List<ReportColumn>();
        public List<object[]> Rows = new List<object[]>();
        /// <summary>Dòng cuối bảng (ví dụ tổng cộng), in đậm.</summary>
        public object[] TotalRow;
        /// <summary>Biểu đồ in sau bảng (báo cáo thống kê).</summary>
        public Image Chart;
        /// <summary>Ghi chú cuối (ví dụ đã giới hạn số dòng).</summary>
        public string Footer;
        /// <summary>In ngang khi nhiều cột.</summary>
        public bool Landscape { get { return Columns.Count > 6 || HasImages; } }

        public bool HasImages { get { return Columns.Exists(c => c.IsImage); } }

        /// <summary>Ghi chú khi quá nhiều dòng để hiện hết ảnh (Excel và PDF in cùng một câu); null nếu không cần.</summary>
        public string PictureNote
        {
            get
            {
                if (!HasImages || Rows.Count <= ReportExport.MaxImages) return null;
                return string.Format(ReportHost.T("Chỉ hiện ảnh cho {0:#,##0} dòng đầu.", "Pictures are shown for the first {0:#,##0} rows only."), ReportExport.MaxImages);
            }
        }

        /// <summary>Chữ thay cho ảnh ở các dòng vượt giới hạn.</summary>
        public static string PictureSkipped { get { return ReportHost.T("(xem file CSV)", "(see CSV file)"); } }

        public static string FormatCell(object v)
        {
            if (v == null || v == DBNull.Value) return "";
            if (v is DateTime) return ((DateTime)v).ToString("dd/MM/yyyy HH:mm:ss");
            if (v is double || v is float || v is decimal) return Convert.ToDouble(v).ToString("#,##0.##", ReportHost.Vi);
            if (v is long || v is int) return Convert.ToInt64(v).ToString("#,##0", ReportHost.Vi);
            return v.ToString();
        }

        /// <summary>Như FormatCell nhưng số không có dấu phân cách hàng nghìn (cho CSV).</summary>
        public static string FormatCellPlain(object v)
        {
            if (v == null || v == DBNull.Value) return "";
            if (v is DateTime) return ((DateTime)v).ToString("dd/MM/yyyy HH:mm:ss");
            if (v is double || v is float || v is decimal) return Convert.ToDouble(v).ToString(System.Globalization.CultureInfo.InvariantCulture);
            return v.ToString();
        }
    }
}
