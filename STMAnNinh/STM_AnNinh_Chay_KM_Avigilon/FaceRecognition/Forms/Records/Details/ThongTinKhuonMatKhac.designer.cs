namespace STM_AnNinh.Forms.Records.Details
{
    partial class ThongTinKhuonMatKhac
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
            this.btnXacNhanXuLy = new STM_AnNinh.Controls.Common.RoundButton();
            this.btnCopyAnh = new STM_AnNinh.Controls.Common.RoundButton();
            this.btnCopyAnhGoc = new STM_AnNinh.Controls.Common.RoundButton();
            this.panelTop = new System.Windows.Forms.TableLayoutPanel();
            this.picMatDoiTuong0 = new System.Windows.Forms.PictureBox();
            this.lblCap_picMatDoiTuong0 = new System.Windows.Forms.Label();
            this.cardImages = new STM_AnNinh.Controls.Common.CardTable();
            this.lblKey_lblCamera = new System.Windows.Forms.Label();
            this.lblCamera = new System.Windows.Forms.Label();
            this.lblKey_lblNgayGio = new System.Windows.Forms.Label();
            this.lblNgayGio = new System.Windows.Forms.Label();
            this.cardInfo = new STM_AnNinh.Controls.Common.CardTable();
            this.btnDoiAnhGomNhom = new STM_AnNinh.Controls.Common.RoundButton();
            this.btnAdd = new STM_AnNinh.Controls.Common.RoundButton();
            this.btnEdit = new STM_AnNinh.Controls.Common.RoundButton();
            this.tblSide = new System.Windows.Forms.TableLayoutPanel();
            this.mapCard = new STM_AnNinh.Controls.Maps.LocationMapCard();
            this.picAnhDoiTuong = new STM_AnNinh.Controls.Reports.ZoomPictureBox();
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
            this.lblTieuDe.Text = "Khuôn mặt";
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
            this.btnCopyAnh.Size = new System.Drawing.Size(112, 38);
            this.btnCopyAnh.Text = "Lưu ảnh";
            this.btnCopyAnh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCopyAnh.UseVisualStyleBackColor = false;
            this.btnCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            this.btnCopyAnh.Name = "btnCopyAnh";
            // 
            // btnCopyAnhGoc
            // 
            this.btnCopyAnhGoc.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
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
            this.btnCopyAnhGoc.Size = new System.Drawing.Size(136, 38);
            this.btnCopyAnhGoc.Text = "Lưu ảnh gốc";
            this.btnCopyAnhGoc.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCopyAnhGoc.UseVisualStyleBackColor = false;
            this.btnCopyAnhGoc.Click += new System.EventHandler(this.btnCopyAnhGoc_Click);
            this.btnCopyAnhGoc.Name = "btnCopyAnhGoc";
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
            this.panelTop.Controls.Add(this.btnCopyAnh, 2, 0);
            this.panelTop.Controls.Add(this.btnCopyAnhGoc, 3, 0);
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
            this.picMatDoiTuong0.Name = "picMatDoiTuong0";
            // 
            // lblCap_picMatDoiTuong0
            // 
            this.lblCap_picMatDoiTuong0.AutoEllipsis = true;
            this.lblCap_picMatDoiTuong0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCap_picMatDoiTuong0.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCap_picMatDoiTuong0.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblCap_picMatDoiTuong0.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblCap_picMatDoiTuong0.Text = "Ảnh phát hiện";
            this.lblCap_picMatDoiTuong0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCap_picMatDoiTuong0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCap_picMatDoiTuong0.Name = "lblCap_picMatDoiTuong0";
            // 
            // cardImages
            // 
            this.cardImages.AutoSize = true;
            this.cardImages.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cardImages.BackColor = System.Drawing.Color.White;
            this.cardImages.ColumnCount = 1;
            this.cardImages.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardImages.Controls.Add(this.picMatDoiTuong0, 0, 0);
            this.cardImages.Controls.Add(this.lblCap_picMatDoiTuong0, 0, 1);
            this.cardImages.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardImages.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cardImages.Padding = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.cardImages.RowCount = 2;
            this.cardImages.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 220F));
            this.cardImages.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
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
            // cardInfo
            // 
            this.cardInfo.AutoSize = true;
            this.cardInfo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cardInfo.BackColor = System.Drawing.Color.White;
            this.cardInfo.ColumnCount = 2;
            this.cardInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.cardInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardInfo.Controls.Add(this.lblKey_lblCamera, 0, 0);
            this.cardInfo.Controls.Add(this.lblCamera, 1, 0);
            this.cardInfo.Controls.Add(this.lblKey_lblNgayGio, 0, 1);
            this.cardInfo.Controls.Add(this.lblNgayGio, 1, 1);
            this.cardInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardInfo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cardInfo.Padding = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.cardInfo.RowCount = 2;
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.cardInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.cardInfo.Name = "cardInfo";
            this.lblTieuDe.DoubleClick += new System.EventHandler(this.lblTieuDe_DoubleClick);
            // 
            // btnDoiAnhGomNhom
            // 
            this.btnDoiAnhGomNhom.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDoiAnhGomNhom.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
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
            this.btnDoiAnhGomNhom.Size = new System.Drawing.Size(130, 38);
            this.btnDoiAnhGomNhom.Text = "Hiện ảnh gom nhóm";
            this.btnDoiAnhGomNhom.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDoiAnhGomNhom.UseVisualStyleBackColor = false;
            this.btnDoiAnhGomNhom.Click += new System.EventHandler(this.btnDoiAnhGomNhom_Click);
            this.btnDoiAnhGomNhom.Name = "btnDoiAnhGomNhom";
            // 
            // btnAdd
            // 
            this.btnAdd.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAdd.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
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
            this.btnAdd.Size = new System.Drawing.Size(130, 38);
            this.btnAdd.Text = "Thêm mới đối tượng";
            this.btnAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnAdd.Name = "btnAdd";
            // 
            // btnEdit
            // 
            this.btnEdit.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnEdit.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnEdit.BackColor = System.Drawing.Color.White;
            this.btnEdit.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnEdit.IconChar = FontAwesome.Sharp.IconChar.UserPen;
            this.btnEdit.IconColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnEdit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnEdit.IconSize = 18;
            this.btnEdit.Size = new System.Drawing.Size(130, 38);
            this.btnEdit.Text = "Thêm ảnh vào đối tượng đã có";
            this.btnEdit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Visible = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            this.btnEdit.Name = "btnEdit";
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
            this.tblSide.Controls.Add(this.btnDoiAnhGomNhom, 0, 2);
            this.tblSide.Controls.Add(this.btnAdd, 0, 3);
            this.tblSide.Controls.Add(this.btnEdit, 0, 4);
            this.tblSide.Controls.Add(this.mapCard, 0, 5);
            this.tblSide.Dock = System.Windows.Forms.DockStyle.Left;
            this.tblSide.Padding = new System.Windows.Forms.Padding(14, 14, 0, 14);
            this.tblSide.RowCount = 7;
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblSide.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSide.Size = new System.Drawing.Size(320, 664);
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
            // ThongTinKhuonMatKhac
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.panelImage);
            this.Controls.Add(this.tblSide);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 700);
            this.Name = "ThongTinKhuonMatKhac";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thông tin khuôn mặt";
            this.Load += new System.EventHandler(this.ThongTinKhuonMatKhac_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private STM_AnNinh.Controls.Common.RoundButton btnXacNhanXuLy;
        private STM_AnNinh.Controls.Common.RoundButton btnCopyAnh;
        private STM_AnNinh.Controls.Common.RoundButton btnCopyAnhGoc;
        private System.Windows.Forms.TableLayoutPanel panelTop;
        private System.Windows.Forms.PictureBox picMatDoiTuong0;
        private System.Windows.Forms.Label lblCap_picMatDoiTuong0;
        private STM_AnNinh.Controls.Common.CardTable cardImages;
        private System.Windows.Forms.Label lblKey_lblCamera;
        private System.Windows.Forms.Label lblCamera;
        private System.Windows.Forms.Label lblKey_lblNgayGio;
        private System.Windows.Forms.Label lblNgayGio;
        private STM_AnNinh.Controls.Common.CardTable cardInfo;
        private STM_AnNinh.Controls.Common.RoundButton btnDoiAnhGomNhom;
        private STM_AnNinh.Controls.Common.RoundButton btnAdd;
        private STM_AnNinh.Controls.Common.RoundButton btnEdit;
        private System.Windows.Forms.TableLayoutPanel tblSide;
        private STM_AnNinh.Controls.Maps.LocationMapCard mapCard;
        private STM_AnNinh.Controls.Reports.ZoomPictureBox picAnhDoiTuong;
        private System.Windows.Forms.Panel panelImage;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    }
}
