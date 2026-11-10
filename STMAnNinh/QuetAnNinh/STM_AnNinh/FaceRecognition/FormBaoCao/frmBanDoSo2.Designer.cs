namespace STM_AnNinh
{
    partial class frmBanDoSo2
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
            this.map = new GMap.NET.WindowsForms.GMapControl();
            this.panel1 = new System.Windows.Forms.Panel();
            this.chkHienDSCamera = new System.Windows.Forms.CheckBox();
            this.chkHienCanhBao = new System.Windows.Forms.CheckBox();
            this.label8 = new System.Windows.Forms.Label();
            this.chkIsChonNhieuCam = new System.Windows.Forms.CheckBox();
            this.cbxViTriCam = new System.Windows.Forms.ComboBox();
            this.btnHienBanDo = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panelCamera = new System.Windows.Forms.Panel();
            this.cbxQuanHuyen = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnTim = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTenCam = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Stt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PlateNumberColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KinhDoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ViDoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelCanhBao = new System.Windows.Forms.Panel();
            this.cbxLoaiHienThi = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanelCanhBao = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.flpKMCanhBao = new System.Windows.Forms.FlowLayoutPanel();
            this.flpBSCanhBao = new System.Windows.Forms.FlowLayoutPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.flpANCanhBao = new System.Windows.Forms.FlowLayoutPanel();
            this.lblKhuonMatCB = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.HienThiKMWorker = new System.ComponentModel.BackgroundWorker();
            this.HienThiBSWorker = new System.ComponentModel.BackgroundWorker();
            this.HienThiANWorker = new System.ComponentModel.BackgroundWorker();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panelCamera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panelCanhBao.SuspendLayout();
            this.tableLayoutPanelCanhBao.SuspendLayout();
            this.SuspendLayout();
            // 
            // map
            // 
            this.map.Bearing = 0F;
            this.map.CanDragMap = true;
            this.map.Dock = System.Windows.Forms.DockStyle.Fill;
            this.map.EmptyTileColor = System.Drawing.Color.Navy;
            this.map.GrayScaleMode = false;
            this.map.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            this.map.LevelsKeepInMemory = 5;
            this.map.Location = new System.Drawing.Point(0, 0);
            this.map.MarkersEnabled = true;
            this.map.MaxZoom = 2;
            this.map.MinZoom = 2;
            this.map.MouseWheelZoomEnabled = true;
            this.map.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            this.map.Name = "map";
            this.map.NegativeMode = false;
            this.map.PolygonsEnabled = true;
            this.map.RetryLoadTile = 0;
            this.map.RoutesEnabled = true;
            this.map.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            this.map.SelectedAreaFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(225)))));
            this.map.ShowTileGridLines = false;
            this.map.Size = new System.Drawing.Size(1908, 702);
            this.map.TabIndex = 0;
            this.map.Zoom = 0D;
            this.map.OnMarkerDoubleClick += new GMap.NET.WindowsForms.MarkerDoubleClick(this.map_OnMarkerDoubleClick);
            this.map.OnMapDrag += new GMap.NET.MapDrag(this.map_OnMapDrag);
            this.map.MouseDown += new System.Windows.Forms.MouseEventHandler(this.map_MouseDown);
            this.map.MouseUp += new System.Windows.Forms.MouseEventHandler(this.map_MouseUp);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.panel1.Controls.Add(this.chkHienDSCamera);
            this.panel1.Controls.Add(this.chkHienCanhBao);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.chkIsChonNhieuCam);
            this.panel1.Controls.Add(this.cbxViTriCam);
            this.panel1.Controls.Add(this.btnHienBanDo);
            this.panel1.Font = new System.Drawing.Font("Arial", 14F);
            this.panel1.Location = new System.Drawing.Point(-1, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(515, 83);
            this.panel1.TabIndex = 258;
            // 
            // chkHienDSCamera
            // 
            this.chkHienDSCamera.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.chkHienDSCamera.AutoSize = true;
            this.chkHienDSCamera.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.chkHienDSCamera.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkHienDSCamera.ForeColor = System.Drawing.Color.White;
            this.chkHienDSCamera.Location = new System.Drawing.Point(155, 23);
            this.chkHienDSCamera.Name = "chkHienDSCamera";
            this.chkHienDSCamera.Size = new System.Drawing.Size(207, 23);
            this.chkHienDSCamera.TabIndex = 261;
            this.chkHienDSCamera.Text = "Hiện danh sách camera";
            this.chkHienDSCamera.UseVisualStyleBackColor = false;
            this.chkHienDSCamera.CheckedChanged += new System.EventHandler(this.chkHienDSCamera_CheckedChanged);
            // 
            // chkHienCanhBao
            // 
            this.chkHienCanhBao.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.chkHienCanhBao.AutoSize = true;
            this.chkHienCanhBao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.chkHienCanhBao.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkHienCanhBao.ForeColor = System.Drawing.Color.White;
            this.chkHienCanhBao.Location = new System.Drawing.Point(4, 23);
            this.chkHienCanhBao.Name = "chkHienCanhBao";
            this.chkHienCanhBao.Size = new System.Drawing.Size(138, 23);
            this.chkHienCanhBao.TabIndex = 260;
            this.chkHienCanhBao.Text = "Hiện cảnh báo";
            this.chkHienCanhBao.UseVisualStyleBackColor = false;
            this.chkHienCanhBao.CheckedChanged += new System.EventHandler(this.chkHienCanhBao_CheckedChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(4, 49);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(76, 24);
            this.label8.TabIndex = 255;
            this.label8.Text = "Camera";
            // 
            // chkIsChonNhieuCam
            // 
            this.chkIsChonNhieuCam.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.chkIsChonNhieuCam.AutoSize = true;
            this.chkIsChonNhieuCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.chkIsChonNhieuCam.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsChonNhieuCam.ForeColor = System.Drawing.Color.White;
            this.chkIsChonNhieuCam.Location = new System.Drawing.Point(4, 2);
            this.chkIsChonNhieuCam.Name = "chkIsChonNhieuCam";
            this.chkIsChonNhieuCam.Size = new System.Drawing.Size(512, 23);
            this.chkIsChonNhieuCam.TabIndex = 259;
            this.chkIsChonNhieuCam.Text = "Ấn phím Shift và Kích, Giữ chuột trái để chọn nhiều vị trí camera";
            this.chkIsChonNhieuCam.UseVisualStyleBackColor = false;
            this.chkIsChonNhieuCam.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // cbxViTriCam
            // 
            this.cbxViTriCam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxViTriCam.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.cbxViTriCam.ForeColor = System.Drawing.Color.Black;
            this.cbxViTriCam.FormattingEnabled = true;
            this.cbxViTriCam.Items.AddRange(new object[] {
            "Cam AI",
            "An ninh",
            "Giao thông"});
            this.cbxViTriCam.Location = new System.Drawing.Point(88, 46);
            this.cbxViTriCam.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cbxViTriCam.Name = "cbxViTriCam";
            this.cbxViTriCam.Size = new System.Drawing.Size(204, 32);
            this.cbxViTriCam.TabIndex = 256;
            this.cbxViTriCam.SelectedIndexChanged += new System.EventHandler(this.cbxViTriCam_SelectedIndexChanged);
            // 
            // btnHienBanDo
            // 
            this.btnHienBanDo.Location = new System.Drawing.Point(299, 45);
            this.btnHienBanDo.Name = "btnHienBanDo";
            this.btnHienBanDo.Size = new System.Drawing.Size(149, 33);
            this.btnHienBanDo.TabIndex = 254;
            this.btnHienBanDo.Text = "Hiện bản đồ";
            this.btnHienBanDo.UseVisualStyleBackColor = true;
            this.btnHienBanDo.Click += new System.EventHandler(this.btnHienBanDo_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panelCanhBao, 0, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(2, 2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 75F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1914, 945);
            this.tableLayoutPanel1.TabIndex = 261;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.panelCamera);
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Controls.Add(this.map);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1908, 702);
            this.panel2.TabIndex = 0;
            // 
            // panelCamera
            // 
            this.panelCamera.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelCamera.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCamera.Controls.Add(this.cbxQuanHuyen);
            this.panelCamera.Controls.Add(this.label7);
            this.panelCamera.Controls.Add(this.btnTim);
            this.panelCamera.Controls.Add(this.label3);
            this.panelCamera.Controls.Add(this.txtTenCam);
            this.panelCamera.Controls.Add(this.dataGridView1);
            this.panelCamera.Font = new System.Drawing.Font("Arial", 10F);
            this.panelCamera.Location = new System.Drawing.Point(0, 81);
            this.panelCamera.Name = "panelCamera";
            this.panelCamera.Size = new System.Drawing.Size(324, 624);
            this.panelCamera.TabIndex = 259;
            this.panelCamera.Visible = false;
            // 
            // cbxQuanHuyen
            // 
            this.cbxQuanHuyen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxQuanHuyen.Font = new System.Drawing.Font("Arial", 10F);
            this.cbxQuanHuyen.FormattingEnabled = true;
            this.cbxQuanHuyen.Items.AddRange(new object[] {
            "Tất cả"});
            this.cbxQuanHuyen.Location = new System.Drawing.Point(111, 3);
            this.cbxQuanHuyen.Name = "cbxQuanHuyen";
            this.cbxQuanHuyen.Size = new System.Drawing.Size(207, 24);
            this.cbxQuanHuyen.TabIndex = 114;
            this.cbxQuanHuyen.SelectedIndexChanged += new System.EventHandler(this.cbxQuanHuyen_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 10F);
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(2, 7);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(108, 16);
            this.label7.TabIndex = 113;
            this.label7.Text = "Quận/Huyện/TP";
            // 
            // btnTim
            // 
            this.btnTim.Image = global::STM_AnNinh.Properties.Resources.Search;
            this.btnTim.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTim.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnTim.Location = new System.Drawing.Point(278, 28);
            this.btnTim.Margin = new System.Windows.Forms.Padding(4);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(40, 33);
            this.btnTim.TabIndex = 46;
            this.btnTim.UseVisualStyleBackColor = true;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(44, 35);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 18);
            this.label3.TabIndex = 45;
            this.label3.Text = "Tên cam";
            // 
            // txtTenCam
            // 
            this.txtTenCam.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenCam.Location = new System.Drawing.Point(111, 32);
            this.txtTenCam.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtTenCam.MaxLength = 255;
            this.txtTenCam.Name = "txtTenCam";
            this.txtTenCam.Size = new System.Drawing.Size(167, 26);
            this.txtTenCam.TabIndex = 44;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeight = 40;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Stt,
            this.IDColumn,
            this.PlateNumberColumn,
            this.HoTen,
            this.KinhDoColumn,
            this.ViDoColumn});
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 10F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(-1, 65);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 50;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(319, 553);
            this.dataGridView1.TabIndex = 37;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // Stt
            // 
            this.Stt.HeaderText = "Stt";
            this.Stt.Name = "Stt";
            this.Stt.ReadOnly = true;
            this.Stt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Stt.Width = 50;
            // 
            // IDColumn
            // 
            this.IDColumn.HeaderText = "ID";
            this.IDColumn.Name = "IDColumn";
            this.IDColumn.ReadOnly = true;
            this.IDColumn.Visible = false;
            // 
            // PlateNumberColumn
            // 
            this.PlateNumberColumn.HeaderText = "Tên cam";
            this.PlateNumberColumn.Name = "PlateNumberColumn";
            this.PlateNumberColumn.ReadOnly = true;
            this.PlateNumberColumn.Width = 150;
            // 
            // HoTen
            // 
            this.HoTen.HeaderText = "Phân loại";
            this.HoTen.Name = "HoTen";
            this.HoTen.ReadOnly = true;
            this.HoTen.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.HoTen.Width = 90;
            // 
            // KinhDoColumn
            // 
            this.KinhDoColumn.HeaderText = "Kinh độ";
            this.KinhDoColumn.Name = "KinhDoColumn";
            this.KinhDoColumn.ReadOnly = true;
            this.KinhDoColumn.Visible = false;
            // 
            // ViDoColumn
            // 
            this.ViDoColumn.HeaderText = "Vĩ độ";
            this.ViDoColumn.Name = "ViDoColumn";
            this.ViDoColumn.ReadOnly = true;
            this.ViDoColumn.Visible = false;
            // 
            // panelCanhBao
            // 
            this.panelCanhBao.Controls.Add(this.cbxLoaiHienThi);
            this.panelCanhBao.Controls.Add(this.tableLayoutPanelCanhBao);
            this.panelCanhBao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCanhBao.Location = new System.Drawing.Point(3, 711);
            this.panelCanhBao.Name = "panelCanhBao";
            this.panelCanhBao.Size = new System.Drawing.Size(1908, 231);
            this.panelCanhBao.TabIndex = 1;
            // 
            // cbxLoaiHienThi
            // 
            this.cbxLoaiHienThi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLoaiHienThi.Font = new System.Drawing.Font("Arial", 12F);
            this.cbxLoaiHienThi.FormattingEnabled = true;
            this.cbxLoaiHienThi.Items.AddRange(new object[] {
            "Khuôn mặt + Biển số + An ninh",
            "Khuôn mặt + Biển số",
            "Khuôn mặt + An Ninh",
            "Biển số + An Ninh",
            "Khuôn mặt",
            "Biển số",
            "An ninh"});
            this.cbxLoaiHienThi.Location = new System.Drawing.Point(0, 0);
            this.cbxLoaiHienThi.Name = "cbxLoaiHienThi";
            this.cbxLoaiHienThi.Size = new System.Drawing.Size(212, 26);
            this.cbxLoaiHienThi.TabIndex = 264;
            this.cbxLoaiHienThi.SelectedIndexChanged += new System.EventHandler(this.cbxLoaiHienThi_SelectedIndexChanged);
            // 
            // tableLayoutPanelCanhBao
            // 
            this.tableLayoutPanelCanhBao.ColumnCount = 3;
            this.tableLayoutPanelCanhBao.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tableLayoutPanelCanhBao.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tableLayoutPanelCanhBao.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tableLayoutPanelCanhBao.Controls.Add(this.label1, 1, 0);
            this.tableLayoutPanelCanhBao.Controls.Add(this.flpKMCanhBao, 0, 1);
            this.tableLayoutPanelCanhBao.Controls.Add(this.flpBSCanhBao, 1, 1);
            this.tableLayoutPanelCanhBao.Controls.Add(this.label2, 2, 0);
            this.tableLayoutPanelCanhBao.Controls.Add(this.flpANCanhBao, 2, 1);
            this.tableLayoutPanelCanhBao.Controls.Add(this.lblKhuonMatCB, 0, 0);
            this.tableLayoutPanelCanhBao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelCanhBao.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanelCanhBao.Name = "tableLayoutPanelCanhBao";
            this.tableLayoutPanelCanhBao.RowCount = 2;
            this.tableLayoutPanelCanhBao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanelCanhBao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelCanhBao.Size = new System.Drawing.Size(1908, 231);
            this.tableLayoutPanelCanhBao.TabIndex = 266;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(632, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(623, 25);
            this.label1.TabIndex = 272;
            this.label1.Text = "BIỂN SỐ CẢNH BÁO";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flpKMCanhBao
            // 
            this.flpKMCanhBao.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpKMCanhBao.AutoScroll = true;
            this.flpKMCanhBao.BackColor = System.Drawing.Color.Snow;
            this.flpKMCanhBao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpKMCanhBao.Location = new System.Drawing.Point(3, 29);
            this.flpKMCanhBao.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flpKMCanhBao.Name = "flpKMCanhBao";
            this.flpKMCanhBao.Size = new System.Drawing.Size(623, 198);
            this.flpKMCanhBao.TabIndex = 268;
            // 
            // flpBSCanhBao
            // 
            this.flpBSCanhBao.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpBSCanhBao.AutoScroll = true;
            this.flpBSCanhBao.BackColor = System.Drawing.Color.Snow;
            this.flpBSCanhBao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpBSCanhBao.Location = new System.Drawing.Point(632, 29);
            this.flpBSCanhBao.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flpBSCanhBao.Name = "flpBSCanhBao";
            this.flpBSCanhBao.Size = new System.Drawing.Size(623, 198);
            this.flpBSCanhBao.TabIndex = 269;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(1261, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(644, 25);
            this.label2.TabIndex = 266;
            this.label2.Text = "CẢNH BÁO AN NINH";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flpANCanhBao
            // 
            this.flpANCanhBao.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpANCanhBao.AutoScroll = true;
            this.flpANCanhBao.BackColor = System.Drawing.Color.Snow;
            this.flpANCanhBao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpANCanhBao.Location = new System.Drawing.Point(1261, 29);
            this.flpANCanhBao.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flpANCanhBao.Name = "flpANCanhBao";
            this.flpANCanhBao.Size = new System.Drawing.Size(644, 198);
            this.flpANCanhBao.TabIndex = 270;
            // 
            // lblKhuonMatCB
            // 
            this.lblKhuonMatCB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblKhuonMatCB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKhuonMatCB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblKhuonMatCB.ForeColor = System.Drawing.Color.White;
            this.lblKhuonMatCB.Location = new System.Drawing.Point(3, 0);
            this.lblKhuonMatCB.Name = "lblKhuonMatCB";
            this.lblKhuonMatCB.Size = new System.Drawing.Size(623, 25);
            this.lblKhuonMatCB.TabIndex = 128;
            this.lblKhuonMatCB.Text = "KHUÔN MẶT CẢNH BÁO";
            this.lblKhuonMatCB.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // HienThiKMWorker
            // 
            this.HienThiKMWorker.WorkerReportsProgress = true;
            this.HienThiKMWorker.WorkerSupportsCancellation = true;
            this.HienThiKMWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.HienThiKMWorker_DoWork);
            // 
            // HienThiBSWorker
            // 
            this.HienThiBSWorker.WorkerReportsProgress = true;
            this.HienThiBSWorker.WorkerSupportsCancellation = true;
            this.HienThiBSWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.HienThiBSWorker_DoWork);
            // 
            // HienThiANWorker
            // 
            this.HienThiANWorker.WorkerReportsProgress = true;
            this.HienThiANWorker.WorkerSupportsCancellation = true;
            this.HienThiANWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.HienThiANWorker_DoWork);
            // 
            // frmBanDoSo2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1918, 941);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Arial", 12F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBanDoSo2";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BẢN ĐỒ SỐ ";
            this.Load += new System.EventHandler(this.frmEventList_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panelCamera.ResumeLayout(false);
            this.panelCamera.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panelCanhBao.ResumeLayout(false);
            this.tableLayoutPanelCanhBao.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private GMap.NET.WindowsForms.GMapControl map;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbxViTriCam;
        private System.Windows.Forms.Button btnHienBanDo;
        private System.Windows.Forms.CheckBox chkIsChonNhieuCam;
        private System.Windows.Forms.CheckBox chkHienCanhBao;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panelCanhBao;
        private System.Windows.Forms.ComboBox cbxLoaiHienThi;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelCanhBao;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel flpKMCanhBao;
        private System.Windows.Forms.FlowLayoutPanel flpBSCanhBao;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.FlowLayoutPanel flpANCanhBao;
        private System.Windows.Forms.Label lblKhuonMatCB;
        private System.Windows.Forms.Timer timer1;
        private System.ComponentModel.BackgroundWorker HienThiKMWorker;
        private System.ComponentModel.BackgroundWorker HienThiBSWorker;
        private System.ComponentModel.BackgroundWorker HienThiANWorker;
        private System.Windows.Forms.CheckBox chkHienDSCamera;
        private System.Windows.Forms.Panel panelCamera;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTenCam;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Stt;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn PlateNumberColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn KinhDoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ViDoColumn;
        private System.Windows.Forms.ComboBox cbxQuanHuyen;
        private System.Windows.Forms.Label label7;
    }
}