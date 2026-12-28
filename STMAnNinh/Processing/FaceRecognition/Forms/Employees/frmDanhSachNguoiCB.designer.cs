namespace STM_AnNinh.Forms.Employees
{
    partial class frmDanhSachNguoiCB
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.cbxNhom = new System.Windows.Forms.ComboBox();
            this.cbxNhom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.txtNamSinh = new System.Windows.Forms.TextBox();
            this.txtBietDanh = new System.Windows.Forms.TextBox();
            this.txtVuViec = new System.Windows.Forms.TextBox();
            this.txtDonViCanCanhBao = new System.Windows.Forms.TextBox();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.txtMSNV = new System.Windows.Forms.TextBox();
            this.txtDienThoai = new System.Windows.Forms.TextBox();
            this.cbxPhongBan = new System.Windows.Forms.ComboBox();
            this.cbxPhongBan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxChucVu = new System.Windows.Forms.ComboBox();
            this.cbxChucVu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.btnFind = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.picAnhKM = new System.Windows.Forms.PictureBox();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelToolbar = new System.Windows.Forms.Panel();
            this.lblChonMatThe = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btnCopyAnhDangKyE = new System.Windows.Forms.Button();
            this.btnCopyAnhDangKyC = new System.Windows.Forms.Button();
            this.btnDongBoElastic = new System.Windows.Forms.Button();
            this.panelTacVu = new System.Windows.Forms.Panel();
            this.btnImportFromExcels = new System.Windows.Forms.Button();
            this.btnExcel = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnDoiTenNhom = new System.Windows.Forms.Button();
            this.btnKhoaNhanVien = new System.Windows.Forms.Button();
            this.btnGioiHanMoCua = new System.Windows.Forms.Button();
            this.btnDatLichMoCua = new System.Windows.Forms.Button();
            this.panelBody = new System.Windows.Forms.Panel();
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
            this.colAnh = new System.Windows.Forms.DataGridViewImageColumn();
            this.NhomColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEdit = new System.Windows.Forms.DataGridViewImageColumn();
            this.colDelete = new System.Windows.Forms.DataGridViewImageColumn();
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.lblNumberRecord = new System.Windows.Forms.Label();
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
            this.btnClose = new System.Windows.Forms.Button();
            this.timerTaiDuLieu = new System.Windows.Forms.Timer(this.components);
            this.taiDuLieuTuSQL_Worker = new System.ComponentModel.BackgroundWorker();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.panelMain.SuspendLayout();
            this.panelToolbar.SuspendLayout();
            this.panelTacVu.SuspendLayout();
            this.panelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhKM)).BeginInit();
            this.panelFooter.SuspendLayout();
            this.toolStripPaging.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(236, 242, 250);
            this.panelLeft.Controls.Add(this.lblTieuDe);
            this.panelLeft.Controls.Add(this.txtBietDanh);
            this.panelLeft.Controls.Add(this.txtVuViec);
            this.panelLeft.Controls.Add(this.txtDonViCanCanhBao);
            this.panelLeft.Controls.Add(this.txtDiaChi);
            this.panelLeft.Controls.Add(this.txtGhiChu);
            this.panelLeft.Controls.Add(this.label4);
            this.panelLeft.Controls.Add(this.picAnhKM);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(312, 720);
            this.panelLeft.TabIndex = 1;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblTieuDe.Location = new System.Drawing.Point(16, 12);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(280, 24);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Bộ lọc tìm kiếm";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.DoubleClick += new System.EventHandler(this.lblTieuDe_DoubleClick);
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(16, 12);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.AutoSize = false;
            this.txtHoTen.Size = new System.Drawing.Size(230, 25);
            STM_AnNinh.Controls.Common.AppTheme.SetPlaceholder(this.txtHoTen, "Họ tên");
            this.txtHoTen.TabIndex = 1;
            // 
            // cbxNhom
            // 
            this.cbxNhom.Location = new System.Drawing.Point(258, 12);
            this.cbxNhom.Name = "cbxNhom";
            this.cbxNhom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxNhom.Size = new System.Drawing.Size(230, 25);
            this.cbxNhom.TabIndex = 2;
            // 
            // txtNamSinh
            // 
            this.txtNamSinh.Location = new System.Drawing.Point(500, 12);
            this.txtNamSinh.Name = "txtNamSinh";
            this.txtNamSinh.AutoSize = false;
            this.txtNamSinh.Size = new System.Drawing.Size(140, 25);
            STM_AnNinh.Controls.Common.AppTheme.SetPlaceholder(this.txtNamSinh, "Năm sinh");
            this.txtNamSinh.TabIndex = 3;
            // 
            // txtBietDanh
            // 
            this.txtBietDanh.Location = new System.Drawing.Point(16, 164);
            this.txtBietDanh.Name = "txtBietDanh";
            this.txtBietDanh.AutoSize = false;
            this.txtBietDanh.Size = new System.Drawing.Size(280, 25);
            STM_AnNinh.Controls.Common.AppTheme.SetPlaceholder(this.txtBietDanh, "Biệt danh");
            this.txtBietDanh.TabIndex = 4;
            // 
            // txtVuViec
            // 
            this.txtVuViec.Location = new System.Drawing.Point(16, 204);
            this.txtVuViec.Name = "txtVuViec";
            this.txtVuViec.AutoSize = false;
            this.txtVuViec.Size = new System.Drawing.Size(280, 25);
            STM_AnNinh.Controls.Common.AppTheme.SetPlaceholder(this.txtVuViec, "Vụ việc");
            this.txtVuViec.TabIndex = 5;
            // 
            // txtDonViCanCanhBao
            // 
            this.txtDonViCanCanhBao.Location = new System.Drawing.Point(16, 244);
            this.txtDonViCanCanhBao.Name = "txtDonViCanCanhBao";
            this.txtDonViCanCanhBao.AutoSize = false;
            this.txtDonViCanCanhBao.Size = new System.Drawing.Size(280, 25);
            STM_AnNinh.Controls.Common.AppTheme.SetPlaceholder(this.txtDonViCanCanhBao, "Đơn vị cần cảnh báo");
            this.txtDonViCanCanhBao.TabIndex = 6;
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Location = new System.Drawing.Point(16, 284);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.AutoSize = false;
            this.txtDiaChi.Size = new System.Drawing.Size(280, 25);
            STM_AnNinh.Controls.Common.AppTheme.SetPlaceholder(this.txtDiaChi, "Địa chỉ");
            this.txtDiaChi.TabIndex = 7;
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(16, 324);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.AutoSize = false;
            this.txtGhiChu.Size = new System.Drawing.Size(280, 25);
            STM_AnNinh.Controls.Common.AppTheme.SetPlaceholder(this.txtGhiChu, "Ghi chú");
            this.txtGhiChu.TabIndex = 8;
            // 
            // txtMSNV (ẩn: bộ lọc không dùng nhưng code vẫn đọc giá trị)
            // 
            this.txtMSNV.Name = "txtMSNV";
            this.txtMSNV.Visible = false;
            // 
            // txtDienThoai
            // 
            this.txtDienThoai.Name = "txtDienThoai";
            this.txtDienThoai.Visible = false;
            // 
            // cbxPhongBan
            // 
            this.cbxPhongBan.Name = "cbxPhongBan";
            this.cbxPhongBan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxPhongBan.Visible = false;
            this.cbxPhongBan.SelectedIndexChanged += new System.EventHandler(this.cbxPhongBan_SelectedIndexChanged);
            // 
            // cbxChucVu
            // 
            this.cbxChucVu.Name = "cbxChucVu";
            this.cbxChucVu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxChucVu.Visible = false;
            this.cbxChucVu.SelectedIndexChanged += new System.EventHandler(this.cbxChucVu_SelectedIndexChanged);
            // 
            // btnFind
            // 
            this.btnFind.Location = new System.Drawing.Point(652, 12);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(120, 25);
            this.btnFind.TabIndex = 9;
            this.btnFind.Text = "Tìm kiếm";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label4.Location = new System.Drawing.Point(16, 424);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(280, 22);
            this.label4.TabIndex = 10;
            this.label4.Text = "Ảnh đối tượng";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label4.DoubleClick += new System.EventHandler(this.label4_DoubleClick);
            // 
            // picAnhKM
            // 
            this.picAnhKM.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
            this.picAnhKM.Location = new System.Drawing.Point(16, 450);
            this.picAnhKM.Name = "picAnhKM";
            this.picAnhKM.Size = new System.Drawing.Size(280, 250);
            this.picAnhKM.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAnhKM.TabIndex = 11;
            this.picAnhKM.TabStop = false;
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.panelBody);
            this.panelMain.Controls.Add(this.panelFooter);
            this.panelMain.Controls.Add(this.panelToolbar);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1280, 720);
            this.panelMain.TabIndex = 0;
            // 
            // panelToolbar
            // 
            this.panelToolbar.Controls.Add(this.txtHoTen);
            this.panelToolbar.Controls.Add(this.cbxNhom);
            this.panelToolbar.Controls.Add(this.txtNamSinh);
            this.panelToolbar.Controls.Add(this.btnFind);
            this.panelToolbar.Controls.Add(this.lblChonMatThe);
            this.panelToolbar.Controls.Add(this.button1);
            this.panelToolbar.Controls.Add(this.btnCopyAnhDangKyE);
            this.panelToolbar.Controls.Add(this.btnCopyAnhDangKyC);
            this.panelToolbar.Controls.Add(this.btnDongBoElastic);
            this.panelToolbar.Controls.Add(this.panelTacVu);
            this.panelToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelToolbar.Location = new System.Drawing.Point(0, 0);
            this.panelToolbar.Name = "panelToolbar";
            this.panelToolbar.Size = new System.Drawing.Size(1280, 56);
            this.panelToolbar.TabIndex = 0;
            // 
            // lblChonMatThe
            // 
            this.lblChonMatThe.AutoSize = true;
            this.lblChonMatThe.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblChonMatThe.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblChonMatThe.Location = new System.Drawing.Point(16, 18);
            this.lblChonMatThe.Name = "lblChonMatThe";
            this.lblChonMatThe.Size = new System.Drawing.Size(256, 19);
            this.lblChonMatThe.TabIndex = 0;
            this.lblChonMatThe.Text = "Nhấp đúp để chọn đối tượng";
            this.lblChonMatThe.Visible = false;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(16, 17);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(150, 25);
            this.button1.TabIndex = 12;
            this.button1.Text = "Copy ảnh đăng ký";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Visible = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // btnCopyAnhDangKyE
            // 
            this.btnCopyAnhDangKyE.Location = new System.Drawing.Point(174, 17);
            this.btnCopyAnhDangKyE.Name = "btnCopyAnhDangKyE";
            this.btnCopyAnhDangKyE.Size = new System.Drawing.Size(160, 25);
            this.btnCopyAnhDangKyE.TabIndex = 13;
            this.btnCopyAnhDangKyE.Text = "Copy ảnh sang ổ E";
            this.btnCopyAnhDangKyE.UseVisualStyleBackColor = true;
            this.btnCopyAnhDangKyE.Visible = false;
            this.btnCopyAnhDangKyE.Click += new System.EventHandler(this.btnCopyAnhDangKyE_Click);
            // 
            // btnCopyAnhDangKyC
            // 
            this.btnCopyAnhDangKyC.Location = new System.Drawing.Point(342, 17);
            this.btnCopyAnhDangKyC.Name = "btnCopyAnhDangKyC";
            this.btnCopyAnhDangKyC.Size = new System.Drawing.Size(160, 25);
            this.btnCopyAnhDangKyC.TabIndex = 14;
            this.btnCopyAnhDangKyC.Text = "Copy ảnh sang ổ C";
            this.btnCopyAnhDangKyC.UseVisualStyleBackColor = true;
            this.btnCopyAnhDangKyC.Visible = false;
            this.btnCopyAnhDangKyC.Click += new System.EventHandler(this.btnCopyAnhDangKy_Click);
            // 
            // btnDongBoElastic
            // 
            this.btnDongBoElastic.Location = new System.Drawing.Point(510, 17);
            this.btnDongBoElastic.Name = "btnDongBoElastic";
            this.btnDongBoElastic.Size = new System.Drawing.Size(170, 25);
            this.btnDongBoElastic.TabIndex = 15;
            this.btnDongBoElastic.Text = "Đồng bộ vào Elastic";
            this.btnDongBoElastic.UseVisualStyleBackColor = true;
            this.btnDongBoElastic.Visible = false;
            this.btnDongBoElastic.Click += new System.EventHandler(this.btnDongBoElastic_Click);
            // 
            // panelTacVu
            // 
            this.panelTacVu.Controls.Add(this.btnDoiTenNhom);
            this.panelTacVu.Controls.Add(this.btnExcel);
            this.panelTacVu.Controls.Add(this.btnAdd);
            this.panelTacVu.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelTacVu.Location = new System.Drawing.Point(842, 0);
            this.panelTacVu.Name = "panelTacVu";
            this.panelTacVu.Size = new System.Drawing.Size(438, 56);
            this.panelTacVu.TabIndex = 5;
            // 
            // btnExcel
            // 
            this.btnExcel.Location = new System.Drawing.Point(144, 15);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(120, 25);
            this.btnExcel.TabIndex = 16;
            this.btnExcel.Text = "Xuất Excel";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(272, 15);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(150, 25);
            this.btnAdd.TabIndex = 17;
            this.btnAdd.Text = "Thêm đối tượng";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnImportFromExcels (ẩn: không dùng trên giao diện, giữ lại để mã xử lý cũ vẫn chạy)
            // 
            this.btnImportFromExcels.Name = "btnImportFromExcels";
            this.btnImportFromExcels.Text = "Nhập từ Excel";
            this.btnImportFromExcels.UseVisualStyleBackColor = true;
            this.btnImportFromExcels.Visible = false;
            this.btnImportFromExcels.Click += new System.EventHandler(this.btnImportFromExcels_Click);
            // 
            // btnEdit (ẩn: không dùng trên giao diện, giữ lại để mã xử lý cũ vẫn chạy)
            // 
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Text = "Sửa";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Visible = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete (ẩn: không dùng trên giao diện, giữ lại để mã xử lý cũ vẫn chạy)
            // 
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Visible = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnDoiTenNhom (đổi nhóm cho các đối tượng đang chọn)
            // 
            this.btnDoiTenNhom.Location = new System.Drawing.Point(8, 15);
            this.btnDoiTenNhom.Name = "btnDoiTenNhom";
            this.btnDoiTenNhom.Size = new System.Drawing.Size(128, 25);
            this.btnDoiTenNhom.TabIndex = 15;
            this.btnDoiTenNhom.Text = "Đổi nhóm";
            this.btnDoiTenNhom.UseVisualStyleBackColor = true;
            this.btnDoiTenNhom.Click += new System.EventHandler(this.btnDoiTenNhom_Click);
            // 
            // btnKhoaNhanVien (ẩn: không dùng trên giao diện, giữ lại để mã xử lý cũ vẫn chạy)
            // 
            this.btnKhoaNhanVien.Name = "btnKhoaNhanVien";
            this.btnKhoaNhanVien.Text = "Khóa/Mở khóa";
            this.btnKhoaNhanVien.UseVisualStyleBackColor = true;
            this.btnKhoaNhanVien.Visible = false;
            this.btnKhoaNhanVien.Click += new System.EventHandler(this.btnKhoaNhanVien_Click);
            // 
            // btnGioiHanMoCua (ẩn: không dùng trên giao diện, giữ lại để mã xử lý cũ vẫn chạy)
            // 
            this.btnGioiHanMoCua.Name = "btnGioiHanMoCua";
            this.btnGioiHanMoCua.Text = "Giới hạn mở cửa";
            this.btnGioiHanMoCua.UseVisualStyleBackColor = true;
            this.btnGioiHanMoCua.Visible = false;
            this.btnGioiHanMoCua.Click += new System.EventHandler(this.btnGioiHanMoCua_Click);
            // 
            // btnDatLichMoCua (ẩn: không dùng trên giao diện, giữ lại để mã xử lý cũ vẫn chạy)
            // 
            this.btnDatLichMoCua.Name = "btnDatLichMoCua";
            this.btnDatLichMoCua.Text = "Chọn lịch mở cửa";
            this.btnDatLichMoCua.UseVisualStyleBackColor = true;
            this.btnDatLichMoCua.Visible = false;
            this.btnDatLichMoCua.Click += new System.EventHandler(this.btnChonLichMoCua_Click);
            // 
            // panelBody
            // 
            this.panelBody.Controls.Add(this.picLoading);
            this.panelBody.Controls.Add(this.dataGridView);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 56);
            this.panelBody.Name = "panelBody";
            this.panelBody.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.panelBody.Size = new System.Drawing.Size(1280, 616);
            this.panelBody.TabIndex = 1;
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridView.ColumnHeadersDefaultCellStyle = headerStyle;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(236, 242, 250);
            this.dataGridView.AlternatingRowsDefaultCellStyle = altRowStyle;
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            cellStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(51, 153, 255);
            cellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridView.DefaultCellStyle = cellStyle;
            this.dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dataGridView.ColumnHeadersHeight = 36;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.GridColor = System.Drawing.Color.FromArgb(225, 225, 225);
            this.dataGridView.MultiSelect = true;
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.RowTemplate.Height = 36;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SttColumn,
            this.IDColumn,
            this.colAnh,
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
            this.NhomColumn,
            this.colEdit,
            this.colDelete});
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.Location = new System.Drawing.Point(16, 0);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.Size = new System.Drawing.Size(1248, 616);
            this.dataGridView.TabIndex = 0;
            this.dataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellClick);
            this.dataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellDoubleClick);
            // 
            // SttColumn
            // 
            this.SttColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.SttColumn.HeaderText = "STT";
            this.SttColumn.Name = "SttColumn";
            this.SttColumn.ReadOnly = true;
            this.SttColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.SttColumn.Width = 50;
            // 
            // IDColumn
            // 
            this.IDColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.IDColumn.HeaderText = "ID";
            this.IDColumn.Name = "IDColumn";
            this.IDColumn.ReadOnly = true;
            this.IDColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IDColumn.Visible = false;
            this.IDColumn.Width = 50;
            // 
            // HoTenColumn
            // 
            this.HoTenColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.HoTenColumn.HeaderText = "Họ tên";
            this.HoTenColumn.Name = "HoTenColumn";
            this.HoTenColumn.ReadOnly = true;
            this.HoTenColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.HoTenColumn.Visible = false;
            this.HoTenColumn.Width = 170;
            // 
            // BienSoColumn
            // 
            this.BienSoColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.BienSoColumn.HeaderText = "Biển số";
            this.BienSoColumn.Name = "BienSoColumn";
            this.BienSoColumn.ReadOnly = true;
            this.BienSoColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.BienSoColumn.Visible = false;
            this.BienSoColumn.Width = 100;
            // 
            // NamSinhColumn
            // 
            this.NamSinhColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.NamSinhColumn.HeaderText = "Năm sinh";
            this.NamSinhColumn.Name = "NamSinhColumn";
            this.NamSinhColumn.ReadOnly = true;
            this.NamSinhColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.NamSinhColumn.Visible = false;
            this.NamSinhColumn.Width = 80;
            // 
            // BietDanhColumn
            // 
            this.BietDanhColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.BietDanhColumn.HeaderText = "Biệt danh";
            this.BietDanhColumn.Name = "BietDanhColumn";
            this.BietDanhColumn.ReadOnly = true;
            this.BietDanhColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.BietDanhColumn.Visible = false;
            this.BietDanhColumn.Width = 120;
            // 
            // VuViecColumn
            // 
            this.VuViecColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.VuViecColumn.HeaderText = "Vụ việc";
            this.VuViecColumn.Name = "VuViecColumn";
            this.VuViecColumn.ReadOnly = true;
            this.VuViecColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.VuViecColumn.Width = 150;
            // 
            // DonViCanCanhBaoColumn
            // 
            this.DonViCanCanhBaoColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DonViCanCanhBaoColumn.HeaderText = "Đơn vị cần cảnh báo";
            this.DonViCanCanhBaoColumn.Name = "DonViCanCanhBaoColumn";
            this.DonViCanCanhBaoColumn.ReadOnly = true;
            this.DonViCanCanhBaoColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DonViCanCanhBaoColumn.Visible = false;
            this.DonViCanCanhBaoColumn.Width = 140;
            // 
            // DienThoaiColumn
            // 
            this.DienThoaiColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DienThoaiColumn.HeaderText = "Điện thoại";
            this.DienThoaiColumn.Name = "DienThoaiColumn";
            this.DienThoaiColumn.ReadOnly = true;
            this.DienThoaiColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DienThoaiColumn.Visible = false;
            this.DienThoaiColumn.Width = 100;
            // 
            // MaSoNhanVienColumn
            // 
            this.MaSoNhanVienColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.MaSoNhanVienColumn.HeaderText = "Mã số";
            this.MaSoNhanVienColumn.Name = "MaSoNhanVienColumn";
            this.MaSoNhanVienColumn.ReadOnly = true;
            this.MaSoNhanVienColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.MaSoNhanVienColumn.Visible = false;
            this.MaSoNhanVienColumn.Width = 100;
            // 
            // GioiTinhColumn
            // 
            this.GioiTinhColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.GioiTinhColumn.HeaderText = "Giới tính";
            this.GioiTinhColumn.Name = "GioiTinhColumn";
            this.GioiTinhColumn.ReadOnly = true;
            this.GioiTinhColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.GioiTinhColumn.Visible = false;
            this.GioiTinhColumn.Width = 80;
            // 
            // ChucVuColumn
            // 
            this.ChucVuColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ChucVuColumn.HeaderText = "Chức vụ";
            this.ChucVuColumn.Name = "ChucVuColumn";
            this.ChucVuColumn.ReadOnly = true;
            this.ChucVuColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ChucVuColumn.Visible = false;
            this.ChucVuColumn.Width = 100;
            // 
            // PhongBanColumn
            // 
            this.PhongBanColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.PhongBanColumn.HeaderText = "Phòng ban";
            this.PhongBanColumn.Name = "PhongBanColumn";
            this.PhongBanColumn.ReadOnly = true;
            this.PhongBanColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PhongBanColumn.Visible = false;
            this.PhongBanColumn.Width = 100;
            // 
            // LichMoCuaColumn
            // 
            this.LichMoCuaColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.LichMoCuaColumn.HeaderText = "Lịch mở cửa";
            this.LichMoCuaColumn.Name = "LichMoCuaColumn";
            this.LichMoCuaColumn.ReadOnly = true;
            this.LichMoCuaColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.LichMoCuaColumn.Visible = false;
            this.LichMoCuaColumn.Width = 100;
            // 
            // DiaChiColumn
            // 
            this.DiaChiColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DiaChiColumn.HeaderText = "Địa chỉ";
            this.DiaChiColumn.Name = "DiaChiColumn";
            this.DiaChiColumn.ReadOnly = true;
            this.DiaChiColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DiaChiColumn.Visible = false;
            this.DiaChiColumn.Width = 150;
            // 
            // TrangThaiColumn
            // 
            this.TrangThaiColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.TrangThaiColumn.HeaderText = "Trạng thái";
            this.TrangThaiColumn.Name = "TrangThaiColumn";
            this.TrangThaiColumn.ReadOnly = true;
            this.TrangThaiColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TrangThaiColumn.Visible = false;
            this.TrangThaiColumn.Width = 90;
            // 
            // ADAcountColumn
            // 
            this.ADAcountColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ADAcountColumn.HeaderText = "Tài khoản AD";
            this.ADAcountColumn.Name = "ADAcountColumn";
            this.ADAcountColumn.ReadOnly = true;
            this.ADAcountColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ADAcountColumn.Visible = false;
            this.ADAcountColumn.Width = 100;
            // 
            // GhiChuColumn
            // 
            this.GhiChuColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.GhiChuColumn.HeaderText = "Ghi chú";
            this.GhiChuColumn.MinimumWidth = 100;
            this.GhiChuColumn.Name = "GhiChuColumn";
            this.GhiChuColumn.ReadOnly = true;
            this.GhiChuColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.GhiChuColumn.Width = 150;
            // 
            // FileAnhChinhColumn
            // 
            this.FileAnhChinhColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.FileAnhChinhColumn.HeaderText = "FileAnhChinh";
            this.FileAnhChinhColumn.Name = "FileAnhChinhColumn";
            this.FileAnhChinhColumn.ReadOnly = true;
            this.FileAnhChinhColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.FileAnhChinhColumn.Visible = false;
            this.FileAnhChinhColumn.Width = 100;
            // 
            // NhomColumn
            // 
            this.NhomColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.NhomColumn.HeaderText = "Tên nhóm";
            this.NhomColumn.Name = "NhomColumn";
            this.NhomColumn.ReadOnly = true;
            this.NhomColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.NhomColumn.Width = 150;
            // 
            // colAnh
            // 
            this.colAnh.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colAnh.HeaderText = "Ảnh";
            this.colAnh.Name = "colAnh";
            this.colAnh.ReadOnly = true;
            this.colAnh.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colAnh.Width = 64;
            // 
            // colEdit
            // 
            this.colEdit.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colEdit.HeaderText = "";
            this.colEdit.MinimumWidth = 40;
            this.colEdit.Name = "colEdit";
            this.colEdit.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colEdit.ToolTipText = "Sửa";
            this.colEdit.Width = 40;
            // 
            // colDelete
            // 
            this.colDelete.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colDelete.HeaderText = "";
            this.colDelete.MinimumWidth = 40;
            this.colDelete.Name = "colDelete";
            this.colDelete.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colDelete.ToolTipText = "Xóa";
            this.colDelete.Width = 40;
            // 
            // picLoading
            // 
            this.picLoading.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picLoading.BackColor = System.Drawing.Color.Transparent;
            this.picLoading.Image = global::STM_AnNinh.Properties.Resources.loading;
            this.picLoading.Location = new System.Drawing.Point(580, 220);
            this.picLoading.Name = "picLoading";
            this.picLoading.Size = new System.Drawing.Size(120, 120);
            this.picLoading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLoading.TabIndex = 1;
            this.picLoading.TabStop = false;
            this.picLoading.Visible = false;
            // 
            // lineFooter
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(100, 1);
            this.lineFooter.TabIndex = 99;
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnClose);
            this.panelFooter.Controls.Add(this.toolStripPaging);
            this.panelFooter.Controls.Add(this.lblNumberRecord);
            this.panelFooter.Controls.Add(this.label6);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 672);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(1280, 48);
            this.panelFooter.TabIndex = 2;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.label6.Location = new System.Drawing.Point(16, 20);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(74, 17);
            this.label6.TabIndex = 0;
            this.label6.Text = "Số bản ghi:";
            this.label6.Visible = false;
            // 
            // lblNumberRecord
            // 
            this.lblNumberRecord.AutoSize = true;
            this.lblNumberRecord.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblNumberRecord.Location = new System.Drawing.Point(16, 20);
            this.lblNumberRecord.Name = "lblNumberRecord";
            this.lblNumberRecord.Size = new System.Drawing.Size(15, 17);
            this.lblNumberRecord.TabIndex = 1;
            this.lblNumberRecord.Text = "";
            // 
            // toolStripPaging
            // 
            this.toolStripPaging.BackColor = System.Drawing.Color.Transparent;
            this.toolStripPaging.Dock = System.Windows.Forms.DockStyle.None;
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
            this.toolStripPaging.Location = new System.Drawing.Point(430, 12);
            this.toolStripPaging.Name = "toolStripPaging";
            this.toolStripPaging.Size = new System.Drawing.Size(420, 34);
            this.toolStripPaging.Visible = false;
            this.toolStripPaging.TabIndex = 2;
            // 
            // btnFirst
            // 
            this.btnFirst.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.btnFirst.Text = "« Đầu";
            this.btnFirst.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // btnBackward
            // 
            this.btnBackward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnBackward.Name = "btnBackward";
            this.btnBackward.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.btnBackward.Text = "‹";
            this.btnBackward.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.toolStripButton1.Text = "1";
            this.toolStripButton1.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.toolStripButton2.Text = "2";
            this.toolStripButton2.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.toolStripButton3.Text = "3";
            this.toolStripButton3.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.toolStripButton4.Text = "4";
            this.toolStripButton4.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton5
            // 
            this.toolStripButton5.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton5.Name = "toolStripButton5";
            this.toolStripButton5.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.toolStripButton5.Text = "5";
            this.toolStripButton5.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // btnForward
            // 
            this.btnForward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnForward.Name = "btnForward";
            this.btnForward.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.btnForward.Text = "›";
            this.btnForward.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // btnLast
            // 
            this.btnLast.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnLast.Name = "btnLast";
            this.btnLast.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.btnLast.Text = "Cuối »";
            this.btnLast.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Location = new System.Drawing.Point(1164, 14);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 27);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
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
            // frmDanhSachNguoiCB
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.panelMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDanhSachNguoiCB";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Danh sách khuôn mặt cảnh báo";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmRegisterMonthlyTickets_FormClosing);
            this.Load += new System.EventHandler(this.frmRegisterMonthlyTickets_Load);
            this.panelMain.ResumeLayout(false);
            this.panelToolbar.ResumeLayout(false);
            this.panelToolbar.PerformLayout();
            this.panelTacVu.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhKM)).EndInit();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.toolStripPaging.ResumeLayout(false);
            this.toolStripPaging.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.ComboBox cbxNhom;
        private System.Windows.Forms.TextBox txtNamSinh;
        private System.Windows.Forms.TextBox txtBietDanh;
        private System.Windows.Forms.TextBox txtVuViec;
        private System.Windows.Forms.TextBox txtDonViCanCanhBao;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.TextBox txtMSNV;
        private System.Windows.Forms.TextBox txtDienThoai;
        private System.Windows.Forms.ComboBox cbxPhongBan;
        private System.Windows.Forms.ComboBox cbxChucVu;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.PictureBox picAnhKM;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelToolbar;
        private System.Windows.Forms.Label lblChonMatThe;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnCopyAnhDangKyE;
        private System.Windows.Forms.Button btnCopyAnhDangKyC;
        private System.Windows.Forms.Button btnDongBoElastic;
        private System.Windows.Forms.Panel panelTacVu;
        private System.Windows.Forms.Button btnImportFromExcels;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnDoiTenNhom;
        private System.Windows.Forms.Button btnKhoaNhanVien;
        private System.Windows.Forms.Button btnGioiHanMoCua;
        private System.Windows.Forms.Button btnDatLichMoCua;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.DataGridView dataGridView;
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
        private System.Windows.Forms.DataGridViewImageColumn colAnh;
        private System.Windows.Forms.DataGridViewImageColumn colEdit;
        private System.Windows.Forms.DataGridViewImageColumn colDelete;
        private System.Windows.Forms.PictureBox picLoading;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblNumberRecord;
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
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Timer timerTaiDuLieu;
        private System.ComponentModel.BackgroundWorker taiDuLieuTuSQL_Worker;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
    }
}
