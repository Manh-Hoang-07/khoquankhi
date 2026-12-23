namespace STM_KhaiThac_AnNinh.Forms.Records.Details
{
    partial class ThongTinBienSo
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
            this.components = new System.ComponentModel.Container();
            this.tblSide = new System.Windows.Forms.TableLayoutPanel();
            this.mapCard = new STM_KhaiThac_AnNinh.Controls.Maps.LocationMapCard();
            this.panelTop = new System.Windows.Forms.TableLayoutPanel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.cardPlate = new STM_KhaiThac_AnNinh.Controls.Common.CardTable();
            this.picBienSo = new System.Windows.Forms.PictureBox();
            this.lblBienSo = new System.Windows.Forms.Label();
            this.lblBadge = new System.Windows.Forms.Label();
            this.cardInfo = new STM_KhaiThac_AnNinh.Controls.Common.CardTable();
            this.icoCamera = new FontAwesome.Sharp.IconPictureBox();
            this.lblCameraKey = new System.Windows.Forms.Label();
            this.lblCamera = new System.Windows.Forms.Label();
            this.icoThoiGian = new FontAwesome.Sharp.IconPictureBox();
            this.lblThoiGianKey = new System.Windows.Forms.Label();
            this.lblThoiGian = new System.Windows.Forms.Label();
            this.icoLoaiXe = new FontAwesome.Sharp.IconPictureBox();
            this.lblLoaiXeKey = new System.Windows.Forms.Label();
            this.lblLoaiXe = new System.Windows.Forms.Label();
            this.icoMauBien = new FontAwesome.Sharp.IconPictureBox();
            this.lblMauBienKey = new System.Windows.Forms.Label();
            this.lblMauBien = new System.Windows.Forms.Label();
            this.swatchMauBien = new System.Windows.Forms.Panel();
            this.icoMauXe = new FontAwesome.Sharp.IconPictureBox();
            this.lblMauXeKey = new System.Windows.Forms.Label();
            this.lblMauXe = new System.Windows.Forms.Label();
            this.swatchMauXe = new System.Windows.Forms.Panel();
            this.panelBienSoDen = new STM_KhaiThac_AnNinh.Controls.Common.CardTable();
            this.icoDoiTuong = new FontAwesome.Sharp.IconPictureBox();
            this.lblDoiTuongKey = new System.Windows.Forms.Label();
            this.lblDoiTuong = new System.Windows.Forms.Label();
            this.icoGps = new FontAwesome.Sharp.IconPictureBox();
            this.lblGpsKey = new System.Windows.Forms.Label();
            this.lblGps = new System.Windows.Forms.Label();
            this.icoNote = new FontAwesome.Sharp.IconPictureBox();
            this.lblNoteKey = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblDonViTruyTim = new System.Windows.Forms.Label();
            this.btnXacNhanXuLy = new STM_KhaiThac_AnNinh.Controls.Common.RoundButton();
            this.btnCopyAnh = new STM_KhaiThac_AnNinh.Controls.Common.RoundButton();
            this.btnAdd = new STM_KhaiThac_AnNinh.Controls.Common.RoundButton();
            this.btnVmsVideo = new STM_KhaiThac_AnNinh.Controls.Common.RoundButton();
            this.btnTrace = new STM_KhaiThac_AnNinh.Controls.Common.RoundButton();
            this.picAnhToanCanh = new STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox();
            this.panelImage = new System.Windows.Forms.Panel();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.timerAutoClose = new System.Windows.Forms.Timer(this.components);
            this.tblSide.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.cardPlate.SuspendLayout();
            this.cardInfo.SuspendLayout();
            this.panelBienSoDen.SuspendLayout();
            this.panelImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBienSo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoCamera)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoThoiGian)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoLoaiXe)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoMauBien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoMauXe)).BeginInit();
            this.SuspendLayout();
            // 
            // mapCard
            // 
            this.mapCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.mapCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.mapCard.Name = "mapCard";
            this.mapCard.ShowCoordinates = false;
            this.mapCard.Size = new System.Drawing.Size(290, 240);
            this.mapCard.Visible = false;
            // 
            // tblSide
            // 
            this.tblSide.AutoScroll = true;
            this.tblSide.ColumnCount = 1;
            this.tblSide.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSide.Controls.Add(this.cardPlate, 0, 0);
            this.tblSide.Controls.Add(this.cardInfo, 0, 1);
            this.tblSide.Controls.Add(this.panelBienSoDen, 0, 2);
            this.tblSide.Controls.Add(this.mapCard, 0, 3);
            this.tblSide.RowCount = 5;
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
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
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblTieuDe.Text = "Sự kiện biển số";
            this.lblTieuDe.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblTime.Text = "20";
            this.lblTime.BackColor = System.Drawing.Color.FromArgb(224, 236, 252);
            this.lblTime.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblTime.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblTime.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.lblTime.Visible = false;
            this.lblTime.Name = "lblTime";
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
            this.panelTop.Controls.Add(this.lblTime, 1, 0);
            this.panelTop.Controls.Add(this.btnTrace, 2, 0);
            this.panelTop.Controls.Add(this.btnAdd, 3, 0);
            this.panelTop.Controls.Add(this.btnXacNhanXuLy, 4, 0);
            this.panelTop.Controls.Add(this.btnVmsVideo, 5, 0);
            this.panelTop.Controls.Add(this.btnCopyAnh, 6, 0);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(14, 9, 14, 9);
            this.panelTop.RowCount = 1;
            this.panelTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelTop.Size = new System.Drawing.Size(1200, 56);
            this.panelTop.TabIndex = 0;
            // 
            // cardPlate
            // 
            this.cardPlate.ColumnCount = 1;
            this.cardPlate.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardPlate.Controls.Add(this.picBienSo, 0, 0);
            this.cardPlate.Controls.Add(this.lblBienSo, 0, 1);
            this.cardPlate.Controls.Add(this.lblBadge, 0, 2);
            this.cardPlate.RowCount = 3;
            this.cardPlate.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.cardPlate.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardPlate.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardPlate.AutoSize = true;
            this.cardPlate.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cardPlate.BackColor = System.Drawing.Color.White;
            this.cardPlate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPlate.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cardPlate.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.cardPlate.Name = "cardPlate";
            // 
            // picBienSo
            // 
            this.picBienSo.BackColor = System.Drawing.Color.White;
            this.picBienSo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picBienSo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picBienSo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.picBienSo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBienSo.TabStop = false;
            this.picBienSo.Name = "picBienSo";
            this.picBienSo.Click += new System.EventHandler(this.picBienSo_Click);
            // 
            // lblBienSo
            // 
            this.lblBienSo.AutoSize = true;
            this.lblBienSo.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblBienSo.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblBienSo.Text = "...";
            this.lblBienSo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblBienSo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblBienSo.Name = "lblBienSo";
            // 
            // lblBadge
            // 
            this.lblBadge.AutoSize = true;
            this.lblBadge.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblBadge.ForeColor = System.Drawing.Color.FromArgb(180, 35, 24);
            this.lblBadge.Text = "Biển số trong danh sách cảnh báo";
            this.lblBadge.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblBadge.BackColor = System.Drawing.Color.FromArgb(253, 236, 234);
            this.lblBadge.Margin = new System.Windows.Forms.Padding(0, 4, 0, 2);
            this.lblBadge.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.lblBadge.Visible = false;
            this.lblBadge.Name = "lblBadge";
            // 
            // cardInfo
            // 
            this.cardInfo.ColumnCount = 4;
            this.cardInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cardInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cardInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cardInfo.Controls.Add(this.icoCamera, 0, 0);
            this.cardInfo.Controls.Add(this.lblCameraKey, 1, 0);
            this.cardInfo.Controls.Add(this.lblCamera, 2, 0);
            this.cardInfo.Controls.Add(this.icoThoiGian, 0, 1);
            this.cardInfo.Controls.Add(this.lblThoiGianKey, 1, 1);
            this.cardInfo.Controls.Add(this.lblThoiGian, 2, 1);
            this.cardInfo.Controls.Add(this.icoLoaiXe, 0, 2);
            this.cardInfo.Controls.Add(this.lblLoaiXeKey, 1, 2);
            this.cardInfo.Controls.Add(this.lblLoaiXe, 2, 2);
            this.cardInfo.Controls.Add(this.icoMauBien, 0, 3);
            this.cardInfo.Controls.Add(this.lblMauBienKey, 1, 3);
            this.cardInfo.Controls.Add(this.swatchMauBien, 2, 3);
            this.cardInfo.Controls.Add(this.lblMauBien, 3, 3);
            this.cardInfo.Controls.Add(this.icoMauXe, 0, 4);
            this.cardInfo.Controls.Add(this.lblMauXeKey, 1, 4);
            this.cardInfo.Controls.Add(this.swatchMauXe, 2, 4);
            this.cardInfo.Controls.Add(this.lblMauXe, 3, 4);
            this.cardInfo.Controls.Add(this.icoDoiTuong, 0, 5);
            this.cardInfo.Controls.Add(this.lblDoiTuongKey, 1, 5);
            this.cardInfo.Controls.Add(this.lblDoiTuong, 2, 5);
            this.cardInfo.Controls.Add(this.icoGps, 0, 6);
            this.cardInfo.Controls.Add(this.lblGpsKey, 1, 6);
            this.cardInfo.Controls.Add(this.lblGps, 2, 6);
            this.cardInfo.Controls.Add(this.icoNote, 0, 7);
            this.cardInfo.Controls.Add(this.lblNoteKey, 1, 7);
            this.cardInfo.Controls.Add(this.lblNote, 2, 7);
            this.cardInfo.RowCount = 8;
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.SetColumnSpan(this.lblCamera, 2);
            this.cardInfo.SetColumnSpan(this.lblDoiTuong, 2);
            this.cardInfo.SetColumnSpan(this.lblGps, 2);
            this.cardInfo.SetColumnSpan(this.lblNote, 2);
            this.cardInfo.SetColumnSpan(this.lblThoiGian, 2);
            this.cardInfo.SetColumnSpan(this.lblLoaiXe, 2);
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
            this.lblCamera.MaximumSize = new System.Drawing.Size(180, 0);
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
            this.lblThoiGian.MaximumSize = new System.Drawing.Size(180, 0);
            this.lblThoiGian.Name = "lblThoiGian";
            // 
            // icoLoaiXe
            // 
            this.icoLoaiXe.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.icoLoaiXe.BackColor = System.Drawing.Color.White;
            this.icoLoaiXe.ForeColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoLoaiXe.IconChar = FontAwesome.Sharp.IconChar.Car;
            this.icoLoaiXe.IconColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoLoaiXe.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icoLoaiXe.IconSize = 18;
            this.icoLoaiXe.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.icoLoaiXe.Size = new System.Drawing.Size(18, 18);
            this.icoLoaiXe.TabStop = false;
            this.icoLoaiXe.Name = "icoLoaiXe";
            // 
            // lblLoaiXeKey
            // 
            this.lblLoaiXeKey.AutoSize = true;
            this.lblLoaiXeKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLoaiXeKey.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblLoaiXeKey.Text = "Loại xe";
            this.lblLoaiXeKey.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLoaiXeKey.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.lblLoaiXeKey.Name = "lblLoaiXeKey";
            // 
            // lblLoaiXe
            // 
            this.lblLoaiXe.AutoSize = true;
            this.lblLoaiXe.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblLoaiXe.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblLoaiXe.Text = "—";
            this.lblLoaiXe.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblLoaiXe.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblLoaiXe.MaximumSize = new System.Drawing.Size(180, 0);
            this.lblLoaiXe.Name = "lblLoaiXe";
            // 
            // icoMauBien
            // 
            this.icoMauBien.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.icoMauBien.BackColor = System.Drawing.Color.White;
            this.icoMauBien.ForeColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoMauBien.IconChar = FontAwesome.Sharp.IconChar.IdCard;
            this.icoMauBien.IconColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoMauBien.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icoMauBien.IconSize = 18;
            this.icoMauBien.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.icoMauBien.Size = new System.Drawing.Size(18, 18);
            this.icoMauBien.TabStop = false;
            this.icoMauBien.Name = "icoMauBien";
            // 
            // lblMauBienKey
            // 
            this.lblMauBienKey.AutoSize = true;
            this.lblMauBienKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMauBienKey.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblMauBienKey.Text = "Màu biển";
            this.lblMauBienKey.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMauBienKey.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.lblMauBienKey.Name = "lblMauBienKey";
            // 
            // lblMauBien
            // 
            this.lblMauBien.AutoSize = true;
            this.lblMauBien.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblMauBien.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblMauBien.Text = "—";
            this.lblMauBien.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblMauBien.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblMauBien.MaximumSize = new System.Drawing.Size(180, 0);
            this.lblMauBien.Name = "lblMauBien";
            // 
            // swatchMauBien
            // 
            this.swatchMauBien.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.swatchMauBien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.swatchMauBien.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.swatchMauBien.Size = new System.Drawing.Size(14, 14);
            this.swatchMauBien.Visible = false;
            this.swatchMauBien.Name = "swatchMauBien";
            // 
            // icoMauXe
            // 
            this.icoMauXe.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.icoMauXe.BackColor = System.Drawing.Color.White;
            this.icoMauXe.ForeColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoMauXe.IconChar = FontAwesome.Sharp.IconChar.Palette;
            this.icoMauXe.IconColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoMauXe.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icoMauXe.IconSize = 18;
            this.icoMauXe.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.icoMauXe.Size = new System.Drawing.Size(18, 18);
            this.icoMauXe.TabStop = false;
            this.icoMauXe.Name = "icoMauXe";
            // 
            // lblMauXeKey
            // 
            this.lblMauXeKey.AutoSize = true;
            this.lblMauXeKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMauXeKey.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblMauXeKey.Text = "Màu xe";
            this.lblMauXeKey.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMauXeKey.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.lblMauXeKey.Name = "lblMauXeKey";
            // 
            // lblMauXe
            // 
            this.lblMauXe.AutoSize = true;
            this.lblMauXe.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblMauXe.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblMauXe.Text = "—";
            this.lblMauXe.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblMauXe.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblMauXe.MaximumSize = new System.Drawing.Size(180, 0);
            this.lblMauXe.Name = "lblMauXe";
            // 
            // swatchMauXe
            // 
            this.swatchMauXe.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.swatchMauXe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.swatchMauXe.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.swatchMauXe.Size = new System.Drawing.Size(14, 14);
            this.swatchMauXe.Visible = false;
            this.swatchMauXe.Name = "swatchMauXe";
            // 
            // icoDoiTuong
            // 
            this.icoDoiTuong.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.icoDoiTuong.BackColor = System.Drawing.Color.White;
            this.icoDoiTuong.ForeColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoDoiTuong.IconChar = FontAwesome.Sharp.IconChar.User;
            this.icoDoiTuong.IconColor = System.Drawing.Color.FromArgb(150, 162, 178);
            this.icoDoiTuong.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icoDoiTuong.IconSize = 18;
            this.icoDoiTuong.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.icoDoiTuong.Size = new System.Drawing.Size(18, 18);
            this.icoDoiTuong.TabStop = false;
            this.icoDoiTuong.Name = "icoDoiTuong";
            // 
            // lblDoiTuongKey
            // 
            this.lblDoiTuongKey.AutoSize = true;
            this.lblDoiTuongKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDoiTuongKey.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblDoiTuongKey.Text = "Đối tượng";
            this.lblDoiTuongKey.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDoiTuongKey.Margin = new System.Windows.Forms.Padding(0, 5, 10, 5);
            this.lblDoiTuongKey.Name = "lblDoiTuongKey";
            // 
            // lblDoiTuong
            // 
            this.lblDoiTuong.AutoSize = true;
            this.lblDoiTuong.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDoiTuong.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblDoiTuong.Text = "—";
            this.lblDoiTuong.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblDoiTuong.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblDoiTuong.MaximumSize = new System.Drawing.Size(180, 0);
            this.lblDoiTuong.Name = "lblDoiTuong";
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
            this.lblGps.MaximumSize = new System.Drawing.Size(180, 0);
            this.lblGps.Name = "lblGps";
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
            this.lblNote.MaximumSize = new System.Drawing.Size(180, 0);
            this.lblNote.Name = "lblNote";
            // 
            // panelBienSoDen
            // 
            this.panelBienSoDen.ColumnCount = 1;
            this.panelBienSoDen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelBienSoDen.Controls.Add(this.label3, 0, 0);
            this.panelBienSoDen.Controls.Add(this.lblDonViTruyTim, 0, 1);
            this.panelBienSoDen.RowCount = 2;
            this.panelBienSoDen.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.panelBienSoDen.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.panelBienSoDen.AutoSize = true;
            this.panelBienSoDen.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelBienSoDen.BackColor = System.Drawing.Color.FromArgb(255, 245, 232);
            this.panelBienSoDen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBienSoDen.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.panelBienSoDen.BorderColor = System.Drawing.Color.FromArgb(250, 214, 165);
            this.panelBienSoDen.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.panelBienSoDen.Visible = false;
            this.panelBienSoDen.Name = "panelBienSoDen";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(154, 94, 30);
            this.label3.Text = "Đơn vị truy tìm";
            this.label3.Margin = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.label3.Name = "label3";
            // 
            // lblDonViTruyTim
            // 
            this.lblDonViTruyTim.AutoSize = true;
            this.lblDonViTruyTim.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDonViTruyTim.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblDonViTruyTim.Text = "—";
            this.lblDonViTruyTim.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lblDonViTruyTim.MaximumSize = new System.Drawing.Size(290, 40);
            this.lblDonViTruyTim.Name = "lblDonViTruyTim";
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
            this.btnXacNhanXuLy.TabIndex = 0;
            this.btnXacNhanXuLy.Text = "Xác nhận xử lý";
            this.btnXacNhanXuLy.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnXacNhanXuLy.UseVisualStyleBackColor = false;
            this.btnXacNhanXuLy.Name = "btnXacNhanXuLy";
            this.btnXacNhanXuLy.Click += new System.EventHandler(this.btnXacNhanXuLy_Click);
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
            this.btnCopyAnh.TabIndex = 1;
            this.btnCopyAnh.Text = "Lưu ảnh";
            this.btnCopyAnh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCopyAnh.UseVisualStyleBackColor = false;
            this.btnCopyAnh.Name = "btnCopyAnh";
            this.btnCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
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
            this.btnVmsVideo.Size = new System.Drawing.Size(116, 38);
            this.btnVmsVideo.TabIndex = 4;
            this.btnVmsVideo.Text = "Video VMS";
            this.btnVmsVideo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnVmsVideo.UseVisualStyleBackColor = false;
            this.btnVmsVideo.Name = "btnVmsVideo";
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
            this.btnTrace.Click += new System.EventHandler(this.btnTrace_Click);
            this.btnVmsVideo.Click += new System.EventHandler(this.btnVmsVideo_Click);
            // 
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.White;
            this.btnAdd.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnAdd.IconChar = FontAwesome.Sharp.IconChar.Plus;
            this.btnAdd.IconColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnAdd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnAdd.IconSize = 18;
            this.btnAdd.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnAdd.Size = new System.Drawing.Size(160, 38);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "Thêm đối tượng";
            this.btnAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // picAnhToanCanh
            // 
            this.picAnhToanCanh.BackColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.picAnhToanCanh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picAnhToanCanh.Size = new System.Drawing.Size(828, 692);
            this.picAnhToanCanh.Name = "picAnhToanCanh";
            this.picAnhToanCanh.Stretch = true;
            // 
            // panelImage
            // 
            this.panelImage.Controls.Add(this.picAnhToanCanh);
            this.panelImage.BackColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.panelImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelImage.Padding = new System.Windows.Forms.Padding(10, 14, 14, 14);
            this.panelImage.Size = new System.Drawing.Size(856, 720);
            this.panelImage.TabIndex = 0;
            this.panelImage.Name = "panelImage";
            //
            // timerAutoClose
            //
            this.timerAutoClose.Interval = 1000;
            this.timerAutoClose.Tick += new System.EventHandler(this.timerAutoClose_Tick);
            //
            // ThongTinBienSo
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
            this.Name = "ThongTinBienSo";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thông tin sự kiện biển số / phương tiện";
            this.tblSide.ResumeLayout(false);
            this.tblSide.PerformLayout();
            this.cardPlate.ResumeLayout(false);
            this.cardPlate.PerformLayout();
            this.cardInfo.ResumeLayout(false);
            this.cardInfo.PerformLayout();
            this.panelBienSoDen.ResumeLayout(false);
            this.panelBienSoDen.PerformLayout();
            this.panelImage.ResumeLayout(false);
            this.panelImage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBienSo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoCamera)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoThoiGian)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoLoaiXe)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoMauBien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoMauXe)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblSide;
        private STM_KhaiThac_AnNinh.Controls.Maps.LocationMapCard mapCard;
        private FontAwesome.Sharp.IconPictureBox icoDoiTuong;
        private System.Windows.Forms.Label lblDoiTuongKey;
        private System.Windows.Forms.Label lblDoiTuong;
        private FontAwesome.Sharp.IconPictureBox icoGps;
        private System.Windows.Forms.Label lblGpsKey;
        private System.Windows.Forms.Label lblGps;
        private FontAwesome.Sharp.IconPictureBox icoNote;
        private System.Windows.Forms.Label lblNoteKey;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.TableLayoutPanel panelTop;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTime;
        private STM_KhaiThac_AnNinh.Controls.Common.CardTable cardPlate;
        private System.Windows.Forms.PictureBox picBienSo;
        private System.Windows.Forms.Label lblBienSo;
        private System.Windows.Forms.Label lblBadge;
        private STM_KhaiThac_AnNinh.Controls.Common.CardTable cardInfo;
        private FontAwesome.Sharp.IconPictureBox icoCamera;
        private System.Windows.Forms.Label lblCameraKey;
        private System.Windows.Forms.Label lblCamera;
        private FontAwesome.Sharp.IconPictureBox icoThoiGian;
        private System.Windows.Forms.Label lblThoiGianKey;
        private System.Windows.Forms.Label lblThoiGian;
        private FontAwesome.Sharp.IconPictureBox icoLoaiXe;
        private System.Windows.Forms.Label lblLoaiXeKey;
        private System.Windows.Forms.Label lblLoaiXe;
        private FontAwesome.Sharp.IconPictureBox icoMauBien;
        private System.Windows.Forms.Label lblMauBienKey;
        private System.Windows.Forms.Label lblMauBien;
        private System.Windows.Forms.Panel swatchMauBien;
        private FontAwesome.Sharp.IconPictureBox icoMauXe;
        private System.Windows.Forms.Label lblMauXeKey;
        private System.Windows.Forms.Label lblMauXe;
        private System.Windows.Forms.Panel swatchMauXe;
        private STM_KhaiThac_AnNinh.Controls.Common.CardTable panelBienSoDen;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblDonViTruyTim;
        private STM_KhaiThac_AnNinh.Controls.Common.RoundButton btnXacNhanXuLy;
        private STM_KhaiThac_AnNinh.Controls.Common.RoundButton btnCopyAnh;
        private STM_KhaiThac_AnNinh.Controls.Common.RoundButton btnAdd;
        private STM_KhaiThac_AnNinh.Controls.Common.RoundButton btnVmsVideo;
        private STM_KhaiThac_AnNinh.Controls.Common.RoundButton btnTrace;
        private STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox picAnhToanCanh;
        private System.Windows.Forms.Panel panelImage;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Timer timerAutoClose;
    }
}
