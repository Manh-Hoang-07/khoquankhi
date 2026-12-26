namespace STM_KhaiThac_AnNinh.Forms.Records.Details
{
    partial class ThongTinBienSo2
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.btnXacNhanXuLy = new STM_KhaiThac_AnNinh.Controls.Common.RoundButton();
            this.btnCopyAnh = new STM_KhaiThac_AnNinh.Controls.Common.RoundButton();
            this.panelTop = new System.Windows.Forms.TableLayoutPanel();
            this.picMatDoiTuong0 = new System.Windows.Forms.PictureBox();
            this.cardImages = new STM_KhaiThac_AnNinh.Controls.Common.CardTable();
            this.lblKey_lblBienSo = new System.Windows.Forms.Label();
            this.lblBienSo = new System.Windows.Forms.Label();
            this.lblKey_lblThongTin = new System.Windows.Forms.Label();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.lblKey_lblLoaiXe = new System.Windows.Forms.Label();
            this.lblLoaiXe = new System.Windows.Forms.Label();
            this.lblKey_lblMauBien = new System.Windows.Forms.Label();
            this.lblMauBien = new System.Windows.Forms.Label();
            this.lblKey_lblMauXe = new System.Windows.Forms.Label();
            this.lblMauXe = new System.Windows.Forms.Label();
            this.cardInfo = new STM_KhaiThac_AnNinh.Controls.Common.CardTable();
            this.lblKey_lblGps = new System.Windows.Forms.Label();
            this.lblGps = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblBienSoDangKy = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblDonViTruyTim = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.panelBienSoDen = new STM_KhaiThac_AnNinh.Controls.Common.CardTable();
            this.tblSide = new System.Windows.Forms.TableLayoutPanel();
            this.mapCard = new STM_KhaiThac_AnNinh.Controls.Maps.LocationMapCard();
            this.picAnhDoiTuong = new STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox();
            this.panelImage = new System.Windows.Forms.Panel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.panelTop.SuspendLayout();
            this.cardImages.SuspendLayout();
            this.cardInfo.SuspendLayout();
            this.panelBienSoDen.SuspendLayout();
            this.tblSide.SuspendLayout();
            this.panelImage.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoEllipsis = true;
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(0);
            this.lblTieuDe.Text = "Biển số phát hiện";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // lblTime
            // 
            this.lblTime.AutoEllipsis = true;
            this.lblTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.lblTime.Margin = new System.Windows.Forms.Padding(0);
            this.lblTime.Text = "20";
            this.lblTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTime.Visible = false;
            this.lblTime.Size = new System.Drawing.Size(44, 38);
            this.lblTime.Name = "lblTime";
            // 
            // btnXacNhanXuLy
            // 
            this.btnXacNhanXuLy.Anchor = System.Windows.Forms.AnchorStyles.None;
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
            this.btnXacNhanXuLy.Text = "Xác nhận xử lý";
            this.btnXacNhanXuLy.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnXacNhanXuLy.UseVisualStyleBackColor = false;
            this.btnXacNhanXuLy.Visible = false;
            this.btnXacNhanXuLy.Click += new System.EventHandler(this.btnXacNhanXuLy_Click);
            this.btnXacNhanXuLy.Name = "btnXacNhanXuLy";
            // 
            // btnCopyAnh
            // 
            this.btnCopyAnh.Anchor = System.Windows.Forms.AnchorStyles.None;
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
            this.btnCopyAnh.Text = "Lưu ảnh";
            this.btnCopyAnh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCopyAnh.UseVisualStyleBackColor = false;
            this.btnCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            this.btnCopyAnh.Name = "btnCopyAnh";
            // 
            // panelTop
            // 
            this.panelTop.ColumnCount = 4;
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panelTop.Controls.Add(this.lblTieuDe, 0, 0);
            this.panelTop.Controls.Add(this.lblTime, 1, 0);
            this.panelTop.Controls.Add(this.btnXacNhanXuLy, 2, 0);
            this.panelTop.Controls.Add(this.btnCopyAnh, 3, 0);
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Padding = new System.Windows.Forms.Padding(14, 9, 14, 9);
            this.panelTop.Size = new System.Drawing.Size(1200, 56);
            this.panelTop.Name = "panelTop";
            this.panelTop.RowCount = 1;
            this.panelTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // picMatDoiTuong0
            // 
            this.picMatDoiTuong0.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.picMatDoiTuong0.Dock = System.Windows.Forms.DockStyle.Top;
            this.picMatDoiTuong0.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMatDoiTuong0.TabStop = false;
            this.picMatDoiTuong0.Margin = new System.Windows.Forms.Padding(2);
            this.picMatDoiTuong0.Size = new System.Drawing.Size(250, 130);
            this.picMatDoiTuong0.Name = "picMatDoiTuong0";
            // 
            // cardImages
            // 
            this.cardImages.ColumnCount = 1;
            this.cardImages.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardImages.Controls.Add(this.picMatDoiTuong0, 0, 0);
            this.cardImages.AutoSize = true;
            this.cardImages.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cardImages.BackColor = System.Drawing.Color.White;
            this.cardImages.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardImages.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cardImages.Padding = new System.Windows.Forms.Padding(12);
            this.cardImages.Name = "cardImages";
            this.cardImages.RowCount = 1;
            this.cardImages.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // lblKey_lblBienSo
            // 
            this.lblKey_lblBienSo.AutoEllipsis = true;
            this.lblKey_lblBienSo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKey_lblBienSo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKey_lblBienSo.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKey_lblBienSo.Margin = new System.Windows.Forms.Padding(0);
            this.lblKey_lblBienSo.Text = "Biển số";
            this.lblKey_lblBienSo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKey_lblBienSo.Name = "lblKey_lblBienSo";
            // 
            // lblBienSo
            // 
            this.lblBienSo.AutoEllipsis = true;
            this.lblBienSo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBienSo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBienSo.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblBienSo.Margin = new System.Windows.Forms.Padding(0);
            this.lblBienSo.Text = "—";
            this.lblBienSo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBienSo.Name = "lblBienSo";
            // 
            // lblKey_lblThongTin
            // 
            this.lblKey_lblThongTin.AutoSize = true;
            this.lblKey_lblThongTin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKey_lblThongTin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKey_lblThongTin.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKey_lblThongTin.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblKey_lblThongTin.Text = "Thời gian, vị trí";
            this.lblKey_lblThongTin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKey_lblThongTin.Name = "lblKey_lblThongTin";
            // 
            // lblThongTin
            // 
            this.lblThongTin.AutoSize = true;
            this.lblThongTin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblThongTin.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblThongTin.Text = "—";
            this.lblThongTin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblThongTin.Name = "lblThongTin";
            // 
            // lblKey_lblLoaiXe
            // 
            this.lblKey_lblLoaiXe.AutoEllipsis = true;
            this.lblKey_lblLoaiXe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKey_lblLoaiXe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKey_lblLoaiXe.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKey_lblLoaiXe.Margin = new System.Windows.Forms.Padding(0);
            this.lblKey_lblLoaiXe.Text = "Loại xe";
            this.lblKey_lblLoaiXe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKey_lblLoaiXe.Name = "lblKey_lblLoaiXe";
            // 
            // lblLoaiXe
            // 
            this.lblLoaiXe.AutoEllipsis = true;
            this.lblLoaiXe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLoaiXe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLoaiXe.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblLoaiXe.Margin = new System.Windows.Forms.Padding(0);
            this.lblLoaiXe.Text = "—";
            this.lblLoaiXe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLoaiXe.Name = "lblLoaiXe";
            // 
            // lblKey_lblMauBien
            // 
            this.lblKey_lblMauBien.AutoEllipsis = true;
            this.lblKey_lblMauBien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKey_lblMauBien.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKey_lblMauBien.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKey_lblMauBien.Margin = new System.Windows.Forms.Padding(0);
            this.lblKey_lblMauBien.Text = "Màu biển";
            this.lblKey_lblMauBien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKey_lblMauBien.Name = "lblKey_lblMauBien";
            // 
            // lblMauBien
            // 
            this.lblMauBien.AutoEllipsis = true;
            this.lblMauBien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMauBien.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMauBien.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblMauBien.Margin = new System.Windows.Forms.Padding(0);
            this.lblMauBien.Text = "—";
            this.lblMauBien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMauBien.Name = "lblMauBien";
            // 
            // lblKey_lblMauXe
            // 
            this.lblKey_lblMauXe.AutoEllipsis = true;
            this.lblKey_lblMauXe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKey_lblMauXe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKey_lblMauXe.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKey_lblMauXe.Margin = new System.Windows.Forms.Padding(0);
            this.lblKey_lblMauXe.Text = "Màu xe";
            this.lblKey_lblMauXe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKey_lblMauXe.Name = "lblKey_lblMauXe";
            // 
            // lblMauXe
            // 
            this.lblMauXe.AutoEllipsis = true;
            this.lblMauXe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMauXe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMauXe.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblMauXe.Margin = new System.Windows.Forms.Padding(0);
            this.lblMauXe.Text = "—";
            this.lblMauXe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMauXe.Name = "lblMauXe";
            // 
            // lblKey_lblGps
            // 
            this.lblKey_lblGps.AutoSize = true;
            this.lblKey_lblGps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKey_lblGps.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKey_lblGps.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKey_lblGps.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblKey_lblGps.Text = "Tọa độ GPS";
            this.lblKey_lblGps.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKey_lblGps.Name = "lblKey_lblGps";
            // 
            // lblGps
            // 
            this.lblGps.AutoSize = true;
            this.lblGps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblGps.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGps.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblGps.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblGps.Text = "—";
            this.lblGps.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGps.Name = "lblGps";
            // 
            // cardInfo
            // 
            this.cardInfo.ColumnCount = 2;
            this.cardInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.cardInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardInfo.Controls.Add(this.lblKey_lblBienSo, 0, 0);
            this.cardInfo.Controls.Add(this.lblBienSo, 1, 0);
            this.cardInfo.Controls.Add(this.lblKey_lblThongTin, 0, 1);
            this.cardInfo.Controls.Add(this.lblThongTin, 1, 1);
            this.cardInfo.Controls.Add(this.lblKey_lblLoaiXe, 0, 2);
            this.cardInfo.Controls.Add(this.lblLoaiXe, 1, 2);
            this.cardInfo.Controls.Add(this.lblKey_lblMauBien, 0, 3);
            this.cardInfo.Controls.Add(this.lblMauBien, 1, 3);
            this.cardInfo.Controls.Add(this.lblKey_lblMauXe, 0, 4);
            this.cardInfo.Controls.Add(this.lblMauXe, 1, 4);
            this.cardInfo.Controls.Add(this.lblKey_lblGps, 0, 5);
            this.cardInfo.Controls.Add(this.lblGps, 1, 5);
            this.cardInfo.AutoSize = true;
            this.cardInfo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cardInfo.BackColor = System.Drawing.Color.White;
            this.cardInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardInfo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cardInfo.Padding = new System.Windows.Forms.Padding(12);
            this.cardInfo.Name = "cardInfo";
            this.cardInfo.RowCount = 6;
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // label1
            // 
            this.label1.AutoEllipsis = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Text = "Biển số đăng ký";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label1.Name = "label1";
            // 
            // label2
            // 
            this.label2.AutoEllipsis = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Text = "Biển số";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label2.Name = "label2";
            // 
            // lblBienSoDangKy
            // 
            this.lblBienSoDangKy.AutoEllipsis = true;
            this.lblBienSoDangKy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBienSoDangKy.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBienSoDangKy.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblBienSoDangKy.Margin = new System.Windows.Forms.Padding(0);
            this.lblBienSoDangKy.Text = "—";
            this.lblBienSoDangKy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBienSoDangKy.Name = "lblBienSoDangKy";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label3.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.label3.Text = "Đơn vị truy tìm";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label3.Name = "label3";
            // 
            // lblDonViTruyTim
            // 
            this.lblDonViTruyTim.AutoSize = true;
            this.lblDonViTruyTim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDonViTruyTim.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDonViTruyTim.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblDonViTruyTim.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblDonViTruyTim.Text = "—";
            this.lblDonViTruyTim.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDonViTruyTim.Name = "lblDonViTruyTim";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label4.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.label4.Text = "Ghi chú";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label4.Name = "label4";
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGhiChu.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblGhiChu.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblGhiChu.Text = "—";
            this.lblGhiChu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGhiChu.Name = "lblGhiChu";
            // 
            // panelBienSoDen
            // 
            this.panelBienSoDen.ColumnCount = 2;
            this.panelBienSoDen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.panelBienSoDen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelBienSoDen.Controls.Add(this.label1, 0, 0);
            this.panelBienSoDen.SetColumnSpan(this.label1, 2);
            this.panelBienSoDen.Controls.Add(this.label2, 0, 1);
            this.panelBienSoDen.Controls.Add(this.lblBienSoDangKy, 1, 1);
            this.panelBienSoDen.Controls.Add(this.label3, 0, 2);
            this.panelBienSoDen.Controls.Add(this.lblDonViTruyTim, 1, 2);
            this.panelBienSoDen.Controls.Add(this.label4, 0, 3);
            this.panelBienSoDen.Controls.Add(this.lblGhiChu, 1, 3);
            this.panelBienSoDen.AutoSize = true;
            this.panelBienSoDen.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelBienSoDen.BackColor = System.Drawing.Color.White;
            this.panelBienSoDen.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBienSoDen.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.panelBienSoDen.Padding = new System.Windows.Forms.Padding(12);
            this.panelBienSoDen.Visible = false;
            this.panelBienSoDen.Name = "panelBienSoDen";
            this.panelBienSoDen.RowCount = 4;
            this.panelBienSoDen.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.panelBienSoDen.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.panelBienSoDen.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.panelBienSoDen.RowStyles.Add(new System.Windows.Forms.RowStyle());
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
            this.tblSide.ColumnCount = 1;
            this.tblSide.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSide.Controls.Add(this.cardImages, 0, 0);
            this.tblSide.Controls.Add(this.cardInfo, 0, 1);
            this.tblSide.Controls.Add(this.panelBienSoDen, 0, 2);
            this.tblSide.Controls.Add(this.mapCard, 0, 3);
            this.tblSide.AutoScroll = true;
            this.tblSide.BackColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.tblSide.Dock = System.Windows.Forms.DockStyle.Left;
            this.tblSide.Padding = new System.Windows.Forms.Padding(14, 14, 0, 14);
            this.tblSide.Size = new System.Drawing.Size(304, 664);
            this.tblSide.Name = "tblSide";
            this.tblSide.RowCount = 5;
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // picAnhDoiTuong
            // 
            this.picAnhDoiTuong.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.picAnhDoiTuong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picAnhDoiTuong.TabStop = false;
            this.picAnhDoiTuong.Name = "picAnhDoiTuong";
            // 
            // panelImage
            // 
            this.panelImage.Controls.Add(this.picAnhDoiTuong);
            this.panelImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelImage.Padding = new System.Windows.Forms.Padding(10, 14, 14, 14);
            this.panelImage.Name = "panelImage";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "JPEG (*.jpg)|*.jpg";
            // 
            // ThongTinBienSo2
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.panelImage);
            this.Controls.Add(this.tblSide);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "ThongTinBienSo2";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thông tin biển số";
            this.Load += new System.EventHandler(this.ThongTinDoiTuong_Load);
            this.panelImage.ResumeLayout(false);
            this.tblSide.ResumeLayout(false);
            this.tblSide.PerformLayout();
            this.panelBienSoDen.ResumeLayout(false);
            this.panelBienSoDen.PerformLayout();
            this.cardInfo.ResumeLayout(false);
            this.cardInfo.PerformLayout();
            this.cardImages.ResumeLayout(false);
            this.cardImages.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTime;
        private STM_KhaiThac_AnNinh.Controls.Common.RoundButton btnXacNhanXuLy;
        private STM_KhaiThac_AnNinh.Controls.Common.RoundButton btnCopyAnh;
        private System.Windows.Forms.TableLayoutPanel panelTop;
        private System.Windows.Forms.PictureBox picMatDoiTuong0;
        private STM_KhaiThac_AnNinh.Controls.Common.CardTable cardImages;
        private System.Windows.Forms.Label lblKey_lblBienSo;
        private System.Windows.Forms.Label lblBienSo;
        private System.Windows.Forms.Label lblKey_lblThongTin;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblKey_lblLoaiXe;
        private System.Windows.Forms.Label lblLoaiXe;
        private System.Windows.Forms.Label lblKey_lblMauBien;
        private System.Windows.Forms.Label lblMauBien;
        private System.Windows.Forms.Label lblKey_lblMauXe;
        private System.Windows.Forms.Label lblMauXe;
        private STM_KhaiThac_AnNinh.Controls.Common.CardTable cardInfo;
        private System.Windows.Forms.Label lblKey_lblGps;
        private System.Windows.Forms.Label lblGps;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblBienSoDangKy;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblDonViTruyTim;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblGhiChu;
        private STM_KhaiThac_AnNinh.Controls.Common.CardTable panelBienSoDen;
        private System.Windows.Forms.TableLayoutPanel tblSide;
        private STM_KhaiThac_AnNinh.Controls.Maps.LocationMapCard mapCard;
        private STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox picAnhDoiTuong;
        private System.Windows.Forms.Panel panelImage;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    }
}
