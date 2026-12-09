namespace STM_KhaiThac_AnNinh.Forms.Reports
{
    partial class frmBCBienSo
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.time = new STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.flowFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.label7 = new System.Windows.Forms.Label();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtBienSo = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cbxLoaiXe = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbxMauBien = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbxMauXe = new System.Windows.Forms.ComboBox();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this.label11 = new System.Windows.Forms.Label();
            this.cbxHienThi_BS = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxSapXep_BS = new System.Windows.Forms.ComboBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.btnXuatExcell = new System.Windows.Forms.Button();
            this.btnPDF = new System.Windows.Forms.Button();
            this.btnHienChonTracking = new System.Windows.Forms.Button();
            this.btnTracking = new System.Windows.Forms.Button();
            this.btnLayLaiDuLieu = new System.Windows.Forms.Button();
            this.panelHidden = new System.Windows.Forms.Panel();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.dtpTimeFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTimeTo = new System.Windows.Forms.DateTimePicker();
            this.labelFrom = new System.Windows.Forms.Label();
            this.labelTo = new System.Windows.Forms.Label();
            this.cbxTime = new System.Windows.Forms.ComboBox();
            this.cbxTinh = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.picTemp = new System.Windows.Forms.PictureBox();
            this.panelBody = new System.Windows.Forms.Panel();
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.IDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ChonColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.DateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PlateNumberColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CameraColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VehicleTypeByAIColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VehicleTypeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MauBienColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MauXeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IDEventColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BangEventColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaSoDIemGSColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MaSoHuongGSColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CamIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DauDuoiColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LogoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TocDoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PathImageBienSoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PathImagePhuongTienColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PathImageToanCanhColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PathImageToanCanhVeHinhColum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RecBienSoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RecPhuongTienColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RecGioiHan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DungDinhDangBSColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.XacNhanXoaColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LyDoBoBienSoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DoiChieuThanhCongColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IdDoiTuongColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HoTenDoiTuongColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DiaChiDoiTuongColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GhiChuDoiTuongColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CanBoLienHeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ChucVuColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DonViColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DienThoaiColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NamSinhDoiTuongColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BietDanhDoiTuongColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VuViecColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KinhDoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ViDoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IpMayColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConfidenceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConfidenceBsFormatColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConfidenceLoaiXeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConfidenceMauXeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConfidenceDauDuoiColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RecognizeTimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ReCheckAIBBColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Base64StringImgBienSoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelPreview = new System.Windows.Forms.Panel();
            this.tablePreview = new System.Windows.Forms.TableLayoutPanel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.panelViewAnh = new System.Windows.Forms.Panel();
            this.picAnh = new System.Windows.Forms.PictureBox();
            this.panelXemAnh = new System.Windows.Forms.Panel();
            this.chromiumWebBrowser1 = new CefSharp.WinForms.ChromiumWebBrowser();
            this.panelPlate = new System.Windows.Forms.Panel();
            this.picBienSo = new System.Windows.Forms.PictureBox();
            this.lblChiTietBS = new System.Windows.Forms.Label();
            this.lblNgayGio = new System.Windows.Forms.Label();
            this.lblChiTietLoaiXe = new System.Windows.Forms.Label();
            this.lblChiTietMauBien = new System.Windows.Forms.Label();
            this.lblChiTietMauXe = new System.Windows.Forms.Label();
            this.flowImageActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLui = new System.Windows.Forms.Button();
            this.btnTien = new System.Windows.Forms.Button();
            this.btnBatZoom = new System.Windows.Forms.Button();
            this.btnVideo = new System.Windows.Forms.Button();
            this.btnCopyAnh = new System.Windows.Forms.Button();
            this.btnCopyAnhGoc = new System.Windows.Forms.Button();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.pager = new STM_KhaiThac_AnNinh.Controls.Reports.ReportPager();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmiCopyAnh = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiXoaDuLieu = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiSuaBienSo = new System.Windows.Forms.ToolStripMenuItem();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.saveFileDialog2 = new System.Windows.Forms.SaveFileDialog();
            this.saveFileDialog3 = new System.Windows.Forms.SaveFileDialog();
            this.timkiemWorker = new System.ComponentModel.BackgroundWorker();
            this.panelFilter.SuspendLayout();
            this.flowFilter.SuspendLayout();
            this.flowActions.SuspendLayout();
            this.panelHidden.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelPreview.SuspendLayout();
            this.tablePreview.SuspendLayout();
            this.panelViewAnh.SuspendLayout();
            this.panelXemAnh.SuspendLayout();
            this.panelPlate.SuspendLayout();
            this.flowImageActions.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTemp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBienSo)).BeginInit();
            this.SuspendLayout();
            //
            // kiểu ô của lưới (giống các báo cáo khác)
            //
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView.ColumnHeadersDefaultCellStyle = headerStyle;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(236, 242, 250);
            this.dataGridView.AlternatingRowsDefaultCellStyle = altRowStyle;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            cellStyle.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(51, 153, 255);
            cellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridView.DefaultCellStyle = cellStyle;
            // 
            // panelFilter
            // 
            this.panelFilter.BackColor = System.Drawing.Color.White;
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 0);
            this.panelFilter.Size = new System.Drawing.Size(1280, 192);
            this.panelFilter.TabIndex = 0;
            this.panelFilter.Controls.Add(this.panelHidden);
            this.panelFilter.Controls.Add(this.textBox1);
            this.panelFilter.Controls.Add(this.flowActions);
            this.panelFilter.Controls.Add(this.flowFilter);
            this.panelFilter.Controls.Add(this.time);
            this.panelFilter.Name = "panelFilter";
            // 
            // time
            // 
            this.time.AutoSize = true;
            this.time.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.time.BackColor = System.Drawing.Color.White;
            this.time.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.time.Location = new System.Drawing.Point(16, 10);
            this.time.Size = new System.Drawing.Size(560, 90);
            this.time.TabIndex = 1;
            this.time.Name = "time";
            // 
            // textBox1
            // 
            this.textBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox1.Location = new System.Drawing.Point(330, 16);
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(930, 23);
            this.textBox1.TabStop = false;
            this.textBox1.Visible = false;
            this.textBox1.Name = "textBox1";
            // 
            // flowFilter
            // 
            this.flowFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.flowFilter.Location = new System.Drawing.Point(16, 106);
            this.flowFilter.Size = new System.Drawing.Size(1248, 32);
            this.flowFilter.TabIndex = 2;
            this.flowFilter.WrapContents = false;
            this.flowFilter.Controls.Add(this.label7);
            this.flowFilter.Controls.Add(this.cbxCamera);
            this.flowFilter.Controls.Add(this.label6);
            this.flowFilter.Controls.Add(this.txtBienSo);
            this.flowFilter.Controls.Add(this.label10);
            this.flowFilter.Controls.Add(this.cbxLoaiXe);
            this.flowFilter.Controls.Add(this.label1);
            this.flowFilter.Controls.Add(this.cbxMauBien);
            this.flowFilter.Controls.Add(this.label2);
            this.flowFilter.Controls.Add(this.cbxMauXe);
            this.flowFilter.Name = "flowFilter";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label7.Location = new System.Drawing.Point(0, 0);
            this.label7.Text = "Camera";
            this.label7.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.label7.Name = "label7";
            // 
            // cbxCamera
            // 
            this.cbxCamera.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxCamera.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.cbxCamera.Size = new System.Drawing.Size(220, 25);
            this.cbxCamera.TabIndex = 3;
            this.cbxCamera.SelectedIndexChanged += new System.EventHandler(this.cbxCamera_SelectedIndexChanged);
            this.cbxCamera.Name = "cbxCamera";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label6.Location = new System.Drawing.Point(0, 0);
            this.label6.Text = "Biển số";
            this.label6.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.label6.Name = "label6";
            // 
            // txtBienSo
            // 
            this.txtBienSo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtBienSo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBienSo.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            STM_KhaiThac_AnNinh.Controls.AppTheme.SetPlaceholder(this.txtBienSo, "VD: 29A*123");
            this.txtBienSo.AutoSize = false;
            this.txtBienSo.Size = new System.Drawing.Size(140, 25);
            this.txtBienSo.TabIndex = 4;
            this.txtBienSo.TextChanged += new System.EventHandler(this.txtBienSo_TextChanged);
            this.txtBienSo.Name = "txtBienSo";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label10.Location = new System.Drawing.Point(0, 0);
            this.label10.Text = "Loại xe";
            this.label10.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.label10.Name = "label10";
            // 
            // cbxLoaiXe
            // 
            this.cbxLoaiXe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxLoaiXe.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.cbxLoaiXe.Size = new System.Drawing.Size(120, 25);
            this.cbxLoaiXe.TabIndex = 5;
            this.cbxLoaiXe.Name = "cbxLoaiXe";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Text = "Màu biển";
            this.label1.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.label1.Name = "label1";
            // 
            // cbxMauBien
            // 
            this.cbxMauBien.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxMauBien.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.cbxMauBien.Size = new System.Drawing.Size(120, 25);
            this.cbxMauBien.TabIndex = 6;
            this.cbxMauBien.Name = "cbxMauBien";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Text = "Màu xe";
            this.label2.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.label2.Name = "label2";
            // 
            // cbxMauXe
            // 
            this.cbxMauXe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxMauXe.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.cbxMauXe.Size = new System.Drawing.Size(130, 25);
            this.cbxMauXe.TabIndex = 7;
            this.cbxMauXe.Name = "cbxMauXe";
            // 
            // flowActions
            // 
            this.flowActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.flowActions.Location = new System.Drawing.Point(16, 146);
            this.flowActions.Size = new System.Drawing.Size(1248, 36);
            this.flowActions.TabIndex = 8;
            this.flowActions.WrapContents = false;
            this.flowActions.Controls.Add(this.label11);
            this.flowActions.Controls.Add(this.cbxHienThi_BS);
            this.flowActions.Controls.Add(this.label4);
            this.flowActions.Controls.Add(this.cbxSapXep_BS);
            this.flowActions.Controls.Add(this.btnFind);
            this.flowActions.Controls.Add(this.btnXuatExcell);
            this.flowActions.Controls.Add(this.btnPDF);
            this.flowActions.Controls.Add(this.btnHienChonTracking);
            this.flowActions.Controls.Add(this.btnTracking);
            this.flowActions.Controls.Add(this.btnLayLaiDuLieu);
            this.flowActions.Name = "flowActions";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label11.Location = new System.Drawing.Point(0, 0);
            this.label11.Text = "Hiển thị";
            this.label11.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.label11.Name = "label11";
            // 
            // cbxHienThi_BS
            // 
            this.cbxHienThi_BS.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxHienThi_BS.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.cbxHienThi_BS.Size = new System.Drawing.Size(160, 25);
            this.cbxHienThi_BS.TabIndex = 9;
            this.cbxHienThi_BS.Name = "cbxHienThi_BS";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Text = "Sắp xếp";
            this.label4.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.label4.Name = "label4";
            // 
            // cbxSapXep_BS
            // 
            this.cbxSapXep_BS.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxSapXep_BS.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.cbxSapXep_BS.Size = new System.Drawing.Size(160, 25);
            this.cbxSapXep_BS.TabIndex = 10;
            this.cbxSapXep_BS.Name = "cbxSapXep_BS";
            // 
            // btnFind
            // 
            this.btnFind.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnFind.Size = new System.Drawing.Size(140, 25);
            this.btnFind.TabIndex = 11;
            this.btnFind.Text = "Tìm kiếm";
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            this.btnFind.Name = "btnFind";
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnFind.FlatAppearance.BorderSize = 0;
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.UseVisualStyleBackColor = false;
            // 
            // btnXuatExcell
            // 
            this.btnXuatExcell.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnXuatExcell.Size = new System.Drawing.Size(120, 25);
            this.btnXuatExcell.TabIndex = 12;
            this.btnXuatExcell.Text = "Xuất Excel";
            this.btnXuatExcell.Click += new System.EventHandler(this.btnXuatExcell_Click);
            this.btnXuatExcell.Name = "btnXuatExcell";
            this.btnXuatExcell.UseVisualStyleBackColor = true;
            // 
            // btnPDF
            // 
            this.btnPDF.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnPDF.Size = new System.Drawing.Size(110, 25);
            this.btnPDF.TabIndex = 13;
            this.btnPDF.Text = "Xuất PDF";
            this.btnPDF.Click += new System.EventHandler(this.btnPDF_Click);
            this.btnPDF.Name = "btnPDF";
            this.btnPDF.UseVisualStyleBackColor = true;
            // 
            // btnHienChonTracking
            // 
            this.btnHienChonTracking.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnHienChonTracking.Size = new System.Drawing.Size(136, 25);
            this.btnHienChonTracking.TabIndex = 14;
            this.btnHienChonTracking.Text = "Chọn tracking";
            this.btnHienChonTracking.Click += new System.EventHandler(this.btnHienChonTracking_Click);
            this.btnHienChonTracking.Name = "btnHienChonTracking";
            this.btnHienChonTracking.UseVisualStyleBackColor = true;
            // 
            // btnTracking
            // 
            this.btnTracking.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnTracking.Size = new System.Drawing.Size(110, 25);
            this.btnTracking.TabIndex = 15;
            this.btnTracking.Text = "Tracking";
            this.btnTracking.Click += new System.EventHandler(this.btnTracking_Click);
            this.btnTracking.Visible = false;
            this.btnTracking.Name = "btnTracking";
            this.btnTracking.UseVisualStyleBackColor = true;
            // 
            // btnLayLaiDuLieu
            // 
            this.btnLayLaiDuLieu.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnLayLaiDuLieu.Size = new System.Drawing.Size(140, 25);
            this.btnLayLaiDuLieu.TabIndex = 16;
            this.btnLayLaiDuLieu.Text = "Lấy lại dữ liệu";
            this.btnLayLaiDuLieu.Click += new System.EventHandler(this.btnLayLaiDuLieu_Click);
            this.btnLayLaiDuLieu.Visible = false;
            this.btnLayLaiDuLieu.Name = "btnLayLaiDuLieu";
            this.btnLayLaiDuLieu.UseVisualStyleBackColor = true;
            // 
            // panelHidden
            // 
            this.panelHidden.Location = new System.Drawing.Point(0, 0);
            this.panelHidden.Size = new System.Drawing.Size(10, 10);
            this.panelHidden.Visible = false;
            this.panelHidden.Controls.Add(this.dtpDateFrom);
            this.panelHidden.Controls.Add(this.dtpTimeFrom);
            this.panelHidden.Controls.Add(this.dtpDateTo);
            this.panelHidden.Controls.Add(this.dtpTimeTo);
            this.panelHidden.Controls.Add(this.labelFrom);
            this.panelHidden.Controls.Add(this.labelTo);
            this.panelHidden.Controls.Add(this.cbxTime);
            this.panelHidden.Controls.Add(this.cbxTinh);
            this.panelHidden.Controls.Add(this.label3);
            this.panelHidden.Controls.Add(this.picTemp);
            this.panelHidden.Name = "panelHidden";
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateFrom.Name = "dtpDateFrom";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateTo.Name = "dtpDateTo";
            // 
            // dtpTimeFrom
            // 
            this.dtpTimeFrom.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpTimeFrom.ShowUpDown = true;
            this.dtpTimeFrom.Value = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            this.dtpTimeFrom.Name = "dtpTimeFrom";
            // 
            // dtpTimeTo
            // 
            this.dtpTimeTo.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpTimeTo.ShowUpDown = true;
            this.dtpTimeTo.Value = new System.DateTime(2000, 1, 1, 23, 59, 59, 0);
            this.dtpTimeTo.Name = "dtpTimeTo";
            // 
            // labelFrom
            // 
            this.labelFrom.AutoSize = true;
            this.labelFrom.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.labelFrom.Location = new System.Drawing.Point(0, 0);
            this.labelFrom.Text = "Từ";
            this.labelFrom.Name = "labelFrom";
            // 
            // labelTo
            // 
            this.labelTo.AutoSize = true;
            this.labelTo.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.labelTo.Location = new System.Drawing.Point(0, 0);
            this.labelTo.Text = "đến";
            this.labelTo.Name = "labelTo";
            // 
            // cbxTime
            // 
            this.cbxTime.FormattingEnabled = true;
            this.cbxTime.Items.AddRange(new object[] {
            "Ngày",
            "Tuần",
            "Tháng",
            "Quý",
            "Năm"});
            this.cbxTime.SelectedIndexChanged += new System.EventHandler(this.cbxTime_SelectedIndexChanged);
            this.cbxTime.Name = "cbxTime";
            // 
            // cbxTinh
            // 
            this.cbxTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxTinh.FormattingEnabled = true;
            this.cbxTinh.Items.AddRange(new object[] {
            "Tất cả"});
            this.cbxTinh.Name = "cbxTinh";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Text = "Tỉnh";
            this.label3.Name = "label3";
            // 
            // picTemp
            // 
            this.picTemp.TabStop = false;
            this.picTemp.Click += new System.EventHandler(this.picBienSo_Click);
            this.picTemp.Name = "picTemp";
            // 
            // panelBody
            // 
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 192);
            this.panelBody.Padding = new System.Windows.Forms.Padding(16, 0, 16, 8);
            this.panelBody.Size = new System.Drawing.Size(1280, 484);
            this.panelBody.TabIndex = 17;
            this.panelBody.Controls.Add(this.picLoading);
            this.panelBody.Controls.Add(this.dataGridView);
            this.panelBody.Controls.Add(this.panelPreview);
            this.panelBody.Name = "panelBody";
            // 
            // picLoading
            // 
            this.picLoading.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picLoading.BackColor = System.Drawing.Color.Transparent;
            this.picLoading.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoading.Location = new System.Drawing.Point(330, 160);
            this.picLoading.Size = new System.Drawing.Size(120, 112);
            this.picLoading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLoading.TabStop = false;
            this.picLoading.Visible = false;
            this.picLoading.Name = "picLoading";
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dataGridView.ColumnHeadersHeight = 36;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IDColumn,
            this.ChonColumn,
            this.DateColumn,
            this.TimeColumn,
            this.PlateNumberColumn,
            this.CameraColumn,
            this.VehicleTypeByAIColumn,
            this.VehicleTypeColumn,
            this.MauBienColumn,
            this.MauXeColumn,
            this.IDEventColumn,
            this.BangEventColumn,
            this.MaSoDIemGSColumn,
            this.MaSoHuongGSColumn,
            this.CamIDColumn,
            this.DauDuoiColumn,
            this.LogoColumn,
            this.TocDoColumn,
            this.PathImageBienSoColumn,
            this.PathImagePhuongTienColumn,
            this.PathImageToanCanhColumn,
            this.PathImageToanCanhVeHinhColum,
            this.RecBienSoColumn,
            this.RecPhuongTienColumn,
            this.RecGioiHan,
            this.DungDinhDangBSColumn,
            this.XacNhanXoaColumn,
            this.LyDoBoBienSoColumn,
            this.DoiChieuThanhCongColumn,
            this.IdDoiTuongColumn,
            this.HoTenDoiTuongColumn,
            this.DiaChiDoiTuongColumn,
            this.GhiChuDoiTuongColumn,
            this.CanBoLienHeColumn,
            this.ChucVuColumn,
            this.DonViColumn,
            this.DienThoaiColumn,
            this.NamSinhDoiTuongColumn,
            this.BietDanhDoiTuongColumn,
            this.VuViecColumn,
            this.KinhDoColumn,
            this.ViDoColumn,
            this.IpMayColumn,
            this.ConfidenceColumn,
            this.ConfidenceBsFormatColumn,
            this.ConfidenceLoaiXeColumn,
            this.ConfidenceMauXeColumn,
            this.ConfidenceDauDuoiColumn,
            this.RecognizeTimeColumn,
            this.ReCheckAIBBColumn,
            this.Base64StringImgBienSoColumn});
            this.dataGridView.ContextMenuStrip = this.contextMenuStrip1;
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.GridColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.dataGridView.Location = new System.Drawing.Point(16, 0);
            this.dataGridView.MultiSelect = false;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.RowTemplate.Height = 32;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Size = new System.Drawing.Size(792, 476);
            this.dataGridView.TabIndex = 18;
            this.dataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellContentClick);
            this.dataGridView.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_CellMouseUp);
            this.dataGridView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
            this.dataGridView.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyUp);
            this.dataGridView.Name = "dataGridView";
            // 
            // IDColumn
            // 
            this.IDColumn.HeaderText = "Stt";
            this.IDColumn.ReadOnly = true;
            this.IDColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IDColumn.Width = 50;
            this.IDColumn.Name = "IDColumn";
            // 
            // ChonColumn
            // 
            this.ChonColumn.HeaderText = "Chọn";
            this.ChonColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ChonColumn.Visible = false;
            this.ChonColumn.Width = 45;
            this.ChonColumn.DisplayIndex = 0;
            this.ChonColumn.Name = "ChonColumn";
            // 
            // DateColumn
            // 
            this.DateColumn.HeaderText = "Ngày";
            this.DateColumn.ReadOnly = true;
            this.DateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DateColumn.Width = 85;
            this.DateColumn.Name = "DateColumn";
            // 
            // TimeColumn
            // 
            this.TimeColumn.HeaderText = "Giờ";
            this.TimeColumn.ReadOnly = true;
            this.TimeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TimeColumn.Width = 80;
            this.TimeColumn.Name = "TimeColumn";
            // 
            // PlateNumberColumn
            // 
            this.PlateNumberColumn.HeaderText = "Biển số";
            this.PlateNumberColumn.ReadOnly = true;
            this.PlateNumberColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PlateNumberColumn.Width = 115;
            this.PlateNumberColumn.Name = "PlateNumberColumn";
            // 
            // CameraColumn
            // 
            this.CameraColumn.HeaderText = "Camera";
            this.CameraColumn.ReadOnly = true;
            this.CameraColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.CameraColumn.Width = 125;
            this.CameraColumn.Name = "CameraColumn";
            // 
            // VehicleTypeByAIColumn
            // 
            this.VehicleTypeByAIColumn.HeaderText = "Loại xe (AI)";
            this.VehicleTypeByAIColumn.ReadOnly = true;
            this.VehicleTypeByAIColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.VehicleTypeByAIColumn.Width = 80;
            this.VehicleTypeByAIColumn.Name = "VehicleTypeByAIColumn";
            // 
            // VehicleTypeColumn
            // 
            this.VehicleTypeColumn.HeaderText = "Loại xe(BS)";
            this.VehicleTypeColumn.ReadOnly = true;
            this.VehicleTypeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.VehicleTypeColumn.Visible = false;
            this.VehicleTypeColumn.Width = 80;
            this.VehicleTypeColumn.Name = "VehicleTypeColumn";
            // 
            // MauBienColumn
            // 
            this.MauBienColumn.HeaderText = "Màu biển";
            this.MauBienColumn.ReadOnly = true;
            this.MauBienColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.MauBienColumn.Width = 80;
            this.MauBienColumn.Name = "MauBienColumn";
            // 
            // MauXeColumn
            // 
            this.MauXeColumn.HeaderText = "Màu xe";
            this.MauXeColumn.ReadOnly = true;
            this.MauXeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.MauXeColumn.Width = 120;
            this.MauXeColumn.Name = "MauXeColumn";
            // 
            // IDEventColumn
            // 
            this.IDEventColumn.HeaderText = "Mã sự kiện";
            this.IDEventColumn.ReadOnly = true;
            this.IDEventColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IDEventColumn.Visible = false;
            this.IDEventColumn.Width = 200;
            this.IDEventColumn.Name = "IDEventColumn";
            // 
            // BangEventColumn
            // 
            this.BangEventColumn.HeaderText = "Tên bảng";
            this.BangEventColumn.ReadOnly = true;
            this.BangEventColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.BangEventColumn.Visible = false;
            this.BangEventColumn.Width = 200;
            this.BangEventColumn.Name = "BangEventColumn";
            // 
            // MaSoDIemGSColumn
            // 
            this.MaSoDIemGSColumn.HeaderText = "Mã số điểm GS";
            this.MaSoDIemGSColumn.ReadOnly = true;
            this.MaSoDIemGSColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.MaSoDIemGSColumn.Visible = false;
            this.MaSoDIemGSColumn.Name = "MaSoDIemGSColumn";
            // 
            // MaSoHuongGSColumn
            // 
            this.MaSoHuongGSColumn.HeaderText = "Mã số hướng GS";
            this.MaSoHuongGSColumn.ReadOnly = true;
            this.MaSoHuongGSColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.MaSoHuongGSColumn.Visible = false;
            this.MaSoHuongGSColumn.Width = 80;
            this.MaSoHuongGSColumn.Name = "MaSoHuongGSColumn";
            // 
            // CamIDColumn
            // 
            this.CamIDColumn.HeaderText = "CamID";
            this.CamIDColumn.ReadOnly = true;
            this.CamIDColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.CamIDColumn.Visible = false;
            this.CamIDColumn.Width = 50;
            this.CamIDColumn.Name = "CamIDColumn";
            // 
            // DauDuoiColumn
            // 
            this.DauDuoiColumn.HeaderText = "Đầu đuôi";
            this.DauDuoiColumn.ReadOnly = true;
            this.DauDuoiColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DauDuoiColumn.Visible = false;
            this.DauDuoiColumn.Width = 80;
            this.DauDuoiColumn.Name = "DauDuoiColumn";
            // 
            // LogoColumn
            // 
            this.LogoColumn.HeaderText = "Logo";
            this.LogoColumn.ReadOnly = true;
            this.LogoColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.LogoColumn.Visible = false;
            this.LogoColumn.Width = 125;
            this.LogoColumn.Name = "LogoColumn";
            // 
            // TocDoColumn
            // 
            this.TocDoColumn.HeaderText = "Tốc độ";
            this.TocDoColumn.ReadOnly = true;
            this.TocDoColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TocDoColumn.Visible = false;
            this.TocDoColumn.Width = 125;
            this.TocDoColumn.Name = "TocDoColumn";
            // 
            // PathImageBienSoColumn
            // 
            this.PathImageBienSoColumn.HeaderText = "File ảnh biển số";
            this.PathImageBienSoColumn.Visible = false;
            this.PathImageBienSoColumn.ReadOnly = true;
            this.PathImageBienSoColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PathImageBienSoColumn.Width = 125;
            this.PathImageBienSoColumn.Name = "PathImageBienSoColumn";
            // 
            // PathImagePhuongTienColumn
            // 
            this.PathImagePhuongTienColumn.HeaderText = "PathImagePhuongTien";
            this.PathImagePhuongTienColumn.ReadOnly = true;
            this.PathImagePhuongTienColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PathImagePhuongTienColumn.Visible = false;
            this.PathImagePhuongTienColumn.Width = 125;
            this.PathImagePhuongTienColumn.Name = "PathImagePhuongTienColumn";
            // 
            // PathImageToanCanhColumn
            // 
            this.PathImageToanCanhColumn.HeaderText = "PathImageToanCanh";
            this.PathImageToanCanhColumn.ReadOnly = true;
            this.PathImageToanCanhColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PathImageToanCanhColumn.Visible = false;
            this.PathImageToanCanhColumn.Width = 125;
            this.PathImageToanCanhColumn.Name = "PathImageToanCanhColumn";
            // 
            // PathImageToanCanhVeHinhColum
            // 
            this.PathImageToanCanhVeHinhColum.HeaderText = "File ảnh toàn cảnh";
            this.PathImageToanCanhVeHinhColum.Visible = false;
            this.PathImageToanCanhVeHinhColum.ReadOnly = true;
            this.PathImageToanCanhVeHinhColum.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PathImageToanCanhVeHinhColum.Width = 125;
            this.PathImageToanCanhVeHinhColum.Name = "PathImageToanCanhVeHinhColum";
            // 
            // RecBienSoColumn
            // 
            this.RecBienSoColumn.HeaderText = "RecBienSo";
            this.RecBienSoColumn.ReadOnly = true;
            this.RecBienSoColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.RecBienSoColumn.Visible = false;
            this.RecBienSoColumn.Width = 125;
            this.RecBienSoColumn.Name = "RecBienSoColumn";
            // 
            // RecPhuongTienColumn
            // 
            this.RecPhuongTienColumn.HeaderText = "RecPhuongTien";
            this.RecPhuongTienColumn.ReadOnly = true;
            this.RecPhuongTienColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.RecPhuongTienColumn.Visible = false;
            this.RecPhuongTienColumn.Width = 125;
            this.RecPhuongTienColumn.Name = "RecPhuongTienColumn";
            // 
            // RecGioiHan
            // 
            this.RecGioiHan.HeaderText = "RecGioiHan";
            this.RecGioiHan.ReadOnly = true;
            this.RecGioiHan.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.RecGioiHan.Visible = false;
            this.RecGioiHan.Width = 125;
            this.RecGioiHan.Name = "RecGioiHan";
            // 
            // DungDinhDangBSColumn
            // 
            this.DungDinhDangBSColumn.HeaderText = "Đúng định dạng BS";
            this.DungDinhDangBSColumn.ReadOnly = true;
            this.DungDinhDangBSColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DungDinhDangBSColumn.Visible = false;
            this.DungDinhDangBSColumn.Name = "DungDinhDangBSColumn";
            // 
            // XacNhanXoaColumn
            // 
            this.XacNhanXoaColumn.HeaderText = "Xác nhận xóa";
            this.XacNhanXoaColumn.ReadOnly = true;
            this.XacNhanXoaColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.XacNhanXoaColumn.Visible = false;
            this.XacNhanXoaColumn.Name = "XacNhanXoaColumn";
            // 
            // LyDoBoBienSoColumn
            // 
            this.LyDoBoBienSoColumn.HeaderText = "Lý do bỏ biển số";
            this.LyDoBoBienSoColumn.ReadOnly = true;
            this.LyDoBoBienSoColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.LyDoBoBienSoColumn.Visible = false;
            this.LyDoBoBienSoColumn.Width = 150;
            this.LyDoBoBienSoColumn.Name = "LyDoBoBienSoColumn";
            // 
            // DoiChieuThanhCongColumn
            // 
            this.DoiChieuThanhCongColumn.HeaderText = "Đối chiếu cảnh báo";
            this.DoiChieuThanhCongColumn.ReadOnly = true;
            this.DoiChieuThanhCongColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DoiChieuThanhCongColumn.Width = 125;
            this.DoiChieuThanhCongColumn.Name = "DoiChieuThanhCongColumn";
            // 
            // IdDoiTuongColumn
            // 
            this.IdDoiTuongColumn.HeaderText = "ID đối tượng";
            this.IdDoiTuongColumn.ReadOnly = true;
            this.IdDoiTuongColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IdDoiTuongColumn.Visible = false;
            this.IdDoiTuongColumn.Width = 125;
            this.IdDoiTuongColumn.Name = "IdDoiTuongColumn";
            // 
            // HoTenDoiTuongColumn
            // 
            this.HoTenDoiTuongColumn.HeaderText = "Họ tên đối tượng";
            this.HoTenDoiTuongColumn.ReadOnly = true;
            this.HoTenDoiTuongColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.HoTenDoiTuongColumn.Width = 125;
            this.HoTenDoiTuongColumn.Name = "HoTenDoiTuongColumn";
            // 
            // DiaChiDoiTuongColumn
            // 
            this.DiaChiDoiTuongColumn.HeaderText = "Địa chỉ đối tượng";
            this.DiaChiDoiTuongColumn.ReadOnly = true;
            this.DiaChiDoiTuongColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DiaChiDoiTuongColumn.Visible = false;
            this.DiaChiDoiTuongColumn.Width = 125;
            this.DiaChiDoiTuongColumn.Name = "DiaChiDoiTuongColumn";
            // 
            // GhiChuDoiTuongColumn
            // 
            this.GhiChuDoiTuongColumn.HeaderText = "Ghi chú đối tượng";
            this.GhiChuDoiTuongColumn.ReadOnly = true;
            this.GhiChuDoiTuongColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.GhiChuDoiTuongColumn.Visible = false;
            this.GhiChuDoiTuongColumn.Width = 125;
            this.GhiChuDoiTuongColumn.Name = "GhiChuDoiTuongColumn";
            // 
            // CanBoLienHeColumn
            // 
            this.CanBoLienHeColumn.HeaderText = "Cán bộ liên hệ";
            this.CanBoLienHeColumn.ReadOnly = true;
            this.CanBoLienHeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.CanBoLienHeColumn.Visible = false;
            this.CanBoLienHeColumn.Width = 125;
            this.CanBoLienHeColumn.Name = "CanBoLienHeColumn";
            // 
            // ChucVuColumn
            // 
            this.ChucVuColumn.HeaderText = "Chức vụ";
            this.ChucVuColumn.ReadOnly = true;
            this.ChucVuColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ChucVuColumn.Visible = false;
            this.ChucVuColumn.Width = 125;
            this.ChucVuColumn.Name = "ChucVuColumn";
            // 
            // DonViColumn
            // 
            this.DonViColumn.HeaderText = "Đơn vị";
            this.DonViColumn.ReadOnly = true;
            this.DonViColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DonViColumn.Visible = false;
            this.DonViColumn.Width = 125;
            this.DonViColumn.Name = "DonViColumn";
            // 
            // DienThoaiColumn
            // 
            this.DienThoaiColumn.HeaderText = "Điện thoại";
            this.DienThoaiColumn.ReadOnly = true;
            this.DienThoaiColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DienThoaiColumn.Visible = false;
            this.DienThoaiColumn.Width = 125;
            this.DienThoaiColumn.Name = "DienThoaiColumn";
            // 
            // NamSinhDoiTuongColumn
            // 
            this.NamSinhDoiTuongColumn.HeaderText = "Năm sinh đối tượng";
            this.NamSinhDoiTuongColumn.ReadOnly = true;
            this.NamSinhDoiTuongColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.NamSinhDoiTuongColumn.Visible = false;
            this.NamSinhDoiTuongColumn.Width = 125;
            this.NamSinhDoiTuongColumn.Name = "NamSinhDoiTuongColumn";
            // 
            // BietDanhDoiTuongColumn
            // 
            this.BietDanhDoiTuongColumn.HeaderText = "Biệt danh đối tượng";
            this.BietDanhDoiTuongColumn.ReadOnly = true;
            this.BietDanhDoiTuongColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.BietDanhDoiTuongColumn.Visible = false;
            this.BietDanhDoiTuongColumn.Width = 125;
            this.BietDanhDoiTuongColumn.Name = "BietDanhDoiTuongColumn";
            // 
            // VuViecColumn
            // 
            this.VuViecColumn.HeaderText = "Vụ Việc";
            this.VuViecColumn.ReadOnly = true;
            this.VuViecColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.VuViecColumn.Visible = false;
            this.VuViecColumn.Width = 125;
            this.VuViecColumn.Name = "VuViecColumn";
            // 
            // KinhDoColumn
            // 
            this.KinhDoColumn.HeaderText = "Kinh độ";
            this.KinhDoColumn.ReadOnly = true;
            this.KinhDoColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.KinhDoColumn.Width = 125;
            this.KinhDoColumn.Name = "KinhDoColumn";
            // 
            // ViDoColumn
            // 
            this.ViDoColumn.HeaderText = "Vĩ độ";
            this.ViDoColumn.ReadOnly = true;
            this.ViDoColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ViDoColumn.Width = 125;
            this.ViDoColumn.Name = "ViDoColumn";
            // 
            // IpMayColumn
            // 
            this.IpMayColumn.HeaderText = "IP máy xử lý";
            this.IpMayColumn.ReadOnly = true;
            this.IpMayColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IpMayColumn.Width = 125;
            this.IpMayColumn.Name = "IpMayColumn";
            // 
            // ConfidenceColumn
            // 
            this.ConfidenceColumn.HeaderText = "Confidence";
            this.ConfidenceColumn.ReadOnly = true;
            this.ConfidenceColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ConfidenceColumn.Visible = false;
            this.ConfidenceColumn.Width = 125;
            this.ConfidenceColumn.Name = "ConfidenceColumn";
            // 
            // ConfidenceBsFormatColumn
            // 
            this.ConfidenceBsFormatColumn.HeaderText = "ConfidenceBsFormat";
            this.ConfidenceBsFormatColumn.ReadOnly = true;
            this.ConfidenceBsFormatColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ConfidenceBsFormatColumn.Visible = false;
            this.ConfidenceBsFormatColumn.Width = 125;
            this.ConfidenceBsFormatColumn.Name = "ConfidenceBsFormatColumn";
            // 
            // ConfidenceLoaiXeColumn
            // 
            this.ConfidenceLoaiXeColumn.HeaderText = "ConfidenceLoaiXe";
            this.ConfidenceLoaiXeColumn.ReadOnly = true;
            this.ConfidenceLoaiXeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ConfidenceLoaiXeColumn.Visible = false;
            this.ConfidenceLoaiXeColumn.Width = 125;
            this.ConfidenceLoaiXeColumn.Name = "ConfidenceLoaiXeColumn";
            // 
            // ConfidenceMauXeColumn
            // 
            this.ConfidenceMauXeColumn.HeaderText = "ConfidenceMauXe";
            this.ConfidenceMauXeColumn.ReadOnly = true;
            this.ConfidenceMauXeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ConfidenceMauXeColumn.Visible = false;
            this.ConfidenceMauXeColumn.Width = 125;
            this.ConfidenceMauXeColumn.Name = "ConfidenceMauXeColumn";
            // 
            // ConfidenceDauDuoiColumn
            // 
            this.ConfidenceDauDuoiColumn.HeaderText = "ConfidenceDauDuoi";
            this.ConfidenceDauDuoiColumn.ReadOnly = true;
            this.ConfidenceDauDuoiColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ConfidenceDauDuoiColumn.Visible = false;
            this.ConfidenceDauDuoiColumn.Width = 125;
            this.ConfidenceDauDuoiColumn.Name = "ConfidenceDauDuoiColumn";
            // 
            // RecognizeTimeColumn
            // 
            this.RecognizeTimeColumn.HeaderText = "RecognizeTime";
            this.RecognizeTimeColumn.ReadOnly = true;
            this.RecognizeTimeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.RecognizeTimeColumn.Width = 125;
            this.RecognizeTimeColumn.Name = "RecognizeTimeColumn";
            // 
            // ReCheckAIBBColumn
            // 
            this.ReCheckAIBBColumn.HeaderText = "ReCheckAIBB";
            this.ReCheckAIBBColumn.ReadOnly = true;
            this.ReCheckAIBBColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ReCheckAIBBColumn.Visible = false;
            this.ReCheckAIBBColumn.Width = 125;
            this.ReCheckAIBBColumn.Name = "ReCheckAIBBColumn";
            // 
            // Base64StringImgBienSoColumn
            // 
            this.Base64StringImgBienSoColumn.HeaderText = "Base64StringImgBienSo";
            this.Base64StringImgBienSoColumn.ReadOnly = true;
            this.Base64StringImgBienSoColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Base64StringImgBienSoColumn.Visible = false;
            this.Base64StringImgBienSoColumn.Width = 125;
            this.Base64StringImgBienSoColumn.Name = "Base64StringImgBienSoColumn";
            // 
            // panelPreview
            // 
            this.panelPreview.BackColor = System.Drawing.Color.White;
            this.panelPreview.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelPreview.Location = new System.Drawing.Point(808, 0);
            this.panelPreview.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.panelPreview.Size = new System.Drawing.Size(456, 476);
            this.panelPreview.TabIndex = 19;
            this.panelPreview.Controls.Add(this.tablePreview);
            this.panelPreview.Name = "panelPreview";
            // 
            // tablePreview
            // 
            this.tablePreview.ColumnCount = 1;
            this.tablePreview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePreview.Controls.Add(this.lblTieuDe, 0, 0);
            this.tablePreview.Controls.Add(this.panelViewAnh, 0, 1);
            this.tablePreview.Controls.Add(this.panelPlate, 0, 2);
            this.tablePreview.Controls.Add(this.flowImageActions, 0, 3);
            this.tablePreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablePreview.Location = new System.Drawing.Point(14, 0);
            this.tablePreview.RowCount = 4;
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 116F));
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tablePreview.Size = new System.Drawing.Size(442, 476);
            this.tablePreview.TabIndex = 20;
            this.tablePreview.Name = "tablePreview";
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblTieuDe.Size = new System.Drawing.Size(442, 30);
            this.lblTieuDe.Text = "Hình ảnh sự kiện";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // panelViewAnh
            // 
            this.panelViewAnh.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.panelViewAnh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelViewAnh.Location = new System.Drawing.Point(0, 30);
            this.panelViewAnh.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.panelViewAnh.Size = new System.Drawing.Size(442, 300);
            this.panelViewAnh.Controls.Add(this.panelXemAnh);
            this.panelViewAnh.Controls.Add(this.picAnh);
            this.panelViewAnh.Name = "panelViewAnh";
            // 
            // picAnh
            // 
            this.picAnh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picAnh.Location = new System.Drawing.Point(0, 0);
            this.picAnh.Size = new System.Drawing.Size(442, 300);
            this.picAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAnh.TabStop = false;
            this.picAnh.Name = "picAnh";
            // 
            // panelXemAnh
            // 
            this.panelXemAnh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelXemAnh.Location = new System.Drawing.Point(0, 0);
            this.panelXemAnh.Size = new System.Drawing.Size(442, 300);
            this.panelXemAnh.Visible = false;
            this.panelXemAnh.Controls.Add(this.chromiumWebBrowser1);
            this.panelXemAnh.Name = "panelXemAnh";
            // 
            // chromiumWebBrowser1
            // 
            this.chromiumWebBrowser1.ActivateBrowserOnCreation = false;
            this.chromiumWebBrowser1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chromiumWebBrowser1.Location = new System.Drawing.Point(0, 0);
            this.chromiumWebBrowser1.Size = new System.Drawing.Size(442, 300);
            this.chromiumWebBrowser1.Name = "chromiumWebBrowser1";
            // 
            // panelPlate
            // 
            this.panelPlate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPlate.Location = new System.Drawing.Point(0, 330);
            this.panelPlate.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.panelPlate.Size = new System.Drawing.Size(442, 116);
            this.panelPlate.Controls.Add(this.picBienSo);
            this.panelPlate.Controls.Add(this.lblChiTietBS);
            this.panelPlate.Controls.Add(this.lblNgayGio);
            this.panelPlate.Controls.Add(this.lblChiTietLoaiXe);
            this.panelPlate.Controls.Add(this.lblChiTietMauBien);
            this.panelPlate.Controls.Add(this.lblChiTietMauXe);
            this.panelPlate.Name = "panelPlate";
            // 
            // picBienSo
            // 
            this.picBienSo.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.picBienSo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picBienSo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picBienSo.Location = new System.Drawing.Point(0, 10);
            this.picBienSo.Size = new System.Drawing.Size(180, 96);
            this.picBienSo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBienSo.TabStop = false;
            this.picBienSo.Click += new System.EventHandler(this.picBienSo_Click);
            this.picBienSo.Name = "picBienSo";
            // 
            // lblChiTietBS
            // 
            this.lblChiTietBS.BackColor = System.Drawing.Color.Transparent;
            this.lblChiTietBS.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblChiTietBS.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblChiTietBS.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.lblChiTietBS.Location = new System.Drawing.Point(192, 10);
            this.lblChiTietBS.Size = new System.Drawing.Size(180, 32);
            this.lblChiTietBS.Text = "...";
            this.lblChiTietBS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblChiTietBS.Click += new System.EventHandler(this.lblChiTietBS_Click);
            this.lblChiTietBS.Name = "lblChiTietBS";
            // 
            // lblNgayGio
            // 
            this.lblNgayGio.AutoSize = true;
            this.lblNgayGio.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblNgayGio.Location = new System.Drawing.Point(192, 48);
            this.lblNgayGio.Text = "...";
            this.lblNgayGio.Name = "lblNgayGio";
            // 
            // lblChiTietLoaiXe
            // 
            this.lblChiTietLoaiXe.AutoSize = true;
            this.lblChiTietLoaiXe.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.lblChiTietLoaiXe.Location = new System.Drawing.Point(192, 70);
            this.lblChiTietLoaiXe.Text = "...";
            this.lblChiTietLoaiXe.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.lblChiTietLoaiXe.Name = "lblChiTietLoaiXe";
            // 
            // lblChiTietMauBien
            // 
            this.lblChiTietMauBien.AutoSize = true;
            this.lblChiTietMauBien.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.lblChiTietMauBien.Location = new System.Drawing.Point(300, 70);
            this.lblChiTietMauBien.Text = "...";
            this.lblChiTietMauBien.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.lblChiTietMauBien.Name = "lblChiTietMauBien";
            // 
            // lblChiTietMauXe
            // 
            this.lblChiTietMauXe.AutoSize = true;
            this.lblChiTietMauXe.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.lblChiTietMauXe.Location = new System.Drawing.Point(192, 92);
            this.lblChiTietMauXe.Text = "...";
            this.lblChiTietMauXe.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.lblChiTietMauXe.Name = "lblChiTietMauXe";
            // 
            // flowImageActions
            // 
            this.flowImageActions.AutoSize = true;
            this.flowImageActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowImageActions.Location = new System.Drawing.Point(0, 446);
            this.flowImageActions.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.flowImageActions.Size = new System.Drawing.Size(442, 30);
            this.flowImageActions.Controls.Add(this.btnLui);
            this.flowImageActions.Controls.Add(this.btnTien);
            this.flowImageActions.Controls.Add(this.btnBatZoom);
            this.flowImageActions.Controls.Add(this.btnVideo);
            this.flowImageActions.Controls.Add(this.btnCopyAnh);
            this.flowImageActions.Controls.Add(this.btnCopyAnhGoc);
            this.flowImageActions.Name = "flowImageActions";
            // 
            // btnLui
            // 
            this.btnLui.AutoSize = true;
            this.btnLui.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnLui.MinimumSize = new System.Drawing.Size(0, 28);
            this.btnLui.Size = new System.Drawing.Size(80, 28);
            this.btnLui.TabIndex = 21;
            this.btnLui.Text = "‹ Lùi";
            this.btnLui.UseVisualStyleBackColor = true;
            this.btnLui.Click += new System.EventHandler(this.btnLui_Click);
            this.btnLui.Name = "btnLui";
            // 
            // btnTien
            // 
            this.btnTien.AutoSize = true;
            this.btnTien.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnTien.MinimumSize = new System.Drawing.Size(0, 28);
            this.btnTien.Size = new System.Drawing.Size(80, 28);
            this.btnTien.TabIndex = 22;
            this.btnTien.Text = "Tiến ›";
            this.btnTien.UseVisualStyleBackColor = true;
            this.btnTien.Click += new System.EventHandler(this.btnTien_Click);
            this.btnTien.Name = "btnTien";
            // 
            // btnBatZoom
            // 
            this.btnBatZoom.AutoSize = true;
            this.btnBatZoom.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnBatZoom.MinimumSize = new System.Drawing.Size(0, 28);
            this.btnBatZoom.Size = new System.Drawing.Size(80, 28);
            this.btnBatZoom.TabIndex = 23;
            this.btnBatZoom.Text = "Phóng to";
            this.btnBatZoom.UseVisualStyleBackColor = true;
            this.btnBatZoom.Click += new System.EventHandler(this.btnBatZoom_Click);
            this.btnBatZoom.Name = "btnBatZoom";
            // 
            // btnVideo
            // 
            this.btnVideo.AutoSize = true;
            this.btnVideo.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnVideo.MinimumSize = new System.Drawing.Size(0, 28);
            this.btnVideo.Size = new System.Drawing.Size(80, 28);
            this.btnVideo.TabIndex = 24;
            this.btnVideo.Text = "Xem video";
            this.btnVideo.UseVisualStyleBackColor = true;
            this.btnVideo.Click += new System.EventHandler(this.btnVideo_Click);
            this.btnVideo.Name = "btnVideo";
            // 
            // btnCopyAnh
            // 
            this.btnCopyAnh.AutoSize = true;
            this.btnCopyAnh.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnCopyAnh.MinimumSize = new System.Drawing.Size(0, 28);
            this.btnCopyAnh.Size = new System.Drawing.Size(80, 28);
            this.btnCopyAnh.TabIndex = 25;
            this.btnCopyAnh.Text = "Lưu ảnh";
            this.btnCopyAnh.UseVisualStyleBackColor = true;
            this.btnCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            this.btnCopyAnh.Name = "btnCopyAnh";
            // 
            // btnCopyAnhGoc
            // 
            this.btnCopyAnhGoc.AutoSize = true;
            this.btnCopyAnhGoc.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnCopyAnhGoc.MinimumSize = new System.Drawing.Size(0, 28);
            this.btnCopyAnhGoc.Size = new System.Drawing.Size(80, 28);
            this.btnCopyAnhGoc.TabIndex = 26;
            this.btnCopyAnhGoc.Text = "Lưu ảnh gốc";
            this.btnCopyAnhGoc.UseVisualStyleBackColor = true;
            this.btnCopyAnhGoc.Click += new System.EventHandler(this.btnCopyAnhGoc_Click);
            this.btnCopyAnhGoc.Name = "btnCopyAnhGoc";
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.White;
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 716);
            this.panelFooter.Size = new System.Drawing.Size(1280, 44);
            this.panelFooter.TabIndex = 27;
            this.panelFooter.Controls.Add(this.pager);
            this.panelFooter.Controls.Add(this.progressBar1);
            this.panelFooter.Controls.Add(this.lblTongSo);
            this.panelFooter.Controls.Add(this.lblTotal);
            this.panelFooter.Name = "panelFooter";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblTotal.Location = new System.Drawing.Point(16, 14);
            this.lblTotal.Text = "Tổng số: 0 bản ghi";
            this.lblTotal.Name = "lblTotal";
            // 
            // lblTongSo
            // 
            this.lblTongSo.AutoSize = true;
            this.lblTongSo.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblTongSo.Location = new System.Drawing.Point(200, 14);
            this.lblTongSo.Text = "";
            this.lblTongSo.Name = "lblTongSo";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(470, 14);
            this.progressBar1.Size = new System.Drawing.Size(160, 16);
            this.progressBar1.Visible = false;
            this.progressBar1.Name = "progressBar1";
            // 
            // pager
            // 
            this.pager.BackColor = System.Drawing.Color.White;
            this.pager.Dock = System.Windows.Forms.DockStyle.Right;
            this.pager.Name = "pager";
            this.pager.Size = new System.Drawing.Size(340, 36);
            this.pager.TabIndex = 28;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmiCopyAnh,
            this.cmiXoaDuLieu,
            this.cmiSuaBienSo});
            this.contextMenuStrip1.Size = new System.Drawing.Size(160, 70);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            // 
            // cmiCopyAnh
            // 
            this.cmiCopyAnh.Text = "Lưu ảnh";
            this.cmiCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            this.cmiCopyAnh.Name = "cmiCopyAnh";
            // 
            // cmiXoaDuLieu
            // 
            this.cmiXoaDuLieu.Text = "Xóa thông tin";
            this.cmiXoaDuLieu.Click += new System.EventHandler(this.cmiXoaDuLieu_Click);
            this.cmiXoaDuLieu.Name = "cmiXoaDuLieu";
            // 
            // cmiSuaBienSo
            // 
            this.cmiSuaBienSo.Text = "Sửa biển số";
            this.cmiSuaBienSo.Click += new System.EventHandler(this.cmiSuaBienSo_Click);
            this.cmiSuaBienSo.Name = "cmiSuaBienSo";
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "JPEG files (*.jpg)|*.jpg|All files (*.*)|*.*";
            this.saveFileDialog1.Title = "Địa chỉ lưu";
            // 
            // saveFileDialog2
            // 
            this.saveFileDialog2.DefaultExt = "xlsx";
            // 
            // saveFileDialog3
            // 
            // 
            // timkiemWorker
            // 
            this.timkiemWorker.WorkerReportsProgress = true;
            this.timkiemWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.timkiemWorker_DoWork);
            this.timkiemWorker.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.timkiemWorker_ProgressChanged);
            this.timkiemWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.timkiemWorker_RunWorkerCompleted);
            //
            // frmBCBienSo
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelFilter);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmBCBienSo";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Báo cáo sự kiện biển số";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBCBienSo_FormClosing);
            this.Load += new System.EventHandler(this.frmBaoCaoBS_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picTemp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBienSo)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.contextMenuStrip1.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.flowImageActions.ResumeLayout(false);
            this.flowImageActions.PerformLayout();
            this.panelPlate.ResumeLayout(false);
            this.panelPlate.PerformLayout();
            this.panelXemAnh.ResumeLayout(false);
            this.panelXemAnh.PerformLayout();
            this.panelViewAnh.ResumeLayout(false);
            this.panelViewAnh.PerformLayout();
            this.tablePreview.ResumeLayout(false);
            this.tablePreview.PerformLayout();
            this.panelPreview.ResumeLayout(false);
            this.panelPreview.PerformLayout();
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.panelHidden.ResumeLayout(false);
            this.panelHidden.PerformLayout();
            this.flowActions.ResumeLayout(false);
            this.flowActions.PerformLayout();
            this.flowFilter.ResumeLayout(false);
            this.flowFilter.PerformLayout();
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelFilter;
        private STM_KhaiThac_AnNinh.Controls.Reports.TimeRangePicker time;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.FlowLayoutPanel flowFilter;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbxCamera;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtBienSo;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cbxLoaiXe;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxMauBien;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbxMauXe;
        private System.Windows.Forms.FlowLayoutPanel flowActions;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cbxHienThi_BS;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbxSapXep_BS;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Button btnXuatExcell;
        private System.Windows.Forms.Button btnPDF;
        private System.Windows.Forms.Button btnHienChonTracking;
        private System.Windows.Forms.Button btnTracking;
        private System.Windows.Forms.Button btnLayLaiDuLieu;
        private System.Windows.Forms.Panel panelHidden;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.DateTimePicker dtpTimeFrom;
        private System.Windows.Forms.DateTimePicker dtpTimeTo;
        private System.Windows.Forms.Label labelFrom;
        private System.Windows.Forms.Label labelTo;
        private System.Windows.Forms.ComboBox cbxTime;
        private System.Windows.Forms.ComboBox cbxTinh;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox picTemp;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.PictureBox picLoading;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ChonColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn PlateNumberColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn CameraColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VehicleTypeByAIColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VehicleTypeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn MauBienColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn MauXeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDEventColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn BangEventColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaSoDIemGSColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaSoHuongGSColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn CamIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DauDuoiColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn LogoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TocDoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn PathImageBienSoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn PathImagePhuongTienColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn PathImageToanCanhColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn PathImageToanCanhVeHinhColum;
        private System.Windows.Forms.DataGridViewTextBoxColumn RecBienSoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn RecPhuongTienColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn RecGioiHan;
        private System.Windows.Forms.DataGridViewTextBoxColumn DungDinhDangBSColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn XacNhanXoaColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn LyDoBoBienSoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DoiChieuThanhCongColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdDoiTuongColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTenDoiTuongColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DiaChiDoiTuongColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn GhiChuDoiTuongColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn CanBoLienHeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ChucVuColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DonViColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DienThoaiColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn NamSinhDoiTuongColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn BietDanhDoiTuongColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VuViecColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn KinhDoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ViDoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn IpMayColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConfidenceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConfidenceBsFormatColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConfidenceLoaiXeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConfidenceMauXeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConfidenceDauDuoiColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn RecognizeTimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReCheckAIBBColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn Base64StringImgBienSoColumn;
        private System.Windows.Forms.Panel panelPreview;
        private System.Windows.Forms.TableLayoutPanel tablePreview;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel panelViewAnh;
        private System.Windows.Forms.PictureBox picAnh;
        private System.Windows.Forms.Panel panelXemAnh;
        private CefSharp.WinForms.ChromiumWebBrowser chromiumWebBrowser1;
        private System.Windows.Forms.Panel panelPlate;
        private System.Windows.Forms.PictureBox picBienSo;
        private System.Windows.Forms.Label lblChiTietBS;
        private System.Windows.Forms.Label lblNgayGio;
        private System.Windows.Forms.Label lblChiTietLoaiXe;
        private System.Windows.Forms.Label lblChiTietMauBien;
        private System.Windows.Forms.Label lblChiTietMauXe;
        private System.Windows.Forms.FlowLayoutPanel flowImageActions;
        private System.Windows.Forms.Button btnLui;
        private System.Windows.Forms.Button btnTien;
        private System.Windows.Forms.Button btnBatZoom;
        private System.Windows.Forms.Button btnVideo;
        private System.Windows.Forms.Button btnCopyAnh;
        private System.Windows.Forms.Button btnCopyAnhGoc;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Label lblTotal;
        private STM_KhaiThac_AnNinh.Controls.Reports.ReportPager pager;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cmiCopyAnh;
        private System.Windows.Forms.ToolStripMenuItem cmiXoaDuLieu;
        private System.Windows.Forms.ToolStripMenuItem cmiSuaBienSo;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog2;
        private System.Windows.Forms.SaveFileDialog saveFileDialog3;
        private System.ComponentModel.BackgroundWorker timkiemWorker;
    }
}
