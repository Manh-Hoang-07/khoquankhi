using STM_AnNinh.Controls.Common;


namespace STM_AnNinh.Forms.Main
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
            this.tsCountFileChoXoa = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsDateTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.timerStatus = new System.Windows.Forms.Timer(this.components);
            this.ServerTime = new System.Windows.Forms.Timer(this.components);
            this.backgroundWorkerReloadDatabase = new System.ComponentModel.BackgroundWorker();
            this.databaseWorker = new System.ComponentModel.BackgroundWorker();
            this.TuDongXoaDuLieuWorker = new System.ComponentModel.BackgroundWorker();
            this.labelNhanVien = new System.Windows.Forms.Label();
            this.timerAdam = new System.Windows.Forms.Timer(this.components);
            this.timerLiveImage = new System.Windows.Forms.Timer(this.components);
            this.icbHeThong = new FontAwesome.Sharp.IconButton();
            this.icbTrangChu = new FontAwesome.Sharp.IconButton();
            this.panelSubMenuHeThong = new System.Windows.Forms.Panel();
            this.icbHT_KetNoiCSDL = new FontAwesome.Sharp.IconButton();
            this.icbHT_Backup = new FontAwesome.Sharp.IconButton();
            this.tsBackupWarning = new System.Windows.Forms.ToolStripStatusLabel();
            this.timerBackupWarning = new System.Windows.Forms.Timer(this.components);
            this.icbHT_MayXuLy = new FontAwesome.Sharp.IconButton();
            this.icbHT_BoIO = new FontAwesome.Sharp.IconButton();
            this.icbCamSetting = new FontAwesome.Sharp.IconButton();
            this.icbHT_TuyChon = new FontAwesome.Sharp.IconButton();
            this.icbHT_DoiMatKhau = new FontAwesome.Sharp.IconButton();
            this.icbHT_QuantriNguoiDung = new FontAwesome.Sharp.IconButton();
            this.icbHT_Roles = new FontAwesome.Sharp.IconButton();
            this.icbDuLieu = new FontAwesome.Sharp.IconButton();
            this.icbBaoCao = new FontAwesome.Sharp.IconButton();
            this.panelSubMenuBaoCao = new System.Windows.Forms.Panel();
            this.icbBC_ThongKe = new FontAwesome.Sharp.IconButton();
            this.icbHT_NhatKy = new FontAwesome.Sharp.IconButton();
            this.icbBC_Anh = new FontAwesome.Sharp.IconButton();
            this.icbBC_SuKien = new FontAwesome.Sharp.IconButton();
            this.panelSubMenuDuLieu = new System.Windows.Forms.Panel();
            this.icbDL_NguoiNhanCB = new FontAwesome.Sharp.IconButton();
            this.icbDL_DSBienSoCB = new FontAwesome.Sharp.IconButton();
            this.icbDL_DSKhuonMatCB = new FontAwesome.Sharp.IconButton();
            this.icbDL_DSDiemGS = new FontAwesome.Sharp.IconButton();
            this.icbDL_DuLieuHeThong = new FontAwesome.Sharp.IconButton();
            this.icbTroGiup = new FontAwesome.Sharp.IconButton();
            this.panelSubMenuTroGiup = new System.Windows.Forms.Panel();
            this.icbTG_GioiThieu = new FontAwesome.Sharp.IconButton();
            this.icbTG_HDSD = new FontAwesome.Sharp.IconButton();
            this.icbNon = new FontAwesome.Sharp.IconButton();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelWelcome = new System.Windows.Forms.Label();
            this.iconCurrentChildForm = new FontAwesome.Sharp.IconPictureBox();
            this.labelTitleChildForm = new System.Windows.Forms.Label();
            this.lblRuningMode = new System.Windows.Forms.Label();
            this.btnMenu = new FontAwesome.Sharp.IconButton();
            this.lblVach = new System.Windows.Forms.Label();
            this.chkHienThiAnh = new System.Windows.Forms.CheckBox();
            this.headerAccountButton = new FontAwesome.Sharp.IconButton();
            this.headerAccountMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.headerAccountName = new System.Windows.Forms.ToolStripLabel();
            this.headerAccountSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.headerLoginItem = new System.Windows.Forms.ToolStripMenuItem();
            this.headerChangePasswordItem = new System.Windows.Forms.ToolStripMenuItem();
            this.headerLogoutItem = new System.Windows.Forms.ToolStripMenuItem();
            this.headerLanguageButton = new FontAwesome.Sharp.IconButton();
            this.headerLanguageMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.headerVietnameseItem = new System.Windows.Forms.ToolStripMenuItem();
            this.headerEnglishItem = new System.Windows.Forms.ToolStripMenuItem();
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
            this.miMayXuLy = new System.Windows.Forms.ToolStripMenuItem();
            this.miKetNoiCSDL = new System.Windows.Forms.ToolStripMenuItem();
            this.miBackup = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.miExit = new System.Windows.Forms.ToolStripMenuItem();
            this.msData = new System.Windows.Forms.ToolStripMenuItem();
            this.miDuLieuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.miDSKhuonMatCanhBao = new System.Windows.Forms.ToolStripMenuItem();
            this.miDSBienSoCanhBao = new System.Windows.Forms.ToolStripMenuItem();
            this.danhSáchĐiểmGSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.miNguoiNhanCB = new System.Windows.Forms.ToolStripMenuItem();
            this.msReport = new System.Windows.Forms.ToolStripMenuItem();
            this.miBC_SuKien = new System.Windows.Forms.ToolStripMenuItem();
            this.miBC_Anh = new System.Windows.Forms.ToolStripMenuItem();
            this.miBC_ThongKe = new System.Windows.Forms.ToolStripMenuItem();
            this.miHT_NhatKy = new System.Windows.Forms.ToolStripMenuItem();
            this.msHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.miHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.miAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.panelTilebar = new System.Windows.Forms.Panel();
            this._MinButton = new STM_AnNinh.Controls.Common.ButtonZ();
            this._MaxButton = new STM_AnNinh.Controls.Common.MinMaxButton();
            this._CloseButton = new STM_AnNinh.Controls.Common.ButtonZ();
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
            this.label1 = new System.Windows.Forms.Label();
            this.panelReportHost = new System.Windows.Forms.Panel();
            this.statusStrip1.SuspendLayout();
            this.panelSubMenuHeThong.SuspendLayout();
            this.panelSubMenuBaoCao.SuspendLayout();
            this.panelSubMenuDuLieu.SuspendLayout();
            this.panelSubMenuTroGiup.SuspendLayout();
            this.panelMenu.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconCurrentChildForm)).BeginInit();
            this.headerAccountMenu.SuspendLayout();
            this.headerLanguageMenu.SuspendLayout();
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
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            resources.ApplyResources(this.statusStrip1, "statusStrip1");
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(108)))), ((int)(((byte)(182)))));
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsMainDatabaseStatus,
            this.tsTrangThaiES,
            this.tsFaceServer,
            this.tsANPRServer,
            this.tsHeadServer,
            this.tsCountFileChoXoa,
            this.tsBackupWarning,
            this.tsStatus,
            this.tsDateTime});
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.SizingGrip = false;
            this.statusStrip1.Stretch = false;
            // 
            // tsMainDatabaseStatus
            // 
            this.tsMainDatabaseStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(108)))), ((int)(((byte)(182)))));
            this.tsMainDatabaseStatus.ForeColor = System.Drawing.Color.White;
            this.tsMainDatabaseStatus.Name = "tsMainDatabaseStatus";
            resources.ApplyResources(this.tsMainDatabaseStatus, "tsMainDatabaseStatus");
            //
            // tsBackupWarning
            //
            this.tsBackupWarning.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(108)))), ((int)(((byte)(182)))));
            this.tsBackupWarning.ForeColor = System.Drawing.Color.Yellow;
            this.tsBackupWarning.Name = "tsBackupWarning";
            this.tsBackupWarning.Visible = false;
            //
            // timerBackupWarning
            //
            this.timerBackupWarning.Enabled = true;
            this.timerBackupWarning.Interval = 15000;
            this.timerBackupWarning.Tick += new System.EventHandler(this.timerBackupWarning_Tick);
            // 
            // tsTrangThaiES
            // 
            this.tsTrangThaiES.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(108)))), ((int)(((byte)(182)))));
            this.tsTrangThaiES.ForeColor = System.Drawing.Color.White;
            this.tsTrangThaiES.Name = "tsTrangThaiES";
            resources.ApplyResources(this.tsTrangThaiES, "tsTrangThaiES");
            // 
            // tsFaceServer
            // 
            this.tsFaceServer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(108)))), ((int)(((byte)(182)))));
            this.tsFaceServer.ForeColor = System.Drawing.Color.White;
            this.tsFaceServer.Name = "tsFaceServer";
            resources.ApplyResources(this.tsFaceServer, "tsFaceServer");
            this.tsFaceServer.Click += new System.EventHandler(this.tsFaceServer_Click);
            // 
            // tsANPRServer
            // 
            this.tsANPRServer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(108)))), ((int)(((byte)(182)))));
            this.tsANPRServer.ForeColor = System.Drawing.Color.White;
            this.tsANPRServer.Name = "tsANPRServer";
            resources.ApplyResources(this.tsANPRServer, "tsANPRServer");
            this.tsANPRServer.Click += new System.EventHandler(this.tsANPRServer_Click);
            // 
            // tsHeadServer
            // 
            this.tsHeadServer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(108)))), ((int)(((byte)(182)))));
            this.tsHeadServer.ForeColor = System.Drawing.Color.White;
            this.tsHeadServer.Name = "tsHeadServer";
            resources.ApplyResources(this.tsHeadServer, "tsHeadServer");
            this.tsHeadServer.Click += new System.EventHandler(this.tsHeadServer_Click);
            // 
            // tsCountFileChoXoa
            // 
            this.tsCountFileChoXoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(108)))), ((int)(((byte)(182)))));
            this.tsCountFileChoXoa.ForeColor = System.Drawing.Color.White;
            this.tsCountFileChoXoa.Name = "tsCountFileChoXoa";
            resources.ApplyResources(this.tsCountFileChoXoa, "tsCountFileChoXoa");
            // 
            // tsStatus
            // 
            this.tsStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(108)))), ((int)(((byte)(182)))));
            this.tsStatus.ForeColor = System.Drawing.Color.White;
            this.tsStatus.Name = "tsStatus";
            resources.ApplyResources(this.tsStatus, "tsStatus");
            this.tsStatus.Spring = true;
            // 
            // tsDateTime
            // 
            this.tsDateTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(108)))), ((int)(((byte)(182)))));
            this.tsDateTime.ForeColor = System.Drawing.Color.White;
            this.tsDateTime.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(108)))), ((int)(((byte)(182)))));
            this.tsDateTime.Name = "tsDateTime";
            resources.ApplyResources(this.tsDateTime, "tsDateTime");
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
            this.labelNhanVien.BackColor = System.Drawing.Color.DarkBlue;
            resources.ApplyResources(this.labelNhanVien, "labelNhanVien");
            this.labelNhanVien.ForeColor = System.Drawing.Color.White;
            this.labelNhanVien.Name = "labelNhanVien";
            // 
            // timerAdam
            // 
            this.timerAdam.Enabled = true;
            this.timerAdam.Interval = 10000;
            this.timerAdam.Tick += new System.EventHandler(this.timerAdam_Tick);
            // 
            // timerLiveImage
            // 
            this.timerLiveImage.Interval = 200;
            this.timerLiveImage.Tick += new System.EventHandler(this.timerLiveView_Tick);
            // 
            // icbHeThong
            // 
            this.icbHeThong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            resources.ApplyResources(this.icbHeThong, "icbHeThong");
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
            // icbTrangChu
            // 
            this.icbTrangChu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            resources.ApplyResources(this.icbTrangChu, "icbTrangChu");
            this.icbTrangChu.FlatAppearance.BorderSize = 0;
            this.icbTrangChu.ForeColor = System.Drawing.Color.White;
            this.icbTrangChu.IconChar = FontAwesome.Sharp.IconChar.House;
            this.icbTrangChu.IconColor = System.Drawing.Color.White;
            this.icbTrangChu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbTrangChu.IconSize = 30;
            this.icbTrangChu.Name = "icbTrangChu";
            this.icbTrangChu.Tag = "TRANG CHỦ";
            this.icbTrangChu.UseVisualStyleBackColor = false;
            this.icbTrangChu.Click += new System.EventHandler(this.icbTrangChu_Click);
            // 
            // panelSubMenuHeThong
            // 
            this.panelSubMenuHeThong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_NhatKy);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_Backup);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_KetNoiCSDL);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_MayXuLy);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_BoIO);
            this.panelSubMenuHeThong.Controls.Add(this.icbCamSetting);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_TuyChon);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_DoiMatKhau);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_QuantriNguoiDung);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_Roles);
            resources.ApplyResources(this.panelSubMenuHeThong, "panelSubMenuHeThong");
            this.panelSubMenuHeThong.Name = "panelSubMenuHeThong";
            //
            // icbHT_Backup
            //
            this.icbHT_Backup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbHT_Backup, "icbHT_Backup");
            this.icbHT_Backup.FlatAppearance.BorderSize = 0;
            this.icbHT_Backup.ForeColor = System.Drawing.Color.White;
            this.icbHT_Backup.IconChar = FontAwesome.Sharp.IconChar.Save;
            this.icbHT_Backup.IconColor = System.Drawing.Color.White;
            this.icbHT_Backup.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbHT_Backup.IconSize = 20;
            this.icbHT_Backup.Name = "icbHT_Backup";
            this.icbHT_Backup.Tag = "Sao lưu & phục hồi";
            this.icbHT_Backup.UseVisualStyleBackColor = false;
            this.icbHT_Backup.Click += new System.EventHandler(this.icbHT_Backup_Click);
            // 
            // icbHT_KetNoiCSDL
            // 
            this.icbHT_KetNoiCSDL.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbHT_KetNoiCSDL, "icbHT_KetNoiCSDL");
            this.icbHT_KetNoiCSDL.FlatAppearance.BorderSize = 0;
            this.icbHT_KetNoiCSDL.ForeColor = System.Drawing.Color.White;
            this.icbHT_KetNoiCSDL.IconChar = FontAwesome.Sharp.IconChar.Database;
            this.icbHT_KetNoiCSDL.IconColor = System.Drawing.Color.White;
            this.icbHT_KetNoiCSDL.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbHT_KetNoiCSDL.IconSize = 20;
            this.icbHT_KetNoiCSDL.Name = "icbHT_KetNoiCSDL";
            this.icbHT_KetNoiCSDL.Tag = "Cấu hình CSDL";
            this.icbHT_KetNoiCSDL.UseVisualStyleBackColor = false;
            this.icbHT_KetNoiCSDL.Click += new System.EventHandler(this.icbHT_KetNoiCSDL_Click);
            // 
            // icbHT_BoIO
            // 
            this.icbHT_BoIO.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbHT_BoIO, "icbHT_BoIO");
            this.icbHT_BoIO.FlatAppearance.BorderSize = 0;
            this.icbHT_BoIO.ForeColor = System.Drawing.Color.White;
            this.icbHT_BoIO.IconChar = FontAwesome.Sharp.IconChar.Plug;
            this.icbHT_BoIO.IconColor = System.Drawing.Color.White;
            this.icbHT_BoIO.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbHT_BoIO.IconSize = 20;
            this.icbHT_BoIO.Name = "icbHT_BoIO";
            this.icbHT_BoIO.Tag = "Bộ IO";
            this.icbHT_BoIO.UseVisualStyleBackColor = false;
            this.icbHT_BoIO.Click += new System.EventHandler(this.icbHT_BoIO_Click);
            // 
            // icbHT_MayXuLy
            // 
            this.icbHT_MayXuLy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbHT_MayXuLy, "icbHT_MayXuLy");
            this.icbHT_MayXuLy.FlatAppearance.BorderSize = 0;
            this.icbHT_MayXuLy.ForeColor = System.Drawing.Color.White;
            this.icbHT_MayXuLy.IconChar = FontAwesome.Sharp.IconChar.Server;
            this.icbHT_MayXuLy.IconColor = System.Drawing.Color.White;
            this.icbHT_MayXuLy.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbHT_MayXuLy.IconSize = 20;
            this.icbHT_MayXuLy.Name = "icbHT_MayXuLy";
            this.icbHT_MayXuLy.Tag = "Máy xử lý";
            this.icbHT_MayXuLy.UseVisualStyleBackColor = false;
            this.icbHT_MayXuLy.Click += new System.EventHandler(this.icbHT_MayXuLy_Click);
            // 
            // icbCamSetting
            // 
            this.icbCamSetting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbCamSetting, "icbCamSetting");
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
            this.icbHT_TuyChon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbHT_TuyChon, "icbHT_TuyChon");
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
            this.icbHT_DoiMatKhau.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbHT_DoiMatKhau, "icbHT_DoiMatKhau");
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
            this.icbHT_QuantriNguoiDung.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbHT_QuantriNguoiDung, "icbHT_QuantriNguoiDung");
            this.icbHT_QuantriNguoiDung.FlatAppearance.BorderSize = 0;
            this.icbHT_QuantriNguoiDung.ForeColor = System.Drawing.Color.White;
            this.icbHT_QuantriNguoiDung.IconChar = FontAwesome.Sharp.IconChar.Users;
            this.icbHT_QuantriNguoiDung.IconColor = System.Drawing.Color.White;
            this.icbHT_QuantriNguoiDung.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbHT_QuantriNguoiDung.IconSize = 20;
            this.icbHT_QuantriNguoiDung.Name = "icbHT_QuantriNguoiDung";
            this.icbHT_QuantriNguoiDung.Tag = "Tài khoản";
            this.icbHT_QuantriNguoiDung.UseVisualStyleBackColor = false;
            this.icbHT_QuantriNguoiDung.Click += new System.EventHandler(this.icbHT_QuantriNguoiDung_Click);
            // 
            // icbHT_Roles
            // 
            this.icbHT_Roles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbHT_Roles, "icbHT_Roles");
            this.icbHT_Roles.FlatAppearance.BorderSize = 0;
            this.icbHT_Roles.ForeColor = System.Drawing.Color.White;
            this.icbHT_Roles.IconChar = FontAwesome.Sharp.IconChar.UserShield;
            this.icbHT_Roles.IconColor = System.Drawing.Color.White;
            this.icbHT_Roles.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbHT_Roles.IconSize = 20;
            this.icbHT_Roles.Name = "icbHT_Roles";
            this.icbHT_Roles.Tag = "Vai trò";
            this.icbHT_Roles.UseVisualStyleBackColor = false;
            this.icbHT_Roles.Click += new System.EventHandler(this.icbHT_Roles_Click);
            // 
            // icbDuLieu
            // 
            this.icbDuLieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            resources.ApplyResources(this.icbDuLieu, "icbDuLieu");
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
            // icbBaoCao
            // 
            this.icbBaoCao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            resources.ApplyResources(this.icbBaoCao, "icbBaoCao");
            this.icbBaoCao.FlatAppearance.BorderSize = 0;
            this.icbBaoCao.ForeColor = System.Drawing.Color.White;
            this.icbBaoCao.IconChar = FontAwesome.Sharp.IconChar.ChartColumn;
            this.icbBaoCao.IconColor = System.Drawing.Color.White;
            this.icbBaoCao.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBaoCao.IconSize = 30;
            this.icbBaoCao.Name = "icbBaoCao";
            this.icbBaoCao.Tag = "BÁO CÁO";
            this.icbBaoCao.UseVisualStyleBackColor = false;
            this.icbBaoCao.Click += new System.EventHandler(this.icbBaoCao_Click);
            // 
            // panelSubMenuBaoCao
            // 
            this.panelSubMenuBaoCao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.panelSubMenuBaoCao.Controls.Add(this.icbBC_ThongKe);
            this.panelSubMenuBaoCao.Controls.Add(this.icbBC_Anh);
            this.panelSubMenuBaoCao.Controls.Add(this.icbBC_SuKien);
            resources.ApplyResources(this.panelSubMenuBaoCao, "panelSubMenuBaoCao");
            this.panelSubMenuBaoCao.Name = "panelSubMenuBaoCao";
            // 
            // icbHT_NhatKy
            // 
            this.icbHT_NhatKy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.icbHT_NhatKy.Dock = System.Windows.Forms.DockStyle.Top;
            this.icbHT_NhatKy.FlatAppearance.BorderSize = 0;
            this.icbHT_NhatKy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.icbHT_NhatKy.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.icbHT_NhatKy.ForeColor = System.Drawing.Color.White;
            this.icbHT_NhatKy.IconChar = FontAwesome.Sharp.IconChar.ClockRotateLeft;
            this.icbHT_NhatKy.IconColor = System.Drawing.Color.White;
            this.icbHT_NhatKy.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbHT_NhatKy.IconSize = 20;
            this.icbHT_NhatKy.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.icbHT_NhatKy.Location = new System.Drawing.Point(0, 120);
            this.icbHT_NhatKy.Name = "icbHT_NhatKy";
            this.icbHT_NhatKy.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.icbHT_NhatKy.Size = new System.Drawing.Size(230, 40);
            this.icbHT_NhatKy.Tag = "Nhật ký hoạt động";
            this.icbHT_NhatKy.Text = "   Nhật ký hoạt động";
            this.icbHT_NhatKy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.icbHT_NhatKy.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.icbHT_NhatKy.UseVisualStyleBackColor = false;
            this.icbHT_NhatKy.Click += new System.EventHandler(this.icbHT_NhatKy_Click);
            // 
            // icbBC_ThongKe
            // 
            this.icbBC_ThongKe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbBC_ThongKe, "icbBC_ThongKe");
            this.icbBC_ThongKe.FlatAppearance.BorderSize = 0;
            this.icbBC_ThongKe.ForeColor = System.Drawing.Color.White;
            this.icbBC_ThongKe.IconChar = FontAwesome.Sharp.IconChar.ChartColumn;
            this.icbBC_ThongKe.IconColor = System.Drawing.Color.White;
            this.icbBC_ThongKe.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBC_ThongKe.IconSize = 20;
            this.icbBC_ThongKe.Name = "icbBC_ThongKe";
            this.icbBC_ThongKe.Tag = "Báo cáo thống kê";
            this.icbBC_ThongKe.UseVisualStyleBackColor = false;
            this.icbBC_ThongKe.Click += new System.EventHandler(this.icbBC_ThongKe_Click);
            // 
            // icbBC_Anh
            // 
            this.icbBC_Anh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbBC_Anh, "icbBC_Anh");
            this.icbBC_Anh.FlatAppearance.BorderSize = 0;
            this.icbBC_Anh.ForeColor = System.Drawing.Color.White;
            this.icbBC_Anh.IconChar = FontAwesome.Sharp.IconChar.Images;
            this.icbBC_Anh.IconColor = System.Drawing.Color.White;
            this.icbBC_Anh.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBC_Anh.IconSize = 20;
            this.icbBC_Anh.Name = "icbBC_Anh";
            this.icbBC_Anh.Tag = "Báo cáo ảnh";
            this.icbBC_Anh.UseVisualStyleBackColor = false;
            this.icbBC_Anh.Click += new System.EventHandler(this.icbBC_Anh_Click);
            // 
            // icbBC_SuKien
            // 
            this.icbBC_SuKien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbBC_SuKien, "icbBC_SuKien");
            this.icbBC_SuKien.FlatAppearance.BorderSize = 0;
            this.icbBC_SuKien.ForeColor = System.Drawing.Color.White;
            this.icbBC_SuKien.IconChar = FontAwesome.Sharp.IconChar.ListUl;
            this.icbBC_SuKien.IconColor = System.Drawing.Color.White;
            this.icbBC_SuKien.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBC_SuKien.IconSize = 20;
            this.icbBC_SuKien.Name = "icbBC_SuKien";
            this.icbBC_SuKien.Tag = "Báo cáo sự kiện";
            this.icbBC_SuKien.UseVisualStyleBackColor = false;
            this.icbBC_SuKien.Click += new System.EventHandler(this.icbBC_SuKien_Click);
            // 
            // panelSubMenuDuLieu
            // 
            this.panelSubMenuDuLieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.panelSubMenuDuLieu.Controls.Add(this.icbDL_NguoiNhanCB);
            this.panelSubMenuDuLieu.Controls.Add(this.icbDL_DSBienSoCB);
            this.panelSubMenuDuLieu.Controls.Add(this.icbDL_DSKhuonMatCB);
            this.panelSubMenuDuLieu.Controls.Add(this.icbDL_DSDiemGS);
            this.panelSubMenuDuLieu.Controls.Add(this.icbDL_DuLieuHeThong);
            resources.ApplyResources(this.panelSubMenuDuLieu, "panelSubMenuDuLieu");
            this.panelSubMenuDuLieu.Name = "panelSubMenuDuLieu";
            // 
            // icbDL_NguoiNhanCB
            // 
            this.icbDL_NguoiNhanCB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbDL_NguoiNhanCB, "icbDL_NguoiNhanCB");
            this.icbDL_NguoiNhanCB.FlatAppearance.BorderSize = 0;
            this.icbDL_NguoiNhanCB.ForeColor = System.Drawing.Color.White;
            this.icbDL_NguoiNhanCB.IconChar = FontAwesome.Sharp.IconChar.UsersRays;
            this.icbDL_NguoiNhanCB.IconColor = System.Drawing.Color.White;
            this.icbDL_NguoiNhanCB.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbDL_NguoiNhanCB.IconSize = 20;
            this.icbDL_NguoiNhanCB.Name = "icbDL_NguoiNhanCB";
            this.icbDL_NguoiNhanCB.Tag = "Người nhận cảnh báo";
            this.icbDL_NguoiNhanCB.UseVisualStyleBackColor = false;
            this.icbDL_NguoiNhanCB.Click += new System.EventHandler(this.icbDL_NguoiNhanCB_Click);
            // 
            // icbDL_DSBienSoCB
            // 
            this.icbDL_DSBienSoCB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbDL_DSBienSoCB, "icbDL_DSBienSoCB");
            this.icbDL_DSBienSoCB.FlatAppearance.BorderSize = 0;
            this.icbDL_DSBienSoCB.ForeColor = System.Drawing.Color.White;
            this.icbDL_DSBienSoCB.IconChar = FontAwesome.Sharp.IconChar.CarOn;
            this.icbDL_DSBienSoCB.IconColor = System.Drawing.Color.White;
            this.icbDL_DSBienSoCB.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbDL_DSBienSoCB.IconSize = 20;
            this.icbDL_DSBienSoCB.Name = "icbDL_DSBienSoCB";
            this.icbDL_DSBienSoCB.Tag = "Biển số cảnh báo";
            this.icbDL_DSBienSoCB.UseVisualStyleBackColor = false;
            this.icbDL_DSBienSoCB.Click += new System.EventHandler(this.icbDL_DSBienSoCB_Click);
            // 
            // icbDL_DSKhuonMatCB
            // 
            this.icbDL_DSKhuonMatCB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbDL_DSKhuonMatCB, "icbDL_DSKhuonMatCB");
            this.icbDL_DSKhuonMatCB.FlatAppearance.BorderSize = 0;
            this.icbDL_DSKhuonMatCB.ForeColor = System.Drawing.Color.White;
            this.icbDL_DSKhuonMatCB.IconChar = FontAwesome.Sharp.IconChar.UserTag;
            this.icbDL_DSKhuonMatCB.IconColor = System.Drawing.Color.White;
            this.icbDL_DSKhuonMatCB.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbDL_DSKhuonMatCB.IconSize = 20;
            this.icbDL_DSKhuonMatCB.Name = "icbDL_DSKhuonMatCB";
            this.icbDL_DSKhuonMatCB.Tag = "Khuôn mặt cảnh báo";
            this.icbDL_DSKhuonMatCB.UseVisualStyleBackColor = false;
            this.icbDL_DSKhuonMatCB.Click += new System.EventHandler(this.icbDL_DSKhuonMatCB_Click);
            // 
            // icbDL_DSDiemGS
            // 
            this.icbDL_DSDiemGS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbDL_DSDiemGS, "icbDL_DSDiemGS");
            this.icbDL_DSDiemGS.FlatAppearance.BorderSize = 0;
            this.icbDL_DSDiemGS.ForeColor = System.Drawing.Color.White;
            this.icbDL_DSDiemGS.IconChar = FontAwesome.Sharp.IconChar.LocationDot;
            this.icbDL_DSDiemGS.IconColor = System.Drawing.Color.White;
            this.icbDL_DSDiemGS.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbDL_DSDiemGS.IconSize = 20;
            this.icbDL_DSDiemGS.Name = "icbDL_DSDiemGS";
            this.icbDL_DSDiemGS.Tag = "Điểm giám sát";
            this.icbDL_DSDiemGS.UseVisualStyleBackColor = false;
            this.icbDL_DSDiemGS.Click += new System.EventHandler(this.icbDL_DSDiemGS_Click);
            // 
            // icbDL_DuLieuHeThong
            // 
            this.icbDL_DuLieuHeThong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbDL_DuLieuHeThong, "icbDL_DuLieuHeThong");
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
            this.icbTroGiup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            resources.ApplyResources(this.icbTroGiup, "icbTroGiup");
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
            this.panelSubMenuTroGiup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.panelSubMenuTroGiup.Controls.Add(this.icbTG_GioiThieu);
            this.panelSubMenuTroGiup.Controls.Add(this.icbTG_HDSD);
            resources.ApplyResources(this.panelSubMenuTroGiup, "panelSubMenuTroGiup");
            this.panelSubMenuTroGiup.Name = "panelSubMenuTroGiup";
            // 
            // icbTG_GioiThieu
            // 
            this.icbTG_GioiThieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbTG_GioiThieu, "icbTG_GioiThieu");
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
            // icbTG_HDSD
            // 
            this.icbTG_HDSD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbTG_HDSD, "icbTG_HDSD");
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
            this.icbNon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            resources.ApplyResources(this.icbNon, "icbNon");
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
            // panelMenu
            // 
            resources.ApplyResources(this.panelMenu, "panelMenu");
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.panelMenu.Controls.Add(this.panelSubMenuTroGiup);
            this.panelMenu.Controls.Add(this.icbTroGiup);
            this.panelMenu.Controls.Add(this.panelSubMenuBaoCao);
            this.panelMenu.Controls.Add(this.icbNon);
            this.panelMenu.Controls.Add(this.icbBaoCao);
            this.panelMenu.Controls.Add(this.panelSubMenuDuLieu);
            this.panelMenu.Controls.Add(this.icbDuLieu);
            this.panelMenu.Controls.Add(this.panelSubMenuHeThong);
            this.panelMenu.Controls.Add(this.icbHeThong);
            this.panelMenu.Controls.Add(this.icbTrangChu);
            this.panelMenu.Controls.Add(this.panel1);
            this.panelMenu.Name = "panelMenu";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.labelWelcome);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // labelWelcome
            // 
            this.labelWelcome.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.labelWelcome, "labelWelcome");
            this.labelWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.labelWelcome.Name = "labelWelcome";
            // 
            // iconCurrentChildForm
            // 
            this.iconCurrentChildForm.BackColor = System.Drawing.Color.Transparent;
            this.iconCurrentChildForm.IconChar = FontAwesome.Sharp.IconChar.HomeLg;
            this.iconCurrentChildForm.IconColor = System.Drawing.Color.White;
            this.iconCurrentChildForm.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconCurrentChildForm.IconSize = 25;
            resources.ApplyResources(this.iconCurrentChildForm, "iconCurrentChildForm");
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
            this.btnMenu.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnMenu, "btnMenu");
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
            // headerAccountButton
            // 
            resources.ApplyResources(this.headerAccountButton, "headerAccountButton");
            this.headerAccountButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.headerAccountButton.ContextMenuStrip = this.headerAccountMenu;
            this.headerAccountButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.headerAccountButton.FlatAppearance.BorderSize = 0;
            this.headerAccountButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.headerAccountButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.headerAccountButton.IconChar = FontAwesome.Sharp.IconChar.CircleUser;
            this.headerAccountButton.IconColor = System.Drawing.Color.White;
            this.headerAccountButton.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.headerAccountButton.IconSize = 24;
            this.headerAccountButton.Name = "headerAccountButton";
            this.headerAccountButton.TabStop = false;
            this.headerAccountButton.UseVisualStyleBackColor = false;
            this.headerAccountButton.Click += new System.EventHandler(this.HeaderAccountButton_Click);
            // 
            // headerAccountMenu
            // 
            this.headerAccountMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.headerAccountName,
            this.headerAccountSeparator,
            this.headerLoginItem,
            this.headerChangePasswordItem,
            this.headerLogoutItem});
            this.headerAccountMenu.Name = "headerAccountMenu";
            resources.ApplyResources(this.headerAccountMenu, "headerAccountMenu");
            // 
            // headerAccountName
            // 
            this.headerAccountName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.headerAccountName.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.headerAccountName.Name = "headerAccountName";
            resources.ApplyResources(this.headerAccountName, "headerAccountName");
            // 
            // headerAccountSeparator
            // 
            this.headerAccountSeparator.Name = "headerAccountSeparator";
            resources.ApplyResources(this.headerAccountSeparator, "headerAccountSeparator");
            // 
            // headerLoginItem
            // 
            this.headerLoginItem.Name = "headerLoginItem";
            resources.ApplyResources(this.headerLoginItem, "headerLoginItem");
            this.headerLoginItem.Click += new System.EventHandler(this.miLogin_Click);
            // 
            // headerChangePasswordItem
            // 
            this.headerChangePasswordItem.Name = "headerChangePasswordItem";
            resources.ApplyResources(this.headerChangePasswordItem, "headerChangePasswordItem");
            this.headerChangePasswordItem.Click += new System.EventHandler(this.miChangePassword_Click);
            // 
            // headerLogoutItem
            // 
            this.headerLogoutItem.Name = "headerLogoutItem";
            resources.ApplyResources(this.headerLogoutItem, "headerLogoutItem");
            this.headerLogoutItem.Click += new System.EventHandler(this.miLogout_Click);
            // 
            // headerLanguageButton
            // 
            resources.ApplyResources(this.headerLanguageButton, "headerLanguageButton");
            this.headerLanguageButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.headerLanguageButton.ContextMenuStrip = this.headerLanguageMenu;
            this.headerLanguageButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.headerLanguageButton.FlatAppearance.BorderSize = 0;
            this.headerLanguageButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.headerLanguageButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.headerLanguageButton.IconChar = FontAwesome.Sharp.IconChar.Globe;
            this.headerLanguageButton.IconColor = System.Drawing.Color.White;
            this.headerLanguageButton.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.headerLanguageButton.IconSize = 24;
            this.headerLanguageButton.Name = "headerLanguageButton";
            this.headerLanguageButton.TabStop = false;
            this.headerLanguageButton.UseVisualStyleBackColor = false;
            this.headerLanguageButton.Click += new System.EventHandler(this.HeaderLanguageButton_Click);
            // 
            // headerLanguageMenu
            // 
            this.headerLanguageMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.headerVietnameseItem,
            this.headerEnglishItem});
            this.headerLanguageMenu.Name = "headerLanguageMenu";
            resources.ApplyResources(this.headerLanguageMenu, "headerLanguageMenu");
            // 
            // headerVietnameseItem
            // 
            this.headerVietnameseItem.Name = "headerVietnameseItem";
            resources.ApplyResources(this.headerVietnameseItem, "headerVietnameseItem");
            this.headerVietnameseItem.Click += new System.EventHandler(this.headerVietnameseItem_Click);
            // 
            // headerEnglishItem
            // 
            this.headerEnglishItem.Name = "headerEnglishItem";
            resources.ApplyResources(this.headerEnglishItem, "headerEnglishItem");
            this.headerEnglishItem.Click += new System.EventHandler(this.headerEnglishItem_Click);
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
            this.msSystem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miOperator,
            this.miChangePassword,
            this.toolStripSeparator1,
            this.miLogin,
            this.miLogout,
            this.toolStripSeparator2,
            this.miConfiguration,
            this.miOption,
            this.miMayXuLy,
            this.miKetNoiCSDL,
            this.miBackup,
            this.miHT_NhatKy,
            this.toolStripSeparator4,
            this.miExit});
            this.msSystem.Image = global::STM_AnNinh.Properties.Resources.Setting;
            this.msSystem.Name = "msSystem";
            resources.ApplyResources(this.msSystem, "msSystem");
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
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            resources.ApplyResources(this.toolStripSeparator1, "toolStripSeparator1");
            // 
            // miLogin
            // 
            this.miLogin.Name = "miLogin";
            resources.ApplyResources(this.miLogin, "miLogin");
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
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            resources.ApplyResources(this.toolStripSeparator2, "toolStripSeparator2");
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
            // miMayXuLy
            // 
            this.miMayXuLy.Name = "miMayXuLy";
            resources.ApplyResources(this.miMayXuLy, "miMayXuLy");
            this.miMayXuLy.Click += new System.EventHandler(this.miMayXuLy_Click);
            // 
            // miKetNoiCSDL
            // 
            this.miKetNoiCSDL.Name = "miKetNoiCSDL";
            resources.ApplyResources(this.miKetNoiCSDL, "miKetNoiCSDL");
            this.miKetNoiCSDL.Click += new System.EventHandler(this.miKetNoiCSDL_Click);
            //
            // miBackup
            //
            this.miBackup.Name = "miBackup";
            resources.ApplyResources(this.miBackup, "miBackup");
            this.miBackup.Click += new System.EventHandler(this.miBackup_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            resources.ApplyResources(this.toolStripSeparator4, "toolStripSeparator4");
            // 
            // miExit
            // 
            this.miExit.Name = "miExit";
            resources.ApplyResources(this.miExit, "miExit");
            this.miExit.Click += new System.EventHandler(this.miExit_Click);
            // 
            // msData
            // 
            this.msData.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miDuLieuHeThong,
            this.miDSKhuonMatCanhBao,
            this.miDSBienSoCanhBao,
            this.danhSáchĐiểmGSToolStripMenuItem,
            this.miNguoiNhanCB});
            this.msData.Name = "msData";
            resources.ApplyResources(this.msData, "msData");
            // 
            // miDuLieuHeThong
            // 
            this.miDuLieuHeThong.Name = "miDuLieuHeThong";
            resources.ApplyResources(this.miDuLieuHeThong, "miDuLieuHeThong");
            this.miDuLieuHeThong.Click += new System.EventHandler(this.miDuLieuHeThong_Click);
            // 
            // miDSKhuonMatCanhBao
            // 
            this.miDSKhuonMatCanhBao.Name = "miDSKhuonMatCanhBao";
            resources.ApplyResources(this.miDSKhuonMatCanhBao, "miDSKhuonMatCanhBao");
            this.miDSKhuonMatCanhBao.Click += new System.EventHandler(this.miDSKhuonMatCanhBao_Click);
            // 
            // miDSBienSoCanhBao
            // 
            this.miDSBienSoCanhBao.Name = "miDSBienSoCanhBao";
            resources.ApplyResources(this.miDSBienSoCanhBao, "miDSBienSoCanhBao");
            this.miDSBienSoCanhBao.Click += new System.EventHandler(this.miDSBienSoCanhBao_Click);
            // 
            // danhSáchĐiểmGSToolStripMenuItem
            // 
            this.danhSáchĐiểmGSToolStripMenuItem.Name = "danhSáchĐiểmGSToolStripMenuItem";
            resources.ApplyResources(this.danhSáchĐiểmGSToolStripMenuItem, "danhSáchĐiểmGSToolStripMenuItem");
            this.danhSáchĐiểmGSToolStripMenuItem.Click += new System.EventHandler(this.danhSáchĐiểmGSToolStripMenuItem_Click);
            // 
            // miNguoiNhanCB
            // 
            this.miNguoiNhanCB.Name = "miNguoiNhanCB";
            resources.ApplyResources(this.miNguoiNhanCB, "miNguoiNhanCB");
            this.miNguoiNhanCB.Click += new System.EventHandler(this.miNguoiNhanCB_Click);
            // 
            // msReport
            // 
            this.msReport.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miBC_SuKien,
            this.miBC_Anh,
            this.miBC_ThongKe});
            this.msReport.Name = "msReport";
            resources.ApplyResources(this.msReport, "msReport");
            // 
            // miBC_SuKien
            // 
            this.miBC_SuKien.Name = "miBC_SuKien";
            resources.ApplyResources(this.miBC_SuKien, "miBC_SuKien");
            this.miBC_SuKien.Click += new System.EventHandler(this.miBC_SuKien_Click);
            // 
            // miBC_Anh
            // 
            this.miBC_Anh.Name = "miBC_Anh";
            resources.ApplyResources(this.miBC_Anh, "miBC_Anh");
            this.miBC_Anh.Click += new System.EventHandler(this.miBC_Anh_Click);
            // 
            // miBC_ThongKe
            // 
            this.miBC_ThongKe.Name = "miBC_ThongKe";
            resources.ApplyResources(this.miBC_ThongKe, "miBC_ThongKe");
            this.miBC_ThongKe.Click += new System.EventHandler(this.miBC_ThongKe_Click);
            // 
            // miHT_NhatKy
            // 
            this.miHT_NhatKy.Name = "miHT_NhatKy";
            this.miHT_NhatKy.Size = new System.Drawing.Size(180, 22);
            this.miHT_NhatKy.Text = "Nhật ký hoạt động";
            this.miHT_NhatKy.Click += new System.EventHandler(this.miHT_NhatKy_Click);
            // 
            // msHelp
            // 
            this.msHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miHelp,
            this.miAbout});
            this.msHelp.Name = "msHelp";
            resources.ApplyResources(this.msHelp, "msHelp");
            // 
            // miHelp
            // 
            this.miHelp.Name = "miHelp";
            resources.ApplyResources(this.miHelp, "miHelp");
            this.miHelp.Click += new System.EventHandler(this.miHelp_Click);
            // 
            // miAbout
            // 
            this.miAbout.Name = "miAbout";
            resources.ApplyResources(this.miAbout, "miAbout");
            this.miAbout.Click += new System.EventHandler(this.miAbout_Click);
            // 
            // panelTilebar
            // 
            this.panelTilebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            this.panelTilebar.Controls.Add(this._MinButton);
            this.panelTilebar.Controls.Add(this._MaxButton);
            this.panelTilebar.Controls.Add(this._CloseButton);
            this.panelTilebar.Controls.Add(this.menuStrip1);
            this.panelTilebar.Controls.Add(this.chkHienThiAnh);
            this.panelTilebar.Controls.Add(this.headerAccountButton);
            this.panelTilebar.Controls.Add(this.headerLanguageButton);
            this.panelTilebar.Controls.Add(this.lblVach);
            this.panelTilebar.Controls.Add(this.btnMenu);
            this.panelTilebar.Controls.Add(this.lblRuningMode);
            this.panelTilebar.Controls.Add(this.labelTitleChildForm);
            this.panelTilebar.Controls.Add(this.iconCurrentChildForm);
            resources.ApplyResources(this.panelTilebar, "panelTilebar");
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
            this._MaxButton.CFormState = STM_AnNinh.Controls.Common.MinMaxButton.CustomFormState.Normal;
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
            this.labelCamera.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            resources.ApplyResources(this.labelCamera, "labelCamera");
            this.labelCamera.ForeColor = System.Drawing.Color.White;
            this.labelCamera.Name = "labelCamera";
            this.labelCamera.Click += new System.EventHandler(this.labelCamera_Click);
            // 
            // tableLayoutPanelTong
            // 
            this.tableLayoutPanelTong.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.tableLayoutPanelTong, "tableLayoutPanelTong");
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
            this.labelVungCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            resources.ApplyResources(this.labelVungCam, "labelVungCam");
            this.labelVungCam.ForeColor = System.Drawing.Color.White;
            this.labelVungCam.Name = "labelVungCam";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.DarkBlue;
            this.panel5.Controls.Add(this.lblBienSo);
            resources.ApplyResources(this.panel5, "panel5");
            this.panel5.Name = "panel5";
            // 
            // lblBienSo
            // 
            this.lblBienSo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            resources.ApplyResources(this.lblBienSo, "lblBienSo");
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
            this.panel4.Controls.Add(this.chkGomNhomKhac);
            this.panel4.Controls.Add(this.labelKhuonMat);
            resources.ApplyResources(this.panel4, "panel4");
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
            this.labelKhuonMat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            resources.ApplyResources(this.labelKhuonMat, "labelKhuonMat");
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
            this.panel2.Controls.Add(this.chkGomNhomGiong);
            this.panel2.Controls.Add(this.labelCanhBao);
            resources.ApplyResources(this.panel2, "panel2");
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
            this.labelCanhBao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            resources.ApplyResources(this.labelCanhBao, "labelCanhBao");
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
            this.panel7.Controls.Add(this.tableLLayoutPanelCam);
            resources.ApplyResources(this.panel7, "panel7");
            this.panel7.Name = "panel7";
            // 
            // tableLLayoutPanelCam
            // 
            this.tableLLayoutPanelCam.BackColor = System.Drawing.SystemColors.Control;
            resources.ApplyResources(this.tableLLayoutPanelCam, "tableLLayoutPanelCam");
            this.tableLLayoutPanelCam.Name = "tableLLayoutPanelCam";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(31)))), ((int)(((byte)(65)))));
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Name = "label1";
            // 
            // panelReportHost
            // 
            this.panelReportHost.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.panelReportHost, "panelReportHost");
            this.panelReportHost.Name = "panelReportHost";
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(108)))), ((int)(((byte)(182)))));
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.panelReportHost);
            this.Controls.Add(this.tableLayoutPanelTong);
            this.Controls.Add(this.panelTilebar);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.statusStrip1);
            this.DoubleBuffered = true;
            this.Name = "MainForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.panelSubMenuHeThong.ResumeLayout(false);
            this.panelSubMenuBaoCao.ResumeLayout(false);
            this.panelSubMenuDuLieu.ResumeLayout(false);
            this.panelSubMenuTroGiup.ResumeLayout(false);
            this.panelMenu.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iconCurrentChildForm)).EndInit();
            this.headerAccountMenu.ResumeLayout(false);
            this.headerLanguageMenu.ResumeLayout(false);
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
        private System.Windows.Forms.Timer timerAdam;
        private System.Windows.Forms.ToolStripStatusLabel tsFaceServer;
        private System.Windows.Forms.ToolStripStatusLabel tsANPRServer;
        private System.Windows.Forms.ToolStripStatusLabel tsHeadServer;
        private System.Windows.Forms.Timer timerLiveImage;
        private FontAwesome.Sharp.IconButton icbHeThong;
        private FontAwesome.Sharp.IconButton icbTrangChu;
        private System.Windows.Forms.Panel panelSubMenuHeThong;
        private FontAwesome.Sharp.IconButton icbCamSetting;
        private FontAwesome.Sharp.IconButton icbHT_TuyChon;
        private FontAwesome.Sharp.IconButton icbHT_MayXuLy;
        private FontAwesome.Sharp.IconButton icbHT_BoIO;
        private FontAwesome.Sharp.IconButton icbHT_KetNoiCSDL;
        private FontAwesome.Sharp.IconButton icbHT_Backup;
        private System.Windows.Forms.ToolStripStatusLabel tsBackupWarning;
        private System.Windows.Forms.Timer timerBackupWarning;
        private FontAwesome.Sharp.IconButton icbHT_DoiMatKhau;
        private FontAwesome.Sharp.IconButton icbHT_QuantriNguoiDung;
        private FontAwesome.Sharp.IconButton icbHT_Roles;
        private FontAwesome.Sharp.IconButton icbDuLieu;
        private FontAwesome.Sharp.IconButton icbBaoCao;
        private System.Windows.Forms.Panel panelSubMenuDuLieu;
        private FontAwesome.Sharp.IconButton icbDL_DSBienSoCB;
        private FontAwesome.Sharp.IconButton icbDL_NguoiNhanCB;
        private FontAwesome.Sharp.IconButton icbDL_DSKhuonMatCB;
        private FontAwesome.Sharp.IconButton icbDL_DSDiemGS;
        private FontAwesome.Sharp.IconButton icbDL_DuLieuHeThong;
        private FontAwesome.Sharp.IconButton icbTroGiup;
        private System.Windows.Forms.Panel panelSubMenuTroGiup;
        private FontAwesome.Sharp.IconButton icbTG_GioiThieu;
        private FontAwesome.Sharp.IconButton icbTG_HDSD;
        private FontAwesome.Sharp.IconButton icbNon;
        private System.Windows.Forms.Panel panelMenu;
        private FontAwesome.Sharp.IconPictureBox iconCurrentChildForm;
        private System.Windows.Forms.Label labelTitleChildForm;
        private System.Windows.Forms.Label lblRuningMode;
        private FontAwesome.Sharp.IconButton btnMenu;
        private System.Windows.Forms.Label lblVach;
        private System.Windows.Forms.CheckBox chkHienThiAnh;
        private FontAwesome.Sharp.IconButton headerAccountButton;
        private FontAwesome.Sharp.IconButton headerLanguageButton;
        private System.Windows.Forms.ContextMenuStrip headerAccountMenu;
        private System.Windows.Forms.ToolStripLabel headerAccountName;
        private System.Windows.Forms.ToolStripSeparator headerAccountSeparator;
        private System.Windows.Forms.ToolStripMenuItem headerLoginItem;
        private System.Windows.Forms.ToolStripMenuItem headerChangePasswordItem;
        private System.Windows.Forms.ToolStripMenuItem headerLogoutItem;
        private System.Windows.Forms.ContextMenuStrip headerLanguageMenu;
        private System.Windows.Forms.ToolStripMenuItem headerVietnameseItem;
        private System.Windows.Forms.ToolStripMenuItem headerEnglishItem;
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
        private System.Windows.Forms.ToolStripMenuItem miMayXuLy;
        private System.Windows.Forms.ToolStripMenuItem miKetNoiCSDL;
        private System.Windows.Forms.ToolStripMenuItem miBackup;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem miExit;
        private System.Windows.Forms.ToolStripMenuItem msData;
        private System.Windows.Forms.ToolStripMenuItem miDuLieuHeThong;
        private System.Windows.Forms.ToolStripMenuItem miNguoiNhanCB;
        private System.Windows.Forms.ToolStripMenuItem miDSKhuonMatCanhBao;
        private System.Windows.Forms.ToolStripMenuItem miDSBienSoCanhBao;
        private System.Windows.Forms.ToolStripMenuItem danhSáchĐiểmGSToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem msReport;
        private System.Windows.Forms.ToolStripMenuItem miBC_SuKien;
        private System.Windows.Forms.ToolStripMenuItem miBC_Anh;
        private System.Windows.Forms.ToolStripMenuItem miBC_ThongKe;
        private System.Windows.Forms.ToolStripMenuItem miHT_NhatKy;
        private System.Windows.Forms.ToolStripMenuItem msHelp;
        private System.Windows.Forms.ToolStripMenuItem miHelp;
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
        private System.Windows.Forms.Panel panelReportHost;
        private System.Windows.Forms.Panel panelSubMenuBaoCao;
        private FontAwesome.Sharp.IconButton icbBC_ThongKe;
        private FontAwesome.Sharp.IconButton icbHT_NhatKy;
        private FontAwesome.Sharp.IconButton icbBC_Anh;
        private FontAwesome.Sharp.IconButton icbBC_SuKien;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.TableLayoutPanel tableLLayoutPanelCam;
        private System.Windows.Forms.Label label1;
    }
}

