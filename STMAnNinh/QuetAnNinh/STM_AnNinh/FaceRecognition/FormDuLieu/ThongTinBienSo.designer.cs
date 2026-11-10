namespace STM_AnNinh
{
    //partial class ThongTinBienSo
    //{
    //    /// <summary>
    //    /// Required designer variable.
    //    /// </summary>
    //    private System.ComponentModel.IContainer components = null;

    //    /// <summary>
    //    /// Clean up any resources being used.
    //    /// </summary>
    //    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    //    protected override void Dispose(bool disposing)
    //    {
    //        if (disposing && (components != null))
    //        {
    //            components.Dispose();
    //        }
    //        base.Dispose(disposing);
    //    }

    //    #region Windows Form Designer generated code

    //    /// <summary>
    //    /// Required method for Designer support - do not modify
    //    /// the contents of this method with the code editor.
    //    /// </summary>
    //    private void InitializeComponent()
    //    {
    //        this.components = new System.ComponentModel.Container();
    //        this.panel1 = new System.Windows.Forms.Panel();
    //        this.lblBienSo = new System.Windows.Forms.Label();
    //        this.panelBienSoDen = new System.Windows.Forms.Panel();
    //        this.label4 = new System.Windows.Forms.Label();
    //        this.txtGhiChu = new System.Windows.Forms.TextBox();
    //        this.label3 = new System.Windows.Forms.Label();
    //        this.txtDonViTruyTim = new System.Windows.Forms.TextBox();
    //        this.label2 = new System.Windows.Forms.Label();
    //        this.txtBienSoDangKy = new System.Windows.Forms.TextBox();
    //        this.label1 = new System.Windows.Forms.Label();
    //        this.picBienSo = new System.Windows.Forms.PictureBox();
    //        this.lblTieuDe = new System.Windows.Forms.Label();
    //        this.lblThongTin = new System.Windows.Forms.Label();
    //        this.btnCopyAnh = new System.Windows.Forms.Button();
    //        this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
    //        this.picAnhToanCanh = new System.Windows.Forms.PictureBox();
    //        this.lblTime = new System.Windows.Forms.Label();
    //        this.timerAutoClose = new System.Windows.Forms.Timer(this.components);
    //        this.map = new GMap.NET.WindowsForms.GMapControl();
    //        this.txtKinhDo = new System.Windows.Forms.TextBox();
    //        this.txtViDo = new System.Windows.Forms.TextBox();
    //        this.txtTenDiemGS = new System.Windows.Forms.TextBox();
    //        this.btnBatZoom = new System.Windows.Forms.Button();
    //        this.panelXemAnh = new System.Windows.Forms.Panel();
    //        this.chromiumWebBrowser1 = new CefSharp.WinForms.ChromiumWebBrowser();
    //        this.panel1.SuspendLayout();
    //        this.panelBienSoDen.SuspendLayout();
    //        ((System.ComponentModel.ISupportInitialize)(this.picBienSo)).BeginInit();
    //        ((System.ComponentModel.ISupportInitialize)(this.picAnhToanCanh)).BeginInit();
    //        this.panelXemAnh.SuspendLayout();
    //        this.SuspendLayout();
    //        // 
    //        // panel1
    //        // 
    //        this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
    //        | System.Windows.Forms.AnchorStyles.Left)));
    //        this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
    //        this.panel1.Controls.Add(this.lblBienSo);
    //        this.panel1.Controls.Add(this.panelBienSoDen);
    //        this.panel1.Controls.Add(this.picBienSo);
    //        this.panel1.Location = new System.Drawing.Point(4, 39);
    //        this.panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
    //        this.panel1.Name = "panel1";
    //        this.panel1.Size = new System.Drawing.Size(182, 611);
    //        this.panel1.TabIndex = 109;
    //        // 
    //        // lblBienSo
    //        // 
    //        this.lblBienSo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
    //        | System.Windows.Forms.AnchorStyles.Right)));
    //        this.lblBienSo.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Bold);
    //        this.lblBienSo.ForeColor = System.Drawing.Color.Black;
    //        this.lblBienSo.Location = new System.Drawing.Point(11, 3);
    //        this.lblBienSo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
    //        this.lblBienSo.Name = "lblBienSo";
    //        this.lblBienSo.Size = new System.Drawing.Size(160, 31);
    //        this.lblBienSo.TabIndex = 254;
    //        this.lblBienSo.Text = "...";
    //        this.lblBienSo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
    //        // 
    //        // panelBienSoDen
    //        // 
    //        this.panelBienSoDen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
    //        this.panelBienSoDen.Controls.Add(this.label4);
    //        this.panelBienSoDen.Controls.Add(this.txtGhiChu);
    //        this.panelBienSoDen.Controls.Add(this.label3);
    //        this.panelBienSoDen.Controls.Add(this.txtDonViTruyTim);
    //        this.panelBienSoDen.Controls.Add(this.label2);
    //        this.panelBienSoDen.Controls.Add(this.txtBienSoDangKy);
    //        this.panelBienSoDen.Controls.Add(this.label1);
    //        this.panelBienSoDen.Location = new System.Drawing.Point(4, 164);
    //        this.panelBienSoDen.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
    //        this.panelBienSoDen.Name = "panelBienSoDen";
    //        this.panelBienSoDen.Size = new System.Drawing.Size(173, 412);
    //        this.panelBienSoDen.TabIndex = 110;
    //        this.panelBienSoDen.Visible = false;
    //        // 
    //        // label4
    //        // 
    //        this.label4.AutoSize = true;
    //        this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
    //        this.label4.Location = new System.Drawing.Point(7, 212);
    //        this.label4.Name = "label4";
    //        this.label4.Size = new System.Drawing.Size(64, 20);
    //        this.label4.TabIndex = 153;
    //        this.label4.Text = "Ghi chú";
    //        // 
    //        // txtGhiChu
    //        // 
    //        this.txtGhiChu.BackColor = System.Drawing.Color.White;
    //        this.txtGhiChu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
    //        this.txtGhiChu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
    //        this.txtGhiChu.Location = new System.Drawing.Point(-1, 236);
    //        this.txtGhiChu.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
    //        this.txtGhiChu.Multiline = true;
    //        this.txtGhiChu.Name = "txtGhiChu";
    //        this.txtGhiChu.ReadOnly = true;
    //        this.txtGhiChu.Size = new System.Drawing.Size(173, 175);
    //        this.txtGhiChu.TabIndex = 154;
    //        // 
    //        // label3
    //        // 
    //        this.label3.AutoSize = true;
    //        this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
    //        this.label3.Location = new System.Drawing.Point(7, 121);
    //        this.label3.Name = "label3";
    //        this.label3.Size = new System.Drawing.Size(108, 20);
    //        this.label3.TabIndex = 151;
    //        this.label3.Text = "Đơn vị truy tìm";
    //        // 
    //        // txtDonViTruyTim
    //        // 
    //        this.txtDonViTruyTim.BackColor = System.Drawing.Color.White;
    //        this.txtDonViTruyTim.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
    //        this.txtDonViTruyTim.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
    //        this.txtDonViTruyTim.Location = new System.Drawing.Point(-1, 145);
    //        this.txtDonViTruyTim.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
    //        this.txtDonViTruyTim.Multiline = true;
    //        this.txtDonViTruyTim.Name = "txtDonViTruyTim";
    //        this.txtDonViTruyTim.ReadOnly = true;
    //        this.txtDonViTruyTim.Size = new System.Drawing.Size(172, 52);
    //        this.txtDonViTruyTim.TabIndex = 152;
    //        // 
    //        // label2
    //        // 
    //        this.label2.AutoSize = true;
    //        this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
    //        this.label2.Location = new System.Drawing.Point(7, 54);
    //        this.label2.Name = "label2";
    //        this.label2.Size = new System.Drawing.Size(62, 20);
    //        this.label2.TabIndex = 149;
    //        this.label2.Text = "Biển số";
    //        // 
    //        // txtBienSoDangKy
    //        // 
    //        this.txtBienSoDangKy.BackColor = System.Drawing.Color.White;
    //        this.txtBienSoDangKy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
    //        this.txtBienSoDangKy.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
    //        this.txtBienSoDangKy.Location = new System.Drawing.Point(-1, 78);
    //        this.txtBienSoDangKy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
    //        this.txtBienSoDangKy.Name = "txtBienSoDangKy";
    //        this.txtBienSoDangKy.ReadOnly = true;
    //        this.txtBienSoDangKy.Size = new System.Drawing.Size(172, 26);
    //        this.txtBienSoDangKy.TabIndex = 150;
    //        // 
    //        // label1
    //        // 
    //        this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
    //        this.label1.Dock = System.Windows.Forms.DockStyle.Top;
    //        this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
    //        this.label1.ForeColor = System.Drawing.Color.White;
    //        this.label1.Location = new System.Drawing.Point(0, 0);
    //        this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
    //        this.label1.Name = "label1";
    //        this.label1.Size = new System.Drawing.Size(171, 42);
    //        this.label1.TabIndex = 108;
    //        this.label1.Text = "Thông tin biển số đăng ký";
    //        this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
    //        // 
    //        // picBienSo
    //        // 
    //        this.picBienSo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
    //        this.picBienSo.Location = new System.Drawing.Point(11, 35);
    //        this.picBienSo.Margin = new System.Windows.Forms.Padding(4);
    //        this.picBienSo.Name = "picBienSo";
    //        this.picBienSo.Size = new System.Drawing.Size(160, 121);
    //        this.picBienSo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
    //        this.picBienSo.TabIndex = 29;
    //        this.picBienSo.TabStop = false;
    //        // 
    //        // lblTieuDe
    //        // 
    //        this.lblTieuDe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
    //        | System.Windows.Forms.AnchorStyles.Right)));
    //        this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
    //        this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
    //        this.lblTieuDe.ForeColor = System.Drawing.Color.White;
    //        this.lblTieuDe.Location = new System.Drawing.Point(3, 2);
    //        this.lblTieuDe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
    //        this.lblTieuDe.Name = "lblTieuDe";
    //        this.lblTieuDe.Size = new System.Drawing.Size(1342, 31);
    //        this.lblTieuDe.TabIndex = 129;
    //        this.lblTieuDe.Text = "THÔNG TIN";
    //        this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
    //        // 
    //        // lblThongTin
    //        // 
    //        this.lblThongTin.AutoSize = true;
    //        this.lblThongTin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
    //        this.lblThongTin.Font = new System.Drawing.Font("Arial", 9F);
    //        this.lblThongTin.ForeColor = System.Drawing.Color.White;
    //        this.lblThongTin.Location = new System.Drawing.Point(13, 10);
    //        this.lblThongTin.Name = "lblThongTin";
    //        this.lblThongTin.Size = new System.Drawing.Size(16, 15);
    //        this.lblThongTin.TabIndex = 130;
    //        this.lblThongTin.Text = "...";
    //        // 
    //        // btnCopyAnh
    //        // 
    //        this.btnCopyAnh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
    //        this.btnCopyAnh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
    //        this.btnCopyAnh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
    //        this.btnCopyAnh.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
    //        this.btnCopyAnh.ForeColor = System.Drawing.Color.White;
    //        this.btnCopyAnh.Location = new System.Drawing.Point(1267, 4);
    //        this.btnCopyAnh.Name = "btnCopyAnh";
    //        this.btnCopyAnh.Size = new System.Drawing.Size(73, 26);
    //        this.btnCopyAnh.TabIndex = 131;
    //        this.btnCopyAnh.Text = "Copy ảnh";
    //        this.btnCopyAnh.UseVisualStyleBackColor = false;
    //        this.btnCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
    //        // 
    //        // saveFileDialog1
    //        // 
    //        this.saveFileDialog1.Filter = "JPEG files (*.jpg)|*.jpg|All files (*.*)|*.*";
    //        this.saveFileDialog1.Title = "Địa chỉ lưu";
    //        // 
    //        // picAnhToanCanh
    //        // 
    //        this.picAnhToanCanh.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
    //        | System.Windows.Forms.AnchorStyles.Left) 
    //        | System.Windows.Forms.AnchorStyles.Right)));
    //        this.picAnhToanCanh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
    //        this.picAnhToanCanh.Location = new System.Drawing.Point(190, 39);
    //        this.picAnhToanCanh.Margin = new System.Windows.Forms.Padding(4);
    //        this.picAnhToanCanh.Name = "picAnhToanCanh";
    //        this.picAnhToanCanh.Size = new System.Drawing.Size(761, 612);
    //        this.picAnhToanCanh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
    //        this.picAnhToanCanh.TabIndex = 23;
    //        this.picAnhToanCanh.TabStop = false;
    //        this.picAnhToanCanh.DoubleClick += new System.EventHandler(this.picAnhDoiTuong_DoubleClick);
    //        // 
    //        // lblTime
    //        // 
    //        this.lblTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
    //        this.lblTime.AutoSize = true;
    //        this.lblTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
    //        this.lblTime.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
    //        this.lblTime.ForeColor = System.Drawing.Color.White;
    //        this.lblTime.Location = new System.Drawing.Point(1228, 6);
    //        this.lblTime.Name = "lblTime";
    //        this.lblTime.Size = new System.Drawing.Size(34, 24);
    //        this.lblTime.TabIndex = 253;
    //        this.lblTime.Text = "20";
    //        this.lblTime.Visible = false;
    //        // 
    //        // timerAutoClose
    //        // 
    //        this.timerAutoClose.Interval = 1000;
    //        this.timerAutoClose.Tick += new System.EventHandler(this.timerAutoClose_Tick);
    //        // 
    //        // map
    //        // 
    //        this.map.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
    //        | System.Windows.Forms.AnchorStyles.Right)));
    //        this.map.Bearing = 0F;
    //        this.map.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
    //        this.map.CanDragMap = true;
    //        this.map.EmptyTileColor = System.Drawing.Color.Navy;
    //        this.map.GrayScaleMode = false;
    //        this.map.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
    //        this.map.LevelsKeepInMemory = 5;
    //        this.map.Location = new System.Drawing.Point(957, 92);
    //        this.map.MarkersEnabled = true;
    //        this.map.MaxZoom = 2;
    //        this.map.MinZoom = 2;
    //        this.map.MouseWheelZoomEnabled = true;
    //        this.map.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
    //        this.map.Name = "map";
    //        this.map.NegativeMode = false;
    //        this.map.PolygonsEnabled = true;
    //        this.map.RetryLoadTile = 0;
    //        this.map.RoutesEnabled = true;
    //        this.map.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
    //        this.map.SelectedAreaFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(225)))));
    //        this.map.ShowTileGridLines = false;
    //        this.map.Size = new System.Drawing.Size(390, 559);
    //        this.map.TabIndex = 256;
    //        this.map.Zoom = 0D;
    //        // 
    //        // txtKinhDo
    //        // 
    //        this.txtKinhDo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
    //        this.txtKinhDo.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
    //        this.txtKinhDo.Location = new System.Drawing.Point(956, 66);
    //        this.txtKinhDo.Name = "txtKinhDo";
    //        this.txtKinhDo.ReadOnly = true;
    //        this.txtKinhDo.Size = new System.Drawing.Size(200, 21);
    //        this.txtKinhDo.TabIndex = 257;
    //        this.txtKinhDo.Text = "Kinh độ : ";
    //        // 
    //        // txtViDo
    //        // 
    //        this.txtViDo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
    //        this.txtViDo.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
    //        this.txtViDo.Location = new System.Drawing.Point(1162, 66);
    //        this.txtViDo.Name = "txtViDo";
    //        this.txtViDo.ReadOnly = true;
    //        this.txtViDo.Size = new System.Drawing.Size(184, 21);
    //        this.txtViDo.TabIndex = 258;
    //        this.txtViDo.Text = "Vĩ độ :";
    //        // 
    //        // txtTenDiemGS
    //        // 
    //        this.txtTenDiemGS.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
    //        this.txtTenDiemGS.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
    //        this.txtTenDiemGS.Location = new System.Drawing.Point(956, 39);
    //        this.txtTenDiemGS.Name = "txtTenDiemGS";
    //        this.txtTenDiemGS.ReadOnly = true;
    //        this.txtTenDiemGS.Size = new System.Drawing.Size(391, 21);
    //        this.txtTenDiemGS.TabIndex = 259;
    //        this.txtTenDiemGS.Text = "Tên điểm giám : ";
    //        // 
    //        // btnBatZoom
    //        // 
    //        this.btnBatZoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
    //        this.btnBatZoom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
    //        this.btnBatZoom.Location = new System.Drawing.Point(190, 39);
    //        this.btnBatZoom.Name = "btnBatZoom";
    //        this.btnBatZoom.Size = new System.Drawing.Size(75, 31);
    //        this.btnBatZoom.TabIndex = 260;
    //        this.btnBatZoom.Text = "Bật Zoom";
    //        this.btnBatZoom.UseVisualStyleBackColor = true;
    //        this.btnBatZoom.Visible = false;
    //        this.btnBatZoom.Click += new System.EventHandler(this.btnBatZoom_Click);
    //        // 
    //        // panelXemAnh
    //        // 
    //        this.panelXemAnh.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
    //        | System.Windows.Forms.AnchorStyles.Left) 
    //        | System.Windows.Forms.AnchorStyles.Right)));
    //        this.panelXemAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
    //        this.panelXemAnh.Controls.Add(this.chromiumWebBrowser1);
    //        this.panelXemAnh.Location = new System.Drawing.Point(190, 39);
    //        this.panelXemAnh.Name = "panelXemAnh";
    //        this.panelXemAnh.Size = new System.Drawing.Size(761, 612);
    //        this.panelXemAnh.TabIndex = 261;
    //        this.panelXemAnh.Visible = false;
    //        // 
    //        // chromiumWebBrowser1
    //        // 
    //        this.chromiumWebBrowser1.ActivateBrowserOnCreation = false;
    //        this.chromiumWebBrowser1.Dock = System.Windows.Forms.DockStyle.Fill;
    //        this.chromiumWebBrowser1.Location = new System.Drawing.Point(0, 0);
    //        this.chromiumWebBrowser1.Name = "chromiumWebBrowser1";
    //        this.chromiumWebBrowser1.Size = new System.Drawing.Size(759, 610);
    //        this.chromiumWebBrowser1.TabIndex = 0;
    //        // 
    //        // ThongTinBienSo
    //        // 
    //        this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
    //        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
    //        this.ClientSize = new System.Drawing.Size(1351, 656);
    //        this.Controls.Add(this.btnBatZoom);
    //        this.Controls.Add(this.panelXemAnh);
    //        this.Controls.Add(this.txtTenDiemGS);
    //        this.Controls.Add(this.txtViDo);
    //        this.Controls.Add(this.txtKinhDo);
    //        this.Controls.Add(this.map);
    //        this.Controls.Add(this.picAnhToanCanh);
    //        this.Controls.Add(this.lblTime);
    //        this.Controls.Add(this.btnCopyAnh);
    //        this.Controls.Add(this.lblThongTin);
    //        this.Controls.Add(this.lblTieuDe);
    //        this.Controls.Add(this.panel1);
    //        this.Font = new System.Drawing.Font("Arial", 12F);
    //        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
    //        this.Margin = new System.Windows.Forms.Padding(4);
    //        this.MinimizeBox = false;
    //        this.Name = "ThongTinBienSo";
    //        this.ShowIcon = false;
    //        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
    //        this.Text = "Thông tin sự kiện biển số";
    //        this.Load += new System.EventHandler(this.ThongTinBienSo_Load);
    //        this.panel1.ResumeLayout(false);
    //        this.panelBienSoDen.ResumeLayout(false);
    //        this.panelBienSoDen.PerformLayout();
    //        ((System.ComponentModel.ISupportInitialize)(this.picBienSo)).EndInit();
    //        ((System.ComponentModel.ISupportInitialize)(this.picAnhToanCanh)).EndInit();
    //        this.panelXemAnh.ResumeLayout(false);
    //        this.ResumeLayout(false);
    //        this.PerformLayout();

    //    }

    //    #endregion
    //    private System.Windows.Forms.PictureBox picAnhToanCanh;
    //    private System.Windows.Forms.PictureBox picBienSo;
    //    private System.Windows.Forms.Panel panel1;
    //    private System.Windows.Forms.Label lblTieuDe;
    //    private System.Windows.Forms.Label lblThongTin;
    //    private System.Windows.Forms.Button btnCopyAnh;
    //    private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    //    private System.Windows.Forms.Label lblTime;
    //    private System.Windows.Forms.Timer timerAutoClose;
    //    private System.Windows.Forms.Panel panelBienSoDen;
    //    private System.Windows.Forms.Label label4;
    //    private System.Windows.Forms.TextBox txtGhiChu;
    //    private System.Windows.Forms.Label label3;
    //    private System.Windows.Forms.TextBox txtDonViTruyTim;
    //    private System.Windows.Forms.Label label2;
    //    private System.Windows.Forms.TextBox txtBienSoDangKy;
    //    private System.Windows.Forms.Label label1;
    //    private System.Windows.Forms.Label lblBienSo;
    //    private GMap.NET.WindowsForms.GMapControl map;
    //    private System.Windows.Forms.TextBox txtKinhDo;
    //    private System.Windows.Forms.TextBox txtViDo;
    //    private System.Windows.Forms.TextBox txtTenDiemGS;
    //    private System.Windows.Forms.Button btnBatZoom;
    //    private System.Windows.Forms.Panel panelXemAnh;
    //    private CefSharp.WinForms.ChromiumWebBrowser chromiumWebBrowser1;
    //}

    partial class ThongTinBienSo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ThongTinBienSo));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnBatZoom = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panelDacTinh = new System.Windows.Forms.Panel();
            this.lblMauXe = new System.Windows.Forms.Label();
            this.lblMauBien = new System.Windows.Forms.Label();
            this.lblLoaiXe = new System.Windows.Forms.Label();
            this.btnDacTinh = new System.Windows.Forms.Button();
            this.lblBienSo = new System.Windows.Forms.Label();
            this.panelBienSoDen = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDonViTruyTim = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtBienSoDangKy = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.picBienSo = new System.Windows.Forms.PictureBox();
            this.panelXemAnh = new System.Windows.Forms.Panel();
            this.chromiumWebBrowser1 = new CefSharp.WinForms.ChromiumWebBrowser();
            this.picAnhToanCanh = new System.Windows.Forms.PictureBox();
            this.btnXacNhanXuLy = new System.Windows.Forms.Button();
            this.btnCopyAnh = new System.Windows.Forms.Button();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.map = new GMap.NET.WindowsForms.GMapControl();
            this.txtTenDiemGS = new System.Windows.Forms.Label();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.timerAutoClose = new System.Windows.Forms.Timer(this.components);
            this.btnDangKyXe = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panelDacTinh.SuspendLayout();
            this.panelBienSoDen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBienSo)).BeginInit();
            this.panelXemAnh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhToanCanh)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            resources.ApplyResources(this.splitContainer1, "splitContainer1");
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.lblThongTin);
            this.splitContainer1.Panel1.Controls.Add(this.lblTime);
            this.splitContainer1.Panel1.Controls.Add(this.panel2);
            this.splitContainer1.Panel1.Controls.Add(this.btnXacNhanXuLy);
            this.splitContainer1.Panel1.Controls.Add(this.btnCopyAnh);
            this.splitContainer1.Panel1.Controls.Add(this.lblTieuDe);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.map);
            this.splitContainer1.Panel2.Controls.Add(this.txtTenDiemGS);
            // 
            // lblThongTin
            // 
            resources.ApplyResources(this.lblThongTin, "lblThongTin");
            this.lblThongTin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblThongTin.ForeColor = System.Drawing.Color.White;
            this.lblThongTin.Name = "lblThongTin";
            // 
            // lblTime
            // 
            resources.ApplyResources(this.lblTime, "lblTime");
            this.lblTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblTime.ForeColor = System.Drawing.Color.White;
            this.lblTime.Name = "lblTime";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.btnBatZoom);
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Controls.Add(this.panelXemAnh);
            this.panel2.Controls.Add(this.picAnhToanCanh);
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Name = "panel2";
            // 
            // btnBatZoom
            // 
            resources.ApplyResources(this.btnBatZoom, "btnBatZoom");
            this.btnBatZoom.Name = "btnBatZoom";
            this.btnBatZoom.UseVisualStyleBackColor = true;
            this.btnBatZoom.Click += new System.EventHandler(this.btnBatZoom_Click);
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnDangKyXe);
            this.panel1.Controls.Add(this.panelDacTinh);
            this.panel1.Controls.Add(this.btnDacTinh);
            this.panel1.Controls.Add(this.lblBienSo);
            this.panel1.Controls.Add(this.panelBienSoDen);
            this.panel1.Controls.Add(this.picBienSo);
            this.panel1.Name = "panel1";
            // 
            // panelDacTinh
            // 
            this.panelDacTinh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDacTinh.Controls.Add(this.lblMauXe);
            this.panelDacTinh.Controls.Add(this.lblMauBien);
            this.panelDacTinh.Controls.Add(this.lblLoaiXe);
            resources.ApplyResources(this.panelDacTinh, "panelDacTinh");
            this.panelDacTinh.Name = "panelDacTinh";
            // 
            // lblMauXe
            // 
            resources.ApplyResources(this.lblMauXe, "lblMauXe");
            this.lblMauXe.Name = "lblMauXe";
            // 
            // lblMauBien
            // 
            resources.ApplyResources(this.lblMauBien, "lblMauBien");
            this.lblMauBien.Name = "lblMauBien";
            // 
            // lblLoaiXe
            // 
            resources.ApplyResources(this.lblLoaiXe, "lblLoaiXe");
            this.lblLoaiXe.Name = "lblLoaiXe";
            // 
            // btnDacTinh
            // 
            resources.ApplyResources(this.btnDacTinh, "btnDacTinh");
            this.btnDacTinh.Name = "btnDacTinh";
            this.btnDacTinh.UseVisualStyleBackColor = true;
            this.btnDacTinh.Click += new System.EventHandler(this.btnDacTinh_Click);
            // 
            // lblBienSo
            // 
            resources.ApplyResources(this.lblBienSo, "lblBienSo");
            this.lblBienSo.ForeColor = System.Drawing.Color.Black;
            this.lblBienSo.Name = "lblBienSo";
            // 
            // panelBienSoDen
            // 
            this.panelBienSoDen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBienSoDen.Controls.Add(this.label4);
            this.panelBienSoDen.Controls.Add(this.txtGhiChu);
            this.panelBienSoDen.Controls.Add(this.label3);
            this.panelBienSoDen.Controls.Add(this.txtDonViTruyTim);
            this.panelBienSoDen.Controls.Add(this.label2);
            this.panelBienSoDen.Controls.Add(this.txtBienSoDangKy);
            this.panelBienSoDen.Controls.Add(this.label1);
            resources.ApplyResources(this.panelBienSoDen, "panelBienSoDen");
            this.panelBienSoDen.Name = "panelBienSoDen";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.BackColor = System.Drawing.Color.White;
            this.txtGhiChu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.txtGhiChu, "txtGhiChu");
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.ReadOnly = true;
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // txtDonViTruyTim
            // 
            this.txtDonViTruyTim.BackColor = System.Drawing.Color.White;
            this.txtDonViTruyTim.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.txtDonViTruyTim, "txtDonViTruyTim");
            this.txtDonViTruyTim.Name = "txtDonViTruyTim";
            this.txtDonViTruyTim.ReadOnly = true;
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // txtBienSoDangKy
            // 
            this.txtBienSoDangKy.BackColor = System.Drawing.Color.White;
            this.txtBienSoDangKy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.txtBienSoDangKy, "txtBienSoDangKy");
            this.txtBienSoDangKy.Name = "txtBienSoDangKy";
            this.txtBienSoDangKy.ReadOnly = true;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Name = "label1";
            // 
            // picBienSo
            // 
            this.picBienSo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.picBienSo, "picBienSo");
            this.picBienSo.Name = "picBienSo";
            this.picBienSo.TabStop = false;
            this.picBienSo.Click += new System.EventHandler(this.picBienSo_Click);
            // 
            // panelXemAnh
            // 
            resources.ApplyResources(this.panelXemAnh, "panelXemAnh");
            this.panelXemAnh.BackColor = System.Drawing.SystemColors.Control;
            this.panelXemAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelXemAnh.Controls.Add(this.chromiumWebBrowser1);
            this.panelXemAnh.Name = "panelXemAnh";
            // 
            // chromiumWebBrowser1
            // 
            this.chromiumWebBrowser1.ActivateBrowserOnCreation = false;
            resources.ApplyResources(this.chromiumWebBrowser1, "chromiumWebBrowser1");
            this.chromiumWebBrowser1.Name = "chromiumWebBrowser1";
            // 
            // picAnhToanCanh
            // 
            resources.ApplyResources(this.picAnhToanCanh, "picAnhToanCanh");
            this.picAnhToanCanh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnhToanCanh.Name = "picAnhToanCanh";
            this.picAnhToanCanh.TabStop = false;
            // 
            // btnXacNhanXuLy
            // 
            resources.ApplyResources(this.btnXacNhanXuLy, "btnXacNhanXuLy");
            this.btnXacNhanXuLy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnXacNhanXuLy.ForeColor = System.Drawing.Color.White;
            this.btnXacNhanXuLy.Name = "btnXacNhanXuLy";
            this.btnXacNhanXuLy.UseVisualStyleBackColor = false;
            this.btnXacNhanXuLy.Click += new System.EventHandler(this.btnXacNhanXuLy_Click);
            // 
            // btnCopyAnh
            // 
            resources.ApplyResources(this.btnCopyAnh, "btnCopyAnh");
            this.btnCopyAnh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnCopyAnh.ForeColor = System.Drawing.Color.White;
            this.btnCopyAnh.Name = "btnCopyAnh";
            this.btnCopyAnh.UseVisualStyleBackColor = false;
            this.btnCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // map
            // 
            this.map.Bearing = 0F;
            this.map.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.map.CanDragMap = true;
            resources.ApplyResources(this.map, "map");
            this.map.EmptyTileColor = System.Drawing.Color.Navy;
            this.map.GrayScaleMode = false;
            this.map.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            this.map.LevelsKeepInMemory = 5;
            this.map.MarkersEnabled = true;
            this.map.MaxZoom = 2;
            this.map.MinZoom = 2;
            this.map.MouseWheelZoomEnabled = true;
            this.map.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            this.map.Name = "map";
            this.map.NegativeMode = false;
            this.map.PolygonsEnabled = true;
            this.map.RetryLoadTile = 0;
            this.map.RoutesEnabled = true;
            this.map.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            this.map.SelectedAreaFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(225)))));
            this.map.ShowTileGridLines = false;
            this.map.Zoom = 0D;
            // 
            // txtTenDiemGS
            // 
            this.txtTenDiemGS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            resources.ApplyResources(this.txtTenDiemGS, "txtTenDiemGS");
            this.txtTenDiemGS.ForeColor = System.Drawing.Color.White;
            this.txtTenDiemGS.Name = "txtTenDiemGS";
            // 
            // saveFileDialog1
            // 
            resources.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
            // 
            // timerAutoClose
            // 
            this.timerAutoClose.Interval = 1000;
            this.timerAutoClose.Tick += new System.EventHandler(this.timerAutoClose_Tick);
            // 
            // btnDangKyXe
            // 
            resources.ApplyResources(this.btnDangKyXe, "btnDangKyXe");
            this.btnDangKyXe.Name = "btnDangKyXe";
            this.btnDangKyXe.UseVisualStyleBackColor = true;
            this.btnDangKyXe.Click += new System.EventHandler(this.btnDangKyXe_Click);
            // 
            // ThongTinBienSo
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MinimizeBox = false;
            this.Name = "ThongTinBienSo";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.ThongTinBienSo_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panelDacTinh.ResumeLayout(false);
            this.panelDacTinh.PerformLayout();
            this.panelBienSoDen.ResumeLayout(false);
            this.panelBienSoDen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBienSo)).EndInit();
            this.panelXemAnh.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picAnhToanCanh)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox picAnhToanCanh;
        private System.Windows.Forms.PictureBox picBienSo;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Button btnCopyAnh;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Timer timerAutoClose;
        private System.Windows.Forms.Panel panelBienSoDen;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtDonViTruyTim;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtBienSoDangKy;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblBienSo;
        private GMap.NET.WindowsForms.GMapControl map;
        private System.Windows.Forms.Button btnBatZoom;
        private CefSharp.WinForms.ChromiumWebBrowser chromiumWebBrowser1;
        private System.Windows.Forms.Panel panelXemAnh;
        private System.Windows.Forms.Button btnXacNhanXuLy;
        private System.Windows.Forms.Panel panelDacTinh;
        private System.Windows.Forms.Label lblMauXe;
        private System.Windows.Forms.Label lblMauBien;
        private System.Windows.Forms.Label lblLoaiXe;
        private System.Windows.Forms.Button btnDacTinh;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label txtTenDiemGS;
        private System.Windows.Forms.Button btnDangKyXe;
    }

}