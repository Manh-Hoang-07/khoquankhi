namespace STM_KhaiThac_AnNinh.Forms.Main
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
            this.tsLogin = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsMainDatabaseStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsDateTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.timerStatus = new System.Windows.Forms.Timer(this.components);
            this.ServerTime = new System.Windows.Forms.Timer(this.components);
            this.backgroundWorkerReloadDatabase = new System.ComponentModel.BackgroundWorker();
            this.databaseWorker = new System.ComponentModel.BackgroundWorker();
            this.btnLiveMonitor = new FontAwesome.Sharp.IconButton();
            this.lblRuningMode = new System.Windows.Forms.Label();
            this.btnBaoCaoSuKienKhuonMat = new FontAwesome.Sharp.IconButton();
            this.btnBaoCaoAnhKhuonMat = new FontAwesome.Sharp.IconButton();
            this.btnBaoCaoAnhAnNinh = new FontAwesome.Sharp.IconButton();
            this.btnBaoCaoDoiChieu = new FontAwesome.Sharp.IconButton();
            this.btnBaoCaoAnhBienSo = new FontAwesome.Sharp.IconButton();
            this.btnBaoCaoCapNhat = new FontAwesome.Sharp.IconButton();
            this.btnBaoCaoSuKienBienSo = new FontAwesome.Sharp.IconButton();
            this.btnBaoCaoLog = new FontAwesome.Sharp.IconButton();
            this.btnBaoCaoSuKienAnNinh = new FontAwesome.Sharp.IconButton();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.panelSubMenuTroGiup = new System.Windows.Forms.Panel();
            this.icbTG_GioiThieu = new FontAwesome.Sharp.IconButton();
            this.icbTG_HoTroOnline = new FontAwesome.Sharp.IconButton();
            this.icbTG_HDSD = new FontAwesome.Sharp.IconButton();
            this.icbTroGiup = new FontAwesome.Sharp.IconButton();
            this.panelSubMenuDuLieu = new System.Windows.Forms.Panel();
            this.icbDL_DSBienSoCB = new FontAwesome.Sharp.IconButton();
            this.icbDL_DSKhuonMatCB = new FontAwesome.Sharp.IconButton();
            this.icbDL_DSDiemGS = new FontAwesome.Sharp.IconButton();
            this.icbDL_DuLieuHeThong = new FontAwesome.Sharp.IconButton();
            this.icbDL_NguoiNhanCB = new FontAwesome.Sharp.IconButton();
            this.icbDuLieu = new FontAwesome.Sharp.IconButton();
            this.panelSubMenuHeThong = new System.Windows.Forms.Panel();
            this.icbBCLog = new FontAwesome.Sharp.IconButton();
            this.icbHT_TuyChon = new FontAwesome.Sharp.IconButton();
            this.icbHT_QuantriNguoiDung = new FontAwesome.Sharp.IconButton();
            this.icbHeThong = new FontAwesome.Sharp.IconButton();
            this.panelSubMenuBaoCao = new System.Windows.Forms.Panel();
            this.icbANAnh = new FontAwesome.Sharp.IconButton();
            this.icbANSuKien = new FontAwesome.Sharp.IconButton();
            this.icbBSAnh = new FontAwesome.Sharp.IconButton();
            this.icbBSSuKien = new FontAwesome.Sharp.IconButton();
            this.icbKMAnh = new FontAwesome.Sharp.IconButton();
            this.icbKMDoiChieu = new FontAwesome.Sharp.IconButton();
            this.icbKMSuKien = new FontAwesome.Sharp.IconButton();
            this.icbBaoCaoTrangThaiTB = new FontAwesome.Sharp.IconButton();
            this.icbTrangThaiThietBi = new FontAwesome.Sharp.IconButton();
            this.icbBCCapNhat = new FontAwesome.Sharp.IconButton();
            this.icbNon = new FontAwesome.Sharp.IconButton();
            this.icbBaoCao = new FontAwesome.Sharp.IconButton();
            this.icbTrangChu = new FontAwesome.Sharp.IconButton();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.labelWelcome = new System.Windows.Forms.Label();
            this.btnMenu = new FontAwesome.Sharp.IconButton();
            this.panelTilebar = new System.Windows.Forms.Panel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.msSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.miOperator = new System.Windows.Forms.ToolStripMenuItem();
            this.miChangePassword = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.miLogin = new System.Windows.Forms.ToolStripMenuItem();
            this.miLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparatorOption = new System.Windows.Forms.ToolStripSeparator();
            this.miOption = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.miExit = new System.Windows.Forms.ToolStripMenuItem();
            this.miDuLieu = new System.Windows.Forms.ToolStripMenuItem();
            this.miDuLieuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.miNguoiNhanCB = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiKhaiBaoKhuonMat = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiKhaiBaoBienSo = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiDanhSachDiemGS = new System.Windows.Forms.ToolStripMenuItem();
            this.msHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.miHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.miSupportOnline = new System.Windows.Forms.ToolStripMenuItem();
            this.miAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.labelTitleChildForm = new System.Windows.Forms.Label();
            this.iconCurrentChildForm = new FontAwesome.Sharp.IconPictureBox();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.btnMaximize = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAccount = new FontAwesome.Sharp.IconButton();
            this.cmsAccount = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miAccountChangePassword = new FontAwesome.Sharp.IconMenuItem();
            this.miAccountLogout = new FontAwesome.Sharp.IconMenuItem();
            this.miAccountLogin = new FontAwesome.Sharp.IconMenuItem();
            this.lblAccountName = new System.Windows.Forms.ToolStripLabel();
            this.sepAccount = new System.Windows.Forms.ToolStripSeparator();
            this.cmsAccount.SuspendLayout();
            this.btnLanguage = new FontAwesome.Sharp.IconButton();
            this.cmsLanguage = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miLanguageVietnamese = new System.Windows.Forms.ToolStripMenuItem();
            this.miLanguageEnglish = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsLanguage.SuspendLayout();
            this.panelBaoCao = new System.Windows.Forms.Panel();
            this.statusStrip1.SuspendLayout();
            this.panelMenu.SuspendLayout();
            this.panelSubMenuTroGiup.SuspendLayout();
            this.panelSubMenuDuLieu.SuspendLayout();
            this.panelSubMenuHeThong.SuspendLayout();
            this.panelSubMenuBaoCao.SuspendLayout();
            this.panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelTilebar.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconCurrentChildForm)).BeginInit();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsLogin,
            this.tsMainDatabaseStatus,
            this.tsStatus,
            this.tsDateTime});
            resources.ApplyResources(this.statusStrip1, "statusStrip1");
            this.statusStrip1.Name = "statusStrip1";
            // 
            // tsLogin
            // 
            this.tsLogin.BackColor = System.Drawing.SystemColors.Control;
            this.tsLogin.Name = "tsLogin";
            resources.ApplyResources(this.tsLogin, "tsLogin");
            // 
            // tsMainDatabaseStatus
            // 
            this.tsMainDatabaseStatus.Name = "tsMainDatabaseStatus";
            resources.ApplyResources(this.tsMainDatabaseStatus, "tsMainDatabaseStatus");
            // 
            // tsStatus
            // 
            this.tsStatus.Name = "tsStatus";
            resources.ApplyResources(this.tsStatus, "tsStatus");
            this.tsStatus.Spring = true;
            // 
            // tsDateTime
            // 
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
            // 
            // databaseWorker
            // 
            this.databaseWorker.WorkerSupportsCancellation = true;
            this.databaseWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.databaseWorker_DoWork);
            // 
            // btnLiveMonitor
            // 
            this.btnLiveMonitor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            resources.ApplyResources(this.btnLiveMonitor, "btnLiveMonitor");
            this.btnLiveMonitor.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            this.btnLiveMonitor.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DeepPink;
            this.btnLiveMonitor.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Orange;
            this.btnLiveMonitor.ForeColor = System.Drawing.Color.White;
            this.btnLiveMonitor.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnLiveMonitor.IconColor = System.Drawing.Color.Black;
            this.btnLiveMonitor.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnLiveMonitor.Name = "btnLiveMonitor";
            this.btnLiveMonitor.UseVisualStyleBackColor = false;
            this.btnLiveMonitor.Click += new System.EventHandler(this.btnLiveMonitor_Click);
            // 
            // lblRuningMode
            // 
            resources.ApplyResources(this.lblRuningMode, "lblRuningMode");
            this.lblRuningMode.BackColor = System.Drawing.Color.Transparent;
            this.lblRuningMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblRuningMode.ForeColor = System.Drawing.Color.White;
            this.lblRuningMode.Name = "lblRuningMode";
            this.lblRuningMode.Visible = false;
            // 
            // btnBaoCaoSuKienKhuonMat
            // 
            this.btnBaoCaoSuKienKhuonMat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            resources.ApplyResources(this.btnBaoCaoSuKienKhuonMat, "btnBaoCaoSuKienKhuonMat");
            this.btnBaoCaoSuKienKhuonMat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            this.btnBaoCaoSuKienKhuonMat.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DeepPink;
            this.btnBaoCaoSuKienKhuonMat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Orange;
            this.btnBaoCaoSuKienKhuonMat.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnBaoCaoSuKienKhuonMat.IconColor = System.Drawing.Color.Black;
            this.btnBaoCaoSuKienKhuonMat.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnBaoCaoSuKienKhuonMat.Name = "btnBaoCaoSuKienKhuonMat";
            this.btnBaoCaoSuKienKhuonMat.UseVisualStyleBackColor = false;
            this.btnBaoCaoSuKienKhuonMat.Click += new System.EventHandler(this.btnBaoCaoSuKienKhuonMat_Click);
            // 
            // btnBaoCaoAnhKhuonMat
            // 
            this.btnBaoCaoAnhKhuonMat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            resources.ApplyResources(this.btnBaoCaoAnhKhuonMat, "btnBaoCaoAnhKhuonMat");
            this.btnBaoCaoAnhKhuonMat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            this.btnBaoCaoAnhKhuonMat.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DeepPink;
            this.btnBaoCaoAnhKhuonMat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Orange;
            this.btnBaoCaoAnhKhuonMat.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnBaoCaoAnhKhuonMat.IconColor = System.Drawing.Color.Black;
            this.btnBaoCaoAnhKhuonMat.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnBaoCaoAnhKhuonMat.Name = "btnBaoCaoAnhKhuonMat";
            this.btnBaoCaoAnhKhuonMat.UseVisualStyleBackColor = false;
            this.btnBaoCaoAnhKhuonMat.Click += new System.EventHandler(this.btnBaoCaoAnhKhuonMat_Click);
            // 
            // btnBaoCaoAnhAnNinh
            // 
            this.btnBaoCaoAnhAnNinh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            resources.ApplyResources(this.btnBaoCaoAnhAnNinh, "btnBaoCaoAnhAnNinh");
            this.btnBaoCaoAnhAnNinh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            this.btnBaoCaoAnhAnNinh.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DeepPink;
            this.btnBaoCaoAnhAnNinh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Orange;
            this.btnBaoCaoAnhAnNinh.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnBaoCaoAnhAnNinh.IconColor = System.Drawing.Color.Black;
            this.btnBaoCaoAnhAnNinh.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnBaoCaoAnhAnNinh.Name = "btnBaoCaoAnhAnNinh";
            this.btnBaoCaoAnhAnNinh.UseVisualStyleBackColor = false;
            this.btnBaoCaoAnhAnNinh.Click += new System.EventHandler(this.btnBaoCaoAnhAnNinh_Click);
            // 
            // btnBaoCaoDoiChieu
            // 
            this.btnBaoCaoDoiChieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            resources.ApplyResources(this.btnBaoCaoDoiChieu, "btnBaoCaoDoiChieu");
            this.btnBaoCaoDoiChieu.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            this.btnBaoCaoDoiChieu.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DeepPink;
            this.btnBaoCaoDoiChieu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Orange;
            this.btnBaoCaoDoiChieu.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnBaoCaoDoiChieu.IconColor = System.Drawing.Color.Black;
            this.btnBaoCaoDoiChieu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnBaoCaoDoiChieu.Name = "btnBaoCaoDoiChieu";
            this.btnBaoCaoDoiChieu.UseVisualStyleBackColor = false;
            this.btnBaoCaoDoiChieu.Click += new System.EventHandler(this.btnBaoCaoDoiChieu_Click);
            // 
            // btnBaoCaoAnhBienSo
            // 
            this.btnBaoCaoAnhBienSo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            resources.ApplyResources(this.btnBaoCaoAnhBienSo, "btnBaoCaoAnhBienSo");
            this.btnBaoCaoAnhBienSo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            this.btnBaoCaoAnhBienSo.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DeepPink;
            this.btnBaoCaoAnhBienSo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Orange;
            this.btnBaoCaoAnhBienSo.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnBaoCaoAnhBienSo.IconColor = System.Drawing.Color.Black;
            this.btnBaoCaoAnhBienSo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnBaoCaoAnhBienSo.Name = "btnBaoCaoAnhBienSo";
            this.btnBaoCaoAnhBienSo.UseVisualStyleBackColor = false;
            this.btnBaoCaoAnhBienSo.Click += new System.EventHandler(this.btnBaoCaoAnhBienSo_Click);
            // 
            // btnBaoCaoCapNhat
            // 
            this.btnBaoCaoCapNhat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            resources.ApplyResources(this.btnBaoCaoCapNhat, "btnBaoCaoCapNhat");
            this.btnBaoCaoCapNhat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            this.btnBaoCaoCapNhat.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DeepPink;
            this.btnBaoCaoCapNhat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Orange;
            this.btnBaoCaoCapNhat.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnBaoCaoCapNhat.IconColor = System.Drawing.Color.Black;
            this.btnBaoCaoCapNhat.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnBaoCaoCapNhat.Name = "btnBaoCaoCapNhat";
            this.btnBaoCaoCapNhat.UseVisualStyleBackColor = false;
            this.btnBaoCaoCapNhat.Click += new System.EventHandler(this.btnBaoCaoCapNhat_Click);
            // 
            // btnBaoCaoSuKienBienSo
            // 
            this.btnBaoCaoSuKienBienSo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            resources.ApplyResources(this.btnBaoCaoSuKienBienSo, "btnBaoCaoSuKienBienSo");
            this.btnBaoCaoSuKienBienSo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            this.btnBaoCaoSuKienBienSo.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DeepPink;
            this.btnBaoCaoSuKienBienSo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Orange;
            this.btnBaoCaoSuKienBienSo.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnBaoCaoSuKienBienSo.IconColor = System.Drawing.Color.Black;
            this.btnBaoCaoSuKienBienSo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnBaoCaoSuKienBienSo.Name = "btnBaoCaoSuKienBienSo";
            this.btnBaoCaoSuKienBienSo.UseVisualStyleBackColor = false;
            this.btnBaoCaoSuKienBienSo.Click += new System.EventHandler(this.btnBaoCaoSuKienBienSo_Click);
            // 
            // btnBaoCaoLog
            // 
            this.btnBaoCaoLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            resources.ApplyResources(this.btnBaoCaoLog, "btnBaoCaoLog");
            this.btnBaoCaoLog.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            this.btnBaoCaoLog.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DeepPink;
            this.btnBaoCaoLog.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Orange;
            this.btnBaoCaoLog.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnBaoCaoLog.IconColor = System.Drawing.Color.Black;
            this.btnBaoCaoLog.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnBaoCaoLog.Name = "btnBaoCaoLog";
            this.btnBaoCaoLog.UseVisualStyleBackColor = false;
            this.btnBaoCaoLog.Click += new System.EventHandler(this.btnBaoCaoLog_Click);
            // 
            // btnBaoCaoSuKienAnNinh
            // 
            this.btnBaoCaoSuKienAnNinh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            resources.ApplyResources(this.btnBaoCaoSuKienAnNinh, "btnBaoCaoSuKienAnNinh");
            this.btnBaoCaoSuKienAnNinh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(33)))), ((int)(((byte)(74)))));
            this.btnBaoCaoSuKienAnNinh.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DeepPink;
            this.btnBaoCaoSuKienAnNinh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Orange;
            this.btnBaoCaoSuKienAnNinh.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnBaoCaoSuKienAnNinh.IconColor = System.Drawing.Color.Black;
            this.btnBaoCaoSuKienAnNinh.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnBaoCaoSuKienAnNinh.Name = "btnBaoCaoSuKienAnNinh";
            this.btnBaoCaoSuKienAnNinh.UseVisualStyleBackColor = false;
            this.btnBaoCaoSuKienAnNinh.Click += new System.EventHandler(this.btnBaoCaoSuKienAnNinh_Click);
            // 
            // panelMenu
            // 
            resources.ApplyResources(this.panelMenu, "panelMenu");
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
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
            this.panelMenu.Controls.Add(this.panelLogo);
            this.panelMenu.Name = "panelMenu";
            // 
            // panelSubMenuTroGiup
            // 
            this.panelSubMenuTroGiup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.panelSubMenuTroGiup.Controls.Add(this.icbTG_GioiThieu);
            this.panelSubMenuTroGiup.Controls.Add(this.icbTG_HoTroOnline);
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
            this.icbTG_GioiThieu.Tag = "About";
            this.icbTG_GioiThieu.UseVisualStyleBackColor = false;
            this.icbTG_GioiThieu.Click += new System.EventHandler(this.icbTG_GioiThieu_Click);
            // 
            // icbTG_HoTroOnline
            // 
            this.icbTG_HoTroOnline.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbTG_HoTroOnline, "icbTG_HoTroOnline");
            this.icbTG_HoTroOnline.FlatAppearance.BorderSize = 0;
            this.icbTG_HoTroOnline.ForeColor = System.Drawing.Color.White;
            this.icbTG_HoTroOnline.IconChar = FontAwesome.Sharp.IconChar.PhoneSquare;
            this.icbTG_HoTroOnline.IconColor = System.Drawing.Color.White;
            this.icbTG_HoTroOnline.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbTG_HoTroOnline.IconSize = 20;
            this.icbTG_HoTroOnline.Name = "icbTG_HoTroOnline";
            this.icbTG_HoTroOnline.Tag = "Online support";
            this.icbTG_HoTroOnline.UseVisualStyleBackColor = false;
            this.icbTG_HoTroOnline.Click += new System.EventHandler(this.icbTG_HoTroOnline_Click);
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
            this.icbTG_HDSD.Tag = "User manual";
            this.icbTG_HDSD.UseVisualStyleBackColor = false;
            this.icbTG_HDSD.Click += new System.EventHandler(this.icbTG_HDSD_Click);
            // 
            // icbTroGiup
            // 
            this.icbTroGiup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            resources.ApplyResources(this.icbTroGiup, "icbTroGiup");
            this.icbTroGiup.FlatAppearance.BorderSize = 0;
            this.icbTroGiup.ForeColor = System.Drawing.Color.White;
            this.icbTroGiup.IconChar = FontAwesome.Sharp.IconChar.Headset;
            this.icbTroGiup.IconColor = System.Drawing.Color.White;
            this.icbTroGiup.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbTroGiup.IconSize = 30;
            this.icbTroGiup.Name = "icbTroGiup";
            this.icbTroGiup.Tag = "SUPPORT";
            this.icbTroGiup.UseVisualStyleBackColor = false;
            this.icbTroGiup.Click += new System.EventHandler(this.icbTroGiup_Click);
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
            this.icbDL_NguoiNhanCB.Dock = System.Windows.Forms.DockStyle.Top;
            this.icbDL_NguoiNhanCB.FlatAppearance.BorderSize = 0;
            this.icbDL_NguoiNhanCB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.icbDL_NguoiNhanCB.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.icbDL_NguoiNhanCB.ForeColor = System.Drawing.Color.White;
            this.icbDL_NguoiNhanCB.IconChar = FontAwesome.Sharp.IconChar.UsersRays;
            this.icbDL_NguoiNhanCB.IconColor = System.Drawing.Color.White;
            this.icbDL_NguoiNhanCB.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbDL_NguoiNhanCB.IconSize = 20;
            this.icbDL_NguoiNhanCB.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.icbDL_NguoiNhanCB.Name = "icbDL_NguoiNhanCB";
            this.icbDL_NguoiNhanCB.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.icbDL_NguoiNhanCB.Size = new System.Drawing.Size(213, 40);
            this.icbDL_NguoiNhanCB.Tag = "Alert recipients";
            this.icbDL_NguoiNhanCB.Text = "   Người nhận cảnh báo";
            this.icbDL_NguoiNhanCB.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.icbDL_NguoiNhanCB.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.icbDL_NguoiNhanCB.UseVisualStyleBackColor = false;
            this.icbDL_NguoiNhanCB.Click += new System.EventHandler(this.icbDL_NguoiNhanCB_Click);            // 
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
            this.icbDL_DSBienSoCB.Tag = "Register Vehicle";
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
            this.icbDL_DSKhuonMatCB.Tag = "Register face";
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
            this.icbDL_DSDiemGS.Tag = "Locations";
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
            this.icbDL_DuLieuHeThong.Tag = "System data";
            this.icbDL_DuLieuHeThong.UseVisualStyleBackColor = false;
            this.icbDL_DuLieuHeThong.Click += new System.EventHandler(this.icbDL_DuLieuHeThong_Click);
            // 
            // icbDuLieu
            // 
            this.icbDuLieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            resources.ApplyResources(this.icbDuLieu, "icbDuLieu");
            this.icbDuLieu.FlatAppearance.BorderSize = 0;
            this.icbDuLieu.ForeColor = System.Drawing.Color.White;
            this.icbDuLieu.IconChar = FontAwesome.Sharp.IconChar.TableList;
            this.icbDuLieu.IconColor = System.Drawing.Color.White;
            this.icbDuLieu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbDuLieu.IconSize = 30;
            this.icbDuLieu.Name = "icbDuLieu";
            this.icbDuLieu.Tag = "DATA";
            this.icbDuLieu.UseVisualStyleBackColor = false;
            this.icbDuLieu.Click += new System.EventHandler(this.icbDuLieu_Click);
            // 
            // panelSubMenuHeThong
            // 
            this.panelSubMenuHeThong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.panelSubMenuHeThong.Controls.Add(this.icbBCLog);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_TuyChon);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_QuantriNguoiDung);
            resources.ApplyResources(this.panelSubMenuHeThong, "panelSubMenuHeThong");
            this.panelSubMenuHeThong.Name = "panelSubMenuHeThong";
            // 
            // icbBCLog
            // 
            this.icbBCLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbBCLog, "icbBCLog");
            this.icbBCLog.FlatAppearance.BorderSize = 0;
            this.icbBCLog.ForeColor = System.Drawing.Color.White;
            this.icbBCLog.IconChar = FontAwesome.Sharp.IconChar.Viber;
            this.icbBCLog.IconColor = System.Drawing.Color.White;
            this.icbBCLog.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBCLog.IconSize = 20;
            this.icbBCLog.Name = "icbBCLog";
            this.icbBCLog.Tag = "Logs";
            this.icbBCLog.UseVisualStyleBackColor = false;
            this.icbBCLog.Click += new System.EventHandler(this.icbBCLog_Click);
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
            this.icbHT_TuyChon.Tag = "Option";
            this.icbHT_TuyChon.UseVisualStyleBackColor = false;
            this.icbHT_TuyChon.Click += new System.EventHandler(this.icbHT_TuyChon_Click);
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
            this.icbHT_QuantriNguoiDung.Tag = "Users";
            this.icbHT_QuantriNguoiDung.UseVisualStyleBackColor = false;
            this.icbHT_QuantriNguoiDung.Click += new System.EventHandler(this.icbHT_QuantriNguoiDung_Click);
            // 
            // icbHeThong
            // 
            this.icbHeThong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            resources.ApplyResources(this.icbHeThong, "icbHeThong");
            this.icbHeThong.FlatAppearance.BorderSize = 0;
            this.icbHeThong.ForeColor = System.Drawing.Color.White;
            this.icbHeThong.IconChar = FontAwesome.Sharp.IconChar.Computer;
            this.icbHeThong.IconColor = System.Drawing.Color.White;
            this.icbHeThong.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.icbHeThong.IconSize = 30;
            this.icbHeThong.Name = "icbHeThong";
            this.icbHeThong.Tag = "SYSTEM";
            this.icbHeThong.UseVisualStyleBackColor = false;
            this.icbHeThong.Click += new System.EventHandler(this.icbHeThong_Click);
            // 
            // panelSubMenuBaoCao
            // 
            this.panelSubMenuBaoCao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.panelSubMenuBaoCao.Controls.Add(this.icbANAnh);
            this.panelSubMenuBaoCao.Controls.Add(this.icbANSuKien);
            this.panelSubMenuBaoCao.Controls.Add(this.icbBSAnh);
            this.panelSubMenuBaoCao.Controls.Add(this.icbBSSuKien);
            this.panelSubMenuBaoCao.Controls.Add(this.icbKMAnh);
            this.panelSubMenuBaoCao.Controls.Add(this.icbKMDoiChieu);
            this.panelSubMenuBaoCao.Controls.Add(this.icbKMSuKien);
            this.panelSubMenuBaoCao.Controls.Add(this.icbBaoCaoTrangThaiTB);
            this.panelSubMenuBaoCao.Controls.Add(this.icbTrangThaiThietBi);
            this.panelSubMenuBaoCao.Controls.Add(this.icbBCCapNhat);
            resources.ApplyResources(this.panelSubMenuBaoCao, "panelSubMenuBaoCao");
            this.panelSubMenuBaoCao.Name = "panelSubMenuBaoCao";
            // 
            // icbANAnh
            // 
            this.icbANAnh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbANAnh, "icbANAnh");
            this.icbANAnh.FlatAppearance.BorderSize = 0;
            this.icbANAnh.ForeColor = System.Drawing.Color.White;
            this.icbANAnh.IconChar = FontAwesome.Sharp.IconChar.PeopleLine;
            this.icbANAnh.IconColor = System.Drawing.Color.White;
            this.icbANAnh.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbANAnh.IconSize = 20;
            this.icbANAnh.Name = "icbANAnh";
            this.icbANAnh.Tag = "Security photos";
            this.icbANAnh.UseVisualStyleBackColor = false;
            this.icbANAnh.Click += new System.EventHandler(this.icbANAnh_Click);
            // 
            // icbANSuKien
            // 
            this.icbANSuKien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbANSuKien, "icbANSuKien");
            this.icbANSuKien.FlatAppearance.BorderSize = 0;
            this.icbANSuKien.ForeColor = System.Drawing.Color.White;
            this.icbANSuKien.IconChar = FontAwesome.Sharp.IconChar.PeopleGroup;
            this.icbANSuKien.IconColor = System.Drawing.Color.White;
            this.icbANSuKien.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbANSuKien.IconSize = 20;
            this.icbANSuKien.Name = "icbANSuKien";
            this.icbANSuKien.Tag = "Security events";
            this.icbANSuKien.UseVisualStyleBackColor = false;
            this.icbANSuKien.Click += new System.EventHandler(this.icbANSuKien_Click);
            // 
            // icbBSAnh
            // 
            this.icbBSAnh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbBSAnh, "icbBSAnh");
            this.icbBSAnh.FlatAppearance.BorderSize = 0;
            this.icbBSAnh.ForeColor = System.Drawing.Color.White;
            this.icbBSAnh.IconChar = FontAwesome.Sharp.IconChar.Images;
            this.icbBSAnh.IconColor = System.Drawing.Color.White;
            this.icbBSAnh.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBSAnh.IconSize = 20;
            this.icbBSAnh.Name = "icbBSAnh";
            this.icbBSAnh.Tag = "Report LPR photos";
            this.icbBSAnh.UseVisualStyleBackColor = false;
            this.icbBSAnh.Click += new System.EventHandler(this.icbBSAnh_Click);
            // 
            // icbBSSuKien
            // 
            this.icbBSSuKien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbBSSuKien, "icbBSSuKien");
            this.icbBSSuKien.FlatAppearance.BorderSize = 0;
            this.icbBSSuKien.ForeColor = System.Drawing.Color.White;
            this.icbBSSuKien.IconChar = FontAwesome.Sharp.IconChar.Car;
            this.icbBSSuKien.IconColor = System.Drawing.Color.White;
            this.icbBSSuKien.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBSSuKien.IconSize = 20;
            this.icbBSSuKien.Name = "icbBSSuKien";
            this.icbBSSuKien.Tag = "License plate event";
            this.icbBSSuKien.UseVisualStyleBackColor = false;
            this.icbBSSuKien.Click += new System.EventHandler(this.icbBSSuKien_Click);
            // 
            // icbKMAnh
            // 
            resources.ApplyResources(this.icbKMAnh, "icbKMAnh");
            this.icbKMAnh.FlatAppearance.BorderSize = 0;
            this.icbKMAnh.ForeColor = System.Drawing.Color.White;
            this.icbKMAnh.IconChar = FontAwesome.Sharp.IconChar.Image;
            this.icbKMAnh.IconColor = System.Drawing.Color.White;
            this.icbKMAnh.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbKMAnh.IconSize = 20;
            this.icbKMAnh.Name = "icbKMAnh";
            this.icbKMAnh.Tag = "Report facial photos";
            this.icbKMAnh.UseVisualStyleBackColor = true;
            this.icbKMAnh.Click += new System.EventHandler(this.icbKMAnh_Click);
            // 
            // icbKMDoiChieu
            // 
            resources.ApplyResources(this.icbKMDoiChieu, "icbKMDoiChieu");
            this.icbKMDoiChieu.FlatAppearance.BorderSize = 0;
            this.icbKMDoiChieu.ForeColor = System.Drawing.Color.White;
            this.icbKMDoiChieu.IconChar = FontAwesome.Sharp.IconChar.AddressBook;
            this.icbKMDoiChieu.IconColor = System.Drawing.Color.White;
            this.icbKMDoiChieu.IconFont = FontAwesome.Sharp.IconFont.Regular;
            this.icbKMDoiChieu.IconSize = 20;
            this.icbKMDoiChieu.Name = "icbKMDoiChieu";
            this.icbKMDoiChieu.Tag = "Face comparison ";
            this.icbKMDoiChieu.UseVisualStyleBackColor = true;
            this.icbKMDoiChieu.Click += new System.EventHandler(this.icbKMDoiChieu_Click);
            // 
            // icbKMSuKien
            // 
            resources.ApplyResources(this.icbKMSuKien, "icbKMSuKien");
            this.icbKMSuKien.FlatAppearance.BorderSize = 0;
            this.icbKMSuKien.ForeColor = System.Drawing.Color.White;
            this.icbKMSuKien.IconChar = FontAwesome.Sharp.IconChar.FaceMeh;
            this.icbKMSuKien.IconColor = System.Drawing.Color.White;
            this.icbKMSuKien.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbKMSuKien.IconSize = 20;
            this.icbKMSuKien.Name = "icbKMSuKien";
            this.icbKMSuKien.Tag = "Facial events";
            this.icbKMSuKien.UseVisualStyleBackColor = true;
            this.icbKMSuKien.Click += new System.EventHandler(this.icbKMSuKien_Click);
            // 
            // icbBaoCaoTrangThaiTB
            // 
            this.icbBaoCaoTrangThaiTB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbBaoCaoTrangThaiTB, "icbBaoCaoTrangThaiTB");
            this.icbBaoCaoTrangThaiTB.FlatAppearance.BorderSize = 0;
            this.icbBaoCaoTrangThaiTB.ForeColor = System.Drawing.Color.White;
            this.icbBaoCaoTrangThaiTB.IconChar = FontAwesome.Sharp.IconChar.SolarPanel;
            this.icbBaoCaoTrangThaiTB.IconColor = System.Drawing.Color.White;
            this.icbBaoCaoTrangThaiTB.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBaoCaoTrangThaiTB.IconSize = 20;
            this.icbBaoCaoTrangThaiTB.Name = "icbBaoCaoTrangThaiTB";
            this.icbBaoCaoTrangThaiTB.Tag = "Security photos";
            this.icbBaoCaoTrangThaiTB.UseVisualStyleBackColor = false;
            this.icbBaoCaoTrangThaiTB.Click += new System.EventHandler(this.icbBaoCaoTrangThaiTB_Click);
            // 
            // icbTrangThaiThietBi
            // 
            this.icbTrangThaiThietBi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbTrangThaiThietBi, "icbTrangThaiThietBi");
            this.icbTrangThaiThietBi.FlatAppearance.BorderSize = 0;
            this.icbTrangThaiThietBi.ForeColor = System.Drawing.Color.White;
            this.icbTrangThaiThietBi.IconChar = FontAwesome.Sharp.IconChar.Microchip;
            this.icbTrangThaiThietBi.IconColor = System.Drawing.Color.White;
            this.icbTrangThaiThietBi.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbTrangThaiThietBi.IconSize = 20;
            this.icbTrangThaiThietBi.Name = "icbTrangThaiThietBi";
            this.icbTrangThaiThietBi.Tag = "Security photos";
            this.icbTrangThaiThietBi.UseVisualStyleBackColor = false;
            this.icbTrangThaiThietBi.Click += new System.EventHandler(this.icbTrangThaiThietBi_Click);
            // 
            // icbBCCapNhat
            // 
            this.icbBCCapNhat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbBCCapNhat, "icbBCCapNhat");
            this.icbBCCapNhat.FlatAppearance.BorderSize = 0;
            this.icbBCCapNhat.ForeColor = System.Drawing.Color.White;
            this.icbBCCapNhat.IconChar = FontAwesome.Sharp.IconChar.WifiStrong;
            this.icbBCCapNhat.IconColor = System.Drawing.Color.White;
            this.icbBCCapNhat.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBCCapNhat.IconSize = 20;
            this.icbBCCapNhat.Name = "icbBCCapNhat";
            this.icbBCCapNhat.Tag = "Realtime";
            this.icbBCCapNhat.UseVisualStyleBackColor = false;
            this.icbBCCapNhat.Click += new System.EventHandler(this.icbBCCapNhat_Click);
            // 
            // icbNon
            // 
            this.icbNon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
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
            // icbBaoCao
            // 
            this.icbBaoCao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            resources.ApplyResources(this.icbBaoCao, "icbBaoCao");
            this.icbBaoCao.FlatAppearance.BorderSize = 0;
            this.icbBaoCao.ForeColor = System.Drawing.Color.White;
            this.icbBaoCao.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlassChart;
            this.icbBaoCao.IconColor = System.Drawing.Color.White;
            this.icbBaoCao.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBaoCao.IconSize = 30;
            this.icbBaoCao.Name = "icbBaoCao";
            this.icbBaoCao.Tag = "REPORTS";
            this.icbBaoCao.UseVisualStyleBackColor = false;
            this.icbBaoCao.Click += new System.EventHandler(this.icbBaoCao_Click);
            // 
            // icbTrangChu
            // 
            this.icbTrangChu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            resources.ApplyResources(this.icbTrangChu, "icbTrangChu");
            this.icbTrangChu.FlatAppearance.BorderSize = 0;
            this.icbTrangChu.ForeColor = System.Drawing.Color.White;
            this.icbTrangChu.IconChar = FontAwesome.Sharp.IconChar.House;
            this.icbTrangChu.IconColor = System.Drawing.Color.White;
            this.icbTrangChu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbTrangChu.IconSize = 30;
            this.icbTrangChu.Name = "icbTrangChu";
            this.icbTrangChu.Tag = "HOME";
            this.icbTrangChu.UseVisualStyleBackColor = false;
            this.icbTrangChu.Click += new System.EventHandler(this.icbHome_Click);
            // 
            // panelLogo
            // 
            this.panelLogo.Controls.Add(this.pictureBox1);
            this.panelLogo.Controls.Add(this.labelWelcome);
            resources.ApplyResources(this.panelLogo, "panelLogo");
            this.panelLogo.Name = "panelLogo";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.oemlogo1;
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // labelWelcome
            // 
            this.labelWelcome.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.labelWelcome, "labelWelcome");
            this.labelWelcome.ForeColor = System.Drawing.Color.Red;
            this.labelWelcome.Name = "labelWelcome";
            this.labelWelcome.DoubleClick += new System.EventHandler(this.labelWelcome_DoubleClick);
            // 
            // btnMenu
            // 
            this.btnMenu.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnMenu, "btnMenu");
            this.btnMenu.IconChar = FontAwesome.Sharp.IconChar.Navicon;
            this.btnMenu.IconColor = System.Drawing.Color.WhiteSmoke;
            this.btnMenu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnMenu.IconSize = 28;
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.UseVisualStyleBackColor = true;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // panelTilebar
            // 
            this.panelTilebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.panelTilebar.Controls.Add(this.btnLanguage);
            this.panelTilebar.Controls.Add(this.btnAccount);
            this.panelTilebar.Controls.Add(this.menuStrip1);
            this.panelTilebar.Controls.Add(this.label1);
            this.panelTilebar.Controls.Add(this.btnMenu);
            this.panelTilebar.Controls.Add(this.lblRuningMode);
            this.panelTilebar.Controls.Add(this.btnLiveMonitor);
            this.panelTilebar.Controls.Add(this.labelTitleChildForm);
            this.panelTilebar.Controls.Add(this.btnBaoCaoSuKienKhuonMat);
            this.panelTilebar.Controls.Add(this.iconCurrentChildForm);
            this.panelTilebar.Controls.Add(this.btnMinimize);
            this.panelTilebar.Controls.Add(this.btnBaoCaoAnhKhuonMat);
            this.panelTilebar.Controls.Add(this.btnMaximize);
            this.panelTilebar.Controls.Add(this.btnBaoCaoAnhAnNinh);
            this.panelTilebar.Controls.Add(this.btnClose);
            this.panelTilebar.Controls.Add(this.btnBaoCaoDoiChieu);
            this.panelTilebar.Controls.Add(this.btnBaoCaoSuKienAnNinh);
            this.panelTilebar.Controls.Add(this.btnBaoCaoAnhBienSo);
            this.panelTilebar.Controls.Add(this.btnBaoCaoLog);
            this.panelTilebar.Controls.Add(this.btnBaoCaoSuKienBienSo);
            this.panelTilebar.Controls.Add(this.btnBaoCaoCapNhat);
            resources.ApplyResources(this.panelTilebar, "panelTilebar");
            this.panelTilebar.ForeColor = System.Drawing.Color.White;
            this.panelTilebar.Name = "panelTilebar";
            this.panelTilebar.Click += new System.EventHandler(this.panelTilebar_Click);
            this.panelTilebar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelTitleBar_MouseDown);
            // 
            // btnAccount
            // 
            this.btnAccount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAccount.BackColor = System.Drawing.Color.Transparent;
            this.btnAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccount.FlatAppearance.BorderSize = 0;
            this.btnAccount.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.btnAccount.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.btnAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccount.IconChar = FontAwesome.Sharp.IconChar.UserCircle;
            this.btnAccount.IconColor = System.Drawing.Color.White;
            this.btnAccount.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnAccount.IconSize = 24;
            this.btnAccount.Location = new System.Drawing.Point(846, 0);
            this.btnAccount.Name = "btnAccount";
            this.btnAccount.Size = new System.Drawing.Size(46, 45);
            this.btnAccount.TabStop = false;
            this.btnAccount.UseVisualStyleBackColor = false;
            this.btnAccount.Click += new System.EventHandler(this.btnAccount_Click);
            // 
            // cmsAccount
            // 
            this.cmsAccount.Font = new System.Drawing.Font("Arial", 10F);
            this.cmsAccount.ImageScalingSize = new System.Drawing.Size(18, 18);
            this.cmsAccount.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblAccountName,
            this.sepAccount,
            this.miAccountLogin,
            this.miAccountChangePassword,
            this.miAccountLogout});
            this.cmsAccount.Padding = new System.Windows.Forms.Padding(4, 4, 16, 4);
            this.cmsAccount.Name = "cmsAccount";
            this.cmsAccount.ShowImageMargin = true;
            // 
            // lblAccountName
            // 
            this.lblAccountName.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblAccountName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblAccountName.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.lblAccountName.Name = "lblAccountName";
            // 
            // sepAccount
            // 
            this.sepAccount.Name = "sepAccount";
            this.sepAccount.Size = new System.Drawing.Size(217, 6);
            // 
            // miAccountLogin
            // 
            this.miAccountLogin.IconChar = FontAwesome.Sharp.IconChar.SignInAlt;
            this.miAccountLogin.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.miAccountLogin.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.miAccountLogin.Name = "miAccountLogin";
            this.miAccountLogin.IconSize = 18;
            this.miAccountLogin.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.miAccountLogin.Text = "Đăng nhập";
            this.miAccountLogin.Click += new System.EventHandler(this.miAccountLogin_Click);
            // 
            // miAccountChangePassword
            // 
            this.miAccountChangePassword.IconChar = FontAwesome.Sharp.IconChar.Key;
            this.miAccountChangePassword.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.miAccountChangePassword.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.miAccountChangePassword.Name = "miAccountChangePassword";
            this.miAccountChangePassword.IconSize = 18;
            this.miAccountChangePassword.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.miAccountChangePassword.Text = "Đổi mật khẩu";
            this.miAccountChangePassword.Click += new System.EventHandler(this.miChangePassword_Click);
            // 
            // miAccountLogout
            // 
            this.miAccountLogout.IconChar = FontAwesome.Sharp.IconChar.SignOutAlt;
            this.miAccountLogout.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.miAccountLogout.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.miAccountLogout.Name = "miAccountLogout";
            this.miAccountLogout.IconSize = 18;
            this.miAccountLogout.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.miAccountLogout.Text = "Đăng xuất";
            this.miAccountLogout.Click += new System.EventHandler(this.miAccountLogout_Click);
            // 
            // btnLanguage
            // 
            this.btnLanguage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLanguage.BackColor = System.Drawing.Color.Transparent;
            this.btnLanguage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLanguage.FlatAppearance.BorderSize = 0;
            this.btnLanguage.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.btnLanguage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.btnLanguage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLanguage.IconChar = FontAwesome.Sharp.IconChar.Globe;
            this.btnLanguage.IconColor = System.Drawing.Color.White;
            this.btnLanguage.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnLanguage.IconSize = 24;
            this.btnLanguage.Location = new System.Drawing.Point(800, 0);
            this.btnLanguage.Name = "btnLanguage";
            this.btnLanguage.Size = new System.Drawing.Size(46, 45);
            this.btnLanguage.TabStop = false;
            this.btnLanguage.UseVisualStyleBackColor = false;
            this.btnLanguage.Click += new System.EventHandler(this.btnLanguage_Click);
            // 
            // cmsLanguage
            // 
            this.cmsLanguage.Font = new System.Drawing.Font("Arial", 10F);
            this.cmsLanguage.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miLanguageVietnamese,
            this.miLanguageEnglish});
            this.cmsLanguage.Name = "cmsLanguage";
            this.cmsLanguage.Padding = new System.Windows.Forms.Padding(4, 4, 16, 4);
            this.cmsLanguage.ShowCheckMargin = true;
            this.cmsLanguage.ShowImageMargin = false;
            // 
            // miLanguageVietnamese
            // 
            this.miLanguageVietnamese.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.miLanguageVietnamese.Name = "miLanguageVietnamese";
            this.miLanguageVietnamese.Text = "Tiếng Việt";
            this.miLanguageVietnamese.Click += new System.EventHandler(this.miLanguageVietnamese_Click);
            // 
            // miLanguageEnglish
            // 
            this.miLanguageEnglish.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.miLanguageEnglish.Name = "miLanguageEnglish";
            this.miLanguageEnglish.Text = "English";
            this.miLanguageEnglish.Click += new System.EventHandler(this.miLanguageEnglish_Click);
            // 
            // menuStrip1
            // 
            resources.ApplyResources(this.menuStrip1, "menuStrip1");
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.msSystem,
            this.miDuLieu,
            this.msHelp});
            this.menuStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Flow;
            this.menuStrip1.Name = "menuStrip1";
            // 
            // msSystem
            // 
            resources.ApplyResources(this.msSystem, "msSystem");
            this.msSystem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.msSystem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miOperator,
            this.miChangePassword,
            this.toolStripSeparator1,
            this.miLogin,
            this.miLogout,
            this.toolStripSeparatorOption,
            this.miOption,
            this.toolStripSeparator4,
            this.miExit});
            this.msSystem.ForeColor = System.Drawing.Color.White;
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
            this.miLogin.ForeColor = System.Drawing.Color.White;
            this.miLogin.Name = "miLogin";
            this.miLogin.Click += new System.EventHandler(this.miLogin_Click);
            // 
            // miLogout
            // 
            resources.ApplyResources(this.miLogout, "miLogout");
            this.miLogout.Name = "miLogout";
            this.miLogout.Click += new System.EventHandler(this.miLogout_Click);
            // 
            // toolStripSeparatorOption
            // 
            resources.ApplyResources(this.toolStripSeparatorOption, "toolStripSeparatorOption");
            this.toolStripSeparatorOption.Name = "toolStripSeparatorOption";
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
            this.miExit.ForeColor = System.Drawing.Color.White;
            this.miExit.Name = "miExit";
            this.miExit.Click += new System.EventHandler(this.miExit_Click);
            // 
            // miDuLieu
            // 
            resources.ApplyResources(this.miDuLieu, "miDuLieu");
            this.miDuLieu.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.miDuLieu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miDuLieuHeThong,
            this.miNguoiNhanCB,
            this.cmiKhaiBaoKhuonMat,
            this.cmiKhaiBaoBienSo,
            this.cmiDanhSachDiemGS});
            this.miDuLieu.ForeColor = System.Drawing.Color.White;
            this.miDuLieu.Name = "miDuLieu";
            this.miDuLieu.Click += new System.EventHandler(this.miDSNhanVien_Click);
            // 
            // miDuLieuHeThong
            // 
            this.miDuLieuHeThong.ForeColor = System.Drawing.Color.White;
            this.miDuLieuHeThong.Name = "miDuLieuHeThong";
            resources.ApplyResources(this.miDuLieuHeThong, "miDuLieuHeThong");
            this.miDuLieuHeThong.Click += new System.EventHandler(this.miDuLieuHeThong_Click);
            // 
            // miNguoiNhanCB
            // 
            this.miNguoiNhanCB.ForeColor = System.Drawing.Color.White;
            this.miNguoiNhanCB.Name = "miNguoiNhanCB";
            this.miNguoiNhanCB.Size = new System.Drawing.Size(220, 26);
            this.miNguoiNhanCB.Text = "Người nhận cảnh báo";
            this.miNguoiNhanCB.Click += new System.EventHandler(this.miNguoiNhanCB_Click);            // 
            // cmiKhaiBaoKhuonMat
            // 
            this.cmiKhaiBaoKhuonMat.ForeColor = System.Drawing.Color.White;
            this.cmiKhaiBaoKhuonMat.Name = "cmiKhaiBaoKhuonMat";
            resources.ApplyResources(this.cmiKhaiBaoKhuonMat, "cmiKhaiBaoKhuonMat");
            this.cmiKhaiBaoKhuonMat.Click += new System.EventHandler(this.cmiKhaiBaoKhuonMat_Click);
            // 
            // cmiKhaiBaoBienSo
            // 
            this.cmiKhaiBaoBienSo.ForeColor = System.Drawing.Color.White;
            this.cmiKhaiBaoBienSo.Name = "cmiKhaiBaoBienSo";
            resources.ApplyResources(this.cmiKhaiBaoBienSo, "cmiKhaiBaoBienSo");
            this.cmiKhaiBaoBienSo.Click += new System.EventHandler(this.cmiKhaiBaoBienSo_Click);
            // 
            // cmiDanhSachDiemGS
            // 
            this.cmiDanhSachDiemGS.ForeColor = System.Drawing.Color.White;
            this.cmiDanhSachDiemGS.Name = "cmiDanhSachDiemGS";
            resources.ApplyResources(this.cmiDanhSachDiemGS, "cmiDanhSachDiemGS");
            this.cmiDanhSachDiemGS.Click += new System.EventHandler(this.cmiDanhSachDiemGS_Click);
            // 
            // msHelp
            // 
            resources.ApplyResources(this.msHelp, "msHelp");
            this.msHelp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.msHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miHelp,
            this.miSupportOnline,
            this.miAbout});
            this.msHelp.ForeColor = System.Drawing.Color.White;
            this.msHelp.Name = "msHelp";
            this.msHelp.Click += new System.EventHandler(this.msHelp_Click);
            // 
            // miHelp
            // 
            this.miHelp.ForeColor = System.Drawing.Color.White;
            this.miHelp.Name = "miHelp";
            resources.ApplyResources(this.miHelp, "miHelp");
            this.miHelp.Click += new System.EventHandler(this.miHelp_Click);
            // 
            // miSupportOnline
            // 
            this.miSupportOnline.ForeColor = System.Drawing.Color.White;
            this.miSupportOnline.Name = "miSupportOnline";
            resources.ApplyResources(this.miSupportOnline, "miSupportOnline");
            this.miSupportOnline.Click += new System.EventHandler(this.miSupportOnline_Click);
            // 
            // miAbout
            // 
            this.miAbout.ForeColor = System.Drawing.Color.White;
            this.miAbout.Name = "miAbout";
            resources.ApplyResources(this.miAbout, "miAbout");
            this.miAbout.Click += new System.EventHandler(this.miAbout_Click);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Name = "label1";
            // 
            // labelTitleChildForm
            // 
            resources.ApplyResources(this.labelTitleChildForm, "labelTitleChildForm");
            this.labelTitleChildForm.ForeColor = System.Drawing.Color.White;
            this.labelTitleChildForm.Name = "labelTitleChildForm";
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
            // btnMinimize
            // 
            resources.ApplyResources(this.btnMinimize, "btnMinimize");
            this.btnMinimize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimize.BackColor = System.Drawing.Color.Transparent;
            this.btnMinimize.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(50, 110, 180);
            this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(50, 110, 180);
            this.btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimize.Font = new System.Drawing.Font("Marlett", 10F);
            this.btnMinimize.ForeColor = System.Drawing.Color.White;
            this.btnMinimize.Location = new System.Drawing.Point(896, 0);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(46, 45);
            this.btnMinimize.TabStop = false;
            this.btnMinimize.Text = "0";
            this.btnMinimize.UseVisualStyleBackColor = false;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnMaximize
            // 
            resources.ApplyResources(this.btnMaximize, "btnMaximize");
            this.btnMaximize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMaximize.BackColor = System.Drawing.Color.Transparent;
            this.btnMaximize.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnMaximize.FlatAppearance.BorderSize = 0;
            this.btnMaximize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(50, 110, 180);
            this.btnMaximize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(50, 110, 180);
            this.btnMaximize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaximize.Font = new System.Drawing.Font("Marlett", 10F);
            this.btnMaximize.ForeColor = System.Drawing.Color.White;
            this.btnMaximize.Location = new System.Drawing.Point(942, 0);
            this.btnMaximize.Name = "btnMaximize";
            this.btnMaximize.Size = new System.Drawing.Size(46, 45);
            this.btnMaximize.TabStop = false;
            this.btnMaximize.Text = "1";
            this.btnMaximize.UseVisualStyleBackColor = false;
            this.btnMaximize.Click += new System.EventHandler(this.btnMaximize_Click);
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(232, 17, 35);
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 17, 35);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Marlett", 10F);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(988, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(46, 45);
            this.btnClose.TabStop = false;
            this.btnClose.Text = "r";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // panelBaoCao
            // 
            resources.ApplyResources(this.panelBaoCao, "panelBaoCao");
            this.panelBaoCao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.panelBaoCao.Name = "panelBaoCao";
            // 
            // MainForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.Controls.Add(this.panelTilebar);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.panelBaoCao);
            this.Name = "MainForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.panelMenu.ResumeLayout(false);
            this.panelSubMenuTroGiup.ResumeLayout(false);
            this.panelSubMenuDuLieu.ResumeLayout(false);
            this.panelSubMenuHeThong.ResumeLayout(false);
            this.panelSubMenuBaoCao.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.cmsAccount.ResumeLayout(false);
            this.cmsLanguage.ResumeLayout(false);
            this.panelTilebar.ResumeLayout(false);
            this.panelTilebar.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconCurrentChildForm)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ToolStripMenuItem msSystem;
        private System.Windows.Forms.ToolStripMenuItem miOperator;
        private System.Windows.Forms.ToolStripMenuItem miChangePassword;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem miLogin;
        private System.Windows.Forms.ToolStripMenuItem miLogout;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparatorOption;
        private System.Windows.Forms.ToolStripMenuItem miOption;
        private System.Windows.Forms.ToolStripMenuItem miExit;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem msHelp;
        private System.Windows.Forms.ToolStripMenuItem miHelp;
        private System.Windows.Forms.ToolStripMenuItem miAbout;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tsLogin;
        private System.Windows.Forms.ToolStripStatusLabel tsStatus;
        private System.Windows.Forms.ToolStripStatusLabel tsDateTime;
        private System.Windows.Forms.Timer timerStatus;
        private System.Windows.Forms.ToolStripStatusLabel tsMainDatabaseStatus;
        private System.Windows.Forms.ToolStripMenuItem miSupportOnline;
        private System.Windows.Forms.Timer ServerTime;
        private System.ComponentModel.BackgroundWorker backgroundWorkerReloadDatabase;
        private System.ComponentModel.BackgroundWorker databaseWorker;
        //private System.Windows.Forms.Button btnBaoCaoLog;
        //private System.Windows.Forms.Button btnBaoCaoAnhKhuonMat;
        //private System.Windows.Forms.Button btnBaoCaoSuKienAnNinh;
        //private System.Windows.Forms.Button btnBaoCaoSuKienKhuonMat;
        //private System.Windows.Forms.Button btnBaoCaoSuKienBienSo;
        //private System.Windows.Forms.Button btnBaoCaoAnhBienSo;
        //private System.Windows.Forms.Button btnBaoCaoAnhAnNinh;
        //private System.Windows.Forms.Button btnBaoCaoCapNhat;
        //private System.Windows.Forms.Button btnBaoCaoDoiChieu;
        //private System.Windows.Forms.Button btnLiveMonitor;
        private FontAwesome.Sharp.IconButton btnBaoCaoLog;
        private FontAwesome.Sharp.IconButton btnBaoCaoAnhKhuonMat;
        private FontAwesome.Sharp.IconButton btnBaoCaoSuKienKhuonMat;
        private FontAwesome.Sharp.IconButton btnBaoCaoSuKienBienSo;
        private FontAwesome.Sharp.IconButton btnBaoCaoAnhBienSo;
        private FontAwesome.Sharp.IconButton btnBaoCaoAnhAnNinh;
        private FontAwesome.Sharp.IconButton btnBaoCaoCapNhat;
        private FontAwesome.Sharp.IconButton btnBaoCaoDoiChieu;
        private FontAwesome.Sharp.IconButton btnLiveMonitor;
        private System.Windows.Forms.Label lblRuningMode;
        private FontAwesome.Sharp.IconButton btnAccount;
        private FontAwesome.Sharp.IconButton btnLanguage;
        private System.Windows.Forms.ContextMenuStrip cmsLanguage;
        private System.Windows.Forms.ToolStripMenuItem miLanguageVietnamese;
        private System.Windows.Forms.ToolStripMenuItem miLanguageEnglish;
        private System.Windows.Forms.ContextMenuStrip cmsAccount;
        private System.Windows.Forms.ToolStripLabel lblAccountName;
        private System.Windows.Forms.ToolStripSeparator sepAccount;
        private FontAwesome.Sharp.IconMenuItem miAccountLogin;
        private FontAwesome.Sharp.IconMenuItem miAccountChangePassword;
        private FontAwesome.Sharp.IconMenuItem miAccountLogout;

        private System.Windows.Forms.ToolStripMenuItem miDuLieu;
        private System.Windows.Forms.ToolStripMenuItem cmiKhaiBaoKhuonMat;
        private System.Windows.Forms.ToolStripMenuItem cmiKhaiBaoBienSo;
        private System.Windows.Forms.ToolStripMenuItem miDuLieuHeThong;
        private System.Windows.Forms.ToolStripMenuItem miNguoiNhanCB;
        private FontAwesome.Sharp.IconButton icbDL_NguoiNhanCB;
        private System.Windows.Forms.ToolStripMenuItem cmiDanhSachDiemGS;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Panel panelSubMenuDuLieu;
        private FontAwesome.Sharp.IconButton icbDuLieu;
        private System.Windows.Forms.Panel panelSubMenuHeThong;
        private FontAwesome.Sharp.IconButton icbHeThong;
        private System.Windows.Forms.Panel panelSubMenuBaoCao;
        private FontAwesome.Sharp.IconButton icbKMSuKien;
        private FontAwesome.Sharp.IconButton icbNon;
        private FontAwesome.Sharp.IconButton icbBaoCao;
        private FontAwesome.Sharp.IconButton icbTrangChu;
        private System.Windows.Forms.Panel panelLogo;
        private FontAwesome.Sharp.IconButton btnMenu;
        private System.Windows.Forms.Panel panelTilebar;
        private System.Windows.Forms.Label labelTitleChildForm;
        private FontAwesome.Sharp.IconPictureBox iconCurrentChildForm;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button btnMaximize;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel panelBaoCao;
        private FontAwesome.Sharp.IconButton btnBaoCaoSuKienAnNinh;
        private FontAwesome.Sharp.IconButton icbDL_DSBienSoCB;
        private FontAwesome.Sharp.IconButton icbDL_DSKhuonMatCB;
        private FontAwesome.Sharp.IconButton icbDL_DSDiemGS;
        private FontAwesome.Sharp.IconButton icbDL_DuLieuHeThong;
        private FontAwesome.Sharp.IconButton icbHT_TuyChon;
        private FontAwesome.Sharp.IconButton icbHT_QuantriNguoiDung;
        private System.Windows.Forms.Panel panelSubMenuTroGiup;
        private FontAwesome.Sharp.IconButton icbTG_GioiThieu;
        private FontAwesome.Sharp.IconButton icbTG_HoTroOnline;
        private FontAwesome.Sharp.IconButton icbTG_HDSD;
        private FontAwesome.Sharp.IconButton icbTroGiup;
        private FontAwesome.Sharp.IconButton icbANAnh;
        private FontAwesome.Sharp.IconButton icbANSuKien;
        private FontAwesome.Sharp.IconButton icbBSAnh;
        private FontAwesome.Sharp.IconButton icbBSSuKien;
        private FontAwesome.Sharp.IconButton icbKMAnh;
        private FontAwesome.Sharp.IconButton icbKMDoiChieu;
        private System.Windows.Forms.Label labelWelcome;
        private System.Windows.Forms.Label label1;
        private FontAwesome.Sharp.IconButton icbBCLog;
        private FontAwesome.Sharp.IconButton icbBCCapNhat;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private FontAwesome.Sharp.IconButton icbBaoCaoTrangThaiTB;
        private FontAwesome.Sharp.IconButton icbTrangThaiThietBi;
    }
}

