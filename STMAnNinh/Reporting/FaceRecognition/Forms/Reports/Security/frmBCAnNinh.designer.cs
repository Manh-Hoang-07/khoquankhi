namespace STM_KhaiThac_AnNinh.Forms.Reports.Security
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
            this.cmiKhoiPhuc = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiXacNhanXuLy = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiGhiChu = new System.Windows.Forms.ToolStripMenuItem();
            this.label3 = new System.Windows.Forms.Label();
            this.cbxKiemDuyet = new System.Windows.Forms.ComboBox();
            this.numDoTinCay = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.picObject = new System.Windows.Forms.PictureBox();
            this.cbxLoaiBaoCao = new STM_KhaiThac_AnNinh.Core.Common.ComboLoc();
            this.label2 = new System.Windows.Forms.Label();
            this.btnFind = new FontAwesome.Sharp.IconButton();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnXuatExcell = new System.Windows.Forms.ToolStripMenuItem();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxSapXep = new System.Windows.Forms.ComboBox();
            this.chkDuLieuLuuTam = new System.Windows.Forms.CheckBox();
            this.timkiemWorker = new System.ComponentModel.BackgroundWorker();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.picAnh = new STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox();
            this.panelXemAnh = new System.Windows.Forms.Panel();
            this.btnBatZoom = new FontAwesome.Sharp.IconButton();
            this.panelViewAnh = new System.Windows.Forms.Panel();
            this.btnCopyAnhGoc = new System.Windows.Forms.ToolStripMenuItem();
            this.btnCopyAnh = new System.Windows.Forms.ToolStripMenuItem();
            this.lblNgayGio = new System.Windows.Forms.Label();
            this.btnVmsVideo = new FontAwesome.Sharp.IconButton();
            this.btnAlertVideo = new FontAwesome.Sharp.IconButton();
            this.cellLoaiBaoCao = new System.Windows.Forms.TableLayoutPanel();
            this.cellCamera = new System.Windows.Forms.TableLayoutPanel();
            this.cellKiemDuyet = new System.Windows.Forms.TableLayoutPanel();
            this.cellDoTinCay = new System.Windows.Forms.TableLayoutPanel();
            this.cellSapXep = new System.Windows.Forms.TableLayoutPanel();
            this.tblActions = new System.Windows.Forms.TableLayoutPanel();
            this.btnDetail = new FontAwesome.Sharp.IconButton();
            this.btnSaveImage = new FontAwesome.Sharp.IconButton();
            this.menuSaveImage = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnSort = new FontAwesome.Sharp.IconButton();
            this.menuSort = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miExportPdf = new System.Windows.Forms.ToolStripMenuItem();
            this.miExportCsv = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExport = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnExport = new FontAwesome.Sharp.IconButton();
            this.tblInfo = new System.Windows.Forms.TableLayoutPanel();
            this.lblLoaiAN = new System.Windows.Forms.Label();
            this.lblKeyCamera = new System.Windows.Forms.Label();
            this.lblCameraAN = new System.Windows.Forms.Label();
            this.lblKeyGps = new System.Windows.Forms.Label();
            this.lblGpsAN = new System.Windows.Forms.Label();
            this.lblKeyDoTin = new System.Windows.Forms.Label();
            this.lblDoTinAN = new System.Windows.Forms.Label();
            this.lblKeyTrangThai = new System.Windows.Forms.Label();
            this.lblTrangThaiAN = new System.Windows.Forms.Label();
            this.lblKeyNguoiXuLy = new System.Windows.Forms.Label();
            this.lblNguoiXuLyAN = new System.Windows.Forms.Label();
            this.lblKeyGhiChu = new System.Windows.Forms.Label();
            this.lblGhiChuAN = new System.Windows.Forms.Label();
            this.lblKeyNoiDung = new System.Windows.Forms.Label();
            this.lblNoiDungAN = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDoTinCay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picObject)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
            this.panelXemAnh.SuspendLayout();
            this.panelViewAnh.SuspendLayout();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.time = new STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker();
            this.flowFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.pager = new STM_KhaiThac_AnNinh.Controls.Reports.ReportPager();
            this.panelPreview = new System.Windows.Forms.Panel();
            this.tablePreview = new System.Windows.Forms.TableLayoutPanel();
            this.panelPlate = new System.Windows.Forms.TableLayoutPanel();
            this.panelPlateTop = new System.Windows.Forms.Panel();
            this.tblHeader = new System.Windows.Forms.TableLayoutPanel();
            this.flowTitle = new System.Windows.Forms.FlowLayoutPanel();
            this.panelPlateTop.SuspendLayout();
            this.tblHeader.SuspendLayout();
            this.flowTitle.SuspendLayout();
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
            this.dataGridView.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_CellMouseDown);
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
            this.dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView.Size = new System.Drawing.Size(520, 400);
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellDoubleClick);
            this.dataGridView.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.dataGridView1_CellValueNeeded);
            this.dataGridView.SelectionChanged += new System.EventHandler(this.dataGridView_SelectionChanged);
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
            this.cmiKhoiPhuc,
            this.cmiXacNhanXuLy,
            this.cmiGhiChu});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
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
            // cmiKhoiPhuc
            // 
            resources.ApplyResources(this.cmiKhoiPhuc, "cmiKhoiPhuc");
            this.cmiKhoiPhuc.Name = "cmiKhoiPhuc";
            this.cmiKhoiPhuc.Click += new System.EventHandler(this.cmiKhoiPhuc_Click);
            // 
            // cmiXacNhanXuLy
            // 
            resources.ApplyResources(this.cmiXacNhanXuLy, "cmiXacNhanXuLy");
            this.cmiXacNhanXuLy.Name = "cmiXacNhanXuLy";
            this.cmiXacNhanXuLy.Click += new System.EventHandler(this.cmiXacNhanXuLy_Click);
            resources.ApplyResources(this.cmiGhiChu, "cmiGhiChu");
            this.cmiGhiChu.Name = "cmiGhiChu";
            this.cmiGhiChu.Click += new System.EventHandler(this.cmiGhiChu_Click);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label3.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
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
            this.cbxKiemDuyet.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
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
            this.numDoTinCay.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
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
            this.label1.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label1.Dock = System.Windows.Forms.DockStyle.None;
            // 
            // picObject
            // 
            resources.ApplyResources(this.picObject, "picObject");
            this.picObject.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.picObject.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.picObject.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picObject.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.picObject.Name = "picObject";
            this.picObject.Size = new System.Drawing.Size(120, 48);
            this.picObject.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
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
            this.cbxLoaiBaoCao.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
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
            this.label2.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label2.Dock = System.Windows.Forms.DockStyle.None;
            // 
            // btnFind
            // 
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnFind.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFind.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnFind.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 98, 196);
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnFind.IconColor = System.Drawing.Color.White;
            this.btnFind.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnFind.IconSize = 15;
            this.btnFind.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFind.Margin = new System.Windows.Forms.Padding(0, 20, 8, 4);
            this.btnFind.Name = "btnFind";
            this.btnFind.Padding = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.btnFind.Size = new System.Drawing.Size(112, 27);
            this.btnFind.TabIndex = 20;
            this.btnFind.Text = "Tìm kiếm";
            this.btnFind.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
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
            this.cbxCamera.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxCamera.Size = new System.Drawing.Size(200, 25);
            this.cbxCamera.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label7.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label7.Dock = System.Windows.Forms.DockStyle.None;
            // 
            // btnXuatExcell
            // 
            this.btnXuatExcell.Name = "btnXuatExcell";
            this.btnXuatExcell.Size = new System.Drawing.Size(170, 24);
            this.btnXuatExcell.Text = "Excel (.xlsx)";
            this.btnXuatExcell.Click += new System.EventHandler(this.btnXuatExcell_Click);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label4.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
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
            this.cbxSapXep.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxSapXep.Size = new System.Drawing.Size(170, 25);
            this.cbxSapXep.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            // 
            // chkDuLieuLuuTam
            // 
            resources.ApplyResources(this.chkDuLieuLuuTam, "chkDuLieuLuuTam");
            this.chkDuLieuLuuTam.Name = "chkDuLieuLuuTam";
            this.chkDuLieuLuuTam.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkDuLieuLuuTam.AutoSize = true;
            this.chkDuLieuLuuTam.Margin = new System.Windows.Forms.Padding(0, 24, 8, 6);
            this.chkDuLieuLuuTam.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.chkDuLieuLuuTam.UseVisualStyleBackColor = true;
            this.chkDuLieuLuuTam.CheckedChanged += new System.EventHandler(this.chkDuLieuLuuTam_CheckedChanged);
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
            this.panelXemAnh.Name = "panelXemAnh";
            this.panelXemAnh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelXemAnh.Location = new System.Drawing.Point(0, 0);
            this.panelXemAnh.Margin = new System.Windows.Forms.Padding(0);
            // 
            // btnBatZoom
            // 
            this.btnBatZoom.BackColor = System.Drawing.Color.White;
            this.btnBatZoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBatZoom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBatZoom.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnBatZoom.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnBatZoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBatZoom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBatZoom.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.btnBatZoom.IconChar = FontAwesome.Sharp.IconChar.Expand;
            this.btnBatZoom.IconColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.btnBatZoom.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnBatZoom.IconSize = 16;
            this.btnBatZoom.Margin = new System.Windows.Forms.Padding(4, 0, 0, 6);
            this.btnBatZoom.Name = "btnBatZoom";
            this.btnBatZoom.Size = new System.Drawing.Size(200, 32);
            this.btnBatZoom.TabIndex = 26;
            this.btnBatZoom.Text = "Xem ảnh lớn";
            this.btnBatZoom.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBatZoom.UseVisualStyleBackColor = false;
            this.btnBatZoom.Click += new System.EventHandler(this.btnBatZoom_Click);
            // 
            // panelViewAnh
            // 
            resources.ApplyResources(this.panelViewAnh, "panelViewAnh");
            this.panelViewAnh.Controls.Add(this.panelXemAnh);
            this.panelViewAnh.Name = "panelViewAnh";
            this.panelViewAnh.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.panelViewAnh.Size = new System.Drawing.Size(442, 300);
            this.panelViewAnh.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.panelViewAnh.Dock = System.Windows.Forms.DockStyle.Fill;
            // 
            // btnCopyAnhGoc
            // 
            this.btnCopyAnhGoc.Name = "btnCopyAnhGoc";
            this.btnCopyAnhGoc.Size = new System.Drawing.Size(170, 24);
            this.btnCopyAnhGoc.Text = "Lưu ảnh gốc";
            this.btnCopyAnhGoc.Click += new System.EventHandler(this.btnCopyAnhGoc_Click);
            // 
            // btnCopyAnh
            // 
            this.btnCopyAnh.Name = "btnCopyAnh";
            this.btnCopyAnh.Size = new System.Drawing.Size(170, 24);
            this.btnCopyAnh.Text = "Lưu ảnh";
            this.btnCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            // 
            // lblNgayGio
            // 
            this.lblNgayGio.AutoSize = true;
            this.lblNgayGio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNgayGio.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblNgayGio.Margin = new System.Windows.Forms.Padding(1, 1, 0, 0);
            this.lblNgayGio.Name = "lblNgayGio";
            this.lblNgayGio.Text = "—";
            // 
            // lblLoaiAN
            // 
            this.lblLoaiAN.AutoSize = true;
            this.lblLoaiAN.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblLoaiAN.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblLoaiAN.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblLoaiAN.Name = "lblLoaiAN";
            this.lblLoaiAN.Text = "—";
            // 
            // tblInfo
            // 
            this.tblInfo.AutoSize = true;
            this.tblInfo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tblInfo.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
            this.tblInfo.ColumnCount = 2;
            this.tblInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tblInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblInfo.Controls.Add(this.lblKeyCamera, 0, 0);
            this.tblInfo.Controls.Add(this.lblCameraAN, 1, 0);
            this.tblInfo.Controls.Add(this.lblKeyGps, 0, 1);
            this.tblInfo.Controls.Add(this.lblGpsAN, 1, 1);
            this.tblInfo.Controls.Add(this.lblKeyDoTin, 0, 2);
            this.tblInfo.Controls.Add(this.lblDoTinAN, 1, 2);
            this.tblInfo.Controls.Add(this.lblKeyTrangThai, 0, 3);
            this.tblInfo.Controls.Add(this.lblTrangThaiAN, 1, 3);
            this.tblInfo.Controls.Add(this.lblKeyNguoiXuLy, 0, 4);
            this.tblInfo.Controls.Add(this.lblNguoiXuLyAN, 1, 4);
            this.tblInfo.Controls.Add(this.lblKeyGhiChu, 0, 5);
            this.tblInfo.Controls.Add(this.lblGhiChuAN, 1, 5);
            this.tblInfo.Controls.Add(this.lblKeyNoiDung, 0, 6);
            this.tblInfo.Controls.Add(this.lblNoiDungAN, 1, 6);
            this.tblInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblInfo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.tblInfo.Name = "tblInfo";
            this.tblInfo.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.tblInfo.RowCount = 7;
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.Size = new System.Drawing.Size(442, 180);
            // 
            // lblKeyCamera
            // 
            this.lblKeyCamera.AutoEllipsis = true;
            this.lblKeyCamera.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKeyCamera.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblKeyCamera.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblKeyCamera.Name = "lblKeyCamera";
            this.lblKeyCamera.Text = "Camera";
            this.lblKeyCamera.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKeyCamera.AutoSize = true;
            // 
            // lblCameraAN
            // 
            this.lblCameraAN.AutoEllipsis = true;
            this.lblCameraAN.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCameraAN.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblCameraAN.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblCameraAN.Name = "lblCameraAN";
            this.lblCameraAN.Text = "—";
            this.lblCameraAN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCameraAN.AutoSize = true;
            this.lblCameraAN.MaximumSize = new System.Drawing.Size(290, 0);
            // 
            // lblKeyGps
            // 
            this.lblKeyGps.AutoEllipsis = true;
            this.lblKeyGps.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKeyGps.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblKeyGps.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblKeyGps.Name = "lblKeyGps";
            this.lblKeyGps.Text = "Tọa độ GPS";
            this.lblKeyGps.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKeyGps.AutoSize = true;
            // 
            // lblGpsAN
            // 
            this.lblGpsAN.AutoEllipsis = true;
            this.lblGpsAN.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGpsAN.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblGpsAN.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblGpsAN.Name = "lblGpsAN";
            this.lblGpsAN.Text = "—";
            this.lblGpsAN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGpsAN.AutoSize = true;
            this.lblGpsAN.MaximumSize = new System.Drawing.Size(290, 0);
            // 
            // lblKeyDoTin
            // 
            this.lblKeyDoTin.AutoEllipsis = true;
            this.lblKeyDoTin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKeyDoTin.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblKeyDoTin.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblKeyDoTin.Name = "lblKeyDoTin";
            this.lblKeyDoTin.Text = "Độ tin cậy";
            this.lblKeyDoTin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKeyDoTin.AutoSize = true;
            // 
            // lblDoTinAN
            // 
            this.lblDoTinAN.AutoEllipsis = true;
            this.lblDoTinAN.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDoTinAN.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblDoTinAN.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblDoTinAN.Name = "lblDoTinAN";
            this.lblDoTinAN.Text = "—";
            this.lblDoTinAN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDoTinAN.AutoSize = true;
            this.lblDoTinAN.MaximumSize = new System.Drawing.Size(290, 0);
            // 
            // lblKeyTrangThai
            // 
            this.lblKeyTrangThai.AutoEllipsis = true;
            this.lblKeyTrangThai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKeyTrangThai.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblKeyTrangThai.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblKeyTrangThai.Name = "lblKeyTrangThai";
            this.lblKeyTrangThai.Text = "Trạng thái";
            this.lblKeyTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKeyTrangThai.AutoSize = true;
            // 
            // lblTrangThaiAN
            // 
            this.lblTrangThaiAN.AutoEllipsis = true;
            this.lblTrangThaiAN.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTrangThaiAN.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblTrangThaiAN.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblTrangThaiAN.Name = "lblTrangThaiAN";
            this.lblTrangThaiAN.Text = "—";
            this.lblTrangThaiAN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTrangThaiAN.AutoSize = true;
            this.lblTrangThaiAN.MaximumSize = new System.Drawing.Size(290, 0);
            // 
            // lblKeyNguoiXuLy
            // 
            this.lblKeyNguoiXuLy.AutoEllipsis = true;
            this.lblKeyNguoiXuLy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKeyNguoiXuLy.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblKeyNguoiXuLy.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblKeyNguoiXuLy.Name = "lblKeyNguoiXuLy";
            this.lblKeyNguoiXuLy.Text = "Người xử lý";
            this.lblKeyNguoiXuLy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKeyNguoiXuLy.AutoSize = true;
            // 
            // lblNguoiXuLyAN
            // 
            this.lblNguoiXuLyAN.AutoEllipsis = true;
            this.lblNguoiXuLyAN.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNguoiXuLyAN.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblNguoiXuLyAN.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblNguoiXuLyAN.Name = "lblNguoiXuLyAN";
            this.lblNguoiXuLyAN.Text = "—";
            this.lblNguoiXuLyAN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNguoiXuLyAN.AutoSize = true;
            this.lblNguoiXuLyAN.MaximumSize = new System.Drawing.Size(290, 0);
            // 
            // lblKeyGhiChu
            // 
            this.lblKeyGhiChu.AutoEllipsis = true;
            this.lblKeyGhiChu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKeyGhiChu.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblKeyGhiChu.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblKeyGhiChu.Name = "lblKeyGhiChu";
            this.lblKeyGhiChu.Text = "Ghi chú";
            this.lblKeyGhiChu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKeyGhiChu.AutoSize = true;
            // 
            // lblGhiChuAN
            // 
            this.lblGhiChuAN.AutoEllipsis = true;
            this.lblGhiChuAN.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGhiChuAN.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblGhiChuAN.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblGhiChuAN.Name = "lblGhiChuAN";
            this.lblGhiChuAN.Text = "—";
            this.lblGhiChuAN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGhiChuAN.AutoSize = true;
            this.lblGhiChuAN.MaximumSize = new System.Drawing.Size(290, 0);
            // 
            // lblKeyNoiDung
            // 
            this.lblKeyNoiDung.AutoEllipsis = true;
            this.lblKeyNoiDung.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKeyNoiDung.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblKeyNoiDung.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblKeyNoiDung.Name = "lblKeyNoiDung";
            this.lblKeyNoiDung.Text = "Nội dung";
            this.lblKeyNoiDung.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKeyNoiDung.AutoSize = true;
            // 
            // lblNoiDungAN
            // 
            this.lblNoiDungAN.AutoEllipsis = true;
            this.lblNoiDungAN.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNoiDungAN.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblNoiDungAN.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblNoiDungAN.Name = "lblNoiDungAN";
            this.lblNoiDungAN.Text = "—";
            this.lblNoiDungAN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNoiDungAN.AutoSize = true;
            this.lblNoiDungAN.MaximumSize = new System.Drawing.Size(290, 0);
            // 
            // btnVmsVideo
            // 
            this.btnVmsVideo.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnVmsVideo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVmsVideo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnVmsVideo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnVmsVideo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 98, 196);
            this.btnVmsVideo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVmsVideo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnVmsVideo.ForeColor = System.Drawing.Color.White;
            this.btnVmsVideo.IconChar = FontAwesome.Sharp.IconChar.Play;
            this.btnVmsVideo.IconColor = System.Drawing.Color.White;
            this.btnVmsVideo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnVmsVideo.IconSize = 16;
            this.btnVmsVideo.Margin = new System.Windows.Forms.Padding(0, 0, 4, 6);
            this.btnVmsVideo.Name = "btnVmsVideo";
            this.btnVmsVideo.Size = new System.Drawing.Size(200, 32);
            this.btnVmsVideo.TabIndex = 24;
            this.btnVmsVideo.Text = "Video VMS";
            this.btnVmsVideo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnVmsVideo.UseVisualStyleBackColor = false;
            this.btnVmsVideo.Click += new System.EventHandler(this.btnVmsVideo_Click);
            // 
            // btnAlertVideo
            // 
            this.btnAlertVideo.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnAlertVideo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlertVideo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAlertVideo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnAlertVideo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 98, 196);
            this.btnAlertVideo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlertVideo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAlertVideo.ForeColor = System.Drawing.Color.White;
            this.btnAlertVideo.IconChar = FontAwesome.Sharp.IconChar.Bell;
            this.btnAlertVideo.IconColor = System.Drawing.Color.White;
            this.btnAlertVideo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnAlertVideo.IconSize = 16;
            this.btnAlertVideo.Margin = new System.Windows.Forms.Padding(4, 0, 0, 6);
            this.btnAlertVideo.Name = "btnAlertVideo";
            this.btnAlertVideo.Size = new System.Drawing.Size(200, 32);
            this.btnAlertVideo.TabIndex = 24;
            this.btnAlertVideo.Text = "Video cảnh báo";
            this.btnAlertVideo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAlertVideo.UseVisualStyleBackColor = false;
            this.btnAlertVideo.Click += new System.EventHandler(this.btnAlertVideo_Click);
            // 
            // panelFilter
            // 
            this.panelFilter.BackColor = System.Drawing.Color.White;
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 0);
            this.panelFilter.TabIndex = 0;
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Padding = new System.Windows.Forms.Padding(16, 10, 8, 4);
            this.panelFilter.Size = new System.Drawing.Size(1280, 180);
            this.panelFilter.Controls.Add(this.flowFilter);
            this.panelFilter.Controls.Add(this.time);
            // 
            // time
            // 
            this.time.AutoSize = true;
            this.time.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.time.BackColor = System.Drawing.Color.White;
            this.time.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.time.Size = new System.Drawing.Size(560, 90);
            this.time.TabIndex = 1;
            this.time.Name = "time";
            this.time.Dock = System.Windows.Forms.DockStyle.Top;
            // 
            // flowFilter
            // 
            this.flowFilter.TabIndex = 2;
            this.flowFilter.WrapContents = true;
            this.flowFilter.Name = "flowFilter";
            this.flowFilter.Controls.Add(this.cellLoaiBaoCao);
            this.flowFilter.Controls.Add(this.cellCamera);
            this.flowFilter.Controls.Add(this.cellKiemDuyet);
            this.flowFilter.Controls.Add(this.cellDoTinCay);
            this.flowFilter.Controls.Add(this.chkDuLieuLuuTam);
            this.flowFilter.Controls.Add(this.btnFind);
            this.flowFilter.Controls.Add(this.btnSort);
            this.flowFilter.Controls.Add(this.cellSapXep);
            this.flowFilter.Controls.Add(this.btnExport);
            this.flowFilter.AutoSize = true;
            this.flowFilter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowFilter.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.flowFilter.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            // 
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
            this.panelPreview.Size = new System.Drawing.Size(456, 476);
            this.panelPreview.TabIndex = 19;
            this.panelPreview.Controls.Add(this.tablePreview);
            this.panelPreview.Name = "panelPreview";
            // 
            // tablePreview
            // 
            this.tablePreview.ColumnCount = 1;
            this.tablePreview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePreview.BackColor = System.Drawing.Color.White;
            this.tablePreview.Controls.Add(this.picAnh, 0, 0);
            this.tablePreview.Controls.Add(this.tblHeader, 0, 1);
            this.tablePreview.Controls.Add(this.tblInfo, 0, 2);
            this.tablePreview.Controls.Add(this.tblActions, 0, 3);
            this.tablePreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablePreview.Location = new System.Drawing.Point(14, 0);
            this.tablePreview.Padding = new System.Windows.Forms.Padding(10, 8, 10, 10);
            this.tablePreview.RowCount = 4;
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tablePreview.Size = new System.Drawing.Size(442, 476);
            this.tablePreview.TabIndex = 20;
            this.tablePreview.Name = "tablePreview";
            // 
            // panelPlate
            // 
            this.panelPlate.AutoSize = true;
            this.panelPlate.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelPlate.ColumnCount = 1;
            this.panelPlate.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelPlate.Controls.Add(this.panelPlateTop, 0, 0);
            this.panelPlate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPlate.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.panelPlate.RowCount = 2;
            this.panelPlate.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 116F));
            this.panelPlate.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.panelPlate.Size = new System.Drawing.Size(442, 306);
            //
            // panelPlateTop
            //
            this.tblHeader.AutoSize = true;
            this.tblHeader.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tblHeader.ColumnCount = 2;
            this.tblHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tblHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblHeader.Controls.Add(this.picObject, 0, 0);
            this.tblHeader.Controls.Add(this.flowTitle, 1, 0);
            this.tblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.tblHeader.Name = "tblHeader";
            this.tblHeader.RowCount = 1;
            this.tblHeader.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblHeader.TabIndex = 1;
            this.flowTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.flowTitle.AutoSize = true;
            this.flowTitle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowTitle.Controls.Add(this.lblLoaiAN);
            this.flowTitle.Controls.Add(this.lblNgayGio);
            this.flowTitle.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.flowTitle.Name = "flowTitle";
            this.flowTitle.TabIndex = 1;
            this.flowTitle.WrapContents = false;
            this.panelPlateTop.Controls.Add(this.picObject);
            this.panelPlateTop.Controls.Add(this.lblNgayGio);
            this.panelPlateTop.Controls.Add(this.lblLoaiAN);
            this.panelPlateTop.Location = new System.Drawing.Point(0, 0);
            this.panelPlateTop.Margin = new System.Windows.Forms.Padding(0);
            this.panelPlateTop.Name = "panelPlateTop";
            this.panelPlateTop.Size = new System.Drawing.Size(442, 116);
            this.panelPlate.Name = "panelPlate";
            // 
            // tblActions
            // 
            this.tblActions.AutoSize = true;
            this.tblActions.ColumnCount = 2;
            this.tblActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblActions.Controls.Add(this.btnVmsVideo, 0, 0);
            this.tblActions.Controls.Add(this.btnAlertVideo, 1, 0);
            this.tblActions.Controls.Add(this.btnSaveImage, 0, 1);
            this.tblActions.Controls.Add(this.btnBatZoom, 1, 1);
            this.tblActions.Controls.Add(this.btnDetail, 0, 2);
            this.tblActions.SetColumnSpan(this.btnDetail, 2);
            this.tblActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblActions.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.tblActions.Name = "tblActions";
            this.tblActions.RowCount = 3;
            this.tblActions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblActions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblActions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblActions.Size = new System.Drawing.Size(442, 108);
            // 
            // btnSaveImage
            // 
            this.btnSaveImage.BackColor = System.Drawing.Color.White;
            this.btnSaveImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSaveImage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnSaveImage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnSaveImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveImage.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSaveImage.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.btnSaveImage.IconChar = FontAwesome.Sharp.IconChar.Download;
            this.btnSaveImage.IconColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.btnSaveImage.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSaveImage.IconSize = 16;
            this.btnSaveImage.Margin = new System.Windows.Forms.Padding(0, 0, 4, 6);
            this.btnSaveImage.Name = "btnSaveImage";
            this.btnSaveImage.Size = new System.Drawing.Size(200, 32);
            this.btnSaveImage.TabIndex = 25;
            this.btnSaveImage.Text = "Lưu ảnh";
            this.btnSaveImage.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSaveImage.UseVisualStyleBackColor = false;
            this.btnSaveImage.Padding = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.btnSaveImage.Click += new System.EventHandler(this.btnSaveImage_Click);
            this.btnSaveImage.Paint += new System.Windows.Forms.PaintEventHandler(this.DropDownButton_Paint);
            // 
            // btnDetail
            // 
            this.btnDetail.BackColor = System.Drawing.Color.White;
            this.btnDetail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDetail.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnDetail.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDetail.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.btnDetail.IconChar = FontAwesome.Sharp.IconChar.CircleInfo;
            this.btnDetail.IconColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.btnDetail.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnDetail.IconSize = 16;
            this.btnDetail.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnDetail.Name = "btnDetail";
            this.btnDetail.Size = new System.Drawing.Size(200, 32);
            this.btnDetail.TabIndex = 27;
            this.btnDetail.Text = "Xem chi tiết";
            this.btnDetail.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDetail.UseVisualStyleBackColor = false;
            this.btnDetail.Click += new System.EventHandler(this.btnDetail_Click);
            // 
            // menuSaveImage
            // 
            this.menuSaveImage.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.btnCopyAnh, this.btnCopyAnhGoc });
            this.menuSaveImage.Name = "menuSaveImage";
            // 
            // cellLoaiBaoCao
            // 
            this.cellLoaiBaoCao.AutoSize = true;
            this.cellLoaiBaoCao.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellLoaiBaoCao.ColumnCount = 1;
            this.cellLoaiBaoCao.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellLoaiBaoCao.Controls.Add(this.label2, 0, 0);
            this.cellLoaiBaoCao.Controls.Add(this.cbxLoaiBaoCao, 0, 1);
            this.cellLoaiBaoCao.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellLoaiBaoCao.Name = "cellLoaiBaoCao";
            this.cellLoaiBaoCao.RowCount = 2;
            this.cellLoaiBaoCao.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellLoaiBaoCao.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellCamera
            // 
            this.cellCamera.AutoSize = true;
            this.cellCamera.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellCamera.ColumnCount = 1;
            this.cellCamera.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellCamera.Controls.Add(this.label7, 0, 0);
            this.cellCamera.Controls.Add(this.cbxCamera, 0, 1);
            this.cellCamera.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellCamera.Name = "cellCamera";
            this.cellCamera.RowCount = 2;
            this.cellCamera.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellCamera.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellKiemDuyet
            // 
            this.cellKiemDuyet.AutoSize = true;
            this.cellKiemDuyet.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellKiemDuyet.ColumnCount = 1;
            this.cellKiemDuyet.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellKiemDuyet.Controls.Add(this.label3, 0, 0);
            this.cellKiemDuyet.Controls.Add(this.cbxKiemDuyet, 0, 1);
            this.cellKiemDuyet.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellKiemDuyet.Name = "cellKiemDuyet";
            this.cellKiemDuyet.RowCount = 2;
            this.cellKiemDuyet.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellKiemDuyet.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellDoTinCay
            // 
            this.cellDoTinCay.AutoSize = true;
            this.cellDoTinCay.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellDoTinCay.ColumnCount = 1;
            this.cellDoTinCay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellDoTinCay.Controls.Add(this.label1, 0, 0);
            this.cellDoTinCay.Controls.Add(this.numDoTinCay, 0, 1);
            this.cellDoTinCay.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellDoTinCay.Name = "cellDoTinCay";
            this.cellDoTinCay.RowCount = 2;
            this.cellDoTinCay.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellDoTinCay.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // btnSort
            // 
            this.btnSort.BackColor = System.Drawing.Color.White;
            this.btnSort.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSort.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnSort.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnSort.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSort.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSort.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.btnSort.IconChar = FontAwesome.Sharp.IconChar.ArrowDownWideShort;
            this.btnSort.IconColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.btnSort.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSort.IconSize = 15;
            this.btnSort.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSort.Margin = new System.Windows.Forms.Padding(0, 20, 0, 4);
            this.btnSort.Name = "btnSort";
            this.btnSort.Padding = new System.Windows.Forms.Padding(8, 0, 22, 0);
            this.btnSort.Size = new System.Drawing.Size(124, 27);
            this.btnSort.TabIndex = 21;
            this.btnSort.Text = "Mới nhất";
            this.btnSort.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSort.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSort.UseVisualStyleBackColor = false;
            // 
            // menuSort
            // 
            this.menuSort.Name = "menuSort";
            // 
            // miExportPdf
            // 
            this.miExportPdf.Name = "miExportPdf";
            this.miExportPdf.Size = new System.Drawing.Size(170, 24);
            this.miExportPdf.Text = "PDF (.pdf)";
            this.miExportPdf.Click += new System.EventHandler(this.miExportPdf_Click);
            // 
            // miExportCsv
            // 
            this.miExportCsv.Name = "miExportCsv";
            this.miExportCsv.Size = new System.Drawing.Size(170, 24);
            this.miExportCsv.Text = "CSV (.csv)";
            this.miExportCsv.Click += new System.EventHandler(this.miExportCsv_Click);
            // 
            // menuExport
            // 
            this.menuExport.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.btnXuatExcell, this.miExportPdf, this.miExportCsv });
            this.menuExport.Name = "menuExport";
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.White;
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnExport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExport.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.btnExport.IconChar = FontAwesome.Sharp.IconChar.FileArrowDown;
            this.btnExport.IconColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.btnExport.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnExport.IconSize = 15;
            this.btnExport.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExport.Margin = new System.Windows.Forms.Padding(6, 20, 8, 4);
            this.btnExport.Name = "btnExport";
            this.btnExport.Padding = new System.Windows.Forms.Padding(8, 0, 22, 0);
            this.btnExport.Size = new System.Drawing.Size(124, 27);
            this.btnExport.TabIndex = 22;
            this.btnExport.Text = "Xuất file";
            this.btnExport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnExport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            this.btnExport.Paint += new System.Windows.Forms.PaintEventHandler(this.DropDownButton_Paint);
            // 
            // cellSapXep
            // 
            this.cellSapXep.AutoSize = true;
            this.cellSapXep.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellSapXep.ColumnCount = 1;
            this.cellSapXep.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellSapXep.Controls.Add(this.label4, 0, 0);
            this.cellSapXep.Controls.Add(this.cbxSapXep, 0, 1);
            this.cellSapXep.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellSapXep.Name = "cellSapXep";
            this.cellSapXep.Visible = false;
            this.cellSapXep.RowCount = 2;
            this.cellSapXep.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellSapXep.RowStyles.Add(new System.Windows.Forms.RowStyle());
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
            this.panelPlateTop.ResumeLayout(false);
            this.panelPlateTop.PerformLayout();
            this.flowTitle.ResumeLayout(false);
            this.flowTitle.PerformLayout();
            this.tblHeader.ResumeLayout(false);
            this.tblHeader.PerformLayout();
            this.tblInfo.ResumeLayout(false);
            this.tblInfo.PerformLayout();
            this.tblActions.ResumeLayout(false);
            this.tblActions.PerformLayout();
            this.tablePreview.ResumeLayout(false);
            this.tablePreview.PerformLayout();
            this.panelPreview.ResumeLayout(false);
            this.panelPreview.PerformLayout();
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox picObject;
        private STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox picAnh;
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
        private System.Windows.Forms.ToolStripMenuItem cmiKhoiPhuc;
        private FontAwesome.Sharp.IconButton btnFind;
        private System.Windows.Forms.ToolStripMenuItem btnXuatExcell;
        private STM_KhaiThac_AnNinh.Core.Common.ComboLoc cbxLoaiBaoCao;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox chkDuLieuLuuTam;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelXemAnh;
        private FontAwesome.Sharp.IconButton btnBatZoom;
        private System.Windows.Forms.NumericUpDown numDoTinCay;
        private System.Windows.Forms.ToolStripMenuItem cmiXacNhanXuLy;
        private System.Windows.Forms.ToolStripMenuItem cmiGhiChu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbxKiemDuyet;
        private System.Windows.Forms.Panel panelViewAnh;
        private System.Windows.Forms.ToolStripMenuItem btnCopyAnhGoc;
        private System.Windows.Forms.ToolStripMenuItem btnCopyAnh;
        private System.Windows.Forms.Label lblNgayGio;
        private FontAwesome.Sharp.IconButton btnVmsVideo;
        private FontAwesome.Sharp.IconButton btnAlertVideo;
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
        private STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker time;
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Panel panelFooter;
        private STM_KhaiThac_AnNinh.Controls.Reports.ReportPager pager;
        private System.Windows.Forms.Panel panelPreview;
        private System.Windows.Forms.TableLayoutPanel tablePreview;
        private System.Windows.Forms.TableLayoutPanel panelPlate;
        private System.Windows.Forms.Panel panelPlateTop;
        private System.Windows.Forms.TableLayoutPanel cellLoaiBaoCao;
        private System.Windows.Forms.TableLayoutPanel cellCamera;
        private System.Windows.Forms.TableLayoutPanel cellKiemDuyet;
        private System.Windows.Forms.TableLayoutPanel cellDoTinCay;
        private System.Windows.Forms.TableLayoutPanel cellSapXep;
        private System.Windows.Forms.TableLayoutPanel tblActions;
        private FontAwesome.Sharp.IconButton btnDetail;
        private FontAwesome.Sharp.IconButton btnSaveImage;
        private System.Windows.Forms.ContextMenuStrip menuSaveImage;
        private FontAwesome.Sharp.IconButton btnSort;
        private System.Windows.Forms.ContextMenuStrip menuSort;
        private System.Windows.Forms.ToolStripMenuItem miExportPdf;
        private System.Windows.Forms.ToolStripMenuItem miExportCsv;
        private System.Windows.Forms.ContextMenuStrip menuExport;
        private FontAwesome.Sharp.IconButton btnExport;
        private System.Windows.Forms.TableLayoutPanel tblInfo;
        private System.Windows.Forms.TableLayoutPanel tblHeader;
        private System.Windows.Forms.FlowLayoutPanel flowTitle;
        private System.Windows.Forms.Label lblLoaiAN;
        private System.Windows.Forms.Label lblKeyCamera;
        private System.Windows.Forms.Label lblCameraAN;
        private System.Windows.Forms.Label lblKeyGps;
        private System.Windows.Forms.Label lblGpsAN;
        private System.Windows.Forms.Label lblKeyDoTin;
        private System.Windows.Forms.Label lblDoTinAN;
        private System.Windows.Forms.Label lblKeyTrangThai;
        private System.Windows.Forms.Label lblTrangThaiAN;
        private System.Windows.Forms.Label lblKeyNguoiXuLy;
        private System.Windows.Forms.Label lblNguoiXuLyAN;
        private System.Windows.Forms.Label lblKeyGhiChu;
        private System.Windows.Forms.Label lblGhiChuAN;
        private System.Windows.Forms.Label lblKeyNoiDung;
        private System.Windows.Forms.Label lblNoiDungAN;
    }
}
