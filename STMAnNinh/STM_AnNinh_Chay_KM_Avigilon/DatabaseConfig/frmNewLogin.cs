using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DatabaseConfig
{
    public partial class frmNewLogin : Form
    {
        public frmNewLogin()
        {
            InitializeComponent();
        }

        private string login = "";
        public string Login
        {
            get { return login; }
            set { login = value; }
        }

        // Password property
        private string password = "";
        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        private void frmNewLogin_Load(object sender, EventArgs e)
        {
            txtUserName.Text = login;
            txtPassword.Text = password;
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {
            btnOK.Enabled = (txtUserName.Text != "");
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            login = txtUserName.Text;
            password = txtPassword.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}