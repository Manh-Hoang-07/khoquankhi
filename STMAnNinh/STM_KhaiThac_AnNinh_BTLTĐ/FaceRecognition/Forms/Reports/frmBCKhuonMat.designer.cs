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
            this.lblDieuKienTimKiem = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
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
            this.panel3 = new System.Windows.Forms.Panel();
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
            this.contextMenuStrip1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKhuonMat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picKhuonMatDK)).BeginInit();
            this.toolStripPaging.SuspendLayout();
            this.panelXemAnh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.panelViewAnh.SuspendLayout();
            this.SuspendLayout();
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
            // lblDieuKienTimKiem
            // 
            resources.ApplyResources(this.lblDieuKienTimKiem, "lblDieuKienTimKiem");
            this.lblDieuKienTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblDieuKienTimKiem.ForeColor = System.Drawing.Color.White;
            this.lblDieuKienTimKiem.Name = "lblDieuKienTimKiem";
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.cboKinh);
            this.panel2.Controls.Add(this.cboKhauTrang);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.cboNhom);
            this.panel2.Controls.Add(this.chkGomNhom);
            this.panel2.Controls.Add(this.btnFind);
            this.panel2.Controls.Add(this.label23);
            this.panel2.Controls.Add(this.txtTenNhanVienTimKiem);
            this.panel2.Controls.Add(this.btnDoiTuong);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.cbxCamera);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.cbxHienThi);
            this.panel2.Controls.Add(this.btnXuatExcell);
            this.panel2.Controls.Add(this.lblDieuKienTimKiem);
            this.panel2.Controls.Add(this.dtpTimeFrom);
            this.panel2.Controls.Add(this.dtpDateFrom);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.cbxSapXep);
            this.panel2.Controls.Add(this.labelTo);
            this.panel2.Controls.Add(this.dtpDateTo);
            this.panel2.Controls.Add(this.labelFrom);
            this.panel2.Controls.Add(this.dtpTimeTo);
            this.panel2.Name = "panel2";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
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
            // btnFind
            // 
            resources.ApplyResources(this.btnFind, "btnFind");
            this.btnFind.Name = "btnFind";
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnFind.FlatAppearance.BorderSize = 0;
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.UseVisualStyleBackColor = false;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // label23
            // 
            resources.ApplyResources(this.label23, "label23");
            this.label23.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label23.Name = "label23";
            // 
            // txtTenNhanVienTimKiem
            // 
            resources.ApplyResources(this.txtTenNhanVienTimKiem, "txtTenNhanVienTimKiem");
            this.txtTenNhanVienTimKiem.BackColor = System.Drawing.Color.White;
            this.txtTenNhanVienTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenNhanVienTimKiem.Name = "txtTenNhanVienTimKiem";
            this.txtTenNhanVienTimKiem.ReadOnly = true;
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
            this.btnXuatExcell.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.excell;
            this.btnXuatExcell.Name = "btnXuatExcell";
            this.btnXuatExcell.UseVisualStyleBackColor = true;
            this.btnXuatExcell.Click += new System.EventHandler(this.btnXuatExcell_Click);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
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
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblTieuDe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTieuDe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // picLoading
            // 
            resources.ApplyResources(this.picLoading, "picLoading");
            this.picLoading.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoading.Name = "picLoading";
            this.picLoading.TabStop = false;
            // 
            // picKhuonMat
            // 
            resources.ApplyResources(this.picKhuonMat, "picKhuonMat");
            this.picKhuonMat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picKhuonMat.Name = "picKhuonMat";
            this.picKhuonMat.TabStop = false;
            // 
            // picAnh
            // 
            resources.ApplyResources(this.picAnh, "picAnh");
            this.picAnh.BackColor = System.Drawing.Color.Transparent;
            this.picAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnh.Name = "picAnh";
            this.picAnh.TabStop = false;
            // 
            // panel3
            // 
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.txtBietDanh);
            this.panel3.Controls.Add(this.picKhuonMatDK);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.txtDonViCanCanhBao);
            this.panel3.Controls.Add(this.label10);
            this.panel3.Controls.Add(this.label12);
            this.panel3.Controls.Add(this.txtVuViec);
            this.panel3.Controls.Add(this.lblThongTinDoiTuong);
            this.panel3.Controls.Add(this.txtTenNhanVien);
            this.panel3.Controls.Add(this.picKhuonMat);
            this.panel3.Controls.Add(this.label14);
            this.panel3.Name = "panel3";
            // 
            // txtBietDanh
            // 
            resources.ApplyResources(this.txtBietDanh, "txtBietDanh");
            this.txtBietDanh.BackColor = System.Drawing.Color.White;
            this.txtBietDanh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBietDanh.Name = "txtBietDanh";
            this.txtBietDanh.ReadOnly = true;
            // 
            // picKhuonMatDK
            // 
            resources.ApplyResources(this.picKhuonMatDK, "picKhuonMatDK");
            this.picKhuonMatDK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picKhuonMatDK.Name = "picKhuonMatDK";
            this.picKhuonMatDK.TabStop = false;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // txtDonViCanCanhBao
            // 
            resources.ApplyResources(this.txtDonViCanCanhBao, "txtDonViCanCanhBao");
            this.txtDonViCanCanhBao.BackColor = System.Drawing.Color.White;
            this.txtDonViCanCanhBao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDonViCanCanhBao.Name = "txtDonViCanCanhBao";
            this.txtDonViCanCanhBao.ReadOnly = true;
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.label12.Name = "label12";
            // 
            // txtVuViec
            // 
            resources.ApplyResources(this.txtVuViec, "txtVuViec");
            this.txtVuViec.BackColor = System.Drawing.Color.White;
            this.txtVuViec.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVuViec.Name = "txtVuViec";
            this.txtVuViec.ReadOnly = true;
            // 
            // lblThongTinDoiTuong
            // 
            resources.ApplyResources(this.lblThongTinDoiTuong, "lblThongTinDoiTuong");
            this.lblThongTinDoiTuong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblThongTinDoiTuong.ForeColor = System.Drawing.Color.White;
            this.lblThongTinDoiTuong.Name = "lblThongTinDoiTuong";
            // 
            // txtTenNhanVien
            // 
            resources.ApplyResources(this.txtTenNhanVien, "txtTenNhanVien");
            this.txtTenNhanVien.BackColor = System.Drawing.Color.White;
            this.txtTenNhanVien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenNhanVien.Name = "txtTenNhanVien";
            this.txtTenNhanVien.ReadOnly = true;
            // 
            // label14
            // 
            resources.ApplyResources(this.label14, "label14");
            this.label14.Name = "label14";
            // 
            // toolStripPaging
            // 
            resources.ApplyResources(this.toolStripPaging, "toolStripPaging");
            this.toolStripPaging.BackColor = System.Drawing.Color.White;
            this.toolStripPaging.CanOverflow = false;
            this.toolStripPaging.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStripPaging.ImageScalingSize = new System.Drawing.Size(24, 24);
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
            this.toolStripPaging.Name = "toolStripPaging";
            this.toolStripPaging.ShowItemToolTips = false;
            // 
            // btnFirst
            // 
            resources.ApplyResources(this.btnFirst, "btnFirst");
            this.btnFirst.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // btnBackward
            // 
            resources.ApplyResources(this.btnBackward, "btnBackward");
            this.btnBackward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnBackward.Name = "btnBackward";
            this.btnBackward.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton1
            // 
            resources.ApplyResources(this.toolStripButton1, "toolStripButton1");
            this.toolStripButton1.BackColor = System.Drawing.Color.White;
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton2
            // 
            resources.ApplyResources(this.toolStripButton2, "toolStripButton2");
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton3
            // 
            resources.ApplyResources(this.toolStripButton3, "toolStripButton3");
            this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton4
            // 
            resources.ApplyResources(this.toolStripButton4, "toolStripButton4");
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton5
            // 
            resources.ApplyResources(this.toolStripButton5, "toolStripButton5");
            this.toolStripButton5.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton5.Name = "toolStripButton5";
            this.toolStripButton5.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // btnForward
            // 
            resources.ApplyResources(this.btnForward, "btnForward");
            this.btnForward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnForward.Name = "btnForward";
            this.btnForward.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // btnLast
            // 
            resources.ApplyResources(this.btnLast, "btnLast");
            this.btnLast.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnLast.Name = "btnLast";
            this.btnLast.Tag = "";
            this.btnLast.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // btnCopyAnh
            // 
            resources.ApplyResources(this.btnCopyAnh, "btnCopyAnh");
            this.btnCopyAnh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnCopyAnh.ForeColor = System.Drawing.Color.White;
            this.btnCopyAnh.Name = "btnCopyAnh";
            this.btnCopyAnh.UseVisualStyleBackColor = false;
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
            this.btnCopyAnhGoc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnCopyAnhGoc.ForeColor = System.Drawing.Color.White;
            this.btnCopyAnhGoc.Name = "btnCopyAnhGoc";
            this.btnCopyAnhGoc.UseVisualStyleBackColor = false;
            this.btnCopyAnhGoc.Click += new System.EventHandler(this.btnCopyAnhGoc_Click);
            // 
            // btnBatZoom
            // 
            resources.ApplyResources(this.btnBatZoom, "btnBatZoom");
            this.btnBatZoom.BackColor = System.Drawing.Color.Transparent;
            this.btnBatZoom.Name = "btnBatZoom";
            this.btnBatZoom.UseVisualStyleBackColor = false;
            this.btnBatZoom.Click += new System.EventHandler(this.btnBatZoom_Click);
            // 
            // panelXemAnh
            // 
            resources.ApplyResources(this.panelXemAnh, "panelXemAnh");
            this.panelXemAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelXemAnh.Controls.Add(this.chromiumWebBrowser1);
            this.panelXemAnh.Name = "panelXemAnh";
            // 
            // chromiumWebBrowser1
            // 
            resources.ApplyResources(this.chromiumWebBrowser1, "chromiumWebBrowser1");
            this.chromiumWebBrowser1.ActivateBrowserOnCreation = false;
            this.chromiumWebBrowser1.Name = "chromiumWebBrowser1";
            // 
            // dataGridView
            // 
            resources.ApplyResources(this.dataGridView, "dataGridView");
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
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
            this.dataGridView.MultiSelect = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellClick);
            this.dataGridView.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_CellMouseUp);
            this.dataGridView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView_KeyDown);
            this.dataGridView.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dataGridView_KeyUp);
            // 
            // IDColumn
            // 
            resources.ApplyResources(this.IDColumn, "IDColumn");
            this.IDColumn.Name = "IDColumn";
            this.IDColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ChonColumn
            // 
            resources.ApplyResources(this.ChonColumn, "ChonColumn");
            this.ChonColumn.Name = "ChonColumn";
            this.ChonColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ChonColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // DateColumn
            // 
            resources.ApplyResources(this.DateColumn, "DateColumn");
            this.DateColumn.Name = "DateColumn";
            this.DateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // TimeColumn
            // 
            resources.ApplyResources(this.TimeColumn, "TimeColumn");
            this.TimeColumn.Name = "TimeColumn";
            this.TimeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // TenCameraColumn
            // 
            resources.ApplyResources(this.TenCameraColumn, "TenCameraColumn");
            this.TenCameraColumn.Name = "TenCameraColumn";
            // 
            // TenNhanVienColumn
            // 
            resources.ApplyResources(this.TenNhanVienColumn, "TenNhanVienColumn");
            this.TenNhanVienColumn.Name = "TenNhanVienColumn";
            // 
            // MaKhongMoCuaColumn
            // 
            resources.ApplyResources(this.MaKhongMoCuaColumn, "MaKhongMoCuaColumn");
            this.MaKhongMoCuaColumn.Name = "MaKhongMoCuaColumn";
            // 
            // IDEventColumn
            // 
            resources.ApplyResources(this.IDEventColumn, "IDEventColumn");
            this.IDEventColumn.Name = "IDEventColumn";
            // 
            // BangEventColumn
            // 
            resources.ApplyResources(this.BangEventColumn, "BangEventColumn");
            this.BangEventColumn.Name = "BangEventColumn";
            // 
            // BietDanhColumn
            // 
            resources.ApplyResources(this.BietDanhColumn, "BietDanhColumn");
            this.BietDanhColumn.Name = "BietDanhColumn";
            // 
            // VuViecColumn
            // 
            resources.ApplyResources(this.VuViecColumn, "VuViecColumn");
            this.VuViecColumn.Name = "VuViecColumn";
            // 
            // DonViCanCanhBaoColumn
            // 
            resources.ApplyResources(this.DonViCanCanhBaoColumn, "DonViCanCanhBaoColumn");
            this.DonViCanCanhBaoColumn.Name = "DonViCanCanhBaoColumn";
            // 
            // TrangThaiColumn
            // 
            resources.ApplyResources(this.TrangThaiColumn, "TrangThaiColumn");
            this.TrangThaiColumn.Name = "TrangThaiColumn";
            // 
            // GhiChuXuLyColumn
            // 
            resources.ApplyResources(this.GhiChuXuLyColumn, "GhiChuXuLyColumn");
            this.GhiChuXuLyColumn.Name = "GhiChuXuLyColumn";
            // 
            // NguoiXuLyColumn
            // 
            resources.ApplyResources(this.NguoiXuLyColumn, "NguoiXuLyColumn");
            this.NguoiXuLyColumn.Name = "NguoiXuLyColumn";
            // 
            // Column1
            // 
            resources.ApplyResources(this.Column1, "Column1");
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            resources.ApplyResources(this.Column2, "Column2");
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            resources.ApplyResources(this.Column3, "Column3");
            this.Column3.Name = "Column3";
            // 
            // panelViewAnh
            // 
            resources.ApplyResources(this.panelViewAnh, "panelViewAnh");
            this.panelViewAnh.Controls.Add(this.btnBatZoom);
            this.panelViewAnh.Controls.Add(this.panelXemAnh);
            this.panelViewAnh.Controls.Add(this.picAnh);
            this.panelViewAnh.Name = "panelViewAnh";
            // 
            // btnExcelTatCa
            // 
            resources.ApplyResources(this.btnExcelTatCa, "btnExcelTatCa");
            this.btnExcelTatCa.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.excell;
            this.btnExcelTatCa.Name = "btnExcelTatCa";
            this.btnExcelTatCa.UseVisualStyleBackColor = true;
            this.btnExcelTatCa.Click += new System.EventHandler(this.btnExcelTatCa_Click);
            // 
            // btnVideo
            // 
            resources.ApplyResources(this.btnVideo, "btnVideo");
            this.btnVideo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnVideo.ForeColor = System.Drawing.Color.White;
            this.btnVideo.Name = "btnVideo";
            this.btnVideo.UseVisualStyleBackColor = false;
            this.btnVideo.Click += new System.EventHandler(this.btnVideo_Click);
            // 
            // btnTien
            // 
            resources.ApplyResources(this.btnTien, "btnTien");
            this.btnTien.Name = "btnTien";
            this.btnTien.UseVisualStyleBackColor = true;
            this.btnTien.Click += new System.EventHandler(this.btnTien_Click);
            // 
            // btnLui
            // 
            resources.ApplyResources(this.btnLui, "btnLui");
            this.btnLui.Name = "btnLui";
            this.btnLui.UseVisualStyleBackColor = true;
            this.btnLui.Click += new System.EventHandler(this.btnLui_Click);
            // 
            // frmBCKhuonMat
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnTien);
            this.Controls.Add(this.btnLui);
            this.Controls.Add(this.btnVideo);
            this.Controls.Add(this.btnExcelTatCa);
            this.Controls.Add(this.panelViewAnh);
            this.Controls.Add(this.btnCopyAnhGoc);
            this.Controls.Add(this.btnHienChonTracking);
            this.Controls.Add(this.btnTracking);
            this.Controls.Add(this.btnCopyAnh);
            this.Controls.Add(this.toolStripPaging);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.picLoading);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.dataGridView);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBCKhuonMat";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBCKhuonMat_FormClosing);
            this.Load += new System.EventHandler(this.frmBaoCaoKM_Load);
            this.contextMenuStrip1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKhuonMat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picKhuonMatDK)).EndInit();
            this.toolStripPaging.ResumeLayout(false);
            this.toolStripPaging.PerformLayout();
            this.panelXemAnh.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.panelViewAnh.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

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
        private System.Windows.Forms.Label lblDieuKienTimKiem;
        private System.Windows.Forms.Panel panel2;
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
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDonViCanCanhBao;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtVuViec;
        private System.Windows.Forms.Label lblThongTinDoiTuong;
        private System.Windows.Forms.PictureBox picKhuonMatDK;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtTenNhanVien;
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
    }
}