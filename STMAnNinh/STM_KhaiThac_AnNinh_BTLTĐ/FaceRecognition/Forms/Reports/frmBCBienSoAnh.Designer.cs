namespace STM_KhaiThac_AnNinh.Forms.Reports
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.dataGridView = new System.Windows.Forms.DataGridView();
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
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.flpDoiChieu = new System.Windows.Forms.FlowLayoutPanel();
            this.loadAnhBSWorker = new System.ComponentModel.BackgroundWorker();
            this.picLoadingAnh = new System.Windows.Forms.PictureBox();
            this.toolStripPaging = new System.Windows.Forms.ToolStrip();
            this.btnFirst = new System.Windows.Forms.ToolStripButton();
            this.btnBackward = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton5 = new System.Windows.Forms.ToolStripButton();
            this.btnForward = new System.Windows.Forms.ToolStripButton();
            this.btnLast = new System.Windows.Forms.ToolStripButton();
            this.labelFrom = new System.Windows.Forms.Label();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.labelTo = new System.Windows.Forms.Label();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.lblDieuKienTimKiem = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dtpTimeFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTimeTo = new System.Windows.Forms.DateTimePicker();
            this.btnFind = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.cbxSapXep = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.panelBS = new System.Windows.Forms.Panel();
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
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoadingAnh)).BeginInit();
            this.toolStripPaging.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panelBS.SuspendLayout();
            this.SuspendLayout();
            // 
            // saveFileDialog1
            // 
            resources.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
            // 
            // dataGridView
            // 
            resources.ApplyResources(this.dataGridView, "dataGridView");
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IDColumn,
            this.DateColumn,
            this.GioColumn,
            this.TimeColumn,
            this.KhuonMatKhacColumn,
            this.TongKhuonMatColumn,
            this.dateTimeFull,
            this.BangEventColumn});
            this.dataGridView.MultiSelect = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellClick);
            this.dataGridView.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.dataGridView_CellValueNeeded);
            this.dataGridView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView_KeyDown);
            this.dataGridView.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dataGridView_KeyUp);
            // 
            // IDColumn
            // 
            resources.ApplyResources(this.IDColumn, "IDColumn");
            this.IDColumn.Name = "IDColumn";
            this.IDColumn.ReadOnly = true;
            this.IDColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // DateColumn
            // 
            resources.ApplyResources(this.DateColumn, "DateColumn");
            this.DateColumn.Name = "DateColumn";
            this.DateColumn.ReadOnly = true;
            this.DateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // GioColumn
            // 
            resources.ApplyResources(this.GioColumn, "GioColumn");
            this.GioColumn.Name = "GioColumn";
            this.GioColumn.ReadOnly = true;
            // 
            // TimeColumn
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.TimeColumn.DefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.TimeColumn, "TimeColumn");
            this.TimeColumn.Name = "TimeColumn";
            this.TimeColumn.ReadOnly = true;
            this.TimeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // KhuonMatKhacColumn
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.KhuonMatKhacColumn.DefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.KhuonMatKhacColumn, "KhuonMatKhacColumn");
            this.KhuonMatKhacColumn.Name = "KhuonMatKhacColumn";
            this.KhuonMatKhacColumn.ReadOnly = true;
            // 
            // TongKhuonMatColumn
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.TongKhuonMatColumn.DefaultCellStyle = dataGridViewCellStyle3;
            resources.ApplyResources(this.TongKhuonMatColumn, "TongKhuonMatColumn");
            this.TongKhuonMatColumn.Name = "TongKhuonMatColumn";
            this.TongKhuonMatColumn.ReadOnly = true;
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
            // lblTieuDe
            // 
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // picLoading
            // 
            resources.ApplyResources(this.picLoading, "picLoading");
            this.picLoading.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoading.Name = "picLoading";
            this.picLoading.TabStop = false;
            // 
            // flpDoiChieu
            // 
            resources.ApplyResources(this.flpDoiChieu, "flpDoiChieu");
            this.flpDoiChieu.BackColor = System.Drawing.Color.White;
            this.flpDoiChieu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpDoiChieu.Name = "flpDoiChieu";
            // 
            // loadAnhBSWorker
            // 
            this.loadAnhBSWorker.WorkerReportsProgress = true;
            this.loadAnhBSWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.loadAnhBSWorker_DoWork);
            this.loadAnhBSWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.loadAnhBSWorker_RunWorkerCompleted);
            // 
            // picLoadingAnh
            // 
            resources.ApplyResources(this.picLoadingAnh, "picLoadingAnh");
            this.picLoadingAnh.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoadingAnh.Name = "picLoadingAnh";
            this.picLoadingAnh.TabStop = false;
            // 
            // toolStripPaging
            // 
            resources.ApplyResources(this.toolStripPaging, "toolStripPaging");
            this.toolStripPaging.BackColor = System.Drawing.Color.White;
            this.toolStripPaging.CanOverflow = false;
            this.toolStripPaging.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStripPaging.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStripPaging.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnFirst,
            this.btnBackward,
            this.toolStripButton1,
            this.toolStripButton2,
            this.toolStripButton3,
            this.toolStripButton4,
            this.toolStripButton5,
            this.btnForward,
            this.btnLast});
            this.toolStripPaging.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.toolStripPaging.Name = "toolStripPaging";
            this.toolStripPaging.ShowItemToolTips = false;
            // 
            // btnFirst
            // 
            resources.ApplyResources(this.btnFirst, "btnFirst");
            this.btnFirst.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // btnBackward
            // 
            resources.ApplyResources(this.btnBackward, "btnBackward");
            this.btnBackward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnBackward.Name = "btnBackward";
            this.btnBackward.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton1
            // 
            resources.ApplyResources(this.toolStripButton1, "toolStripButton1");
            this.toolStripButton1.BackColor = System.Drawing.Color.White;
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton2
            // 
            resources.ApplyResources(this.toolStripButton2, "toolStripButton2");
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton3
            // 
            resources.ApplyResources(this.toolStripButton3, "toolStripButton3");
            this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton4
            // 
            resources.ApplyResources(this.toolStripButton4, "toolStripButton4");
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton5
            // 
            resources.ApplyResources(this.toolStripButton5, "toolStripButton5");
            this.toolStripButton5.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton5.Name = "toolStripButton5";
            this.toolStripButton5.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // btnForward
            // 
            resources.ApplyResources(this.btnForward, "btnForward");
            this.btnForward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnForward.Name = "btnForward";
            this.btnForward.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // btnLast
            // 
            resources.ApplyResources(this.btnLast, "btnLast");
            this.btnLast.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnLast.Name = "btnLast";
            this.btnLast.Tag = "";
            this.btnLast.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // labelFrom
            // 
            resources.ApplyResources(this.labelFrom, "labelFrom");
            this.labelFrom.Name = "labelFrom";
            // 
            // dtpDateTo
            // 
            resources.ApplyResources(this.dtpDateTo, "dtpDateTo");
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Name = "dtpDateTo";
            // 
            // labelTo
            // 
            resources.ApplyResources(this.labelTo, "labelTo");
            this.labelTo.Name = "labelTo";
            // 
            // dtpDateFrom
            // 
            resources.ApplyResources(this.dtpDateFrom, "dtpDateFrom");
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Name = "dtpDateFrom";
            // 
            // lblDieuKienTimKiem
            // 
            resources.ApplyResources(this.lblDieuKienTimKiem, "lblDieuKienTimKiem");
            this.lblDieuKienTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.lblDieuKienTimKiem.ForeColor = System.Drawing.Color.White;
            this.lblDieuKienTimKiem.Name = "lblDieuKienTimKiem";
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.Color.Transparent;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.dtpTimeFrom);
            this.panel2.Controls.Add(this.dtpTimeTo);
            this.panel2.Controls.Add(this.btnFind);
            this.panel2.Controls.Add(this.lblDieuKienTimKiem);
            this.panel2.Controls.Add(this.dtpDateFrom);
            this.panel2.Controls.Add(this.labelTo);
            this.panel2.Controls.Add(this.dtpDateTo);
            this.panel2.Controls.Add(this.labelFrom);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.cbxCamera);
            this.panel2.Controls.Add(this.cbxSapXep);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.panelBS);
            this.panel2.Name = "panel2";
            // 
            // dtpTimeFrom
            // 
            resources.ApplyResources(this.dtpTimeFrom, "dtpTimeFrom");
            this.dtpTimeFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeFrom.Name = "dtpTimeFrom";
            this.dtpTimeFrom.ShowUpDown = true;
            this.dtpTimeFrom.Value = new System.DateTime(2010, 8, 2, 0, 0, 0, 0);
            // 
            // dtpTimeTo
            // 
            resources.ApplyResources(this.dtpTimeTo, "dtpTimeTo");
            this.dtpTimeTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeTo.Name = "dtpTimeTo";
            this.dtpTimeTo.ShowUpDown = true;
            this.dtpTimeTo.Value = new System.DateTime(2010, 8, 2, 23, 59, 59, 0);
            // 
            // btnFind
            // 
            resources.ApplyResources(this.btnFind, "btnFind");
            this.btnFind.Name = "btnFind";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnRunReport_Click);
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // cbxCamera
            // 
            resources.ApplyResources(this.cbxCamera, "cbxCamera");
            this.cbxCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCamera.FormattingEnabled = true;
            this.cbxCamera.Items.AddRange(new object[] {
            resources.GetString("cbxCamera.Items")});
            this.cbxCamera.Name = "cbxCamera";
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
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // panelBS
            // 
            resources.ApplyResources(this.panelBS, "panelBS");
            this.panelBS.Controls.Add(this.cbxMauXe);
            this.panelBS.Controls.Add(this.label2);
            this.panelBS.Controls.Add(this.cbxMauBien);
            this.panelBS.Controls.Add(this.cbxLoaiXe);
            this.panelBS.Controls.Add(this.label8);
            this.panelBS.Controls.Add(this.txtBienSo);
            this.panelBS.Controls.Add(this.label10);
            this.panelBS.Controls.Add(this.cbxHienThi_BS);
            this.panelBS.Controls.Add(this.label13);
            this.panelBS.Controls.Add(this.label14);
            this.panelBS.Name = "panelBS";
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
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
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
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label8.Name = "label8";
            // 
            // txtBienSo
            // 
            resources.ApplyResources(this.txtBienSo, "txtBienSo");
            this.txtBienSo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtBienSo.Name = "txtBienSo";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            // 
            // cbxHienThi_BS
            // 
            resources.ApplyResources(this.cbxHienThi_BS, "cbxHienThi_BS");
            this.cbxHienThi_BS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxHienThi_BS.FormattingEnabled = true;
            this.cbxHienThi_BS.Items.AddRange(new object[] {
            resources.GetString("cbxHienThi_BS.Items"),
            resources.GetString("cbxHienThi_BS.Items1"),
            resources.GetString("cbxHienThi_BS.Items2"),
            resources.GetString("cbxHienThi_BS.Items3"),
            resources.GetString("cbxHienThi_BS.Items4"),
            resources.GetString("cbxHienThi_BS.Items5")});
            this.cbxHienThi_BS.Name = "cbxHienThi_BS";
            // 
            // label13
            // 
            resources.ApplyResources(this.label13, "label13");
            this.label13.Name = "label13";
            // 
            // label14
            // 
            resources.ApplyResources(this.label14, "label14");
            this.label14.Name = "label14";
            // 
            // frmBCBienSoAnh
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.picLoadingAnh);
            this.Controls.Add(this.toolStripPaging);
            this.Controls.Add(this.flpDoiChieu);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.picLoading);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dataGridView);
            this.DoubleBuffered = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBCBienSoAnh";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBCBienSoAnh_FormClosing);
            this.Load += new System.EventHandler(this.frmEventList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoadingAnh)).EndInit();
            this.toolStripPaging.ResumeLayout(false);
            this.toolStripPaging.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panelBS.ResumeLayout(false);
            this.panelBS.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.PictureBox picLoading;
        private System.ComponentModel.BackgroundWorker timkiemWorker;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.FlowLayoutPanel flpDoiChieu;
        private System.ComponentModel.BackgroundWorker loadAnhBSWorker;
        private System.Windows.Forms.PictureBox picLoadingAnh;
        private System.Windows.Forms.ToolStrip toolStripPaging;
        private System.Windows.Forms.ToolStripButton btnFirst;
        private System.Windows.Forms.ToolStripButton btnBackward;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripButton toolStripButton2;
        private System.Windows.Forms.ToolStripButton toolStripButton3;
        private System.Windows.Forms.ToolStripButton toolStripButton4;
        private System.Windows.Forms.ToolStripButton toolStripButton5;
        private System.Windows.Forms.ToolStripButton btnForward;
        private System.Windows.Forms.ToolStripButton btnLast;
        private System.Windows.Forms.Label labelFrom;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.Label labelTo;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.Label lblDieuKienTimKiem;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ComboBox cbxCamera;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.DateTimePicker dtpTimeFrom;
        private System.Windows.Forms.DateTimePicker dtpTimeTo;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbxSapXep;
        private System.Windows.Forms.Panel panelBS;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn IDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn GioColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn KhuonMatKhacColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TongKhuonMatColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateTimeFull;
        private System.Windows.Forms.DataGridViewTextBoxColumn BangEventColumn;
    }

}