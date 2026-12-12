using STM_KhaiThac_AnNinh.Models.Domain;

namespace STM_KhaiThac_AnNinh.Forms.Reports.Security
{
    partial class frmBaoCaoCanhBao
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
            System.Windows.Forms.DataGridViewCellStyle headerStyleTuKyThuat = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyleTuKyThuat = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altStyleTuKyThuat = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle headerStyleMayTinh = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyleMayTinh = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altStyleMayTinh = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle centerStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle centerStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.lineFilter = new System.Windows.Forms.Label();
            this.lblQuick = new System.Windows.Forms.Label();
            this.btnToday = new System.Windows.Forms.Button();
            this.btnYesterday = new System.Windows.Forms.Button();
            this.btnLast7Days = new System.Windows.Forms.Button();
            this.btnThisMonth = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cbxReportType = new System.Windows.Forms.ComboBox();
            this.labelDateFrom = new System.Windows.Forms.Label();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.labelDateTo = new System.Windows.Forms.Label();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.labelMonth = new System.Windows.Forms.Label();
            this.cbxMonth = new System.Windows.Forms.ComboBox();
            this.labelYear = new System.Windows.Forms.Label();
            this.cbxYear = new System.Windows.Forms.ComboBox();
            this.chkBaoCaoTuKyThuat = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxTuKyThuat = new System.Windows.Forms.ComboBox();
            this.lblDisplay = new System.Windows.Forms.Label();
            this.cbxOrderTuKyThuat = new System.Windows.Forms.ComboBox();
            this.chkBaoCaoMayTinhGiamSat = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbxMayTinhGiamSat = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cbxOrderMayTinhGiamSat = new System.Windows.Forms.ComboBox();
            this.btnRunReport = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnPrintPreview = new System.Windows.Forms.Button();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnExportPDF = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dataGridViewTuKyThuat = new System.Windows.Forms.DataGridView();
            this.STT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Ngay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DiemGS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HuongGS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TongXeDD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TongXeTatCa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.panelPaginationTuKyThuat = new System.Windows.Forms.Panel();
            this.lblPageInfoTuKyThuat = new System.Windows.Forms.Label();
            this.flowNavTuKyThuat = new System.Windows.Forms.FlowLayoutPanel();
            this.label8 = new System.Windows.Forms.Label();
            this.cbxPageSizeTuKyThuat = new System.Windows.Forms.ComboBox();
            this.btnPrevTuKyThuat = new System.Windows.Forms.Button();
            this.btnNextTuKyThuat = new System.Windows.Forms.Button();
            this.btnFirstTuKyThuat = new System.Windows.Forms.Button();
            this.lblPageTuKyThuat = new System.Windows.Forms.Label();
            this.numPageTuKyThuat = new System.Windows.Forms.NumericUpDown();
            this.lblPagesTuKyThuat = new System.Windows.Forms.Label();
            this.btnLastTuKyThuat = new System.Windows.Forms.Button();
            this.dataGridViewMayTinh = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label5 = new System.Windows.Forms.Label();
            this.panelPaginationMayTinh = new System.Windows.Forms.Panel();
            this.lblPageInfoMayTinh = new System.Windows.Forms.Label();
            this.flowNavMayTinh = new System.Windows.Forms.FlowLayoutPanel();
            this.label10 = new System.Windows.Forms.Label();
            this.cbxPageSizeMayTinh = new System.Windows.Forms.ComboBox();
            this.btnPrevMayTinh = new System.Windows.Forms.Button();
            this.btnNextMayTinh = new System.Windows.Forms.Button();
            this.btnFirstMayTinh = new System.Windows.Forms.Button();
            this.lblPageMayTinh = new System.Windows.Forms.Label();
            this.numPageMayTinh = new System.Windows.Forms.NumericUpDown();
            this.lblPagesMayTinh = new System.Windows.Forms.Label();
            this.btnLastMayTinh = new System.Windows.Forms.Button();
            this.panelFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTuKyThuat)).BeginInit();
            this.panelPaginationTuKyThuat.SuspendLayout();
            this.flowNavTuKyThuat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPageTuKyThuat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMayTinh)).BeginInit();
            this.panelPaginationMayTinh.SuspendLayout();
            this.flowNavMayTinh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPageMayTinh)).BeginInit();
            this.SuspendLayout();
            //
            // panelFilter
            //
            this.panelFilter.BackColor = System.Drawing.Color.White;
            this.panelFilter.Controls.Add(this.lineFilter);
            this.panelFilter.Controls.Add(this.lblQuick);
            this.panelFilter.Controls.Add(this.btnToday);
            this.panelFilter.Controls.Add(this.btnYesterday);
            this.panelFilter.Controls.Add(this.btnLast7Days);
            this.panelFilter.Controls.Add(this.btnThisMonth);
            this.panelFilter.Controls.Add(this.label1);
            this.panelFilter.Controls.Add(this.cbxReportType);
            this.panelFilter.Controls.Add(this.labelDateFrom);
            this.panelFilter.Controls.Add(this.dtpDateFrom);
            this.panelFilter.Controls.Add(this.labelDateTo);
            this.panelFilter.Controls.Add(this.dtpDateTo);
            this.panelFilter.Controls.Add(this.labelMonth);
            this.panelFilter.Controls.Add(this.cbxMonth);
            this.panelFilter.Controls.Add(this.labelYear);
            this.panelFilter.Controls.Add(this.cbxYear);
            this.panelFilter.Controls.Add(this.chkBaoCaoTuKyThuat);
            this.panelFilter.Controls.Add(this.label4);
            this.panelFilter.Controls.Add(this.cbxTuKyThuat);
            this.panelFilter.Controls.Add(this.lblDisplay);
            this.panelFilter.Controls.Add(this.cbxOrderTuKyThuat);
            this.panelFilter.Controls.Add(this.chkBaoCaoMayTinhGiamSat);
            this.panelFilter.Controls.Add(this.label7);
            this.panelFilter.Controls.Add(this.cbxMayTinhGiamSat);
            this.panelFilter.Controls.Add(this.label6);
            this.panelFilter.Controls.Add(this.cbxOrderMayTinhGiamSat);
            this.panelFilter.Controls.Add(this.btnRunReport);
            this.panelFilter.Controls.Add(this.btnExport);
            this.panelFilter.Controls.Add(this.btnPrintPreview);
            this.panelFilter.Controls.Add(this.btnExportExcel);
            this.panelFilter.Controls.Add(this.btnExportPDF);
            this.panelFilter.Controls.Add(this.lblResult);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 0);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new System.Drawing.Size(1264, 178);
            this.panelFilter.TabIndex = 0;
            //
            // lineFilter
            //
            this.lineFilter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFilter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lineFilter.Location = new System.Drawing.Point(0, 177);
            this.lineFilter.Name = "lineFilter";
            this.lineFilter.Size = new System.Drawing.Size(1264, 1);
            this.lineFilter.TabIndex = 99;
            //
            // lblQuick
            //
            this.lblQuick.Location = new System.Drawing.Point(12, 10);
            this.lblQuick.Name = "lblQuick";
            this.lblQuick.Size = new System.Drawing.Size(96, 25);
            this.lblQuick.TabIndex = 0;
            this.lblQuick.Text = "Chọn nhanh:";
            this.lblQuick.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnToday
            //
            this.btnToday.Location = new System.Drawing.Point(110, 10);
            this.btnToday.Name = "btnToday";
            this.btnToday.Size = new System.Drawing.Size(80, 25);
            this.btnToday.TabIndex = 1;
            this.btnToday.Tag = "today";
            this.btnToday.Text = "Hôm nay";
            this.btnToday.UseVisualStyleBackColor = true;
            this.btnToday.Click += new System.EventHandler(this.btnQuick_Click);
            //
            // btnYesterday
            //
            this.btnYesterday.Location = new System.Drawing.Point(194, 10);
            this.btnYesterday.Name = "btnYesterday";
            this.btnYesterday.Size = new System.Drawing.Size(80, 25);
            this.btnYesterday.TabIndex = 2;
            this.btnYesterday.Tag = "yesterday";
            this.btnYesterday.Text = "Hôm qua";
            this.btnYesterday.UseVisualStyleBackColor = true;
            this.btnYesterday.Click += new System.EventHandler(this.btnQuick_Click);
            //
            // btnLast7Days
            //
            this.btnLast7Days.Location = new System.Drawing.Point(278, 10);
            this.btnLast7Days.Name = "btnLast7Days";
            this.btnLast7Days.Size = new System.Drawing.Size(90, 25);
            this.btnLast7Days.TabIndex = 3;
            this.btnLast7Days.Tag = "last7";
            this.btnLast7Days.Text = "7 ngày qua";
            this.btnLast7Days.UseVisualStyleBackColor = true;
            this.btnLast7Days.Click += new System.EventHandler(this.btnQuick_Click);
            //
            // btnThisMonth
            //
            this.btnThisMonth.Location = new System.Drawing.Point(372, 10);
            this.btnThisMonth.Name = "btnThisMonth";
            this.btnThisMonth.Size = new System.Drawing.Size(80, 25);
            this.btnThisMonth.TabIndex = 4;
            this.btnThisMonth.Tag = "month";
            this.btnThisMonth.Text = "Tháng này";
            this.btnThisMonth.UseVisualStyleBackColor = true;
            this.btnThisMonth.Click += new System.EventHandler(this.btnQuick_Click);
            //
            // label1
            //
            this.label1.Location = new System.Drawing.Point(12, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 25);
            this.label1.TabIndex = 5;
            this.label1.Text = "Loại báo cáo:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cbxReportType
            //
            this.cbxReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxReportType.FormattingEnabled = true;
            this.cbxReportType.Items.AddRange(new object[] {
            "Ngày",
            "Tháng"});
            this.cbxReportType.Location = new System.Drawing.Point(110, 43);
            this.cbxReportType.Name = "cbxReportType";
            this.cbxReportType.Size = new System.Drawing.Size(110, 25);
            this.cbxReportType.TabIndex = 6;
            this.cbxReportType.SelectedIndexChanged += new System.EventHandler(this.cbxReportType_SelectedIndexChanged);
            //
            // labelDateFrom
            //
            this.labelDateFrom.Location = new System.Drawing.Point(240, 43);
            this.labelDateFrom.Name = "labelDateFrom";
            this.labelDateFrom.Size = new System.Drawing.Size(60, 25);
            this.labelDateFrom.TabIndex = 7;
            this.labelDateFrom.Text = "Từ ngày:";
            this.labelDateFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dtpDateFrom
            //
            this.dtpDateFrom.CustomFormat = "dd/MM/yyyy";
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(302, 43);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(120, 25);
            this.dtpDateFrom.TabIndex = 8;
            //
            // labelDateTo
            //
            this.labelDateTo.Location = new System.Drawing.Point(428, 43);
            this.labelDateTo.Name = "labelDateTo";
            this.labelDateTo.Size = new System.Drawing.Size(36, 25);
            this.labelDateTo.TabIndex = 9;
            this.labelDateTo.Text = "đến:";
            this.labelDateTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dtpDateTo
            //
            this.dtpDateTo.CustomFormat = "dd/MM/yyyy";
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(466, 43);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(120, 25);
            this.dtpDateTo.TabIndex = 10;
            //
            // labelMonth
            //
            this.labelMonth.Location = new System.Drawing.Point(610, 43);
            this.labelMonth.Name = "labelMonth";
            this.labelMonth.Size = new System.Drawing.Size(50, 25);
            this.labelMonth.TabIndex = 11;
            this.labelMonth.Text = "Tháng:";
            this.labelMonth.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.cbxMonth.Location = new System.Drawing.Point(662, 43);
            this.cbxMonth.Name = "cbxMonth";
            this.cbxMonth.Size = new System.Drawing.Size(60, 25);
            this.cbxMonth.TabIndex = 12;
            //
            // labelYear
            //
            this.labelYear.Location = new System.Drawing.Point(728, 43);
            this.labelYear.Name = "labelYear";
            this.labelYear.Size = new System.Drawing.Size(40, 25);
            this.labelYear.TabIndex = 13;
            this.labelYear.Text = "năm:";
            this.labelYear.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cbxYear
            //
            this.cbxYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxYear.FormattingEnabled = true;
            this.cbxYear.Location = new System.Drawing.Point(770, 43);
            this.cbxYear.Name = "cbxYear";
            this.cbxYear.Size = new System.Drawing.Size(80, 25);
            this.cbxYear.TabIndex = 14;
            //
            // chkBaoCaoTuKyThuat
            //
            this.chkBaoCaoTuKyThuat.Checked = true;
            this.chkBaoCaoTuKyThuat.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBaoCaoTuKyThuat.Location = new System.Drawing.Point(14, 76);
            this.chkBaoCaoTuKyThuat.Name = "chkBaoCaoTuKyThuat";
            this.chkBaoCaoTuKyThuat.Size = new System.Drawing.Size(220, 25);
            this.chkBaoCaoTuKyThuat.TabIndex = 15;
            this.chkBaoCaoTuKyThuat.Text = "Báo cáo tủ kỹ thuật";
            this.chkBaoCaoTuKyThuat.UseVisualStyleBackColor = true;
            this.chkBaoCaoTuKyThuat.CheckedChanged += new System.EventHandler(this.chkBaoCaoTuKyThuat_CheckedChanged);
            //
            // label4
            //
            this.label4.Location = new System.Drawing.Point(240, 76);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 25);
            this.label4.TabIndex = 16;
            this.label4.Text = "Tủ kỹ thuật:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cbxTuKyThuat
            //
            this.cbxTuKyThuat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxTuKyThuat.FormattingEnabled = true;
            this.cbxTuKyThuat.Location = new System.Drawing.Point(322, 76);
            this.cbxTuKyThuat.Name = "cbxTuKyThuat";
            this.cbxTuKyThuat.Size = new System.Drawing.Size(264, 25);
            this.cbxTuKyThuat.TabIndex = 17;
            //
            // lblDisplay
            //
            this.lblDisplay.Location = new System.Drawing.Point(610, 76);
            this.lblDisplay.Name = "lblDisplay";
            this.lblDisplay.Size = new System.Drawing.Size(60, 25);
            this.lblDisplay.TabIndex = 18;
            this.lblDisplay.Text = "Sắp xếp:";
            this.lblDisplay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cbxOrderTuKyThuat
            //
            this.cbxOrderTuKyThuat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxOrderTuKyThuat.FormattingEnabled = true;
            this.cbxOrderTuKyThuat.Items.AddRange(new object[] {
            "Thời gian",
            "Tủ kỹ thuật"});
            this.cbxOrderTuKyThuat.Location = new System.Drawing.Point(672, 76);
            this.cbxOrderTuKyThuat.Name = "cbxOrderTuKyThuat";
            this.cbxOrderTuKyThuat.Size = new System.Drawing.Size(178, 25);
            this.cbxOrderTuKyThuat.TabIndex = 19;
            this.cbxOrderTuKyThuat.SelectedIndexChanged += new System.EventHandler(this.cbxDisplay_SelectedIndexChanged);
            //
            // chkBaoCaoMayTinhGiamSat
            //
            this.chkBaoCaoMayTinhGiamSat.Checked = true;
            this.chkBaoCaoMayTinhGiamSat.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBaoCaoMayTinhGiamSat.Location = new System.Drawing.Point(14, 109);
            this.chkBaoCaoMayTinhGiamSat.Name = "chkBaoCaoMayTinhGiamSat";
            this.chkBaoCaoMayTinhGiamSat.Size = new System.Drawing.Size(220, 25);
            this.chkBaoCaoMayTinhGiamSat.TabIndex = 20;
            this.chkBaoCaoMayTinhGiamSat.Text = "Báo cáo máy tính giám sát";
            this.chkBaoCaoMayTinhGiamSat.UseVisualStyleBackColor = true;
            this.chkBaoCaoMayTinhGiamSat.CheckedChanged += new System.EventHandler(this.chkBaoCaoMayTinhGiamSat_CheckedChanged);
            //
            // label7
            //
            this.label7.Location = new System.Drawing.Point(240, 109);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(80, 25);
            this.label7.TabIndex = 21;
            this.label7.Text = "Máy tính:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cbxMayTinhGiamSat
            //
            this.cbxMayTinhGiamSat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxMayTinhGiamSat.FormattingEnabled = true;
            this.cbxMayTinhGiamSat.Location = new System.Drawing.Point(322, 109);
            this.cbxMayTinhGiamSat.Name = "cbxMayTinhGiamSat";
            this.cbxMayTinhGiamSat.Size = new System.Drawing.Size(264, 25);
            this.cbxMayTinhGiamSat.TabIndex = 22;
            //
            // label6
            //
            this.label6.Location = new System.Drawing.Point(610, 109);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 25);
            this.label6.TabIndex = 23;
            this.label6.Text = "Sắp xếp:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cbxOrderMayTinhGiamSat
            //
            this.cbxOrderMayTinhGiamSat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxOrderMayTinhGiamSat.FormattingEnabled = true;
            this.cbxOrderMayTinhGiamSat.Items.AddRange(new object[] {
            "Thời gian",
            "Máy tính giám sát"});
            this.cbxOrderMayTinhGiamSat.Location = new System.Drawing.Point(672, 109);
            this.cbxOrderMayTinhGiamSat.Name = "cbxOrderMayTinhGiamSat";
            this.cbxOrderMayTinhGiamSat.Size = new System.Drawing.Size(178, 25);
            this.cbxOrderMayTinhGiamSat.TabIndex = 24;
            //
            // btnRunReport
            //
            this.btnRunReport.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnRunReport.FlatAppearance.BorderSize = 0;
            this.btnRunReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRunReport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRunReport.ForeColor = System.Drawing.Color.White;
            this.btnRunReport.Location = new System.Drawing.Point(14, 144);
            this.btnRunReport.Name = "btnRunReport";
            this.btnRunReport.Size = new System.Drawing.Size(100, 25);
            this.btnRunReport.TabIndex = 25;
            this.btnRunReport.Text = "&Tìm kiếm";
            this.btnRunReport.UseVisualStyleBackColor = false;
            this.btnRunReport.Click += new System.EventHandler(this.btnRunReport_Click);
            //
            // btnExport
            //
            this.btnExport.Enabled = false;
            this.btnExport.Location = new System.Drawing.Point(120, 144);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(90, 25);
            this.btnExport.TabIndex = 26;
            this.btnExport.Text = "Xuất Excel";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            //
            // btnPrintPreview
            //
            this.btnPrintPreview.Enabled = false;
            this.btnPrintPreview.Location = new System.Drawing.Point(216, 144);
            this.btnPrintPreview.Name = "btnPrintPreview";
            this.btnPrintPreview.Size = new System.Drawing.Size(100, 25);
            this.btnPrintPreview.TabIndex = 27;
            this.btnPrintPreview.Text = "In danh sách";
            this.btnPrintPreview.UseVisualStyleBackColor = true;
            this.btnPrintPreview.Click += new System.EventHandler(this.btnPrintPreview_Click);
            //
            // btnExportExcel
            //
            this.btnExportExcel.Enabled = false;
            this.btnExportExcel.Location = new System.Drawing.Point(322, 144);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(90, 25);
            this.btnExportExcel.TabIndex = 28;
            this.btnExportExcel.Text = "Excel";
            this.btnExportExcel.UseVisualStyleBackColor = true;
            this.btnExportExcel.Visible = false;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            //
            // btnExportPDF
            //
            this.btnExportPDF.Enabled = false;
            this.btnExportPDF.Location = new System.Drawing.Point(418, 144);
            this.btnExportPDF.Name = "btnExportPDF";
            this.btnExportPDF.Size = new System.Drawing.Size(90, 25);
            this.btnExportPDF.TabIndex = 29;
            this.btnExportPDF.Text = "Xuất PDF";
            this.btnExportPDF.UseVisualStyleBackColor = true;
            this.btnExportPDF.Visible = false;
            this.btnExportPDF.Click += new System.EventHandler(this.btnExportPDF_Click);
            //
            // lblResult
            //
            this.lblResult.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblResult.Location = new System.Drawing.Point(330, 144);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(300, 25);
            this.lblResult.TabIndex = 30;
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // splitContainer1
            //
            this.splitContainer1.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 178);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // splitContainer1.Panel1
            //
            this.splitContainer1.Panel1.BackColor = System.Drawing.Color.White;
            this.splitContainer1.Panel1.Controls.Add(this.dataGridViewTuKyThuat);
            this.splitContainer1.Panel1.Controls.Add(this.label3);
            this.splitContainer1.Panel1.Controls.Add(this.panelPaginationTuKyThuat);
            //
            // splitContainer1.Panel2
            //
            this.splitContainer1.Panel2.BackColor = System.Drawing.Color.White;
            this.splitContainer1.Panel2.Controls.Add(this.dataGridViewMayTinh);
            this.splitContainer1.Panel2.Controls.Add(this.label5);
            this.splitContainer1.Panel2.Controls.Add(this.panelPaginationMayTinh);
            this.splitContainer1.Size = new System.Drawing.Size(1264, 673);
            this.splitContainer1.SplitterDistance = 334;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 1;
            //
            // dataGridViewTuKyThuat
            //
            this.dataGridViewTuKyThuat.AllowUserToAddRows = false;
            this.dataGridViewTuKyThuat.AllowUserToDeleteRows = false;
            this.dataGridViewTuKyThuat.AllowUserToResizeRows = false;
            altStyleTuKyThuat.BackColor = System.Drawing.Color.FromArgb(236, 242, 250);
            this.dataGridViewTuKyThuat.AlternatingRowsDefaultCellStyle = altStyleTuKyThuat;
            this.dataGridViewTuKyThuat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewTuKyThuat.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewTuKyThuat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            headerStyleTuKyThuat.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyleTuKyThuat.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            headerStyleTuKyThuat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerStyleTuKyThuat.ForeColor = System.Drawing.Color.White;
            headerStyleTuKyThuat.SelectionBackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            headerStyleTuKyThuat.SelectionForeColor = System.Drawing.Color.White;
            headerStyleTuKyThuat.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTuKyThuat.ColumnHeadersDefaultCellStyle = headerStyleTuKyThuat;
            this.dataGridViewTuKyThuat.ColumnHeadersHeight = 32;
            this.dataGridViewTuKyThuat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewTuKyThuat.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.STT,
            this.Ngay,
            this.DiemGS,
            this.HuongGS,
            this.Column1,
            this.Column2,
            this.TongXeDD,
            this.TongXeTatCa});
            cellStyleTuKyThuat.BackColor = System.Drawing.Color.White;
            cellStyleTuKyThuat.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            cellStyleTuKyThuat.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            cellStyleTuKyThuat.SelectionBackColor = System.Drawing.Color.FromArgb(51, 153, 255);
            cellStyleTuKyThuat.SelectionForeColor = System.Drawing.Color.White;
            cellStyleTuKyThuat.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTuKyThuat.DefaultCellStyle = cellStyleTuKyThuat;
            this.dataGridViewTuKyThuat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewTuKyThuat.EnableHeadersVisualStyles = false;
            this.dataGridViewTuKyThuat.GridColor = System.Drawing.Color.FromArgb(225, 228, 233);
            this.dataGridViewTuKyThuat.Location = new System.Drawing.Point(0, 30);
            this.dataGridViewTuKyThuat.MultiSelect = false;
            this.dataGridViewTuKyThuat.Name = "dataGridViewTuKyThuat";
            this.dataGridViewTuKyThuat.ReadOnly = true;
            this.dataGridViewTuKyThuat.RowHeadersVisible = false;
            this.dataGridViewTuKyThuat.RowTemplate.Height = 26;
            this.dataGridViewTuKyThuat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewTuKyThuat.Size = new System.Drawing.Size(1264, 268);
            this.dataGridViewTuKyThuat.TabIndex = 0;
            //
            // STT
            //
            this.STT.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            centerStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.STT.DefaultCellStyle = centerStyle1;
            this.STT.HeaderText = "STT";
            this.STT.Name = "STT";
            this.STT.ReadOnly = true;
            this.STT.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.STT.Width = 50;
            //
            // Ngay
            //
            this.Ngay.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Ngay.HeaderText = "Ngày giờ";
            this.Ngay.Name = "Ngay";
            this.Ngay.ReadOnly = true;
            this.Ngay.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Ngay.Width = 140;
            //
            // DiemGS
            //
            this.DiemGS.FillWeight = 90F;
            this.DiemGS.HeaderText = "Tủ kỹ thuật";
            this.DiemGS.MinimumWidth = 80;
            this.DiemGS.Name = "DiemGS";
            this.DiemGS.ReadOnly = true;
            this.DiemGS.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // HuongGS
            //
            this.HuongGS.FillWeight = 110F;
            this.HuongGS.HeaderText = "Vị trí";
            this.HuongGS.MinimumWidth = 80;
            this.HuongGS.Name = "HuongGS";
            this.HuongGS.ReadOnly = true;
            this.HuongGS.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // Column1
            //
            this.Column1.FillWeight = 120F;
            this.Column1.HeaderText = "Cảnh báo bộ báo động";
            this.Column1.MinimumWidth = 80;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // Column2
            //
            this.Column2.FillWeight = 200F;
            this.Column2.HeaderText = "Chi tiết cảnh báo bộ báo động";
            this.Column2.MinimumWidth = 80;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // TongXeDD
            //
            this.TongXeDD.FillWeight = 100F;
            this.TongXeDD.HeaderText = "Cảnh báo IP";
            this.TongXeDD.MinimumWidth = 80;
            this.TongXeDD.Name = "TongXeDD";
            this.TongXeDD.ReadOnly = true;
            this.TongXeDD.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // TongXeTatCa
            //
            this.TongXeTatCa.FillWeight = 170F;
            this.TongXeTatCa.HeaderText = "Chi tiết cảnh báo IP";
            this.TongXeTatCa.MinimumWidth = 80;
            this.TongXeTatCa.Name = "TongXeTatCa";
            this.TongXeTatCa.ReadOnly = true;
            this.TongXeTatCa.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // label3
            //
            this.label3.Dock = System.Windows.Forms.DockStyle.Top;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.label3.Size = new System.Drawing.Size(1264, 30);
            this.label3.TabIndex = 1;
            this.label3.Text = "Cảnh báo tủ kỹ thuật";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // panelPaginationTuKyThuat
            //
            this.panelPaginationTuKyThuat.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.panelPaginationTuKyThuat.Controls.Add(this.lblPageInfoTuKyThuat);
            this.panelPaginationTuKyThuat.Controls.Add(this.flowNavTuKyThuat);
            this.panelPaginationTuKyThuat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelPaginationTuKyThuat.Location = new System.Drawing.Point(0, 298);
            this.panelPaginationTuKyThuat.Name = "panelPaginationTuKyThuat";
            this.panelPaginationTuKyThuat.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.panelPaginationTuKyThuat.Size = new System.Drawing.Size(1264, 36);
            this.panelPaginationTuKyThuat.TabIndex = 2;
            //
            // lblPageInfoTuKyThuat
            //
            this.lblPageInfoTuKyThuat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPageInfoTuKyThuat.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblPageInfoTuKyThuat.Location = new System.Drawing.Point(8, 3);
            this.lblPageInfoTuKyThuat.Name = "lblPageInfoTuKyThuat";
            this.lblPageInfoTuKyThuat.Size = new System.Drawing.Size(970, 30);
            this.lblPageInfoTuKyThuat.TabIndex = 0;
            this.lblPageInfoTuKyThuat.Text = "Tổng số: 0 bản ghi";
            this.lblPageInfoTuKyThuat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // flowNavTuKyThuat
            //
            this.flowNavTuKyThuat.AutoSize = true;
            this.flowNavTuKyThuat.Controls.Add(this.label8);
            this.flowNavTuKyThuat.Controls.Add(this.cbxPageSizeTuKyThuat);
            this.flowNavTuKyThuat.Controls.Add(this.btnFirstTuKyThuat);
            this.flowNavTuKyThuat.Controls.Add(this.btnPrevTuKyThuat);
            this.flowNavTuKyThuat.Controls.Add(this.lblPageTuKyThuat);
            this.flowNavTuKyThuat.Controls.Add(this.numPageTuKyThuat);
            this.flowNavTuKyThuat.Controls.Add(this.lblPagesTuKyThuat);
            this.flowNavTuKyThuat.Controls.Add(this.btnNextTuKyThuat);
            this.flowNavTuKyThuat.Controls.Add(this.btnLastTuKyThuat);
            this.flowNavTuKyThuat.Dock = System.Windows.Forms.DockStyle.Right;
            this.flowNavTuKyThuat.Location = new System.Drawing.Point(978, 3);
            this.flowNavTuKyThuat.Name = "flowNavTuKyThuat";
            this.flowNavTuKyThuat.Size = new System.Drawing.Size(278, 30);
            this.flowNavTuKyThuat.TabIndex = 1;
            this.flowNavTuKyThuat.WrapContents = false;
            //
            // label8
            //
            this.label8.AutoSize = true;
            this.label8.Margin = new System.Windows.Forms.Padding(3, 7, 0, 0);
            this.label8.Name = "label8";
            this.label8.TabIndex = 0;
            this.label8.Text = "Số bản ghi / trang:";
            //
            // cbxPageSizeTuKyThuat
            //
            this.cbxPageSizeTuKyThuat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxPageSizeTuKyThuat.FormattingEnabled = true;
            this.cbxPageSizeTuKyThuat.Margin = new System.Windows.Forms.Padding(3, 3, 6, 0);
            this.cbxPageSizeTuKyThuat.Name = "cbxPageSizeTuKyThuat";
            this.cbxPageSizeTuKyThuat.Size = new System.Drawing.Size(70, 23);
            this.cbxPageSizeTuKyThuat.TabIndex = 1;
            //
            // btnPrevTuKyThuat
            //
            this.btnPrevTuKyThuat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 0);
            this.btnPrevTuKyThuat.Name = "btnPrevTuKyThuat";
            this.btnPrevTuKyThuat.Size = new System.Drawing.Size(34, 25);
            this.btnPrevTuKyThuat.TabIndex = 2;
            this.btnPrevTuKyThuat.Text = "‹";
            this.btnPrevTuKyThuat.UseVisualStyleBackColor = true;
            //
            // btnNextTuKyThuat
            //
            this.btnNextTuKyThuat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 0);
            this.btnNextTuKyThuat.Name = "btnNextTuKyThuat";
            this.btnNextTuKyThuat.Size = new System.Drawing.Size(34, 25);
            this.btnNextTuKyThuat.TabIndex = 3;
            this.btnNextTuKyThuat.Text = "›";
            this.btnNextTuKyThuat.UseVisualStyleBackColor = true;
            // 
            // btnFirstTuKyThuat
            // 
            this.btnFirstTuKyThuat.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.btnFirstTuKyThuat.Name = "btnFirstTuKyThuat";
            this.btnFirstTuKyThuat.Size = new System.Drawing.Size(34, 25);
            this.btnFirstTuKyThuat.Text = "«";
            this.btnFirstTuKyThuat.UseVisualStyleBackColor = true;
            this.btnFirstTuKyThuat.Click += new System.EventHandler(this.btnFirstTuKyThuat_Click);
            // 
            // lblPageTuKyThuat
            // 
            this.lblPageTuKyThuat.AutoSize = true;
            this.lblPageTuKyThuat.Margin = new System.Windows.Forms.Padding(6, 7, 0, 0);
            this.lblPageTuKyThuat.Name = "lblPageTuKyThuat";
            this.lblPageTuKyThuat.Text = "Trang";
            // 
            // numPageTuKyThuat
            // 
            this.numPageTuKyThuat.Margin = new System.Windows.Forms.Padding(3);
            this.numPageTuKyThuat.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPageTuKyThuat.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPageTuKyThuat.Name = "numPageTuKyThuat";
            this.numPageTuKyThuat.Size = new System.Drawing.Size(70, 23);
            this.numPageTuKyThuat.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPageTuKyThuat.ValueChanged += new System.EventHandler(this.numPageTuKyThuat_ValueChanged);
            // 
            // lblPagesTuKyThuat
            // 
            this.lblPagesTuKyThuat.AutoSize = true;
            this.lblPagesTuKyThuat.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.lblPagesTuKyThuat.Name = "lblPagesTuKyThuat";
            this.lblPagesTuKyThuat.Text = "/ 1";
            // 
            // btnLastTuKyThuat
            // 
            this.btnLastTuKyThuat.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.btnLastTuKyThuat.Name = "btnLastTuKyThuat";
            this.btnLastTuKyThuat.Size = new System.Drawing.Size(34, 25);
            this.btnLastTuKyThuat.Text = "»";
            this.btnLastTuKyThuat.UseVisualStyleBackColor = true;
            this.btnLastTuKyThuat.Click += new System.EventHandler(this.btnLastTuKyThuat_Click);
            //
            // dataGridViewMayTinh
            //
            this.dataGridViewMayTinh.AllowUserToAddRows = false;
            this.dataGridViewMayTinh.AllowUserToDeleteRows = false;
            this.dataGridViewMayTinh.AllowUserToResizeRows = false;
            altStyleMayTinh.BackColor = System.Drawing.Color.FromArgb(236, 242, 250);
            this.dataGridViewMayTinh.AlternatingRowsDefaultCellStyle = altStyleMayTinh;
            this.dataGridViewMayTinh.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewMayTinh.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewMayTinh.BorderStyle = System.Windows.Forms.BorderStyle.None;
            headerStyleMayTinh.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyleMayTinh.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            headerStyleMayTinh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerStyleMayTinh.ForeColor = System.Drawing.Color.White;
            headerStyleMayTinh.SelectionBackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            headerStyleMayTinh.SelectionForeColor = System.Drawing.Color.White;
            headerStyleMayTinh.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewMayTinh.ColumnHeadersDefaultCellStyle = headerStyleMayTinh;
            this.dataGridViewMayTinh.ColumnHeadersHeight = 32;
            this.dataGridViewMayTinh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewMayTinh.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8});
            cellStyleMayTinh.BackColor = System.Drawing.Color.White;
            cellStyleMayTinh.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            cellStyleMayTinh.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            cellStyleMayTinh.SelectionBackColor = System.Drawing.Color.FromArgb(51, 153, 255);
            cellStyleMayTinh.SelectionForeColor = System.Drawing.Color.White;
            cellStyleMayTinh.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewMayTinh.DefaultCellStyle = cellStyleMayTinh;
            this.dataGridViewMayTinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewMayTinh.EnableHeadersVisualStyles = false;
            this.dataGridViewMayTinh.GridColor = System.Drawing.Color.FromArgb(225, 228, 233);
            this.dataGridViewMayTinh.Location = new System.Drawing.Point(0, 30);
            this.dataGridViewMayTinh.MultiSelect = false;
            this.dataGridViewMayTinh.Name = "dataGridViewMayTinh";
            this.dataGridViewMayTinh.ReadOnly = true;
            this.dataGridViewMayTinh.RowHeadersVisible = false;
            this.dataGridViewMayTinh.RowTemplate.Height = 26;
            this.dataGridViewMayTinh.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewMayTinh.Size = new System.Drawing.Size(1264, 268);
            this.dataGridViewMayTinh.TabIndex = 0;
            //
            // dataGridViewTextBoxColumn1
            //
            this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            centerStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewTextBoxColumn1.DefaultCellStyle = centerStyle2;
            this.dataGridViewTextBoxColumn1.HeaderText = "STT";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn1.Width = 50;
            //
            // dataGridViewTextBoxColumn2
            //
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dataGridViewTextBoxColumn2.HeaderText = "Ngày giờ";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn2.Width = 140;
            //
            // dataGridViewTextBoxColumn3
            //
            this.dataGridViewTextBoxColumn3.FillWeight = 70F;
            this.dataGridViewTextBoxColumn3.HeaderText = "Mã số";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 80;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // dataGridViewTextBoxColumn4
            //
            this.dataGridViewTextBoxColumn4.FillWeight = 150F;
            this.dataGridViewTextBoxColumn4.HeaderText = "Tên máy tính (IP máy)";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 80;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // dataGridViewTextBoxColumn5
            //
            this.dataGridViewTextBoxColumn5.FillWeight = 120F;
            this.dataGridViewTextBoxColumn5.HeaderText = "Cảnh báo phần cứng";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 80;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // dataGridViewTextBoxColumn6
            //
            this.dataGridViewTextBoxColumn6.FillWeight = 200F;
            this.dataGridViewTextBoxColumn6.HeaderText = "Chi tiết cảnh báo phần cứng";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 80;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            this.dataGridViewTextBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // dataGridViewTextBoxColumn7
            //
            this.dataGridViewTextBoxColumn7.FillWeight = 120F;
            this.dataGridViewTextBoxColumn7.HeaderText = "Cảnh báo phần mềm";
            this.dataGridViewTextBoxColumn7.MinimumWidth = 80;
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            this.dataGridViewTextBoxColumn7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // dataGridViewTextBoxColumn8
            //
            this.dataGridViewTextBoxColumn8.FillWeight = 200F;
            this.dataGridViewTextBoxColumn8.HeaderText = "Chi tiết cảnh báo phần mềm";
            this.dataGridViewTextBoxColumn8.MinimumWidth = 80;
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            this.dataGridViewTextBoxColumn8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // label5
            //
            this.label5.Dock = System.Windows.Forms.DockStyle.Top;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.label5.Location = new System.Drawing.Point(0, 0);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.label5.Size = new System.Drawing.Size(1264, 30);
            this.label5.TabIndex = 1;
            this.label5.Text = "Cảnh báo máy tính giám sát";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // panelPaginationMayTinh
            //
            this.panelPaginationMayTinh.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.panelPaginationMayTinh.Controls.Add(this.lblPageInfoMayTinh);
            this.panelPaginationMayTinh.Controls.Add(this.flowNavMayTinh);
            this.panelPaginationMayTinh.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelPaginationMayTinh.Location = new System.Drawing.Point(0, 298);
            this.panelPaginationMayTinh.Name = "panelPaginationMayTinh";
            this.panelPaginationMayTinh.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.panelPaginationMayTinh.Size = new System.Drawing.Size(1264, 36);
            this.panelPaginationMayTinh.TabIndex = 2;
            //
            // lblPageInfoMayTinh
            //
            this.lblPageInfoMayTinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPageInfoMayTinh.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblPageInfoMayTinh.Location = new System.Drawing.Point(8, 3);
            this.lblPageInfoMayTinh.Name = "lblPageInfoMayTinh";
            this.lblPageInfoMayTinh.Size = new System.Drawing.Size(970, 30);
            this.lblPageInfoMayTinh.TabIndex = 0;
            this.lblPageInfoMayTinh.Text = "Tổng số: 0 bản ghi";
            this.lblPageInfoMayTinh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // flowNavMayTinh
            //
            this.flowNavMayTinh.AutoSize = true;
            this.flowNavMayTinh.Controls.Add(this.label10);
            this.flowNavMayTinh.Controls.Add(this.cbxPageSizeMayTinh);
            this.flowNavMayTinh.Controls.Add(this.btnFirstMayTinh);
            this.flowNavMayTinh.Controls.Add(this.btnPrevMayTinh);
            this.flowNavMayTinh.Controls.Add(this.lblPageMayTinh);
            this.flowNavMayTinh.Controls.Add(this.numPageMayTinh);
            this.flowNavMayTinh.Controls.Add(this.lblPagesMayTinh);
            this.flowNavMayTinh.Controls.Add(this.btnNextMayTinh);
            this.flowNavMayTinh.Controls.Add(this.btnLastMayTinh);
            this.flowNavMayTinh.Dock = System.Windows.Forms.DockStyle.Right;
            this.flowNavMayTinh.Location = new System.Drawing.Point(978, 3);
            this.flowNavMayTinh.Name = "flowNavMayTinh";
            this.flowNavMayTinh.Size = new System.Drawing.Size(278, 30);
            this.flowNavMayTinh.TabIndex = 1;
            this.flowNavMayTinh.WrapContents = false;
            //
            // label10
            //
            this.label10.AutoSize = true;
            this.label10.Margin = new System.Windows.Forms.Padding(3, 7, 0, 0);
            this.label10.Name = "label10";
            this.label10.TabIndex = 0;
            this.label10.Text = "Số bản ghi / trang:";
            //
            // cbxPageSizeMayTinh
            //
            this.cbxPageSizeMayTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxPageSizeMayTinh.FormattingEnabled = true;
            this.cbxPageSizeMayTinh.Margin = new System.Windows.Forms.Padding(3, 3, 6, 0);
            this.cbxPageSizeMayTinh.Name = "cbxPageSizeMayTinh";
            this.cbxPageSizeMayTinh.Size = new System.Drawing.Size(70, 23);
            this.cbxPageSizeMayTinh.TabIndex = 1;
            //
            // btnPrevMayTinh
            //
            this.btnPrevMayTinh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 0);
            this.btnPrevMayTinh.Name = "btnPrevMayTinh";
            this.btnPrevMayTinh.Size = new System.Drawing.Size(34, 25);
            this.btnPrevMayTinh.TabIndex = 2;
            this.btnPrevMayTinh.Text = "‹";
            this.btnPrevMayTinh.UseVisualStyleBackColor = true;
            //
            // btnNextMayTinh
            //
            this.btnNextMayTinh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 0);
            this.btnNextMayTinh.Name = "btnNextMayTinh";
            this.btnNextMayTinh.Size = new System.Drawing.Size(34, 25);
            this.btnNextMayTinh.TabIndex = 3;
            this.btnNextMayTinh.Text = "›";
            this.btnNextMayTinh.UseVisualStyleBackColor = true;
            // 
            // btnFirstMayTinh
            // 
            this.btnFirstMayTinh.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.btnFirstMayTinh.Name = "btnFirstMayTinh";
            this.btnFirstMayTinh.Size = new System.Drawing.Size(34, 25);
            this.btnFirstMayTinh.Text = "«";
            this.btnFirstMayTinh.UseVisualStyleBackColor = true;
            this.btnFirstMayTinh.Click += new System.EventHandler(this.btnFirstMayTinh_Click);
            // 
            // lblPageMayTinh
            // 
            this.lblPageMayTinh.AutoSize = true;
            this.lblPageMayTinh.Margin = new System.Windows.Forms.Padding(6, 7, 0, 0);
            this.lblPageMayTinh.Name = "lblPageMayTinh";
            this.lblPageMayTinh.Text = "Trang";
            // 
            // numPageMayTinh
            // 
            this.numPageMayTinh.Margin = new System.Windows.Forms.Padding(3);
            this.numPageMayTinh.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPageMayTinh.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPageMayTinh.Name = "numPageMayTinh";
            this.numPageMayTinh.Size = new System.Drawing.Size(70, 23);
            this.numPageMayTinh.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPageMayTinh.ValueChanged += new System.EventHandler(this.numPageMayTinh_ValueChanged);
            // 
            // lblPagesMayTinh
            // 
            this.lblPagesMayTinh.AutoSize = true;
            this.lblPagesMayTinh.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.lblPagesMayTinh.Name = "lblPagesMayTinh";
            this.lblPagesMayTinh.Text = "/ 1";
            // 
            // btnLastMayTinh
            // 
            this.btnLastMayTinh.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.btnLastMayTinh.Name = "btnLastMayTinh";
            this.btnLastMayTinh.Size = new System.Drawing.Size(34, 25);
            this.btnLastMayTinh.Text = "»";
            this.btnLastMayTinh.UseVisualStyleBackColor = true;
            this.btnLastMayTinh.Click += new System.EventHandler(this.btnLastMayTinh_Click);
            //
            // frmBaoCaoCanhBao
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1264, 851);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.panelFilter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "frmBaoCaoCanhBao";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "BÁO CÁO CẢNH BÁO";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmSummaryReports_FormClosing);
            this.Load += new System.EventHandler(this.frmRevenuesReports_Load);
            this.panelFilter.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTuKyThuat)).EndInit();
            this.panelPaginationTuKyThuat.ResumeLayout(false);
            this.panelPaginationTuKyThuat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPageTuKyThuat)).EndInit();
            this.flowNavTuKyThuat.ResumeLayout(false);
            this.flowNavTuKyThuat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMayTinh)).EndInit();
            this.panelPaginationMayTinh.ResumeLayout(false);
            this.panelPaginationMayTinh.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPageMayTinh)).EndInit();
            this.flowNavMayTinh.ResumeLayout(false);
            this.flowNavMayTinh.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.Label lineFilter;
        private System.Windows.Forms.Label lblQuick;
        private System.Windows.Forms.Button btnToday;
        private System.Windows.Forms.Button btnYesterday;
        private System.Windows.Forms.Button btnLast7Days;
        private System.Windows.Forms.Button btnThisMonth;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxReportType;
        private System.Windows.Forms.Label labelDateFrom;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.Label labelDateTo;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.Label labelMonth;
        private System.Windows.Forms.ComboBox cbxMonth;
        private System.Windows.Forms.Label labelYear;
        private System.Windows.Forms.ComboBox cbxYear;
        private System.Windows.Forms.CheckBox chkBaoCaoTuKyThuat;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbxTuKyThuat;
        private System.Windows.Forms.Label lblDisplay;
        private System.Windows.Forms.ComboBox cbxOrderTuKyThuat;
        private System.Windows.Forms.CheckBox chkBaoCaoMayTinhGiamSat;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbxMayTinhGiamSat;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbxOrderMayTinhGiamSat;
        private System.Windows.Forms.Button btnRunReport;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnPrintPreview;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Button btnExportPDF;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.DataGridView dataGridViewTuKyThuat;
        private System.Windows.Forms.DataGridViewTextBoxColumn STT;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ngay;
        private System.Windows.Forms.DataGridViewTextBoxColumn DiemGS;
        private System.Windows.Forms.DataGridViewTextBoxColumn HuongGS;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn TongXeDD;
        private System.Windows.Forms.DataGridViewTextBoxColumn TongXeTatCa;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panelPaginationTuKyThuat;
        private System.Windows.Forms.Label lblPageInfoTuKyThuat;
        private System.Windows.Forms.FlowLayoutPanel flowNavTuKyThuat;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbxPageSizeTuKyThuat;
        private System.Windows.Forms.Button btnPrevTuKyThuat;
        private System.Windows.Forms.Button btnNextTuKyThuat;
        private System.Windows.Forms.Button btnFirstTuKyThuat;
        private System.Windows.Forms.Label lblPageTuKyThuat;
        private System.Windows.Forms.NumericUpDown numPageTuKyThuat;
        private System.Windows.Forms.Label lblPagesTuKyThuat;
        private System.Windows.Forms.Button btnLastTuKyThuat;
        private System.Windows.Forms.DataGridView dataGridViewMayTinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panelPaginationMayTinh;
        private System.Windows.Forms.Label lblPageInfoMayTinh;
        private System.Windows.Forms.FlowLayoutPanel flowNavMayTinh;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cbxPageSizeMayTinh;
        private System.Windows.Forms.Button btnPrevMayTinh;
        private System.Windows.Forms.Button btnNextMayTinh;
        private System.Windows.Forms.Button btnFirstMayTinh;
        private System.Windows.Forms.Label lblPageMayTinh;
        private System.Windows.Forms.NumericUpDown numPageMayTinh;
        private System.Windows.Forms.Label lblPagesMayTinh;
        private System.Windows.Forms.Button btnLastMayTinh;
    }
}
