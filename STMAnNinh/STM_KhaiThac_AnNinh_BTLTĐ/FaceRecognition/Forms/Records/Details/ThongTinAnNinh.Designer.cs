namespace STM_KhaiThac_AnNinh.Forms.Records.Details
{
    partial class ThongTinAnNinh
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
            this.btnVmsVideo = new STM_KhaiThac_AnNinh.Controls.Common.RoundButton();
            this.btnCopyAnh = new STM_KhaiThac_AnNinh.Controls.Common.RoundButton();
            this.panelTop = new System.Windows.Forms.TableLayoutPanel();
            this.picObject = new System.Windows.Forms.PictureBox();
            this.picKM = new System.Windows.Forms.PictureBox();
            this.cardImages = new STM_KhaiThac_AnNinh.Controls.Common.CardTable();
            this.lblKey_lblBienSo = new System.Windows.Forms.Label();
            this.lblBienSo = new System.Windows.Forms.Label();
            this.lblKey_lblThongTin = new System.Windows.Forms.Label();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.cardInfo = new STM_KhaiThac_AnNinh.Controls.Common.CardTable();
            this.lblKey_lblNgayGio = new System.Windows.Forms.Label();
            this.lblNgayGio = new System.Windows.Forms.Label();
            this.lblKey_lblGps = new System.Windows.Forms.Label();
            this.lblGps = new System.Windows.Forms.Label();
            this.tblSide = new System.Windows.Forms.TableLayoutPanel();
            this.mapCard = new STM_KhaiThac_AnNinh.Controls.Maps.LocationMapCard();
            this.picAnhToanCanh = new STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox();
            this.panelImage = new System.Windows.Forms.Panel();
            this.timerAutoClose = new System.Windows.Forms.Timer(this.components);
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.panelTop.SuspendLayout();
            this.cardImages.SuspendLayout();
            this.cardInfo.SuspendLayout();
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
            this.lblTieuDe.Text = "Cảnh báo";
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
            // btnVmsVideo
            // 
            this.btnVmsVideo.Anchor = System.Windows.Forms.AnchorStyles.None;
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
            this.btnVmsVideo.Size = new System.Drawing.Size(100, 38);
            this.btnVmsVideo.Text = "Video VMS";
            this.btnVmsVideo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnVmsVideo.UseVisualStyleBackColor = false;
            this.btnVmsVideo.Click += new System.EventHandler(this.btnVmsVideo_Click);
            this.btnVmsVideo.Name = "btnVmsVideo";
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
            this.panelTop.Controls.Add(this.btnVmsVideo, 2, 0);
            this.panelTop.Controls.Add(this.btnCopyAnh, 3, 0);
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Padding = new System.Windows.Forms.Padding(14, 9, 14, 9);
            this.panelTop.Size = new System.Drawing.Size(1200, 56);
            this.panelTop.Name = "panelTop";
            this.panelTop.RowCount = 1;
            this.panelTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // picObject
            // 
            this.picObject.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.picObject.Dock = System.Windows.Forms.DockStyle.Top;
            this.picObject.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picObject.TabStop = false;
            this.picObject.Margin = new System.Windows.Forms.Padding(2);
            this.picObject.Size = new System.Drawing.Size(250, 200);
            this.picObject.Click += new System.EventHandler(this.picBienSo_Click);
            this.picObject.Name = "picObject";
            // 
            // picKM
            // 
            this.picKM.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.picKM.Dock = System.Windows.Forms.DockStyle.Top;
            this.picKM.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picKM.TabStop = false;
            this.picKM.Margin = new System.Windows.Forms.Padding(2);
            this.picKM.Size = new System.Drawing.Size(250, 90);
            this.picKM.Visible = false;
            this.picKM.Click += new System.EventHandler(this.picBienSo_Click);
            this.picKM.Name = "picKM";
            // 
            // cardImages
            // 
            this.cardImages.ColumnCount = 1;
            this.cardImages.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardImages.Controls.Add(this.picObject, 0, 0);
            this.cardImages.Controls.Add(this.picKM, 0, 1);
            this.cardImages.AutoSize = true;
            this.cardImages.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cardImages.BackColor = System.Drawing.Color.White;
            this.cardImages.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardImages.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cardImages.Padding = new System.Windows.Forms.Padding(12);
            this.cardImages.Name = "cardImages";
            this.cardImages.RowCount = 2;
            this.cardImages.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardImages.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // lblKey_lblBienSo
            // 
            this.lblKey_lblBienSo.AutoSize = true;
            this.lblKey_lblBienSo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKey_lblBienSo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKey_lblBienSo.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKey_lblBienSo.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblKey_lblBienSo.Text = "Loại cảnh báo";
            this.lblKey_lblBienSo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKey_lblBienSo.Name = "lblKey_lblBienSo";
            // 
            // lblBienSo
            // 
            this.lblBienSo.AutoSize = true;
            this.lblBienSo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBienSo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBienSo.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblBienSo.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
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
            this.lblKey_lblThongTin.Text = "Camera";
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
            // lblKey_lblNgayGio
            //
            this.lblKey_lblNgayGio.AutoSize = true;
            this.lblKey_lblNgayGio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKey_lblNgayGio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKey_lblNgayGio.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblKey_lblNgayGio.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblKey_lblNgayGio.Text = "Thời gian";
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
            this.cardInfo.Controls.Add(this.lblKey_lblNgayGio, 0, 2);
            this.cardInfo.Controls.Add(this.lblNgayGio, 1, 2);
            this.cardInfo.Controls.Add(this.lblKey_lblGps, 0, 3);
            this.cardInfo.Controls.Add(this.lblGps, 1, 3);
            this.cardInfo.AutoSize = true;
            this.cardInfo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cardInfo.BackColor = System.Drawing.Color.White;
            this.cardInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardInfo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cardInfo.Padding = new System.Windows.Forms.Padding(12);
            this.cardInfo.Name = "cardInfo";
            this.cardInfo.RowCount = 4;
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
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
            this.tblSide.Controls.Add(this.mapCard, 0, 2);
            this.tblSide.AutoScroll = true;
            this.tblSide.BackColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.tblSide.Dock = System.Windows.Forms.DockStyle.Left;
            this.tblSide.Padding = new System.Windows.Forms.Padding(14, 14, 0, 14);
            this.tblSide.Size = new System.Drawing.Size(304, 664);
            this.tblSide.Name = "tblSide";
            this.tblSide.RowCount = 4;
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // picAnhToanCanh
            // 
            this.picAnhToanCanh.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.picAnhToanCanh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picAnhToanCanh.TabStop = false;
            this.picAnhToanCanh.Name = "picAnhToanCanh";
            // 
            // panelImage
            // 
            this.panelImage.Controls.Add(this.picAnhToanCanh);
            this.panelImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelImage.Padding = new System.Windows.Forms.Padding(10, 14, 14, 14);
            this.panelImage.Name = "panelImage";
            // 
            // timerAutoClose
            // 
            this.timerAutoClose.Interval = 1000;
            this.timerAutoClose.Tick += new System.EventHandler(this.timerAutoClose_Tick);
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "JPEG (*.jpg)|*.jpg";
            // 
            // ThongTinAnNinh
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.panelImage);
            this.Controls.Add(this.tblSide);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "ThongTinAnNinh";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thông tin sự kiện an ninh";
            this.Load += new System.EventHandler(this.ThongTinAnNinh_Load);
            this.panelImage.ResumeLayout(false);
            this.tblSide.ResumeLayout(false);
            this.tblSide.PerformLayout();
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
        private STM_KhaiThac_AnNinh.Controls.Common.RoundButton btnVmsVideo;
        private STM_KhaiThac_AnNinh.Controls.Common.RoundButton btnCopyAnh;
        private System.Windows.Forms.TableLayoutPanel panelTop;
        private System.Windows.Forms.PictureBox picObject;
        private System.Windows.Forms.PictureBox picKM;
        private STM_KhaiThac_AnNinh.Controls.Common.CardTable cardImages;
        private System.Windows.Forms.Label lblKey_lblBienSo;
        private System.Windows.Forms.Label lblBienSo;
        private System.Windows.Forms.Label lblKey_lblThongTin;
        private System.Windows.Forms.Label lblThongTin;
        private STM_KhaiThac_AnNinh.Controls.Common.CardTable cardInfo;
        private System.Windows.Forms.Label lblKey_lblNgayGio;
        private System.Windows.Forms.Label lblNgayGio;
        private System.Windows.Forms.Label lblKey_lblGps;
        private System.Windows.Forms.Label lblGps;
        private System.Windows.Forms.TableLayoutPanel tblSide;
        private STM_KhaiThac_AnNinh.Controls.Maps.LocationMapCard mapCard;
        private STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox picAnhToanCanh;
        private System.Windows.Forms.Panel panelImage;
        private System.Windows.Forms.Timer timerAutoClose;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    }
}
