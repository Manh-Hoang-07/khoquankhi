using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using FontAwesome.Sharp;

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

        /// <summary>Xếp lại thanh lọc y Processing: thời gian ở trên, các ô lọc ở cột trái, nút Sắp xếp / Xuất file ghim sát mép phải.
        /// flowFilter giữ nguyên các control con (cell*, checkbox, nút Tìm kiếm, nút tracking); chỉ tách btnSort/btnExport ra flowTools,
        /// và đổi flowFilter thành hàng trong tblRow (cột 100% + cột AutoSize) nằm dưới time trong flowRoot.</summary>
        public static void BuildFilterRow(Panel panelFilter, Control time, FlowLayoutPanel flowFilter,
            IconButton btnSort, IconButton btnExport, int width = 0)
        {
            var flowRoot = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                Location = new Point(12, 8),
                Margin = new Padding(0),
                Name = "flowRoot",
                WrapContents = false,
            };
            time.Margin = new Padding(0, 0, 0, 6);
            time.Dock = DockStyle.None;
            flowRoot.Controls.Add(time);

            var tblRow = new TableLayoutPanel
            {
                ColumnCount = 2,
                Margin = new Padding(0),
                Name = "tblRow",
                RowCount = 1,
                TabIndex = 1,
            };
            tblRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tblRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // y Processing (flowFields): tự co, Margin/Padding 0, không Dock; các cell* là FlowLayoutPanel
            // TopDown (nhãn trên, ô dưới) nên hàng thẳng hàng thay vì TableLayoutPanel 2 hàng lệch trục.
            flowFilter.Margin = new Padding(0);
            flowFilter.Padding = new Padding(0);
            flowFilter.Dock = DockStyle.None;
            flowFilter.AutoSize = true;
            flowFilter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowFilter.FlowDirection = FlowDirection.LeftToRight;
            tblRow.Controls.Add(flowFilter, 0, 0);

            var flowTools = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                Margin = new Padding(16, 0, 0, 4),
                Name = "flowTools",
                TabIndex = 1,
                WrapContents = false,
            };
            flowTools.Controls.Add(btnSort);
            flowTools.Controls.Add(btnExport);
            // y designer frmBCBienSo (btnSort/btnExport): Size 124x27, Padding (8,0,22,0),
            // Margin (0,20,0,4) / (6,20,8,4), ImageAlign/TextAlign MiddleLeft, ImageBeforeText.
            // BuildFilterRow từng set Size 25 + Margin 0 nên hai nút này thấp hơn các ô lọc.
            btnSort.Size = new Size(btnSort.Width, 27);
            btnSort.Margin = new Padding(0, 20, 0, 4);
            btnSort.Padding = new Padding(8, 0, 22, 0);
            btnSort.ImageAlign = ContentAlignment.MiddleLeft;
            btnSort.TextAlign = ContentAlignment.MiddleLeft;
            btnSort.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnExport.Size = new Size(btnExport.Width, 27);
            btnExport.Margin = new Padding(6, 20, 8, 4);
            btnExport.Padding = new Padding(8, 0, 22, 0);
            btnExport.ImageAlign = ContentAlignment.MiddleLeft;
            btnExport.TextAlign = ContentAlignment.MiddleLeft;
            btnExport.TextImageRelation = TextImageRelation.ImageBeforeText;
            tblRow.Controls.Add(flowTools, 1, 0);

            flowRoot.Controls.Add(tblRow);
            // flowFilter/time đã được chuyển vào flowRoot/tblRow ở trên: chỉ bỏ các control cũ còn sót (vd textBox1 ẩn)
            for (int i = panelFilter.Controls.Count - 1; i >= 0; i--)
            {
                Control old = panelFilter.Controls[i];
                if (!ReferenceEquals(old, time) && !ReferenceEquals(old, flowFilter))
                    panelFilter.Controls.RemoveAt(i);
            }
            // Không AutoSize cho panelFilter: nó Dock=Top với Size cố định từ designer,
            // AutoSize bị dời sang 2 phía của control khác khiến chiều cao không ổn định.
            // panelFilter.Height được set tường minh trong LayoutRow.
            panelFilter.Padding = new Padding(12, 8, 12, 10);
            panelFilter.Controls.Add(flowRoot);

            // nút Tìm kiếm / checkbox / nút tracking thẳng hàng với các ô (bỏ qua chiều cao nhãn phía trên ô)
            // y designer frmBCBienSo (btnFind): Margin (0, 20, 8, 4) Size 112x27; BuildFilterRow
            // từng ghi đè Margin (4,18,0,4) Size 104x25 nên nút Tìm kiếm bị dịch lên khỏi đáy hàng
            // (screenshot: nút Tìm kiếm cao hơn các ô lọc, lệch trục).
            IconButton btnFind = null;
            foreach (Control c in flowFilter.Controls)
                if (c.Name == "btnFind") btnFind = c as IconButton;
            if (btnFind != null)
            {
                btnFind.Size = new Size(112, 27);
                btnFind.Margin = new Padding(0, 20, 8, 4);
            }
            foreach (Control c in flowFilter.Controls)
            {
                if (c is CheckBox)
                {
                    // y designer frmBCBienSoAnh (chkXoaTam): Height 27, Margin (0, 22, 12, 4)
                    c.Height = 27;
                    c.Margin = new Padding(c.Margin.Left, 22, Math.Max(8, c.Margin.Right), 4);
                }
                else if (c is IconButton && !ReferenceEquals(c, btnFind))
                {
                    // nút tracking (Chọn tracking / Tracking / Khôi phục): cùng đáy hàng, không chiếm 2 hàng
                    c.Height = 27;
                    c.Margin = new Padding(8, 20, 8, 4);
                }
            }
            // panelFilter đã Dock=Top (Size cố định từ designer, không AutoSize) nên
            // panelFilter.Height không được tính lại: chỉ có tblRow được set Size, phần dưới
            // hàng lọc bị cắt (screenshot frmBCNguoi: ComboBox chỉ hiện nửa dưới). Phải set
            // panelFilter.Height = PreferredHeight(flowRoot) + Padding.Vertical, và gọi lại khi
            // layout xong (GetPreferredSize lúc ctor vẫn ra 0 vì control chưa có handle).
            void LayoutRow()
            {
                int w = width > 0 ? width : panelFilter.ClientSize.Width - panelFilter.Padding.Horizontal;
                if (w < 400) w = 400;
                int fieldsMax = Math.Max(200, w - flowTools.Width - flowTools.Margin.Horizontal);
                flowFilter.MaximumSize = new Size(fieldsMax, 0);
                int h = Math.Max(flowFilter.GetPreferredSize(new Size(fieldsMax, 0)).Height, flowTools.Height + flowTools.Margin.Vertical);
                var size = new Size(w, h);
                if (tblRow.Size != size)
                {
                    tblRow.Size = size;
                    panelFilter.Height = flowRoot.GetPreferredSize(new Size(w, 0)).Height + panelFilter.Padding.Vertical;
                }
                // GetPreferredSize có thể chưa đúng khi handle chưa tạo: dời việc set Height
                // sang sau khi control đã layout xong.
                if (panelFilter.IsHandleCreated) panelFilter.BeginInvoke(new Action(() =>
                {
                    flowRoot.PerformLayout();
                    panelFilter.PerformLayout();
                    panelFilter.Height = flowRoot.GetPreferredSize(new Size(w, 0)).Height + panelFilter.Padding.Vertical;
                }));
            }
            panelFilter.SizeChanged += (s, e) => LayoutRow();
            LayoutRow();
        }

        /// <summary>Đồng bộ nhãn ô lọc y Processing: font Segoe UI 8.75, màu (95,104,116), margin (1,0,0,3).</summary>
        public static void StyleFieldLabel(Label l)
        {
            l.Font = new Font("Segoe UI", 8.75F);
            l.ForeColor = Color.FromArgb(95, 104, 116);
            l.Margin = new Padding(1, 0, 0, 3);
        }

        /// <summary>Đồng bộ ô chọn/text ô lọc y Processing: font 9.5, margin 0, DropDownList.</summary>
        public static void StyleFieldInput(Control c)
        {
            c.Font = new Font("Segoe UI", 9.5F);
            c.Margin = new Padding(0);
            var cb = c as ComboBox;
            if (cb != null) cb.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        /// <summary>Đồng bộ bảng nhãn/giá trị (tblInfo) y Processing: nền (248,249,251), padding 10,8,10,8,
        /// cột nhãn tự co + cột giá trị 100%, margin (0,0,0,10); nhãn font 9 màu (95,104,116),
        /// giá trị font 9 bold màu (30,36,44). Dùng cho cả 3 báo cáo sự kiện Reporting.</summary>
        public static void StyleInfoTable(TableLayoutPanel tbl, params KeyValuePair<Label, Label>[] rows)
        {
            tbl.BackColor = Color.FromArgb(248, 249, 251);
            tbl.Padding = new Padding(10, 8, 10, 8);
            tbl.Margin = new Padding(0, 0, 0, 10);
            if (tbl.ColumnCount >= 2)
            {
                tbl.ColumnStyles.Clear();
                tbl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            }
            foreach (var r in rows)
            {
                r.Key.Font = new Font("Segoe UI", 9F);
                r.Key.ForeColor = Color.FromArgb(95, 104, 116);
                // y designer frmBCBienSo (lblCameraKey): Margin (0,3,0,3), không thêm 16px phải
                r.Key.Margin = new Padding(0, 3, 0, 3);
                r.Key.AutoSize = true;
                // y Processing: giá trị AutoSize (không Dock=Fill), font 9 bold, tối đa 290px; không ghi đè AutoSize/Margin đã đặt ở designer
                r.Value.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                r.Value.ForeColor = Color.FromArgb(30, 36, 44);
                r.Value.AutoSize = true;
                r.Value.Margin = new Padding(0, 3, 0, 3);
                if (r.Value.MaximumSize.Width == 0) r.Value.MaximumSize = new Size(290, 0);
            }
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
