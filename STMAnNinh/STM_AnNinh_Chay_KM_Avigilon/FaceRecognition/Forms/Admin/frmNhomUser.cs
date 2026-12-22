using System;
using System.Collections.Generic;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.Users;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Security;

namespace STM_AnNinh.Forms.Admin
{
    /// <summary>Thêm / sửa Vai trò và các quyền (RBAC) của vai trò đó.</summary>
    public partial class frmNhomUser : Form
    {
        public frmNhomUser()
        {
            InitializeComponent();
            if (StaticPool.language == "en-US")
            {
                Text = "Role information";
                lblSectionRole.Text = "Role details";
                label1.Text = "Role name";
                label5.Text = "Description";
                label2.Text = "Role permissions";
                lblHint.Text = "(ticking Add/Edit/Delete also ticks View)";
                btnOK.Text = "Save";
                btnCancel.Text = "Cancel";
            }
        }

        private NhomUser nhomUser = new NhomUser();
        public NhomUser NhomUser
        {
            get { return nhomUser; }
            set { nhomUser = value; }
        }

        private void frmNhomUser_Load(object sender, EventArgs e)
        {
            txtTenNhom.Text = nhomUser.TenNhom;
            txtDescription.Text = nhomUser.GhiChu;
            btnOK.Enabled = txtTenNhom.Text.Trim() != "";
            try
            {
                dgvPermissions.Bind(AccessManager.GetAllPermissions(), nhomUser.Permissions);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong frmNhomUser_Load", ex);
                MessageBox.Show("Không dựng được bảng quyền: " + UserError.Text(ex), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string name = txtTenNhom.Text.Trim();
            if (name != nhomUser.TenNhom)
            {
                if (AccessManager.nhomUsers.GetNhomUserByName(name) != null)
                {
                    MessageBox.Show(StaticPool.language != "en-US" ? "Đã tồn tại Vai trò này. Hãy nhập tên khác." : "This Role already exists. Please enter another name.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            nhomUser.TenNhom = name;
            nhomUser.GhiChu = txtDescription.Text;
            nhomUser.Permissions = dgvPermissions.GetSelected();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            btnOK.Enabled = txtTenNhom.Text.Trim() != "";
        }
    }
}
