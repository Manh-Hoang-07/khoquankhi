namespace STM_KhaiThac_AnNinh.Forms.Setup.Notifications
{
    partial class frmZaloSettings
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
            this.grpZalo = new System.Windows.Forms.Panel();
            this.lblSection = new System.Windows.Forms.Label();
            this.lineSection = new System.Windows.Forms.Panel();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.lblAppId = new System.Windows.Forms.Label();
            this.txtAppId = new System.Windows.Forms.TextBox();
            this.lblSecret = new System.Windows.Forms.Label();
            this.txtSecret = new System.Windows.Forms.TextBox();
            this.lblAccessToken = new System.Windows.Forms.Label();
            this.txtAccessToken = new System.Windows.Forms.TextBox();
            this.lblRefreshToken = new System.Windows.Forms.Label();
            this.txtRefreshToken = new System.Windows.Forms.TextBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpZalo.SuspendLayout();
            this.SuspendLayout();
            //
            // grpZalo
            //
            this.grpZalo.Controls.Add(this.lblSection);
            this.grpZalo.Controls.Add(this.lineSection);
            this.grpZalo.Controls.Add(this.lblAppId);
            this.grpZalo.Controls.Add(this.txtAppId);
            this.grpZalo.Controls.Add(this.lblSecret);
            this.grpZalo.Controls.Add(this.txtSecret);
            this.grpZalo.Controls.Add(this.lblAccessToken);
            this.grpZalo.Controls.Add(this.txtAccessToken);
            this.grpZalo.Controls.Add(this.lblRefreshToken);
            this.grpZalo.Controls.Add(this.txtRefreshToken);
            this.grpZalo.Controls.Add(this.lblNote);
            this.grpZalo.Name = "grpZalo";
            this.grpZalo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpZalo.BackColor = System.Drawing.Color.White;
            this.grpZalo.Size = new System.Drawing.Size(584, 244);
            //
            this.lblAppId.AutoSize = true;
            this.lblAppId.Location = new System.Drawing.Point(28, 46);
            this.lblAppId.Name = "lblAppId";
            this.lblAppId.Text = "App ID";
            this.txtAppId.Location = new System.Drawing.Point(158, 42);
            this.txtAppId.Name = "txtAppId";
            this.txtAppId.AutoSize = false;
            this.txtAppId.Size = new System.Drawing.Size(390, 25);
            //
            this.lblSecret.AutoSize = true;
            this.lblSecret.Location = new System.Drawing.Point(28, 78);
            this.lblSecret.Name = "lblSecret";
            this.lblSecret.Text = "Secret key";
            this.txtSecret.Location = new System.Drawing.Point(158, 74);
            this.txtSecret.Name = "txtSecret";
            this.txtSecret.AutoSize = false;
            this.txtSecret.Size = new System.Drawing.Size(390, 25);
            this.txtSecret.UseSystemPasswordChar = true;
            //
            this.lblAccessToken.AutoSize = true;
            this.lblAccessToken.Location = new System.Drawing.Point(28, 110);
            this.lblAccessToken.Name = "lblAccessToken";
            this.lblAccessToken.Text = "Access token";
            this.txtAccessToken.Location = new System.Drawing.Point(158, 106);
            this.txtAccessToken.Name = "txtAccessToken";
            this.txtAccessToken.AutoSize = false;
            this.txtAccessToken.Size = new System.Drawing.Size(390, 25);
            this.txtAccessToken.UseSystemPasswordChar = true;
            //
            this.lblRefreshToken.AutoSize = true;
            this.lblRefreshToken.Location = new System.Drawing.Point(28, 142);
            this.lblRefreshToken.Name = "lblRefreshToken";
            this.lblRefreshToken.Text = "Refresh token";
            this.txtRefreshToken.Location = new System.Drawing.Point(158, 138);
            this.txtRefreshToken.Name = "txtRefreshToken";
            this.txtRefreshToken.AutoSize = false;
            this.txtRefreshToken.Size = new System.Drawing.Size(390, 25);
            this.txtRefreshToken.UseSystemPasswordChar = true;
            //
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(105, 112, 122);
            this.lblNote.Location = new System.Drawing.Point(28, 180);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(520, 56);
            this.lblNote.Text = "Chỉ cần nhập refresh token ban đầu; CMS-AIS tự làm mới access token và ghi lại vào CSDL. Người nhận phải đã quan tâm Official Account; Zalo user id nhập ở từng người nhận.";
            //
            // lblSection
            //
            this.lblSection.AutoSize = true;
            this.lblSection.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSection.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblSection.Location = new System.Drawing.Point(16, 12);
            this.lblSection.Name = "lblSection";
            this.lblSection.Text = "Cấu hình Zalo Official Account";
            //
            // lineSection
            //
            this.lineSection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lineSection.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineSection.Location = new System.Drawing.Point(246, 20);
            this.lineSection.Name = "lineSection";
            this.lineSection.Size = new System.Drawing.Size(322, 1);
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
            // frmZaloSettings
            //
            this.AcceptButton = this.btnSave;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(584, 292);
            this.Controls.Add(this.grpZalo);
            this.Controls.Add(this.panelFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmZaloSettings";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thiết lập cảnh báo qua Zalo";
            this.grpZalo.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            this.grpZalo.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel grpZalo;
        private System.Windows.Forms.Label lblSection;
        private System.Windows.Forms.Panel lineSection, panelFooter, lineFooter;
        private System.Windows.Forms.Label lblAppId, lblSecret, lblAccessToken, lblRefreshToken, lblNote;
        private System.Windows.Forms.TextBox txtAppId, txtSecret, txtAccessToken, txtRefreshToken;
        private System.Windows.Forms.Button btnSave, btnClose;
    }
}
