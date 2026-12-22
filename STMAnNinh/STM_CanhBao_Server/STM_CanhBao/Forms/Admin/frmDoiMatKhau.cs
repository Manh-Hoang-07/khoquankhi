using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_CanhBao.Core;
using STM_CanhBao.Models.Users;
using STM_CanhBao.Core.Common;
using STM_CanhBao.Core.Logging;
using STM_CanhBao.Core.Security;

namespace STM_CanhBao.Forms.Admin
{
    public partial class frmDoiMatKhau : Form
    {
        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra currentUser
                if (AccessManager.currentUser == null)
                {
                    MessageBox.Show("Bạn chưa đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra input
                if (string.IsNullOrWhiteSpace(txtMatKhauCu.Text))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu cũ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhauCu.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMatKhauMoi.Text))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhauMoi.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtXacNhanMatKhau.Text))
                {
                    MessageBox.Show("Vui lòng xác nhận mật khẩu mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtXacNhanMatKhau.Focus();
                    return;
                }

                // Kiểm tra mật khẩu cũ
                if (!AccessManager.CheckPassword(AccessManager.currentUser, txtMatKhauCu.Text))
                {
                    MessageBox.Show("Mật khẩu cũ không đúng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhauCu.Focus();
                    txtMatKhauCu.SelectAll();
                    return;
                }

                // Kiểm tra mật khẩu mới và xác nhận khớp nhau
                if (txtMatKhauMoi.Text != txtXacNhanMatKhau.Text)
                {
                    MessageBox.Show("Mật khẩu mới và xác nhận không khớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtXacNhanMatKhau.Focus();
                    txtXacNhanMatKhau.SelectAll();
                    return;
                }

                // Kiểm tra mật khẩu mới khác mật khẩu cũ
                if (txtMatKhauMoi.Text == txtMatKhauCu.Text)
                {
                    MessageBox.Show("Mật khẩu mới phải khác mật khẩu cũ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhauMoi.Focus();
                    txtMatKhauMoi.SelectAll();
                    return;
                }

                // Đổi mật khẩu
                User currentUser = AccessManager.currentUser;
                User updatedUser = new User();
                updatedUser.ID = currentUser.ID;
                updatedUser.Name = currentUser.Name;
                updatedUser.Login = currentUser.Login;
                updatedUser.Password = txtMatKhauMoi.Text;
                updatedUser.Description = currentUser.Description;
                updatedUser.Permissions = new HashSet<string>(currentUser.Permissions);

                bool result = AccessManager.ChangePassword(currentUser, updatedUser);
                if (result)
                {
                    MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Reload user list để đồng bộ
                    AccessManager.LoadUser();
                    User reloadedUser = AccessManager.users.GetUserByID(currentUser.ID);
                    if (reloadedUser != null)
                    {
                        AccessManager.currentUser = reloadedUser;
                    }
                    
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Đổi mật khẩu thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + UserError.Text(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnOK_Click", ex);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtMatKhauCu_TextChanged(object sender, EventArgs e)
        {
            ValidateInputs();
        }

        private void txtMatKhauMoi_TextChanged(object sender, EventArgs e)
        {
            ValidateInputs();
        }

        private void txtXacNhanMatKhau_TextChanged(object sender, EventArgs e)
        {
            ValidateInputs();
        }

        private void ValidateInputs()
        {
            bool isValid = !string.IsNullOrWhiteSpace(txtMatKhauCu.Text) &&
                          !string.IsNullOrWhiteSpace(txtMatKhauMoi.Text) &&
                          !string.IsNullOrWhiteSpace(txtXacNhanMatKhau.Text);
            
            btnOK.Enabled = isValid;
        }
    }
}
