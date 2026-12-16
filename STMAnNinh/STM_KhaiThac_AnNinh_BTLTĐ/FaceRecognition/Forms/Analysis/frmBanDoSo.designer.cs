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
            this.panel1 = new System.Windows.Forms.TableLayoutPanel();
            this.chkHienCanhBao = new System.Windows.Forms.CheckBox();
            this.label8 = new System.Windows.Forms.Label();
            this.chkIsChonNhieuCam = new System.Windows.Forms.CheckBox();
            this.cbxViTriCam = new System.Windows.Forms.ComboBox();
            this.btnHienBanDo = new System.Windows.Forms.Button();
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
            this.panel1.SuspendLayout();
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
            // panel1
            // 
            this.panel1.AutoSize = true;
            this.panel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.ColumnCount = 3;
            this.panel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panel1.Controls.Add(this.label8, 0, 0);
            this.panel1.Controls.Add(this.cbxViTriCam, 1, 0);
            this.panel1.Controls.Add(this.btnHienBanDo, 2, 0);
            this.panel1.Controls.Add(this.chkHienCanhBao, 0, 1);
            this.panel1.Controls.Add(this.cbxLoaiHienThi, 1, 1);
            this.panel1.Controls.Add(this.chkIsChonNhieuCam, 0, 2);
            this.panel1.SetColumnSpan(this.cbxLoaiHienThi, 2);
            this.panel1.SetColumnSpan(this.chkIsChonNhieuCam, 3);
            this.panel1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.panel1.Location = new System.Drawing.Point(10, 10);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(12, 10, 12, 8);
            this.panel1.RowCount = 3;
            this.panel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.panel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.panel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.panel1.Size = new System.Drawing.Size(500, 122);
            this.panel1.TabIndex = 258;
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.label8.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.label8.Name = "label8";
            this.label8.TabIndex = 0;
            this.label8.Text = "Camera";
            // 
            // cbxViTriCam
            // 
            this.cbxViTriCam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cbxViTriCam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxViTriCam.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.cbxViTriCam.FormattingEnabled = true;
            this.cbxViTriCam.Items.AddRange(new object[] {
            "Cam AI (18 vị trí)",
            "An ninh (08 vị trí)",
            "Giao thông (10 vị trí)"});
            this.cbxViTriCam.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cbxViTriCam.Name = "cbxViTriCam";
            this.cbxViTriCam.Size = new System.Drawing.Size(210, 25);
            this.cbxViTriCam.TabIndex = 1;
            // 
            // btnHienBanDo
            // 
            this.btnHienBanDo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnHienBanDo.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnHienBanDo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHienBanDo.FlatAppearance.BorderSize = 0;
            this.btnHienBanDo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(24, 102, 184);
            this.btnHienBanDo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHienBanDo.ForeColor = System.Drawing.Color.White;
            this.btnHienBanDo.Margin = new System.Windows.Forms.Padding(0);
            this.btnHienBanDo.Name = "btnHienBanDo";
            this.btnHienBanDo.Size = new System.Drawing.Size(120, 28);
            this.btnHienBanDo.TabIndex = 2;
            this.btnHienBanDo.Text = "Hiện bản đồ";
            this.btnHienBanDo.UseVisualStyleBackColor = false;
            this.btnHienBanDo.Click += new System.EventHandler(this.btnHienBanDo_Click);
            // 
            // chkHienCanhBao
            // 
            this.chkHienCanhBao.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkHienCanhBao.AutoSize = true;
            this.chkHienCanhBao.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.chkHienCanhBao.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.chkHienCanhBao.Name = "chkHienCanhBao";
            this.chkHienCanhBao.TabIndex = 3;
            this.chkHienCanhBao.Text = "Hiện cảnh báo";
            this.chkHienCanhBao.UseVisualStyleBackColor = true;
            this.chkHienCanhBao.CheckedChanged += new System.EventHandler(this.chkHienCanhBao_CheckedChanged);
            // 
            // chkIsChonNhieuCam
            // 
            this.chkIsChonNhieuCam.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkIsChonNhieuCam.AutoSize = true;
            this.chkIsChonNhieuCam.ForeColor = System.Drawing.Color.FromArgb(90, 98, 110);
            this.chkIsChonNhieuCam.Margin = new System.Windows.Forms.Padding(0);
            this.chkIsChonNhieuCam.Name = "chkIsChonNhieuCam";
            this.chkIsChonNhieuCam.TabIndex = 5;
            this.chkIsChonNhieuCam.Text = "Chọn nhiều camera (giữ Shift và kéo chuột trái)";
            this.chkIsChonNhieuCam.UseVisualStyleBackColor = true;
            this.chkIsChonNhieuCam.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panelCanhBao, 0, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(2, 2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 75F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1260, 685);
            this.tableLayoutPanel1.TabIndex = 261;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Controls.Add(this.map);
            this.panel2.Controls.Add(this.webMap);
            //
            // webMap
            //
            this.webMap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webMap.Name = "webMap";
            this.webMap.TabIndex = 1;
            this.webMap.Visible = false;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 3);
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
            this.cbxLoaiHienThi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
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
            this.cbxLoaiHienThi.TabIndex = 4;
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
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panelCanhBao.ResumeLayout(false);
            this.tableLayoutPanelCanhBao.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private GMap.NET.WindowsForms.GMapControl map;
        private System.Windows.Forms.TableLayoutPanel panel1;
        private STM_KhaiThac_AnNinh.Controls.Maps.WebMapView webMap;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbxViTriCam;
        private System.Windows.Forms.Button btnHienBanDo;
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
