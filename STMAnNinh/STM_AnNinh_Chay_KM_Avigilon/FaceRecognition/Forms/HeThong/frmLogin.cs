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
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.NguoiDung;

namespace STM_AnNinh.Forms.HeThong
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
            if (DungChung.configs.rememberLogin)
            {
                this.chkRememberLogin.Checked = true;
                this.txtLogin.Text = DungChung.configs.login;
                this.txtPassword.Text = DungChung.configs.password;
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
                user = DungChung.configs.Authenticate(txtLogin.Text, txtPassword.Text);

            if (user == null)
            {
                MessageBox.Show(StaticPool.language != "en-US" ? "Tên đăng nhập và mật khẩu không đúng. Hãy nhập lại." : "Username and password are incorrect. Please re-enter.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                DungChung.configs.rememberLogin = this.chkRememberLogin.Checked;
                DungChung.configs.login = this.txtLogin.Text;
                DungChung.configs.password = this.chkRememberLogin.Checked ? this.txtPassword.Text : "";

                DungChung.configs.SaveAppSettingFile();
            }

            DungChung.configs.currentUser = user;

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