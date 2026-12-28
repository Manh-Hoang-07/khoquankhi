namespace STM_KhaiThac_AnNinh.Forms.Reports.Person
{
    partial class frmBCNguoi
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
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
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.STTColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CameraColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GenderColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TopColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BottomColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HatColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BagColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConfidenceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KhungColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelPreview = new System.Windows.Forms.Panel();
            this.tablePreview = new System.Windows.Forms.TableLayoutPanel();
            this.picAnh = new STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox();
            this.tblHeader = new System.Windows.Forms.TableLayoutPanel();
            this.picCrop = new System.Windows.Forms.PictureBox();
            this.flowTitle = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblNgayGio = new System.Windows.Forms.Label();
            this.tblInfo = new System.Windows.Forms.TableLayoutPanel();
            this.lblCameraKey = new System.Windows.Forms.Label();
            this.lblCameraVal = new System.Windows.Forms.Label();
            this.lblGenderKey = new System.Windows.Forms.Label();
            this.lblGenderVal = new System.Windows.Forms.Label();
            this.lblTopKey = new System.Windows.Forms.Label();
            this.lblTopVal = new System.Windows.Forms.Label();
            this.lblBottomKey = new System.Windows.Forms.Label();
            this.lblBottomVal = new System.Windows.Forms.Label();
            this.lblHatKey = new System.Windows.Forms.Label();
            this.lblHatVal = new System.Windows.Forms.Label();
            this.lblBagKey = new System.Windows.Forms.Label();
            this.lblBagVal = new System.Windows.Forms.Label();
            this.lblScoreKey = new System.Windows.Forms.Label();
            this.lblScoreVal = new System.Windows.Forms.Label();
            this.tblActions = new System.Windows.Forms.TableLayoutPanel();
            this.btnBatZoom = new FontAwesome.Sharp.IconButton();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.pager = new STM_KhaiThac_AnNinh.Controls.Reports.ReportPager();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.panelFilter.SuspendLayout();
            this.flowRoot.SuspendLayout();
            this.tblRow.SuspendLayout();
            this.flowTools.SuspendLayout();
            this.flowFilter.SuspendLayout();
            this.cellCamera.SuspendLayout();
            this.cellGender.SuspendLayout();
            this.cellTop.SuspendLayout();
            this.cellBottom.SuspendLayout();
            this.cellHat.SuspendLayout();
            this.cellBag.SuspendLayout();
            this.cellSapXep.SuspendLayout();
            this.menuExport.SuspendLayout();
            this.panelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.panelPreview.SuspendLayout();
            this.tablePreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
            this.tblHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCrop)).BeginInit();
            this.flowTitle.SuspendLayout();
            this.tblInfo.SuspendLayout();
            this.tblActions.SuspendLayout();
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
            this.flowFilter.Padding = new System.Windows.Forms.Padding(0, 0, 0, 0);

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
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(128)))), ((int)(((byte)(142)))));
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
            this.cbxCamera.Location = new System.Drawing.Point(0, 20);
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
            this.panelBody.Controls.Add(this.picLoading);
            this.panelBody.Controls.Add(this.dataGridView);
            this.panelBody.Controls.Add(this.panelPreview);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 180);
            this.panelBody.Name = "panelBody";
            this.panelBody.Padding = new System.Windows.Forms.Padding(16, 0, 16, 8);
            this.panelBody.Size = new System.Drawing.Size(1280, 536);
            this.panelBody.TabIndex = 17;
            // 
            // picLoading
            // 
            this.picLoading.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picLoading.BackColor = System.Drawing.Color.Transparent;
            this.picLoading.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoading.Location = new System.Drawing.Point(330, 186);
            this.picLoading.Name = "picLoading";
            this.picLoading.Size = new System.Drawing.Size(120, 112);
            this.picLoading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLoading.TabIndex = 0;
            this.picLoading.TabStop = false;
            this.picLoading.Visible = false;
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(242)))), ((int)(((byte)(250)))));
            this.dataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView.ColumnHeadersHeight = 36;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.STTColumn,
            this.TimeColumn,
            this.CameraColumn,
            this.GenderColumn,
            this.TopColumn,
            this.BottomColumn,
            this.HatColumn,
            this.BagColumn,
            this.ConfidenceColumn,
            this.KhungColumn});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(153)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(236)))), ((int)(((byte)(242)))));
            this.dataGridView.Location = new System.Drawing.Point(16, 0);
            this.dataGridView.MultiSelect = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.RowTemplate.Height = 32;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Size = new System.Drawing.Size(792, 528);
            this.dataGridView.TabIndex = 18;
            this.dataGridView.SelectionChanged += new System.EventHandler(this.dataGridView_SelectionChanged);
            // 
            // STTColumn
            // 
            this.STTColumn.HeaderText = "STT";
            this.STTColumn.DisplayIndex = 0;
            this.STTColumn.FillWeight = 40;
            this.STTColumn.Name = "STTColumn";
            this.STTColumn.ReadOnly = true;
            this.STTColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // TimeColumn
            // 
            this.TimeColumn.HeaderText = "Thời gian";
            this.TimeColumn.DisplayIndex = 1;
            this.TimeColumn.FillWeight = 150;
            this.TimeColumn.Name = "TimeColumn";
            this.TimeColumn.ReadOnly = true;
            this.TimeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // CameraColumn
            // 
            this.CameraColumn.HeaderText = "Camera";
            this.CameraColumn.DisplayIndex = 2;
            this.CameraColumn.FillWeight = 160;
            this.CameraColumn.Name = "CameraColumn";
            this.CameraColumn.ReadOnly = true;
            this.CameraColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // GenderColumn
            // 
            this.GenderColumn.HeaderText = "Giới tính";
            this.GenderColumn.DisplayIndex = 3;
            this.GenderColumn.FillWeight = 100;
            this.GenderColumn.Name = "GenderColumn";
            this.GenderColumn.ReadOnly = true;
            this.GenderColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // TopColumn
            // 
            this.TopColumn.HeaderText = "Áo trên";
            this.TopColumn.DisplayIndex = 4;
            this.TopColumn.FillWeight = 130;
            this.TopColumn.Name = "TopColumn";
            this.TopColumn.ReadOnly = true;
            this.TopColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // BottomColumn
            // 
            this.BottomColumn.HeaderText = "Quần/dưới";
            this.BottomColumn.DisplayIndex = 5;
            this.BottomColumn.FillWeight = 130;
            this.BottomColumn.Name = "BottomColumn";
            this.BottomColumn.ReadOnly = true;
            this.BottomColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // HatColumn
            // 
            this.HatColumn.HeaderText = "Mũ";
            this.HatColumn.DisplayIndex = 6;
            this.HatColumn.FillWeight = 70;
            this.HatColumn.Name = "HatColumn";
            this.HatColumn.ReadOnly = true;
            this.HatColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // BagColumn
            // 
            this.BagColumn.HeaderText = "Balo";
            this.BagColumn.DisplayIndex = 7;
            this.BagColumn.FillWeight = 70;
            this.BagColumn.Name = "BagColumn";
            this.BagColumn.ReadOnly = true;
            this.BagColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ConfidenceColumn
            // 
            this.ConfidenceColumn.HeaderText = "Độ tin cậy";
            this.ConfidenceColumn.DisplayIndex = 8;
            this.ConfidenceColumn.FillWeight = 90;
            this.ConfidenceColumn.Name = "ConfidenceColumn";
            this.ConfidenceColumn.ReadOnly = true;
            this.ConfidenceColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // KhungColumn
            // 
            this.KhungColumn.HeaderText = "Khung";
            this.KhungColumn.DisplayIndex = 9;
            this.KhungColumn.FillWeight = 120;
            this.KhungColumn.Name = "KhungColumn";
            this.KhungColumn.ReadOnly = true;
            this.KhungColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // panelPreview
            // 
            this.panelPreview.BackColor = System.Drawing.Color.White;
            this.panelPreview.Controls.Add(this.tablePreview);
            this.panelPreview.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelPreview.Location = new System.Drawing.Point(808, 0);
            this.panelPreview.Name = "panelPreview";
            this.panelPreview.Size = new System.Drawing.Size(456, 528);
            this.panelPreview.TabIndex = 19;
            // 
            // tablePreview
            // 
            this.tablePreview.BackColor = System.Drawing.Color.White;
            this.tablePreview.ColumnCount = 1;
            this.tablePreview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePreview.Controls.Add(this.picAnh, 0, 0);
            this.tablePreview.Controls.Add(this.tblHeader, 0, 1);
            this.tablePreview.Controls.Add(this.tblInfo, 0, 2);
            this.tablePreview.Controls.Add(this.tblActions, 0, 3);
            this.tablePreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablePreview.Location = new System.Drawing.Point(0, 0);
            this.tablePreview.Name = "tablePreview";
            this.tablePreview.Padding = new System.Windows.Forms.Padding(10, 8, 10, 10);
            this.tablePreview.RowCount = 4;
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tablePreview.Size = new System.Drawing.Size(456, 528);
            this.tablePreview.TabIndex = 20;
            // 
            // picAnh
            // 
            this.picAnh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.picAnh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picAnh.ErrorImage = null;
            this.picAnh.ForeColor = System.Drawing.Color.White;
            this.picAnh.InitialImage = null;
            this.picAnh.Location = new System.Drawing.Point(10, 8);
            this.picAnh.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.picAnh.Name = "picAnh";
            this.picAnh.Size = new System.Drawing.Size(436, 233);
            this.picAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAnh.TabIndex = 0;
            this.picAnh.TabStop = false;
            // 
            // tblHeader
            // 
            this.tblHeader.AutoSize = true;
            this.tblHeader.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tblHeader.ColumnCount = 2;
            this.tblHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tblHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblHeader.Controls.Add(this.picCrop, 0, 0);
            this.tblHeader.Controls.Add(this.flowTitle, 1, 0);
            this.tblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblHeader.Location = new System.Drawing.Point(10, 251);
            this.tblHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.tblHeader.Name = "tblHeader";
            this.tblHeader.RowCount = 1;
            this.tblHeader.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblHeader.Size = new System.Drawing.Size(436, 48);
            this.tblHeader.TabIndex = 1;
            // 
            // picCrop
            // 
            this.picCrop.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.picCrop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.picCrop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCrop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picCrop.Location = new System.Drawing.Point(0, 0);
            this.picCrop.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.picCrop.Name = "picCrop";
            this.picCrop.Size = new System.Drawing.Size(120, 48);
            this.picCrop.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCrop.TabIndex = 0;
            this.picCrop.TabStop = false;
            this.picCrop.Click += new System.EventHandler(this.btnBatZoom_Click);
            // 
            // flowTitle
            // 
            this.flowTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.flowTitle.AutoSize = true;
            this.flowTitle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowTitle.Controls.Add(this.lblTieuDe);
            this.flowTitle.Controls.Add(this.lblNgayGio);
            this.flowTitle.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowTitle.Location = new System.Drawing.Point(130, 3);
            this.flowTitle.Margin = new System.Windows.Forms.Padding(0);
            this.flowTitle.Name = "flowTitle";
            this.flowTitle.Size = new System.Drawing.Size(30, 41);
            this.flowTitle.TabIndex = 1;
            this.flowTitle.WrapContents = false;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(44)))));
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(30, 25);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "—";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNgayGio
            // 
            this.lblNgayGio.AutoSize = true;
            this.lblNgayGio.BackColor = System.Drawing.Color.Transparent;
            this.lblNgayGio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNgayGio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.lblNgayGio.Location = new System.Drawing.Point(1, 26);
            this.lblNgayGio.Margin = new System.Windows.Forms.Padding(1, 1, 0, 0);
            this.lblNgayGio.Name = "lblNgayGio";
            this.lblNgayGio.Size = new System.Drawing.Size(19, 15);
            this.lblNgayGio.TabIndex = 1;
            this.lblNgayGio.Text = "—";
            this.lblNgayGio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tblInfo
            // 
            this.tblInfo.AutoSize = true;
            this.tblInfo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tblInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this.tblInfo.ColumnCount = 2;
            this.tblInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblInfo.Controls.Add(this.lblCameraKey, 0, 0);
            this.tblInfo.Controls.Add(this.lblCameraVal, 1, 0);
            this.tblInfo.Controls.Add(this.lblGenderKey, 0, 1);
            this.tblInfo.Controls.Add(this.lblGenderVal, 1, 1);
            this.tblInfo.Controls.Add(this.lblTopKey, 0, 2);
            this.tblInfo.Controls.Add(this.lblTopVal, 1, 2);
            this.tblInfo.Controls.Add(this.lblBottomKey, 0, 3);
            this.tblInfo.Controls.Add(this.lblBottomVal, 1, 3);
            this.tblInfo.Controls.Add(this.lblHatKey, 0, 4);
            this.tblInfo.Controls.Add(this.lblHatVal, 1, 4);
            this.tblInfo.Controls.Add(this.lblBagKey, 0, 5);
            this.tblInfo.Controls.Add(this.lblBagVal, 1, 5);
            this.tblInfo.Controls.Add(this.lblScoreKey, 0, 6);
            this.tblInfo.Controls.Add(this.lblScoreVal, 1, 6);
            this.tblInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblInfo.Location = new System.Drawing.Point(10, 307);
            this.tblInfo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.tblInfo.Name = "tblInfo";
            this.tblInfo.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.tblInfo.RowCount = 7;
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.Size = new System.Drawing.Size(436, 163);
            this.tblInfo.TabIndex = 2;
            // 
            // lblCameraKey
            // 
            this.lblCameraKey.AutoEllipsis = true;
            this.lblCameraKey.AutoSize = true;
            this.lblCameraKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCameraKey.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.lblCameraKey.Location = new System.Drawing.Point(10, 11);
            this.lblCameraKey.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblCameraKey.Name = "lblCameraKey";
            this.lblCameraKey.Size = new System.Drawing.Size(48, 15);
            this.lblCameraKey.TabIndex = 0;
            this.lblCameraKey.Text = "Camera";
            this.lblCameraKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCameraVal
            // 
            this.lblCameraVal.AutoEllipsis = true;
            this.lblCameraVal.AutoSize = true;
            this.lblCameraVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCameraVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(44)))));
            this.lblCameraVal.Location = new System.Drawing.Point(75, 11);
            this.lblCameraVal.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblCameraVal.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblCameraVal.Name = "lblCameraVal";
            this.lblCameraVal.Size = new System.Drawing.Size(19, 15);
            this.lblCameraVal.TabIndex = 1;
            this.lblCameraVal.Text = "—";
            this.lblCameraVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGenderKey
            // 
            this.lblGenderKey.AutoEllipsis = true;
            this.lblGenderKey.AutoSize = true;
            this.lblGenderKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGenderKey.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.lblGenderKey.Location = new System.Drawing.Point(10, 32);
            this.lblGenderKey.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblGenderKey.Name = "lblGenderKey";
            this.lblGenderKey.Size = new System.Drawing.Size(52, 15);
            this.lblGenderKey.TabIndex = 2;
            this.lblGenderKey.Text = "Giới tính";
            this.lblGenderKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGenderVal
            // 
            this.lblGenderVal.AutoEllipsis = true;
            this.lblGenderVal.AutoSize = true;
            this.lblGenderVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGenderVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(44)))));
            this.lblGenderVal.Location = new System.Drawing.Point(75, 32);
            this.lblGenderVal.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblGenderVal.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblGenderVal.Name = "lblGenderVal";
            this.lblGenderVal.Size = new System.Drawing.Size(19, 15);
            this.lblGenderVal.TabIndex = 3;
            this.lblGenderVal.Text = "—";
            this.lblGenderVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTopKey
            // 
            this.lblTopKey.AutoEllipsis = true;
            this.lblTopKey.AutoSize = true;
            this.lblTopKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTopKey.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.lblTopKey.Location = new System.Drawing.Point(10, 53);
            this.lblTopKey.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblTopKey.Name = "lblTopKey";
            this.lblTopKey.Size = new System.Drawing.Size(46, 15);
            this.lblTopKey.TabIndex = 4;
            this.lblTopKey.Text = "Áo trên";
            this.lblTopKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTopVal
            // 
            this.lblTopVal.AutoEllipsis = true;
            this.lblTopVal.AutoSize = true;
            this.lblTopVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTopVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(44)))));
            this.lblTopVal.Location = new System.Drawing.Point(75, 53);
            this.lblTopVal.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblTopVal.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblTopVal.Name = "lblTopVal";
            this.lblTopVal.Size = new System.Drawing.Size(19, 15);
            this.lblTopVal.TabIndex = 5;
            this.lblTopVal.Text = "—";
            this.lblTopVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblBottomKey
            // 
            this.lblBottomKey.AutoEllipsis = true;
            this.lblBottomKey.AutoSize = true;
            this.lblBottomKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBottomKey.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.lblBottomKey.Location = new System.Drawing.Point(10, 74);
            this.lblBottomKey.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblBottomKey.Name = "lblBottomKey";
            this.lblBottomKey.Size = new System.Drawing.Size(65, 15);
            this.lblBottomKey.TabIndex = 6;
            this.lblBottomKey.Text = "Quần/dưới";
            this.lblBottomKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblBottomVal
            // 
            this.lblBottomVal.AutoEllipsis = true;
            this.lblBottomVal.AutoSize = true;
            this.lblBottomVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBottomVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(44)))));
            this.lblBottomVal.Location = new System.Drawing.Point(75, 74);
            this.lblBottomVal.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblBottomVal.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblBottomVal.Name = "lblBottomVal";
            this.lblBottomVal.Size = new System.Drawing.Size(19, 15);
            this.lblBottomVal.TabIndex = 7;
            this.lblBottomVal.Text = "—";
            this.lblBottomVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHatKey
            // 
            this.lblHatKey.AutoEllipsis = true;
            this.lblHatKey.AutoSize = true;
            this.lblHatKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHatKey.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.lblHatKey.Location = new System.Drawing.Point(10, 95);
            this.lblHatKey.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblHatKey.Name = "lblHatKey";
            this.lblHatKey.Size = new System.Drawing.Size(25, 15);
            this.lblHatKey.TabIndex = 8;
            this.lblHatKey.Text = "Mũ";
            this.lblHatKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHatVal
            // 
            this.lblHatVal.AutoEllipsis = true;
            this.lblHatVal.AutoSize = true;
            this.lblHatVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblHatVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(44)))));
            this.lblHatVal.Location = new System.Drawing.Point(75, 95);
            this.lblHatVal.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblHatVal.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblHatVal.Name = "lblHatVal";
            this.lblHatVal.Size = new System.Drawing.Size(19, 15);
            this.lblHatVal.TabIndex = 9;
            this.lblHatVal.Text = "—";
            this.lblHatVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblBagKey
            // 
            this.lblBagKey.AutoEllipsis = true;
            this.lblBagKey.AutoSize = true;
            this.lblBagKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBagKey.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.lblBagKey.Location = new System.Drawing.Point(10, 116);
            this.lblBagKey.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblBagKey.Name = "lblBagKey";
            this.lblBagKey.Size = new System.Drawing.Size(30, 15);
            this.lblBagKey.TabIndex = 10;
            this.lblBagKey.Text = "Balo";
            this.lblBagKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblBagVal
            // 
            this.lblBagVal.AutoEllipsis = true;
            this.lblBagVal.AutoSize = true;
            this.lblBagVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBagVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(44)))));
            this.lblBagVal.Location = new System.Drawing.Point(75, 116);
            this.lblBagVal.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblBagVal.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblBagVal.Name = "lblBagVal";
            this.lblBagVal.Size = new System.Drawing.Size(19, 15);
            this.lblBagVal.TabIndex = 11;
            this.lblBagVal.Text = "—";
            this.lblBagVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblScoreKey
            // 
            this.lblScoreKey.AutoEllipsis = true;
            this.lblScoreKey.AutoSize = true;
            this.lblScoreKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblScoreKey.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.lblScoreKey.Location = new System.Drawing.Point(10, 137);
            this.lblScoreKey.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblScoreKey.Name = "lblScoreKey";
            this.lblScoreKey.Size = new System.Drawing.Size(60, 15);
            this.lblScoreKey.TabIndex = 12;
            this.lblScoreKey.Text = "Độ tin cậy";
            this.lblScoreKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblScoreVal
            // 
            this.lblScoreVal.AutoEllipsis = true;
            this.lblScoreVal.AutoSize = true;
            this.lblScoreVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblScoreVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(44)))));
            this.lblScoreVal.Location = new System.Drawing.Point(75, 137);
            this.lblScoreVal.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblScoreVal.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblScoreVal.Name = "lblScoreVal";
            this.lblScoreVal.Size = new System.Drawing.Size(19, 15);
            this.lblScoreVal.TabIndex = 13;
            this.lblScoreVal.Text = "—";
            this.lblScoreVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tblActions
            // 
            this.tblActions.AutoSize = true;
            this.tblActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tblActions.ColumnCount = 2;
            this.tblActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblActions.Controls.Add(this.btnBatZoom, 0, 0);
            this.tblActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblActions.Location = new System.Drawing.Point(10, 480);
            this.tblActions.Margin = new System.Windows.Forms.Padding(0);
            this.tblActions.Name = "tblActions";
            this.tblActions.RowCount = 1;
            this.tblActions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblActions.Size = new System.Drawing.Size(436, 38);
            this.tblActions.TabIndex = 3;
            // 
            // btnBatZoom
            // 
            this.btnBatZoom.BackColor = System.Drawing.Color.White;
            this.tblActions.SetColumnSpan(this.btnBatZoom, 2);
            this.btnBatZoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBatZoom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBatZoom.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(206)))), ((int)(((byte)(214)))));
            this.btnBatZoom.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.btnBatZoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBatZoom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBatZoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));
            this.btnBatZoom.IconChar = FontAwesome.Sharp.IconChar.Expand;
            this.btnBatZoom.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(104)))), ((int)(((byte)(116)))));
            this.btnBatZoom.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnBatZoom.IconSize = 16;
            this.btnBatZoom.Location = new System.Drawing.Point(4, 0);
            this.btnBatZoom.Margin = new System.Windows.Forms.Padding(4, 0, 0, 6);
            this.btnBatZoom.MinimumSize = new System.Drawing.Size(200, 32);
            this.btnBatZoom.Name = "btnBatZoom";
            this.btnBatZoom.Size = new System.Drawing.Size(432, 32);
            this.btnBatZoom.TabIndex = 26;
            this.btnBatZoom.Text = "Xem ảnh lớn";
            this.btnBatZoom.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBatZoom.UseVisualStyleBackColor = false;
            this.btnBatZoom.Click += new System.EventHandler(this.btnBatZoom_Click);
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
            // frmBCNguoi
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelFilter);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmBCNguoi";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Báo cáo sự kiện người";
            this.Load += new System.EventHandler(this.frmBCNguoi_Load);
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
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.panelPreview.ResumeLayout(false);
            this.tablePreview.ResumeLayout(false);
            this.tablePreview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).EndInit();
            this.tblHeader.ResumeLayout(false);
            this.tblHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCrop)).EndInit();
            this.flowTitle.ResumeLayout(false);
            this.flowTitle.PerformLayout();
            this.tblInfo.ResumeLayout(false);
            this.tblInfo.PerformLayout();
            this.tblActions.ResumeLayout(false);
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
        private System.Windows.Forms.PictureBox picLoading;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn STTColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn CameraColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn GenderColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TopColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn BottomColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn HatColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn BagColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConfidenceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn KhungColumn;
        private System.Windows.Forms.Panel panelPreview;
        private System.Windows.Forms.TableLayoutPanel tablePreview;
        private STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox picAnh;
        private System.Windows.Forms.TableLayoutPanel tblHeader;
        private System.Windows.Forms.PictureBox picCrop;
        private System.Windows.Forms.FlowLayoutPanel flowTitle;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblNgayGio;
        private System.Windows.Forms.TableLayoutPanel tblInfo;
        private System.Windows.Forms.Label lblCameraKey;
        private System.Windows.Forms.Label lblCameraVal;
        private System.Windows.Forms.Label lblGenderKey;
        private System.Windows.Forms.Label lblGenderVal;
        private System.Windows.Forms.Label lblTopKey;
        private System.Windows.Forms.Label lblTopVal;
        private System.Windows.Forms.Label lblBottomKey;
        private System.Windows.Forms.Label lblBottomVal;
        private System.Windows.Forms.Label lblHatKey;
        private System.Windows.Forms.Label lblHatVal;
        private System.Windows.Forms.Label lblBagKey;
        private System.Windows.Forms.Label lblBagVal;
        private System.Windows.Forms.Label lblScoreKey;
        private System.Windows.Forms.Label lblScoreVal;
        private System.Windows.Forms.TableLayoutPanel tblActions;
        private FontAwesome.Sharp.IconButton btnBatZoom;
        private System.Windows.Forms.Panel panelFooter;
        private STM_KhaiThac_AnNinh.Controls.Reports.ReportPager pager;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.Label lblTotal;
    }
}
