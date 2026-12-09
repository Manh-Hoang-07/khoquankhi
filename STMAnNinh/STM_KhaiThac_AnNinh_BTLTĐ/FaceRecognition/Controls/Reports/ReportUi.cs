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
