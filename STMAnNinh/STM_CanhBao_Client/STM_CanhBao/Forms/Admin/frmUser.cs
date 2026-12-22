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
using STM_CanhBao.Data.Repository;
using STM_CanhBao.Models.Users;
using STM_CanhBao.Core.Common;
using STM_CanhBao.Core.Logging;
using STM_CanhBao.Core.Security;

namespace STM_CanhBao.Forms.Admin
{
    public partial class frmUser : Form
    {
        private User currentUser = null;
        private bool isEditMode = false;
        private List<RoleRecord> roles = new List<RoleRecord>();

        public frmUser()
        {
            InitializeComponent();
            LoadRoles();
        }

        // Vai trò lấy từ CSDL; người dùng có đúng 1 vai trò, quyền đi theo vai trò (ba ô dưới chỉ hiển thị quyền của vai trò đang chọn)
        private void LoadRoles()
        {
            try
            {
                roles = AccessManager.ManageableRoles();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong LoadRoles", ex);
                roles = new List<RoleRecord>();
            }
            cbxVaiTro.Items.Clear();
            foreach (RoleRecord r in roles)
                cbxVaiTro.Items.Add(r.Name);

            // bảng quyền dựng từ tbl_permissions, chỉ xem (quyền do Vai trò quyết định)
            try { dgvPermissions.Bind(AppState.configs.Repo.Rbac.GetPermissions().Where(p => AccessManager.AppModules.Contains(p.Module)).ToList(), null); }
            catch (Exception ex) { AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong LoadRoles", ex); }
        }

        private RoleRecord SelectedRole
        {
            get { return cbxVaiTro.SelectedIndex >= 0 && cbxVaiTro.SelectedIndex < roles.Count ? roles[cbxVaiTro.SelectedIndex] : null; }
        }

        private void cbxVaiTro_SelectedIndexChanged(object sender, EventArgs e)
        {
            RoleRecord role = SelectedRole;
            dgvPermissions.SetSelected(role != null ? role.Permissions : null);
            ValidateInputs();
        }

        public frmUser(User user) : this()
        {
            currentUser = user;
            isEditMode = true;
            LoadUserData();
        }

        private void LoadUserData()
        {
            if (currentUser != null)
            {
                txtName.Text = currentUser.Name;
                txtLogin.Text = currentUser.Login;
                // mật khẩu chỉ lưu dạng băm nên không hiển thị được; để trống khi sửa = giữ mật khẩu hiện tại
                txtPassword.Text = "";
                STM_CanhBao.Controls.Common.AppTheme.SetPlaceholder(txtPassword, "Để trống nếu không đổi mật khẩu");
                this.Text = "Sửa người dùng";
                txtDescription.Text = currentUser.Description;
                cbxVaiTro.SelectedIndex = roles.FindIndex(r => r.Id == currentUser.IdNhomUser);   // cập nhật luôn 3 ô quyền
                // chủ sở hữu không tự đổi vai trò của mình (tránh mất quyền quản trị cao nhất)
                cbxVaiTro.Enabled = !(AccessManager.IsOwner && currentUser.ID == AccessManager.currentUser.ID);
                
                // Disable login edit when editing
                txtLogin.Enabled = false;
            }
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            ValidateInputs();
        }

        private void txtLogin_TextChanged(object sender, EventArgs e)
        {
            ValidateInputs();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            ValidateInputs();
        }

        private void ValidateInputs()
        {
            bool isValid = !string.IsNullOrWhiteSpace(txtName.Text) &&
                          !string.IsNullOrWhiteSpace(txtLogin.Text) &&
                          (isEditMode || !string.IsNullOrWhiteSpace(txtPassword.Text)) &&
                          cbxVaiTro.SelectedIndex >= 0;
            
            btnOK.Enabled = isValid;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên người sử dụng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtLogin.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtLogin.Focus();
                    return;
                }

                if (!isEditMode && string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return;
                }

                if (SelectedRole == null)
                {
                    MessageBox.Show("Vui lòng chọn vai trò!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbxVaiTro.Focus();
                    return;
                }

                // Check duplicate login when adding new user
                if (!isEditMode)
                {
                    User existingUser = AccessManager.users.GetUserByLogin(txtLogin.Text);
                    if (existingUser != null)
                    {
                        MessageBox.Show("Tên đăng nhập đã tồn tại! Vui lòng chọn tên khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtLogin.Focus();
                        return;
                    }
                }

                User user = new User();
                if (isEditMode && currentUser != null)
                {
                    user.ID = currentUser.ID;
                }

                user.Name = txtName.Text.Trim();
                user.Login = txtLogin.Text.Trim();
                user.Password = txtPassword.Text;
                user.Description = txtDescription.Text.Trim();
                RoleRecord role = SelectedRole;
                user.IdNhomUser = role.Id;
                user.Permissions = new HashSet<string>(role.Permissions);

                bool result = false;
                if (isEditMode)
                {
                    result = AccessManager.EditUser(currentUser, user);
                    if (result)
                    {
                        MessageBox.Show("Cập nhật người dùng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        AccessManager.LoadUser();
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật người dùng thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    result = AccessManager.AddUser(user);
                    if (result)
                    {
                        MessageBox.Show("Thêm người dùng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        AccessManager.LoadUser();
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Thêm người dùng thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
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
    }
}
