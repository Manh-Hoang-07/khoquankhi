using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.Users;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Security;

namespace STM_AnNinh.Forms.Admin
{
    public partial class frmXoaNhomNguoiDung : Form
    {
        public frmXoaNhomNguoiDung()
        {
            InitializeComponent();
            if (StaticPool.language == "en-US")
            {
                Text = "Delete role";
                lblSectionAccounts.Text = "Accounts that have this role";
                radChuyen.Text = "Move accounts to role";
                radXoa.Text = "Delete these accounts too";
                btnOK.Text = "Delete";
                btnCancel.Text = "Cancel";
            }
        }

        private NhomUser nhomUser = new NhomUser();
        public NhomUser NhomUser
        {
            set { nhomUser = value; }
        }
        private void frmQuestion_Load(object sender, EventArgs e)
        {
            labelMessage.Text = (StaticPool.language != "en-US" ? "Xóa vai trò: " : "Delete role: ") + nhomUser.TenNhom;
            AdminUi.DisplayNhomUsers(cbxTenNhomUser);
            if (cbxTenNhomUser.Items.Count > 0)
                cbxTenNhomUser.SelectedIndex = 0;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (radXoa.Checked)
                {
                    //xoa tài khoản user
                    AccessManager.DeleteUsersOfGroup(nhomUser.ID);
                    //xoa tài khoản nhóm user
                    AppState.Database.Try(() => AppState.configs.Repo.Rbac.DeleteRole(nhomUser.ID));
                    string mota = StaticPool.language != "en-US" ? "Xóa toàn bộ tài khoản liên quan vai trò " : "Delete all accounts related to the role" + nhomUser.TenNhom;
                    ActivityLog.Record("role", "role.delete", mota, target: nhomUser.TenNhom, detail: new { users = "deleted" });
                }
                else if (radChuyen.Checked)
                {
                    //chuyen IDuser sang nhóm ID khac
                    NhomUser nhomUserChuyen = AccessManager.nhomUsers.GetNhomUserByName(cbxTenNhomUser.Text);
                    AccessManager.MoveUsersToGroup(nhomUser.ID, nhomUserChuyen.ID);
                    //xoa tài khoản nhóm user
                    AppState.Database.Try(() => AppState.configs.Repo.Rbac.DeleteRole(nhomUser.ID));
                    string mota = StaticPool.language != "en-US" ? "Chuyển toàn bộ tài khoản liên quan vai trò " : "Transfer all related accounts to role " + nhomUser.TenNhom + StaticPool.language != "en-US" ? "; sang vai trò " : "; to group: " + nhomUserChuyen.TenNhom ;
                    ActivityLog.Record("role", "role.delete", mota, target: nhomUser.TenNhom, detail: new { users = "moved" });
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnOK_Click", ex);
            }
        }

    }
}
