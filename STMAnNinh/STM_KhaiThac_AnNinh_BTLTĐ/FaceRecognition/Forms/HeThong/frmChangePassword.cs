using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Forms.Main;

namespace STM_KhaiThac_AnNinh.Forms.HeThong
{
    public partial class frmChangePassword : Form
    {
        public frmChangePassword()
        {
            InitializeComponent();
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {


            btnOK.Enabled = MainForm.configs.currentUser != null;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (!MainForm.configs.CheckPassword(MainForm.configs.currentUser, txtOldPassword.Text))
            {
                MessageBox.Show(StaticPool.language != "en-US" ? "Mật khẩu cũ không đúng." : "The old password is incorrect", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtNewPassword.Text != txtConfirmNewPassword.Text)
            {
                MessageBox.Show(StaticPool.language != "en-US" ? "Xác nhận lại mật khẩu mới không đúng. Hãy nhập lại mật khẩu mới." : "Confirm the new password is incorrect. Please re-enter the new password.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MainForm.configs.ChangePassword(txtNewPassword.Text))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }














    }
}