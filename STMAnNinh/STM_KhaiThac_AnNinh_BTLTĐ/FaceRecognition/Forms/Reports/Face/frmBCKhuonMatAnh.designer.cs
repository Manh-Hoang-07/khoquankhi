namespace STM_KhaiThac_AnNinh.Forms.Reports.Face
{
    partial class frmBCKhuonMatAnh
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBCKhuonMatAnh));
            System.Windows.Forms.DataGridViewCellStyle rptHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rptAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rptCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.IDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GioColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KhuonMatKhacColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TongKhuonMatColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dateTimeFull = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BangEventColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timkiemWorker = new System.ComponentModel.BackgroundWorker();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblDailySummary = new System.Windows.Forms.Label();
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.flpDoiChieu = new System.Windows.Forms.FlowLayoutPanel();
            this.loadKhuonMatWorker = new System.ComponentModel.BackgroundWorker();
            this.picLoading2 = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.chkGomNhom = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnFind = new FontAwesome.Sharp.IconButton();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cboKinh = new System.Windows.Forms.ComboBox();
            this.cboKhauTrang = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cboNhom = new System.Windows.Forms.ComboBox();
            this.cbxHienThi = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btnCanBo = new System.Windows.Forms.Button();
            this.txtTenNhanVienTimKiem = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.cbxSapXep = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnHienLuaChon = new System.Windows.Forms.Button();
            this.btnThemAnhHangLoat = new System.Windows.Forms.Button();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.time = new STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker();
            this.flowFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.panelRight = new System.Windows.Forms.Panel();
            this.panelImageHeader = new System.Windows.Forms.Panel();
            this.flowLegend = new System.Windows.Forms.FlowLayoutPanel();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.pager = new STM_KhaiThac_AnNinh.Controls.Reports.ReportPager();
            this.cellCamera = new System.Windows.Forms.TableLayoutPanel();
            this.cellTenNhanVienTimKiem = new System.Windows.Forms.TableLayoutPanel();
            this.cellNhom = new System.Windows.Forms.TableLayoutPanel();
            this.cellKhauTrang = new System.Windows.Forms.TableLayoutPanel();
            this.cellKinh = new System.Windows.Forms.TableLayoutPanel();
            this.cellHienThi = new System.Windows.Forms.TableLayoutPanel();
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
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading2)).BeginInit();
            this.panelFilter.SuspendLayout();
            this.flowFilter.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.panelImageHeader.SuspendLayout();
            this.flowLegend.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            //
            // kiểu ô của lưới (giống các báo cáo khác)
            //
            rptHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            rptHeaderStyle.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            rptHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            rptHeaderStyle.ForeColor = System.Drawing.Color.White;
            rptHeaderStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            rptHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            rptHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            rptHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            rptAltStyle.BackColor = System.Drawing.Color.FromArgb(236, 242, 250);
            rptCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            rptCellStyle.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            rptCellStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            rptCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(51, 153, 255);
            rptCellStyle.SelectionForeColor = System.Drawing.Color.White;
            //
            // saveFileDialog1
            //
            resources.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
            //
            // dataGridView1
            //
            resources.ApplyResources(this.dataGridView1, "dataGridView1");
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeight = 36;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IDColumn,
            this.DateColumn,
            this.GioColumn,
            this.TimeColumn,
            this.KhuonMatKhacColumn,
            this.TongKhuonMatColumn,
            this.dateTimeFull,
            this.BangEventColumn});
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = rptHeaderStyle;
            this.dataGridView1.AlternatingRowsDefaultCellStyle = rptAltStyle;
            this.dataGridView1.DefaultCellStyle = rptCellStyle;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 32;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 30);
            this.dataGridView1.Size = new System.Drawing.Size(500, 486);
            this.dataGridView1.TabIndex = 18;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.dataGridView1_CellValueNeeded);
            this.dataGridView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
            this.dataGridView1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyUp);
            //
            // IDColumn
            //
            resources.ApplyResources(this.IDColumn, "IDColumn");
            this.IDColumn.Name = "IDColumn";
            this.IDColumn.ReadOnly = true;
            this.IDColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IDColumn.Width = 50;
            //
            // DateColumn
            //
            resources.ApplyResources(this.DateColumn, "DateColumn");
            this.DateColumn.Name = "DateColumn";
            this.DateColumn.ReadOnly = true;
            this.DateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DateColumn.Width = 90;
            //
            // GioColumn
            //
            resources.ApplyResources(this.GioColumn, "GioColumn");
            this.GioColumn.Name = "GioColumn";
            this.GioColumn.ReadOnly = true;
            this.GioColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.GioColumn.Width = 150;
            //
            // TimeColumn
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.TimeColumn.DefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.TimeColumn, "TimeColumn");
            this.TimeColumn.Name = "TimeColumn";
            this.TimeColumn.ReadOnly = true;
            this.TimeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TimeColumn.Width = 75;
            //
            // KhuonMatKhacColumn
            //
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.KhuonMatKhacColumn.DefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.KhuonMatKhacColumn, "KhuonMatKhacColumn");
            this.KhuonMatKhacColumn.Name = "KhuonMatKhacColumn";
            this.KhuonMatKhacColumn.ReadOnly = true;
            this.KhuonMatKhacColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.KhuonMatKhacColumn.Width = 110;
            //
            // TongKhuonMatColumn
            //
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.TongKhuonMatColumn.DefaultCellStyle = dataGridViewCellStyle3;
            resources.ApplyResources(this.TongKhuonMatColumn, "TongKhuonMatColumn");
            this.TongKhuonMatColumn.Name = "TongKhuonMatColumn";
            this.TongKhuonMatColumn.ReadOnly = true;
            this.TongKhuonMatColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TongKhuonMatColumn.Width = 65;
            //
            // dateTimeFull
            //
            resources.ApplyResources(this.dateTimeFull, "dateTimeFull");
            this.dateTimeFull.Name = "dateTimeFull";
            this.dateTimeFull.ReadOnly = true;
            //
            // BangEventColumn
            //
            resources.ApplyResources(this.BangEventColumn, "BangEventColumn");
            this.BangEventColumn.Name = "BangEventColumn";
            this.BangEventColumn.ReadOnly = true;
            //
            // timkiemWorker
            //
            this.timkiemWorker.WorkerReportsProgress = true;
            this.timkiemWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.timkiemWorker_DoWork);
            this.timkiemWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.timkiemWorker_RunWorkerCompleted);
            //
            // lblDailySummary
            //
            this.lblDailySummary.BackColor = System.Drawing.Color.Transparent;
            this.lblDailySummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDailySummary.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblDailySummary.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblDailySummary.Location = new System.Drawing.Point(0, 0);
            this.lblDailySummary.Name = "lblDailySummary";
            this.lblDailySummary.Size = new System.Drawing.Size(500, 30);
            this.lblDailySummary.Text = "Thống kê theo ngày";
            this.lblDailySummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTieuDe
            //
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(0);
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Size = new System.Drawing.Size(400, 30);
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.Text = "Danh sách ảnh khuôn mặt";
            //
            // flowLegend
            //
            this.flowLegend.AutoSize = true;
            this.flowLegend.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowLegend.Dock = System.Windows.Forms.DockStyle.Right;
            this.flowLegend.Location = new System.Drawing.Point(420, 0);
            this.flowLegend.Name = "flowLegend";
            this.flowLegend.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.flowLegend.Size = new System.Drawing.Size(300, 30);
            this.flowLegend.WrapContents = false;
            this.flowLegend.Controls.Add(this.panel1);
            this.flowLegend.Controls.Add(this.label1);
            this.flowLegend.Controls.Add(this.panel3);
            this.flowLegend.Controls.Add(this.label3);
            this.flowLegend.Controls.Add(this.panel4);
            this.flowLegend.Controls.Add(this.label4);
            //
            // panel1
            //
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Name = "panel1";
            this.panel1.Dock = System.Windows.Forms.DockStyle.None;
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.panel1.Margin = new System.Windows.Forms.Padding(0, 4, 6, 0);
            this.panel1.Size = new System.Drawing.Size(12, 12);
            //
            // label1
            //
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.None;
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.label1.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            //
            // panel3
            //
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(26)))), ((int)(((byte)(35)))));
            this.panel3.Name = "panel3";
            this.panel3.Dock = System.Windows.Forms.DockStyle.None;
            this.panel3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.panel3.Margin = new System.Windows.Forms.Padding(0, 4, 6, 0);
            this.panel3.Size = new System.Drawing.Size(12, 12);
            //
            // label3
            //
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.None;
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.label3.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            //
            // panel4
            //
            resources.ApplyResources(this.panel4, "panel4");
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.panel4.Name = "panel4";
            this.panel4.Dock = System.Windows.Forms.DockStyle.None;
            this.panel4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.panel4.Margin = new System.Windows.Forms.Padding(0, 4, 6, 0);
            this.panel4.Size = new System.Drawing.Size(12, 12);
            //
            // label4
            //
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.None;
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.label4.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            //
            // picLoading
            //
            resources.ApplyResources(this.picLoading, "picLoading");
            this.picLoading.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoading.Name = "picLoading";
            this.picLoading.BackColor = System.Drawing.Color.Transparent;
            this.picLoading.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picLoading.Dock = System.Windows.Forms.DockStyle.None;
            this.picLoading.Location = new System.Drawing.Point(620, 330);
            this.picLoading.Size = new System.Drawing.Size(120, 112);
            this.picLoading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLoading.TabStop = false;
            //
            // flpDoiChieu
            //
            resources.ApplyResources(this.flpDoiChieu, "flpDoiChieu");
            this.flpDoiChieu.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.flpDoiChieu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.flpDoiChieu.Name = "flpDoiChieu";
            this.flpDoiChieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpDoiChieu.Margin = new System.Windows.Forms.Padding(0);
            //
            // loadKhuonMatWorker
            //
            this.loadKhuonMatWorker.WorkerReportsProgress = true;
            this.loadKhuonMatWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.loadKhuonMatWorker_DoWork);
            this.loadKhuonMatWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.loadKhuonMatWorker_RunWorkerCompleted);
            //
            // picLoading2
            //
            resources.ApplyResources(this.picLoading2, "picLoading2");
            this.picLoading2.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoading2.Name = "picLoading2";
            this.picLoading2.BackColor = System.Drawing.Color.Transparent;
            this.picLoading2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picLoading2.Dock = System.Windows.Forms.DockStyle.None;
            this.picLoading2.Location = new System.Drawing.Point(840, 400);
            this.picLoading2.Size = new System.Drawing.Size(120, 112);
            this.picLoading2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLoading2.TabStop = false;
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
            // label23
            //
            resources.ApplyResources(this.label23, "label23");
            this.label23.Name = "label23";
            this.label23.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label23.AutoSize = true;
            this.label23.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label23.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label23.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label23.Dock = System.Windows.Forms.DockStyle.None;
            //
            // txtTenNhanVienTimKiem
            //
            resources.ApplyResources(this.txtTenNhanVienTimKiem, "txtTenNhanVienTimKiem");
            this.txtTenNhanVienTimKiem.BackColor = System.Drawing.Color.White;
            this.txtTenNhanVienTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenNhanVienTimKiem.Name = "txtTenNhanVienTimKiem";
            this.txtTenNhanVienTimKiem.ReadOnly = true;
            this.txtTenNhanVienTimKiem.TabStop = false;
            this.txtTenNhanVienTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTenNhanVienTimKiem.AutoSize = false;
            this.txtTenNhanVienTimKiem.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.txtTenNhanVienTimKiem.Size = new System.Drawing.Size(200, 25);
            this.txtTenNhanVienTimKiem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.txtTenNhanVienTimKiem.Dock = System.Windows.Forms.DockStyle.None;
            //
            // btnCanBo
            //
            resources.ApplyResources(this.btnCanBo, "btnCanBo");
            this.btnCanBo.Name = "btnCanBo";
            this.btnCanBo.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnCanBo.Text = "...";
            this.btnCanBo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnCanBo.Image = null;
            this.btnCanBo.Padding = new System.Windows.Forms.Padding(0);
            this.btnCanBo.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.btnCanBo.Size = new System.Drawing.Size(32, 25);
            this.btnCanBo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnCanBo.Dock = System.Windows.Forms.DockStyle.None;
            this.btnCanBo.UseVisualStyleBackColor = true;
            this.btnCanBo.Click += new System.EventHandler(this.btnCanBo_Click);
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
            // cboNhom
            //
            resources.ApplyResources(this.cboNhom, "cboNhom");
            this.cboNhom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhom.FormattingEnabled = true;
            this.cboNhom.Name = "cboNhom";
            this.cboNhom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboNhom.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cboNhom.Size = new System.Drawing.Size(130, 25);
            this.cboNhom.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            //
            // label6
            //
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label6.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label6.Dock = System.Windows.Forms.DockStyle.None;
            //
            // cboKhauTrang
            //
            resources.ApplyResources(this.cboKhauTrang, "cboKhauTrang");
            this.cboKhauTrang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhauTrang.FormattingEnabled = true;
            this.cboKhauTrang.Items.AddRange(new object[] {
            resources.GetString("cboKhauTrang.Items"),
            resources.GetString("cboKhauTrang.Items1"),
            resources.GetString("cboKhauTrang.Items2")});
            this.cboKhauTrang.Name = "cboKhauTrang";
            this.cboKhauTrang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboKhauTrang.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cboKhauTrang.Size = new System.Drawing.Size(110, 25);
            this.cboKhauTrang.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            //
            // label5
            //
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label5.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label5.Dock = System.Windows.Forms.DockStyle.None;
            //
            // cboKinh
            //
            resources.ApplyResources(this.cboKinh, "cboKinh");
            this.cboKinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKinh.FormattingEnabled = true;
            this.cboKinh.Items.AddRange(new object[] {
            resources.GetString("cboKinh.Items"),
            resources.GetString("cboKinh.Items1"),
            resources.GetString("cboKinh.Items2"),
            resources.GetString("cboKinh.Items3"),
            resources.GetString("cboKinh.Items4")});
            this.cboKinh.Name = "cboKinh";
            this.cboKinh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboKinh.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cboKinh.Size = new System.Drawing.Size(130, 25);
            this.cboKinh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            //
            // label11
            //
            resources.ApplyResources(this.label11, "label11");
            this.label11.Name = "label11";
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label11.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label11.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label11.Dock = System.Windows.Forms.DockStyle.None;
            //
            // cbxHienThi
            //
            resources.ApplyResources(this.cbxHienThi, "cbxHienThi");
            this.cbxHienThi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxHienThi.FormattingEnabled = true;
            this.cbxHienThi.Items.AddRange(new object[] {
            resources.GetString("cbxHienThi.Items"),
            resources.GetString("cbxHienThi.Items1"),
            resources.GetString("cbxHienThi.Items2")});
            this.cbxHienThi.Name = "cbxHienThi";
            this.cbxHienThi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxHienThi.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxHienThi.Size = new System.Drawing.Size(190, 25);
            this.cbxHienThi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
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
            // chkGomNhom
            //
            resources.ApplyResources(this.chkGomNhom, "chkGomNhom");
            this.chkGomNhom.Name = "chkGomNhom";
            this.chkGomNhom.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.chkGomNhom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkGomNhom.AutoSize = true;
            this.chkGomNhom.Margin = new System.Windows.Forms.Padding(0, 24, 8, 6);
            this.chkGomNhom.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.chkGomNhom.Dock = System.Windows.Forms.DockStyle.None;
            this.chkGomNhom.UseVisualStyleBackColor = true;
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
            // btnHienLuaChon
            //
            resources.ApplyResources(this.btnHienLuaChon, "btnHienLuaChon");
            this.btnHienLuaChon.Name = "btnHienLuaChon";
            this.btnHienLuaChon.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnHienLuaChon.Image = null;
            this.btnHienLuaChon.Padding = new System.Windows.Forms.Padding(0);
            this.btnHienLuaChon.Margin = new System.Windows.Forms.Padding(0, 20, 8, 6);
            this.btnHienLuaChon.Size = new System.Drawing.Size(130, 25);
            this.btnHienLuaChon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnHienLuaChon.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnHienLuaChon.Dock = System.Windows.Forms.DockStyle.None;
            this.btnHienLuaChon.UseVisualStyleBackColor = true;
            this.btnHienLuaChon.Click += new System.EventHandler(this.btnHienLuaChon_Click);
            //
            // btnThemAnhHangLoat
            //
            resources.ApplyResources(this.btnThemAnhHangLoat, "btnThemAnhHangLoat");
            this.btnThemAnhHangLoat.Name = "btnThemAnhHangLoat";
            this.btnThemAnhHangLoat.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnThemAnhHangLoat.Image = null;
            this.btnThemAnhHangLoat.AutoSize = true;
            this.btnThemAnhHangLoat.MinimumSize = new System.Drawing.Size(0, 25);
            this.btnThemAnhHangLoat.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.btnThemAnhHangLoat.Margin = new System.Windows.Forms.Padding(0, 20, 8, 6);
            this.btnThemAnhHangLoat.Size = new System.Drawing.Size(180, 25);
            this.btnThemAnhHangLoat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnThemAnhHangLoat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnThemAnhHangLoat.Dock = System.Windows.Forms.DockStyle.None;
            this.btnThemAnhHangLoat.UseVisualStyleBackColor = true;
            this.btnThemAnhHangLoat.Click += new System.EventHandler(this.btnThemAnhHangLoat_Click);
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
            this.flowFilter.Controls.Add(this.cellTenNhanVienTimKiem);
            this.flowFilter.Controls.Add(this.cellNhom);
            this.flowFilter.Controls.Add(this.cellKhauTrang);
            this.flowFilter.Controls.Add(this.cellKinh);
            this.flowFilter.Controls.Add(this.cellHienThi);
            this.flowFilter.Controls.Add(this.chkGomNhom);
            this.flowFilter.Controls.Add(this.chkXoaTam);
            this.flowFilter.Controls.Add(this.btnFind);
            this.flowFilter.Controls.Add(this.btnSort);
            this.flowFilter.Controls.Add(this.cellSapXep);
            this.flowFilter.Controls.Add(this.btnExport);
            this.flowFilter.Controls.Add(this.btnHienLuaChon);
            this.flowFilter.Controls.Add(this.btnThemAnhHangLoat);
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
            this.panelBody.Size = new System.Drawing.Size(1280, 532);
            this.panelBody.TabIndex = 17;
            this.panelBody.Controls.Add(this.panelRight);
            this.panelBody.Controls.Add(this.panelLeft);
            this.panelBody.Name = "panelBody";
            //
            // panelLeft
            //
            this.panelLeft.BackColor = System.Drawing.Color.White;
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(16, 0);
            this.panelLeft.Padding = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.panelLeft.Size = new System.Drawing.Size(574, 524);
            this.panelLeft.TabIndex = 18;
            this.panelLeft.Controls.Add(this.dataGridView1);
            this.panelLeft.Controls.Add(this.lblDailySummary);
            this.panelLeft.Name = "panelLeft";
            //
            // panelRight
            //
            this.panelRight.BackColor = System.Drawing.Color.White;
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(590, 0);
            this.panelRight.Padding = new System.Windows.Forms.Padding(0);
            this.panelRight.Size = new System.Drawing.Size(674, 524);
            this.panelRight.TabIndex = 19;
            this.panelRight.Controls.Add(this.flpDoiChieu);
            this.panelRight.Controls.Add(this.panelImageHeader);
            this.panelRight.Name = "panelRight";
            //
            // panelImageHeader
            //
            this.panelImageHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelImageHeader.Location = new System.Drawing.Point(0, 0);
            this.panelImageHeader.Size = new System.Drawing.Size(674, 30);
            this.panelImageHeader.Controls.Add(this.lblTieuDe);
            this.panelImageHeader.Controls.Add(this.flowLegend);
            this.panelImageHeader.Name = "panelImageHeader";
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
            // cellTenNhanVienTimKiem
            // 
            this.cellTenNhanVienTimKiem.AutoSize = true;
            this.cellTenNhanVienTimKiem.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellTenNhanVienTimKiem.ColumnCount = 2;
            this.cellTenNhanVienTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellTenNhanVienTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellTenNhanVienTimKiem.Controls.Add(this.label23, 0, 0);
            this.cellTenNhanVienTimKiem.Controls.Add(this.txtTenNhanVienTimKiem, 0, 1);
            this.cellTenNhanVienTimKiem.Controls.Add(this.btnCanBo, 1, 1);
            this.cellTenNhanVienTimKiem.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellTenNhanVienTimKiem.Name = "cellTenNhanVienTimKiem";
            this.cellTenNhanVienTimKiem.RowCount = 2;
            this.cellTenNhanVienTimKiem.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellTenNhanVienTimKiem.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellTenNhanVienTimKiem.SetColumnSpan(this.label23, 2);
            // 
            // cellNhom
            // 
            this.cellNhom.AutoSize = true;
            this.cellNhom.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellNhom.ColumnCount = 1;
            this.cellNhom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellNhom.Controls.Add(this.label2, 0, 0);
            this.cellNhom.Controls.Add(this.cboNhom, 0, 1);
            this.cellNhom.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellNhom.Name = "cellNhom";
            this.cellNhom.RowCount = 2;
            this.cellNhom.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellNhom.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellKhauTrang
            // 
            this.cellKhauTrang.AutoSize = true;
            this.cellKhauTrang.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellKhauTrang.ColumnCount = 1;
            this.cellKhauTrang.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellKhauTrang.Controls.Add(this.label6, 0, 0);
            this.cellKhauTrang.Controls.Add(this.cboKhauTrang, 0, 1);
            this.cellKhauTrang.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellKhauTrang.Name = "cellKhauTrang";
            this.cellKhauTrang.RowCount = 2;
            this.cellKhauTrang.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellKhauTrang.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellKinh
            // 
            this.cellKinh.AutoSize = true;
            this.cellKinh.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellKinh.ColumnCount = 1;
            this.cellKinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellKinh.Controls.Add(this.label5, 0, 0);
            this.cellKinh.Controls.Add(this.cboKinh, 0, 1);
            this.cellKinh.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellKinh.Name = "cellKinh";
            this.cellKinh.RowCount = 2;
            this.cellKinh.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellKinh.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellHienThi
            // 
            this.cellHienThi.AutoSize = true;
            this.cellHienThi.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellHienThi.ColumnCount = 1;
            this.cellHienThi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellHienThi.Controls.Add(this.label11, 0, 0);
            this.cellHienThi.Controls.Add(this.cbxHienThi, 0, 1);
            this.cellHienThi.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellHienThi.Name = "cellHienThi";
            this.cellHienThi.RowCount = 2;
            this.cellHienThi.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellHienThi.RowStyles.Add(new System.Windows.Forms.RowStyle());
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
            this.chkXoaTam.Margin = new System.Windows.Forms.Padding(0, 24, 14, 6);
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
            // frmBCKhuonMatAnh
            //
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.DoubleBuffered = true;
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.Controls.Add(this.picLoading2);
            this.Controls.Add(this.picLoading);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelFilter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBCKhuonMatAnh";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Báo cáo ảnh khuôn mặt";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBCKhuonMatAnh_FormClosing);
            this.Load += new System.EventHandler(this.frmEventList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading2)).EndInit();
            this.panelFooter.ResumeLayout(false);
            this.flowLegend.ResumeLayout(false);
            this.flowLegend.PerformLayout();
            this.panelImageHeader.ResumeLayout(false);
            this.panelImageHeader.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            this.flowFilter.ResumeLayout(false);
            this.flowFilter.PerformLayout();
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.PictureBox picLoading;
        private System.ComponentModel.BackgroundWorker timkiemWorker;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblDailySummary;
        private System.Windows.Forms.FlowLayoutPanel flpDoiChieu;
        private System.ComponentModel.BackgroundWorker loadKhuonMatWorker;
        private System.Windows.Forms.PictureBox picLoading2;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtTenNhanVienTimKiem;
        private System.Windows.Forms.Button btnCanBo;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cbxCamera;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbxHienThi;
        private FontAwesome.Sharp.IconButton btnFind;
        private System.Windows.Forms.Button btnHienLuaChon;
        private System.Windows.Forms.Button btnThemAnhHangLoat;
        private System.Windows.Forms.CheckBox chkGomNhom;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbxSapXep;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboNhom;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cboKinh;
        private System.Windows.Forms.ComboBox cboKhauTrang;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn GioColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn KhuonMatKhacColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TongKhuonMatColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateTimeFull;
        private System.Windows.Forms.DataGridViewTextBoxColumn BangEventColumn;
        private System.Windows.Forms.Panel panelFilter;
        private STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker time;
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelImageHeader;
        private System.Windows.Forms.FlowLayoutPanel flowLegend;
        private System.Windows.Forms.Panel panelFooter;
        private STM_KhaiThac_AnNinh.Controls.Reports.ReportPager pager;
        private System.Windows.Forms.TableLayoutPanel cellCamera;
        private System.Windows.Forms.TableLayoutPanel cellTenNhanVienTimKiem;
        private System.Windows.Forms.TableLayoutPanel cellNhom;
        private System.Windows.Forms.TableLayoutPanel cellKhauTrang;
        private System.Windows.Forms.TableLayoutPanel cellKinh;
        private System.Windows.Forms.TableLayoutPanel cellHienThi;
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
