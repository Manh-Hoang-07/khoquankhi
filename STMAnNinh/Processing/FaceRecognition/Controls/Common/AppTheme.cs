using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FontAwesome.Sharp;
using STM_AnNinh.Controls.Reports;

namespace STM_AnNinh.Controls.Common
{
    /// <summary>Bảng màu + kiểu dáng chung cho các form quản trị (cùng tông xanh với form báo cáo).</summary>
    public static class AppTheme
    {
        public static readonly Color Blue = ReportUi.Blue;
        public static readonly Color LightBlue = Color.FromArgb(236, 242, 250);
        public static readonly Color Surface = Color.White;
        public static readonly Color PageBack = Color.White;
        public static readonly Color Border = Color.FromArgb(218, 223, 231);
        public static readonly Color TextMain = Color.FromArgb(33, 43, 60);
        public static readonly Color TextMuted = Color.FromArgb(110, 120, 135);
        public static readonly Color EditIcon = Color.FromArgb(0, 102, 204);
        public static readonly Color DeleteIcon = Color.FromArgb(220, 53, 69);
        public static readonly Color Success = Color.FromArgb(25, 135, 84);
        public static readonly Color Error = Color.FromArgb(196, 43, 28);

        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        /// <summary>Chữ gợi ý mờ trong TextBox chuẩn (EM_SETCUEBANNER).</summary>
        public static void SetPlaceholder(TextBox tb, string text)
        {
            tb.Tag = text;
            Action apply = () => SendMessage(tb.Handle, 0x1501, (IntPtr)1, text ?? "");
            if (tb.IsHandleCreated) apply(); else tb.HandleCreated += (s, e) => apply();
        }

        public static string GetPlaceholder(TextBox tb) { return tb.Tag as string ?? ""; }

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
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(236, 242, 250);
            g.DefaultCellStyle.ForeColor = TextMain;
            g.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 153, 255);
            g.DefaultCellStyle.SelectionForeColor = Color.White;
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


        /// <summary>Thông báo nhỏ ở chân form: xanh lá khi thành công, đỏ khi lỗi.</summary>
        public static void ShowStatus(Label lbl, string text, bool isError)
        {
            lbl.ForeColor = isError ? Error : Success;
            lbl.Text = text;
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

        /// <summary>Thanh phân trang phẳng: không viền / nền, trang đang chọn là ô bo góc xanh, rê chuột tô xanh nhạt.</summary>
        public static void StylePaging(ToolStrip ts)
        {
            ts.Renderer = new PagingRenderer();
            ts.BackColor = Surface;
            ts.Font = BaseFont;
            ts.Padding = new Padding(0);
            foreach (ToolStripItem it in ts.Items)
            {
                it.Margin = new Padding(2, 0, 2, 0);
                it.Padding = new Padding(8, 4, 8, 4);
                it.ForeColor = TextMain;
            }
        }

        /// <summary>Đánh dấu trang hiện tại trên thanh phân trang (ô xanh chữ trắng).</summary>
        public static void MarkCurrentPage(ToolStrip ts, int currentPage)
        {
            string cur = currentPage.ToString();
            foreach (ToolStripItem it in ts.Items)
            {
                bool on = it.Text == cur;
                it.Tag = on ? "current" : null;
                it.ForeColor = on ? Color.White : TextMain;
                it.Font = on ? BoldFont : BaseFont;
            }
            ts.Invalidate();
        }

        class PagingRenderer : ToolStripRenderer
        {
            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                e.Graphics.Clear(e.ToolStrip.Parent != null ? e.ToolStrip.Parent.BackColor : Surface);
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e) { }

            protected override void OnRenderButtonBackground(ToolStripItemRenderEventArgs e)
            {
                bool current = "current".Equals(e.Item.Tag);
                if (!current && !(e.Item.Selected && e.Item.Enabled)) return;
                var r = new Rectangle(0, 2, e.Item.Width - 1, e.Item.Height - 5);
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var path = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    int d = 8;
                    path.AddArc(r.Left, r.Top, d, d, 180, 90);
                    path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
                    path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                    path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
                    path.CloseFigure();
                    using (var b = new SolidBrush(current ? Blue : LightBlue)) e.Graphics.FillPath(b, path);
                }
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                e.TextColor = !e.Item.Enabled ? Color.FromArgb(185, 192, 202) : e.Item.ForeColor;
                base.OnRenderItemText(e);
            }
        }
    }

    internal static class Rounded
    {
        public static GraphicsPath Create(Rectangle r, int rad)
        {
            GraphicsPath p = new GraphicsPath();
            if (rad <= 0) { p.AddRectangle(r); return p; }
            int d = rad * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    /// <summary>Lọc nhanh các dòng của lưới theo từ khóa (ẩn dòng không có ô chữ nào chứa từ khóa).</summary>
    public static class ListFilter
    {
        public static void Apply(DataGridView g, string keyword)
        {
            string kw = (keyword ?? "").Trim().ToLowerInvariant();
            g.CurrentCell = null;   // không ẩn được dòng đang là dòng hiện tại
            foreach (DataGridViewRow r in g.Rows)
            {
                bool show = kw.Length == 0;
                if (!show)
                {
                    foreach (DataGridViewCell c in r.Cells)
                    {
                        if (!c.OwningColumn.Visible || c.OwningColumn is DataGridViewImageColumn) continue;
                        string s = Convert.ToString(c.Value);
                        if (s != null && s.ToLowerInvariant().IndexOf(kw, StringComparison.Ordinal) >= 0) { show = true; break; }
                    }
                }
                r.Visible = show;
            }
        }
    }
}
