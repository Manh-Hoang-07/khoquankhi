namespace STM_KhaiThac_AnNinh.Forms.Reports.Plate
{

    partial class frmBCBienSoAnh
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBCBienSoAnh));
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.flpDoiChieu = new System.Windows.Forms.FlowLayoutPanel();
            this.picLoadingAnh = new System.Windows.Forms.PictureBox();
            this.btnFind = new FontAwesome.Sharp.IconButton();
            this.label9 = new System.Windows.Forms.Label();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.cbxSapXep = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbxMauXe = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbxMauBien = new System.Windows.Forms.ComboBox();
            this.cbxLoaiXe = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtBienSo = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cbxHienThi_BS = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.cellCamera = new System.Windows.Forms.TableLayoutPanel();
            this.cellBienSo = new System.Windows.Forms.TableLayoutPanel();
            this.cellLoaiXe = new System.Windows.Forms.TableLayoutPanel();
            this.cellMauBien = new System.Windows.Forms.TableLayoutPanel();
            this.cellMauXe = new System.Windows.Forms.TableLayoutPanel();
            this.cellHienThi_BS = new System.Windows.Forms.TableLayoutPanel();
            this.cellPlateFormat = new System.Windows.Forms.TableLayoutPanel();
            this.lblPlateFormat = new System.Windows.Forms.Label();
            this.cbxPlateFormat = new System.Windows.Forms.ComboBox();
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
            this.lblTieuDe.Text = "Danh sách ảnh biển số";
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
            this.cbxCamera.Size = new System.Drawing.Size(200, 25);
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
            this.cbxSapXep.Size = new System.Drawing.Size(160, 25);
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
            // cbxMauXe
            // 
            resources.ApplyResources(this.cbxMauXe, "cbxMauXe");
            this.cbxMauXe.BackColor = System.Drawing.SystemColors.Window;
            this.cbxMauXe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxMauXe.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cbxMauXe.FormattingEnabled = true;
            this.cbxMauXe.Items.AddRange(new object[] {
            resources.GetString("cbxMauXe.Items"),
            resources.GetString("cbxMauXe.Items1"),
            resources.GetString("cbxMauXe.Items2"),
            resources.GetString("cbxMauXe.Items3"),
            resources.GetString("cbxMauXe.Items4"),
            resources.GetString("cbxMauXe.Items5"),
            resources.GetString("cbxMauXe.Items6"),
            resources.GetString("cbxMauXe.Items7"),
            resources.GetString("cbxMauXe.Items8"),
            resources.GetString("cbxMauXe.Items9"),
            resources.GetString("cbxMauXe.Items10"),
            resources.GetString("cbxMauXe.Items11"),
            resources.GetString("cbxMauXe.Items12"),
            resources.GetString("cbxMauXe.Items13"),
            resources.GetString("cbxMauXe.Items14")});
            this.cbxMauXe.Name = "cbxMauXe";
            this.cbxMauXe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxMauXe.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxMauXe.Size = new System.Drawing.Size(120, 25);
            this.cbxMauXe.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label2.Dock = System.Windows.Forms.DockStyle.None;
            // 
            // cbxMauBien
            // 
            resources.ApplyResources(this.cbxMauBien, "cbxMauBien");
            this.cbxMauBien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxMauBien.FormattingEnabled = true;
            this.cbxMauBien.Items.AddRange(new object[] {
            resources.GetString("cbxMauBien.Items"),
            resources.GetString("cbxMauBien.Items1"),
            resources.GetString("cbxMauBien.Items2"),
            resources.GetString("cbxMauBien.Items3"),
            resources.GetString("cbxMauBien.Items4")});
            this.cbxMauBien.Name = "cbxMauBien";
            this.cbxMauBien.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxMauBien.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxMauBien.Size = new System.Drawing.Size(110, 25);
            this.cbxMauBien.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            // 
            // cbxLoaiXe
            // 
            resources.ApplyResources(this.cbxLoaiXe, "cbxLoaiXe");
            this.cbxLoaiXe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLoaiXe.FormattingEnabled = true;
            this.cbxLoaiXe.Items.AddRange(new object[] {
            resources.GetString("cbxLoaiXe.Items"),
            resources.GetString("cbxLoaiXe.Items1"),
            resources.GetString("cbxLoaiXe.Items2"),
            resources.GetString("cbxLoaiXe.Items3"),
            resources.GetString("cbxLoaiXe.Items4"),
            resources.GetString("cbxLoaiXe.Items5")});
            this.cbxLoaiXe.Name = "cbxLoaiXe";
            this.cbxLoaiXe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxLoaiXe.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxLoaiXe.Size = new System.Drawing.Size(110, 25);
            this.cbxLoaiXe.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label8.Name = "label8";
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label8.AutoSize = true;
            this.label8.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label8.Dock = System.Windows.Forms.DockStyle.None;
            // 
            // txtBienSo
            // 
            resources.ApplyResources(this.txtBienSo, "txtBienSo");
            this.txtBienSo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtBienSo.Name = "txtBienSo";
            this.txtBienSo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBienSo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.txtBienSo.Size = new System.Drawing.Size(130, 25);
            this.txtBienSo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.txtBienSo.AutoSize = false;
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label10.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label10.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label10.Dock = System.Windows.Forms.DockStyle.None;
            // 
            // cbxHienThi_BS
            // 
            resources.ApplyResources(this.cbxHienThi_BS, "cbxHienThi_BS");
            this.cbxHienThi_BS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxHienThi_BS.FormattingEnabled = true;
            this.cbxHienThi_BS.Name = "cbxHienThi_BS";
            this.cbxHienThi_BS.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxHienThi_BS.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxHienThi_BS.Size = new System.Drawing.Size(160, 25);
            this.cbxHienThi_BS.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            // 
            // label13
            // 
            resources.ApplyResources(this.label13, "label13");
            this.label13.Name = "label13";
            this.label13.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label13.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label13.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label13.Dock = System.Windows.Forms.DockStyle.None;
            // 
            // label14
            // 
            resources.ApplyResources(this.label14, "label14");
            this.label14.Name = "label14";
            this.label14.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label14.AutoSize = true;
            this.label14.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label14.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label14.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label14.Dock = System.Windows.Forms.DockStyle.None;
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
            this.flowFilter.Controls.Add(this.cellBienSo);
            this.flowFilter.Controls.Add(this.cellLoaiXe);
            this.flowFilter.Controls.Add(this.cellMauBien);
            this.flowFilter.Controls.Add(this.cellMauXe);
            this.flowFilter.Controls.Add(this.cellHienThi_BS);
            this.flowFilter.Controls.Add(this.cellPlateFormat);
            this.flowFilter.Controls.Add(this.chkXoaTam);
            this.flowFilter.Controls.Add(this.btnFind);
            this.flowFilter.Controls.Add(this.btnSort);
            this.flowFilter.Controls.Add(this.cellSapXep);
            this.flowFilter.Controls.Add(this.btnExport);
            this.flowFilter.AutoSize = true;
            this.flowFilter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowFilter.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.flowFilter.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            // 
            // 
            // panelBody
            // 
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 192);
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
            // cellBienSo
            // 
            this.cellBienSo.AutoSize = true;
            this.cellBienSo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellBienSo.ColumnCount = 1;
            this.cellBienSo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellBienSo.Controls.Add(this.label8, 0, 0);
            this.cellBienSo.Controls.Add(this.txtBienSo, 0, 1);
            this.cellBienSo.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellBienSo.Name = "cellBienSo";
            this.cellBienSo.RowCount = 2;
            this.cellBienSo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellBienSo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellLoaiXe
            // 
            this.cellLoaiXe.AutoSize = true;
            this.cellLoaiXe.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellLoaiXe.ColumnCount = 1;
            this.cellLoaiXe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellLoaiXe.Controls.Add(this.label14, 0, 0);
            this.cellLoaiXe.Controls.Add(this.cbxLoaiXe, 0, 1);
            this.cellLoaiXe.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellLoaiXe.Name = "cellLoaiXe";
            this.cellLoaiXe.RowCount = 2;
            this.cellLoaiXe.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellLoaiXe.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellMauBien
            // 
            this.cellMauBien.AutoSize = true;
            this.cellMauBien.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellMauBien.ColumnCount = 1;
            this.cellMauBien.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellMauBien.Controls.Add(this.label2, 0, 0);
            this.cellMauBien.Controls.Add(this.cbxMauBien, 0, 1);
            this.cellMauBien.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellMauBien.Name = "cellMauBien";
            this.cellMauBien.RowCount = 2;
            this.cellMauBien.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellMauBien.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellMauXe
            // 
            this.cellMauXe.AutoSize = true;
            this.cellMauXe.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellMauXe.ColumnCount = 1;
            this.cellMauXe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellMauXe.Controls.Add(this.label13, 0, 0);
            this.cellMauXe.Controls.Add(this.cbxMauXe, 0, 1);
            this.cellMauXe.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellMauXe.Name = "cellMauXe";
            this.cellMauXe.RowCount = 2;
            this.cellMauXe.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellMauXe.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellHienThi_BS
            // 
            this.cellHienThi_BS.AutoSize = true;
            this.cellHienThi_BS.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellHienThi_BS.ColumnCount = 1;
            this.cellHienThi_BS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellHienThi_BS.Controls.Add(this.label10, 0, 0);
            this.cellHienThi_BS.Controls.Add(this.cbxHienThi_BS, 0, 1);
            this.cellHienThi_BS.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellHienThi_BS.Name = "cellHienThi_BS";
            this.cellHienThi_BS.RowCount = 2;
            this.cellHienThi_BS.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellHienThi_BS.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // lblPlateFormat
            // 
            this.lblPlateFormat.AutoSize = true;
            this.lblPlateFormat.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblPlateFormat.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblPlateFormat.Name = "lblPlateFormat";
            this.lblPlateFormat.Text = "Định dạng biển";
            // 
            // cbxPlateFormat
            // 
            this.cbxPlateFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxPlateFormat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxPlateFormat.FormattingEnabled = true;
            this.cbxPlateFormat.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxPlateFormat.Name = "cbxPlateFormat";
            this.cbxPlateFormat.Size = new System.Drawing.Size(160, 25);
            // 
            // cellPlateFormat
            // 
            this.cellPlateFormat.AutoSize = true;
            this.cellPlateFormat.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellPlateFormat.ColumnCount = 1;
            this.cellPlateFormat.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellPlateFormat.Controls.Add(this.lblPlateFormat, 0, 0);
            this.cellPlateFormat.Controls.Add(this.cbxPlateFormat, 0, 1);
            this.cellPlateFormat.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellPlateFormat.Name = "cellPlateFormat";
            this.cellPlateFormat.RowCount = 2;
            this.cellPlateFormat.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellPlateFormat.RowStyles.Add(new System.Windows.Forms.RowStyle());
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
            // frmBCBienSoAnh
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.DoubleBuffered = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.Controls.Add(this.picLoadingAnh);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelFilter);
            this.Name = "frmBCBienSoAnh";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBCBienSoAnh_FormClosing);
            this.Load += new System.EventHandler(this.frmEventList_Load);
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
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbxSapXep;
        private System.Windows.Forms.ComboBox cbxMauXe;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbxMauBien;
        private System.Windows.Forms.ComboBox cbxLoaiXe;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtBienSo;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cbxHienThi_BS;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Panel panelFilter;
        private STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker time;
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelFooter;
        private STM_KhaiThac_AnNinh.Controls.Reports.ReportPager pager;
        private System.Windows.Forms.TableLayoutPanel cellCamera;
        private System.Windows.Forms.TableLayoutPanel cellBienSo;
        private System.Windows.Forms.TableLayoutPanel cellLoaiXe;
        private System.Windows.Forms.TableLayoutPanel cellMauBien;
        private System.Windows.Forms.TableLayoutPanel cellMauXe;
        private System.Windows.Forms.TableLayoutPanel cellHienThi_BS;
        private System.Windows.Forms.TableLayoutPanel cellPlateFormat;
        private System.Windows.Forms.Label lblPlateFormat;
        private System.Windows.Forms.ComboBox cbxPlateFormat;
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