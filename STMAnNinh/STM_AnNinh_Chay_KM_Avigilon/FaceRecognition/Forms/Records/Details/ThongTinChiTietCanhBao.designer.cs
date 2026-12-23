namespace STM_AnNinh.Forms.Records.Details
{
    partial class ThongTinChiTietCanhBao
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            this.tblSide = new System.Windows.Forms.TableLayoutPanel();
            this.mapCard = new STM_AnNinh.Controls.Maps.LocationMapCard();
            this.panelTop = new System.Windows.Forms.TableLayoutPanel();
            this.components = new System.ComponentModel.Container();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblCountdown = new System.Windows.Forms.Label();
            this.timerAutoClose = new System.Windows.Forms.Timer(this.components);
            this.cardObject = new STM_AnNinh.Controls.Common.CardTable();
            this.picDoiTuong = new System.Windows.Forms.PictureBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.cardInfo = new STM_AnNinh.Controls.Common.CardTable();
            this.icoCamera = new FontAwesome.Sharp.IconPictureBox();
            this.lblCameraKey = new System.Windows.Forms.Label();
            this.lblCamera = new System.Windows.Forms.Label();
            this.icoThoiGian = new FontAwesome.Sharp.IconPictureBox();
            this.lblThoiGianKey = new System.Windows.Forms.Label();
            this.lblThoiGian = new System.Windows.Forms.Label();
            this.icoMaDoiTuong = new FontAwesome.Sharp.IconPictureBox();
            this.lblMaDoiTuongKey = new System.Windows.Forms.Label();
            this.lblMaDoiTuong = new System.Windows.Forms.Label();
            this.icoDonVi = new FontAwesome.Sharp.IconPictureBox();
            this.lblDonViKey = new System.Windows.Forms.Label();
            this.lblDonVi = new System.Windows.Forms.Label();
            this.icoGps = new FontAwesome.Sharp.IconPictureBox();
            this.lblGpsKey = new System.Windows.Forms.Label();
            this.lblGps = new System.Windows.Forms.Label();
            this.icoTrangThai = new FontAwesome.Sharp.IconPictureBox();
            this.lblTrangThaiKey = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.icoNote = new FontAwesome.Sharp.IconPictureBox();
            this.lblNoteKey = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.btnVmsVideo = new STM_AnNinh.Controls.Common.RoundButton();
            this.btnAlertVideo = new STM_AnNinh.Controls.Common.RoundButton();
            this.btnXacNhanXuLy = new STM_AnNinh.Controls.Common.RoundButton();
            this.btnCopyAnh = new STM_AnNinh.Controls.Common.RoundButton();
            this.btnTrace = new STM_AnNinh.Controls.Common.RoundButton();
            this.picAnhToanCanh = new STM_AnNinh.Controls.Reports.ZoomPictureBox();
            this.panelImage = new System.Windows.Forms.Panel();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.tblSide.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.cardObject.SuspendLayout();
            this.cardInfo.SuspendLayout();
            this.panelImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDoiTuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoCamera)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoThoiGian)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoMaDoiTuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoDonVi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoGps)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoTrangThai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoNote)).BeginInit();
            this.SuspendLayout();
            // 
            // tblSide
            // 
            this.tblSide.AutoScroll = true;
            this.tblSide.ColumnCount = 1;
            this.tblSide.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSide.Controls.Add(this.cardObject, 0, 0);
            this.tblSide.Controls.Add(this.cardInfo, 0, 1);
            this.tblSide.Controls.Add(this.mapCard, 0, 2);
            this.tblSide.RowCount = 4;
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSide.BackColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.tblSide.Dock = System.Windows.Forms.DockStyle.Left;
            this.tblSide.Padding = new System.Windows.Forms.Padding(14, 14, 0, 14);
            this.tblSide.Size = new System.Drawing.Size(304, 664);
            this.tblSide.TabIndex = 1;
            this.tblSide.Name = "tblSide";
            // 
            // mapCard
            // 
            this.mapCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.mapCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.mapCard.Size = new System.Drawing.Size(290, 240);
            this.mapCard.TabIndex = 2;
            this.mapCard.Visible = false;
            this.mapCard.Name = "mapCard";
            this.mapCard.ShowCoordinates = false;
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.ColumnCount = 7;
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panelTop.Controls.Add(this.lblTieuDe, 0, 0);
            this.panelTop.Controls.Add(this.lblCountdown, 1, 0);
            this.panelTop.Controls.Add(this.btnTrace, 2, 0);
            this.panelTop.Controls.Add(this.btnVmsVideo, 3, 0);
            this.panelTop.Controls.Add(this.btnAlertVideo, 4, 0);
            this.panelTop.Controls.Add(this.btnXacNhanXuLy, 5, 0);
            this.panelTop.Controls.Add(this.btnCopyAnh, 6, 0);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Padding = new System.Windows.Forms.Padding(14, 9, 14, 9);
            this.panelTop.RowCount = 1;
            this.panelTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelTop.Size = new System.Drawing.Size(1200, 56);
            this.panelTop.TabIndex = 0;
            this.panelTop.Name = "panelTop";
            // 
            // lblCountdown
            // 
            this.lblCountdown.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCountdown.AutoSize = true;
            this.lblCountdown.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblCountdown.ForeColor = System.Drawing.Color.Crimson;
            this.lblCountdown.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.lblCountdown.Name = "lblCountdown";
            this.lblCountdown.Visible = false;
            // 
            // timerAutoClose
            // 
            this.timerAutoClose.Interval = 1000;
            this.timerAutoClose.Tick += new System.EventHandler(this.timerAutoClose_Tick);
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblTieuDe.Text = "Sự kiện an ninh";
            this.lblTieuDe.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // cardObject
            // 
            this.cardObject.ColumnCount = 1;
            this.cardObject.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardObject.Controls.Add(this.picDoiTuong, 0, 0);
            this.cardObject.Controls.Add(this.lblTen, 0, 1);
            this.cardObject.RowCount = 2;
            this.cardObject.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 186F));
            this.cardObject.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardObject.AutoSize = true;
            this.cardObject.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cardObject.BackColor = System.Drawing.Color.White;
            this.cardObject.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardObject.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cardObject.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.cardObject.Name = "cardObject";
            // 
            // picDoiTuong
            // 
            this.picDoiTuong.BackColor = System.Drawing.Color.White;
            this.picDoiTuong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picDoiTuong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picDoiTuong.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.picDoiTuong.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDoiTuong.TabStop = false;
            this.picDoiTuong.Click += new System.EventHandler(this.picDoiTuong_Click);
            this.picDoiTuong.Name = "picDoiTuong";
            // 
            // lblTen
            // 
            this.lblTen.AutoSize = true;
            this.lblTen.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTen.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblTen.Text = "...";
            this.lblTen.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTen.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblTen.MaximumSize = new System.Drawing.Size(270, 0);
            this.lblTen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTen.Name = "lblTen";
            // 
            // cardInfo
            // 
            this.cardInfo.ColumnCount = 3;
            this.cardInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cardInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cardInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardInfo.Controls.Add(this.icoCamera, 0, 0);
            this.cardInfo.Controls.Add(this.lblCameraKey, 1, 0);
            this.cardInfo.Controls.Add(this.lblCamera, 2, 0);
            this.cardInfo.Controls.Add(this.icoThoiGian, 0, 1);
            this.cardInfo.Controls.Add(this.lblThoiGianKey, 1, 1);
            this.cardInfo.Controls.Add(this.lblThoiGian, 2, 1);
            this.cardInfo.Controls.Add(this.icoMaDoiTuong, 0, 2);
            this.cardInfo.Controls.Add(this.lblMaDoiTuongKey, 1, 2);
            this.cardInfo.Controls.Add(this.lblMaDoiTuong, 2, 2);
            this.cardInfo.Controls.Add(this.icoDonVi, 0, 3);
            this.cardInfo.Controls.Add(this.lblDonViKey, 1, 3);
            this.cardInfo.Controls.Add(this.lblDonVi, 2, 3);
            this.cardInfo.Controls.Add(this.icoGps, 0, 4);
            this.cardInfo.Controls.Add(this.lblGpsKey, 1, 4);
            this.cardInfo.Controls.Add(this.lblGps, 2, 4);
            this.cardInfo.Controls.Add(this.icoTrangThai, 0, 5);
            this.cardInfo.Controls.Add(this.lblTrangThaiKey, 1, 5);
            this.cardInfo.Controls.Add(this.lblTrangThai, 2, 5);
            this.cardInfo.Controls.Add(this.icoNote, 0, 6);
            this.cardInfo.Controls.Add(this.lblNoteKey, 1, 6);
            this.cardInfo.Controls.Add(this.lblNote, 2, 6);
            this.cardInfo.RowCount = 7;
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.AutoSize = true;
            this.cardInfo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cardInfo.BackColor = System.Drawing.Color.White;
            this.cardInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardInfo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cardInfo.Padding = new System.Windows.Forms.Padding(12, 8, 14, 8);
            this.cardInfo.Name = "cardInfo";
            // 
            // icoCamera
            // 
            this.icoCamera.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.icoCamera.BackColor = System.Drawing.Color.White;
            this.icoCamera.ForeColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoCamera.IconChar = FontAwesome.Sharp.IconChar.Video;
            this.icoCamera.IconColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoCamera.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icoCamera.IconSize = 18;
            this.icoCamera.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.icoCamera.Size = new System.Drawing.Size(18, 18);
            this.icoCamera.TabStop = false;
            this.icoCamera.Name = "icoCamera";
            // 
            // lblCameraKey
            // 
            this.lblCameraKey.AutoSize = true;
            this.lblCameraKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCameraKey.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblCameraKey.Text = "Camera";
            this.lblCameraKey.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCameraKey.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.lblCameraKey.Name = "lblCameraKey";
            // 
            // lblCamera
            // 
            this.lblCamera.AutoSize = true;
            this.lblCamera.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblCamera.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblCamera.Text = "—";
            this.lblCamera.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblCamera.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblCamera.MaximumSize = new System.Drawing.Size(160, 0);
            this.lblCamera.Name = "lblCamera";
            // 
            // icoThoiGian
            // 
            this.icoThoiGian.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.icoThoiGian.BackColor = System.Drawing.Color.White;
            this.icoThoiGian.ForeColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoThoiGian.IconChar = FontAwesome.Sharp.IconChar.Clock;
            this.icoThoiGian.IconColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoThoiGian.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icoThoiGian.IconSize = 18;
            this.icoThoiGian.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.icoThoiGian.Size = new System.Drawing.Size(18, 18);
            this.icoThoiGian.TabStop = false;
            this.icoThoiGian.Name = "icoThoiGian";
            // 
            // lblThoiGianKey
            // 
            this.lblThoiGianKey.AutoSize = true;
            this.lblThoiGianKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblThoiGianKey.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblThoiGianKey.Text = "Thời gian";
            this.lblThoiGianKey.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblThoiGianKey.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.lblThoiGianKey.Name = "lblThoiGianKey";
            // 
            // lblThoiGian
            // 
            this.lblThoiGian.AutoSize = true;
            this.lblThoiGian.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblThoiGian.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblThoiGian.Text = "—";
            this.lblThoiGian.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblThoiGian.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblThoiGian.MaximumSize = new System.Drawing.Size(160, 0);
            this.lblThoiGian.Name = "lblThoiGian";
            // 
            // icoMaDoiTuong
            // 
            this.icoMaDoiTuong.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.icoMaDoiTuong.BackColor = System.Drawing.Color.White;
            this.icoMaDoiTuong.ForeColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoMaDoiTuong.IconChar = FontAwesome.Sharp.IconChar.IdCard;
            this.icoMaDoiTuong.IconColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoMaDoiTuong.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icoMaDoiTuong.IconSize = 18;
            this.icoMaDoiTuong.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.icoMaDoiTuong.Size = new System.Drawing.Size(18, 18);
            this.icoMaDoiTuong.TabStop = false;
            this.icoMaDoiTuong.Name = "icoMaDoiTuong";
            // 
            // lblMaDoiTuongKey
            // 
            this.lblMaDoiTuongKey.AutoSize = true;
            this.lblMaDoiTuongKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMaDoiTuongKey.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblMaDoiTuongKey.Text = "Mã số";
            this.lblMaDoiTuongKey.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMaDoiTuongKey.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.lblMaDoiTuongKey.Name = "lblMaDoiTuongKey";
            // 
            // lblMaDoiTuong
            // 
            this.lblMaDoiTuong.AutoSize = true;
            this.lblMaDoiTuong.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblMaDoiTuong.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblMaDoiTuong.Text = "—";
            this.lblMaDoiTuong.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblMaDoiTuong.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblMaDoiTuong.MaximumSize = new System.Drawing.Size(160, 0);
            this.lblMaDoiTuong.Name = "lblMaDoiTuong";
            // 
            // icoDonVi
            // 
            this.icoDonVi.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.icoDonVi.BackColor = System.Drawing.Color.White;
            this.icoDonVi.ForeColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoDonVi.IconChar = FontAwesome.Sharp.IconChar.Building;
            this.icoDonVi.IconColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoDonVi.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icoDonVi.IconSize = 18;
            this.icoDonVi.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.icoDonVi.Size = new System.Drawing.Size(18, 18);
            this.icoDonVi.TabStop = false;
            this.icoDonVi.Name = "icoDonVi";
            // 
            // lblDonViKey
            // 
            this.lblDonViKey.AutoSize = true;
            this.lblDonViKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDonViKey.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblDonViKey.Text = "Đơn vị";
            this.lblDonViKey.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDonViKey.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.lblDonViKey.Name = "lblDonViKey";
            // 
            // lblDonVi
            // 
            this.lblDonVi.AutoSize = true;
            this.lblDonVi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDonVi.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblDonVi.Text = "—";
            this.lblDonVi.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblDonVi.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblDonVi.MaximumSize = new System.Drawing.Size(160, 0);
            this.lblDonVi.Name = "lblDonVi";
            // 
            // icoGps
            // 
            this.icoGps.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.icoGps.BackColor = System.Drawing.Color.White;
            this.icoGps.ForeColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoGps.IconChar = FontAwesome.Sharp.IconChar.LocationDot;
            this.icoGps.IconColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoGps.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icoGps.IconSize = 18;
            this.icoGps.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.icoGps.Size = new System.Drawing.Size(18, 18);
            this.icoGps.TabStop = false;
            this.icoGps.Name = "icoGps";
            // 
            // lblGpsKey
            // 
            this.lblGpsKey.AutoSize = true;
            this.lblGpsKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGpsKey.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblGpsKey.Text = "Tọa độ GPS";
            this.lblGpsKey.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblGpsKey.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.lblGpsKey.Name = "lblGpsKey";
            // 
            // lblGps
            // 
            this.lblGps.AutoSize = true;
            this.lblGps.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblGps.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblGps.Text = "—";
            this.lblGps.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblGps.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblGps.MaximumSize = new System.Drawing.Size(160, 0);
            this.lblGps.Name = "lblGps";
            // 
            // icoTrangThai
            // 
            this.icoTrangThai.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.icoTrangThai.BackColor = System.Drawing.Color.White;
            this.icoTrangThai.ForeColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoTrangThai.IconChar = FontAwesome.Sharp.IconChar.CircleCheck;
            this.icoTrangThai.IconColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoTrangThai.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icoTrangThai.IconSize = 18;
            this.icoTrangThai.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.icoTrangThai.Size = new System.Drawing.Size(18, 18);
            this.icoTrangThai.TabStop = false;
            this.icoTrangThai.Name = "icoTrangThai";
            // 
            // lblTrangThaiKey
            // 
            this.lblTrangThaiKey.AutoSize = true;
            this.lblTrangThaiKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTrangThaiKey.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblTrangThaiKey.Text = "Trạng thái";
            this.lblTrangThaiKey.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTrangThaiKey.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.lblTrangThaiKey.Name = "lblTrangThaiKey";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblTrangThai.Text = "—";
            this.lblTrangThai.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblTrangThai.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblTrangThai.MaximumSize = new System.Drawing.Size(160, 0);
            this.lblTrangThai.Name = "lblTrangThai";
            // 
            // icoNote
            // 
            this.icoNote.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.icoNote.BackColor = System.Drawing.Color.White;
            this.icoNote.ForeColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoNote.IconChar = FontAwesome.Sharp.IconChar.NoteSticky;
            this.icoNote.IconColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoNote.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icoNote.IconSize = 18;
            this.icoNote.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.icoNote.Size = new System.Drawing.Size(18, 18);
            this.icoNote.TabStop = false;
            this.icoNote.Name = "icoNote";
            // 
            // lblNoteKey
            // 
            this.lblNoteKey.AutoSize = true;
            this.lblNoteKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNoteKey.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblNoteKey.Text = "Ghi chú";
            this.lblNoteKey.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNoteKey.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.lblNoteKey.Name = "lblNoteKey";
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblNote.Text = "—";
            this.lblNote.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblNote.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblNote.MaximumSize = new System.Drawing.Size(160, 0);
            this.lblNote.Name = "lblNote";
            // 
            // btnVmsVideo
            // 
            this.btnVmsVideo.BackColor = System.Drawing.Color.White;
            this.btnVmsVideo.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnVmsVideo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVmsVideo.FlatAppearance.BorderSize = 0;
            this.btnVmsVideo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnVmsVideo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVmsVideo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnVmsVideo.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnVmsVideo.IconChar = FontAwesome.Sharp.IconChar.Play;
            this.btnVmsVideo.IconColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnVmsVideo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnVmsVideo.IconSize = 18;
            this.btnVmsVideo.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnVmsVideo.Size = new System.Drawing.Size(130, 38);
            this.btnVmsVideo.TabIndex = 0;
            this.btnVmsVideo.Text = "Video VMS";
            this.btnVmsVideo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnVmsVideo.UseVisualStyleBackColor = false;
            this.btnVmsVideo.Click += new System.EventHandler(this.btnVmsVideo_Click);
            this.btnVmsVideo.Visible = false;
            this.btnVmsVideo.Name = "btnVmsVideo";
            // 
            // btnAlertVideo
            // 
            this.btnAlertVideo.BackColor = System.Drawing.Color.White;
            this.btnAlertVideo.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnAlertVideo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlertVideo.FlatAppearance.BorderSize = 0;
            this.btnAlertVideo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnAlertVideo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlertVideo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAlertVideo.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnAlertVideo.IconChar = FontAwesome.Sharp.IconChar.Bell;
            this.btnAlertVideo.IconColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnAlertVideo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnAlertVideo.IconSize = 18;
            this.btnAlertVideo.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnAlertVideo.Size = new System.Drawing.Size(158, 38);
            this.btnAlertVideo.TabIndex = 0;
            this.btnAlertVideo.Text = "Video cảnh báo";
            this.btnAlertVideo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAlertVideo.UseVisualStyleBackColor = false;
            this.btnAlertVideo.Click += new System.EventHandler(this.btnAlertVideo_Click);
            this.btnAlertVideo.Visible = false;
            this.btnAlertVideo.Name = "btnAlertVideo";
            // 
            // btnXacNhanXuLy
            // 
            this.btnXacNhanXuLy.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnXacNhanXuLy.BorderColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnXacNhanXuLy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXacNhanXuLy.FlatAppearance.BorderSize = 0;
            this.btnXacNhanXuLy.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 98, 196);
            this.btnXacNhanXuLy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhanXuLy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnXacNhanXuLy.ForeColor = System.Drawing.Color.White;
            this.btnXacNhanXuLy.IconChar = FontAwesome.Sharp.IconChar.Check;
            this.btnXacNhanXuLy.IconColor = System.Drawing.Color.White;
            this.btnXacNhanXuLy.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnXacNhanXuLy.IconSize = 18;
            this.btnXacNhanXuLy.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnXacNhanXuLy.Size = new System.Drawing.Size(160, 38);
            this.btnXacNhanXuLy.TabIndex = 1;
            this.btnXacNhanXuLy.Text = "Xác nhận xử lý";
            this.btnXacNhanXuLy.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnXacNhanXuLy.UseVisualStyleBackColor = false;
            this.btnXacNhanXuLy.Click += new System.EventHandler(this.btnXacNhanXuLy_Click);
            this.btnXacNhanXuLy.Name = "btnXacNhanXuLy";
            // 
            // btnCopyAnh
            // 
            this.btnCopyAnh.BackColor = System.Drawing.Color.White;
            this.btnCopyAnh.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnCopyAnh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopyAnh.FlatAppearance.BorderSize = 0;
            this.btnCopyAnh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnCopyAnh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopyAnh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCopyAnh.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnCopyAnh.IconChar = FontAwesome.Sharp.IconChar.Download;
            this.btnCopyAnh.IconColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnCopyAnh.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnCopyAnh.IconSize = 18;
            this.btnCopyAnh.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCopyAnh.Size = new System.Drawing.Size(116, 38);
            this.btnCopyAnh.TabIndex = 2;
            this.btnCopyAnh.Text = "Lưu ảnh";
            this.btnCopyAnh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCopyAnh.UseVisualStyleBackColor = false;
            this.btnCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            //
            // btnTrace
            //
            this.btnTrace.BackColor = System.Drawing.Color.White;
            this.btnTrace.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnTrace.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTrace.FlatAppearance.BorderSize = 0;
            this.btnTrace.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnTrace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrace.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTrace.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnTrace.IconChar = FontAwesome.Sharp.IconChar.Route;
            this.btnTrace.IconColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnTrace.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnTrace.IconSize = 18;
            this.btnTrace.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnTrace.Name = "btnTrace";
            this.btnTrace.Size = new System.Drawing.Size(116, 38);
            this.btnTrace.TabIndex = 6;
            this.btnTrace.Text = "Truy vết";
            this.btnTrace.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTrace.UseVisualStyleBackColor = false;
            this.btnTrace.Visible = false;
            this.btnTrace.Click += new System.EventHandler(this.btnTrace_Click);
            this.btnCopyAnh.Name = "btnCopyAnh";
            // 
            // picAnhToanCanh
            // 
            this.picAnhToanCanh.BackColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.picAnhToanCanh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picAnhToanCanh.Size = new System.Drawing.Size(872, 636);
            this.picAnhToanCanh.Stretch = true;
            this.picAnhToanCanh.Name = "picAnhToanCanh";
            // 
            // panelImage
            // 
            this.panelImage.Controls.Add(this.picAnhToanCanh);
            this.panelImage.BackColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.panelImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelImage.Padding = new System.Windows.Forms.Padding(10, 14, 14, 14);
            this.panelImage.Size = new System.Drawing.Size(896, 664);
            this.panelImage.TabIndex = 2;
            this.panelImage.Name = "panelImage";
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "JPEG files (*.jpg)|*.jpg|All files (*.*)|*.*";
            // 
            // ThongTinChiTietCanhBao
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.panelImage);
            this.Controls.Add(this.tblSide);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1000, 700);
            this.Name = "ThongTinChiTietCanhBao";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thông tin sự kiện an ninh";
            this.Load += new System.EventHandler(this.ThongTinDoiTuong_Load);
            this.tblSide.ResumeLayout(false);
            this.tblSide.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.cardObject.ResumeLayout(false);
            this.cardObject.PerformLayout();
            this.cardInfo.ResumeLayout(false);
            this.cardInfo.PerformLayout();
            this.panelImage.ResumeLayout(false);
            this.panelImage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDoiTuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoCamera)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoThoiGian)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoMaDoiTuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoDonVi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoGps)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoTrangThai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoNote)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblSide;
        private STM_AnNinh.Controls.Maps.LocationMapCard mapCard;
        private System.Windows.Forms.TableLayoutPanel panelTop;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblCountdown;
        private System.Windows.Forms.Timer timerAutoClose;
        private STM_AnNinh.Controls.Common.CardTable cardObject;
        private System.Windows.Forms.PictureBox picDoiTuong;
        private System.Windows.Forms.Label lblTen;
        private STM_AnNinh.Controls.Common.CardTable cardInfo;
        private FontAwesome.Sharp.IconPictureBox icoCamera;
        private System.Windows.Forms.Label lblCameraKey;
        private System.Windows.Forms.Label lblCamera;
        private FontAwesome.Sharp.IconPictureBox icoThoiGian;
        private System.Windows.Forms.Label lblThoiGianKey;
        private System.Windows.Forms.Label lblThoiGian;
        private FontAwesome.Sharp.IconPictureBox icoMaDoiTuong;
        private System.Windows.Forms.Label lblMaDoiTuongKey;
        private System.Windows.Forms.Label lblMaDoiTuong;
        private FontAwesome.Sharp.IconPictureBox icoDonVi;
        private System.Windows.Forms.Label lblDonViKey;
        private System.Windows.Forms.Label lblDonVi;
        private FontAwesome.Sharp.IconPictureBox icoGps;
        private System.Windows.Forms.Label lblGpsKey;
        private System.Windows.Forms.Label lblGps;
        private FontAwesome.Sharp.IconPictureBox icoTrangThai;
        private System.Windows.Forms.Label lblTrangThaiKey;
        private System.Windows.Forms.Label lblTrangThai;
        private FontAwesome.Sharp.IconPictureBox icoNote;
        private System.Windows.Forms.Label lblNoteKey;
        private System.Windows.Forms.Label lblNote;
        private STM_AnNinh.Controls.Common.RoundButton btnVmsVideo;
        private STM_AnNinh.Controls.Common.RoundButton btnAlertVideo;
        private STM_AnNinh.Controls.Common.RoundButton btnXacNhanXuLy;
        private STM_AnNinh.Controls.Common.RoundButton btnCopyAnh;
        private STM_AnNinh.Controls.Common.RoundButton btnTrace;
        private STM_AnNinh.Controls.Reports.ZoomPictureBox picAnhToanCanh;
        private System.Windows.Forms.Panel panelImage;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    }
}
