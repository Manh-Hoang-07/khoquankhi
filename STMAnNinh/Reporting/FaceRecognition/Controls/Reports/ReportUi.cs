using System.Drawing;
using System.Windows.Forms;

namespace STM_KhaiThac_AnNinh.Controls.Reports
{
    /// <summary>Kiểu giao diện chung của các form báo cáo (theo các form hiện có: Segoe UI 9, tiêu đề và header lưới màu xanh 0,79,159).</summary>
    public static class ReportUi
    {
        public static readonly Color Blue = Color.FromArgb(0, 79, 159);
        public static readonly Color LightBlue = Color.FromArgb(236, 242, 250);
        public static readonly Font NormalFont = new Font("Segoe UI", 9F);
        public static readonly Font BoldFont = new Font("Segoe UI", 9F, FontStyle.Bold);

        public static void StyleForm(Form f, string title)
        {
            f.Text = title;
            f.Font = NormalFont;
            f.BackColor = Color.White;
            f.StartPosition = FormStartPosition.CenterParent;
            f.WindowState = FormWindowState.Maximized;
            f.MinimumSize = new Size(1000, 640);
            f.KeyPreview = true;
            f.ShowIcon = false;
            f.ShowInTaskbar = false;
        }

        public static Label TitleBar(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Blue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
            };
        }

        /// <summary>Cho vùng lọc cao vừa đủ khi hàng bộ lọc tự xuống dòng (AutoSize của Panel không tính được trường hợp này).</summary>
        public static void FitHeight(Panel filter, Control rows)
        {
            System.Action fit = () => filter.Height = rows.Bottom + filter.Padding.Bottom;
            rows.SizeChanged += (s, e) => fit();
            rows.LocationChanged += (s, e) => fit();
            fit();
        }

        /// <summary>Nút "Sắp xếp" giống app Avigilon: bấm xổ menu; lựa chọn vẫn lưu ở combo (ẩn) mà form đang đọc.</summary>
        public static void BindSortButton(FontAwesome.Sharp.IconButton button, ContextMenuStrip menu, ComboBox combo)
        {
            System.Action show = () =>
            {
                bool oldest = combo.SelectedIndex > 0;
                button.IconChar = oldest ? FontAwesome.Sharp.IconChar.ArrowUpWideShort : FontAwesome.Sharp.IconChar.ArrowDownWideShort;
                button.Text = STM_KhaiThac_AnNinh.Lang.T(oldest ? "Cũ nhất" : "Mới nhất");
            };
            combo.SelectedIndexChanged += (s, e) => show();
            button.Click += (s, e) =>
            {
                menu.Items.Clear();
                for (int i = 0; i < combo.Items.Count; i++)
                {
                    int index = i;
                    var item = new ToolStripMenuItem(combo.GetItemText(combo.Items[i]), null, (a, b) => combo.SelectedIndex = index);
                    item.Checked = i == combo.SelectedIndex;
                    menu.Items.Add(item);
                }
                menu.Show(button, 0, button.Height);
            };
            button.Paint += DrawDropDownArrow;
            show();
        }

        /// <summary>Vẽ mũi tên xổ xuống (chevron) sát mép phải của nút có menu (gọi trong sự kiện Paint của nút).</summary>
        public static void DrawDropDownArrow(object sender, PaintEventArgs e)
        {
            var b = (Control)sender;
            int cx = b.Width - 13, cy = b.Height / 2;
            var g = e.Graphics;
            var mode = g.SmoothingMode;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var pen = new Pen(b.Enabled ? Color.FromArgb(95, 104, 116) : Color.Silver, 1.6f))
                g.DrawLines(pen, new[] { new PointF(cx - 4, cy - 2), new PointF(cx, cy + 2), new PointF(cx + 4, cy - 2) });
            g.SmoothingMode = mode;
        }

        /// <summary>Đường kẻ mảnh ở mép dưới thanh lọc, tách khỏi bảng kết quả.</summary>
        public static void DrawBottomLine(Control c, Graphics g)
        {
            using (var pen = new Pen(Color.FromArgb(222, 226, 232)))
                g.DrawLine(pen, 0, c.Height - 1, c.Width, c.Height - 1);
        }

        public static void StyleGrid(DataGridView g)
        {
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.RowHeadersVisible = false;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.FixedSingle;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 32;
            g.ColumnHeadersDefaultCellStyle.BackColor = Blue;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Blue;
            g.ColumnHeadersDefaultCellStyle.Font = BoldFont;
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            g.AlternatingRowsDefaultCellStyle.BackColor = LightBlue;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 153, 255);
            g.RowTemplate.Height = 26;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        /// <summary>Lưới báo cáo sự kiện y Processing: các cột hiển thị giãn theo FillWeight (không còn giữ Width cố định
        /// của designer), một dòng một hàng, tiêu đề không xuống dòng. Cột ẩn vẫn giữ trong designer để các handler lấy theo tên cột.
        /// visibleNames / fillWeights song song: thứ tự cột hiển thị và trọng số giãn (Processing dùng Time 1.5, Camera 1.6, Ghi chú 2).</summary>
        public static void StyleEventGrid(DataGridView g, string[] visibleNames, float[] fillWeights)
        {
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.ColumnHeadersHeight = 32;
            g.RowTemplate.Height = 26;
            g.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            // Đẩy hết cột hiển thị về cuối danh sách (DisplayIndex hợp lệ < Columns.Count) rồi
            // đặt lại theo thứ tự yêu cầu. Không dùng chỉ số lớn (vd 1000) vì DataGridView
            // ném ArgumentOutOfRangeException khi DisplayIndex >= số cột -> constructor form chết,
            // MainForm vẫn mở một vùng đen chưa vẽ.
            int n = g.Columns.Count;
            for (int i = 0; i < visibleNames.Length; i++)
            {
                var c = g.Columns[visibleNames[i]];
                c.DisplayIndex = n - 1 - i;
                c.FillWeight = fillWeights[i] * 100;
            }
            for (int i = 0; i < visibleNames.Length; i++)
                g.Columns[visibleNames[i]].DisplayIndex = i;
        }

        public static Button Button(string text, int width = 0)
        {
            var b = new Button
            {
                Text = text,
                Height = 25,
                UseVisualStyleBackColor = true,
                Margin = new Padding(3, 0, 3, 0),
            };
            if (width > 0) b.Width = width; else b.AutoSize = true;
            return b;
        }

        /// <summary>Nút tìm kiếm của các báo cáo: nền xanh, chữ trắng, đồng nhất.</summary>
        public static void StylePrimary(Button b)
        {
            b.UseVisualStyleBackColor = false;
            b.BackColor = Blue;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Font = new Font(b.Font, FontStyle.Bold);
        }

        public static Button PrimaryButton(string text, int width = 0)
        {
            var b = Button(text, width);
            b.UseVisualStyleBackColor = false;
            b.BackColor = Blue;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Font = BoldFont;
            return b;
        }

        public static Label FieldLabel(string text, int width = 0)
        {
            var l = new Label { Text = text, Height = 24, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(6, 2, 2, 0) };
            if (width > 0) l.Width = width; else l.AutoSize = true;
            return l;
        }

        public static ComboBox Combo(int width)
        {
            return new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = width, Margin = new Padding(2, 2, 2, 0) };
        }
    }
}
