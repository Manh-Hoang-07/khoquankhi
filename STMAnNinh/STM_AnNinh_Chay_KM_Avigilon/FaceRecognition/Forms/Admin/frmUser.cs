
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.Users;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Forms.Admin
{
    public partial class frmUser : Form
    {
        public frmUser()
        {
            InitializeComponent();

            // Quyền đi theo vai trò (RBAC): bảng quyền chỉ để xem, muốn đổi quyền thì sửa Vai trò
            if (StaticPool.language == "en-US")
            {
                this.Text = "Account";
                label1.Text = "Full name";
                lblSectionAccount.Text = "Account details";
                label2.Text = "Username";
                label3.Text = "Password";
                label4.Text = "Role";
                label5.Text = "Description";
                lblQuyen.Text = "Permissions of the role";
                lblHint.Text = "view only";
                btnOK.Text = "Save";
                btnCancel.Text = "Cancel";
            }
        }

        private User user = new User();
        public User User
        {
            get { return user; }
            set { user = value; }
        }

        private void frmUser_Load(object sender, EventArgs e)
        {
            try
            {
                AppState.configs.DisplayNhomUsers(cbxTenNhom);

                NhomUser role = AppState.configs.nhomUsers.GetNhomUserByID(user.IdNhomUser);
                if (role != null)
                {
                    cbxTenNhom.Text = role.TenNhom;
                }
                // chủ sở hữu không tự đổi vai trò của mình (tránh mất quyền quản trị cao nhất)
                cbxTenNhom.Enabled = !(AppState.configs.IsOwner && user.ID == AppState.configs.currentUser.ID);
                txtName.Text = user.Name;
                txtLogin.Text = user.Login;
                // mật khẩu chỉ lưu dạng băm nên không hiển thị được; để trống khi sửa = giữ mật khẩu hiện tại
                txtPassword.Text = "";
                if (user.ID > 0) new ToolTip().SetToolTip(txtPassword, "Để trống nếu không đổi mật khẩu");
                txtDescription.Text = user.Description;

                // dựng bảng quyền từ DB rồi hiện quyền của vai trò đang chọn
                dgvPermissions.Bind(AppState.configs.GetAllPermissions(), role != null ? role.Permissions : null);
                dgvPermissions.ClearSelection();
                btnOK.Enabled = txtName.Text != "" && txtLogin.Text != "" && cbxTenNhom.SelectedIndex >= 0;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong frmUser_Load", ex);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtName.Text != user.Name)
            {
                if (AppState.configs.users.GetUserByName(txtName.Text) != null)
                {
                    MessageBox.Show("Đã tồn tại Người sử dụng này. Hãy nhập tên khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (txtLogin.Text != user.Login)
            {
                if (AppState.configs.users.GetUserByLogin(txtLogin.Text) != null)
                {
                    MessageBox.Show("Đã tồn tại Người sử dụng với tên truy cập này. Hãy nhập tên truy cập khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (user.ID <= 0 && txtPassword.Text == "")
            {
                MessageBox.Show(StaticPool.language != "en-US" ? "Hãy nhập mật khẩu cho người dùng mới." : "Please enter a password for the new user.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            user.Name = txtName.Text;
            user.Login = txtLogin.Text;
            user.Password = txtPassword.Text;
            NhomUser selected = AppState.configs.nhomUsers.GetNhomUserByName(cbxTenNhom.Text);
            if (selected == null)
            {
                MessageBox.Show(StaticPool.language != "en-US" ? "Hãy chọn Vai trò cho người dùng." : "Please select a Role for the user.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            user.IdNhomUser = selected.ID;
            user.Description = txtDescription.Text;
            user.Permissions = new HashSet<string>(selected.Permissions); // quyền theo vai trò

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if (txtName.Text != "" && txtLogin.Text != "")
                btnOK.Enabled = true;
            else
                btnOK.Enabled = false;
        }

        private void cbxTenNhom_SelectedIndexChanged(object sender, EventArgs e)
        {
            NhomUser role = AppState.configs.nhomUsers.GetNhomUserByName(cbxTenNhom.Text);
            dgvPermissions.SetSelected(role != null ? role.Permissions : null);
            txtName_TextChanged(null, null);
        }
    }
}
