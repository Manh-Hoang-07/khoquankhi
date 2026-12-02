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
            try
            {
                // Đảm bảo load user từ database
                if (MainForm.configs.users.Count == 0)
                    MainForm.configs.LoadUser();

                // Kiểm tra input
                if (string.IsNullOrWhiteSpace(txtLogin.Text))
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = "Vui lòng nhập tên đăng nhập.";
                    frm.ShowDialog();
                    txtLogin.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = "Vui lòng nhập mật khẩu.";
                    frm.ShowDialog();
                    txtPassword.Focus();
                    return;
                }

                // Kiểm tra đăng nhập từ database
                User user = MainForm.configs.Authenticate(txtLogin.Text, txtPassword.Text);

                if (user == null)
                {
                    // Thông báo lỗi đăng nhập
                    if (MainForm.configs.users.Count > 0)
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = "Tên đăng nhập và mật khẩu không đúng. Hãy nhập lại.";
                        frm.ShowDialog();
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = "Lỗi kết nối tới máy chủ hoặc không có dữ liệu người dùng.";
                        frm.ShowDialog();
                    }
                    txtLogin.Focus();
                    return;
                }
                else
                {
                    // Đăng nhập thành công
                    MainForm.configs.isLoiKetNoiMayChu = false;
                    MainForm.configs.rememberLogin = this.chkRememberLogin.Checked;
                    MainForm.configs.login = this.txtLogin.Text;
                    MainForm.configs.password = this.chkRememberLogin.Checked ? this.txtPassword.Text : "";

                    MainForm.configs.SaveAppSettingFile();
                    
                    // Set current user
                    MainForm.configs.currentUser = user;
                    
                    Configuration.logger.Information("User logged in: " + user.Name + " (Login: " + user.Login + ")");

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Error during login: " + ex.ToString());
                frmMessage frm = new frmMessage();
                frm.Message = "Lỗi khi đăng nhập: " + ex.Message;
                frm.ShowDialog();
            }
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