using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Core.Reports.Export
{
    /// <summary>Chọn nơi lưu, ghi file theo định dạng và mở file sau khi xuất.</summary>
    public static class ReportExport
    {
        /// <summary>Giới hạn số dòng xuất PDF (PDF quá lớn thì không mở nổi); Excel/CSV không giới hạn.</summary>
        public const int PdfMaxRows = 20000;
        /// <summary>Giới hạn số ảnh nhúng vào file của báo cáo ảnh.</summary>
        public const int MaxImages = 2000;

        public static string Extension(ExportFormat f)
        {
            return f == ExportFormat.Excel ? ".xlsx" : f == ExportFormat.Pdf ? ".pdf" : ".csv";
        }

        /// <summary>Hỏi đường dẫn lưu; null nếu người dùng hủy.</summary>
        public static string AskPath(IWin32Window owner, ExportFormat f, string baseName)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = f == ExportFormat.Excel ? "Excel (*.xlsx)|*.xlsx" : f == ExportFormat.Pdf ? "PDF (*.pdf)|*.pdf" : "CSV (*.csv)|*.csv";
                string safe = new string(baseName.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c).ToArray());
                dlg.FileName = safe + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + Extension(f);
                dlg.OverwritePrompt = true;
                return dlg.ShowDialog(owner) == DialogResult.OK ? dlg.FileName : null;
            }
        }

        public static void Save(IList<ReportTable> tables, ExportFormat f, string path, Action<int, int> progress = null)
        {
            switch (f)
            {
                case ExportFormat.Excel: ExcelExporter.Save(tables, path, progress); break;
                case ExportFormat.Pdf: PdfExporter.Save(tables, path, progress); break;
                default: SaveCsv(tables, path); break;
            }
        }

        /// <summary>
        /// Dùng cho các báo cáo sự kiện dạng lưới: PDF quá giới hạn dòng thì hỏi trước, hỏi nơi lưu,
        /// dựng bảng và ghi file ở luồng nền rồi hỏi mở file. build nhận số dòng tối đa (null = tất cả).
        /// images = báo cáo ảnh: Excel/PDF nhúng ảnh nên giới hạn MaxImages dòng.
        /// </summary>
        public static async Task SaveEventList(IWin32Window owner, ExportFormat f, string baseName, long total, Func<int?, ReportTable> build, bool images = false)
        {
            if (total <= 0)
            {
                MessageBox.Show(owner, ReportText.T("Không có dữ liệu để xuất.", "There is no data to export."), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int max = images ? (f == ExportFormat.Csv ? int.MaxValue : MaxImages) : (f == ExportFormat.Pdf ? PdfMaxRows : int.MaxValue);
            int? limit = total > max ? max : (int?)null;
            if (limit != null)
            {
                string msg = string.Format(ReportText.T("Có {0:#,##0} sự kiện, file {2} chỉ xuất {1:#,##0} sự kiện đầu.\nTiếp tục?",
                                                        "There are {0:#,##0} events; the {2} file will contain only the first {1:#,##0}.\nContinue?"), total, max, f == ExportFormat.Pdf ? "PDF" : "Excel");
                if (MessageBox.Show(owner, msg, StaticPool.Information, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            }
            string path = AskPath(owner, f, baseName);
            if (path == null) return;
            await Task.Run(() =>
            {
                ReportTable table = build(limit);
                if (limit != null)
                    table.Footer = string.Format(ReportText.T("Chỉ gồm {0:#,##0} / {1:#,##0} sự kiện đầu tiên.", "Only the first {0:#,##0} of {1:#,##0} events."), limit, total);
                Save(new[] { table }, f, path);
            });
            AskOpen(owner, path);
        }

        /// <summary>CSV UTF-8 có BOM (Excel đọc đúng tiếng Việt). Nhiều bảng thì nối tiếp, cách nhau một dòng trống.</summary>
        static void SaveCsv(IList<ReportTable> tables, string path)
        {
            var sb = new StringBuilder();
            foreach (var t in tables)
            {
                if (sb.Length > 0) sb.AppendLine();
                sb.AppendLine(Csv(t.Title));
                foreach (string line in t.Info) sb.AppendLine(Csv(line));
                sb.AppendLine(string.Join(",", t.Columns.Select(c => Csv(c.Header))));
                foreach (object[] r in t.Rows) sb.AppendLine(string.Join(",", r.Select(v => Csv(ReportTable.FormatCellPlain(v)))));
                if (t.TotalRow != null) sb.AppendLine(string.Join(",", t.TotalRow.Select(v => Csv(ReportTable.FormatCellPlain(v)))));
            }
            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
        }

        static string Csv(string s)
        {
            s = s ?? "";
            if (s.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0) return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }

        /// <summary>Báo xong và hỏi mở file.</summary>
        public static void AskOpen(IWin32Window owner, string path)
        {
            if (MessageBox.Show(owner, ReportText.T("Đã xuất file:\n", "Exported:\n") + path + ReportText.T("\n\nMở file ngay?", "\n\nOpen it now?"),
                    StaticPool.Information, MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
                return;
            try { Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); }
            catch (Exception ex)
            {
                MessageBox.Show(owner, ex.Message, StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>Dòng "Người xuất, thời điểm xuất" để in đầu báo cáo.</summary>
        public static string ExportedBy()
        {
            string user = AccessManager.currentUser != null ? AccessManager.currentUser.Name : "";
            return ReportText.T("Xuất lúc ", "Exported at ") + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")
                 + (user != "" ? ReportText.T(" bởi ", " by ") + user : "");
        }
    }
}
