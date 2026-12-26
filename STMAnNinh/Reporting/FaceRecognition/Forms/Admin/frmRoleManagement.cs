using STM_KhaiThac_AnNinh.Core.Ui;
using System;
using System.Linq;
using System.Windows.Forms;
using FontAwesome.Sharp;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Models.Users;
using STM_KhaiThac_AnNinh.Controls.Common;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Forms.Admin
{
    /// <summary>Quản lý vai trò (nhóm quyền): nút Thêm phía trên danh sách, Sửa/Xóa là icon trên từng dòng.</summary>
    public partial class frmRoleManagement : Form
    {

        static bool En { get { return StaticPool.language == "en-US"; } }
        static string T(string vi, string en) { return En ? en : vi; }

        public frmRoleManagement()
        {
            InitializeComponent();
            dgvRoles.EnableDoubleBuffer();   // cuộn bảng cho mượt
            Lang.Apply(this);
            if (En) Text = "Role management";

            AppTheme.SetActionIcon(colEdit, IconChar.PenToSquare, AppTheme.EditIcon, T("Sửa vai trò", "Edit role"));
            AppTheme.SetActionIcon(colDelete, IconChar.TrashCan, AppTheme.DeleteIcon, T("Xóa vai trò", "Delete role"));
            AppTheme.EnableActionColumns(dgvRoles);

            colStt.HeaderText = T("STT", "No.");
            colRoleName.HeaderText = T("Tên vai trò", "Role name");
            colDescription.HeaderText = T("Mô tả", "Description");
            colUserCount.HeaderText = T("Số tài khoản", "Accounts");
            btnAdd.Text = T("Thêm vai trò", "Add role");
            btnClose.Text = T("Đóng", "Close");
        }

        void frmRoleManagement_Load(object sender, EventArgs e)
        {
            STM_KhaiThac_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtSearch, T("Tìm theo tên vai trò...", "Search by role name..."));
            LoadRoles(null);
        }

        void LoadRoles(string selectName)
        {
            string kw = (txtSearch.Text ?? "").Trim().ToLowerInvariant();
            var userCount = AccessManager.VisibleUsers().GroupBy(u => u.RoleId).ToDictionary(g => g.Key, g => g.Count());

            dgvRoles.SuspendLayout();
            dgvRoles.Rows.Clear();
            int i = 0, selectRow = -1;
            foreach (var r in AccessManager.ManageableRoles().OrderBy(x => x.Name, StringComparer.CurrentCulture))
            {
                if (kw.Length > 0 &&
                    (r.Name ?? "").ToLowerInvariant().IndexOf(kw, StringComparison.Ordinal) < 0 &&
                    (r.Description ?? "").ToLowerInvariant().IndexOf(kw, StringComparison.Ordinal) < 0) continue;

                int count;
                userCount.TryGetValue(r.Id, out count);
                int idx = dgvRoles.Rows.Add((++i).ToString(), r.Name, r.Description ?? "", count.ToString());
                if (selectName != null && r.Name == selectName) selectRow = idx;
            }
            dgvRoles.ResumeLayout();

            if (selectRow >= 0) dgvRoles.CurrentCell = dgvRoles[1, selectRow];
            else if (dgvRoles.RowCount > 0) dgvRoles.ClearSelection();

            lblCount.Text = En ? "Total: " + i + " role(s)" : "Tổng số: " + i + " vai trò";
        }

        void txtSearch_TextChanged(object sender, EventArgs e) { LoadRoles(null); }

        Role FindRole(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvRoles.RowCount) return null;
            return AccessManager.roles.GetRoleByName(Convert.ToString(dgvRoles.Rows[rowIndex].Cells["colRoleName"].Value));
        }

        void btnAdd_Click(object sender, EventArgs e)
        {
            using (frmRole frm = new frmRole())
            {
                if (frm.ShowDialog(this) == DialogResult.OK && AccessManager.AddRole(frm.Role))
                    LoadRoles(frm.Role.RoleName);
            }
        }

        void EditRole(int rowIndex)
        {
            Role role = FindRole(rowIndex);
            if (role == null) return;
            if (AccessManager.IsOwnerRole(role.ID))
            {
                MessageBox.Show(this, T("Vai trò Chủ sở hữu luôn có mọi quyền nên không sửa được.", "The Owner role always has every permission and cannot be edited."),
                    T("Thông báo", "Message"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (frmRole frm = new frmRole())
            {
                frm.Role = role;
                if (frm.ShowDialog(this) == DialogResult.OK && AccessManager.EditRole(role, frm.Role))
                    LoadRoles(frm.Role.RoleName);
            }
        }

        void DeleteRole(int rowIndex)
        {
            Role role = FindRole(rowIndex);
            if (role == null) return;
            if (role.IsSystem)
            {
                MessageBox.Show(this, T("Vai trò hệ thống không xóa được.", "System roles cannot be deleted."),
                    T("Thông báo", "Message"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (role.ID == AccessManager.currentUser.RoleId)
            {
                using (frmMessage msg = new frmMessage())
                {
                    msg.Message = T("Tài khoản đang sử dụng nằm trong vai trò này, do đó không xóa được",
                                    "The account currently in use has this role, so it cannot be deleted");
                    msg.ShowDialog(this);
                }
                return;
            }

            using (frmDeleteRole frm = new frmDeleteRole())
            {
                frm.Role = role;
                if (frm.ShowDialog(this) == DialogResult.OK)
                    LoadRoles(null);
            }
        }

        void dgvRoles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string col = dgvRoles.Columns[e.ColumnIndex].Name;
            if (col == "colEdit") EditRole(e.RowIndex);
            else if (col == "colDelete") DeleteRole(e.RowIndex);
        }

        void dgvRoles_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !(dgvRoles.Columns[e.ColumnIndex] is DataGridViewImageColumn))
                EditRole(e.RowIndex);
        }

        void btnClose_Click(object sender, EventArgs e) { Close(); }
    }
}
