using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmSecurityLogin : Form
    {

        public string Login
        {
            get { return txtUserName.Text.Trim(); }
        }

        public string Password
        {
            get { return txtPassword.Text.Trim(); }
        }

        public frmSecurityLogin()
        {
            InitializeComponent();
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {
            labelMessage.Text = "Enter username and password";

            btnOK.Enabled = (txtUserName.Text != "");
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if ((txtUserName.Text == "ADMIN" && txtPassword.Text == "12345") || (txtUserName.Text == "ADMINBB" && txtPassword.Text == "BienBac@12345#"))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                labelMessage.Text = StaticPool.language != "en-US" ? "Tên đăng nhập và mật khẩu không đúng. Hãy nhập lại." : "Username and password are incorrect. Please re-enter.";
            }
        }

        private void frmSecurityLogin_Load(object sender, EventArgs e)
        {
            
        }
    }
}