namespace STM_Monitor.Forms.Main
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tsMainDatabaseStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.tssCountBatTat1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tssCountBatTat2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tssCountBatTat3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tssCount_GS1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tssCount_GS2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tssCount_GS3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.đăngNhậpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.miLogin = new System.Windows.Forms.ToolStripMenuItem();
            this.miLogOut = new System.Windows.Forms.ToolStripMenuItem();
            this.miChangePassword = new System.Windows.Forms.ToolStripMenuItem();
            this.miCaiDat = new System.Windows.Forms.ToolStripMenuItem();
            this.tssGioiThieu = new System.Windows.Forms.ToolStripMenuItem();
            this.miAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblGiamSat1 = new System.Windows.Forms.Label();
            this.lblBatPhanMem1 = new System.Windows.Forms.Label();
            this.lblLichKhoiDong = new System.Windows.Forms.Label();
            this.timerGiamSat = new System.Windows.Forms.Timer(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblBatPhanMem2 = new System.Windows.Forms.Label();
            this.lblGiamSat2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblBatPhanMem3 = new System.Windows.Forms.Label();
            this.lblGiamSat3 = new System.Windows.Forms.Label();
            this.lblXoaFileVideo = new System.Windows.Forms.Label();
            this.lblLichAutoBackupES = new System.Windows.Forms.Label();
            this.timerDongBoThoiGianCam = new System.Windows.Forms.Timer(this.components);
            this.btnDBTime = new System.Windows.Forms.Button();
            this.btnKiemTraXoaTranFile = new System.Windows.Forms.Button();
            this.timerIRControl = new System.Windows.Forms.Timer(this.components);
            this.btnXoaTranIndexES = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblTenMayTinh = new System.Windows.Forms.Label();
            this.lblNetworkDownload = new System.Windows.Forms.Label();
            this.lblNetworkUpload = new System.Windows.Forms.Label();
            this.lblIPMay = new System.Windows.Forms.Label();
            this.lblCPU = new System.Windows.Forms.Label();
            this.lblDiskData = new System.Windows.Forms.Label();
            this.lblRam = new System.Windows.Forms.Label();
            this.lblDiskSSD = new System.Windows.Forms.Label();
            this.lblNameCPU = new System.Windows.Forms.Label();
            this.lblNameRam = new System.Windows.Forms.Label();
            this.lblNameNetworkDownload = new System.Windows.Forms.Label();
            this.lblNameNetworkUpload = new System.Windows.Forms.Label();
            this.lblNameDiskSSD = new System.Windows.Forms.Label();
            this.lblNameDiskData = new System.Windows.Forms.Label();
            this.databaseWorker = new System.ComponentModel.BackgroundWorker();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mởToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thoátToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsMainDatabaseStatus,
            this.tssCountBatTat1,
            this.tssCountBatTat2,
            this.tssCountBatTat3,
            this.tssCount_GS1,
            this.tssCount_GS2,
            this.tssCount_GS3,
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 499);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.BackColor = System.Drawing.Color.White;
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 16, 0);
            this.statusStrip1.Size = new System.Drawing.Size(850, 22);
            this.statusStrip1.TabIndex = 78;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // tsMainDatabaseStatus
            // 
            this.tsMainDatabaseStatus.Name = "tsMainDatabaseStatus";
            this.tsMainDatabaseStatus.Size = new System.Drawing.Size(35, 17);
            this.tsMainDatabaseStatus.Text = "CSDL";
            // 
            // tssCountBatTat1
            // 
            this.tssCountBatTat1.Name = "tssCountBatTat1";
            this.tssCountBatTat1.Size = new System.Drawing.Size(30, 17);
            this.tssCountBatTat1.Text = "1_: 0";
            // 
            // tssCountBatTat2
            // 
            this.tssCountBatTat2.Name = "tssCountBatTat2";
            this.tssCountBatTat2.Size = new System.Drawing.Size(30, 17);
            this.tssCountBatTat2.Text = "2_: 0";
            // 
            // tssCountBatTat3
            // 
            this.tssCountBatTat3.Name = "tssCountBatTat3";
            this.tssCountBatTat3.Size = new System.Drawing.Size(30, 17);
            this.tssCountBatTat3.Text = "3_: 0";
            // 
            // tssCount_GS1
            // 
            this.tssCount_GS1.Name = "tssCount_GS1";
            this.tssCount_GS1.Size = new System.Drawing.Size(44, 17);
            this.tssCount_GS1.Text = "GS1_: 0";
            // 
            // tssCount_GS2
            // 
            this.tssCount_GS2.Name = "tssCount_GS2";
            this.tssCount_GS2.Size = new System.Drawing.Size(44, 17);
            this.tssCount_GS2.Text = "GS2_: 0";
            // 
            // tssCount_GS3
            // 
            this.tssCount_GS3.Name = "tssCount_GS3";
            this.tssCount_GS3.Size = new System.Drawing.Size(44, 17);
            this.tssCount_GS3.Text = "GS3_: 0";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(576, 17);
            this.toolStripStatusLabel1.Spring = true;
            this.toolStripStatusLabel1.Text = "CÔNG TY CỔ PHẦN BIỂN BẠC";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.đăngNhậpToolStripMenuItem,
            this.miCaiDat,
            this.tssGioiThieu,
            this.miAbout});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(850, 25);
            this.menuStrip1.TabIndex = 79;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // đăngNhậpToolStripMenuItem
            // 
            this.đăngNhậpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miLogin,
            this.miLogOut,
            this.miChangePassword});
            this.đăngNhậpToolStripMenuItem.Name = "đăngNhậpToolStripMenuItem";
            this.đăngNhậpToolStripMenuItem.Size = new System.Drawing.Size(86, 21);
            this.đăngNhậpToolStripMenuItem.Text = "TÀI KHOẢN";
            // 
            // miLogin
            // 
            this.miLogin.Name = "miLogin";
            this.miLogin.Size = new System.Drawing.Size(156, 22);
            this.miLogin.Text = "Đăng Nhập";
            this.miLogin.Click += new System.EventHandler(this.miLogin_Click);
            // 
            // miLogOut
            // 
            this.miLogOut.Enabled = false;
            this.miLogOut.Name = "miLogOut";
            this.miLogOut.Size = new System.Drawing.Size(156, 22);
            this.miLogOut.Text = "Đăng Xuất";
            this.miLogOut.Click += new System.EventHandler(this.miLogOut_Click);
            // 
            // miChangePassword
            // 
            this.miChangePassword.Enabled = false;
            this.miChangePassword.Name = "miChangePassword";
            this.miChangePassword.Size = new System.Drawing.Size(156, 22);
            this.miChangePassword.Text = "Đổi Mật Khẩu";
            this.miChangePassword.Click += new System.EventHandler(this.miChangePassword_Click);
            // 
            // miCaiDat
            // 
            this.miCaiDat.Enabled = false;
            this.miCaiDat.Name = "miCaiDat";
            this.miCaiDat.Size = new System.Drawing.Size(67, 21);
            this.miCaiDat.Text = "CÀI ĐẶT";
            this.miCaiDat.Click += new System.EventHandler(this.miCaiDat_Click);
            // 
            // tssGioiThieu
            // 
            this.tssGioiThieu.Name = "tssGioiThieu";
            this.tssGioiThieu.Size = new System.Drawing.Size(90, 21);
            this.tssGioiThieu.Text = "GIỚI THIỆU";
            this.tssGioiThieu.Click += new System.EventHandler(this.tssGioiThieu_Click);
            // 
            // miAbout
            // 
            this.miAbout.Name = "miAbout";
            this.miAbout.Size = new System.Drawing.Size(63, 21);
            this.miAbout.Text = "v1.2.6.0";
            this.miAbout.Click += new System.EventHandler(this.miAbout_Click);
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.BalloonTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.notifyIcon1.BalloonTipText = "CMS-AIS MONITOR";
            this.notifyIcon1.BalloonTipTitle = "CMS-AIS MONITOR";
            this.notifyIcon1.ContextMenuStrip = this.contextMenuStrip1;
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "CMS-AIS MONITOR";
            this.notifyIcon1.Visible = true;
            this.notifyIcon1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.notifyIcon1_MouseDoubleClick);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblGiamSat1
            // 
            this.lblGiamSat1.AutoSize = true;
            this.lblGiamSat1.Location = new System.Drawing.Point(3, 28);
            this.lblGiamSat1.Name = "lblGiamSat1";
            this.lblGiamSat1.Size = new System.Drawing.Size(113, 20);
            this.lblGiamSat1.TabIndex = 80;
            this.lblGiamSat1.Text = "GS hoạt động:";
            // 
            // lblBatPhanMem1
            // 
            this.lblBatPhanMem1.AutoSize = true;
            this.lblBatPhanMem1.Location = new System.Drawing.Point(3, 3);
            this.lblBatPhanMem1.Name = "lblBatPhanMem1";
            this.lblBatPhanMem1.Size = new System.Drawing.Size(87, 20);
            this.lblBatPhanMem1.TabIndex = 81;
            this.lblBatPhanMem1.Text = "GS bật tắt:";
            // 
            // lblLichKhoiDong
            // 
            this.lblLichKhoiDong.AutoSize = true;
            this.lblLichKhoiDong.Location = new System.Drawing.Point(12, 31);
            this.lblLichKhoiDong.Name = "lblLichKhoiDong";
            this.lblLichKhoiDong.Size = new System.Drawing.Size(263, 20);
            this.lblLichKhoiDong.TabIndex = 82;
            this.lblLichKhoiDong.Text = "Lịch khởi động lại máy tính tiếp theo:";
            this.lblLichKhoiDong.DoubleClick += new System.EventHandler(this.lblLichKhoiDong_DoubleClick);
            // 
            // timerGiamSat
            // 
            this.timerGiamSat.Enabled = true;
            this.timerGiamSat.Interval = 5000;
            this.timerGiamSat.Tick += new System.EventHandler(this.timerGiamSat_Tick);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblBatPhanMem1);
            this.panel1.Controls.Add(this.lblGiamSat1);
            this.panel1.Location = new System.Drawing.Point(361, 104);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(479, 57);
            this.panel1.TabIndex = 84;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.lblBatPhanMem2);
            this.panel2.Controls.Add(this.lblGiamSat2);
            this.panel2.Location = new System.Drawing.Point(361, 167);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(479, 57);
            this.panel2.TabIndex = 85;
            // 
            // lblBatPhanMem2
            // 
            this.lblBatPhanMem2.AutoSize = true;
            this.lblBatPhanMem2.Location = new System.Drawing.Point(3, 3);
            this.lblBatPhanMem2.Name = "lblBatPhanMem2";
            this.lblBatPhanMem2.Size = new System.Drawing.Size(87, 20);
            this.lblBatPhanMem2.TabIndex = 81;
            this.lblBatPhanMem2.Text = "GS bật tắt:";
            // 
            // lblGiamSat2
            // 
            this.lblGiamSat2.AutoSize = true;
            this.lblGiamSat2.Location = new System.Drawing.Point(3, 28);
            this.lblGiamSat2.Name = "lblGiamSat2";
            this.lblGiamSat2.Size = new System.Drawing.Size(113, 20);
            this.lblGiamSat2.TabIndex = 80;
            this.lblGiamSat2.Text = "GS hoạt động:";
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.lblBatPhanMem3);
            this.panel3.Controls.Add(this.lblGiamSat3);
            this.panel3.Location = new System.Drawing.Point(361, 230);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(479, 57);
            this.panel3.TabIndex = 86;
            // 
            // lblBatPhanMem3
            // 
            this.lblBatPhanMem3.AutoSize = true;
            this.lblBatPhanMem3.Location = new System.Drawing.Point(3, 3);
            this.lblBatPhanMem3.Name = "lblBatPhanMem3";
            this.lblBatPhanMem3.Size = new System.Drawing.Size(87, 20);
            this.lblBatPhanMem3.TabIndex = 81;
            this.lblBatPhanMem3.Text = "GS bật tắt:";
            // 
            // lblGiamSat3
            // 
            this.lblGiamSat3.AutoSize = true;
            this.lblGiamSat3.Location = new System.Drawing.Point(3, 28);
            this.lblGiamSat3.Name = "lblGiamSat3";
            this.lblGiamSat3.Size = new System.Drawing.Size(113, 20);
            this.lblGiamSat3.TabIndex = 80;
            this.lblGiamSat3.Text = "GS hoạt động:";
            // 
            // lblXoaFileVideo
            // 
            this.lblXoaFileVideo.AutoSize = true;
            this.lblXoaFileVideo.Location = new System.Drawing.Point(2, 480);
            this.lblXoaFileVideo.Name = "lblXoaFileVideo";
            this.lblXoaFileVideo.Size = new System.Drawing.Size(180, 20);
            this.lblXoaFileVideo.TabIndex = 91;
            this.lblXoaFileVideo.Text = "Xóa file video đang chạy";
            // 
            // lblLichAutoBackupES
            // 
            this.lblLichAutoBackupES.AutoSize = true;
            this.lblLichAutoBackupES.Location = new System.Drawing.Point(12, 56);
            this.lblLichAutoBackupES.Name = "lblLichAutoBackupES";
            this.lblLichAutoBackupES.Size = new System.Drawing.Size(299, 20);
            this.lblLichAutoBackupES.TabIndex = 92;
            this.lblLichAutoBackupES.Text = "Lịch auto backup Elasticsearch tiếp theo:";
            // 
            // timerDongBoThoiGianCam
            // 
            this.timerDongBoThoiGianCam.Enabled = true;
            this.timerDongBoThoiGianCam.Interval = 3600000;
            this.timerDongBoThoiGianCam.Tick += new System.EventHandler(this.timerDongBoThoiGianCam_Tick);
            // 
            // btnDBTime
            // 
            this.btnDBTime.Location = new System.Drawing.Point(735, -2);
            this.btnDBTime.Name = "btnDBTime";
            this.btnDBTime.Size = new System.Drawing.Size(106, 33);
            this.btnDBTime.TabIndex = 93;
            this.btnDBTime.Text = "ĐB time";
            this.btnDBTime.UseVisualStyleBackColor = true;
            this.btnDBTime.Visible = false;
            this.btnDBTime.Click += new System.EventHandler(this.btnDBTime_Click);
            // 
            // btnKiemTraXoaTranFile
            // 
            this.btnKiemTraXoaTranFile.Location = new System.Drawing.Point(735, 28);
            this.btnKiemTraXoaTranFile.Name = "btnKiemTraXoaTranFile";
            this.btnKiemTraXoaTranFile.Size = new System.Drawing.Size(106, 48);
            this.btnKiemTraXoaTranFile.TabIndex = 94;
            this.btnKiemTraXoaTranFile.Text = "Kiểm tra xóa tràn file";
            this.btnKiemTraXoaTranFile.UseVisualStyleBackColor = true;
            this.btnKiemTraXoaTranFile.Visible = false;
            this.btnKiemTraXoaTranFile.Click += new System.EventHandler(this.btnKiemTraXoaTranFile_Click);
            // 
            // timerIRControl
            // 
            this.timerIRControl.Enabled = true;
            this.timerIRControl.Interval = 600000;
            this.timerIRControl.Tick += new System.EventHandler(this.timerIRControl_Tick);
            // 
            // btnXoaTranIndexES
            // 
            this.btnXoaTranIndexES.Location = new System.Drawing.Point(610, 28);
            this.btnXoaTranIndexES.Name = "btnXoaTranIndexES";
            this.btnXoaTranIndexES.Size = new System.Drawing.Size(121, 48);
            this.btnXoaTranIndexES.TabIndex = 95;
            this.btnXoaTranIndexES.Text = "Xóa tràn index ElasticSearch";
            this.btnXoaTranIndexES.UseVisualStyleBackColor = true;
            this.btnXoaTranIndexES.Visible = false;
            this.btnXoaTranIndexES.Click += new System.EventHandler(this.btnXoaTranIndexES_Click);
            // 
            // panel4
            // 
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.lblNameCPU);
            this.panel4.Controls.Add(this.lblNameRam);
            this.panel4.Controls.Add(this.lblNameNetworkDownload);
            this.panel4.Controls.Add(this.lblNameNetworkUpload);
            this.panel4.Controls.Add(this.lblNameDiskSSD);
            this.panel4.Controls.Add(this.lblNameDiskData);
            this.panel4.Controls.Add(this.lblTenMayTinh);
            this.panel4.Controls.Add(this.lblNetworkDownload);
            this.panel4.Controls.Add(this.lblNetworkUpload);
            this.panel4.Controls.Add(this.lblIPMay);
            this.panel4.Controls.Add(this.lblCPU);
            this.panel4.Controls.Add(this.lblDiskData);
            this.panel4.Controls.Add(this.lblRam);
            this.panel4.Controls.Add(this.lblDiskSSD);
            this.panel4.Location = new System.Drawing.Point(16, 103);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(324, 362);
            this.panel4.TabIndex = 303;
            // 
            // lblTenMayTinh
            // 
            this.lblTenMayTinh.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenMayTinh.ForeColor = System.Drawing.Color.Black;
            this.lblTenMayTinh.Location = new System.Drawing.Point(0, 39);
            this.lblTenMayTinh.Name = "lblTenMayTinh";
            this.lblTenMayTinh.Size = new System.Drawing.Size(322, 35);
            this.lblTenMayTinh.TabIndex = 303;
            this.lblTenMayTinh.Text = "...";
            this.lblTenMayTinh.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNetworkDownload
            // 
            this.lblNetworkDownload.AutoSize = true;
            this.lblNetworkDownload.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNetworkDownload.ForeColor = System.Drawing.Color.Black;
            this.lblNetworkDownload.Location = new System.Drawing.Point(170, 155);
            this.lblNetworkDownload.Name = "lblNetworkDownload";
            this.lblNetworkDownload.Size = new System.Drawing.Size(124, 19);
            this.lblNetworkDownload.TabIndex = 301;
            this.lblNetworkDownload.Text = "-";
            this.lblNetworkDownload.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblNetworkUpload
            // 
            this.lblNetworkUpload.AutoSize = true;
            this.lblNetworkUpload.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNetworkUpload.ForeColor = System.Drawing.Color.Black;
            this.lblNetworkUpload.Location = new System.Drawing.Point(170, 186);
            this.lblNetworkUpload.Name = "lblNetworkUpload";
            this.lblNetworkUpload.Size = new System.Drawing.Size(106, 19);
            this.lblNetworkUpload.TabIndex = 302;
            this.lblNetworkUpload.Text = "-";
            this.lblNetworkUpload.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblIPMay
            // 
            this.lblIPMay.BackColor = System.Drawing.Color.LightGreen;
            this.lblIPMay.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblIPMay.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIPMay.ForeColor = System.Drawing.Color.Black;
            this.lblIPMay.Location = new System.Drawing.Point(0, 0);
            this.lblIPMay.Name = "lblIPMay";
            this.lblIPMay.Size = new System.Drawing.Size(322, 39);
            this.lblIPMay.TabIndex = 300;
            this.lblIPMay.Text = "IP 127.0.0.1";
            this.lblIPMay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCPU
            // 
            this.lblCPU.AutoSize = true;
            this.lblCPU.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCPU.ForeColor = System.Drawing.Color.Black;
            this.lblCPU.Location = new System.Drawing.Point(170, 93);
            this.lblCPU.Name = "lblCPU";
            this.lblCPU.Size = new System.Drawing.Size(40, 19);
            this.lblCPU.TabIndex = 296;
            this.lblCPU.Text = "-";
            this.lblCPU.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblDiskData
            // 
            this.lblDiskData.AutoSize = true;
            this.lblDiskData.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiskData.ForeColor = System.Drawing.Color.Black;
            this.lblDiskData.Location = new System.Drawing.Point(170, 254);
            this.lblDiskData.Name = "lblDiskData";
            this.lblDiskData.Size = new System.Drawing.Size(138, 19);
            this.lblDiskData.TabIndex = 299;
            this.lblDiskData.Text = "-";
            this.lblDiskData.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblRam
            // 
            this.lblRam.AutoSize = true;
            this.lblRam.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRam.ForeColor = System.Drawing.Color.Black;
            this.lblRam.Location = new System.Drawing.Point(170, 124);
            this.lblRam.Name = "lblRam";
            this.lblRam.Size = new System.Drawing.Size(44, 19);
            this.lblRam.TabIndex = 297;
            this.lblRam.Text = "-";
            this.lblRam.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblDiskSSD
            // 
            this.lblDiskSSD.AutoSize = true;
            this.lblDiskSSD.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiskSSD.ForeColor = System.Drawing.Color.Black;
            this.lblDiskSSD.Location = new System.Drawing.Point(170, 221);
            this.lblDiskSSD.Name = "lblDiskSSD";
            this.lblDiskSSD.Size = new System.Drawing.Size(129, 19);
            this.lblDiskSSD.TabIndex = 298;
            this.lblDiskSSD.Text = "-";
            this.lblDiskSSD.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblNameCPU
            // 
            this.lblNameCPU.AutoSize = true;
            this.lblNameCPU.Location = new System.Drawing.Point(14, 93);
            this.lblNameCPU.Name = "lblNameCPU";
            this.lblNameCPU.TabIndex = 304;
            this.lblNameCPU.Text = "CPU";
            // 
            // lblNameRam
            // 
            this.lblNameRam.AutoSize = true;
            this.lblNameRam.Location = new System.Drawing.Point(14, 124);
            this.lblNameRam.Name = "lblNameRam";
            this.lblNameRam.TabIndex = 305;
            this.lblNameRam.Text = "RAM";
            // 
            // lblNameNetworkDownload
            // 
            this.lblNameNetworkDownload.AutoSize = true;
            this.lblNameNetworkDownload.Location = new System.Drawing.Point(14, 155);
            this.lblNameNetworkDownload.Name = "lblNameNetworkDownload";
            this.lblNameNetworkDownload.TabIndex = 306;
            this.lblNameNetworkDownload.Text = "Download";
            // 
            // lblNameNetworkUpload
            // 
            this.lblNameNetworkUpload.AutoSize = true;
            this.lblNameNetworkUpload.Location = new System.Drawing.Point(14, 186);
            this.lblNameNetworkUpload.Name = "lblNameNetworkUpload";
            this.lblNameNetworkUpload.TabIndex = 307;
            this.lblNameNetworkUpload.Text = "Upload";
            // 
            // lblNameDiskSSD
            // 
            this.lblNameDiskSSD.AutoSize = true;
            this.lblNameDiskSSD.Location = new System.Drawing.Point(14, 221);
            this.lblNameDiskSSD.Name = "lblNameDiskSSD";
            this.lblNameDiskSSD.TabIndex = 308;
            this.lblNameDiskSSD.Text = "Ổ CỨNG SSD (C)";
            // 
            // lblNameDiskData
            // 
            this.lblNameDiskData.AutoSize = true;
            this.lblNameDiskData.Location = new System.Drawing.Point(14, 254);
            this.lblNameDiskData.Name = "lblNameDiskData";
            this.lblNameDiskData.TabIndex = 309;
            this.lblNameDiskData.Text = "Ổ CỨNG DATA (D)";
            // 
            // databaseWorker
            // 
            this.databaseWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.databaseWorker_DoWork);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mởToolStripMenuItem,
            this.thoátToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(105, 48);
            // 
            // mởToolStripMenuItem
            // 
            this.mởToolStripMenuItem.Name = "mởToolStripMenuItem";
            this.mởToolStripMenuItem.Size = new System.Drawing.Size(104, 22);
            this.mởToolStripMenuItem.Text = "Mở";
            this.mởToolStripMenuItem.Click += new System.EventHandler(this.mởToolStripMenuItem_Click);
            // 
            // thoátToolStripMenuItem
            // 
            this.thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            this.thoátToolStripMenuItem.Size = new System.Drawing.Size(104, 22);
            this.thoátToolStripMenuItem.Text = "Thoát";
            this.thoátToolStripMenuItem.Click += new System.EventHandler(this.thoátToolStripMenuItem_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 521);
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.btnXoaTranIndexES);
            this.Controls.Add(this.btnDBTime);
            this.Controls.Add(this.btnKiemTraXoaTranFile);
            this.Controls.Add(this.lblLichAutoBackupES);
            this.Controls.Add(this.lblXoaFileVideo);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblLichKhoiDong);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CMS AIS MONITOR";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem miCaiDat;
        private System.Windows.Forms.ToolStripMenuItem miAbout;
        private System.Windows.Forms.ToolStripMenuItem đăngNhậpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem miLogin;
        private System.Windows.Forms.ToolStripMenuItem miLogOut;
        private System.Windows.Forms.ToolStripMenuItem miChangePassword;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblGiamSat1;
        private System.Windows.Forms.Label lblBatPhanMem1;
        private System.Windows.Forms.Label lblLichKhoiDong;
        private System.Windows.Forms.Timer timerGiamSat;
        private System.Windows.Forms.ToolStripStatusLabel tssCountBatTat1;
        private System.Windows.Forms.ToolStripStatusLabel tssCount_GS1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblBatPhanMem2;
        private System.Windows.Forms.Label lblGiamSat2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblBatPhanMem3;
        private System.Windows.Forms.Label lblGiamSat3;
        private System.Windows.Forms.ToolStripStatusLabel tssCountBatTat2;
        private System.Windows.Forms.ToolStripStatusLabel tssCountBatTat3;
        private System.Windows.Forms.ToolStripStatusLabel tssCount_GS2;
        private System.Windows.Forms.ToolStripStatusLabel tssCount_GS3;
        private System.Windows.Forms.Label lblXoaFileVideo;
        private System.Windows.Forms.Label lblLichAutoBackupES;
        private System.Windows.Forms.Timer timerDongBoThoiGianCam;
        private System.Windows.Forms.Button btnDBTime;
        private System.Windows.Forms.Button btnKiemTraXoaTranFile;
        private System.Windows.Forms.Timer timerIRControl;
        private System.Windows.Forms.Button btnXoaTranIndexES;
        private System.Windows.Forms.Panel panel4;
        public System.Windows.Forms.Label lblNetworkDownload;
        public System.Windows.Forms.Label lblNetworkUpload;
        public System.Windows.Forms.Label lblIPMay;
        public System.Windows.Forms.Label lblCPU;
        public System.Windows.Forms.Label lblDiskData;
        public System.Windows.Forms.Label lblRam;
        public System.Windows.Forms.Label lblDiskSSD;
        public System.Windows.Forms.Label lblTenMayTinh;
        private System.Windows.Forms.Label lblNameCPU;
        private System.Windows.Forms.Label lblNameRam;
        private System.Windows.Forms.Label lblNameNetworkDownload;
        private System.Windows.Forms.Label lblNameNetworkUpload;
        private System.Windows.Forms.Label lblNameDiskSSD;
        private System.Windows.Forms.Label lblNameDiskData;
        private System.Windows.Forms.ToolStripStatusLabel tsMainDatabaseStatus;
        private System.ComponentModel.BackgroundWorker databaseWorker;
        private System.Windows.Forms.ToolStripMenuItem tssGioiThieu;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mởToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thoátToolStripMenuItem;
    }
}

