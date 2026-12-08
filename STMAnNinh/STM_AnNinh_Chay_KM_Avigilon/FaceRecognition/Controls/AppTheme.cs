using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using FontAwesome.Sharp;
using STM_AnNinh.Controls.Reports;

namespace STM_AnNinh.Controls
{
    /// <summary>Bảng màu + kiểu dáng chung cho các form quản trị (cùng tông xanh với form báo cáo).</summary>
    public static class AppTheme
    {
        public static readonly Color Blue = ReportUi.Blue;
        public static readonly Color Surface = Color.White;
        public static readonly Color PageBack = Color.FromArgb(244, 246, 250);
        public static readonly Color Border = Color.FromArgb(218, 223, 231);
        public static readonly Color TextMain = Color.FromArgb(33, 43, 60);
        public static readonly Color TextMuted = Color.FromArgb(110, 120, 135);
        public static readonly Color EditIcon = Color.FromArgb(0, 102, 204);
        public static readonly Color DeleteIcon = Color.FromArgb(220, 53, 69);

        public static readonly Font BaseFont = new Font("Segoe UI", 9.5F);
        public static readonly Font BoldFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        /// <summary>Kiểu dáng form quản trị: nền xám nhạt, font Segoe UI, hộp thoại cố định giữa form cha.</summary>
        public static void StyleDialog(Form f, string title, Size clientSize)
        {
            f.Text = title;
            f.Font = BaseFont;
            f.BackColor = PageBack;
            f.ClientSize = clientSize;
            f.FormBorderStyle = FormBorderStyle.FixedDialog;
            f.StartPosition = FormStartPosition.CenterParent;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.ShowIcon = false;
            f.ShowInTaskbar = false;
        }

        /// <summary>Lưới dữ liệu phẳng: chỉ kẻ ngang, dòng cao, tiêu đề xanh (giống form báo cáo).</summary>
        public static void StyleGrid(DataGridView g)
        {
            ReportUi.StyleGrid(g);
            g.BackgroundColor = Surface;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Color.FromArgb(232, 236, 242);
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeight = 36;
            g.RowTemplate.Height = 36;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 252);
            g.DefaultCellStyle.ForeColor = TextMain;
            g.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            g.DefaultCellStyle.SelectionForeColor = TextMain;
            g.ColumnHeadersDefaultCellStyle.Font = BoldFont;
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        }

        /// <summary>Gán icon + tooltip cho cột nút (DataGridViewImageColumn khai báo trong Designer). Bắt CellClick theo tên cột.</summary>
        public static void SetActionIcon(DataGridViewImageColumn col, IconChar icon, Color color, string tooltip)
        {
            col.Image = FormsIconHelper.ToBitmap(icon, IconFont.Auto, 18, color);
            col.ImageLayout = DataGridViewImageCellLayout.Normal;
            col.ToolTipText = tooltip;
            col.SortMode = DataGridViewColumnSortMode.NotSortable;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }


        /// <summary>Con trỏ tay + tooltip khi rê chuột lên cột icon.</summary>
        public static void EnableActionColumns(DataGridView g)
        {
            var tip = new ToolTip();
            g.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && g.Columns[e.ColumnIndex] is DataGridViewImageColumn)
                {
                    g.Cursor = Cursors.Hand;
                    var rect = g.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                    tip.Show(g.Columns[e.ColumnIndex].ToolTipText, g, rect.Left, rect.Bottom + 2, 1500);
                }
            };
            g.CellMouseLeave += (s, e) => { g.Cursor = Cursors.Default; tip.Hide(g); };
            g.Disposed += (s, e) => tip.Dispose();
        }
    }
}
