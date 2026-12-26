namespace STM_KhaiThac_AnNinh.Forms.Reports.Security
{
    partial class frmBCAnNinhAnh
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBCAnNinhAnh));
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.flpDoiChieu = new System.Windows.Forms.FlowLayoutPanel();
            this.picLoadingAnh = new System.Windows.Forms.PictureBox();
            this.cbxLoaiBaoCao = new STM_KhaiThac_AnNinh.Core.Common.ComboLoc();
            this.label1 = new System.Windows.Forms.Label();
            this.btnFind = new FontAwesome.Sharp.IconButton();
            this.label9 = new System.Windows.Forms.Label();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.cbxSapXep = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cellLoaiBaoCao = new System.Windows.Forms.TableLayoutPanel();
            this.cellCamera = new System.Windows.Forms.TableLayoutPanel();
            this.cellSapXep = new System.Windows.Forms.TableLayoutPanel();
            this.components = new System.ComponentModel.Container();
            this.btnSort = new FontAwesome.Sharp.IconButton();
            this.menuSort = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnExport = new FontAwesome.Sharp.IconButton();
            this.menuExport = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuReview = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmiXacNhanXuLy = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiGhiChu = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiKhoiPhuc = new System.Windows.Forms.ToolStripMenuItem();
            this.chkXoaTam = new System.Windows.Forms.CheckBox();
            this.miExportExcel = new System.Windows.Forms.ToolStripMenuItem();
            this.miExportPdf = new System.Windows.Forms.ToolStripMenuItem();
            this.miExportCsv = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.picLoadingAnh)).BeginInit();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.time = new STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker();
            this.flowFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panelRight = new System.Windows.Forms.Panel();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.pager = new STM_KhaiThac_AnNinh.Controls.Reports.ReportPager();
            this.SuspendLayout();
            // 
            // saveFileDialog1
            // 
            resources.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
            // 
            // lblTieuDe
            // 
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Size = new System.Drawing.Size(300, 28);
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpDoiChieu
            // 
            resources.ApplyResources(this.flpDoiChieu, "flpDoiChieu");
            this.flpDoiChieu.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.flpDoiChieu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.flpDoiChieu.Name = "flpDoiChieu";
            this.flpDoiChieu.Dock = System.Windows.Forms.DockStyle.Fill;
            // 
            // picLoadingAnh
            // 
            resources.ApplyResources(this.picLoadingAnh, "picLoadingAnh");
            this.picLoadingAnh.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoadingAnh.Name = "picLoadingAnh";
            this.picLoadingAnh.BackColor = System.Drawing.Color.Transparent;
            this.picLoadingAnh.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picLoadingAnh.Location = new System.Drawing.Point(620, 330);
            this.picLoadingAnh.Size = new System.Drawing.Size(120, 112);
            this.picLoadingAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLoadingAnh.TabStop = false;
            // 
            // cbxLoaiBaoCao
            // 
            resources.ApplyResources(this.cbxLoaiBaoCao, "cbxLoaiBaoCao");
            this.cbxLoaiBaoCao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLoaiBaoCao.FormattingEnabled = true;
            this.cbxLoaiBaoCao.Items.AddRange(new object[] {
            resources.GetString("cbxLoaiBaoCao.Items"),
            resources.GetString("cbxLoaiBaoCao.Items1"),
            resources.GetString("cbxLoaiBaoCao.Items2"),
            resources.GetString("cbxLoaiBaoCao.Items3")});
            this.cbxLoaiBaoCao.Name = "cbxLoaiBaoCao";
            this.cbxLoaiBaoCao.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxLoaiBaoCao.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxLoaiBaoCao.Size = new System.Drawing.Size(210, 25);
            this.cbxLoaiBaoCao.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.cbxLoaiBaoCao.SelectedIndexChanged += new System.EventHandler(this.cbxLoaiBaoCao_SelectedIndexChanged);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label1.Dock = System.Windows.Forms.DockStyle.None;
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
            this.btnFind.Click += new System.EventHandler(this.btnRunReport_Click);
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label9.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label9.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label9.Dock = System.Windows.Forms.DockStyle.None;
            // 
            // cbxCamera
            // 
            resources.ApplyResources(this.cbxCamera, "cbxCamera");
            this.cbxCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCamera.FormattingEnabled = true;
            this.cbxCamera.Items.AddRange(new object[] {
            resources.GetString("cbxCamera.Items")});
            this.cbxCamera.Name = "cbxCamera";
            this.cbxCamera.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxCamera.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxCamera.Size = new System.Drawing.Size(210, 25);
            this.cbxCamera.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            // 
            // cbxSapXep
            // 
            resources.ApplyResources(this.cbxSapXep, "cbxSapXep");
            this.cbxSapXep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxSapXep.FormattingEnabled = true;
            this.cbxSapXep.Items.AddRange(new object[] {
            resources.GetString("cbxSapXep.Items"),
            resources.GetString("cbxSapXep.Items1")});
            this.cbxSapXep.Name = "cbxSapXep";
            this.cbxSapXep.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxSapXep.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxSapXep.Size = new System.Drawing.Size(170, 25);
            this.cbxSapXep.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label7.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label7.Dock = System.Windows.Forms.DockStyle.None;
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
            this.flowFilter.Controls.Add(this.cellLoaiBaoCao);
            this.flowFilter.Controls.Add(this.cellCamera);
            this.flowFilter.Controls.Add(this.chkXoaTam);
            this.flowFilter.Controls.Add(this.btnSort);
            this.flowFilter.Controls.Add(this.cellSapXep);
            this.flowFilter.Controls.Add(this.btnFind);
            this.flowFilter.Controls.Add(this.btnExport);
            this.flowFilter.AutoSize = true;
            this.flowFilter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowFilter.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.flowFilter.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            // 
            // panelBody
            // 
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 152);
            this.panelBody.Padding = new System.Windows.Forms.Padding(16, 0, 16, 8);
            this.panelBody.Size = new System.Drawing.Size(1280, 500);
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
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.White;
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 724);
            this.panelFooter.Size = new System.Drawing.Size(1280, 36);
            this.panelFooter.TabIndex = 27;
            this.panelFooter.Controls.Add(this.pager);
            this.panelFooter.Name = "panelFooter";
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
            // cellLoaiBaoCao
            // 
            this.cellLoaiBaoCao.AutoSize = true;
            this.cellLoaiBaoCao.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellLoaiBaoCao.ColumnCount = 1;
            this.cellLoaiBaoCao.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellLoaiBaoCao.Controls.Add(this.label1, 0, 0);
            this.cellLoaiBaoCao.Controls.Add(this.cbxLoaiBaoCao, 0, 1);
            this.cellLoaiBaoCao.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellLoaiBaoCao.Name = "cellLoaiBaoCao";
            this.cellLoaiBaoCao.RowCount = 2;
            this.cellLoaiBaoCao.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellLoaiBaoCao.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellCamera
            // 
            this.cellCamera.AutoSize = true;
            this.cellCamera.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellCamera.ColumnCount = 1;
            this.cellCamera.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellCamera.Controls.Add(this.label7, 0, 0);
            this.cellCamera.Controls.Add(this.cbxCamera, 0, 1);
            this.cellCamera.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellCamera.Name = "cellCamera";
            this.cellCamera.RowCount = 2;
            this.cellCamera.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellCamera.RowStyles.Add(new System.Windows.Forms.RowStyle());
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
            this.btnExport.Text = "Xuất file";
            this.btnExport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnExport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            this.btnExport.Paint += new System.Windows.Forms.PaintEventHandler(this.DropDownButton_Paint);
            // 
            // miExportExcel
            // 
            this.miExportExcel.Name = "miExportExcel";
            this.miExportExcel.Size = new System.Drawing.Size(170, 24);
            this.miExportExcel.Text = "Excel (.xlsx)";
            this.miExportExcel.Click += new System.EventHandler(this.miExportExcel_Click);
            // 
            // miExportPdf
            // 
            this.miExportPdf.Name = "miExportPdf";
            this.miExportPdf.Size = new System.Drawing.Size(170, 24);
            this.miExportPdf.Text = "PDF (.pdf)";
            this.miExportPdf.Click += new System.EventHandler(this.miExportPdf_Click);
            // 
            // miExportCsv
            // 
            this.miExportCsv.Name = "miExportCsv";
            this.miExportCsv.Size = new System.Drawing.Size(170, 24);
            this.miExportCsv.Text = "CSV (.csv)";
            this.miExportCsv.Click += new System.EventHandler(this.miExportCsv_Click);
            // 
            // menuExport
            // 
            this.menuExport.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.miExportExcel, this.miExportPdf, this.miExportCsv });
            this.menuExport.Name = "menuExport";
            // 
            // menuReview
            // 
            this.menuReview.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.cmiXacNhanXuLy, this.cmiGhiChu, this.cmiKhoiPhuc });
            this.menuReview.Name = "menuReview";
            resources.ApplyResources(this.menuReview, "menuReview");
            // 
            // cmiXacNhanXuLy
            // 
            this.cmiXacNhanXuLy.Name = "cmiXacNhanXuLy";
            resources.ApplyResources(this.cmiXacNhanXuLy, "cmiXacNhanXuLy");
            // 
            // cmiGhiChu
            // 
            this.cmiGhiChu.Name = "cmiGhiChu";
            resources.ApplyResources(this.cmiGhiChu, "cmiGhiChu");
            // 
            // cmiKhoiPhuc
            // 
            this.cmiKhoiPhuc.Name = "cmiKhoiPhuc";
            this.cmiKhoiPhuc.Size = new System.Drawing.Size(164, 22);
            this.cmiKhoiPhuc.Text = "Khôi phục";
            this.cmiKhoiPhuc.Visible = false;
            // 
            // chkXoaTam
            // 
            this.chkXoaTam.AutoSize = true;
            this.chkXoaTam.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkXoaTam.Margin = new System.Windows.Forms.Padding(0, 22, 14, 6);
            this.chkXoaTam.Name = "chkXoaTam";
            this.chkXoaTam.Text = "Xóa tạm";
            this.chkXoaTam.UseVisualStyleBackColor = true;
            this.chkXoaTam.CheckedChanged += new System.EventHandler(this.chkXoaTam_CheckedChanged);
            // 
            // cellSapXep
            // 
            this.cellSapXep.AutoSize = true;
            this.cellSapXep.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellSapXep.ColumnCount = 1;
            this.cellSapXep.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellSapXep.Controls.Add(this.label9, 0, 0);
            this.cellSapXep.Controls.Add(this.cbxSapXep, 0, 1);
            this.cellSapXep.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellSapXep.Name = "cellSapXep";
            this.cellSapXep.Visible = false;
            this.cellSapXep.RowCount = 2;
            this.cellSapXep.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellSapXep.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // frmBCAnNinhAnh
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.Controls.Add(this.picLoadingAnh);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelFilter);
            this.Name = "frmBCAnNinhAnh";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBCAnNinhAnh_FormClosing);
            this.Load += new System.EventHandler(this.frmBCAnNinhAnh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picLoadingAnh)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.FlowLayoutPanel flpDoiChieu;
        private System.Windows.Forms.PictureBox picLoadingAnh;
        private System.Windows.Forms.ComboBox cbxCamera;
        private System.Windows.Forms.Label label7;
        private FontAwesome.Sharp.IconButton btnFind;
        private STM_KhaiThac_AnNinh.Core.Common.ComboLoc cbxLoaiBaoCao;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbxSapXep;
        private System.Windows.Forms.Panel panelFilter;
        private STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker time;
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelFooter;
        private STM_KhaiThac_AnNinh.Controls.Reports.ReportPager pager;
        private System.Windows.Forms.TableLayoutPanel cellLoaiBaoCao;
        private System.Windows.Forms.TableLayoutPanel cellCamera;
        private System.Windows.Forms.TableLayoutPanel cellSapXep;
        private FontAwesome.Sharp.IconButton btnSort;
        private System.Windows.Forms.ContextMenuStrip menuSort;
        private FontAwesome.Sharp.IconButton btnExport;
        private System.Windows.Forms.ContextMenuStrip menuExport;
        private System.Windows.Forms.ContextMenuStrip menuReview;
        private System.Windows.Forms.ToolStripMenuItem cmiXacNhanXuLy;
        private System.Windows.Forms.ToolStripMenuItem cmiGhiChu;
        private System.Windows.Forms.ToolStripMenuItem cmiKhoiPhuc;
        private System.Windows.Forms.CheckBox chkXoaTam;
        private System.Windows.Forms.ToolStripMenuItem miExportExcel;
        private System.Windows.Forms.ToolStripMenuItem miExportPdf;
        private System.Windows.Forms.ToolStripMenuItem miExportCsv;
    }

}