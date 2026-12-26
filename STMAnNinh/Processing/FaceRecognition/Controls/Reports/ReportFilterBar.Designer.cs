namespace STM_AnNinh.Controls.Reports
{
    partial class ReportFilterBar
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

        #region Component Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.flowRoot = new System.Windows.Forms.FlowLayoutPanel();
            this.time = new STM_AnNinh.Controls.Reports.TimeRangePicker();
            this.tblRow = new System.Windows.Forms.TableLayoutPanel();
            this.flowFields = new System.Windows.Forms.FlowLayoutPanel();
            this.fieldSource = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSource = new System.Windows.Forms.Label();
            this.cbxSource = new System.Windows.Forms.ComboBox();
            this.fieldPlate = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPlate = new System.Windows.Forms.Label();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.fieldCamera = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCamera = new System.Windows.Forms.Label();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.fieldVehicle = new System.Windows.Forms.FlowLayoutPanel();
            this.lblVehicle = new System.Windows.Forms.Label();
            this.cbxVehicleType = new System.Windows.Forms.ComboBox();
            this.fieldPlateColor = new System.Windows.Forms.FlowLayoutPanel();
            this.fieldGroup = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPlateColor = new System.Windows.Forms.Label();
            this.lblGroup = new System.Windows.Forms.Label();
            this.cbxPlateColor = new System.Windows.Forms.ComboBox();
            this.fieldPlateFormat = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPlateFormat = new System.Windows.Forms.Label();
            this.cbxPlateFormat = new System.Windows.Forms.ComboBox();
            this.cbxGroup = new System.Windows.Forms.ComboBox();
            this.chkDeleted = new System.Windows.Forms.CheckBox();
            this.btnSearch = new FontAwesome.Sharp.IconButton();
            this.flowTools = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSort = new FontAwesome.Sharp.IconButton();
            this.btnExport = new FontAwesome.Sharp.IconButton();
            this.menuSort = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuExport = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.miNewest = new System.Windows.Forms.ToolStripMenuItem();
            this.miOldest = new System.Windows.Forms.ToolStripMenuItem();
            this.miExcel = new System.Windows.Forms.ToolStripMenuItem();
            this.miPdf = new System.Windows.Forms.ToolStripMenuItem();
            this.miCsv = new System.Windows.Forms.ToolStripMenuItem();
            this.flowRoot.SuspendLayout();
            this.tblRow.SuspendLayout();
            this.flowFields.SuspendLayout();
            this.fieldSource.SuspendLayout();
            this.fieldPlate.SuspendLayout();
            this.fieldCamera.SuspendLayout();
            this.fieldVehicle.SuspendLayout();
            this.fieldPlateColor.SuspendLayout();
            this.fieldPlateFormat.SuspendLayout();
            this.fieldGroup.SuspendLayout();
            this.flowTools.SuspendLayout();
            this.menuSort.SuspendLayout();
            this.menuExport.SuspendLayout();
            this.SuspendLayout();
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
            this.flowRoot.Size = new System.Drawing.Size(1000, 170);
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
            this.tblRow.Size = new System.Drawing.Size(1000, 48);
            this.tblRow.TabIndex = 1;
            // 
            // flowFields
            // 
            this.flowFields.AutoSize = true;
            this.flowFields.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowFields.Controls.Add(this.fieldSource);
            this.flowFields.Controls.Add(this.fieldPlate);
            this.flowFields.Controls.Add(this.fieldCamera);
            this.flowFields.Controls.Add(this.fieldVehicle);
            this.flowFields.Controls.Add(this.fieldPlateColor);
            this.flowFields.Controls.Add(this.fieldPlateFormat);
            this.flowFields.Controls.Add(this.fieldGroup);
            this.flowFields.Controls.Add(this.chkDeleted);
            this.flowFields.Controls.Add(this.btnSearch);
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
            this.fieldSource.Size = new System.Drawing.Size(170, 44);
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
            this.cbxSource.Size = new System.Drawing.Size(170, 25);
            this.cbxSource.TabIndex = 1;
            this.cbxSource.SelectedIndexChanged += new System.EventHandler(this.cbxSource_SelectedIndexChanged);
            // 
            // fieldPlate
            // 
            this.fieldPlate.AutoSize = true;
            this.fieldPlate.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.fieldPlate.Controls.Add(this.lblPlate);
            this.fieldPlate.Controls.Add(this.txtPlate);
            this.fieldPlate.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.fieldPlate.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.fieldPlate.Name = "fieldPlate";
            this.fieldPlate.Size = new System.Drawing.Size(120, 44);
            this.fieldPlate.TabIndex = 1;
            this.fieldPlate.WrapContents = false;
            // 
            // lblPlate
            // 
            this.lblPlate.AutoSize = true;
            this.lblPlate.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblPlate.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblPlate.Margin = new System.Windows.Forms.Padding(1, 0, 0, 3);
            this.lblPlate.Name = "lblPlate";
            this.lblPlate.Size = new System.Drawing.Size(60, 15);
            this.lblPlate.TabIndex = 0;
            this.lblPlate.Text = "Biển số";
            // 
            // txtPlate
            // 
            this.txtPlate.AutoSize = false;
            this.txtPlate.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPlate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPlate.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.txtPlate.Name = "txtPlate";
            this.txtPlate.Size = new System.Drawing.Size(120, 25);
            this.txtPlate.TabIndex = 1;
            this.txtPlate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPlate_KeyDown);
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
            this.fieldCamera.Size = new System.Drawing.Size(200, 44);
            this.fieldCamera.TabIndex = 2;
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
            this.cbxCamera.Size = new System.Drawing.Size(200, 25);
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
            this.fieldVehicle.Size = new System.Drawing.Size(130, 44);
            this.fieldVehicle.TabIndex = 3;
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
            this.cbxVehicleType.Size = new System.Drawing.Size(130, 25);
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
            this.fieldPlateColor.Size = new System.Drawing.Size(100, 44);
            this.fieldPlateColor.TabIndex = 4;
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
            this.cbxPlateColor.Size = new System.Drawing.Size(100, 25);
            this.cbxPlateColor.TabIndex = 1;
            // 
            // fieldGroup
            // 
            this.fieldGroup.AutoSize = true;
            this.fieldGroup.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.fieldGroup.Controls.Add(this.lblGroup);
            this.fieldGroup.Controls.Add(this.cbxGroup);
            this.fieldGroup.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.fieldGroup.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.fieldGroup.Name = "fieldGroup";
            this.fieldGroup.Size = new System.Drawing.Size(160, 44);
            this.fieldGroup.TabIndex = 5;
            this.fieldGroup.WrapContents = false;
            // 
            // lblGroup
            // 
            this.lblGroup.AutoSize = true;
            this.lblGroup.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblGroup.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblGroup.Margin = new System.Windows.Forms.Padding(1, 0, 0, 3);
            this.lblGroup.Name = "lblGroup";
            this.lblGroup.Size = new System.Drawing.Size(60, 15);
            this.lblGroup.TabIndex = 0;
            this.lblGroup.Text = "Nhóm";
            // 
            // cbxGroup
            // 
            this.cbxGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxGroup.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxGroup.FormattingEnabled = true;
            this.cbxGroup.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxGroup.Name = "cbxGroup";
            this.cbxGroup.Size = new System.Drawing.Size(160, 25);
            this.cbxGroup.TabIndex = 1;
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
            this.fieldPlateFormat.TabIndex = 4;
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
            // chkDeleted
            // 
            this.chkDeleted.AutoSize = true;
            this.chkDeleted.Margin = new System.Windows.Forms.Padding(0, 22, 12, 4);
            this.chkDeleted.Name = "chkDeleted";
            this.chkDeleted.TabIndex = 6;
            this.chkDeleted.Text = "Xóa tạm";
            this.chkDeleted.UseVisualStyleBackColor = true;
            this.chkDeleted.Visible = false;
            this.chkDeleted.CheckedChanged += new System.EventHandler(this.chkDeleted_CheckedChanged);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 98, 196);
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnSearch.IconColor = System.Drawing.Color.White;
            this.btnSearch.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSearch.IconSize = 15;
            this.btnSearch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4, 18, 0, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Padding = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.btnSearch.Size = new System.Drawing.Size(104, 25);
            this.btnSearch.TabIndex = 6;
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // flowTools
            // 
            this.flowTools.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.flowTools.AutoSize = true;
            this.flowTools.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowTools.Controls.Add(this.btnSort);
            this.flowTools.Controls.Add(this.btnExport);
            this.flowTools.Margin = new System.Windows.Forms.Padding(16, 0, 0, 4);
            this.flowTools.Name = "flowTools";
            this.flowTools.Size = new System.Drawing.Size(240, 25);
            this.flowTools.TabIndex = 1;
            this.flowTools.WrapContents = false;
            // 
            // btnSort
            // 
            this.btnSort.BackColor = System.Drawing.Color.White;
            this.btnSort.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSort.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnSort.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnSort.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSort.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSort.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.btnSort.IconChar = FontAwesome.Sharp.IconChar.ArrowDownWideShort;
            this.btnSort.IconColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.btnSort.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSort.IconSize = 15;
            this.btnSort.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSort.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnSort.Name = "btnSort";
            this.btnSort.Padding = new System.Windows.Forms.Padding(8, 0, 22, 0);
            this.btnSort.Size = new System.Drawing.Size(124, 25);
            this.btnSort.TabIndex = 0;
            this.btnSort.Text = "Mới nhất";
            this.btnSort.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSort.UseVisualStyleBackColor = false;
            this.btnSort.Click += new System.EventHandler(this.btnSort_Click);
            this.btnSort.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSort.Paint += new System.Windows.Forms.PaintEventHandler(this.DropDownButton_Paint);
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
            this.btnExport.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.btnExport.Name = "btnExport";
            this.btnExport.Padding = new System.Windows.Forms.Padding(8, 0, 22, 0);
            this.btnExport.Size = new System.Drawing.Size(124, 25);
            this.btnExport.TabIndex = 1;
            this.btnExport.Text = "Xuất file";
            this.btnExport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            this.btnExport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExport.Paint += new System.Windows.Forms.PaintEventHandler(this.DropDownButton_Paint);
            // 
            // menuSort
            // 
            this.menuSort.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.miNewest, this.miOldest });
            this.menuSort.Name = "menuSort";
            this.menuSort.Size = new System.Drawing.Size(170, 52);
            // 
            // miNewest
            // 
            this.miNewest.Name = "miNewest";
            this.miNewest.Size = new System.Drawing.Size(169, 24);
            this.miNewest.Text = "Mới nhất trước";
            this.miNewest.Click += new System.EventHandler(this.miNewest_Click);
            // 
            // miOldest
            // 
            this.miOldest.Name = "miOldest";
            this.miOldest.Size = new System.Drawing.Size(169, 24);
            this.miOldest.Text = "Cũ nhất trước";
            this.miOldest.Click += new System.EventHandler(this.miOldest_Click);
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
            this.toolTip.SetToolTip(this.btnSort, "Sắp xếp");
            this.toolTip.SetToolTip(this.btnExport, "Xuất dữ liệu ra file");
            // 
            // ReportFilterBar
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.flowRoot);
            this.Dock = System.Windows.Forms.DockStyle.Top;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "ReportFilterBar";
            this.Padding = new System.Windows.Forms.Padding(12, 8, 12, 10);
            this.Size = new System.Drawing.Size(1024, 190);
            this.menuExport.ResumeLayout(false);
            this.menuSort.ResumeLayout(false);
            this.flowTools.ResumeLayout(false);
            this.flowTools.PerformLayout();
            this.fieldPlateColor.ResumeLayout(false);
            this.fieldPlateColor.PerformLayout();
            this.fieldPlateFormat.ResumeLayout(false);
            this.fieldPlateFormat.PerformLayout();
            this.fieldGroup.ResumeLayout(false);
            this.fieldGroup.PerformLayout();
            this.fieldVehicle.ResumeLayout(false);
            this.fieldVehicle.PerformLayout();
            this.fieldCamera.ResumeLayout(false);
            this.fieldCamera.PerformLayout();
            this.fieldPlate.ResumeLayout(false);
            this.fieldPlate.PerformLayout();
            this.fieldSource.ResumeLayout(false);
            this.fieldSource.PerformLayout();
            this.flowFields.ResumeLayout(false);
            this.flowFields.PerformLayout();
            this.tblRow.ResumeLayout(false);
            this.tblRow.PerformLayout();
            this.flowRoot.ResumeLayout(false);
            this.flowRoot.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowRoot;
        private STM_AnNinh.Controls.Reports.TimeRangePicker time;
        private System.Windows.Forms.TableLayoutPanel tblRow;
        private System.Windows.Forms.FlowLayoutPanel flowFields;
        private System.Windows.Forms.FlowLayoutPanel fieldSource;
        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.ComboBox cbxSource;
        private System.Windows.Forms.FlowLayoutPanel fieldPlate;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.FlowLayoutPanel fieldCamera;
        private System.Windows.Forms.Label lblCamera;
        private System.Windows.Forms.ComboBox cbxCamera;
        private System.Windows.Forms.FlowLayoutPanel fieldVehicle;
        private System.Windows.Forms.Label lblVehicle;
        private System.Windows.Forms.ComboBox cbxVehicleType;
        private System.Windows.Forms.FlowLayoutPanel fieldPlateColor;
        private System.Windows.Forms.FlowLayoutPanel fieldGroup;
        private System.Windows.Forms.Label lblPlateColor;
        private System.Windows.Forms.Label lblGroup;
        private System.Windows.Forms.ComboBox cbxPlateColor;
        private System.Windows.Forms.FlowLayoutPanel fieldPlateFormat;
        private System.Windows.Forms.Label lblPlateFormat;
        private System.Windows.Forms.ComboBox cbxPlateFormat;
        private System.Windows.Forms.ComboBox cbxGroup;
        private System.Windows.Forms.CheckBox chkDeleted;
        private FontAwesome.Sharp.IconButton btnSearch;
        private System.Windows.Forms.FlowLayoutPanel flowTools;
        private FontAwesome.Sharp.IconButton btnSort;
        private FontAwesome.Sharp.IconButton btnExport;
        private System.Windows.Forms.ContextMenuStrip menuSort;
        private System.Windows.Forms.ContextMenuStrip menuExport;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ToolStripMenuItem miNewest;
        private System.Windows.Forms.ToolStripMenuItem miOldest;
        private System.Windows.Forms.ToolStripMenuItem miExcel;
        private System.Windows.Forms.ToolStripMenuItem miPdf;
        private System.Windows.Forms.ToolStripMenuItem miCsv;
    }
}
