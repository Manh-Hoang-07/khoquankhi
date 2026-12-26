
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Models.Users;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Forms.Admin
{
    public partial class frmUser : Form
    {
        public frmUser()
        {
            InitializeComponent();
            Lang.Apply(this);

            // Quyền đi theo vai trò (RBAC): bảng quyền chỉ để xem, muốn đổi quyền thì sửa Vai trò
            if (En)
            {
                this.Text = "Account";
                lblSectionAccount.Text = "Account details";
                label1.Text = "Full name";
                label2.Text = "Username";
                label3.Text = "Password";
                label4.Text = "Role";
                label5.Text = "Description";
                lblQuyen.Text = "Permissions of the role";
                lblHint.Text = "view only";
                btnOK.Text = "Save";
                btnCancel.Text = "Cancel";
            }

            // đường kẻ của mỗi nhóm nối tiếp ngay sau tiêu đề nhóm
            lblHint.Left = lblQuyen.Right + 4;
            FitLine(lineSectionAccount, lblSectionAccount);
            FitLine(lineSectionPermission, lblHint);

            // dấu * đỏ cho ô bắt buộc
            foreach (Label l in new[] { label1, label2, label4 }) MarkRequired(l);
        }

        static bool En { get { return StaticPool.language == "en-US"; } }

        void FitLine(Control line, Control after)
        {
            line.Left = after.Right + 8;
            line.Width = panelBody.ClientSize.Width - 16 - line.Left;
        }

        void MarkRequired(Label l)
        {
            var star = new Label { AutoSize = true, Text = "*", ForeColor = Color.FromArgb(196, 43, 28), Location = new Point(l.Right, l.Top) };
            l.Parent.Controls.Add(star);
        }

        /// <summary>Tiêu đề cửa sổ theo chế độ thêm / sửa.</summary>
        void ApplyMode()
        {
            bool edit = user.ID > 0;
            Text = edit ? (En ? "Edit account" : "Sửa tài khoản") : (En ? "New account" : "Thêm tài khoản");
            if (edit) STM_KhaiThac_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtPassword, En ? "Leave blank to keep the current password" : "Để trống nếu giữ mật khẩu cũ");
            else MarkRequired(label3);   // tài khoản mới bắt buộc có mật khẩu
        }

        private User user = new User();
        public User User
        {
            get { return user; }
            set { user = value; }
        }

        private void frmUser_Load(object sender, EventArgs e)
        {
            ApplyMode();
            try
            {
                AdminUi.DisplayRoles(cbxRole);

                Role role = AccessManager.roles.GetRoleById(user.RoleId);
                if (role != null)
                {
                    cbxRole.Text = role.RoleName;
                }
                // chủ sở hữu không tự đổi vai trò của mình (tránh mất quyền quản trị cao nhất)
                cbxRole.Enabled = !(AccessManager.IsOwner && user.ID == AccessManager.currentUser.ID);
                txtName.Text = user.Name;
                txtLogin.Text = user.Login;
                // mật khẩu chỉ lưu dạng băm nên không hiển thị được; để trống khi sửa = giữ mật khẩu hiện tại
                txtPassword.Text = "";
                txtDescription.Text = user.Description;

                // dựng bảng quyền từ DB rồi hiện quyền của vai trò đang chọn
                dgvPermissions.Bind(AccessManager.GetAllPermissions(), role != null ? role.Permissions : null);
                dgvPermissions.ClearSelection();
                btnOK.Enabled = txtName.Text != "" && txtLogin.Text != "" && cbxRole.SelectedIndex >= 0;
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
                if (AccessManager.users.GetUserByName(txtName.Text) != null)
                {
                    MessageBox.Show(Lang.T("Đã tồn tại Người sử dụng này. Hãy nhập tên khác."), Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (txtLogin.Text != user.Login)
            {
                if (AccessManager.users.GetUserByLogin(txtLogin.Text) != null)
                {
                    MessageBox.Show(Lang.T("Đã tồn tại Người sử dụng với tên truy cập này. Hãy nhập tên truy cập khác."), Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            Role selected = AccessManager.roles.GetRoleByName(cbxRole.Text);
            if (selected == null)
            {
                MessageBox.Show(StaticPool.language != "en-US" ? "Hãy chọn Vai trò cho người dùng." : "Please select a Role for the user.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            user.RoleId = selected.ID;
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

        private void cbxRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            Role role = AccessManager.roles.GetRoleByName(cbxRole.Text);
            dgvPermissions.SetSelected(role != null ? role.Permissions : null);
            txtName_TextChanged(null, null);
        }
    }
}
