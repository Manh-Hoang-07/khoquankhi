namespace STM_KhaiThac_AnNinh.Forms.Reports.Face
{
    partial class frmBCKhuonMat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBCKhuonMat));
            System.Windows.Forms.DataGridViewCellStyle rptHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rptAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rptCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTotal = new System.Windows.Forms.Label();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmiCopyAnh = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiXoaDuLieu = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiXacNhanXuLy = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiGhiChu = new System.Windows.Forms.ToolStripMenuItem();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cboKinh = new System.Windows.Forms.ComboBox();
            this.cboKhauTrang = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cboNhom = new System.Windows.Forms.ComboBox();
            this.chkGomNhom = new System.Windows.Forms.CheckBox();
            this.cmiKhoiPhuc = new System.Windows.Forms.ToolStripMenuItem();
            this.chkXoaTam = new System.Windows.Forms.CheckBox();
            this.btnFind = new FontAwesome.Sharp.IconButton();
            this.label23 = new System.Windows.Forms.Label();
            this.txtTenNhanVienTimKiem = new System.Windows.Forms.TextBox();
            this.btnDoiTuong = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbxHienThi = new System.Windows.Forms.ComboBox();
            this.btnXuatExcell = new System.Windows.Forms.ToolStripMenuItem();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxSapXep = new System.Windows.Forms.ComboBox();
            this.timkiemWorker = new System.ComponentModel.BackgroundWorker();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.picKhuonMat = new System.Windows.Forms.PictureBox();
            this.picAnh = new STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox();
            this.txtBietDanh = new System.Windows.Forms.TextBox();
            this.picKhuonMatDK = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtDonViCanCanhBao = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txtVuViec = new System.Windows.Forms.TextBox();
            this.lblThongTinDoiTuong = new System.Windows.Forms.Label();
            this.txtTenNhanVien = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.lblDetectedFace = new System.Windows.Forms.Label();
            this.lblRegisteredFace = new System.Windows.Forms.Label();
            this.tblInfo = new System.Windows.Forms.TableLayoutPanel();
            this.lblKeyCamera = new System.Windows.Forms.Label();
            this.lblCameraKM = new System.Windows.Forms.Label();
            this.lblKeyThoiGian = new System.Windows.Forms.Label();
            this.lblThoiGianKM = new System.Windows.Forms.Label();
            this.lblKeyGps = new System.Windows.Forms.Label();
            this.lblGpsKM = new System.Windows.Forms.Label();
            this.lblKeyTrangThai = new System.Windows.Forms.Label();
            this.lblTrangThaiKM = new System.Windows.Forms.Label();
            this.lblKeyGhiChu = new System.Windows.Forms.Label();
            this.lblGhiChuKM = new System.Windows.Forms.Label();
            this.btnCopyAnh = new System.Windows.Forms.ToolStripMenuItem();
            this.btnHienChonTracking = new System.Windows.Forms.Button();
            this.btnTracking = new System.Windows.Forms.Button();
            this.btnCopyAnhGoc = new System.Windows.Forms.ToolStripMenuItem();
            this.btnBatZoom = new FontAwesome.Sharp.IconButton();
            this.panelXemAnh = new System.Windows.Forms.Panel();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.IDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ChonColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.DateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenCameraColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenNhanVienColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaKhongMoCuaColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IDEventColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BangEventColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BietDanhColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VuViecColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DonViCanCanhBaoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TrangThaiColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GhiChuXuLyColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NguoiXuLyColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelViewAnh = new System.Windows.Forms.Panel();
            this.btnVmsVideo = new FontAwesome.Sharp.IconButton();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.time = new STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker();
            this.flowFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panelPreview = new System.Windows.Forms.Panel();
            this.tablePreview = new System.Windows.Forms.TableLayoutPanel();
            this.panelFace = new System.Windows.Forms.TableLayoutPanel();
            this.panelFaceTop = new System.Windows.Forms.Panel();
            this.tblHeader = new System.Windows.Forms.TableLayoutPanel();
            this.flowTitle = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTitleFace = new System.Windows.Forms.Label();
            this.lblSubtitleFace = new System.Windows.Forms.Label();
            this.lblBadgeFace = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.pager = new STM_KhaiThac_AnNinh.Controls.Reports.ReportPager();
            this.cellCamera = new System.Windows.Forms.TableLayoutPanel();
            this.cellTenNhanVienTimKiem = new System.Windows.Forms.TableLayoutPanel();
            this.cellNhom = new System.Windows.Forms.TableLayoutPanel();
            this.cellKhauTrang = new System.Windows.Forms.TableLayoutPanel();
            this.cellKinh = new System.Windows.Forms.TableLayoutPanel();
            this.cellHienThi = new System.Windows.Forms.TableLayoutPanel();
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
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKhuonMat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKhuonMatDK)).BeginInit();
            this.panelXemAnh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.panelViewAnh.SuspendLayout();
            this.panelFilter.SuspendLayout();
            this.flowFilter.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelPreview.SuspendLayout();
            this.tablePreview.SuspendLayout();
            this.panelFace.SuspendLayout();
            this.panelFaceTop.SuspendLayout();
            this.tblHeader.SuspendLayout();
            this.flowTitle.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            //
            // kiểu ô của lưới (giống các báo cáo khác)
            //
            rptHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            rptHeaderStyle.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            rptHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            rptHeaderStyle.ForeColor = System.Drawing.Color.White;
            rptHeaderStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            rptHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            rptHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            rptHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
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
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblTotal.Location = new System.Drawing.Point(16, 14);
            this.lblTotal.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblTotal.Text = "Tổng số: 0 bản ghi";
            //
            // saveFileDialog1
            //
            resources.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
            //
            // contextMenuStrip1
            //
            resources.ApplyResources(this.contextMenuStrip1, "contextMenuStrip1");
            this.contextMenuStrip1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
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
            this.cmiCopyAnh.Text = "Lưu ảnh";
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
            this.cmiKhoiPhuc.Name = "cmiKhoiPhuc";
            this.cmiKhoiPhuc.Size = new System.Drawing.Size(164, 22);
            this.cmiKhoiPhuc.Text = "Khôi phục";
            this.cmiKhoiPhuc.Click += new System.EventHandler(this.cmiKhoiPhuc_Click);
            // 
            // chkXoaTam
            // 
            this.chkXoaTam.AutoSize = true;
            this.chkXoaTam.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkXoaTam.Margin = new System.Windows.Forms.Padding(0, 24, 14, 6);
            this.chkXoaTam.Name = "chkXoaTam";
            this.chkXoaTam.Text = "Xóa tạm";
            this.chkXoaTam.UseVisualStyleBackColor = true;
            this.chkXoaTam.CheckedChanged += new System.EventHandler(this.chkXoaTam_CheckedChanged);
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
            // cbxCamera
            //
            resources.ApplyResources(this.cbxCamera, "cbxCamera");
            this.cbxCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCamera.FormattingEnabled = true;
            this.cbxCamera.Items.AddRange(new object[] {
            resources.GetString("cbxCamera.Items")});
            this.cbxCamera.Name = "cbxCamera";
            this.cbxCamera.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.cbxCamera.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxCamera.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxCamera.Size = new System.Drawing.Size(200, 25);
            this.cbxCamera.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            //
            // label23
            //
            resources.ApplyResources(this.label23, "label23");
            this.label23.Name = "label23";
            this.label23.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label23.AutoSize = true;
            this.label23.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label23.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label23.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label23.Dock = System.Windows.Forms.DockStyle.None;
            //
            // txtTenNhanVienTimKiem
            //
            resources.ApplyResources(this.txtTenNhanVienTimKiem, "txtTenNhanVienTimKiem");
            this.txtTenNhanVienTimKiem.BackColor = System.Drawing.Color.White;
            this.txtTenNhanVienTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenNhanVienTimKiem.Name = "txtTenNhanVienTimKiem";
            this.txtTenNhanVienTimKiem.ReadOnly = true;
            this.txtTenNhanVienTimKiem.TabStop = false;
            this.txtTenNhanVienTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTenNhanVienTimKiem.AutoSize = false;
            this.txtTenNhanVienTimKiem.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.txtTenNhanVienTimKiem.Size = new System.Drawing.Size(200, 25);
            this.txtTenNhanVienTimKiem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.txtTenNhanVienTimKiem.Dock = System.Windows.Forms.DockStyle.None;
            //
            // btnDoiTuong
            //
            resources.ApplyResources(this.btnDoiTuong, "btnDoiTuong");
            this.btnDoiTuong.Name = "btnDoiTuong";
            this.btnDoiTuong.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnDoiTuong.Text = "...";
            this.btnDoiTuong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnDoiTuong.Image = null;
            this.btnDoiTuong.Padding = new System.Windows.Forms.Padding(0);
            this.btnDoiTuong.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.btnDoiTuong.Size = new System.Drawing.Size(32, 25);
            this.btnDoiTuong.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnDoiTuong.Dock = System.Windows.Forms.DockStyle.None;
            this.btnDoiTuong.UseVisualStyleBackColor = true;
            this.btnDoiTuong.Click += new System.EventHandler(this.btnCanBo_Click);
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
            // cboNhom
            //
            resources.ApplyResources(this.cboNhom, "cboNhom");
            this.cboNhom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhom.FormattingEnabled = true;
            this.cboNhom.Name = "cboNhom";
            this.cboNhom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboNhom.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cboNhom.Size = new System.Drawing.Size(160, 25);
            this.cboNhom.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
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
            // cboKhauTrang
            //
            resources.ApplyResources(this.cboKhauTrang, "cboKhauTrang");
            this.cboKhauTrang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhauTrang.FormattingEnabled = true;
            this.cboKhauTrang.Items.AddRange(new object[] {
            resources.GetString("cboKhauTrang.Items"),
            resources.GetString("cboKhauTrang.Items1"),
            resources.GetString("cboKhauTrang.Items2")});
            this.cboKhauTrang.Name = "cboKhauTrang";
            this.cboKhauTrang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboKhauTrang.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cboKhauTrang.Size = new System.Drawing.Size(110, 25);
            this.cboKhauTrang.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            //
            // label5
            //
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label5.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label5.Dock = System.Windows.Forms.DockStyle.None;
            //
            // cboKinh
            //
            resources.ApplyResources(this.cboKinh, "cboKinh");
            this.cboKinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKinh.FormattingEnabled = true;
            this.cboKinh.Items.AddRange(new object[] {
            resources.GetString("cboKinh.Items"),
            resources.GetString("cboKinh.Items1"),
            resources.GetString("cboKinh.Items2"),
            resources.GetString("cboKinh.Items3"),
            resources.GetString("cboKinh.Items4")});
            this.cboKinh.Name = "cboKinh";
            this.cboKinh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboKinh.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cboKinh.Size = new System.Drawing.Size(130, 25);
            this.cboKinh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            //
            // label11
            //
            resources.ApplyResources(this.label11, "label11");
            this.label11.Name = "label11";
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label11.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label11.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label11.Dock = System.Windows.Forms.DockStyle.None;
            //
            // cbxHienThi
            //
            resources.ApplyResources(this.cbxHienThi, "cbxHienThi");
            this.cbxHienThi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxHienThi.FormattingEnabled = true;
            this.cbxHienThi.Items.AddRange(new object[] {
            resources.GetString("cbxHienThi.Items"),
            resources.GetString("cbxHienThi.Items1"),
            resources.GetString("cbxHienThi.Items2")});
            this.cbxHienThi.Name = "cbxHienThi";
            this.cbxHienThi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxHienThi.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxHienThi.Size = new System.Drawing.Size(190, 25);
            this.cbxHienThi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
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
            // chkGomNhom
            //
            resources.ApplyResources(this.chkGomNhom, "chkGomNhom");
            this.chkGomNhom.Name = "chkGomNhom";
            this.chkGomNhom.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.chkGomNhom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkGomNhom.AutoSize = true;
            this.chkGomNhom.Margin = new System.Windows.Forms.Padding(0, 24, 8, 6);
            this.chkGomNhom.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.chkGomNhom.Dock = System.Windows.Forms.DockStyle.None;
            this.chkGomNhom.UseVisualStyleBackColor = true;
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
            // btnXuatExcell
            //
            this.btnXuatExcell.Name = "btnXuatExcell";
            this.btnXuatExcell.Size = new System.Drawing.Size(170, 24);
            this.btnXuatExcell.Text = "Excel (.xlsx)";
            this.btnXuatExcell.Click += new System.EventHandler(this.btnXuatExcell_Click);
            //
            // btnHienChonTracking
            //
            resources.ApplyResources(this.btnHienChonTracking, "btnHienChonTracking");
            this.btnHienChonTracking.Name = "btnHienChonTracking";
            this.btnHienChonTracking.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnHienChonTracking.Text = "Chọn tracking";
            this.btnHienChonTracking.Image = null;
            this.btnHienChonTracking.Padding = new System.Windows.Forms.Padding(0);
            this.btnHienChonTracking.Margin = new System.Windows.Forms.Padding(0, 20, 8, 6);
            this.btnHienChonTracking.Size = new System.Drawing.Size(130, 25);
            this.btnHienChonTracking.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnHienChonTracking.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnHienChonTracking.Dock = System.Windows.Forms.DockStyle.None;
            this.btnHienChonTracking.UseVisualStyleBackColor = true;
            this.btnHienChonTracking.Click += new System.EventHandler(this.btnHienChonTracking_Click);
            //
            // btnTracking
            //
            resources.ApplyResources(this.btnTracking, "btnTracking");
            this.btnTracking.Name = "btnTracking";
            this.btnTracking.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnTracking.Image = null;
            this.btnTracking.Padding = new System.Windows.Forms.Padding(0);
            this.btnTracking.Margin = new System.Windows.Forms.Padding(0, 20, 8, 6);
            this.btnTracking.Size = new System.Drawing.Size(110, 25);
            this.btnTracking.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnTracking.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnTracking.Dock = System.Windows.Forms.DockStyle.None;
            this.btnTracking.UseVisualStyleBackColor = true;
            this.btnTracking.Click += new System.EventHandler(this.btnTracking_Click);
            //
            // timkiemWorker
            //
            this.timkiemWorker.WorkerReportsProgress = true;
            this.timkiemWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.timkiemWorker_DoWork);
            this.timkiemWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.timkiemWorker_RunWorkerCompleted);
            //
            // picLoading
            //
            resources.ApplyResources(this.picLoading, "picLoading");
            this.picLoading.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoading.Name = "picLoading";
            this.picLoading.BackColor = System.Drawing.Color.Transparent;
            this.picLoading.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picLoading.Dock = System.Windows.Forms.DockStyle.None;
            this.picLoading.Location = new System.Drawing.Point(620, 330);
            this.picLoading.Size = new System.Drawing.Size(120, 112);
            this.picLoading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLoading.TabStop = false;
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
            this.ChonColumn,
            this.DateColumn,
            this.TimeColumn,
            this.TenCameraColumn,
            this.TenNhanVienColumn,
            this.MaKhongMoCuaColumn,
            this.IDEventColumn,
            this.BangEventColumn,
            this.BietDanhColumn,
            this.VuViecColumn,
            this.DonViCanCanhBaoColumn,
            this.TrangThaiColumn,
            this.GhiChuXuLyColumn,
            this.NguoiXuLyColumn,
            this.Column1,
            this.Column2,
            this.Column3});
            this.dataGridView.ContextMenuStrip = this.contextMenuStrip1;
            this.dataGridView.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_CellMouseDown);
            this.dataGridView.GridColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.dataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dataGridView.ColumnHeadersDefaultCellStyle = rptHeaderStyle;
            this.dataGridView.AlternatingRowsDefaultCellStyle = rptAltStyle;
            this.dataGridView.DefaultCellStyle = rptCellStyle;
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.MultiSelect = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.RowTemplate.Height = 32;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.Location = new System.Drawing.Point(16, 0);
            this.dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView.Size = new System.Drawing.Size(792, 484);
            this.dataGridView.TabIndex = 18;
            this.dataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellClick);
            this.dataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellDoubleClick);
            this.dataGridView.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_CellMouseUp);
            this.dataGridView.SelectionChanged += new System.EventHandler(this.dataGridView_SelectionChanged);
            this.dataGridView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView_KeyDown);
            this.dataGridView.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dataGridView_KeyUp);
            //
            // IDColumn
            //
            resources.ApplyResources(this.IDColumn, "IDColumn");
            this.IDColumn.Name = "IDColumn";
            this.IDColumn.ReadOnly = true;
            //
            // ChonColumn
            //
            resources.ApplyResources(this.ChonColumn, "ChonColumn");
            this.ChonColumn.Name = "ChonColumn";
            this.ChonColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            //
            // DateColumn
            //
            resources.ApplyResources(this.DateColumn, "DateColumn");
            this.DateColumn.Name = "DateColumn";
            this.DateColumn.ReadOnly = true;
            //
            // TimeColumn
            //
            resources.ApplyResources(this.TimeColumn, "TimeColumn");
            this.TimeColumn.Name = "TimeColumn";
            this.TimeColumn.ReadOnly = true;
            //
            // TenCameraColumn
            //
            resources.ApplyResources(this.TenCameraColumn, "TenCameraColumn");
            this.TenCameraColumn.Name = "TenCameraColumn";
            this.TenCameraColumn.ReadOnly = true;
            this.TenCameraColumn.Width = 140;
            //
            // TenNhanVienColumn
            //
            resources.ApplyResources(this.TenNhanVienColumn, "TenNhanVienColumn");
            this.TenNhanVienColumn.Name = "TenNhanVienColumn";
            this.TenNhanVienColumn.ReadOnly = true;
            this.TenNhanVienColumn.Width = 160;
            //
            // MaKhongMoCuaColumn
            //
            resources.ApplyResources(this.MaKhongMoCuaColumn, "MaKhongMoCuaColumn");
            this.MaKhongMoCuaColumn.Name = "MaKhongMoCuaColumn";
            this.MaKhongMoCuaColumn.ReadOnly = true;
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
            this.BietDanhColumn.ReadOnly = true;
            this.BietDanhColumn.Width = 120;
            //
            // VuViecColumn
            //
            resources.ApplyResources(this.VuViecColumn, "VuViecColumn");
            this.VuViecColumn.Name = "VuViecColumn";
            this.VuViecColumn.ReadOnly = true;
            this.VuViecColumn.Width = 160;
            //
            // DonViCanCanhBaoColumn
            //
            resources.ApplyResources(this.DonViCanCanhBaoColumn, "DonViCanCanhBaoColumn");
            this.DonViCanCanhBaoColumn.Name = "DonViCanCanhBaoColumn";
            this.DonViCanCanhBaoColumn.ReadOnly = true;
            this.DonViCanCanhBaoColumn.Width = 110;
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
            this.GhiChuXuLyColumn.ReadOnly = true;
            //
            // NguoiXuLyColumn
            //
            resources.ApplyResources(this.NguoiXuLyColumn, "NguoiXuLyColumn");
            this.NguoiXuLyColumn.Name = "NguoiXuLyColumn";
            this.NguoiXuLyColumn.ReadOnly = true;
            //
            // Column1
            //
            resources.ApplyResources(this.Column1, "Column1");
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            //
            // Column2
            //
            resources.ApplyResources(this.Column2, "Column2");
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            //
            // Column3
            //
            resources.ApplyResources(this.Column3, "Column3");
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            //
            // lblTieuDe
            //
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lblTieuDe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Size = new System.Drawing.Size(442, 30);
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.Text = "Hình ảnh sự kiện";
            //
            // picAnh
            //
            resources.ApplyResources(this.picAnh, "picAnh");
            this.picAnh.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.picAnh.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.picAnh.Name = "picAnh";
            this.picAnh.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.picAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAnh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picAnh.TabStop = false;
            //
            // panelXemAnh
            //
            resources.ApplyResources(this.panelXemAnh, "panelXemAnh");
            this.panelXemAnh.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.panelXemAnh.Name = "panelXemAnh";
            this.panelXemAnh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelXemAnh.Location = new System.Drawing.Point(0, 0);
            this.panelXemAnh.Margin = new System.Windows.Forms.Padding(0);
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
            // picKhuonMat
            //
            resources.ApplyResources(this.picKhuonMat, "picKhuonMat");
            this.picKhuonMat.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.picKhuonMat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picKhuonMat.Name = "picKhuonMat";
            this.picKhuonMat.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picKhuonMat.Dock = System.Windows.Forms.DockStyle.None;
            this.picKhuonMat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.picKhuonMat.Location = new System.Drawing.Point(0, 8);
            this.picKhuonMat.Size = new System.Drawing.Size(96, 110);
            this.picKhuonMat.TabStop = false;
            //
            // lblDetectedFace
            //
            this.lblDetectedFace.AutoSize = false;
            this.lblDetectedFace.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDetectedFace.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblDetectedFace.Location = new System.Drawing.Point(0, 120);
            this.lblDetectedFace.Name = "lblDetectedFace";
            this.lblDetectedFace.Size = new System.Drawing.Size(96, 18);
            this.lblDetectedFace.Text = "Ảnh phát hiện";
            this.lblDetectedFace.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // picKhuonMatDK
            //
            resources.ApplyResources(this.picKhuonMatDK, "picKhuonMatDK");
            this.picKhuonMatDK.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.picKhuonMatDK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picKhuonMatDK.Name = "picKhuonMatDK";
            this.picKhuonMatDK.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picKhuonMatDK.Dock = System.Windows.Forms.DockStyle.None;
            this.picKhuonMatDK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.picKhuonMatDK.Location = new System.Drawing.Point(104, 8);
            this.picKhuonMatDK.Size = new System.Drawing.Size(96, 110);
            this.picKhuonMatDK.TabStop = false;
            //
            // lblRegisteredFace
            //
            this.lblRegisteredFace.AutoSize = false;
            this.lblRegisteredFace.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRegisteredFace.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblRegisteredFace.Location = new System.Drawing.Point(104, 120);
            this.lblRegisteredFace.Name = "lblRegisteredFace";
            this.lblRegisteredFace.Size = new System.Drawing.Size(96, 18);
            this.lblRegisteredFace.Text = "Ảnh đăng ký";
            this.lblRegisteredFace.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblThongTinDoiTuong
            //
            resources.ApplyResources(this.lblThongTinDoiTuong, "lblThongTinDoiTuong");
            this.lblThongTinDoiTuong.BackColor = System.Drawing.Color.Transparent;
            this.lblThongTinDoiTuong.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblThongTinDoiTuong.Name = "lblThongTinDoiTuong";
            this.lblThongTinDoiTuong.AutoSize = false;
            this.lblThongTinDoiTuong.Dock = System.Windows.Forms.DockStyle.None;
            this.lblThongTinDoiTuong.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblThongTinDoiTuong.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblThongTinDoiTuong.Location = new System.Drawing.Point(212, 6);
            this.lblThongTinDoiTuong.Size = new System.Drawing.Size(230, 22);
            this.lblThongTinDoiTuong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblThongTinDoiTuong.Text = "Thông tin đối tượng";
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
            this.tblInfo.Controls.Add(this.lblCameraKM, 1, 0);
            this.tblInfo.Controls.Add(this.lblKeyThoiGian, 0, 1);
            this.tblInfo.Controls.Add(this.lblThoiGianKM, 1, 1);
            this.tblInfo.Controls.Add(this.lblKeyGps, 0, 2);
            this.tblInfo.Controls.Add(this.lblGpsKM, 1, 2);
            this.tblInfo.Controls.Add(this.lblKeyTrangThai, 0, 3);
            this.tblInfo.Controls.Add(this.lblTrangThaiKM, 1, 3);
            this.tblInfo.Controls.Add(this.lblKeyGhiChu, 0, 4);
            this.tblInfo.Controls.Add(this.lblGhiChuKM, 1, 4);
            this.tblInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblInfo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.tblInfo.Name = "tblInfo";
            this.tblInfo.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.tblInfo.RowCount = 5;
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.Size = new System.Drawing.Size(442, 132);
            //
            // lblKeyCamera
            //
            this.lblKeyCamera.AutoEllipsis = true;
            this.lblKeyCamera.AutoSize = true;
            this.lblKeyCamera.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKeyCamera.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblKeyCamera.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblKeyCamera.Name = "lblKeyCamera";
            this.lblKeyCamera.Text = "Camera";
            this.lblKeyCamera.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblCameraKM
            //
            this.lblCameraKM.AutoEllipsis = true;
            this.lblCameraKM.AutoSize = true;
            this.lblCameraKM.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblCameraKM.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCameraKM.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblCameraKM.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblCameraKM.Name = "lblCameraKM";
            this.lblCameraKM.Text = "—";
            this.lblCameraKM.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblKeyThoiGian
            //
            this.lblKeyThoiGian.AutoEllipsis = true;
            this.lblKeyThoiGian.AutoSize = true;
            this.lblKeyThoiGian.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKeyThoiGian.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblKeyThoiGian.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblKeyThoiGian.Name = "lblKeyThoiGian";
            this.lblKeyThoiGian.Text = "Thời gian";
            this.lblKeyThoiGian.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblThoiGianKM
            //
            this.lblThoiGianKM.AutoEllipsis = true;
            this.lblThoiGianKM.AutoSize = true;
            this.lblThoiGianKM.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblThoiGianKM.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblThoiGianKM.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblThoiGianKM.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblThoiGianKM.Name = "lblThoiGianKM";
            this.lblThoiGianKM.Text = "—";
            this.lblThoiGianKM.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblKeyGps
            //
            this.lblKeyGps.AutoEllipsis = true;
            this.lblKeyGps.AutoSize = true;
            this.lblKeyGps.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKeyGps.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblKeyGps.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblKeyGps.Name = "lblKeyGps";
            this.lblKeyGps.Text = "Tọa độ GPS";
            this.lblKeyGps.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblGpsKM
            //
            this.lblGpsKM.AutoEllipsis = true;
            this.lblGpsKM.AutoSize = true;
            this.lblGpsKM.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblGpsKM.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGpsKM.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblGpsKM.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblGpsKM.Name = "lblGpsKM";
            this.lblGpsKM.Text = "—";
            this.lblGpsKM.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblKeyTrangThai
            //
            this.lblKeyTrangThai.AutoEllipsis = true;
            this.lblKeyTrangThai.AutoSize = true;
            this.lblKeyTrangThai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKeyTrangThai.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblKeyTrangThai.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblKeyTrangThai.Name = "lblKeyTrangThai";
            this.lblKeyTrangThai.Text = "Trạng thái";
            this.lblKeyTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTrangThaiKM
            //
            this.lblTrangThaiKM.AutoEllipsis = true;
            this.lblTrangThaiKM.AutoSize = true;
            this.lblTrangThaiKM.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblTrangThaiKM.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTrangThaiKM.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblTrangThaiKM.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblTrangThaiKM.Name = "lblTrangThaiKM";
            this.lblTrangThaiKM.Text = "—";
            this.lblTrangThaiKM.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblKeyGhiChu
            //
            this.lblKeyGhiChu.AutoEllipsis = true;
            this.lblKeyGhiChu.AutoSize = true;
            this.lblKeyGhiChu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKeyGhiChu.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblKeyGhiChu.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblKeyGhiChu.Name = "lblKeyGhiChu";
            this.lblKeyGhiChu.Text = "Ghi chú";
            this.lblKeyGhiChu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblGhiChuKM
            //
            this.lblGhiChuKM.AutoEllipsis = true;
            this.lblGhiChuKM.AutoSize = true;
            this.lblGhiChuKM.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblGhiChuKM.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGhiChuKM.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblGhiChuKM.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblGhiChuKM.Name = "lblGhiChuKM";
            this.lblGhiChuKM.Text = "—";
            this.lblGhiChuKM.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // label14
            //
            resources.ApplyResources(this.label14, "label14");
            this.label14.Name = "label14";
            this.label14.AutoSize = false;
            this.label14.AutoEllipsis = true;
            this.label14.Dock = System.Windows.Forms.DockStyle.None;
            this.label14.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label14.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.label14.Location = new System.Drawing.Point(212, 32);
            this.label14.Size = new System.Drawing.Size(92, 22);
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtTenNhanVien
            //
            resources.ApplyResources(this.txtTenNhanVien, "txtTenNhanVien");
            this.txtTenNhanVien.BackColor = System.Drawing.Color.White;
            this.txtTenNhanVien.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTenNhanVien.Name = "txtTenNhanVien";
            this.txtTenNhanVien.ReadOnly = true;
            this.txtTenNhanVien.TabStop = false;
            this.txtTenNhanVien.Dock = System.Windows.Forms.DockStyle.None;
            this.txtTenNhanVien.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtTenNhanVien.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtTenNhanVien.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.txtTenNhanVien.Location = new System.Drawing.Point(306, 35);
            this.txtTenNhanVien.Size = new System.Drawing.Size(136, 17);
            //
            // label10
            //
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            this.label10.AutoSize = false;
            this.label10.AutoEllipsis = true;
            this.label10.Dock = System.Windows.Forms.DockStyle.None;
            this.label10.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label10.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.label10.Location = new System.Drawing.Point(212, 58);
            this.label10.Size = new System.Drawing.Size(92, 22);
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label10.Text = "Mã định danh";
            //
            // txtBietDanh
            //
            resources.ApplyResources(this.txtBietDanh, "txtBietDanh");
            this.txtBietDanh.BackColor = System.Drawing.Color.White;
            this.txtBietDanh.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBietDanh.Name = "txtBietDanh";
            this.txtBietDanh.ReadOnly = true;
            this.txtBietDanh.TabStop = false;
            this.txtBietDanh.Dock = System.Windows.Forms.DockStyle.None;
            this.txtBietDanh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtBietDanh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBietDanh.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.txtBietDanh.Location = new System.Drawing.Point(306, 61);
            this.txtBietDanh.Size = new System.Drawing.Size(136, 17);
            //
            // label12
            //
            resources.ApplyResources(this.label12, "label12");
            this.label12.Name = "label12";
            this.label12.AutoSize = false;
            this.label12.AutoEllipsis = true;
            this.label12.Dock = System.Windows.Forms.DockStyle.None;
            this.label12.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label12.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.label12.Location = new System.Drawing.Point(212, 84);
            this.label12.Size = new System.Drawing.Size(92, 22);
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label12.Text = "Email";
            //
            // txtVuViec
            //
            resources.ApplyResources(this.txtVuViec, "txtVuViec");
            this.txtVuViec.BackColor = System.Drawing.Color.White;
            this.txtVuViec.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtVuViec.Name = "txtVuViec";
            this.txtVuViec.ReadOnly = true;
            this.txtVuViec.TabStop = false;
            this.txtVuViec.Dock = System.Windows.Forms.DockStyle.None;
            this.txtVuViec.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtVuViec.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtVuViec.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.txtVuViec.Location = new System.Drawing.Point(306, 87);
            this.txtVuViec.Size = new System.Drawing.Size(136, 17);
            //
            // label1
            //
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            this.label1.AutoSize = false;
            this.label1.AutoEllipsis = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.None;
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.label1.Location = new System.Drawing.Point(212, 110);
            this.label1.Size = new System.Drawing.Size(92, 22);
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label1.Text = "Điện thoại";
            //
            // txtDonViCanCanhBao
            //
            resources.ApplyResources(this.txtDonViCanCanhBao, "txtDonViCanCanhBao");
            this.txtDonViCanCanhBao.BackColor = System.Drawing.Color.White;
            this.txtDonViCanCanhBao.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDonViCanCanhBao.Name = "txtDonViCanCanhBao";
            this.txtDonViCanCanhBao.ReadOnly = true;
            this.txtDonViCanCanhBao.TabStop = false;
            this.txtDonViCanCanhBao.Dock = System.Windows.Forms.DockStyle.None;
            this.txtDonViCanCanhBao.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtDonViCanCanhBao.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDonViCanCanhBao.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.txtDonViCanCanhBao.Location = new System.Drawing.Point(306, 113);
            this.txtDonViCanCanhBao.Size = new System.Drawing.Size(136, 17);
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
            this.btnVmsVideo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnVmsVideo.Name = "btnVmsVideo";
            this.btnVmsVideo.Size = new System.Drawing.Size(200, 32);
            this.btnVmsVideo.TabIndex = 24;
            this.btnVmsVideo.Text = "Video VMS";
            this.btnVmsVideo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnVmsVideo.UseVisualStyleBackColor = false;
            this.btnVmsVideo.Click += new System.EventHandler(this.btnVmsVideo_Click);
            //
            // btnCopyAnh
            //
            this.btnCopyAnh.Name = "btnCopyAnh";
            this.btnCopyAnh.Size = new System.Drawing.Size(170, 24);
            this.btnCopyAnh.Text = "Lưu ảnh";
            this.btnCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            //
            // btnCopyAnhGoc
            //
            this.btnCopyAnhGoc.Name = "btnCopyAnhGoc";
            this.btnCopyAnhGoc.Size = new System.Drawing.Size(170, 24);
            this.btnCopyAnhGoc.Text = "Lưu ảnh gốc";
            this.btnCopyAnhGoc.Click += new System.EventHandler(this.btnCopyAnhGoc_Click);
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
            this.flowFilter.Controls.Add(this.cellCamera);
            this.flowFilter.Controls.Add(this.cellTenNhanVienTimKiem);
            this.flowFilter.Controls.Add(this.cellNhom);
            this.flowFilter.Controls.Add(this.cellKhauTrang);
            this.flowFilter.Controls.Add(this.cellKinh);
            this.flowFilter.Controls.Add(this.cellHienThi);
            this.flowFilter.Controls.Add(this.chkGomNhom);
            this.flowFilter.Controls.Add(this.chkXoaTam);
            this.flowFilter.Controls.Add(this.btnFind);
            this.flowFilter.Controls.Add(this.btnSort);
            this.flowFilter.Controls.Add(this.cellSapXep);
            this.flowFilter.Controls.Add(this.btnExport);
            this.flowFilter.Controls.Add(this.btnHienChonTracking);
            this.flowFilter.Controls.Add(this.btnTracking);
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
            this.panelBody.Size = new System.Drawing.Size(1280, 524);
            this.panelBody.TabIndex = 17;
            this.panelBody.Controls.Add(this.dataGridView);
            this.panelBody.Controls.Add(this.panelPreview);
            this.panelBody.Name = "panelBody";
            //
            // panelPreview
            //
            this.panelPreview.BackColor = System.Drawing.Color.White;
            this.panelPreview.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelPreview.Location = new System.Drawing.Point(808, 0);
            this.panelPreview.Size = new System.Drawing.Size(456, 516);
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
            this.tablePreview.Controls.Add(this.panelFace, 0, 2);
            this.tablePreview.Controls.Add(this.tblActions, 0, 3);
            this.tablePreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablePreview.Location = new System.Drawing.Point(14, 0);
            this.tablePreview.Padding = new System.Windows.Forms.Padding(10, 8, 10, 10);
            this.tablePreview.RowCount = 4;
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tablePreview.Size = new System.Drawing.Size(442, 516);
            this.tablePreview.TabIndex = 20;
            this.tablePreview.Name = "tablePreview";
            //
            // panelFace
            //
            this.panelFace.AutoSize = true;
            this.panelFace.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelFace.ColumnCount = 1;
            this.panelFace.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelFace.Controls.Add(this.tblInfo, 0, 0);
            this.panelFace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFace.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.panelFace.RowCount = 1;
            this.panelFace.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.panelFace.Size = new System.Drawing.Size(442, 276);
            //
            // panelFaceTop
            //
            this.tblHeader.AutoSize = true;
            this.tblHeader.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tblHeader.ColumnCount = 2;
            this.tblHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tblHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblHeader.Controls.Add(this.panelFaceTop, 0, 0);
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
            this.flowTitle.Controls.Add(this.lblTitleFace);
            this.flowTitle.Controls.Add(this.lblSubtitleFace);
            this.flowTitle.Controls.Add(this.lblBadgeFace);
            this.flowTitle.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.flowTitle.Name = "flowTitle";
            this.flowTitle.TabIndex = 1;
            this.flowTitle.WrapContents = false;
            this.lblTitleFace.AutoSize = true;
            this.lblTitleFace.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitleFace.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblTitleFace.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblTitleFace.Name = "lblTitleFace";
            this.lblTitleFace.Text = "—";
            this.lblSubtitleFace.AutoSize = true;
            this.lblSubtitleFace.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitleFace.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblSubtitleFace.Margin = new System.Windows.Forms.Padding(1, 1, 0, 0);
            this.lblSubtitleFace.Name = "lblSubtitleFace";
            this.lblSubtitleFace.Text = "—";
            this.lblBadgeFace.AutoSize = true;
            this.lblBadgeFace.BackColor = System.Drawing.Color.FromArgb(253, 236, 234);
            this.lblBadgeFace.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblBadgeFace.ForeColor = System.Drawing.Color.FromArgb(180, 35, 24);
            this.lblBadgeFace.Margin = new System.Windows.Forms.Padding(1, 5, 0, 0);
            this.lblBadgeFace.Name = "lblBadgeFace";
            this.lblBadgeFace.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.lblBadgeFace.Text = "—";
            this.lblBadgeFace.Visible = false;
            this.panelFaceTop.Controls.Add(this.picKhuonMat);
            this.panelFaceTop.Controls.Add(this.lblDetectedFace);
            this.panelFaceTop.Controls.Add(this.picKhuonMatDK);
            this.panelFaceTop.Controls.Add(this.lblRegisteredFace);
            this.panelFaceTop.Controls.Add(this.lblThongTinDoiTuong);
            this.panelFaceTop.Controls.Add(this.label14);
            this.panelFaceTop.Controls.Add(this.txtTenNhanVien);
            this.panelFaceTop.Controls.Add(this.label10);
            this.panelFaceTop.Controls.Add(this.txtBietDanh);
            this.panelFaceTop.Controls.Add(this.label12);
            this.panelFaceTop.Controls.Add(this.txtVuViec);
            this.panelFaceTop.Controls.Add(this.label1);
            this.panelFaceTop.Controls.Add(this.txtDonViCanCanhBao);
            this.panelFaceTop.Location = new System.Drawing.Point(0, 0);
            this.panelFaceTop.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.panelFaceTop.Name = "panelFaceTop";
            this.panelFaceTop.Size = new System.Drawing.Size(442, 138);
            this.panelFace.Name = "panelFace";
            // 
            // tblActions
            // 
            this.tblActions.AutoSize = true;
            this.tblActions.ColumnCount = 2;
            this.tblActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblActions.Controls.Add(this.btnVmsVideo, 0, 0);
            this.tblActions.SetColumnSpan(this.btnVmsVideo, 2);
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
            // panelFooter
            //
            this.panelFooter.BackColor = System.Drawing.Color.White;
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 716);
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
            // cellTenNhanVienTimKiem
            // 
            this.cellTenNhanVienTimKiem.AutoSize = true;
            this.cellTenNhanVienTimKiem.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellTenNhanVienTimKiem.ColumnCount = 2;
            this.cellTenNhanVienTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellTenNhanVienTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellTenNhanVienTimKiem.Controls.Add(this.label23, 0, 0);
            this.cellTenNhanVienTimKiem.Controls.Add(this.txtTenNhanVienTimKiem, 0, 1);
            this.cellTenNhanVienTimKiem.Controls.Add(this.btnDoiTuong, 1, 1);
            this.cellTenNhanVienTimKiem.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellTenNhanVienTimKiem.Name = "cellTenNhanVienTimKiem";
            this.cellTenNhanVienTimKiem.RowCount = 2;
            this.cellTenNhanVienTimKiem.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellTenNhanVienTimKiem.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellTenNhanVienTimKiem.SetColumnSpan(this.label23, 2);
            // 
            // cellNhom
            // 
            this.cellNhom.AutoSize = true;
            this.cellNhom.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellNhom.ColumnCount = 1;
            this.cellNhom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellNhom.Controls.Add(this.label2, 0, 0);
            this.cellNhom.Controls.Add(this.cboNhom, 0, 1);
            this.cellNhom.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellNhom.Name = "cellNhom";
            this.cellNhom.RowCount = 2;
            this.cellNhom.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellNhom.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellKhauTrang
            // 
            this.cellKhauTrang.AutoSize = true;
            this.cellKhauTrang.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellKhauTrang.ColumnCount = 1;
            this.cellKhauTrang.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellKhauTrang.Controls.Add(this.label3, 0, 0);
            this.cellKhauTrang.Controls.Add(this.cboKhauTrang, 0, 1);
            this.cellKhauTrang.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellKhauTrang.Name = "cellKhauTrang";
            this.cellKhauTrang.RowCount = 2;
            this.cellKhauTrang.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellKhauTrang.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellKinh
            // 
            this.cellKinh.AutoSize = true;
            this.cellKinh.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellKinh.ColumnCount = 1;
            this.cellKinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellKinh.Controls.Add(this.label5, 0, 0);
            this.cellKinh.Controls.Add(this.cboKinh, 0, 1);
            this.cellKinh.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellKinh.Name = "cellKinh";
            this.cellKinh.RowCount = 2;
            this.cellKinh.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellKinh.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellHienThi
            // 
            this.cellHienThi.AutoSize = true;
            this.cellHienThi.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellHienThi.ColumnCount = 1;
            this.cellHienThi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellHienThi.Controls.Add(this.label11, 0, 0);
            this.cellHienThi.Controls.Add(this.cbxHienThi, 0, 1);
            this.cellHienThi.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellHienThi.Name = "cellHienThi";
            this.cellHienThi.RowCount = 2;
            this.cellHienThi.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellHienThi.RowStyles.Add(new System.Windows.Forms.RowStyle());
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
            // frmBCKhuonMat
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
            this.Name = "frmBCKhuonMat";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Báo cáo sự kiện khuôn mặt";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBCKhuonMat_FormClosing);
            this.Load += new System.EventHandler(this.frmBaoCaoKM_Load);
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKhuonMat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKhuonMatDK)).EndInit();
            this.panelXemAnh.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.panelViewAnh.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.panelFace.ResumeLayout(false);
            this.panelFace.PerformLayout();
            this.panelFaceTop.ResumeLayout(false);
            this.panelFaceTop.PerformLayout();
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
            this.panelBody.ResumeLayout(false);
            this.flowFilter.ResumeLayout(false);
            this.flowFilter.PerformLayout();
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox picKhuonMat;
        private STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox picAnh;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.PictureBox picLoading;
        private System.ComponentModel.BackgroundWorker timkiemWorker;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cbxCamera;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbxHienThi;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbxSapXep;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cmiCopyAnh;
        private System.Windows.Forms.ToolStripMenuItem cmiXoaDuLieu;
        private FontAwesome.Sharp.IconButton btnFind;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtTenNhanVienTimKiem;
        private System.Windows.Forms.Button btnDoiTuong;
        private System.Windows.Forms.ToolStripMenuItem btnXuatExcell;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDonViCanCanhBao;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtVuViec;
        private System.Windows.Forms.TableLayoutPanel tblInfo;
        private System.Windows.Forms.Label lblKeyCamera;
        private System.Windows.Forms.Label lblCameraKM;
        private System.Windows.Forms.Label lblKeyThoiGian;
        private System.Windows.Forms.Label lblThoiGianKM;
        private System.Windows.Forms.Label lblKeyGps;
        private System.Windows.Forms.Label lblGpsKM;
        private System.Windows.Forms.Label lblKeyTrangThai;
        private System.Windows.Forms.Label lblTrangThaiKM;
        private System.Windows.Forms.Label lblKeyGhiChu;
        private System.Windows.Forms.Label lblGhiChuKM;
        private System.Windows.Forms.Label lblThongTinDoiTuong;
        private System.Windows.Forms.PictureBox picKhuonMatDK;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtTenNhanVien;
        private System.Windows.Forms.Label lblDetectedFace;
        private System.Windows.Forms.Label lblRegisteredFace;
        private System.Windows.Forms.ToolStripMenuItem btnCopyAnh;
        private System.Windows.Forms.CheckBox chkGomNhom;
        private System.Windows.Forms.ToolStripMenuItem cmiKhoiPhuc;
        private System.Windows.Forms.CheckBox chkXoaTam;
        private System.Windows.Forms.TextBox txtBietDanh;
        private System.Windows.Forms.Button btnHienChonTracking;
        private System.Windows.Forms.Button btnTracking;
        private System.Windows.Forms.ToolStripMenuItem btnCopyAnhGoc;
        private FontAwesome.Sharp.IconButton btnBatZoom;
        private System.Windows.Forms.Panel panelXemAnh;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.ToolStripMenuItem cmiXacNhanXuLy;
        private System.Windows.Forms.ToolStripMenuItem cmiGhiChu;
        private System.Windows.Forms.Panel panelViewAnh;
        private FontAwesome.Sharp.IconButton btnVmsVideo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboNhom;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboKinh;
        private System.Windows.Forms.ComboBox cboKhauTrang;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ChonColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenCameraColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenNhanVienColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaKhongMoCuaColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDEventColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn BangEventColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn BietDanhColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VuViecColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DonViCanCanhBaoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TrangThaiColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn GhiChuXuLyColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn NguoiXuLyColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.Panel panelFilter;
        private STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker time;
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Panel panelPreview;
        private System.Windows.Forms.TableLayoutPanel tablePreview;
        private System.Windows.Forms.TableLayoutPanel panelFace;
        private System.Windows.Forms.Panel panelFaceTop;
        private System.Windows.Forms.TableLayoutPanel tblHeader;
        private System.Windows.Forms.FlowLayoutPanel flowTitle;
        private System.Windows.Forms.Label lblTitleFace;
        private System.Windows.Forms.Label lblSubtitleFace;
        private System.Windows.Forms.Label lblBadgeFace;
        private System.Windows.Forms.Panel panelFooter;
        private STM_KhaiThac_AnNinh.Controls.Reports.ReportPager pager;
        private System.Windows.Forms.TableLayoutPanel cellCamera;
        private System.Windows.Forms.TableLayoutPanel cellTenNhanVienTimKiem;
        private System.Windows.Forms.TableLayoutPanel cellNhom;
        private System.Windows.Forms.TableLayoutPanel cellKhauTrang;
        private System.Windows.Forms.TableLayoutPanel cellKinh;
        private System.Windows.Forms.TableLayoutPanel cellHienThi;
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
    }
}
