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
using STM_KhaiThac_AnNinh.Models.NguoiDung;

namespace STM_KhaiThac_AnNinh.Forms.HeThong
{
    public partial class frmDeleteRole : Form
    {
        public frmDeleteRole()
        {
            InitializeComponent();
        }

        private Role role = new Role();
        public Role Role
        {
            set { role = value; }
        }
        private void frmQuestion_Load(object sender, EventArgs e)
        {
            this.TopMost = true;
            labelMessage.Text = StaticPool.language != "en-US" ? "Tùy chọn khi xóa vai trò: " : "Option to delete: " + role.RoleName;
            MainForm.configs.DisplayRoles(cbxTargetRole);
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
                    MainForm.configs.DeleteUsersOfRole(role.ID);
                    //xoa tài khoản nhóm user
                    MainForm.configs.Try(() => MainForm.configs.Repo.Rbac.DeleteRole(role.ID));
                    string mota = StaticPool.language != "en-US" ? "Xóa toàn bộ tài khoản liên quan vai trò " : "Delete all accounts related to the role" + role.RoleName;
                    MainForm.configs.GhiLog(mota);
                }
                else if (radChuyen.Checked)
                {
                    //chuyen IDuser sang nhóm ID khac
                    Role roleTarget = MainForm.configs.roles.GetRoleByName(cbxTargetRole.Text);
                    MainForm.configs.MoveUsersToRole(role.ID, roleTarget.ID);
                    //xoa tài khoản nhóm user
                    MainForm.configs.Try(() => MainForm.configs.Repo.Rbac.DeleteRole(role.ID));
                    string mota = StaticPool.language != "en-US" ? "Chuyển toàn bộ tài khoản liên quan vai trò " : "Transfer all related accounts to role " + role.RoleName + StaticPool.language != "en-US" ? "; sang vai trò " : "; to group: " + roleTarget.RoleName ;
                    MainForm.configs.GhiLog(mota);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

    }
}
