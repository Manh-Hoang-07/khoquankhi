namespace STM_KhaiThac_AnNinh.Forms.Reports.Plate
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
            this.label11 = new System.Windows.Forms.Label();
            this.cbxHienThi_BS = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxSapXep_BS = new System.Windows.Forms.ComboBox();
            this.btnFind = new FontAwesome.Sharp.IconButton();
            this.btnXuatExcell = new System.Windows.Forms.ToolStripMenuItem();
            this.btnPDF = new System.Windows.Forms.ToolStripMenuItem();
            this.btnHienChonTracking = new System.Windows.Forms.Button();
            this.btnTracking = new System.Windows.Forms.Button();
            this.btnLayLaiDuLieu = new System.Windows.Forms.Button();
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
            this.picAnh = new STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox();
            this.panelXemAnh = new System.Windows.Forms.Panel();
            this.tblHeader = new System.Windows.Forms.TableLayoutPanel();
            this.flowTitle = new System.Windows.Forms.FlowLayoutPanel();
            this.panelPlate = new System.Windows.Forms.TableLayoutPanel();
            this.panelPlateTop = new System.Windows.Forms.Panel();
            this.picBienSo = new System.Windows.Forms.PictureBox();
            this.lblChiTietBS = new System.Windows.Forms.Label();
            this.lblNgayGio = new System.Windows.Forms.Label();
            this.lblChiTietLoaiXe = new System.Windows.Forms.Label();
            this.lblChiTietMauBien = new System.Windows.Forms.Label();
            this.lblChiTietMauXe = new System.Windows.Forms.Label();
            this.btnBatZoom = new FontAwesome.Sharp.IconButton();
            this.btnVmsVideo = new FontAwesome.Sharp.IconButton();
            this.btnCopyAnh = new System.Windows.Forms.ToolStripMenuItem();
            this.btnCopyAnhGoc = new System.Windows.Forms.ToolStripMenuItem();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.pager = new STM_KhaiThac_AnNinh.Controls.Reports.ReportPager();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmiCopyAnh = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiXoaDuLieu = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiKhoiPhuc = new System.Windows.Forms.ToolStripMenuItem();
            this.chkXoaTam = new System.Windows.Forms.CheckBox();
            this.cmiSuaBienSo = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiXacNhanXuLy = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiGhiChu = new System.Windows.Forms.ToolStripMenuItem();
            this.TrangThaiColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GhiChuXuLyColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NguoiXuLyColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.saveFileDialog2 = new System.Windows.Forms.SaveFileDialog();
            this.saveFileDialog3 = new System.Windows.Forms.SaveFileDialog();
            this.timkiemWorker = new System.ComponentModel.BackgroundWorker();
            this.cellCamera = new System.Windows.Forms.TableLayoutPanel();
            this.cellBienSo = new System.Windows.Forms.TableLayoutPanel();
            this.cellLoaiXe = new System.Windows.Forms.TableLayoutPanel();
            this.cellMauBien = new System.Windows.Forms.TableLayoutPanel();
            this.cellMauXe = new System.Windows.Forms.TableLayoutPanel();
            this.cellHienThi_BS = new System.Windows.Forms.TableLayoutPanel();
            this.cellPlateFormat = new System.Windows.Forms.TableLayoutPanel();
            this.lblPlateFormat = new System.Windows.Forms.Label();
            this.cbxPlateFormat = new System.Windows.Forms.ComboBox();
            this.cellSapXep_BS = new System.Windows.Forms.TableLayoutPanel();
            this.miExportCsv = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExport = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnExport = new FontAwesome.Sharp.IconButton();
            this.lblCameraBS = new System.Windows.Forms.Label();
            this.lblDoiTuongBS = new System.Windows.Forms.Label();
            this.lblCameraKey = new System.Windows.Forms.Label();
            this.lblLoaiXeKey = new System.Windows.Forms.Label();
            this.lblMauXeKey = new System.Windows.Forms.Label();
            this.lblMauBienKey = new System.Windows.Forms.Label();
            this.lblDoiTuongKey = new System.Windows.Forms.Label();
            this.lblGpsKey = new System.Windows.Forms.Label();
            this.lblGpsBS = new System.Windows.Forms.Label();
            this.lblNoteKey = new System.Windows.Forms.Label();
            this.lblNoteBS = new System.Windows.Forms.Label();
            this.tblInfo = new System.Windows.Forms.TableLayoutPanel();
            this.tblActions = new System.Windows.Forms.TableLayoutPanel();
            this.btnDetail = new FontAwesome.Sharp.IconButton();
            this.btnRegPlate = new FontAwesome.Sharp.IconButton();
            this.btnSaveImage = new FontAwesome.Sharp.IconButton();
            this.menuSaveImage = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnSort = new FontAwesome.Sharp.IconButton();
            this.menuSort = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.panelFilter.SuspendLayout();
            this.flowFilter.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelPreview.SuspendLayout();
            this.tablePreview.SuspendLayout();
            this.panelViewAnh.SuspendLayout();
            this.panelXemAnh.SuspendLayout();
            this.tblHeader.SuspendLayout();
            this.flowTitle.SuspendLayout();
            this.panelPlate.SuspendLayout();
            this.panelPlateTop.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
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
            this.panelFilter.TabIndex = 0;
            this.panelFilter.Controls.Add(this.textBox1);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Padding = new System.Windows.Forms.Padding(16, 10, 8, 4);
            this.panelFilter.Size = new System.Drawing.Size(1280, 180);
            this.panelFilter.Controls.Add(this.flowFilter);
            this.panelFilter.Controls.Add(this.time);
            // 
            // time
            // 
            this.time.AutoSize = true;
            this.time.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.time.BackColor = System.Drawing.Color.White;
            this.time.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.time.Size = new System.Drawing.Size(560, 90);
            this.time.TabIndex = 1;
            this.time.Name = "time";
            this.time.Dock = System.Windows.Forms.DockStyle.Top;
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
            this.flowFilter.TabIndex = 2;
            this.flowFilter.WrapContents = true;
            this.flowFilter.Name = "flowFilter";
            this.flowFilter.Controls.Add(this.cellCamera);
            this.flowFilter.Controls.Add(this.cellBienSo);
            this.flowFilter.Controls.Add(this.cellLoaiXe);
            this.flowFilter.Controls.Add(this.cellMauBien);
            this.flowFilter.Controls.Add(this.cellMauXe);
            this.flowFilter.Controls.Add(this.cellHienThi_BS);
            this.flowFilter.Controls.Add(this.cellPlateFormat);
            this.flowFilter.Controls.Add(this.chkXoaTam);
            this.flowFilter.Controls.Add(this.btnFind);
            this.flowFilter.Controls.Add(this.btnSort);
            this.flowFilter.Controls.Add(this.cellSapXep_BS);
            this.flowFilter.Controls.Add(this.btnExport);
            this.flowFilter.Controls.Add(this.btnHienChonTracking);
            this.flowFilter.Controls.Add(this.btnTracking);
            this.flowFilter.Controls.Add(this.btnLayLaiDuLieu);
            this.flowFilter.AutoSize = true;
            this.flowFilter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowFilter.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.flowFilter.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label7.Text = "Camera";
            this.label7.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label7.Name = "label7";
            // 
            // cbxCamera
            // 
            this.cbxCamera.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxCamera.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxCamera.Size = new System.Drawing.Size(200, 25);
            this.cbxCamera.TabIndex = 3;
            this.cbxCamera.SelectedIndexChanged += new System.EventHandler(this.cbxCamera_SelectedIndexChanged);
            this.cbxCamera.Name = "cbxCamera";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label6.Text = "Biển số";
            this.label6.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label6.Name = "label6";
            // 
            // txtBienSo
            // 
            this.txtBienSo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtBienSo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBienSo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            STM_KhaiThac_AnNinh.Controls.Common.AppTheme.SetPlaceholder(this.txtBienSo, "VD: 29A*123");
            this.txtBienSo.AutoSize = false;
            this.txtBienSo.Size = new System.Drawing.Size(120, 25);
            this.txtBienSo.TabIndex = 4;
            this.txtBienSo.TextChanged += new System.EventHandler(this.txtBienSo_TextChanged);
            this.txtBienSo.Name = "txtBienSo";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label10.Text = "Loại xe";
            this.label10.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label10.Name = "label10";
            // 
            // cbxLoaiXe
            // 
            this.cbxLoaiXe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxLoaiXe.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxLoaiXe.Size = new System.Drawing.Size(130, 25);
            this.cbxLoaiXe.TabIndex = 5;
            this.cbxLoaiXe.Name = "cbxLoaiXe";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label1.Text = "Màu biển";
            this.label1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label1.Name = "label1";
            // 
            // cbxMauBien
            // 
            this.cbxMauBien.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxMauBien.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxMauBien.Size = new System.Drawing.Size(100, 25);
            this.cbxMauBien.TabIndex = 6;
            this.cbxMauBien.Name = "cbxMauBien";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label2.Text = "Màu xe";
            this.label2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label2.Name = "label2";
            // 
            // cbxMauXe
            // 
            this.cbxMauXe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxMauXe.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxMauXe.Size = new System.Drawing.Size(130, 25);
            this.cbxMauXe.TabIndex = 7;
            this.cbxMauXe.Name = "cbxMauXe";
            // 
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label11.Text = "Hiển thị";
            this.label11.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label11.Name = "label11";
            // 
            // cbxHienThi_BS
            // 
            this.cbxHienThi_BS.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxHienThi_BS.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxHienThi_BS.Size = new System.Drawing.Size(160, 25);
            this.cbxHienThi_BS.TabIndex = 9;
            this.cbxHienThi_BS.Name = "cbxHienThi_BS";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.label4.Text = "Sắp xếp";
            this.label4.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.label4.Name = "label4";
            // 
            // cbxSapXep_BS
            // 
            this.cbxSapXep_BS.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxSapXep_BS.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxSapXep_BS.Size = new System.Drawing.Size(160, 25);
            this.cbxSapXep_BS.TabIndex = 10;
            this.cbxSapXep_BS.Name = "cbxSapXep_BS";
            // 
            // btnFind
            // 
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnFind.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFind.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnFind.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 98, 196);
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnFind.IconColor = System.Drawing.Color.White;
            this.btnFind.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnFind.IconSize = 15;
            this.btnFind.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFind.Margin = new System.Windows.Forms.Padding(0, 20, 8, 4);
            this.btnFind.Name = "btnFind";
            this.btnFind.Padding = new System.Windows.Forms.Padding(6, 0, 4, 0);
            this.btnFind.Size = new System.Drawing.Size(112, 27);
            this.btnFind.TabIndex = 20;
            this.btnFind.Text = "Tìm kiếm";
            this.btnFind.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnFind.UseVisualStyleBackColor = false;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // btnXuatExcell
            // 
            this.btnXuatExcell.Name = "btnXuatExcell";
            this.btnXuatExcell.Size = new System.Drawing.Size(150, 24);
            this.btnXuatExcell.Text = "Excel (.xlsx)";
            this.btnXuatExcell.Click += new System.EventHandler(this.btnXuatExcell_Click);
            // 
            // btnPDF
            // 
            this.btnPDF.Name = "btnPDF";
            this.btnPDF.Size = new System.Drawing.Size(150, 24);
            this.btnPDF.Text = "PDF (.pdf)";
            this.btnPDF.Click += new System.EventHandler(this.btnPDF_Click);
            // 
            // btnHienChonTracking
            // 
            this.btnHienChonTracking.Margin = new System.Windows.Forms.Padding(0, 20, 8, 6);
            this.btnHienChonTracking.Size = new System.Drawing.Size(136, 25);
            this.btnHienChonTracking.TabIndex = 14;
            this.btnHienChonTracking.Text = "Chọn tracking";
            this.btnHienChonTracking.Click += new System.EventHandler(this.btnHienChonTracking_Click);
            this.btnHienChonTracking.Name = "btnHienChonTracking";
            this.btnHienChonTracking.UseVisualStyleBackColor = true;
            // 
            // btnTracking
            // 
            this.btnTracking.Margin = new System.Windows.Forms.Padding(0, 20, 8, 6);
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
            this.btnLayLaiDuLieu.Margin = new System.Windows.Forms.Padding(0, 20, 8, 6);
            this.btnLayLaiDuLieu.Size = new System.Drawing.Size(140, 25);
            this.btnLayLaiDuLieu.TabIndex = 16;
            this.btnLayLaiDuLieu.Text = "Khôi phục";
            this.btnLayLaiDuLieu.Click += new System.EventHandler(this.btnLayLaiDuLieu_Click);
            this.btnLayLaiDuLieu.Visible = false;
            this.btnLayLaiDuLieu.Name = "btnLayLaiDuLieu";
            this.btnLayLaiDuLieu.UseVisualStyleBackColor = true;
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
            this.Base64StringImgBienSoColumn,
            this.TrangThaiColumn,
            this.GhiChuXuLyColumn,
            this.NguoiXuLyColumn});
            this.dataGridView.ContextMenuStrip = this.contextMenuStrip1;
            this.dataGridView.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_CellMouseDown);
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.GridColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.dataGridView.Location = new System.Drawing.Point(16, 0);
            this.dataGridView.MultiSelect = false;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.RowTemplate.Height = 32;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView.Size = new System.Drawing.Size(792, 476);
            this.dataGridView.TabIndex = 18;
            this.dataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellDoubleClick);
            this.dataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellContentClick);
            this.dataGridView.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_CellMouseUp);
            this.dataGridView.SelectionChanged += new System.EventHandler(this.dataGridView_SelectionChanged);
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
            this.panelPreview.Size = new System.Drawing.Size(456, 476);
            this.panelPreview.TabIndex = 19;
            this.panelPreview.Controls.Add(this.tablePreview);
            this.panelPreview.Name = "panelPreview";
            // 
            // tablePreview
            // 
            this.tablePreview.ColumnCount = 1;
            this.tablePreview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePreview.BackColor = System.Drawing.Color.White;
            this.tablePreview.Controls.Add(this.picAnh, 0, 0);
            this.tablePreview.Controls.Add(this.tblHeader, 0, 1);
            this.tablePreview.Controls.Add(this.tblInfo, 0, 2);
            this.tablePreview.Controls.Add(this.tblActions, 0, 3);
            this.tablePreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablePreview.Location = new System.Drawing.Point(14, 0);
            this.tablePreview.Padding = new System.Windows.Forms.Padding(10, 8, 10, 10);
            this.tablePreview.RowCount = 4;
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tablePreview.RowStyles.Add(new System.Windows.Forms.RowStyle());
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
            this.panelViewAnh.Name = "panelViewAnh";
            // 
            // picAnh
            // 
            this.picAnh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picAnh.Location = new System.Drawing.Point(0, 0);
            this.picAnh.Size = new System.Drawing.Size(442, 300);
            this.picAnh.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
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
            this.panelXemAnh.Name = "panelXemAnh";
            // 
            // panelPlate
            // 
            this.panelPlate.AutoSize = true;
            this.panelPlate.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelPlate.ColumnCount = 1;
            this.panelPlate.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelPlate.Controls.Add(this.panelPlateTop, 0, 0);
            this.panelPlate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPlate.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.panelPlate.RowCount = 2;
            this.panelPlate.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 116F));
            this.panelPlate.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.panelPlate.Size = new System.Drawing.Size(442, 306);
            //
            // panelPlateTop
            //
            this.panelPlateTop.Controls.Add(this.picBienSo);
            this.panelPlateTop.Controls.Add(this.lblChiTietBS);
            this.panelPlateTop.Controls.Add(this.lblNgayGio);
            this.panelPlateTop.Location = new System.Drawing.Point(0, 0);
            this.panelPlateTop.Margin = new System.Windows.Forms.Padding(0);
            this.panelPlateTop.Name = "panelPlateTop";
            this.panelPlateTop.Size = new System.Drawing.Size(442, 116);
            this.panelPlate.Name = "panelPlate";
            // 
            // picBienSo
            // 
            this.picBienSo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.picBienSo.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.picBienSo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picBienSo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picBienSo.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.picBienSo.Size = new System.Drawing.Size(120, 48);
            this.picBienSo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBienSo.TabStop = false;
            this.picBienSo.Click += new System.EventHandler(this.picBienSo_Click);
            this.picBienSo.Name = "picBienSo";
            // 
            // tblHeader
            // 
            this.tblHeader.AutoSize = true;
            this.tblHeader.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tblHeader.ColumnCount = 2;
            this.tblHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tblHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblHeader.Controls.Add(this.picBienSo, 0, 0);
            this.tblHeader.Controls.Add(this.flowTitle, 1, 0);
            this.tblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.tblHeader.Name = "tblHeader";
            this.tblHeader.RowCount = 1;
            this.tblHeader.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblHeader.TabIndex = 1;
            // 
            // flowTitle
            // 
            this.flowTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.flowTitle.AutoSize = true;
            this.flowTitle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowTitle.Controls.Add(this.lblChiTietBS);
            this.flowTitle.Controls.Add(this.lblNgayGio);
            this.flowTitle.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.flowTitle.Name = "flowTitle";
            this.flowTitle.TabIndex = 1;
            this.flowTitle.WrapContents = false;
            // 
            // lblChiTietBS
            // 
            this.lblChiTietBS.AutoSize = true;
            this.lblChiTietBS.BackColor = System.Drawing.Color.Transparent;
            this.lblChiTietBS.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblChiTietBS.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblChiTietBS.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblChiTietBS.Name = "lblChiTietBS";
            this.lblChiTietBS.Text = "—";
            this.lblChiTietBS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblChiTietBS.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblChiTietBS.Click += new System.EventHandler(this.lblChiTietBS_Click);
            // 
            // lblNgayGio
            // 
            this.lblNgayGio.AutoSize = true;
            this.lblNgayGio.BackColor = System.Drawing.Color.Transparent;
            this.lblNgayGio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNgayGio.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblNgayGio.Margin = new System.Windows.Forms.Padding(1, 1, 0, 0);
            this.lblNgayGio.Name = "lblNgayGio";
            this.lblNgayGio.Text = "—";
            this.lblNgayGio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblChiTietLoaiXe
            // 
            this.lblChiTietLoaiXe.AutoEllipsis = true;
            this.lblChiTietLoaiXe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblChiTietLoaiXe.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblChiTietLoaiXe.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblChiTietLoaiXe.Name = "lblChiTietLoaiXe";
            this.lblChiTietLoaiXe.Text = "—";
            this.lblChiTietLoaiXe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblChiTietMauBien
            // 
            this.lblChiTietMauBien.AutoEllipsis = true;
            this.lblChiTietLoaiXe.AutoSize = true;
            this.lblChiTietLoaiXe.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblChiTietMauBien.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblChiTietMauBien.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblChiTietMauBien.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblChiTietMauBien.Name = "lblChiTietMauBien";
            this.lblChiTietMauBien.Text = "—";
            this.lblChiTietMauBien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblChiTietMauXe
            // 
            this.lblChiTietMauXe.AutoEllipsis = true;
            this.lblChiTietMauBien.AutoSize = true;
            this.lblChiTietMauBien.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblChiTietMauXe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblChiTietMauXe.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblChiTietMauXe.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblChiTietMauXe.Name = "lblChiTietMauXe";
            this.lblChiTietMauXe.Text = "—";
            this.lblChiTietMauXe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tblActions
            // 
            this.tblActions.AutoSize = true;
            this.tblActions.ColumnCount = 2;
            this.tblActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblActions.Controls.Add(this.btnVmsVideo, 0, 0);
            this.tblActions.SetColumnSpan(this.btnVmsVideo, 2);
            this.tblActions.Controls.Add(this.btnSaveImage, 0, 1);
            this.tblActions.Controls.Add(this.btnBatZoom, 1, 1);
            this.tblActions.Controls.Add(this.btnDetail, 0, 2);
            this.tblActions.SetColumnSpan(this.btnDetail, 2);
            this.tblActions.Controls.Add(this.btnRegPlate, 0, 3);
            this.tblActions.SetColumnSpan(this.btnRegPlate, 2);
            this.tblActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblActions.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.tblActions.Name = "tblActions";
            this.tblActions.RowCount = 4;
            this.tblActions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblActions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblActions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblActions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblActions.Size = new System.Drawing.Size(442, 140);
            // 
            // btnSaveImage
            // 
            this.btnSaveImage.BackColor = System.Drawing.Color.White;
            this.btnSaveImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSaveImage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnSaveImage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnSaveImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveImage.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSaveImage.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.btnSaveImage.IconChar = FontAwesome.Sharp.IconChar.Download;
            this.btnSaveImage.IconColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.btnSaveImage.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSaveImage.IconSize = 16;
            this.btnSaveImage.Margin = new System.Windows.Forms.Padding(0, 0, 4, 6);
            this.btnSaveImage.Name = "btnSaveImage";
            this.btnSaveImage.Size = new System.Drawing.Size(200, 32);
            this.btnSaveImage.TabIndex = 25;
            this.btnSaveImage.Text = "Lưu ảnh";
            this.btnSaveImage.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSaveImage.UseVisualStyleBackColor = false;
            this.btnSaveImage.Padding = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.btnSaveImage.Click += new System.EventHandler(this.btnSaveImage_Click);
            this.btnSaveImage.Paint += new System.Windows.Forms.PaintEventHandler(this.DropDownButton_Paint);
            // 
            // btnDetail
            // 
            this.btnDetail.BackColor = System.Drawing.Color.White;
            this.btnDetail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDetail.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnDetail.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDetail.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.btnDetail.IconChar = FontAwesome.Sharp.IconChar.CircleInfo;
            this.btnDetail.IconColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.btnDetail.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnDetail.IconSize = 16;
            this.btnDetail.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnDetail.Name = "btnDetail";
            this.btnDetail.Size = new System.Drawing.Size(200, 32);
            this.btnDetail.TabIndex = 27;
            this.btnDetail.Text = "Xem chi tiết";
            this.btnDetail.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDetail.UseVisualStyleBackColor = false;
            this.btnDetail.Click += new System.EventHandler(this.btnDetail_Click);
            // 
            // btnRegPlate
            // 
            this.btnRegPlate.BackColor = System.Drawing.Color.White;
            this.btnRegPlate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegPlate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRegPlate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnRegPlate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnRegPlate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegPlate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRegPlate.ForeColor = System.Drawing.Color.FromArgb(180, 35, 24);
            this.btnRegPlate.IconChar = FontAwesome.Sharp.IconChar.TriangleExclamation;
            this.btnRegPlate.IconColor = System.Drawing.Color.FromArgb(180, 35, 24);
            this.btnRegPlate.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnRegPlate.IconSize = 16;
            this.btnRegPlate.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnRegPlate.Name = "btnRegPlate";
            this.btnRegPlate.Size = new System.Drawing.Size(200, 32);
            this.btnRegPlate.TabIndex = 28;
            this.btnRegPlate.Text = "Đăng ký biển số cảnh báo";
            this.btnRegPlate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRegPlate.UseVisualStyleBackColor = false;
            this.btnRegPlate.Click += new System.EventHandler(this.btnRegPlate_Click);
            // 
            // menuSaveImage
            // 
            this.menuSaveImage.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.btnCopyAnh, this.btnCopyAnhGoc });
            this.menuSaveImage.Name = "menuSaveImage";
            // 
            // btnBatZoom
            // 
            this.btnBatZoom.BackColor = System.Drawing.Color.White;
            this.btnBatZoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBatZoom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBatZoom.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnBatZoom.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnBatZoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBatZoom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBatZoom.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.btnBatZoom.IconChar = FontAwesome.Sharp.IconChar.Expand;
            this.btnBatZoom.IconColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.btnBatZoom.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnBatZoom.IconSize = 16;
            this.btnBatZoom.Margin = new System.Windows.Forms.Padding(4, 0, 0, 6);
            this.btnBatZoom.Name = "btnBatZoom";
            this.btnBatZoom.Size = new System.Drawing.Size(200, 32);
            this.btnBatZoom.TabIndex = 26;
            this.btnBatZoom.Text = "Xem ảnh lớn";
            this.btnBatZoom.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBatZoom.UseVisualStyleBackColor = false;
            this.btnBatZoom.Click += new System.EventHandler(this.btnBatZoom_Click);
            // 
            // btnVmsVideo
            // 
            this.btnVmsVideo.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnVmsVideo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVmsVideo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnVmsVideo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnVmsVideo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 98, 196);
            this.btnVmsVideo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVmsVideo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnVmsVideo.ForeColor = System.Drawing.Color.White;
            this.btnVmsVideo.IconChar = FontAwesome.Sharp.IconChar.Play;
            this.btnVmsVideo.IconColor = System.Drawing.Color.White;
            this.btnVmsVideo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnVmsVideo.IconSize = 16;
            this.btnVmsVideo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnVmsVideo.Name = "btnVmsVideo";
            this.btnVmsVideo.Size = new System.Drawing.Size(200, 32);
            this.btnVmsVideo.TabIndex = 24;
            this.btnVmsVideo.Text = "Video VMS";
            this.btnVmsVideo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnVmsVideo.UseVisualStyleBackColor = false;
            this.btnVmsVideo.Click += new System.EventHandler(this.btnVmsVideo_Click);
            // 
            // btnCopyAnh
            // 
            this.btnCopyAnh.Name = "btnCopyAnh";
            this.btnCopyAnh.Size = new System.Drawing.Size(170, 24);
            this.btnCopyAnh.Text = "Lưu ảnh";
            this.btnCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            // 
            // btnCopyAnhGoc
            // 
            this.btnCopyAnhGoc.Name = "btnCopyAnhGoc";
            this.btnCopyAnhGoc.Size = new System.Drawing.Size(170, 24);
            this.btnCopyAnhGoc.Text = "Lưu ảnh gốc";
            this.btnCopyAnhGoc.Click += new System.EventHandler(this.btnCopyAnhGoc_Click);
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
            this.cmiKhoiPhuc,
            this.cmiSuaBienSo,
            this.cmiXacNhanXuLy,
            this.cmiGhiChu});
            this.contextMenuStrip1.Size = new System.Drawing.Size(160, 70);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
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
            // cmiKhoiPhuc
            // 
            this.cmiKhoiPhuc.Size = new System.Drawing.Size(159, 22);
            this.cmiKhoiPhuc.Text = "Khôi phục";
            this.cmiKhoiPhuc.Click += new System.EventHandler(this.btnLayLaiDuLieu_Click);
            this.cmiKhoiPhuc.Name = "cmiKhoiPhuc";
            // 
            // chkXoaTam
            // 
            this.chkXoaTam.AutoSize = true;
            this.chkXoaTam.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkXoaTam.Margin = new System.Windows.Forms.Padding(0, 22, 14, 6);
            this.chkXoaTam.Name = "chkXoaTam";
            this.chkXoaTam.Text = "Xóa tạm";
            this.chkXoaTam.UseVisualStyleBackColor = true;
            this.chkXoaTam.CheckedChanged += new System.EventHandler(this.chkXoaTam_CheckedChanged);
            // 
            // cmiSuaBienSo
            // 
            this.cmiSuaBienSo.Text = "Sửa biển số";
            this.cmiSuaBienSo.Click += new System.EventHandler(this.cmiSuaBienSo_Click);
            // 
            // cmiXacNhanXuLy
            // 
            this.cmiXacNhanXuLy.Name = "cmiXacNhanXuLy";
            this.cmiXacNhanXuLy.Text = "Xác nhận xử lý";
            this.cmiXacNhanXuLy.Click += new System.EventHandler(this.cmiXacNhanXuLy_Click);
            // 
            // cmiGhiChu
            // 
            this.cmiGhiChu.Name = "cmiGhiChu";
            this.cmiGhiChu.Text = "Ghi chú...";
            this.cmiGhiChu.Click += new System.EventHandler(this.cmiGhiChu_Click);
            // 
            // TrangThaiColumn
            // 
            this.TrangThaiColumn.HeaderText = "Trạng thái xử lý";
            this.TrangThaiColumn.ReadOnly = true;
            this.TrangThaiColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TrangThaiColumn.Width = 120;
            this.TrangThaiColumn.Name = "TrangThaiColumn";
            // 
            // GhiChuXuLyColumn
            // 
            this.GhiChuXuLyColumn.HeaderText = "Ghi chú";
            this.GhiChuXuLyColumn.ReadOnly = true;
            this.GhiChuXuLyColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.GhiChuXuLyColumn.Width = 200;
            this.GhiChuXuLyColumn.Name = "GhiChuXuLyColumn";
            // 
            // NguoiXuLyColumn
            // 
            this.NguoiXuLyColumn.HeaderText = "Người xử lý";
            this.NguoiXuLyColumn.ReadOnly = true;
            this.NguoiXuLyColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.NguoiXuLyColumn.Width = 120;
            this.NguoiXuLyColumn.Name = "NguoiXuLyColumn";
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
            // cellCamera
            // 
            this.cellCamera.AutoSize = true;
            this.cellCamera.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellCamera.ColumnCount = 1;
            this.cellCamera.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellCamera.Controls.Add(this.label7, 0, 0);
            this.cellCamera.Controls.Add(this.cbxCamera, 0, 1);
            this.cellCamera.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellCamera.Name = "cellCamera";
            this.cellCamera.RowCount = 2;
            this.cellCamera.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellCamera.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellBienSo
            // 
            this.cellBienSo.AutoSize = true;
            this.cellBienSo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellBienSo.ColumnCount = 1;
            this.cellBienSo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellBienSo.Controls.Add(this.label6, 0, 0);
            this.cellBienSo.Controls.Add(this.txtBienSo, 0, 1);
            this.cellBienSo.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellBienSo.Name = "cellBienSo";
            this.cellBienSo.RowCount = 2;
            this.cellBienSo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellBienSo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellLoaiXe
            // 
            this.cellLoaiXe.AutoSize = true;
            this.cellLoaiXe.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellLoaiXe.ColumnCount = 1;
            this.cellLoaiXe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellLoaiXe.Controls.Add(this.label10, 0, 0);
            this.cellLoaiXe.Controls.Add(this.cbxLoaiXe, 0, 1);
            this.cellLoaiXe.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellLoaiXe.Name = "cellLoaiXe";
            this.cellLoaiXe.RowCount = 2;
            this.cellLoaiXe.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellLoaiXe.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellMauBien
            // 
            this.cellMauBien.AutoSize = true;
            this.cellMauBien.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellMauBien.ColumnCount = 1;
            this.cellMauBien.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellMauBien.Controls.Add(this.label1, 0, 0);
            this.cellMauBien.Controls.Add(this.cbxMauBien, 0, 1);
            this.cellMauBien.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellMauBien.Name = "cellMauBien";
            this.cellMauBien.RowCount = 2;
            this.cellMauBien.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellMauBien.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellMauXe
            // 
            this.cellMauXe.AutoSize = true;
            this.cellMauXe.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellMauXe.ColumnCount = 1;
            this.cellMauXe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellMauXe.Controls.Add(this.label2, 0, 0);
            this.cellMauXe.Controls.Add(this.cbxMauXe, 0, 1);
            this.cellMauXe.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellMauXe.Name = "cellMauXe";
            this.cellMauXe.RowCount = 2;
            this.cellMauXe.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellMauXe.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // cellHienThi_BS
            // 
            this.cellHienThi_BS.AutoSize = true;
            this.cellHienThi_BS.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellHienThi_BS.ColumnCount = 1;
            this.cellHienThi_BS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellHienThi_BS.Controls.Add(this.label11, 0, 0);
            this.cellHienThi_BS.Controls.Add(this.cbxHienThi_BS, 0, 1);
            this.cellHienThi_BS.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellHienThi_BS.Name = "cellHienThi_BS";
            this.cellHienThi_BS.RowCount = 2;
            this.cellHienThi_BS.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellHienThi_BS.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // lblPlateFormat
            // 
            this.lblPlateFormat.AutoSize = true;
            this.lblPlateFormat.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblPlateFormat.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblPlateFormat.Name = "lblPlateFormat";
            this.lblPlateFormat.Text = "Định dạng biển";
            // 
            // cbxPlateFormat
            // 
            this.cbxPlateFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxPlateFormat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxPlateFormat.FormattingEnabled = true;
            this.cbxPlateFormat.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cbxPlateFormat.Name = "cbxPlateFormat";
            this.cbxPlateFormat.Size = new System.Drawing.Size(140, 25);
            // 
            // cellPlateFormat
            // 
            this.cellPlateFormat.AutoSize = true;
            this.cellPlateFormat.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellPlateFormat.ColumnCount = 1;
            this.cellPlateFormat.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellPlateFormat.Controls.Add(this.lblPlateFormat, 0, 0);
            this.cellPlateFormat.Controls.Add(this.cbxPlateFormat, 0, 1);
            this.cellPlateFormat.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellPlateFormat.Name = "cellPlateFormat";
            this.cellPlateFormat.RowCount = 2;
            this.cellPlateFormat.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellPlateFormat.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // btnSort
            // 
            this.btnSort.BackColor = System.Drawing.Color.White;
            this.btnSort.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSort.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnSort.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnSort.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSort.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSort.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.btnSort.IconChar = FontAwesome.Sharp.IconChar.ArrowDownWideShort;
            this.btnSort.IconColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.btnSort.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSort.IconSize = 15;
            this.btnSort.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSort.Margin = new System.Windows.Forms.Padding(0, 20, 0, 4);
            this.btnSort.Name = "btnSort";
            this.btnSort.Padding = new System.Windows.Forms.Padding(8, 0, 22, 0);
            this.btnSort.Size = new System.Drawing.Size(124, 27);
            this.btnSort.TabIndex = 21;
            this.btnSort.Text = "Mới nhất";
            this.btnSort.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSort.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSort.UseVisualStyleBackColor = false;
            // 
            // menuSort
            // 
            this.menuSort.Name = "menuSort";
            // 
            // cellSapXep_BS
            // 
            this.cellSapXep_BS.AutoSize = true;
            this.cellSapXep_BS.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cellSapXep_BS.ColumnCount = 1;
            this.cellSapXep_BS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.cellSapXep_BS.Controls.Add(this.label4, 0, 0);
            this.cellSapXep_BS.Controls.Add(this.cbxSapXep_BS, 0, 1);
            this.cellSapXep_BS.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            this.cellSapXep_BS.Name = "cellSapXep_BS";
            this.cellSapXep_BS.Visible = false;
            this.cellSapXep_BS.RowCount = 2;
            this.cellSapXep_BS.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.cellSapXep_BS.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // miExportCsv
            // 
            this.miExportCsv.Name = "miExportCsv";
            this.miExportCsv.Size = new System.Drawing.Size(150, 24);
            this.miExportCsv.Text = "CSV (.csv)";
            this.miExportCsv.Click += new System.EventHandler(this.miExportCsv_Click);
            // 
            // menuExport
            // 
            this.menuExport.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.btnXuatExcell, this.btnPDF, this.miExportCsv });
            this.menuExport.Name = "menuExport";
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.White;
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnExport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExport.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.btnExport.IconChar = FontAwesome.Sharp.IconChar.FileArrowDown;
            this.btnExport.IconColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.btnExport.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnExport.IconSize = 15;
            this.btnExport.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExport.Margin = new System.Windows.Forms.Padding(6, 20, 8, 4);
            this.btnExport.Name = "btnExport";
            this.btnExport.Padding = new System.Windows.Forms.Padding(8, 0, 22, 0);
            this.btnExport.Size = new System.Drawing.Size(124, 27);
            this.btnExport.TabIndex = 22;
            this.btnExport.Text = "Xuất file";
            this.btnExport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnExport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            this.btnExport.Paint += new System.Windows.Forms.PaintEventHandler(this.DropDownButton_Paint);
            // 
            // lblCameraBS
            // 
            this.lblCameraBS.AutoEllipsis = true;
            this.lblChiTietMauXe.AutoSize = true;
            this.lblChiTietMauXe.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblCameraBS.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCameraBS.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblCameraBS.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblCameraBS.Name = "lblCameraBS";
            this.lblCameraBS.Text = "—";
            this.lblCameraBS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDoiTuongBS
            // 
            this.lblDoiTuongBS.AutoSize = true;
            this.lblDoiTuongBS.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblCameraBS.AutoSize = true;
            this.lblCameraBS.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblDoiTuongBS.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDoiTuongBS.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblDoiTuongBS.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblDoiTuongBS.Name = "lblDoiTuongBS";
            this.lblDoiTuongBS.Text = "—";
            this.lblDoiTuongBS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCameraKey
            // 
            this.lblCameraKey.AutoEllipsis = true;
            this.lblCameraKey.AutoSize = true;
            this.lblCameraKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCameraKey.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblCameraKey.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblCameraKey.Name = "lblCameraKey";
            this.lblCameraKey.Text = "Camera";
            this.lblCameraKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLoaiXeKey
            // 
            this.lblLoaiXeKey.AutoEllipsis = true;
            this.lblLoaiXeKey.AutoSize = true;
            this.lblLoaiXeKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLoaiXeKey.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblLoaiXeKey.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblLoaiXeKey.Name = "lblLoaiXeKey";
            this.lblLoaiXeKey.Text = "Loại xe";
            this.lblLoaiXeKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMauXeKey
            // 
            this.lblMauXeKey.AutoEllipsis = true;
            this.lblMauXeKey.AutoSize = true;
            this.lblMauXeKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMauXeKey.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblMauXeKey.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblMauXeKey.Name = "lblMauXeKey";
            this.lblMauXeKey.Text = "Màu xe";
            this.lblMauXeKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMauBienKey
            // 
            this.lblMauBienKey.AutoEllipsis = true;
            this.lblMauBienKey.AutoSize = true;
            this.lblMauBienKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMauBienKey.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblMauBienKey.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblMauBienKey.Name = "lblMauBienKey";
            this.lblMauBienKey.Text = "Màu biển";
            this.lblMauBienKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDoiTuongKey
            // 
            this.lblDoiTuongKey.AutoEllipsis = true;
            this.lblDoiTuongKey.AutoSize = true;
            this.lblDoiTuongKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDoiTuongKey.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblDoiTuongKey.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblDoiTuongKey.Name = "lblDoiTuongKey";
            this.lblDoiTuongKey.Text = "Đối tượng";
            this.lblDoiTuongKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGpsKey
            // 
            this.lblGpsKey.AutoEllipsis = true;
            this.lblGpsKey.AutoSize = true;
            this.lblGpsKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGpsKey.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblGpsKey.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblGpsKey.Name = "lblGpsKey";
            this.lblGpsKey.Text = "Tọa độ GPS";
            this.lblGpsKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGpsBS
            // 
            this.lblGpsBS.AutoSize = true;
            this.lblGpsBS.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblGpsBS.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGpsBS.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblGpsBS.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblGpsBS.Name = "lblGpsBS";
            this.lblGpsBS.Text = "—";
            this.lblGpsBS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNoteKey
            // 
            this.lblNoteKey.AutoEllipsis = true;
            this.lblNoteKey.AutoSize = true;
            this.lblNoteKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNoteKey.ForeColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.lblNoteKey.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblNoteKey.Name = "lblNoteKey";
            this.lblNoteKey.Text = "Ghi chú";
            this.lblNoteKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNoteBS
            // 
            this.lblNoteBS.AutoSize = true;
            this.lblNoteBS.MaximumSize = new System.Drawing.Size(290, 0);
            this.lblNoteBS.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNoteBS.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblNoteBS.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.lblNoteBS.Name = "lblNoteBS";
            this.lblNoteBS.Text = "—";
            this.lblNoteBS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tblInfo
            // 
            this.tblInfo.AutoSize = true;
            this.tblInfo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tblInfo.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
            this.tblInfo.ColumnCount = 2;
            this.tblInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tblInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblInfo.Controls.Add(this.lblCameraKey, 0, 0);
            this.tblInfo.Controls.Add(this.lblCameraBS, 1, 0);
            this.tblInfo.Controls.Add(this.lblLoaiXeKey, 0, 1);
            this.tblInfo.Controls.Add(this.lblChiTietLoaiXe, 1, 1);
            this.tblInfo.Controls.Add(this.lblMauXeKey, 0, 2);
            this.tblInfo.Controls.Add(this.lblChiTietMauXe, 1, 2);
            this.tblInfo.Controls.Add(this.lblMauBienKey, 0, 3);
            this.tblInfo.Controls.Add(this.lblChiTietMauBien, 1, 3);
            this.tblInfo.Controls.Add(this.lblDoiTuongKey, 0, 4);
            this.tblInfo.Controls.Add(this.lblDoiTuongBS, 1, 4);
            this.tblInfo.Controls.Add(this.lblGpsKey, 0, 5);
            this.tblInfo.Controls.Add(this.lblGpsBS, 1, 5);
            this.tblInfo.Controls.Add(this.lblNoteKey, 0, 6);
            this.tblInfo.Controls.Add(this.lblNoteBS, 1, 6);
            this.tblInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblInfo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.tblInfo.Name = "tblInfo";
            this.tblInfo.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.tblInfo.RowCount = 7;
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblInfo.Size = new System.Drawing.Size(442, 180);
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
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBienSo)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.contextMenuStrip1.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.panelPlate.ResumeLayout(false);
            this.panelPlate.PerformLayout();
            this.panelPlateTop.ResumeLayout(false);
            this.panelPlateTop.PerformLayout();
            this.flowTitle.ResumeLayout(false);
            this.flowTitle.PerformLayout();
            this.tblHeader.ResumeLayout(false);
            this.tblHeader.PerformLayout();
            this.tblInfo.ResumeLayout(false);
            this.tblInfo.PerformLayout();
            this.tblActions.ResumeLayout(false);
            this.tblActions.PerformLayout();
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
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cbxHienThi_BS;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbxSapXep_BS;
        private FontAwesome.Sharp.IconButton btnFind;
        private System.Windows.Forms.ToolStripMenuItem btnXuatExcell;
        private System.Windows.Forms.ToolStripMenuItem btnPDF;
        private System.Windows.Forms.ToolStripMenuItem miExportCsv;
        private System.Windows.Forms.ContextMenuStrip menuExport;
        private FontAwesome.Sharp.IconButton btnExport;
        private System.Windows.Forms.Button btnHienChonTracking;
        private System.Windows.Forms.Button btnTracking;
        private System.Windows.Forms.Button btnLayLaiDuLieu;
        private System.Windows.Forms.ToolStripMenuItem cmiKhoiPhuc;
        private System.Windows.Forms.CheckBox chkXoaTam;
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
        private STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox picAnh;
        private System.Windows.Forms.Panel panelXemAnh;
        private System.Windows.Forms.TableLayoutPanel panelPlate;
        private System.Windows.Forms.Panel panelPlateTop;
        private System.Windows.Forms.PictureBox picBienSo;
        private System.Windows.Forms.Label lblChiTietBS;
        private System.Windows.Forms.Label lblNgayGio;
        private System.Windows.Forms.Label lblChiTietLoaiXe;
        private System.Windows.Forms.Label lblChiTietMauBien;
        private System.Windows.Forms.Label lblChiTietMauXe;
        private FontAwesome.Sharp.IconButton btnBatZoom;
        private FontAwesome.Sharp.IconButton btnVmsVideo;
        private System.Windows.Forms.ToolStripMenuItem btnCopyAnh;
        private System.Windows.Forms.ToolStripMenuItem btnCopyAnhGoc;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Label lblTotal;
        private STM_KhaiThac_AnNinh.Controls.Reports.ReportPager pager;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cmiCopyAnh;
        private System.Windows.Forms.ToolStripMenuItem cmiXoaDuLieu;
        private System.Windows.Forms.ToolStripMenuItem cmiSuaBienSo;
        private System.Windows.Forms.ToolStripMenuItem cmiXacNhanXuLy;
        private System.Windows.Forms.ToolStripMenuItem cmiGhiChu;
        private System.Windows.Forms.DataGridViewTextBoxColumn TrangThaiColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn GhiChuXuLyColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn NguoiXuLyColumn;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog2;
        private System.Windows.Forms.SaveFileDialog saveFileDialog3;
        private System.ComponentModel.BackgroundWorker timkiemWorker;
        private System.Windows.Forms.TableLayoutPanel cellCamera;
        private System.Windows.Forms.TableLayoutPanel cellBienSo;
        private System.Windows.Forms.TableLayoutPanel cellLoaiXe;
        private System.Windows.Forms.TableLayoutPanel cellMauBien;
        private System.Windows.Forms.TableLayoutPanel cellMauXe;
        private System.Windows.Forms.TableLayoutPanel cellHienThi_BS;
        private System.Windows.Forms.TableLayoutPanel cellPlateFormat;
        private System.Windows.Forms.Label lblPlateFormat;
        private System.Windows.Forms.ComboBox cbxPlateFormat;
        private System.Windows.Forms.TableLayoutPanel cellSapXep_BS;
        private System.Windows.Forms.Label lblCameraBS;
        private System.Windows.Forms.Label lblDoiTuongBS;
        private System.Windows.Forms.Label lblCameraKey;
        private System.Windows.Forms.Label lblLoaiXeKey;
        private System.Windows.Forms.Label lblMauXeKey;
        private System.Windows.Forms.Label lblMauBienKey;
        private System.Windows.Forms.Label lblDoiTuongKey;
        private System.Windows.Forms.Label lblGpsKey;
        private System.Windows.Forms.Label lblGpsBS;
        private System.Windows.Forms.Label lblNoteKey;
        private System.Windows.Forms.Label lblNoteBS;
        private System.Windows.Forms.TableLayoutPanel tblInfo;
        private System.Windows.Forms.TableLayoutPanel tblHeader;
        private System.Windows.Forms.FlowLayoutPanel flowTitle;
        private System.Windows.Forms.TableLayoutPanel tblActions;
        private FontAwesome.Sharp.IconButton btnDetail;
        private FontAwesome.Sharp.IconButton btnRegPlate;
        private FontAwesome.Sharp.IconButton btnSaveImage;
        private System.Windows.Forms.ContextMenuStrip menuSaveImage;
        private FontAwesome.Sharp.IconButton btnSort;
        private System.Windows.Forms.ContextMenuStrip menuSort;
    }
}
