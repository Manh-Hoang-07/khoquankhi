namespace STM_KhaiThac_AnNinh
{
    partial class frmBaoCaoThongKeTinhHinhGiaoThong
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbxLuuLuongTheoLoaiPhuongTien = new System.Windows.Forms.ComboBox();
            this.cbxViPhamTheoDiaDiem = new System.Windows.Forms.ComboBox();
            this.cbxViPhamTheoLoaiPhuongTien = new System.Windows.Forms.ComboBox();
            this.cbxViPhamTheoLoiViPham = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanelTong = new System.Windows.Forms.TableLayoutPanel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.lblTieuDeLuuLuong = new System.Windows.Forms.Label();
            this.chartLuuLuongPhuongTien = new LiveCharts.WinForms.CartesianChart();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblTieuDeSoLuongVPLoiViPham = new System.Windows.Forms.Label();
            this.pieChartVPLoiViPham = new LiveCharts.WinForms.PieChart();
            this.label8 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblKhuonMatCB = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblTieuDeSoLuongVPDiaDiem = new System.Windows.Forms.Label();
            this.pieChartVPDiaDiem = new LiveCharts.WinForms.PieChart();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTieuDeSoLuongVPLoaiPhuongTien = new System.Windows.Forms.Label();
            this.pieChartVPLoaiPhuongTien = new LiveCharts.WinForms.PieChart();
            this.chartSoLuongPhuongTien = new LiveCharts.WinForms.CartesianChart();
            this.chartCanhBaoUnTac = new LiveCharts.WinForms.CartesianChart();
            this.label1 = new System.Windows.Forms.Label();
            this.panelTacVu = new System.Windows.Forms.Panel();
            this.btnGiamSatBienSoLuuThongTheoGio = new System.Windows.Forms.Button();
            this.btnBaoCaoThongKeBienSo = new System.Windows.Forms.Button();
            this.btnCanhBaoCacDiemPhatHienVPGT = new System.Windows.Forms.Button();
            this.btnCanhBaoUnTacHienTai = new System.Windows.Forms.Button();
            this.btnBaoCaoChiTietLuuLuong = new System.Windows.Forms.Button();
            this.btnBanDoCanhBaoLuuLuong = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.timkiemWorker = new System.ComponentModel.BackgroundWorker();
            this.timerLuuLuongTucThoi = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            this.tableLayoutPanelTong.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panelTacVu.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cbxLuuLuongTheoLoaiPhuongTien);
            this.panel1.Controls.Add(this.cbxViPhamTheoDiaDiem);
            this.panel1.Controls.Add(this.cbxViPhamTheoLoaiPhuongTien);
            this.panel1.Controls.Add(this.cbxViPhamTheoLoiViPham);
            this.panel1.Controls.Add(this.tableLayoutPanelTong);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.panelTacVu);
            this.panel1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(0, 1);
            this.panel1.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1924, 938);
            this.panel1.TabIndex = 56;
            // 
            // cbxLuuLuongTheoLoaiPhuongTien
            // 
            this.cbxLuuLuongTheoLoaiPhuongTien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.cbxLuuLuongTheoLoaiPhuongTien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLuuLuongTheoLoaiPhuongTien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbxLuuLuongTheoLoaiPhuongTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.cbxLuuLuongTheoLoaiPhuongTien.ForeColor = System.Drawing.Color.White;
            this.cbxLuuLuongTheoLoaiPhuongTien.FormattingEnabled = true;
            this.cbxLuuLuongTheoLoaiPhuongTien.Items.AddRange(new object[] {
            "Tất cả 10 vị trí"});
            this.cbxLuuLuongTheoLoaiPhuongTien.Location = new System.Drawing.Point(700, 45);
            this.cbxLuuLuongTheoLoaiPhuongTien.Name = "cbxLuuLuongTheoLoaiPhuongTien";
            this.cbxLuuLuongTheoLoaiPhuongTien.Size = new System.Drawing.Size(178, 28);
            this.cbxLuuLuongTheoLoaiPhuongTien.TabIndex = 288;
            this.cbxLuuLuongTheoLoaiPhuongTien.SelectedIndexChanged += new System.EventHandler(this.cbxLuuLuongTheoLoaiPhuongTien_SelectedIndexChanged);
            // 
            // cbxViPhamTheoDiaDiem
            // 
            this.cbxViPhamTheoDiaDiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.cbxViPhamTheoDiaDiem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxViPhamTheoDiaDiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbxViPhamTheoDiaDiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.cbxViPhamTheoDiaDiem.ForeColor = System.Drawing.Color.White;
            this.cbxViPhamTheoDiaDiem.FormattingEnabled = true;
            this.cbxViPhamTheoDiaDiem.Items.AddRange(new object[] {
            "Trong ngày",
            "07 ngày",
            "30 ngày"});
            this.cbxViPhamTheoDiaDiem.Location = new System.Drawing.Point(1806, 488);
            this.cbxViPhamTheoDiaDiem.Name = "cbxViPhamTheoDiaDiem";
            this.cbxViPhamTheoDiaDiem.Size = new System.Drawing.Size(115, 28);
            this.cbxViPhamTheoDiaDiem.TabIndex = 286;
            this.cbxViPhamTheoDiaDiem.SelectedIndexChanged += new System.EventHandler(this.cbxViPhamTheoDiaDiem_SelectedIndexChanged);
            // 
            // cbxViPhamTheoLoaiPhuongTien
            // 
            this.cbxViPhamTheoLoaiPhuongTien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.cbxViPhamTheoLoaiPhuongTien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxViPhamTheoLoaiPhuongTien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbxViPhamTheoLoaiPhuongTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.cbxViPhamTheoLoaiPhuongTien.ForeColor = System.Drawing.Color.White;
            this.cbxViPhamTheoLoaiPhuongTien.FormattingEnabled = true;
            this.cbxViPhamTheoLoaiPhuongTien.Items.AddRange(new object[] {
            "Trong ngày",
            "07 ngày",
            "30 ngày"});
            this.cbxViPhamTheoLoaiPhuongTien.Location = new System.Drawing.Point(766, 488);
            this.cbxViPhamTheoLoaiPhuongTien.Name = "cbxViPhamTheoLoaiPhuongTien";
            this.cbxViPhamTheoLoaiPhuongTien.Size = new System.Drawing.Size(115, 28);
            this.cbxViPhamTheoLoaiPhuongTien.TabIndex = 280;
            this.cbxViPhamTheoLoaiPhuongTien.SelectedIndexChanged += new System.EventHandler(this.cbxViPhamTheoLoaiPhuongTien_SelectedIndexChanged);
            // 
            // cbxViPhamTheoLoiViPham
            // 
            this.cbxViPhamTheoLoiViPham.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.cbxViPhamTheoLoiViPham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxViPhamTheoLoiViPham.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbxViPhamTheoLoiViPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.cbxViPhamTheoLoiViPham.ForeColor = System.Drawing.Color.White;
            this.cbxViPhamTheoLoiViPham.FormattingEnabled = true;
            this.cbxViPhamTheoLoiViPham.Items.AddRange(new object[] {
            "Trong ngày",
            "07 ngày",
            "30 ngày"});
            this.cbxViPhamTheoLoiViPham.Location = new System.Drawing.Point(1283, 488);
            this.cbxViPhamTheoLoiViPham.Name = "cbxViPhamTheoLoiViPham";
            this.cbxViPhamTheoLoiViPham.Size = new System.Drawing.Size(115, 28);
            this.cbxViPhamTheoLoiViPham.TabIndex = 287;
            this.cbxViPhamTheoLoiViPham.SelectedIndexChanged += new System.EventHandler(this.cbxViPhamTheoLoiViPham_SelectedIndexChanged);
            // 
            // tableLayoutPanelTong
            // 
            this.tableLayoutPanelTong.ColumnCount = 3;
            this.tableLayoutPanelTong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanelTong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tableLayoutPanelTong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tableLayoutPanelTong.Controls.Add(this.panel5, 0, 1);
            this.tableLayoutPanelTong.Controls.Add(this.panel3, 1, 3);
            this.tableLayoutPanelTong.Controls.Add(this.label8, 1, 0);
            this.tableLayoutPanelTong.Controls.Add(this.label3, 1, 2);
            this.tableLayoutPanelTong.Controls.Add(this.label4, 0, 2);
            this.tableLayoutPanelTong.Controls.Add(this.lblKhuonMatCB, 0, 0);
            this.tableLayoutPanelTong.Controls.Add(this.label5, 2, 0);
            this.tableLayoutPanelTong.Controls.Add(this.label12, 2, 2);
            this.tableLayoutPanelTong.Controls.Add(this.panel4, 2, 3);
            this.tableLayoutPanelTong.Controls.Add(this.panel2, 0, 3);
            this.tableLayoutPanelTong.Controls.Add(this.chartSoLuongPhuongTien, 2, 1);
            this.tableLayoutPanelTong.Controls.Add(this.chartCanhBaoUnTac, 1, 1);
            this.tableLayoutPanelTong.Location = new System.Drawing.Point(363, 46);
            this.tableLayoutPanelTong.Name = "tableLayoutPanelTong";
            this.tableLayoutPanelTong.RowCount = 4;
            this.tableLayoutPanelTong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanelTong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelTong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanelTong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelTong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanelTong.Size = new System.Drawing.Size(1557, 889);
            this.tableLayoutPanelTong.TabIndex = 266;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.lblTieuDeLuuLuong);
            this.panel5.Controls.Add(this.chartLuuLuongPhuongTien);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel5.Location = new System.Drawing.Point(3, 28);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(512, 413);
            this.panel5.TabIndex = 260;
            // 
            // lblTieuDeLuuLuong
            // 
            this.lblTieuDeLuuLuong.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblTieuDeLuuLuong.ForeColor = System.Drawing.Color.Black;
            this.lblTieuDeLuuLuong.Location = new System.Drawing.Point(3, 2);
            this.lblTieuDeLuuLuong.Name = "lblTieuDeLuuLuong";
            this.lblTieuDeLuuLuong.Size = new System.Drawing.Size(506, 35);
            this.lblTieuDeLuuLuong.TabIndex = 276;
            this.lblTieuDeLuuLuong.Text = "Giám sát lưu lượng theo loại phương tiện";
            // 
            // chartLuuLuongPhuongTien
            // 
            this.chartLuuLuongPhuongTien.Location = new System.Drawing.Point(7, 31);
            this.chartLuuLuongPhuongTien.Name = "chartLuuLuongPhuongTien";
            this.chartLuuLuongPhuongTien.Size = new System.Drawing.Size(502, 385);
            this.chartLuuLuongPhuongTien.TabIndex = 275;
            this.chartLuuLuongPhuongTien.Text = "cartesianChart2";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.lblTieuDeSoLuongVPLoiViPham);
            this.panel3.Controls.Add(this.pieChartVPLoiViPham);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(521, 472);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(513, 414);
            this.panel3.TabIndex = 288;
            // 
            // lblTieuDeSoLuongVPLoiViPham
            // 
            this.lblTieuDeSoLuongVPLoiViPham.AutoSize = true;
            this.lblTieuDeSoLuongVPLoiViPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDeSoLuongVPLoiViPham.Location = new System.Drawing.Point(3, 2);
            this.lblTieuDeSoLuongVPLoiViPham.Name = "lblTieuDeSoLuongVPLoiViPham";
            this.lblTieuDeSoLuongVPLoiViPham.Size = new System.Drawing.Size(95, 20);
            this.lblTieuDeSoLuongVPLoiViPham.TabIndex = 284;
            this.lblTieuDeSoLuongVPLoiViPham.Text = "Số liệu ngày";
            this.lblTieuDeSoLuongVPLoiViPham.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // pieChartVPLoiViPham
            // 
            this.pieChartVPLoiViPham.Location = new System.Drawing.Point(48, 45);
            this.pieChartVPLoiViPham.Name = "pieChartVPLoiViPham";
            this.pieChartVPLoiViPham.Size = new System.Drawing.Size(407, 309);
            this.pieChartVPLoiViPham.TabIndex = 282;
            this.pieChartVPLoiViPham.Text = "pieChart1";
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(521, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(513, 25);
            this.label8.TabIndex = 272;
            this.label8.Text = "Cảnh báo ùn tắc giao thông trong ngày";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(521, 444);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(513, 24);
            this.label3.TabIndex = 270;
            this.label3.Text = "Thống kê số lượng vi phạm theo lỗi vi phạm";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(3, 444);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(512, 24);
            this.label4.TabIndex = 268;
            this.label4.Text = "Thống kê số lượng vi phạm theo loại phương tiện";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKhuonMatCB
            // 
            this.lblKhuonMatCB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.lblKhuonMatCB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblKhuonMatCB.ForeColor = System.Drawing.Color.White;
            this.lblKhuonMatCB.Location = new System.Drawing.Point(3, 0);
            this.lblKhuonMatCB.Name = "lblKhuonMatCB";
            this.lblKhuonMatCB.Size = new System.Drawing.Size(512, 25);
            this.lblKhuonMatCB.TabIndex = 128;
            this.lblKhuonMatCB.Text = "Giám sát lưu lượng theo loại phương tiện";
            this.lblKhuonMatCB.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKhuonMatCB.DoubleClick += new System.EventHandler(this.lblKhuonMatCB_DoubleClick);
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(1040, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(512, 25);
            this.label5.TabIndex = 273;
            this.label5.Text = "Thống kê số lượng phương tiện lưu thông";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label12
            // 
            this.label12.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(1040, 444);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(514, 24);
            this.label12.TabIndex = 274;
            this.label12.Text = "          Thống kê số lượng vi phạm theo khu vực";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.lblTieuDeSoLuongVPDiaDiem);
            this.panel4.Controls.Add(this.pieChartVPDiaDiem);
            this.panel4.Location = new System.Drawing.Point(1040, 472);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(514, 414);
            this.panel4.TabIndex = 288;
            // 
            // lblTieuDeSoLuongVPDiaDiem
            // 
            this.lblTieuDeSoLuongVPDiaDiem.AutoSize = true;
            this.lblTieuDeSoLuongVPDiaDiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDeSoLuongVPDiaDiem.Location = new System.Drawing.Point(2, 1);
            this.lblTieuDeSoLuongVPDiaDiem.Name = "lblTieuDeSoLuongVPDiaDiem";
            this.lblTieuDeSoLuongVPDiaDiem.Size = new System.Drawing.Size(95, 20);
            this.lblTieuDeSoLuongVPDiaDiem.TabIndex = 285;
            this.lblTieuDeSoLuongVPDiaDiem.Text = "Số liệu ngày";
            this.lblTieuDeSoLuongVPDiaDiem.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // pieChartVPDiaDiem
            // 
            this.pieChartVPDiaDiem.Location = new System.Drawing.Point(53, 45);
            this.pieChartVPDiaDiem.Name = "pieChartVPDiaDiem";
            this.pieChartVPDiaDiem.Size = new System.Drawing.Size(407, 309);
            this.pieChartVPDiaDiem.TabIndex = 283;
            this.pieChartVPDiaDiem.Text = "pieChart2";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lblTieuDeSoLuongVPLoaiPhuongTien);
            this.panel2.Controls.Add(this.pieChartVPLoaiPhuongTien);
            this.panel2.Location = new System.Drawing.Point(3, 472);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(512, 414);
            this.panel2.TabIndex = 288;
            // 
            // lblTieuDeSoLuongVPLoaiPhuongTien
            // 
            this.lblTieuDeSoLuongVPLoaiPhuongTien.AutoSize = true;
            this.lblTieuDeSoLuongVPLoaiPhuongTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDeSoLuongVPLoaiPhuongTien.Location = new System.Drawing.Point(3, 1);
            this.lblTieuDeSoLuongVPLoaiPhuongTien.Name = "lblTieuDeSoLuongVPLoaiPhuongTien";
            this.lblTieuDeSoLuongVPLoaiPhuongTien.Size = new System.Drawing.Size(95, 20);
            this.lblTieuDeSoLuongVPLoaiPhuongTien.TabIndex = 283;
            this.lblTieuDeSoLuongVPLoaiPhuongTien.Text = "Số liệu ngày";
            this.lblTieuDeSoLuongVPLoaiPhuongTien.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // pieChartVPLoaiPhuongTien
            // 
            this.pieChartVPLoaiPhuongTien.Location = new System.Drawing.Point(46, 45);
            this.pieChartVPLoaiPhuongTien.Name = "pieChartVPLoaiPhuongTien";
            this.pieChartVPLoaiPhuongTien.Size = new System.Drawing.Size(407, 309);
            this.pieChartVPLoaiPhuongTien.TabIndex = 281;
            this.pieChartVPLoaiPhuongTien.Text = "pieChart";
            // 
            // chartSoLuongPhuongTien
            // 
            this.chartSoLuongPhuongTien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartSoLuongPhuongTien.Location = new System.Drawing.Point(1040, 28);
            this.chartSoLuongPhuongTien.Name = "chartSoLuongPhuongTien";
            this.chartSoLuongPhuongTien.Size = new System.Drawing.Size(514, 413);
            this.chartSoLuongPhuongTien.TabIndex = 276;
            this.chartSoLuongPhuongTien.Text = "cartesianChart3";
            // 
            // chartCanhBaoUnTac
            // 
            this.chartCanhBaoUnTac.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartCanhBaoUnTac.Location = new System.Drawing.Point(521, 28);
            this.chartCanhBaoUnTac.Name = "chartCanhBaoUnTac";
            this.chartCanhBaoUnTac.Size = new System.Drawing.Size(513, 413);
            this.chartCanhBaoUnTac.TabIndex = 277;
            this.chartCanhBaoUnTac.Text = "cartesianChart4";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(364, 4);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1556, 36);
            this.label1.TabIndex = 202;
            this.label1.Text = "BIỂU ĐỒ THỐNG KÊ TÌNH HÌNH GIAO THÔNG TRÊN ĐỊA BÀN";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelTacVu
            // 
            this.panelTacVu.BackColor = System.Drawing.Color.Transparent;
            this.panelTacVu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTacVu.Controls.Add(this.btnGiamSatBienSoLuuThongTheoGio);
            this.panelTacVu.Controls.Add(this.btnBaoCaoThongKeBienSo);
            this.panelTacVu.Controls.Add(this.btnCanhBaoCacDiemPhatHienVPGT);
            this.panelTacVu.Controls.Add(this.btnCanhBaoUnTacHienTai);
            this.panelTacVu.Controls.Add(this.btnBaoCaoChiTietLuuLuong);
            this.panelTacVu.Controls.Add(this.btnBanDoCanhBaoLuuLuong);
            this.panelTacVu.Controls.Add(this.label9);
            this.panelTacVu.Location = new System.Drawing.Point(3, 3);
            this.panelTacVu.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panelTacVu.Name = "panelTacVu";
            this.panelTacVu.Size = new System.Drawing.Size(353, 932);
            this.panelTacVu.TabIndex = 106;
            // 
            // btnGiamSatBienSoLuuThongTheoGio
            // 
            this.btnGiamSatBienSoLuuThongTheoGio.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGiamSatBienSoLuuThongTheoGio.Location = new System.Drawing.Point(8, 319);
            this.btnGiamSatBienSoLuuThongTheoGio.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnGiamSatBienSoLuuThongTheoGio.Name = "btnGiamSatBienSoLuuThongTheoGio";
            this.btnGiamSatBienSoLuuThongTheoGio.Size = new System.Drawing.Size(334, 45);
            this.btnGiamSatBienSoLuuThongTheoGio.TabIndex = 260;
            this.btnGiamSatBienSoLuuThongTheoGio.Text = "Giám sát biển số lưu thông theo giờ";
            this.btnGiamSatBienSoLuuThongTheoGio.UseVisualStyleBackColor = true;
            this.btnGiamSatBienSoLuuThongTheoGio.Click += new System.EventHandler(this.btnGiamSatBienSoLuuThongTheoGio_Click);
            // 
            // btnBaoCaoThongKeBienSo
            // 
            this.btnBaoCaoThongKeBienSo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBaoCaoThongKeBienSo.Location = new System.Drawing.Point(8, 266);
            this.btnBaoCaoThongKeBienSo.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnBaoCaoThongKeBienSo.Name = "btnBaoCaoThongKeBienSo";
            this.btnBaoCaoThongKeBienSo.Size = new System.Drawing.Size(334, 45);
            this.btnBaoCaoThongKeBienSo.TabIndex = 259;
            this.btnBaoCaoThongKeBienSo.Text = "Thống kê theo biển số lưu thông";
            this.btnBaoCaoThongKeBienSo.UseVisualStyleBackColor = true;
            this.btnBaoCaoThongKeBienSo.Click += new System.EventHandler(this.btnBaoCaoThongKeBienSo_Click);
            // 
            // btnCanhBaoCacDiemPhatHienVPGT
            // 
            this.btnCanhBaoCacDiemPhatHienVPGT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCanhBaoCacDiemPhatHienVPGT.Location = new System.Drawing.Point(8, 207);
            this.btnCanhBaoCacDiemPhatHienVPGT.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnCanhBaoCacDiemPhatHienVPGT.Name = "btnCanhBaoCacDiemPhatHienVPGT";
            this.btnCanhBaoCacDiemPhatHienVPGT.Size = new System.Drawing.Size(334, 51);
            this.btnCanhBaoCacDiemPhatHienVPGT.TabIndex = 258;
            this.btnCanhBaoCacDiemPhatHienVPGT.Text = "Cảnh báo các điểm phát hiện vi phạm giao thông";
            this.btnCanhBaoCacDiemPhatHienVPGT.UseVisualStyleBackColor = true;
            this.btnCanhBaoCacDiemPhatHienVPGT.Click += new System.EventHandler(this.btnCanhBaoCacDiemPhatHienVPGT_Click);
            // 
            // btnCanhBaoUnTacHienTai
            // 
            this.btnCanhBaoUnTacHienTai.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCanhBaoUnTacHienTai.Location = new System.Drawing.Point(8, 148);
            this.btnCanhBaoUnTacHienTai.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnCanhBaoUnTacHienTai.Name = "btnCanhBaoUnTacHienTai";
            this.btnCanhBaoUnTacHienTai.Size = new System.Drawing.Size(334, 51);
            this.btnCanhBaoUnTacHienTai.TabIndex = 257;
            this.btnCanhBaoUnTacHienTai.Text = "Cảnh báo ùn tắc và tắc đường tại thời điểm hiện tại";
            this.btnCanhBaoUnTacHienTai.UseVisualStyleBackColor = true;
            this.btnCanhBaoUnTacHienTai.Click += new System.EventHandler(this.btnCanhBaoUnTacHienTai_Click);
            // 
            // btnBaoCaoChiTietLuuLuong
            // 
            this.btnBaoCaoChiTietLuuLuong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBaoCaoChiTietLuuLuong.Location = new System.Drawing.Point(9, 95);
            this.btnBaoCaoChiTietLuuLuong.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnBaoCaoChiTietLuuLuong.Name = "btnBaoCaoChiTietLuuLuong";
            this.btnBaoCaoChiTietLuuLuong.Size = new System.Drawing.Size(334, 45);
            this.btnBaoCaoChiTietLuuLuong.TabIndex = 256;
            this.btnBaoCaoChiTietLuuLuong.Text = "Thống kê tình trạng lưu lượng tăng cao";
            this.btnBaoCaoChiTietLuuLuong.UseVisualStyleBackColor = true;
            this.btnBaoCaoChiTietLuuLuong.Click += new System.EventHandler(this.btnBaoCaoChiTietLuuLuong_Click);
            // 
            // btnBanDoCanhBaoLuuLuong
            // 
            this.btnBanDoCanhBaoLuuLuong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBanDoCanhBaoLuuLuong.Location = new System.Drawing.Point(9, 42);
            this.btnBanDoCanhBaoLuuLuong.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnBanDoCanhBaoLuuLuong.Name = "btnBanDoCanhBaoLuuLuong";
            this.btnBanDoCanhBaoLuuLuong.Size = new System.Drawing.Size(334, 45);
            this.btnBanDoCanhBaoLuuLuong.TabIndex = 255;
            this.btnBanDoCanhBaoLuuLuong.Text = "Bản đồ cảnh báo lưu lượng";
            this.btnBanDoCanhBaoLuuLuong.UseVisualStyleBackColor = true;
            this.btnBanDoCanhBaoLuuLuong.Click += new System.EventHandler(this.btnBanDoCanhBaoLuuLuong_Click);
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(68)))), ((int)(((byte)(141)))));
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(-1, 0);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(353, 36);
            this.label9.TabIndex = 104;
            this.label9.Text = "TÙY CHỌN BÁO CÁO";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // timkiemWorker
            // 
            this.timkiemWorker.WorkerReportsProgress = true;
            this.timkiemWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.timkiemWorker_DoWork);
            this.timkiemWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.timkiemWorker_RunWorkerCompleted);
            // 
            // timerLuuLuongTucThoi
            // 
            this.timerLuuLuongTucThoi.Interval = 60000;
            this.timerLuuLuongTucThoi.Tick += new System.EventHandler(this.timerLuuLuongTucThoi_Tick);
            // 
            // frmBaoCaoThongKeTinhHinhGiaoThong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(1924, 946);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBaoCaoThongKeTinhHinhGiaoThong";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo thống kê tình hình giao thông trên địa bàn";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmSummaryReports_FormClosing);
            this.Load += new System.EventHandler(this.frmRevenuesReports_Load);
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanelTong.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panelTacVu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panelTacVu;
        private System.Windows.Forms.Label label9;
        private System.ComponentModel.BackgroundWorker timkiemWorker;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnBaoCaoThongKeBienSo;
        private System.Windows.Forms.Button btnCanhBaoCacDiemPhatHienVPGT;
        private System.Windows.Forms.Button btnCanhBaoUnTacHienTai;
        private System.Windows.Forms.Button btnBaoCaoChiTietLuuLuong;
        private System.Windows.Forms.Button btnBanDoCanhBaoLuuLuong;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelTong;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblKhuonMatCB;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label12;
        private LiveCharts.WinForms.CartesianChart chartCanhBaoUnTac;
        private LiveCharts.WinForms.CartesianChart chartSoLuongPhuongTien;
        private LiveCharts.WinForms.CartesianChart chartLuuLuongPhuongTien;
        private System.Windows.Forms.ComboBox cbxViPhamTheoLoaiPhuongTien;
        private LiveCharts.WinForms.PieChart pieChartVPLoaiPhuongTien;
        private LiveCharts.WinForms.PieChart pieChartVPLoiViPham;
        private LiveCharts.WinForms.PieChart pieChartVPDiaDiem;
        private System.Windows.Forms.Label lblTieuDeSoLuongVPLoaiPhuongTien;
        private System.Windows.Forms.Label lblTieuDeSoLuongVPDiaDiem;
        private System.Windows.Forms.Label lblTieuDeSoLuongVPLoiViPham;
        private System.Windows.Forms.ComboBox cbxViPhamTheoLoiViPham;
        private System.Windows.Forms.ComboBox cbxViPhamTheoDiaDiem;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.ComboBox cbxLuuLuongTheoLoaiPhuongTien;
        private System.Windows.Forms.Timer timerLuuLuongTucThoi;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label lblTieuDeLuuLuong;
        private System.Windows.Forms.Button btnGiamSatBienSoLuuThongTheoGio;
    }
}