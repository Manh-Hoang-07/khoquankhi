using System;
using System.Collections.Generic;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Models.Users;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Forms.Admin
{
    /// <summary>Thêm / sửa Vai trò và các quyền (RBAC) của vai trò đó.</summary>
    public partial class frmRole : Form
    {
        public frmRole()
        {
            InitializeComponent();
            Lang.Apply(this);
            if (StaticPool.language == "en-US")
            {
                Text = "Role information";
                lblSectionRole.Text = "Role details";
                label1.Text = "Role name";
                label5.Text = "Description";
                label2.Text = "Role permissions";
                lblHint.Text = "ticking Add / Edit / Delete also ticks View";
                btnOK.Text = "Save";
                btnCancel.Text = "Cancel";
            }
        }

        private Role role = new Role();
        public Role Role
        {
            get { return role; }
            set { role = value; }
        }

        private void frmRole_Load(object sender, EventArgs e)
        {
            Text = role.ID > 0 ? (StaticPool.language == "en-US" ? "Edit role" : "Sửa vai trò") : (StaticPool.language == "en-US" ? "New role" : "Thêm vai trò");
            txtRoleName.Text = role.RoleName;
            txtDescription.Text = role.GhiChu;
            btnOK.Enabled = txtRoleName.Text.Trim() != "";
            try
            {
                dgvPermissions.Bind(AccessManager.GetAllPermissions(), role.Permissions);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong frmRole_Load", ex);
                MessageBox.Show(Lang.T("Không dựng được bảng quyền: ") + UserError.Text(ex), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string name = txtRoleName.Text.Trim();
            if (name != role.RoleName)
            {
                if (AccessManager.roles.GetRoleByName(name) != null)
                {
                    MessageBox.Show(StaticPool.language != "en-US" ? "Đã tồn tại Vai trò này. Hãy nhập tên khác." : "This Role already exists. Please enter another name.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            role.RoleName = name;
            role.GhiChu = txtDescription.Text;
            role.Permissions = dgvPermissions.GetSelected();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            btnOK.Enabled = txtRoleName.Text.Trim() != "";
        }
    }
}
