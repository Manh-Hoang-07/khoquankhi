namespace FaceRecognition_BaoCao
{
    partial class frmBaoCaoDoiChieu_bak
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaoCaoDoiChieu));
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.label8 = new System.Windows.Forms.Label();
            this.flpDoiChieu = new System.Windows.Forms.FlowLayoutPanel();
            this.labelFrom = new System.Windows.Forms.Label();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.labelTo = new System.Windows.Forms.Label();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.lblKhuonMatDaDoiChieu = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.panelGioiHan = new System.Windows.Forms.Panel();
            this.numGioiHanDiemScore = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.flpDangKy = new System.Windows.Forms.FlowLayoutPanel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.IDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ChonColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.DateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IDEventFace = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CameraColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IPCamColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnDSNhanVien = new System.Windows.Forms.Button();
            this.picKM = new System.Windows.Forms.PictureBox();
            this.btnMoFile = new System.Windows.Forms.Button();
            this.picFileAnh = new System.Windows.Forms.PictureBox();
            this.picLoading2 = new System.Windows.Forms.PictureBox();
            this.doiChieuWorker = new System.ComponentModel.BackgroundWorker();
            this.btnSapXepTheoDiemSo = new System.Windows.Forms.Button();
            this.btnSapXepTheoThoiGian = new System.Windows.Forms.Button();
            this.PagingPanel = new System.Windows.Forms.Panel();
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
            this.panelGioiHan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGioiHanDiemScore)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picKM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFileAnh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading2)).BeginInit();
            this.PagingPanel.SuspendLayout();
            this.toolStripPaging.SuspendLayout();
            this.SuspendLayout();
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "JPEG files (*.jpg)|*.jpg|All files (*.*)|*.*";
            this.saveFileDialog1.Title = "Địa chỉ lưu";
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(639, 7);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(1278, 31);
            this.label8.TabIndex = 7;
            this.label8.Text = "KHUÔN MẶT TRÙNG KHỚP";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flpDoiChieu
            // 
            this.flpDoiChieu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpDoiChieu.AutoScroll = true;
            this.flpDoiChieu.BackColor = System.Drawing.Color.Snow;
            this.flpDoiChieu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpDoiChieu.Location = new System.Drawing.Point(639, 41);
            this.flpDoiChieu.Margin = new System.Windows.Forms.Padding(4);
            this.flpDoiChieu.Name = "flpDoiChieu";
            this.flpDoiChieu.Size = new System.Drawing.Size(1278, 900);
            this.flpDoiChieu.TabIndex = 6;
            // 
            // labelFrom
            // 
            this.labelFrom.AutoSize = true;
            this.labelFrom.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelFrom.Location = new System.Drawing.Point(453, 67);
            this.labelFrom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelFrom.Name = "labelFrom";
            this.labelFrom.Size = new System.Drawing.Size(28, 18);
            this.labelFrom.TabIndex = 22;
            this.labelFrom.Text = "Từ";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "dd/MM/yyyy";
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(483, 91);
            this.dtpDateTo.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(138, 26);
            this.dtpDateTo.TabIndex = 25;
            // 
            // labelTo
            // 
            this.labelTo.AutoSize = true;
            this.labelTo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelTo.Location = new System.Drawing.Point(447, 94);
            this.labelTo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTo.Name = "labelTo";
            this.labelTo.Size = new System.Drawing.Size(34, 18);
            this.labelTo.TabIndex = 24;
            this.labelTo.Text = "đến";
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "dd/MM/yyyy";
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(483, 63);
            this.dtpDateFrom.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(138, 26);
            this.dtpDateFrom.TabIndex = 23;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(417, 122);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(65, 20);
            this.label7.TabIndex = 111;
            this.label7.Text = "Camera";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // cbxCamera
            // 
            this.cbxCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCamera.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxCamera.FormattingEnabled = true;
            this.cbxCamera.Items.AddRange(new object[] {
            "Tất cả"});
            this.cbxCamera.Location = new System.Drawing.Point(483, 121);
            this.cbxCamera.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cbxCamera.Name = "cbxCamera";
            this.cbxCamera.Size = new System.Drawing.Size(138, 24);
            this.cbxCamera.TabIndex = 112;
            // 
            // lblKhuonMatDaDoiChieu
            // 
            this.lblKhuonMatDaDoiChieu.AutoSize = true;
            this.lblKhuonMatDaDoiChieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKhuonMatDaDoiChieu.Location = new System.Drawing.Point(124, 237);
            this.lblKhuonMatDaDoiChieu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKhuonMatDaDoiChieu.Name = "lblKhuonMatDaDoiChieu";
            this.lblKhuonMatDaDoiChieu.Size = new System.Drawing.Size(18, 20);
            this.lblKhuonMatDaDoiChieu.TabIndex = 4;
            this.lblKhuonMatDaDoiChieu.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(-1, 237);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "Số KM đối chiếu:";
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTimKiem.Location = new System.Drawing.Point(421, 147);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(200, 47);
            this.btnTimKiem.TabIndex = 135;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // panelGioiHan
            // 
            this.panelGioiHan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelGioiHan.Controls.Add(this.numGioiHanDiemScore);
            this.panelGioiHan.Controls.Add(this.label6);
            this.panelGioiHan.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelGioiHan.Location = new System.Drawing.Point(283, 200);
            this.panelGioiHan.Name = "panelGioiHan";
            this.panelGioiHan.Size = new System.Drawing.Size(337, 58);
            this.panelGioiHan.TabIndex = 133;
            // 
            // numGioiHanDiemScore
            // 
            this.numGioiHanDiemScore.Font = new System.Drawing.Font("Arial", 12F);
            this.numGioiHanDiemScore.ForeColor = System.Drawing.Color.Black;
            this.numGioiHanDiemScore.Location = new System.Drawing.Point(199, 30);
            this.numGioiHanDiemScore.Maximum = new decimal(new int[] {
            -159383552,
            46653770,
            5421,
            0});
            this.numGioiHanDiemScore.Name = "numGioiHanDiemScore";
            this.numGioiHanDiemScore.Size = new System.Drawing.Size(114, 26);
            this.numGioiHanDiemScore.TabIndex = 3;
            this.numGioiHanDiemScore.Value = new decimal(new int[] {
            610,
            0,
            0,
            0});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 33);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(174, 18);
            this.label6.TabIndex = 1;
            this.label6.Text = "Giới hạn điểm đối chiếu";
            // 
            // flpDangKy
            // 
            this.flpDangKy.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpDangKy.AutoScroll = true;
            this.flpDangKy.BackColor = System.Drawing.Color.Snow;
            this.flpDangKy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpDangKy.Location = new System.Drawing.Point(639, 41);
            this.flpDangKy.Margin = new System.Windows.Forms.Padding(4);
            this.flpDangKy.Name = "flpDangKy";
            this.flpDangKy.Size = new System.Drawing.Size(823, 228);
            this.flpDangKy.TabIndex = 134;
            this.flpDangKy.Visible = false;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "Images (*.PNG;*.BMP;*.JPG;*.GIF)|*.PNG;*.BMP;*.JPG;*.GIF|All files (*.*)|*.*";
            this.openFileDialog.Multiselect = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IDColumn,
            this.ChonColumn,
            this.DateColumn,
            this.TimeColumn,
            this.IDEventFace,
            this.CameraColumn,
            this.IPCamColumn});
            this.dataGridView1.Location = new System.Drawing.Point(13, 314);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(622, 594);
            this.dataGridView1.TabIndex = 3;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseUp);
            // 
            // IDColumn
            // 
            this.IDColumn.HeaderText = "Stt";
            this.IDColumn.Name = "IDColumn";
            this.IDColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IDColumn.Width = 60;
            // 
            // ChonColumn
            // 
            this.ChonColumn.HeaderText = "Chọn";
            this.ChonColumn.Name = "ChonColumn";
            this.ChonColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ChonColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.ChonColumn.Visible = false;
            this.ChonColumn.Width = 60;
            // 
            // DateColumn
            // 
            this.DateColumn.HeaderText = "Ngày giờ";
            this.DateColumn.Name = "DateColumn";
            this.DateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DateColumn.Width = 165;
            // 
            // TimeColumn
            // 
            this.TimeColumn.HeaderText = "Điểm số";
            this.TimeColumn.Name = "TimeColumn";
            this.TimeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // IDEventFace
            // 
            this.IDEventFace.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.IDEventFace.HeaderText = "IDEventFace";
            this.IDEventFace.Name = "IDEventFace";
            this.IDEventFace.Visible = false;
            // 
            // CameraColumn
            // 
            this.CameraColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CameraColumn.HeaderText = "Camera";
            this.CameraColumn.Name = "CameraColumn";
            // 
            // IPCamColumn
            // 
            this.IPCamColumn.HeaderText = "IP Cam";
            this.IPCamColumn.Name = "IPCamColumn";
            this.IPCamColumn.Visible = false;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(13, 271);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(627, 40);
            this.label2.TabIndex = 139;
            this.label2.Text = "DANH SÁCH SO SÁNH";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(-2, 0);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(628, 31);
            this.label4.TabIndex = 0;
            this.label4.Text = "LỰA CHỌN";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnDSNhanVien);
            this.panel1.Controls.Add(this.picKM);
            this.panel1.Controls.Add(this.lblKhuonMatDaDoiChieu);
            this.panel1.Controls.Add(this.btnMoFile);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.picFileAnh);
            this.panel1.Controls.Add(this.btnTimKiem);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.panelGioiHan);
            this.panel1.Controls.Add(this.labelFrom);
            this.panel1.Controls.Add(this.cbxCamera);
            this.panel1.Controls.Add(this.dtpDateTo);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.labelTo);
            this.panel1.Controls.Add(this.dtpDateFrom);
            this.panel1.Location = new System.Drawing.Point(13, 7);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(627, 263);
            this.panel1.TabIndex = 2;
            // 
            // btnDSNhanVien
            // 
            this.btnDSNhanVien.Font = new System.Drawing.Font("Arial", 10F);
            this.btnDSNhanVien.Location = new System.Drawing.Point(483, 4);
            this.btnDSNhanVien.Name = "btnDSNhanVien";
            this.btnDSNhanVien.Size = new System.Drawing.Size(139, 23);
            this.btnDSNhanVien.TabIndex = 254;
            this.btnDSNhanVien.Text = "DS cán bộ";
            this.btnDSNhanVien.UseVisualStyleBackColor = true;
            this.btnDSNhanVien.Click += new System.EventHandler(this.btnDSNhanVien_Click);
            // 
            // picKM
            // 
            this.picKM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picKM.Location = new System.Drawing.Point(282, 35);
            this.picKM.Name = "picKM";
            this.picKM.Size = new System.Drawing.Size(137, 159);
            this.picKM.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picKM.TabIndex = 251;
            this.picKM.TabStop = false;
            // 
            // btnMoFile
            // 
            this.btnMoFile.Font = new System.Drawing.Font("Arial", 10F);
            this.btnMoFile.Location = new System.Drawing.Point(2, 4);
            this.btnMoFile.Name = "btnMoFile";
            this.btnMoFile.Size = new System.Drawing.Size(86, 23);
            this.btnMoFile.TabIndex = 1;
            this.btnMoFile.Text = "Chọn file";
            this.btnMoFile.UseVisualStyleBackColor = true;
            this.btnMoFile.Click += new System.EventHandler(this.btnMoFile_Click);
            // 
            // picFileAnh
            // 
            this.picFileAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picFileAnh.Location = new System.Drawing.Point(3, 34);
            this.picFileAnh.Name = "picFileAnh";
            this.picFileAnh.Size = new System.Drawing.Size(273, 200);
            this.picFileAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picFileAnh.TabIndex = 145;
            this.picFileAnh.TabStop = false;
            this.picFileAnh.DoubleClick += new System.EventHandler(this.picFileAnh_DoubleClick);
            // 
            // picLoading2
            // 
            this.picLoading2.Image = global::FaceRecognition_BaoCao.Properties.Resources.loading;
            this.picLoading2.Location = new System.Drawing.Point(1165, 269);
            this.picLoading2.Name = "picLoading2";
            this.picLoading2.Size = new System.Drawing.Size(130, 117);
            this.picLoading2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLoading2.TabIndex = 128;
            this.picLoading2.TabStop = false;
            this.picLoading2.Visible = false;
            // 
            // doiChieuWorker
            // 
            this.doiChieuWorker.WorkerReportsProgress = true;
            this.doiChieuWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.doiChieuKhuonMatWorker_DoWork);
            this.doiChieuWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.doiChieuKhuonMatWorker_RunWorkerCompleted);
            // 
            // btnSapXepTheoDiemSo
            // 
            this.btnSapXepTheoDiemSo.Font = new System.Drawing.Font("Arial", 8F);
            this.btnSapXepTheoDiemSo.Location = new System.Drawing.Point(502, 271);
            this.btnSapXepTheoDiemSo.Name = "btnSapXepTheoDiemSo";
            this.btnSapXepTheoDiemSo.Size = new System.Drawing.Size(138, 21);
            this.btnSapXepTheoDiemSo.TabIndex = 4;
            this.btnSapXepTheoDiemSo.Text = "Sắp xếp theo Điểm số";
            this.btnSapXepTheoDiemSo.UseVisualStyleBackColor = true;
            this.btnSapXepTheoDiemSo.Click += new System.EventHandler(this.btnSapXepTheoDiemSo_Click);
            // 
            // btnSapXepTheoThoiGian
            // 
            this.btnSapXepTheoThoiGian.Font = new System.Drawing.Font("Arial", 8F);
            this.btnSapXepTheoThoiGian.Location = new System.Drawing.Point(502, 291);
            this.btnSapXepTheoThoiGian.Name = "btnSapXepTheoThoiGian";
            this.btnSapXepTheoThoiGian.Size = new System.Drawing.Size(138, 21);
            this.btnSapXepTheoThoiGian.TabIndex = 5;
            this.btnSapXepTheoThoiGian.Text = "Sắp xếp theo Thời gian";
            this.btnSapXepTheoThoiGian.UseVisualStyleBackColor = true;
            this.btnSapXepTheoThoiGian.Click += new System.EventHandler(this.btnSapXepTheoThoiGian_Click);
            // 
            // PagingPanel
            // 
            this.PagingPanel.BackColor = System.Drawing.Color.White;
            this.PagingPanel.Controls.Add(this.toolStripPaging);
            this.PagingPanel.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PagingPanel.Location = new System.Drawing.Point(12, 912);
            this.PagingPanel.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.PagingPanel.Name = "PagingPanel";
            this.PagingPanel.Size = new System.Drawing.Size(623, 29);
            this.PagingPanel.TabIndex = 261;
            // 
            // toolStripPaging
            // 
            this.toolStripPaging.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.toolStripPaging.BackColor = System.Drawing.Color.White;
            this.toolStripPaging.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.toolStripPaging.CanOverflow = false;
            this.toolStripPaging.Dock = System.Windows.Forms.DockStyle.None;
            this.toolStripPaging.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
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
            this.toolStripPaging.Location = new System.Drawing.Point(1, -1);
            this.toolStripPaging.Name = "toolStripPaging";
            this.toolStripPaging.ShowItemToolTips = false;
            this.toolStripPaging.Size = new System.Drawing.Size(455, 32);
            this.toolStripPaging.TabIndex = 1;
            this.toolStripPaging.Text = "toolStrip1";
            // 
            // btnFirst
            // 
            this.btnFirst.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnFirst.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(131, 29);
            this.btnFirst.Text = "<< Trang đầu";
            this.btnFirst.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // btnBackward
            // 
            this.btnBackward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnBackward.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnBackward.Name = "btnBackward";
            this.btnBackward.Size = new System.Drawing.Size(28, 29);
            this.btnBackward.Text = "...";
            this.btnBackward.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.BackColor = System.Drawing.Color.White;
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(26, 29);
            this.toolStripButton1.Text = "1";
            this.toolStripButton1.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(26, 29);
            this.toolStripButton2.Text = "2";
            this.toolStripButton2.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Size = new System.Drawing.Size(26, 29);
            this.toolStripButton3.Text = "3";
            this.toolStripButton3.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Size = new System.Drawing.Size(26, 29);
            this.toolStripButton4.Text = "4";
            this.toolStripButton4.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // toolStripButton5
            // 
            this.toolStripButton5.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton5.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton5.Name = "toolStripButton5";
            this.toolStripButton5.Size = new System.Drawing.Size(26, 29);
            this.toolStripButton5.Text = "5";
            this.toolStripButton5.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // btnForward
            // 
            this.btnForward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnForward.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnForward.Name = "btnForward";
            this.btnForward.Size = new System.Drawing.Size(28, 29);
            this.btnForward.Text = "...";
            this.btnForward.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // btnLast
            // 
            this.btnLast.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnLast.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnLast.Name = "btnLast";
            this.btnLast.Size = new System.Drawing.Size(135, 29);
            this.btnLast.Tag = "";
            this.btnLast.Text = "Trang cuối >>";
            this.btnLast.Click += new System.EventHandler(this.ToolStripButtonClick);
            // 
            // frmBaoCaoDoiChieu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1918, 946);
            this.Controls.Add(this.flpDoiChieu);
            this.Controls.Add(this.PagingPanel);
            this.Controls.Add(this.btnSapXepTheoThoiGian);
            this.Controls.Add(this.btnSapXepTheoDiemSo);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.picLoading2);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.flpDangKy);
            this.Font = new System.Drawing.Font("Arial", 12F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBaoCaoDoiChieu";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BÁO CÁO ĐỐI CHIẾU";
            this.Load += new System.EventHandler(this.frmEventList_Load);
            this.panelGioiHan.ResumeLayout(false);
            this.panelGioiHan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGioiHanDiemScore)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picKM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFileAnh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading2)).EndInit();
            this.PagingPanel.ResumeLayout(false);
            this.PagingPanel.PerformLayout();
            this.toolStripPaging.ResumeLayout(false);
            this.toolStripPaging.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.FlowLayoutPanel flpDoiChieu;
        private System.Windows.Forms.PictureBox picLoading2;
        private System.Windows.Forms.Label labelFrom;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.Label labelTo;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbxCamera;
        private System.Windows.Forms.FlowLayoutPanel flpDangKy;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panelGioiHan;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox picFileAnh;
        private System.Windows.Forms.Button btnMoFile;
        private System.ComponentModel.BackgroundWorker doiChieuWorker;
        private System.Windows.Forms.Button btnSapXepTheoDiemSo;
        private System.Windows.Forms.Button btnSapXepTheoThoiGian;
        private System.Windows.Forms.Label lblKhuonMatDaDoiChieu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numGioiHanDiemScore;
        private System.Windows.Forms.PictureBox picKM;
        private System.Windows.Forms.Button btnDSNhanVien;
        private System.Windows.Forms.Panel PagingPanel;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn IDColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ChonColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDEventFace;
        private System.Windows.Forms.DataGridViewTextBoxColumn CameraColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn IPCamColumn;
    }
}