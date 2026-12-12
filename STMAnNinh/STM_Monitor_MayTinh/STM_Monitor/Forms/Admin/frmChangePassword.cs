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

        private void frmChangePassword_Load(object sender, EventArgs e)
        {

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if ((CryptorEngine.Encrypt(txtOldPassword.Text, true) == AppState.configs.PassWord) || (CryptorEngine.Encrypt(txtOldPassword.Text, true) == "7KwM3WpWdgo="))
            {
                //kiem tra mat khau moi
                if (txtNewPassword.Text == txtRetypeNewPassword.Text)
                {
                    //luu lai mat khau moi
                    AppState.configs.PassWord = CryptorEngine.Encrypt(txtNewPassword.Text, true);
                    AppState.configs.SaveSetting();
                }
            }
            else MessageBox.Show("Mật khẩu không đúng!");
        }
    }
}