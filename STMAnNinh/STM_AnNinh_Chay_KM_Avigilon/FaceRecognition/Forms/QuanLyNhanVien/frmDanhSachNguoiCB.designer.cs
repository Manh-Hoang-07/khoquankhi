namespace STM_AnNinh.Forms.QuanLyNhanVien
{
    partial class frmDanhSachNguoiCB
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDanhSachNguoiCB));
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.SttColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HoTenColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BienSoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NamSinhColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BietDanhColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VuViecColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DonViCanCanhBaoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DienThoaiColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaSoNhanVienColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GioiTinhColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ChucVuColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PhongBanColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LichMoCuaColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DiaChiColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TrangThaiColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ADAcountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GhiChuColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FileAnhChinhColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NhomColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.cbxNhom = new System.Windows.Forms.ComboBox();
            this.txtDonViCanCanhBao = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtVuViec = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtBietDanh = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtNamSinh = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.picAnhKM = new System.Windows.Forms.PictureBox();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblNumberRecord = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnFind = new System.Windows.Forms.Button();
            this.lblDieuKienTimKiem = new System.Windows.Forms.Label();
            this.cbxCuaDuocMo = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDienThoai = new System.Windows.Forms.TextBox();
            this.txtMSNV = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.cbxTrangThai = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btnCopyAnhDangKyE = new System.Windows.Forms.Button();
            this.btnCopyAnhDangKyC = new System.Windows.Forms.Button();
            this.cbxChucVu = new System.Windows.Forms.ComboBox();
            this.label18 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.cbxPhongBan = new System.Windows.Forms.ComboBox();
            this.panelTacVu = new System.Windows.Forms.Panel();
            this.btnDoiTenNhom = new System.Windows.Forms.Button();
            this.btnDongBoElastic = new System.Windows.Forms.Button();
            this.btnImportFromExcels = new System.Windows.Forms.Button();
            this.btnExcel = new System.Windows.Forms.Button();
            this.btnDatLichMoCua = new System.Windows.Forms.Button();
            this.btnKhoaNhanVien = new System.Windows.Forms.Button();
            this.btnGioiHanMoCua = new System.Windows.Forms.Button();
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
            this.timerTaiDuLieu = new System.Windows.Forms.Timer(this.components);
            this.taiDuLieuTuSQL_Worker = new System.ComponentModel.BackgroundWorker();
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.lblChonMatThe = new System.Windows.Forms.Label();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.btnClose = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhKM)).BeginInit();
            this.panelTacVu.SuspendLayout();
            this.toolStripPaging.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnAdd
            // 
            resources.ApplyResources(this.btnAdd, "btnAdd");
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            resources.ApplyResources(this.btnDelete, "btnDelete");
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            resources.ApplyResources(this.btnEdit, "btnEdit");
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // lblTieuDe
            // 
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(108)))), ((int)(((byte)(182)))));
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.DoubleClick += new System.EventHandler(this.lblTieuDe_DoubleClick);
            // 
            // dataGridView
            // 
            resources.ApplyResources(this.dataGridView, "dataGridView");
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SttColumn,
            this.IDColumn,
            this.HoTenColumn,
            this.BienSoColumn,
            this.NamSinhColumn,
            this.BietDanhColumn,
            this.VuViecColumn,
            this.DonViCanCanhBaoColumn,
            this.DienThoaiColumn,
            this.MaSoNhanVienColumn,
            this.GioiTinhColumn,
            this.ChucVuColumn,
            this.PhongBanColumn,
            this.LichMoCuaColumn,
            this.DiaChiColumn,
            this.TrangThaiColumn,
            this.ADAcountColumn,
            this.GhiChuColumn,
            this.FileAnhChinhColumn,
            this.NhomColumn});
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellClick);
            this.dataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellDoubleClick);
            // 
            // SttColumn
            // 
            resources.ApplyResources(this.SttColumn, "SttColumn");
            this.SttColumn.Name = "SttColumn";
            this.SttColumn.ReadOnly = true;
            this.SttColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // IDColumn
            // 
            resources.ApplyResources(this.IDColumn, "IDColumn");
            this.IDColumn.Name = "IDColumn";
            this.IDColumn.ReadOnly = true;
            // 
            // HoTenColumn
            // 
            resources.ApplyResources(this.HoTenColumn, "HoTenColumn");
            this.HoTenColumn.Name = "HoTenColumn";
            this.HoTenColumn.ReadOnly = true;
            this.HoTenColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // BienSoColumn
            // 
            resources.ApplyResources(this.BienSoColumn, "BienSoColumn");
            this.BienSoColumn.Name = "BienSoColumn";
            this.BienSoColumn.ReadOnly = true;
            // 
            // NamSinhColumn
            // 
            resources.ApplyResources(this.NamSinhColumn, "NamSinhColumn");
            this.NamSinhColumn.Name = "NamSinhColumn";
            this.NamSinhColumn.ReadOnly = true;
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
            // DienThoaiColumn
            // 
            resources.ApplyResources(this.DienThoaiColumn, "DienThoaiColumn");
            this.DienThoaiColumn.Name = "DienThoaiColumn";
            this.DienThoaiColumn.ReadOnly = true;
            this.DienThoaiColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // MaSoNhanVienColumn
            // 
            resources.ApplyResources(this.MaSoNhanVienColumn, "MaSoNhanVienColumn");
            this.MaSoNhanVienColumn.Name = "MaSoNhanVienColumn";
            this.MaSoNhanVienColumn.ReadOnly = true;
            // 
            // GioiTinhColumn
            // 
            resources.ApplyResources(this.GioiTinhColumn, "GioiTinhColumn");
            this.GioiTinhColumn.Name = "GioiTinhColumn";
            this.GioiTinhColumn.ReadOnly = true;
            // 
            // ChucVuColumn
            // 
            resources.ApplyResources(this.ChucVuColumn, "ChucVuColumn");
            this.ChucVuColumn.Name = "ChucVuColumn";
            this.ChucVuColumn.ReadOnly = true;
            // 
            // PhongBanColumn
            // 
            resources.ApplyResources(this.PhongBanColumn, "PhongBanColumn");
            this.PhongBanColumn.Name = "PhongBanColumn";
            this.PhongBanColumn.ReadOnly = true;
            // 
            // LichMoCuaColumn
            // 
            resources.ApplyResources(this.LichMoCuaColumn, "LichMoCuaColumn");
            this.LichMoCuaColumn.Name = "LichMoCuaColumn";
            this.LichMoCuaColumn.ReadOnly = true;
            // 
            // DiaChiColumn
            // 
            resources.ApplyResources(this.DiaChiColumn, "DiaChiColumn");
            this.DiaChiColumn.Name = "DiaChiColumn";
            this.DiaChiColumn.ReadOnly = true;
            // 
            // TrangThaiColumn
            // 
            resources.ApplyResources(this.TrangThaiColumn, "TrangThaiColumn");
            this.TrangThaiColumn.Name = "TrangThaiColumn";
            this.TrangThaiColumn.ReadOnly = true;
            // 
            // ADAcountColumn
            // 
            resources.ApplyResources(this.ADAcountColumn, "ADAcountColumn");
            this.ADAcountColumn.Name = "ADAcountColumn";
            this.ADAcountColumn.ReadOnly = true;
            // 
            // GhiChuColumn
            // 
            resources.ApplyResources(this.GhiChuColumn, "GhiChuColumn");
            this.GhiChuColumn.Name = "GhiChuColumn";
            this.GhiChuColumn.ReadOnly = true;
            this.GhiChuColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // FileAnhChinhColumn
            // 
            resources.ApplyResources(this.FileAnhChinhColumn, "FileAnhChinhColumn");
            this.FileAnhChinhColumn.Name = "FileAnhChinhColumn";
            this.FileAnhChinhColumn.ReadOnly = true;
            // 
            // NhomColumn
            // 
            resources.ApplyResources(this.NhomColumn, "NhomColumn");
            this.NhomColumn.Name = "NhomColumn";
            this.NhomColumn.ReadOnly = true;
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.cbxNhom);
            this.panel1.Controls.Add(this.txtDonViCanCanhBao);
            this.panel1.Controls.Add(this.label16);
            this.panel1.Controls.Add(this.txtVuViec);
            this.panel1.Controls.Add(this.label15);
            this.panel1.Controls.Add(this.txtBietDanh);
            this.panel1.Controls.Add(this.label14);
            this.panel1.Controls.Add(this.txtNamSinh);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.txtGhiChu);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.picAnhKM);
            this.panel1.Controls.Add(this.txtDiaChi);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.lblNumberRecord);
            this.panel1.Controls.Add(this.txtHoTen);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.btnFind);
            this.panel1.Controls.Add(this.lblDieuKienTimKiem);
            this.panel1.Controls.Add(this.cbxCuaDuocMo);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtDienThoai);
            this.panel1.Controls.Add(this.txtMSNV);
            this.panel1.Controls.Add(this.label21);
            this.panel1.Controls.Add(this.cbxTrangThai);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.btnCopyAnhDangKyE);
            this.panel1.Controls.Add(this.btnCopyAnhDangKyC);
            this.panel1.Controls.Add(this.cbxChucVu);
            this.panel1.Controls.Add(this.label18);
            this.panel1.Controls.Add(this.label17);
            this.panel1.Controls.Add(this.cbxPhongBan);
            this.panel1.Name = "panel1";
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // cbxNhom
            // 
            resources.ApplyResources(this.cbxNhom, "cbxNhom");
            this.cbxNhom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxNhom.FormattingEnabled = true;
            this.cbxNhom.Name = "cbxNhom";
            // 
            // txtDonViCanCanhBao
            // 
            resources.ApplyResources(this.txtDonViCanCanhBao, "txtDonViCanCanhBao");
            this.txtDonViCanCanhBao.Name = "txtDonViCanCanhBao";
            // 
            // label16
            // 
            resources.ApplyResources(this.label16, "label16");
            this.label16.Name = "label16";
            // 
            // txtVuViec
            // 
            resources.ApplyResources(this.txtVuViec, "txtVuViec");
            this.txtVuViec.Name = "txtVuViec";
            // 
            // label15
            // 
            resources.ApplyResources(this.label15, "label15");
            this.label15.Name = "label15";
            // 
            // txtBietDanh
            // 
            resources.ApplyResources(this.txtBietDanh, "txtBietDanh");
            this.txtBietDanh.Name = "txtBietDanh";
            // 
            // label14
            // 
            resources.ApplyResources(this.label14, "label14");
            this.label14.Name = "label14";
            // 
            // txtNamSinh
            // 
            resources.ApplyResources(this.txtNamSinh, "txtNamSinh");
            this.txtNamSinh.Name = "txtNamSinh";
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.label12.Name = "label12";
            // 
            // txtGhiChu
            // 
            resources.ApplyResources(this.txtGhiChu, "txtGhiChu");
            this.txtGhiChu.Name = "txtGhiChu";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(108)))), ((int)(((byte)(182)))));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Name = "label4";
            this.label4.DoubleClick += new System.EventHandler(this.label4_DoubleClick);
            // 
            // picAnhKM
            // 
            resources.ApplyResources(this.picAnhKM, "picAnhKM");
            this.picAnhKM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnhKM.Name = "picAnhKM";
            this.picAnhKM.TabStop = false;
            // 
            // txtDiaChi
            // 
            resources.ApplyResources(this.txtDiaChi, "txtDiaChi");
            this.txtDiaChi.Name = "txtDiaChi";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Name = "label5";
            // 
            // lblNumberRecord
            // 
            resources.ApplyResources(this.lblNumberRecord, "lblNumberRecord");
            this.lblNumberRecord.Name = "lblNumberRecord";
            // 
            // txtHoTen
            // 
            resources.ApplyResources(this.txtHoTen, "txtHoTen");
            this.txtHoTen.Name = "txtHoTen";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // btnFind
            // 
            resources.ApplyResources(this.btnFind, "btnFind");
            this.btnFind.Image = global::STM_AnNinh.Properties.Resources.Search;
            this.btnFind.Name = "btnFind";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // lblDieuKienTimKiem
            // 
            resources.ApplyResources(this.lblDieuKienTimKiem, "lblDieuKienTimKiem");
            this.lblDieuKienTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(108)))), ((int)(((byte)(182)))));
            this.lblDieuKienTimKiem.ForeColor = System.Drawing.Color.White;
            this.lblDieuKienTimKiem.Name = "lblDieuKienTimKiem";
            // 
            // cbxCuaDuocMo
            // 
            resources.ApplyResources(this.cbxCuaDuocMo, "cbxCuaDuocMo");
            this.cbxCuaDuocMo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCuaDuocMo.FormattingEnabled = true;
            this.cbxCuaDuocMo.Items.AddRange(new object[] {
            resources.GetString("cbxCuaDuocMo.Items"),
            resources.GetString("cbxCuaDuocMo.Items1")});
            this.cbxCuaDuocMo.Name = "cbxCuaDuocMo";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // txtDienThoai
            // 
            resources.ApplyResources(this.txtDienThoai, "txtDienThoai");
            this.txtDienThoai.Name = "txtDienThoai";
            // 
            // txtMSNV
            // 
            resources.ApplyResources(this.txtMSNV, "txtMSNV");
            this.txtMSNV.Name = "txtMSNV";
            // 
            // label21
            // 
            resources.ApplyResources(this.label21, "label21");
            this.label21.Name = "label21";
            // 
            // cbxTrangThai
            // 
            resources.ApplyResources(this.cbxTrangThai, "cbxTrangThai");
            this.cbxTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxTrangThai.FormattingEnabled = true;
            this.cbxTrangThai.Items.AddRange(new object[] {
            resources.GetString("cbxTrangThai.Items"),
            resources.GetString("cbxTrangThai.Items1"),
            resources.GetString("cbxTrangThai.Items2")});
            this.cbxTrangThai.Name = "cbxTrangThai";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // btnCopyAnhDangKyE
            // 
            resources.ApplyResources(this.btnCopyAnhDangKyE, "btnCopyAnhDangKyE");
            this.btnCopyAnhDangKyE.Name = "btnCopyAnhDangKyE";
            this.btnCopyAnhDangKyE.UseVisualStyleBackColor = true;
            this.btnCopyAnhDangKyE.Click += new System.EventHandler(this.btnCopyAnhDangKyE_Click);
            // 
            // btnCopyAnhDangKyC
            // 
            resources.ApplyResources(this.btnCopyAnhDangKyC, "btnCopyAnhDangKyC");
            this.btnCopyAnhDangKyC.Name = "btnCopyAnhDangKyC";
            this.btnCopyAnhDangKyC.UseVisualStyleBackColor = true;
            this.btnCopyAnhDangKyC.Click += new System.EventHandler(this.btnCopyAnhDangKy_Click);
            // 
            // cbxChucVu
            // 
            resources.ApplyResources(this.cbxChucVu, "cbxChucVu");
            this.cbxChucVu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxChucVu.FormattingEnabled = true;
            this.cbxChucVu.Name = "cbxChucVu";
            this.cbxChucVu.SelectedIndexChanged += new System.EventHandler(this.cbxChucVu_SelectedIndexChanged);
            // 
            // label18
            // 
            resources.ApplyResources(this.label18, "label18");
            this.label18.Name = "label18";
            // 
            // label17
            // 
            resources.ApplyResources(this.label17, "label17");
            this.label17.Name = "label17";
            // 
            // cbxPhongBan
            // 
            resources.ApplyResources(this.cbxPhongBan, "cbxPhongBan");
            this.cbxPhongBan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxPhongBan.FormattingEnabled = true;
            this.cbxPhongBan.Name = "cbxPhongBan";
            this.cbxPhongBan.SelectedIndexChanged += new System.EventHandler(this.cbxPhongBan_SelectedIndexChanged);
            // 
            // panelTacVu
            // 
            resources.ApplyResources(this.panelTacVu, "panelTacVu");
            this.panelTacVu.Controls.Add(this.btnDoiTenNhom);
            this.panelTacVu.Controls.Add(this.btnDongBoElastic);
            this.panelTacVu.Controls.Add(this.btnAdd);
            this.panelTacVu.Controls.Add(this.btnImportFromExcels);
            this.panelTacVu.Controls.Add(this.btnExcel);
            this.panelTacVu.Controls.Add(this.btnEdit);
            this.panelTacVu.Controls.Add(this.btnDelete);
            this.panelTacVu.Name = "panelTacVu";
            // 
            // btnDoiTenNhom
            // 
            resources.ApplyResources(this.btnDoiTenNhom, "btnDoiTenNhom");
            this.btnDoiTenNhom.Name = "btnDoiTenNhom";
            this.btnDoiTenNhom.UseVisualStyleBackColor = true;
            this.btnDoiTenNhom.Click += new System.EventHandler(this.btnDoiTenNhom_Click);
            // 
            // btnDongBoElastic
            // 
            resources.ApplyResources(this.btnDongBoElastic, "btnDongBoElastic");
            this.btnDongBoElastic.Name = "btnDongBoElastic";
            this.btnDongBoElastic.UseVisualStyleBackColor = true;
            this.btnDongBoElastic.Click += new System.EventHandler(this.btnDongBoElastic_Click);
            // 
            // btnImportFromExcels
            // 
            resources.ApplyResources(this.btnImportFromExcels, "btnImportFromExcels");
            this.btnImportFromExcels.Name = "btnImportFromExcels";
            this.btnImportFromExcels.UseVisualStyleBackColor = true;
            this.btnImportFromExcels.Click += new System.EventHandler(this.btnImportFromExcels_Click);
            // 
            // btnExcel
            // 
            resources.ApplyResources(this.btnExcel, "btnExcel");
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // btnDatLichMoCua
            // 
            resources.ApplyResources(this.btnDatLichMoCua, "btnDatLichMoCua");
            this.btnDatLichMoCua.Name = "btnDatLichMoCua";
            this.btnDatLichMoCua.UseVisualStyleBackColor = true;
            this.btnDatLichMoCua.Click += new System.EventHandler(this.btnChonLichMoCua_Click);
            // 
            // btnKhoaNhanVien
            // 
            resources.ApplyResources(this.btnKhoaNhanVien, "btnKhoaNhanVien");
            this.btnKhoaNhanVien.Name = "btnKhoaNhanVien";
            this.btnKhoaNhanVien.UseVisualStyleBackColor = true;
            this.btnKhoaNhanVien.Click += new System.EventHandler(this.btnKhoaNhanVien_Click);
            // 
            // btnGioiHanMoCua
            // 
            resources.ApplyResources(this.btnGioiHanMoCua, "btnGioiHanMoCua");
            this.btnGioiHanMoCua.Name = "btnGioiHanMoCua";
            this.btnGioiHanMoCua.UseVisualStyleBackColor = true;
            this.btnGioiHanMoCua.Click += new System.EventHandler(this.btnGioiHanMoCua_Click);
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
            this.btnFirst.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // btnBackward
            // 
            resources.ApplyResources(this.btnBackward, "btnBackward");
            this.btnBackward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnBackward.Name = "btnBackward";
            this.btnBackward.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton1
            // 
            resources.ApplyResources(this.toolStripButton1, "toolStripButton1");
            this.toolStripButton1.BackColor = System.Drawing.Color.White;
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton2
            // 
            resources.ApplyResources(this.toolStripButton2, "toolStripButton2");
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton3
            // 
            resources.ApplyResources(this.toolStripButton3, "toolStripButton3");
            this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton4
            // 
            resources.ApplyResources(this.toolStripButton4, "toolStripButton4");
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton5
            // 
            resources.ApplyResources(this.toolStripButton5, "toolStripButton5");
            this.toolStripButton5.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton5.Name = "toolStripButton5";
            this.toolStripButton5.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // btnForward
            // 
            resources.ApplyResources(this.btnForward, "btnForward");
            this.btnForward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnForward.Name = "btnForward";
            this.btnForward.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // btnLast
            // 
            resources.ApplyResources(this.btnLast, "btnLast");
            this.btnLast.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnLast.Name = "btnLast";
            this.btnLast.Tag = "";
            this.btnLast.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // timerTaiDuLieu
            // 
            this.timerTaiDuLieu.Interval = 1000;
            this.timerTaiDuLieu.Tick += new System.EventHandler(this.timerTaiDuLieu_Tick);
            // 
            // taiDuLieuTuSQL_Worker
            // 
            this.taiDuLieuTuSQL_Worker.WorkerSupportsCancellation = true;
            this.taiDuLieuTuSQL_Worker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.taiDuLieuTuSQL_Worker_DoWork);
            this.taiDuLieuTuSQL_Worker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.taiDuLieuTuSQL_Worker_RunWorkerCompleted);
            // 
            // picLoading
            // 
            resources.ApplyResources(this.picLoading, "picLoading");
            this.picLoading.Image = global::STM_AnNinh.Properties.Resources.loading;
            this.picLoading.Name = "picLoading";
            this.picLoading.TabStop = false;
            // 
            // lblChonMatThe
            // 
            resources.ApplyResources(this.lblChonMatThe, "lblChonMatThe");
            this.lblChonMatThe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(108)))), ((int)(((byte)(182)))));
            this.lblChonMatThe.ForeColor = System.Drawing.Color.Yellow;
            this.lblChonMatThe.Name = "lblChonMatThe";
            // 
            // folderBrowserDialog1
            // 
            resources.ApplyResources(this.folderBrowserDialog1, "folderBrowserDialog1");
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.picLoading);
            this.panel2.Controls.Add(this.btnGioiHanMoCua);
            this.panel2.Controls.Add(this.btnKhoaNhanVien);
            this.panel2.Controls.Add(this.btnDatLichMoCua);
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Controls.Add(this.dataGridView);
            this.panel2.Controls.Add(this.toolStripPaging);
            this.panel2.Controls.Add(this.btnClose);
            this.panel2.Controls.Add(this.panelTacVu);
            this.panel2.Name = "panel2";
            // 
            // frmDanhSachNguoiCB
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.lblChonMatThe);
            this.Controls.Add(this.lblTieuDe);
            this.MinimizeBox = false;
            this.Name = "frmDanhSachNguoiCB";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmRegisterMonthlyTickets_FormClosing);
            this.Load += new System.EventHandler(this.frmRegisterMonthlyTickets_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhKM)).EndInit();
            this.panelTacVu.ResumeLayout(false);
            this.toolStripPaging.ResumeLayout(false);
            this.toolStripPaging.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.Button btnImportFromExcels;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblNumberRecord;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtDienThoai;
        private System.Windows.Forms.TextBox txtMSNV;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.ComboBox cbxTrangThai;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cbxChucVu;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.ComboBox cbxPhongBan;
        private System.Windows.Forms.Label lblDieuKienTimKiem;
        private System.Windows.Forms.Panel panelTacVu;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label label5;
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
        private System.Windows.Forms.Timer timerTaiDuLieu;
        private System.ComponentModel.BackgroundWorker taiDuLieuTuSQL_Worker;
        private System.Windows.Forms.PictureBox picLoading;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.PictureBox picAnhKM;
        private System.Windows.Forms.Label lblChonMatThe;
        private System.Windows.Forms.ComboBox cbxCuaDuocMo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnKhoaNhanVien;
        private System.Windows.Forms.Button btnGioiHanMoCua;
        private System.Windows.Forms.Button btnDatLichMoCua;
        private System.Windows.Forms.Button btnCopyAnhDangKyC;
        private System.Windows.Forms.Button btnCopyAnhDangKyE;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.Button btnDongBoElastic;
        private System.Windows.Forms.TextBox txtDonViCanCanhBao;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtVuViec;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtBietDanh;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtNamSinh;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnDoiTenNhom;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbxNhom;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridViewTextBoxColumn SttColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTenColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn BienSoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn NamSinhColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn BietDanhColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VuViecColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DonViCanCanhBaoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DienThoaiColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaSoNhanVienColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn GioiTinhColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ChucVuColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhongBanColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn LichMoCuaColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DiaChiColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TrangThaiColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ADAcountColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn GhiChuColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn FileAnhChinhColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn NhomColumn;
    }
}