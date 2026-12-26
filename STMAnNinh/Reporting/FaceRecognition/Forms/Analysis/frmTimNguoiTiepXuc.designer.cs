namespace STM_KhaiThac_AnNinh.Forms.Analysis
{
    partial class frmTimNguoiTiepXuc
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTimNguoiTiepXuc));
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.label8 = new System.Windows.Forms.Label();
            this.flpDoiChieu = new System.Windows.Forms.FlowLayoutPanel();
            this.labelFrom = new System.Windows.Forms.Label();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.labelTo = new System.Windows.Forms.Label();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.lblKhuonMatDaDoiChieu = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.panelGioiHan = new System.Windows.Forms.Panel();
            this.btnDiemMacDinh = new System.Windows.Forms.Button();
            this.lblNguongChinhXac = new System.Windows.Forms.Label();
            this.trackBar1 = new System.Windows.Forms.TrackBar();
            this.label6 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.IDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ChonColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.DateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IDEventFace = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CameraColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IPCamColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dtpTimeFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTimeTo = new System.Windows.Forms.DateTimePicker();
            this.btnDSNhanVien = new System.Windows.Forms.Button();
            this.picKM = new System.Windows.Forms.PictureBox();
            this.btnMoFile = new System.Windows.Forms.Button();
            this.picFileAnh = new System.Windows.Forms.PictureBox();
            this.picLoading2 = new System.Windows.Forms.PictureBox();
            this.doiChieuWorker = new System.ComponentModel.BackgroundWorker();
            this.btnSapXepTheoDiemSo = new System.Windows.Forms.Button();
            this.btnSapXepTheoThoiGian = new System.Windows.Forms.Button();
            this.PagingPanel = new System.Windows.Forms.Panel();
            this.toolStripPaging = new System.Windows.Forms.ToolStrip();
            this.btnFirst = new System.Windows.Forms.ToolStripButton();
            this.btnBackward = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton5 = new System.Windows.Forms.ToolStripButton();
            this.btnForward = new System.Windows.Forms.ToolStripButton();
            this.btnLast = new System.Windows.Forms.ToolStripButton();
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.flpTiepXucGan = new System.Windows.Forms.FlowLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnHienTatCa = new System.Windows.Forms.Button();
            this.picAnhDoiTuong = new System.Windows.Forms.PictureBox();
            this.chkGomNhom = new System.Windows.Forms.CheckBox();
            this.panelGioiHan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picKM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFileAnh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading2)).BeginInit();
            this.PagingPanel.SuspendLayout();
            this.toolStripPaging.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhDoiTuong)).BeginInit();
            this.SuspendLayout();
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "JPEG files (*.jpg)|*.jpg|All files (*.*)|*.*";
            this.saveFileDialog1.Title = "Địa chỉ lưu";
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label8.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(639, 7);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label8.Size = new System.Drawing.Size(418, 31);
            this.label8.TabIndex = 7;
            this.label8.Text = "KHUÔN MẶT TRÙNG KHỚP TÌM KIẾM";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label8.BackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.label8.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpDoiChieu
            // 
            this.flpDoiChieu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpDoiChieu.AutoScroll = true;
            this.flpDoiChieu.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.flpDoiChieu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpDoiChieu.Location = new System.Drawing.Point(639, 41);
            this.flpDoiChieu.Margin = new System.Windows.Forms.Padding(4);
            this.flpDoiChieu.Name = "flpDoiChieu";
            this.flpDoiChieu.Size = new System.Drawing.Size(418, 900);
            this.flpDoiChieu.TabIndex = 6;
            // 
            // labelFrom
            // 
            this.labelFrom.AutoSize = true;
            this.labelFrom.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelFrom.Location = new System.Drawing.Point(426, 67);
            this.labelFrom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelFrom.Name = "labelFrom";
            this.labelFrom.Size = new System.Drawing.Size(28, 18);
            this.labelFrom.TabIndex = 22;
            this.labelFrom.Text = "Từ";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "dd/MM/yyyy";
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(456, 91);
            this.dtpDateTo.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDateTo.Size = new System.Drawing.Size(89, 23);
            this.dtpDateTo.TabIndex = 25;
            // 
            // labelTo
            // 
            this.labelTo.AutoSize = true;
            this.labelTo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelTo.Location = new System.Drawing.Point(420, 94);
            this.labelTo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTo.Name = "labelTo";
            this.labelTo.Size = new System.Drawing.Size(34, 18);
            this.labelTo.TabIndex = 24;
            this.labelTo.Text = "đến";
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CalendarFont = new System.Drawing.Font("Arial", 10F);
            this.dtpDateFrom.CustomFormat = "dd/MM/yyyy";
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(456, 65);
            this.dtpDateFrom.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDateFrom.Size = new System.Drawing.Size(89, 23);
            this.dtpDateFrom.TabIndex = 23;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(417, 122);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.label7.Size = new System.Drawing.Size(65, 20);
            this.label7.TabIndex = 111;
            this.label7.Text = "Camera";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // cbxCamera
            // 
            this.cbxCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCamera.FormattingEnabled = true;
            this.cbxCamera.Items.AddRange(new object[] {
            "Tất cả"});
            this.cbxCamera.Location = new System.Drawing.Point(483, 121);
            this.cbxCamera.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cbxCamera.Name = "cbxCamera";
            this.cbxCamera.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbxCamera.Size = new System.Drawing.Size(138, 24);
            this.cbxCamera.TabIndex = 112;
            // 
            // lblKhuonMatDaDoiChieu
            // 
            this.lblKhuonMatDaDoiChieu.AutoSize = true;
            this.lblKhuonMatDaDoiChieu.Location = new System.Drawing.Point(124, 237);
            this.lblKhuonMatDaDoiChieu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKhuonMatDaDoiChieu.Name = "lblKhuonMatDaDoiChieu";
            this.lblKhuonMatDaDoiChieu.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblKhuonMatDaDoiChieu.Size = new System.Drawing.Size(18, 20);
            this.lblKhuonMatDaDoiChieu.TabIndex = 4;
            this.lblKhuonMatDaDoiChieu.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(-1, 237);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.label3.Size = new System.Drawing.Size(127, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "Số KM đối chiếu:";
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTimKiem.Location = new System.Drawing.Point(421, 147);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Size = new System.Drawing.Size(200, 47);
            this.btnTimKiem.TabIndex = 135;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnTimKiem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimKiem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnTimKiem.FlatAppearance.BorderSize = 1;
            this.btnTimKiem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 98, 196);
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            // 
            // panelGioiHan
            // 
            this.panelGioiHan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelGioiHan.Controls.Add(this.btnDiemMacDinh);
            this.panelGioiHan.Controls.Add(this.lblNguongChinhXac);
            this.panelGioiHan.Controls.Add(this.trackBar1);
            this.panelGioiHan.Controls.Add(this.label6);
            this.panelGioiHan.Location = new System.Drawing.Point(283, 200);
            this.panelGioiHan.Name = "panelGioiHan";
            this.panelGioiHan.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.panelGioiHan.Size = new System.Drawing.Size(337, 58);
            this.panelGioiHan.TabIndex = 133;
            // 
            // btnDiemMacDinh
            // 
            this.btnDiemMacDinh.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnDiemMacDinh.Location = new System.Drawing.Point(241, 2);
            this.btnDiemMacDinh.Name = "btnDiemMacDinh";
            this.btnDiemMacDinh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDiemMacDinh.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnDiemMacDinh.UseVisualStyleBackColor = true;
            this.btnDiemMacDinh.Size = new System.Drawing.Size(92, 23);
            this.btnDiemMacDinh.TabIndex = 307;
            this.btnDiemMacDinh.Text = "Điểm mặc định";
            this.btnDiemMacDinh.Click += new System.EventHandler(this.btnDiemMacDinh_Click);
            this.btnDiemMacDinh.BackColor = System.Drawing.Color.White;
            this.btnDiemMacDinh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDiemMacDinh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnDiemMacDinh.FlatAppearance.BorderSize = 1;
            this.btnDiemMacDinh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnDiemMacDinh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDiemMacDinh.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnDiemMacDinh.Font = new System.Drawing.Font("Segoe UI", 9F);
            // 
            // lblNguongChinhXac
            // 
            this.lblNguongChinhXac.AutoSize = true;
            this.lblNguongChinhXac.ForeColor = System.Drawing.Color.Red;
            this.lblNguongChinhXac.Location = new System.Drawing.Point(146, 7);
            this.lblNguongChinhXac.Name = "lblNguongChinhXac";
            this.lblNguongChinhXac.Size = new System.Drawing.Size(31, 18);
            this.lblNguongChinhXac.TabIndex = 4;
            this.lblNguongChinhXac.Text = "9%";
            this.lblNguongChinhXac.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            // 
            // trackBar1
            // 
            this.trackBar1.Location = new System.Drawing.Point(6, 34);
            this.trackBar1.Maximum = 99;
            this.trackBar1.Minimum = 1;
            this.trackBar1.Name = "trackBar1";
            this.trackBar1.Size = new System.Drawing.Size(326, 45);
            this.trackBar1.TabIndex = 3;
            this.trackBar1.Value = 9;
            this.trackBar1.Scroll += new System.EventHandler(this.trackBar1_Scroll_1);
            this.trackBar1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.trackBar1_MouseUp);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(9, 7);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(134, 18);
            this.label6.TabIndex = 1;
            this.label6.Text = "Ngưỡng đối chiếu";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "Images (*.PNG;*.BMP;*.JPG;*.GIF)|*.PNG;*.BMP;*.JPG;*.GIF|All files (*.*)|*.*";
            this.openFileDialog.Multiselect = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IDColumn,
            this.ChonColumn,
            this.DateColumn,
            this.TimeColumn,
            this.Column1,
            this.IDEventFace,
            this.CameraColumn,
            this.IPCamColumn});
            this.dataGridView1.Location = new System.Drawing.Point(13, 314);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dataGridView1.ColumnHeadersHeight = 32;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(622, 594);
            this.dataGridView1.TabIndex = 3;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseUp);
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.dataGridView1.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(236, 242, 250);
            this.dataGridView1.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dataGridView1.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.dataGridView1.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(51, 153, 255);
            this.dataGridView1.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridView1.RowTemplate.Height = 32;
            // 
            // IDColumn
            // 
            this.IDColumn.HeaderText = "Stt";
            this.IDColumn.Name = "IDColumn";
            this.IDColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IDColumn.Width = 60;
            // 
            // ChonColumn
            // 
            this.ChonColumn.HeaderText = "Chọn";
            this.ChonColumn.Name = "ChonColumn";
            this.ChonColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ChonColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.ChonColumn.Visible = false;
            this.ChonColumn.Width = 60;
            // 
            // DateColumn
            // 
            this.DateColumn.HeaderText = "Ngày giờ";
            this.DateColumn.Name = "DateColumn";
            this.DateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DateColumn.Width = 165;
            // 
            // TimeColumn
            // 
            this.TimeColumn.HeaderText = "Điểm số";
            this.TimeColumn.Name = "TimeColumn";
            this.TimeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Điểm số gốc";
            this.Column1.Name = "Column1";
            this.Column1.Visible = false;
            // 
            // IDEventFace
            // 
            this.IDEventFace.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.IDEventFace.HeaderText = "IDEventFace";
            this.IDEventFace.Name = "IDEventFace";
            this.IDEventFace.Visible = false;
            // 
            // CameraColumn
            // 
            this.CameraColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CameraColumn.HeaderText = "Camera";
            this.CameraColumn.Name = "CameraColumn";
            // 
            // IPCamColumn
            // 
            this.IPCamColumn.HeaderText = "IP Cam";
            this.IPCamColumn.Name = "IPCamColumn";
            this.IPCamColumn.Visible = false;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(13, 271);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Size = new System.Drawing.Size(627, 40);
            this.label2.TabIndex = 139;
            this.label2.Text = "DANH SÁCH SO SÁNH";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.BackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(-2, 0);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label4.Size = new System.Drawing.Size(628, 31);
            this.label4.TabIndex = 0;
            this.label4.Text = "LỰA CHỌN";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label4.BackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.label4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.dtpTimeFrom);
            this.panel1.Controls.Add(this.dtpTimeTo);
            this.panel1.Controls.Add(this.btnDSNhanVien);
            this.panel1.Controls.Add(this.picKM);
            this.panel1.Controls.Add(this.lblKhuonMatDaDoiChieu);
            this.panel1.Controls.Add(this.btnMoFile);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.picFileAnh);
            this.panel1.Controls.Add(this.btnTimKiem);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.panelGioiHan);
            this.panel1.Controls.Add(this.labelFrom);
            this.panel1.Controls.Add(this.cbxCamera);
            this.panel1.Controls.Add(this.dtpDateTo);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.labelTo);
            this.panel1.Controls.Add(this.dtpDateFrom);
            this.panel1.Location = new System.Drawing.Point(13, 7);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(627, 263);
            this.panel1.TabIndex = 2;
            // 
            // dtpTimeFrom
            // 
            this.dtpTimeFrom.CustomFormat = "HH:mm:ss";
            this.dtpTimeFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeFrom.Location = new System.Drawing.Point(547, 65);
            this.dtpTimeFrom.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.dtpTimeFrom.Name = "dtpTimeFrom";
            this.dtpTimeFrom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpTimeFrom.ShowUpDown = true;
            this.dtpTimeFrom.Size = new System.Drawing.Size(75, 23);
            this.dtpTimeFrom.TabIndex = 255;
            this.dtpTimeFrom.Value = new System.DateTime(2010, 8, 2, 0, 0, 0, 0);
            // 
            // dtpTimeTo
            // 
            this.dtpTimeTo.CustomFormat = "HH:mm:ss";
            this.dtpTimeTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeTo.Location = new System.Drawing.Point(547, 91);
            this.dtpTimeTo.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.dtpTimeTo.Name = "dtpTimeTo";
            this.dtpTimeTo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpTimeTo.ShowUpDown = true;
            this.dtpTimeTo.Size = new System.Drawing.Size(75, 23);
            this.dtpTimeTo.TabIndex = 256;
            this.dtpTimeTo.Value = new System.DateTime(2010, 8, 2, 23, 59, 59, 0);
            // 
            // btnDSNhanVien
            // 
            this.btnDSNhanVien.Location = new System.Drawing.Point(483, 4);
            this.btnDSNhanVien.Name = "btnDSNhanVien";
            this.btnDSNhanVien.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDSNhanVien.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnDSNhanVien.UseVisualStyleBackColor = true;
            this.btnDSNhanVien.Size = new System.Drawing.Size(139, 23);
            this.btnDSNhanVien.TabIndex = 254;
            this.btnDSNhanVien.Text = "Danh sách đối tượng";
            this.btnDSNhanVien.Click += new System.EventHandler(this.btnDSNhanVien_Click);
            this.btnDSNhanVien.BackColor = System.Drawing.Color.White;
            this.btnDSNhanVien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDSNhanVien.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnDSNhanVien.FlatAppearance.BorderSize = 1;
            this.btnDSNhanVien.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnDSNhanVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDSNhanVien.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnDSNhanVien.Font = new System.Drawing.Font("Segoe UI", 9F);
            // 
            // picKM
            // 
            this.picKM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picKM.Location = new System.Drawing.Point(282, 35);
            this.picKM.Name = "picKM";
            this.picKM.Size = new System.Drawing.Size(137, 159);
            this.picKM.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picKM.TabIndex = 251;
            this.picKM.TabStop = false;
            // 
            // btnMoFile
            // 
            this.btnMoFile.Location = new System.Drawing.Point(2, 4);
            this.btnMoFile.Name = "btnMoFile";
            this.btnMoFile.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMoFile.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnMoFile.UseVisualStyleBackColor = true;
            this.btnMoFile.Size = new System.Drawing.Size(86, 23);
            this.btnMoFile.TabIndex = 1;
            this.btnMoFile.Text = "Chọn file";
            this.btnMoFile.Click += new System.EventHandler(this.btnMoFile_Click);
            this.btnMoFile.BackColor = System.Drawing.Color.White;
            this.btnMoFile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMoFile.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnMoFile.FlatAppearance.BorderSize = 1;
            this.btnMoFile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnMoFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoFile.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnMoFile.Font = new System.Drawing.Font("Segoe UI", 9F);
            // 
            // picFileAnh
            // 
            this.picFileAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picFileAnh.Location = new System.Drawing.Point(3, 34);
            this.picFileAnh.Name = "picFileAnh";
            this.picFileAnh.Size = new System.Drawing.Size(273, 200);
            this.picFileAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picFileAnh.TabIndex = 145;
            this.picFileAnh.TabStop = false;
            this.picFileAnh.DoubleClick += new System.EventHandler(this.picFileAnh_DoubleClick);
            // 
            // picLoading2
            // 
            this.picLoading2.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoading2.Location = new System.Drawing.Point(992, 269);
            this.picLoading2.Name = "picLoading2";
            this.picLoading2.Size = new System.Drawing.Size(130, 117);
            this.picLoading2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLoading2.TabIndex = 128;
            this.picLoading2.TabStop = false;
            this.picLoading2.Visible = false;
            // 
            // doiChieuWorker
            // 
            this.doiChieuWorker.WorkerReportsProgress = true;
            this.doiChieuWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.doiChieuKhuonMatWorker_DoWork);
            this.doiChieuWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.doiChieuKhuonMatWorker_RunWorkerCompleted);
            // 
            // btnSapXepTheoDiemSo
            // 
            this.btnSapXepTheoDiemSo.Location = new System.Drawing.Point(502, 271);
            this.btnSapXepTheoDiemSo.Name = "btnSapXepTheoDiemSo";
            this.btnSapXepTheoDiemSo.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnSapXepTheoDiemSo.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnSapXepTheoDiemSo.UseVisualStyleBackColor = true;
            this.btnSapXepTheoDiemSo.Size = new System.Drawing.Size(138, 22);
            this.btnSapXepTheoDiemSo.TabIndex = 4;
            this.btnSapXepTheoDiemSo.Text = "Sắp xếp theo Điểm số";
            this.btnSapXepTheoDiemSo.Click += new System.EventHandler(this.btnSapXepTheoDiemSo_Click);
            this.btnSapXepTheoDiemSo.BackColor = System.Drawing.Color.White;
            this.btnSapXepTheoDiemSo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSapXepTheoDiemSo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnSapXepTheoDiemSo.FlatAppearance.BorderSize = 1;
            this.btnSapXepTheoDiemSo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnSapXepTheoDiemSo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSapXepTheoDiemSo.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnSapXepTheoDiemSo.Font = new System.Drawing.Font("Segoe UI", 8F);
            // 
            // btnSapXepTheoThoiGian
            // 
            this.btnSapXepTheoThoiGian.Location = new System.Drawing.Point(502, 292);
            this.btnSapXepTheoThoiGian.Name = "btnSapXepTheoThoiGian";
            this.btnSapXepTheoThoiGian.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnSapXepTheoThoiGian.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnSapXepTheoThoiGian.UseVisualStyleBackColor = true;
            this.btnSapXepTheoThoiGian.Size = new System.Drawing.Size(138, 22);
            this.btnSapXepTheoThoiGian.TabIndex = 5;
            this.btnSapXepTheoThoiGian.Text = "Sắp xếp theo Thời gian";
            this.btnSapXepTheoThoiGian.Click += new System.EventHandler(this.btnSapXepTheoThoiGian_Click);
            this.btnSapXepTheoThoiGian.BackColor = System.Drawing.Color.White;
            this.btnSapXepTheoThoiGian.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSapXepTheoThoiGian.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnSapXepTheoThoiGian.FlatAppearance.BorderSize = 1;
            this.btnSapXepTheoThoiGian.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnSapXepTheoThoiGian.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSapXepTheoThoiGian.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnSapXepTheoThoiGian.Font = new System.Drawing.Font("Segoe UI", 8F);
            // 
            // PagingPanel
            // 
            this.PagingPanel.BackColor = System.Drawing.Color.White;
            this.PagingPanel.Controls.Add(this.toolStripPaging);
            this.PagingPanel.Location = new System.Drawing.Point(12, 912);
            this.PagingPanel.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.PagingPanel.Name = "PagingPanel";
            this.PagingPanel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.PagingPanel.Size = new System.Drawing.Size(623, 29);
            this.PagingPanel.TabIndex = 261;
            // 
            // toolStripPaging
            // 
            this.toolStripPaging.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.toolStripPaging.BackColor = System.Drawing.Color.White;
            this.toolStripPaging.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.toolStripPaging.CanOverflow = false;
            this.toolStripPaging.Dock = System.Windows.Forms.DockStyle.None;
            this.toolStripPaging.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStripPaging.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnFirst,
            this.btnBackward,
            this.toolStripButton1,
            this.toolStripButton2,
            this.toolStripButton3,
            this.toolStripButton4,
            this.toolStripButton5,
            this.btnForward,
            this.btnLast});
            this.toolStripPaging.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.toolStripPaging.Location = new System.Drawing.Point(1, -1);
            this.toolStripPaging.Name = "toolStripPaging";
            this.toolStripPaging.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.toolStripPaging.ShowItemToolTips = false;
            this.toolStripPaging.Size = new System.Drawing.Size(455, 32);
            this.toolStripPaging.TabIndex = 1;
            this.toolStripPaging.Text = "toolStrip1";
            this.toolStripPaging.BackColor = System.Drawing.Color.White;
            this.toolStripPaging.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStripPaging.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            // 
            // btnFirst
            // 
            this.btnFirst.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnFirst.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(131, 29);
            this.btnFirst.Text = "<< Trang đầu";
            this.btnFirst.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // btnBackward
            // 
            this.btnBackward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnBackward.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnBackward.Name = "btnBackward";
            this.btnBackward.Size = new System.Drawing.Size(28, 29);
            this.btnBackward.Text = "...";
            this.btnBackward.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.BackColor = System.Drawing.Color.White;
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(26, 29);
            this.toolStripButton1.Text = "1";
            this.toolStripButton1.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(26, 29);
            this.toolStripButton2.Text = "2";
            this.toolStripButton2.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Size = new System.Drawing.Size(26, 29);
            this.toolStripButton3.Text = "3";
            this.toolStripButton3.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Size = new System.Drawing.Size(26, 29);
            this.toolStripButton4.Text = "4";
            this.toolStripButton4.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton5
            // 
            this.toolStripButton5.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton5.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton5.Name = "toolStripButton5";
            this.toolStripButton5.Size = new System.Drawing.Size(26, 29);
            this.toolStripButton5.Text = "5";
            this.toolStripButton5.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // btnForward
            // 
            this.btnForward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnForward.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnForward.Name = "btnForward";
            this.btnForward.Size = new System.Drawing.Size(28, 29);
            this.btnForward.Text = "...";
            this.btnForward.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // btnLast
            // 
            this.btnLast.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnLast.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnLast.Name = "btnLast";
            this.btnLast.Size = new System.Drawing.Size(135, 29);
            this.btnLast.Tag = "";
            this.btnLast.Text = "Trang cuối >>";
            this.btnLast.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // picLoading
            // 
            this.picLoading.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoading.Location = new System.Drawing.Point(249, 408);
            this.picLoading.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.picLoading.Name = "picLoading";
            this.picLoading.Size = new System.Drawing.Size(134, 131);
            this.picLoading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLoading.TabIndex = 262;
            this.picLoading.TabStop = false;
            this.picLoading.Visible = false;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(249, 542);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(134, 23);
            this.progressBar1.TabIndex = 263;
            this.progressBar1.Visible = false;
            // 
            // flpTiepXucGan
            // 
            this.flpTiepXucGan.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpTiepXucGan.AutoScroll = true;
            this.flpTiepXucGan.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.flpTiepXucGan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpTiepXucGan.Location = new System.Drawing.Point(1062, 41);
            this.flpTiepXucGan.Margin = new System.Windows.Forms.Padding(4);
            this.flpTiepXucGan.Name = "flpTiepXucGan";
            this.flpTiepXucGan.Size = new System.Drawing.Size(845, 900);
            this.flpTiepXucGan.TabIndex = 264;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(1062, 7);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Size = new System.Drawing.Size(845, 31);
            this.label1.TabIndex = 265;
            this.label1.Text = "KHUÔN MẶT TIẾP XÚC GẦN";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.BackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnHienTatCa
            // 
            this.btnHienTatCa.Location = new System.Drawing.Point(1790, 13);
            this.btnHienTatCa.Name = "btnHienTatCa";
            this.btnHienTatCa.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnHienTatCa.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnHienTatCa.UseVisualStyleBackColor = true;
            this.btnHienTatCa.Size = new System.Drawing.Size(120, 28);
            this.btnHienTatCa.TabIndex = 266;
            this.btnHienTatCa.Text = "Hiện tất cả ảnh";
            this.btnHienTatCa.Click += new System.EventHandler(this.btnHienTatCa_Click);
            this.btnHienTatCa.BackColor = System.Drawing.Color.White;
            this.btnHienTatCa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHienTatCa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnHienTatCa.FlatAppearance.BorderSize = 1;
            this.btnHienTatCa.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnHienTatCa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHienTatCa.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnHienTatCa.Font = new System.Drawing.Font("Segoe UI", 10F);
            // 
            // picAnhDoiTuong
            // 
            this.picAnhDoiTuong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnhDoiTuong.Location = new System.Drawing.Point(1062, 392);
            this.picAnhDoiTuong.Name = "picAnhDoiTuong";
            this.picAnhDoiTuong.Size = new System.Drawing.Size(845, 549);
            this.picAnhDoiTuong.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picAnhDoiTuong.TabIndex = 267;
            this.picAnhDoiTuong.TabStop = false;
            // 
            // chkGomNhom
            // 
            this.chkGomNhom.AutoSize = true;
            this.chkGomNhom.Checked = true;
            this.chkGomNhom.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkGomNhom.Location = new System.Drawing.Point(1790, -2);
            this.chkGomNhom.Name = "chkGomNhom";
            this.chkGomNhom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkGomNhom.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.chkGomNhom.Size = new System.Drawing.Size(118, 19);
            this.chkGomNhom.TabIndex = 268;
            this.chkGomNhom.Text = "Gom nhóm          ";
            this.chkGomNhom.UseVisualStyleBackColor = true;
            // 
            // frmTimNguoiTiepXuc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1918, 946);
            this.Controls.Add(this.btnHienTatCa);
            this.Controls.Add(this.chkGomNhom);
            this.Controls.Add(this.picAnhDoiTuong);
            this.Controls.Add(this.picLoading2);
            this.Controls.Add(this.flpTiepXucGan);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.picLoading);
            this.Controls.Add(this.flpDoiChieu);
            this.Controls.Add(this.PagingPanel);
            this.Controls.Add(this.btnSapXepTheoThoiGian);
            this.Controls.Add(this.btnSapXepTheoDiemSo);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label8);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmTimNguoiTiepXuc";
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BackColor = System.Drawing.Color.White;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "zzzzzzzzzzzzzz";
            this.Load += new System.EventHandler(this.frmEventList_Load);
            this.panelGioiHan.ResumeLayout(false);
            this.panelGioiHan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picKM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFileAnh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading2)).EndInit();
            this.PagingPanel.ResumeLayout(false);
            this.PagingPanel.PerformLayout();
            this.toolStripPaging.ResumeLayout(false);
            this.toolStripPaging.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhDoiTuong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.FlowLayoutPanel flpDoiChieu;
        private System.Windows.Forms.PictureBox picLoading2;
        private System.Windows.Forms.Label labelFrom;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.Label labelTo;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbxCamera;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panelGioiHan;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox picFileAnh;
        private System.Windows.Forms.Button btnMoFile;
        private System.ComponentModel.BackgroundWorker doiChieuWorker;
        private System.Windows.Forms.Button btnSapXepTheoDiemSo;
        private System.Windows.Forms.Button btnSapXepTheoThoiGian;
        private System.Windows.Forms.Label lblKhuonMatDaDoiChieu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox picKM;
        private System.Windows.Forms.Button btnDSNhanVien;
        private System.Windows.Forms.Panel PagingPanel;
        private System.Windows.Forms.ToolStrip toolStripPaging;
        private System.Windows.Forms.ToolStripButton btnFirst;
        private System.Windows.Forms.ToolStripButton btnBackward;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripButton toolStripButton2;
        private System.Windows.Forms.ToolStripButton toolStripButton3;
        private System.Windows.Forms.ToolStripButton toolStripButton4;
        private System.Windows.Forms.ToolStripButton toolStripButton5;
        private System.Windows.Forms.ToolStripButton btnForward;
        private System.Windows.Forms.ToolStripButton btnLast;
        private System.Windows.Forms.TrackBar trackBar1;
        private System.Windows.Forms.Label lblNguongChinhXac;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ChonColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDEventFace;
        private System.Windows.Forms.DataGridViewTextBoxColumn CameraColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn IPCamColumn;
        private System.Windows.Forms.PictureBox picLoading;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.FlowLayoutPanel flpTiepXucGan;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnHienTatCa;
        private System.Windows.Forms.PictureBox picAnhDoiTuong;
        private System.Windows.Forms.CheckBox chkGomNhom;
        private System.Windows.Forms.DateTimePicker dtpTimeFrom;
        private System.Windows.Forms.DateTimePicker dtpTimeTo;
        private System.Windows.Forms.Button btnDiemMacDinh;
    }
}