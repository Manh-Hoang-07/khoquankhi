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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTotal = new System.Windows.Forms.Label();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmiCopyAnh = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiKhoiPhuc = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiXacNhanXuLy = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiGhiChu = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiXoaDuLieu = new System.Windows.Forms.ToolStripMenuItem();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cboKinh = new System.Windows.Forms.ComboBox();
            this.cboKhauTrang = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cboNhom = new System.Windows.Forms.ComboBox();
            this.chkGomNhom = new System.Windows.Forms.CheckBox();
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
            this.flowFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.cellCamera = new System.Windows.Forms.FlowLayoutPanel();
            this.cellTenNhanVienTimKiem = new System.Windows.Forms.FlowLayoutPanel();
            this.panelTimKiem = new System.Windows.Forms.FlowLayoutPanel();
            this.cellNhom = new System.Windows.Forms.FlowLayoutPanel();
            this.cellKhauTrang = new System.Windows.Forms.FlowLayoutPanel();
            this.cellKinh = new System.Windows.Forms.FlowLayoutPanel();
            this.cellHienThi = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSort = new FontAwesome.Sharp.IconButton();
            this.cellSapXep = new System.Windows.Forms.FlowLayoutPanel();
            this.btnExport = new FontAwesome.Sharp.IconButton();
            this.time = new STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panelPreview = new System.Windows.Forms.Panel();
            this.tablePreview = new System.Windows.Forms.TableLayoutPanel();
            this.tblHeader = new System.Windows.Forms.TableLayoutPanel();
            this.panelFaceTop = new System.Windows.Forms.Panel();
            this.flowTitle = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTitleFace = new System.Windows.Forms.Label();
            this.lblSubtitleFace = new System.Windows.Forms.Label();
            this.lblBadgeFace = new System.Windows.Forms.Label();
            this.panelFace = new System.Windows.Forms.TableLayoutPanel();
            this.tblActions = new System.Windows.Forms.TableLayoutPanel();
            this.btnSaveImage = new FontAwesome.Sharp.IconButton();
            this.btnDetail = new FontAwesome.Sharp.IconButton();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.pager = new STM_KhaiThac_AnNinh.Controls.Reports.ReportPager();
            this.menuSaveImage = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuSort = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miExportPdf = new System.Windows.Forms.ToolStripMenuItem();
            this.miExportCsv = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExport = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKhuonMat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKhuonMatDK)).BeginInit();
            this.tblInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.panelViewAnh.SuspendLayout();
            this.panelFilter.SuspendLayout();
            this.flowFilter.SuspendLayout();
            this.cellCamera.SuspendLayout();
            this.cellTenNhanVienTimKiem.SuspendLayout();
            this.panelTimKiem.SuspendLayout();
            this.cellNhom.SuspendLayout();
            this.cellKhauTrang.SuspendLayout();
            this.cellKinh.SuspendLayout();
            this.cellHienThi.SuspendLayout();
            this.cellSapXep.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelPreview.SuspendLayout();
            this.tablePreview.SuspendLayout();
            this.tblHeader.SuspendLayout();
            this.panelFaceTop.SuspendLayout();
            this.flowTitle.SuspendLayout();
            this.panelFace.SuspendLayout();
            this.tblActions.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.menuSaveImage.SuspendLayout();
            this.menuExport.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTotal
            // 
            resources.ApplyResources(this.lblTotal, "lblTotal");
            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.lblTotal.Name = "lblTotal";
            // 
            // saveFileDialog1
            // 
            resources.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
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
            // 
            // cmiGhiChu
            // 
            resources.ApplyResources(this.cmiGhiChu, "cmiGhiChu");
            this.cmiGhiChu.Name = "cmiGhiChu";
            this.cmiGhiChu.Click += new System.EventHandler(this.cmiGhiChu_Click);
            // 
            // cmiXoaDuLieu
            // 
            resources.ApplyResources(this.cmiXoaDuLieu, "cmiXoaDuLieu");
            this.cmiXoaDuLieu.Name = "cmiXoaDuLieu";
            this.cmiXoaDuLieu.Click += new System.EventHandler(this.cmiXoaDuLieu_Click);
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(128)))), ((int)(((byte)(142)))));
            this.label5.Name = "label5";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(128)))), ((int)(((byte)(142)))));
            this.label3.Name = "label3";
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
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(128)))), ((int)(((byte)(142)))));
            this.label2.Name = "label2";
            // 
            // cboNhom
            // 
            resources.ApplyResources(this.cboNhom, "cboNhom");
            this.cboNhom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhom.FormattingEnabled = true;
            this.cboNhom.Name = "cboNhom";
            // 
            // chkGomNhom
            // 
            resources.ApplyResources(this.chkGomNhom, "chkGomNhom");
            this.chkGomNhom.Name = "chkGomNhom";
            this.chkGomNhom.UseVisualStyleBackColor = true;
            // 
            // chkXoaTam
            // 
            resources.ApplyResources(this.chkXoaTam, "chkXoaTam");
            this.chkXoaTam.Name = "chkXoaTam";
            this.chkXoaTam.UseVisualStyleBackColor = true;
            this.chkXoaTam.CheckedChanged += new System.EventHandler(this.chkXoaTam_CheckedChanged);
            // 
            // btnFind
            // 
            resources.ApplyResources(this.btnFind, "btnFind");
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnFind.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFind.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnFind.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(98)))), ((int)(((byte)(196)))));
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnFind.IconColor = System.Drawing.Color.White;
            this.btnFind.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnFind.IconSize = 15;
            this.btnFind.Name = "btnFind";
            this.btnFind.UseVisualStyleBackColor = false;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // label23
            // 
            resources.ApplyResources(this.label23, "label23");
            this.label23.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(128)))), ((int)(((byte)(142)))));
            this.label23.Name = "label23";
            // 
            // txtTenNhanVienTimKiem
            // 
            resources.ApplyResources(this.txtTenNhanVienTimKiem, "txtTenNhanVienTimKiem");
            this.txtTenNhanVienTimKiem.BackColor = System.Drawing.Color.White;
            this.txtTenNhanVienTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenNhanVienTimKiem.Name = "txtTenNhanVienTimKiem";
            this.txtTenNhanVienTimKiem.ReadOnly = true;
            this.txtTenNhanVienTimKiem.TabStop = false;
            // 
            // btnDoiTuong
            // 
            resources.ApplyResources(this.btnDoiTuong, "btnDoiTuong");
            this.btnDoiTuong.Name = "btnDoiTuong";
            this.btnDoiTuong.UseVisualStyleBackColor = true;
            this.btnDoiTuong.Click += new System.EventHandler(this.btnCanBo_Click);
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(128)))), ((int)(((byte)(142)))));
            this.label11.Name = "label11";
            // 
            // cbxCamera
            // 
            resources.ApplyResources(this.cbxCamera, "cbxCamera");
            this.cbxCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCamera.FormattingEnabled = true;
            this.cbxCamera.Items.AddRange(new object[] {
            resources.GetString("cbxCamera.Items")});
            this.cbxCamera.Name = "cbxCamera";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(128)))), ((int)(((byte)(142)))));
            this.label7.Name = "label7";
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
            // 
            // btnXuatExcell
            // 
            resources.ApplyResources(this.btnXuatExcell, "btnXuatExcell");
            this.btnXuatExcell.Name = "btnXuatExcell";
            this.btnXuatExcell.Click += new System.EventHandler(this.btnXuatExcell_Click);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(128)))), ((int)(((byte)(142)))));
            this.label4.Name = "label4";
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
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // picLoading
            // 
            resources.ApplyResources(this.picLoading, "picLoading");
            this.picLoading.BackColor = System.Drawing.Color.Transparent;
            this.picLoading.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoading.Name = "picLoading";
            this.picLoading.TabStop = false;
            // 
            // picKhuonMat
            // 
            resources.ApplyResources(this.picKhuonMat, "picKhuonMat");
            this.picKhuonMat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            this.picKhuonMat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picKhuonMat.Name = "picKhuonMat";
            this.picKhuonMat.TabStop = false;
            // 
            // picAnh
            // 
            resources.ApplyResources(this.picAnh, "picAnh");
            this.picAnh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.picAnh.ForeColor = System.Drawing.Color.White;
            this.picAnh.Name = "picAnh";
            this.picAnh.TabStop = false;
            // 
            // txtBietDanh
            // 
            resources.ApplyResources(this.txtBietDanh, "txtBietDanh");
            this.txtBietDanh.BackColor = System.Drawing.Color.White;
            this.txtBietDanh.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBietDanh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            this.txtBietDanh.Name = "txtBietDanh";
            this.txtBietDanh.ReadOnly = true;
            this.txtBietDanh.TabStop = false;
            // 
            // picKhuonMatDK
            // 
            resources.ApplyResources(this.picKhuonMatDK, "picKhuonMatDK");
            this.picKhuonMatDK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            this.picKhuonMatDK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picKhuonMatDK.Name = "picKhuonMatDK";
            this.picKhuonMatDK.TabStop = false;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.AutoEllipsis = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.label1.Name = "label1";
            // 
            // txtDonViCanCanhBao
            // 
            resources.ApplyResources(this.txtDonViCanCanhBao, "txtDonViCanCanhBao");
            this.txtDonViCanCanhBao.BackColor = System.Drawing.Color.White;
            this.txtDonViCanCanhBao.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDonViCanCanhBao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            this.txtDonViCanCanhBao.Name = "txtDonViCanCanhBao";
            this.txtDonViCanCanhBao.ReadOnly = true;
            this.txtDonViCanCanhBao.TabStop = false;
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.AutoEllipsis = true;
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.label10.Name = "label10";
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.label12.AutoEllipsis = true;
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.label12.Name = "label12";
            // 
            // txtVuViec
            // 
            resources.ApplyResources(this.txtVuViec, "txtVuViec");
            this.txtVuViec.BackColor = System.Drawing.Color.White;
            this.txtVuViec.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtVuViec.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            this.txtVuViec.Name = "txtVuViec";
            this.txtVuViec.ReadOnly = true;
            this.txtVuViec.TabStop = false;
            // 
            // lblThongTinDoiTuong
            // 
            resources.ApplyResources(this.lblThongTinDoiTuong, "lblThongTinDoiTuong");
            this.lblThongTinDoiTuong.BackColor = System.Drawing.Color.Transparent;
            this.lblThongTinDoiTuong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblThongTinDoiTuong.Name = "lblThongTinDoiTuong";
            // 
            // txtTenNhanVien
            // 
            resources.ApplyResources(this.txtTenNhanVien, "txtTenNhanVien");
            this.txtTenNhanVien.BackColor = System.Drawing.Color.White;
            this.txtTenNhanVien.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTenNhanVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            this.txtTenNhanVien.Name = "txtTenNhanVien";
            this.txtTenNhanVien.ReadOnly = true;
            this.txtTenNhanVien.TabStop = false;
            // 
            // label14
            // 
            resources.ApplyResources(this.label14, "label14");
            this.label14.AutoEllipsis = true;
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.label14.Name = "label14";
            // 
            // lblDetectedFace
            // 
            resources.ApplyResources(this.lblDetectedFace, "lblDetectedFace");
            this.lblDetectedFace.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.lblDetectedFace.Name = "lblDetectedFace";
            // 
            // lblRegisteredFace
            // 
            resources.ApplyResources(this.lblRegisteredFace, "lblRegisteredFace");
            this.lblRegisteredFace.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.lblRegisteredFace.Name = "lblRegisteredFace";
            // 
            // tblInfo
            // 
            resources.ApplyResources(this.tblInfo, "tblInfo");
            this.tblInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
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
            this.tblInfo.Name = "tblInfo";
            // 
            // lblKeyCamera
            // 
            resources.ApplyResources(this.lblKeyCamera, "lblKeyCamera");
            this.lblKeyCamera.AutoEllipsis = true;
            this.lblKeyCamera.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.lblKeyCamera.Name = "lblKeyCamera";
            // 
            // lblCameraKM
            // 
            resources.ApplyResources(this.lblCameraKM, "lblCameraKM");
            this.lblCameraKM.AutoEllipsis = true;
            this.lblCameraKM.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(44)))));
            this.lblCameraKM.Name = "lblCameraKM";
            // 
            // lblKeyThoiGian
            // 
            resources.ApplyResources(this.lblKeyThoiGian, "lblKeyThoiGian");
            this.lblKeyThoiGian.AutoEllipsis = true;
            this.lblKeyThoiGian.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.lblKeyThoiGian.Name = "lblKeyThoiGian";
            // 
            // lblThoiGianKM
            // 
            resources.ApplyResources(this.lblThoiGianKM, "lblThoiGianKM");
            this.lblThoiGianKM.AutoEllipsis = true;
            this.lblThoiGianKM.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(44)))));
            this.lblThoiGianKM.Name = "lblThoiGianKM";
            // 
            // lblKeyGps
            // 
            resources.ApplyResources(this.lblKeyGps, "lblKeyGps");
            this.lblKeyGps.AutoEllipsis = true;
            this.lblKeyGps.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.lblKeyGps.Name = "lblKeyGps";
            // 
            // lblGpsKM
            // 
            resources.ApplyResources(this.lblGpsKM, "lblGpsKM");
            this.lblGpsKM.AutoEllipsis = true;
            this.lblGpsKM.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(44)))));
            this.lblGpsKM.Name = "lblGpsKM";
            // 
            // lblKeyTrangThai
            // 
            resources.ApplyResources(this.lblKeyTrangThai, "lblKeyTrangThai");
            this.lblKeyTrangThai.AutoEllipsis = true;
            this.lblKeyTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.lblKeyTrangThai.Name = "lblKeyTrangThai";
            // 
            // lblTrangThaiKM
            // 
            resources.ApplyResources(this.lblTrangThaiKM, "lblTrangThaiKM");
            this.lblTrangThaiKM.AutoEllipsis = true;
            this.lblTrangThaiKM.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(44)))));
            this.lblTrangThaiKM.Name = "lblTrangThaiKM";
            // 
            // lblKeyGhiChu
            // 
            resources.ApplyResources(this.lblKeyGhiChu, "lblKeyGhiChu");
            this.lblKeyGhiChu.AutoEllipsis = true;
            this.lblKeyGhiChu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.lblKeyGhiChu.Name = "lblKeyGhiChu";
            // 
            // lblGhiChuKM
            // 
            resources.ApplyResources(this.lblGhiChuKM, "lblGhiChuKM");
            this.lblGhiChuKM.AutoEllipsis = true;
            this.lblGhiChuKM.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(44)))));
            this.lblGhiChuKM.Name = "lblGhiChuKM";
            // 
            // btnCopyAnh
            // 
            resources.ApplyResources(this.btnCopyAnh, "btnCopyAnh");
            this.btnCopyAnh.Name = "btnCopyAnh";
            this.btnCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            // 
            // btnHienChonTracking
            // 
            resources.ApplyResources(this.btnHienChonTracking, "btnHienChonTracking");
            this.btnHienChonTracking.Name = "btnHienChonTracking";
            this.btnHienChonTracking.UseVisualStyleBackColor = true;
            this.btnHienChonTracking.Click += new System.EventHandler(this.btnHienChonTracking_Click);
            // 
            // btnTracking
            // 
            resources.ApplyResources(this.btnTracking, "btnTracking");
            this.btnTracking.Name = "btnTracking";
            this.btnTracking.UseVisualStyleBackColor = true;
            this.btnTracking.Click += new System.EventHandler(this.btnTracking_Click);
            // 
            // btnCopyAnhGoc
            // 
            resources.ApplyResources(this.btnCopyAnhGoc, "btnCopyAnhGoc");
            this.btnCopyAnhGoc.Name = "btnCopyAnhGoc";
            this.btnCopyAnhGoc.Click += new System.EventHandler(this.btnCopyAnhGoc_Click);
            // 
            // btnBatZoom
            // 
            resources.ApplyResources(this.btnBatZoom, "btnBatZoom");
            this.btnBatZoom.BackColor = System.Drawing.Color.White;
            this.btnBatZoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBatZoom.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(206)))), ((int)(((byte)(214)))));
            this.btnBatZoom.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.btnBatZoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));
            this.btnBatZoom.IconChar = FontAwesome.Sharp.IconChar.Expand;
            this.btnBatZoom.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.btnBatZoom.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnBatZoom.IconSize = 16;
            this.btnBatZoom.Name = "btnBatZoom";
            this.btnBatZoom.UseVisualStyleBackColor = false;
            this.btnBatZoom.Click += new System.EventHandler(this.btnBatZoom_Click);
            // 
            // panelXemAnh
            // 
            resources.ApplyResources(this.panelXemAnh, "panelXemAnh");
            this.panelXemAnh.Name = "panelXemAnh";
            // 
            // dataGridView
            // 
            resources.ApplyResources(this.dataGridView, "dataGridView");
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(242)))), ((int)(((byte)(250)))));
            this.dataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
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
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(153)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(236)))), ((int)(((byte)(242)))));
            this.dataGridView.MultiSelect = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.RowTemplate.Height = 32;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellClick);
            this.dataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellDoubleClick);
            this.dataGridView.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_CellMouseDown);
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
            // 
            // TenNhanVienColumn
            // 
            resources.ApplyResources(this.TenNhanVienColumn, "TenNhanVienColumn");
            this.TenNhanVienColumn.Name = "TenNhanVienColumn";
            this.TenNhanVienColumn.ReadOnly = true;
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
            // 
            // VuViecColumn
            // 
            resources.ApplyResources(this.VuViecColumn, "VuViecColumn");
            this.VuViecColumn.Name = "VuViecColumn";
            this.VuViecColumn.ReadOnly = true;
            // 
            // DonViCanCanhBaoColumn
            // 
            resources.ApplyResources(this.DonViCanCanhBaoColumn, "DonViCanCanhBaoColumn");
            this.DonViCanCanhBaoColumn.Name = "DonViCanCanhBaoColumn";
            this.DonViCanCanhBaoColumn.ReadOnly = true;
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
            // panelViewAnh
            // 
            resources.ApplyResources(this.panelViewAnh, "panelViewAnh");
            this.panelViewAnh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.panelViewAnh.Controls.Add(this.panelXemAnh);
            this.panelViewAnh.Name = "panelViewAnh";
            // 
            // btnVmsVideo
            // 
            resources.ApplyResources(this.btnVmsVideo, "btnVmsVideo");
            this.btnVmsVideo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.tblActions.SetColumnSpan(this.btnVmsVideo, 2);
            this.btnVmsVideo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVmsVideo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnVmsVideo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(98)))), ((int)(((byte)(196)))));
            this.btnVmsVideo.ForeColor = System.Drawing.Color.White;
            this.btnVmsVideo.IconChar = FontAwesome.Sharp.IconChar.Play;
            this.btnVmsVideo.IconColor = System.Drawing.Color.White;
            this.btnVmsVideo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnVmsVideo.IconSize = 16;
            this.btnVmsVideo.Name = "btnVmsVideo";
            this.btnVmsVideo.UseVisualStyleBackColor = false;
            this.btnVmsVideo.Click += new System.EventHandler(this.btnVmsVideo_Click);
            // 
            // panelFilter
            // 
            resources.ApplyResources(this.panelFilter, "panelFilter");
            this.panelFilter.BackColor = System.Drawing.Color.White;
            this.panelFilter.Controls.Add(this.flowFilter);
            this.panelFilter.Controls.Add(this.time);
            this.panelFilter.Name = "panelFilter";
            // 
            // flowFilter
            // 
            resources.ApplyResources(this.flowFilter, "flowFilter");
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
            this.flowFilter.Name = "flowFilter";
            // 
            // cellCamera
            // 
            resources.ApplyResources(this.cellCamera, "cellCamera");
            this.cellCamera.Controls.Add(this.label7);
            this.cellCamera.Controls.Add(this.cbxCamera);
            this.cellCamera.Name = "cellCamera";
            // 
            // cellTenNhanVienTimKiem
            // 
            resources.ApplyResources(this.cellTenNhanVienTimKiem, "cellTenNhanVienTimKiem");
            this.cellTenNhanVienTimKiem.Controls.Add(this.label23);
            this.cellTenNhanVienTimKiem.Controls.Add(this.panelTimKiem);
            this.cellTenNhanVienTimKiem.Name = "cellTenNhanVienTimKiem";
            // 
            // panelTimKiem
            // 
            resources.ApplyResources(this.panelTimKiem, "panelTimKiem");
            this.panelTimKiem.Controls.Add(this.txtTenNhanVienTimKiem);
            this.panelTimKiem.Controls.Add(this.btnDoiTuong);
            this.panelTimKiem.Name = "panelTimKiem";
            // 
            // cellNhom
            // 
            resources.ApplyResources(this.cellNhom, "cellNhom");
            this.cellNhom.Controls.Add(this.label2);
            this.cellNhom.Controls.Add(this.cboNhom);
            this.cellNhom.Name = "cellNhom";
            // 
            // cellKhauTrang
            // 
            resources.ApplyResources(this.cellKhauTrang, "cellKhauTrang");
            this.cellKhauTrang.Controls.Add(this.label3);
            this.cellKhauTrang.Controls.Add(this.cboKhauTrang);
            this.cellKhauTrang.Name = "cellKhauTrang";
            // 
            // cellKinh
            // 
            resources.ApplyResources(this.cellKinh, "cellKinh");
            this.cellKinh.Controls.Add(this.label5);
            this.cellKinh.Controls.Add(this.cboKinh);
            this.cellKinh.Name = "cellKinh";
            // 
            // cellHienThi
            // 
            resources.ApplyResources(this.cellHienThi, "cellHienThi");
            this.cellHienThi.Controls.Add(this.label11);
            this.cellHienThi.Controls.Add(this.cbxHienThi);
            this.cellHienThi.Name = "cellHienThi";
            // 
            // btnSort
            // 
            resources.ApplyResources(this.btnSort, "btnSort");
            this.btnSort.BackColor = System.Drawing.Color.White;
            this.btnSort.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSort.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(206)))), ((int)(((byte)(214)))));
            this.btnSort.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.btnSort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));
            this.btnSort.IconChar = FontAwesome.Sharp.IconChar.SortAmountDown;
            this.btnSort.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.btnSort.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSort.IconSize = 15;
            this.btnSort.Name = "btnSort";
            this.btnSort.UseVisualStyleBackColor = false;
            // 
            // cellSapXep
            // 
            resources.ApplyResources(this.cellSapXep, "cellSapXep");
            this.cellSapXep.Controls.Add(this.label4);
            this.cellSapXep.Controls.Add(this.cbxSapXep);
            this.cellSapXep.Name = "cellSapXep";
            // 
            // btnExport
            // 
            resources.ApplyResources(this.btnExport, "btnExport");
            this.btnExport.BackColor = System.Drawing.Color.White;
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(206)))), ((int)(((byte)(214)))));
            this.btnExport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.btnExport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));
            this.btnExport.IconChar = FontAwesome.Sharp.IconChar.FileDownload;
            this.btnExport.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.btnExport.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnExport.IconSize = 15;
            this.btnExport.Name = "btnExport";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            this.btnExport.Paint += new System.Windows.Forms.PaintEventHandler(this.DropDownButton_Paint);
            // 
            // time
            // 
            resources.ApplyResources(this.time, "time");
            this.time.BackColor = System.Drawing.Color.White;
            this.time.Name = "time";
            // 
            // panelBody
            // 
            resources.ApplyResources(this.panelBody, "panelBody");
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.dataGridView);
            this.panelBody.Controls.Add(this.panelPreview);
            this.panelBody.Name = "panelBody";
            // 
            // panelPreview
            // 
            resources.ApplyResources(this.panelPreview, "panelPreview");
            this.panelPreview.BackColor = System.Drawing.Color.White;
            this.panelPreview.Controls.Add(this.tablePreview);
            this.panelPreview.Name = "panelPreview";
            // 
            // tablePreview
            // 
            resources.ApplyResources(this.tablePreview, "tablePreview");
            this.tablePreview.BackColor = System.Drawing.Color.White;
            this.tablePreview.Controls.Add(this.picAnh, 0, 0);
            this.tablePreview.Controls.Add(this.tblHeader, 0, 1);
            this.tablePreview.Controls.Add(this.panelFace, 0, 2);
            this.tablePreview.Controls.Add(this.tblActions, 0, 3);
            this.tablePreview.Name = "tablePreview";
            // 
            // tblHeader
            // 
            resources.ApplyResources(this.tblHeader, "tblHeader");
            this.tblHeader.Controls.Add(this.panelFaceTop, 0, 0);
            this.tblHeader.Controls.Add(this.flowTitle, 1, 0);
            this.tblHeader.Name = "tblHeader";
            // 
            // panelFaceTop
            // 
            resources.ApplyResources(this.panelFaceTop, "panelFaceTop");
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
            this.panelFaceTop.Name = "panelFaceTop";
            // 
            // flowTitle
            // 
            resources.ApplyResources(this.flowTitle, "flowTitle");
            this.flowTitle.Controls.Add(this.lblTitleFace);
            this.flowTitle.Controls.Add(this.lblSubtitleFace);
            this.flowTitle.Controls.Add(this.lblBadgeFace);
            this.flowTitle.Name = "flowTitle";
            // 
            // lblTitleFace
            // 
            resources.ApplyResources(this.lblTitleFace, "lblTitleFace");
            this.lblTitleFace.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(44)))));
            this.lblTitleFace.Name = "lblTitleFace";
            // 
            // lblSubtitleFace
            // 
            resources.ApplyResources(this.lblSubtitleFace, "lblSubtitleFace");
            this.lblSubtitleFace.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.lblSubtitleFace.Name = "lblSubtitleFace";
            // 
            // lblBadgeFace
            // 
            resources.ApplyResources(this.lblBadgeFace, "lblBadgeFace");
            this.lblBadgeFace.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(236)))), ((int)(((byte)(234)))));
            this.lblBadgeFace.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(35)))), ((int)(((byte)(24)))));
            this.lblBadgeFace.Name = "lblBadgeFace";
            // 
            // panelFace
            // 
            resources.ApplyResources(this.panelFace, "panelFace");
            this.panelFace.Controls.Add(this.tblInfo, 0, 0);
            this.panelFace.Name = "panelFace";
            // 
            // tblActions
            // 
            resources.ApplyResources(this.tblActions, "tblActions");
            this.tblActions.Controls.Add(this.btnVmsVideo, 0, 0);
            this.tblActions.Controls.Add(this.btnSaveImage, 0, 1);
            this.tblActions.Controls.Add(this.btnBatZoom, 1, 1);
            this.tblActions.Controls.Add(this.btnDetail, 0, 2);
            this.tblActions.Name = "tblActions";
            // 
            // btnSaveImage
            // 
            resources.ApplyResources(this.btnSaveImage, "btnSaveImage");
            this.btnSaveImage.BackColor = System.Drawing.Color.White;
            this.btnSaveImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveImage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(206)))), ((int)(((byte)(214)))));
            this.btnSaveImage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.btnSaveImage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));
            this.btnSaveImage.IconChar = FontAwesome.Sharp.IconChar.Download;
            this.btnSaveImage.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.btnSaveImage.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSaveImage.IconSize = 16;
            this.btnSaveImage.Name = "btnSaveImage";
            this.btnSaveImage.UseVisualStyleBackColor = false;
            this.btnSaveImage.Click += new System.EventHandler(this.btnSaveImage_Click);
            this.btnSaveImage.Paint += new System.Windows.Forms.PaintEventHandler(this.DropDownButton_Paint);
            // 
            // btnDetail
            // 
            resources.ApplyResources(this.btnDetail, "btnDetail");
            this.btnDetail.BackColor = System.Drawing.Color.White;
            this.tblActions.SetColumnSpan(this.btnDetail, 2);
            this.btnDetail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDetail.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(206)))), ((int)(((byte)(214)))));
            this.btnDetail.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.btnDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));
            this.btnDetail.IconChar = FontAwesome.Sharp.IconChar.CircleInfo;
            this.btnDetail.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.btnDetail.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnDetail.IconSize = 16;
            this.btnDetail.Name = "btnDetail";
            this.btnDetail.UseVisualStyleBackColor = false;
            this.btnDetail.Click += new System.EventHandler(this.btnDetail_Click);
            // 
            // panelFooter
            // 
            resources.ApplyResources(this.panelFooter, "panelFooter");
            this.panelFooter.BackColor = System.Drawing.Color.White;
            this.panelFooter.Controls.Add(this.pager);
            this.panelFooter.Controls.Add(this.lblTotal);
            this.panelFooter.Name = "panelFooter";
            // 
            // pager
            // 
            resources.ApplyResources(this.pager, "pager");
            this.pager.BackColor = System.Drawing.Color.White;
            this.pager.Name = "pager";
            this.pager.PageSize = 100;
            this.pager.PageRequested += new System.EventHandler<int>(this.pager_PageRequested);
            // 
            // menuSaveImage
            // 
            resources.ApplyResources(this.menuSaveImage, "menuSaveImage");
            this.menuSaveImage.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnCopyAnh,
            this.btnCopyAnhGoc});
            this.menuSaveImage.Name = "menuSaveImage";
            // 
            // menuSort
            // 
            resources.ApplyResources(this.menuSort, "menuSort");
            this.menuSort.Name = "menuSort";
            // 
            // miExportPdf
            // 
            resources.ApplyResources(this.miExportPdf, "miExportPdf");
            this.miExportPdf.Name = "miExportPdf";
            this.miExportPdf.Click += new System.EventHandler(this.miExportPdf_Click);
            // 
            // miExportCsv
            // 
            resources.ApplyResources(this.miExportCsv, "miExportCsv");
            this.miExportCsv.Name = "miExportCsv";
            this.miExportCsv.Click += new System.EventHandler(this.miExportCsv_Click);
            // 
            // menuExport
            // 
            resources.ApplyResources(this.menuExport, "menuExport");
            this.menuExport.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnXuatExcell,
            this.miExportPdf,
            this.miExportCsv});
            this.menuExport.Name = "menuExport";
            // 
            // frmBCKhuonMat
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.picLoading);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelFilter);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBCKhuonMat";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBCKhuonMat_FormClosing);
            this.Load += new System.EventHandler(this.frmBaoCaoKM_Load);
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKhuonMat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKhuonMatDK)).EndInit();
            this.tblInfo.ResumeLayout(false);
            this.tblInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.panelViewAnh.ResumeLayout(false);
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.flowFilter.ResumeLayout(false);
            this.flowFilter.PerformLayout();
            this.cellCamera.ResumeLayout(false);
            this.cellCamera.PerformLayout();
            this.cellTenNhanVienTimKiem.ResumeLayout(false);
            this.cellTenNhanVienTimKiem.PerformLayout();
            this.panelTimKiem.ResumeLayout(false);
            this.cellNhom.ResumeLayout(false);
            this.cellNhom.PerformLayout();
            this.cellKhauTrang.ResumeLayout(false);
            this.cellKhauTrang.PerformLayout();
            this.cellKinh.ResumeLayout(false);
            this.cellKinh.PerformLayout();
            this.cellHienThi.ResumeLayout(false);
            this.cellHienThi.PerformLayout();
            this.cellSapXep.ResumeLayout(false);
            this.cellSapXep.PerformLayout();
            this.panelBody.ResumeLayout(false);
            this.panelPreview.ResumeLayout(false);
            this.tablePreview.ResumeLayout(false);
            this.tablePreview.PerformLayout();
            this.tblHeader.ResumeLayout(false);
            this.tblHeader.PerformLayout();
            this.panelFaceTop.ResumeLayout(false);
            this.panelFaceTop.PerformLayout();
            this.flowTitle.ResumeLayout(false);
            this.flowTitle.PerformLayout();
            this.panelFace.ResumeLayout(false);
            this.panelFace.PerformLayout();
            this.tblActions.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.menuSaveImage.ResumeLayout(false);
            this.menuExport.ResumeLayout(false);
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
        private System.Windows.Forms.FlowLayoutPanel cellCamera;
        private System.Windows.Forms.FlowLayoutPanel cellTenNhanVienTimKiem;
        private System.Windows.Forms.FlowLayoutPanel panelTimKiem;
        private System.Windows.Forms.FlowLayoutPanel cellNhom;
        private System.Windows.Forms.FlowLayoutPanel cellKhauTrang;
        private System.Windows.Forms.FlowLayoutPanel cellKinh;
        private System.Windows.Forms.FlowLayoutPanel cellHienThi;
        private System.Windows.Forms.FlowLayoutPanel cellSapXep;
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
