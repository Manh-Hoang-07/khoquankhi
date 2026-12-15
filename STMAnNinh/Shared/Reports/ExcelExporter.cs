using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace STM_Shared.Reports
{
    /// <summary>Xuất báo cáo ra .xlsx bằng EPPlus (không cần cài Office). Mỗi bảng một sheet.</summary>
    public static class ExcelExporter
    {
        static readonly Color HeaderColor = Color.FromArgb(0, 79, 159);
        const int ImageRowHeightPx = 68;
        const int ImageWidthPx = 110;

        public static void Save(IList<ReportTable> tables, string path, Action<int, int> progress = null)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (var package = new ExcelPackage())
            {
                var usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var t in tables)
                    WriteSheet(package, t, UniqueSheetName(t.SheetName ?? t.Title, usedNames), progress);
                if (File.Exists(path)) File.Delete(path);
                package.SaveAs(new FileInfo(path));
            }
        }

        static void WriteSheet(ExcelPackage package, ReportTable t, string sheetName, Action<int, int> progress)
        {
            var ws = package.Workbook.Worksheets.Add(sheetName);
            ws.Cells.Style.Font.Name = "Arial";
            ws.Cells.Style.Font.Size = 10;

            bool images = t.RowImages != null;
            bool imageColumns = t.Columns.Any(c => c.IsImage);   // cột ảnh nằm trong bảng (báo cáo sự kiện)
            int firstDataCol = images ? 2 : 1;
            int colCount = t.Columns.Count + (images ? 1 : 0);
            int row = 1;

            // tiêu đề + điều kiện
            ws.Cells[row, 1].Value = t.Title;
            ws.Cells[row, 1, row, Math.Max(1, colCount)].Merge = true;
            ws.Cells[row, 1].Style.Font.Size = 14;
            ws.Cells[row, 1].Style.Font.Bold = true;
            ws.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            row++;
            foreach (string line in t.Info)
            {
                ws.Cells[row, 1].Value = line;
                ws.Cells[row, 1, row, Math.Max(1, colCount)].Merge = true;
                ws.Cells[row, 1].Style.Font.Italic = true;
                row++;
            }
            row++;

            // header
            int headerRow = row;
            if (images) ws.Cells[row, 1].Value = ReportHost.T("Ảnh", "Image");
            for (int c = 0; c < t.Columns.Count; c++) ws.Cells[row, firstDataCol + c].Value = t.Columns[c].Header;
            using (var r = ws.Cells[row, 1, row, colCount])
            {
                r.Style.Font.Bold = true;
                r.Style.Font.Color.SetColor(Color.White);
                r.Style.Fill.PatternType = ExcelFillStyle.Solid;
                r.Style.Fill.BackgroundColor.SetColor(HeaderColor);
                r.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                r.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                r.Style.WrapText = true;
            }
            row++;

            // dữ liệu
            int firstRow = row;
            for (int i = 0; i < t.Rows.Count; i++, row++)
            {
                object[] values = t.Rows[i];
                // nhúng ảnh cho tối đa MaxImages dòng đầu (file quá nặng thì không mở nổi); các dòng sau ghi đường dẫn
                bool embed = imageColumns && i < ReportExport.MaxImages;
                for (int c = 0; c < t.Columns.Count && c < values.Length; c++)
                {
                    var cell = ws.Cells[row, firstDataCol + c];
                    if (embed && t.Columns[c].IsImage)
                        AddImage(ws, cell, "img" + i + "_" + c, values[c] as string);
                    else
                        SetCell(cell, values[c], t.Columns[c]);
                }
                if (embed)
                {
                    ws.Row(row).Height = ImageRowHeightPx * 0.75;
                    ws.Cells[row, 1, row, colCount].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                }

                if (images)
                {
                    ws.Row(row).Height = ImageRowHeightPx * 0.75;   // điểm = px * 0.75
                    using (Bitmap thumb = ReportHost.LoadThumbnail(t.RowImages[i], ImageWidthPx - 6, ImageRowHeightPx - 6))
                    {
                        if (thumb != null)
                        {
                            var pic = ws.Drawings.AddPicture("img" + i, thumb);
                            pic.SetPosition(row - 1, 3, 0, 3);
                            pic.SetSize(thumb.Width, thumb.Height);
                        }
                    }
                    ws.Cells[row, 1, row, colCount].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                }
                if (progress != null && i % 200 == 0) progress(i, t.Rows.Count);
            }

            if (t.TotalRow != null)
            {
                for (int c = 0; c < t.Columns.Count && c < t.TotalRow.Length; c++)
                    SetCell(ws.Cells[row, firstDataCol + c], t.TotalRow[c], t.Columns[c]);
                ws.Cells[row, 1, row, colCount].Style.Font.Bold = true;
                ws.Cells[row, 1, row, colCount].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[row, 1, row, colCount].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(230, 238, 248));
                row++;
            }

            int lastRow = row - 1;
            if (lastRow >= headerRow)
            {
                var all = ws.Cells[headerRow, 1, lastRow, colCount].Style.Border;
                all.Top.Style = all.Bottom.Style = all.Left.Style = all.Right.Style = ExcelBorderStyle.Thin;
            }

            // độ rộng cột
            if (images) ws.Column(1).Width = ImageWidthPx / 7.0;
            for (int c = 0; c < t.Columns.Count; c++)
            {
                int col = firstDataCol + c;
                if (t.Columns[c].IsImage) { ws.Column(col).Width = ImageWidthPx / 7.0; continue; }
                int maxLen = t.Columns[c].Header.Length;
                for (int i = 0; i < t.Rows.Count && i < 2000; i++)
                    if (c < t.Rows[i].Length) maxLen = Math.Max(maxLen, ReportTable.FormatCell(t.Rows[i][c]).Length);
                ws.Column(col).Width = Math.Min(60, Math.Max(8, maxLen + 2));
            }
            ws.View.FreezePanes(firstRow, 1);

            if (!string.IsNullOrEmpty(t.Footer))
            {
                row++;
                ws.Cells[row, 1].Value = t.Footer;
                ws.Cells[row, 1].Style.Font.Italic = true;
                row++;
            }

            if (imageColumns && t.Rows.Count > ReportExport.MaxImages)
            {
                row++;
                ws.Cells[row, 1].Value = string.Format(ReportHost.T("Chỉ hiện ảnh cho {0:#,##0} dòng đầu; các dòng sau ghi đường dẫn ảnh.",
                    "Pictures are shown for the first {0:#,##0} rows only; later rows contain the image paths."), ReportExport.MaxImages);
                ws.Cells[row, 1].Style.Font.Italic = true;
                row++;
            }

            if (t.Chart != null)
            {
                row++;
                var pic = ws.Drawings.AddPicture("chart", t.Chart);
                pic.SetPosition(row - 1, 0, 0, 0);
                pic.SetSize(t.Chart.Width, t.Chart.Height);
            }

            ws.PrinterSettings.Orientation = t.Landscape ? eOrientation.Landscape : eOrientation.Portrait;
            ws.PrinterSettings.FitToPage = true;
            ws.PrinterSettings.FitToWidth = 1;
            ws.PrinterSettings.FitToHeight = 0;
            ws.PrinterSettings.RepeatRows = new ExcelAddress(headerRow + ":" + headerRow);
        }

        static void AddImage(ExcelWorksheet ws, ExcelRange cell, string name, string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            using (Bitmap thumb = ReportHost.LoadThumbnail(path, ImageWidthPx - 6, ImageRowHeightPx - 6))
            {
                if (thumb == null)
                {
                    cell.Value = ReportHost.T("(không có ảnh)", "(no image)");
                    return;
                }
                var pic = ws.Drawings.AddPicture(name, thumb);
                pic.SetPosition(cell.Start.Row - 1, 3, cell.Start.Column - 1, 3);
                pic.SetSize(thumb.Width, thumb.Height);
            }
        }

        static void SetCell(ExcelRange cell, object v, ReportColumn col)
        {
            if (v == null || v == DBNull.Value) return;
            if (v is DateTime)
            {
                cell.Value = (DateTime)v;
                cell.Style.Numberformat.Format = "dd/MM/yyyy HH:mm:ss";
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }
            else if (v is int || v is long)
            {
                cell.Value = Convert.ToInt64(v);
                cell.Style.Numberformat.Format = "#,##0";
            }
            else if (v is double || v is float || v is decimal)
            {
                cell.Value = Convert.ToDouble(v);
                cell.Style.Numberformat.Format = "#,##0.##";
            }
            else
            {
                cell.Value = v.ToString();
            }
            if (col.AlignRight) cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
        }

        static string UniqueSheetName(string name, HashSet<string> used)
        {
            string s = new string((name ?? "Sheet").Where(ch => "[]:*?/\\".IndexOf(ch) < 0).ToArray()).Trim();
            if (s == "") s = "Sheet";
            if (s.Length > 28) s = s.Substring(0, 28);
            string candidate = s;
            for (int i = 2; used.Contains(candidate); i++) candidate = s + " " + i;
            used.Add(candidate);
            return candidate;
        }
    }
}
