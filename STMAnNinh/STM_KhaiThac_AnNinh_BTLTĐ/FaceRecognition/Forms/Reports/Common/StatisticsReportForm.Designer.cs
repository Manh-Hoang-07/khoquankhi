namespace STM_KhaiThac_AnNinh.Forms.Reports.Common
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
            this.components = new System.ComponentModel.Container();
            this.split = new System.Windows.Forms.SplitContainer();
            this.grid = new System.Windows.Forms.DataGridView();
            this.chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.flowRoot = new System.Windows.Forms.FlowLayoutPanel();
            this.time = new STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker();
            this.tblRow = new System.Windows.Forms.TableLayoutPanel();
            this.flowFields = new System.Windows.Forms.FlowLayoutPanel();
            this.fieldSource = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSource = new System.Windows.Forms.Label();
            this.cbxSource = new System.Windows.Forms.ComboBox();
            this.fieldMode = new System.Windows.Forms.FlowLayoutPanel();
            this.lblMode = new System.Windows.Forms.Label();
            this.cbxMode = new System.Windows.Forms.ComboBox();
            this.fieldGrouping = new System.Windows.Forms.FlowLayoutPanel();
            this.lblGrouping = new System.Windows.Forms.Label();
            this.cbxGrouping = new System.Windows.Forms.ComboBox();
            this.fieldCamera = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCamera = new System.Windows.Forms.Label();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.fieldVehicle = new System.Windows.Forms.FlowLayoutPanel();
            this.lblVehicle = new System.Windows.Forms.Label();
            this.cbxVehicleType = new System.Windows.Forms.ComboBox();
            this.fieldPlateColor = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPlateColor = new System.Windows.Forms.Label();
            this.cbxPlateColor = new System.Windows.Forms.ComboBox();
            this.fieldPlateFormat = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPlateFormat = new System.Windows.Forms.Label();
            this.cbxPlateFormat = new System.Windows.Forms.ComboBox();
            this.btnRun = new FontAwesome.Sharp.IconButton();
            this.flowTools = new System.Windows.Forms.FlowLayoutPanel();
            this.btnExport = new FontAwesome.Sharp.IconButton();
            this.menuExport = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.miExcel = new System.Windows.Forms.ToolStripMenuItem();
            this.miPdf = new System.Windows.Forms.ToolStripMenuItem();
            this.miCsv = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            this.split.Panel1.SuspendLayout();
            this.split.Panel2.SuspendLayout();
            this.split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).BeginInit();
            this.pnlTop.SuspendLayout();
            this.flowRoot.SuspendLayout();
            this.tblRow.SuspendLayout();
            this.flowFields.SuspendLayout();
            this.fieldSource.SuspendLayout();
            this.fieldMode.SuspendLayout();
            this.fieldGrouping.SuspendLayout();
            this.fieldCamera.SuspendLayout();
            this.fieldVehicle.SuspendLayout();
            this.fieldPlateColor.SuspendLayout();
            this.fieldPlateFormat.SuspendLayout();
            this.flowTools.SuspendLayout();
            this.menuExport.SuspendLayout();
            this.SuspendLayout();
            // 
            // split
            // 
            this.split.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split.Location = new System.Drawing.Point(0, 172);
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
            this.split.Size = new System.Drawing.Size(1000, 442);
            this.split.SplitterDistance = 200;
            this.split.TabIndex = 0;
            // 
            // grid
            // 
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 0);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(1000, 200);
            this.grid.TabIndex = 0;
            // 
            // chart
            // 
            this.chart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chart.Location = new System.Drawing.Point(0, 0);
            this.chart.Name = "chart";
            this.chart.Size = new System.Drawing.Size(1000, 238);
            this.chart.TabIndex = 0;
            this.chart.Text = "chart";
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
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
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.flowRoot);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Padding = new System.Windows.Forms.Padding(12, 8, 12, 10);
            this.pnlTop.Size = new System.Drawing.Size(1000, 172);
            this.pnlTop.TabIndex = 2;
            this.pnlTop.SizeChanged += new System.EventHandler(this.pnlTop_SizeChanged);
            this.pnlTop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTop_Paint);
            // 
            // flowRoot
            // 
            this.flowRoot.AutoSize = true;
            this.flowRoot.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowRoot.Controls.Add(this.time);
            this.flowRoot.Controls.Add(this.tblRow);
            this.flowRoot.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowRoot.Location = new System.Drawing.Point(12, 8);
            this.flowRoot.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.flowRoot.Name = "flowRoot";
            this.flowRoot.Size = new System.Drawing.Size(976, 154);
            this.flowRoot.TabIndex = 0;
            this.flowRoot.WrapContents = false;
            // 
            // time
            // 
            this.time.AutoSize = true;
            this.time.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.time.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.time.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.time.Name = "time";
            this.time.Size = new System.Drawing.Size(560, 90);
            this.time.TabIndex = 0;
            this.time.RangeChanged += new System.EventHandler(this.time_RangeChanged);
            // 
            // tblRow
            // 
            this.tblRow.ColumnCount = 2;
            this.tblRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblRow.Controls.Add(this.flowFields, 0, 0);
            this.tblRow.Controls.Add(this.flowTools, 1, 0);
            this.tblRow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.tblRow.Name = "tblRow";
            this.tblRow.RowCount = 1;
            this.tblRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblRow.Size = new System.Drawing.Size(976, 48);
            this.tblRow.TabIndex = 1;
            // 
            // flowFields
            // 
            this.flowFields.AutoSize = true;
            this.flowFields.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowFields.Controls.Add(this.fieldSource);
            this.flowFields.Controls.Add(this.fieldMode);
            this.flowFields.Controls.Add(this.fieldGrouping);
            this.flowFields.Controls.Add(this.fieldCamera);
            this.flowFields.Controls.Add(this.fieldVehicle);
            this.flowFields.Controls.Add(this.fieldPlateColor);
            this.flowFields.Controls.Add(this.fieldPlateFormat);
            this.flowFields.Controls.Add(this.btnRun);
            this.flowFields.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.flowFields.Name = "flowFields";
            this.flowFields.Size = new System.Drawing.Size(800, 48);
            this.flowFields.TabIndex = 0;
            // 
            // fieldSource
            // 
            this.fieldSource.AutoSize = true;
            this.fieldSource.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.fieldSource.Controls.Add(this.lblSource);
            this.fieldSource.Controls.Add(this.cbxSource);
            this.fieldSource.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.fieldSource.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.fieldSource.Name = "fieldSource";
            this.fieldSource.Size = new System.Drawing.Size(160, 44);
            this.fieldSource.TabIndex = 0;
            this.fieldSource.WrapContents = false;
            // 
            // lblSource
            // 
            this.lblSource.AutoSize = true;
            this.lblSource.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblSource.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblSource.Margin = new System.Windows.Forms.Padding(1, 0, 0, 3);
            this.lblSource.Name = "lblSource";
            this.lblSource.Size = new System.Drawing.Size(60, 15);
            this.lblSource.TabIndex = 0;
            this.lblSource.Text = "Loại sự kiện";
            // 
            // cbxSource
            // 
            this.cbxSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxSource.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxSource.FormattingEnabled = true;
            this.cbxSource.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxSource.Name = "cbxSource";
            this.cbxSource.Size = new System.Drawing.Size(160, 25);
            this.cbxSource.TabIndex = 1;
            this.cbxSource.SelectedIndexChanged += new System.EventHandler(this.cbxSource_SelectedIndexChanged);
            // 
            // fieldMode
            // 
            this.fieldMode.AutoSize = true;
            this.fieldMode.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.fieldMode.Controls.Add(this.lblMode);
            this.fieldMode.Controls.Add(this.cbxMode);
            this.fieldMode.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.fieldMode.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.fieldMode.Name = "fieldMode";
            this.fieldMode.Size = new System.Drawing.Size(140, 44);
            this.fieldMode.TabIndex = 1;
            this.fieldMode.WrapContents = false;
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblMode.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblMode.Margin = new System.Windows.Forms.Padding(1, 0, 0, 3);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(60, 15);
            this.lblMode.TabIndex = 0;
            this.lblMode.Text = "Thống kê";
            // 
            // cbxMode
            // 
            this.cbxMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxMode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxMode.FormattingEnabled = true;
            this.cbxMode.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxMode.Name = "cbxMode";
            this.cbxMode.Size = new System.Drawing.Size(140, 25);
            this.cbxMode.TabIndex = 1;
            this.cbxMode.SelectedIndexChanged += new System.EventHandler(this.cbxMode_SelectedIndexChanged);
            // 
            // fieldGrouping
            // 
            this.fieldGrouping.AutoSize = true;
            this.fieldGrouping.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.fieldGrouping.Controls.Add(this.lblGrouping);
            this.fieldGrouping.Controls.Add(this.cbxGrouping);
            this.fieldGrouping.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.fieldGrouping.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.fieldGrouping.Name = "fieldGrouping";
            this.fieldGrouping.Size = new System.Drawing.Size(100, 44);
            this.fieldGrouping.TabIndex = 2;
            this.fieldGrouping.WrapContents = false;
            // 
            // lblGrouping
            // 
            this.lblGrouping.AutoSize = true;
            this.lblGrouping.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblGrouping.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblGrouping.Margin = new System.Windows.Forms.Padding(1, 0, 0, 3);
            this.lblGrouping.Name = "lblGrouping";
            this.lblGrouping.Size = new System.Drawing.Size(60, 15);
            this.lblGrouping.TabIndex = 0;
            this.lblGrouping.Text = "Gom theo";
            // 
            // cbxGrouping
            // 
            this.cbxGrouping.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxGrouping.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxGrouping.FormattingEnabled = true;
            this.cbxGrouping.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxGrouping.Name = "cbxGrouping";
            this.cbxGrouping.Size = new System.Drawing.Size(100, 25);
            this.cbxGrouping.TabIndex = 1;
            this.cbxGrouping.SelectedIndexChanged += new System.EventHandler(this.cbxGrouping_SelectedIndexChanged);
            // 
            // fieldCamera
            // 
            this.fieldCamera.AutoSize = true;
            this.fieldCamera.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.fieldCamera.Controls.Add(this.lblCamera);
            this.fieldCamera.Controls.Add(this.cbxCamera);
            this.fieldCamera.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.fieldCamera.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.fieldCamera.Name = "fieldCamera";
            this.fieldCamera.Size = new System.Drawing.Size(180, 44);
            this.fieldCamera.TabIndex = 3;
            this.fieldCamera.WrapContents = false;
            // 
            // lblCamera
            // 
            this.lblCamera.AutoSize = true;
            this.lblCamera.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblCamera.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblCamera.Margin = new System.Windows.Forms.Padding(1, 0, 0, 3);
            this.lblCamera.Name = "lblCamera";
            this.lblCamera.Size = new System.Drawing.Size(60, 15);
            this.lblCamera.TabIndex = 0;
            this.lblCamera.Text = "Camera";
            // 
            // cbxCamera
            // 
            this.cbxCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCamera.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxCamera.FormattingEnabled = true;
            this.cbxCamera.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxCamera.Name = "cbxCamera";
            this.cbxCamera.Size = new System.Drawing.Size(180, 25);
            this.cbxCamera.TabIndex = 1;
            // 
            // fieldVehicle
            // 
            this.fieldVehicle.AutoSize = true;
            this.fieldVehicle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.fieldVehicle.Controls.Add(this.lblVehicle);
            this.fieldVehicle.Controls.Add(this.cbxVehicleType);
            this.fieldVehicle.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.fieldVehicle.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.fieldVehicle.Name = "fieldVehicle";
            this.fieldVehicle.Size = new System.Drawing.Size(120, 44);
            this.fieldVehicle.TabIndex = 5;
            this.fieldVehicle.WrapContents = false;
            // 
            // lblVehicle
            // 
            this.lblVehicle.AutoSize = true;
            this.lblVehicle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblVehicle.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblVehicle.Margin = new System.Windows.Forms.Padding(1, 0, 0, 3);
            this.lblVehicle.Name = "lblVehicle";
            this.lblVehicle.Size = new System.Drawing.Size(60, 15);
            this.lblVehicle.TabIndex = 0;
            this.lblVehicle.Text = "Loại xe";
            // 
            // cbxVehicleType
            // 
            this.cbxVehicleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxVehicleType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxVehicleType.FormattingEnabled = true;
            this.cbxVehicleType.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxVehicleType.Name = "cbxVehicleType";
            this.cbxVehicleType.Size = new System.Drawing.Size(120, 25);
            this.cbxVehicleType.TabIndex = 1;
            // 
            // fieldPlateColor
            // 
            this.fieldPlateColor.AutoSize = true;
            this.fieldPlateColor.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.fieldPlateColor.Controls.Add(this.lblPlateColor);
            this.fieldPlateColor.Controls.Add(this.cbxPlateColor);
            this.fieldPlateColor.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.fieldPlateColor.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.fieldPlateColor.Name = "fieldPlateColor";
            this.fieldPlateColor.Size = new System.Drawing.Size(90, 44);
            this.fieldPlateColor.TabIndex = 6;
            this.fieldPlateColor.WrapContents = false;
            // 
            // lblPlateColor
            // 
            this.lblPlateColor.AutoSize = true;
            this.lblPlateColor.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblPlateColor.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblPlateColor.Margin = new System.Windows.Forms.Padding(1, 0, 0, 3);
            this.lblPlateColor.Name = "lblPlateColor";
            this.lblPlateColor.Size = new System.Drawing.Size(60, 15);
            this.lblPlateColor.TabIndex = 0;
            this.lblPlateColor.Text = "Màu biển";
            // 
            // cbxPlateColor
            // 
            this.cbxPlateColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxPlateColor.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxPlateColor.FormattingEnabled = true;
            this.cbxPlateColor.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxPlateColor.Name = "cbxPlateColor";
            this.cbxPlateColor.Size = new System.Drawing.Size(90, 25);
            this.cbxPlateColor.TabIndex = 1;
            // 
            // fieldPlateFormat
            // 
            this.fieldPlateFormat.AutoSize = true;
            this.fieldPlateFormat.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.fieldPlateFormat.Controls.Add(this.lblPlateFormat);
            this.fieldPlateFormat.Controls.Add(this.cbxPlateFormat);
            this.fieldPlateFormat.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.fieldPlateFormat.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.fieldPlateFormat.Name = "fieldPlateFormat";
            this.fieldPlateFormat.Size = new System.Drawing.Size(140, 44);
            this.fieldPlateFormat.TabIndex = 6;
            this.fieldPlateFormat.WrapContents = false;
            // 
            // lblPlateFormat
            // 
            this.lblPlateFormat.AutoSize = true;
            this.lblPlateFormat.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblPlateFormat.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblPlateFormat.Margin = new System.Windows.Forms.Padding(1, 0, 0, 3);
            this.lblPlateFormat.Name = "lblPlateFormat";
            this.lblPlateFormat.Size = new System.Drawing.Size(90, 15);
            this.lblPlateFormat.TabIndex = 0;
            this.lblPlateFormat.Text = "Định dạng biển";
            // 
            // cbxPlateFormat
            // 
            this.cbxPlateFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxPlateFormat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxPlateFormat.FormattingEnabled = true;
            this.cbxPlateFormat.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxPlateFormat.Name = "cbxPlateFormat";
            this.cbxPlateFormat.Size = new System.Drawing.Size(140, 25);
            this.cbxPlateFormat.TabIndex = 1;
            // 
            // btnRun
            // 
            this.btnRun.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnRun.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRun.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnRun.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 98, 196);
            this.btnRun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRun.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRun.ForeColor = System.Drawing.Color.White;
            this.btnRun.IconChar = FontAwesome.Sharp.IconChar.ChartColumn;
            this.btnRun.IconColor = System.Drawing.Color.White;
            this.btnRun.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnRun.IconSize = 15;
            this.btnRun.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRun.Margin = new System.Windows.Forms.Padding(4, 18, 0, 4);
            this.btnRun.Name = "btnRun";
            this.btnRun.Padding = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.btnRun.Size = new System.Drawing.Size(104, 25);
            this.btnRun.TabIndex = 8;
            this.btnRun.Text = "Thống kê";
            this.btnRun.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRun.UseVisualStyleBackColor = false;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // flowTools
            // 
            this.flowTools.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.flowTools.AutoSize = true;
            this.flowTools.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowTools.Controls.Add(this.btnExport);
            this.flowTools.Margin = new System.Windows.Forms.Padding(16, 0, 0, 4);
            this.flowTools.Name = "flowTools";
            this.flowTools.Size = new System.Drawing.Size(124, 25);
            this.flowTools.TabIndex = 1;
            this.flowTools.WrapContents = false;
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.White;
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnExport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExport.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.btnExport.IconChar = FontAwesome.Sharp.IconChar.FileArrowDown;
            this.btnExport.IconColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.btnExport.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnExport.IconSize = 15;
            this.btnExport.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnExport.Name = "btnExport";
            this.btnExport.Padding = new System.Windows.Forms.Padding(8, 0, 22, 0);
            this.btnExport.Size = new System.Drawing.Size(124, 25);
            this.btnExport.TabIndex = 0;
            this.btnExport.Text = "Xuất file";
            this.btnExport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            this.btnExport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExport.Paint += new System.Windows.Forms.PaintEventHandler(this.DropDownButton_Paint);
            // 
            // menuExport
            // 
            this.menuExport.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.miExcel, this.miPdf, this.miCsv });
            this.menuExport.Name = "menuExport";
            this.menuExport.Size = new System.Drawing.Size(170, 76);
            // 
            // miExcel
            // 
            this.miExcel.Name = "miExcel";
            this.miExcel.Size = new System.Drawing.Size(169, 24);
            this.miExcel.Text = "Excel (.xlsx)";
            this.miExcel.Click += new System.EventHandler(this.miExcel_Click);
            // 
            // miPdf
            // 
            this.miPdf.Name = "miPdf";
            this.miPdf.Size = new System.Drawing.Size(169, 24);
            this.miPdf.Text = "PDF (.pdf)";
            this.miPdf.Click += new System.EventHandler(this.miPdf_Click);
            // 
            // miCsv
            // 
            this.miCsv.Name = "miCsv";
            this.miCsv.Size = new System.Drawing.Size(169, 24);
            this.miCsv.Text = "CSV (.csv)";
            this.miCsv.Click += new System.EventHandler(this.miCsv_Click);
            // 
            // toolTip
            // 
            this.toolTip.SetToolTip(this.btnExport, "Xuất dữ liệu ra file");
            // 
            // StatisticsReportForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.split);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.pnlTop);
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
            this.menuExport.ResumeLayout(false);
            this.flowTools.ResumeLayout(false);
            this.flowTools.PerformLayout();
            this.fieldPlateColor.ResumeLayout(false);
            this.fieldPlateColor.PerformLayout();
            this.fieldPlateFormat.ResumeLayout(false);
            this.fieldPlateFormat.PerformLayout();
            this.fieldVehicle.ResumeLayout(false);
            this.fieldVehicle.PerformLayout();
            this.fieldCamera.ResumeLayout(false);
            this.fieldCamera.PerformLayout();
            this.fieldGrouping.ResumeLayout(false);
            this.fieldGrouping.PerformLayout();
            this.fieldMode.ResumeLayout(false);
            this.fieldMode.PerformLayout();
            this.fieldSource.ResumeLayout(false);
            this.fieldSource.PerformLayout();
            this.flowFields.ResumeLayout(false);
            this.flowFields.PerformLayout();
            this.tblRow.ResumeLayout(false);
            this.tblRow.PerformLayout();
            this.flowRoot.ResumeLayout(false);
            this.flowRoot.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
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
        private STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker time;
        private System.Windows.Forms.TableLayoutPanel tblRow;
        private System.Windows.Forms.FlowLayoutPanel flowFields;
        private System.Windows.Forms.FlowLayoutPanel fieldSource;
        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.ComboBox cbxSource;
        private System.Windows.Forms.FlowLayoutPanel fieldMode;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.ComboBox cbxMode;
        private System.Windows.Forms.FlowLayoutPanel fieldGrouping;
        private System.Windows.Forms.Label lblGrouping;
        private System.Windows.Forms.ComboBox cbxGrouping;
        private System.Windows.Forms.FlowLayoutPanel fieldCamera;
        private System.Windows.Forms.Label lblCamera;
        private System.Windows.Forms.ComboBox cbxCamera;
        private System.Windows.Forms.FlowLayoutPanel fieldVehicle;
        private System.Windows.Forms.Label lblVehicle;
        private System.Windows.Forms.ComboBox cbxVehicleType;
        private System.Windows.Forms.FlowLayoutPanel fieldPlateColor;
        private System.Windows.Forms.Label lblPlateColor;
        private System.Windows.Forms.ComboBox cbxPlateColor;
        private System.Windows.Forms.FlowLayoutPanel fieldPlateFormat;
        private System.Windows.Forms.Label lblPlateFormat;
        private System.Windows.Forms.ComboBox cbxPlateFormat;
        private FontAwesome.Sharp.IconButton btnRun;
        private System.Windows.Forms.FlowLayoutPanel flowTools;
        private FontAwesome.Sharp.IconButton btnExport;
        private System.Windows.Forms.ContextMenuStrip menuExport;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ToolStripMenuItem miExcel;
        private System.Windows.Forms.ToolStripMenuItem miPdf;
        private System.Windows.Forms.ToolStripMenuItem miCsv;
    }
}
