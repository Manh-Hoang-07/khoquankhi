using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp;
using Color = MigraDoc.DocumentObjectModel.Color;

namespace STM_Shared.Reports
{
    /// <summary>
    /// Xuất báo cáo ra PDF bằng PDFsharp-MigraDoc (tạo PDF trực tiếp, không cần Office như cách cũ của Khai Thác).
    /// Font Arial (Unicode, có tiếng Việt). Ảnh được thu nhỏ trước khi nhúng nên file không quá nặng.
    /// </summary>
    public static class PdfExporter
    {
        const string FontName = "Arial";
        static readonly Color HeaderColor = new Color(0, 79, 159);
        static readonly Color TotalColor = new Color(230, 238, 248);

        public static void Save(IList<ReportTable> tables, string path, Action<int, int> progress = null)
        {
            // PDFsharp 6.5.1 không có license thương mại trong gói; bản AGPL hợp lệ và không chèn watermark.
            PdfSharpLicense.SetAgplLicense();
            var doc = new Document();
            doc.Info.Title = tables.Count > 0 ? tables[0].Title : "";
            var normal = doc.Styles["Normal"];
            normal.Font.Name = FontName;
            normal.Font.Size = 8.5;

            foreach (var t in tables)
                AddTable(doc, t, progress);

            var renderer = new PdfDocumentRenderer(true) { Document = doc };
            renderer.RenderDocument();
            renderer.PdfDocument.Save(path);
        }

        static void AddTable(Document doc, ReportTable t, Action<int, int> progress)
        {
            Section sec = doc.AddSection();
            sec.PageSetup = doc.DefaultPageSetup.Clone();
            sec.PageSetup.PageFormat = PageFormat.A4;
            sec.PageSetup.Orientation = t.Landscape ? Orientation.Landscape : Orientation.Portrait;
            // MigraDoc chỉ coi Orientation là cờ cho layout nội bộ, không hoán đổi PageWidth/PageHeight
            // (đã kiểm chứng bằng probe trên 6.5.1): trang PDF vẫn 21x29.7 nên bảng vẽ theo chiều
            // ngang (29.7) tràn ra ngoài mép phải. Phải đặt kích thước trang thật theo hướng.
            if (t.Landscape)
            {
                sec.PageSetup.PageWidth = Unit.FromCentimeter(29.7);
                sec.PageSetup.PageHeight = Unit.FromCentimeter(21.0);
            }
            sec.PageSetup.LeftMargin = sec.PageSetup.RightMargin = Unit.FromCentimeter(1.2);
            sec.PageSetup.TopMargin = sec.PageSetup.BottomMargin = Unit.FromCentimeter(1.2);
            double pageWidthCm = (t.Landscape ? 29.7 : 21.0) - 2.4;

            // số trang ở chân trang
            Paragraph footer = sec.Footers.Primary.AddParagraph();
            footer.Format.Alignment = ParagraphAlignment.Right;
            footer.Format.Font.Size = 7.5;
            footer.AddText(ReportHost.T("Trang ", "Page "));
            footer.AddPageField();
            footer.AddText("/");
            footer.AddNumPagesField();

            Paragraph title = sec.AddParagraph(t.Title ?? "");
            title.Format.Font.Size = 14;
            title.Format.Font.Bold = true;
            title.Format.Alignment = ParagraphAlignment.Center;
            title.Format.SpaceAfter = Unit.FromPoint(6);
            foreach (string line in t.Info)
            {
                Paragraph p = sec.AddParagraph(line);
                p.Format.Font.Italic = true;
                p.Format.Font.Size = 8.5;
            }
            sec.AddParagraph().Format.SpaceAfter = Unit.FromPoint(4);

            // cột ảnh rộng cố định (tối đa 3,2 cm), phần còn lại chia cho các cột chữ theo tỉ lệ
            int imageCount = t.Columns.Count(c => c.IsImage);
            double imageColCm = imageCount == 0 ? 0 : Math.Min(3.2, 8.0 / imageCount);
            float totalWeight = Math.Max(0.1f, t.Columns.Where(c => !c.IsImage).Sum(c => c.Width));
            double dataWidth = pageWidthCm - imageColCm * imageCount;

            Table table = sec.AddTable();
            table.Borders.Width = 0.5;
            table.Borders.Color = new Color(170, 170, 170);
            table.Format.Font.Size = 8;
            foreach (var c in t.Columns)
            {
                Column col = table.AddColumn(Unit.FromCentimeter(c.IsImage ? imageColCm : dataWidth * c.Width / totalWeight));
                col.Format.Alignment = c.AlignRight ? ParagraphAlignment.Right : ParagraphAlignment.Left;
            }

            Row header = table.AddRow();
            header.HeadingFormat = true;
            header.Shading.Color = HeaderColor;
            header.Format.Font.Bold = true;
            header.Format.Font.Color = Colors.White;
            header.Format.Alignment = ParagraphAlignment.Center;
            header.VerticalAlignment = VerticalAlignment.Center;
            for (int c = 0; c < t.Columns.Count; c++) header.Cells[c].AddParagraph(t.Columns[c].Header);

            for (int i = 0; i < t.Rows.Count; i++)
            {
                Row r = table.AddRow();
                r.VerticalAlignment = VerticalAlignment.Center;
                object[] values = t.Rows[i];
                for (int c = 0; c < t.Columns.Count && c < values.Length; c++)
                {
                    if (!t.Columns[c].IsImage) r.Cells[c].AddParagraph(ReportTable.FormatCell(values[c]));
                    else if (string.IsNullOrEmpty(values[c] as string)) continue;
                    else if (i < ReportExport.MaxImages) AddImage(r.Cells[c], (string)values[c], imageColCm);
                    else r.Cells[c].AddParagraph(ReportTable.PictureSkipped);
                }
                if (progress != null && i % 200 == 0) progress(i, t.Rows.Count);
            }

            if (t.TotalRow != null)
            {
                Row r = table.AddRow();
                r.Format.Font.Bold = true;
                r.Shading.Color = TotalColor;
                for (int c = 0; c < t.Columns.Count && c < t.TotalRow.Length; c++)
                    r.Cells[c].AddParagraph(ReportTable.FormatCell(t.TotalRow[c]));
            }

            if (!string.IsNullOrEmpty(t.Footer))
            {
                Paragraph p = sec.AddParagraph(t.Footer);
                p.Format.SpaceBefore = Unit.FromPoint(6);
                p.Format.Font.Italic = true;
            }

            if (t.PictureNote != null)
            {
                Paragraph p = sec.AddParagraph(t.PictureNote);
                p.Format.SpaceBefore = Unit.FromPoint(6);
                p.Format.Font.Italic = true;
            }

            if (t.Chart != null)
            {
                Paragraph p = sec.AddParagraph();
                p.Format.SpaceBefore = Unit.FromPoint(10);
                p.Format.Alignment = ParagraphAlignment.Center;
                var img = p.AddImage("base64:" + Convert.ToBase64String(ReportHost.Png(t.Chart)));
                img.LockAspectRatio = true;
                img.Width = Unit.FromCentimeter(Math.Min(pageWidthCm, t.Chart.Width / 37.8));
            }
        }

        static void AddImage(Cell cell, string path, double columnCm)
        {
            using (Bitmap thumb = ReportHost.LoadThumbnail(path, 240, 180))
            {
                if (thumb == null)
                {
                    cell.AddParagraph(ReportHost.T("(không có ảnh)", "(no image)"));
                    return;
                }
                var img = cell.AddImage("base64:" + Convert.ToBase64String(ReportHost.Jpeg(thumb, 75)));
                img.LockAspectRatio = true;
                if (thumb.Width >= thumb.Height * 4 / 3) img.Width = Unit.FromCentimeter(columnCm - 0.2);
                else img.Height = Unit.FromCentimeter((columnCm - 0.2) * 0.75);
            }
        }
    }
}
