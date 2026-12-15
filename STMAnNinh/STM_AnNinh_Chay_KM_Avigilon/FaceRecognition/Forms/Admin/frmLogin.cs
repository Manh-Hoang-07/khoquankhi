using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.IO;
using System.Windows.Forms;
using SilverSea.Registration;
using CefSharp;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using System.Runtime.InteropServices;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.Users;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Forms.Admin
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();

            labelSystemName.Text = StaticPool.SystemName;
            labelSystemDescription.Text = StaticPool.SystemDescription;
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            if (AppState.configs.rememberLogin)
            {
                this.chkRememberLogin.Checked = true;
                this.txtLogin.Text = AppState.configs.login;
                this.txtPassword.Text = AppState.configs.password;
            }
            else
            {
                this.chkRememberLogin.Checked = false;
                this.txtLogin.Text = "";
                this.txtPassword.Text = "";
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            User user = null;
                user = AccessManager.Authenticate(txtLogin.Text, txtPassword.Text);

            if (user == null)
            {
                ActivityLog.Record("auth", "auth.login", "Đăng nhập thất bại: " + txtLogin.Text.Trim(), target: txtLogin.Text.Trim(), result: ActivityLog.Fail, asLogin: txtLogin.Text.Trim());
                MessageBox.Show(StaticPool.language != "en-US" ? "Tên đăng nhập và mật khẩu không đúng. Hãy nhập lại." : "Username and password are incorrect. Please re-enter.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                AppState.configs.rememberLogin = this.chkRememberLogin.Checked;
                AppState.configs.login = this.txtLogin.Text;
                AppState.configs.password = this.chkRememberLogin.Checked ? this.txtPassword.Text : "";

                AppState.configs.SaveAppSettingFile();
            }

            AccessManager.currentUser = user;
            ActivityLog.Record("auth", "auth.login", "Đăng nhập");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {
            btnOK.Enabled = (txtLogin.Text != "");
        }

        private void picKeyBoard_Click(object sender, EventArgs e)
        {
            string windir = Environment.GetEnvironmentVariable("WINDIR");
            string osk = null;

            if (osk == null)
            {
                osk = Path.Combine(Path.Combine(windir, "sysnative"), "osk.exe");
                if (!File.Exists(osk))
                {
                    osk = null;
                }
            }

            if (osk == null)
            {
                osk = Path.Combine(Path.Combine(windir, "system32"), "osk.exe");
                if (!File.Exists(osk))
                {
                    osk = null;
                }
            }

            if (osk == null)
            {
                osk = "osk.exe";
            }

            System.Diagnostics.Process.Start(osk);
        }

        private void frmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
        }
    }
}