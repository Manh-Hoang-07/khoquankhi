using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.IO;
using System.Windows.Forms;
using SilverSea.Registration;
using STM_CanhBao.Core;
using STM_CanhBao.Forms.Main;
using STM_CanhBao.Models.Users;
using STM_CanhBao.Core.Common;
using STM_CanhBao.Core.Logging;
using STM_CanhBao.Core.Security;

namespace STM_CanhBao.Forms.Admin
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            AppState.configs.LoadAppSettingFile();
            AccessManager.LoadUser();
            InitializeComponent();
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
            try
            {
                // Đảm bảo load user từ database
                if (AccessManager.users.Count == 0)
                    AccessManager.LoadUser();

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
                User user = AccessManager.Authenticate(txtLogin.Text, txtPassword.Text);

                if (user == null)
                {
                    // Thông báo lỗi đăng nhập
                    if (AccessManager.users.Count > 0)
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
                    AppState.configs.isLoiKetNoiMayChu = false;
                    AppState.configs.rememberLogin = this.chkRememberLogin.Checked;
                    AppState.configs.login = this.txtLogin.Text;
                    AppState.configs.password = this.chkRememberLogin.Checked ? this.txtPassword.Text : "";

                    AppState.configs.SaveAppSettingFile();
                    
                    // Set current user
                    AccessManager.currentUser = user;
                    
                    AppLog.Add(LogType.Info, LogModule.UI, "Người dùng đăng nhập", data: new { userName = user.Name, login = user.Login });

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Error during login", ex);
                frmMessage frm = new frmMessage();
                frm.Message = "Lỗi khi đăng nhập: " + UserError.Text(ex);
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