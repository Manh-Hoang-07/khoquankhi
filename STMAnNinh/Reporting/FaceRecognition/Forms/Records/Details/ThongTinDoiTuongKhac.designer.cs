namespace STM_KhaiThac_AnNinh.Forms.Records.Details
{
    partial class ThongTinDoiTuongKhac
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
            this.btnDoiAnhGomNhom = new STM_KhaiThac_AnNinh.Controls.Common.RoundButton();
            this.btnCopyAnh = new STM_KhaiThac_AnNinh.Controls.Common.RoundButton();
            this.btnCopyAnhGoc = new STM_KhaiThac_AnNinh.Controls.Common.RoundButton();
            this.panelTop = new System.Windows.Forms.TableLayoutPanel();
            this.picMatDoiTuong0 = new System.Windows.Forms.PictureBox();
            this.cardImages = new STM_KhaiThac_AnNinh.Controls.Common.CardTable();
            this.lblKey_lblNgayGio = new System.Windows.Forms.Label();
            this.lblNgayGio = new System.Windows.Forms.Label();
            this.cardInfo = new STM_KhaiThac_AnNinh.Controls.Common.CardTable();
            this.label1 = new System.Windows.Forms.Label();
            this.lblKey_lblGioiTinh = new System.Windows.Forms.Label();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.lblKey_lblTuoi = new System.Windows.Forms.Label();
            this.lblTuoi = new System.Windows.Forms.Label();
            this.lblKey_lblBieuCam = new System.Windows.Forms.Label();
            this.lblBieuCam = new System.Windows.Forms.Label();
            this.lblKey_lblKhauTrang = new System.Windows.Forms.Label();
            this.lblKhauTrang = new System.Windows.Forms.Label();
            this.lblKey_lblRauRia = new System.Windows.Forms.Label();
            this.lblRauRia = new System.Windows.Forms.Label();
            this.lblKey_lblDeoKinh = new System.Windows.Forms.Label();
            this.lblDeoKinh = new System.Windows.Forms.Label();
            this.cardDacTinh = new STM_KhaiThac_AnNinh.Controls.Common.CardTable();
            this.tblSide = new System.Windows.Forms.TableLayoutPanel();
            this.mapCard = new STM_KhaiThac_AnNinh.Controls.Maps.LocationMapCard();
            this.picAnhDoiTuong = new STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox();
            this.panelImage = new System.Windows.Forms.Panel();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.panelTop.SuspendLayout();
            this.cardImages.SuspendLayout();
            this.cardInfo.SuspendLayout();
            this.cardDacTinh.SuspendLayout();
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
            this.lblTieuDe.Text = "Khuôn mặt phát hiện";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // btnDoiAnhGomNhom
            // 
            this.btnDoiAnhGomNhom.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDoiAnhGomNhom.BackColor = System.Drawing.Color.White;
            this.btnDoiAnhGomNhom.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnDoiAnhGomNhom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDoiAnhGomNhom.FlatAppearance.BorderSize = 0;
            this.btnDoiAnhGomNhom.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnDoiAnhGomNhom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDoiAnhGomNhom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDoiAnhGomNhom.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnDoiAnhGomNhom.IconChar = FontAwesome.Sharp.IconChar.Images;
            this.btnDoiAnhGomNhom.IconColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnDoiAnhGomNhom.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnDoiAnhGomNhom.IconSize = 18;
            this.btnDoiAnhGomNhom.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnDoiAnhGomNhom.Size = new System.Drawing.Size(180, 38);
            this.btnDoiAnhGomNhom.Text = "Hiện ảnh gom nhóm";
            this.btnDoiAnhGomNhom.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDoiAnhGomNhom.UseVisualStyleBackColor = false;
            this.btnDoiAnhGomNhom.Visible = false;
            this.btnDoiAnhGomNhom.Click += new System.EventHandler(this.btnDoiAnhGomNhom_Click);
            this.btnDoiAnhGomNhom.Name = "btnDoiAnhGomNhom";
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
            // btnCopyAnhGoc
            // 
            this.btnCopyAnhGoc.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnCopyAnhGoc.BackColor = System.Drawing.Color.White;
            this.btnCopyAnhGoc.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnCopyAnhGoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopyAnhGoc.FlatAppearance.BorderSize = 0;
            this.btnCopyAnhGoc.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnCopyAnhGoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopyAnhGoc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCopyAnhGoc.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnCopyAnhGoc.IconChar = FontAwesome.Sharp.IconChar.Download;
            this.btnCopyAnhGoc.IconColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnCopyAnhGoc.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnCopyAnhGoc.IconSize = 18;
            this.btnCopyAnhGoc.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCopyAnhGoc.Size = new System.Drawing.Size(140, 38);
            this.btnCopyAnhGoc.Text = "Lưu ảnh gốc";
            this.btnCopyAnhGoc.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCopyAnhGoc.UseVisualStyleBackColor = false;
            this.btnCopyAnhGoc.Click += new System.EventHandler(this.btnCopyAnhGoc_Click);
            this.btnCopyAnhGoc.Name = "btnCopyAnhGoc";
            // 
            // panelTop
            // 
            this.panelTop.ColumnCount = 4;
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panelTop.Controls.Add(this.lblTieuDe, 0, 0);
            this.panelTop.Controls.Add(this.btnDoiAnhGomNhom, 1, 0);
            this.panelTop.Controls.Add(this.btnCopyAnh, 2, 0);
            this.panelTop.Controls.Add(this.btnCopyAnhGoc, 3, 0);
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
            this.picMatDoiTuong0.Size = new System.Drawing.Size(250, 220);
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
            // lblKey_lblNgayGio
            // 
            this.lblKey_lblNgayGio.AutoSize = true;
            this.lblKey_lblNgayGio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKey_lblNgayGio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKey_lblNgayGio.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKey_lblNgayGio.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblKey_lblNgayGio.Text = "Camera, thời gian";
            this.lblKey_lblNgayGio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKey_lblNgayGio.Name = "lblKey_lblNgayGio";
            // 
            // lblNgayGio
            // 
            this.lblNgayGio.AutoSize = true;
            this.lblNgayGio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNgayGio.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNgayGio.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblNgayGio.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblNgayGio.Text = "—";
            this.lblNgayGio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNgayGio.Name = "lblNgayGio";
            // 
            // cardInfo
            // 
            this.cardInfo.ColumnCount = 2;
            this.cardInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.cardInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardInfo.Controls.Add(this.lblKey_lblNgayGio, 0, 0);
            this.cardInfo.Controls.Add(this.lblNgayGio, 1, 0);
            this.cardInfo.AutoSize = true;
            this.cardInfo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cardInfo.BackColor = System.Drawing.Color.White;
            this.cardInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardInfo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cardInfo.Padding = new System.Windows.Forms.Padding(12);
            this.cardInfo.Name = "cardInfo";
            this.cardInfo.RowCount = 1;
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // label1
            // 
            this.label1.AutoEllipsis = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Text = "Đặc tính khuôn mặt";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label1.Name = "label1";
            // 
            // lblKey_lblGioiTinh
            // 
            this.lblKey_lblGioiTinh.AutoEllipsis = true;
            this.lblKey_lblGioiTinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKey_lblGioiTinh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKey_lblGioiTinh.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKey_lblGioiTinh.Margin = new System.Windows.Forms.Padding(0);
            this.lblKey_lblGioiTinh.Text = "Giới tính";
            this.lblKey_lblGioiTinh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKey_lblGioiTinh.Name = "lblKey_lblGioiTinh";
            // 
            // lblGioiTinh
            // 
            this.lblGioiTinh.AutoEllipsis = true;
            this.lblGioiTinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblGioiTinh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGioiTinh.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblGioiTinh.Margin = new System.Windows.Forms.Padding(0);
            this.lblGioiTinh.Text = "—";
            this.lblGioiTinh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGioiTinh.Name = "lblGioiTinh";
            // 
            // lblKey_lblTuoi
            // 
            this.lblKey_lblTuoi.AutoEllipsis = true;
            this.lblKey_lblTuoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKey_lblTuoi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKey_lblTuoi.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKey_lblTuoi.Margin = new System.Windows.Forms.Padding(0);
            this.lblKey_lblTuoi.Text = "Tuổi";
            this.lblKey_lblTuoi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKey_lblTuoi.Name = "lblKey_lblTuoi";
            // 
            // lblTuoi
            // 
            this.lblTuoi.AutoEllipsis = true;
            this.lblTuoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTuoi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTuoi.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblTuoi.Margin = new System.Windows.Forms.Padding(0);
            this.lblTuoi.Text = "—";
            this.lblTuoi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTuoi.Name = "lblTuoi";
            // 
            // lblKey_lblBieuCam
            // 
            this.lblKey_lblBieuCam.AutoEllipsis = true;
            this.lblKey_lblBieuCam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKey_lblBieuCam.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKey_lblBieuCam.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKey_lblBieuCam.Margin = new System.Windows.Forms.Padding(0);
            this.lblKey_lblBieuCam.Text = "Biểu cảm";
            this.lblKey_lblBieuCam.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKey_lblBieuCam.Name = "lblKey_lblBieuCam";
            // 
            // lblBieuCam
            // 
            this.lblBieuCam.AutoEllipsis = true;
            this.lblBieuCam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBieuCam.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBieuCam.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblBieuCam.Margin = new System.Windows.Forms.Padding(0);
            this.lblBieuCam.Text = "—";
            this.lblBieuCam.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBieuCam.Name = "lblBieuCam";
            // 
            // lblKey_lblKhauTrang
            // 
            this.lblKey_lblKhauTrang.AutoEllipsis = true;
            this.lblKey_lblKhauTrang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKey_lblKhauTrang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKey_lblKhauTrang.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKey_lblKhauTrang.Margin = new System.Windows.Forms.Padding(0);
            this.lblKey_lblKhauTrang.Text = "Khẩu trang";
            this.lblKey_lblKhauTrang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKey_lblKhauTrang.Name = "lblKey_lblKhauTrang";
            // 
            // lblKhauTrang
            // 
            this.lblKhauTrang.AutoEllipsis = true;
            this.lblKhauTrang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKhauTrang.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKhauTrang.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblKhauTrang.Margin = new System.Windows.Forms.Padding(0);
            this.lblKhauTrang.Text = "—";
            this.lblKhauTrang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKhauTrang.Name = "lblKhauTrang";
            // 
            // lblKey_lblRauRia
            // 
            this.lblKey_lblRauRia.AutoEllipsis = true;
            this.lblKey_lblRauRia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKey_lblRauRia.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKey_lblRauRia.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKey_lblRauRia.Margin = new System.Windows.Forms.Padding(0);
            this.lblKey_lblRauRia.Text = "Râu ria";
            this.lblKey_lblRauRia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKey_lblRauRia.Name = "lblKey_lblRauRia";
            // 
            // lblRauRia
            // 
            this.lblRauRia.AutoEllipsis = true;
            this.lblRauRia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRauRia.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRauRia.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblRauRia.Margin = new System.Windows.Forms.Padding(0);
            this.lblRauRia.Text = "—";
            this.lblRauRia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRauRia.Name = "lblRauRia";
            // 
            // lblKey_lblDeoKinh
            // 
            this.lblKey_lblDeoKinh.AutoEllipsis = true;
            this.lblKey_lblDeoKinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKey_lblDeoKinh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKey_lblDeoKinh.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKey_lblDeoKinh.Margin = new System.Windows.Forms.Padding(0);
            this.lblKey_lblDeoKinh.Text = "Đeo kính";
            this.lblKey_lblDeoKinh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKey_lblDeoKinh.Name = "lblKey_lblDeoKinh";
            // 
            // lblDeoKinh
            // 
            this.lblDeoKinh.AutoEllipsis = true;
            this.lblDeoKinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDeoKinh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDeoKinh.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblDeoKinh.Margin = new System.Windows.Forms.Padding(0);
            this.lblDeoKinh.Text = "—";
            this.lblDeoKinh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDeoKinh.Name = "lblDeoKinh";
            // 
            // cardDacTinh
            // 
            this.cardDacTinh.ColumnCount = 2;
            this.cardDacTinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.cardDacTinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardDacTinh.Controls.Add(this.label1, 0, 0);
            this.cardDacTinh.SetColumnSpan(this.label1, 2);
            this.cardDacTinh.Controls.Add(this.lblKey_lblGioiTinh, 0, 1);
            this.cardDacTinh.Controls.Add(this.lblGioiTinh, 1, 1);
            this.cardDacTinh.Controls.Add(this.lblKey_lblTuoi, 0, 2);
            this.cardDacTinh.Controls.Add(this.lblTuoi, 1, 2);
            this.cardDacTinh.Controls.Add(this.lblKey_lblBieuCam, 0, 3);
            this.cardDacTinh.Controls.Add(this.lblBieuCam, 1, 3);
            this.cardDacTinh.Controls.Add(this.lblKey_lblKhauTrang, 0, 4);
            this.cardDacTinh.Controls.Add(this.lblKhauTrang, 1, 4);
            this.cardDacTinh.Controls.Add(this.lblKey_lblRauRia, 0, 5);
            this.cardDacTinh.Controls.Add(this.lblRauRia, 1, 5);
            this.cardDacTinh.Controls.Add(this.lblKey_lblDeoKinh, 0, 6);
            this.cardDacTinh.Controls.Add(this.lblDeoKinh, 1, 6);
            this.cardDacTinh.AutoSize = true;
            this.cardDacTinh.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cardDacTinh.BackColor = System.Drawing.Color.White;
            this.cardDacTinh.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardDacTinh.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cardDacTinh.Padding = new System.Windows.Forms.Padding(12);
            this.cardDacTinh.Name = "cardDacTinh";
            this.cardDacTinh.RowCount = 7;
            this.cardDacTinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.cardDacTinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.cardDacTinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.cardDacTinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.cardDacTinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.cardDacTinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.cardDacTinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            // 
            // mapCard
            // 
            this.mapCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.mapCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.mapCard.Name = "mapCard";
            this.mapCard.Size = new System.Drawing.Size(290, 240);
            this.mapCard.Visible = false;
            // 
            // tblSide
            // 
            this.tblSide.ColumnCount = 1;
            this.tblSide.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSide.Controls.Add(this.cardImages, 0, 0);
            this.tblSide.Controls.Add(this.cardInfo, 0, 1);
            this.tblSide.Controls.Add(this.cardDacTinh, 0, 2);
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
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "JPEG (*.jpg)|*.jpg";
            // 
            // ThongTinDoiTuongKhac
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.panelImage);
            this.Controls.Add(this.tblSide);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "ThongTinDoiTuongKhac";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thông tin khuôn mặt";
            this.Load += new System.EventHandler(this.ThongTinDoiTuong_Load);
            this.panelImage.ResumeLayout(false);
            this.tblSide.ResumeLayout(false);
            this.tblSide.PerformLayout();
            this.cardDacTinh.ResumeLayout(false);
            this.cardDacTinh.PerformLayout();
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
        private STM_KhaiThac_AnNinh.Controls.Common.RoundButton btnDoiAnhGomNhom;
        private STM_KhaiThac_AnNinh.Controls.Common.RoundButton btnCopyAnh;
        private STM_KhaiThac_AnNinh.Controls.Common.RoundButton btnCopyAnhGoc;
        private System.Windows.Forms.TableLayoutPanel panelTop;
        private System.Windows.Forms.PictureBox picMatDoiTuong0;
        private STM_KhaiThac_AnNinh.Controls.Common.CardTable cardImages;
        private System.Windows.Forms.Label lblKey_lblNgayGio;
        private System.Windows.Forms.Label lblNgayGio;
        private STM_KhaiThac_AnNinh.Controls.Common.CardTable cardInfo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblKey_lblGioiTinh;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.Label lblKey_lblTuoi;
        private System.Windows.Forms.Label lblTuoi;
        private System.Windows.Forms.Label lblKey_lblBieuCam;
        private System.Windows.Forms.Label lblBieuCam;
        private System.Windows.Forms.Label lblKey_lblKhauTrang;
        private System.Windows.Forms.Label lblKhauTrang;
        private System.Windows.Forms.Label lblKey_lblRauRia;
        private System.Windows.Forms.Label lblRauRia;
        private System.Windows.Forms.Label lblKey_lblDeoKinh;
        private System.Windows.Forms.Label lblDeoKinh;
        private STM_KhaiThac_AnNinh.Controls.Common.CardTable cardDacTinh;
        private System.Windows.Forms.TableLayoutPanel tblSide;
        private STM_KhaiThac_AnNinh.Controls.Maps.LocationMapCard mapCard;
        private STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox picAnhDoiTuong;
        private System.Windows.Forms.Panel panelImage;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    }
}
