using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using STM_CanhBao.Core.Ui;

namespace STM_CanhBao.Controls.Common
{
    /// <summary>
    /// Bảng màu + vài xử lý động dùng chung cho các form con (cùng kiểu với app Avigilon).
    /// Kiểu dáng tĩnh (font, màu, kích thước) viết trong Designer; ở đây chỉ có phần cần chạy lúc mở form.
    /// </summary>
    public static class AppTheme
    {
        public static readonly Color Blue = Color.FromArgb(0, 79, 159);
        public static readonly Color LightBlue = Color.FromArgb(236, 242, 250);
        public static readonly Color Border = Color.FromArgb(213, 216, 222);
        public static readonly Color FooterBack = Color.FromArgb(240, 240, 240);
        public static readonly Color TextMain = Color.FromArgb(33, 43, 60);
        public static readonly Color TextMuted = Color.FromArgb(110, 120, 135);
        public static readonly Color EditIcon = Color.FromArgb(0, 102, 204);
        public static readonly Color DeleteIcon = Color.FromArgb(220, 53, 69);
        public static readonly Color Success = Color.FromArgb(25, 135, 84);
        public static readonly Color Error = Color.FromArgb(196, 43, 28);

        static Bitmap editIcon, deleteIcon;
        public static Bitmap EditBitmap { get { return editIcon ?? (editIcon = RowIcons.Edit(EditIcon)); } }
        public static Bitmap DeleteBitmap { get { return deleteIcon ?? (deleteIcon = RowIcons.Delete(DeleteIcon)); } }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        /// <summary>Chữ gợi ý mờ trong TextBox (EM_SETCUEBANNER).</summary>
        public static void SetPlaceholder(TextBox tb, string text)
        {
            Action apply = () => SendMessage(tb.Handle, 0x1501, (IntPtr)1, text ?? "");
            if (tb.IsHandleCreated) apply(); else tb.HandleCreated += (s, e) => apply();
        }

        /// <summary>Gán icon Sửa/Xóa cho cột ảnh khai báo trong Designer (ô trống không hiện dấu X đỏ).</summary>
        public static void SetActionIcon(DataGridViewImageColumn col, Bitmap icon, string tooltip)
        {
            col.Image = icon;
            col.DefaultCellStyle.NullValue = icon;
            col.ToolTipText = tooltip;
            col.ImageLayout = DataGridViewImageCellLayout.Normal;
            col.SortMode = DataGridViewColumnSortMode.NotSortable;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        /// <summary>Con trỏ bàn tay + tooltip khi rê chuột lên cột icon của lưới.</summary>
        public static void EnableActionColumns(DataGridView g)
        {
            var tip = new ToolTip();
            g.ShowCellToolTips = false;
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

        /// <summary>Ghi "Tổng số: n ..." theo số dòng đang hiện của lưới.</summary>
        public static void ShowCount(Label lbl, DataGridView g, string unit)
        {
            int n = 0;
            foreach (DataGridViewRow r in g.Rows) if (r.Visible) n++;
            lbl.ForeColor = TextMuted;
            lbl.Text = "Tổng số: " + n + " " + unit;
        }

        /// <summary>Thông báo nhỏ ở chân form: xanh lá khi thành công, đỏ khi lỗi.</summary>
        public static void ShowStatus(Label lbl, string text, bool isError)
        {
            lbl.ForeColor = isError ? Error : Success;
            lbl.Text = text;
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
