namespace STM_KhaiThac_AnNinh.Forms.Reports
{
    partial class frmBCAnNinh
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBCAnNinh));
            System.Windows.Forms.DataGridViewCellStyle rptHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rptAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rptCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTimeFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.dtpTimeTo = new System.Windows.Forms.DateTimePicker();
            this.labelFrom = new System.Windows.Forms.Label();
            this.labelTo = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.IDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenCameraColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenNhanVienColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConfidenceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IDEventColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BangEventColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BietDanhColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VuViecColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DonViCanCanhBaoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaKhongMoCuaColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TrangThaiColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GhiChuXuLyColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NguoiXuLyColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmiCopyAnh = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiXoaDuLieu = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiXacNhanXuLy = new System.Windows.Forms.ToolStripMenuItem();
            this.label3 = new System.Windows.Forms.Label();
            this.cbxKiemDuyet = new System.Windows.Forms.ComboBox();
            this.numDoTinCay = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.picObject = new System.Windows.Forms.PictureBox();
            this.cbxLoaiBaoCao = new STM_KhaiThac_AnNinh.Core.ComboLoc();
            this.label2 = new System.Windows.Forms.Label();
            this.btnFind = new System.Windows.Forms.Button();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnXuatExcell = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxSapXep = new System.Windows.Forms.ComboBox();
            this.chkDuLieuLuuTam = new System.Windows.Forms.CheckBox();
            this.timkiemWorker = new System.ComponentModel.BackgroundWorker();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.picAnh = new System.Windows.Forms.PictureBox();
            this.panelXemAnh = new System.Windows.Forms.Panel();
            this.chromiumWebBrowser1 = new CefSharp.WinForms.ChromiumWebBrowser();
            this.btnBatZoom = new System.Windows.Forms.Button();
            this.panelViewAnh = new System.Windows.Forms.Panel();
            this.btnCopyAnhGoc = new System.Windows.Forms.Button();
            this.btnCopyAnh = new System.Windows.Forms.Button();
            this.lblNgayGio = new System.Windows.Forms.Label();
            this.btnXemVideo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDoTinCay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picObject)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
            this.panelXemAnh.SuspendLayout();
            this.panelViewAnh.SuspendLayout();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.panelHidden = new System.Windows.Forms.Panel();
            this.time = new STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker();
            this.flowFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.pager = new STM_KhaiThac_AnNinh.Controls.Reports.ReportPager();
            this.panelPreview = new System.Windows.Forms.Panel();
            this.tablePreview = new System.Windows.Forms.TableLayoutPanel();
            this.panelPlate = new System.Windows.Forms.Panel();
            this.flowImageActions = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // kiểu ô của lưới (giống các báo cáo khác)
            rptHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            rptHeaderStyle.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            rptHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            rptHeaderStyle.ForeColor = System.Drawing.Color.White;
            rptHeaderStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            rptHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            rptHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            rptHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            rptAltStyle.BackColor = System.Drawing.Color.FromArgb(236, 242, 250);
            rptCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            rptCellStyle.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            rptCellStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            rptCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(51, 153, 255);
            rptCellStyle.SelectionForeColor = System.Drawing.Color.White;
            // 
            // dtpDateFrom
            // 
            resources.ApplyResources(this.dtpDateFrom, "dtpDateFrom");
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Name = "dtpDateFrom";
            // 
            // dtpTimeFrom
            // 
            resources.ApplyResources(this.dtpTimeFrom, "dtpTimeFrom");
            this.dtpTimeFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeFrom.Name = "dtpTimeFrom";
            this.dtpTimeFrom.ShowUpDown = true;
            this.dtpTimeFrom.Value = new System.DateTime(2010, 8, 2, 0, 0, 0, 0);
            // 
            // dtpDateTo
            // 
            resources.ApplyResources(this.dtpDateTo, "dtpDateTo");
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Name = "dtpDateTo";
            // 
            // dtpTimeTo
            // 
            resources.ApplyResources(this.dtpTimeTo, "dtpTimeTo");
            this.dtpTimeTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeTo.Name = "dtpTimeTo";
            this.dtpTimeTo.ShowUpDown = true;
            this.dtpTimeTo.Value = new System.DateTime(2010, 8, 2, 23, 59, 59, 0);
            // 
            // labelFrom
            // 
            resources.ApplyResources(this.labelFrom, "labelFrom");
            this.labelFrom.Name = "labelFrom";
            // 
            // labelTo
            // 
            resources.ApplyResources(this.labelTo, "labelTo");
            this.labelTo.Name = "labelTo";
            // 
            // lblTotal
            // 
            resources.ApplyResources(this.lblTotal, "lblTotal");
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.AutoSize = true;
            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblTotal.Location = new System.Drawing.Point(16, 14);
            this.lblTotal.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            // 
            // saveFileDialog1
            // 
            resources.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
            // 
            // dataGridView
            // 
            resources.ApplyResources(this.dataGridView, "dataGridView");
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.ColumnHeadersHeight = 36;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IDColumn,
            this.DateColumn,
            this.TimeColumn,
            this.TenCameraColumn,
            this.TenNhanVienColumn,
            this.ConfidenceColumn,
            this.IDEventColumn,
            this.BangEventColumn,
            this.BietDanhColumn,
            this.VuViecColumn,
            this.DonViCanCanhBaoColumn,
            this.MaKhongMoCuaColumn,
            this.TrangThaiColumn,
            this.GhiChuXuLyColumn,
            this.NguoiXuLyColumn});
            this.dataGridView.ContextMenuStrip = this.contextMenuStrip1;
            this.dataGridView.GridColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dataGridView.ColumnHeadersDefaultCellStyle = rptHeaderStyle;
            this.dataGridView.AlternatingRowsDefaultCellStyle = rptAltStyle;
            this.dataGridView.DefaultCellStyle = rptCellStyle;
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.Location = new System.Drawing.Point(16, 0);
            this.dataGridView.Size = new System.Drawing.Size(520, 400);
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.dataGridView1_CellValueNeeded);
            this.dataGridView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
            this.dataGridView.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyUp);
            // 
            // IDColumn
            // 
            resources.ApplyResources(this.IDColumn, "IDColumn");
            this.IDColumn.Name = "IDColumn";
            this.IDColumn.ReadOnly = true;
            this.IDColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // DateColumn
            // 
            resources.ApplyResources(this.DateColumn, "DateColumn");
            this.DateColumn.Name = "DateColumn";
            this.DateColumn.ReadOnly = true;
            this.DateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // TimeColumn
            // 
            resources.ApplyResources(this.TimeColumn, "TimeColumn");
            this.TimeColumn.Name = "TimeColumn";
            this.TimeColumn.ReadOnly = true;
            this.TimeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // TenCameraColumn
            // 
            resources.ApplyResources(this.TenCameraColumn, "TenCameraColumn");
            this.TenCameraColumn.Name = "TenCameraColumn";
            this.TenCameraColumn.ReadOnly = true;
            // 
            // TenNhanVienColumn
            // 
            resources.ApplyResources(this.TenNhanVienColumn, "TenNhanVienColumn");
            this.TenNhanVienColumn.Name = "TenNhanVienColumn";
            this.TenNhanVienColumn.Visible = true;
            this.TenNhanVienColumn.HeaderText = "Độ tin cậy";
            this.TenNhanVienColumn.Width = 90;
            this.TenNhanVienColumn.ReadOnly = true;
            // 
            // ConfidenceColumn
            // 
            resources.ApplyResources(this.ConfidenceColumn, "ConfidenceColumn");
            this.ConfidenceColumn.Name = "ConfidenceColumn";
            this.ConfidenceColumn.ReadOnly = true;
            // 
            // IDEventColumn
            // 
            resources.ApplyResources(this.IDEventColumn, "IDEventColumn");
            this.IDEventColumn.Name = "IDEventColumn";
            this.IDEventColumn.ReadOnly = true;
            // 
            // BangEventColumn
            // 
            resources.ApplyResources(this.BangEventColumn, "BangEventColumn");
            this.BangEventColumn.Name = "BangEventColumn";
            this.BangEventColumn.ReadOnly = true;
            // 
            // BietDanhColumn
            // 
            resources.ApplyResources(this.BietDanhColumn, "BietDanhColumn");
            this.BietDanhColumn.Name = "BietDanhColumn";
            this.BietDanhColumn.Visible = true;
            this.BietDanhColumn.HeaderText = "Nội dung";
            this.BietDanhColumn.Width = 200;
            this.BietDanhColumn.ReadOnly = true;
            // 
            // VuViecColumn
            // 
            resources.ApplyResources(this.VuViecColumn, "VuViecColumn");
            this.VuViecColumn.Name = "VuViecColumn";
            this.VuViecColumn.Visible = true;
            this.VuViecColumn.HeaderText = "Tọa độ (vĩ độ, kinh độ)";
            this.VuViecColumn.Width = 200;
            this.VuViecColumn.ReadOnly = true;
            // 
            // DonViCanCanhBaoColumn
            // 
            resources.ApplyResources(this.DonViCanCanhBaoColumn, "DonViCanCanhBaoColumn");
            this.DonViCanCanhBaoColumn.Name = "DonViCanCanhBaoColumn";
            this.DonViCanCanhBaoColumn.ReadOnly = true;
            // 
            // MaKhongMoCuaColumn
            // 
            resources.ApplyResources(this.MaKhongMoCuaColumn, "MaKhongMoCuaColumn");
            this.MaKhongMoCuaColumn.Name = "MaKhongMoCuaColumn";
            this.MaKhongMoCuaColumn.ReadOnly = true;
            // 
            // TrangThaiColumn
            // 
            resources.ApplyResources(this.TrangThaiColumn, "TrangThaiColumn");
            this.TrangThaiColumn.Name = "TrangThaiColumn";
            this.TrangThaiColumn.ReadOnly = true;
            // 
            // GhiChuXuLyColumn
            // 
            resources.ApplyResources(this.GhiChuXuLyColumn, "GhiChuXuLyColumn");
            this.GhiChuXuLyColumn.Name = "GhiChuXuLyColumn";
            this.GhiChuXuLyColumn.Width = 220;
            this.GhiChuXuLyColumn.ReadOnly = true;
            // 
            // NguoiXuLyColumn
            // 
            resources.ApplyResources(this.NguoiXuLyColumn, "NguoiXuLyColumn");
            this.NguoiXuLyColumn.Name = "NguoiXuLyColumn";
            this.NguoiXuLyColumn.ReadOnly = true;
            // 
            // contextMenuStrip1
            // 
            resources.ApplyResources(this.contextMenuStrip1, "contextMenuStrip1");
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmiCopyAnh,
            this.cmiXoaDuLieu,
            this.cmiXacNhanXuLy});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            // 
            // cmiCopyAnh
            // 
            resources.ApplyResources(this.cmiCopyAnh, "cmiCopyAnh");
            this.cmiCopyAnh.Name = "cmiCopyAnh";
            this.cmiCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            // 
            // cmiXoaDuLieu
            // 
            resources.ApplyResources(this.cmiXoaDuLieu, "cmiXoaDuLieu");
            this.cmiXoaDuLieu.Name = "cmiXoaDuLieu";
            this.cmiXoaDuLieu.Click += new System.EventHandler(this.cmiXoaDuLieu_Click);
            // 
            // cmiXacNhanXuLy
            // 
            resources.ApplyResources(this.cmiXacNhanXuLy, "cmiXacNhanXuLy");
            this.cmiXacNhanXuLy.Name = "cmiXacNhanXuLy";
            this.cmiXacNhanXuLy.Click += new System.EventHandler(this.cmiXacNhanXuLy_Click);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label3.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label3.Dock = System.Windows.Forms.DockStyle.None;
            // 
            // cbxKiemDuyet
            // 
            resources.ApplyResources(this.cbxKiemDuyet, "cbxKiemDuyet");
            this.cbxKiemDuyet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxKiemDuyet.FormattingEnabled = true;
            this.cbxKiemDuyet.Items.AddRange(new object[] {
            resources.GetString("cbxKiemDuyet.Items"),
            resources.GetString("cbxKiemDuyet.Items1"),
            resources.GetString("cbxKiemDuyet.Items2"),
            resources.GetString("cbxKiemDuyet.Items3")});
            this.cbxKiemDuyet.Name = "cbxKiemDuyet";
            this.cbxKiemDuyet.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxKiemDuyet.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.cbxKiemDuyet.Size = new System.Drawing.Size(130, 25);
            this.cbxKiemDuyet.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            // 
            // numDoTinCay
            // 
            resources.ApplyResources(this.numDoTinCay, "numDoTinCay");
            this.numDoTinCay.DecimalPlaces = 2;
            this.numDoTinCay.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numDoTinCay.Name = "numDoTinCay";
            this.numDoTinCay.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.numDoTinCay.Size = new System.Drawing.Size(70, 25);
            this.numDoTinCay.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.numDoTinCay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numDoTinCay.ValueChanged += new System.EventHandler(this.numDoTinCay_ValueChanged);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label1.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label1.Dock = System.Windows.Forms.DockStyle.None;
            // 
            // picObject
            // 
            resources.ApplyResources(this.picObject, "picObject");
            this.picObject.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picObject.Name = "picObject";
            this.picObject.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.picObject.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picObject.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.picObject.Location = new System.Drawing.Point(0, 10);
            this.picObject.Size = new System.Drawing.Size(180, 96);
            this.picObject.TabStop = false;
            this.picObject.Click += new System.EventHandler(this.picObject_Click);
            // 
            // cbxLoaiBaoCao
            // 
            resources.ApplyResources(this.cbxLoaiBaoCao, "cbxLoaiBaoCao");
            this.cbxLoaiBaoCao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLoaiBaoCao.FormattingEnabled = true;
            this.cbxLoaiBaoCao.Items.AddRange(new object[] {
            resources.GetString("cbxLoaiBaoCao.Items"),
            resources.GetString("cbxLoaiBaoCao.Items1"),
            resources.GetString("cbxLoaiBaoCao.Items2"),
            resources.GetString("cbxLoaiBaoCao.Items3")});
            this.cbxLoaiBaoCao.Name = "cbxLoaiBaoCao";
            this.cbxLoaiBaoCao.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxLoaiBaoCao.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.cbxLoaiBaoCao.Size = new System.Drawing.Size(200, 25);
            this.cbxLoaiBaoCao.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.cbxLoaiBaoCao.SelectedIndexChanged += new System.EventHandler(this.cbxLoaiBaoCao_SelectedIndexChanged);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label2.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label2.Dock = System.Windows.Forms.DockStyle.None;
            // 
            // btnFind
            // 
            resources.ApplyResources(this.btnFind, "btnFind");
            this.btnFind.Name = "btnFind";
            this.btnFind.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnFind.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.btnFind.Padding = new System.Windows.Forms.Padding(0);
            this.btnFind.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnFind.Size = new System.Drawing.Size(140, 25);
            this.btnFind.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnFind.Image = null;
            this.btnFind.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnFind.FlatAppearance.BorderSize = 0;
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.UseVisualStyleBackColor = false;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // cbxCamera
            // 
            resources.ApplyResources(this.cbxCamera, "cbxCamera");
            this.cbxCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCamera.FormattingEnabled = true;
            this.cbxCamera.Items.AddRange(new object[] {
            resources.GetString("cbxCamera.Items")});
            this.cbxCamera.Name = "cbxCamera";
            this.cbxCamera.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxCamera.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.cbxCamera.Size = new System.Drawing.Size(200, 25);
            this.cbxCamera.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label7.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label7.Dock = System.Windows.Forms.DockStyle.None;
            // 
            // btnXuatExcell
            // 
            resources.ApplyResources(this.btnXuatExcell, "btnXuatExcell");
            this.btnXuatExcell.Image = null;
            this.btnXuatExcell.Name = "btnXuatExcell";
            this.btnXuatExcell.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnXuatExcell.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.btnXuatExcell.Padding = new System.Windows.Forms.Padding(0);
            this.btnXuatExcell.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnXuatExcell.Size = new System.Drawing.Size(100, 25);
            this.btnXuatExcell.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnXuatExcell.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnXuatExcell.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnXuatExcell.UseVisualStyleBackColor = true;
            this.btnXuatExcell.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnXuatExcell.Click += new System.EventHandler(this.btnXuatExcell_Click);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label4.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label4.Dock = System.Windows.Forms.DockStyle.None;
            // 
            // cbxSapXep
            // 
            resources.ApplyResources(this.cbxSapXep, "cbxSapXep");
            this.cbxSapXep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxSapXep.FormattingEnabled = true;
            this.cbxSapXep.Items.AddRange(new object[] {
            resources.GetString("cbxSapXep.Items"),
            resources.GetString("cbxSapXep.Items1")});
            this.cbxSapXep.Name = "cbxSapXep";
            this.cbxSapXep.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxSapXep.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.cbxSapXep.Size = new System.Drawing.Size(170, 25);
            this.cbxSapXep.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            // 
            // chkDuLieuLuuTam
            // 
            resources.ApplyResources(this.chkDuLieuLuuTam, "chkDuLieuLuuTam");
            this.chkDuLieuLuuTam.Name = "chkDuLieuLuuTam";
            this.chkDuLieuLuuTam.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkDuLieuLuuTam.AutoSize = true;
            this.chkDuLieuLuuTam.Margin = new System.Windows.Forms.Padding(0, 4, 14, 0);
            this.chkDuLieuLuuTam.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.chkDuLieuLuuTam.UseVisualStyleBackColor = true;
            // 
            // timkiemWorker
            // 
            this.timkiemWorker.WorkerReportsProgress = true;
            this.timkiemWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.timkiemWorker_DoWork);
            this.timkiemWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.timkiemWorker_RunWorkerCompleted);
            // 
            // lblTieuDe
            // 
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Size = new System.Drawing.Size(442, 30);
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.Text = "Hình ảnh sự kiện";
            // 
            // picLoading
            // 
            resources.ApplyResources(this.picLoading, "picLoading");
            this.picLoading.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoading.Name = "picLoading";
            this.picLoading.BackColor = System.Drawing.Color.Transparent;
            this.picLoading.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picLoading.Location = new System.Drawing.Point(620, 330);
            this.picLoading.Size = new System.Drawing.Size(120, 112);
            this.picLoading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLoading.TabStop = false;
            // 
            // picAnh
            // 
            resources.ApplyResources(this.picAnh, "picAnh");
            this.picAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnh.Name = "picAnh";
            this.picAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAnh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picAnh.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.picAnh.TabStop = false;
            // 
            // panelXemAnh
            // 
            resources.ApplyResources(this.panelXemAnh, "panelXemAnh");
            this.panelXemAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelXemAnh.Controls.Add(this.chromiumWebBrowser1);
            this.panelXemAnh.Name = "panelXemAnh";
            this.panelXemAnh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelXemAnh.Location = new System.Drawing.Point(0, 0);
            this.panelXemAnh.Margin = new System.Windows.Forms.Padding(0);
            // 
            // chromiumWebBrowser1
            // 
            resources.ApplyResources(this.chromiumWebBrowser1, "chromiumWebBrowser1");
            this.chromiumWebBrowser1.ActivateBrowserOnCreation = false;
            this.chromiumWebBrowser1.Name = "chromiumWebBrowser1";
            this.chromiumWebBrowser1.Dock = System.Windows.Forms.DockStyle.Fill;
            // 
            // btnBatZoom
            // 
            resources.ApplyResources(this.btnBatZoom, "btnBatZoom");
            this.btnBatZoom.BackColor = System.Drawing.Color.Transparent;
            this.btnBatZoom.Name = "btnBatZoom";
            this.btnBatZoom.Text = "Phóng to";
            this.btnBatZoom.AutoSize = true;
            this.btnBatZoom.MinimumSize = new System.Drawing.Size(0, 28);
            this.btnBatZoom.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnBatZoom.Size = new System.Drawing.Size(80, 28);
            this.btnBatZoom.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnBatZoom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnBatZoom.Image = null;
            this.btnBatZoom.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnBatZoom.UseVisualStyleBackColor = true;
            this.btnBatZoom.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnBatZoom.Click += new System.EventHandler(this.btnBatZoom_Click);
            // 
            // panelViewAnh
            // 
            resources.ApplyResources(this.panelViewAnh, "panelViewAnh");
            this.panelViewAnh.Controls.Add(this.panelXemAnh);
            this.panelViewAnh.Controls.Add(this.picAnh);
            this.panelViewAnh.Name = "panelViewAnh";
            this.panelViewAnh.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.panelViewAnh.Size = new System.Drawing.Size(442, 300);
            this.panelViewAnh.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.panelViewAnh.Dock = System.Windows.Forms.DockStyle.Fill;
            // 
            // btnCopyAnhGoc
            // 
            resources.ApplyResources(this.btnCopyAnhGoc, "btnCopyAnhGoc");
            this.btnCopyAnhGoc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnCopyAnhGoc.ForeColor = System.Drawing.Color.White;
            this.btnCopyAnhGoc.Name = "btnCopyAnhGoc";
            this.btnCopyAnhGoc.Text = "Lưu ảnh gốc";
            this.btnCopyAnhGoc.AutoSize = true;
            this.btnCopyAnhGoc.MinimumSize = new System.Drawing.Size(0, 28);
            this.btnCopyAnhGoc.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnCopyAnhGoc.Size = new System.Drawing.Size(80, 28);
            this.btnCopyAnhGoc.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnCopyAnhGoc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnCopyAnhGoc.Image = null;
            this.btnCopyAnhGoc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnCopyAnhGoc.UseVisualStyleBackColor = true;
            this.btnCopyAnhGoc.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnCopyAnhGoc.Click += new System.EventHandler(this.btnCopyAnhGoc_Click);
            // 
            // btnCopyAnh
            // 
            resources.ApplyResources(this.btnCopyAnh, "btnCopyAnh");
            this.btnCopyAnh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnCopyAnh.ForeColor = System.Drawing.Color.White;
            this.btnCopyAnh.Name = "btnCopyAnh";
            this.btnCopyAnh.Text = "Lưu ảnh";
            this.btnCopyAnh.AutoSize = true;
            this.btnCopyAnh.MinimumSize = new System.Drawing.Size(0, 28);
            this.btnCopyAnh.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnCopyAnh.Size = new System.Drawing.Size(80, 28);
            this.btnCopyAnh.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnCopyAnh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnCopyAnh.Image = null;
            this.btnCopyAnh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnCopyAnh.UseVisualStyleBackColor = true;
            this.btnCopyAnh.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            // 
            // lblNgayGio
            // 
            resources.ApplyResources(this.lblNgayGio, "lblNgayGio");
            this.lblNgayGio.BackColor = System.Drawing.Color.Transparent;
            this.lblNgayGio.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.lblNgayGio.Name = "lblNgayGio";
            this.lblNgayGio.Size = new System.Drawing.Size(250, 104);
            this.lblNgayGio.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNgayGio.Text = "...";
            this.lblNgayGio.Location = new System.Drawing.Point(192, 6);
            this.lblNgayGio.AutoSize = false;
            this.lblNgayGio.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblNgayGio.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // 
            // btnXemVideo
            // 
            resources.ApplyResources(this.btnXemVideo, "btnXemVideo");
            this.btnXemVideo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnXemVideo.ForeColor = System.Drawing.Color.White;
            this.btnXemVideo.Name = "btnXemVideo";
            this.btnXemVideo.Text = "Xem video";
            this.btnXemVideo.AutoSize = true;
            this.btnXemVideo.MinimumSize = new System.Drawing.Size(0, 28);
            this.btnXemVideo.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnXemVideo.Size = new System.Drawing.Size(80, 28);
            this.btnXemVideo.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnXemVideo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnXemVideo.Image = null;
            this.btnXemVideo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnXemVideo.UseVisualStyleBackColor = true;
            this.btnXemVideo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnXemVideo.Click += new System.EventHandler(this.btnXemVideo_Click);
            // 
            // panelFilter
            // 
            this.panelFilter.BackColor = System.Drawing.Color.White;
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 0);
            this.panelFilter.Size = new System.Drawing.Size(1280, 192);
            this.panelFilter.TabIndex = 0;
            this.panelFilter.Controls.Add(this.panelHidden);
            this.panelFilter.Controls.Add(this.flowActions);
            this.panelFilter.Controls.Add(this.flowFilter);
            this.panelFilter.Controls.Add(this.time);
            this.panelFilter.Name = "panelFilter";
            // 
            // time
            // 
            this.time.AutoSize = true;
            this.time.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.time.BackColor = System.Drawing.Color.White;
            this.time.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.time.Location = new System.Drawing.Point(16, 10);
            this.time.Size = new System.Drawing.Size(560, 90);
            this.time.TabIndex = 1;
            this.time.Name = "time";
            // 
            // flowFilter
            // 
            this.flowFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.flowFilter.Location = new System.Drawing.Point(16, 106);
            this.flowFilter.Size = new System.Drawing.Size(1248, 32);
            this.flowFilter.TabIndex = 2;
            this.flowFilter.WrapContents = false;
            this.flowFilter.Controls.Add(this.label2);
            this.flowFilter.Controls.Add(this.cbxLoaiBaoCao);
            this.flowFilter.Controls.Add(this.label7);
            this.flowFilter.Controls.Add(this.cbxCamera);
            this.flowFilter.Controls.Add(this.label3);
            this.flowFilter.Controls.Add(this.cbxKiemDuyet);
            this.flowFilter.Controls.Add(this.label1);
            this.flowFilter.Controls.Add(this.numDoTinCay);
            this.flowFilter.Name = "flowFilter";
            // 
            // flowActions
            // 
            this.flowActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.flowActions.Location = new System.Drawing.Point(16, 146);
            this.flowActions.Size = new System.Drawing.Size(1248, 36);
            this.flowActions.TabIndex = 8;
            this.flowActions.WrapContents = false;
            this.flowActions.Controls.Add(this.label4);
            this.flowActions.Controls.Add(this.cbxSapXep);
            this.flowActions.Controls.Add(this.chkDuLieuLuuTam);
            this.flowActions.Controls.Add(this.btnFind);
            this.flowActions.Controls.Add(this.btnXuatExcell);
            this.flowActions.Name = "flowActions";
            // 
            // panelHidden
            // 
            this.panelHidden.Location = new System.Drawing.Point(0, 0);
            this.panelHidden.Size = new System.Drawing.Size(10, 10);
            this.panelHidden.Visible = false;
            this.panelHidden.Controls.Add(this.dtpDateFrom);
            this.panelHidden.Controls.Add(this.dtpDateTo);
            this.panelHidden.Controls.Add(this.dtpTimeFrom);
            this.panelHidden.Controls.Add(this.dtpTimeTo);
            this.panelHidden.Controls.Add(this.labelFrom);
            this.panelHidden.Controls.Add(this.labelTo);
            this.panelHidden.Name = "panelHidden";
            // 
            // panelBody
            // 
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 192);
            this.panelBody.Padding = new System.Windows.Forms.Padding(16, 0, 16, 8);
            this.panelBody.Size = new System.Drawing.Size(1280, 500);
            this.panelBody.TabIndex = 17;
            this.panelBody.Controls.Add(this.dataGridView);
            this.panelBody.Controls.Add(this.panelPreview);
            this.panelBody.Name = "panelBody";
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.White;
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 724);
            this.panelFooter.Size = new System.Drawing.Size(1280, 44);
            this.panelFooter.TabIndex = 27;
            this.panelFooter.Controls.Add(this.pager);
            this.panelFooter.Controls.Add(this.lblTotal);
            this.panelFooter.Name = "panelFooter";
            // 
            // pager
            // 
            this.pager.BackColor = System.Drawing.Color.White;
            this.pager.Dock = System.Windows.Forms.DockStyle.Right;
            this.pager.Name = "pager";
            this.pager.Size = new System.Drawing.Size(340, 36);
            this.pager.TabIndex = 28;
            this.pager.PageRequested += new System.EventHandler<int>(this.pager_PageRequested);
            // 
            // panelPreview
            // 
            this.panelPreview.BackColor = System.Drawing.Color.White;
            this.panelPreview.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelPreview.Location = new System.Drawing.Point(808, 0);
            this.panelPreview.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.panelPreview.Size = new System.Drawing.Size(456, 476);
            this.panelPreview.TabIndex = 19;
            this.panelPreview.Controls.Add(this.tablePreview);
            this.panelPreview.Name = "panelPreview";
            // 
            // tablePreview
            // 
            this.tablePreview.ColumnCount = 1;
            this.tablePreview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePreview.Controls.Add(this.lblTieuDe, 0, 0);
            this.tablePreview.Controls.Add(this.panelViewAnh, 0, 1);
            this.tablePreview.Controls.Add(this.panelPlate, 0, 2);
            this.tablePreview.Controls.Add(this.flowImageActions, 0, 3);
            this.tablePreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablePreview.Location = new System.Drawing.Point(14, 0);
            this.tablePreview.RowCount = 4;
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 116F));
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tablePreview.Size = new System.Drawing.Size(442, 476);
            this.tablePreview.TabIndex = 20;
            this.tablePreview.Name = "tablePreview";
            // 
            // panelPlate
            // 
            this.panelPlate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPlate.Location = new System.Drawing.Point(0, 330);
            this.panelPlate.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.panelPlate.Size = new System.Drawing.Size(442, 116);
            this.panelPlate.Controls.Add(this.picObject);
            this.panelPlate.Controls.Add(this.lblNgayGio);
            this.panelPlate.Name = "panelPlate";
            // 
            // flowImageActions
            // 
            this.flowImageActions.AutoSize = true;
            this.flowImageActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowImageActions.Location = new System.Drawing.Point(0, 446);
            this.flowImageActions.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.flowImageActions.Size = new System.Drawing.Size(442, 30);
            this.flowImageActions.Controls.Add(this.btnBatZoom);
            this.flowImageActions.Controls.Add(this.btnXemVideo);
            this.flowImageActions.Controls.Add(this.btnCopyAnh);
            this.flowImageActions.Controls.Add(this.btnCopyAnhGoc);
            this.flowImageActions.Name = "flowImageActions";
            // 
            // frmBCAnNinh
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.Controls.Add(this.picLoading);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelFilter);
            this.Name = "frmBCAnNinh";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBCAnNinh_FormClosing);
            this.Load += new System.EventHandler(this.frmBaoCaoAN_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numDoTinCay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picObject)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).EndInit();
            this.panelXemAnh.ResumeLayout(false);
            this.panelViewAnh.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox picObject;
        private System.Windows.Forms.PictureBox picAnh;
        private System.Windows.Forms.DateTimePicker dtpTimeTo;
        private System.Windows.Forms.DateTimePicker dtpTimeFrom;
        private System.Windows.Forms.Label labelFrom;
        private System.Windows.Forms.Label labelTo;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.PictureBox picLoading;
        private System.ComponentModel.BackgroundWorker timkiemWorker;
        private System.Windows.Forms.ComboBox cbxCamera;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbxSapXep;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cmiCopyAnh;
        private System.Windows.Forms.ToolStripMenuItem cmiXoaDuLieu;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Button btnXuatExcell;
        private STM_KhaiThac_AnNinh.Core.ComboLoc cbxLoaiBaoCao;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox chkDuLieuLuuTam;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelXemAnh;
        private CefSharp.WinForms.ChromiumWebBrowser chromiumWebBrowser1;
        private System.Windows.Forms.Button btnBatZoom;
        private System.Windows.Forms.NumericUpDown numDoTinCay;
        private System.Windows.Forms.ToolStripMenuItem cmiXacNhanXuLy;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbxKiemDuyet;
        private System.Windows.Forms.Panel panelViewAnh;
        private System.Windows.Forms.Button btnCopyAnhGoc;
        private System.Windows.Forms.Button btnCopyAnh;
        private System.Windows.Forms.Label lblNgayGio;
        private System.Windows.Forms.Button btnXemVideo;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenCameraColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenNhanVienColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConfidenceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDEventColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn BangEventColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn BietDanhColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VuViecColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DonViCanCanhBaoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaKhongMoCuaColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TrangThaiColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn GhiChuXuLyColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn NguoiXuLyColumn;
        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.Panel panelHidden;
        private STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker time;
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.FlowLayoutPanel flowActions;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Panel panelFooter;
        private STM_KhaiThac_AnNinh.Controls.Reports.ReportPager pager;
        private System.Windows.Forms.Panel panelPreview;
        private System.Windows.Forms.TableLayoutPanel tablePreview;
        private System.Windows.Forms.Panel panelPlate;
        private System.Windows.Forms.FlowLayoutPanel flowImageActions;
    }
}