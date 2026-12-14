using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Forms.Admin
{
    public partial class frmChangePassword : Form
    {
        public frmChangePassword()
        {
            InitializeComponent();
            Lang.Apply(this);
            if (StaticPool.language == "en-US")
            {
                Text = "Change password";
                lblSectionPassword.Text = "Change sign-in password";
                label1.Text = "Old password";
                label2.Text = "New password";
                label3.Text = "Confirm new password";
                btnOK.Text = "Save";
                btnCancel.Text = "Cancel";
            }
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            btnOK.Enabled = AccessManager.currentUser != null;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (!AccessManager.CheckPassword(AccessManager.currentUser, txtOldPassword.Text))
            {
                MessageBox.Show(StaticPool.language != "en-US" ? "Mật khẩu cũ không đúng." : "The old password is incorrect", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtNewPassword.Text != txtConfirmNewPassword.Text)
            {
                MessageBox.Show(StaticPool.language != "en-US" ? "Xác nhận lại mật khẩu mới không đúng. Hãy nhập lại mật khẩu mới." : "Confirm the new password is incorrect. Please re-enter the new password.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AccessManager.ChangePassword(txtNewPassword.Text))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}