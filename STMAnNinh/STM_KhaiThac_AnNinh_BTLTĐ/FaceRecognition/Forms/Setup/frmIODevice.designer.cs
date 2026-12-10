using STM_KhaiThac_AnNinh.Controls;

namespace STM_KhaiThac_AnNinh.Forms.Setup
{
    partial class frmIODevice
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmIODevice));
            this.label1 = new System.Windows.Forms.Label();
            this.txtReaderName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.numDeviceID = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.cbxReaderType = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxCommType = new System.Windows.Forms.ComboBox();
            this.grxTCPIP = new System.Windows.Forms.GroupBox();
            this.txtPortNumber = new System.Windows.Forms.TextBox();
            this.txtIPAddress = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.grxSerial = new System.Windows.Forms.GroupBox();
            this.cbxBaudRate = new System.Windows.Forms.ComboBox();
            this.cbxCOM = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.cbxNormalState = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cbxDeviceModel = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this._MinButton = new STM_KhaiThac_AnNinh.Controls.ButtonZ();
            this._MaxButton = new STM_KhaiThac_AnNinh.Controls.MinMaxButton();
            this._CloseButton = new STM_KhaiThac_AnNinh.Controls.ButtonZ();
            ((System.ComponentModel.ISupportInitialize)(this.numDeviceID)).BeginInit();
            this.grxTCPIP.SuspendLayout();
            this.grxSerial.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tên thiết bị";
            // 
            // txtReaderName
            // 
            this.txtReaderName.Location = new System.Drawing.Point(127, 47);
            this.txtReaderName.MaxLength = 50;
            this.txtReaderName.Name = "txtReaderName";
            this.txtReaderName.Size = new System.Drawing.Size(298, 22);
            this.txtReaderName.TabIndex = 1;
            this.txtReaderName.TextChanged += new System.EventHandler(this.txtReaderName_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Device ID";
            // 
            // numDeviceID
            // 
            this.numDeviceID.Location = new System.Drawing.Point(127, 75);
            this.numDeviceID.Maximum = new decimal(new int[] {
            254,
            0,
            0,
            0});
            this.numDeviceID.Name = "numDeviceID";
            this.numDeviceID.Size = new System.Drawing.Size(120, 22);
            this.numDeviceID.TabIndex = 3;
            this.numDeviceID.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 106);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Loại thiết bị";
            // 
            // cbxReaderType
            // 
            this.cbxReaderType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxReaderType.FormattingEnabled = true;
            this.cbxReaderType.Items.AddRange(new object[] {
            "ADAM60XX",
            "ADAM50XX",
            "ADAM40XX",
            "INGRESSUS",
            "TSA"});
            this.cbxReaderType.Location = new System.Drawing.Point(127, 103);
            this.cbxReaderType.Name = "cbxReaderType";
            this.cbxReaderType.Size = new System.Drawing.Size(120, 24);
            this.cbxReaderType.TabIndex = 5;
            this.cbxReaderType.SelectedIndexChanged += new System.EventHandler(this.cbxReaderType_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 168);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(108, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "Kiểu truyền thông";
            // 
            // cbxCommType
            // 
            this.cbxCommType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCommType.FormattingEnabled = true;
            this.cbxCommType.Items.AddRange(new object[] {
            "Serial",
            "TCP/IP"});
            this.cbxCommType.Location = new System.Drawing.Point(127, 165);
            this.cbxCommType.Name = "cbxCommType";
            this.cbxCommType.Size = new System.Drawing.Size(120, 24);
            this.cbxCommType.TabIndex = 7;
            this.cbxCommType.SelectedIndexChanged += new System.EventHandler(this.cbxCommType_SelectedIndexChanged);
            // 
            // grxTCPIP
            // 
            this.grxTCPIP.Controls.Add(this.txtPortNumber);
            this.grxTCPIP.Controls.Add(this.txtIPAddress);
            this.grxTCPIP.Controls.Add(this.label5);
            this.grxTCPIP.Controls.Add(this.label6);
            this.grxTCPIP.Enabled = false;
            this.grxTCPIP.Location = new System.Drawing.Point(224, 195);
            this.grxTCPIP.Name = "grxTCPIP";
            this.grxTCPIP.Size = new System.Drawing.Size(201, 80);
            this.grxTCPIP.TabIndex = 8;
            this.grxTCPIP.TabStop = false;
            this.grxTCPIP.Text = "TCP / IP";
            // 
            // txtPortNumber
            // 
            this.txtPortNumber.Location = new System.Drawing.Point(49, 47);
            this.txtPortNumber.MaxLength = 5;
            this.txtPortNumber.Name = "txtPortNumber";
            this.txtPortNumber.Size = new System.Drawing.Size(50, 22);
            this.txtPortNumber.TabIndex = 3;
            this.txtPortNumber.Text = "502";
            this.txtPortNumber.TextChanged += new System.EventHandler(this.txtReaderName_TextChanged);
            this.txtPortNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPortNumber_KeyPress);
            // 
            // txtIPAddress
            // 
            this.txtIPAddress.Location = new System.Drawing.Point(49, 21);
            this.txtIPAddress.MaxLength = 255;
            this.txtIPAddress.Name = "txtIPAddress";
            this.txtIPAddress.Size = new System.Drawing.Size(136, 22);
            this.txtIPAddress.TabIndex = 1;
            this.txtIPAddress.Text = "192.168.10.13";
            this.txtIPAddress.TextChanged += new System.EventHandler(this.txtReaderName_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(7, 50);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(39, 16);
            this.label5.TabIndex = 2;
            this.label5.Text = "Cổng";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(7, 23);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(19, 16);
            this.label6.TabIndex = 0;
            this.label6.Text = "IP";
            // 
            // grxSerial
            // 
            this.grxSerial.Controls.Add(this.cbxBaudRate);
            this.grxSerial.Controls.Add(this.cbxCOM);
            this.grxSerial.Controls.Add(this.label7);
            this.grxSerial.Controls.Add(this.label8);
            this.grxSerial.Enabled = false;
            this.grxSerial.Location = new System.Drawing.Point(15, 195);
            this.grxSerial.Name = "grxSerial";
            this.grxSerial.Size = new System.Drawing.Size(201, 80);
            this.grxSerial.TabIndex = 9;
            this.grxSerial.TabStop = false;
            this.grxSerial.Text = "Serial";
            // 
            // cbxBaudRate
            // 
            this.cbxBaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxBaudRate.FormattingEnabled = true;
            this.cbxBaudRate.Items.AddRange(new object[] {
            "2400",
            "4800",
            "9600",
            "19200",
            "38400",
            "57600",
            "115200"});
            this.cbxBaudRate.Location = new System.Drawing.Point(112, 45);
            this.cbxBaudRate.Name = "cbxBaudRate";
            this.cbxBaudRate.Size = new System.Drawing.Size(71, 24);
            this.cbxBaudRate.TabIndex = 3;
            this.cbxBaudRate.SelectedIndexChanged += new System.EventHandler(this.txtReaderName_TextChanged);
            // 
            // cbxCOM
            // 
            this.cbxCOM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCOM.FormattingEnabled = true;
            this.cbxCOM.Items.AddRange(new object[] {
            "COM1",
            "COM2",
            "COM3",
            "COM4",
            "COM5",
            "COM6",
            "COM7",
            "COM8",
            "COM9",
            "COM10",
            "COM11",
            "COM12",
            "COM13",
            "CPM14",
            "COM15",
            "COM16",
            "COM17",
            "COM18",
            "COM19",
            "COM20",
            "COM21",
            "COM22",
            "COM23",
            "COM24",
            "COM25",
            "COM26",
            "COM27",
            "COM28",
            "COM29",
            "COM30",
            "COM31",
            "COM32",
            "COM33",
            "COM34",
            "COM35",
            "COM36",
            "COM37",
            "COM38",
            "COM39",
            "COM40",
            "COM41",
            "COM42",
            "COM43",
            "COM44",
            "COM45",
            "COM46",
            "COM47",
            "COM48",
            "COM49",
            "COM50",
            "COM51",
            "COM52",
            "COM53",
            "COM54",
            "COM55",
            "COM56",
            "COM57",
            "COM58",
            "COM59",
            "COM60",
            "COM61",
            "COM62",
            "COM63",
            "COM64",
            "COM65",
            "COM66",
            "COM67",
            "COM68",
            "COM69",
            "COM70",
            "COM71",
            "COM72",
            "COM73",
            "COM74",
            "COM75",
            "COM76",
            "COM77",
            "COM78",
            "COM79",
            "COM80",
            "COM80",
            "COM82",
            "COM82",
            "COM84",
            "COM85",
            "COM86",
            "COM87",
            "COM88",
            "COM89",
            "COM90",
            "COM91",
            "COM92",
            "COM93",
            "COM94",
            "COM94",
            "COM96",
            "COM96",
            "COM98",
            "COM99"});
            this.cbxCOM.Location = new System.Drawing.Point(112, 18);
            this.cbxCOM.Name = "cbxCOM";
            this.cbxCOM.Size = new System.Drawing.Size(71, 24);
            this.cbxCOM.TabIndex = 1;
            this.cbxCOM.SelectedIndexChanged += new System.EventHandler(this.txtReaderName_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(6, 50);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 16);
            this.label7.TabIndex = 2;
            this.label7.Text = "Tốc độ Baud";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label8.Location = new System.Drawing.Point(6, 23);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(72, 16);
            this.label8.TabIndex = 0;
            this.label8.Text = "Cổng COM";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(14, 335);
            this.txtDescription.MaxLength = 255;
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(410, 40);
            this.txtDescription.TabIndex = 14;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label9.Location = new System.Drawing.Point(12, 316);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(51, 16);
            this.label9.TabIndex = 13;
            this.label9.Text = "Ghi chú";
            // 
            // btnOK
            // 
            this.btnOK.Enabled = false;
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnOK.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnOK.Location = new System.Drawing.Point(239, 11);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(88, 27);
            this.btnOK.TabIndex = 15;
            this.btnOK.Text = "Lưu";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnCancel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnCancel.Location = new System.Drawing.Point(335, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            this.btnCancel.TabIndex = 16;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // cbxNormalState
            // 
            this.cbxNormalState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxNormalState.FormattingEnabled = true;
            this.cbxNormalState.Items.AddRange(new object[] {
            "OPEN",
            "CLOSE"});
            this.cbxNormalState.Location = new System.Drawing.Point(160, 284);
            this.cbxNormalState.Margin = new System.Windows.Forms.Padding(4);
            this.cbxNormalState.Name = "cbxNormalState";
            this.cbxNormalState.Size = new System.Drawing.Size(72, 24);
            this.cbxNormalState.TabIndex = 117;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(12, 287);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(138, 16);
            this.label11.TabIndex = 116;
            this.label11.Text = "Trạng thái bình thường";
            // 
            // cbxDeviceModel
            // 
            this.cbxDeviceModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxDeviceModel.FormattingEnabled = true;
            this.cbxDeviceModel.Items.AddRange(new object[] {
            "ADAM60XX",
            "ADAM50XX",
            "ADAM40XX"});
            this.cbxDeviceModel.Location = new System.Drawing.Point(127, 134);
            this.cbxDeviceModel.Margin = new System.Windows.Forms.Padding(4);
            this.cbxDeviceModel.Name = "cbxDeviceModel";
            this.cbxDeviceModel.Size = new System.Drawing.Size(120, 24);
            this.cbxDeviceModel.TabIndex = 119;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(13, 137);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(54, 16);
            this.label12.TabIndex = 118;
            this.label12.Text = "Mã hiệu";
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(437, 35);
            this.lblTieuDe.TabIndex = 280;
            this.lblTieuDe.Text = "IO DEVICE";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txtReaderName);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.numDeviceID);
            this.panel1.Controls.Add(this.cbxDeviceModel);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.cbxReaderType);
            this.panel1.Controls.Add(this.cbxNormalState);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label11);
            this.panel1.Controls.Add(this.cbxCommType);
            this.panel1.Controls.Add(this.grxTCPIP);
            this.panel1.Controls.Add(this.grxSerial);
            this.panel1.Controls.Add(this.txtDescription);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(437, 390);
            this.panel1.TabIndex = 284;
            // 
            // _MinButton
            // 
            this._MinButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._MinButton.BZBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this._MinButton.DisplayText = "_";
            this._MinButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._MinButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 20.25F, System.Drawing.FontStyle.Bold);
            this._MinButton.ForeColor = System.Drawing.Color.White;
            this._MinButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this._MinButton.Location = new System.Drawing.Point(328, 6);
            this._MinButton.MouseClickColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._MinButton.MouseHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(80)))), ((int)(((byte)(180)))));
            this._MinButton.Name = "_MinButton";
            this._MinButton.Size = new System.Drawing.Size(35, 25);
            this._MinButton.TabIndex = 283;
            this._MinButton.Text = "_";
            this._MinButton.TextLocation_X = 6;
            this._MinButton.TextLocation_Y = -20;
            this._MinButton.UseVisualStyleBackColor = true;
            // 
            // _MaxButton
            // 
            this._MaxButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._MaxButton.BZBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this._MaxButton.CFormState = STM_KhaiThac_AnNinh.Controls.MinMaxButton.CustomFormState.Normal;
            this._MaxButton.DisplayText = "_";
            this._MaxButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Yellow;
            this._MaxButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this._MaxButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._MaxButton.ForeColor = System.Drawing.Color.White;
            this._MaxButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this._MaxButton.Location = new System.Drawing.Point(367, 6);
            this._MaxButton.MouseClickColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(20)))), ((int)(((byte)(60)))));
            this._MaxButton.MouseHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(80)))), ((int)(((byte)(180)))));
            this._MaxButton.Name = "_MaxButton";
            this._MaxButton.Size = new System.Drawing.Size(35, 25);
            this._MaxButton.TabIndex = 282;
            this._MaxButton.Text = "minMaxButton1";
            this._MaxButton.TextLocation_X = 11;
            this._MaxButton.TextLocation_Y = 8;
            this._MaxButton.UseVisualStyleBackColor = true;
            // 
            // _CloseButton
            // 
            this._CloseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._CloseButton.BZBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this._CloseButton.DisplayText = "X";
            this._CloseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._CloseButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 11.25F, System.Drawing.FontStyle.Bold);
            this._CloseButton.ForeColor = System.Drawing.Color.White;
            this._CloseButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this._CloseButton.Location = new System.Drawing.Point(402, 6);
            this._CloseButton.MouseClickColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._CloseButton.MouseHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(80)))), ((int)(((byte)(180)))));
            this._CloseButton.Name = "_CloseButton";
            this._CloseButton.Size = new System.Drawing.Size(35, 25);
            this._CloseButton.TabIndex = 281;
            this._CloseButton.Text = "X";
            this._CloseButton.TextLocation_X = 10;
            this._CloseButton.TextLocation_Y = 4;
            this._CloseButton.UseVisualStyleBackColor = true;
            // 
            // panelFooter: dải nút xám nhạt, nút căn phải (giống form Tài khoản)
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(437, 1);
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(437, 48);
            this.btnOK.Location = new System.Drawing.Point(239, 11);   // đặt sau khi dải chân đã đủ rộng (nút neo phải)
            this.btnCancel.Location = new System.Drawing.Point(335, 11);
            // 
            // frmIODevice            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(437, 473);
            this.Controls.Add(this._MinButton);
            this.Controls.Add(this._MaxButton);
            this.Controls.Add(this._CloseButton);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmIODevice";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IO Device";
            this.Load += new System.EventHandler(this.frmReader_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numDeviceID)).EndInit();
            this.grxTCPIP.ResumeLayout(false);
            this.grxTCPIP.PerformLayout();
            this.grxSerial.ResumeLayout(false);
            this.grxSerial.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtReaderName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numDeviceID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbxReaderType;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbxCommType;
        private System.Windows.Forms.GroupBox grxTCPIP;
        private System.Windows.Forms.TextBox txtPortNumber;
        private System.Windows.Forms.TextBox txtIPAddress;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox grxSerial;
        private System.Windows.Forms.ComboBox cbxBaudRate;
        private System.Windows.Forms.ComboBox cbxCOM;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ComboBox cbxNormalState;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cbxDeviceModel;
        private System.Windows.Forms.Label label12;
        private ButtonZ _MinButton;
        private MinMaxButton _MaxButton;
        private ButtonZ _CloseButton;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
    }
}