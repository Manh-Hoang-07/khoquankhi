namespace STM_KhaiThac_AnNinh.Forms.Setup.Notifications
{
    partial class frmNotifyRecipientEdit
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
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panelBody = new System.Windows.Forms.Panel();
            this.lblSectionInfo = new System.Windows.Forms.Label();
            this.lineSectionInfo = new System.Windows.Forms.Panel();
            this.lblName = new System.Windows.Forms.Label();
            this.lblNameStar = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblUnit = new System.Windows.Forms.Label();
            this.txtUnit = new System.Windows.Forms.TextBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.lblSectionChannels = new System.Windows.Forms.Label();
            this.lineSectionChannels = new System.Windows.Forms.Panel();
            this.chkEmail = new System.Windows.Forms.CheckBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.chkZalo = new System.Windows.Forms.CheckBox();
            this.txtZalo = new System.Windows.Forms.TextBox();
            this.chkSms = new System.Windows.Forms.CheckBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblSectionTypes = new System.Windows.Forms.Label();
            this.lineSectionTypes = new System.Windows.Forms.Panel();
            this.chkAllTypes = new System.Windows.Forms.CheckBox();
            this.lstAlertTypes = new System.Windows.Forms.CheckedListBox();
            this.panelFooter.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.SuspendLayout();
            //
            // panelFooter
            //
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnSave);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 570);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(600, 48);
            this.panelFooter.TabIndex = 2;
            //
            // lineFooter
            //
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(600, 1);
            //
            // btnSave
            //
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(402, 11);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(88, 27);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(498, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            //
            // panelBody
            //
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.lblSectionInfo);
            this.panelBody.Controls.Add(this.lineSectionInfo);
            this.panelBody.Controls.Add(this.lblName);
            this.panelBody.Controls.Add(this.lblNameStar);
            this.panelBody.Controls.Add(this.txtName);
            this.panelBody.Controls.Add(this.lblUnit);
            this.panelBody.Controls.Add(this.txtUnit);
            this.panelBody.Controls.Add(this.lblNote);
            this.panelBody.Controls.Add(this.txtNote);
            this.panelBody.Controls.Add(this.chkActive);
            this.panelBody.Controls.Add(this.lblSectionChannels);
            this.panelBody.Controls.Add(this.lineSectionChannels);
            this.panelBody.Controls.Add(this.chkEmail);
            this.panelBody.Controls.Add(this.txtEmail);
            this.panelBody.Controls.Add(this.chkZalo);
            this.panelBody.Controls.Add(this.txtZalo);
            this.panelBody.Controls.Add(this.chkSms);
            this.panelBody.Controls.Add(this.txtPhone);
            this.panelBody.Controls.Add(this.lblSectionTypes);
            this.panelBody.Controls.Add(this.lineSectionTypes);
            this.panelBody.Controls.Add(this.chkAllTypes);
            this.panelBody.Controls.Add(this.lstAlertTypes);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 0);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(600, 570);
            this.panelBody.TabIndex = 1;
            //
            // lblSectionInfo
            //
            this.lblSectionInfo.AutoSize = true;
            this.lblSectionInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSectionInfo.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblSectionInfo.Location = new System.Drawing.Point(16, 12);
            this.lblSectionInfo.Name = "lblSectionInfo";
            this.lblSectionInfo.Text = "Thông tin người nhận";
            //
            // lineSectionInfo
            //
            this.lineSectionInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lineSectionInfo.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineSectionInfo.Location = new System.Drawing.Point(160, 20);
            this.lineSectionInfo.Name = "lineSectionInfo";
            this.lineSectionInfo.Size = new System.Drawing.Size(424, 1);
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(28, 47);
            this.lblName.Name = "lblName";
            this.lblName.Text = "Họ tên";
            //
            // lblNameStar
            //
            this.lblNameStar.AutoSize = true;
            this.lblNameStar.ForeColor = System.Drawing.Color.FromArgb(196, 43, 28);
            this.lblNameStar.Location = new System.Drawing.Point(70, 47);
            this.lblNameStar.Name = "lblNameStar";
            this.lblNameStar.Text = "*";
            //
            // txtName
            //
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.AutoSize = false;
            this.txtName.Location = new System.Drawing.Point(160, 42);
            this.txtName.MaxLength = 100;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(424, 25);
            this.txtName.TabIndex = 0;
            //
            // lblUnit
            //
            this.lblUnit.AutoSize = true;
            this.lblUnit.Location = new System.Drawing.Point(28, 85);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Text = "Đơn vị";
            //
            // txtUnit
            //
            this.txtUnit.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUnit.AutoSize = false;
            this.txtUnit.Location = new System.Drawing.Point(160, 80);
            this.txtUnit.MaxLength = 100;
            this.txtUnit.Name = "txtUnit";
            this.txtUnit.Size = new System.Drawing.Size(424, 25);
            this.txtUnit.TabIndex = 1;
            //
            // lblNote
            //
            this.lblNote.AutoSize = true;
            this.lblNote.Location = new System.Drawing.Point(28, 123);
            this.lblNote.Name = "lblNote";
            this.lblNote.Text = "Ghi chú";
            //
            // txtNote
            //
            this.txtNote.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNote.AutoSize = false;
            this.txtNote.Location = new System.Drawing.Point(160, 118);
            this.txtNote.MaxLength = 255;
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(424, 25);
            this.txtNote.TabIndex = 2;
            //
            // chkActive
            //
            this.chkActive.AutoSize = true;
            this.chkActive.Checked = true;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.Location = new System.Drawing.Point(160, 154);
            this.chkActive.Name = "chkActive";
            this.chkActive.TabIndex = 3;
            this.chkActive.Text = "Đang nhận cảnh báo";
            this.chkActive.UseVisualStyleBackColor = true;
            //
            // lblSectionChannels
            //
            this.lblSectionChannels.AutoSize = true;
            this.lblSectionChannels.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSectionChannels.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblSectionChannels.Location = new System.Drawing.Point(16, 192);
            this.lblSectionChannels.Name = "lblSectionChannels";
            this.lblSectionChannels.Text = "Nhận qua kênh nào";
            //
            // lineSectionChannels
            //
            this.lineSectionChannels.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lineSectionChannels.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineSectionChannels.Location = new System.Drawing.Point(150, 200);
            this.lineSectionChannels.Name = "lineSectionChannels";
            this.lineSectionChannels.Size = new System.Drawing.Size(434, 1);
            //
            // chkEmail
            //
            this.chkEmail.AutoSize = true;
            this.chkEmail.Location = new System.Drawing.Point(28, 227);
            this.chkEmail.Name = "chkEmail";
            this.chkEmail.TabIndex = 4;
            this.chkEmail.Text = "Email";
            this.chkEmail.UseVisualStyleBackColor = true;
            this.chkEmail.CheckedChanged += new System.EventHandler(this.chkChannel_CheckedChanged);
            //
            // txtEmail
            //
            this.txtEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmail.AutoSize = false;
            this.txtEmail.Location = new System.Drawing.Point(160, 223);
            this.txtEmail.MaxLength = 150;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(424, 25);
            this.txtEmail.TabIndex = 5;
            //
            // chkZalo
            //
            this.chkZalo.AutoSize = true;
            this.chkZalo.Location = new System.Drawing.Point(28, 261);
            this.chkZalo.Name = "chkZalo";
            this.chkZalo.TabIndex = 6;
            this.chkZalo.Text = "Zalo";
            this.chkZalo.UseVisualStyleBackColor = true;
            this.chkZalo.CheckedChanged += new System.EventHandler(this.chkChannel_CheckedChanged);
            //
            // txtZalo
            //
            this.txtZalo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtZalo.AutoSize = false;
            this.txtZalo.Location = new System.Drawing.Point(160, 257);
            this.txtZalo.MaxLength = 100;
            this.txtZalo.Name = "txtZalo";
            this.txtZalo.Size = new System.Drawing.Size(424, 25);
            this.txtZalo.TabIndex = 7;
            //
            // chkSms
            //
            this.chkSms.AutoSize = true;
            this.chkSms.Location = new System.Drawing.Point(28, 295);
            this.chkSms.Name = "chkSms";
            this.chkSms.TabIndex = 8;
            this.chkSms.Text = "SMS";
            this.chkSms.Visible = false;
            this.chkSms.UseVisualStyleBackColor = true;
            this.chkSms.CheckedChanged += new System.EventHandler(this.chkChannel_CheckedChanged);
            //
            // txtPhone
            //
            this.txtPhone.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPhone.AutoSize = false;
            this.txtPhone.Location = new System.Drawing.Point(160, 291);
            this.txtPhone.MaxLength = 30;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(424, 25);
            this.txtPhone.Visible = false;
            this.txtPhone.TabIndex = 9;
            //
            // lblSectionTypes
            //
            this.lblSectionTypes.AutoSize = true;
            this.lblSectionTypes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSectionTypes.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblSectionTypes.Location = new System.Drawing.Point(16, 300);
            this.lblSectionTypes.Name = "lblSectionTypes";
            this.lblSectionTypes.Text = "Nhận cảnh báo loại nào";
            //
            // lineSectionTypes
            //
            this.lineSectionTypes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lineSectionTypes.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineSectionTypes.Location = new System.Drawing.Point(170, 308);
            this.lineSectionTypes.Name = "lineSectionTypes";
            this.lineSectionTypes.Size = new System.Drawing.Size(414, 1);
            //
            // chkAllTypes
            //
            this.chkAllTypes.AutoSize = true;
            this.chkAllTypes.Checked = true;
            this.chkAllTypes.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAllTypes.Location = new System.Drawing.Point(28, 328);
            this.chkAllTypes.Name = "chkAllTypes";
            this.chkAllTypes.TabIndex = 10;
            this.chkAllTypes.Text = "Tất cả các loại cảnh báo";
            this.chkAllTypes.UseVisualStyleBackColor = true;
            this.chkAllTypes.CheckedChanged += new System.EventHandler(this.chkAllTypes_CheckedChanged);
            //
            // lstAlertTypes
            //
            this.lstAlertTypes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lstAlertTypes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstAlertTypes.CheckOnClick = true;
            this.lstAlertTypes.FormattingEnabled = true;
            this.lstAlertTypes.IntegralHeight = false;
            this.lstAlertTypes.Location = new System.Drawing.Point(28, 358);
            this.lstAlertTypes.Name = "lstAlertTypes";
            this.lstAlertTypes.Size = new System.Drawing.Size(556, 196);
            this.lstAlertTypes.TabIndex = 11;
            //
            // frmNotifyRecipientEdit
            //
            this.AcceptButton = this.btnSave;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(600, 618);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmNotifyRecipientEdit";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Người nhận cảnh báo";
            this.panelFooter.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Label lblSectionInfo;
        private System.Windows.Forms.Panel lineSectionInfo;
        private System.Windows.Forms.Label lblSectionChannels;
        private System.Windows.Forms.Panel lineSectionChannels;
        private System.Windows.Forms.Label lblSectionTypes;
        private System.Windows.Forms.Panel lineSectionTypes;
        private System.Windows.Forms.Label lblNameStar;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.TextBox txtUnit;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.CheckBox chkEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.CheckBox chkZalo;
        private System.Windows.Forms.TextBox txtZalo;
        private System.Windows.Forms.CheckBox chkSms;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.CheckBox chkAllTypes;
        private System.Windows.Forms.CheckedListBox lstAlertTypes;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}