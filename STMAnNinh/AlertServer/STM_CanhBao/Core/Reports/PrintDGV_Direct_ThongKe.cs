using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
using System.Collections;
using System.Data;
using System.Text;
using STM_CanhBao.Core.Common;

namespace STM_CanhBao.Core.Reports
{
    public static class PrintDGV_Direct_ThongKe
    {
        public static string PrintTitle = "";  // Tiêu đề báo cáo
        public static string PrintTitleDetail1 = ""; // Tiêu đề phụ1
        public static string PrintTitleDetail2 = ""; // Tiêu đề phụ2
        public static string PrintTongXe = ""; // Tiêu đề phụ2

        public static string CompanyName = ""; // Tên công ty được in ở phần đầu của mỗi báo cáo
        public static string CompanyAddress = ""; // Địa chỉ công ty
        //
        public static bool DisplayPrintOption = false;
        public static bool IsLandscape = true; // Quay ngang khổ giấy
        public static int marginsTop = 25; // Lề trên
        public static int marginsLeft = 10; // Lề trái
        public static int marginsRight = 20; // Lề phải
        public static int marginsBottom = 50; // Lề dưới

        public static bool PrintNotice = false;
        public static List<string> Notices = new List<string>();
        private static int NoticePos = 0;
        public static bool PrintDateTime = false;
        private static bool isPrintDateTime = false;
        private static string dateTimeString = "Ngày .... tháng .... năm ....";
        //private static string personCheck = "Người kiểm tra";
        private static string personReview = "Người thống kê";
        private static bool isPrintLastPageNumber = false;

        private static int TotalWidth;          // Summation of Columns widths
        private static int RowPos;              // Position of currently printing row 
        private static bool NewPage;            // Indicates if a new page reached
        private static int PageNo;              // Number of pages to print
        private static ArrayList ColumnLefts = new ArrayList();  // Left Coordinate of Columns
        private static ArrayList ColumnWidths = new ArrayList(); // Width of Columns
        private static ArrayList ColumnTypes = new ArrayList();  // DataType of Columns
        private static int CellHeight;          // Height of DataGrid Cell
        public static int HeaderHeight = 40;    // Chiều cao của cell header
        private static int RowsPerPage;         // Số hàng trên mỗi trang
        //
        private static DataGridView dgv; // dataGridView được in
        private static List<string> SelectedColumns = new List<string>();   // Các cột được chọn để in
        private static List<string> AvailableColumns = new List<string>();  // Tất cả các cột
        //
        private static bool PrintAllRows = true;   // True = print all rows,  False = print selected rows    
        public static bool FitToPageWidth = false; // True = Fits selected columns to page width ,  False = Print columns as showed 
        //
        private static StringFormat StrFormat;  // Holds content of a TextBox Cell to write by DrawString
        private static StringFormat StrColumnHeaderFormat;
        private static StringFormat StrFormatComboBox; // Holds content of a Boolean Cell to write by DrawImage
        private static Button CellButton;       // Holds the Contents of Button Cell
        private static CheckBox CellCheckBox;   // Holds the Contents of CheckBox Cell 
        private static ComboBox CellComboBox;   // Holds the Contents of ComboBox Cell
        // PrintDocumnet Object used for printing
        private static System.Drawing.Printing.PrintDocument printDoc = new System.Drawing.Printing.PrintDocument();

        public static void Print(DataGridView dataGridView, bool isPrintPreview)
        {
            PrintPreviewDialog printPreview;
            try
            {
                // Getting DataGridView object to print
                dgv = dataGridView;
                if (dataGridView == null) return;

                // Lấy tất cả các cột của dataGridView
                // chỉ lấy các cột được hiển thị
                AvailableColumns.Clear();
                foreach (DataGridViewColumn c in dgv.Columns)
                {
                    if (!c.Visible) continue;
                    AvailableColumns.Add(c.HeaderText.Replace('\n', ' '));
                }

                SelectedColumns = AvailableColumns;

                // Định dạng trang giấy
                PageSetupDialog psd = new PageSetupDialog();
                psd.Document = printDoc;
                psd.PageSettings.Landscape = IsLandscape;
                psd.PageSettings.Margins.Top = marginsTop;
                psd.PageSettings.Margins.Left = marginsLeft;
                psd.PageSettings.Margins.Right = marginsRight;
                psd.PageSettings.Margins.Bottom = marginsBottom;

                printDoc.DefaultPageSettings = psd.PageSettings;

                PrintAllRows = true; // In tất cả các hàng
                RowsPerPage = 0; // Số hàng trên mỗi trang

                // PrintPreview
                printPreview = new PrintPreviewDialog();
                printPreview.Document = printDoc;
                printPreview.ShowIcon = false;
                printPreview.PrintPreviewControl.Zoom = 1.0;
                printPreview.Width = Screen.PrimaryScreen.Bounds.Width;
                printPreview.Height = Screen.PrimaryScreen.Bounds.Height;

                // Showing the Print Preview Page
                printDoc.BeginPrint += new System.Drawing.Printing.PrintEventHandler(PrintDoc_BeginPrint);
                printDoc.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(PrintDoc_PrintPage);
                try
                {
                    if (isPrintPreview)
                    {
                        if (printPreview.ShowDialog() != DialogResult.OK)
                            return;
                    }

                    // Printing the Documnet
                    printDoc.Print();
                }
                finally
                {
                    // Gỡ handler ngay cả khi hủy preview hoặc Print() ném lỗi.
                    // Trước đây gỡ ngoài try/catch: một lần hủy preview hoặc lỗi
                    // in khiến handler tích lũy trên printDoc static, lần in
                    // sau PrintPage chạy 2..n lần -> text đè lên nhau.
                    printDoc.BeginPrint -= new System.Drawing.Printing.PrintEventHandler(PrintDoc_BeginPrint);
                    printDoc.PrintPage -= new System.Drawing.Printing.PrintPageEventHandler(PrintDoc_PrintPage);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void PrintDoc_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            try
            {
                // Formatting the Content of Text Cell to print
                StrFormat = new StringFormat();
                StrFormat.Alignment = StringAlignment.Near;
                StrFormat.LineAlignment = StringAlignment.Center;
                StrFormat.Trimming = StringTrimming.EllipsisCharacter;

                //
                StrColumnHeaderFormat = new StringFormat();
                StrColumnHeaderFormat.Alignment = StringAlignment.Center;
                StrColumnHeaderFormat.LineAlignment = StringAlignment.Center;
                StrColumnHeaderFormat.Trimming = StringTrimming.EllipsisCharacter;

                // Formatting the Content of Combo Cells to print
                StrFormatComboBox = new StringFormat();
                StrFormatComboBox.LineAlignment = StringAlignment.Center;
                StrFormatComboBox.FormatFlags = StringFormatFlags.NoWrap;
                StrFormatComboBox.Trimming = StringTrimming.EllipsisCharacter;

                ColumnLefts.Clear();
                ColumnWidths.Clear();
                ColumnTypes.Clear();
                CellHeight = 0;
                RowsPerPage = 0;

                // For various column types
                CellButton = new Button();
                CellCheckBox = new CheckBox();
                CellComboBox = new ComboBox();

                // Tính tổng chiều rộng của các cell
                TotalWidth = 0;
                foreach (DataGridViewColumn GridCol in dgv.Columns)
                {
                    // Bỏ qua các cột bị ẩn và các cột không được chọn
                    if (!GridCol.Visible) continue;
                    if (!PrintDGV_Direct_ThongKe.SelectedColumns.Contains(GridCol.HeaderText.Replace('\n', ' '))) continue;
                    TotalWidth += GridCol.Width;
                }
                PageNo = 1;
                NewPage = true;
                RowPos = 0;
                NoticePos = 0;
                isPrintDateTime = false;
                isPrintLastPageNumber = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void PrintDoc_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            int i;
            int tmpWidth; // Chiều rộng cell
            int tmpTop = e.MarginBounds.Top; // vị trí cell đầu tiên
            int tmpLeft = e.MarginBounds.Left; // vị trí cell đầu tiên

            Font font = new Font(dgv.Font, FontStyle.Regular);
            Font font1 = new Font(dgv.Font, FontStyle.Underline);
            Font TitleFont = new Font(new Font("Arial", 12), FontStyle.Bold);
            try
            {
                // Lưu lại chiều rộng, vị trí, kiểu của mỗi cell
                if (PageNo == 1)
                {
                    foreach (DataGridViewColumn GridCol in dgv.Columns)
                    {
                        // Bỏ qua các cột bị ẩn và các cột không được chọn
                        if (!GridCol.Visible) continue;
                        if (!PrintDGV_Direct_ThongKe.SelectedColumns.Contains(GridCol.HeaderText.Replace('\n', ' '))) continue;

                        // Tính chiều rộng cell
                        if (FitToPageWidth) // vừa trang giấy
                            tmpWidth = (int)(Math.Floor((double)((double)GridCol.Width /
                                       (double)TotalWidth * (double)TotalWidth *
                                       ((double)e.MarginBounds.Width / (double)TotalWidth))));
                        else
                            tmpWidth = GridCol.Width;

                        // Lưu lại chiều rộng, vị trí, kiểu của mỗi cell
                        ColumnLefts.Add(tmpLeft);
                        ColumnWidths.Add(tmpWidth);
                        ColumnTypes.Add(GridCol.GetType());
                        tmpLeft += tmpWidth;
                    }
                }

                // Printing Current Page, Row by Row
                while (RowPos <= dgv.Rows.Count - 1)
                {
                    DataGridViewRow GridRow = dgv.Rows[RowPos];
                    if (GridRow.IsNewRow || (!PrintAllRows && !GridRow.Selected))
                    {
                        RowPos++;
                        continue;
                    }

                    // Chiều cao hàng: không tin GridRow.Height. Khi grid dùng
                    // AutoSizeRowsMode, chiều cao chỉ đúng nếu layout đã hoàn
                    // thành; nếu chưa, GridRow.Height vẫn là RowTemplate.Height
                    // (26px) trong khi text đã wrap 2-3 dòng -> text tràn và
                    // đè lên hàng tiếp theo. Tính lại từ nội dung thật, tối
                    // thiểu vẫn là GridRow.Height.
                    CellHeight = GridRow.Height;
                    {
                        int idx = 0;
                        foreach (DataGridViewCell cel in GridRow.Cells)
                        {
                            if (!cel.OwningColumn.Visible) continue;
                            if (!SelectedColumns.Contains(cel.OwningColumn.HeaderText.Replace('\n', ' '))) continue;
                            string text = Convert.ToString(cel.Value);
                            if (!string.IsNullOrEmpty(text) && idx < ColumnWidths.Count)
                            {
                                int needHeight = (int)Math.Ceiling(e.Graphics.MeasureString(
                                    text, cel.InheritedStyle.Font,
                                    new SizeF((float)ColumnWidths[idx], 1000f)).Height) + 6;
                                if (needHeight > CellHeight)
                                    CellHeight = needHeight;
                            }
                            idx++;
                        }
                    }

                    // nếu như là cuối trang
                    if (tmpTop + CellHeight >= e.MarginBounds.Height + e.MarginBounds.Top)
                    {
                        DrawFooter(e, RowsPerPage);
                        NewPage = true;
                        PageNo++;
                        e.HasMorePages = true;
                        return;
                    }
                    else
                    {
                        // In tên công ty, địa chỉ, tiêu đề báo cáo, tên cột ở mỗi trang
                        if (NewPage)
                        {
                            float currentY = 10;

                            // Tên công ty
                            if (CompanyName != "")
                            {
                                currentY += e.Graphics.MeasureString(CompanyName, font, e.MarginBounds.Width).Height;
                                e.Graphics.DrawString(CompanyName, font, Brushes.Black, e.MarginBounds.Left, currentY);
                            }
                            // Địa chỉ
                            if (CompanyAddress != "")
                            {
                                currentY += e.Graphics.MeasureString(CompanyAddress, font, e.MarginBounds.Width).Height;
                                e.Graphics.DrawString(CompanyAddress, font, Brushes.Black, e.MarginBounds.Left, currentY);
                            }

                            // Tiêu đề báo cáo
                            StringFormat TitleFormat = new StringFormat();
                            TitleFormat.Trimming = StringTrimming.Word;
                            TitleFormat.FormatFlags = StringFormatFlags.NoWrap;
                            TitleFormat.Alignment = StringAlignment.Center;
                            currentY += e.Graphics.MeasureString(PrintTitle, TitleFont, e.MarginBounds.Width).Height + 10;
                            RectangleF TitleRectangle = new RectangleF(e.MarginBounds.Left, currentY, e.MarginBounds.Width, e.Graphics.MeasureString(PrintTitle, TitleFont, e.MarginBounds.Width).Height);
                            e.Graphics.DrawString(PrintTitle, TitleFont, Brushes.Black, TitleRectangle, TitleFormat);

                            // Tiêu đề phụ 1
                            if (PrintTitleDetail1 != "")
                            {
                                currentY += e.Graphics.MeasureString(PrintTitleDetail1, font, e.MarginBounds.Width).Height + 10;
                                e.Graphics.DrawString(PrintTitleDetail1, font, Brushes.Black, e.MarginBounds.Left, currentY);
                            }

                            // Tiêu đề phụ 2
                            if (PrintTitleDetail2 != "")
                            {
                                currentY += e.Graphics.MeasureString(PrintTitleDetail2, font, e.MarginBounds.Width).Height;
                                e.Graphics.DrawString(PrintTitleDetail2, font, Brushes.Black, e.MarginBounds.Left, currentY);
                            }
                            // Tổng xe
                            if (PrintTongXe != "")
                            {
                                currentY += e.Graphics.MeasureString(PrintTongXe, font, e.MarginBounds.Width).Height;
                                e.Graphics.DrawString(PrintTongXe, font, Brushes.Black, e.MarginBounds.Left, currentY);
                            }
                            // Tên cột: HeaderHeight là chiều cao tối thiểu; nếu nội dung
                            // header (WrapMode) cao hơn thì phải mở rộng, không được
                            // giữ cứng 45px vì text sẽ tràn ra khỏi ô và đè hàng dưới.
                            int headerRowHeight = HeaderHeight;
                            i = 0;
                            foreach (DataGridViewColumn GridCol in dgv.Columns)
                            {
                                // Bỏ qua các cột bị ẩn và các cột không được chọn
                                if (!GridCol.Visible) continue;
                                if (!PrintDGV_Direct_ThongKe.SelectedColumns.Contains(GridCol.HeaderText.Replace('\n', ' '))) continue;

                                Font headerFont = new Font(GridCol.InheritedStyle.Font, FontStyle.Bold);
                                int needHeight = (int)Math.Ceiling(e.Graphics.MeasureString(
                                    GridCol.HeaderText, headerFont,
                                    new SizeF((float)ColumnWidths[i], 1000f)).Height) + 6;
                                if (needHeight > headerRowHeight)
                                    headerRowHeight = needHeight;
                                i++;
                            }

                            tmpTop = e.MarginBounds.Top + (int)currentY;
                            i = 0;
                            foreach (DataGridViewColumn GridCol in dgv.Columns)
                            {
                                // Bỏ qua các cột bị ẩn và các cột không được chọn
                                if (!GridCol.Visible) continue;
                                if (!PrintDGV_Direct_ThongKe.SelectedColumns.Contains(GridCol.HeaderText.Replace('\n', ' '))) continue;

                                e.Graphics.FillRectangle(new SolidBrush(Color.LightGray),
                                    new Rectangle((int)ColumnLefts[i], tmpTop,
                                    (int)ColumnWidths[i], headerRowHeight));

                                e.Graphics.DrawRectangle(Pens.Black,
                                    new Rectangle((int)ColumnLefts[i], tmpTop,
                                    (int)ColumnWidths[i], headerRowHeight));

                                e.Graphics.DrawString(GridCol.HeaderText, new Font(GridCol.InheritedStyle.Font, FontStyle.Bold),
                                    new SolidBrush(GridCol.InheritedStyle.ForeColor),
                                    new RectangleF((int)ColumnLefts[i], tmpTop,
                                    (int)ColumnWidths[i], headerRowHeight), StrColumnHeaderFormat);
                                i++;
                            }
                            NewPage = false;
                            tmpTop += headerRowHeight;
                        }

                        // in các cell
                        i = 0;
                        bool isBlankRow = false;
                        foreach (DataGridViewCell Cel in GridRow.Cells)
                        {
                            // Bỏ qua các cột bị ẩn và các cột không được chọn
                            if (!Cel.OwningColumn.Visible) continue;
                            if (!SelectedColumns.Contains(Cel.OwningColumn.HeaderText.Replace('\n', ' '))) continue;

                            // For the TextBox Column
                            if (((Type)ColumnTypes[i]).Name == "DataGridViewTextBoxColumn" ||
                                ((Type)ColumnTypes[i]).Name == "DataGridViewLinkColumn")
                            {

                                DataGridViewColumn column = dgv.Columns[Cel.ColumnIndex];
                                e.Graphics.FillRectangle(new SolidBrush(column.DefaultCellStyle.BackColor),
                                                                           new Rectangle((int)ColumnLefts[i], tmpTop,
                                                                           (int)ColumnWidths[i], CellHeight));
                                // check for blank row
                                if (i == 0 && string.IsNullOrEmpty(Convert.ToString(Cel.Value)))
                                {
                                    isBlankRow = true;
                                }
                                if (isBlankRow)
                                {
                                    e.Graphics.FillRectangle(new SolidBrush(Color.LightGray),
                                                                           new Rectangle((int)ColumnLefts[i], tmpTop,
                                                                           (int)ColumnWidths[i], CellHeight));
                                }
                                //
                                e.Graphics.DrawString(Convert.ToString(Cel.Value), Cel.InheritedStyle.Font,
                                        new SolidBrush(Cel.InheritedStyle.ForeColor),
                                        new RectangleF((int)ColumnLefts[i], (float)tmpTop,
                                        (int)ColumnWidths[i], (float)CellHeight), StrFormat);
                            }
                            // For the Button Column
                            else if (((Type)ColumnTypes[i]).Name == "DataGridViewButtonColumn")
                            {
                                CellButton.Text = Convert.ToString(Cel.Value);
                                CellButton.Size = new Size((int)ColumnWidths[i], CellHeight);
                                Bitmap bmp = new Bitmap(CellButton.Width, CellButton.Height);
                                CellButton.DrawToBitmap(bmp, new Rectangle(0, 0,
                                        bmp.Width, bmp.Height));
                                e.Graphics.DrawImage(bmp, new Point((int)ColumnLefts[i], tmpTop));
                            }
                            // For the CheckBox Column
                            else if (((Type)ColumnTypes[i]).Name == "DataGridViewCheckBoxColumn")
                            {
                                CellCheckBox.Size = new Size(14, 14);
                                CellCheckBox.Checked = Convert.ToBoolean(Cel.Value);
                                Bitmap bmp = new Bitmap((int)ColumnWidths[i], CellHeight);
                                Graphics tmpGraphics = Graphics.FromImage(bmp);
                                tmpGraphics.FillRectangle(Brushes.White, new Rectangle(0, 0,
                                        bmp.Width, bmp.Height));
                                CellCheckBox.DrawToBitmap(bmp,
                                        new Rectangle((int)((bmp.Width - CellCheckBox.Width) / 2),
                                        (int)((bmp.Height - CellCheckBox.Height) / 2),
                                        CellCheckBox.Width, CellCheckBox.Height));
                                e.Graphics.DrawImage(bmp, new Point((int)ColumnLefts[i], tmpTop));
                            }
                            // For the ComboBox Column
                            else if (((Type)ColumnTypes[i]).Name == "DataGridViewComboBoxColumn")
                            {
                                CellComboBox.Size = new Size((int)ColumnWidths[i], CellHeight);
                                Bitmap bmp = new Bitmap(CellComboBox.Width, CellComboBox.Height);
                                CellComboBox.DrawToBitmap(bmp, new Rectangle(0, 0,
                                        bmp.Width, bmp.Height));
                                e.Graphics.DrawImage(bmp, new Point((int)ColumnLefts[i], tmpTop));
                                e.Graphics.DrawString(Cel.Value.ToString(), Cel.InheritedStyle.Font,
                                        new SolidBrush(Cel.InheritedStyle.ForeColor),
                                        new RectangleF((int)ColumnLefts[i] + 1, tmpTop, (int)ColumnWidths[i]
                                        - 16, CellHeight), StrFormatComboBox);
                            }
                            // For the Image Column
                            else if (((Type)ColumnTypes[i]).Name == "DataGridViewImageColumn")
                            {
                                Rectangle CelSize = new Rectangle((int)ColumnLefts[i],
                                        tmpTop, (int)ColumnWidths[i], CellHeight);
                                Size ImgSize = ((Image)(Cel.FormattedValue)).Size;
                                e.Graphics.DrawImage((Image)Cel.FormattedValue,
                                        new Rectangle((int)ColumnLefts[i] + (int)((CelSize.Width - ImgSize.Width) / 2),
                                        tmpTop + (int)((CelSize.Height - ImgSize.Height) / 2),
                                        ((Image)(Cel.FormattedValue)).Width, ((Image)(Cel.FormattedValue)).Height));

                            }

                            // Drawing Cells Borders 
                            e.Graphics.DrawRectangle(Pens.Black, new Rectangle((int)ColumnLefts[i],
                                    tmpTop, (int)ColumnWidths[i], CellHeight));

                            i++;

                        }
                        tmpTop += CellHeight;
                    }

                    RowPos++;
                    // For the first page it calculates Rows per Page
                    if (PageNo == 1) RowsPerPage++;
                }

                if (RowsPerPage == 0) return;

                // Write Footer (Page Number)
                if (!isPrintLastPageNumber)
                {
                    DrawFooter(e, RowsPerPage);
                    isPrintLastPageNumber = true;
                }

                if (PrintDateTime && !isPrintDateTime)
                {
                    if (tmpTop + 60 >= e.MarginBounds.Height + e.MarginBounds.Top)
                    {
                        e.HasMorePages = true;
                        return;
                    }
                    else
                    {
                        //e.Graphics.DrawString(dateTimeString, new Font(font, FontStyle.Italic), Brushes.Black,
                        //e.MarginBounds.Left + (e.MarginBounds.Width) / 2 + 20, tmpTop + 15);

                        e.Graphics.DrawString(dateTimeString, new Font(font, FontStyle.Italic), Brushes.Black,
                        e.MarginBounds.Left + (e.MarginBounds.Width - e.Graphics.MeasureString(dateTimeString, dgv.Font, e.MarginBounds.Width).Width - 50), tmpTop + 15);

                        //e.Graphics.DrawString(personCheck, font, Brushes.Black,
                        //e.MarginBounds.Left + (e.MarginBounds.Width + e.Graphics.MeasureString(dateTimeString, font,
                        //e.MarginBounds.Width).Width) / 2 - e.Graphics.MeasureString(personCheck, font,
                        //e.MarginBounds.Width).Width / 2 + 20, tmpTop + 30);

                        e.Graphics.DrawString(personReview, font, Brushes.Black,
                       e.MarginBounds.Left + (e.MarginBounds.Width -
                       (e.Graphics.MeasureString(dateTimeString, dgv.Font,
                       e.MarginBounds.Width).Width + e.Graphics.MeasureString(personReview, dgv.Font,
                       e.MarginBounds.Width).Width) / 2 - 50), tmpTop + 30);

                        isPrintDateTime = true;
                    }
                }

                if (PrintNotice)
                {
                    tmpTop += 15;
                    while (NoticePos < Notices.Count)
                    {
                        if (tmpTop >= e.MarginBounds.Height + e.MarginBounds.Top)
                        {
                            e.HasMorePages = true;
                            return;
                        }
                        else
                        {
                            e.Graphics.DrawString(Notices[NoticePos], font, Brushes.Black,
                            e.MarginBounds.Left, tmpTop);
                            NoticePos++;
                            if (Notices.Count > 3)
                            {
                                if (NoticePos == Notices.Count)
                                    break;
                                e.Graphics.DrawString(Notices[NoticePos], font, Brushes.Black,
                               e.MarginBounds.Left + 250, tmpTop);
                                NoticePos++;
                            }
                            tmpTop += 15;
                        }
                    }
                }

                ////ghi chú
                //e.Graphics.DrawString("Ghi chú:", font1, Brushes.Black, e.MarginBounds.Left, tmpTop + 10);

                e.HasMorePages = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void DrawFooter(System.Drawing.Printing.PrintPageEventArgs e, int RowsPerPage)
        {
            double cnt = 0;

            // Detemining rows number to print
            if (PrintAllRows)
            {
                if (dgv.Rows[dgv.Rows.Count - 1].IsNewRow)
                    cnt = dgv.Rows.Count - 2; // When the DataGridView doesn't allow adding rows
                else
                    cnt = dgv.Rows.Count - 1; // When the DataGridView allows adding rows
            }
            else
                cnt = dgv.SelectedRows.Count;

            // Writing the Page Number on the Bottom of Page
            string PageNum = "Page " + PageNo.ToString() + " of " +
                Math.Ceiling((double)(cnt / RowsPerPage)).ToString();

            e.Graphics.DrawString(PageNum, dgv.Font, Brushes.Black,
                e.MarginBounds.Left + (e.MarginBounds.Width -
                e.Graphics.MeasureString(PageNum, dgv.Font,
                e.MarginBounds.Width).Width) / 2, e.MarginBounds.Top +
                e.MarginBounds.Height);
        }
    }
}
