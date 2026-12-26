namespace STM_KhaiThac_AnNinh.Forms.Analysis
{
    partial class frmBaoCaoTongHop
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
            this.toolStrip1 = new System.Windows.Forms.Panel();
            this.btnRefresh = new STM_KhaiThac_AnNinh.Controls.Common.RoundButton();
            this.btnExport = new STM_KhaiThac_AnNinh.Controls.Common.RoundButton();
            this.btnPrintPreview = new STM_KhaiThac_AnNinh.Controls.Common.RoundButton();
            this.groupBox1 = new System.Windows.Forms.Panel();
            this.hdr_groupBox1 = new System.Windows.Forms.Label();
            this.line_groupBox1 = new System.Windows.Forms.Panel();
            this.panelMonth = new System.Windows.Forms.Panel();
            this.labelThang = new System.Windows.Forms.Label();
            this.cbxMonth_Year = new System.Windows.Forms.ComboBox();
            this.labelMonth_Year = new System.Windows.Forms.Label();
            this.cbxMonth = new System.Windows.Forms.ComboBox();
            this.label23 = new System.Windows.Forms.Label();
            this.txtTenNhanVienTimKiem = new System.Windows.Forms.TextBox();
            this.btnCanBo = new System.Windows.Forms.Button();
            this.cbxPhongBan = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpCa1To = new System.Windows.Forms.DateTimePicker();
            this.dtpCa1From = new System.Windows.Forms.DateTimePicker();
            this.label60 = new System.Windows.Forms.Label();
            this.label58 = new System.Windows.Forms.Label();
            this.label54 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cbxBaoCao = new System.Windows.Forms.ComboBox();
            this.btnRunReport = new System.Windows.Forms.Button();
            this.panelKhoangThoiGian = new System.Windows.Forms.Panel();
            this.dtpTimeTo = new System.Windows.Forms.DateTimePicker();
            this.label21 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTimeFrom = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.cbxThoiGian = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ColumnStt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnHoVaTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnDiaChi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColummNgay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnGioDen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnGioVe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnTongThoiGian = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnDiMuon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnVeSom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panelMonth.SuspendLayout();
            this.panelKhoangThoiGian.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.White;
            this.toolStrip1.Controls.Add(this.btnRefresh);
            this.toolStrip1.Controls.Add(this.btnExport);
            this.toolStrip1.Controls.Add(this.btnPrintPreview);
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1264, 44);
            this.toolStrip1.TabIndex = 44;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnRefresh.IconChar = FontAwesome.Sharp.IconChar.ArrowsRotate;
            this.btnRefresh.IconColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnRefresh.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnRefresh.IconSize = 16;
            this.btnRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRefresh.Padding = new System.Windows.Forms.Padding(8, 0, 6, 0);
            this.btnRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnRefresh.Location = new System.Drawing.Point(12, 7);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 30);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Nạp lại";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.White;
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.Enabled = false;
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnExport.IconChar = FontAwesome.Sharp.IconChar.FileExcel;
            this.btnExport.IconColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnExport.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnExport.IconSize = 16;
            this.btnExport.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExport.Padding = new System.Windows.Forms.Padding(8, 0, 6, 0);
            this.btnExport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExport.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnExport.Location = new System.Drawing.Point(142, 7);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(120, 30);
            this.btnExport.TabIndex = 12;
            this.btnExport.Text = "Xuất Excel";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnPrintPreview
            // 
            this.btnPrintPreview.BackColor = System.Drawing.Color.White;
            this.btnPrintPreview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintPreview.Enabled = false;
            this.btnPrintPreview.FlatAppearance.BorderSize = 0;
            this.btnPrintPreview.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnPrintPreview.IconChar = FontAwesome.Sharp.IconChar.Print;
            this.btnPrintPreview.IconColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnPrintPreview.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnPrintPreview.IconSize = 16;
            this.btnPrintPreview.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPrintPreview.Padding = new System.Windows.Forms.Padding(8, 0, 6, 0);
            this.btnPrintPreview.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPrintPreview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintPreview.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnPrintPreview.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnPrintPreview.Location = new System.Drawing.Point(272, 7);
            this.btnPrintPreview.Name = "btnPrintPreview";
            this.btnPrintPreview.Size = new System.Drawing.Size(130, 30);
            this.btnPrintPreview.TabIndex = 24;
            this.btnPrintPreview.Text = "In danh sách";
            this.btnPrintPreview.UseVisualStyleBackColor = false;
            this.btnPrintPreview.Click += new System.EventHandler(this.btnPrintPreview_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.panelMonth);
            this.groupBox1.Controls.Add(this.label23);
            this.groupBox1.Controls.Add(this.txtTenNhanVienTimKiem);
            this.groupBox1.Controls.Add(this.btnCanBo);
            this.groupBox1.Controls.Add(this.cbxPhongBan);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.dtpCa1To);
            this.groupBox1.Controls.Add(this.dtpCa1From);
            this.groupBox1.Controls.Add(this.label60);
            this.groupBox1.Controls.Add(this.label58);
            this.groupBox1.Controls.Add(this.label54);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.cbxBaoCao);
            this.groupBox1.Controls.Add(this.btnRunReport);
            this.groupBox1.Controls.Add(this.panelKhoangThoiGian);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.cbxThoiGian);
            this.groupBox1.Location = new System.Drawing.Point(12, 52);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.groupBox1.Controls.Add(this.hdr_groupBox1);
            this.groupBox1.Controls.Add(this.line_groupBox1);
            this.groupBox1.Size = new System.Drawing.Size(1240, 122);
            this.groupBox1.TabIndex = 45;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Điều kiện tìm kiếm";
            // 
            // panelMonth
            // 
            this.panelMonth.Controls.Add(this.labelThang);
            this.panelMonth.Controls.Add(this.cbxMonth_Year);
            this.panelMonth.Controls.Add(this.labelMonth_Year);
            this.panelMonth.Controls.Add(this.cbxMonth);
            this.panelMonth.Location = new System.Drawing.Point(28, 59);
            this.panelMonth.Name = "panelMonth";
            this.panelMonth.Size = new System.Drawing.Size(179, 57);
            this.panelMonth.TabIndex = 129;
            this.panelMonth.Visible = false;
            // 
            // labelThang
            // 
            this.labelThang.AutoSize = true;
            this.labelThang.ForeColor = System.Drawing.Color.Black;
            this.labelThang.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelThang.Location = new System.Drawing.Point(2, 6);
            this.labelThang.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelThang.Name = "labelThang";
            this.labelThang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelThang.Size = new System.Drawing.Size(48, 16);
            this.labelThang.TabIndex = 122;
            this.labelThang.Text = "Tháng";
            // 
            // cbxMonth_Year
            // 
            this.cbxMonth_Year.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxMonth_Year.FormattingEnabled = true;
            this.cbxMonth_Year.Location = new System.Drawing.Point(52, 31);
            this.cbxMonth_Year.Margin = new System.Windows.Forms.Padding(4);
            this.cbxMonth_Year.Name = "cbxMonth_Year";
            this.cbxMonth_Year.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbxMonth_Year.Size = new System.Drawing.Size(106, 24);
            this.cbxMonth_Year.TabIndex = 121;
            // 
            // labelMonth_Year
            // 
            this.labelMonth_Year.AutoSize = true;
            this.labelMonth_Year.ForeColor = System.Drawing.Color.Black;
            this.labelMonth_Year.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelMonth_Year.Location = new System.Drawing.Point(14, 34);
            this.labelMonth_Year.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelMonth_Year.Name = "labelMonth_Year";
            this.labelMonth_Year.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelMonth_Year.Size = new System.Drawing.Size(35, 16);
            this.labelMonth_Year.TabIndex = 120;
            this.labelMonth_Year.Text = "Năm";
            // 
            // cbxMonth
            // 
            this.cbxMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxMonth.FormattingEnabled = true;
            this.cbxMonth.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.cbxMonth.Location = new System.Drawing.Point(52, 2);
            this.cbxMonth.Margin = new System.Windows.Forms.Padding(4);
            this.cbxMonth.Name = "cbxMonth";
            this.cbxMonth.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbxMonth.Size = new System.Drawing.Size(106, 24);
            this.cbxMonth.TabIndex = 117;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label23.Location = new System.Drawing.Point(307, 66);
            this.label23.Name = "label23";
            this.label23.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label23.Size = new System.Drawing.Size(70, 16);
            this.label23.TabIndex = 234;
            this.label23.Text = "Nhân viên";
            // 
            // txtTenNhanVienTimKiem
            // 
            this.txtTenNhanVienTimKiem.Location = new System.Drawing.Point(379, 62);
            this.txtTenNhanVienTimKiem.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtTenNhanVienTimKiem.Name = "txtTenNhanVienTimKiem";
            this.txtTenNhanVienTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTenNhanVienTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtTenNhanVienTimKiem.ReadOnly = true;
            this.txtTenNhanVienTimKiem.Size = new System.Drawing.Size(190, 23);
            this.txtTenNhanVienTimKiem.TabIndex = 233;
            this.txtTenNhanVienTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // 
            // btnCanBo
            // 
            this.btnCanBo.Location = new System.Drawing.Point(573, 62);
            this.btnCanBo.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnCanBo.Name = "btnCanBo";
            this.btnCanBo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCanBo.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnCanBo.UseVisualStyleBackColor = true;
            this.btnCanBo.Size = new System.Drawing.Size(30, 23);
            this.btnCanBo.TabIndex = 235;
            this.btnCanBo.Text = "...";
            this.btnCanBo.Click += new System.EventHandler(this.btnCanBo_Click);
            this.btnCanBo.BackColor = System.Drawing.Color.White;
            this.btnCanBo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCanBo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnCanBo.FlatAppearance.BorderSize = 1;
            this.btnCanBo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnCanBo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCanBo.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnCanBo.Font = new System.Drawing.Font("Segoe UI", 9F);
            // 
            // cbxPhongBan
            // 
            this.cbxPhongBan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxPhongBan.FormattingEnabled = true;
            this.cbxPhongBan.Items.AddRange(new object[] {
            "Tất cả"});
            this.cbxPhongBan.Location = new System.Drawing.Point(379, 30);
            this.cbxPhongBan.Name = "cbxPhongBan";
            this.cbxPhongBan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbxPhongBan.Size = new System.Drawing.Size(190, 24);
            this.cbxPhongBan.TabIndex = 232;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(301, 32);
            this.label1.Name = "label1";
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.Size = new System.Drawing.Size(76, 16);
            this.label1.TabIndex = 231;
            this.label1.Text = "Phòng ban";
            // 
            // dtpCa1To
            // 
            this.dtpCa1To.CustomFormat = "HH:mm";
            this.dtpCa1To.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCa1To.Location = new System.Drawing.Point(1033, 60);
            this.dtpCa1To.Name = "dtpCa1To";
            this.dtpCa1To.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpCa1To.ShowUpDown = true;
            this.dtpCa1To.Size = new System.Drawing.Size(55, 23);
            this.dtpCa1To.TabIndex = 167;
            this.dtpCa1To.Value = new System.DateTime(2012, 11, 19, 17, 30, 0, 0);
            // 
            // dtpCa1From
            // 
            this.dtpCa1From.CustomFormat = "HH:mm";
            this.dtpCa1From.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCa1From.Location = new System.Drawing.Point(910, 60);
            this.dtpCa1From.Name = "dtpCa1From";
            this.dtpCa1From.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpCa1From.ShowUpDown = true;
            this.dtpCa1From.Size = new System.Drawing.Size(55, 23);
            this.dtpCa1From.TabIndex = 166;
            this.dtpCa1From.Value = new System.DateTime(2012, 11, 19, 8, 0, 0, 0);
            // 
            // label60
            // 
            this.label60.AutoSize = true;
            this.label60.ForeColor = System.Drawing.Color.Black;
            this.label60.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label60.Location = new System.Drawing.Point(971, 64);
            this.label60.Name = "label60";
            this.label60.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label60.Size = new System.Drawing.Size(63, 16);
            this.label60.TabIndex = 165;
            this.label60.Text = "Kết thúc:";
            // 
            // label58
            // 
            this.label58.AutoSize = true;
            this.label58.ForeColor = System.Drawing.Color.Black;
            this.label58.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label58.Location = new System.Drawing.Point(847, 64);
            this.label58.Name = "label58";
            this.label58.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label58.Size = new System.Drawing.Size(60, 16);
            this.label58.TabIndex = 163;
            this.label58.Text = "Bắt đầu:";
            // 
            // label54
            // 
            this.label54.AutoSize = true;
            this.label54.ForeColor = System.Drawing.Color.Black;
            this.label54.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label54.Location = new System.Drawing.Point(739, 64);
            this.label54.Name = "label54";
            this.label54.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label54.Size = new System.Drawing.Size(105, 16);
            this.label54.TabIndex = 164;
            this.label54.Text = "Giờ hành chính";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(683, 33);
            this.label6.Name = "label6";
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label6.Size = new System.Drawing.Size(63, 16);
            this.label6.TabIndex = 162;
            this.label6.Text = "Báo cáo:";
            // 
            // cbxBaoCao
            // 
            this.cbxBaoCao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxBaoCao.FormattingEnabled = true;
            this.cbxBaoCao.Items.AddRange(new object[] {
            "----- Tất cả -----",
            "Đi muộn",
            "Về sớm",
            "Đi muộn + Về sớm"});
            this.cbxBaoCao.Location = new System.Drawing.Point(748, 30);
            this.cbxBaoCao.Name = "cbxBaoCao";
            this.cbxBaoCao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbxBaoCao.Size = new System.Drawing.Size(340, 24);
            this.cbxBaoCao.TabIndex = 161;
            // 
            // btnRunReport
            // 
            this.btnRunReport.Location = new System.Drawing.Point(1108, 62);
            this.btnRunReport.Name = "btnRunReport";
            this.btnRunReport.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRunReport.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnRunReport.UseVisualStyleBackColor = true;
            this.btnRunReport.Size = new System.Drawing.Size(132, 56);
            this.btnRunReport.TabIndex = 130;
            this.btnRunReport.Text = "Tìm kiếm";
            this.btnRunReport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRunReport.Click += new System.EventHandler(this.btnRunReport_Click);
            this.btnRunReport.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnRunReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRunReport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnRunReport.FlatAppearance.BorderSize = 1;
            this.btnRunReport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 98, 196);
            this.btnRunReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRunReport.ForeColor = System.Drawing.Color.White;
            this.btnRunReport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            // 
            // panelKhoangThoiGian
            // 
            this.panelKhoangThoiGian.Controls.Add(this.dtpTimeTo);
            this.panelKhoangThoiGian.Controls.Add(this.label21);
            this.panelKhoangThoiGian.Controls.Add(this.label20);
            this.panelKhoangThoiGian.Controls.Add(this.dtpDateTo);
            this.panelKhoangThoiGian.Controls.Add(this.dtpDateFrom);
            this.panelKhoangThoiGian.Controls.Add(this.dtpTimeFrom);
            this.panelKhoangThoiGian.Location = new System.Drawing.Point(30, 59);
            this.panelKhoangThoiGian.Name = "panelKhoangThoiGian";
            this.panelKhoangThoiGian.Size = new System.Drawing.Size(240, 57);
            this.panelKhoangThoiGian.TabIndex = 128;
            // 
            // dtpTimeTo
            // 
            this.dtpTimeTo.CustomFormat = "HH:mm:ss";
            this.dtpTimeTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeTo.Location = new System.Drawing.Point(160, 30);
            this.dtpTimeTo.Name = "dtpTimeTo";
            this.dtpTimeTo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpTimeTo.ShowUpDown = true;
            this.dtpTimeTo.Size = new System.Drawing.Size(79, 23);
            this.dtpTimeTo.TabIndex = 74;
            this.dtpTimeTo.Value = new System.DateTime(2011, 12, 31, 23, 59, 59, 0);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.ForeColor = System.Drawing.Color.Black;
            this.label21.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label21.Location = new System.Drawing.Point(24, 7);
            this.label21.Name = "label21";
            this.label21.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label21.Size = new System.Drawing.Size(25, 16);
            this.label21.TabIndex = 67;
            this.label21.Text = "Từ";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.ForeColor = System.Drawing.Color.Black;
            this.label20.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label20.Location = new System.Drawing.Point(17, 33);
            this.label20.Name = "label20";
            this.label20.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label20.Size = new System.Drawing.Size(31, 16);
            this.label20.TabIndex = 69;
            this.label20.Text = "đến";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "dd/MM/yyyy";
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(51, 30);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDateTo.Size = new System.Drawing.Size(106, 23);
            this.dtpDateTo.TabIndex = 70;
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "dd/MM/yyyy";
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(51, 3);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDateFrom.Size = new System.Drawing.Size(106, 23);
            this.dtpDateFrom.TabIndex = 68;
            // 
            // dtpTimeFrom
            // 
            this.dtpTimeFrom.CustomFormat = "HH:mm:ss";
            this.dtpTimeFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeFrom.Location = new System.Drawing.Point(160, 3);
            this.dtpTimeFrom.Name = "dtpTimeFrom";
            this.dtpTimeFrom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpTimeFrom.ShowUpDown = true;
            this.dtpTimeFrom.Size = new System.Drawing.Size(79, 23);
            this.dtpTimeFrom.TabIndex = 71;
            this.dtpTimeFrom.Value = new System.DateTime(2010, 8, 2, 0, 0, 0, 0);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(11, 33);
            this.label5.Name = "label5";
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label5.Size = new System.Drawing.Size(67, 16);
            this.label5.TabIndex = 127;
            this.label5.Text = "Thời gian";
            // 
            // cbxThoiGian
            // 
            this.cbxThoiGian.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxThoiGian.FormattingEnabled = true;
            this.cbxThoiGian.Items.AddRange(new object[] {
            "Khoảng thời gian",
            "Tháng"});
            this.cbxThoiGian.Location = new System.Drawing.Point(80, 30);
            this.cbxThoiGian.Name = "cbxThoiGian";
            this.cbxThoiGian.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbxThoiGian.Size = new System.Drawing.Size(189, 24);
            this.cbxThoiGian.TabIndex = 126;
            this.cbxThoiGian.SelectedIndexChanged += new System.EventHandler(this.cbxThoiGian_SelectedIndexChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnStt,
            this.ColumnHoVaTen,
            this.ColumnDiaChi,
            this.ColummNgay,
            this.ColumnGioDen,
            this.ColumnGioVe,
            this.ColumnTongThoiGian,
            this.ColumnDiMuon,
            this.ColumnVeSom});
            this.dataGridView1.Location = new System.Drawing.Point(12, 180);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dataGridView1.ColumnHeadersHeight = 32;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1240, 489);
            this.dataGridView1.TabIndex = 46;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.dataGridView1.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(236, 242, 250);
            this.dataGridView1.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dataGridView1.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.dataGridView1.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(51, 153, 255);
            this.dataGridView1.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridView1.RowTemplate.Height = 32;
            // 
            // ColumnStt
            // 
            this.ColumnStt.HeaderText = "Stt";
            this.ColumnStt.Name = "ColumnStt";
            this.ColumnStt.ReadOnly = true;
            this.ColumnStt.Width = 60;
            // 
            // ColumnHoVaTen
            // 
            this.ColumnHoVaTen.HeaderText = "Họ và tên";
            this.ColumnHoVaTen.Name = "ColumnHoVaTen";
            this.ColumnHoVaTen.ReadOnly = true;
            this.ColumnHoVaTen.Width = 200;
            // 
            // ColumnDiaChi
            // 
            this.ColumnDiaChi.HeaderText = "Địa chỉ";
            this.ColumnDiaChi.Name = "ColumnDiaChi";
            this.ColumnDiaChi.ReadOnly = true;
            this.ColumnDiaChi.Width = 250;
            // 
            // ColummNgay
            // 
            this.ColummNgay.HeaderText = "Ngày";
            this.ColummNgay.Name = "ColummNgay";
            this.ColummNgay.ReadOnly = true;
            // 
            // ColumnGioDen
            // 
            this.ColumnGioDen.HeaderText = "Giờ đến";
            this.ColumnGioDen.Name = "ColumnGioDen";
            this.ColumnGioDen.ReadOnly = true;
            // 
            // ColumnGioVe
            // 
            this.ColumnGioVe.HeaderText = "Giờ về";
            this.ColumnGioVe.Name = "ColumnGioVe";
            this.ColumnGioVe.ReadOnly = true;
            // 
            // ColumnTongThoiGian
            // 
            this.ColumnTongThoiGian.HeaderText = "Tổng thời gian";
            this.ColumnTongThoiGian.Name = "ColumnTongThoiGian";
            this.ColumnTongThoiGian.ReadOnly = true;
            // 
            // ColumnDiMuon
            // 
            this.ColumnDiMuon.HeaderText = "Đi muộn";
            this.ColumnDiMuon.Name = "ColumnDiMuon";
            this.ColumnDiMuon.ReadOnly = true;
            // 
            // ColumnVeSom
            // 
            this.ColumnVeSom.HeaderText = "Về sớm";
            this.ColumnVeSom.Name = "ColumnVeSom";
            this.ColumnVeSom.ReadOnly = true;
            //
            // hdr_groupBox1
            //
            this.hdr_groupBox1.AutoSize = true;
            this.hdr_groupBox1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.hdr_groupBox1.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.hdr_groupBox1.Location = new System.Drawing.Point(3, 0);
            this.hdr_groupBox1.Name = "hdr_groupBox1";
            this.hdr_groupBox1.Text = this.groupBox1.Text;
            //
            // line_groupBox1
            //
            this.line_groupBox1.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.line_groupBox1.Location = new System.Drawing.Point(6, 17);
            this.line_groupBox1.Name = "line_groupBox1";
            this.line_groupBox1.Size = new System.Drawing.Size(1228, 1);
            // 
            // frmBaoCaoTongHop
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.toolStrip1);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmBaoCaoTongHop";
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BackColor = System.Drawing.Color.White;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo tổng hợp";
            this.Load += new System.EventHandler(this.frmBaoCaoTongHop_Load);
            this.toolStrip1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panelMonth.ResumeLayout(false);
            this.panelMonth.PerformLayout();
            this.panelKhoangThoiGian.ResumeLayout(false);
            this.panelKhoangThoiGian.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label hdr_groupBox1;
        private System.Windows.Forms.Panel line_groupBox1;

        private System.Windows.Forms.Panel toolStrip1;
        private STM_KhaiThac_AnNinh.Controls.Common.RoundButton btnRefresh;
        private STM_KhaiThac_AnNinh.Controls.Common.RoundButton btnExport;
        private STM_KhaiThac_AnNinh.Controls.Common.RoundButton btnPrintPreview;
        private System.Windows.Forms.Panel groupBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panelMonth;
        private System.Windows.Forms.Label labelThang;
        private System.Windows.Forms.ComboBox cbxMonth_Year;
        private System.Windows.Forms.Label labelMonth_Year;
        private System.Windows.Forms.ComboBox cbxMonth;
        private System.Windows.Forms.Panel panelKhoangThoiGian;
        private System.Windows.Forms.DateTimePicker dtpTimeTo;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.DateTimePicker dtpTimeFrom;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbxThoiGian;
        private System.Windows.Forms.Button btnRunReport;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnStt;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnHoVaTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnDiaChi;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColummNgay;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnGioDen;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnGioVe;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnTongThoiGian;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnDiMuon;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnVeSom;
        private System.Windows.Forms.DateTimePicker dtpCa1To;
        private System.Windows.Forms.DateTimePicker dtpCa1From;
        private System.Windows.Forms.Label label60;
        private System.Windows.Forms.Label label58;
        private System.Windows.Forms.Label label54;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbxBaoCao;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtTenNhanVienTimKiem;
        private System.Windows.Forms.Button btnCanBo;
        private System.Windows.Forms.ComboBox cbxPhongBan;
        private System.Windows.Forms.Label label1;
    }
}