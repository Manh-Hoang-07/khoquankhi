namespace STM_AnNinh.Forms.Setup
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
            this.btnCancel = new System.Windows.Forms.Button();
            this.cbxNormalState = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cbxDeviceModel = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numDeviceID)).BeginInit();
            this.grxTCPIP.SuspendLayout();
            this.grxSerial.SuspendLayout();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            this.label1.Location = new System.Drawing.Point(44, 24);
            // 
            // txtReaderName
            // 
            resources.ApplyResources(this.txtReaderName, "txtReaderName");
            this.txtReaderName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReaderName.Name = "txtReaderName";
            this.txtReaderName.AutoSize = false;
            this.txtReaderName.Size = new System.Drawing.Size(480, 25);
            this.txtReaderName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtReaderName.Location = new System.Drawing.Point(92, 22);
            this.txtReaderName.TextChanged += new System.EventHandler(this.txtReaderName_TextChanged);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // numDeviceID
            // 
            resources.ApplyResources(this.numDeviceID, "numDeviceID");
            this.numDeviceID.Maximum = new decimal(new int[] {
            254,
            0,
            0,
            0});
            this.numDeviceID.Name = "numDeviceID";
            this.numDeviceID.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.numDeviceID.Size = new System.Drawing.Size(105, 24);
            this.numDeviceID.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            this.label3.Location = new System.Drawing.Point(211, 53);
            // 
            // cbxReaderType
            // 
            resources.ApplyResources(this.cbxReaderType, "cbxReaderType");
            this.cbxReaderType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxReaderType.FormattingEnabled = true;
            this.cbxReaderType.Items.AddRange(new object[] {
            resources.GetString("cbxReaderType.Items"),
            resources.GetString("cbxReaderType.Items1"),
            resources.GetString("cbxReaderType.Items2"),
            resources.GetString("cbxReaderType.Items3"),
            resources.GetString("cbxReaderType.Items4")});
            this.cbxReaderType.Name = "cbxReaderType";
            this.cbxReaderType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxReaderType.Location = new System.Drawing.Point(260, 51);
            this.cbxReaderType.Size = new System.Drawing.Size(120, 25);
            this.cbxReaderType.SelectedIndexChanged += new System.EventHandler(this.cbxReaderType_SelectedIndexChanged);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            this.label4.Location = new System.Drawing.Point(31, 79);
            // 
            // cbxCommType
            // 
            resources.ApplyResources(this.cbxCommType, "cbxCommType");
            this.cbxCommType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCommType.FormattingEnabled = true;
            this.cbxCommType.Items.AddRange(new object[] {
            resources.GetString("cbxCommType.Items"),
            resources.GetString("cbxCommType.Items1")});
            this.cbxCommType.Name = "cbxCommType";
            this.cbxCommType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxCommType.Location = new System.Drawing.Point(92, 77);
            this.cbxCommType.Size = new System.Drawing.Size(288, 25);
            this.cbxCommType.SelectedIndexChanged += new System.EventHandler(this.cbxCommType_SelectedIndexChanged);
            // 
            // grxTCPIP
            // 
            resources.ApplyResources(this.grxTCPIP, "grxTCPIP");
            this.grxTCPIP.Controls.Add(this.txtPortNumber);
            this.grxTCPIP.Controls.Add(this.txtIPAddress);
            this.grxTCPIP.Controls.Add(this.label5);
            this.grxTCPIP.Controls.Add(this.label6);
            this.grxTCPIP.Name = "grxTCPIP";
            this.grxTCPIP.TabStop = false;
            // 
            // txtPortNumber
            // 
            resources.ApplyResources(this.txtPortNumber, "txtPortNumber");
            this.txtPortNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPortNumber.Name = "txtPortNumber";
            this.txtPortNumber.AutoSize = false;
            this.txtPortNumber.Size = new System.Drawing.Size(50, 25);
            this.txtPortNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPortNumber.Location = new System.Drawing.Point(49, 46);
            this.txtPortNumber.TextChanged += new System.EventHandler(this.txtReaderName_TextChanged);
            this.txtPortNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPortNumber_KeyPress);
            // 
            // txtIPAddress
            // 
            resources.ApplyResources(this.txtIPAddress, "txtIPAddress");
            this.txtIPAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIPAddress.Name = "txtIPAddress";
            this.txtIPAddress.AutoSize = false;
            this.txtIPAddress.Size = new System.Drawing.Size(177, 25);
            this.txtIPAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtIPAddress.Location = new System.Drawing.Point(49, 20);
            this.txtIPAddress.TextChanged += new System.EventHandler(this.txtReaderName_TextChanged);
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            this.label5.Location = new System.Drawing.Point(7, 48);
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            this.label6.Location = new System.Drawing.Point(19, 22);
            // 
            // grxSerial
            // 
            resources.ApplyResources(this.grxSerial, "grxSerial");
            this.grxSerial.Controls.Add(this.cbxBaudRate);
            this.grxSerial.Controls.Add(this.cbxCOM);
            this.grxSerial.Controls.Add(this.label7);
            this.grxSerial.Controls.Add(this.label8);
            this.grxSerial.Name = "grxSerial";
            this.grxSerial.TabStop = false;
            // 
            // cbxBaudRate
            // 
            resources.ApplyResources(this.cbxBaudRate, "cbxBaudRate");
            this.cbxBaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxBaudRate.FormattingEnabled = true;
            this.cbxBaudRate.Items.AddRange(new object[] {
            resources.GetString("cbxBaudRate.Items"),
            resources.GetString("cbxBaudRate.Items1"),
            resources.GetString("cbxBaudRate.Items2"),
            resources.GetString("cbxBaudRate.Items3"),
            resources.GetString("cbxBaudRate.Items4"),
            resources.GetString("cbxBaudRate.Items5"),
            resources.GetString("cbxBaudRate.Items6")});
            this.cbxBaudRate.Name = "cbxBaudRate";
            this.cbxBaudRate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxBaudRate.Location = new System.Drawing.Point(90, 43);
            this.cbxBaudRate.Size = new System.Drawing.Size(134, 25);
            this.cbxBaudRate.SelectedIndexChanged += new System.EventHandler(this.txtReaderName_TextChanged);
            // 
            // cbxCOM
            // 
            resources.ApplyResources(this.cbxCOM, "cbxCOM");
            this.cbxCOM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCOM.FormattingEnabled = true;
            this.cbxCOM.Items.AddRange(new object[] {
            resources.GetString("cbxCOM.Items"),
            resources.GetString("cbxCOM.Items1"),
            resources.GetString("cbxCOM.Items2"),
            resources.GetString("cbxCOM.Items3"),
            resources.GetString("cbxCOM.Items4"),
            resources.GetString("cbxCOM.Items5"),
            resources.GetString("cbxCOM.Items6"),
            resources.GetString("cbxCOM.Items7"),
            resources.GetString("cbxCOM.Items8"),
            resources.GetString("cbxCOM.Items9"),
            resources.GetString("cbxCOM.Items10"),
            resources.GetString("cbxCOM.Items11"),
            resources.GetString("cbxCOM.Items12"),
            resources.GetString("cbxCOM.Items13"),
            resources.GetString("cbxCOM.Items14"),
            resources.GetString("cbxCOM.Items15"),
            resources.GetString("cbxCOM.Items16"),
            resources.GetString("cbxCOM.Items17"),
            resources.GetString("cbxCOM.Items18"),
            resources.GetString("cbxCOM.Items19"),
            resources.GetString("cbxCOM.Items20"),
            resources.GetString("cbxCOM.Items21"),
            resources.GetString("cbxCOM.Items22"),
            resources.GetString("cbxCOM.Items23"),
            resources.GetString("cbxCOM.Items24"),
            resources.GetString("cbxCOM.Items25"),
            resources.GetString("cbxCOM.Items26"),
            resources.GetString("cbxCOM.Items27"),
            resources.GetString("cbxCOM.Items28"),
            resources.GetString("cbxCOM.Items29"),
            resources.GetString("cbxCOM.Items30"),
            resources.GetString("cbxCOM.Items31"),
            resources.GetString("cbxCOM.Items32"),
            resources.GetString("cbxCOM.Items33"),
            resources.GetString("cbxCOM.Items34"),
            resources.GetString("cbxCOM.Items35"),
            resources.GetString("cbxCOM.Items36"),
            resources.GetString("cbxCOM.Items37"),
            resources.GetString("cbxCOM.Items38"),
            resources.GetString("cbxCOM.Items39"),
            resources.GetString("cbxCOM.Items40"),
            resources.GetString("cbxCOM.Items41"),
            resources.GetString("cbxCOM.Items42"),
            resources.GetString("cbxCOM.Items43"),
            resources.GetString("cbxCOM.Items44"),
            resources.GetString("cbxCOM.Items45"),
            resources.GetString("cbxCOM.Items46"),
            resources.GetString("cbxCOM.Items47"),
            resources.GetString("cbxCOM.Items48"),
            resources.GetString("cbxCOM.Items49"),
            resources.GetString("cbxCOM.Items50"),
            resources.GetString("cbxCOM.Items51"),
            resources.GetString("cbxCOM.Items52"),
            resources.GetString("cbxCOM.Items53"),
            resources.GetString("cbxCOM.Items54"),
            resources.GetString("cbxCOM.Items55"),
            resources.GetString("cbxCOM.Items56"),
            resources.GetString("cbxCOM.Items57"),
            resources.GetString("cbxCOM.Items58"),
            resources.GetString("cbxCOM.Items59"),
            resources.GetString("cbxCOM.Items60"),
            resources.GetString("cbxCOM.Items61"),
            resources.GetString("cbxCOM.Items62"),
            resources.GetString("cbxCOM.Items63"),
            resources.GetString("cbxCOM.Items64"),
            resources.GetString("cbxCOM.Items65"),
            resources.GetString("cbxCOM.Items66"),
            resources.GetString("cbxCOM.Items67"),
            resources.GetString("cbxCOM.Items68"),
            resources.GetString("cbxCOM.Items69"),
            resources.GetString("cbxCOM.Items70"),
            resources.GetString("cbxCOM.Items71"),
            resources.GetString("cbxCOM.Items72"),
            resources.GetString("cbxCOM.Items73"),
            resources.GetString("cbxCOM.Items74"),
            resources.GetString("cbxCOM.Items75"),
            resources.GetString("cbxCOM.Items76"),
            resources.GetString("cbxCOM.Items77"),
            resources.GetString("cbxCOM.Items78"),
            resources.GetString("cbxCOM.Items79"),
            resources.GetString("cbxCOM.Items80"),
            resources.GetString("cbxCOM.Items81"),
            resources.GetString("cbxCOM.Items82"),
            resources.GetString("cbxCOM.Items83"),
            resources.GetString("cbxCOM.Items84"),
            resources.GetString("cbxCOM.Items85"),
            resources.GetString("cbxCOM.Items86"),
            resources.GetString("cbxCOM.Items87"),
            resources.GetString("cbxCOM.Items88"),
            resources.GetString("cbxCOM.Items89"),
            resources.GetString("cbxCOM.Items90"),
            resources.GetString("cbxCOM.Items91"),
            resources.GetString("cbxCOM.Items92"),
            resources.GetString("cbxCOM.Items93"),
            resources.GetString("cbxCOM.Items94"),
            resources.GetString("cbxCOM.Items95"),
            resources.GetString("cbxCOM.Items96"),
            resources.GetString("cbxCOM.Items97"),
            resources.GetString("cbxCOM.Items98")});
            this.cbxCOM.Name = "cbxCOM";
            this.cbxCOM.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxCOM.Location = new System.Drawing.Point(90, 16);
            this.cbxCOM.Size = new System.Drawing.Size(134, 25);
            this.cbxCOM.SelectedIndexChanged += new System.EventHandler(this.txtReaderName_TextChanged);
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            this.label7.Location = new System.Drawing.Point(19, 45);
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            this.label8.Location = new System.Drawing.Point(6, 18);
            // 
            // txtDescription
            // 
            resources.ApplyResources(this.txtDescription, "txtDescription");
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescription.Name = "txtDescription";
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.Name = "btnOK";
            this.btnOK.Image = null;
            this.btnOK.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnOK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnOK.Location = new System.Drawing.Point(386, 11);
            this.btnOK.Size = new System.Drawing.Size(88, 27);
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Image = null;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnCancel.Location = new System.Drawing.Point(480, 11);
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // cbxNormalState
            // 
            resources.ApplyResources(this.cbxNormalState, "cbxNormalState");
            this.cbxNormalState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxNormalState.FormattingEnabled = true;
            this.cbxNormalState.Items.AddRange(new object[] {
            resources.GetString("cbxNormalState.Items"),
            resources.GetString("cbxNormalState.Items1")});
            this.cbxNormalState.Name = "cbxNormalState";
            this.cbxNormalState.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxNormalState.Location = new System.Drawing.Point(92, 208);
            this.cbxNormalState.Size = new System.Drawing.Size(72, 25);
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.Name = "label11";
            this.label11.Location = new System.Drawing.Point(5, 210);
            // 
            // cbxDeviceModel
            // 
            resources.ApplyResources(this.cbxDeviceModel, "cbxDeviceModel");
            this.cbxDeviceModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxDeviceModel.FormattingEnabled = true;
            this.cbxDeviceModel.Items.AddRange(new object[] {
            resources.GetString("cbxDeviceModel.Items"),
            resources.GetString("cbxDeviceModel.Items1"),
            resources.GetString("cbxDeviceModel.Items2")});
            this.cbxDeviceModel.Name = "cbxDeviceModel";
            this.cbxDeviceModel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxDeviceModel.Location = new System.Drawing.Point(452, 51);
            this.cbxDeviceModel.Size = new System.Drawing.Size(120, 25);
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.label12.Name = "label12";
            this.label12.Location = new System.Drawing.Point(391, 53);
            // 
            // panelFooter
            // 
            this.panelFooter.Size = new System.Drawing.Size(584, 48);
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 336);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.TabIndex = 90;
            // 
            // lineFooter
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(584, 1);
            this.lineFooter.TabIndex = 0;
            // 
            // frmIODevice
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.Controls.Add(this.grxSerial);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtReaderName);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.numDeviceID);
            this.Controls.Add(this.cbxDeviceModel);
            this.Controls.Add(this.grxTCPIP);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.cbxCommType);
            this.Controls.Add(this.cbxReaderType);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.cbxNormalState);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.panelFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmIODevice";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.frmReader_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numDeviceID)).EndInit();
            this.grxTCPIP.ResumeLayout(false);
            this.grxTCPIP.PerformLayout();
            this.grxSerial.ResumeLayout(false);
            this.grxSerial.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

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
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
    }
}