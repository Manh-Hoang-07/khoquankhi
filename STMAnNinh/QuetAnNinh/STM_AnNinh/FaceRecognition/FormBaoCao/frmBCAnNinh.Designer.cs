namespace STM_AnNinh.FormBaoCao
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
            this.cmiXoaDuLieu = new System.Windows.Forms.ToolStripMenuItem();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.cbxKiemDuyet = new System.Windows.Forms.ComboBox();
            this.numDoTinCay = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.picObject = new System.Windows.Forms.PictureBox();
            this.cbxLoaiBaoCao = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnFind = new System.Windows.Forms.Button();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnXuatExcell = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.dtpTimeFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxSapXep = new System.Windows.Forms.ComboBox();
            this.labelTo = new System.Windows.Forms.Label();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.labelFrom = new System.Windows.Forms.Label();
            this.dtpTimeTo = new System.Windows.Forms.DateTimePicker();
            this.chkDuLieuLuuTam = new System.Windows.Forms.CheckBox();
            this.lblDieuKienTimKiem = new System.Windows.Forms.Label();
            this.lblNgayGio = new System.Windows.Forms.Label();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.picAnh = new System.Windows.Forms.PictureBox();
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
            this.panelXemAnh = new System.Windows.Forms.Panel();
            this.chromiumWebBrowser1 = new CefSharp.WinForms.ChromiumWebBrowser();
            this.btnCopyAnhGoc = new System.Windows.Forms.Button();
            this.btnCopyAnh = new System.Windows.Forms.Button();
            this.btnBatZoom = new System.Windows.Forms.Button();
            this.panelViewAnh = new System.Windows.Forms.Panel();
            this.cmiXacNhanXuLy = new System.Windows.Forms.ToolStripMenuItem();
            this.btnXemVideo = new System.Windows.Forms.Button();
            this.cmiCopyAnh = new System.Windows.Forms.ToolStripMenuItem();
            this.IDEventColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConfidenceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenNhanVienColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenCameraColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BangEventColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.BietDanhColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VuViecColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DonViCanCanhBaoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaKhongMoCuaColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TrangThaiColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GhiChuXuLyColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NguoiXuLyColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.timkiemWorker = new System.ComponentModel.BackgroundWorker();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDoTinCay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picObject)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
            this.toolStripPaging.SuspendLayout();
            this.panelXemAnh.SuspendLayout();
            this.panelViewAnh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmiXoaDuLieu
            // 
            this.cmiXoaDuLieu.Name = "cmiXoaDuLieu";
            this.cmiXoaDuLieu.Size = new System.Drawing.Size(180, 22);
            this.cmiXoaDuLieu.Text = "Xóa thông tin";
            this.cmiXoaDuLieu.Click += new System.EventHandler(this.cmiXoaDuLieu_Click_1);
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.cbxKiemDuyet);
            this.panel2.Controls.Add(this.numDoTinCay);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.picObject);
            this.panel2.Controls.Add(this.cbxLoaiBaoCao);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.btnFind);
            this.panel2.Controls.Add(this.cbxCamera);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.btnXuatExcell);
            this.panel2.Controls.Add(this.lblTotal);
            this.panel2.Controls.Add(this.dtpTimeFrom);
            this.panel2.Controls.Add(this.dtpDateFrom);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.cbxSapXep);
            this.panel2.Controls.Add(this.labelTo);
            this.panel2.Controls.Add(this.dtpDateTo);
            this.panel2.Controls.Add(this.labelFrom);
            this.panel2.Controls.Add(this.dtpTimeTo);
            this.panel2.Controls.Add(this.chkDuLieuLuuTam);
            this.panel2.Location = new System.Drawing.Point(3, 32);
            this.panel2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(517, 262);
            this.panel2.TabIndex = 275;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 10F);
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(18, 152);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 16);
            this.label3.TabIndex = 266;
            this.label3.Text = "Trạng thái";
            // 
            // cbxKiemDuyet
            // 
            this.cbxKiemDuyet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxKiemDuyet.Font = new System.Drawing.Font("Arial", 10F);
            this.cbxKiemDuyet.FormattingEnabled = true;
            this.cbxKiemDuyet.Items.AddRange(new object[] {
            "Tất cả",
            "Chưa xác nhận",
            "Xác nhận xử lý",
            "Xác nhận bỏ qua"});
            this.cbxKiemDuyet.Location = new System.Drawing.Point(91, 149);
            this.cbxKiemDuyet.Name = "cbxKiemDuyet";
            this.cbxKiemDuyet.Size = new System.Drawing.Size(190, 24);
            this.cbxKiemDuyet.TabIndex = 265;
            // 
            // numDoTinCay
            // 
            this.numDoTinCay.DecimalPlaces = 2;
            this.numDoTinCay.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numDoTinCay.Location = new System.Drawing.Point(91, 180);
            this.numDoTinCay.Name = "numDoTinCay";
            this.numDoTinCay.Size = new System.Drawing.Size(190, 23);
            this.numDoTinCay.TabIndex = 264;
            this.numDoTinCay.ValueChanged += new System.EventHandler(this.numDoTinCay_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 10F);
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(19, 182);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 16);
            this.label1.TabIndex = 263;
            this.label1.Text = "Độ tin cậy";
            // 
            // picObject
            // 
            this.picObject.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picObject.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.picObject.Location = new System.Drawing.Point(343, -1);
            this.picObject.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.picObject.Name = "picObject";
            this.picObject.Size = new System.Drawing.Size(173, 211);
            this.picObject.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picObject.TabIndex = 18;
            this.picObject.TabStop = false;
            // 
            // cbxLoaiBaoCao
            // 
            this.cbxLoaiBaoCao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLoaiBaoCao.Font = new System.Drawing.Font("Arial", 10F);
            this.cbxLoaiBaoCao.FormattingEnabled = true;
            this.cbxLoaiBaoCao.Items.AddRange(new object[] {
            "Cảnh báo đám đông",
            "Người xâm nhập vùng cấm",
            "Cảnh báo khói/cháy",
            "Người nằm/ngã",
            "Đánh nhau",
            "Người rời vị trí làm việc",
            "Đối tượng tình nghi (Đeo khẩu trang & kính râm)"});
            this.cbxLoaiBaoCao.Location = new System.Drawing.Point(91, 3);
            this.cbxLoaiBaoCao.Name = "cbxLoaiBaoCao";
            this.cbxLoaiBaoCao.Size = new System.Drawing.Size(190, 24);
            this.cbxLoaiBaoCao.TabIndex = 261;
            this.cbxLoaiBaoCao.SelectedIndexChanged += new System.EventHandler(this.cbxLoaiBaoCao_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 10F);
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(2, 7);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 16);
            this.label2.TabIndex = 260;
            this.label2.Text = "Loại báo cáo";
            // 
            // btnFind
            // 
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnFind.Image = ((System.Drawing.Image)(resources.GetObject("btnFind.Image")));
            this.btnFind.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFind.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnFind.Location = new System.Drawing.Point(91, 223);
            this.btnFind.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(190, 34);
            this.btnFind.TabIndex = 231;
            this.btnFind.Text = "Tìm kiếm";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // cbxCamera
            // 
            this.cbxCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCamera.Font = new System.Drawing.Font("Arial", 10F);
            this.cbxCamera.FormattingEnabled = true;
            this.cbxCamera.Items.AddRange(new object[] {
            "Tất cả"});
            this.cbxCamera.Location = new System.Drawing.Point(91, 89);
            this.cbxCamera.Name = "cbxCamera";
            this.cbxCamera.Size = new System.Drawing.Size(190, 24);
            this.cbxCamera.TabIndex = 112;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 10F);
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(32, 91);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(57, 16);
            this.label7.TabIndex = 111;
            this.label7.Text = "Camera";
            // 
            // btnXuatExcell
            // 
            this.btnXuatExcell.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatExcell.Font = new System.Drawing.Font("Arial", 10F);
            this.btnXuatExcell.Image = global::STM_AnNinh.Properties.Resources.excell;
            this.btnXuatExcell.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnXuatExcell.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnXuatExcell.Location = new System.Drawing.Point(5, 223);
            this.btnXuatExcell.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnXuatExcell.Name = "btnXuatExcell";
            this.btnXuatExcell.Size = new System.Drawing.Size(77, 34);
            this.btnXuatExcell.TabIndex = 232;
            this.btnXuatExcell.Text = "Excel";
            this.btnXuatExcell.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnXuatExcell.UseVisualStyleBackColor = true;
            this.btnXuatExcell.Click += new System.EventHandler(this.btnXuatExcell_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTotal.Location = new System.Drawing.Point(423, 239);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(91, 16);
            this.lblTotal.TabIndex = 21;
            this.lblTotal.Text = "Số bản ghi: 0";
            // 
            // dtpTimeFrom
            // 
            this.dtpTimeFrom.CustomFormat = "HH:mm:ss";
            this.dtpTimeFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeFrom.Location = new System.Drawing.Point(201, 29);
            this.dtpTimeFrom.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.dtpTimeFrom.Name = "dtpTimeFrom";
            this.dtpTimeFrom.ShowUpDown = true;
            this.dtpTimeFrom.Size = new System.Drawing.Size(80, 23);
            this.dtpTimeFrom.TabIndex = 28;
            this.dtpTimeFrom.Value = new System.DateTime(2010, 8, 2, 0, 0, 0, 0);
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "dd/MM/yyyy";
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(91, 29);
            this.dtpDateFrom.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(105, 23);
            this.dtpDateFrom.TabIndex = 23;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 10F);
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(31, 122);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 16);
            this.label4.TabIndex = 108;
            this.label4.Text = "Sắp xếp";
            // 
            // cbxSapXep
            // 
            this.cbxSapXep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxSapXep.Font = new System.Drawing.Font("Arial", 10F);
            this.cbxSapXep.FormattingEnabled = true;
            this.cbxSapXep.Items.AddRange(new object[] {
            "Thời gian giảm dần",
            "Thời gian tăng dần"});
            this.cbxSapXep.Location = new System.Drawing.Point(91, 119);
            this.cbxSapXep.Name = "cbxSapXep";
            this.cbxSapXep.Size = new System.Drawing.Size(190, 24);
            this.cbxSapXep.TabIndex = 107;
            // 
            // labelTo
            // 
            this.labelTo.AutoSize = true;
            this.labelTo.Font = new System.Drawing.Font("Arial", 10F);
            this.labelTo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelTo.Location = new System.Drawing.Point(58, 62);
            this.labelTo.Name = "labelTo";
            this.labelTo.Size = new System.Drawing.Size(31, 16);
            this.labelTo.TabIndex = 24;
            this.labelTo.Text = "đến";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "dd/MM/yyyy";
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(91, 59);
            this.dtpDateTo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(105, 23);
            this.dtpDateTo.TabIndex = 25;
            // 
            // labelFrom
            // 
            this.labelFrom.AutoSize = true;
            this.labelFrom.Font = new System.Drawing.Font("Arial", 10F);
            this.labelFrom.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelFrom.Location = new System.Drawing.Point(64, 32);
            this.labelFrom.Name = "labelFrom";
            this.labelFrom.Size = new System.Drawing.Size(25, 16);
            this.labelFrom.TabIndex = 22;
            this.labelFrom.Text = "Từ";
            // 
            // dtpTimeTo
            // 
            this.dtpTimeTo.CustomFormat = "HH:mm:ss";
            this.dtpTimeTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeTo.Location = new System.Drawing.Point(201, 59);
            this.dtpTimeTo.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.dtpTimeTo.Name = "dtpTimeTo";
            this.dtpTimeTo.ShowUpDown = true;
            this.dtpTimeTo.Size = new System.Drawing.Size(80, 23);
            this.dtpTimeTo.TabIndex = 29;
            this.dtpTimeTo.Value = new System.DateTime(2010, 8, 2, 23, 59, 59, 0);
            // 
            // chkDuLieuLuuTam
            // 
            this.chkDuLieuLuuTam.AutoSize = true;
            this.chkDuLieuLuuTam.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkDuLieuLuuTam.Location = new System.Drawing.Point(91, 205);
            this.chkDuLieuLuuTam.Name = "chkDuLieuLuuTam";
            this.chkDuLieuLuuTam.Size = new System.Drawing.Size(122, 20);
            this.chkDuLieuLuuTam.TabIndex = 262;
            this.chkDuLieuLuuTam.Text = "Dữ liệu lưu tạm";
            this.chkDuLieuLuuTam.UseVisualStyleBackColor = true;
            // 
            // lblDieuKienTimKiem
            // 
            this.lblDieuKienTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblDieuKienTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblDieuKienTimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblDieuKienTimKiem.ForeColor = System.Drawing.Color.White;
            this.lblDieuKienTimKiem.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblDieuKienTimKiem.Location = new System.Drawing.Point(3, 1);
            this.lblDieuKienTimKiem.Name = "lblDieuKienTimKiem";
            this.lblDieuKienTimKiem.Size = new System.Drawing.Size(517, 29);
            this.lblDieuKienTimKiem.TabIndex = 274;
            this.lblDieuKienTimKiem.Text = "ĐIỀU KIỆN TÌM KIẾM";
            this.lblDieuKienTimKiem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNgayGio
            // 
            this.lblNgayGio.AutoSize = true;
            this.lblNgayGio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblNgayGio.Font = new System.Drawing.Font("Arial", 10F);
            this.lblNgayGio.ForeColor = System.Drawing.Color.White;
            this.lblNgayGio.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblNgayGio.Location = new System.Drawing.Point(528, 7);
            this.lblNgayGio.Name = "lblNgayGio";
            this.lblNgayGio.Size = new System.Drawing.Size(19, 16);
            this.lblNgayGio.TabIndex = 283;
            this.lblNgayGio.Text = "...";
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblTieuDe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTieuDe.Location = new System.Drawing.Point(525, 1);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(736, 29);
            this.lblTieuDe.TabIndex = 277;
            this.lblTieuDe.Text = "HÌNH ẢNH SỰ KIỆN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picLoading
            // 
            this.picLoading.Image = global::STM_AnNinh.Properties.Resources.loading;
            this.picLoading.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.picLoading.Location = new System.Drawing.Point(191, 355);
            this.picLoading.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.picLoading.Name = "picLoading";
            this.picLoading.Size = new System.Drawing.Size(154, 144);
            this.picLoading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLoading.TabIndex = 276;
            this.picLoading.TabStop = false;
            this.picLoading.Visible = false;
            // 
            // picAnh
            // 
            this.picAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picAnh.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.picAnh.Location = new System.Drawing.Point(0, 0);
            this.picAnh.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.picAnh.Name = "picAnh";
            this.picAnh.Size = new System.Drawing.Size(736, 649);
            this.picAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picAnh.TabIndex = 17;
            this.picAnh.TabStop = false;
            // 
            // toolStripPaging
            // 
            this.toolStripPaging.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.toolStripPaging.BackColor = System.Drawing.Color.White;
            this.toolStripPaging.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.toolStripPaging.CanOverflow = false;
            this.toolStripPaging.Dock = System.Windows.Forms.DockStyle.None;
            this.toolStripPaging.Enabled = false;
            this.toolStripPaging.Font = new System.Drawing.Font("Segoe UI", 12F);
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
            this.toolStripPaging.Location = new System.Drawing.Point(3, 649);
            this.toolStripPaging.Name = "toolStripPaging";
            this.toolStripPaging.ShowItemToolTips = false;
            this.toolStripPaging.Size = new System.Drawing.Size(385, 28);
            this.toolStripPaging.TabIndex = 278;
            this.toolStripPaging.Text = "toolStrip1";
            // 
            // btnFirst
            // 
            this.btnFirst.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnFirst.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(109, 25);
            this.btnFirst.Text = "<< Trang đầu";
            this.btnFirst.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // btnBackward
            // 
            this.btnBackward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnBackward.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnBackward.Name = "btnBackward";
            this.btnBackward.Size = new System.Drawing.Size(23, 25);
            this.btnBackward.Text = "...";
            this.btnBackward.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.BackColor = System.Drawing.Color.White;
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(23, 25);
            this.toolStripButton1.Text = "1";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(23, 25);
            this.toolStripButton2.Text = "2";
            this.toolStripButton2.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Size = new System.Drawing.Size(23, 25);
            this.toolStripButton3.Text = "3";
            this.toolStripButton3.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Size = new System.Drawing.Size(23, 25);
            this.toolStripButton4.Text = "4";
            this.toolStripButton4.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton5
            // 
            this.toolStripButton5.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton5.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton5.Name = "toolStripButton5";
            this.toolStripButton5.Size = new System.Drawing.Size(23, 25);
            this.toolStripButton5.Text = "5";
            this.toolStripButton5.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // btnForward
            // 
            this.btnForward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnForward.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnForward.Name = "btnForward";
            this.btnForward.Size = new System.Drawing.Size(23, 25);
            this.btnForward.Text = "...";
            this.btnForward.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // btnLast
            // 
            this.btnLast.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnLast.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnLast.Name = "btnLast";
            this.btnLast.Size = new System.Drawing.Size(112, 25);
            this.btnLast.Tag = "";
            this.btnLast.Text = "Trang cuối >>";
            this.btnLast.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // panelXemAnh
            // 
            this.panelXemAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelXemAnh.Controls.Add(this.chromiumWebBrowser1);
            this.panelXemAnh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelXemAnh.Location = new System.Drawing.Point(0, 0);
            this.panelXemAnh.Name = "panelXemAnh";
            this.panelXemAnh.Size = new System.Drawing.Size(736, 649);
            this.panelXemAnh.TabIndex = 266;
            this.panelXemAnh.Visible = false;
            // 
            // chromiumWebBrowser1
            // 
            this.chromiumWebBrowser1.ActivateBrowserOnCreation = false;
            this.chromiumWebBrowser1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chromiumWebBrowser1.Location = new System.Drawing.Point(0, 0);
            this.chromiumWebBrowser1.Name = "chromiumWebBrowser1";
            this.chromiumWebBrowser1.Size = new System.Drawing.Size(734, 647);
            this.chromiumWebBrowser1.TabIndex = 0;
            // 
            // btnCopyAnhGoc
            // 
            this.btnCopyAnhGoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCopyAnhGoc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnCopyAnhGoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopyAnhGoc.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.btnCopyAnhGoc.ForeColor = System.Drawing.Color.White;
            this.btnCopyAnhGoc.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCopyAnhGoc.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnCopyAnhGoc.Location = new System.Drawing.Point(1081, 5);
            this.btnCopyAnhGoc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnCopyAnhGoc.Name = "btnCopyAnhGoc";
            this.btnCopyAnhGoc.Size = new System.Drawing.Size(94, 21);
            this.btnCopyAnhGoc.TabIndex = 282;
            this.btnCopyAnhGoc.Text = "Copy ảnh gốc";
            this.btnCopyAnhGoc.UseVisualStyleBackColor = false;
            this.btnCopyAnhGoc.Click += new System.EventHandler(this.btnCopyAnhGoc_Click);
            // 
            // btnCopyAnh
            // 
            this.btnCopyAnh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCopyAnh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnCopyAnh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopyAnh.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.btnCopyAnh.ForeColor = System.Drawing.Color.White;
            this.btnCopyAnh.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnCopyAnh.Location = new System.Drawing.Point(1181, 5);
            this.btnCopyAnh.Name = "btnCopyAnh";
            this.btnCopyAnh.Size = new System.Drawing.Size(71, 21);
            this.btnCopyAnh.TabIndex = 281;
            this.btnCopyAnh.Text = "Copy ảnh";
            this.btnCopyAnh.UseVisualStyleBackColor = false;
            this.btnCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            // 
            // btnBatZoom
            // 
            this.btnBatZoom.BackColor = System.Drawing.Color.Transparent;
            this.btnBatZoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBatZoom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnBatZoom.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnBatZoom.Location = new System.Drawing.Point(531, 34);
            this.btnBatZoom.Name = "btnBatZoom";
            this.btnBatZoom.Size = new System.Drawing.Size(75, 31);
            this.btnBatZoom.TabIndex = 279;
            this.btnBatZoom.Text = "Bật Zoom";
            this.btnBatZoom.UseVisualStyleBackColor = false;
            this.btnBatZoom.Click += new System.EventHandler(this.btnBatZoom_Click);
            // 
            // panelViewAnh
            // 
            this.panelViewAnh.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelViewAnh.Controls.Add(this.panelXemAnh);
            this.panelViewAnh.Controls.Add(this.picAnh);
            this.panelViewAnh.Location = new System.Drawing.Point(525, 31);
            this.panelViewAnh.Name = "panelViewAnh";
            this.panelViewAnh.Size = new System.Drawing.Size(736, 649);
            this.panelViewAnh.TabIndex = 280;
            // 
            // cmiXacNhanXuLy
            // 
            this.cmiXacNhanXuLy.Name = "cmiXacNhanXuLy";
            this.cmiXacNhanXuLy.Size = new System.Drawing.Size(180, 22);
            this.cmiXacNhanXuLy.Text = "Xác nhận xử lý";
            // 
            // btnXemVideo
            // 
            this.btnXemVideo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXemVideo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnXemVideo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemVideo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.btnXemVideo.ForeColor = System.Drawing.Color.White;
            this.btnXemVideo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnXemVideo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnXemVideo.Location = new System.Drawing.Point(1027, 5);
            this.btnXemVideo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnXemVideo.Name = "btnXemVideo";
            this.btnXemVideo.Size = new System.Drawing.Size(49, 21);
            this.btnXemVideo.TabIndex = 284;
            this.btnXemVideo.Text = "Video";
            this.btnXemVideo.UseVisualStyleBackColor = false;
            this.btnXemVideo.Click += new System.EventHandler(this.btnVideo_Click);
            // 
            // cmiCopyAnh
            // 
            this.cmiCopyAnh.Name = "cmiCopyAnh";
            this.cmiCopyAnh.Size = new System.Drawing.Size(180, 22);
            this.cmiCopyAnh.Text = "Copy ảnh";
            // 
            // IDEventColumn
            // 
            this.IDEventColumn.HeaderText = "IDEvent";
            this.IDEventColumn.MinimumWidth = 8;
            this.IDEventColumn.Name = "IDEventColumn";
            this.IDEventColumn.ReadOnly = true;
            this.IDEventColumn.Visible = false;
            this.IDEventColumn.Width = 150;
            // 
            // ConfidenceColumn
            // 
            this.ConfidenceColumn.HeaderText = "Cảnh báo";
            this.ConfidenceColumn.Name = "ConfidenceColumn";
            this.ConfidenceColumn.ReadOnly = true;
            this.ConfidenceColumn.Width = 150;
            // 
            // TenNhanVienColumn
            // 
            this.TenNhanVienColumn.HeaderText = "Độ tin cậy";
            this.TenNhanVienColumn.MinimumWidth = 8;
            this.TenNhanVienColumn.Name = "TenNhanVienColumn";
            this.TenNhanVienColumn.ReadOnly = true;
            this.TenNhanVienColumn.Visible = false;
            this.TenNhanVienColumn.Width = 140;
            // 
            // TenCameraColumn
            // 
            this.TenCameraColumn.HeaderText = "Tên camera";
            this.TenCameraColumn.Name = "TenCameraColumn";
            this.TenCameraColumn.ReadOnly = true;
            this.TenCameraColumn.Width = 150;
            // 
            // TimeColumn
            // 
            this.TimeColumn.HeaderText = "Giờ";
            this.TimeColumn.MinimumWidth = 8;
            this.TimeColumn.Name = "TimeColumn";
            this.TimeColumn.ReadOnly = true;
            this.TimeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TimeColumn.Width = 80;
            // 
            // DateColumn
            // 
            this.DateColumn.HeaderText = "Ngày";
            this.DateColumn.MinimumWidth = 8;
            this.DateColumn.Name = "DateColumn";
            this.DateColumn.ReadOnly = true;
            this.DateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DateColumn.Width = 80;
            // 
            // IDColumn
            // 
            this.IDColumn.HeaderText = "Stt";
            this.IDColumn.MinimumWidth = 8;
            this.IDColumn.Name = "IDColumn";
            this.IDColumn.ReadOnly = true;
            this.IDColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IDColumn.Width = 50;
            // 
            // BangEventColumn
            // 
            this.BangEventColumn.HeaderText = "Bảng event";
            this.BangEventColumn.MinimumWidth = 8;
            this.BangEventColumn.Name = "BangEventColumn";
            this.BangEventColumn.ReadOnly = true;
            this.BangEventColumn.Visible = false;
            this.BangEventColumn.Width = 150;
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            this.dataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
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
            this.dataGridView.GridColor = System.Drawing.Color.White;
            this.dataGridView.Location = new System.Drawing.Point(3, 298);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.RowHeadersWidth = 62;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Size = new System.Drawing.Size(517, 348);
            this.dataGridView.TabIndex = 273;
            this.dataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.dataGridView1_CellValueNeeded);
            this.dataGridView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
            this.dataGridView.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyUp);
            // 
            // BietDanhColumn
            // 
            this.BietDanhColumn.HeaderText = "Biệt danh";
            this.BietDanhColumn.MinimumWidth = 8;
            this.BietDanhColumn.Name = "BietDanhColumn";
            this.BietDanhColumn.ReadOnly = true;
            this.BietDanhColumn.Visible = false;
            this.BietDanhColumn.Width = 220;
            // 
            // VuViecColumn
            // 
            this.VuViecColumn.HeaderText = "Vụ việc";
            this.VuViecColumn.MinimumWidth = 8;
            this.VuViecColumn.Name = "VuViecColumn";
            this.VuViecColumn.ReadOnly = true;
            this.VuViecColumn.Visible = false;
            this.VuViecColumn.Width = 150;
            // 
            // DonViCanCanhBaoColumn
            // 
            this.DonViCanCanhBaoColumn.HeaderText = "Đơn vị cần cảnh báo";
            this.DonViCanCanhBaoColumn.MinimumWidth = 8;
            this.DonViCanCanhBaoColumn.Name = "DonViCanCanhBaoColumn";
            this.DonViCanCanhBaoColumn.ReadOnly = true;
            this.DonViCanCanhBaoColumn.Visible = false;
            this.DonViCanCanhBaoColumn.Width = 200;
            // 
            // MaKhongMoCuaColumn
            // 
            this.MaKhongMoCuaColumn.HeaderText = "Mã không mở cửa";
            this.MaKhongMoCuaColumn.MinimumWidth = 8;
            this.MaKhongMoCuaColumn.Name = "MaKhongMoCuaColumn";
            this.MaKhongMoCuaColumn.ReadOnly = true;
            this.MaKhongMoCuaColumn.Visible = false;
            this.MaKhongMoCuaColumn.Width = 150;
            // 
            // TrangThaiColumn
            // 
            this.TrangThaiColumn.HeaderText = "Trạng thái xử lý";
            this.TrangThaiColumn.Name = "TrangThaiColumn";
            this.TrangThaiColumn.ReadOnly = true;
            this.TrangThaiColumn.Width = 90;
            // 
            // GhiChuXuLyColumn
            // 
            this.GhiChuXuLyColumn.HeaderText = "Ghi chú xử lý";
            this.GhiChuXuLyColumn.Name = "GhiChuXuLyColumn";
            this.GhiChuXuLyColumn.ReadOnly = true;
            this.GhiChuXuLyColumn.Width = 200;
            // 
            // NguoiXuLyColumn
            // 
            this.NguoiXuLyColumn.HeaderText = "Người xử lý";
            this.NguoiXuLyColumn.Name = "NguoiXuLyColumn";
            this.NguoiXuLyColumn.ReadOnly = true;
            this.NguoiXuLyColumn.Width = 150;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmiCopyAnh,
            this.cmiXoaDuLieu,
            this.cmiXacNhanXuLy});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(181, 92);
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "JPEG files (*.jpg)|*.jpg|All files (*.*)|*.*";
            this.saveFileDialog1.Title = "Địa chỉ lưu";
            // 
            // timkiemWorker
            // 
            this.timkiemWorker.WorkerReportsProgress = true;
            this.timkiemWorker.WorkerSupportsCancellation = true;
            this.timkiemWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.timkiemWorker_DoWork);
            this.timkiemWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.timkiemWorker_RunWorkerCompleted);
            // 
            // frmBCAnNinh
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.lblDieuKienTimKiem);
            this.Controls.Add(this.lblNgayGio);
            this.Controls.Add(this.picLoading);
            this.Controls.Add(this.toolStripPaging);
            this.Controls.Add(this.btnCopyAnhGoc);
            this.Controls.Add(this.btnCopyAnh);
            this.Controls.Add(this.btnBatZoom);
            this.Controls.Add(this.panelViewAnh);
            this.Controls.Add(this.btnXemVideo);
            this.Controls.Add(this.dataGridView);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "frmBCAnNinh";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " BÁO CÁO AN NINH";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBCAnNinh_FormClosing);
            this.Load += new System.EventHandler(this.frmBaoCaoAN_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDoTinCay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picObject)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).EndInit();
            this.toolStripPaging.ResumeLayout(false);
            this.toolStripPaging.PerformLayout();
            this.panelXemAnh.ResumeLayout(false);
            this.panelViewAnh.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStripMenuItem cmiXoaDuLieu;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbxKiemDuyet;
        private System.Windows.Forms.NumericUpDown numDoTinCay;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox picObject;
        private System.Windows.Forms.ComboBox cbxLoaiBaoCao;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.ComboBox cbxCamera;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnXuatExcell;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.DateTimePicker dtpTimeFrom;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbxSapXep;
        private System.Windows.Forms.Label labelTo;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.Label labelFrom;
        private System.Windows.Forms.DateTimePicker dtpTimeTo;
        private System.Windows.Forms.CheckBox chkDuLieuLuuTam;
        private System.Windows.Forms.Label lblDieuKienTimKiem;
        private System.Windows.Forms.Label lblNgayGio;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.PictureBox picLoading;
        private System.Windows.Forms.PictureBox picAnh;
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
        private System.Windows.Forms.Panel panelXemAnh;
        private CefSharp.WinForms.ChromiumWebBrowser chromiumWebBrowser1;
        private System.Windows.Forms.Button btnCopyAnhGoc;
        private System.Windows.Forms.Button btnCopyAnh;
        private System.Windows.Forms.Button btnBatZoom;
        private System.Windows.Forms.Panel panelViewAnh;
        private System.Windows.Forms.ToolStripMenuItem cmiXacNhanXuLy;
        private System.Windows.Forms.Button btnXemVideo;
        private System.Windows.Forms.ToolStripMenuItem cmiCopyAnh;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDEventColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConfidenceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenNhanVienColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenCameraColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn BangEventColumn;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn BietDanhColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VuViecColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DonViCanCanhBaoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaKhongMoCuaColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TrangThaiColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn GhiChuXuLyColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn NguoiXuLyColumn;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.ComponentModel.BackgroundWorker timkiemWorker;
    }
}