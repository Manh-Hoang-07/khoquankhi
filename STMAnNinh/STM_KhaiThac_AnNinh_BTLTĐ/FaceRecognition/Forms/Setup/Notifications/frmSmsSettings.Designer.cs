namespace STM_KhaiThac_AnNinh.Forms.Setup.Notifications
{
    partial class frmSmsSettings
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpSms = new System.Windows.Forms.Panel();
            this.lblSection = new System.Windows.Forms.Label();
            this.lineSection = new System.Windows.Forms.Panel();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.chkModemHere = new System.Windows.Forms.CheckBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.cmbPort = new System.Windows.Forms.ComboBox();
            this.btnRefreshPorts = new System.Windows.Forms.Button();
            this.lblBaud = new System.Windows.Forms.Label();
            this.cmbBaud = new System.Windows.Forms.ComboBox();
            this.lblDefaultNumber = new System.Windows.Forms.Label();
            this.txtDefaultNumber = new System.Windows.Forms.TextBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpSms.SuspendLayout();
            this.SuspendLayout();
            //
            // grpSms
            //
            this.grpSms.Controls.Add(this.lblSection);
            this.grpSms.Controls.Add(this.lineSection);
            this.grpSms.Controls.Add(this.chkModemHere);
            this.grpSms.Controls.Add(this.lblPort);
            this.grpSms.Controls.Add(this.cmbPort);
            this.grpSms.Controls.Add(this.btnRefreshPorts);
            this.grpSms.Controls.Add(this.lblBaud);
            this.grpSms.Controls.Add(this.cmbBaud);
            this.grpSms.Controls.Add(this.lblDefaultNumber);
            this.grpSms.Controls.Add(this.txtDefaultNumber);
            this.grpSms.Controls.Add(this.lblNote);
            this.grpSms.Name = "grpSms";
            this.grpSms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpSms.BackColor = System.Drawing.Color.White;
            this.grpSms.Size = new System.Drawing.Size(584, 254);
            //
            this.chkModemHere.AutoSize = true;
            this.chkModemHere.Location = new System.Drawing.Point(28, 42);
            this.chkModemHere.Name = "chkModemHere";
            this.chkModemHere.Text = "Modem cắm ở máy gửi";
            this.chkModemHere.UseVisualStyleBackColor = true;
            //
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(28, 86);
            this.lblPort.Name = "lblPort";
            this.lblPort.Text = "Cổng COM";
            this.cmbPort.FormattingEnabled = true;
            this.cmbPort.Location = new System.Drawing.Point(178, 82);
            this.cmbPort.Name = "cmbPort";
            this.cmbPort.Size = new System.Drawing.Size(160, 23);
            this.btnRefreshPorts.AutoSize = true;
            this.btnRefreshPorts.Location = new System.Drawing.Point(348, 80);
            this.btnRefreshPorts.Name = "btnRefreshPorts";
            this.btnRefreshPorts.Text = "Quét lại cổng";
            this.btnRefreshPorts.UseVisualStyleBackColor = true;
            this.btnRefreshPorts.Click += new System.EventHandler(this.btnRefreshPorts_Click);
            //
            this.lblBaud.AutoSize = true;
            this.lblBaud.Location = new System.Drawing.Point(28, 122);
            this.lblBaud.Name = "lblBaud";
            this.lblBaud.Text = "Baud rate";
            this.cmbBaud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBaud.FormattingEnabled = true;
            this.cmbBaud.Items.AddRange(new object[] { "9600", "19200", "38400", "57600", "115200" });
            this.cmbBaud.Location = new System.Drawing.Point(178, 118);
            this.cmbBaud.Name = "cmbBaud";
            this.cmbBaud.Size = new System.Drawing.Size(160, 23);
            //
            this.lblDefaultNumber.AutoSize = true;
            this.lblDefaultNumber.Location = new System.Drawing.Point(28, 158);
            this.lblDefaultNumber.Name = "lblDefaultNumber";
            this.lblDefaultNumber.Text = "Số nhận mặc định";
            this.txtDefaultNumber.Location = new System.Drawing.Point(178, 154);
            this.txtDefaultNumber.Name = "txtDefaultNumber";
            this.txtDefaultNumber.AutoSize = false;
            this.txtDefaultNumber.Size = new System.Drawing.Size(240, 25);
            //
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(105, 112, 122);
            this.lblNote.Location = new System.Drawing.Point(28, 196);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(520, 54);
            this.lblNote.Text = "Cổng COM / baud là của máy gửi (máy cắm modem). Số điện thoại từng người nhận nhập ở danh sách người nhận. Việc gửi SMS qua modem chưa được cài đặt.";
            //
            // lblSection
            //
            this.lblSection.AutoSize = true;
            this.lblSection.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSection.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblSection.Location = new System.Drawing.Point(16, 12);
            this.lblSection.Name = "lblSection";
            this.lblSection.Text = "Cấu hình SMS (Modem GSM/4G)";
            //
            // lineSection
            //
            this.lineSection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lineSection.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineSection.Location = new System.Drawing.Point(224, 20);
            this.lineSection.Name = "lineSection";
            this.lineSection.Size = new System.Drawing.Size(344, 1);
            //
            // panelFooter
            //
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(584, 1);
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnSave);
            this.panelFooter.Controls.Add(this.btnClose);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(584, 48);            //
            // btnSave
            //
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(386, 11);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(88, 27);
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnClose
            //
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Location = new System.Drawing.Point(482, 11);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(88, 27);
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            //
            // frmSmsSettings
            //
            this.AcceptButton = this.btnSave;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(584, 302);
            this.Controls.Add(this.grpSms);
            this.Controls.Add(this.panelFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSmsSettings";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thiết lập cảnh báo qua SMS";
            this.grpSms.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            this.grpSms.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel grpSms;
        private System.Windows.Forms.Label lblSection;
        private System.Windows.Forms.Panel lineSection, panelFooter, lineFooter;
        private System.Windows.Forms.Label lblPort, lblBaud, lblDefaultNumber, lblNote;
        private System.Windows.Forms.TextBox txtDefaultNumber;
        private System.Windows.Forms.ComboBox cmbPort, cmbBaud;
        private System.Windows.Forms.CheckBox chkModemHere;
        private System.Windows.Forms.Button btnRefreshPorts, btnSave, btnClose;
    }
}
