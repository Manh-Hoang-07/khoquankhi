namespace STM_KhaiThac_AnNinh.Forms.Reports
{
    partial class frmBCKhuonMatDoiChieu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBCKhuonMatDoiChieu));
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.flpDoiChieu = new System.Windows.Forms.FlowLayoutPanel();
            this.flpDangKy = new System.Windows.Forms.FlowLayoutPanel();
            this.picLoading2 = new System.Windows.Forms.PictureBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.lblKhuonMatDaDoiChieu = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panelGioiHan = new System.Windows.Forms.Panel();
            this.lblScoreSS = new System.Windows.Forms.Label();
            this.btnDiemMacDinh = new System.Windows.Forms.Button();
            this.lblNguongChinhXac = new System.Windows.Forms.Label();
            this.trackBarScoreDoiChieu = new System.Windows.Forms.TrackBar();
            this.label6 = new System.Windows.Forms.Label();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.IDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ChonColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.DateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IDEventFace = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CameraColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IPMayXuLyColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FileAnhColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.lblDieuKienTimKiem = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnFind = new System.Windows.Forms.Button();
            this.dtpTimeFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTimeTo = new System.Windows.Forms.DateTimePicker();
            this.labelFrom = new System.Windows.Forms.Label();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.labelTo = new System.Windows.Forms.Label();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.btnDSNhanVien = new System.Windows.Forms.Button();
            this.picKM = new System.Windows.Forms.PictureBox();
            this.btnMoFile = new System.Windows.Forms.Button();
            this.picFileAnh = new System.Windows.Forms.PictureBox();
            this.doiChieuWorker = new System.ComponentModel.BackgroundWorker();
            this.btnSapXepTheoDiemSo = new System.Windows.Forms.Button();
            this.btnSapXepTheoThoiGian = new System.Windows.Forms.Button();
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
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.btnHienChonTracking = new System.Windows.Forms.Button();
            this.btnTracking = new System.Windows.Forms.Button();
            this.flpDoiChieu.SuspendLayout();
            this.flpDangKy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading2)).BeginInit();
            this.panelGioiHan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarScoreDoiChieu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picKM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFileAnh)).BeginInit();
            this.toolStripPaging.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            this.SuspendLayout();
            // 
            // saveFileDialog1
            // 
            resources.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
            // 
            // lblTieuDe
            // 
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblTieuDe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // flpDoiChieu
            // 
            resources.ApplyResources(this.flpDoiChieu, "flpDoiChieu");
            this.flpDoiChieu.BackColor = System.Drawing.Color.White;
            this.flpDoiChieu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpDoiChieu.Controls.Add(this.flpDangKy);
            this.flpDoiChieu.Name = "flpDoiChieu";
            // 
            // flpDangKy
            // 
            resources.ApplyResources(this.flpDangKy, "flpDangKy");
            this.flpDangKy.BackColor = System.Drawing.Color.Transparent;
            this.flpDangKy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpDangKy.Controls.Add(this.picLoading2);
            this.flpDangKy.Name = "flpDangKy";
            // 
            // picLoading2
            // 
            resources.ApplyResources(this.picLoading2, "picLoading2");
            this.picLoading2.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoading2.Name = "picLoading2";
            this.picLoading2.TabStop = false;
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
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
            // lblKhuonMatDaDoiChieu
            // 
            resources.ApplyResources(this.lblKhuonMatDaDoiChieu, "lblKhuonMatDaDoiChieu");
            this.lblKhuonMatDaDoiChieu.Name = "lblKhuonMatDaDoiChieu";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // panelGioiHan
            // 
            resources.ApplyResources(this.panelGioiHan, "panelGioiHan");
            this.panelGioiHan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelGioiHan.Controls.Add(this.lblScoreSS);
            this.panelGioiHan.Controls.Add(this.btnDiemMacDinh);
            this.panelGioiHan.Controls.Add(this.lblNguongChinhXac);
            this.panelGioiHan.Controls.Add(this.trackBarScoreDoiChieu);
            this.panelGioiHan.Controls.Add(this.label6);
            this.panelGioiHan.Name = "panelGioiHan";
            // 
            // lblScoreSS
            // 
            resources.ApplyResources(this.lblScoreSS, "lblScoreSS");
            this.lblScoreSS.ForeColor = System.Drawing.Color.Gray;
            this.lblScoreSS.Name = "lblScoreSS";
            this.lblScoreSS.Click += new System.EventHandler(this.lblScoreSS_Click);
            // 
            // btnDiemMacDinh
            // 
            resources.ApplyResources(this.btnDiemMacDinh, "btnDiemMacDinh");
            this.btnDiemMacDinh.Name = "btnDiemMacDinh";
            this.btnDiemMacDinh.UseVisualStyleBackColor = true;
            this.btnDiemMacDinh.Click += new System.EventHandler(this.btnDiemMacDinh_Click);
            // 
            // lblNguongChinhXac
            // 
            resources.ApplyResources(this.lblNguongChinhXac, "lblNguongChinhXac");
            this.lblNguongChinhXac.ForeColor = System.Drawing.Color.Red;
            this.lblNguongChinhXac.Name = "lblNguongChinhXac";
            // 
            // trackBarScoreDoiChieu
            // 
            resources.ApplyResources(this.trackBarScoreDoiChieu, "trackBarScoreDoiChieu");
            this.trackBarScoreDoiChieu.Maximum = 100;
            this.trackBarScoreDoiChieu.Minimum = 50;
            this.trackBarScoreDoiChieu.Name = "trackBarScoreDoiChieu";
            this.trackBarScoreDoiChieu.Value = 55;
            this.trackBarScoreDoiChieu.Scroll += new System.EventHandler(this.trackBarScoreDoiChieu_Scroll);
            this.trackBarScoreDoiChieu.MouseUp += new System.Windows.Forms.MouseEventHandler(this.trackBarScoreDoiChieu_MouseUp);
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // openFileDialog
            // 
            resources.ApplyResources(this.openFileDialog, "openFileDialog");
            this.openFileDialog.Multiselect = true;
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
            this.ChonColumn,
            this.DateColumn,
            this.TimeColumn,
            this.Column1,
            this.IDEventFace,
            this.CameraColumn,
            this.IPMayXuLyColumn,
            this.FileAnhColumn});
            this.dataGridView.MultiSelect = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellClick);
            this.dataGridView.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_CellMouseUp);
            // 
            // IDColumn
            // 
            resources.ApplyResources(this.IDColumn, "IDColumn");
            this.IDColumn.Name = "IDColumn";
            this.IDColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ChonColumn
            // 
            resources.ApplyResources(this.ChonColumn, "ChonColumn");
            this.ChonColumn.Name = "ChonColumn";
            this.ChonColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ChonColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // DateColumn
            // 
            resources.ApplyResources(this.DateColumn, "DateColumn");
            this.DateColumn.Name = "DateColumn";
            this.DateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // TimeColumn
            // 
            resources.ApplyResources(this.TimeColumn, "TimeColumn");
            this.TimeColumn.Name = "TimeColumn";
            this.TimeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Column1
            // 
            resources.ApplyResources(this.Column1, "Column1");
            this.Column1.Name = "Column1";
            // 
            // IDEventFace
            // 
            resources.ApplyResources(this.IDEventFace, "IDEventFace");
            this.IDEventFace.Name = "IDEventFace";
            // 
            // CameraColumn
            // 
            this.CameraColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            resources.ApplyResources(this.CameraColumn, "CameraColumn");
            this.CameraColumn.Name = "CameraColumn";
            // 
            // IPMayXuLyColumn
            // 
            resources.ApplyResources(this.IPMayXuLyColumn, "IPMayXuLyColumn");
            this.IPMayXuLyColumn.Name = "IPMayXuLyColumn";
            // 
            // FileAnhColumn
            // 
            resources.ApplyResources(this.FileAnhColumn, "FileAnhColumn");
            this.FileAnhColumn.Name = "FileAnhColumn";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Name = "label2";
            // 
            // lblDieuKienTimKiem
            // 
            resources.ApplyResources(this.lblDieuKienTimKiem, "lblDieuKienTimKiem");
            this.lblDieuKienTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.lblDieuKienTimKiem.ForeColor = System.Drawing.Color.White;
            this.lblDieuKienTimKiem.Name = "lblDieuKienTimKiem";
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnFind);
            this.panel1.Controls.Add(this.dtpTimeFrom);
            this.panel1.Controls.Add(this.dtpTimeTo);
            this.panel1.Controls.Add(this.labelFrom);
            this.panel1.Controls.Add(this.dtpDateTo);
            this.panel1.Controls.Add(this.labelTo);
            this.panel1.Controls.Add(this.dtpDateFrom);
            this.panel1.Controls.Add(this.btnDSNhanVien);
            this.panel1.Controls.Add(this.picKM);
            this.panel1.Controls.Add(this.lblKhuonMatDaDoiChieu);
            this.panel1.Controls.Add(this.btnMoFile);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.picFileAnh);
            this.panel1.Controls.Add(this.lblDieuKienTimKiem);
            this.panel1.Controls.Add(this.panelGioiHan);
            this.panel1.Controls.Add(this.cbxCamera);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Name = "panel1";
            // 
            // btnFind
            // 
            resources.ApplyResources(this.btnFind, "btnFind");
            this.btnFind.Name = "btnFind";
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnFind.FlatAppearance.BorderSize = 0;
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.UseVisualStyleBackColor = false;
            this.btnFind.Click += new System.EventHandler(this.btnTimKiem_Click);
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
            // btnDSNhanVien
            // 
            resources.ApplyResources(this.btnDSNhanVien, "btnDSNhanVien");
            this.btnDSNhanVien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.btnDSNhanVien.ForeColor = System.Drawing.Color.White;
            this.btnDSNhanVien.Name = "btnDSNhanVien";
            this.btnDSNhanVien.UseVisualStyleBackColor = false;
            this.btnDSNhanVien.Click += new System.EventHandler(this.btnDSNhanVien_Click);
            // 
            // picKM
            // 
            resources.ApplyResources(this.picKM, "picKM");
            this.picKM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picKM.Name = "picKM";
            this.picKM.TabStop = false;
            // 
            // btnMoFile
            // 
            resources.ApplyResources(this.btnMoFile, "btnMoFile");
            this.btnMoFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.btnMoFile.ForeColor = System.Drawing.Color.White;
            this.btnMoFile.Name = "btnMoFile";
            this.btnMoFile.UseVisualStyleBackColor = false;
            this.btnMoFile.Click += new System.EventHandler(this.btnMoFile_Click);
            // 
            // picFileAnh
            // 
            resources.ApplyResources(this.picFileAnh, "picFileAnh");
            this.picFileAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picFileAnh.Name = "picFileAnh";
            this.picFileAnh.TabStop = false;
            this.picFileAnh.DoubleClick += new System.EventHandler(this.picFileAnh_DoubleClick);
            // 
            // doiChieuWorker
            // 
            this.doiChieuWorker.WorkerReportsProgress = true;
            this.doiChieuWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.doiChieuKhuonMatWorker_DoWork);
            this.doiChieuWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.doiChieuKhuonMatWorker_RunWorkerCompleted);
            // 
            // btnSapXepTheoDiemSo
            // 
            resources.ApplyResources(this.btnSapXepTheoDiemSo, "btnSapXepTheoDiemSo");
            this.btnSapXepTheoDiemSo.Name = "btnSapXepTheoDiemSo";
            this.btnSapXepTheoDiemSo.UseVisualStyleBackColor = true;
            this.btnSapXepTheoDiemSo.Click += new System.EventHandler(this.btnSapXepTheoDiemSo_Click);
            // 
            // btnSapXepTheoThoiGian
            // 
            resources.ApplyResources(this.btnSapXepTheoThoiGian, "btnSapXepTheoThoiGian");
            this.btnSapXepTheoThoiGian.Name = "btnSapXepTheoThoiGian";
            this.btnSapXepTheoThoiGian.UseVisualStyleBackColor = true;
            this.btnSapXepTheoThoiGian.Click += new System.EventHandler(this.btnSapXepTheoThoiGian_Click);
            // 
            // toolStripPaging
            // 
            resources.ApplyResources(this.toolStripPaging, "toolStripPaging");
            this.toolStripPaging.BackColor = System.Drawing.Color.White;
            this.toolStripPaging.CanOverflow = false;
            this.toolStripPaging.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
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
            // picLoading
            // 
            resources.ApplyResources(this.picLoading, "picLoading");
            this.picLoading.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoading.Name = "picLoading";
            this.picLoading.TabStop = false;
            // 
            // progressBar
            // 
            resources.ApplyResources(this.progressBar, "progressBar");
            this.progressBar.Name = "progressBar";
            // 
            // btnHienChonTracking
            // 
            resources.ApplyResources(this.btnHienChonTracking, "btnHienChonTracking");
            this.btnHienChonTracking.Name = "btnHienChonTracking";
            this.btnHienChonTracking.UseVisualStyleBackColor = true;
            this.btnHienChonTracking.Click += new System.EventHandler(this.btnHienChonTracking_Click);
            // 
            // btnTracking
            // 
            resources.ApplyResources(this.btnTracking, "btnTracking");
            this.btnTracking.Name = "btnTracking";
            this.btnTracking.UseVisualStyleBackColor = true;
            this.btnTracking.Click += new System.EventHandler(this.btnTracking_Click);
            // 
            // frmBCKhuonMatDoiChieu
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.toolStripPaging);
            this.Controls.Add(this.btnHienChonTracking);
            this.Controls.Add(this.btnTracking);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.picLoading);
            this.Controls.Add(this.btnSapXepTheoThoiGian);
            this.Controls.Add(this.btnSapXepTheoDiemSo);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridView);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.flpDoiChieu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBCKhuonMatDoiChieu";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.frmBaoCaoKMDoiChieu_Load);
            this.flpDoiChieu.ResumeLayout(false);
            this.flpDangKy.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLoading2)).EndInit();
            this.panelGioiHan.ResumeLayout(false);
            this.panelGioiHan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarScoreDoiChieu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picKM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFileAnh)).EndInit();
            this.toolStripPaging.ResumeLayout(false);
            this.toolStripPaging.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.FlowLayoutPanel flpDoiChieu;
        private System.Windows.Forms.PictureBox picLoading2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbxCamera;
        private System.Windows.Forms.FlowLayoutPanel flpDangKy;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.Panel panelGioiHan;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblDieuKienTimKiem;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox picFileAnh;
        private System.Windows.Forms.Button btnMoFile;
        private System.ComponentModel.BackgroundWorker doiChieuWorker;
        private System.Windows.Forms.Button btnSapXepTheoDiemSo;
        private System.Windows.Forms.Button btnSapXepTheoThoiGian;
        private System.Windows.Forms.Label lblKhuonMatDaDoiChieu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox picKM;
        private System.Windows.Forms.Button btnDSNhanVien;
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
        private System.Windows.Forms.TrackBar trackBarScoreDoiChieu;
        private System.Windows.Forms.Label lblNguongChinhXac;
        private System.Windows.Forms.PictureBox picLoading;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.DateTimePicker dtpTimeFrom;
        private System.Windows.Forms.DateTimePicker dtpTimeTo;
        private System.Windows.Forms.Label labelFrom;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.Label labelTo;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.Button btnDiemMacDinh;
        private System.Windows.Forms.Button btnHienChonTracking;
        private System.Windows.Forms.Button btnTracking;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Label lblScoreSS;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ChonColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDEventFace;
        private System.Windows.Forms.DataGridViewTextBoxColumn CameraColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn IPMayXuLyColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn FileAnhColumn;
    }
}