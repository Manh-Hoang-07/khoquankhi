using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SilverSea.Registration;
using STM_Monitor.Core.Common;

namespace STM_Monitor.Forms.Admin
{
    public partial class frmChangePassword : Form
    {
        public frmChangePassword()
        {
            InitializeComponent();
        }

        private void txtNewPassword_TextChanged(object sender, EventArgs e)
        {
            if (txtNewPassword.Text != "" && txtRetypeNewPassword.Text != "" && txtNewPassword.Text == txtRetypeNewPassword.Text)
            {
                btnOK.Enabled = true;
            }
            else
            {
                btnOK.Enabled = false;
            }
        }

        const int MinLength = 6;

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            if (AppState.configs.HasPassword) return;
            label1.Visible = txtOldPassword.Visible = false;
            Text = "Đặt mật khẩu truy cập";
            ActiveControl = txtNewPassword;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (AppState.configs.HasPassword && !AppState.configs.CheckPassword(txtOldPassword.Text))
            {
                MessageBox.Show("Mật khẩu không đúng!");
                txtOldPassword.SelectAll();
                txtOldPassword.Focus();
                return;
            }
            if (txtNewPassword.Text.Length < MinLength || txtNewPassword.Text == "123456")
            {
                MessageBox.Show("Mật khẩu mới cần ít nhất " + MinLength + " ký tự và không dùng 123456.");
                txtNewPassword.SelectAll();
                txtNewPassword.Focus();
                return;
            }
            //luu lai mat khau moi
            AppState.configs.PassWord = STM_Monitor.Core.Security.PasswordHasher.Hash(txtNewPassword.Text);
            AppState.configs.SaveSetting();
            MessageBox.Show("Đã đổi mật khẩu.");
            DialogResult = DialogResult.OK;
        }
    }
}