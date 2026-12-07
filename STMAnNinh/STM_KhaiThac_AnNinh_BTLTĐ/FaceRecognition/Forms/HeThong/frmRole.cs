using System;
using System.Collections.Generic;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Models.NguoiDung;

namespace STM_KhaiThac_AnNinh.Forms.HeThong
{
    /// <summary>Thêm / sửa Vai trò và các quyền (RBAC) của vai trò đó.</summary>
    public partial class frmRole : Form
    {
        public frmRole()
        {
            InitializeComponent();
            if (StaticPool.language == "en-US")
            {
                Text = "Role";
                label1.Text = "Role name";
                label5.Text = "Description";
                label2.Text = "Role permissions";
                lblHint.Text = "(ticking Add/Edit/Delete also ticks View)";
                btnOK.Text = "OK";
                btnCancel.Text = "Cancel";
            }
            lblHint.Left = label2.Right + 8;
        }

        private Role role = new Role();
        public Role Role
        {
            get { return role; }
            set { role = value; }
        }

        private void frmRole_Load(object sender, EventArgs e)
        {
            txtRoleName.Text = role.RoleName;
            txtDescription.Text = role.GhiChu;
            btnOK.Enabled = txtRoleName.Text.Trim() != "";
            try
            {
                dgvPermissions.Bind(MainForm.configs.GetAllPermissions(), role.Permissions);
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                MessageBox.Show("Không dựng được bảng quyền: " + ex.Message, StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string name = txtRoleName.Text.Trim();
            if (name != role.RoleName)
            {
                if (MainForm.configs.roles.GetRoleByName(name) != null)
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
