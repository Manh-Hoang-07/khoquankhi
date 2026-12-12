namespace STM_AnNinh.Forms.Admin
{
    partial class frmUser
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
            this.lblSectionAccount = new System.Windows.Forms.Label();
            this.lineSectionAccount = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxTenNhom = new System.Windows.Forms.ComboBox();
            this.cbxTenNhom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.label5 = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblQuyen = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.lineSectionPermission = new System.Windows.Forms.Panel();
            this.dgvPermissions = new STM_AnNinh.Controls.Common.PermissionMatrix();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panelBody.SuspendLayout();
            this.panelFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermissions)).BeginInit();
            this.label4Star = new System.Windows.Forms.Label();
            this.label2Star = new System.Windows.Forms.Label();
            this.label1Star = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblSectionAccount
            // 
            this.lblSectionAccount.AutoSize = true;
            this.lblSectionAccount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSectionAccount.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblSectionAccount.Location = new System.Drawing.Point(16, 12);
            this.lblSectionAccount.Name = "lblSectionAccount";
            this.lblSectionAccount.Size = new System.Drawing.Size(0, 15);
            this.lblSectionAccount.Text = "Thông tin tài khoản";
            // 
            // lineSectionAccount
            // 
            this.lineSectionAccount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lineSectionAccount.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineSectionAccount.Location = new System.Drawing.Point(118, 20);
            this.lineSectionAccount.Name = "lineSectionAccount";
            this.lineSectionAccount.Size = new System.Drawing.Size(486, 1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label1.Location = new System.Drawing.Point(28, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 15);
            this.label1.Text = "Họ tên";
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtName.Location = new System.Drawing.Point(160, 40);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(444, 30);
            this.txtName.TabIndex = 0;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label2.Location = new System.Drawing.Point(28, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 15);
            this.label2.Text = "Tên đăng nhập";
            // 
            // txtLogin
            // 
            this.txtLogin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLogin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtLogin.Location = new System.Drawing.Point(160, 78);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(444, 30);
            this.txtLogin.TabIndex = 1;
            this.txtLogin.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label3.Location = new System.Drawing.Point(28, 123);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 15);
            this.label3.Text = "Mật khẩu";
            // 
            // txtPassword
            // 
            this.txtPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPassword.Location = new System.Drawing.Point(160, 116);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(444, 30);
            this.txtPassword.TabIndex = 2;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label4.Location = new System.Drawing.Point(28, 161);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 15);
            this.label4.Text = "Vai trò";
            // 
            // cbxTenNhom
            // 
            this.cbxTenNhom.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.cbxTenNhom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxTenNhom.Location = new System.Drawing.Point(160, 154);
            this.cbxTenNhom.Name = "cbxTenNhom";
            this.cbxTenNhom.Size = new System.Drawing.Size(444, 25);
            this.cbxTenNhom.TabIndex = 3;
            this.cbxTenNhom.SelectedIndexChanged += new System.EventHandler(this.cbxTenNhom_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label5.Location = new System.Drawing.Point(28, 199);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 15);
            this.label5.Text = "Mô tả";
            // 
            // txtDescription
            // 
            this.txtDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDescription.Location = new System.Drawing.Point(160, 192);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(444, 30);
            this.txtDescription.TabIndex = 4;
            // 
            // lblQuyen
            // 
            this.lblQuyen.AutoSize = true;
            this.lblQuyen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQuyen.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblQuyen.Location = new System.Drawing.Point(16, 242);
            this.lblQuyen.Name = "lblQuyen";
            this.lblQuyen.Size = new System.Drawing.Size(0, 15);
            this.lblQuyen.Text = "Quyền theo vai trò";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(105, 112, 122);
            this.lblHint.Location = new System.Drawing.Point(158, 242);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(0, 15);
            this.lblHint.Text = "chỉ xem, đổi quyền tại Quản lý vai trò";
            // 
            // lineSectionPermission
            // 
            this.lineSectionPermission.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lineSectionPermission.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineSectionPermission.Location = new System.Drawing.Point(415, 250);
            this.lineSectionPermission.Name = "lineSectionPermission";
            this.lineSectionPermission.Size = new System.Drawing.Size(189, 1);
            // 
            // dgvPermissions
            // 
            this.dgvPermissions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPermissions.Location = new System.Drawing.Point(28, 266);
            this.dgvPermissions.Size = new System.Drawing.Size(576, 278);
            this.dgvPermissions.TabIndex = 5;
            this.dgvPermissions.Name = "dgvPermissions";
            this.dgvPermissions.ViewOnly = true;
            // 
            // panelFooter
            // 
            this.panelFooter.Size = new System.Drawing.Size(620, 48);
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 560);
            this.panelFooter.Name = "panelFooter";
            // 
            // lineFooter
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Size = new System.Drawing.Size(620, 1);
            this.lineFooter.Name = "lineFooter";
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.Location = new System.Drawing.Point(422, 11);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(88, 27);
            this.btnOK.TabIndex = 6;
            this.btnOK.Text = "Lưu";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(516, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // panelBody
            // 
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.lblSectionAccount);
            this.panelBody.Controls.Add(this.lineSectionAccount);
            this.panelBody.Controls.Add(this.label1);
            this.panelBody.Controls.Add(this.txtName);
            this.panelBody.Controls.Add(this.label2);
            this.panelBody.Controls.Add(this.txtLogin);
            this.panelBody.Controls.Add(this.label3);
            this.panelBody.Controls.Add(this.txtPassword);
            this.panelBody.Controls.Add(this.label4);
            this.panelBody.Controls.Add(this.cbxTenNhom);
            this.panelBody.Controls.Add(this.label5);
            this.panelBody.Controls.Add(this.txtDescription);
            this.panelBody.Controls.Add(this.lblQuyen);
            this.panelBody.Controls.Add(this.lblHint);
            this.panelBody.Controls.Add(this.lineSectionPermission);
            this.panelBody.Controls.Add(this.dgvPermissions);
            this.panelBody.Controls.Add(this.label4Star);
            this.panelBody.Controls.Add(this.label2Star);
            this.panelBody.Controls.Add(this.label1Star);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 0);
            this.panelBody.Size = new System.Drawing.Size(620, 560);
            this.panelBody.Name = "panelBody";
            // 
            // label4Star
            // 
            this.label4Star.AutoSize = true;
            this.label4Star.BackColor = System.Drawing.Color.Transparent;
            this.label4Star.ForeColor = System.Drawing.Color.FromArgb(196, 43, 28);
            this.label4Star.Location = new System.Drawing.Point(57, 161);
            this.label4Star.Name = "label4Star";
            this.label4Star.Size = new System.Drawing.Size(10, 21);
            this.label4Star.TabIndex = 91;
            this.label4Star.Text = "*";
            // 
            // label2Star
            // 
            this.label2Star.AutoSize = true;
            this.label2Star.BackColor = System.Drawing.Color.Transparent;
            this.label2Star.ForeColor = System.Drawing.Color.FromArgb(196, 43, 28);
            this.label2Star.Location = new System.Drawing.Point(87, 85);
            this.label2Star.Name = "label2Star";
            this.label2Star.Size = new System.Drawing.Size(10, 21);
            this.label2Star.TabIndex = 91;
            this.label2Star.Text = "*";
            // 
            // label1Star
            // 
            this.label1Star.AutoSize = true;
            this.label1Star.BackColor = System.Drawing.Color.Transparent;
            this.label1Star.ForeColor = System.Drawing.Color.FromArgb(196, 43, 28);
            this.label1Star.Location = new System.Drawing.Point(85, 47);
            this.label1Star.Name = "label1Star";
            this.label1Star.Size = new System.Drawing.Size(10, 21);
            this.label1Star.TabIndex = 91;
            this.label1Star.Text = "*";
            //
            // frmUser
            //
            this.AcceptButton = this.btnOK;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(620, 608);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);

            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmUser";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thông tin tài khoản";
            this.Load += new System.EventHandler(this.frmUser_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermissions)).EndInit();
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblSectionAccount;
        private System.Windows.Forms.Panel lineSectionAccount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbxTenNhom;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblQuyen;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Panel lineSectionPermission;
        private STM_AnNinh.Controls.Common.PermissionMatrix dgvPermissions;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel lineFooter;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Label label4Star;
        private System.Windows.Forms.Label label2Star;
        private System.Windows.Forms.Label label1Star;
    }
}
