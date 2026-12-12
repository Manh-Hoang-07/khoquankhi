namespace STM_AnNinh.Forms.Setup.Devices
{
    partial class frmMayXuLy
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
            System.Windows.Forms.DataGridViewCellStyle styleHeader = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styleAlt = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styleCell = new System.Windows.Forms.DataGridViewCellStyle();
            styleHeader.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            styleHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            styleHeader.ForeColor = System.Drawing.Color.White;
            styleHeader.SelectionBackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            styleHeader.SelectionForeColor = System.Drawing.Color.White;
            styleAlt.BackColor = System.Drawing.Color.FromArgb(236, 242, 250);
            styleCell.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            styleCell.SelectionBackColor = System.Drawing.Color.FromArgb(51, 153, 255);
            styleCell.SelectionForeColor = System.Drawing.Color.White;
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.grpMay = new System.Windows.Forms.GroupBox();
            this.dgvMay = new System.Windows.Forms.DataGridView();
            this.colMayId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMayTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMayTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMayHostName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMayIp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMayPhienBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaySoCamera = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMayToiDa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMayNhipTim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMayGhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlChiTiet = new System.Windows.Forms.Panel();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.chkHoatDong = new System.Windows.Forms.CheckBox();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.lblMaxCamGoiY = new System.Windows.Forms.Label();
            this.numMaxCam = new System.Windows.Forms.NumericUpDown();
            this.lblMaxCam = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.lblSoMayGiaTri = new System.Windows.Forms.Label();
            this.lblSoMay = new System.Windows.Forms.Label();
            this.grpCamera = new System.Windows.Forms.GroupBox();
            this.dgvCamera = new System.Windows.Forms.DataGridView();
            this.colCamId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCamNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCamTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCamBat = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCamO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCamNguon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlChuyen = new System.Windows.Forms.Panel();
            this.lblChuyenGhiChu = new System.Windows.Forms.Label();
            this.btnChuyen = new System.Windows.Forms.Button();
            this.cboMayDich = new System.Windows.Forms.ComboBox();
            this.lblChuyen = new System.Windows.Forms.Label();
            this.pnlDuoi = new System.Windows.Forms.Panel();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.grpMay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMay)).BeginInit();
            this.pnlChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxCam)).BeginInit();
            this.grpCamera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCamera)).BeginInit();
            this.pnlChuyen.SuspendLayout();
            this.pnlDuoi.SuspendLayout();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            //
            // splitMain
            //
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(10, 10);
            this.splitMain.Name = "splitMain";
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // splitMain.Panel1
            //
            this.splitMain.Panel1.Controls.Add(this.grpMay);
            this.splitMain.Panel1MinSize = 200;
            //
            // splitMain.Panel2
            //
            this.splitMain.Panel2.Controls.Add(this.grpCamera);
            this.splitMain.Panel2MinSize = 160;
            this.splitMain.Size = new System.Drawing.Size(1000, 582);
            this.splitMain.SplitterDistance = 300;
            this.splitMain.SplitterWidth = 6;
            this.splitMain.TabIndex = 0;
            //
            // grpMay
            //
            this.grpMay.Controls.Add(this.dgvMay);
            this.grpMay.Controls.Add(this.pnlChiTiet);
            this.grpMay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpMay.Location = new System.Drawing.Point(0, 0);
            this.grpMay.Name = "grpMay";
            this.grpMay.Padding = new System.Windows.Forms.Padding(8);
            this.grpMay.Size = new System.Drawing.Size(1000, 300);
            this.grpMay.TabIndex = 0;
            this.grpMay.TabStop = false;
            this.grpMay.Text = "Danh sách máy xử lý";
            //
            // dgvMay
            //
            this.dgvMay.AllowUserToAddRows = false;
            this.dgvMay.AllowUserToDeleteRows = false;
            this.dgvMay.AllowUserToResizeRows = false;
            this.dgvMay.BackgroundColor = System.Drawing.Color.White;
            this.dgvMay.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMay.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvMay.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvMay.ColumnHeadersDefaultCellStyle = styleHeader;
            this.dgvMay.AlternatingRowsDefaultCellStyle = styleAlt;
            this.dgvMay.DefaultCellStyle = styleCell;
            this.dgvMay.EnableHeadersVisualStyles = false;
            this.dgvMay.GridColor = System.Drawing.Color.FromArgb(225, 225, 225);
            this.dgvMay.RowTemplate.Height = 30;
            this.dgvMay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvMay.ColumnHeadersHeight = 34;
            this.dgvMay.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMayId,
            this.colMayTen,
            this.colMayTrangThai,
            this.colMayHostName,
            this.colMayIp,
            this.colMayPhienBan,
            this.colMaySoCamera,
            this.colMayToiDa,
            this.colMayNhipTim,
            this.colMayGhiChu});
            this.dgvMay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMay.Location = new System.Drawing.Point(8, 24);
            this.dgvMay.MultiSelect = false;
            this.dgvMay.Name = "dgvMay";
            this.dgvMay.ReadOnly = true;
            this.dgvMay.RowHeadersVisible = false;
            this.dgvMay.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMay.Size = new System.Drawing.Size(664, 268);
            this.dgvMay.TabIndex = 0;
            this.dgvMay.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvMay_CellFormatting);
            this.dgvMay.SelectionChanged += new System.EventHandler(this.dgvMay_SelectionChanged);
            //
            // colMayId
            //
            this.colMayId.DataPropertyName = "Id";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colMayId.DefaultCellStyle = dataGridViewCellStyle1;
            this.colMayId.HeaderText = "Số máy";
            this.colMayId.Name = "colMayId";
            this.colMayId.ReadOnly = true;
            this.colMayId.Width = 60;
            //
            // colMayTen
            //
            this.colMayTen.DataPropertyName = "Name";
            this.colMayTen.HeaderText = "Tên máy";
            this.colMayTen.Name = "colMayTen";
            this.colMayTen.ReadOnly = true;
            this.colMayTen.Width = 140;
            //
            // colMayTrangThai
            //
            this.colMayTrangThai.DataPropertyName = "IsOnline";
            this.colMayTrangThai.HeaderText = "Trạng thái";
            this.colMayTrangThai.Name = "colMayTrangThai";
            this.colMayTrangThai.ReadOnly = true;
            this.colMayTrangThai.Width = 140;
            //
            // colMayHostName
            //
            this.colMayHostName.DataPropertyName = "HostName";
            this.colMayHostName.HeaderText = "Máy tính";
            this.colMayHostName.Name = "colMayHostName";
            this.colMayHostName.ReadOnly = true;
            this.colMayHostName.Width = 110;
            //
            // colMayIp
            //
            this.colMayIp.DataPropertyName = "Ip";
            this.colMayIp.HeaderText = "IP";
            this.colMayIp.Name = "colMayIp";
            this.colMayIp.ReadOnly = true;
            this.colMayIp.Width = 105;
            //
            // colMayPhienBan
            //
            this.colMayPhienBan.DataPropertyName = "AppVersion";
            this.colMayPhienBan.HeaderText = "Phiên bản";
            this.colMayPhienBan.Name = "colMayPhienBan";
            this.colMayPhienBan.ReadOnly = true;
            this.colMayPhienBan.Width = 80;
            //
            // colMaySoCamera
            //
            this.colMaySoCamera.DataPropertyName = "CameraCount";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colMaySoCamera.DefaultCellStyle = dataGridViewCellStyle2;
            this.colMaySoCamera.HeaderText = "Số camera";
            this.colMaySoCamera.Name = "colMaySoCamera";
            this.colMaySoCamera.ReadOnly = true;
            this.colMaySoCamera.Width = 75;
            //
            // colMayToiDa
            //
            this.colMayToiDa.DataPropertyName = "MaxCameras";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colMayToiDa.DefaultCellStyle = dataGridViewCellStyle3;
            this.colMayToiDa.HeaderText = "Tối đa";
            this.colMayToiDa.Name = "colMayToiDa";
            this.colMayToiDa.ReadOnly = true;
            this.colMayToiDa.Width = 65;
            //
            // colMayNhipTim
            //
            this.colMayNhipTim.DataPropertyName = "LastHeartbeat";
            dataGridViewCellStyle4.Format = "dd/MM/yyyy HH:mm:ss";
            this.colMayNhipTim.DefaultCellStyle = dataGridViewCellStyle4;
            this.colMayNhipTim.HeaderText = "Nhịp tim cuối";
            this.colMayNhipTim.Name = "colMayNhipTim";
            this.colMayNhipTim.ReadOnly = true;
            this.colMayNhipTim.Width = 130;
            //
            // colMayGhiChu
            //
            this.colMayGhiChu.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colMayGhiChu.DataPropertyName = "Note";
            this.colMayGhiChu.HeaderText = "Ghi chú";
            this.colMayGhiChu.MinimumWidth = 80;
            this.colMayGhiChu.Name = "colMayGhiChu";
            this.colMayGhiChu.ReadOnly = true;
            //
            // pnlChiTiet
            //
            this.pnlChiTiet.Controls.Add(this.btnXoa);
            this.pnlChiTiet.Controls.Add(this.btnLuu);
            this.pnlChiTiet.Controls.Add(this.btnThem);
            this.pnlChiTiet.Controls.Add(this.chkHoatDong);
            this.pnlChiTiet.Controls.Add(this.txtGhiChu);
            this.pnlChiTiet.Controls.Add(this.lblGhiChu);
            this.pnlChiTiet.Controls.Add(this.lblMaxCamGoiY);
            this.pnlChiTiet.Controls.Add(this.numMaxCam);
            this.pnlChiTiet.Controls.Add(this.lblMaxCam);
            this.pnlChiTiet.Controls.Add(this.txtTen);
            this.pnlChiTiet.Controls.Add(this.lblTen);
            this.pnlChiTiet.Controls.Add(this.lblSoMayGiaTri);
            this.pnlChiTiet.Controls.Add(this.lblSoMay);
            this.pnlChiTiet.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlChiTiet.Location = new System.Drawing.Point(672, 24);
            this.pnlChiTiet.Name = "pnlChiTiet";
            this.pnlChiTiet.Size = new System.Drawing.Size(320, 268);
            this.pnlChiTiet.TabIndex = 1;
            //
            // btnXoa
            //
            this.btnXoa.Location = new System.Drawing.Point(218, 199);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(92, 25);
            this.btnXoa.TabIndex = 10;
            this.btnXoa.Text = "Xóa máy";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // btnLuu
            //
            this.btnLuu.Location = new System.Drawing.Point(120, 199);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(92, 25);
            this.btnLuu.TabIndex = 9;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            //
            // btnThem
            //
            this.btnThem.Location = new System.Drawing.Point(16, 199);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(98, 25);
            this.btnThem.TabIndex = 8;
            this.btnThem.Text = "Thêm máy";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // chkHoatDong
            //
            this.chkHoatDong.AutoSize = true;
            this.chkHoatDong.Location = new System.Drawing.Point(120, 160);
            this.chkHoatDong.Name = "chkHoatDong";
            this.chkHoatDong.Size = new System.Drawing.Size(97, 19);
            this.chkHoatDong.TabIndex = 7;
            this.chkHoatDong.Text = "Đang sử dụng";
            this.chkHoatDong.UseVisualStyleBackColor = true;
            //
            // txtGhiChu
            //
            this.txtGhiChu.Location = new System.Drawing.Point(120, 98);
            this.txtGhiChu.MaxLength = 500;
            this.txtGhiChu.Multiline = true;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtGhiChu.Size = new System.Drawing.Size(190, 54);
            this.txtGhiChu.TabIndex = 6;
            //
            // lblGhiChu
            //
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new System.Drawing.Point(13, 101);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(50, 15);
            this.lblGhiChu.TabIndex = 5;
            this.lblGhiChu.Text = "Ghi chú:";
            //
            // lblMaxCamGoiY
            //
            this.lblMaxCamGoiY.AutoSize = true;
            this.lblMaxCamGoiY.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblMaxCamGoiY.Location = new System.Drawing.Point(194, 70);
            this.lblMaxCamGoiY.Name = "lblMaxCamGoiY";
            this.lblMaxCamGoiY.Size = new System.Drawing.Size(113, 15);
            this.lblMaxCamGoiY.TabIndex = 4;
            this.lblMaxCamGoiY.Text = "(0 = không giới hạn)";
            //
            // numMaxCam
            //
            this.numMaxCam.Location = new System.Drawing.Point(120, 67);
            this.numMaxCam.Maximum = new decimal(new int[] {
            256,
            0,
            0,
            0});
            this.numMaxCam.Name = "numMaxCam";
            this.numMaxCam.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.numMaxCam.Size = new System.Drawing.Size(68, 23);
            this.numMaxCam.TabIndex = 3;
            this.numMaxCam.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // lblMaxCam
            //
            this.lblMaxCam.AutoSize = true;
            this.lblMaxCam.Location = new System.Drawing.Point(13, 70);
            this.lblMaxCam.Name = "lblMaxCam";
            this.lblMaxCam.Size = new System.Drawing.Size(86, 15);
            this.lblMaxCam.TabIndex = 2;
            this.lblMaxCam.Text = "Camera tối đa:";
            //
            // txtTen
            //
            this.txtTen.Location = new System.Drawing.Point(120, 36);
            this.txtTen.MaxLength = 100;
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(190, 23);
            this.txtTen.TabIndex = 1;
            //
            // lblTen
            //
            this.lblTen.AutoSize = true;
            this.lblTen.Location = new System.Drawing.Point(13, 39);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(55, 15);
            this.lblTen.TabIndex = 0;
            this.lblTen.Text = "Tên máy:";
            //
            // lblSoMayGiaTri
            //
            this.lblSoMayGiaTri.AutoSize = true;
            this.lblSoMayGiaTri.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoMayGiaTri.Location = new System.Drawing.Point(117, 10);
            this.lblSoMayGiaTri.Name = "lblSoMayGiaTri";
            this.lblSoMayGiaTri.Size = new System.Drawing.Size(14, 15);
            this.lblSoMayGiaTri.TabIndex = 12;
            this.lblSoMayGiaTri.Text = "–";
            //
            // lblSoMay
            //
            this.lblSoMay.AutoSize = true;
            this.lblSoMay.Location = new System.Drawing.Point(13, 10);
            this.lblSoMay.Name = "lblSoMay";
            this.lblSoMay.Size = new System.Drawing.Size(48, 15);
            this.lblSoMay.TabIndex = 11;
            this.lblSoMay.Text = "Số máy:";
            //
            // grpCamera
            //
            this.grpCamera.Controls.Add(this.dgvCamera);
            this.grpCamera.Controls.Add(this.pnlChuyen);
            this.grpCamera.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpCamera.Location = new System.Drawing.Point(0, 0);
            this.grpCamera.Name = "grpCamera";
            this.grpCamera.Padding = new System.Windows.Forms.Padding(8);
            this.grpCamera.Size = new System.Drawing.Size(1000, 272);
            this.grpCamera.TabIndex = 0;
            this.grpCamera.TabStop = false;
            this.grpCamera.Text = "Camera của máy đang chọn";
            //
            // dgvCamera
            //
            this.dgvCamera.AllowUserToAddRows = false;
            this.dgvCamera.AllowUserToDeleteRows = false;
            this.dgvCamera.AllowUserToResizeRows = false;
            this.dgvCamera.BackgroundColor = System.Drawing.Color.White;
            this.dgvCamera.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCamera.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCamera.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvCamera.ColumnHeadersDefaultCellStyle = styleHeader;
            this.dgvCamera.AlternatingRowsDefaultCellStyle = styleAlt;
            this.dgvCamera.DefaultCellStyle = styleCell;
            this.dgvCamera.EnableHeadersVisualStyles = false;
            this.dgvCamera.GridColor = System.Drawing.Color.FromArgb(225, 225, 225);
            this.dgvCamera.RowTemplate.Height = 30;
            this.dgvCamera.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCamera.ColumnHeadersHeight = 34;
            this.dgvCamera.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCamId,
            this.colCamNo,
            this.colCamTen,
            this.colCamBat,
            this.colCamO,
            this.colCamNguon});
            this.dgvCamera.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCamera.Location = new System.Drawing.Point(8, 24);
            this.dgvCamera.Name = "dgvCamera";
            this.dgvCamera.ReadOnly = true;
            this.dgvCamera.RowHeadersVisible = false;
            this.dgvCamera.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCamera.Size = new System.Drawing.Size(664, 240);
            this.dgvCamera.TabIndex = 0;
            this.dgvCamera.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCamera_CellFormatting);
            this.dgvCamera.SelectionChanged += new System.EventHandler(this.dgvCamera_SelectionChanged);
            //
            // colCamId
            //
            this.colCamId.DataPropertyName = "Id";
            this.colCamId.HeaderText = "Mã";
            this.colCamId.Name = "colCamId";
            this.colCamId.ReadOnly = true;
            this.colCamId.Width = 55;
            //
            // colCamNo
            //
            this.colCamNo.DataPropertyName = "CameraNo";
            this.colCamNo.HeaderText = "Thứ tự";
            this.colCamNo.Name = "colCamNo";
            this.colCamNo.ReadOnly = true;
            this.colCamNo.Width = 60;
            //
            // colCamTen
            //
            this.colCamTen.DataPropertyName = "Name";
            this.colCamTen.HeaderText = "Tên camera";
            this.colCamTen.Name = "colCamTen";
            this.colCamTen.ReadOnly = true;
            this.colCamTen.Width = 180;
            //
            // colCamBat
            //
            this.colCamBat.DataPropertyName = "Enable";
            this.colCamBat.HeaderText = "Bật";
            this.colCamBat.Name = "colCamBat";
            this.colCamBat.ReadOnly = true;
            this.colCamBat.Width = 45;
            //
            // colCamO
            //
            this.colCamO.DataPropertyName = "DisplaySlot";
            this.colCamO.HeaderText = "Ô hiển thị";
            this.colCamO.Name = "colCamO";
            this.colCamO.ReadOnly = true;
            this.colCamO.Width = 80;
            //
            // colCamNguon
            //
            this.colCamNguon.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colCamNguon.DataPropertyName = "VideoSource";
            this.colCamNguon.HeaderText = "Nguồn video";
            this.colCamNguon.MinimumWidth = 100;
            this.colCamNguon.Name = "colCamNguon";
            this.colCamNguon.ReadOnly = true;
            //
            // pnlChuyen
            //
            this.pnlChuyen.Controls.Add(this.lblChuyenGhiChu);
            this.pnlChuyen.Controls.Add(this.btnChuyen);
            this.pnlChuyen.Controls.Add(this.cboMayDich);
            this.pnlChuyen.Controls.Add(this.lblChuyen);
            this.pnlChuyen.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlChuyen.Location = new System.Drawing.Point(672, 24);
            this.pnlChuyen.Name = "pnlChuyen";
            this.pnlChuyen.Size = new System.Drawing.Size(320, 240);
            this.pnlChuyen.TabIndex = 1;
            //
            // lblChuyenGhiChu
            //
            this.lblChuyenGhiChu.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblChuyenGhiChu.Location = new System.Drawing.Point(13, 104);
            this.lblChuyenGhiChu.Name = "lblChuyenGhiChu";
            this.lblChuyenGhiChu.Size = new System.Drawing.Size(297, 96);
            this.lblChuyenGhiChu.TabIndex = 3;
            this.lblChuyenGhiChu.Text = "Giữ Ctrl / Shift để chọn nhiều camera.\r\nMã camera giữ nguyên nên dữ liệu sự kiện cũ không đổi. Máy nguồn và máy đích tự nạp lại danh sách camera sau vài giây.";
            //
            // btnChuyen
            //
            this.btnChuyen.Location = new System.Drawing.Point(16, 65);
            this.btnChuyen.Name = "btnChuyen";
            this.btnChuyen.Size = new System.Drawing.Size(150, 25);
            this.btnChuyen.TabIndex = 2;
            this.btnChuyen.Text = "Chuyển camera";
            this.btnChuyen.UseVisualStyleBackColor = true;
            this.btnChuyen.Click += new System.EventHandler(this.btnChuyen_Click);
            //
            // cboMayDich
            //
            this.cboMayDich.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMayDich.FormattingEnabled = true;
            this.cboMayDich.Location = new System.Drawing.Point(16, 30);
            this.cboMayDich.Name = "cboMayDich";
            this.cboMayDich.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboMayDich.Size = new System.Drawing.Size(294, 25);
            this.cboMayDich.TabIndex = 1;
            this.cboMayDich.SelectedIndexChanged += new System.EventHandler(this.cboMayDich_SelectedIndexChanged);
            //
            // lblChuyen
            //
            this.lblChuyen.AutoSize = true;
            this.lblChuyen.Location = new System.Drawing.Point(13, 10);
            this.lblChuyen.Name = "lblChuyen";
            this.lblChuyen.Size = new System.Drawing.Size(199, 15);
            this.lblChuyen.TabIndex = 0;
            this.lblChuyen.Text = "Chuyển camera đang chọn sang máy:";
            //
            // pnlDuoi
            //
            this.pnlDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDuoi.Location = new System.Drawing.Point(10, 536);
            this.pnlDuoi.Name = "pnlDuoi";
            this.pnlDuoi.Visible = false;
            this.pnlDuoi.Size = new System.Drawing.Size(1000, 46);
            this.pnlDuoi.TabIndex = 1;
            //
            // progressBar
            //
            this.progressBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.progressBar.Location = new System.Drawing.Point(676, 17);
            this.progressBar.MarqueeAnimationSpeed = 30;
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(110, 14);
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBar.TabIndex = 3;
            this.progressBar.Visible = false;
            //
            // lblTrangThai
            //
            this.lblTrangThai.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblTrangThai.AutoEllipsis = true;
            this.lblTrangThai.Location = new System.Drawing.Point(10, 9);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(656, 30);
            this.lblTrangThai.TabIndex = 2;
            this.lblTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnLamMoi
            //
            this.btnLamMoi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnLamMoi.Location = new System.Drawing.Point(822, 11);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLamMoi.Size = new System.Drawing.Size(88, 27);
            this.btnLamMoi.TabIndex = 0;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            //
            // btnDong
            //
            this.btnDong.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnDong.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnDong.Location = new System.Drawing.Point(916, 11);
            this.btnDong.Name = "btnDong";
            this.btnDong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnDong.Size = new System.Drawing.Size(88, 27);
            this.btnDong.TabIndex = 1;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            // 
            // panelFooter
            // 
            this.panelFooter.Size = new System.Drawing.Size(1020, 48);
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnLamMoi);
            this.panelFooter.Controls.Add(this.btnDong);
            this.panelFooter.Controls.Add(this.progressBar);
            this.panelFooter.Controls.Add(this.lblTrangThai);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(10, 592);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.TabIndex = 90;
            // 
            // lineFooter
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(1000, 1);
            this.lineFooter.TabIndex = 0;
            //
            // frmMayXuLy
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(1020, 640);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlDuoi);
            this.Controls.Add(this.panelFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "frmMayXuLy";
            this.Padding = new System.Windows.Forms.Padding(10, 10, 10, 0);
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Máy xử lý & gán camera";
            this.Load += new System.EventHandler(this.frmMayXuLy_Load);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.grpMay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMay)).EndInit();
            this.pnlChiTiet.ResumeLayout(false);
            this.pnlChiTiet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxCam)).EndInit();
            this.grpCamera.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCamera)).EndInit();
            this.pnlChuyen.ResumeLayout(false);
            this.pnlChuyen.PerformLayout();
            this.pnlDuoi.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.GroupBox grpMay;
        private System.Windows.Forms.DataGridView dgvMay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMayId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMayTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMayTrangThai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMayHostName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMayIp;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMayPhienBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaySoCamera;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMayToiDa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMayNhipTim;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMayGhiChu;
        private System.Windows.Forms.Panel pnlChiTiet;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.CheckBox chkHoatDong;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.Label lblMaxCamGoiY;
        private System.Windows.Forms.NumericUpDown numMaxCam;
        private System.Windows.Forms.Label lblMaxCam;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.Label lblSoMayGiaTri;
        private System.Windows.Forms.Label lblSoMay;
        private System.Windows.Forms.GroupBox grpCamera;
        private System.Windows.Forms.DataGridView dgvCamera;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCamId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCamNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCamTen;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCamBat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCamO;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCamNguon;
        private System.Windows.Forms.Panel pnlChuyen;
        private System.Windows.Forms.Label lblChuyenGhiChu;
        private System.Windows.Forms.Button btnChuyen;
        private System.Windows.Forms.ComboBox cboMayDich;
        private System.Windows.Forms.Label lblChuyen;
        private System.Windows.Forms.Panel pnlDuoi;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
    }
}
