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
            this.time = new STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker();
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
            this.menuSort = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnExport = new FontAwesome.Sharp.IconButton();
            this.menuExport = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miExportExcel = new System.Windows.Forms.ToolStripMenuItem();
            this.miExportPdf = new System.Windows.Forms.ToolStripMenuItem();
            this.miExportCsv = new System.Windows.Forms.ToolStripMenuItem();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panelRight = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.flpDoiChieu = new System.Windows.Forms.FlowLayoutPanel();
            this.picLoadingAnh = new System.Windows.Forms.PictureBox();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.pager = new STM_KhaiThac_AnNinh.Controls.Reports.ReportPager();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.panelFilter.SuspendLayout();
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
            this.panelRight.SuspendLayout();
            this.panelFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoadingAnh)).BeginInit();
            this.SuspendLayout();
            //
            // panelFilter
            //
            this.panelFilter.BackColor = System.Drawing.Color.White;
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 0);
            this.panelFilter.TabIndex = 0;
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Padding = new System.Windows.Forms.Padding(16, 10, 8, 4);
            this.panelFilter.Size = new System.Drawing.Size(1280, 180);
            this.panelFilter.Controls.Add(this.flowFilter);
            this.panelFilter.Controls.Add(this.time);
            //
            // time
            //
            this.time.AutoSize = true;
            this.time.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.time.BackColor = System.Drawing.Color.White;
            this.time.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.time.Size = new System.Drawing.Size(560, 90);
            this.time.TabIndex = 1;
            this.time.Name = "time";
            this.time.Dock = System.Windows.Forms.DockStyle.Top;
            //
            // flowFilter
            //
            this.flowFilter.TabIndex = 2;
            this.flowFilter.WrapContents = true;
            this.flowFilter.Name = "flowFilter";
            this.flowFilter.Controls.Add(this.cellCamera);
            this.flowFilter.Controls.Add(this.cellGender);
            this.flowFilter.Controls.Add(this.cellTop);
            this.flowFilter.Controls.Add(this.cellBottom);
            this.flowFilter.Controls.Add(this.cellHat);
            this.flowFilter.Controls.Add(this.cellBag);
            this.flowFilter.Controls.Add(this.cellSapXep);
            this.flowFilter.Controls.Add(this.btnFind);
            this.flowFilter.Controls.Add(this.btnSort);
            this.flowFilter.Controls.Add(this.btnExport);
            this.flowFilter.AutoSize = true;
            this.flowFilter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowFilter.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.flowFilter.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            //
            // cellCamera
            //
            this.cellCamera.AutoSize = true;
            this.cellCamera.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellCamera.Controls.Add(this.label7);
            this.cellCamera.Controls.Add(this.cbxCamera);
            this.cellCamera.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.cellCamera.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.cellCamera.WrapContents = false;
            this.cellCamera.Name = "cellCamera";
            //
            // label7
            //
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label7.Text = "Camera";
            this.label7.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label7.Name = "label7";
            //
            // cbxCamera
            //
            this.cbxCamera.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxCamera.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxCamera.Size = new System.Drawing.Size(200, 25);
            this.cbxCamera.TabIndex = 3;
            this.cbxCamera.Name = "cbxCamera";
            //
            // cellGender
            //
            this.cellGender.AutoSize = true;
            this.cellGender.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellGender.Controls.Add(this.labelGender);
            this.cellGender.Controls.Add(this.cbxGender);
            this.cellGender.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.cellGender.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.cellGender.WrapContents = false;
            this.cellGender.Name = "cellGender";
            //
            // labelGender
            //
            this.labelGender.AutoSize = true;
            this.labelGender.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.labelGender.Text = "Giới tính";
            this.labelGender.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.labelGender.Name = "labelGender";
            //
            // cbxGender
            //
            this.cbxGender.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxGender.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxGender.Size = new System.Drawing.Size(140, 25);
            this.cbxGender.TabIndex = 4;
            this.cbxGender.Name = "cbxGender";
            //
            // cellTop
            //
            this.cellTop.AutoSize = true;
            this.cellTop.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellTop.Controls.Add(this.labelTop);
            this.cellTop.Controls.Add(this.cbxTop);
            this.cellTop.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.cellTop.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.cellTop.WrapContents = false;
            this.cellTop.Name = "cellTop";
            //
            // labelTop
            //
            this.labelTop.AutoSize = true;
            this.labelTop.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.labelTop.Text = "Áo trên";
            this.labelTop.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.labelTop.Name = "labelTop";
            //
            // cbxTop
            //
            this.cbxTop.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxTop.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxTop.Size = new System.Drawing.Size(140, 25);
            this.cbxTop.TabIndex = 5;
            this.cbxTop.Name = "cbxTop";
            //
            // cellBottom
            //
            this.cellBottom.AutoSize = true;
            this.cellBottom.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellBottom.Controls.Add(this.labelBottom);
            this.cellBottom.Controls.Add(this.cbxBottom);
            this.cellBottom.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.cellBottom.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.cellBottom.WrapContents = false;
            this.cellBottom.Name = "cellBottom";
            //
            // labelBottom
            //
            this.labelBottom.AutoSize = true;
            this.labelBottom.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.labelBottom.Text = "Quần/dưới";
            this.labelBottom.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.labelBottom.Name = "labelBottom";
            //
            // cbxBottom
            //
            this.cbxBottom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxBottom.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxBottom.Size = new System.Drawing.Size(140, 25);
            this.cbxBottom.TabIndex = 6;
            this.cbxBottom.Name = "cbxBottom";
            //
            // cellHat
            //
            this.cellHat.AutoSize = true;
            this.cellHat.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellHat.Controls.Add(this.labelHat);
            this.cellHat.Controls.Add(this.cbxHat);
            this.cellHat.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.cellHat.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.cellHat.WrapContents = false;
            this.cellHat.Name = "cellHat";
            //
            // labelHat
            //
            this.labelHat.AutoSize = true;
            this.labelHat.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.labelHat.Text = "Mũ";
            this.labelHat.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.labelHat.Name = "labelHat";
            //
            // cbxHat
            //
            this.cbxHat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxHat.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxHat.Size = new System.Drawing.Size(110, 25);
            this.cbxHat.TabIndex = 7;
            this.cbxHat.Name = "cbxHat";
            //
            // cellBag
            //
            this.cellBag.AutoSize = true;
            this.cellBag.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellBag.Controls.Add(this.labelBag);
            this.cellBag.Controls.Add(this.cbxBag);
            this.cellBag.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.cellBag.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.cellBag.WrapContents = false;
            this.cellBag.Name = "cellBag";
            //
            // labelBag
            //
            this.labelBag.AutoSize = true;
            this.labelBag.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.labelBag.Text = "Balo";
            this.labelBag.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.labelBag.Name = "labelBag";
            //
            // cbxBag
            //
            this.cbxBag.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxBag.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxBag.Size = new System.Drawing.Size(110, 25);
            this.cbxBag.TabIndex = 8;
            this.cbxBag.Name = "cbxBag";
            //
            // cellSapXep
            //
            this.cellSapXep.AutoSize = true;
            this.cellSapXep.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellSapXep.Controls.Add(this.labelSapXep);
            this.cellSapXep.Controls.Add(this.cbxSapXep);
            this.cellSapXep.Margin = new System.Windows.Forms.Padding(0, 0, 12, 4);
            this.cellSapXep.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.cellSapXep.WrapContents = false;
            this.cellSapXep.Name = "cellSapXep";
            this.cellSapXep.Visible = false;
            //
            // labelSapXep
            //
            this.labelSapXep.AutoSize = true;
            this.labelSapXep.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.labelSapXep.Text = "Sắp xếp";
            this.labelSapXep.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.labelSapXep.Name = "labelSapXep";
            //
            // cbxSapXep
            //
            this.cbxSapXep.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxSapXep.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxSapXep.Size = new System.Drawing.Size(160, 25);
            this.cbxSapXep.TabIndex = 9;
            this.cbxSapXep.Name = "cbxSapXep";
            //
            // btnFind
            //
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnFind.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFind.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnFind.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 98, 196);
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnFind.IconColor = System.Drawing.Color.White;
            this.btnFind.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnFind.IconSize = 15;
            this.btnFind.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.btnSort.Margin = new System.Windows.Forms.Padding(0, 20, 0, 4);
            this.btnSort.Name = "btnSort";
            this.btnSort.Padding = new System.Windows.Forms.Padding(8, 0, 22, 0);
            this.btnSort.Size = new System.Drawing.Size(124, 27);
            this.btnSort.TabIndex = 21;
            this.btnSort.Text = "Mới nhất";
            this.btnSort.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSort.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSort.UseVisualStyleBackColor = false;
            //
            // menuSort
            //
            this.menuSort.Name = "menuSort";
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
            this.btnExport.Margin = new System.Windows.Forms.Padding(6, 20, 8, 4);
            this.btnExport.Name = "btnExport";
            this.btnExport.Padding = new System.Windows.Forms.Padding(8, 0, 22, 0);
            this.btnExport.Size = new System.Drawing.Size(124, 27);
            this.btnExport.TabIndex = 22;
            this.btnExport.Text = "Xuất file";
            this.btnExport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnExport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            //
            // menuExport
            //
            this.menuExport.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miExportExcel,
            this.miExportPdf,
            this.miExportCsv});
            this.menuExport.Name = "menuExport";
            //
            // miExportExcel
            //
            this.miExportExcel.Name = "miExportExcel";
            this.miExportExcel.Size = new System.Drawing.Size(150, 24);
            this.miExportExcel.Text = "Excel (.xlsx)";
            this.miExportExcel.Click += new System.EventHandler(this.miExportExcel_Click);
            //
            // miExportPdf
            //
            this.miExportPdf.Name = "miExportPdf";
            this.miExportPdf.Size = new System.Drawing.Size(150, 24);
            this.miExportPdf.Text = "PDF (.pdf)";
            this.miExportPdf.Click += new System.EventHandler(this.miExportPdf_Click);
            //
            // miExportCsv
            //
            this.miExportCsv.Name = "miExportCsv";
            this.miExportCsv.Size = new System.Drawing.Size(150, 24);
            this.miExportCsv.Text = "CSV (.csv)";
            this.miExportCsv.Click += new System.EventHandler(this.miExportCsv_Click);
            //
            // panelBody
            //
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 192);
            this.panelBody.Padding = new System.Windows.Forms.Padding(16, 0, 16, 8);
            this.panelBody.Size = new System.Drawing.Size(1280, 484);
            this.panelBody.TabIndex = 17;
            this.panelBody.Controls.Add(this.panelRight);
            this.panelBody.Name = "panelBody";
            //
            // panelRight
            //
            this.panelRight.BackColor = System.Drawing.Color.White;
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Padding = new System.Windows.Forms.Padding(0);
            this.panelRight.Size = new System.Drawing.Size(700, 480);
            this.panelRight.TabIndex = 19;
            this.panelRight.Controls.Add(this.flpDoiChieu);
            this.panelRight.Controls.Add(this.lblTieuDe);
            this.panelRight.Name = "panelRight";
            //
            // lblTieuDe
            //
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblTieuDe.Text = "Danh sách ảnh người";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Size = new System.Drawing.Size(700, 28);
            this.lblTieuDe.TabIndex = 20;
            this.lblTieuDe.Name = "lblTieuDe";
            //
            // flpDoiChieu
            //
            this.flpDoiChieu.AutoScroll = true;
            this.flpDoiChieu.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.flpDoiChieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpDoiChieu.Location = new System.Drawing.Point(0, 28);
            this.flpDoiChieu.Size = new System.Drawing.Size(700, 452);
            this.flpDoiChieu.Name = "flpDoiChieu";
            this.flpDoiChieu.TabIndex = 20;
            //
            // picLoadingAnh
            //
            this.picLoadingAnh.BackColor = System.Drawing.Color.Transparent;
            this.picLoadingAnh.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoadingAnh.Location = new System.Drawing.Point(620, 330);
            this.picLoadingAnh.Size = new System.Drawing.Size(120, 112);
            this.picLoadingAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLoadingAnh.TabStop = false;
            this.picLoadingAnh.Visible = false;
            this.picLoadingAnh.Name = "picLoadingAnh";
            //
            // panelFooter
            //
            this.panelFooter.BackColor = System.Drawing.Color.White;
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 716);
            this.panelFooter.Size = new System.Drawing.Size(1280, 44);
            this.panelFooter.TabIndex = 27;
            this.panelFooter.Controls.Add(this.pager);
            this.panelFooter.Controls.Add(this.progressBar1);
            this.panelFooter.Controls.Add(this.lblTongSo);
            this.panelFooter.Controls.Add(this.lblTotal);
            this.panelFooter.Name = "panelFooter";
            //
            // lblTotal
            //
            this.lblTotal.AutoSize = true;
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblTotal.Location = new System.Drawing.Point(16, 14);
            this.lblTotal.Text = "Tổng số: 0 bản ghi";
            this.lblTotal.Name = "lblTotal";
            //
            // lblTongSo
            //
            this.lblTongSo.AutoSize = true;
            this.lblTongSo.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblTongSo.Location = new System.Drawing.Point(200, 14);
            this.lblTongSo.Text = "";
            this.lblTongSo.Name = "lblTongSo";
            //
            // progressBar1
            //
            this.progressBar1.Location = new System.Drawing.Point(470, 14);
            this.progressBar1.Size = new System.Drawing.Size(160, 16);
            this.progressBar1.Visible = false;
            this.progressBar1.Name = "progressBar1";
            //
            // pager
            //
            this.pager.BackColor = System.Drawing.Color.White;
            this.pager.Dock = System.Windows.Forms.DockStyle.Right;
            this.pager.Name = "pager";
            this.pager.Size = new System.Drawing.Size(340, 36);
            this.pager.TabIndex = 28;
            this.pager.PageRequested += new System.EventHandler<int>(this.pager_PageRequested);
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
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmBCNguoiAnh";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Báo cáo ảnh người";
            this.Load += new System.EventHandler(this.frmBCNguoiAnh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picLoadingAnh)).EndInit();
            this.menuExport.ResumeLayout(false);
            this.menuExport.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.cellSapXep.ResumeLayout(false);
            this.cellSapXep.PerformLayout();
            this.cellBag.ResumeLayout(false);
            this.cellBag.PerformLayout();
            this.cellHat.ResumeLayout(false);
            this.cellHat.PerformLayout();
            this.cellBottom.ResumeLayout(false);
            this.cellBottom.PerformLayout();
            this.cellTop.ResumeLayout(false);
            this.cellTop.PerformLayout();
            this.cellGender.ResumeLayout(false);
            this.cellGender.PerformLayout();
            this.cellCamera.ResumeLayout(false);
            this.cellCamera.PerformLayout();
            this.flowFilter.ResumeLayout(false);
            this.flowFilter.PerformLayout();
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelFilter;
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
