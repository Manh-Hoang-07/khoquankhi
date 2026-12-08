namespace STM_AnNinh.Forms.Reports
{
    partial class StatisticsReportForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            this.split = new System.Windows.Forms.SplitContainer();
            this.grid = new System.Windows.Forms.DataGridView();
            this.chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.flowRoot = new System.Windows.Forms.FlowLayoutPanel();
            this.time = new STM_AnNinh.Controls.Reports.TimeRangePicker();
            this.flowRow = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSource = new System.Windows.Forms.Label();
            this.cbxSource = new System.Windows.Forms.ComboBox();
            this.lblMode = new System.Windows.Forms.Label();
            this.cbxMode = new System.Windows.Forms.ComboBox();
            this.lblGrouping = new System.Windows.Forms.Label();
            this.cbxGrouping = new System.Windows.Forms.ComboBox();
            this.lblCamera = new System.Windows.Forms.Label();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.platePanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPlate = new System.Windows.Forms.Label();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.lblVehicle = new System.Windows.Forms.Label();
            this.cbxVehicleType = new System.Windows.Forms.ComboBox();
            this.lblPlateColor = new System.Windows.Forms.Label();
            this.cbxPlateColor = new System.Windows.Forms.ComboBox();
            this.lblTop = new System.Windows.Forms.Label();
            this.numTop = new System.Windows.Forms.NumericUpDown();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnExcel = new System.Windows.Forms.Button();
            this.btnPdf = new System.Windows.Forms.Button();
            this.btnCsv = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            this.split.Panel1.SuspendLayout();
            this.split.Panel2.SuspendLayout();
            this.split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).BeginInit();
            this.pnlTop.SuspendLayout();
            this.flowRoot.SuspendLayout();
            this.flowRow.SuspendLayout();
            this.platePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTop)).BeginInit();
            this.flowButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // split
            // 
            this.split.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split.Location = new System.Drawing.Point(0, 229);
            this.split.Name = "split";
            this.split.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // split.Panel1
            // 
            this.split.Panel1.Controls.Add(this.grid);
            // 
            // split.Panel2
            // 
            this.split.Panel2.BackColor = System.Drawing.Color.White;
            this.split.Panel2.Controls.Add(this.chart);
            this.split.Size = new System.Drawing.Size(1000, 385);
            this.split.SplitterDistance = 190;
            this.split.TabIndex = 0;
            // 
            // grid
            // 
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 0);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(1000, 190);
            this.grid.TabIndex = 0;
            // 
            // chart
            // 
            this.chart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chart.Location = new System.Drawing.Point(0, 0);
            this.chart.Name = "chart";
            this.chart.Size = new System.Drawing.Size(1000, 191);
            this.chart.TabIndex = 0;
            this.chart.Text = "chart";
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Location = new System.Drawing.Point(0, 614);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblStatus.Size = new System.Drawing.Size(1000, 26);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Chọn thời gian, cách thống kê rồi bấm Thống kê.";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlTop
            // 
            this.pnlTop.AutoSize = true;
            this.pnlTop.Controls.Add(this.flowRoot);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 36);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Padding = new System.Windows.Forms.Padding(8, 6, 8, 4);
            this.pnlTop.Size = new System.Drawing.Size(1000, 193);
            this.pnlTop.TabIndex = 2;
            // 
            // flowRoot
            // 
            this.flowRoot.AutoSize = true;
            this.flowRoot.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowRoot.Controls.Add(this.time);
            this.flowRoot.Controls.Add(this.flowRow);
            this.flowRoot.Controls.Add(this.platePanel);
            this.flowRoot.Controls.Add(this.flowButtons);
            this.flowRoot.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowRoot.Location = new System.Drawing.Point(8, 6);
            this.flowRoot.Name = "flowRoot";
            this.flowRoot.Size = new System.Drawing.Size(966, 180);
            this.flowRoot.TabIndex = 0;
            this.flowRoot.WrapContents = false;
            // 
            // time
            // 
            this.time.AutoSize = true;
            this.time.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.time.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.time.Location = new System.Drawing.Point(3, 3);
            this.time.Name = "time";
            this.time.Size = new System.Drawing.Size(475, 82);
            this.time.TabIndex = 0;
            this.time.RangeChanged += new System.EventHandler(this.time_RangeChanged);
            // 
            // flowRow
            // 
            this.flowRow.AutoSize = true;
            this.flowRow.Controls.Add(this.lblSource);
            this.flowRow.Controls.Add(this.cbxSource);
            this.flowRow.Controls.Add(this.lblMode);
            this.flowRow.Controls.Add(this.cbxMode);
            this.flowRow.Controls.Add(this.lblGrouping);
            this.flowRow.Controls.Add(this.cbxGrouping);
            this.flowRow.Controls.Add(this.lblCamera);
            this.flowRow.Controls.Add(this.cbxCamera);
            this.flowRow.Location = new System.Drawing.Point(0, 90);
            this.flowRow.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.flowRow.Name = "flowRow";
            this.flowRow.Size = new System.Drawing.Size(966, 26);
            this.flowRow.TabIndex = 1;
            this.flowRow.WrapContents = false;
            // 
            // lblSource
            // 
            this.lblSource.Location = new System.Drawing.Point(0, 2);
            this.lblSource.Margin = new System.Windows.Forms.Padding(0, 2, 2, 0);
            this.lblSource.Name = "lblSource";
            this.lblSource.Size = new System.Drawing.Size(80, 24);
            this.lblSource.TabIndex = 0;
            this.lblSource.Text = "Loại sự kiện:";
            this.lblSource.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbxSource
            // 
            this.cbxSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxSource.FormattingEnabled = true;
            this.cbxSource.Location = new System.Drawing.Point(84, 2);
            this.cbxSource.Margin = new System.Windows.Forms.Padding(2, 2, 2, 0);
            this.cbxSource.Name = "cbxSource";
            this.cbxSource.Size = new System.Drawing.Size(220, 23);
            this.cbxSource.TabIndex = 1;
            this.cbxSource.SelectedIndexChanged += new System.EventHandler(this.cbxSource_SelectedIndexChanged);
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Location = new System.Drawing.Point(312, 2);
            this.lblMode.Margin = new System.Windows.Forms.Padding(6, 2, 2, 0);
            this.lblMode.MinimumSize = new System.Drawing.Size(0, 24);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(60, 24);
            this.lblMode.TabIndex = 2;
            this.lblMode.Text = "Thống kê:";
            this.lblMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbxMode
            // 
            this.cbxMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxMode.FormattingEnabled = true;
            this.cbxMode.Location = new System.Drawing.Point(376, 2);
            this.cbxMode.Margin = new System.Windows.Forms.Padding(2, 2, 2, 0);
            this.cbxMode.Name = "cbxMode";
            this.cbxMode.Size = new System.Drawing.Size(150, 23);
            this.cbxMode.TabIndex = 3;
            this.cbxMode.SelectedIndexChanged += new System.EventHandler(this.cbxMode_SelectedIndexChanged);
            // 
            // lblGrouping
            // 
            this.lblGrouping.AutoSize = true;
            this.lblGrouping.Location = new System.Drawing.Point(534, 2);
            this.lblGrouping.Margin = new System.Windows.Forms.Padding(6, 2, 2, 0);
            this.lblGrouping.MinimumSize = new System.Drawing.Size(0, 24);
            this.lblGrouping.Name = "lblGrouping";
            this.lblGrouping.Size = new System.Drawing.Size(63, 24);
            this.lblGrouping.TabIndex = 4;
            this.lblGrouping.Text = "Gom theo:";
            this.lblGrouping.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbxGrouping
            // 
            this.cbxGrouping.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxGrouping.FormattingEnabled = true;
            this.cbxGrouping.Location = new System.Drawing.Point(601, 2);
            this.cbxGrouping.Margin = new System.Windows.Forms.Padding(2, 2, 2, 0);
            this.cbxGrouping.Name = "cbxGrouping";
            this.cbxGrouping.Size = new System.Drawing.Size(100, 23);
            this.cbxGrouping.TabIndex = 5;
            this.cbxGrouping.SelectedIndexChanged += new System.EventHandler(this.cbxGrouping_SelectedIndexChanged);
            // 
            // lblCamera
            // 
            this.lblCamera.AutoSize = true;
            this.lblCamera.Location = new System.Drawing.Point(709, 2);
            this.lblCamera.Margin = new System.Windows.Forms.Padding(6, 2, 2, 0);
            this.lblCamera.MinimumSize = new System.Drawing.Size(0, 24);
            this.lblCamera.Name = "lblCamera";
            this.lblCamera.Size = new System.Drawing.Size(51, 24);
            this.lblCamera.TabIndex = 6;
            this.lblCamera.Text = "Camera:";
            this.lblCamera.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbxCamera
            // 
            this.cbxCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCamera.FormattingEnabled = true;
            this.cbxCamera.Location = new System.Drawing.Point(764, 2);
            this.cbxCamera.Margin = new System.Windows.Forms.Padding(2, 2, 2, 0);
            this.cbxCamera.Name = "cbxCamera";
            this.cbxCamera.Size = new System.Drawing.Size(200, 23);
            this.cbxCamera.TabIndex = 7;
            // 
            // platePanel
            // 
            this.platePanel.AutoSize = true;
            this.platePanel.Controls.Add(this.lblPlate);
            this.platePanel.Controls.Add(this.txtPlate);
            this.platePanel.Controls.Add(this.lblVehicle);
            this.platePanel.Controls.Add(this.cbxVehicleType);
            this.platePanel.Controls.Add(this.lblPlateColor);
            this.platePanel.Controls.Add(this.cbxPlateColor);
            this.platePanel.Controls.Add(this.lblTop);
            this.platePanel.Controls.Add(this.numTop);
            this.platePanel.Location = new System.Drawing.Point(0, 120);
            this.platePanel.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.platePanel.Name = "platePanel";
            this.platePanel.Size = new System.Drawing.Size(730, 26);
            this.platePanel.TabIndex = 2;
            this.platePanel.WrapContents = false;
            // 
            // lblPlate
            // 
            this.lblPlate.Location = new System.Drawing.Point(0, 2);
            this.lblPlate.Margin = new System.Windows.Forms.Padding(0, 2, 2, 0);
            this.lblPlate.Name = "lblPlate";
            this.lblPlate.Size = new System.Drawing.Size(80, 24);
            this.lblPlate.TabIndex = 0;
            this.lblPlate.Text = "Biển số:";
            this.lblPlate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPlate
            // 
            this.txtPlate.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPlate.Location = new System.Drawing.Point(84, 3);
            this.txtPlate.Margin = new System.Windows.Forms.Padding(2, 3, 2, 0);
            this.txtPlate.Name = "txtPlate";
            this.txtPlate.Size = new System.Drawing.Size(120, 23);
            this.txtPlate.TabIndex = 1;
            this.txtPlate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPlate_KeyDown);
            // 
            // lblVehicle
            // 
            this.lblVehicle.AutoSize = true;
            this.lblVehicle.Location = new System.Drawing.Point(212, 2);
            this.lblVehicle.Margin = new System.Windows.Forms.Padding(6, 2, 2, 0);
            this.lblVehicle.MinimumSize = new System.Drawing.Size(0, 24);
            this.lblVehicle.Name = "lblVehicle";
            this.lblVehicle.Size = new System.Drawing.Size(46, 24);
            this.lblVehicle.TabIndex = 2;
            this.lblVehicle.Text = "Loại xe:";
            this.lblVehicle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbxVehicleType
            // 
            this.cbxVehicleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxVehicleType.FormattingEnabled = true;
            this.cbxVehicleType.Location = new System.Drawing.Point(262, 2);
            this.cbxVehicleType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 0);
            this.cbxVehicleType.Name = "cbxVehicleType";
            this.cbxVehicleType.Size = new System.Drawing.Size(130, 23);
            this.cbxVehicleType.TabIndex = 3;
            // 
            // lblPlateColor
            // 
            this.lblPlateColor.AutoSize = true;
            this.lblPlateColor.Location = new System.Drawing.Point(400, 2);
            this.lblPlateColor.Margin = new System.Windows.Forms.Padding(6, 2, 2, 0);
            this.lblPlateColor.MinimumSize = new System.Drawing.Size(0, 24);
            this.lblPlateColor.Name = "lblPlateColor";
            this.lblPlateColor.Size = new System.Drawing.Size(60, 24);
            this.lblPlateColor.TabIndex = 4;
            this.lblPlateColor.Text = "Màu biển:";
            this.lblPlateColor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbxPlateColor
            // 
            this.cbxPlateColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxPlateColor.FormattingEnabled = true;
            this.cbxPlateColor.Location = new System.Drawing.Point(464, 2);
            this.cbxPlateColor.Margin = new System.Windows.Forms.Padding(2, 2, 2, 0);
            this.cbxPlateColor.Name = "cbxPlateColor";
            this.cbxPlateColor.Size = new System.Drawing.Size(90, 23);
            this.cbxPlateColor.TabIndex = 5;
            // 
            // lblTop
            // 
            this.lblTop.AutoSize = true;
            this.lblTop.Location = new System.Drawing.Point(562, 2);
            this.lblTop.Margin = new System.Windows.Forms.Padding(6, 2, 2, 0);
            this.lblTop.MinimumSize = new System.Drawing.Size(0, 24);
            this.lblTop.Name = "lblTop";
            this.lblTop.Size = new System.Drawing.Size(92, 24);
            this.lblTop.TabIndex = 6;
            this.lblTop.Text = "Số biển hiển thị:";
            this.lblTop.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numTop
            // 
            this.numTop.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numTop.Location = new System.Drawing.Point(658, 3);
            this.numTop.Margin = new System.Windows.Forms.Padding(2, 3, 2, 0);
            this.numTop.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numTop.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numTop.Name = "numTop";
            this.numTop.Size = new System.Drawing.Size(70, 23);
            this.numTop.TabIndex = 7;
            this.numTop.ThousandsSeparator = true;
            this.numTop.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // flowButtons
            // 
            this.flowButtons.AutoSize = true;
            this.flowButtons.Controls.Add(this.btnRun);
            this.flowButtons.Controls.Add(this.btnExcel);
            this.flowButtons.Controls.Add(this.btnPdf);
            this.flowButtons.Controls.Add(this.btnCsv);
            this.flowButtons.Location = new System.Drawing.Point(0, 152);
            this.flowButtons.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.flowButtons.Name = "flowButtons";
            this.flowButtons.Size = new System.Drawing.Size(394, 28);
            this.flowButtons.TabIndex = 3;
            this.flowButtons.WrapContents = false;
            // 
            // btnRun
            // 
            this.btnRun.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnRun.FlatAppearance.BorderSize = 0;
            this.btnRun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRun.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRun.ForeColor = System.Drawing.Color.White;
            this.btnRun.Location = new System.Drawing.Point(3, 0);
            this.btnRun.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(100, 28);
            this.btnRun.TabIndex = 0;
            this.btnRun.Text = "Thống kê";
            this.btnRun.UseVisualStyleBackColor = false;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // btnExcel
            // 
            this.btnExcel.Location = new System.Drawing.Point(109, 0);
            this.btnExcel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(90, 28);
            this.btnExcel.TabIndex = 1;
            this.btnExcel.Text = "Xuất Excel";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // btnPdf
            // 
            this.btnPdf.Location = new System.Drawing.Point(205, 0);
            this.btnPdf.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.Size = new System.Drawing.Size(90, 28);
            this.btnPdf.TabIndex = 2;
            this.btnPdf.Text = "Xuất PDF";
            this.btnPdf.UseVisualStyleBackColor = true;
            this.btnPdf.Click += new System.EventHandler(this.btnPdf_Click);
            // 
            // btnCsv
            // 
            this.btnCsv.Location = new System.Drawing.Point(301, 0);
            this.btnCsv.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.btnCsv.Name = "btnCsv";
            this.btnCsv.Size = new System.Drawing.Size(90, 28);
            this.btnCsv.TabIndex = 3;
            this.btnCsv.Text = "Xuất CSV";
            this.btnCsv.UseVisualStyleBackColor = true;
            this.btnCsv.Click += new System.EventHandler(this.btnCsv_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1000, 36);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Text = "BÁO CÁO THỐNG KÊ";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // StatisticsReportForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.split);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "StatisticsReportForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "BÁO CÁO THỐNG KÊ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.StatisticsReportForm_KeyDown);
            this.split.Panel1.ResumeLayout(false);
            this.split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
            this.split.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.flowRoot.ResumeLayout(false);
            this.flowRoot.PerformLayout();
            this.flowRow.ResumeLayout(false);
            this.flowRow.PerformLayout();
            this.platePanel.ResumeLayout(false);
            this.platePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTop)).EndInit();
            this.flowButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.SplitContainer split;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.FlowLayoutPanel flowRoot;
        private STM_AnNinh.Controls.Reports.TimeRangePicker time;
        private System.Windows.Forms.FlowLayoutPanel flowRow;
        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.ComboBox cbxSource;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.ComboBox cbxMode;
        private System.Windows.Forms.Label lblGrouping;
        private System.Windows.Forms.ComboBox cbxGrouping;
        private System.Windows.Forms.Label lblCamera;
        private System.Windows.Forms.ComboBox cbxCamera;
        private System.Windows.Forms.FlowLayoutPanel platePanel;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.Label lblVehicle;
        private System.Windows.Forms.ComboBox cbxVehicleType;
        private System.Windows.Forms.Label lblPlateColor;
        private System.Windows.Forms.ComboBox cbxPlateColor;
        private System.Windows.Forms.Label lblTop;
        private System.Windows.Forms.NumericUpDown numTop;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.Button btnPdf;
        private System.Windows.Forms.Button btnCsv;
        private System.Windows.Forms.Label lblTitle;
    }
}
