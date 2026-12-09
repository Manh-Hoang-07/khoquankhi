namespace STM_AnNinh.Forms.Admin
{
    partial class frmXoaNhomNguoiDung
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
            this.labelMessage = new System.Windows.Forms.Label();
            this.lblSectionAccounts = new System.Windows.Forms.Label();
            this.lineSectionAccounts = new System.Windows.Forms.Panel();
            this.radChuyen = new System.Windows.Forms.RadioButton();
            this.cbxTenNhomUser = new System.Windows.Forms.ComboBox();
            this.cbxTenNhomUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.radXoa = new System.Windows.Forms.RadioButton();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panelBody.SuspendLayout();
            this.panelFooter.SuspendLayout();

            this.SuspendLayout();
            // 
            // labelMessage
            // 
            this.labelMessage.AutoSize = true;
            this.labelMessage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelMessage.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.labelMessage.Location = new System.Drawing.Point(16, 14);
            this.labelMessage.Name = "labelMessage";
            this.labelMessage.Size = new System.Drawing.Size(0, 15);
            this.labelMessage.Text = "";
            // 
            // lblSectionAccounts
            // 
            this.lblSectionAccounts.AutoSize = true;
            this.lblSectionAccounts.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSectionAccounts.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblSectionAccounts.Location = new System.Drawing.Point(16, 44);
            this.lblSectionAccounts.Name = "lblSectionAccounts";
            this.lblSectionAccounts.Size = new System.Drawing.Size(0, 15);
            this.lblSectionAccounts.Text = "Tài khoản đang có vai trò này";
            // 
            // lineSectionAccounts
            // 
            this.lineSectionAccounts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lineSectionAccounts.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineSectionAccounts.Location = new System.Drawing.Point(191, 52);
            this.lineSectionAccounts.Name = "lineSectionAccounts";
            this.lineSectionAccounts.Size = new System.Drawing.Size(313, 1);
            // 
            // radChuyen
            // 
            this.radChuyen.AutoSize = true;
            this.radChuyen.Checked = true;
            this.radChuyen.Location = new System.Drawing.Point(28, 72);
            this.radChuyen.Size = new System.Drawing.Size(0, 19);
            this.radChuyen.TabIndex = 0;
            this.radChuyen.TabStop = true;
            this.radChuyen.Text = "Chuyển sang vai trò";
            this.radChuyen.UseVisualStyleBackColor = true;
            this.radChuyen.Name = "radChuyen";
            // 
            // cbxTenNhomUser
            // 
            this.cbxTenNhomUser.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.cbxTenNhomUser.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxTenNhomUser.Location = new System.Drawing.Point(196, 66);
            this.cbxTenNhomUser.Name = "cbxTenNhomUser";
            this.cbxTenNhomUser.Size = new System.Drawing.Size(308, 25);
            this.cbxTenNhomUser.TabIndex = 1;
            // 
            // radXoa
            // 
            this.radXoa.AutoSize = true;
            this.radXoa.Location = new System.Drawing.Point(28, 114);
            this.radXoa.Size = new System.Drawing.Size(0, 19);
            this.radXoa.TabIndex = 2;
            this.radXoa.Text = "Xóa luôn các tài khoản này";
            this.radXoa.UseVisualStyleBackColor = true;
            this.radXoa.Name = "radXoa";
            // 
            // panelFooter
            // 
            this.panelFooter.Size = new System.Drawing.Size(520, 48);
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 188);
            this.panelFooter.Name = "panelFooter";
            // 
            // lineFooter
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Size = new System.Drawing.Size(520, 1);
            this.lineFooter.Name = "lineFooter";
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Location = new System.Drawing.Point(322, 11);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(88, 27);
            this.btnOK.TabIndex = 3;
            this.btnOK.Text = "Xóa";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(416, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // panelBody
            // 
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.labelMessage);
            this.panelBody.Controls.Add(this.lblSectionAccounts);
            this.panelBody.Controls.Add(this.lineSectionAccounts);
            this.panelBody.Controls.Add(this.radChuyen);
            this.panelBody.Controls.Add(this.cbxTenNhomUser);
            this.panelBody.Controls.Add(this.radXoa);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 0);
            this.panelBody.Size = new System.Drawing.Size(520, 188);
            this.panelBody.Name = "panelBody";
            //
            // frmXoaNhomNguoiDung
            //
            this.AcceptButton = this.btnOK;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 236);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);

            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmXoaNhomNguoiDung";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Xóa vai trò";
            this.Load += new System.EventHandler(this.frmQuestion_Load);

            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labelMessage;
        private System.Windows.Forms.Label lblSectionAccounts;
        private System.Windows.Forms.Panel lineSectionAccounts;
        private System.Windows.Forms.RadioButton radChuyen;
        private System.Windows.Forms.ComboBox cbxTenNhomUser;
        private System.Windows.Forms.RadioButton radXoa;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel panelBody;
    }
}
