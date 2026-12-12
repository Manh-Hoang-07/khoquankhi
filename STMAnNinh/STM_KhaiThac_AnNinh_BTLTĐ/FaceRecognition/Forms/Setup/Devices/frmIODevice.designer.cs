namespace STM_KhaiThac_AnNinh.Forms.Setup.Devices
{
    partial class frmIODevice
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmIODevice));
            this.lblTitle = new System.Windows.Forms.Label();
            this.lineTitle = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtReaderName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.numDeviceID = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.cbxReaderType = new System.Windows.Forms.ComboBox();
            this.cbxDeviceModel = new System.Windows.Forms.ComboBox();
            this.lblModelHint = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.rdoTcp = new System.Windows.Forms.RadioButton();
            this.rdoCom = new System.Windows.Forms.RadioButton();
            this.panelTcp = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.txtIPAddress = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtPortNumber = new System.Windows.Forms.TextBox();
            this.panelCom = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.cbxCOM = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cbxBaudRate = new System.Windows.Forms.ComboBox();
            this.panelMore = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.cbxNormalState = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panelTcp.SuspendLayout();
            this.panelCom.SuspendLayout();
            this.panelMore.SuspendLayout();
            this.panelFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDeviceID)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            resources.ApplyResources(this.lblTitle, "lblTitle");
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            // 
            // lineTitle
            // 
            resources.ApplyResources(this.lineTitle, "lineTitle");
            this.lineTitle.Name = "lineTitle";
            this.lineTitle.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // txtReaderName
            // 
            resources.ApplyResources(this.txtReaderName, "txtReaderName");
            this.txtReaderName.Name = "txtReaderName";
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
            this.numDeviceID.Name = "numDeviceID";
            this.numDeviceID.Maximum = new decimal(new int[] {
            254,
            0,
            0,
            0});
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
            // 
            // cbxReaderType
            // 
            resources.ApplyResources(this.cbxReaderType, "cbxReaderType");
            this.cbxReaderType.Name = "cbxReaderType";
            this.cbxReaderType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxReaderType.FormattingEnabled = true;
            this.cbxReaderType.Items.AddRange(new object[] {
            "ADAM60XX",
            "ADAM50XX",
            "ADAM40XX",
            "INGRESSUS",
            "TSA"
            });
            this.cbxReaderType.SelectedIndexChanged += new System.EventHandler(this.cbxReaderType_SelectedIndexChanged);
            // 
            // cbxDeviceModel
            // 
            resources.ApplyResources(this.cbxDeviceModel, "cbxDeviceModel");
            this.cbxDeviceModel.Name = "cbxDeviceModel";
            this.cbxDeviceModel.FormattingEnabled = true;
            // 
            // lblModelHint
            // 
            resources.ApplyResources(this.lblModelHint, "lblModelHint");
            this.lblModelHint.Name = "lblModelHint";
            this.lblModelHint.ForeColor = System.Drawing.Color.DimGray;
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // rdoTcp
            // 
            resources.ApplyResources(this.rdoTcp, "rdoTcp");
            this.rdoTcp.Name = "rdoTcp";
            this.rdoTcp.UseVisualStyleBackColor = true;
            this.rdoTcp.CheckedChanged += new System.EventHandler(this.rdoConnection_CheckedChanged);
            // 
            // rdoCom
            // 
            resources.ApplyResources(this.rdoCom, "rdoCom");
            this.rdoCom.Name = "rdoCom";
            this.rdoCom.UseVisualStyleBackColor = true;
            this.rdoCom.CheckedChanged += new System.EventHandler(this.rdoConnection_CheckedChanged);
            // 
            // panelTcp
            // 
            this.panelTcp.Controls.Add(this.label6);
            this.panelTcp.Controls.Add(this.txtIPAddress);
            this.panelTcp.Controls.Add(this.label7);
            this.panelTcp.Controls.Add(this.txtPortNumber);
            resources.ApplyResources(this.panelTcp, "panelTcp");
            this.panelTcp.Name = "panelTcp";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // txtIPAddress
            // 
            resources.ApplyResources(this.txtIPAddress, "txtIPAddress");
            this.txtIPAddress.Name = "txtIPAddress";
            this.txtIPAddress.TextChanged += new System.EventHandler(this.txtReaderName_TextChanged);
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // txtPortNumber
            // 
            resources.ApplyResources(this.txtPortNumber, "txtPortNumber");
            this.txtPortNumber.Name = "txtPortNumber";
            this.txtPortNumber.TextChanged += new System.EventHandler(this.txtReaderName_TextChanged);
            this.txtPortNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPortNumber_KeyPress);
            // 
            // panelCom
            // 
            this.panelCom.Controls.Add(this.label8);
            this.panelCom.Controls.Add(this.cbxCOM);
            this.panelCom.Controls.Add(this.label9);
            this.panelCom.Controls.Add(this.cbxBaudRate);
            resources.ApplyResources(this.panelCom, "panelCom");
            this.panelCom.Name = "panelCom";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            // 
            // cbxCOM
            // 
            resources.ApplyResources(this.cbxCOM, "cbxCOM");
            this.cbxCOM.Name = "cbxCOM";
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
            "COM14",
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
            "COM81",
            "COM82",
            "COM83",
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
            "COM95",
            "COM96",
            "COM97",
            "COM98",
            "COM99"
            });
            this.cbxCOM.SelectedIndexChanged += new System.EventHandler(this.txtReaderName_TextChanged);
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // cbxBaudRate
            // 
            resources.ApplyResources(this.cbxBaudRate, "cbxBaudRate");
            this.cbxBaudRate.Name = "cbxBaudRate";
            this.cbxBaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxBaudRate.FormattingEnabled = true;
            this.cbxBaudRate.Items.AddRange(new object[] {
            "2400",
            "4800",
            "9600",
            "19200",
            "38400",
            "57600",
            "115200"
            });
            this.cbxBaudRate.SelectedIndexChanged += new System.EventHandler(this.txtReaderName_TextChanged);
            // 
            // panelMore
            // 
            this.panelMore.Controls.Add(this.label10);
            this.panelMore.Controls.Add(this.cbxNormalState);
            this.panelMore.Controls.Add(this.label11);
            this.panelMore.Controls.Add(this.txtDescription);
            resources.ApplyResources(this.panelMore, "panelMore");
            this.panelMore.Name = "panelMore";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            // 
            // cbxNormalState
            // 
            resources.ApplyResources(this.cbxNormalState, "cbxNormalState");
            this.cbxNormalState.Name = "cbxNormalState";
            this.cbxNormalState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxNormalState.FormattingEnabled = true;
            this.cbxNormalState.Items.AddRange(new object[] {
            "OPEN",
            "CLOSE"
            });
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.Name = "label11";
            // 
            // txtDescription
            // 
            resources.ApplyResources(this.txtDescription, "txtDescription");
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Multiline = true;
            // 
            // panelFooter
            // 
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            resources.ApplyResources(this.panelFooter, "panelFooter");
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            // 
            // lineFooter
            // 
            resources.ApplyResources(this.lineFooter, "lineFooter");
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            // 
            // frmIODevice
            // 
            this.AcceptButton = this.btnOK;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lineTitle);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtReaderName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numDeviceID);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbxReaderType);
            this.Controls.Add(this.cbxDeviceModel);
            this.Controls.Add(this.lblModelHint);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.rdoTcp);
            this.Controls.Add(this.rdoCom);
            this.Controls.Add(this.panelTcp);
            this.Controls.Add(this.panelCom);
            this.Controls.Add(this.panelMore);
            this.Controls.Add(this.panelFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmIODevice";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Load += new System.EventHandler(this.frmReader_Load);
            this.panelTcp.ResumeLayout(false);
            this.panelTcp.PerformLayout();
            this.panelCom.ResumeLayout(false);
            this.panelCom.PerformLayout();
            this.panelMore.ResumeLayout(false);
            this.panelMore.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDeviceID)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel lineTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtReaderName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numDeviceID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbxReaderType;
        private System.Windows.Forms.ComboBox cbxDeviceModel;
        private System.Windows.Forms.Label lblModelHint;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton rdoTcp;
        private System.Windows.Forms.RadioButton rdoCom;
        private System.Windows.Forms.Panel panelTcp;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtIPAddress;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtPortNumber;
        private System.Windows.Forms.Panel panelCom;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbxCOM;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbxBaudRate;
        private System.Windows.Forms.Panel panelMore;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cbxNormalState;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}
