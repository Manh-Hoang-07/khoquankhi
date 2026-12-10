namespace STM_KhaiThac_AnNinh.Forms.Reports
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
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTimeFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.dtpTimeTo = new System.Windows.Forms.DateTimePicker();
            this.labelFrom = new System.Windows.Forms.Label();
            this.labelTo = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmiCopyAnh = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiXoaDuLieu = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiXacNhanXuLy = new System.Windows.Forms.ToolStripMenuItem();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cboKinh = new System.Windows.Forms.ComboBox();
            this.cboKhauTrang = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cboNhom = new System.Windows.Forms.ComboBox();
            this.chkGomNhom = new System.Windows.Forms.CheckBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.label23 = new System.Windows.Forms.Label();
            this.txtTenNhanVienTimKiem = new System.Windows.Forms.TextBox();
            this.btnDoiTuong = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbxHienThi = new System.Windows.Forms.ComboBox();
            this.btnXuatExcell = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxSapXep = new System.Windows.Forms.ComboBox();
            this.timkiemWorker = new System.ComponentModel.BackgroundWorker();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.picKhuonMat = new System.Windows.Forms.PictureBox();
            this.picAnh = new System.Windows.Forms.PictureBox();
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
            this.btnCopyAnh = new System.Windows.Forms.Button();
            this.btnHienChonTracking = new System.Windows.Forms.Button();
            this.btnTracking = new System.Windows.Forms.Button();
            this.btnCopyAnhGoc = new System.Windows.Forms.Button();
            this.btnBatZoom = new System.Windows.Forms.Button();
            this.panelXemAnh = new System.Windows.Forms.Panel();
            this.chromiumWebBrowser1 = new CefSharp.WinForms.ChromiumWebBrowser();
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
            this.btnExcelTatCa = new System.Windows.Forms.Button();
            this.btnVideo = new System.Windows.Forms.Button();
            this.btnTien = new System.Windows.Forms.Button();
            this.btnLui = new System.Windows.Forms.Button();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.panelHidden = new System.Windows.Forms.Panel();
            this.time = new STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker();
            this.flowFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panelPreview = new System.Windows.Forms.Panel();
            this.tablePreview = new System.Windows.Forms.TableLayoutPanel();
            this.panelFace = new System.Windows.Forms.Panel();
            this.flowImageActions = new System.Windows.Forms.FlowLayoutPanel();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.pager = new STM_KhaiThac_AnNinh.Controls.Reports.ReportPager();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKhuonMat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKhuonMatDK)).BeginInit();
            this.panelXemAnh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.panelViewAnh.SuspendLayout();
            this.panelFilter.SuspendLayout();
            this.panelHidden.SuspendLayout();
            this.flowFilter.SuspendLayout();
            this.flowActions.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelPreview.SuspendLayout();
            this.tablePreview.SuspendLayout();
            this.panelFace.SuspendLayout();
            this.flowImageActions.SuspendLayout();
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
            this.cmiXoaDuLieu,
            this.cmiXacNhanXuLy});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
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
            // cmiXacNhanXuLy
            //
            resources.ApplyResources(this.cmiXacNhanXuLy, "cmiXacNhanXuLy");
            this.cmiXacNhanXuLy.Name = "cmiXacNhanXuLy";
            this.cmiXacNhanXuLy.Click += new System.EventHandler(this.cmiXacNhanXuLy_Click);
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
            this.cbxCamera.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.cbxCamera.Size = new System.Drawing.Size(200, 25);
            this.cbxCamera.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            //
            // label23
            //
            resources.ApplyResources(this.label23, "label23");
            this.label23.Name = "label23";
            this.label23.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label23.AutoSize = true;
            this.label23.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label23.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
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
            this.txtTenNhanVienTimKiem.Margin = new System.Windows.Forms.Padding(0, 0, 2, 0);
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
            this.btnDoiTuong.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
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
            this.label2.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label2.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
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
            this.cboNhom.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.cboNhom.Size = new System.Drawing.Size(130, 25);
            this.cboNhom.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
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
            this.cboKhauTrang.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.cboKhauTrang.Size = new System.Drawing.Size(110, 25);
            this.cboKhauTrang.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            //
            // label5
            //
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label5.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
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
            this.cboKinh.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.cboKinh.Size = new System.Drawing.Size(130, 25);
            this.cboKinh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            //
            // label11
            //
            resources.ApplyResources(this.label11, "label11");
            this.label11.Name = "label11";
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label11.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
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
            this.cbxHienThi.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.cbxHienThi.Size = new System.Drawing.Size(190, 25);
            this.cbxHienThi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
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
            // chkGomNhom
            //
            resources.ApplyResources(this.chkGomNhom, "chkGomNhom");
            this.chkGomNhom.Name = "chkGomNhom";
            this.chkGomNhom.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.chkGomNhom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkGomNhom.AutoSize = true;
            this.chkGomNhom.Margin = new System.Windows.Forms.Padding(0, 4, 14, 0);
            this.chkGomNhom.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.chkGomNhom.Dock = System.Windows.Forms.DockStyle.None;
            this.chkGomNhom.UseVisualStyleBackColor = true;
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
            this.btnFind.Dock = System.Windows.Forms.DockStyle.None;
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnFind.FlatAppearance.BorderSize = 0;
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.UseVisualStyleBackColor = false;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            //
            // btnXuatExcell
            //
            resources.ApplyResources(this.btnXuatExcell, "btnXuatExcell");
            this.btnXuatExcell.Image = null;
            this.btnXuatExcell.Name = "btnXuatExcell";
            this.btnXuatExcell.Text = "Xuất Excel";
            this.btnXuatExcell.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnXuatExcell.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.btnXuatExcell.Padding = new System.Windows.Forms.Padding(0);
            this.btnXuatExcell.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnXuatExcell.Size = new System.Drawing.Size(110, 25);
            this.btnXuatExcell.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnXuatExcell.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnXuatExcell.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnXuatExcell.Dock = System.Windows.Forms.DockStyle.None;
            this.btnXuatExcell.UseVisualStyleBackColor = true;
            this.btnXuatExcell.ForeColor = System.Drawing.SystemColors.ControlText;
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
            this.btnHienChonTracking.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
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
            this.btnTracking.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnTracking.Size = new System.Drawing.Size(110, 25);
            this.btnTracking.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnTracking.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnTracking.Dock = System.Windows.Forms.DockStyle.None;
            this.btnTracking.UseVisualStyleBackColor = true;
            this.btnTracking.Click += new System.EventHandler(this.btnTracking_Click);
            //
            // btnExcelTatCa
            //
            resources.ApplyResources(this.btnExcelTatCa, "btnExcelTatCa");
            this.btnExcelTatCa.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.excell;
            this.btnExcelTatCa.Name = "btnExcelTatCa";
            this.btnExcelTatCa.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnExcelTatCa.UseVisualStyleBackColor = true;
            this.btnExcelTatCa.Click += new System.EventHandler(this.btnExcelTatCa_Click);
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
            this.dataGridView.Size = new System.Drawing.Size(792, 484);
            this.dataGridView.TabIndex = 18;
            this.dataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellClick);
            this.dataGridView.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_CellMouseUp);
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
            this.picAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAnh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picAnh.TabStop = false;
            //
            // panelXemAnh
            //
            resources.ApplyResources(this.panelXemAnh, "panelXemAnh");
            this.panelXemAnh.BorderStyle = System.Windows.Forms.BorderStyle.None;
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
            // btnLui
            //
            resources.ApplyResources(this.btnLui, "btnLui");
            this.btnLui.Name = "btnLui";
            this.btnLui.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnLui.Text = "‹ Lùi";
            this.btnLui.AutoSize = true;
            this.btnLui.MinimumSize = new System.Drawing.Size(0, 28);
            this.btnLui.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnLui.Padding = new System.Windows.Forms.Padding(0);
            this.btnLui.Size = new System.Drawing.Size(80, 28);
            this.btnLui.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLui.Image = null;
            this.btnLui.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnLui.Dock = System.Windows.Forms.DockStyle.None;
            this.btnLui.UseVisualStyleBackColor = true;
            this.btnLui.Click += new System.EventHandler(this.btnLui_Click);
            //
            // btnTien
            //
            resources.ApplyResources(this.btnTien, "btnTien");
            this.btnTien.Name = "btnTien";
            this.btnTien.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnTien.Text = "Tiến ›";
            this.btnTien.AutoSize = true;
            this.btnTien.MinimumSize = new System.Drawing.Size(0, 28);
            this.btnTien.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnTien.Padding = new System.Windows.Forms.Padding(0);
            this.btnTien.Size = new System.Drawing.Size(80, 28);
            this.btnTien.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnTien.Image = null;
            this.btnTien.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnTien.Dock = System.Windows.Forms.DockStyle.None;
            this.btnTien.UseVisualStyleBackColor = true;
            this.btnTien.Click += new System.EventHandler(this.btnTien_Click);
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
            this.btnBatZoom.Padding = new System.Windows.Forms.Padding(0);
            this.btnBatZoom.Size = new System.Drawing.Size(80, 28);
            this.btnBatZoom.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnBatZoom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnBatZoom.Image = null;
            this.btnBatZoom.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnBatZoom.Dock = System.Windows.Forms.DockStyle.None;
            this.btnBatZoom.UseVisualStyleBackColor = true;
            this.btnBatZoom.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnBatZoom.Click += new System.EventHandler(this.btnBatZoom_Click);
            //
            // btnVideo
            //
            resources.ApplyResources(this.btnVideo, "btnVideo");
            this.btnVideo.BackColor = System.Drawing.SystemColors.Control;
            this.btnVideo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnVideo.Name = "btnVideo";
            this.btnVideo.Text = "Xem video";
            this.btnVideo.AutoSize = true;
            this.btnVideo.MinimumSize = new System.Drawing.Size(0, 28);
            this.btnVideo.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnVideo.Padding = new System.Windows.Forms.Padding(0);
            this.btnVideo.Size = new System.Drawing.Size(80, 28);
            this.btnVideo.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnVideo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnVideo.Image = null;
            this.btnVideo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnVideo.Dock = System.Windows.Forms.DockStyle.None;
            this.btnVideo.UseVisualStyleBackColor = true;
            this.btnVideo.Click += new System.EventHandler(this.btnVideo_Click);
            //
            // btnCopyAnh
            //
            resources.ApplyResources(this.btnCopyAnh, "btnCopyAnh");
            this.btnCopyAnh.BackColor = System.Drawing.SystemColors.Control;
            this.btnCopyAnh.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnCopyAnh.Name = "btnCopyAnh";
            this.btnCopyAnh.Text = "Lưu ảnh";
            this.btnCopyAnh.AutoSize = true;
            this.btnCopyAnh.MinimumSize = new System.Drawing.Size(0, 28);
            this.btnCopyAnh.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnCopyAnh.Padding = new System.Windows.Forms.Padding(0);
            this.btnCopyAnh.Size = new System.Drawing.Size(80, 28);
            this.btnCopyAnh.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnCopyAnh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnCopyAnh.Image = null;
            this.btnCopyAnh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnCopyAnh.Dock = System.Windows.Forms.DockStyle.None;
            this.btnCopyAnh.UseVisualStyleBackColor = true;
            this.btnCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            //
            // btnCopyAnhGoc
            //
            resources.ApplyResources(this.btnCopyAnhGoc, "btnCopyAnhGoc");
            this.btnCopyAnhGoc.BackColor = System.Drawing.SystemColors.Control;
            this.btnCopyAnhGoc.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnCopyAnhGoc.Name = "btnCopyAnhGoc";
            this.btnCopyAnhGoc.Text = "Lưu ảnh gốc";
            this.btnCopyAnhGoc.AutoSize = true;
            this.btnCopyAnhGoc.MinimumSize = new System.Drawing.Size(0, 28);
            this.btnCopyAnhGoc.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnCopyAnhGoc.Padding = new System.Windows.Forms.Padding(0);
            this.btnCopyAnhGoc.Size = new System.Drawing.Size(80, 28);
            this.btnCopyAnhGoc.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnCopyAnhGoc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnCopyAnhGoc.Image = null;
            this.btnCopyAnhGoc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnCopyAnhGoc.Dock = System.Windows.Forms.DockStyle.None;
            this.btnCopyAnhGoc.UseVisualStyleBackColor = true;
            this.btnCopyAnhGoc.Click += new System.EventHandler(this.btnCopyAnhGoc_Click);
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
            this.flowFilter.Controls.Add(this.label7);
            this.flowFilter.Controls.Add(this.cbxCamera);
            this.flowFilter.Controls.Add(this.label23);
            this.flowFilter.Controls.Add(this.txtTenNhanVienTimKiem);
            this.flowFilter.Controls.Add(this.btnDoiTuong);
            this.flowFilter.Controls.Add(this.label2);
            this.flowFilter.Controls.Add(this.cboNhom);
            this.flowFilter.Controls.Add(this.label3);
            this.flowFilter.Controls.Add(this.cboKhauTrang);
            this.flowFilter.Controls.Add(this.label5);
            this.flowFilter.Controls.Add(this.cboKinh);
            this.flowFilter.Name = "flowFilter";
            //
            // flowActions
            //
            this.flowActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.flowActions.Location = new System.Drawing.Point(16, 146);
            this.flowActions.Size = new System.Drawing.Size(1248, 36);
            this.flowActions.TabIndex = 8;
            this.flowActions.WrapContents = false;
            this.flowActions.Controls.Add(this.label11);
            this.flowActions.Controls.Add(this.cbxHienThi);
            this.flowActions.Controls.Add(this.label4);
            this.flowActions.Controls.Add(this.cbxSapXep);
            this.flowActions.Controls.Add(this.chkGomNhom);
            this.flowActions.Controls.Add(this.btnFind);
            this.flowActions.Controls.Add(this.btnXuatExcell);
            this.flowActions.Controls.Add(this.btnHienChonTracking);
            this.flowActions.Controls.Add(this.btnTracking);
            this.flowActions.Name = "flowActions";
            //
            // panelHidden
            //
            this.panelHidden.Location = new System.Drawing.Point(0, 0);
            this.panelHidden.Size = new System.Drawing.Size(10, 10);
            this.panelHidden.Visible = false;
            this.panelHidden.Controls.Add(this.dtpDateFrom);
            this.panelHidden.Controls.Add(this.dtpTimeFrom);
            this.panelHidden.Controls.Add(this.dtpDateTo);
            this.panelHidden.Controls.Add(this.dtpTimeTo);
            this.panelHidden.Controls.Add(this.labelFrom);
            this.panelHidden.Controls.Add(this.labelTo);
            this.panelHidden.Controls.Add(this.btnExcelTatCa);
            this.panelHidden.Name = "panelHidden";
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
            this.panelPreview.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.panelPreview.Size = new System.Drawing.Size(456, 516);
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
            this.tablePreview.Controls.Add(this.panelFace, 0, 2);
            this.tablePreview.Controls.Add(this.flowImageActions, 0, 3);
            this.tablePreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablePreview.Location = new System.Drawing.Point(14, 0);
            this.tablePreview.RowCount = 4;
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 142F));
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tablePreview.Size = new System.Drawing.Size(442, 516);
            this.tablePreview.TabIndex = 20;
            this.tablePreview.Name = "tablePreview";
            //
            // panelFace
            //
            this.panelFace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFace.Location = new System.Drawing.Point(0, 330);
            this.panelFace.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.panelFace.Size = new System.Drawing.Size(442, 142);
            this.panelFace.Controls.Add(this.picKhuonMat);
            this.panelFace.Controls.Add(this.lblDetectedFace);
            this.panelFace.Controls.Add(this.picKhuonMatDK);
            this.panelFace.Controls.Add(this.lblRegisteredFace);
            this.panelFace.Controls.Add(this.lblThongTinDoiTuong);
            this.panelFace.Controls.Add(this.label14);
            this.panelFace.Controls.Add(this.txtTenNhanVien);
            this.panelFace.Controls.Add(this.label10);
            this.panelFace.Controls.Add(this.txtBietDanh);
            this.panelFace.Controls.Add(this.label12);
            this.panelFace.Controls.Add(this.txtVuViec);
            this.panelFace.Controls.Add(this.label1);
            this.panelFace.Controls.Add(this.txtDonViCanCanhBao);
            this.panelFace.Name = "panelFace";
            //
            // flowImageActions
            //
            this.flowImageActions.AutoSize = true;
            this.flowImageActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowImageActions.Location = new System.Drawing.Point(0, 472);
            this.flowImageActions.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.flowImageActions.Size = new System.Drawing.Size(442, 30);
            this.flowImageActions.Controls.Add(this.btnLui);
            this.flowImageActions.Controls.Add(this.btnTien);
            this.flowImageActions.Controls.Add(this.btnBatZoom);
            this.flowImageActions.Controls.Add(this.btnVideo);
            this.flowImageActions.Controls.Add(this.btnCopyAnh);
            this.flowImageActions.Controls.Add(this.btnCopyAnhGoc);
            this.flowImageActions.Name = "flowImageActions";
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
            this.flowImageActions.ResumeLayout(false);
            this.flowImageActions.PerformLayout();
            this.panelFace.ResumeLayout(false);
            this.panelFace.PerformLayout();
            this.tablePreview.ResumeLayout(false);
            this.tablePreview.PerformLayout();
            this.panelPreview.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            this.panelHidden.ResumeLayout(false);
            this.panelHidden.PerformLayout();
            this.flowActions.ResumeLayout(false);
            this.flowActions.PerformLayout();
            this.flowFilter.ResumeLayout(false);
            this.flowFilter.PerformLayout();
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox picKhuonMat;
        private System.Windows.Forms.PictureBox picAnh;
        private System.Windows.Forms.DateTimePicker dtpTimeTo;
        private System.Windows.Forms.DateTimePicker dtpTimeFrom;
        private System.Windows.Forms.Label labelFrom;
        private System.Windows.Forms.Label labelTo;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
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
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtTenNhanVienTimKiem;
        private System.Windows.Forms.Button btnDoiTuong;
        private System.Windows.Forms.Button btnXuatExcell;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDonViCanCanhBao;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtVuViec;
        private System.Windows.Forms.Label lblThongTinDoiTuong;
        private System.Windows.Forms.PictureBox picKhuonMatDK;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtTenNhanVien;
        private System.Windows.Forms.Label lblDetectedFace;
        private System.Windows.Forms.Label lblRegisteredFace;
        private System.Windows.Forms.Button btnCopyAnh;
        private System.Windows.Forms.CheckBox chkGomNhom;
        private System.Windows.Forms.TextBox txtBietDanh;
        private System.Windows.Forms.Button btnHienChonTracking;
        private System.Windows.Forms.Button btnTracking;
        private System.Windows.Forms.Button btnCopyAnhGoc;
        private System.Windows.Forms.Button btnBatZoom;
        private System.Windows.Forms.Panel panelXemAnh;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.ToolStripMenuItem cmiXacNhanXuLy;
        private CefSharp.WinForms.ChromiumWebBrowser chromiumWebBrowser1;
        private System.Windows.Forms.Panel panelViewAnh;
        private System.Windows.Forms.Button btnExcelTatCa;
        private System.Windows.Forms.Button btnVideo;
        private System.Windows.Forms.Button btnTien;
        private System.Windows.Forms.Button btnLui;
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
        private System.Windows.Forms.Panel panelHidden;
        private STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker time;
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.FlowLayoutPanel flowActions;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Panel panelPreview;
        private System.Windows.Forms.TableLayoutPanel tablePreview;
        private System.Windows.Forms.Panel panelFace;
        private System.Windows.Forms.FlowLayoutPanel flowImageActions;
        private System.Windows.Forms.Panel panelFooter;
        private STM_KhaiThac_AnNinh.Controls.Reports.ReportPager pager;
    }
}
