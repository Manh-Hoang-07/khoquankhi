namespace STM_AnNinh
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
            this.tsTrangThaiES = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsFaceServer = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsANPRServer = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsHeadServer = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsSync_Server = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsCountFileChoXoa = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsDateTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.timerStatus = new System.Windows.Forms.Timer(this.components);
            this.ServerTime = new System.Windows.Forms.Timer(this.components);
            this.backgroundWorkerReloadDatabase = new System.ComponentModel.BackgroundWorker();
            this.databaseWorker = new System.ComponentModel.BackgroundWorker();
            this.TuDongXoaDuLieuWorker = new System.ComponentModel.BackgroundWorker();
            this.labelNhanVien = new System.Windows.Forms.Label();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.icbHeThong = new FontAwesome.Sharp.IconButton();
            this.panelSubMenuHeThong = new System.Windows.Forms.Panel();
            this.icbCamSetting = new FontAwesome.Sharp.IconButton();
            this.icbHT_TuyChon = new FontAwesome.Sharp.IconButton();
            this.icbHT_DoiMatKhau = new FontAwesome.Sharp.IconButton();
            this.icbHT_QuantriNguoiDung = new FontAwesome.Sharp.IconButton();
            this.icbDuLieu = new FontAwesome.Sharp.IconButton();
            this.panelSubMenuDuLieu = new System.Windows.Forms.Panel();
            this.icbDL_DSBienSoCB = new FontAwesome.Sharp.IconButton();
            this.icbDL_DSKhuonMatCB = new FontAwesome.Sharp.IconButton();
            this.icbDL_DSDiemGS = new FontAwesome.Sharp.IconButton();
            this.icbDL_DuLieuHeThong = new FontAwesome.Sharp.IconButton();
            this.icbTroGiup = new FontAwesome.Sharp.IconButton();
            this.panelSubMenuTroGiup = new System.Windows.Forms.Panel();
            this.icTestCauHinh = new FontAwesome.Sharp.IconButton();
            this.icbTG_GioiThieu = new FontAwesome.Sharp.IconButton();
            this.icbTG_NgonNgu = new FontAwesome.Sharp.IconButton();
            this.icbTG_HoTroOnline = new FontAwesome.Sharp.IconButton();
            this.icbTG_HDSD = new FontAwesome.Sharp.IconButton();
            this.icbNon = new FontAwesome.Sharp.IconButton();
            this.icbThoat = new FontAwesome.Sharp.IconButton();
            this.icbDangXuat = new FontAwesome.Sharp.IconButton();
            this.icbDangNhap = new FontAwesome.Sharp.IconButton();
            this.panelDangNhap = new System.Windows.Forms.Panel();
            this.lblUserName = new System.Windows.Forms.Label();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.panelSubMenuBaoCao = new System.Windows.Forms.Panel();
            this.icbBanDoSo = new FontAwesome.Sharp.IconButton();
            this.icbANSuKien = new FontAwesome.Sharp.IconButton();
            this.icbKMSuKien = new FontAwesome.Sharp.IconButton();
            this.icbThongKeBS = new FontAwesome.Sharp.IconButton();
            this.icbBSAnh = new FontAwesome.Sharp.IconButton();
            this.icbBSSuKien = new FontAwesome.Sharp.IconButton();
            this.icbBaoCao = new FontAwesome.Sharp.IconButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelWelcome = new System.Windows.Forms.Label();
            this.iconCurrentChildForm = new FontAwesome.Sharp.IconPictureBox();
            this.labelTitleChildForm = new System.Windows.Forms.Label();
            this.lblRuningMode = new System.Windows.Forms.Label();
            this.btnMenu = new FontAwesome.Sharp.IconButton();
            this.lblVach = new System.Windows.Forms.Label();
            this.chkHienThiAnh = new System.Windows.Forms.CheckBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.msSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.miOperator = new System.Windows.Forms.ToolStripMenuItem();
            this.miChangePassword = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.miLogin = new System.Windows.Forms.ToolStripMenuItem();
            this.miLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.miConfiguration = new System.Windows.Forms.ToolStripMenuItem();
            this.miOption = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.miExit = new System.Windows.Forms.ToolStripMenuItem();
            this.msData = new System.Windows.Forms.ToolStripMenuItem();
            this.miDuLieuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.miDSKhuonMatCanhBao = new System.Windows.Forms.ToolStripMenuItem();
            this.miDSBienSoCanhBao = new System.Windows.Forms.ToolStripMenuItem();
            this.danhSáchĐiểmGSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.msReport = new System.Windows.Forms.ToolStripMenuItem();
            this.msHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.miHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.miSupportOnline = new System.Windows.Forms.ToolStripMenuItem();
            this.miAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.panelTilebar = new System.Windows.Forms.Panel();
            this._MinButton = new STM_AnNinh.ButtonZ();
            this._MaxButton = new STM_AnNinh.MinMaxButton();
            this._CloseButton = new STM_AnNinh.ButtonZ();
            this.panel3 = new System.Windows.Forms.Panel();
            this.labelCamera = new System.Windows.Forms.Label();
            this.tableLayoutPanelTong = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanelDanhSach = new System.Windows.Forms.TableLayoutPanel();
            this.labelVungCam = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.lblBienSo = new System.Windows.Forms.Label();
            this.flpDSKhuonMat = new System.Windows.Forms.FlowLayoutPanel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.chkGomNhomKhac = new System.Windows.Forms.CheckBox();
            this.labelKhuonMat = new System.Windows.Forms.Label();
            this.flpDSDamDongVungCam = new System.Windows.Forms.FlowLayoutPanel();
            this.flpDSBienSo = new System.Windows.Forms.FlowLayoutPanel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.flpDSTrungKhop = new System.Windows.Forms.FlowLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.chkGomNhomGiong = new System.Windows.Forms.CheckBox();
            this.labelCanhBao = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.tableLLayoutPanelCam = new System.Windows.Forms.TableLayoutPanel();
            this.panelCam11 = new System.Windows.Forms.Panel();
            this.panelCam10 = new System.Windows.Forms.Panel();
            this.panelCam9 = new System.Windows.Forms.Panel();
            this.panelCam8 = new System.Windows.Forms.Panel();
            this.panelCam7 = new System.Windows.Forms.Panel();
            this.panelCam4 = new System.Windows.Forms.Panel();
            this.panelCam1 = new System.Windows.Forms.Panel();
            this.panelCam3 = new System.Windows.Forms.Panel();
            this.panelCam2 = new System.Windows.Forms.Panel();
            this.panelCam5 = new System.Windows.Forms.Panel();
            this.panelCam6 = new System.Windows.Forms.Panel();
            this.panelCam12 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.ReSyncWorker1 = new System.ComponentModel.BackgroundWorker();
            this.statusStrip1.SuspendLayout();
            this.panelSubMenuHeThong.SuspendLayout();
            this.panelSubMenuDuLieu.SuspendLayout();
            this.panelSubMenuTroGiup.SuspendLayout();
            this.panelDangNhap.SuspendLayout();
            this.panelMenu.SuspendLayout();
            this.panelSubMenuBaoCao.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconCurrentChildForm)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.panelTilebar.SuspendLayout();
            this.tableLayoutPanelTong.SuspendLayout();
            this.tableLayoutPanelDanhSach.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel4.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel7.SuspendLayout();
            this.tableLLayoutPanelCam.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            resources.ApplyResources(this.statusStrip1, "statusStrip1");
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsMainDatabaseStatus,
            this.tsTrangThaiES,
            this.tsFaceServer,
            this.tsANPRServer,
            this.tsHeadServer,
            this.tsSync_Server,
            this.tsCountFileChoXoa,
            this.tsStatus,
            this.tsDateTime});
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.SizingGrip = false;
            this.statusStrip1.Stretch = false;
            this.statusStrip1.DoubleClick += new System.EventHandler(this._MaxButton_Click);
            // 
            // tsMainDatabaseStatus
            // 
            resources.ApplyResources(this.tsMainDatabaseStatus, "tsMainDatabaseStatus");
            this.tsMainDatabaseStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.tsMainDatabaseStatus.ForeColor = System.Drawing.Color.White;
            this.tsMainDatabaseStatus.Name = "tsMainDatabaseStatus";
            // 
            // tsTrangThaiES
            // 
            resources.ApplyResources(this.tsTrangThaiES, "tsTrangThaiES");
            this.tsTrangThaiES.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.tsTrangThaiES.ForeColor = System.Drawing.Color.White;
            this.tsTrangThaiES.Name = "tsTrangThaiES";
            // 
            // tsFaceServer
            // 
            resources.ApplyResources(this.tsFaceServer, "tsFaceServer");
            this.tsFaceServer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.tsFaceServer.ForeColor = System.Drawing.Color.White;
            this.tsFaceServer.Name = "tsFaceServer";
            this.tsFaceServer.Click += new System.EventHandler(this.tsFaceServer_Click);
            // 
            // tsANPRServer
            // 
            resources.ApplyResources(this.tsANPRServer, "tsANPRServer");
            this.tsANPRServer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.tsANPRServer.ForeColor = System.Drawing.Color.White;
            this.tsANPRServer.Name = "tsANPRServer";
            this.tsANPRServer.Click += new System.EventHandler(this.tsANPRServer_Click);
            // 
            // tsHeadServer
            // 
            resources.ApplyResources(this.tsHeadServer, "tsHeadServer");
            this.tsHeadServer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.tsHeadServer.ForeColor = System.Drawing.Color.White;
            this.tsHeadServer.Name = "tsHeadServer";
            this.tsHeadServer.Click += new System.EventHandler(this.tsHeadServer_Click);
            // 
            // tsSync_Server
            // 
            resources.ApplyResources(this.tsSync_Server, "tsSync_Server");
            this.tsSync_Server.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.tsSync_Server.Name = "tsSync_Server";
            this.tsSync_Server.Click += new System.EventHandler(this.tsSync_Server_Click);
            // 
            // tsCountFileChoXoa
            // 
            resources.ApplyResources(this.tsCountFileChoXoa, "tsCountFileChoXoa");
            this.tsCountFileChoXoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.tsCountFileChoXoa.ForeColor = System.Drawing.Color.White;
            this.tsCountFileChoXoa.Name = "tsCountFileChoXoa";
            // 
            // tsStatus
            // 
            resources.ApplyResources(this.tsStatus, "tsStatus");
            this.tsStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.tsStatus.ForeColor = System.Drawing.Color.White;
            this.tsStatus.Name = "tsStatus";
            this.tsStatus.Spring = true;
            this.tsStatus.DoubleClick += new System.EventHandler(this._MaxButton_Click);
            // 
            // tsDateTime
            // 
            resources.ApplyResources(this.tsDateTime, "tsDateTime");
            this.tsDateTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.tsDateTime.ForeColor = System.Drawing.Color.White;
            this.tsDateTime.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(108)))), ((int)(((byte)(182)))));
            this.tsDateTime.Name = "tsDateTime";
            // 
            // timerStatus
            // 
            this.timerStatus.Interval = 1000;
            this.timerStatus.Tick += new System.EventHandler(this.timerStatus_Tick);
            // 
            // ServerTime
            // 
            this.ServerTime.Interval = 1000;
            this.ServerTime.Tick += new System.EventHandler(this.ServerTime_Tick);
            // 
            // backgroundWorkerReloadDatabase
            // 
            this.backgroundWorkerReloadDatabase.WorkerSupportsCancellation = true;
            this.backgroundWorkerReloadDatabase.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorkerReloadDatabase_DoWork);
            this.backgroundWorkerReloadDatabase.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorkerReloadDatabase_RunWorkerCompleted);
            // 
            // databaseWorker
            // 
            this.databaseWorker.WorkerSupportsCancellation = true;
            this.databaseWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.databaseWorker_DoWork);
            // 
            // TuDongXoaDuLieuWorker
            // 
            this.TuDongXoaDuLieuWorker.WorkerSupportsCancellation = true;
            this.TuDongXoaDuLieuWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.TuDongXoaDuLieuWorker_DoWork);
            // 
            // labelNhanVien
            // 
            resources.ApplyResources(this.labelNhanVien, "labelNhanVien");
            this.labelNhanVien.BackColor = System.Drawing.Color.DarkBlue;
            this.labelNhanVien.ForeColor = System.Drawing.Color.White;
            this.labelNhanVien.Name = "labelNhanVien";
            // 
            // notifyIcon1
            // 
            resources.ApplyResources(this.notifyIcon1, "notifyIcon1");
            this.notifyIcon1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.notifyIcon1_MouseDoubleClick);
            // 
            // icbHeThong
            // 
            resources.ApplyResources(this.icbHeThong, "icbHeThong");
            this.icbHeThong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.icbHeThong.FlatAppearance.BorderSize = 0;
            this.icbHeThong.ForeColor = System.Drawing.Color.White;
            this.icbHeThong.IconChar = FontAwesome.Sharp.IconChar.Computer;
            this.icbHeThong.IconColor = System.Drawing.Color.White;
            this.icbHeThong.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.icbHeThong.IconSize = 30;
            this.icbHeThong.Name = "icbHeThong";
            this.icbHeThong.Tag = "HỆ THỐNG";
            this.icbHeThong.UseVisualStyleBackColor = false;
            this.icbHeThong.Click += new System.EventHandler(this.icbHeThong_Click);
            // 
            // panelSubMenuHeThong
            // 
            resources.ApplyResources(this.panelSubMenuHeThong, "panelSubMenuHeThong");
            this.panelSubMenuHeThong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.panelSubMenuHeThong.Controls.Add(this.icbCamSetting);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_TuyChon);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_DoiMatKhau);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_QuantriNguoiDung);
            this.panelSubMenuHeThong.Name = "panelSubMenuHeThong";
            // 
            // icbCamSetting
            // 
            resources.ApplyResources(this.icbCamSetting, "icbCamSetting");
            this.icbCamSetting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbCamSetting.FlatAppearance.BorderSize = 0;
            this.icbCamSetting.ForeColor = System.Drawing.Color.White;
            this.icbCamSetting.IconChar = FontAwesome.Sharp.IconChar.CameraRetro;
            this.icbCamSetting.IconColor = System.Drawing.Color.White;
            this.icbCamSetting.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbCamSetting.IconSize = 20;
            this.icbCamSetting.Name = "icbCamSetting";
            this.icbCamSetting.Tag = "Thiết lập camera";
            this.icbCamSetting.UseVisualStyleBackColor = false;
            this.icbCamSetting.Click += new System.EventHandler(this.icbCamSetting_Click);
            // 
            // icbHT_TuyChon
            // 
            resources.ApplyResources(this.icbHT_TuyChon, "icbHT_TuyChon");
            this.icbHT_TuyChon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbHT_TuyChon.FlatAppearance.BorderSize = 0;
            this.icbHT_TuyChon.ForeColor = System.Drawing.Color.White;
            this.icbHT_TuyChon.IconChar = FontAwesome.Sharp.IconChar.Sliders;
            this.icbHT_TuyChon.IconColor = System.Drawing.Color.White;
            this.icbHT_TuyChon.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbHT_TuyChon.IconSize = 20;
            this.icbHT_TuyChon.Name = "icbHT_TuyChon";
            this.icbHT_TuyChon.Tag = "Tùy chọn";
            this.icbHT_TuyChon.UseVisualStyleBackColor = false;
            this.icbHT_TuyChon.Click += new System.EventHandler(this.icbHT_TuyChon_Click);
            // 
            // icbHT_DoiMatKhau
            // 
            resources.ApplyResources(this.icbHT_DoiMatKhau, "icbHT_DoiMatKhau");
            this.icbHT_DoiMatKhau.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbHT_DoiMatKhau.FlatAppearance.BorderSize = 0;
            this.icbHT_DoiMatKhau.ForeColor = System.Drawing.Color.White;
            this.icbHT_DoiMatKhau.IconChar = FontAwesome.Sharp.IconChar.Key;
            this.icbHT_DoiMatKhau.IconColor = System.Drawing.Color.White;
            this.icbHT_DoiMatKhau.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbHT_DoiMatKhau.IconSize = 20;
            this.icbHT_DoiMatKhau.Name = "icbHT_DoiMatKhau";
            this.icbHT_DoiMatKhau.Tag = "Đổi mật khẩu";
            this.icbHT_DoiMatKhau.UseVisualStyleBackColor = false;
            this.icbHT_DoiMatKhau.Click += new System.EventHandler(this.icbHT_DoiMatKhau_Click);
            // 
            // icbHT_QuantriNguoiDung
            // 
            resources.ApplyResources(this.icbHT_QuantriNguoiDung, "icbHT_QuantriNguoiDung");
            this.icbHT_QuantriNguoiDung.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbHT_QuantriNguoiDung.FlatAppearance.BorderSize = 0;
            this.icbHT_QuantriNguoiDung.ForeColor = System.Drawing.Color.White;
            this.icbHT_QuantriNguoiDung.IconChar = FontAwesome.Sharp.IconChar.Users;
            this.icbHT_QuantriNguoiDung.IconColor = System.Drawing.Color.White;
            this.icbHT_QuantriNguoiDung.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbHT_QuantriNguoiDung.IconSize = 20;
            this.icbHT_QuantriNguoiDung.Name = "icbHT_QuantriNguoiDung";
            this.icbHT_QuantriNguoiDung.Tag = "Quản trị người dùng";
            this.icbHT_QuantriNguoiDung.UseVisualStyleBackColor = false;
            this.icbHT_QuantriNguoiDung.Click += new System.EventHandler(this.icbHT_QuantriNguoiDung_Click);
            // 
            // icbDuLieu
            // 
            resources.ApplyResources(this.icbDuLieu, "icbDuLieu");
            this.icbDuLieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.icbDuLieu.FlatAppearance.BorderSize = 0;
            this.icbDuLieu.ForeColor = System.Drawing.Color.White;
            this.icbDuLieu.IconChar = FontAwesome.Sharp.IconChar.TableList;
            this.icbDuLieu.IconColor = System.Drawing.Color.White;
            this.icbDuLieu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbDuLieu.IconSize = 30;
            this.icbDuLieu.Name = "icbDuLieu";
            this.icbDuLieu.Tag = "DỮ LIỆU";
            this.icbDuLieu.UseVisualStyleBackColor = false;
            this.icbDuLieu.Click += new System.EventHandler(this.icbDuLieu_Click);
            // 
            // panelSubMenuDuLieu
            // 
            resources.ApplyResources(this.panelSubMenuDuLieu, "panelSubMenuDuLieu");
            this.panelSubMenuDuLieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.panelSubMenuDuLieu.Controls.Add(this.icbDL_DSBienSoCB);
            this.panelSubMenuDuLieu.Controls.Add(this.icbDL_DSKhuonMatCB);
            this.panelSubMenuDuLieu.Controls.Add(this.icbDL_DSDiemGS);
            this.panelSubMenuDuLieu.Controls.Add(this.icbDL_DuLieuHeThong);
            this.panelSubMenuDuLieu.Name = "panelSubMenuDuLieu";
            // 
            // icbDL_DSBienSoCB
            // 
            resources.ApplyResources(this.icbDL_DSBienSoCB, "icbDL_DSBienSoCB");
            this.icbDL_DSBienSoCB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbDL_DSBienSoCB.FlatAppearance.BorderSize = 0;
            this.icbDL_DSBienSoCB.ForeColor = System.Drawing.Color.White;
            this.icbDL_DSBienSoCB.IconChar = FontAwesome.Sharp.IconChar.CarOn;
            this.icbDL_DSBienSoCB.IconColor = System.Drawing.Color.White;
            this.icbDL_DSBienSoCB.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbDL_DSBienSoCB.IconSize = 20;
            this.icbDL_DSBienSoCB.Name = "icbDL_DSBienSoCB";
            this.icbDL_DSBienSoCB.Tag = "DS b/số cảnh báo";
            this.icbDL_DSBienSoCB.UseVisualStyleBackColor = false;
            this.icbDL_DSBienSoCB.Click += new System.EventHandler(this.icbDL_DSBienSoCB_Click);
            // 
            // icbDL_DSKhuonMatCB
            // 
            resources.ApplyResources(this.icbDL_DSKhuonMatCB, "icbDL_DSKhuonMatCB");
            this.icbDL_DSKhuonMatCB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbDL_DSKhuonMatCB.FlatAppearance.BorderSize = 0;
            this.icbDL_DSKhuonMatCB.ForeColor = System.Drawing.Color.White;
            this.icbDL_DSKhuonMatCB.IconChar = FontAwesome.Sharp.IconChar.UserTag;
            this.icbDL_DSKhuonMatCB.IconColor = System.Drawing.Color.White;
            this.icbDL_DSKhuonMatCB.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbDL_DSKhuonMatCB.IconSize = 20;
            this.icbDL_DSKhuonMatCB.Name = "icbDL_DSKhuonMatCB";
            this.icbDL_DSKhuonMatCB.Tag = "DS k/mặt cảnh báo";
            this.icbDL_DSKhuonMatCB.UseVisualStyleBackColor = false;
            this.icbDL_DSKhuonMatCB.Click += new System.EventHandler(this.icbDL_DSKhuonMatCB_Click);
            // 
            // icbDL_DSDiemGS
            // 
            resources.ApplyResources(this.icbDL_DSDiemGS, "icbDL_DSDiemGS");
            this.icbDL_DSDiemGS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbDL_DSDiemGS.FlatAppearance.BorderSize = 0;
            this.icbDL_DSDiemGS.ForeColor = System.Drawing.Color.White;
            this.icbDL_DSDiemGS.IconChar = FontAwesome.Sharp.IconChar.LocationDot;
            this.icbDL_DSDiemGS.IconColor = System.Drawing.Color.White;
            this.icbDL_DSDiemGS.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbDL_DSDiemGS.IconSize = 20;
            this.icbDL_DSDiemGS.Name = "icbDL_DSDiemGS";
            this.icbDL_DSDiemGS.Tag = "DS điểm giám sát";
            this.icbDL_DSDiemGS.UseVisualStyleBackColor = false;
            this.icbDL_DSDiemGS.Click += new System.EventHandler(this.icbDL_DSDiemGS_Click);
            // 
            // icbDL_DuLieuHeThong
            // 
            resources.ApplyResources(this.icbDL_DuLieuHeThong, "icbDL_DuLieuHeThong");
            this.icbDL_DuLieuHeThong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbDL_DuLieuHeThong.FlatAppearance.BorderSize = 0;
            this.icbDL_DuLieuHeThong.ForeColor = System.Drawing.Color.White;
            this.icbDL_DuLieuHeThong.IconChar = FontAwesome.Sharp.IconChar.Gear;
            this.icbDL_DuLieuHeThong.IconColor = System.Drawing.Color.White;
            this.icbDL_DuLieuHeThong.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbDL_DuLieuHeThong.IconSize = 20;
            this.icbDL_DuLieuHeThong.Name = "icbDL_DuLieuHeThong";
            this.icbDL_DuLieuHeThong.Tag = "Dữ liệu hệ thống";
            this.icbDL_DuLieuHeThong.UseVisualStyleBackColor = false;
            this.icbDL_DuLieuHeThong.Click += new System.EventHandler(this.icbDL_DuLieuHeThong_Click);
            // 
            // icbTroGiup
            // 
            resources.ApplyResources(this.icbTroGiup, "icbTroGiup");
            this.icbTroGiup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.icbTroGiup.FlatAppearance.BorderSize = 0;
            this.icbTroGiup.ForeColor = System.Drawing.Color.White;
            this.icbTroGiup.IconChar = FontAwesome.Sharp.IconChar.Headset;
            this.icbTroGiup.IconColor = System.Drawing.Color.White;
            this.icbTroGiup.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbTroGiup.IconSize = 30;
            this.icbTroGiup.Name = "icbTroGiup";
            this.icbTroGiup.Tag = "TRỢ GIÚP";
            this.icbTroGiup.UseVisualStyleBackColor = false;
            this.icbTroGiup.Click += new System.EventHandler(this.icbTroGiup_Click);
            // 
            // panelSubMenuTroGiup
            // 
            resources.ApplyResources(this.panelSubMenuTroGiup, "panelSubMenuTroGiup");
            this.panelSubMenuTroGiup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.panelSubMenuTroGiup.Controls.Add(this.icTestCauHinh);
            this.panelSubMenuTroGiup.Controls.Add(this.icbTG_GioiThieu);
            this.panelSubMenuTroGiup.Controls.Add(this.icbTG_NgonNgu);
            this.panelSubMenuTroGiup.Controls.Add(this.icbTG_HoTroOnline);
            this.panelSubMenuTroGiup.Controls.Add(this.icbTG_HDSD);
            this.panelSubMenuTroGiup.Name = "panelSubMenuTroGiup";
            // 
            // icTestCauHinh
            // 
            resources.ApplyResources(this.icTestCauHinh, "icTestCauHinh");
            this.icTestCauHinh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icTestCauHinh.FlatAppearance.BorderSize = 0;
            this.icTestCauHinh.ForeColor = System.Drawing.Color.White;
            this.icTestCauHinh.IconChar = FontAwesome.Sharp.IconChar.Server;
            this.icTestCauHinh.IconColor = System.Drawing.Color.White;
            this.icTestCauHinh.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icTestCauHinh.IconSize = 20;
            this.icTestCauHinh.Name = "icTestCauHinh";
            this.icTestCauHinh.Tag = "Cấu hình hàng loạt";
            this.icTestCauHinh.UseVisualStyleBackColor = false;
            this.icTestCauHinh.Click += new System.EventHandler(this.icTestCauHinh_Click);
            // 
            // icbTG_GioiThieu
            // 
            resources.ApplyResources(this.icbTG_GioiThieu, "icbTG_GioiThieu");
            this.icbTG_GioiThieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbTG_GioiThieu.FlatAppearance.BorderSize = 0;
            this.icbTG_GioiThieu.ForeColor = System.Drawing.Color.White;
            this.icbTG_GioiThieu.IconChar = FontAwesome.Sharp.IconChar.Comment;
            this.icbTG_GioiThieu.IconColor = System.Drawing.Color.White;
            this.icbTG_GioiThieu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbTG_GioiThieu.IconSize = 20;
            this.icbTG_GioiThieu.Name = "icbTG_GioiThieu";
            this.icbTG_GioiThieu.Tag = "Giới thiệu";
            this.icbTG_GioiThieu.UseVisualStyleBackColor = false;
            this.icbTG_GioiThieu.Click += new System.EventHandler(this.icbTG_GioiThieu_Click);
            // 
            // icbTG_NgonNgu
            // 
            resources.ApplyResources(this.icbTG_NgonNgu, "icbTG_NgonNgu");
            this.icbTG_NgonNgu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbTG_NgonNgu.FlatAppearance.BorderSize = 0;
            this.icbTG_NgonNgu.ForeColor = System.Drawing.Color.White;
            this.icbTG_NgonNgu.IconChar = FontAwesome.Sharp.IconChar.Language;
            this.icbTG_NgonNgu.IconColor = System.Drawing.Color.White;
            this.icbTG_NgonNgu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbTG_NgonNgu.IconSize = 20;
            this.icbTG_NgonNgu.Name = "icbTG_NgonNgu";
            this.icbTG_NgonNgu.Tag = "English";
            this.icbTG_NgonNgu.UseVisualStyleBackColor = false;
            this.icbTG_NgonNgu.Click += new System.EventHandler(this.icbTG_NgonNgu_Click);
            // 
            // icbTG_HoTroOnline
            // 
            resources.ApplyResources(this.icbTG_HoTroOnline, "icbTG_HoTroOnline");
            this.icbTG_HoTroOnline.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbTG_HoTroOnline.FlatAppearance.BorderSize = 0;
            this.icbTG_HoTroOnline.ForeColor = System.Drawing.Color.White;
            this.icbTG_HoTroOnline.IconChar = FontAwesome.Sharp.IconChar.PhoneSquare;
            this.icbTG_HoTroOnline.IconColor = System.Drawing.Color.White;
            this.icbTG_HoTroOnline.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbTG_HoTroOnline.IconSize = 20;
            this.icbTG_HoTroOnline.Name = "icbTG_HoTroOnline";
            this.icbTG_HoTroOnline.Tag = "Hỗ trợ online";
            this.icbTG_HoTroOnline.UseVisualStyleBackColor = false;
            this.icbTG_HoTroOnline.Click += new System.EventHandler(this.icbTG_HoTroOnline_Click);
            // 
            // icbTG_HDSD
            // 
            resources.ApplyResources(this.icbTG_HDSD, "icbTG_HDSD");
            this.icbTG_HDSD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbTG_HDSD.FlatAppearance.BorderSize = 0;
            this.icbTG_HDSD.ForeColor = System.Drawing.Color.White;
            this.icbTG_HDSD.IconChar = FontAwesome.Sharp.IconChar.File;
            this.icbTG_HDSD.IconColor = System.Drawing.Color.White;
            this.icbTG_HDSD.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbTG_HDSD.IconSize = 20;
            this.icbTG_HDSD.Name = "icbTG_HDSD";
            this.icbTG_HDSD.Tag = "Hướng dẫn sử dụng";
            this.icbTG_HDSD.UseVisualStyleBackColor = false;
            this.icbTG_HDSD.Click += new System.EventHandler(this.icbTG_HDSD_Click);
            // 
            // icbNon
            // 
            resources.ApplyResources(this.icbNon, "icbNon");
            this.icbNon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.icbNon.FlatAppearance.BorderSize = 0;
            this.icbNon.ForeColor = System.Drawing.Color.White;
            this.icbNon.IconChar = FontAwesome.Sharp.IconChar.None;
            this.icbNon.IconColor = System.Drawing.Color.White;
            this.icbNon.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbNon.IconSize = 30;
            this.icbNon.Name = "icbNon";
            this.icbNon.Tag = "";
            this.icbNon.UseVisualStyleBackColor = false;
            // 
            // icbThoat
            // 
            resources.ApplyResources(this.icbThoat, "icbThoat");
            this.icbThoat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.icbThoat.FlatAppearance.BorderSize = 0;
            this.icbThoat.ForeColor = System.Drawing.Color.White;
            this.icbThoat.IconChar = FontAwesome.Sharp.IconChar.PowerOff;
            this.icbThoat.IconColor = System.Drawing.Color.White;
            this.icbThoat.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbThoat.IconSize = 40;
            this.icbThoat.Name = "icbThoat";
            this.icbThoat.Tag = " THOÁT";
            this.icbThoat.UseVisualStyleBackColor = false;
            this.icbThoat.Click += new System.EventHandler(this.icbThoat_Click);
            // 
            // icbDangXuat
            // 
            resources.ApplyResources(this.icbDangXuat, "icbDangXuat");
            this.icbDangXuat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.icbDangXuat.FlatAppearance.BorderSize = 0;
            this.icbDangXuat.ForeColor = System.Drawing.Color.White;
            this.icbDangXuat.IconChar = FontAwesome.Sharp.IconChar.SignOutAlt;
            this.icbDangXuat.IconColor = System.Drawing.Color.White;
            this.icbDangXuat.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbDangXuat.IconSize = 30;
            this.icbDangXuat.Name = "icbDangXuat";
            this.icbDangXuat.Tag = "ĐĂNG XUẤT";
            this.icbDangXuat.UseVisualStyleBackColor = false;
            this.icbDangXuat.Click += new System.EventHandler(this.icbDangXuat_Click);
            // 
            // icbDangNhap
            // 
            resources.ApplyResources(this.icbDangNhap, "icbDangNhap");
            this.icbDangNhap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.icbDangNhap.FlatAppearance.BorderSize = 0;
            this.icbDangNhap.ForeColor = System.Drawing.Color.White;
            this.icbDangNhap.IconChar = FontAwesome.Sharp.IconChar.RightToBracket;
            this.icbDangNhap.IconColor = System.Drawing.Color.White;
            this.icbDangNhap.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbDangNhap.IconSize = 30;
            this.icbDangNhap.Name = "icbDangNhap";
            this.icbDangNhap.Tag = "ĐĂNG NHẬP";
            this.icbDangNhap.UseVisualStyleBackColor = false;
            this.icbDangNhap.Click += new System.EventHandler(this.icbDangNhap_Click);
            // 
            // panelDangNhap
            // 
            resources.ApplyResources(this.panelDangNhap, "panelDangNhap");
            this.panelDangNhap.Controls.Add(this.lblUserName);
            this.panelDangNhap.Name = "panelDangNhap";
            // 
            // lblUserName
            // 
            resources.ApplyResources(this.lblUserName, "lblUserName");
            this.lblUserName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Tag = "Chưa đăng nhập";
            // 
            // panelMenu
            // 
            resources.ApplyResources(this.panelMenu, "panelMenu");
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.panelMenu.Controls.Add(this.panelSubMenuTroGiup);
            this.panelMenu.Controls.Add(this.icbTroGiup);
            this.panelMenu.Controls.Add(this.panelSubMenuBaoCao);
            this.panelMenu.Controls.Add(this.icbBaoCao);
            this.panelMenu.Controls.Add(this.panelDangNhap);
            this.panelMenu.Controls.Add(this.icbDangNhap);
            this.panelMenu.Controls.Add(this.icbDangXuat);
            this.panelMenu.Controls.Add(this.icbThoat);
            this.panelMenu.Controls.Add(this.icbNon);
            this.panelMenu.Controls.Add(this.panelSubMenuDuLieu);
            this.panelMenu.Controls.Add(this.icbDuLieu);
            this.panelMenu.Controls.Add(this.panelSubMenuHeThong);
            this.panelMenu.Controls.Add(this.icbHeThong);
            this.panelMenu.Controls.Add(this.panel1);
            this.panelMenu.Name = "panelMenu";
            // 
            // panelSubMenuBaoCao
            // 
            resources.ApplyResources(this.panelSubMenuBaoCao, "panelSubMenuBaoCao");
            this.panelSubMenuBaoCao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.panelSubMenuBaoCao.Controls.Add(this.icbBanDoSo);
            this.panelSubMenuBaoCao.Controls.Add(this.icbANSuKien);
            this.panelSubMenuBaoCao.Controls.Add(this.icbKMSuKien);
            this.panelSubMenuBaoCao.Controls.Add(this.icbThongKeBS);
            this.panelSubMenuBaoCao.Controls.Add(this.icbBSAnh);
            this.panelSubMenuBaoCao.Controls.Add(this.icbBSSuKien);
            this.panelSubMenuBaoCao.Name = "panelSubMenuBaoCao";
            // 
            // icbBanDoSo
            // 
            resources.ApplyResources(this.icbBanDoSo, "icbBanDoSo");
            this.icbBanDoSo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbBanDoSo.FlatAppearance.BorderSize = 0;
            this.icbBanDoSo.ForeColor = System.Drawing.Color.White;
            this.icbBanDoSo.IconChar = FontAwesome.Sharp.IconChar.Map;
            this.icbBanDoSo.IconColor = System.Drawing.Color.White;
            this.icbBanDoSo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBanDoSo.IconSize = 20;
            this.icbBanDoSo.Name = "icbBanDoSo";
            this.icbBanDoSo.Tag = "Bản đồ số";
            this.icbBanDoSo.UseVisualStyleBackColor = false;
            this.icbBanDoSo.Click += new System.EventHandler(this.icbBanDoSo_Click);
            // 
            // icbANSuKien
            // 
            resources.ApplyResources(this.icbANSuKien, "icbANSuKien");
            this.icbANSuKien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbANSuKien.FlatAppearance.BorderSize = 0;
            this.icbANSuKien.ForeColor = System.Drawing.Color.White;
            this.icbANSuKien.IconChar = FontAwesome.Sharp.IconChar.PeopleGroup;
            this.icbANSuKien.IconColor = System.Drawing.Color.White;
            this.icbANSuKien.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbANSuKien.IconSize = 20;
            this.icbANSuKien.Name = "icbANSuKien";
            this.icbANSuKien.Tag = "Báo cáo an ninh";
            this.icbANSuKien.UseVisualStyleBackColor = false;
            this.icbANSuKien.Click += new System.EventHandler(this.icbANSuKien_Click);
            // 
            // icbKMSuKien
            // 
            resources.ApplyResources(this.icbKMSuKien, "icbKMSuKien");
            this.icbKMSuKien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbKMSuKien.FlatAppearance.BorderSize = 0;
            this.icbKMSuKien.ForeColor = System.Drawing.Color.White;
            this.icbKMSuKien.IconChar = FontAwesome.Sharp.IconChar.FaceGrinWink;
            this.icbKMSuKien.IconColor = System.Drawing.Color.White;
            this.icbKMSuKien.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbKMSuKien.IconSize = 20;
            this.icbKMSuKien.Name = "icbKMSuKien";
            this.icbKMSuKien.Tag = "Báo cáo khuôn mặt";
            this.icbKMSuKien.UseVisualStyleBackColor = false;
            this.icbKMSuKien.Click += new System.EventHandler(this.icbKMSuKien_Click);
            // 
            // icbThongKeBS
            // 
            resources.ApplyResources(this.icbThongKeBS, "icbThongKeBS");
            this.icbThongKeBS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbThongKeBS.FlatAppearance.BorderSize = 0;
            this.icbThongKeBS.ForeColor = System.Drawing.Color.White;
            this.icbThongKeBS.IconChar = FontAwesome.Sharp.IconChar.ChartArea;
            this.icbThongKeBS.IconColor = System.Drawing.Color.White;
            this.icbThongKeBS.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbThongKeBS.IconSize = 20;
            this.icbThongKeBS.Name = "icbThongKeBS";
            this.icbThongKeBS.Tag = "Thống kê";
            this.icbThongKeBS.UseVisualStyleBackColor = false;
            this.icbThongKeBS.Click += new System.EventHandler(this.icbThongKeBS_Click);
            // 
            // icbBSAnh
            // 
            resources.ApplyResources(this.icbBSAnh, "icbBSAnh");
            this.icbBSAnh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbBSAnh.FlatAppearance.BorderSize = 0;
            this.icbBSAnh.ForeColor = System.Drawing.Color.White;
            this.icbBSAnh.IconChar = FontAwesome.Sharp.IconChar.Images;
            this.icbBSAnh.IconColor = System.Drawing.Color.White;
            this.icbBSAnh.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBSAnh.IconSize = 20;
            this.icbBSAnh.Name = "icbBSAnh";
            this.icbBSAnh.Tag = "Báo cáo ảnh biển số";
            this.icbBSAnh.UseVisualStyleBackColor = false;
            this.icbBSAnh.Click += new System.EventHandler(this.icbBSAnh_Click);
            // 
            // icbBSSuKien
            // 
            resources.ApplyResources(this.icbBSSuKien, "icbBSSuKien");
            this.icbBSSuKien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbBSSuKien.FlatAppearance.BorderSize = 0;
            this.icbBSSuKien.ForeColor = System.Drawing.Color.White;
            this.icbBSSuKien.IconChar = FontAwesome.Sharp.IconChar.Car;
            this.icbBSSuKien.IconColor = System.Drawing.Color.White;
            this.icbBSSuKien.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBSSuKien.IconSize = 20;
            this.icbBSSuKien.Name = "icbBSSuKien";
            this.icbBSSuKien.Tag = "Báo cáo biển số";
            this.icbBSSuKien.UseVisualStyleBackColor = false;
            this.icbBSSuKien.Click += new System.EventHandler(this.icbBSSuKien_Click);
            // 
            // icbBaoCao
            // 
            resources.ApplyResources(this.icbBaoCao, "icbBaoCao");
            this.icbBaoCao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.icbBaoCao.FlatAppearance.BorderSize = 0;
            this.icbBaoCao.ForeColor = System.Drawing.Color.White;
            this.icbBaoCao.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlassChart;
            this.icbBaoCao.IconColor = System.Drawing.Color.White;
            this.icbBaoCao.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBaoCao.IconSize = 30;
            this.icbBaoCao.Name = "icbBaoCao";
            this.icbBaoCao.Tag = "REPORT";
            this.icbBaoCao.UseVisualStyleBackColor = false;
            this.icbBaoCao.Click += new System.EventHandler(this.icbBaoCao_Click);
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.Add(this.labelWelcome);
            this.panel1.Name = "panel1";
            // 
            // labelWelcome
            // 
            resources.ApplyResources(this.labelWelcome, "labelWelcome");
            this.labelWelcome.BackColor = System.Drawing.Color.White;
            this.labelWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.labelWelcome.Name = "labelWelcome";
            // 
            // iconCurrentChildForm
            // 
            resources.ApplyResources(this.iconCurrentChildForm, "iconCurrentChildForm");
            this.iconCurrentChildForm.BackColor = System.Drawing.Color.Transparent;
            this.iconCurrentChildForm.IconChar = FontAwesome.Sharp.IconChar.HomeLg;
            this.iconCurrentChildForm.IconColor = System.Drawing.Color.White;
            this.iconCurrentChildForm.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconCurrentChildForm.IconSize = 25;
            this.iconCurrentChildForm.Name = "iconCurrentChildForm";
            this.iconCurrentChildForm.TabStop = false;
            // 
            // labelTitleChildForm
            // 
            resources.ApplyResources(this.labelTitleChildForm, "labelTitleChildForm");
            this.labelTitleChildForm.ForeColor = System.Drawing.Color.White;
            this.labelTitleChildForm.Name = "labelTitleChildForm";
            // 
            // lblRuningMode
            // 
            resources.ApplyResources(this.lblRuningMode, "lblRuningMode");
            this.lblRuningMode.BackColor = System.Drawing.Color.Transparent;
            this.lblRuningMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblRuningMode.ForeColor = System.Drawing.Color.White;
            this.lblRuningMode.Name = "lblRuningMode";
            // 
            // btnMenu
            // 
            resources.ApplyResources(this.btnMenu, "btnMenu");
            this.btnMenu.FlatAppearance.BorderSize = 0;
            this.btnMenu.IconChar = FontAwesome.Sharp.IconChar.Navicon;
            this.btnMenu.IconColor = System.Drawing.Color.WhiteSmoke;
            this.btnMenu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnMenu.IconSize = 24;
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.UseVisualStyleBackColor = true;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // lblVach
            // 
            resources.ApplyResources(this.lblVach, "lblVach");
            this.lblVach.BackColor = System.Drawing.Color.Transparent;
            this.lblVach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblVach.ForeColor = System.Drawing.Color.White;
            this.lblVach.Name = "lblVach";
            // 
            // chkHienThiAnh
            // 
            resources.ApplyResources(this.chkHienThiAnh, "chkHienThiAnh");
            this.chkHienThiAnh.Checked = true;
            this.chkHienThiAnh.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHienThiAnh.Name = "chkHienThiAnh";
            this.chkHienThiAnh.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            resources.ApplyResources(this.menuStrip1, "menuStrip1");
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.msSystem,
            this.msData,
            this.msReport,
            this.msHelp});
            this.menuStrip1.Name = "menuStrip1";
            // 
            // msSystem
            // 
            resources.ApplyResources(this.msSystem, "msSystem");
            this.msSystem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miOperator,
            this.miChangePassword,
            this.toolStripSeparator1,
            this.miLogin,
            this.miLogout,
            this.toolStripSeparator2,
            this.miConfiguration,
            this.miOption,
            this.toolStripSeparator4,
            this.miExit});
            this.msSystem.Image = global::STM_AnNinh.Properties.Resources.Setting;
            this.msSystem.Name = "msSystem";
            // 
            // miOperator
            // 
            resources.ApplyResources(this.miOperator, "miOperator");
            this.miOperator.Name = "miOperator";
            this.miOperator.Click += new System.EventHandler(this.miOperator_Click);
            // 
            // miChangePassword
            // 
            resources.ApplyResources(this.miChangePassword, "miChangePassword");
            this.miChangePassword.Name = "miChangePassword";
            this.miChangePassword.Click += new System.EventHandler(this.miChangePassword_Click);
            // 
            // toolStripSeparator1
            // 
            resources.ApplyResources(this.toolStripSeparator1, "toolStripSeparator1");
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            // 
            // miLogin
            // 
            resources.ApplyResources(this.miLogin, "miLogin");
            this.miLogin.Name = "miLogin";
            this.miLogin.Click += new System.EventHandler(this.miLogin_Click);
            // 
            // miLogout
            // 
            resources.ApplyResources(this.miLogout, "miLogout");
            this.miLogout.Name = "miLogout";
            this.miLogout.Click += new System.EventHandler(this.miLogout_Click);
            // 
            // toolStripSeparator2
            // 
            resources.ApplyResources(this.toolStripSeparator2, "toolStripSeparator2");
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            // 
            // miConfiguration
            // 
            resources.ApplyResources(this.miConfiguration, "miConfiguration");
            this.miConfiguration.Name = "miConfiguration";
            this.miConfiguration.Click += new System.EventHandler(this.miConfiguration_Click);
            // 
            // miOption
            // 
            resources.ApplyResources(this.miOption, "miOption");
            this.miOption.Name = "miOption";
            this.miOption.Click += new System.EventHandler(this.miOption_Click);
            // 
            // toolStripSeparator4
            // 
            resources.ApplyResources(this.toolStripSeparator4, "toolStripSeparator4");
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            // 
            // miExit
            // 
            resources.ApplyResources(this.miExit, "miExit");
            this.miExit.Name = "miExit";
            this.miExit.Click += new System.EventHandler(this.miExit_Click);
            // 
            // msData
            // 
            resources.ApplyResources(this.msData, "msData");
            this.msData.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miDuLieuHeThong,
            this.miDSKhuonMatCanhBao,
            this.miDSBienSoCanhBao,
            this.danhSáchĐiểmGSToolStripMenuItem});
            this.msData.Name = "msData";
            // 
            // miDuLieuHeThong
            // 
            resources.ApplyResources(this.miDuLieuHeThong, "miDuLieuHeThong");
            this.miDuLieuHeThong.Name = "miDuLieuHeThong";
            this.miDuLieuHeThong.Click += new System.EventHandler(this.miDuLieuHeThong_Click);
            // 
            // miDSKhuonMatCanhBao
            // 
            resources.ApplyResources(this.miDSKhuonMatCanhBao, "miDSKhuonMatCanhBao");
            this.miDSKhuonMatCanhBao.Name = "miDSKhuonMatCanhBao";
            this.miDSKhuonMatCanhBao.Click += new System.EventHandler(this.miDSKhuonMatCanhBao_Click);
            // 
            // miDSBienSoCanhBao
            // 
            resources.ApplyResources(this.miDSBienSoCanhBao, "miDSBienSoCanhBao");
            this.miDSBienSoCanhBao.Name = "miDSBienSoCanhBao";
            this.miDSBienSoCanhBao.Click += new System.EventHandler(this.miDSBienSoCanhBao_Click);
            // 
            // danhSáchĐiểmGSToolStripMenuItem
            // 
            resources.ApplyResources(this.danhSáchĐiểmGSToolStripMenuItem, "danhSáchĐiểmGSToolStripMenuItem");
            this.danhSáchĐiểmGSToolStripMenuItem.Name = "danhSáchĐiểmGSToolStripMenuItem";
            this.danhSáchĐiểmGSToolStripMenuItem.Click += new System.EventHandler(this.danhSáchĐiểmGSToolStripMenuItem_Click);
            // 
            // msReport
            // 
            resources.ApplyResources(this.msReport, "msReport");
            this.msReport.Name = "msReport";
            this.msReport.Click += new System.EventHandler(this.msReport_Click);
            // 
            // msHelp
            // 
            resources.ApplyResources(this.msHelp, "msHelp");
            this.msHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miHelp,
            this.miSupportOnline,
            this.miAbout});
            this.msHelp.Name = "msHelp";
            // 
            // miHelp
            // 
            resources.ApplyResources(this.miHelp, "miHelp");
            this.miHelp.Name = "miHelp";
            this.miHelp.Click += new System.EventHandler(this.miHelp_Click);
            // 
            // miSupportOnline
            // 
            resources.ApplyResources(this.miSupportOnline, "miSupportOnline");
            this.miSupportOnline.Name = "miSupportOnline";
            this.miSupportOnline.Click += new System.EventHandler(this.miSupportOnline_Click);
            // 
            // miAbout
            // 
            resources.ApplyResources(this.miAbout, "miAbout");
            this.miAbout.Name = "miAbout";
            this.miAbout.Click += new System.EventHandler(this.miAbout_Click);
            // 
            // panelTilebar
            // 
            resources.ApplyResources(this.panelTilebar, "panelTilebar");
            this.panelTilebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.panelTilebar.Controls.Add(this.statusStrip1);
            this.panelTilebar.Controls.Add(this._MinButton);
            this.panelTilebar.Controls.Add(this._MaxButton);
            this.panelTilebar.Controls.Add(this._CloseButton);
            this.panelTilebar.Controls.Add(this.menuStrip1);
            this.panelTilebar.Controls.Add(this.chkHienThiAnh);
            this.panelTilebar.Controls.Add(this.lblVach);
            this.panelTilebar.Controls.Add(this.btnMenu);
            this.panelTilebar.Controls.Add(this.lblRuningMode);
            this.panelTilebar.Controls.Add(this.labelTitleChildForm);
            this.panelTilebar.Controls.Add(this.iconCurrentChildForm);
            this.panelTilebar.ForeColor = System.Drawing.Color.White;
            this.panelTilebar.Name = "panelTilebar";
            this.panelTilebar.DoubleClick += new System.EventHandler(this._MaxButton_Click);
            // 
            // _MinButton
            // 
            resources.ApplyResources(this._MinButton, "_MinButton");
            this._MinButton.BZBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this._MinButton.DisplayText = "_";
            this._MinButton.ForeColor = System.Drawing.Color.White;
            this._MinButton.MouseClickColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this._MinButton.MouseHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(140)))));
            this._MinButton.Name = "_MinButton";
            this._MinButton.TextLocation_X = 6;
            this._MinButton.TextLocation_Y = -20;
            this._MinButton.UseVisualStyleBackColor = true;
            // 
            // _MaxButton
            // 
            resources.ApplyResources(this._MaxButton, "_MaxButton");
            this._MaxButton.BZBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this._MaxButton.CFormState = STM_AnNinh.MinMaxButton.CustomFormState.Normal;
            this._MaxButton.DisplayText = "_";
            this._MaxButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Yellow;
            this._MaxButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this._MaxButton.ForeColor = System.Drawing.Color.White;
            this._MaxButton.MouseClickColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(20)))), ((int)(((byte)(60)))));
            this._MaxButton.MouseHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(80)))), ((int)(((byte)(180)))));
            this._MaxButton.Name = "_MaxButton";
            this._MaxButton.TextLocation_X = 11;
            this._MaxButton.TextLocation_Y = 8;
            this._MaxButton.UseVisualStyleBackColor = true;
            // 
            // _CloseButton
            // 
            resources.ApplyResources(this._CloseButton, "_CloseButton");
            this._CloseButton.BZBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this._CloseButton.DisplayText = "X";
            this._CloseButton.ForeColor = System.Drawing.Color.White;
            this._CloseButton.MouseClickColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._CloseButton.MouseHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(80)))), ((int)(((byte)(180)))));
            this._CloseButton.Name = "_CloseButton";
            this._CloseButton.TextLocation_X = 10;
            this._CloseButton.TextLocation_Y = 4;
            this._CloseButton.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.Name = "panel3";
            // 
            // labelCamera
            // 
            resources.ApplyResources(this.labelCamera, "labelCamera");
            this.labelCamera.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.labelCamera.ForeColor = System.Drawing.Color.White;
            this.labelCamera.Name = "labelCamera";
            this.labelCamera.Click += new System.EventHandler(this.labelCamera_Click);
            // 
            // tableLayoutPanelTong
            // 
            resources.ApplyResources(this.tableLayoutPanelTong, "tableLayoutPanelTong");
            this.tableLayoutPanelTong.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanelTong.Controls.Add(this.tableLayoutPanelDanhSach, 1, 1);
            this.tableLayoutPanelTong.Controls.Add(this.tableLayoutPanel1, 1, 0);
            this.tableLayoutPanelTong.Controls.Add(this.panel6, 0, 0);
            this.tableLayoutPanelTong.Name = "tableLayoutPanelTong";
            // 
            // tableLayoutPanelDanhSach
            // 
            resources.ApplyResources(this.tableLayoutPanelDanhSach, "tableLayoutPanelDanhSach");
            this.tableLayoutPanelDanhSach.Controls.Add(this.labelVungCam, 4, 0);
            this.tableLayoutPanelDanhSach.Controls.Add(this.panel5, 2, 0);
            this.tableLayoutPanelDanhSach.Controls.Add(this.flpDSKhuonMat, 1, 0);
            this.tableLayoutPanelDanhSach.Controls.Add(this.panel4, 0, 0);
            this.tableLayoutPanelDanhSach.Controls.Add(this.flpDSDamDongVungCam, 5, 0);
            this.tableLayoutPanelDanhSach.Controls.Add(this.flpDSBienSo, 3, 0);
            this.tableLayoutPanelDanhSach.Name = "tableLayoutPanelDanhSach";
            // 
            // labelVungCam
            // 
            resources.ApplyResources(this.labelVungCam, "labelVungCam");
            this.labelVungCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.labelVungCam.ForeColor = System.Drawing.Color.White;
            this.labelVungCam.Name = "labelVungCam";
            // 
            // panel5
            // 
            resources.ApplyResources(this.panel5, "panel5");
            this.panel5.BackColor = System.Drawing.Color.DarkBlue;
            this.panel5.Controls.Add(this.lblBienSo);
            this.panel5.Name = "panel5";
            // 
            // lblBienSo
            // 
            resources.ApplyResources(this.lblBienSo, "lblBienSo");
            this.lblBienSo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.lblBienSo.ForeColor = System.Drawing.Color.White;
            this.lblBienSo.Name = "lblBienSo";
            // 
            // flpDSKhuonMat
            // 
            resources.ApplyResources(this.flpDSKhuonMat, "flpDSKhuonMat");
            this.flpDSKhuonMat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpDSKhuonMat.Name = "flpDSKhuonMat";
            // 
            // panel4
            // 
            resources.ApplyResources(this.panel4, "panel4");
            this.panel4.Controls.Add(this.chkGomNhomKhac);
            this.panel4.Controls.Add(this.labelKhuonMat);
            this.panel4.Name = "panel4";
            // 
            // chkGomNhomKhac
            // 
            resources.ApplyResources(this.chkGomNhomKhac, "chkGomNhomKhac");
            this.chkGomNhomKhac.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.chkGomNhomKhac.Checked = true;
            this.chkGomNhomKhac.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkGomNhomKhac.ForeColor = System.Drawing.Color.White;
            this.chkGomNhomKhac.Name = "chkGomNhomKhac";
            this.chkGomNhomKhac.UseVisualStyleBackColor = false;
            this.chkGomNhomKhac.CheckedChanged += new System.EventHandler(this.chkGomNhomKhac_CheckedChanged);
            // 
            // labelKhuonMat
            // 
            resources.ApplyResources(this.labelKhuonMat, "labelKhuonMat");
            this.labelKhuonMat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.labelKhuonMat.ForeColor = System.Drawing.Color.White;
            this.labelKhuonMat.Name = "labelKhuonMat";
            // 
            // flpDSDamDongVungCam
            // 
            resources.ApplyResources(this.flpDSDamDongVungCam, "flpDSDamDongVungCam");
            this.flpDSDamDongVungCam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpDSDamDongVungCam.Name = "flpDSDamDongVungCam";
            // 
            // flpDSBienSo
            // 
            resources.ApplyResources(this.flpDSBienSo, "flpDSBienSo");
            this.flpDSBienSo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpDSBienSo.Name = "flpDSBienSo";
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.Controls.Add(this.flpDSTrungKhop, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // flpDSTrungKhop
            // 
            resources.ApplyResources(this.flpDSTrungKhop, "flpDSTrungKhop");
            this.flpDSTrungKhop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpDSTrungKhop.Name = "flpDSTrungKhop";
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Controls.Add(this.chkGomNhomGiong);
            this.panel2.Controls.Add(this.labelCanhBao);
            this.panel2.Name = "panel2";
            // 
            // chkGomNhomGiong
            // 
            resources.ApplyResources(this.chkGomNhomGiong, "chkGomNhomGiong");
            this.chkGomNhomGiong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.chkGomNhomGiong.Checked = true;
            this.chkGomNhomGiong.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkGomNhomGiong.ForeColor = System.Drawing.Color.White;
            this.chkGomNhomGiong.Name = "chkGomNhomGiong";
            this.chkGomNhomGiong.UseVisualStyleBackColor = false;
            this.chkGomNhomGiong.CheckedChanged += new System.EventHandler(this.chkGomNhomGiong_CheckedChanged);
            // 
            // labelCanhBao
            // 
            resources.ApplyResources(this.labelCanhBao, "labelCanhBao");
            this.labelCanhBao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.labelCanhBao.ForeColor = System.Drawing.Color.White;
            this.labelCanhBao.Name = "labelCanhBao";
            // 
            // panel6
            // 
            resources.ApplyResources(this.panel6, "panel6");
            this.panel6.Controls.Add(this.panel7);
            this.panel6.Controls.Add(this.label1);
            this.panel6.Name = "panel6";
            this.tableLayoutPanelTong.SetRowSpan(this.panel6, 2);
            // 
            // panel7
            // 
            resources.ApplyResources(this.panel7, "panel7");
            this.panel7.Controls.Add(this.tableLLayoutPanelCam);
            this.panel7.Name = "panel7";
            // 
            // tableLLayoutPanelCam
            // 
            resources.ApplyResources(this.tableLLayoutPanelCam, "tableLLayoutPanelCam");
            this.tableLLayoutPanelCam.BackColor = System.Drawing.SystemColors.Control;
            this.tableLLayoutPanelCam.Controls.Add(this.panelCam11, 1, 4);
            this.tableLLayoutPanelCam.Controls.Add(this.panelCam10, 1, 3);
            this.tableLLayoutPanelCam.Controls.Add(this.panelCam9, 1, 2);
            this.tableLLayoutPanelCam.Controls.Add(this.panelCam8, 1, 1);
            this.tableLLayoutPanelCam.Controls.Add(this.panelCam7, 1, 0);
            this.tableLLayoutPanelCam.Controls.Add(this.panelCam4, 0, 3);
            this.tableLLayoutPanelCam.Controls.Add(this.panelCam1, 0, 0);
            this.tableLLayoutPanelCam.Controls.Add(this.panelCam3, 0, 2);
            this.tableLLayoutPanelCam.Controls.Add(this.panelCam2, 0, 1);
            this.tableLLayoutPanelCam.Controls.Add(this.panelCam5, 0, 4);
            this.tableLLayoutPanelCam.Controls.Add(this.panelCam6, 0, 5);
            this.tableLLayoutPanelCam.Controls.Add(this.panelCam12, 1, 5);
            this.tableLLayoutPanelCam.Name = "tableLLayoutPanelCam";
            // 
            // panelCam11
            // 
            resources.ApplyResources(this.panelCam11, "panelCam11");
            this.panelCam11.Name = "panelCam11";
            // 
            // panelCam10
            // 
            resources.ApplyResources(this.panelCam10, "panelCam10");
            this.panelCam10.Name = "panelCam10";
            // 
            // panelCam9
            // 
            resources.ApplyResources(this.panelCam9, "panelCam9");
            this.panelCam9.Name = "panelCam9";
            // 
            // panelCam8
            // 
            resources.ApplyResources(this.panelCam8, "panelCam8");
            this.panelCam8.Name = "panelCam8";
            // 
            // panelCam7
            // 
            resources.ApplyResources(this.panelCam7, "panelCam7");
            this.panelCam7.Name = "panelCam7";
            // 
            // panelCam4
            // 
            resources.ApplyResources(this.panelCam4, "panelCam4");
            this.panelCam4.Name = "panelCam4";
            // 
            // panelCam1
            // 
            resources.ApplyResources(this.panelCam1, "panelCam1");
            this.panelCam1.Name = "panelCam1";
            // 
            // panelCam3
            // 
            resources.ApplyResources(this.panelCam3, "panelCam3");
            this.panelCam3.Name = "panelCam3";
            // 
            // panelCam2
            // 
            resources.ApplyResources(this.panelCam2, "panelCam2");
            this.panelCam2.Name = "panelCam2";
            // 
            // panelCam5
            // 
            resources.ApplyResources(this.panelCam5, "panelCam5");
            this.panelCam5.Name = "panelCam5";
            // 
            // panelCam6
            // 
            resources.ApplyResources(this.panelCam6, "panelCam6");
            this.panelCam6.Name = "panelCam6";
            // 
            // panelCam12
            // 
            resources.ApplyResources(this.panelCam12, "panelCam12");
            this.panelCam12.Name = "panelCam12";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Name = "label1";
            // 
            // ReSyncWorker1
            // 
            this.ReSyncWorker1.WorkerSupportsCancellation = true;
            this.ReSyncWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.ReSyncWorker1_DoWork);
            // 
            // MainForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(108)))), ((int)(((byte)(182)))));
            this.Controls.Add(this.tableLayoutPanelTong);
            this.Controls.Add(this.panelTilebar);
            this.Controls.Add(this.panelMenu);
            this.DoubleBuffered = true;
            this.Name = "MainForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.panelSubMenuHeThong.ResumeLayout(false);
            this.panelSubMenuDuLieu.ResumeLayout(false);
            this.panelSubMenuTroGiup.ResumeLayout(false);
            this.panelDangNhap.ResumeLayout(false);
            this.panelMenu.ResumeLayout(false);
            this.panelSubMenuBaoCao.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iconCurrentChildForm)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panelTilebar.ResumeLayout(false);
            this.panelTilebar.PerformLayout();
            this.tableLayoutPanelTong.ResumeLayout(false);
            this.tableLayoutPanelDanhSach.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.tableLLayoutPanelCam.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tsStatus;
        private System.Windows.Forms.ToolStripStatusLabel tsDateTime;
        private System.Windows.Forms.Timer timerStatus;
        private System.Windows.Forms.ToolStripStatusLabel tsMainDatabaseStatus;
        private System.Windows.Forms.Timer ServerTime;
        private System.ComponentModel.BackgroundWorker backgroundWorkerReloadDatabase;
        private System.ComponentModel.BackgroundWorker databaseWorker;
        private System.Windows.Forms.ToolStripStatusLabel tsCountFileChoXoa;
        private System.ComponentModel.BackgroundWorker TuDongXoaDuLieuWorker;
        private System.Windows.Forms.Label labelNhanVien;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.ToolStripStatusLabel tsFaceServer;
        private System.Windows.Forms.ToolStripStatusLabel tsANPRServer;
        private System.Windows.Forms.ToolStripStatusLabel tsHeadServer;
        private FontAwesome.Sharp.IconButton icbHeThong;
        private System.Windows.Forms.Panel panelSubMenuHeThong;
        private FontAwesome.Sharp.IconButton icbCamSetting;
        private FontAwesome.Sharp.IconButton icbHT_TuyChon;
        private FontAwesome.Sharp.IconButton icbHT_DoiMatKhau;
        private FontAwesome.Sharp.IconButton icbHT_QuantriNguoiDung;
        private FontAwesome.Sharp.IconButton icbDuLieu;
        private System.Windows.Forms.Panel panelSubMenuDuLieu;
        private FontAwesome.Sharp.IconButton icbDL_DSBienSoCB;
        private FontAwesome.Sharp.IconButton icbDL_DSKhuonMatCB;
        private FontAwesome.Sharp.IconButton icbDL_DSDiemGS;
        private FontAwesome.Sharp.IconButton icbDL_DuLieuHeThong;
        private FontAwesome.Sharp.IconButton icbTroGiup;
        private System.Windows.Forms.Panel panelSubMenuTroGiup;
        private FontAwesome.Sharp.IconButton icbTG_GioiThieu;
        private FontAwesome.Sharp.IconButton icbTG_HoTroOnline;
        private FontAwesome.Sharp.IconButton icbTG_HDSD;
        private FontAwesome.Sharp.IconButton icbNon;
        private FontAwesome.Sharp.IconButton icbThoat;
        private FontAwesome.Sharp.IconButton icbDangXuat;
        private FontAwesome.Sharp.IconButton icbDangNhap;
        private System.Windows.Forms.Panel panelDangNhap;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Panel panelMenu;
        private FontAwesome.Sharp.IconPictureBox iconCurrentChildForm;
        private System.Windows.Forms.Label labelTitleChildForm;
        private System.Windows.Forms.Label lblRuningMode;
        private FontAwesome.Sharp.IconButton btnMenu;
        private System.Windows.Forms.Label lblVach;
        private System.Windows.Forms.CheckBox chkHienThiAnh;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem msSystem;
        private System.Windows.Forms.ToolStripMenuItem miOperator;
        private System.Windows.Forms.ToolStripMenuItem miChangePassword;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem miLogin;
        private System.Windows.Forms.ToolStripMenuItem miLogout;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem miConfiguration;
        private System.Windows.Forms.ToolStripMenuItem miOption;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem miExit;
        private System.Windows.Forms.ToolStripMenuItem msData;
        private System.Windows.Forms.ToolStripMenuItem miDuLieuHeThong;
        private System.Windows.Forms.ToolStripMenuItem miDSKhuonMatCanhBao;
        private System.Windows.Forms.ToolStripMenuItem miDSBienSoCanhBao;
        private System.Windows.Forms.ToolStripMenuItem danhSáchĐiểmGSToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem msReport;
        private System.Windows.Forms.ToolStripMenuItem msHelp;
        private System.Windows.Forms.ToolStripMenuItem miHelp;
        private System.Windows.Forms.ToolStripMenuItem miSupportOnline;
        private System.Windows.Forms.ToolStripMenuItem miAbout;
        private ButtonZ _CloseButton;
        private MinMaxButton _MaxButton;
        private ButtonZ _MinButton;
        private System.Windows.Forms.Panel panelTilebar;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label labelCamera;
        private System.Windows.Forms.ToolStripStatusLabel tsTrangThaiES;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelWelcome;
        private FontAwesome.Sharp.IconButton icbTG_NgonNgu;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelTong;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelDanhSach;
        private System.Windows.Forms.Label labelVungCam;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label lblBienSo;
        private System.Windows.Forms.FlowLayoutPanel flpDSKhuonMat;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.CheckBox chkGomNhomKhac;
        private System.Windows.Forms.Label labelKhuonMat;
        private System.Windows.Forms.FlowLayoutPanel flpDSDamDongVungCam;
        private System.Windows.Forms.FlowLayoutPanel flpDSBienSo;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.FlowLayoutPanel flpDSTrungKhop;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.CheckBox chkGomNhomGiong;
        private System.Windows.Forms.Label labelCanhBao;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.TableLayoutPanel tableLLayoutPanelCam;
        private System.Windows.Forms.Panel panelCam11;
        private System.Windows.Forms.Panel panelCam10;
        private System.Windows.Forms.Panel panelCam9;
        private System.Windows.Forms.Panel panelCam8;
        private System.Windows.Forms.Panel panelCam7;
        private System.Windows.Forms.Panel panelCam4;
        private System.Windows.Forms.Panel panelCam1;
        private System.Windows.Forms.Panel panelCam3;
        private System.Windows.Forms.Panel panelCam2;
        private System.Windows.Forms.Panel panelCam5;
        private System.Windows.Forms.Label label1;
        private FontAwesome.Sharp.IconButton icTestCauHinh;
        private System.Windows.Forms.Panel panelSubMenuBaoCao;
        private FontAwesome.Sharp.IconButton icbKMSuKien;
        private FontAwesome.Sharp.IconButton icbThongKeBS;
        private FontAwesome.Sharp.IconButton icbBSAnh;
        private FontAwesome.Sharp.IconButton icbBSSuKien;
        private FontAwesome.Sharp.IconButton icbBaoCao;
        private FontAwesome.Sharp.IconButton icbANSuKien;
        private System.Windows.Forms.Panel panelCam6;
        private System.Windows.Forms.Panel panelCam12;
        private System.ComponentModel.BackgroundWorker ReSyncWorker1;
        private System.Windows.Forms.ToolStripStatusLabel tsSync_Server;
        private FontAwesome.Sharp.IconButton icbBanDoSo;
    }
}

