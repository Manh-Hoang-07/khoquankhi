using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM_CanhBao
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
                if (MainForm.configs.currentUser == null)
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
                if (txtMatKhauCu.Text != MainForm.configs.currentUser.Password)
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
                User currentUser = MainForm.configs.currentUser;
                User updatedUser = new User();
                updatedUser.ID = currentUser.ID;
                updatedUser.Name = currentUser.Name;
                updatedUser.Login = currentUser.Login;
                updatedUser.Password = txtMatKhauMoi.Text;
                updatedUser.Description = currentUser.Description;
                updatedUser.QuanLyNguoiDung = currentUser.QuanLyNguoiDung;
                updatedUser.CauHinhHeThong = currentUser.CauHinhHeThong;
                updatedUser.BaoCaoLog = currentUser.BaoCaoLog;

                bool result = MainForm.configs.ChangePassword(currentUser, updatedUser);
                if (result)
                {
                    MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Cập nhật currentUser với mật khẩu mới
                    MainForm.configs.currentUser.Password = txtMatKhauMoi.Text;
                    
                    // Reload user list để đồng bộ
                    MainForm.configs.LoadUser();
                    User reloadedUser = MainForm.configs.users.GetUserByID(currentUser.ID);
                    if (reloadedUser != null)
                    {
                        MainForm.configs.currentUser = reloadedUser;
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
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Configuration.logger.Error(ex.ToString());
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
