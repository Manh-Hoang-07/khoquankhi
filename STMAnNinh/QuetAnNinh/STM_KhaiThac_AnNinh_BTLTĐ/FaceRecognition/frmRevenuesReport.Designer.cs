namespace SPM
{
    partial class frmRevenuesReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRevenuesReport));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnRefresh = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.btnExport = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.btnPrintPreview = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.btnClose = new System.Windows.Forms.ToolStripButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbxUserName = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnRunReport = new System.Windows.Forms.Button();
            this.cbxYear = new System.Windows.Forms.ComboBox();
            this.labelYear = new System.Windows.Forms.Label();
            this.cbxMonth = new System.Windows.Forms.ComboBox();
            this.labelMonth = new System.Windows.Forms.Label();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.labelDateTo = new System.Windows.Forms.Label();
            this.labelDateFrom = new System.Windows.Forms.Label();
            this.cbxReportType = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateMonth = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NumbeBicycle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MoneyBicycle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NumberMoto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MoneyMoto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NumberCar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MoneyCar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SumVehicle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sumMoney = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.radDaily = new System.Windows.Forms.RadioButton();
            this.radMonth = new System.Windows.Forms.RadioButton();
            this.toolStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnRefresh,
            this.toolStripSeparator2,
            this.btnExport,
            this.toolStripSeparator4,
            this.btnPrintPreview,
            this.toolStripSeparator7,
            this.btnClose});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(875, 25);
            this.toolStrip1.TabIndex = 40;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Image = ((System.Drawing.Image)(resources.GetObject("btnRefresh.Image")));
            this.btnRefresh.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(70, 22);
            this.btnRefresh.Text = "Nạp lại";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // btnExport
            // 
            this.btnExport.Enabled = false;
            this.btnExport.Image = ((System.Drawing.Image)(resources.GetObject("btnExport.Image")));
            this.btnExport.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(114, 22);
            this.btnExport.Text = "Kết xuất Excels";
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 25);
            // 
            // btnPrintPreview
            // 
            this.btnPrintPreview.Enabled = false;
            this.btnPrintPreview.Image = ((System.Drawing.Image)(resources.GetObject("btnPrintPreview.Image")));
            this.btnPrintPreview.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnPrintPreview.Name = "btnPrintPreview";
            this.btnPrintPreview.Size = new System.Drawing.Size(102, 22);
            this.btnPrintPreview.Text = "Print Preview";
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(6, 25);
            // 
            // btnClose
            // 
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(60, 22);
            this.btnClose.Text = "Đóng";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 25);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(875, 169);
            this.panel1.TabIndex = 42;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbxUserName);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.cbxYear);
            this.groupBox1.Controls.Add(this.labelYear);
            this.groupBox1.Controls.Add(this.cbxMonth);
            this.groupBox1.Controls.Add(this.labelMonth);
            this.groupBox1.Controls.Add(this.dtpDateFrom);
            this.groupBox1.Controls.Add(this.dtpDateTo);
            this.groupBox1.Controls.Add(this.labelDateTo);
            this.groupBox1.Controls.Add(this.labelDateFrom);
            this.groupBox1.Controls.Add(this.cbxReportType);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(217, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(398, 163);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Điều kiện tìm kiếm";
            // 
            // cbxUserName
            // 
            this.cbxUserName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxUserName.FormattingEnabled = true;
            this.cbxUserName.Location = new System.Drawing.Point(118, 127);
            this.cbxUserName.Name = "cbxUserName";
            this.cbxUserName.Size = new System.Drawing.Size(265, 21);
            this.cbxUserName.TabIndex = 21;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(44, 130);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 13);
            this.label4.TabIndex = 20;
            this.label4.Text = "Nhân viên";
            // 
            // btnRunReport
            // 
            this.btnRunReport.Image = global::SPM.Properties.Resources.All_software_is_current;
            this.btnRunReport.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRunReport.Location = new System.Drawing.Point(37, 105);
            this.btnRunReport.Name = "btnRunReport";
            this.btnRunReport.Size = new System.Drawing.Size(128, 38);
            this.btnRunReport.TabIndex = 16;
            this.btnRunReport.Text = "Hiển thị báo cáo";
            this.btnRunReport.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnRunReport.UseVisualStyleBackColor = true;
            this.btnRunReport.Click += new System.EventHandler(this.btnRunReport_Click);
            // 
            // cbxYear
            // 
            this.cbxYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxYear.FormattingEnabled = true;
            this.cbxYear.Location = new System.Drawing.Point(277, 96);
            this.cbxYear.Name = "cbxYear";
            this.cbxYear.Size = new System.Drawing.Size(106, 21);
            this.cbxYear.TabIndex = 15;
            // 
            // labelYear
            // 
            this.labelYear.AutoSize = true;
            this.labelYear.Location = new System.Drawing.Point(237, 95);
            this.labelYear.Name = "labelYear";
            this.labelYear.Size = new System.Drawing.Size(27, 13);
            this.labelYear.TabIndex = 14;
            this.labelYear.Text = "năm";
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
            this.cbxMonth.Location = new System.Drawing.Point(118, 96);
            this.cbxMonth.Name = "cbxMonth";
            this.cbxMonth.Size = new System.Drawing.Size(106, 21);
            this.cbxMonth.TabIndex = 13;
            // 
            // labelMonth
            // 
            this.labelMonth.AutoSize = true;
            this.labelMonth.Location = new System.Drawing.Point(62, 97);
            this.labelMonth.Name = "labelMonth";
            this.labelMonth.Size = new System.Drawing.Size(38, 13);
            this.labelMonth.TabIndex = 12;
            this.labelMonth.Text = "Tháng";
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "dd/MM/yyyy";
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(118, 64);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(106, 20);
            this.dtpDateFrom.TabIndex = 9;
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "dd/MM/yyyy";
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(277, 66);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(106, 20);
            this.dtpDateTo.TabIndex = 11;
            // 
            // labelDateTo
            // 
            this.labelDateTo.AutoSize = true;
            this.labelDateTo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelDateTo.Location = new System.Drawing.Point(240, 69);
            this.labelDateTo.Name = "labelDateTo";
            this.labelDateTo.Size = new System.Drawing.Size(26, 13);
            this.labelDateTo.TabIndex = 10;
            this.labelDateTo.Text = "đến";
            // 
            // labelDateFrom
            // 
            this.labelDateFrom.AutoSize = true;
            this.labelDateFrom.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelDateFrom.Location = new System.Drawing.Point(80, 69);
            this.labelDateFrom.Name = "labelDateFrom";
            this.labelDateFrom.Size = new System.Drawing.Size(20, 13);
            this.labelDateFrom.TabIndex = 8;
            this.labelDateFrom.Text = "Từ";
            // 
            // cbxReportType
            // 
            this.cbxReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxReportType.FormattingEnabled = true;
            this.cbxReportType.Items.AddRange(new object[] {
            "Ngày",
            "Tháng",
            "Năm"});
            this.cbxReportType.Location = new System.Drawing.Point(118, 32);
            this.cbxReportType.Name = "cbxReportType";
            this.cbxReportType.Size = new System.Drawing.Size(265, 21);
            this.cbxReportType.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(31, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Loại báo cáo";
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.ColumnHeadersHeight = 35;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.DateMonth,
            this.NumbeBicycle,
            this.MoneyBicycle,
            this.NumberMoto,
            this.MoneyMoto,
            this.NumberCar,
            this.MoneyCar,
            this.SumVehicle,
            this.sumMoney});
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.Location = new System.Drawing.Point(0, 201);
            this.dataGridView.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Size = new System.Drawing.Size(875, 301);
            this.dataGridView.TabIndex = 55;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "Stt";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 50;
            // 
            // DateMonth
            // 
            this.DateMonth.HeaderText = "Ngày/Tháng";
            this.DateMonth.Name = "DateMonth";
            this.DateMonth.ReadOnly = true;
            // 
            // NumbeBicycle
            // 
            this.NumbeBicycle.HeaderText = "SL xe đạp";
            this.NumbeBicycle.Name = "NumbeBicycle";
            this.NumbeBicycle.ReadOnly = true;
            this.NumbeBicycle.Width = 80;
            // 
            // MoneyBicycle
            // 
            this.MoneyBicycle.HeaderText = "ST xe đạp";
            this.MoneyBicycle.Name = "MoneyBicycle";
            this.MoneyBicycle.ReadOnly = true;
            this.MoneyBicycle.Width = 80;
            // 
            // NumberMoto
            // 
            this.NumberMoto.HeaderText = "SL xe máy";
            this.NumberMoto.Name = "NumberMoto";
            this.NumberMoto.ReadOnly = true;
            this.NumberMoto.Width = 80;
            // 
            // MoneyMoto
            // 
            this.MoneyMoto.HeaderText = "ST xe máy";
            this.MoneyMoto.Name = "MoneyMoto";
            this.MoneyMoto.ReadOnly = true;
            this.MoneyMoto.Width = 80;
            // 
            // NumberCar
            // 
            this.NumberCar.HeaderText = "SL ô tô";
            this.NumberCar.Name = "NumberCar";
            this.NumberCar.ReadOnly = true;
            this.NumberCar.Width = 80;
            // 
            // MoneyCar
            // 
            this.MoneyCar.HeaderText = "ST ô tô";
            this.MoneyCar.Name = "MoneyCar";
            this.MoneyCar.ReadOnly = true;
            this.MoneyCar.Width = 80;
            // 
            // SumVehicle
            // 
            this.SumVehicle.HeaderText = "Tổng SL xe";
            this.SumVehicle.Name = "SumVehicle";
            this.SumVehicle.ReadOnly = true;
            this.SumVehicle.Width = 120;
            // 
            // sumMoney
            // 
            this.sumMoney.HeaderText = "Tổng số tiền";
            this.sumMoney.Name = "sumMoney";
            this.sumMoney.ReadOnly = true;
            this.sumMoney.Width = 150;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.radMonth);
            this.groupBox2.Controls.Add(this.radDaily);
            this.groupBox2.Controls.Add(this.btnRunReport);
            this.groupBox2.Location = new System.Drawing.Point(12, 6);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(199, 163);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Chọn loại doanh thu";
            // 
            // radDaily
            // 
            this.radDaily.AutoSize = true;
            this.radDaily.Location = new System.Drawing.Point(46, 32);
            this.radDaily.Name = "radDaily";
            this.radDaily.Size = new System.Drawing.Size(85, 17);
            this.radDaily.TabIndex = 17;
            this.radDaily.TabStop = true;
            this.radDaily.Text = "Theo vé lượt";
            this.radDaily.UseVisualStyleBackColor = true;
            // 
            // radMonth
            // 
            this.radMonth.AutoSize = true;
            this.radMonth.Location = new System.Drawing.Point(46, 68);
            this.radMonth.Name = "radMonth";
            this.radMonth.Size = new System.Drawing.Size(95, 17);
            this.radMonth.TabIndex = 18;
            this.radMonth.TabStop = true;
            this.radMonth.Text = "Theo vé tháng";
            this.radMonth.UseVisualStyleBackColor = true;
            // 
            // frmRevenuesReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(875, 502);
            this.Controls.Add(this.dataGridView);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.toolStrip1);
            this.Name = "frmRevenuesReport";
            this.Text = "frmRevenuesReport";
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnRefresh;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton btnExport;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton btnPrintPreview;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripButton btnClose;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton radMonth;
        private System.Windows.Forms.RadioButton radDaily;
        private System.Windows.Forms.Button btnRunReport;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cbxUserName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbxYear;
        private System.Windows.Forms.Label labelYear;
        private System.Windows.Forms.ComboBox cbxMonth;
        private System.Windows.Forms.Label labelMonth;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.Label labelDateTo;
        private System.Windows.Forms.Label labelDateFrom;
        private System.Windows.Forms.ComboBox cbxReportType;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateMonth;
        private System.Windows.Forms.DataGridViewTextBoxColumn NumbeBicycle;
        private System.Windows.Forms.DataGridViewTextBoxColumn MoneyBicycle;
        private System.Windows.Forms.DataGridViewTextBoxColumn NumberMoto;
        private System.Windows.Forms.DataGridViewTextBoxColumn MoneyMoto;
        private System.Windows.Forms.DataGridViewTextBoxColumn NumberCar;
        private System.Windows.Forms.DataGridViewTextBoxColumn MoneyCar;
        private System.Windows.Forms.DataGridViewTextBoxColumn SumVehicle;
        private System.Windows.Forms.DataGridViewTextBoxColumn sumMoney;
    }
}