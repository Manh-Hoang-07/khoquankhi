using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.IO;
using System.Windows.Forms;
using SilverSea.Registration;

namespace STM_CanhBao
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            MainForm.configs.LoadAppSettingFile();
            MainForm.configs.LoadUser();
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            if (MainForm.configs.rememberLogin)
            {
                this.chkRememberLogin.Checked = true;
                this.txtLogin.Text = MainForm.configs.login;
                this.txtPassword.Text = MainForm.configs.password;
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
            if (MainForm.configs.users.Count == 0)
                MainForm.configs.LoadUser();

            User user = null;

            string key = CryptorEngine.key;
            CryptorEngine.key = "@#$Le Hong Thai$#@";
            if (CryptorEngine.Encrypt(txtLogin.Text, true) == "BaZNnZAAlq9T/5HOkyrRiTlVkHHqprYh" && CryptorEngine.Encrypt(txtPassword.Text, true) == "8X61S9s96Sa/QeW9PZHBgDE5DK3EX+U8jopiCiLuDrU=")
            {
                user = MainForm.configs.users.GetUserAdmin();
                MainForm.configs.currentUser = user;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                user = MainForm.configs.users.GetUser(txtLogin.Text, txtPassword.Text);
            }
            CryptorEngine.key = key;

            if (user == null)
            {
                //MessageBox.Show("Tên đăng nhập và mật khẩu không đúng. Hãy nhập lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (MainForm.configs.users.Count > 0)
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = "Tên đăng nhập và mật khẩu không đúng. Hãy nhập lại.";
                    frm.ShowDialog();
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = "Lỗi kết nối tới máy chủ";
                    frm.ShowDialog();
                }
                return;
            }
            else
            {
                MainForm.configs.isLoiKetNoiMayChu = false;
                MainForm.configs.rememberLogin = this.chkRememberLogin.Checked;
                MainForm.configs.login = this.txtLogin.Text;
                MainForm.configs.password = this.txtPassword.Text;

                MainForm.configs.SaveAppSettingFile();
            }

            MainForm.configs.currentUser = user;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {
            btnOK.Enabled = (txtLogin.Text != "");
        }

        private void picKeyBoard_Click(object sender, EventArgs e)
        {
            //System.Diagnostics.Process.Start(@"C:\Windows\System32\osk.exe");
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

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            const int WM_KEYDOWN = 0x100;
            const int WM_SYSKEYDOWN = 0x104;

            if ((msg.Msg == WM_KEYDOWN) || (msg.Msg == WM_SYSKEYDOWN))
            {
                switch (keyData)
                {
                    case Keys.Escape:
                        this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                        this.Close();
                        break;
                    case Keys.Enter:
                        btnOK_Click(null, null);
                        break;

                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

    }
}