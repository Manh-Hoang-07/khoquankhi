namespace STM_CanhBao.Forms.Admin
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
            this.panelBody = new System.Windows.Forms.Panel();
            this.lblSectionAccount = new System.Windows.Forms.Label();
            this.lineSectionAccount = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label1Star = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label2Star = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblVaiTro = new System.Windows.Forms.Label();
            this.lblVaiTroStar = new System.Windows.Forms.Label();
            this.cbxVaiTro = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblQuyen = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.lineSectionPermission = new System.Windows.Forms.Label();
            this.dgvPermissions = new STM_CanhBao.Controls.Common.PermissionMatrix();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermissions)).BeginInit();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            //
            // panelBody
            //
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.lblSectionAccount);
            this.panelBody.Controls.Add(this.lineSectionAccount);
            this.panelBody.Controls.Add(this.label1);
            this.panelBody.Controls.Add(this.label1Star);
            this.panelBody.Controls.Add(this.txtName);
            this.panelBody.Controls.Add(this.label2);
            this.panelBody.Controls.Add(this.label2Star);
            this.panelBody.Controls.Add(this.txtLogin);
            this.panelBody.Controls.Add(this.label3);
            this.panelBody.Controls.Add(this.txtPassword);
            this.panelBody.Controls.Add(this.lblVaiTro);
            this.panelBody.Controls.Add(this.lblVaiTroStar);
            this.panelBody.Controls.Add(this.cbxVaiTro);
            this.panelBody.Controls.Add(this.label5);
            this.panelBody.Controls.Add(this.txtDescription);
            this.panelBody.Controls.Add(this.lblQuyen);
            this.panelBody.Controls.Add(this.lblHint);
            this.panelBody.Controls.Add(this.lineSectionPermission);
            this.panelBody.Controls.Add(this.dgvPermissions);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 0);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(620, 560);
            this.panelBody.TabIndex = 0;
            //
            // lblSectionAccount
            //
            this.lblSectionAccount.AutoSize = true;
            this.lblSectionAccount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSectionAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblSectionAccount.Location = new System.Drawing.Point(16, 12);
            this.lblSectionAccount.Name = "lblSectionAccount";
            this.lblSectionAccount.Size = new System.Drawing.Size(150, 17);
            this.lblSectionAccount.TabIndex = 0;
            this.lblSectionAccount.Text = "Thông tin người dùng";
            //
            // lineSectionAccount
            //
            this.lineSectionAccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(222)))));
            this.lineSectionAccount.Location = new System.Drawing.Point(170, 21);
            this.lineSectionAccount.Name = "lineSectionAccount";
            this.lineSectionAccount.Size = new System.Drawing.Size(434, 1);
            this.lineSectionAccount.TabIndex = 1;
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "Tên người dùng";
            //
            // label1Star
            //
            this.label1Star.AutoSize = true;
            this.label1Star.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(43)))), ((int)(((byte)(28)))));
            this.label1Star.Location = new System.Drawing.Point(131, 47);
            this.label1Star.Name = "label1Star";
            this.label1Star.Size = new System.Drawing.Size(13, 17);
            this.label1Star.TabIndex = 3;
            this.label1Star.Text = "*";
            //
            // txtName
            //
            this.txtName.Location = new System.Drawing.Point(160, 44);
            this.txtName.MaxLength = 255;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(444, 25);
            this.txtName.TabIndex = 4;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 17);
            this.label2.TabIndex = 5;
            this.label2.Text = "Tên đăng nhập";
            //
            // label2Star
            //
            this.label2Star.AutoSize = true;
            this.label2Star.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(43)))), ((int)(((byte)(28)))));
            this.label2Star.Location = new System.Drawing.Point(124, 85);
            this.label2Star.Name = "label2Star";
            this.label2Star.Size = new System.Drawing.Size(13, 17);
            this.label2Star.TabIndex = 6;
            this.label2Star.Text = "*";
            //
            // txtLogin
            //
            this.txtLogin.Location = new System.Drawing.Point(160, 82);
            this.txtLogin.MaxLength = 50;
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(444, 25);
            this.txtLogin.TabIndex = 7;
            this.txtLogin.TextChanged += new System.EventHandler(this.txtLogin_TextChanged);
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(28, 123);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 17);
            this.label3.TabIndex = 8;
            this.label3.Text = "Mật khẩu";
            //
            // txtPassword
            //
            this.txtPassword.Location = new System.Drawing.Point(160, 120);
            this.txtPassword.MaxLength = 50;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(444, 25);
            this.txtPassword.TabIndex = 9;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TextChanged += new System.EventHandler(this.txtPassword_TextChanged);
            //
            // lblVaiTro
            //
            this.lblVaiTro.AutoSize = true;
            this.lblVaiTro.Location = new System.Drawing.Point(28, 161);
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.Size = new System.Drawing.Size(46, 17);
            this.lblVaiTro.TabIndex = 10;
            this.lblVaiTro.Text = "Vai trò";
            //
            // lblVaiTroStar
            //
            this.lblVaiTroStar.AutoSize = true;
            this.lblVaiTroStar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(43)))), ((int)(((byte)(28)))));
            this.lblVaiTroStar.Location = new System.Drawing.Point(74, 161);
            this.lblVaiTroStar.Name = "lblVaiTroStar";
            this.lblVaiTroStar.Size = new System.Drawing.Size(13, 17);
            this.lblVaiTroStar.TabIndex = 11;
            this.lblVaiTroStar.Text = "*";
            //
            // cbxVaiTro
            //
            this.cbxVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxVaiTro.FormattingEnabled = true;
            this.cbxVaiTro.Location = new System.Drawing.Point(160, 158);
            this.cbxVaiTro.Name = "cbxVaiTro";
            this.cbxVaiTro.Size = new System.Drawing.Size(444, 25);
            this.cbxVaiTro.TabIndex = 12;
            this.cbxVaiTro.SelectedIndexChanged += new System.EventHandler(this.cbxVaiTro_SelectedIndexChanged);
            //
            // label5
            //
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(28, 199);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 17);
            this.label5.TabIndex = 13;
            this.label5.Text = "Mô tả";
            //
            // txtDescription
            //
            this.txtDescription.Location = new System.Drawing.Point(160, 196);
            this.txtDescription.MaxLength = 255;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(444, 25);
            this.txtDescription.TabIndex = 14;
            //
            // lblQuyen
            //
            this.lblQuyen.AutoSize = true;
            this.lblQuyen.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblQuyen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblQuyen.Location = new System.Drawing.Point(16, 242);
            this.lblQuyen.Name = "lblQuyen";
            this.lblQuyen.Size = new System.Drawing.Size(128, 17);
            this.lblQuyen.TabIndex = 15;
            this.lblQuyen.Text = "Quyền theo vai trò";
            //
            // lblHint
            //
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.lblHint.Location = new System.Drawing.Point(148, 242);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(244, 17);
            this.lblHint.TabIndex = 16;
            this.lblHint.Text = "(chỉ xem, quyền do vai trò quyết định)";
            //
            // lineSectionPermission
            //
            this.lineSectionPermission.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(222)))));
            this.lineSectionPermission.Location = new System.Drawing.Point(400, 251);
            this.lineSectionPermission.Name = "lineSectionPermission";
            this.lineSectionPermission.Size = new System.Drawing.Size(204, 1);
            this.lineSectionPermission.TabIndex = 17;
            //
            // dgvPermissions
            //
            this.dgvPermissions.Location = new System.Drawing.Point(28, 270);
            this.dgvPermissions.Name = "dgvPermissions";
            this.dgvPermissions.Size = new System.Drawing.Size(576, 274);
            this.dgvPermissions.TabIndex = 18;
            this.dgvPermissions.ViewOnly = true;
            //
            // panelFooter
            //
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 560);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(620, 48);
            this.panelFooter.TabIndex = 1;
            //
            // lineFooter
            //
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(222)))));
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(620, 1);
            this.lineFooter.TabIndex = 0;
            //
            // btnOK
            //
            this.btnOK.Enabled = false;
            this.btnOK.Location = new System.Drawing.Point(422, 11);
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
            this.btnCancel.Location = new System.Drawing.Point(516, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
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
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmUser";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thông tin người dùng";
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermissions)).EndInit();
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Label lblSectionAccount;
        private System.Windows.Forms.Label lineSectionAccount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label1Star;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label2Star;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblVaiTro;
        private System.Windows.Forms.Label lblVaiTroStar;
        private System.Windows.Forms.ComboBox cbxVaiTro;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblQuyen;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lineSectionPermission;
        private STM_CanhBao.Controls.Common.PermissionMatrix dgvPermissions;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Label lineFooter;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}
