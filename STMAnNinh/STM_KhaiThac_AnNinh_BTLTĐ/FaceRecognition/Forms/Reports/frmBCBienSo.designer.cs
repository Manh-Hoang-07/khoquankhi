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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBCBienSo));
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTimeFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.dtpTimeTo = new System.Windows.Forms.DateTimePicker();
            this.labelFrom = new System.Windows.Forms.Label();
            this.labelTo = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmiCopyAnh = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiXoaDuLieu = new System.Windows.Forms.ToolStripMenuItem();
            this.cmiSuaBienSo = new System.Windows.Forms.ToolStripMenuItem();
            this.lblDieuKienTimKiem = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.picTemp = new System.Windows.Forms.PictureBox();
            this.btnPDF = new System.Windows.Forms.Button();
            this.btnXuatExcell = new System.Windows.Forms.Button();
            this.lblChiTietMauXe = new System.Windows.Forms.Label();
            this.lblChiTietLoaiXe = new System.Windows.Forms.Label();
            this.lblChiTietMauBien = new System.Windows.Forms.Label();
            this.cbxMauXe = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbxTime = new System.Windows.Forms.ComboBox();
            this.cbxMauBien = new System.Windows.Forms.ComboBox();
            this.cbxTinh = new System.Windows.Forms.ComboBox();
            this.cbxLoaiXe = new System.Windows.Forms.ComboBox();
            this.lblChiTietBS = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.picBienSo = new System.Windows.Forms.PictureBox();
            this.txtBienSo = new System.Windows.Forms.TextBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbxHienThi_BS = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxSapXep_BS = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.btnCopyAnhGoc = new System.Windows.Forms.Button();
            this.timkiemWorker = new System.ComponentModel.BackgroundWorker();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.picAnh = new System.Windows.Forms.PictureBox();
            this.toolStripPaging = new System.Windows.Forms.ToolStrip();
            this.btnFirst = new System.Windows.Forms.ToolStripButton();
            this.btnBackward = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton5 = new System.Windows.Forms.ToolStripButton();
            this.btnForward = new System.Windows.Forms.ToolStripButton();
            this.btnLast = new System.Windows.Forms.ToolStripButton();
            this.btnCopyAnh = new System.Windows.Forms.Button();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.btnVideo = new System.Windows.Forms.Button();
            this.lblNgayGio = new System.Windows.Forms.Label();
            this.btnHienChonTracking = new System.Windows.Forms.Button();
            this.btnTracking = new System.Windows.Forms.Button();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.btnLayLaiDuLieu = new System.Windows.Forms.Button();
            this.btnBatZoom = new System.Windows.Forms.Button();
            this.panelXemAnh = new System.Windows.Forms.Panel();
            this.chromiumWebBrowser1 = new CefSharp.WinForms.ChromiumWebBrowser();
            this.panelViewAnh = new System.Windows.Forms.Panel();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnLui = new System.Windows.Forms.Button();
            this.btnTien = new System.Windows.Forms.Button();
            this.saveFileDialog2 = new System.Windows.Forms.SaveFileDialog();
            this.saveFileDialog3 = new System.Windows.Forms.SaveFileDialog();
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
            this.Base64StringImgPhuongTienColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contextMenuStrip1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTemp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBienSo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
            this.toolStripPaging.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.panelXemAnh.SuspendLayout();
            this.panelViewAnh.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtpDateFrom
            // 
            resources.ApplyResources(this.dtpDateFrom, "dtpDateFrom");
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Name = "dtpDateFrom";
            // 
            // dtpTimeFrom
            // 
            resources.ApplyResources(this.dtpTimeFrom, "dtpTimeFrom");
            this.dtpTimeFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeFrom.Name = "dtpTimeFrom";
            this.dtpTimeFrom.ShowUpDown = true;
            this.dtpTimeFrom.Value = new System.DateTime(2010, 8, 2, 0, 0, 0, 0);
            // 
            // dtpDateTo
            // 
            resources.ApplyResources(this.dtpDateTo, "dtpDateTo");
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Name = "dtpDateTo";
            // 
            // dtpTimeTo
            // 
            resources.ApplyResources(this.dtpTimeTo, "dtpTimeTo");
            this.dtpTimeTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeTo.Name = "dtpTimeTo";
            this.dtpTimeTo.ShowUpDown = true;
            this.dtpTimeTo.Value = new System.DateTime(2010, 8, 2, 23, 59, 59, 0);
            // 
            // labelFrom
            // 
            resources.ApplyResources(this.labelFrom, "labelFrom");
            this.labelFrom.Name = "labelFrom";
            // 
            // labelTo
            // 
            resources.ApplyResources(this.labelTo, "labelTo");
            this.labelTo.Name = "labelTo";
            // 
            // lblTotal
            // 
            resources.ApplyResources(this.lblTotal, "lblTotal");
            this.lblTotal.Name = "lblTotal";
            // 
            // saveFileDialog1
            // 
            resources.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
            // 
            // contextMenuStrip1
            // 
            resources.ApplyResources(this.contextMenuStrip1, "contextMenuStrip1");
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmiCopyAnh,
            this.cmiXoaDuLieu,
            this.cmiSuaBienSo});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            // 
            // cmiCopyAnh
            // 
            resources.ApplyResources(this.cmiCopyAnh, "cmiCopyAnh");
            this.cmiCopyAnh.Name = "cmiCopyAnh";
            this.cmiCopyAnh.Click += new System.EventHandler(this.btnCopyAnh_Click);
            // 
            // cmiXoaDuLieu
            // 
            resources.ApplyResources(this.cmiXoaDuLieu, "cmiXoaDuLieu");
            this.cmiXoaDuLieu.Name = "cmiXoaDuLieu";
            this.cmiXoaDuLieu.Click += new System.EventHandler(this.cmiXoaDuLieu_Click);
            // 
            // cmiSuaBienSo
            // 
            resources.ApplyResources(this.cmiSuaBienSo, "cmiSuaBienSo");
            this.cmiSuaBienSo.Name = "cmiSuaBienSo";
            this.cmiSuaBienSo.Click += new System.EventHandler(this.cmiSuaBienSo_Click);
            // 
            // lblDieuKienTimKiem
            // 
            resources.ApplyResources(this.lblDieuKienTimKiem, "lblDieuKienTimKiem");
            this.lblDieuKienTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblDieuKienTimKiem.ForeColor = System.Drawing.Color.White;
            this.lblDieuKienTimKiem.Name = "lblDieuKienTimKiem";
            this.lblDieuKienTimKiem.DoubleClick += new System.EventHandler(this.lblDieuKienTimKiem_DoubleClick);
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.picTemp);
            this.panel2.Controls.Add(this.btnPDF);
            this.panel2.Controls.Add(this.btnXuatExcell);
            this.panel2.Controls.Add(this.lblChiTietMauXe);
            this.panel2.Controls.Add(this.lblChiTietLoaiXe);
            this.panel2.Controls.Add(this.lblChiTietMauBien);
            this.panel2.Controls.Add(this.cbxMauXe);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.cbxTime);
            this.panel2.Controls.Add(this.cbxMauBien);
            this.panel2.Controls.Add(this.cbxTinh);
            this.panel2.Controls.Add(this.cbxLoaiXe);
            this.panel2.Controls.Add(this.lblChiTietBS);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.picBienSo);
            this.panel2.Controls.Add(this.txtBienSo);
            this.panel2.Controls.Add(this.btnFind);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.cbxCamera);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.cbxHienThi_BS);
            this.panel2.Controls.Add(this.lblTotal);
            this.panel2.Controls.Add(this.dtpTimeFrom);
            this.panel2.Controls.Add(this.dtpDateFrom);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.cbxSapXep_BS);
            this.panel2.Controls.Add(this.labelTo);
            this.panel2.Controls.Add(this.dtpDateTo);
            this.panel2.Controls.Add(this.labelFrom);
            this.panel2.Controls.Add(this.dtpTimeTo);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Name = "panel2";
            // 
            // picTemp
            // 
            resources.ApplyResources(this.picTemp, "picTemp");
            this.picTemp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picTemp.Name = "picTemp";
            this.picTemp.TabStop = false;
            this.picTemp.Click += new System.EventHandler(this.picBienSo_Click);
            // 
            // btnPDF
            // 
            resources.ApplyResources(this.btnPDF, "btnPDF");
            this.btnPDF.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.PDF_doc_32;
            this.btnPDF.Name = "btnPDF";
            this.btnPDF.UseVisualStyleBackColor = true;
            this.btnPDF.Click += new System.EventHandler(this.btnPDF_Click);
            // 
            // btnXuatExcell
            // 
            resources.ApplyResources(this.btnXuatExcell, "btnXuatExcell");
            this.btnXuatExcell.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.excell;
            this.btnXuatExcell.Name = "btnXuatExcell";
            this.btnXuatExcell.UseVisualStyleBackColor = true;
            this.btnXuatExcell.Click += new System.EventHandler(this.btnXuatExcell_Click);
            // 
            // lblChiTietMauXe
            // 
            resources.ApplyResources(this.lblChiTietMauXe, "lblChiTietMauXe");
            this.lblChiTietMauXe.ForeColor = System.Drawing.Color.Black;
            this.lblChiTietMauXe.Name = "lblChiTietMauXe";
            // 
            // lblChiTietLoaiXe
            // 
            resources.ApplyResources(this.lblChiTietLoaiXe, "lblChiTietLoaiXe");
            this.lblChiTietLoaiXe.ForeColor = System.Drawing.Color.Black;
            this.lblChiTietLoaiXe.Name = "lblChiTietLoaiXe";
            // 
            // lblChiTietMauBien
            // 
            resources.ApplyResources(this.lblChiTietMauBien, "lblChiTietMauBien");
            this.lblChiTietMauBien.ForeColor = System.Drawing.Color.Black;
            this.lblChiTietMauBien.Name = "lblChiTietMauBien";
            // 
            // cbxMauXe
            // 
            resources.ApplyResources(this.cbxMauXe, "cbxMauXe");
            this.cbxMauXe.BackColor = System.Drawing.SystemColors.Window;
            this.cbxMauXe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxMauXe.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cbxMauXe.FormattingEnabled = true;
            this.cbxMauXe.Items.AddRange(new object[] {
            resources.GetString("cbxMauXe.Items"),
            resources.GetString("cbxMauXe.Items1"),
            resources.GetString("cbxMauXe.Items2"),
            resources.GetString("cbxMauXe.Items3"),
            resources.GetString("cbxMauXe.Items4"),
            resources.GetString("cbxMauXe.Items5"),
            resources.GetString("cbxMauXe.Items6"),
            resources.GetString("cbxMauXe.Items7"),
            resources.GetString("cbxMauXe.Items8"),
            resources.GetString("cbxMauXe.Items9"),
            resources.GetString("cbxMauXe.Items10"),
            resources.GetString("cbxMauXe.Items11"),
            resources.GetString("cbxMauXe.Items12"),
            resources.GetString("cbxMauXe.Items13"),
            resources.GetString("cbxMauXe.Items14")});
            this.cbxMauXe.Name = "cbxMauXe";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // cbxTime
            // 
            resources.ApplyResources(this.cbxTime, "cbxTime");
            this.cbxTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxTime.FormattingEnabled = true;
            this.cbxTime.Items.AddRange(new object[] {
            resources.GetString("cbxTime.Items"),
            resources.GetString("cbxTime.Items1"),
            resources.GetString("cbxTime.Items2"),
            resources.GetString("cbxTime.Items3"),
            resources.GetString("cbxTime.Items4")});
            this.cbxTime.Name = "cbxTime";
            this.cbxTime.SelectedIndexChanged += new System.EventHandler(this.cbxTime_SelectedIndexChanged);
            // 
            // cbxMauBien
            // 
            resources.ApplyResources(this.cbxMauBien, "cbxMauBien");
            this.cbxMauBien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxMauBien.FormattingEnabled = true;
            this.cbxMauBien.Items.AddRange(new object[] {
            resources.GetString("cbxMauBien.Items"),
            resources.GetString("cbxMauBien.Items1"),
            resources.GetString("cbxMauBien.Items2"),
            resources.GetString("cbxMauBien.Items3"),
            resources.GetString("cbxMauBien.Items4")});
            this.cbxMauBien.Name = "cbxMauBien";
            // 
            // cbxTinh
            // 
            resources.ApplyResources(this.cbxTinh, "cbxTinh");
            this.cbxTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxTinh.FormattingEnabled = true;
            this.cbxTinh.Items.AddRange(new object[] {
            resources.GetString("cbxTinh.Items"),
            resources.GetString("cbxTinh.Items1"),
            resources.GetString("cbxTinh.Items2"),
            resources.GetString("cbxTinh.Items3"),
            resources.GetString("cbxTinh.Items4"),
            resources.GetString("cbxTinh.Items5"),
            resources.GetString("cbxTinh.Items6"),
            resources.GetString("cbxTinh.Items7"),
            resources.GetString("cbxTinh.Items8"),
            resources.GetString("cbxTinh.Items9"),
            resources.GetString("cbxTinh.Items10"),
            resources.GetString("cbxTinh.Items11"),
            resources.GetString("cbxTinh.Items12"),
            resources.GetString("cbxTinh.Items13"),
            resources.GetString("cbxTinh.Items14"),
            resources.GetString("cbxTinh.Items15"),
            resources.GetString("cbxTinh.Items16"),
            resources.GetString("cbxTinh.Items17"),
            resources.GetString("cbxTinh.Items18"),
            resources.GetString("cbxTinh.Items19"),
            resources.GetString("cbxTinh.Items20"),
            resources.GetString("cbxTinh.Items21"),
            resources.GetString("cbxTinh.Items22"),
            resources.GetString("cbxTinh.Items23"),
            resources.GetString("cbxTinh.Items24"),
            resources.GetString("cbxTinh.Items25"),
            resources.GetString("cbxTinh.Items26"),
            resources.GetString("cbxTinh.Items27"),
            resources.GetString("cbxTinh.Items28"),
            resources.GetString("cbxTinh.Items29"),
            resources.GetString("cbxTinh.Items30"),
            resources.GetString("cbxTinh.Items31"),
            resources.GetString("cbxTinh.Items32"),
            resources.GetString("cbxTinh.Items33"),
            resources.GetString("cbxTinh.Items34"),
            resources.GetString("cbxTinh.Items35"),
            resources.GetString("cbxTinh.Items36"),
            resources.GetString("cbxTinh.Items37"),
            resources.GetString("cbxTinh.Items38"),
            resources.GetString("cbxTinh.Items39"),
            resources.GetString("cbxTinh.Items40"),
            resources.GetString("cbxTinh.Items41"),
            resources.GetString("cbxTinh.Items42"),
            resources.GetString("cbxTinh.Items43"),
            resources.GetString("cbxTinh.Items44"),
            resources.GetString("cbxTinh.Items45"),
            resources.GetString("cbxTinh.Items46"),
            resources.GetString("cbxTinh.Items47"),
            resources.GetString("cbxTinh.Items48"),
            resources.GetString("cbxTinh.Items49"),
            resources.GetString("cbxTinh.Items50"),
            resources.GetString("cbxTinh.Items51"),
            resources.GetString("cbxTinh.Items52"),
            resources.GetString("cbxTinh.Items53"),
            resources.GetString("cbxTinh.Items54"),
            resources.GetString("cbxTinh.Items55"),
            resources.GetString("cbxTinh.Items56"),
            resources.GetString("cbxTinh.Items57"),
            resources.GetString("cbxTinh.Items58"),
            resources.GetString("cbxTinh.Items59"),
            resources.GetString("cbxTinh.Items60"),
            resources.GetString("cbxTinh.Items61"),
            resources.GetString("cbxTinh.Items62"),
            resources.GetString("cbxTinh.Items63"),
            resources.GetString("cbxTinh.Items64"),
            resources.GetString("cbxTinh.Items65"),
            resources.GetString("cbxTinh.Items66"),
            resources.GetString("cbxTinh.Items67"),
            resources.GetString("cbxTinh.Items68")});
            this.cbxTinh.Name = "cbxTinh";
            // 
            // cbxLoaiXe
            // 
            resources.ApplyResources(this.cbxLoaiXe, "cbxLoaiXe");
            this.cbxLoaiXe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLoaiXe.FormattingEnabled = true;
            this.cbxLoaiXe.Items.AddRange(new object[] {
            resources.GetString("cbxLoaiXe.Items"),
            resources.GetString("cbxLoaiXe.Items1"),
            resources.GetString("cbxLoaiXe.Items2"),
            resources.GetString("cbxLoaiXe.Items3"),
            resources.GetString("cbxLoaiXe.Items4"),
            resources.GetString("cbxLoaiXe.Items5")});
            this.cbxLoaiXe.Name = "cbxLoaiXe";
            // 
            // lblChiTietBS
            // 
            resources.ApplyResources(this.lblChiTietBS, "lblChiTietBS");
            this.lblChiTietBS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblChiTietBS.ForeColor = System.Drawing.Color.White;
            this.lblChiTietBS.Name = "lblChiTietBS";
            this.lblChiTietBS.Click += new System.EventHandler(this.lblChiTietBS_Click);
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label6.Name = "label6";
            // 
            // picBienSo
            // 
            resources.ApplyResources(this.picBienSo, "picBienSo");
            this.picBienSo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picBienSo.Name = "picBienSo";
            this.picBienSo.TabStop = false;
            this.picBienSo.Click += new System.EventHandler(this.picBienSo_Click);
            // 
            // txtBienSo
            // 
            resources.ApplyResources(this.txtBienSo, "txtBienSo");
            this.txtBienSo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtBienSo.Name = "txtBienSo";
            this.txtBienSo.TextChanged += new System.EventHandler(this.txtBienSo_TextChanged);
            // 
            // btnFind
            // 
            resources.ApplyResources(this.btnFind, "btnFind");
            this.btnFind.Name = "btnFind";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.Name = "label11";
            // 
            // cbxCamera
            // 
            resources.ApplyResources(this.cbxCamera, "cbxCamera");
            this.cbxCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCamera.FormattingEnabled = true;
            this.cbxCamera.Items.AddRange(new object[] {
            resources.GetString("cbxCamera.Items")});
            this.cbxCamera.Name = "cbxCamera";
            this.cbxCamera.SelectedIndexChanged += new System.EventHandler(this.cbxCamera_SelectedIndexChanged);
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // cbxHienThi_BS
            // 
            resources.ApplyResources(this.cbxHienThi_BS, "cbxHienThi_BS");
            this.cbxHienThi_BS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxHienThi_BS.FormattingEnabled = true;
            this.cbxHienThi_BS.Items.AddRange(new object[] {
            resources.GetString("cbxHienThi_BS.Items"),
            resources.GetString("cbxHienThi_BS.Items1"),
            resources.GetString("cbxHienThi_BS.Items2"),
            resources.GetString("cbxHienThi_BS.Items3"),
            resources.GetString("cbxHienThi_BS.Items4"),
            resources.GetString("cbxHienThi_BS.Items5")});
            this.cbxHienThi_BS.Name = "cbxHienThi_BS";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // cbxSapXep_BS
            // 
            resources.ApplyResources(this.cbxSapXep_BS, "cbxSapXep_BS");
            this.cbxSapXep_BS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxSapXep_BS.FormattingEnabled = true;
            this.cbxSapXep_BS.Items.AddRange(new object[] {
            resources.GetString("cbxSapXep_BS.Items"),
            resources.GetString("cbxSapXep_BS.Items1")});
            this.cbxSapXep_BS.Name = "cbxSapXep_BS";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            // 
            // btnCopyAnhGoc
            // 
            resources.ApplyResources(this.btnCopyAnhGoc, "btnCopyAnhGoc");
            this.btnCopyAnhGoc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnCopyAnhGoc.ForeColor = System.Drawing.Color.White;
            this.btnCopyAnhGoc.Name = "btnCopyAnhGoc";
            this.btnCopyAnhGoc.UseVisualStyleBackColor = false;
            this.btnCopyAnhGoc.Click += new System.EventHandler(this.btnCopyAnhGoc_Click);
            // 
            // timkiemWorker
            // 
            this.timkiemWorker.WorkerReportsProgress = true;
            this.timkiemWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.timkiemWorker_DoWork);
            this.timkiemWorker.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.timkiemWorker_ProgressChanged);
            this.timkiemWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.timkiemWorker_RunWorkerCompleted);
            // 
            // lblTieuDe
            // 
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // picLoading
            // 
            resources.ApplyResources(this.picLoading, "picLoading");
            this.picLoading.Image = global::STM_KhaiThac_AnNinh.Properties.Resources.loading;
            this.picLoading.Name = "picLoading";
            this.picLoading.TabStop = false;
            // 
            // picAnh
            // 
            resources.ApplyResources(this.picAnh, "picAnh");
            this.picAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnh.Name = "picAnh";
            this.picAnh.TabStop = false;
            // 
            // toolStripPaging
            // 
            resources.ApplyResources(this.toolStripPaging, "toolStripPaging");
            this.toolStripPaging.BackColor = System.Drawing.Color.White;
            this.toolStripPaging.CanOverflow = false;
            this.toolStripPaging.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStripPaging.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStripPaging.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnFirst,
            this.btnBackward,
            this.toolStripButton1,
            this.toolStripButton2,
            this.toolStripButton3,
            this.toolStripButton4,
            this.toolStripButton5,
            this.btnForward,
            this.btnLast});
            this.toolStripPaging.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.toolStripPaging.Name = "toolStripPaging";
            this.toolStripPaging.ShowItemToolTips = false;
            // 
            // btnFirst
            // 
            resources.ApplyResources(this.btnFirst, "btnFirst");
            this.btnFirst.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // btnBackward
            // 
            resources.ApplyResources(this.btnBackward, "btnBackward");
            this.btnBackward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnBackward.Name = "btnBackward";
            this.btnBackward.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton1
            // 
            resources.ApplyResources(this.toolStripButton1, "toolStripButton1");
            this.toolStripButton1.BackColor = System.Drawing.Color.White;
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton2
            // 
            resources.ApplyResources(this.toolStripButton2, "toolStripButton2");
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton3
            // 
            resources.ApplyResources(this.toolStripButton3, "toolStripButton3");
            this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton4
            // 
            resources.ApplyResources(this.toolStripButton4, "toolStripButton4");
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // toolStripButton5
            // 
            resources.ApplyResources(this.toolStripButton5, "toolStripButton5");
            this.toolStripButton5.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton5.Name = "toolStripButton5";
            this.toolStripButton5.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // btnForward
            // 
            resources.ApplyResources(this.btnForward, "btnForward");
            this.btnForward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnForward.Name = "btnForward";
            this.btnForward.Click += new System.EventHandler(this.toolStripButton_Click);
            // 
            // btnLast
            // 
            resources.ApplyResources(this.btnLast, "btnLast");
            this.btnLast.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnLast.Name = "btnLast";
            this.btnLast.Tag = "";
            this.btnLast.Click += new System.EventHandler(this.toolStripButton_Click);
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
            // dataGridView
            // 
            resources.ApplyResources(this.dataGridView, "dataGridView");
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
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
            this.Base64StringImgPhuongTienColumn});
            this.dataGridView.ContextMenuStrip = this.contextMenuStrip1;
            this.dataGridView.MultiSelect = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellContentClick);
            this.dataGridView.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_CellMouseUp);
            this.dataGridView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
            this.dataGridView.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyUp);
            // 
            // progressBar1
            // 
            resources.ApplyResources(this.progressBar1, "progressBar1");
            this.progressBar1.Name = "progressBar1";
            // 
            // btnVideo
            // 
            resources.ApplyResources(this.btnVideo, "btnVideo");
            this.btnVideo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.btnVideo.ForeColor = System.Drawing.Color.White;
            this.btnVideo.Name = "btnVideo";
            this.btnVideo.UseVisualStyleBackColor = false;
            this.btnVideo.Click += new System.EventHandler(this.btnVideo_Click);
            // 
            // lblNgayGio
            // 
            resources.ApplyResources(this.lblNgayGio, "lblNgayGio");
            this.lblNgayGio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblNgayGio.ForeColor = System.Drawing.Color.White;
            this.lblNgayGio.Name = "lblNgayGio";
            // 
            // btnHienChonTracking
            // 
            resources.ApplyResources(this.btnHienChonTracking, "btnHienChonTracking");
            this.btnHienChonTracking.Name = "btnHienChonTracking";
            this.btnHienChonTracking.UseVisualStyleBackColor = true;
            this.btnHienChonTracking.Click += new System.EventHandler(this.btnHienChonTracking_Click);
            // 
            // btnTracking
            // 
            resources.ApplyResources(this.btnTracking, "btnTracking");
            this.btnTracking.Name = "btnTracking";
            this.btnTracking.UseVisualStyleBackColor = true;
            this.btnTracking.Click += new System.EventHandler(this.btnTracking_Click);
            // 
            // lblTongSo
            // 
            resources.ApplyResources(this.lblTongSo, "lblTongSo");
            this.lblTongSo.ForeColor = System.Drawing.Color.Black;
            this.lblTongSo.Name = "lblTongSo";
            // 
            // btnLayLaiDuLieu
            // 
            resources.ApplyResources(this.btnLayLaiDuLieu, "btnLayLaiDuLieu");
            this.btnLayLaiDuLieu.Name = "btnLayLaiDuLieu";
            this.btnLayLaiDuLieu.UseVisualStyleBackColor = true;
            this.btnLayLaiDuLieu.Click += new System.EventHandler(this.btnLayLaiDuLieu_Click);
            // 
            // btnBatZoom
            // 
            resources.ApplyResources(this.btnBatZoom, "btnBatZoom");
            this.btnBatZoom.Name = "btnBatZoom";
            this.btnBatZoom.UseVisualStyleBackColor = true;
            this.btnBatZoom.Click += new System.EventHandler(this.btnBatZoom_Click);
            // 
            // panelXemAnh
            // 
            resources.ApplyResources(this.panelXemAnh, "panelXemAnh");
            this.panelXemAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelXemAnh.Controls.Add(this.chromiumWebBrowser1);
            this.panelXemAnh.Name = "panelXemAnh";
            // 
            // chromiumWebBrowser1
            // 
            resources.ApplyResources(this.chromiumWebBrowser1, "chromiumWebBrowser1");
            this.chromiumWebBrowser1.ActivateBrowserOnCreation = false;
            this.chromiumWebBrowser1.Name = "chromiumWebBrowser1";
            // 
            // panelViewAnh
            // 
            resources.ApplyResources(this.panelViewAnh, "panelViewAnh");
            this.panelViewAnh.Controls.Add(this.btnBatZoom);
            this.panelViewAnh.Controls.Add(this.panelXemAnh);
            this.panelViewAnh.Controls.Add(this.picAnh);
            this.panelViewAnh.Name = "panelViewAnh";
            // 
            // textBox1
            // 
            resources.ApplyResources(this.textBox1, "textBox1");
            this.textBox1.Name = "textBox1";
            // 
            // btnLui
            // 
            resources.ApplyResources(this.btnLui, "btnLui");
            this.btnLui.Name = "btnLui";
            this.btnLui.UseVisualStyleBackColor = true;
            this.btnLui.Click += new System.EventHandler(this.btnLui_Click);
            // 
            // btnTien
            // 
            resources.ApplyResources(this.btnTien, "btnTien");
            this.btnTien.Name = "btnTien";
            this.btnTien.UseVisualStyleBackColor = true;
            this.btnTien.Click += new System.EventHandler(this.btnTien_Click);
            // 
            // saveFileDialog2
            // 
            this.saveFileDialog2.DefaultExt = "xlsx";
            resources.ApplyResources(this.saveFileDialog2, "saveFileDialog2");
            // 
            // saveFileDialog3
            // 
            resources.ApplyResources(this.saveFileDialog3, "saveFileDialog3");
            // 
            // IDColumn
            // 
            resources.ApplyResources(this.IDColumn, "IDColumn");
            this.IDColumn.Name = "IDColumn";
            this.IDColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ChonColumn
            // 
            resources.ApplyResources(this.ChonColumn, "ChonColumn");
            this.ChonColumn.Name = "ChonColumn";
            this.ChonColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ChonColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // DateColumn
            // 
            resources.ApplyResources(this.DateColumn, "DateColumn");
            this.DateColumn.Name = "DateColumn";
            this.DateColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // TimeColumn
            // 
            resources.ApplyResources(this.TimeColumn, "TimeColumn");
            this.TimeColumn.Name = "TimeColumn";
            this.TimeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // PlateNumberColumn
            // 
            resources.ApplyResources(this.PlateNumberColumn, "PlateNumberColumn");
            this.PlateNumberColumn.Name = "PlateNumberColumn";
            // 
            // CameraColumn
            // 
            resources.ApplyResources(this.CameraColumn, "CameraColumn");
            this.CameraColumn.Name = "CameraColumn";
            // 
            // VehicleTypeByAIColumn
            // 
            resources.ApplyResources(this.VehicleTypeByAIColumn, "VehicleTypeByAIColumn");
            this.VehicleTypeByAIColumn.Name = "VehicleTypeByAIColumn";
            // 
            // VehicleTypeColumn
            // 
            resources.ApplyResources(this.VehicleTypeColumn, "VehicleTypeColumn");
            this.VehicleTypeColumn.Name = "VehicleTypeColumn";
            // 
            // MauBienColumn
            // 
            resources.ApplyResources(this.MauBienColumn, "MauBienColumn");
            this.MauBienColumn.Name = "MauBienColumn";
            // 
            // MauXeColumn
            // 
            resources.ApplyResources(this.MauXeColumn, "MauXeColumn");
            this.MauXeColumn.Name = "MauXeColumn";
            // 
            // IDEventColumn
            // 
            resources.ApplyResources(this.IDEventColumn, "IDEventColumn");
            this.IDEventColumn.Name = "IDEventColumn";
            // 
            // BangEventColumn
            // 
            resources.ApplyResources(this.BangEventColumn, "BangEventColumn");
            this.BangEventColumn.Name = "BangEventColumn";
            // 
            // MaSoDIemGSColumn
            // 
            resources.ApplyResources(this.MaSoDIemGSColumn, "MaSoDIemGSColumn");
            this.MaSoDIemGSColumn.Name = "MaSoDIemGSColumn";
            // 
            // MaSoHuongGSColumn
            // 
            resources.ApplyResources(this.MaSoHuongGSColumn, "MaSoHuongGSColumn");
            this.MaSoHuongGSColumn.Name = "MaSoHuongGSColumn";
            // 
            // CamIDColumn
            // 
            resources.ApplyResources(this.CamIDColumn, "CamIDColumn");
            this.CamIDColumn.Name = "CamIDColumn";
            // 
            // DauDuoiColumn
            // 
            resources.ApplyResources(this.DauDuoiColumn, "DauDuoiColumn");
            this.DauDuoiColumn.Name = "DauDuoiColumn";
            // 
            // LogoColumn
            // 
            resources.ApplyResources(this.LogoColumn, "LogoColumn");
            this.LogoColumn.Name = "LogoColumn";
            // 
            // TocDoColumn
            // 
            resources.ApplyResources(this.TocDoColumn, "TocDoColumn");
            this.TocDoColumn.Name = "TocDoColumn";
            // 
            // PathImageBienSoColumn
            // 
            resources.ApplyResources(this.PathImageBienSoColumn, "PathImageBienSoColumn");
            this.PathImageBienSoColumn.Name = "PathImageBienSoColumn";
            // 
            // PathImagePhuongTienColumn
            // 
            resources.ApplyResources(this.PathImagePhuongTienColumn, "PathImagePhuongTienColumn");
            this.PathImagePhuongTienColumn.Name = "PathImagePhuongTienColumn";
            // 
            // PathImageToanCanhColumn
            // 
            resources.ApplyResources(this.PathImageToanCanhColumn, "PathImageToanCanhColumn");
            this.PathImageToanCanhColumn.Name = "PathImageToanCanhColumn";
            // 
            // PathImageToanCanhVeHinhColum
            // 
            resources.ApplyResources(this.PathImageToanCanhVeHinhColum, "PathImageToanCanhVeHinhColum");
            this.PathImageToanCanhVeHinhColum.Name = "PathImageToanCanhVeHinhColum";
            // 
            // RecBienSoColumn
            // 
            resources.ApplyResources(this.RecBienSoColumn, "RecBienSoColumn");
            this.RecBienSoColumn.Name = "RecBienSoColumn";
            // 
            // RecPhuongTienColumn
            // 
            resources.ApplyResources(this.RecPhuongTienColumn, "RecPhuongTienColumn");
            this.RecPhuongTienColumn.Name = "RecPhuongTienColumn";
            // 
            // RecGioiHan
            // 
            resources.ApplyResources(this.RecGioiHan, "RecGioiHan");
            this.RecGioiHan.Name = "RecGioiHan";
            // 
            // DungDinhDangBSColumn
            // 
            resources.ApplyResources(this.DungDinhDangBSColumn, "DungDinhDangBSColumn");
            this.DungDinhDangBSColumn.Name = "DungDinhDangBSColumn";
            // 
            // XacNhanXoaColumn
            // 
            resources.ApplyResources(this.XacNhanXoaColumn, "XacNhanXoaColumn");
            this.XacNhanXoaColumn.Name = "XacNhanXoaColumn";
            // 
            // LyDoBoBienSoColumn
            // 
            resources.ApplyResources(this.LyDoBoBienSoColumn, "LyDoBoBienSoColumn");
            this.LyDoBoBienSoColumn.Name = "LyDoBoBienSoColumn";
            // 
            // DoiChieuThanhCongColumn
            // 
            resources.ApplyResources(this.DoiChieuThanhCongColumn, "DoiChieuThanhCongColumn");
            this.DoiChieuThanhCongColumn.Name = "DoiChieuThanhCongColumn";
            // 
            // IdDoiTuongColumn
            // 
            resources.ApplyResources(this.IdDoiTuongColumn, "IdDoiTuongColumn");
            this.IdDoiTuongColumn.Name = "IdDoiTuongColumn";
            // 
            // HoTenDoiTuongColumn
            // 
            resources.ApplyResources(this.HoTenDoiTuongColumn, "HoTenDoiTuongColumn");
            this.HoTenDoiTuongColumn.Name = "HoTenDoiTuongColumn";
            // 
            // DiaChiDoiTuongColumn
            // 
            resources.ApplyResources(this.DiaChiDoiTuongColumn, "DiaChiDoiTuongColumn");
            this.DiaChiDoiTuongColumn.Name = "DiaChiDoiTuongColumn";
            // 
            // GhiChuDoiTuongColumn
            // 
            resources.ApplyResources(this.GhiChuDoiTuongColumn, "GhiChuDoiTuongColumn");
            this.GhiChuDoiTuongColumn.Name = "GhiChuDoiTuongColumn";
            // 
            // CanBoLienHeColumn
            // 
            resources.ApplyResources(this.CanBoLienHeColumn, "CanBoLienHeColumn");
            this.CanBoLienHeColumn.Name = "CanBoLienHeColumn";
            // 
            // ChucVuColumn
            // 
            resources.ApplyResources(this.ChucVuColumn, "ChucVuColumn");
            this.ChucVuColumn.Name = "ChucVuColumn";
            // 
            // DonViColumn
            // 
            resources.ApplyResources(this.DonViColumn, "DonViColumn");
            this.DonViColumn.Name = "DonViColumn";
            // 
            // DienThoaiColumn
            // 
            resources.ApplyResources(this.DienThoaiColumn, "DienThoaiColumn");
            this.DienThoaiColumn.Name = "DienThoaiColumn";
            // 
            // NamSinhDoiTuongColumn
            // 
            resources.ApplyResources(this.NamSinhDoiTuongColumn, "NamSinhDoiTuongColumn");
            this.NamSinhDoiTuongColumn.Name = "NamSinhDoiTuongColumn";
            // 
            // BietDanhDoiTuongColumn
            // 
            resources.ApplyResources(this.BietDanhDoiTuongColumn, "BietDanhDoiTuongColumn");
            this.BietDanhDoiTuongColumn.Name = "BietDanhDoiTuongColumn";
            // 
            // VuViecColumn
            // 
            resources.ApplyResources(this.VuViecColumn, "VuViecColumn");
            this.VuViecColumn.Name = "VuViecColumn";
            // 
            // KinhDoColumn
            // 
            resources.ApplyResources(this.KinhDoColumn, "KinhDoColumn");
            this.KinhDoColumn.Name = "KinhDoColumn";
            // 
            // ViDoColumn
            // 
            resources.ApplyResources(this.ViDoColumn, "ViDoColumn");
            this.ViDoColumn.Name = "ViDoColumn";
            // 
            // IpMayColumn
            // 
            resources.ApplyResources(this.IpMayColumn, "IpMayColumn");
            this.IpMayColumn.Name = "IpMayColumn";
            // 
            // ConfidenceColumn
            // 
            resources.ApplyResources(this.ConfidenceColumn, "ConfidenceColumn");
            this.ConfidenceColumn.Name = "ConfidenceColumn";
            // 
            // ConfidenceBsFormatColumn
            // 
            resources.ApplyResources(this.ConfidenceBsFormatColumn, "ConfidenceBsFormatColumn");
            this.ConfidenceBsFormatColumn.Name = "ConfidenceBsFormatColumn";
            // 
            // ConfidenceLoaiXeColumn
            // 
            resources.ApplyResources(this.ConfidenceLoaiXeColumn, "ConfidenceLoaiXeColumn");
            this.ConfidenceLoaiXeColumn.Name = "ConfidenceLoaiXeColumn";
            // 
            // ConfidenceMauXeColumn
            // 
            resources.ApplyResources(this.ConfidenceMauXeColumn, "ConfidenceMauXeColumn");
            this.ConfidenceMauXeColumn.Name = "ConfidenceMauXeColumn";
            // 
            // ConfidenceDauDuoiColumn
            // 
            resources.ApplyResources(this.ConfidenceDauDuoiColumn, "ConfidenceDauDuoiColumn");
            this.ConfidenceDauDuoiColumn.Name = "ConfidenceDauDuoiColumn";
            // 
            // RecognizeTimeColumn
            // 
            resources.ApplyResources(this.RecognizeTimeColumn, "RecognizeTimeColumn");
            this.RecognizeTimeColumn.Name = "RecognizeTimeColumn";
            // 
            // ReCheckAIBBColumn
            // 
            resources.ApplyResources(this.ReCheckAIBBColumn, "ReCheckAIBBColumn");
            this.ReCheckAIBBColumn.Name = "ReCheckAIBBColumn";
            // 
            // Base64StringImgBienSoColumn
            // 
            resources.ApplyResources(this.Base64StringImgBienSoColumn, "Base64StringImgBienSoColumn");
            this.Base64StringImgBienSoColumn.Name = "Base64StringImgBienSoColumn";
            // 
            // Base64StringImgPhuongTienColumn
            // 
            resources.ApplyResources(this.Base64StringImgPhuongTienColumn, "Base64StringImgPhuongTienColumn");
            this.Base64StringImgPhuongTienColumn.Name = "Base64StringImgPhuongTienColumn";
            // 
            // frmBCBienSo
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnTien);
            this.Controls.Add(this.btnLui);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.picLoading);
            this.Controls.Add(this.btnCopyAnhGoc);
            this.Controls.Add(this.panelViewAnh);
            this.Controls.Add(this.btnLayLaiDuLieu);
            this.Controls.Add(this.btnHienChonTracking);
            this.Controls.Add(this.btnTracking);
            this.Controls.Add(this.lblNgayGio);
            this.Controls.Add(this.btnVideo);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.btnCopyAnh);
            this.Controls.Add(this.toolStripPaging);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dataGridView);
            this.Controls.Add(this.lblTongSo);
            this.Controls.Add(this.lblDieuKienTimKiem);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBCBienSo";
            this.ShowIcon = false;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBCBienSo_FormClosing);
            this.Load += new System.EventHandler(this.frmBaoCaoBS_Load);
            this.contextMenuStrip1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTemp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBienSo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).EndInit();
            this.toolStripPaging.ResumeLayout(false);
            this.toolStripPaging.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.panelXemAnh.ResumeLayout(false);
            this.panelViewAnh.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox picBienSo;
        private System.Windows.Forms.PictureBox picAnh;
        private System.Windows.Forms.DateTimePicker dtpTimeTo;
        private System.Windows.Forms.DateTimePicker dtpTimeFrom;
        private System.Windows.Forms.Label labelFrom;
        private System.Windows.Forms.Label labelTo;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Label lblDieuKienTimKiem;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox picLoading;
        private System.ComponentModel.BackgroundWorker timkiemWorker;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cbxCamera;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbxHienThi_BS;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbxSapXep_BS;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cmiCopyAnh;
        private System.Windows.Forms.ToolStripMenuItem cmiXoaDuLieu;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.ToolStrip toolStripPaging;
        private System.Windows.Forms.ToolStripButton btnFirst;
        private System.Windows.Forms.ToolStripButton btnBackward;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripButton toolStripButton2;
        private System.Windows.Forms.ToolStripButton toolStripButton3;
        private System.Windows.Forms.ToolStripButton toolStripButton4;
        private System.Windows.Forms.ToolStripButton toolStripButton5;
        private System.Windows.Forms.ToolStripButton btnForward;
        private System.Windows.Forms.ToolStripButton btnLast;
        private System.Windows.Forms.Button btnCopyAnh;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtBienSo;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cbxLoaiXe;
        private System.Windows.Forms.ToolStripMenuItem cmiSuaBienSo;
        private System.Windows.Forms.Button btnVideo;
        private System.Windows.Forms.Label lblChiTietBS;
        private System.Windows.Forms.Label lblNgayGio;
        private System.Windows.Forms.Button btnHienChonTracking;
        private System.Windows.Forms.Button btnTracking;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxMauBien;
        private System.Windows.Forms.ComboBox cbxMauXe;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblChiTietMauBien;
        private System.Windows.Forms.Label lblChiTietMauXe;
        private System.Windows.Forms.Label lblChiTietLoaiXe;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.Button btnXuatExcell;
        private System.Windows.Forms.Button btnCopyAnhGoc;
        private System.Windows.Forms.Button btnLayLaiDuLieu;
        private System.Windows.Forms.Button btnBatZoom;
        private System.Windows.Forms.Panel panelXemAnh;
        private System.Windows.Forms.Panel panelViewAnh;
        private CefSharp.WinForms.ChromiumWebBrowser chromiumWebBrowser1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnLui;
        private System.Windows.Forms.Button btnTien;
        private System.Windows.Forms.Button btnPDF;
        private System.Windows.Forms.SaveFileDialog saveFileDialog2;
        private System.Windows.Forms.SaveFileDialog saveFileDialog3;
        private System.Windows.Forms.ComboBox cbxTime;
        private System.Windows.Forms.PictureBox picTemp;
        private System.Windows.Forms.ComboBox cbxTinh;
        private System.Windows.Forms.Label label3;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn Base64StringImgPhuongTienColumn;
    }
}