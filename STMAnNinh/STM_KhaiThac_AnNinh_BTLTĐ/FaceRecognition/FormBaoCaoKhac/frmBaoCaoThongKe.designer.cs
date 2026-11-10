namespace STM_KhaiThac_AnNinh
{
    partial class frmBaoCaoThongKe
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaoCaoThongKe));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.btnExport = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.btnPrintPreview = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.cartesianChart1 = new LiveCharts.WinForms.CartesianChart();
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.panelTacVu = new System.Windows.Forms.Panel();
            this.radThongKeTheoLuuLuong = new System.Windows.Forms.RadioButton();
            this.radThongKeTheoSoLuong = new System.Windows.Forms.RadioButton();
            this.cbxLoaiBaoCao = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtBienSo = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cbxXeTinh = new System.Windows.Forms.ComboBox();
            this.dtpTimeTo = new System.Windows.Forms.DateTimePicker();
            this.label10 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.dtpTimeFrom = new System.Windows.Forms.DateTimePicker();
            this.btnRunReport = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.labelDateFrom = new System.Windows.Forms.Label();
            this.labelDateTo = new System.Windows.Forms.Label();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.STT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Ngay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.XeMayColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OtoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TongXeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KhuonMatColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DamDongColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timkiemWorker = new System.ComponentModel.BackgroundWorker();
            this.toolStrip2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            this.panelTacVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStrip2
            // 
            this.toolStrip2.BackColor = System.Drawing.Color.Silver;
            this.toolStrip2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnExport,
            this.toolStripSeparator3,
            this.btnPrintPreview,
            this.toolStripSeparator5});
            this.toolStrip2.Location = new System.Drawing.Point(0, 0);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.Size = new System.Drawing.Size(1264, 26);
            this.toolStrip2.TabIndex = 1;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // btnExport
            // 
            this.btnExport.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExport.Image = ((System.Drawing.Image)(resources.GetObject("btnExport.Image")));
            this.btnExport.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(164, 23);
            this.btnExport.Text = "KẾT XUẤT EXCEL";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 26);
            // 
            // btnPrintPreview
            // 
            this.btnPrintPreview.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintPreview.Image = ((System.Drawing.Image)(resources.GetObject("btnPrintPreview.Image")));
            this.btnPrintPreview.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnPrintPreview.Name = "btnPrintPreview";
            this.btnPrintPreview.Size = new System.Drawing.Size(145, 23);
            this.btnPrintPreview.Text = "IN DANH SÁCH";
            this.btnPrintPreview.Click += new System.EventHandler(this.btnPrintPreview_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 26);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.cartesianChart1);
            this.panel1.Controls.Add(this.picLoading);
            this.panel1.Controls.Add(this.panelTacVu);
            this.panel1.Controls.Add(this.dataGridView);
            this.panel1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(0, 26);
            this.panel1.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1264, 652);
            this.panel1.TabIndex = 56;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(354, 4);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(906, 36);
            this.label1.TabIndex = 202;
            this.label1.Text = "KẾT QUẢ THỐNG KÊ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cartesianChart1
            // 
            this.cartesianChart1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cartesianChart1.Location = new System.Drawing.Point(1127, 46);
            this.cartesianChart1.Name = "cartesianChart1";
            this.cartesianChart1.Size = new System.Drawing.Size(133, 600);
            this.cartesianChart1.TabIndex = 201;
            this.cartesianChart1.Text = "cartesianChart1";
            // 
            // picLoading
            // 
            this.picLoading.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoading.Location = new System.Drawing.Point(726, 256);
            this.picLoading.Name = "picLoading";
            this.picLoading.Size = new System.Drawing.Size(130, 130);
            this.picLoading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLoading.TabIndex = 127;
            this.picLoading.TabStop = false;
            this.picLoading.Visible = false;
            // 
            // panelTacVu
            // 
            this.panelTacVu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.panelTacVu.BackColor = System.Drawing.Color.Transparent;
            this.panelTacVu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTacVu.Controls.Add(this.radThongKeTheoLuuLuong);
            this.panelTacVu.Controls.Add(this.radThongKeTheoSoLuong);
            this.panelTacVu.Controls.Add(this.cbxLoaiBaoCao);
            this.panelTacVu.Controls.Add(this.label2);
            this.panelTacVu.Controls.Add(this.cbxCamera);
            this.panelTacVu.Controls.Add(this.label7);
            this.panelTacVu.Controls.Add(this.label6);
            this.panelTacVu.Controls.Add(this.txtBienSo);
            this.panelTacVu.Controls.Add(this.label11);
            this.panelTacVu.Controls.Add(this.cbxXeTinh);
            this.panelTacVu.Controls.Add(this.dtpTimeTo);
            this.panelTacVu.Controls.Add(this.label10);
            this.panelTacVu.Controls.Add(this.label13);
            this.panelTacVu.Controls.Add(this.dtpTimeFrom);
            this.panelTacVu.Controls.Add(this.btnRunReport);
            this.panelTacVu.Controls.Add(this.label9);
            this.panelTacVu.Controls.Add(this.dtpDateTo);
            this.panelTacVu.Controls.Add(this.labelDateFrom);
            this.panelTacVu.Controls.Add(this.labelDateTo);
            this.panelTacVu.Controls.Add(this.dtpDateFrom);
            this.panelTacVu.Location = new System.Drawing.Point(3, 3);
            this.panelTacVu.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panelTacVu.Name = "panelTacVu";
            this.panelTacVu.Size = new System.Drawing.Size(343, 643);
            this.panelTacVu.TabIndex = 106;
            // 
            // radThongKeTheoLuuLuong
            // 
            this.radThongKeTheoLuuLuong.AutoSize = true;
            this.radThongKeTheoLuuLuong.Font = new System.Drawing.Font("Arial", 12F);
            this.radThongKeTheoLuuLuong.Location = new System.Drawing.Point(72, 68);
            this.radThongKeTheoLuuLuong.Name = "radThongKeTheoLuuLuong";
            this.radThongKeTheoLuuLuong.Size = new System.Drawing.Size(196, 22);
            this.radThongKeTheoLuuLuong.TabIndex = 254;
            this.radThongKeTheoLuuLuong.Text = "Thống kê theo lưu lượng";
            this.radThongKeTheoLuuLuong.UseVisualStyleBackColor = true;
            // 
            // radThongKeTheoSoLuong
            // 
            this.radThongKeTheoSoLuong.AutoSize = true;
            this.radThongKeTheoSoLuong.Checked = true;
            this.radThongKeTheoSoLuong.Font = new System.Drawing.Font("Arial", 12F);
            this.radThongKeTheoSoLuong.Location = new System.Drawing.Point(72, 42);
            this.radThongKeTheoSoLuong.Name = "radThongKeTheoSoLuong";
            this.radThongKeTheoSoLuong.Size = new System.Drawing.Size(191, 22);
            this.radThongKeTheoSoLuong.TabIndex = 253;
            this.radThongKeTheoSoLuong.TabStop = true;
            this.radThongKeTheoSoLuong.Text = "Thống kê theo số lượng";
            this.radThongKeTheoSoLuong.UseVisualStyleBackColor = true;
            // 
            // cbxLoaiBaoCao
            // 
            this.cbxLoaiBaoCao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLoaiBaoCao.Font = new System.Drawing.Font("Arial", 10F);
            this.cbxLoaiBaoCao.FormattingEnabled = true;
            this.cbxLoaiBaoCao.Items.AddRange(new object[] {
            "Tất cả",
            "Khuôn mặt",
            "Biển số",
            "Đám đông"});
            this.cbxLoaiBaoCao.Location = new System.Drawing.Point(72, 164);
            this.cbxLoaiBaoCao.Name = "cbxLoaiBaoCao";
            this.cbxLoaiBaoCao.Size = new System.Drawing.Size(259, 24);
            this.cbxLoaiBaoCao.TabIndex = 252;
            this.cbxLoaiBaoCao.SelectedIndexChanged += new System.EventHandler(this.cbxLoaiBaoCao_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 10F);
            this.label2.Location = new System.Drawing.Point(9, 168);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 16);
            this.label2.TabIndex = 251;
            this.label2.Text = "Báo cáo";
            // 
            // cbxCamera
            // 
            this.cbxCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCamera.Font = new System.Drawing.Font("Arial", 12F);
            this.cbxCamera.FormattingEnabled = true;
            this.cbxCamera.Items.AddRange(new object[] {
            "Tất cả"});
            this.cbxCamera.Location = new System.Drawing.Point(72, 258);
            this.cbxCamera.Name = "cbxCamera";
            this.cbxCamera.Size = new System.Drawing.Size(259, 26);
            this.cbxCamera.TabIndex = 250;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 12F);
            this.label7.Location = new System.Drawing.Point(5, 261);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(65, 18);
            this.label7.TabIndex = 249;
            this.label7.Text = "Camera";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 10F);
            this.label6.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label6.Location = new System.Drawing.Point(16, 199);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(54, 16);
            this.label6.TabIndex = 248;
            this.label6.Text = "Biển số";
            // 
            // txtBienSo
            // 
            this.txtBienSo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtBienSo.Font = new System.Drawing.Font("Arial", 12F);
            this.txtBienSo.Location = new System.Drawing.Point(72, 194);
            this.txtBienSo.Name = "txtBienSo";
            this.txtBienSo.Size = new System.Drawing.Size(259, 26);
            this.txtBienSo.TabIndex = 247;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(13, 230);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(56, 18);
            this.label11.TabIndex = 182;
            this.label11.Text = "Xe tỉnh";
            // 
            // cbxXeTinh
            // 
            this.cbxXeTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxXeTinh.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxXeTinh.FormattingEnabled = true;
            this.cbxXeTinh.Items.AddRange(new object[] {
            "Tất cả",
            "Thái Bình",
            "Tỉnh Khác"});
            this.cbxXeTinh.Location = new System.Drawing.Point(72, 226);
            this.cbxXeTinh.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cbxXeTinh.Name = "cbxXeTinh";
            this.cbxXeTinh.Size = new System.Drawing.Size(259, 26);
            this.cbxXeTinh.TabIndex = 181;
            // 
            // dtpTimeTo
            // 
            this.dtpTimeTo.CustomFormat = "HH:mm:ss";
            this.dtpTimeTo.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTimeTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeTo.Location = new System.Drawing.Point(227, 131);
            this.dtpTimeTo.Name = "dtpTimeTo";
            this.dtpTimeTo.ShowUpDown = true;
            this.dtpTimeTo.Size = new System.Drawing.Size(104, 26);
            this.dtpTimeTo.TabIndex = 128;
            this.dtpTimeTo.Value = new System.DateTime(2011, 12, 31, 23, 59, 59, 0);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label10.Location = new System.Drawing.Point(192, 135);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(32, 18);
            this.label10.TabIndex = 127;
            this.label10.Text = "giờ";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label13.Location = new System.Drawing.Point(192, 100);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(32, 18);
            this.label13.TabIndex = 126;
            this.label13.Text = "giờ";
            // 
            // dtpTimeFrom
            // 
            this.dtpTimeFrom.CustomFormat = "HH:mm:ss";
            this.dtpTimeFrom.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTimeFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeFrom.Location = new System.Drawing.Point(227, 97);
            this.dtpTimeFrom.Name = "dtpTimeFrom";
            this.dtpTimeFrom.ShowUpDown = true;
            this.dtpTimeFrom.Size = new System.Drawing.Size(104, 26);
            this.dtpTimeFrom.TabIndex = 125;
            this.dtpTimeFrom.Value = new System.DateTime(2010, 8, 2, 0, 0, 0, 0);
            // 
            // btnRunReport
            // 
            this.btnRunReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRunReport.Location = new System.Drawing.Point(72, 289);
            this.btnRunReport.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnRunReport.Name = "btnRunReport";
            this.btnRunReport.Size = new System.Drawing.Size(259, 45);
            this.btnRunReport.TabIndex = 16;
            this.btnRunReport.Text = "&Hiển thị báo cáo";
            this.btnRunReport.UseVisualStyleBackColor = true;
            this.btnRunReport.Click += new System.EventHandler(this.btnRunReport_Click);
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(-1, 0);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(353, 36);
            this.label9.TabIndex = 104;
            this.label9.Text = "TÙY CHỌN BÁO CÁO";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "dd/MM/yyyy";
            this.dtpDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(72, 131);
            this.dtpDateTo.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(117, 26);
            this.dtpDateTo.TabIndex = 11;
            // 
            // labelDateFrom
            // 
            this.labelDateFrom.AutoSize = true;
            this.labelDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDateFrom.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelDateFrom.Location = new System.Drawing.Point(43, 100);
            this.labelDateFrom.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.labelDateFrom.Name = "labelDateFrom";
            this.labelDateFrom.Size = new System.Drawing.Size(27, 20);
            this.labelDateFrom.TabIndex = 8;
            this.labelDateFrom.Text = "Từ";
            // 
            // labelDateTo
            // 
            this.labelDateTo.AutoSize = true;
            this.labelDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDateTo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelDateTo.Location = new System.Drawing.Point(34, 135);
            this.labelDateTo.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.labelDateTo.Name = "labelDateTo";
            this.labelDateTo.Size = new System.Drawing.Size(36, 20);
            this.labelDateTo.TabIndex = 10;
            this.labelDateTo.Text = "đến";
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "dd/MM/yyyy";
            this.dtpDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(72, 97);
            this.dtpDateFrom.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(117, 26);
            this.dtpDateFrom.TabIndex = 9;
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeColumns = false;
            this.dataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView.ColumnHeadersHeight = 60;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.STT,
            this.Ngay,
            this.XeMayColumn,
            this.OtoColumn,
            this.TongXeColumn,
            this.KhuonMatColumn,
            this.DamDongColumn});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView.DefaultCellStyle = dataGridViewCellStyle8;
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.Location = new System.Drawing.Point(356, 46);
            this.dataGridView.Margin = new System.Windows.Forms.Padding(6);
            this.dataGridView.MultiSelect = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowHeadersVisible = false;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView.RowsDefaultCellStyle = dataGridViewCellStyle9;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Size = new System.Drawing.Size(762, 600);
            this.dataGridView.TabIndex = 57;
            // 
            // STT
            // 
            this.STT.HeaderText = "STT";
            this.STT.Name = "STT";
            this.STT.ReadOnly = true;
            this.STT.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.STT.Width = 70;
            // 
            // Ngay
            // 
            this.Ngay.HeaderText = "NGÀY";
            this.Ngay.Name = "Ngay";
            this.Ngay.ReadOnly = true;
            this.Ngay.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // XeMayColumn
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.XeMayColumn.DefaultCellStyle = dataGridViewCellStyle3;
            this.XeMayColumn.HeaderText = "XE MÁY";
            this.XeMayColumn.Name = "XeMayColumn";
            this.XeMayColumn.ReadOnly = true;
            this.XeMayColumn.Width = 120;
            // 
            // OtoColumn
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.OtoColumn.DefaultCellStyle = dataGridViewCellStyle4;
            this.OtoColumn.HeaderText = "Ô TÔ";
            this.OtoColumn.Name = "OtoColumn";
            this.OtoColumn.ReadOnly = true;
            this.OtoColumn.Width = 120;
            // 
            // TongXeColumn
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.TongXeColumn.DefaultCellStyle = dataGridViewCellStyle5;
            this.TongXeColumn.HeaderText = "TỔNG XE";
            this.TongXeColumn.Name = "TongXeColumn";
            this.TongXeColumn.ReadOnly = true;
            this.TongXeColumn.Width = 150;
            // 
            // KhuonMatColumn
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.KhuonMatColumn.DefaultCellStyle = dataGridViewCellStyle6;
            this.KhuonMatColumn.HeaderText = "KHUÔN MẶT";
            this.KhuonMatColumn.Name = "KhuonMatColumn";
            this.KhuonMatColumn.ReadOnly = true;
            this.KhuonMatColumn.Width = 120;
            // 
            // DamDongColumn
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.DamDongColumn.DefaultCellStyle = dataGridViewCellStyle7;
            this.DamDongColumn.HeaderText = "ĐÁM ĐÔNG";
            this.DamDongColumn.Name = "DamDongColumn";
            this.DamDongColumn.ReadOnly = true;
            this.DamDongColumn.Width = 120;
            // 
            // timkiemWorker
            // 
            this.timkiemWorker.WorkerReportsProgress = true;
            this.timkiemWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.timkiemWorker_DoWork);
            this.timkiemWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.timkiemWorker_RunWorkerCompleted);
            // 
            // frmBaoCaoThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.toolStrip2);
            this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBaoCaoThongKe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo thống kê";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmSummaryReports_FormClosing);
            this.Load += new System.EventHandler(this.frmRevenuesReports_Load);
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            this.panelTacVu.ResumeLayout(false);
            this.panelTacVu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripButton btnExport;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.Label labelDateTo;
        private System.Windows.Forms.Label labelDateFrom;
        private System.Windows.Forms.Button btnRunReport;
        private System.Windows.Forms.Panel panelTacVu;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.PictureBox picLoading;
        private System.Windows.Forms.DateTimePicker dtpTimeTo;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DateTimePicker dtpTimeFrom;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cbxXeTinh;
        private LiveCharts.WinForms.CartesianChart cartesianChart1;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.ComponentModel.BackgroundWorker timkiemWorker;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn STT;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ngay;
        private System.Windows.Forms.DataGridViewTextBoxColumn XeMayColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn OtoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TongXeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn KhuonMatColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DamDongColumn;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtBienSo;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton btnPrintPreview;
        private System.Windows.Forms.ComboBox cbxCamera;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbxLoaiBaoCao;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton radThongKeTheoLuuLuong;
        private System.Windows.Forms.RadioButton radThongKeTheoSoLuong;
    }
}