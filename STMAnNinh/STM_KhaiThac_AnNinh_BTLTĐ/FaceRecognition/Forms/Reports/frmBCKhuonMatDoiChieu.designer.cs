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
            System.Windows.Forms.DataGridViewCellStyle rptHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rptAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rptCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle scoreCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.flpDoiChieu = new System.Windows.Forms.FlowLayoutPanel();
            this.flpDangKy = new System.Windows.Forms.FlowLayoutPanel();
            this.picLoading2 = new System.Windows.Forms.PictureBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.lblKhuonMatDaDoiChieu = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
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
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.btnHienChonTracking = new System.Windows.Forms.Button();
            this.btnTracking = new System.Windows.Forms.Button();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.panelHidden = new System.Windows.Forms.Panel();
            this.time = new STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker();
            this.flowFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this.panelQuery = new System.Windows.Forms.Panel();
            this.lblSourceImage = new System.Windows.Forms.Label();
            this.lblFaceImage = new System.Windows.Forms.Label();
            this.lblQueryTitle = new System.Windows.Forms.Label();
            this.lblQueryLabel = new System.Windows.Forms.Label();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.panelRight = new System.Windows.Forms.Panel();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.flowSummary = new System.Windows.Forms.FlowLayoutPanel();
            this.lblMatchCount = new System.Windows.Forms.Label();
            this.pager = new STM_KhaiThac_AnNinh.Controls.Reports.ReportPager();
            this.flpDoiChieu.SuspendLayout();
            this.flpDangKy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarScoreDoiChieu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFileAnh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            this.panelFilter.SuspendLayout();
            this.panelHidden.SuspendLayout();
            this.flowFilter.SuspendLayout();
            this.flowActions.SuspendLayout();
            this.panelQuery.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.flowSummary.SuspendLayout();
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
            scoreCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //
            // saveFileDialog1
            //
            resources.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
            //
            // openFileDialog
            //
            resources.ApplyResources(this.openFileDialog, "openFileDialog");
            this.openFileDialog.Multiselect = true;
            //
            // doiChieuWorker
            //
            this.doiChieuWorker.WorkerReportsProgress = true;
            this.doiChieuWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.doiChieuKhuonMatWorker_DoWork);
            this.doiChieuWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.doiChieuKhuonMatWorker_RunWorkerCompleted);
            //
            // ===================== THANH LỌC =====================
            //
            // panelFilter
            //
            this.panelFilter.BackColor = System.Drawing.Color.White;
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 0);
            this.panelFilter.Size = new System.Drawing.Size(1280, 192);
            this.panelFilter.TabIndex = 0;
            this.panelFilter.Controls.Add(this.panelHidden);
            this.panelFilter.Controls.Add(this.flowActions);
            this.panelFilter.Controls.Add(this.flowFilter);
            this.panelFilter.Controls.Add(this.time);
            this.panelFilter.Name = "panelFilter";
            //
            // time
            //
            this.time.AutoSize = true;
            this.time.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.time.BackColor = System.Drawing.Color.White;
            this.time.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.time.Location = new System.Drawing.Point(16, 10);
            this.time.Size = new System.Drawing.Size(560, 90);
            this.time.TabIndex = 1;
            this.time.Name = "time";
            //
            // flowFilter: ảnh đối chiếu + ngưỡng đối chiếu
            //
            this.flowFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.flowFilter.Location = new System.Drawing.Point(16, 106);
            this.flowFilter.Size = new System.Drawing.Size(1248, 32);
            this.flowFilter.TabIndex = 2;
            this.flowFilter.WrapContents = false;
            this.flowFilter.Controls.Add(this.lblQueryLabel);
            this.flowFilter.Controls.Add(this.btnMoFile);
            this.flowFilter.Controls.Add(this.btnDSNhanVien);
            this.flowFilter.Controls.Add(this.label6);
            this.flowFilter.Controls.Add(this.trackBarScoreDoiChieu);
            this.flowFilter.Controls.Add(this.lblNguongChinhXac);
            this.flowFilter.Controls.Add(this.lblScoreSS);
            this.flowFilter.Controls.Add(this.btnDiemMacDinh);
            this.flowFilter.Name = "flowFilter";
            //
            // lblQueryLabel
            //
            this.lblQueryLabel.AutoSize = true;
            this.lblQueryLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblQueryLabel.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.lblQueryLabel.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.lblQueryLabel.Name = "lblQueryLabel";
            this.lblQueryLabel.Text = "Ảnh đối chiếu";
            //
            // label6
            //
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label6.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label6.Dock = System.Windows.Forms.DockStyle.None;
            this.label6.Click += new System.EventHandler(this.label6_Click);
            //
            // trackBarScoreDoiChieu
            //
            resources.ApplyResources(this.trackBarScoreDoiChieu, "trackBarScoreDoiChieu");
            this.trackBarScoreDoiChieu.AutoSize = false;
            this.trackBarScoreDoiChieu.BackColor = System.Drawing.Color.White;
            this.trackBarScoreDoiChieu.Maximum = 100;
            this.trackBarScoreDoiChieu.Minimum = 50;
            this.trackBarScoreDoiChieu.Name = "trackBarScoreDoiChieu";
            this.trackBarScoreDoiChieu.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBarScoreDoiChieu.Value = 55;
            this.trackBarScoreDoiChieu.Margin = new System.Windows.Forms.Padding(0, 2, 6, 0);
            this.trackBarScoreDoiChieu.Size = new System.Drawing.Size(240, 26);
            this.trackBarScoreDoiChieu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.trackBarScoreDoiChieu.Dock = System.Windows.Forms.DockStyle.None;
            this.trackBarScoreDoiChieu.Scroll += new System.EventHandler(this.trackBarScoreDoiChieu_Scroll);
            this.trackBarScoreDoiChieu.MouseUp += new System.Windows.Forms.MouseEventHandler(this.trackBarScoreDoiChieu_MouseUp);
            //
            // lblNguongChinhXac
            //
            resources.ApplyResources(this.lblNguongChinhXac, "lblNguongChinhXac");
            this.lblNguongChinhXac.Name = "lblNguongChinhXac";
            this.lblNguongChinhXac.AutoSize = true;
            this.lblNguongChinhXac.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNguongChinhXac.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblNguongChinhXac.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.lblNguongChinhXac.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblNguongChinhXac.Dock = System.Windows.Forms.DockStyle.None;
            //
            // lblScoreSS (bấm vào chữ "Ngưỡng đối chiếu" để hiện/ẩn)
            //
            resources.ApplyResources(this.lblScoreSS, "lblScoreSS");
            this.lblScoreSS.Name = "lblScoreSS";
            this.lblScoreSS.AutoSize = true;
            this.lblScoreSS.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblScoreSS.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblScoreSS.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
            this.lblScoreSS.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblScoreSS.Dock = System.Windows.Forms.DockStyle.None;
            this.lblScoreSS.Click += new System.EventHandler(this.lblScoreSS_Click);
            //
            // btnDiemMacDinh
            //
            resources.ApplyResources(this.btnDiemMacDinh, "btnDiemMacDinh");
            this.btnDiemMacDinh.Name = "btnDiemMacDinh";
            this.btnDiemMacDinh.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnDiemMacDinh.Padding = new System.Windows.Forms.Padding(0);
            this.btnDiemMacDinh.Margin = new System.Windows.Forms.Padding(8, 0, 14, 0);
            this.btnDiemMacDinh.Size = new System.Drawing.Size(120, 25);
            this.btnDiemMacDinh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnDiemMacDinh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnDiemMacDinh.Dock = System.Windows.Forms.DockStyle.None;
            this.btnDiemMacDinh.UseVisualStyleBackColor = true;
            this.btnDiemMacDinh.Click += new System.EventHandler(this.btnDiemMacDinh_Click);
            //
            // flowActions
            //
            this.flowActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.flowActions.Location = new System.Drawing.Point(16, 146);
            this.flowActions.Size = new System.Drawing.Size(1248, 36);
            this.flowActions.TabIndex = 8;
            this.flowActions.WrapContents = false;
            this.flowActions.Controls.Add(this.btnFind);
            this.flowActions.Controls.Add(this.btnSapXepTheoDiemSo);
            this.flowActions.Controls.Add(this.btnSapXepTheoThoiGian);
            this.flowActions.Controls.Add(this.btnHienChonTracking);
            this.flowActions.Controls.Add(this.btnTracking);
            this.flowActions.Name = "flowActions";
            //
            // btnFind
            //
            resources.ApplyResources(this.btnFind, "btnFind");
            this.btnFind.Name = "btnFind";
            this.btnFind.Image = null;
            this.btnFind.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnFind.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.btnFind.Padding = new System.Windows.Forms.Padding(0);
            this.btnFind.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnFind.Size = new System.Drawing.Size(140, 25);
            this.btnFind.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnFind.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnFind.Dock = System.Windows.Forms.DockStyle.None;
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnFind.FlatAppearance.BorderSize = 0;
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.UseVisualStyleBackColor = false;
            this.btnFind.Click += new System.EventHandler(this.btnTimKiem_Click);
            //
            // btnSapXepTheoDiemSo
            //
            resources.ApplyResources(this.btnSapXepTheoDiemSo, "btnSapXepTheoDiemSo");
            this.btnSapXepTheoDiemSo.Name = "btnSapXepTheoDiemSo";
            this.btnSapXepTheoDiemSo.Text = "Sắp xếp theo điểm số";
            this.btnSapXepTheoDiemSo.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnSapXepTheoDiemSo.Padding = new System.Windows.Forms.Padding(0);
            this.btnSapXepTheoDiemSo.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSapXepTheoDiemSo.Size = new System.Drawing.Size(170, 25);
            this.btnSapXepTheoDiemSo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnSapXepTheoDiemSo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnSapXepTheoDiemSo.Dock = System.Windows.Forms.DockStyle.None;
            this.btnSapXepTheoDiemSo.UseVisualStyleBackColor = true;
            this.btnSapXepTheoDiemSo.Click += new System.EventHandler(this.btnSapXepTheoDiemSo_Click);
            //
            // btnSapXepTheoThoiGian
            //
            resources.ApplyResources(this.btnSapXepTheoThoiGian, "btnSapXepTheoThoiGian");
            this.btnSapXepTheoThoiGian.Name = "btnSapXepTheoThoiGian";
            this.btnSapXepTheoThoiGian.Text = "Sắp xếp theo thời gian";
            this.btnSapXepTheoThoiGian.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnSapXepTheoThoiGian.Padding = new System.Windows.Forms.Padding(0);
            this.btnSapXepTheoThoiGian.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSapXepTheoThoiGian.Size = new System.Drawing.Size(170, 25);
            this.btnSapXepTheoThoiGian.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnSapXepTheoThoiGian.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnSapXepTheoThoiGian.Dock = System.Windows.Forms.DockStyle.None;
            this.btnSapXepTheoThoiGian.UseVisualStyleBackColor = true;
            this.btnSapXepTheoThoiGian.Click += new System.EventHandler(this.btnSapXepTheoThoiGian_Click);
            //
            // btnHienChonTracking
            //
            resources.ApplyResources(this.btnHienChonTracking, "btnHienChonTracking");
            this.btnHienChonTracking.Name = "btnHienChonTracking";
            this.btnHienChonTracking.Text = "Chọn tracking";
            this.btnHienChonTracking.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnHienChonTracking.Padding = new System.Windows.Forms.Padding(0);
            this.btnHienChonTracking.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnHienChonTracking.Size = new System.Drawing.Size(136, 25);
            this.btnHienChonTracking.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnHienChonTracking.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnHienChonTracking.Dock = System.Windows.Forms.DockStyle.None;
            this.btnHienChonTracking.UseVisualStyleBackColor = true;
            this.btnHienChonTracking.Click += new System.EventHandler(this.btnHienChonTracking_Click);
            //
            // btnTracking
            //
            resources.ApplyResources(this.btnTracking, "btnTracking");
            this.btnTracking.Name = "btnTracking";
            this.btnTracking.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnTracking.Padding = new System.Windows.Forms.Padding(0);
            this.btnTracking.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnTracking.Size = new System.Drawing.Size(100, 25);
            this.btnTracking.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnTracking.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnTracking.Dock = System.Windows.Forms.DockStyle.None;
            this.btnTracking.UseVisualStyleBackColor = true;
            this.btnTracking.Click += new System.EventHandler(this.btnTracking_Click);
            //
            // lblQueryTitle
            //
            this.lblQueryTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblQueryTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblQueryTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblQueryTitle.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblQueryTitle.Location = new System.Drawing.Point(0, 0);
            this.lblQueryTitle.Name = "lblQueryTitle";
            this.lblQueryTitle.Size = new System.Drawing.Size(506, 30);
            this.lblQueryTitle.Text = "Khuôn mặt cần đối chiếu";
            this.lblQueryTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // panelQuery: ảnh đầu vào để đối chiếu (đầu cột trái)
            //
            this.panelQuery.BackColor = System.Drawing.Color.White;
            this.panelQuery.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelQuery.Location = new System.Drawing.Point(0, 30);
            this.panelQuery.Size = new System.Drawing.Size(506, 152);
            this.panelQuery.TabIndex = 9;
            this.panelQuery.Controls.Add(this.picFileAnh);
            this.panelQuery.Controls.Add(this.lblSourceImage);
            this.panelQuery.Controls.Add(this.picKM);
            this.panelQuery.Controls.Add(this.lblFaceImage);
            this.panelQuery.Name = "panelQuery";
            //
            // picFileAnh
            //
            resources.ApplyResources(this.picFileAnh, "picFileAnh");
            this.picFileAnh.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.picFileAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picFileAnh.Name = "picFileAnh";
            this.picFileAnh.Location = new System.Drawing.Point(0, 0);
            this.picFileAnh.Size = new System.Drawing.Size(200, 124);
            this.picFileAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFileAnh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.picFileAnh.Dock = System.Windows.Forms.DockStyle.None;
            this.picFileAnh.TabStop = false;
            this.picFileAnh.DoubleClick += new System.EventHandler(this.picFileAnh_DoubleClick);
            //
            // lblSourceImage
            //
            this.lblSourceImage.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSourceImage.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblSourceImage.Location = new System.Drawing.Point(0, 126);
            this.lblSourceImage.Name = "lblSourceImage";
            this.lblSourceImage.Size = new System.Drawing.Size(200, 20);
            this.lblSourceImage.Text = "Ảnh gốc (nháy đúp để xem)";
            this.lblSourceImage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // picKM
            //
            resources.ApplyResources(this.picKM, "picKM");
            this.picKM.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.picKM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picKM.Name = "picKM";
            this.picKM.Location = new System.Drawing.Point(208, 0);
            this.picKM.Size = new System.Drawing.Size(100, 124);
            this.picKM.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picKM.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.picKM.Dock = System.Windows.Forms.DockStyle.None;
            this.picKM.TabStop = false;
            //
            // lblFaceImage
            //
            this.lblFaceImage.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFaceImage.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblFaceImage.Location = new System.Drawing.Point(208, 126);
            this.lblFaceImage.Name = "lblFaceImage";
            this.lblFaceImage.Size = new System.Drawing.Size(100, 20);
            this.lblFaceImage.Text = "Khuôn mặt";
            this.lblFaceImage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnMoFile
            //
            resources.ApplyResources(this.btnMoFile, "btnMoFile");
            this.btnMoFile.Name = "btnMoFile";
            this.btnMoFile.Text = "Chọn ảnh...";
            this.btnMoFile.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnMoFile.Image = null;
            this.btnMoFile.Padding = new System.Windows.Forms.Padding(0);
            this.btnMoFile.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnMoFile.Size = new System.Drawing.Size(110, 25);
            this.btnMoFile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnMoFile.Dock = System.Windows.Forms.DockStyle.None;
            this.btnMoFile.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnMoFile.UseVisualStyleBackColor = true;
            this.btnMoFile.Click += new System.EventHandler(this.btnMoFile_Click);
            //
            // btnDSNhanVien (resx để ẩn như trước)
            //
            resources.ApplyResources(this.btnDSNhanVien, "btnDSNhanVien");
            this.btnDSNhanVien.Name = "btnDSNhanVien";
            this.btnDSNhanVien.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnDSNhanVien.Image = null;
            this.btnDSNhanVien.Padding = new System.Windows.Forms.Padding(0);
            this.btnDSNhanVien.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnDSNhanVien.Size = new System.Drawing.Size(150, 25);
            this.btnDSNhanVien.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnDSNhanVien.Dock = System.Windows.Forms.DockStyle.None;
            this.btnDSNhanVien.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnDSNhanVien.BackColor = System.Drawing.SystemColors.Control;
            this.btnDSNhanVien.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.btnDSNhanVien.UseVisualStyleBackColor = true;
            this.btnDSNhanVien.Click += new System.EventHandler(this.btnDSNhanVien_Click);
            //
            // panelHidden: các ô ngày giờ cũ (code vẫn đọc từ đây) và lọc camera vốn đã ẩn
            //
            this.panelHidden.Location = new System.Drawing.Point(0, 0);
            this.panelHidden.Size = new System.Drawing.Size(10, 10);
            this.panelHidden.Visible = false;
            this.panelHidden.Controls.Add(this.dtpDateFrom);
            this.panelHidden.Controls.Add(this.dtpDateTo);
            this.panelHidden.Controls.Add(this.dtpTimeFrom);
            this.panelHidden.Controls.Add(this.dtpTimeTo);
            this.panelHidden.Controls.Add(this.labelFrom);
            this.panelHidden.Controls.Add(this.labelTo);
            this.panelHidden.Controls.Add(this.label7);
            this.panelHidden.Controls.Add(this.cbxCamera);
            this.panelHidden.Name = "panelHidden";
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
            // ===================== THÂN =====================
            //
            // panelBody
            //
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 192);
            this.panelBody.Padding = new System.Windows.Forms.Padding(16, 0, 16, 8);
            this.panelBody.Size = new System.Drawing.Size(1280, 524);
            this.panelBody.TabIndex = 17;
            this.panelBody.Controls.Add(this.panelRight);
            this.panelBody.Controls.Add(this.panelLeft);
            this.panelBody.Name = "panelBody";
            //
            // panelLeft: danh sách so sánh
            //
            this.panelLeft.BackColor = System.Drawing.Color.White;
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(16, 0);
            this.panelLeft.Padding = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.panelLeft.Size = new System.Drawing.Size(520, 516);
            this.panelLeft.TabIndex = 18;
            this.panelLeft.Controls.Add(this.dataGridView);
            this.panelLeft.Controls.Add(this.label2);
            this.panelLeft.Controls.Add(this.panelQuery);
            this.panelLeft.Controls.Add(this.lblQueryTitle);
            this.panelLeft.Name = "panelLeft";
            //
            // label2
            //
            resources.ApplyResources(this.label2, "label2");
            this.label2.AutoSize = false;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(506, 30);
            this.label2.Text = "Danh sách so sánh";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dataGridView
            //
            resources.ApplyResources(this.dataGridView, "dataGridView");
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.ColumnHeadersHeight = 36;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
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
            this.dataGridView.GridColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.dataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dataGridView.ColumnHeadersDefaultCellStyle = rptHeaderStyle;
            this.dataGridView.AlternatingRowsDefaultCellStyle = rptAltStyle;
            this.dataGridView.DefaultCellStyle = rptCellStyle;
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.MultiSelect = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.RowTemplate.Height = 32;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.Location = new System.Drawing.Point(0, 30);
            this.dataGridView.Size = new System.Drawing.Size(506, 486);
            this.dataGridView.TabIndex = 18;
            this.dataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellClick);
            this.dataGridView.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_CellMouseUp);
            //
            // IDColumn
            //
            resources.ApplyResources(this.IDColumn, "IDColumn");
            this.IDColumn.Name = "IDColumn";
            this.IDColumn.ReadOnly = true;
            this.IDColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IDColumn.Width = 50;
            //
            // ChonColumn (cột tích chọn tracking, bấm "Chọn tracking" mới hiện)
            //
            resources.ApplyResources(this.ChonColumn, "ChonColumn");
            this.ChonColumn.Name = "ChonColumn";
            this.ChonColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ChonColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.ChonColumn.Width = 60;
            //
            // DateColumn
            //
            resources.ApplyResources(this.DateColumn, "DateColumn");
            this.DateColumn.Name = "DateColumn";
            this.DateColumn.ReadOnly = true;
            this.DateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DateColumn.Width = 150;
            //
            // TimeColumn (điểm số)
            //
            resources.ApplyResources(this.TimeColumn, "TimeColumn");
            this.TimeColumn.DefaultCellStyle = scoreCellStyle;
            this.TimeColumn.Name = "TimeColumn";
            this.TimeColumn.ReadOnly = true;
            this.TimeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TimeColumn.Width = 80;
            //
            // Column1
            //
            resources.ApplyResources(this.Column1, "Column1");
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            //
            // IDEventFace
            //
            resources.ApplyResources(this.IDEventFace, "IDEventFace");
            this.IDEventFace.Name = "IDEventFace";
            this.IDEventFace.ReadOnly = true;
            //
            // CameraColumn
            //
            this.CameraColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            resources.ApplyResources(this.CameraColumn, "CameraColumn");
            this.CameraColumn.Name = "CameraColumn";
            this.CameraColumn.ReadOnly = true;
            //
            // IPMayXuLyColumn
            //
            resources.ApplyResources(this.IPMayXuLyColumn, "IPMayXuLyColumn");
            this.IPMayXuLyColumn.Name = "IPMayXuLyColumn";
            this.IPMayXuLyColumn.ReadOnly = true;
            //
            // FileAnhColumn
            //
            resources.ApplyResources(this.FileAnhColumn, "FileAnhColumn");
            this.FileAnhColumn.Name = "FileAnhColumn";
            this.FileAnhColumn.ReadOnly = true;
            //
            // panelRight: khuôn mặt trùng khớp
            //
            this.panelRight.BackColor = System.Drawing.Color.White;
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(536, 0);
            this.panelRight.Padding = new System.Windows.Forms.Padding(0);
            this.panelRight.Size = new System.Drawing.Size(728, 516);
            this.panelRight.TabIndex = 19;
            this.panelRight.Controls.Add(this.flpDoiChieu);
            this.panelRight.Controls.Add(this.lblTieuDe);
            this.panelRight.Name = "panelRight";
            //
            // lblTieuDe
            //
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(728, 30);
            this.lblTieuDe.Text = "Khuôn mặt trùng khớp";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // flpDoiChieu
            //
            resources.ApplyResources(this.flpDoiChieu, "flpDoiChieu");
            this.flpDoiChieu.AutoScroll = true;
            this.flpDoiChieu.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.flpDoiChieu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.flpDoiChieu.Controls.Add(this.flpDangKy);
            this.flpDoiChieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpDoiChieu.Margin = new System.Windows.Forms.Padding(0);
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
            // ===================== CHÂN =====================
            //
            // panelFooter
            //
            this.panelFooter.BackColor = System.Drawing.Color.White;
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 716);
            this.panelFooter.Size = new System.Drawing.Size(1280, 44);
            this.panelFooter.TabIndex = 27;
            this.panelFooter.Controls.Add(this.flowSummary);
            this.panelFooter.Controls.Add(this.pager);
            this.panelFooter.Name = "panelFooter";
            //
            // flowSummary
            //
            this.flowSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowSummary.Location = new System.Drawing.Point(0, 0);
            this.flowSummary.Name = "flowSummary";
            this.flowSummary.Padding = new System.Windows.Forms.Padding(16, 14, 0, 0);
            this.flowSummary.Size = new System.Drawing.Size(940, 44);
            this.flowSummary.WrapContents = false;
            this.flowSummary.Controls.Add(this.label3);
            this.flowSummary.Controls.Add(this.lblKhuonMatDaDoiChieu);
            this.flowSummary.Controls.Add(this.lblMatchCount);
            //
            // label3
            //
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            this.label3.Text = "Số khuôn mặt đã đối chiếu:";
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.label3.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label3.Dock = System.Windows.Forms.DockStyle.None;
            //
            // lblKhuonMatDaDoiChieu
            //
            resources.ApplyResources(this.lblKhuonMatDaDoiChieu, "lblKhuonMatDaDoiChieu");
            this.lblKhuonMatDaDoiChieu.Name = "lblKhuonMatDaDoiChieu";
            this.lblKhuonMatDaDoiChieu.AutoSize = true;
            this.lblKhuonMatDaDoiChieu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKhuonMatDaDoiChieu.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.lblKhuonMatDaDoiChieu.Margin = new System.Windows.Forms.Padding(0, 0, 24, 0);
            this.lblKhuonMatDaDoiChieu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblKhuonMatDaDoiChieu.Dock = System.Windows.Forms.DockStyle.None;
            //
            // lblMatchCount
            //
            this.lblMatchCount.AutoSize = true;
            this.lblMatchCount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMatchCount.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblMatchCount.Margin = new System.Windows.Forms.Padding(0);
            this.lblMatchCount.Name = "lblMatchCount";
            this.lblMatchCount.Text = "Trùng khớp: 0";
            //
            // pager
            //
            this.pager.BackColor = System.Drawing.Color.White;
            this.pager.Dock = System.Windows.Forms.DockStyle.Right;
            this.pager.Name = "pager";
            this.pager.Size = new System.Drawing.Size(340, 44);
            this.pager.TabIndex = 28;
            this.pager.PageRequested += new System.EventHandler<int>(this.pager_PageRequested);
            //
            // picLoading
            //
            resources.ApplyResources(this.picLoading, "picLoading");
            this.picLoading.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoading.Name = "picLoading";
            this.picLoading.BackColor = System.Drawing.Color.Transparent;
            this.picLoading.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picLoading.Dock = System.Windows.Forms.DockStyle.None;
            this.picLoading.Location = new System.Drawing.Point(580, 300);
            this.picLoading.Size = new System.Drawing.Size(120, 112);
            this.picLoading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLoading.TabStop = false;
            //
            // progressBar
            //
            resources.ApplyResources(this.progressBar, "progressBar");
            this.progressBar.Name = "progressBar";
            this.progressBar.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.progressBar.Dock = System.Windows.Forms.DockStyle.None;
            this.progressBar.Location = new System.Drawing.Point(570, 418);
            this.progressBar.Size = new System.Drawing.Size(140, 14);
            //
            // frmBCKhuonMatDoiChieu
            //
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.DoubleBuffered = true;
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.picLoading);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelFilter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBCKhuonMatDoiChieu";
            this.ShowIcon = false;
            this.Text = "Báo cáo đối chiếu khuôn mặt";
            this.Load += new System.EventHandler(this.frmBaoCaoKMDoiChieu_Load);
            this.flpDoiChieu.ResumeLayout(false);
            this.flpDangKy.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLoading2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarScoreDoiChieu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFileAnh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            this.flowSummary.ResumeLayout(false);
            this.flowSummary.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            this.panelQuery.ResumeLayout(false);
            this.panelHidden.ResumeLayout(false);
            this.panelHidden.PerformLayout();
            this.flowActions.ResumeLayout(false);
            this.flowActions.PerformLayout();
            this.flowFilter.ResumeLayout(false);
            this.flowFilter.PerformLayout();
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.ResumeLayout(false);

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
        private System.Windows.Forms.Label label2;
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
        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.Panel panelHidden;
        private STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker time;
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.FlowLayoutPanel flowActions;
        private System.Windows.Forms.Panel panelQuery;
        private System.Windows.Forms.Label lblSourceImage;
        private System.Windows.Forms.Label lblFaceImage;
        private System.Windows.Forms.Label lblQueryTitle;
        private System.Windows.Forms.Label lblQueryLabel;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.FlowLayoutPanel flowSummary;
        private System.Windows.Forms.Label lblMatchCount;
        private STM_KhaiThac_AnNinh.Controls.Reports.ReportPager pager;
    }
}
