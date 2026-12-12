namespace STM_KhaiThac_AnNinh.Forms.Setup.Notifications
{
    partial class frmEmailSettings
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
            this.grpEmail = new System.Windows.Forms.Panel();
            this.lblSection = new System.Windows.Forms.Label();
            this.lineSection = new System.Windows.Forms.Panel();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.lblHost = new System.Windows.Forms.Label();
            this.txtHost = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.chkSsl = new System.Windows.Forms.CheckBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.txtFrom = new System.Windows.Forms.TextBox();
            this.lblFromName = new System.Windows.Forms.Label();
            this.txtFromName = new System.Windows.Forms.TextBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpEmail.SuspendLayout();
            this.SuspendLayout();
            //
            // grpEmail
            //
            this.grpEmail.Controls.Add(this.lblSection);
            this.grpEmail.Controls.Add(this.lineSection);
            this.grpEmail.Controls.Add(this.lblHost);
            this.grpEmail.Controls.Add(this.txtHost);
            this.grpEmail.Controls.Add(this.lblPort);
            this.grpEmail.Controls.Add(this.txtPort);
            this.grpEmail.Controls.Add(this.chkSsl);
            this.grpEmail.Controls.Add(this.lblUser);
            this.grpEmail.Controls.Add(this.txtUser);
            this.grpEmail.Controls.Add(this.lblPassword);
            this.grpEmail.Controls.Add(this.txtPassword);
            this.grpEmail.Controls.Add(this.lblFrom);
            this.grpEmail.Controls.Add(this.txtFrom);
            this.grpEmail.Controls.Add(this.lblFromName);
            this.grpEmail.Controls.Add(this.txtFromName);
            this.grpEmail.Controls.Add(this.lblNote);
            this.grpEmail.Name = "grpEmail";
            this.grpEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpEmail.BackColor = System.Drawing.Color.White;
            this.grpEmail.Size = new System.Drawing.Size(544, 294);
            //
            this.lblHost.AutoSize = true;
            this.lblHost.Location = new System.Drawing.Point(28, 46);
            this.lblHost.Name = "lblHost";
            this.lblHost.Text = "Máy chủ SMTP";
            this.txtHost.Location = new System.Drawing.Point(178, 42);
            this.txtHost.Name = "txtHost";
            this.txtHost.AutoSize = false;
            this.txtHost.Size = new System.Drawing.Size(320, 25);
            //
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(28, 78);
            this.lblPort.Name = "lblPort";
            this.lblPort.Text = "Cổng";
            this.txtPort.Location = new System.Drawing.Point(178, 74);
            this.txtPort.Name = "txtPort";
            this.txtPort.AutoSize = false;
            this.txtPort.Size = new System.Drawing.Size(80, 25);
            this.chkSsl.AutoSize = true;
            this.chkSsl.Checked = true;
            this.chkSsl.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSsl.Location = new System.Drawing.Point(278, 76);
            this.chkSsl.Name = "chkSsl";
            this.chkSsl.Text = "SSL/TLS";
            this.chkSsl.UseVisualStyleBackColor = true;
            //
            this.lblUser.AutoSize = true;
            this.lblUser.Location = new System.Drawing.Point(28, 110);
            this.lblUser.Name = "lblUser";
            this.lblUser.Text = "Tài khoản";
            this.txtUser.Location = new System.Drawing.Point(178, 106);
            this.txtUser.Name = "txtUser";
            this.txtUser.AutoSize = false;
            this.txtUser.Size = new System.Drawing.Size(320, 25);
            //
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(28, 142);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Text = "Mật khẩu";
            this.txtPassword.Location = new System.Drawing.Point(178, 138);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.AutoSize = false;
            this.txtPassword.Size = new System.Drawing.Size(320, 25);
            this.txtPassword.UseSystemPasswordChar = true;
            //
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(28, 174);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Text = "Địa chỉ gửi (From)";
            this.txtFrom.Location = new System.Drawing.Point(178, 170);
            this.txtFrom.Name = "txtFrom";
            this.txtFrom.AutoSize = false;
            this.txtFrom.Size = new System.Drawing.Size(320, 25);
            //
            this.lblFromName.AutoSize = true;
            this.lblFromName.Location = new System.Drawing.Point(28, 206);
            this.lblFromName.Name = "lblFromName";
            this.lblFromName.Text = "Tên hiển thị";
            this.txtFromName.Location = new System.Drawing.Point(178, 202);
            this.txtFromName.Name = "txtFromName";
            this.txtFromName.AutoSize = false;
            this.txtFromName.Size = new System.Drawing.Size(320, 25);
            //
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(105, 112, 122);
            this.lblNote.Location = new System.Drawing.Point(28, 242);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(480, 42);
            this.lblNote.Text = "Gmail: dùng mật khẩu ứng dụng (App password), cổng 587, bật SSL/TLS. Địa chỉ email nhận nhập ở từng người nhận.";
            //
            // lblSection
            //
            this.lblSection.AutoSize = true;
            this.lblSection.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSection.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblSection.Location = new System.Drawing.Point(16, 12);
            this.lblSection.Name = "lblSection";
            this.lblSection.Text = "Cấu hình Email (SMTP)";
            //
            // lineSection
            //
            this.lineSection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lineSection.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineSection.Location = new System.Drawing.Point(179, 20);
            this.lineSection.Name = "lineSection";
            this.lineSection.Size = new System.Drawing.Size(349, 1);
            //
            // panelFooter
            //
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(544, 1);
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnSave);
            this.panelFooter.Controls.Add(this.btnClose);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(544, 48);            //
            // btnSave
            //
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(346, 11);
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
            this.btnClose.Location = new System.Drawing.Point(442, 11);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(88, 27);
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            //
            // frmEmailSettings
            //
            this.AcceptButton = this.btnSave;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(544, 342);
            this.Controls.Add(this.grpEmail);
            this.Controls.Add(this.panelFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmEmailSettings";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thiết lập cảnh báo qua Email";
            this.grpEmail.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            this.grpEmail.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel grpEmail;
        private System.Windows.Forms.Label lblSection;
        private System.Windows.Forms.Panel lineSection, panelFooter, lineFooter;
        private System.Windows.Forms.Label lblHost, lblPort, lblUser, lblPassword, lblFrom, lblFromName, lblNote;
        private System.Windows.Forms.TextBox txtHost, txtPort, txtUser, txtPassword, txtFrom, txtFromName;
        private System.Windows.Forms.CheckBox chkSsl;
        private System.Windows.Forms.Button btnSave, btnClose;
    }
}
