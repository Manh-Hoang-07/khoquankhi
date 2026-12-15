namespace STM_KhaiThac_AnNinh.Forms.Records.Details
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
            this.components = new System.ComponentModel.Container();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.btnXacNhanXuLy = new STM_KhaiThac_AnNinh.Controls.Common.RoundButton();
            this.btnCopyAnh = new STM_KhaiThac_AnNinh.Controls.Common.RoundButton();
            this.btnVideo = new STM_KhaiThac_AnNinh.Controls.Common.RoundButton();
            this.panelTop = new System.Windows.Forms.TableLayoutPanel();
            this.picMatDoiTuong0 = new System.Windows.Forms.PictureBox();
            this.cardImages = new STM_KhaiThac_AnNinh.Controls.Common.CardTable();
            this.lblKey_lblCamera = new System.Windows.Forms.Label();
            this.lblCamera = new System.Windows.Forms.Label();
            this.lblKey_lblNgayGio = new System.Windows.Forms.Label();
            this.lblNgayGio = new System.Windows.Forms.Label();
            this.lblKey_lblBienSo = new System.Windows.Forms.Label();
            this.lblBienSo = new System.Windows.Forms.Label();
            this.cardInfo = new STM_KhaiThac_AnNinh.Controls.Common.CardTable();
            this.tblSide = new System.Windows.Forms.TableLayoutPanel();
            this.mapCard = new STM_KhaiThac_AnNinh.Controls.Maps.LocationMapCard();
            this.picAnhDoiTuong = new STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox();
            this.panelImage = new System.Windows.Forms.Panel();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoEllipsis = true;
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblTieuDe.Text = "Cảnh báo";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // btnXacNhanXuLy
            // 
            this.btnXacNhanXuLy.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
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
            this.btnXacNhanXuLy.Size = new System.Drawing.Size(160, 38);
            this.btnXacNhanXuLy.Text = "Xác nhận xử lý";
            this.btnXacNhanXuLy.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnXacNhanXuLy.UseVisualStyleBackColor = false;
            this.btnXacNhanXuLy.Click += new System.EventHandler(this.btnXacNhanXuLy_Click);
            this.btnXacNhanXuLy.Name = "btnXacNhanXuLy";
            // 
            // btnCopyAnh
            // 
            this.btnCopyAnh.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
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
            this.btnCopyAnh.Size = new System.Drawing.Size(116, 38);
            this.btnCopyAnh.Text = "Lưu ảnh";
            this.btnCopyAnh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCopyAnh.UseVisualStyleBackColor = false;
            this.btnCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            this.btnCopyAnh.Name = "btnCopyAnh";
            //
            // btnVideo
            //
            this.btnVideo.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnVideo.BackColor = System.Drawing.Color.White;
            this.btnVideo.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnVideo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVideo.Enabled = false;
            this.btnVideo.FlatAppearance.BorderSize = 0;
            this.btnVideo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnVideo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVideo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnVideo.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnVideo.IconChar = FontAwesome.Sharp.IconChar.Play;
            this.btnVideo.IconColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnVideo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnVideo.IconSize = 18;
            this.btnVideo.Size = new System.Drawing.Size(100, 38);
            this.btnVideo.Text = "Video";
            this.btnVideo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnVideo.UseVisualStyleBackColor = false;
            this.btnVideo.Click += new System.EventHandler(this.btnVideo_Click);
            this.btnVideo.Name = "btnVideo";
            //
            // panelTop
            //
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.ColumnCount = 4;
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panelTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.panelTop.Controls.Add(this.lblTieuDe, 0, 0);
            this.panelTop.Controls.Add(this.btnXacNhanXuLy, 1, 0);
            this.panelTop.Controls.Add(this.btnVideo, 2, 0);
            this.panelTop.Controls.Add(this.btnCopyAnh, 3, 0);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Padding = new System.Windows.Forms.Padding(14, 9, 14, 9);
            this.panelTop.RowCount = 1;
            this.panelTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelTop.Size = new System.Drawing.Size(1200, 56);
            this.panelTop.TabIndex = 0;
            this.panelTop.Name = "panelTop";
            // 
            // picMatDoiTuong0
            // 
            this.picMatDoiTuong0.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.picMatDoiTuong0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picMatDoiTuong0.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.picMatDoiTuong0.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMatDoiTuong0.TabStop = false;
            this.picMatDoiTuong0.Visible = false;
            this.picMatDoiTuong0.Name = "picMatDoiTuong0";
            // 
            // cardImages
            // 
            this.cardImages.AutoSize = true;
            this.cardImages.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cardImages.BackColor = System.Drawing.Color.White;
            this.cardImages.ColumnCount = 1;
            this.cardImages.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardImages.Controls.Add(this.picMatDoiTuong0, 0, 0);
            this.cardImages.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardImages.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cardImages.Padding = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.cardImages.RowCount = 1;
            this.cardImages.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.cardImages.Visible = false;
            this.cardImages.Name = "cardImages";
            // 
            // lblKey_lblCamera
            // 
            this.lblKey_lblCamera.AutoEllipsis = true;
            this.lblKey_lblCamera.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKey_lblCamera.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKey_lblCamera.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKey_lblCamera.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblKey_lblCamera.Text = "Camera";
            this.lblKey_lblCamera.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKey_lblCamera.Name = "lblKey_lblCamera";
            // 
            // lblCamera
            // 
            this.lblCamera.AutoEllipsis = true;
            this.lblCamera.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCamera.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCamera.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblCamera.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblCamera.Text = "—";
            this.lblCamera.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCamera.Name = "lblCamera";
            // 
            // lblKey_lblNgayGio
            // 
            this.lblKey_lblNgayGio.AutoEllipsis = true;
            this.lblKey_lblNgayGio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKey_lblNgayGio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKey_lblNgayGio.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKey_lblNgayGio.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblKey_lblNgayGio.Text = "Thời gian";
            this.lblKey_lblNgayGio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKey_lblNgayGio.Name = "lblKey_lblNgayGio";
            // 
            // lblNgayGio
            // 
            this.lblNgayGio.AutoEllipsis = true;
            this.lblNgayGio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNgayGio.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNgayGio.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblNgayGio.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblNgayGio.Text = "—";
            this.lblNgayGio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNgayGio.Name = "lblNgayGio";
            // 
            // lblKey_lblBienSo
            // 
            this.lblKey_lblBienSo.AutoEllipsis = true;
            this.lblKey_lblBienSo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKey_lblBienSo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKey_lblBienSo.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKey_lblBienSo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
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
            this.lblBienSo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblBienSo.Text = "—";
            this.lblBienSo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBienSo.Name = "lblBienSo";
            // 
            // cardInfo
            // 
            this.cardInfo.AutoSize = true;
            this.cardInfo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cardInfo.BackColor = System.Drawing.Color.White;
            this.cardInfo.ColumnCount = 2;
            this.cardInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.cardInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardInfo.Controls.Add(this.lblKey_lblCamera, 0, 0);
            this.cardInfo.Controls.Add(this.lblCamera, 1, 0);
            this.cardInfo.Controls.Add(this.lblKey_lblNgayGio, 0, 1);
            this.cardInfo.Controls.Add(this.lblNgayGio, 1, 1);
            this.cardInfo.Controls.Add(this.lblKey_lblBienSo, 0, 2);
            this.cardInfo.Controls.Add(this.lblBienSo, 1, 2);
            this.cardInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardInfo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cardInfo.Padding = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.cardInfo.RowCount = 3;
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.cardInfo.Name = "cardInfo";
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
            this.tblSide.AutoScroll = true;
            this.tblSide.BackColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.tblSide.ColumnCount = 1;
            this.tblSide.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSide.Controls.Add(this.cardImages, 0, 0);
            this.tblSide.Controls.Add(this.cardInfo, 0, 1);
            this.tblSide.Controls.Add(this.mapCard, 0, 2);
            this.tblSide.Dock = System.Windows.Forms.DockStyle.Left;
            this.tblSide.Padding = new System.Windows.Forms.Padding(14, 14, 0, 14);
            this.tblSide.RowCount = 4;
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSide.Size = new System.Drawing.Size(304, 664);
            this.tblSide.TabIndex = 1;
            this.tblSide.Name = "tblSide";
            // 
            // picAnhDoiTuong
            // 
            this.picAnhDoiTuong.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.picAnhDoiTuong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picAnhDoiTuong.Stretch = true;
            this.picAnhDoiTuong.TabStop = false;
            this.picAnhDoiTuong.Name = "picAnhDoiTuong";
            // 
            // panelImage
            // 
            this.panelImage.Controls.Add(this.picAnhDoiTuong);
            this.panelImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelImage.Padding = new System.Windows.Forms.Padding(10, 14, 14, 14);
            this.panelImage.TabIndex = 2;
            this.panelImage.Name = "panelImage";
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "JPEG (*.jpg)|*.jpg";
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
            this.MinimumSize = new System.Drawing.Size(1000, 700);
            this.Name = "ThongTinChiTietCanhBao";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thông tin cảnh báo";
            this.Load += new System.EventHandler(this.ThongTinDoiTuong_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private STM_KhaiThac_AnNinh.Controls.Common.RoundButton btnXacNhanXuLy;
        private STM_KhaiThac_AnNinh.Controls.Common.RoundButton btnCopyAnh;
        private STM_KhaiThac_AnNinh.Controls.Common.RoundButton btnVideo;
        private System.Windows.Forms.TableLayoutPanel panelTop;
        private System.Windows.Forms.PictureBox picMatDoiTuong0;
        private STM_KhaiThac_AnNinh.Controls.Common.CardTable cardImages;
        private System.Windows.Forms.Label lblKey_lblCamera;
        private System.Windows.Forms.Label lblCamera;
        private System.Windows.Forms.Label lblKey_lblNgayGio;
        private System.Windows.Forms.Label lblNgayGio;
        private System.Windows.Forms.Label lblKey_lblBienSo;
        private System.Windows.Forms.Label lblBienSo;
        private STM_KhaiThac_AnNinh.Controls.Common.CardTable cardInfo;
        private System.Windows.Forms.TableLayoutPanel tblSide;
        private STM_KhaiThac_AnNinh.Controls.Maps.LocationMapCard mapCard;
        private STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox picAnhDoiTuong;
        private System.Windows.Forms.Panel panelImage;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    }
}
