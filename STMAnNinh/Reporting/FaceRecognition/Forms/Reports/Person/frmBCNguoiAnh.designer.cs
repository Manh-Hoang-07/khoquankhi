namespace STM_KhaiThac_AnNinh.Forms.Reports.Person
{
    partial class frmBCNguoiAnh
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
            this.panelFilter = new System.Windows.Forms.Panel();
            this.flowRoot = new System.Windows.Forms.FlowLayoutPanel();
            this.tblRow = new System.Windows.Forms.TableLayoutPanel();
            this.flowTools = new System.Windows.Forms.FlowLayoutPanel();
            this.flowFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.cellCamera = new System.Windows.Forms.FlowLayoutPanel();
            this.label7 = new System.Windows.Forms.Label();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.cellGender = new System.Windows.Forms.FlowLayoutPanel();
            this.labelGender = new System.Windows.Forms.Label();
            this.cbxGender = new System.Windows.Forms.ComboBox();
            this.cellTop = new System.Windows.Forms.FlowLayoutPanel();
            this.labelTop = new System.Windows.Forms.Label();
            this.cbxTop = new System.Windows.Forms.ComboBox();
            this.cellBottom = new System.Windows.Forms.FlowLayoutPanel();
            this.labelBottom = new System.Windows.Forms.Label();
            this.cbxBottom = new System.Windows.Forms.ComboBox();
            this.cellHat = new System.Windows.Forms.FlowLayoutPanel();
            this.labelHat = new System.Windows.Forms.Label();
            this.cbxHat = new System.Windows.Forms.ComboBox();
            this.cellBag = new System.Windows.Forms.FlowLayoutPanel();
            this.labelBag = new System.Windows.Forms.Label();
            this.cbxBag = new System.Windows.Forms.ComboBox();
            this.cellSapXep = new System.Windows.Forms.FlowLayoutPanel();
            this.labelSapXep = new System.Windows.Forms.Label();
            this.cbxSapXep = new System.Windows.Forms.ComboBox();
            this.btnFind = new FontAwesome.Sharp.IconButton();
            this.btnSort = new FontAwesome.Sharp.IconButton();
            this.btnExport = new FontAwesome.Sharp.IconButton();
            this.time = new STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker();
            this.menuSort = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuExport = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miExportExcel = new System.Windows.Forms.ToolStripMenuItem();
            this.miExportPdf = new System.Windows.Forms.ToolStripMenuItem();
            this.miExportCsv = new System.Windows.Forms.ToolStripMenuItem();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panelRight = new System.Windows.Forms.Panel();
            this.flpDoiChieu = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.picLoadingAnh = new System.Windows.Forms.PictureBox();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.pager = new STM_KhaiThac_AnNinh.Controls.Reports.ReportPager();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.panelFilter.SuspendLayout();
            this.flowRoot.SuspendLayout();
            this.tblRow.SuspendLayout();
            this.flowTools.SuspendLayout();
flowFilter.SuspendLayout();
            this.cellCamera.SuspendLayout();
            this.cellGender.SuspendLayout();
            this.cellTop.SuspendLayout();
            this.cellBottom.SuspendLayout();
            this.cellHat.SuspendLayout();
            this.cellBag.SuspendLayout();
            this.cellSapXep.SuspendLayout();
            this.menuExport.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoadingAnh)).BeginInit();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelFilter
            // 
            this.panelFilter.BackColor = System.Drawing.Color.White;
            this.panelFilter.AutoSize = true;
            this.panelFilter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelFilter.Controls.Add(this.flowRoot);

            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 0);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Padding = new System.Windows.Forms.Padding(12, 8, 12, 10);
            this.panelFilter.Size = new System.Drawing.Size(1280, 180);
            this.panelFilter.TabIndex = 0;
            // 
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
            this.flowRoot.Size = new System.Drawing.Size(1256, 170);
            this.flowRoot.TabIndex = 0;
            this.flowRoot.WrapContents = false;
            //
            // tblRow
            //
            this.tblRow.ColumnCount = 2;
            this.tblRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblRow.Controls.Add(this.flowFilter, 0, 0);
            this.tblRow.Controls.Add(this.flowTools, 1, 0);
            this.tblRow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.tblRow.Name = "tblRow";
            this.tblRow.RowCount = 1;
            this.tblRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblRow.Size = new System.Drawing.Size(1256, 48);
            this.tblRow.TabIndex = 1;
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
            this.flowTools.Size = new System.Drawing.Size(256, 27);
            this.flowTools.TabIndex = 1;
            this.flowTools.WrapContents = false;
            // flowFilter
            // 
            this.flowFilter.AutoSize = true;
            this.flowFilter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowFilter.Controls.Add(this.cellCamera);
            this.flowFilter.Controls.Add(this.cellGender);
            this.flowFilter.Controls.Add(this.cellTop);
            this.flowFilter.Controls.Add(this.cellBottom);
            this.flowFilter.Controls.Add(this.cellHat);
            this.flowFilter.Controls.Add(this.cellBag);
            this.flowFilter.Controls.Add(this.cellSapXep);
            this.flowFilter.Controls.Add(this.btnFind);




            this.flowFilter.Margin = new System.Windows.Forms.Padding(0);
            this.flowFilter.Name = "flowFilter";
            this.flowFilter.WrapContents = false;
flowFilter.Padding = new System.Windows.Forms.Padding(0, 0, 0, 0);

            this.flowFilter.TabIndex = 2;
            // 
            // cellCamera
            // 
            this.cellCamera.AutoSize = true;
            this.cellCamera.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellCamera.Controls.Add(this.label7);
            this.cellCamera.Controls.Add(this.cbxCamera);
            this.cellCamera.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.cellCamera.Location = new System.Drawing.Point(0, 6);
            this.cellCamera.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.cellCamera.Name = "cellCamera";
            this.cellCamera.Size = new System.Drawing.Size(200, 45);
            this.cellCamera.TabIndex = 0;
            this.cellCamera.WrapContents = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 8.75F);
label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(128)))), ((int)(((byte)(142)))));
            this.label7.Location = new System.Drawing.Point(0, 0);
            this.label7.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 17);
            this.label7.TabIndex = 0;
            this.label7.Text = "Camera";
            // 
            // cbxCamera
            // 
            this.cbxCamera.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
cbxCamera.Location = new System.Drawing.Point(0, 20);
            this.cbxCamera.Margin = new System.Windows.Forms.Padding(0);
            this.cbxCamera.Name = "cbxCamera";
            this.cbxCamera.Size = new System.Drawing.Size(200, 25);
            this.cbxCamera.TabIndex = 3;
            // 
            // cellGender
            // 
            this.cellGender.AutoSize = true;
            this.cellGender.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellGender.Controls.Add(this.labelGender);
            this.cellGender.Controls.Add(this.cbxGender);
            this.cellGender.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.cellGender.Location = new System.Drawing.Point(212, 6);
            this.cellGender.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.cellGender.Name = "cellGender";
            this.cellGender.Size = new System.Drawing.Size(140, 45);
            this.cellGender.TabIndex = 1;
            this.cellGender.WrapContents = false;
            // 
            // labelGender
            // 
            this.labelGender.AutoSize = true;
            this.labelGender.Font = new System.Drawing.Font("Segoe UI", 8.75F);
labelGender.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(128)))), ((int)(((byte)(142)))));
            this.labelGender.Location = new System.Drawing.Point(0, 0);
            this.labelGender.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.labelGender.Name = "labelGender";
            this.labelGender.Size = new System.Drawing.Size(56, 17);
            this.labelGender.TabIndex = 0;
            this.labelGender.Text = "Giới tính";
            // 
            // cbxGender
            // 
            this.cbxGender.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
cbxGender.Location = new System.Drawing.Point(0, 20);
            this.cbxGender.Margin = new System.Windows.Forms.Padding(0);
            this.cbxGender.Name = "cbxGender";
            this.cbxGender.Size = new System.Drawing.Size(140, 25);
            this.cbxGender.TabIndex = 4;
            // 
            // cellTop
            // 
            this.cellTop.AutoSize = true;
            this.cellTop.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellTop.Controls.Add(this.labelTop);
            this.cellTop.Controls.Add(this.cbxTop);
            this.cellTop.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.cellTop.Location = new System.Drawing.Point(364, 6);
            this.cellTop.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.cellTop.Name = "cellTop";
            this.cellTop.Size = new System.Drawing.Size(140, 45);
            this.cellTop.TabIndex = 2;
            this.cellTop.WrapContents = false;
            // 
            // labelTop
            // 
            this.labelTop.AutoSize = true;
            this.labelTop.Font = new System.Drawing.Font("Segoe UI", 8.75F);
labelTop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(128)))), ((int)(((byte)(142)))));
            this.labelTop.Location = new System.Drawing.Point(0, 0);
            this.labelTop.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.labelTop.Name = "labelTop";
            this.labelTop.Size = new System.Drawing.Size(51, 17);
            this.labelTop.TabIndex = 0;
            this.labelTop.Text = "Áo trên";
            // 
            // cbxTop
            // 
            this.cbxTop.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxTop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
cbxTop.Location = new System.Drawing.Point(0, 20);
            this.cbxTop.Margin = new System.Windows.Forms.Padding(0);
            this.cbxTop.Name = "cbxTop";
            this.cbxTop.Size = new System.Drawing.Size(140, 25);
            this.cbxTop.TabIndex = 5;
            // 
            // cellBottom
            // 
            this.cellBottom.AutoSize = true;
            this.cellBottom.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellBottom.Controls.Add(this.labelBottom);
            this.cellBottom.Controls.Add(this.cbxBottom);
            this.cellBottom.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.cellBottom.Location = new System.Drawing.Point(516, 6);
            this.cellBottom.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.cellBottom.Name = "cellBottom";
            this.cellBottom.Size = new System.Drawing.Size(140, 45);
            this.cellBottom.TabIndex = 3;
            this.cellBottom.WrapContents = false;
            // 
            // labelBottom
            // 
            this.labelBottom.AutoSize = true;
            this.labelBottom.Font = new System.Drawing.Font("Segoe UI", 8.75F);
labelBottom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(128)))), ((int)(((byte)(142)))));
            this.labelBottom.Location = new System.Drawing.Point(0, 0);
            this.labelBottom.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.labelBottom.Name = "labelBottom";
            this.labelBottom.Size = new System.Drawing.Size(71, 17);
            this.labelBottom.TabIndex = 0;
            this.labelBottom.Text = "Quần/dưới";
            // 
            // cbxBottom
            // 
            this.cbxBottom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxBottom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
cbxBottom.Location = new System.Drawing.Point(0, 20);
            this.cbxBottom.Margin = new System.Windows.Forms.Padding(0);
            this.cbxBottom.Name = "cbxBottom";
            this.cbxBottom.Size = new System.Drawing.Size(140, 25);
            this.cbxBottom.TabIndex = 6;
            // 
            // cellHat
            // 
            this.cellHat.AutoSize = true;
            this.cellHat.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellHat.Controls.Add(this.labelHat);
            this.cellHat.Controls.Add(this.cbxHat);
            this.cellHat.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.cellHat.Location = new System.Drawing.Point(668, 6);
            this.cellHat.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.cellHat.Name = "cellHat";
            this.cellHat.Size = new System.Drawing.Size(110, 45);
            this.cellHat.TabIndex = 4;
            this.cellHat.WrapContents = false;
            // 
            // labelHat
            // 
            this.labelHat.AutoSize = true;
            this.labelHat.Font = new System.Drawing.Font("Segoe UI", 8.75F);
labelHat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(128)))), ((int)(((byte)(142)))));
            this.labelHat.Location = new System.Drawing.Point(0, 0);
            this.labelHat.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.labelHat.Name = "labelHat";
            this.labelHat.Size = new System.Drawing.Size(27, 17);
            this.labelHat.TabIndex = 0;
            this.labelHat.Text = "Mũ";
            // 
            // cbxHat
            // 
            this.cbxHat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxHat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
cbxHat.Location = new System.Drawing.Point(0, 20);
            this.cbxHat.Margin = new System.Windows.Forms.Padding(0);
            this.cbxHat.Name = "cbxHat";
            this.cbxHat.Size = new System.Drawing.Size(110, 25);
            this.cbxHat.TabIndex = 7;
            // 
            // cellBag
            // 
            this.cellBag.AutoSize = true;
            this.cellBag.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellBag.Controls.Add(this.labelBag);
            this.cellBag.Controls.Add(this.cbxBag);
            this.cellBag.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.cellBag.Location = new System.Drawing.Point(790, 6);
            this.cellBag.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.cellBag.Name = "cellBag";
            this.cellBag.Size = new System.Drawing.Size(110, 45);
            this.cellBag.TabIndex = 5;
            this.cellBag.WrapContents = false;
            // 
            // labelBag
            // 
            this.labelBag.AutoSize = true;
            this.labelBag.Font = new System.Drawing.Font("Segoe UI", 8.75F);
labelBag.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(128)))), ((int)(((byte)(142)))));
            this.labelBag.Location = new System.Drawing.Point(0, 0);
            this.labelBag.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.labelBag.Name = "labelBag";
            this.labelBag.Size = new System.Drawing.Size(33, 17);
            this.labelBag.TabIndex = 0;
            this.labelBag.Text = "Balo";
            // 
            // cbxBag
            // 
            this.cbxBag.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxBag.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
cbxBag.Location = new System.Drawing.Point(0, 20);
            this.cbxBag.Margin = new System.Windows.Forms.Padding(0);
            this.cbxBag.Name = "cbxBag";
            this.cbxBag.Size = new System.Drawing.Size(110, 25);
            this.cbxBag.TabIndex = 8;
            // 
            // cellSapXep
            // 
            this.cellSapXep.AutoSize = true;
            this.cellSapXep.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellSapXep.Controls.Add(this.labelSapXep);
            this.cellSapXep.Controls.Add(this.cbxSapXep);
            this.cellSapXep.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.cellSapXep.Location = new System.Drawing.Point(912, 6);
            this.cellSapXep.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.cellSapXep.Name = "cellSapXep";
            this.cellSapXep.Size = new System.Drawing.Size(160, 45);
            this.cellSapXep.TabIndex = 6;
            this.cellSapXep.Visible = false;
            this.cellSapXep.WrapContents = false;
            // 
            // labelSapXep
            // 
            this.labelSapXep.AutoSize = true;
            this.labelSapXep.Font = new System.Drawing.Font("Segoe UI", 8.75F);
labelSapXep.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(128)))), ((int)(((byte)(142)))));
            this.labelSapXep.Location = new System.Drawing.Point(0, 0);
            this.labelSapXep.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.labelSapXep.Name = "labelSapXep";
            this.labelSapXep.Size = new System.Drawing.Size(55, 17);
            this.labelSapXep.TabIndex = 0;
            this.labelSapXep.Text = "Sắp xếp";
            // 
            // cbxSapXep
            // 
            this.cbxSapXep.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxSapXep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
cbxSapXep.Location = new System.Drawing.Point(0, 20);
            this.cbxSapXep.Margin = new System.Windows.Forms.Padding(0);
            this.cbxSapXep.Name = "cbxSapXep";
            this.cbxSapXep.Size = new System.Drawing.Size(160, 25);
            this.cbxSapXep.TabIndex = 9;
            // 
            // btnFind
            // 
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnFind.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFind.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnFind.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(98)))), ((int)(((byte)(196)))));
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnFind.IconColor = System.Drawing.Color.White;
            this.btnFind.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnFind.IconSize = 15;
            this.btnFind.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFind.Location = new System.Drawing.Point(1084, 26);
            this.btnFind.Margin = new System.Windows.Forms.Padding(0, 20, 8, 4);
            this.btnFind.Name = "btnFind";
            this.btnFind.Padding = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.btnFind.Size = new System.Drawing.Size(112, 27);
            this.btnFind.TabIndex = 20;
            this.btnFind.Text = "Tìm kiếm";
            this.btnFind.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnFind.UseVisualStyleBackColor = false;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // btnSort
            // 
            this.btnSort.BackColor = System.Drawing.Color.White;
            this.btnSort.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSort.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(206)))), ((int)(((byte)(214)))));
            this.btnSort.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.btnSort.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSort.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));
            this.btnSort.IconChar = FontAwesome.Sharp.IconChar.SortAmountDown;
            this.btnSort.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.btnSort.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSort.IconSize = 15;
            this.btnSort.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSort.Location = new System.Drawing.Point(0, 77);
            this.btnSort.Margin = new System.Windows.Forms.Padding(0, 20, 0, 4);
            this.btnSort.Name = "btnSort";
            this.btnSort.Padding = new System.Windows.Forms.Padding(8, 0, 22, 0);
            this.btnSort.Size = new System.Drawing.Size(124, 27);
            this.btnSort.TabIndex = 21;
            this.btnSort.Text = "Mới nhất";
            this.btnSort.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSort.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSort.UseVisualStyleBackColor = false;
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.White;
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(206)))), ((int)(((byte)(214)))));
            this.btnExport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));
            this.btnExport.IconChar = FontAwesome.Sharp.IconChar.FileDownload;
            this.btnExport.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.btnExport.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnExport.IconSize = 15;
            this.btnExport.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExport.Location = new System.Drawing.Point(130, 77);
            this.btnExport.Margin = new System.Windows.Forms.Padding(6, 20, 8, 4);
            this.btnExport.Name = "btnExport";
            this.btnExport.Padding = new System.Windows.Forms.Padding(8, 0, 22, 0);
            this.btnExport.Size = new System.Drawing.Size(124, 27);
            this.btnExport.TabIndex = 22;
            this.btnExport.Text = "Xuất file";
            this.btnExport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // time
            // 
            this.time.AutoSize = true;
            this.time.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.time.BackColor = System.Drawing.Color.White;

            this.time.Font = new System.Drawing.Font("Segoe UI", 9.5F);

            this.time.Name = "time";
            this.time.Size = new System.Drawing.Size(560, 90);
            this.time.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.time.TabIndex = 1;
            // 
            // menuSort
            // 
            this.menuSort.Name = "menuSort";
            this.menuSort.Size = new System.Drawing.Size(61, 4);
            // 
            // menuExport
            // 
            this.menuExport.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miExportExcel,
            this.miExportPdf,
            this.miExportCsv});
            this.menuExport.Name = "menuExport";
            this.menuExport.Size = new System.Drawing.Size(133, 70);
            // 
            // miExportExcel
            // 
            this.miExportExcel.Name = "miExportExcel";
            this.miExportExcel.Size = new System.Drawing.Size(132, 22);
            this.miExportExcel.Text = "Excel (.xlsx)";
            this.miExportExcel.Click += new System.EventHandler(this.miExportExcel_Click);
            // 
            // miExportPdf
            // 
            this.miExportPdf.Name = "miExportPdf";
            this.miExportPdf.Size = new System.Drawing.Size(132, 22);
            this.miExportPdf.Text = "PDF (.pdf)";
            this.miExportPdf.Click += new System.EventHandler(this.miExportPdf_Click);
            // 
            // miExportCsv
            // 
            this.miExportCsv.Name = "miExportCsv";
            this.miExportCsv.Size = new System.Drawing.Size(132, 22);
            this.miExportCsv.Text = "CSV (.csv)";
            this.miExportCsv.Click += new System.EventHandler(this.miExportCsv_Click);
            // 
            // panelBody
            // 
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.panelRight);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 180);
            this.panelBody.Name = "panelBody";
            this.panelBody.Padding = new System.Windows.Forms.Padding(16, 0, 16, 8);
            this.panelBody.Size = new System.Drawing.Size(1280, 536);
            this.panelBody.TabIndex = 17;
            // 
            // panelRight
            // 
            this.panelRight.BackColor = System.Drawing.Color.White;
            this.panelRight.Controls.Add(this.flpDoiChieu);
            this.panelRight.Controls.Add(this.lblTieuDe);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(16, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(1248, 528);
            this.panelRight.TabIndex = 19;
            // 
            // flpDoiChieu
            // 
            this.flpDoiChieu.AutoScroll = true;
            this.flpDoiChieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.flpDoiChieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpDoiChieu.Location = new System.Drawing.Point(0, 28);
            this.flpDoiChieu.Name = "flpDoiChieu";
            this.flpDoiChieu.Size = new System.Drawing.Size(1248, 500);
            this.flpDoiChieu.TabIndex = 20;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(44)))));
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1248, 28);
            this.lblTieuDe.TabIndex = 20;
            this.lblTieuDe.Text = "Danh sách ảnh người";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picLoadingAnh
            // 
            this.picLoadingAnh.BackColor = System.Drawing.Color.Transparent;
            this.picLoadingAnh.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoadingAnh.Location = new System.Drawing.Point(620, 330);
            this.picLoadingAnh.Name = "picLoadingAnh";
            this.picLoadingAnh.Size = new System.Drawing.Size(120, 112);
            this.picLoadingAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLoadingAnh.TabIndex = 0;
            this.picLoadingAnh.TabStop = false;
            this.picLoadingAnh.Visible = false;
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.White;
            this.panelFooter.Controls.Add(this.pager);
            this.panelFooter.Controls.Add(this.progressBar1);
            this.panelFooter.Controls.Add(this.lblTongSo);
            this.panelFooter.Controls.Add(this.lblTotal);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 716);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(1280, 44);
            this.panelFooter.TabIndex = 27;
            // 
            // pager
            // 
            this.pager.BackColor = System.Drawing.Color.White;
            this.pager.Dock = System.Windows.Forms.DockStyle.Right;
            this.pager.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.pager.Location = new System.Drawing.Point(940, 0);
            this.pager.Name = "pager";
            this.pager.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.pager.PageSize = 100;
            this.pager.Size = new System.Drawing.Size(340, 44);
            this.pager.TabIndex = 28;
            this.pager.PageRequested += new System.EventHandler<int>(this.pager_PageRequested);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(470, 14);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(160, 16);
            this.progressBar1.TabIndex = 29;
            this.progressBar1.Visible = false;
            // 
            // lblTongSo
            // 
            this.lblTongSo.AutoSize = true;
            this.lblTongSo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.lblTongSo.Location = new System.Drawing.Point(200, 14);
            this.lblTongSo.Name = "lblTongSo";
            this.lblTongSo.Size = new System.Drawing.Size(0, 17);
            this.lblTongSo.TabIndex = 30;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.lblTotal.Location = new System.Drawing.Point(16, 14);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(118, 17);
            this.lblTotal.TabIndex = 31;
            this.lblTotal.Text = "Tổng số: 0 bản ghi";
            // 
            // frmBCNguoiAnh
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Controls.Add(this.picLoadingAnh);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelFilter);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmBCNguoiAnh";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Báo cáo ảnh người";
            this.Load += new System.EventHandler(this.frmBCNguoiAnh_Load);
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.flowFilter.ResumeLayout(false);
            this.flowFilter.PerformLayout();
            this.cellCamera.ResumeLayout(false);
            this.cellCamera.PerformLayout();
            this.cellGender.ResumeLayout(false);
            this.cellGender.PerformLayout();
            this.cellTop.ResumeLayout(false);
            this.cellTop.PerformLayout();
            this.cellBottom.ResumeLayout(false);
            this.cellBottom.PerformLayout();
            this.cellHat.ResumeLayout(false);
            this.cellHat.PerformLayout();
            this.cellBag.ResumeLayout(false);
            this.cellBag.PerformLayout();
            this.cellSapXep.ResumeLayout(false);
            this.cellSapXep.PerformLayout();
            this.menuExport.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLoadingAnh)).EndInit();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.ResumeLayout(false);
            this.flowTools.ResumeLayout(false);
            this.flowTools.PerformLayout();
            this.tblRow.ResumeLayout(false);
            this.tblRow.PerformLayout();
            this.flowRoot.ResumeLayout(false);
            this.flowRoot.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.FlowLayoutPanel flowRoot;
        private System.Windows.Forms.TableLayoutPanel tblRow;
        private System.Windows.Forms.FlowLayoutPanel flowTools;
        private STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker time;
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.FlowLayoutPanel cellCamera;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbxCamera;
        private System.Windows.Forms.FlowLayoutPanel cellGender;
        private System.Windows.Forms.Label labelGender;
        private System.Windows.Forms.ComboBox cbxGender;
        private System.Windows.Forms.FlowLayoutPanel cellTop;
        private System.Windows.Forms.Label labelTop;
        private System.Windows.Forms.ComboBox cbxTop;
        private System.Windows.Forms.FlowLayoutPanel cellBottom;
        private System.Windows.Forms.Label labelBottom;
        private System.Windows.Forms.ComboBox cbxBottom;
        private System.Windows.Forms.FlowLayoutPanel cellHat;
        private System.Windows.Forms.Label labelHat;
        private System.Windows.Forms.ComboBox cbxHat;
        private System.Windows.Forms.FlowLayoutPanel cellBag;
        private System.Windows.Forms.Label labelBag;
        private System.Windows.Forms.ComboBox cbxBag;
        private System.Windows.Forms.FlowLayoutPanel cellSapXep;
        private System.Windows.Forms.Label labelSapXep;
        private System.Windows.Forms.ComboBox cbxSapXep;
        private FontAwesome.Sharp.IconButton btnFind;
        private FontAwesome.Sharp.IconButton btnSort;
        private System.Windows.Forms.ContextMenuStrip menuSort;
        private FontAwesome.Sharp.IconButton btnExport;
        private System.Windows.Forms.ContextMenuStrip menuExport;
        private System.Windows.Forms.ToolStripMenuItem miExportExcel;
        private System.Windows.Forms.ToolStripMenuItem miExportPdf;
        private System.Windows.Forms.ToolStripMenuItem miExportCsv;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.FlowLayoutPanel flpDoiChieu;
        private System.Windows.Forms.PictureBox picLoadingAnh;
        private System.Windows.Forms.Panel panelFooter;
        private STM_KhaiThac_AnNinh.Controls.Reports.ReportPager pager;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.Label lblTotal;
    }
}
