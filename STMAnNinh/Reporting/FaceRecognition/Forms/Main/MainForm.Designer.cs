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
            this.timerStatus = new System.Windows.Forms.Timer(this.components);
            this.backgroundWorkerReloadDatabase = new System.ComponentModel.BackgroundWorker();
            this.databaseWorker = new System.ComponentModel.BackgroundWorker();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.leftBoderBtn = new System.Windows.Forms.Panel();
            this.panelSubMenuTroGiup = new System.Windows.Forms.Panel();
            this.icbTG_GioiThieu = new FontAwesome.Sharp.IconButton();
            this.icbTG_HDSD = new FontAwesome.Sharp.IconButton();
            this.icbTroGiup = new FontAwesome.Sharp.IconButton();
            this.panelSubMenuBaoCao = new System.Windows.Forms.Panel();
            this.icbBCThongKe = new FontAwesome.Sharp.IconButton();
            this.icbBCTongHop = new FontAwesome.Sharp.IconButton();
            this.icbBCPhanTichVideo = new FontAwesome.Sharp.IconButton();
            this.icbBCTimNguoi = new FontAwesome.Sharp.IconButton();
            this.icbHT_TrangThaiThietBi = new FontAwesome.Sharp.IconButton();
            this.icbANAnh = new FontAwesome.Sharp.IconButton();
            this.icbANSuKien = new FontAwesome.Sharp.IconButton();
            this.icbBSAnh = new FontAwesome.Sharp.IconButton();
            this.icbBSSuKien = new FontAwesome.Sharp.IconButton();
            this.icbNguoiAnh = new FontAwesome.Sharp.IconButton();
            this.icbNguoiSuKien = new FontAwesome.Sharp.IconButton();
            this.icbKMAnh = new FontAwesome.Sharp.IconButton();
            this.icbKMDoiChieu = new FontAwesome.Sharp.IconButton();
            this.icbKMSuKien = new FontAwesome.Sharp.IconButton();
            this.icbBCBanDoSo = new FontAwesome.Sharp.IconButton();
            this.icbBCCapNhat = new FontAwesome.Sharp.IconButton();
            this.icbNon = new FontAwesome.Sharp.IconButton();
            this.icbBaoCao = new FontAwesome.Sharp.IconButton();
            this.panelSubMenuDuLieu = new System.Windows.Forms.Panel();
            this.icbDL_NguoiNhanCB = new FontAwesome.Sharp.IconButton();
            this.icbDL_DSBienSoCB = new FontAwesome.Sharp.IconButton();
            this.icbDL_DSKhuonMatCB = new FontAwesome.Sharp.IconButton();
            this.icbDL_DSDiemGS = new FontAwesome.Sharp.IconButton();
            this.icbDL_DuLieuHeThong = new FontAwesome.Sharp.IconButton();
            this.icbDuLieu = new FontAwesome.Sharp.IconButton();
            this.panelSubMenuHeThong = new System.Windows.Forms.Panel();
            this.icbHT_ApiDocs = new FontAwesome.Sharp.IconButton();
            this.icbBCLog = new FontAwesome.Sharp.IconButton();
            this.icbHT_ChiaSeDuLieu = new FontAwesome.Sharp.IconButton();
            this.icbHT_ConnectionSettings = new FontAwesome.Sharp.IconButton();
            this.icbHT_BoIO = new FontAwesome.Sharp.IconButton();
            this.icbHT_TuyChon = new FontAwesome.Sharp.IconButton();
            this.icbHT_DoiMatKhau = new FontAwesome.Sharp.IconButton();
            this.icbHT_QuantriNguoiDung = new FontAwesome.Sharp.IconButton();
            this.icbHeThong = new FontAwesome.Sharp.IconButton();
            this.icbTrangChu = new FontAwesome.Sharp.IconButton();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.labelWelcome = new System.Windows.Forms.Label();
            this.btnAccount = new FontAwesome.Sharp.IconButton();
            this.icbDangXuat = new FontAwesome.Sharp.IconButton();
            this.btnMenu = new FontAwesome.Sharp.IconButton();
            this.panelTilebar = new System.Windows.Forms.Panel();
            this.btnLanguage = new FontAwesome.Sharp.IconButton();
            this.label1 = new System.Windows.Forms.Label();
            this.labelTitleChildForm = new System.Windows.Forms.Label();
            this.iconCurrentChildForm = new FontAwesome.Sharp.IconPictureBox();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.btnMaximize = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.cmsLanguage = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miLanguageVietnamese = new System.Windows.Forms.ToolStripMenuItem();
            this.miLanguageEnglish = new System.Windows.Forms.ToolStripMenuItem();
            this.panelBaoCao = new System.Windows.Forms.Panel();
            this.panelMenu.SuspendLayout();
            this.panelSubMenuTroGiup.SuspendLayout();
            this.panelSubMenuBaoCao.SuspendLayout();
            this.panelSubMenuDuLieu.SuspendLayout();
            this.panelSubMenuHeThong.SuspendLayout();
            this.panelLogo.SuspendLayout();
            this.panelTilebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconCurrentChildForm)).BeginInit();
            this.cmsLanguage.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerStatus
            // 
            this.timerStatus.Interval = 1000;
            this.timerStatus.Tick += new System.EventHandler(this.timerStatus_Tick);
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
            // panelMenu
            // 
            resources.ApplyResources(this.panelMenu, "panelMenu");
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.panelMenu.Controls.Add(this.leftBoderBtn);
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
            this.panelMenu.Controls.Add(this.btnAccount);
            this.panelMenu.Controls.Add(this.icbDangXuat);
            this.panelMenu.Name = "panelMenu";
            // 
            // leftBoderBtn
            // 
            resources.ApplyResources(this.leftBoderBtn, "leftBoderBtn");
            this.leftBoderBtn.Name = "leftBoderBtn";
            // 
            // panelSubMenuTroGiup
            // 
            resources.ApplyResources(this.panelSubMenuTroGiup, "panelSubMenuTroGiup");
            this.panelSubMenuTroGiup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.panelSubMenuTroGiup.Controls.Add(this.icbTG_GioiThieu);
            this.panelSubMenuTroGiup.Controls.Add(this.icbTG_HDSD);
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
            // panelSubMenuBaoCao
            // 
            resources.ApplyResources(this.panelSubMenuBaoCao, "panelSubMenuBaoCao");
            this.panelSubMenuBaoCao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.panelSubMenuBaoCao.Controls.Add(this.icbBCPhanTichVideo);
            this.panelSubMenuBaoCao.Controls.Add(this.icbBCTongHop);
            this.panelSubMenuBaoCao.Controls.Add(this.icbBCTimNguoi);
            this.panelSubMenuBaoCao.Controls.Add(this.icbBCThongKe);
            this.panelSubMenuBaoCao.Controls.Add(this.icbANAnh);
            this.panelSubMenuBaoCao.Controls.Add(this.icbANSuKien);
            this.panelSubMenuBaoCao.Controls.Add(this.icbBSAnh);
            this.panelSubMenuBaoCao.Controls.Add(this.icbBSSuKien);
            this.panelSubMenuBaoCao.Controls.Add(this.icbNguoiAnh);
            this.panelSubMenuBaoCao.Controls.Add(this.icbNguoiSuKien);
            this.panelSubMenuBaoCao.Controls.Add(this.icbKMAnh);
            this.panelSubMenuBaoCao.Controls.Add(this.icbKMDoiChieu);
            this.panelSubMenuBaoCao.Controls.Add(this.icbKMSuKien);
            this.panelSubMenuBaoCao.Controls.Add(this.icbBCBanDoSo);
            this.panelSubMenuBaoCao.Controls.Add(this.icbBCCapNhat);
            this.panelSubMenuBaoCao.Name = "panelSubMenuBaoCao";
            // 
            // icbBCThongKe
            // 
            this.icbBCThongKe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbBCThongKe, "icbBCThongKe");
            this.icbBCThongKe.FlatAppearance.BorderSize = 0;
            this.icbBCThongKe.ForeColor = System.Drawing.Color.White;
            this.icbBCThongKe.IconChar = FontAwesome.Sharp.IconChar.ChartColumn;
            this.icbBCThongKe.IconColor = System.Drawing.Color.White;
            this.icbBCThongKe.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBCThongKe.IconSize = 20;
            this.icbBCThongKe.Name = "icbBCThongKe";
            this.icbBCThongKe.UseVisualStyleBackColor = false;
            this.icbBCThongKe.Click += new System.EventHandler(this.icbBCThongKe_Click);
            //
            // icbBCTongHop
            //
            this.icbBCTongHop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbBCTongHop, "icbBCTongHop");
            this.icbBCTongHop.FlatAppearance.BorderSize = 0;
            this.icbBCTongHop.ForeColor = System.Drawing.Color.White;
            this.icbBCTongHop.IconChar = FontAwesome.Sharp.IconChar.TableList;
            this.icbBCTongHop.IconColor = System.Drawing.Color.White;
            this.icbBCTongHop.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBCTongHop.IconSize = 20;
            this.icbBCTongHop.Name = "icbBCTongHop";
            this.icbBCTongHop.UseVisualStyleBackColor = false;
            this.icbBCTongHop.Click += new System.EventHandler(this.icbBCTongHop_Click);
            //
            // icbBCPhanTichVideo
            //
            this.icbBCPhanTichVideo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbBCPhanTichVideo, "icbBCPhanTichVideo");
            this.icbBCPhanTichVideo.FlatAppearance.BorderSize = 0;
            this.icbBCPhanTichVideo.ForeColor = System.Drawing.Color.White;
            this.icbBCPhanTichVideo.IconChar = FontAwesome.Sharp.IconChar.Video;
            this.icbBCPhanTichVideo.IconColor = System.Drawing.Color.White;
            this.icbBCPhanTichVideo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBCPhanTichVideo.IconSize = 20;
            this.icbBCPhanTichVideo.Name = "icbBCPhanTichVideo";
            this.icbBCPhanTichVideo.UseVisualStyleBackColor = false;
            this.icbBCPhanTichVideo.Click += new System.EventHandler(this.icbBCPhanTichVideo_Click);
            //
            // icbBCTimNguoi
            //
            this.icbBCTimNguoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbBCTimNguoi, "icbBCTimNguoi");
            this.icbBCTimNguoi.FlatAppearance.BorderSize = 0;
            this.icbBCTimNguoi.ForeColor = System.Drawing.Color.White;
            this.icbBCTimNguoi.IconChar = FontAwesome.Sharp.IconChar.UserLarge;
            this.icbBCTimNguoi.IconColor = System.Drawing.Color.White;
            this.icbBCTimNguoi.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBCTimNguoi.IconSize = 20;
            this.icbBCTimNguoi.Name = "icbBCTimNguoi";
            this.icbBCTimNguoi.UseVisualStyleBackColor = false;
            this.icbBCTimNguoi.Click += new System.EventHandler(this.icbBCTimNguoi_Click);
            //
            // icbHT_TrangThaiThietBi
            //
            this.icbHT_TrangThaiThietBi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbHT_TrangThaiThietBi, "icbHT_TrangThaiThietBi");
            this.icbHT_TrangThaiThietBi.FlatAppearance.BorderSize = 0;
            this.icbHT_TrangThaiThietBi.ForeColor = System.Drawing.Color.White;
            this.icbHT_TrangThaiThietBi.IconChar = FontAwesome.Sharp.IconChar.Desktop;
            this.icbHT_TrangThaiThietBi.IconColor = System.Drawing.Color.White;
            this.icbHT_TrangThaiThietBi.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbHT_TrangThaiThietBi.IconSize = 20;
            this.icbHT_TrangThaiThietBi.Name = "icbHT_TrangThaiThietBi";
            this.icbHT_TrangThaiThietBi.UseVisualStyleBackColor = false;
            this.icbHT_TrangThaiThietBi.Click += new System.EventHandler(this.icbHT_TrangThaiThietBi_Click);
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
            // icbNguoiAnh
            // 
            this.icbNguoiAnh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbNguoiAnh, "icbNguoiAnh");
            this.icbNguoiAnh.FlatAppearance.BorderSize = 0;
            this.icbNguoiAnh.ForeColor = System.Drawing.Color.White;
            this.icbNguoiAnh.IconChar = FontAwesome.Sharp.IconChar.Images;
            this.icbNguoiAnh.IconColor = System.Drawing.Color.White;
            this.icbNguoiAnh.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbNguoiAnh.IconSize = 20;
            this.icbNguoiAnh.Name = "icbNguoiAnh";
            this.icbNguoiAnh.Tag = "Person photos";
            this.icbNguoiAnh.UseVisualStyleBackColor = false;
            this.icbNguoiAnh.Click += new System.EventHandler(this.icbNguoiAnh_Click);
            // 
            // icbNguoiSuKien
            // 
            this.icbNguoiSuKien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbNguoiSuKien, "icbNguoiSuKien");
            this.icbNguoiSuKien.FlatAppearance.BorderSize = 0;
            this.icbNguoiSuKien.ForeColor = System.Drawing.Color.White;
            this.icbNguoiSuKien.IconChar = FontAwesome.Sharp.IconChar.UserGroup;
            this.icbNguoiSuKien.IconColor = System.Drawing.Color.White;
            this.icbNguoiSuKien.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbNguoiSuKien.IconSize = 20;
            this.icbNguoiSuKien.Name = "icbNguoiSuKien";
            this.icbNguoiSuKien.Tag = "Person event";
            this.icbNguoiSuKien.UseVisualStyleBackColor = false;
            this.icbNguoiSuKien.Click += new System.EventHandler(this.icbNguoiSuKien_Click);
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
            // icbBCBanDoSo
            // 
            this.icbBCBanDoSo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbBCBanDoSo, "icbBCBanDoSo");
            this.icbBCBanDoSo.FlatAppearance.BorderSize = 0;
            this.icbBCBanDoSo.ForeColor = System.Drawing.Color.White;
            this.icbBCBanDoSo.IconChar = FontAwesome.Sharp.IconChar.MapMarkedAlt;
            this.icbBCBanDoSo.IconColor = System.Drawing.Color.White;
            this.icbBCBanDoSo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBCBanDoSo.IconSize = 20;
            this.icbBCBanDoSo.Name = "icbBCBanDoSo";
            this.icbBCBanDoSo.Tag = "Digital map";
            this.icbBCBanDoSo.UseVisualStyleBackColor = false;
            this.icbBCBanDoSo.Click += new System.EventHandler(this.icbBCBanDoSo_Click);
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
            // panelSubMenuDuLieu
            // 
            resources.ApplyResources(this.panelSubMenuDuLieu, "panelSubMenuDuLieu");
            this.panelSubMenuDuLieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.panelSubMenuDuLieu.Controls.Add(this.icbDL_NguoiNhanCB);
            this.panelSubMenuDuLieu.Controls.Add(this.icbDL_DSBienSoCB);
            this.panelSubMenuDuLieu.Controls.Add(this.icbDL_DSKhuonMatCB);
            this.panelSubMenuDuLieu.Controls.Add(this.icbDL_DSDiemGS);
            this.panelSubMenuDuLieu.Controls.Add(this.icbDL_DuLieuHeThong);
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
            this.icbDL_NguoiNhanCB.Tag = "Alert recipients";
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
            resources.ApplyResources(this.panelSubMenuHeThong, "panelSubMenuHeThong");
            this.panelSubMenuHeThong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_TrangThaiThietBi);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_ApiDocs);
            this.panelSubMenuHeThong.Controls.Add(this.icbBCLog);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_ChiaSeDuLieu);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_ConnectionSettings);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_BoIO);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_TuyChon);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_DoiMatKhau);
            this.panelSubMenuHeThong.Controls.Add(this.icbHT_QuantriNguoiDung);
            this.panelSubMenuHeThong.Name = "panelSubMenuHeThong";
            // 
            // icbHT_ApiDocs
            // 
            this.icbHT_ApiDocs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbHT_ApiDocs, "icbHT_ApiDocs");
            this.icbHT_ApiDocs.FlatAppearance.BorderSize = 0;
            this.icbHT_ApiDocs.ForeColor = System.Drawing.Color.White;
            this.icbHT_ApiDocs.IconChar = FontAwesome.Sharp.IconChar.Code;
            this.icbHT_ApiDocs.IconColor = System.Drawing.Color.White;
            this.icbHT_ApiDocs.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbHT_ApiDocs.IconSize = 20;
            this.icbHT_ApiDocs.Name = "icbHT_ApiDocs";
            this.icbHT_ApiDocs.Tag = "API documentation";
            this.icbHT_ApiDocs.UseVisualStyleBackColor = false;
            this.icbHT_ApiDocs.Click += new System.EventHandler(this.icbHT_ApiDocs_Click);
            // 
            // icbBCLog
            // 
            this.icbBCLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbBCLog, "icbBCLog");
            this.icbBCLog.FlatAppearance.BorderSize = 0;
            this.icbBCLog.ForeColor = System.Drawing.Color.White;
            this.icbBCLog.IconChar = FontAwesome.Sharp.IconChar.ClockRotateLeft;
            this.icbBCLog.IconColor = System.Drawing.Color.White;
            this.icbBCLog.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbBCLog.IconSize = 20;
            this.icbBCLog.Name = "icbBCLog";
            this.icbBCLog.Tag = "Nhật ký hoạt động";
            this.icbBCLog.UseVisualStyleBackColor = false;
            this.icbBCLog.Click += new System.EventHandler(this.icbBCLog_Click);
            // 
            // icbHT_ChiaSeDuLieu
            // 
            this.icbHT_ChiaSeDuLieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbHT_ChiaSeDuLieu, "icbHT_ChiaSeDuLieu");
            this.icbHT_ChiaSeDuLieu.FlatAppearance.BorderSize = 0;
            this.icbHT_ChiaSeDuLieu.ForeColor = System.Drawing.Color.White;
            this.icbHT_ChiaSeDuLieu.IconChar = FontAwesome.Sharp.IconChar.ShareAlt;
            this.icbHT_ChiaSeDuLieu.IconColor = System.Drawing.Color.White;
            this.icbHT_ChiaSeDuLieu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbHT_ChiaSeDuLieu.IconSize = 20;
            this.icbHT_ChiaSeDuLieu.Name = "icbHT_ChiaSeDuLieu";
            this.icbHT_ChiaSeDuLieu.Tag = "Chia sẻ dữ liệu";
            this.icbHT_ChiaSeDuLieu.UseVisualStyleBackColor = false;
            this.icbHT_ChiaSeDuLieu.Click += new System.EventHandler(this.icbHT_ChiaSeDuLieu_Click);
            // 
            // icbHT_ConnectionSettings
            // 
            this.icbHT_ConnectionSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            resources.ApplyResources(this.icbHT_ConnectionSettings, "icbHT_ConnectionSettings");
            this.icbHT_ConnectionSettings.FlatAppearance.BorderSize = 0;
            this.icbHT_ConnectionSettings.ForeColor = System.Drawing.Color.White;
            this.icbHT_ConnectionSettings.IconChar = FontAwesome.Sharp.IconChar.Database;
            this.icbHT_ConnectionSettings.IconColor = System.Drawing.Color.White;
            this.icbHT_ConnectionSettings.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbHT_ConnectionSettings.IconSize = 20;
            this.icbHT_ConnectionSettings.Name = "icbHT_ConnectionSettings";
            this.icbHT_ConnectionSettings.Tag = "Database";
            this.icbHT_ConnectionSettings.UseVisualStyleBackColor = false;
            this.icbHT_ConnectionSettings.Click += new System.EventHandler(this.icbHT_ConnectionSettings_Click);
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
            this.icbHT_BoIO.Tag = "IO modules";
            this.icbHT_BoIO.UseVisualStyleBackColor = false;
            this.icbHT_BoIO.Click += new System.EventHandler(this.icbHT_BoIO_Click);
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
            this.icbHT_DoiMatKhau.Tag = "Change Password";
            this.icbHT_DoiMatKhau.UseVisualStyleBackColor = false;
            this.icbHT_DoiMatKhau.Click += new System.EventHandler(this.miChangePassword_Click);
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
            this.panelLogo.BackColor = System.Drawing.Color.White;
            this.panelLogo.Controls.Add(this.labelWelcome);
            resources.ApplyResources(this.panelLogo, "panelLogo");
            this.panelLogo.Name = "panelLogo";
            // 
            // labelWelcome
            // 
            this.labelWelcome.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.labelWelcome, "labelWelcome");
            this.labelWelcome.ForeColor = System.Drawing.Color.Red;
            this.labelWelcome.Name = "labelWelcome";
            this.labelWelcome.DoubleClick += new System.EventHandler(this.labelWelcome_DoubleClick);
            // 
            // btnAccount
            // 
            this.btnAccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btnAccount, "btnAccount");
            this.btnAccount.FlatAppearance.BorderSize = 0;
            this.btnAccount.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.btnAccount.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.btnAccount.ForeColor = System.Drawing.Color.White;
            this.btnAccount.IconChar = FontAwesome.Sharp.IconChar.CircleUser;
            this.btnAccount.IconColor = System.Drawing.Color.White;
            this.btnAccount.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnAccount.IconSize = 30;
            this.btnAccount.Name = "btnAccount";
            this.btnAccount.TabStop = false;
            this.btnAccount.UseVisualStyleBackColor = false;
            this.btnAccount.Click += new System.EventHandler(this.btnAccount_Click);
            // 
            // icbDangXuat
            // 
            this.icbDangXuat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.icbDangXuat.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.icbDangXuat, "icbDangXuat");
            this.icbDangXuat.FlatAppearance.BorderSize = 0;
            this.icbDangXuat.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.icbDangXuat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.icbDangXuat.ForeColor = System.Drawing.Color.White;
            this.icbDangXuat.IconChar = FontAwesome.Sharp.IconChar.SignOutAlt;
            this.icbDangXuat.IconColor = System.Drawing.Color.White;
            this.icbDangXuat.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icbDangXuat.IconSize = 30;
            this.icbDangXuat.Name = "icbDangXuat";
            this.icbDangXuat.TabStop = false;
            this.icbDangXuat.UseVisualStyleBackColor = false;
            this.icbDangXuat.Click += new System.EventHandler(this.miAccountLogout_Click);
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
            this.panelTilebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(80)))), ((int)(((byte)(160)))));
            this.panelTilebar.Controls.Add(this.btnLanguage);
            this.panelTilebar.Controls.Add(this.label1);
            this.panelTilebar.Controls.Add(this.btnMenu);
            this.panelTilebar.Controls.Add(this.labelTitleChildForm);
            this.panelTilebar.Controls.Add(this.iconCurrentChildForm);
            this.panelTilebar.Controls.Add(this.btnMinimize);
            this.panelTilebar.Controls.Add(this.btnMaximize);
            this.panelTilebar.Controls.Add(this.btnClose);
            resources.ApplyResources(this.panelTilebar, "panelTilebar");
            this.panelTilebar.ForeColor = System.Drawing.Color.White;
            this.panelTilebar.Name = "panelTilebar";
            this.panelTilebar.Click += new System.EventHandler(this.panelTilebar_Click);
            this.panelTilebar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelTitleBar_MouseDown);
            // 
            // btnLanguage
            // 
            resources.ApplyResources(this.btnLanguage, "btnLanguage");
            this.btnLanguage.BackColor = System.Drawing.Color.Transparent;
            this.btnLanguage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLanguage.FlatAppearance.BorderSize = 0;
            this.btnLanguage.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.btnLanguage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.btnLanguage.IconChar = FontAwesome.Sharp.IconChar.Globe;
            this.btnLanguage.IconColor = System.Drawing.Color.White;
            this.btnLanguage.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnLanguage.IconSize = 24;
            this.btnLanguage.Name = "btnLanguage";
            this.btnLanguage.TabStop = false;
            this.btnLanguage.UseVisualStyleBackColor = false;
            this.btnLanguage.Click += new System.EventHandler(this.btnLanguage_Click);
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
            this.btnMinimize.BackColor = System.Drawing.Color.Transparent;
            this.btnMinimize.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.btnMinimize.ForeColor = System.Drawing.Color.White;
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.TabStop = false;
            this.btnMinimize.UseVisualStyleBackColor = false;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnMaximize
            // 
            resources.ApplyResources(this.btnMaximize, "btnMaximize");
            this.btnMaximize.BackColor = System.Drawing.Color.Transparent;
            this.btnMaximize.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnMaximize.FlatAppearance.BorderSize = 0;
            this.btnMaximize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.btnMaximize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.btnMaximize.ForeColor = System.Drawing.Color.White;
            this.btnMaximize.Name = "btnMaximize";
            this.btnMaximize.TabStop = false;
            this.btnMaximize.UseVisualStyleBackColor = false;
            this.btnMaximize.Click += new System.EventHandler(this.btnMaximize_Click);
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(17)))), ((int)(((byte)(35)))));
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(17)))), ((int)(((byte)(35)))));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Name = "btnClose";
            this.btnClose.TabStop = false;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // cmsLanguage
            // 
            resources.ApplyResources(this.cmsLanguage, "cmsLanguage");
            this.cmsLanguage.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miLanguageVietnamese,
            this.miLanguageEnglish});
            this.cmsLanguage.Name = "cmsLanguage";
            this.cmsLanguage.ShowCheckMargin = true;
            this.cmsLanguage.ShowImageMargin = false;
            // 
            // miLanguageVietnamese
            // 
            this.miLanguageVietnamese.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.miLanguageVietnamese.Name = "miLanguageVietnamese";
            resources.ApplyResources(this.miLanguageVietnamese, "miLanguageVietnamese");
            this.miLanguageVietnamese.Click += new System.EventHandler(this.miLanguageVietnamese_Click);
            // 
            // miLanguageEnglish
            // 
            this.miLanguageEnglish.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.miLanguageEnglish.Name = "miLanguageEnglish";
            resources.ApplyResources(this.miLanguageEnglish, "miLanguageEnglish");
            this.miLanguageEnglish.Click += new System.EventHandler(this.miLanguageEnglish_Click);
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
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(53)))), ((int)(((byte)(71)))));
            this.Controls.Add(this.panelTilebar);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.panelBaoCao);
            this.Name = "MainForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            this.panelSubMenuTroGiup.ResumeLayout(false);
            this.panelSubMenuBaoCao.ResumeLayout(false);
            this.panelSubMenuDuLieu.ResumeLayout(false);
            this.panelSubMenuHeThong.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            this.panelTilebar.ResumeLayout(false);
            this.panelTilebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconCurrentChildForm)).EndInit();
            this.cmsLanguage.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private FontAwesome.Sharp.IconButton icbBCThongKe;
        private System.Windows.Forms.Panel leftBoderBtn;
        private System.Windows.Forms.Timer timerStatus;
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
        private FontAwesome.Sharp.IconButton btnAccount;
        private FontAwesome.Sharp.IconButton btnLanguage;
        private System.Windows.Forms.ContextMenuStrip cmsLanguage;
        private System.Windows.Forms.ToolStripMenuItem miLanguageVietnamese;
        private System.Windows.Forms.ToolStripMenuItem miLanguageEnglish;
        private FontAwesome.Sharp.IconButton icbDangXuat;
        private FontAwesome.Sharp.IconButton icbHT_DoiMatKhau;

        private FontAwesome.Sharp.IconButton icbDL_NguoiNhanCB;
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
        private FontAwesome.Sharp.IconButton icbDL_DSBienSoCB;
        private FontAwesome.Sharp.IconButton icbDL_DSKhuonMatCB;
        private FontAwesome.Sharp.IconButton icbDL_DSDiemGS;
        private FontAwesome.Sharp.IconButton icbDL_DuLieuHeThong;
        private FontAwesome.Sharp.IconButton icbHT_TuyChon;
        private FontAwesome.Sharp.IconButton icbHT_ApiDocs;
        private FontAwesome.Sharp.IconButton icbHT_BoIO;
        private FontAwesome.Sharp.IconButton icbHT_ConnectionSettings;
        private FontAwesome.Sharp.IconButton icbHT_ChiaSeDuLieu;
        private FontAwesome.Sharp.IconButton icbHT_QuantriNguoiDung;
        private System.Windows.Forms.Panel panelSubMenuTroGiup;
        private FontAwesome.Sharp.IconButton icbTG_GioiThieu;
        private FontAwesome.Sharp.IconButton icbTG_HDSD;
        private FontAwesome.Sharp.IconButton icbTroGiup;
        private FontAwesome.Sharp.IconButton icbANAnh;
        private FontAwesome.Sharp.IconButton icbANSuKien;
        private FontAwesome.Sharp.IconButton icbBSAnh;
        private FontAwesome.Sharp.IconButton icbBSSuKien;
        private FontAwesome.Sharp.IconButton icbNguoiAnh;
        private FontAwesome.Sharp.IconButton icbNguoiSuKien;
        private FontAwesome.Sharp.IconButton icbKMAnh;
        private FontAwesome.Sharp.IconButton icbKMDoiChieu;
        private System.Windows.Forms.Label labelWelcome;
        private System.Windows.Forms.Label label1;
        private FontAwesome.Sharp.IconButton icbBCLog;
        private FontAwesome.Sharp.IconButton icbBCCapNhat;
        private FontAwesome.Sharp.IconButton icbBCBanDoSo;
        private FontAwesome.Sharp.IconButton icbBCTongHop;
        private FontAwesome.Sharp.IconButton icbBCPhanTichVideo;
        private FontAwesome.Sharp.IconButton icbBCTimNguoi;
        private FontAwesome.Sharp.IconButton icbHT_TrangThaiThietBi;
    }
}

