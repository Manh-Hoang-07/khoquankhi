namespace STM_KhaiThac_AnNinh.Forms.Analysis
{
    partial class frmBanDoSo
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
            this.map = new GMap.NET.WindowsForms.GMapControl();
            this.webMap = new STM_KhaiThac_AnNinh.Controls.Maps.WebMapView();
            System.Windows.Forms.DataGridViewCellStyle cameraCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cameraHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cameraAltRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlCameras = new System.Windows.Forms.TableLayoutPanel();
            this.lblCameraCount = new System.Windows.Forms.Label();
            this.pnlTop = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlTopLine = new System.Windows.Forms.Panel();
            this.pnlCameraLine = new System.Windows.Forms.Panel();
            this.chkShowCameraList = new System.Windows.Forms.CheckBox();
            this.txtCameraSearch = new System.Windows.Forms.TextBox();
            this.chkAllCameras = new System.Windows.Forms.CheckBox();
            this.gridCameras = new System.Windows.Forms.DataGridView();
            this.colShow = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chkHienCanhBao = new System.Windows.Forms.CheckBox();
            this.chkIsChonNhieuCam = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panelCanhBao = new System.Windows.Forms.Panel();
            this.cbxLoaiHienThi = new STM_KhaiThac_AnNinh.Core.Common.ComboLoc();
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
            this.pnlTop.SuspendLayout();
            this.pnlCameras.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCameras)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel2.SuspendLayout();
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
            this.map.Size = new System.Drawing.Size(1254, 507);
            this.map.TabIndex = 0;
            this.map.Zoom = 0D;
            this.map.OnMarkerDoubleClick += new GMap.NET.WindowsForms.MarkerDoubleClick(this.map_OnMarkerDoubleClick);
            this.map.OnMapDrag += new GMap.NET.MapDrag(this.map_OnMapDrag);
            this.map.MouseDown += new System.Windows.Forms.MouseEventHandler(this.map_MouseDown);
            this.map.MouseUp += new System.Windows.Forms.MouseEventHandler(this.map_MouseUp);
            //
            // pnlTop
            //
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.chkShowCameraList);
            this.pnlTop.Controls.Add(this.chkIsChonNhieuCam);
            this.pnlTop.Controls.Add(this.chkHienCanhBao);
            this.pnlTop.Controls.Add(this.cbxLoaiHienThi);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Padding = new System.Windows.Forms.Padding(16, 9, 12, 0);
            this.pnlTop.Size = new System.Drawing.Size(1264, 46);
            this.pnlTop.TabIndex = 0;
            this.pnlTop.WrapContents = false;
            //
            // pnlTopLine
            //
            this.pnlTopLine.BackColor = System.Drawing.Color.FromArgb(225, 229, 235);
            this.pnlTopLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopLine.Location = new System.Drawing.Point(0, 46);
            this.pnlTopLine.Name = "pnlTopLine";
            this.pnlTopLine.Size = new System.Drawing.Size(1264, 1);
            this.pnlTopLine.TabIndex = 1;
            //
            // chkShowCameraList
            //
            this.chkShowCameraList.AutoSize = true;
            this.chkShowCameraList.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.chkShowCameraList.Margin = new System.Windows.Forms.Padding(0, 4, 28, 0);
            this.chkShowCameraList.Name = "chkShowCameraList";
            this.chkShowCameraList.TabIndex = 0;
            this.chkShowCameraList.Text = "Hiện danh sách camera";
            this.chkShowCameraList.UseVisualStyleBackColor = true;
            this.chkShowCameraList.CheckedChanged += new System.EventHandler(this.chkShowCameraList_CheckedChanged);
            //
            // chkIsChonNhieuCam
            //
            this.chkIsChonNhieuCam.AutoSize = true;
            this.chkIsChonNhieuCam.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.chkIsChonNhieuCam.Margin = new System.Windows.Forms.Padding(0, 4, 28, 0);
            this.chkIsChonNhieuCam.Name = "chkIsChonNhieuCam";
            this.chkIsChonNhieuCam.TabIndex = 1;
            this.chkIsChonNhieuCam.Text = "Chọn nhiều camera (giữ Shift và kéo chuột trái)";
            this.chkIsChonNhieuCam.UseVisualStyleBackColor = true;
            this.chkIsChonNhieuCam.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            //
            // chkHienCanhBao
            //
            this.chkHienCanhBao.AutoSize = true;
            this.chkHienCanhBao.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.chkHienCanhBao.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            this.chkHienCanhBao.Name = "chkHienCanhBao";
            this.chkHienCanhBao.TabIndex = 2;
            this.chkHienCanhBao.Text = "Hiện cảnh báo";
            this.chkHienCanhBao.UseVisualStyleBackColor = true;
            this.chkHienCanhBao.CheckedChanged += new System.EventHandler(this.chkHienCanhBao_CheckedChanged);
            //
            // pnlCameras
            //
            this.pnlCameras.BackColor = System.Drawing.Color.White;
            this.pnlCameras.ColumnCount = 1;
            this.pnlCameras.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlCameras.Controls.Add(this.lblCameraCount, 0, 0);
            this.pnlCameras.Controls.Add(this.txtCameraSearch, 0, 1);
            this.pnlCameras.Controls.Add(this.chkAllCameras, 0, 2);
            this.pnlCameras.Controls.Add(this.gridCameras, 0, 3);
            this.pnlCameras.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlCameras.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.pnlCameras.Location = new System.Drawing.Point(0, 0);
            this.pnlCameras.Name = "pnlCameras";
            this.pnlCameras.Padding = new System.Windows.Forms.Padding(14, 8, 14, 14);
            this.pnlCameras.RowCount = 4;
            this.pnlCameras.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.pnlCameras.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.pnlCameras.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.pnlCameras.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlCameras.Size = new System.Drawing.Size(320, 507);
            this.pnlCameras.Visible = false;
            this.pnlCameras.TabIndex = 258;
            //
            // pnlCameraLine
            //
            this.pnlCameraLine.BackColor = System.Drawing.Color.FromArgb(225, 229, 235);
            this.pnlCameraLine.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlCameraLine.Location = new System.Drawing.Point(320, 0);
            this.pnlCameraLine.Name = "pnlCameraLine";
            this.pnlCameraLine.Size = new System.Drawing.Size(1, 507);
            this.pnlCameraLine.TabIndex = 259;
            this.pnlCameraLine.Visible = false;
            //
            // lblCameraCount
            //
            this.lblCameraCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCameraCount.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblCameraCount.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblCameraCount.Margin = new System.Windows.Forms.Padding(0);
            this.lblCameraCount.Name = "lblCameraCount";
            this.lblCameraCount.TabIndex = 0;
            this.lblCameraCount.Text = "Camera";
            this.lblCameraCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtCameraSearch
            //
            this.txtCameraSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCameraSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCameraSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCameraSearch.Margin = new System.Windows.Forms.Padding(0);
            this.txtCameraSearch.Name = "txtCameraSearch";
            this.txtCameraSearch.Size = new System.Drawing.Size(260, 25);
            this.txtCameraSearch.TabIndex = 1;
            this.txtCameraSearch.TextChanged += new System.EventHandler(this.txtCameraSearch_TextChanged);
            //
            // chkAllCameras
            //
            this.chkAllCameras.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkAllCameras.AutoCheck = false;
            this.chkAllCameras.AutoSize = true;
            this.chkAllCameras.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.chkAllCameras.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.chkAllCameras.Name = "chkAllCameras";
            this.chkAllCameras.TabIndex = 2;
            this.chkAllCameras.Text = "Chọn tất cả";
            this.chkAllCameras.UseVisualStyleBackColor = true;
            this.chkAllCameras.Click += new System.EventHandler(this.chkAllCameras_Click);
            //
            // gridCameras
            //
            this.gridCameras.AllowUserToAddRows = false;
            this.gridCameras.AllowUserToDeleteRows = false;
            this.gridCameras.AllowUserToResizeColumns = false;
            this.gridCameras.AllowUserToResizeRows = false;
            this.gridCameras.BackgroundColor = System.Drawing.Color.White;
            this.gridCameras.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridCameras.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            cameraHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cameraHeaderStyle.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            cameraHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            cameraHeaderStyle.ForeColor = System.Drawing.Color.White;
            cameraHeaderStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            cameraHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            cameraHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            this.gridCameras.ColumnHeadersDefaultCellStyle = cameraHeaderStyle;
            cameraAltRowStyle.BackColor = System.Drawing.Color.FromArgb(236, 242, 250);
            this.gridCameras.AlternatingRowsDefaultCellStyle = cameraAltRowStyle;
            this.gridCameras.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridCameras.ColumnHeadersHeight = 36;
            this.gridCameras.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridCameras.EnableHeadersVisualStyles = false;
            this.gridCameras.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colShow,
            this.colNo,
            this.colName});
            cameraCellStyle.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            cameraCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(204, 226, 250);
            cameraCellStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            cameraCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.gridCameras.DefaultCellStyle = cameraCellStyle;
            this.gridCameras.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCameras.GridColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.gridCameras.Margin = new System.Windows.Forms.Padding(0);
            this.gridCameras.MultiSelect = false;
            this.gridCameras.Name = "gridCameras";
            this.gridCameras.ReadOnly = true;
            this.gridCameras.RowHeadersVisible = false;
            this.gridCameras.RowTemplate.Height = 34;
            this.gridCameras.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.gridCameras.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridCameras.ShowCellToolTips = true;
            this.gridCameras.TabIndex = 3;
            this.gridCameras.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridCameras_CellClick);
            this.gridCameras.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridCameras_CellDoubleClick);
            //
            // colShow
            //
            this.colShow.HeaderText = "";
            this.colShow.Name = "colShow";
            this.colShow.ReadOnly = true;
            this.colShow.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colShow.Width = 34;
            //
            // colNo
            //
            this.colNo.HeaderText = "STT";
            this.colNo.Name = "colNo";
            this.colNo.ReadOnly = true;
            this.colNo.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colNo.Width = 48;
            //
            // colName
            //
            this.colName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colName.HeaderText = "Camera";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panelCanhBao, 0, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 47);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 75F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1264, 634);
            this.tableLayoutPanel1.TabIndex = 261;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.map);
            this.panel2.Controls.Add(this.webMap);
            this.panel2.Controls.Add(this.pnlCameraLine);
            this.panel2.Controls.Add(this.pnlCameras);
            //
            // webMap
            //
            this.webMap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webMap.Name = "webMap";
            this.webMap.TabIndex = 1;
            this.webMap.Visible = false;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1254, 507);
            this.panel2.TabIndex = 0;
            // 
            // panelCanhBao
            // 
                        this.panelCanhBao.Controls.Add(this.tableLayoutPanelCanhBao);
            this.panelCanhBao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCanhBao.Location = new System.Drawing.Point(3, 516);
            this.panelCanhBao.Name = "panelCanhBao";
            this.panelCanhBao.Size = new System.Drawing.Size(1254, 166);
            this.panelCanhBao.TabIndex = 1;
            // 
            // cbxLoaiHienThi
            // 

            this.cbxLoaiHienThi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLoaiHienThi.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.cbxLoaiHienThi.FormattingEnabled = true;
            this.cbxLoaiHienThi.Items.AddRange(new object[] {
            "Khuôn mặt + Biển số + An ninh",
            "Khuôn mặt + Biển số",
            "Khuôn mặt + An Ninh",
            "Biển số + An Ninh",
            "Khuôn mặt",
            "Biển số",
            "An ninh"});
            this.cbxLoaiHienThi.Margin = new System.Windows.Forms.Padding(0);
            this.cbxLoaiHienThi.Name = "cbxLoaiHienThi";
            this.cbxLoaiHienThi.Size = new System.Drawing.Size(260, 25);
            this.cbxLoaiHienThi.TabIndex = 3;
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
            this.tableLayoutPanelCanhBao.Size = new System.Drawing.Size(1254, 166);
            this.tableLayoutPanelCanhBao.TabIndex = 266;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(255, 243, 224);
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(230, 126, 0);
            this.label1.Location = new System.Drawing.Point(416, 0);
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(407, 25);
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
            this.flpKMCanhBao.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.flpKMCanhBao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpKMCanhBao.Location = new System.Drawing.Point(3, 29);
            this.flpKMCanhBao.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flpKMCanhBao.Name = "flpKMCanhBao";
            this.flpKMCanhBao.Size = new System.Drawing.Size(407, 133);
            this.flpKMCanhBao.TabIndex = 268;
            // 
            // flpBSCanhBao
            // 
            this.flpBSCanhBao.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpBSCanhBao.AutoScroll = true;
            this.flpBSCanhBao.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.flpBSCanhBao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpBSCanhBao.Location = new System.Drawing.Point(416, 29);
            this.flpBSCanhBao.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flpBSCanhBao.Name = "flpBSCanhBao";
            this.flpBSCanhBao.Size = new System.Drawing.Size(407, 133);
            this.flpBSCanhBao.TabIndex = 269;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(255, 243, 224);
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(230, 126, 0);
            this.label2.Location = new System.Drawing.Point(829, 0);
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(422, 25);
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
            this.flpANCanhBao.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.flpANCanhBao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpANCanhBao.Location = new System.Drawing.Point(829, 29);
            this.flpANCanhBao.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flpANCanhBao.Name = "flpANCanhBao";
            this.flpANCanhBao.Size = new System.Drawing.Size(422, 133);
            this.flpANCanhBao.TabIndex = 270;
            // 
            // lblKhuonMatCB
            // 
            this.lblKhuonMatCB.BackColor = System.Drawing.Color.FromArgb(255, 243, 224);
            this.lblKhuonMatCB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKhuonMatCB.ForeColor = System.Drawing.Color.FromArgb(230, 126, 0);
            this.lblKhuonMatCB.Location = new System.Drawing.Point(3, 0);
            this.lblKhuonMatCB.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKhuonMatCB.Name = "lblKhuonMatCB";
            this.lblKhuonMatCB.Size = new System.Drawing.Size(407, 25);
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
            // frmBanDoSo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.pnlTopLine);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBanDoSo";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BẢN ĐỒ SỐ";
            this.Load += new System.EventHandler(this.frmEventList_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlCameras.ResumeLayout(false);
            this.pnlCameras.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCameras)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panelCanhBao.ResumeLayout(false);
            this.tableLayoutPanelCanhBao.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private GMap.NET.WindowsForms.GMapControl map;
        private System.Windows.Forms.TableLayoutPanel pnlCameras;
        private System.Windows.Forms.Label lblCameraCount;
        private System.Windows.Forms.FlowLayoutPanel pnlTop;
        private System.Windows.Forms.Panel pnlTopLine;
        private System.Windows.Forms.Panel pnlCameraLine;
        private System.Windows.Forms.CheckBox chkShowCameraList;
        private System.Windows.Forms.TextBox txtCameraSearch;
        private System.Windows.Forms.CheckBox chkAllCameras;
        private System.Windows.Forms.DataGridView gridCameras;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colShow;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private STM_KhaiThac_AnNinh.Controls.Maps.WebMapView webMap;

        private System.Windows.Forms.CheckBox chkIsChonNhieuCam;
        private System.Windows.Forms.CheckBox chkHienCanhBao;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panelCanhBao;
        private STM_KhaiThac_AnNinh.Core.Common.ComboLoc cbxLoaiHienThi;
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
    }
}
