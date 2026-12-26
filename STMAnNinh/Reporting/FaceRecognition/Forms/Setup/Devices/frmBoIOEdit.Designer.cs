namespace STM_KhaiThac_AnNinh.Forms.Setup.Devices
{
    partial class frmBoIOEdit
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lineTieuDe = new System.Windows.Forms.Label();
            this.lineFooter = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblMau = new System.Windows.Forms.Label();
            this.cboMau = new System.Windows.Forms.ComboBox();
            this.lblMauGhiChu = new System.Windows.Forms.Label();
            this.lblKetNoi = new System.Windows.Forms.Label();
            this.rdoTcp = new System.Windows.Forms.RadioButton();
            this.rdoCom = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.numPort = new System.Windows.Forms.NumericUpDown();
            this.lblCom = new System.Windows.Forms.Label();
            this.cboCom = new System.Windows.Forms.ComboBox();
            this.lblBaud = new System.Windows.Forms.Label();
            this.cboBaud = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.numKenh = new System.Windows.Forms.NumericUpDown();
            this.lblKenhVaoGhiChu = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.numDoCount = new System.Windows.Forms.NumericUpDown();
            this.lblKenhRaGhiChu = new System.Windows.Forms.Label();
            this.chkNangCao = new System.Windows.Forms.CheckBox();
            this.grpNangCao = new System.Windows.Forms.GroupBox();
            this.lblNangCaoGhiChu = new System.Windows.Forms.Label();
            this.lblUnit = new System.Windows.Forms.Label();
            this.numUnit = new System.Windows.Forms.NumericUpDown();
            this.lblUnitGhiChu = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.numDiAddr = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.cboDiMode = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.numDoAddr = new System.Windows.Forms.NumericUpDown();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKenh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDoCount)).BeginInit();
            this.grpNangCao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUnit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDiAddr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDoAddr)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblTieuDe.Location = new System.Drawing.Point(16, 16);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(80, 17);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Thêm bộ IO";
            //
            // lineTieuDe
            //
            this.lineTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(222)))));
            this.lineTieuDe.Location = new System.Drawing.Point(110, 25);
            this.lineTieuDe.Name = "lineTieuDe";
            this.lineTieuDe.Size = new System.Drawing.Size(410, 1);
            this.lineTieuDe.TabIndex = 26;
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Tên";
            //
            // txtTen
            //
            this.txtTen.Location = new System.Drawing.Point(150, 55);
            this.txtTen.MaxLength = 200;
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(370, 22);
            this.txtTen.TabIndex = 2;
            //
            // lblMau
            //
            this.lblMau.AutoSize = true;
            this.lblMau.Location = new System.Drawing.Point(20, 92);
            this.lblMau.Name = "lblMau";
            this.lblMau.Size = new System.Drawing.Size(70, 16);
            this.lblMau.TabIndex = 3;
            this.lblMau.Text = "Loại bộ IO";
            //
            // cboMau: chọn model có sẵn (tự điền thông số) hoặc gõ tên model khác
            //
            this.cboMau.FormattingEnabled = true;
            this.cboMau.Location = new System.Drawing.Point(150, 89);
            this.cboMau.MaxLength = 100;
            this.cboMau.Name = "cboMau";
            this.cboMau.Size = new System.Drawing.Size(370, 24);
            this.cboMau.TabIndex = 4;
            this.cboMau.SelectionChangeCommitted += new System.EventHandler(this.cboMau_SelectionChangeCommitted);
            this.cboMau.Leave += new System.EventHandler(this.cboMau_Leave);
            //
            // lblMauGhiChu
            //
            this.lblMauGhiChu.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblMauGhiChu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.lblMauGhiChu.Location = new System.Drawing.Point(150, 116);
            this.lblMauGhiChu.Name = "lblMauGhiChu";
            this.lblMauGhiChu.Size = new System.Drawing.Size(370, 16);
            this.lblMauGhiChu.TabIndex = 5;
            this.lblMauGhiChu.Text = "Chọn đúng model ghi trên thiết bị, phần mềm tự điền các thông số";
            //
            // lblKetNoi
            //
            this.lblKetNoi.AutoSize = true;
            this.lblKetNoi.Location = new System.Drawing.Point(20, 141);
            this.lblKetNoi.Name = "lblKetNoi";
            this.lblKetNoi.Size = new System.Drawing.Size(50, 16);
            this.lblKetNoi.TabIndex = 6;
            this.lblKetNoi.Text = "Kết nối";
            //
            // rdoTcp
            //
            this.rdoTcp.AutoSize = true;
            this.rdoTcp.Checked = true;
            this.rdoTcp.Location = new System.Drawing.Point(150, 139);
            this.rdoTcp.Name = "rdoTcp";
            this.rdoTcp.Size = new System.Drawing.Size(150, 20);
            this.rdoTcp.TabIndex = 7;
            this.rdoTcp.TabStop = true;
            this.rdoTcp.Text = "Qua mạng (dây LAN)";
            this.rdoTcp.UseVisualStyleBackColor = true;
            this.rdoTcp.CheckedChanged += new System.EventHandler(this.rdoKetNoi_CheckedChanged);
            //
            // rdoCom
            //
            this.rdoCom.AutoSize = true;
            this.rdoCom.Location = new System.Drawing.Point(320, 139);
            this.rdoCom.Name = "rdoCom";
            this.rdoCom.Size = new System.Drawing.Size(175, 20);
            this.rdoCom.TabIndex = 8;
            this.rdoCom.Text = "Qua cổng COM (RS-485)";
            this.rdoCom.UseVisualStyleBackColor = true;
            this.rdoCom.CheckedChanged += new System.EventHandler(this.rdoKetNoi_CheckedChanged);
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 175);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(20, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "IP";
            //
            // txtIP
            //
            this.txtIP.Location = new System.Drawing.Point(150, 172);
            this.txtIP.MaxLength = 50;
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(220, 22);
            this.txtIP.TabIndex = 10;
            //
            // lblPort
            //
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(385, 175);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(39, 16);
            this.lblPort.TabIndex = 11;
            this.lblPort.Text = "Cổng";
            //
            // numPort
            //
            this.numPort.Location = new System.Drawing.Point(440, 172);
            this.numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            this.numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPort.Name = "numPort";
            this.numPort.Size = new System.Drawing.Size(80, 22);
            this.numPort.TabIndex = 12;
            this.numPort.Value = new decimal(new int[] { 502, 0, 0, 0 });
            //
            // lblCom
            //
            this.lblCom.AutoSize = true;
            this.lblCom.Location = new System.Drawing.Point(20, 175);
            this.lblCom.Name = "lblCom";
            this.lblCom.Size = new System.Drawing.Size(73, 16);
            this.lblCom.TabIndex = 13;
            this.lblCom.Text = "Cổng COM";
            this.lblCom.Visible = false;
            //
            // cboCom
            //
            this.cboCom.FormattingEnabled = true;
            this.cboCom.Location = new System.Drawing.Point(150, 171);
            this.cboCom.Name = "cboCom";
            this.cboCom.Size = new System.Drawing.Size(120, 24);
            this.cboCom.TabIndex = 14;
            this.cboCom.Visible = false;
            //
            // lblBaud
            //
            this.lblBaud.AutoSize = true;
            this.lblBaud.Location = new System.Drawing.Point(290, 175);
            this.lblBaud.Name = "lblBaud";
            this.lblBaud.Size = new System.Drawing.Size(50, 16);
            this.lblBaud.TabIndex = 15;
            this.lblBaud.Text = "Tốc độ";
            this.lblBaud.Visible = false;
            //
            // cboBaud
            //
            this.cboBaud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBaud.FormattingEnabled = true;
            this.cboBaud.Items.AddRange(new object[] { "1200", "2400", "4800", "9600", "19200", "38400", "57600", "115200" });
            this.cboBaud.Location = new System.Drawing.Point(360, 171);
            this.cboBaud.Name = "cboBaud";
            this.cboBaud.Size = new System.Drawing.Size(160, 24);
            this.cboBaud.TabIndex = 16;
            this.cboBaud.Visible = false;
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 209);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 16);
            this.label4.TabIndex = 17;
            this.label4.Text = "Số kênh vào";
            //
            // numKenh
            //
            this.numKenh.Location = new System.Drawing.Point(150, 206);
            this.numKenh.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
            this.numKenh.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numKenh.Name = "numKenh";
            this.numKenh.Size = new System.Drawing.Size(80, 22);
            this.numKenh.TabIndex = 18;
            this.numKenh.Value = new decimal(new int[] { 6, 0, 0, 0 });
            //
            // lblKenhVaoGhiChu
            //
            this.lblKenhVaoGhiChu.AutoSize = true;
            this.lblKenhVaoGhiChu.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblKenhVaoGhiChu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.lblKenhVaoGhiChu.Location = new System.Drawing.Point(240, 210);
            this.lblKenhVaoGhiChu.Name = "lblKenhVaoGhiChu";
            this.lblKenhVaoGhiChu.Size = new System.Drawing.Size(270, 13);
            this.lblKenhVaoGhiChu.TabIndex = 19;
            this.lblKenhVaoGhiChu.Text = "DI: nối cảm biến báo động (cửa tủ, khói, nhiệt...)";
            //
            // label8
            //
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(20, 243);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(70, 16);
            this.label8.TabIndex = 20;
            this.label8.Text = "Số kênh ra";
            //
            // numDoCount
            //
            this.numDoCount.Location = new System.Drawing.Point(150, 240);
            this.numDoCount.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
            this.numDoCount.Name = "numDoCount";
            this.numDoCount.Size = new System.Drawing.Size(80, 22);
            this.numDoCount.TabIndex = 21;
            this.numDoCount.Value = new decimal(new int[] { 6, 0, 0, 0 });
            //
            // lblKenhRaGhiChu
            //
            this.lblKenhRaGhiChu.AutoSize = true;
            this.lblKenhRaGhiChu.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblKenhRaGhiChu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.lblKenhRaGhiChu.Location = new System.Drawing.Point(240, 244);
            this.lblKenhRaGhiChu.Name = "lblKenhRaGhiChu";
            this.lblKenhRaGhiChu.Size = new System.Drawing.Size(250, 13);
            this.lblKenhRaGhiChu.TabIndex = 22;
            this.lblKenhRaGhiChu.Text = "DO / relay: nối loa, còi, đèn báo (DO0, DO1...)";
            //
            // chkNangCao
            //
            this.chkNangCao.AutoSize = true;
            this.chkNangCao.Location = new System.Drawing.Point(20, 276);
            this.chkNangCao.Name = "chkNangCao";
            this.chkNangCao.Size = new System.Drawing.Size(390, 20);
            this.chkNangCao.TabIndex = 23;
            this.chkNangCao.Text = "Thông số nâng cao (chỉ cần với bộ IO không có trong danh sách)";
            this.chkNangCao.UseVisualStyleBackColor = true;
            this.chkNangCao.CheckedChanged += new System.EventHandler(this.chkNangCao_CheckedChanged);
            //
            // grpNangCao: thông số Modbus, điền theo tài liệu của bộ IO
            //
            this.grpNangCao.Controls.Add(this.lblNangCaoGhiChu);
            this.grpNangCao.Controls.Add(this.lblUnit);
            this.grpNangCao.Controls.Add(this.numUnit);
            this.grpNangCao.Controls.Add(this.lblUnitGhiChu);
            this.grpNangCao.Controls.Add(this.label5);
            this.grpNangCao.Controls.Add(this.numDiAddr);
            this.grpNangCao.Controls.Add(this.label6);
            this.grpNangCao.Controls.Add(this.cboDiMode);
            this.grpNangCao.Controls.Add(this.label7);
            this.grpNangCao.Controls.Add(this.numDoAddr);
            this.grpNangCao.Location = new System.Drawing.Point(20, 302);
            this.grpNangCao.Name = "grpNangCao";
            this.grpNangCao.Size = new System.Drawing.Size(500, 140);
            this.grpNangCao.TabIndex = 24;
            this.grpNangCao.TabStop = false;
            this.grpNangCao.Text = "Thông số Modbus (xem bảng \"Modbus address\" trong tài liệu bộ IO)";
            this.grpNangCao.Visible = false;
            //
            // lblNangCaoGhiChu
            //
            this.lblNangCaoGhiChu.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblNangCaoGhiChu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.lblNangCaoGhiChu.Location = new System.Drawing.Point(12, 20);
            this.lblNangCaoGhiChu.Name = "lblNangCaoGhiChu";
            this.lblNangCaoGhiChu.Size = new System.Drawing.Size(480, 16);
            this.lblNangCaoGhiChu.TabIndex = 0;
            this.lblNangCaoGhiChu.Text = "Địa chỉ tính từ 1 như tài liệu ADAM (00001 = 1, 00017 = 17).";
            //
            // lblUnit
            //
            this.lblUnit.AutoSize = true;
            this.lblUnit.Location = new System.Drawing.Point(12, 44);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(97, 16);
            this.lblUnit.TabIndex = 1;
            this.lblUnit.Text = "Địa chỉ thiết bị";
            //
            // numUnit
            //
            this.numUnit.Location = new System.Drawing.Point(170, 41);
            this.numUnit.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numUnit.Name = "numUnit";
            this.numUnit.Size = new System.Drawing.Size(80, 22);
            this.numUnit.TabIndex = 2;
            //
            // lblUnitGhiChu
            //
            this.lblUnitGhiChu.AutoSize = true;
            this.lblUnitGhiChu.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblUnitGhiChu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.lblUnitGhiChu.Location = new System.Drawing.Point(260, 45);
            this.lblUnitGhiChu.Name = "lblUnitGhiChu";
            this.lblUnitGhiChu.Size = new System.Drawing.Size(220, 13);
            this.lblUnitGhiChu.TabIndex = 3;
            this.lblUnitGhiChu.Text = "Unit ID; để 0 nếu không rõ (qua mạng)";
            //
            // label5
            //
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 76);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(150, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "Địa chỉ kênh vào đầu tiên";
            //
            // numDiAddr
            //
            this.numDiAddr.Location = new System.Drawing.Point(170, 73);
            this.numDiAddr.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            this.numDiAddr.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numDiAddr.Name = "numDiAddr";
            this.numDiAddr.Size = new System.Drawing.Size(80, 22);
            this.numDiAddr.TabIndex = 5;
            this.numDiAddr.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // label6
            //
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(260, 76);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 16);
            this.label6.TabIndex = 6;
            this.label6.Text = "Đọc kiểu";
            //
            // cboDiMode
            //
            this.cboDiMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDiMode.FormattingEnabled = true;
            this.cboDiMode.Items.AddRange(new object[] { "Coil - FC01 (ADAM)", "Discrete input - FC02" });
            this.cboDiMode.Location = new System.Drawing.Point(330, 72);
            this.cboDiMode.Name = "cboDiMode";
            this.cboDiMode.Size = new System.Drawing.Size(160, 24);
            this.cboDiMode.TabIndex = 7;
            //
            // label7
            //
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 108);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(140, 16);
            this.label7.TabIndex = 8;
            this.label7.Text = "Địa chỉ kênh ra đầu tiên";
            //
            // numDoAddr
            //
            this.numDoAddr.Location = new System.Drawing.Point(170, 105);
            this.numDoAddr.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            this.numDoAddr.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numDoAddr.Name = "numDoAddr";
            this.numDoAddr.Size = new System.Drawing.Size(80, 22);
            this.numDoAddr.TabIndex = 9;
            this.numDoAddr.Value = new decimal(new int[] { 17, 0, 0, 0 });
            //
            // panelBottom
            //
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelBottom.Controls.Add(this.lineFooter);
            this.panelBottom.Controls.Add(this.lblLoi);
            this.panelBottom.Controls.Add(this.btnOK);
            this.panelBottom.Controls.Add(this.btnCancel);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 304);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(540, 90);
            this.panelBottom.TabIndex = 25;
            //
            // lineFooter
            //
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(222)))));
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(540, 1);
            this.lineFooter.TabIndex = 3;
            //
            // lblLoi
            //
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(43)))), ((int)(((byte)(28)))));
            this.lblLoi.Location = new System.Drawing.Point(20, 8);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(500, 36);
            this.lblLoi.TabIndex = 0;
            //
            // btnOK
            //
            this.btnOK.Location = new System.Drawing.Point(338, 52);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(88, 27);
            this.btnOK.TabIndex = 1;
            this.btnOK.Text = "Lưu";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(432, 52);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            //
            // frmBoIOEdit
            //
            this.AcceptButton = this.btnOK;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(540, 394);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.grpNangCao);
            this.Controls.Add(this.chkNangCao);
            this.Controls.Add(this.lblKenhRaGhiChu);
            this.Controls.Add(this.numDoCount);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblKenhVaoGhiChu);
            this.Controls.Add(this.numKenh);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cboBaud);
            this.Controls.Add(this.lblBaud);
            this.Controls.Add(this.cboCom);
            this.Controls.Add(this.lblCom);
            this.Controls.Add(this.numPort);
            this.Controls.Add(this.lblPort);
            this.Controls.Add(this.txtIP);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.rdoCom);
            this.Controls.Add(this.rdoTcp);
            this.Controls.Add(this.lblKetNoi);
            this.Controls.Add(this.lblMauGhiChu);
            this.Controls.Add(this.cboMau);
            this.Controls.Add(this.lblMau);
            this.Controls.Add(this.txtTen);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lineTieuDe);
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBoIOEdit";
            this.ShowInTaskbar = false;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bộ IO";
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKenh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDoCount)).EndInit();
            this.grpNangCao.ResumeLayout(false);
            this.grpNangCao.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUnit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDiAddr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDoAddr)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lineTieuDe;
        private System.Windows.Forms.Label lineFooter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblMau;
        private System.Windows.Forms.ComboBox cboMau;
        private System.Windows.Forms.Label lblMauGhiChu;
        private System.Windows.Forms.Label lblKetNoi;
        private System.Windows.Forms.RadioButton rdoTcp;
        private System.Windows.Forms.RadioButton rdoCom;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.NumericUpDown numPort;
        private System.Windows.Forms.Label lblCom;
        private System.Windows.Forms.ComboBox cboCom;
        private System.Windows.Forms.Label lblBaud;
        private System.Windows.Forms.ComboBox cboBaud;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numKenh;
        private System.Windows.Forms.Label lblKenhVaoGhiChu;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numDoCount;
        private System.Windows.Forms.Label lblKenhRaGhiChu;
        private System.Windows.Forms.CheckBox chkNangCao;
        private System.Windows.Forms.GroupBox grpNangCao;
        private System.Windows.Forms.Label lblNangCaoGhiChu;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.NumericUpDown numUnit;
        private System.Windows.Forms.Label lblUnitGhiChu;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numDiAddr;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cboDiMode;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numDoAddr;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}
