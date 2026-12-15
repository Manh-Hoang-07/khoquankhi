using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Models.Users;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Forms.Admin
{
    public partial class frmDeleteRole : Form
    {
        public frmDeleteRole()
        {
            InitializeComponent();
            Lang.Apply(this);
            if (StaticPool.language == "en-US")
            {
                Text = "Delete role";
                lblSectionAccounts.Text = "Accounts with this role";
                radChuyen.Text = "Move them to role";
                radXoa.Text = "Delete these accounts too";
                btnOK.Text = "Delete";
                btnCancel.Text = "Cancel";
            }
            radChuyen.CheckedChanged += (s, e) => cbxTargetRole.Enabled = radChuyen.Checked;
        }

        private Role role = new Role();
        public Role Role
        {
            set { role = value; }
        }
        private void frmQuestion_Load(object sender, EventArgs e)
        {
            labelMessage.Text = (StaticPool.language != "en-US" ? "Xóa vai trò: " : "Delete role: ") + role.RoleName;
            AdminUi.DisplayRoles(cbxTargetRole);
            if (cbxTargetRole.Items.Count > 0)
                cbxTargetRole.SelectedIndex = 0;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (radXoa.Checked)
                {
                    //xoa tài khoản user
                    AccessManager.DeleteUsersOfRole(role.ID);
                    //xoa tài khoản nhóm user
                    AppState.Database.Try(() => AppState.configs.Repo.Rbac.DeleteRole(role.ID));
                    string mota = StaticPool.language != "en-US" ? "Xóa toàn bộ tài khoản liên quan vai trò " : "Delete all accounts related to the role" + role.RoleName;
                    ActivityLog.Record("role", "role.delete", mota, target: role.RoleName, detail: new { users = "deleted" });
                }
                else if (radChuyen.Checked)
                {
                    //chuyen IDuser sang nhóm ID khac
                    Role roleTarget = AccessManager.roles.GetRoleByName(cbxTargetRole.Text);
                    AccessManager.MoveUsersToRole(role.ID, roleTarget.ID);
                    //xoa tài khoản nhóm user
                    AppState.Database.Try(() => AppState.configs.Repo.Rbac.DeleteRole(role.ID));
                    string mota = StaticPool.language != "en-US" ? "Chuyển toàn bộ tài khoản liên quan vai trò " : "Transfer all related accounts to role " + role.RoleName + StaticPool.language != "en-US" ? "; sang vai trò " : "; to group: " + roleTarget.RoleName ;
                    ActivityLog.Record("role", "role.delete", mota, target: role.RoleName, detail: new { users = "moved" });
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnOK_Click", ex);
            }
        }

    }
}
