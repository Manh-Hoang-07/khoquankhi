using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using FontAwesome.Sharp;
using STM_AnNinh.Controls;
using STM_AnNinh.Controls.Reports;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Integration;

namespace STM_AnNinh.Forms.Vehicles
{
    /// <summary>
    /// Đăng ký biển số qua ảnh chụp: chọn / dán / kéo thả ảnh, nhận dạng bằng server ANPR, chọn biển số
    /// (có thể sửa lại) rồi điền vào form đăng ký xe.
    /// </summary>
    public class PlateFromImageForm : Form
    {
        readonly PictureBox pic = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(40, 40, 40) };
        readonly Label lblHint = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.Gainsboro, BackColor = Color.Transparent };
        readonly DataGridView grid = new DataGridView { Dock = DockStyle.Fill };
        readonly AppTextBox txtPlate = new AppTextBox { Height = 36, CharacterCasing = CharacterCasing.Upper, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold) };
        readonly AppTextBox txtType = new AppTextBox { Height = 36 };
        readonly AppTextBox txtColor = new AppTextBox { Height = 36 };
        readonly Button btnOpen = Btn(ReportText.T("Chọn ảnh...", "Open image..."), 116, AppButtonStyle.Secondary, IconChar.FolderOpen);
        readonly Button btnPaste = Btn(ReportText.T("Dán ảnh", "Paste image"), 100, AppButtonStyle.Secondary, IconChar.Paste);
        readonly Button btnRecognize = Btn(ReportText.T("Nhận dạng", "Recognize"), 116, AppButtonStyle.Primary, IconChar.MagnifyingGlass);
        readonly Button btnOk = Btn(ReportText.T("Dùng biển số này", "Use this plate"), 170, AppButtonStyle.Primary, IconChar.Check);
        readonly Button btnCancel = Btn(ReportText.T("Hủy", "Cancel"), 90, AppButtonStyle.Secondary, IconChar.Xmark);
        readonly Label lblStatus = new Label { AutoSize = false, Height = 44, Dock = DockStyle.Bottom, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(110, 120, 135) };

        static AppButton Btn(string text, int width, AppButtonStyle style, IconChar icon)
        {
            return new AppButton { Text = text, Width = width, Height = 36, ButtonStyle = style, Icon = icon, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Margin = new Padding(0, 0, 8, 0) };
        }

        static void StyleResultGrid(DataGridView g)
        {
            g.AllowUserToAddRows = false; g.AllowUserToDeleteRows = false; g.AllowUserToResizeRows = false;
            g.ReadOnly = true; g.MultiSelect = false; g.RowHeadersVisible = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.BackgroundColor = Color.White; g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 36; g.RowTemplate.Height = 36;
            g.GridColor = Color.FromArgb(225, 225, 225);
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 79, 159);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 79, 159);
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(236, 242, 250);
            g.DefaultCellStyle.ForeColor = Color.FromArgb(33, 43, 60);
            g.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 153, 255);
            g.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        string imagePath;
        List<RecognizedPlate> plates = new List<RecognizedPlate>();
        int session;

        public string Plate { get { return txtPlate.Text.Trim(); } }
        public string VehicleType { get { return txtType.Text.Trim(); } }
        public string VehicleColor { get { return txtColor.Text.Trim(); } }

        public PlateFromImageForm(string initialImage = null)
        {
            Text = ReportText.T("Nhận dạng biển số từ ảnh", "Recognize plate from image");
            Font = new Font("Segoe UI", 9.5F);
            BackColor = Color.White;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1100, 640);
            MinimumSize = new Size(900, 560);
            ShowIcon = false;
            ShowInTaskbar = false;
            MinimizeBox = false;
            KeyPreview = true;
            AllowDrop = true;

            var picPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 16, 8, 16) };
            lblHint.Text = ReportText.T("Chọn ảnh, dán ảnh (Ctrl+V) hoặc kéo thả file ảnh vào đây", "Open, paste (Ctrl+V) or drop an image here");
            pic.Controls.Add(lblHint);
            pic.Paint += PaintPlates;
            picPanel.Controls.Add(pic);

            var side = new Panel { Dock = DockStyle.Right, Width = 400, Padding = new Padding(8, 8, 16, 8) };
            var tools = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, WrapContents = false };
            tools.Controls.Add(btnOpen);
            tools.Controls.Add(btnPaste);
            tools.Controls.Add(btnRecognize);

            var lblResults = new Label { Text = ReportText.T("Biển số nhận dạng được:", "Recognized plates:"), Dock = DockStyle.Top, Height = 28, TextAlign = ContentAlignment.BottomLeft, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(33, 43, 60) };
            StyleResultGrid(grid);
            grid.Columns.Add("plate", ReportText.T("Biển số", "Plate"));
            grid.Columns.Add("type", ReportText.T("Loại xe", "Vehicle"));
            grid.Columns.Add("pcolor", ReportText.T("Màu biển", "Plate color"));
            grid.Columns.Add("conf", ReportText.T("Tin cậy", "Conf."));
            grid.Columns[0].FillWeight = 140;
            grid.Columns[3].FillWeight = 60;
            grid.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 2, 0, 6) };
            gridPanel.Controls.Add(grid);

            var fields = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 200, ColumnCount = 2, Padding = new Padding(0, 8, 0, 0) };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            AddField(fields, ReportText.T("Biển số:", "Plate:"), txtPlate);
            AddField(fields, ReportText.T("Loại xe:", "Vehicle:"), txtType);
            AddField(fields, ReportText.T("Màu xe:", "Color:"), txtColor);
            var okRow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Margin = new Padding(0, 8, 0, 0) };
            btnCancel.Margin = new Padding(0); btnOk.Margin = new Padding(8, 0, 0, 0);
            okRow.Controls.Add(btnCancel);
            okRow.Controls.Add(btnOk);
            fields.Controls.Add(okRow, 0, 3);
            fields.SetColumnSpan(okRow, 2);

            side.Controls.Add(gridPanel);
            side.Controls.Add(lblResults);
            side.Controls.Add(tools);
            side.Controls.Add(fields);
            side.Controls.Add(lblStatus);

            Controls.Add(picPanel);
            Controls.Add(side);

            AcceptButton = btnOk;
            CancelButton = btnCancel;
            btnOk.Enabled = false;
            btnRecognize.Enabled = false;
            btnOk.DialogResult = DialogResult.OK;
            btnCancel.DialogResult = DialogResult.Cancel;

            btnOpen.Click += (s, e) => OpenImage();
            btnPaste.Click += (s, e) => PasteImage();
            btnRecognize.Click += (s, e) => Recognize();
            pic.DoubleClick += (s, e) => OpenImage();
            lblHint.DoubleClick += (s, e) => OpenImage();
            txtPlate.TextChanged += (s, e) => btnOk.Enabled = Plate.Length > 0;
            grid.SelectionChanged += (s, e) => UseSelected();
            KeyDown += (s, e) => { if (e.Control && e.KeyCode == Keys.V && !(ActiveControl is TextBox)) { PasteImage(); e.Handled = true; } };
            DragEnter += (s, e) => e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
            DragDrop += (s, e) =>
            {
                var files = e.Data.GetData(DataFormats.FileDrop) as string[];
                if (files != null && files.Length > 0) SetImage(files[0]);
            };
            lblStatus.Text = ReportText.T("Ảnh nên chụp rõ biển số, không quá nghiêng.", "Use a clear photo of the plate.");
            if (!string.IsNullOrEmpty(initialImage)) Shown += (s, e) => SetImage(initialImage);
        }

        static void AddField(TableLayoutPanel t, string label, Control c)
        {
            int row = t.RowCount++;
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            t.Controls.Add(new Label { Text = label.TrimEnd(':'), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(33, 43, 60) }, 0, row);
            c.Anchor = AnchorStyles.Left | AnchorStyles.Right; c.Margin = new Padding(3, 4, 3, 4);
            t.Controls.Add(c, 1, row);
        }

        void OpenImage()
        {
            using (var d = new OpenFileDialog
            {
                Title = ReportText.T("Chọn ảnh có biển số", "Choose an image with a license plate"),
                Filter = ReportText.T("Ảnh", "Images") + " (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|" + ReportText.T("Tất cả", "All files") + " (*.*)|*.*",
            })
            {
                if (d.ShowDialog(this) == DialogResult.OK) SetImage(d.FileName);
            }
        }

        void PasteImage()
        {
            try
            {
                if (Clipboard.ContainsFileDropList())
                {
                    var files = Clipboard.GetFileDropList();
                    if (files.Count > 0) { SetImage(files[0]); return; }
                }
                if (!Clipboard.ContainsImage())
                {
                    lblStatus.Text = ReportText.T("Bộ nhớ tạm không có ảnh.", "The clipboard has no image.");
                    return;
                }
                string path = Path.Combine(Path.GetTempPath(), "CMS-AIS_paste_" + DateTime.Now.ToString("HHmmss_fff") + ".png");
                using (var img = Clipboard.GetImage()) img.Save(path, System.Drawing.Imaging.ImageFormat.Png);
                SetImage(path);
            }
            catch (Exception ex)
            {
                lblStatus.Text = ReportText.T("Không dán được ảnh: ", "Could not paste the image: ") + ex.Message;
            }
        }

        void SetImage(string path)
        {
            var img = ReportImages.Load(path);
            if (img == null)
            {
                MessageBox.Show(this, ReportText.T("Không đọc được ảnh:\n", "The image could not be read:\n") + path, StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            imagePath = path;
            var old = pic.Image;
            pic.Image = img;
            old?.Dispose();
            lblHint.Visible = false;
            plates.Clear();
            grid.Rows.Clear();
            btnRecognize.Enabled = true;
            Recognize();
        }

        async void Recognize()
        {
            if (imagePath == null) return;
            int my = ++session;
            string path = imagePath;
            btnRecognize.Enabled = btnOpen.Enabled = btnPaste.Enabled = false;
            UseWaitCursor = true;
            lblStatus.Text = ReportText.T("Đang nhận dạng biển số...", "Recognizing...");
            try
            {
                var found = await Task.Run(() => PlateRecognitionClient.Recognize(path));
                if (my != session || IsDisposed) return;
                ShowPlates(found);
            }
            catch (Exception ex)
            {
                if (my != session || IsDisposed) return;
                Configuration.logger.Error("Nhận dạng biển số từ ảnh: " + ex);
                lblStatus.Text = ReportText.T("Lỗi: ", "Error: ") + ex.Message + ReportText.T(" — có thể nhập biển số bằng tay.", " — you can type the plate manually.");
            }
            finally
            {
                if (my == session && !IsDisposed)
                {
                    btnRecognize.Enabled = btnOpen.Enabled = btnPaste.Enabled = true;
                    UseWaitCursor = false;
                }
            }
        }

        /// <summary>Hiện danh sách biển số và chọn sẵn biển đầu tiên.</summary>
        public void ShowPlates(List<RecognizedPlate> found)
        {
            plates = found ?? new List<RecognizedPlate>();
            grid.Rows.Clear();
            foreach (var p in plates)
                grid.Rows.Add(p.Plate, p.VehicleTypeName, p.PlateColorName, p.Confidence > 0 ? (p.Confidence <= 1 ? p.Confidence * 100 : p.Confidence).ToString("0") + "%" : "");
            pic.Invalidate();
            if (plates.Count == 0)
                lblStatus.Text = ReportText.T("Không tìm thấy biển số trong ảnh. Có thể nhập biển số bằng tay.", "No plate found. You can type the plate manually.");
            else
            {
                lblStatus.Text = string.Format(ReportText.T("Tìm thấy {0} biển số. Chọn biển số cần đăng ký, sửa lại nếu cần.", "Found {0} plate(s). Pick one and correct it if needed."), plates.Count);
                grid.Rows[0].Selected = true;
                UseSelected();
            }
        }

        void UseSelected()
        {
            if (grid.SelectedRows.Count == 0) return;
            int i = grid.SelectedRows[0].Index;
            if (i < 0 || i >= plates.Count) return;
            var p = plates[i];
            txtPlate.Text = p.Plate;
            txtType.Text = p.VehicleTypeName;
            txtColor.Text = p.VehicleColorName;
            pic.Invalidate();
        }

        /// <summary>Khung các biển số trên ảnh (biển đang chọn màu vàng).</summary>
        void PaintPlates(object sender, PaintEventArgs e)
        {
            if (pic.Image == null || plates.Count == 0) return;
            float scale = Math.Min((float)pic.ClientSize.Width / pic.Image.Width, (float)pic.ClientSize.Height / pic.Image.Height);
            float ox = (pic.ClientSize.Width - pic.Image.Width * scale) / 2, oy = (pic.ClientSize.Height - pic.Image.Height * scale) / 2;
            int selected = grid.SelectedRows.Count > 0 ? grid.SelectedRows[0].Index : -1;
            for (int i = 0; i < plates.Count; i++)
            {
                var r = plates[i].PlateRect;
                if (r.Width <= 0 || r.Height <= 0) continue;
                using (var pen = new Pen(i == selected ? Color.Yellow : Color.Lime, i == selected ? 3 : 2))
                    e.Graphics.DrawRectangle(pen, ox + r.X * scale, oy + r.Y * scale, r.Width * scale, r.Height * scale);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            session++;
            pic.Image?.Dispose();
            base.OnFormClosed(e);
        }

        /// <summary>
        /// Thêm nút "Nhận dạng từ ảnh..." cạnh ô biển số của form đăng ký xe; kết quả điền vào ô biển số, loại xe, màu xe.
        /// </summary>
        public static void AttachTo(Form owner, Control plate, Control vehicleType, Control vehicleColor, Control trigger)
        {
            trigger.Click += (s, e) =>
            {
                using (var f = new PlateFromImageForm())
                {
                    if (f.ShowDialog(owner) != DialogResult.OK) return;
                    plate.Text = f.Plate;
                    if (f.VehicleType != "") vehicleType.Text = f.VehicleType;
                    if (f.VehicleColor != "") vehicleColor.Text = f.VehicleColor;
                }
            };
        }
    }
}
