using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using FontAwesome.Sharp;
using STM_KhaiThac_AnNinh.Controls;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Models.Users;

namespace STM_KhaiThac_AnNinh.Forms.Admin
{
    /// <summary>Quản lý tài khoản: danh sách + tìm kiếm + lọc theo vai trò. Nút Thêm nằm phía trên danh sách, Sửa/Xóa là icon trên từng dòng.</summary>
    public partial class frmAccountManagement : Form
    {

        static bool En { get { return StaticPool.language == "en-US"; } }
        static string T(string vi, string en) { return En ? en : vi; }

        List<int> roleIds = new List<int>();   // roleIds[i] = id vai trò của mục i+1 trong cbxRole (mục 0 = tất cả)

        public frmAccountManagement()
        {
            InitializeComponent();
            if (En) Text = "Account management";

            AppTheme.SetActionIcon(colEdit, IconChar.PenToSquare, AppTheme.EditIcon, T("Sửa tài khoản", "Edit account"));
            AppTheme.SetActionIcon(colDelete, IconChar.TrashCan, AppTheme.DeleteIcon, T("Xóa tài khoản", "Delete account"));
            AppTheme.EnableActionColumns(dgvAccounts);

            colStt.HeaderText = T("STT", "No.");
            colLogin.HeaderText = T("Tên đăng nhập", "Username");
            colName.HeaderText = T("Tên tài khoản", "Account name");
            colRole.HeaderText = T("Vai trò", "Role");
            colDescription.HeaderText = T("Mô tả", "Description");
            btnAdd.Text = T("Thêm tài khoản", "Add account");
            btnRoles.Text = T("Quản lý vai trò", "Manage roles");
            btnClose.Text = T("Đóng", "Close");
        }

        void frmAccountManagement_Load(object sender, EventArgs e)
        {
            STM_KhaiThac_AnNinh.Controls.AppTheme.SetPlaceholder(txtSearch, T("Tìm theo tên đăng nhập, tên tài khoản...", "Search by username or name..."));
            LoadRoleFilter();
            LoadAccounts(null);
        }

        /// <summary>Mở form Quản lý vai trò; đóng lại thì nạp lại bộ lọc vai trò và danh sách (tên vai trò / số tài khoản có thể đã đổi).</summary>
        void btnRoles_Click(object sender, EventArgs e)
        {
            using (frmRoleManagement frm = new frmRoleManagement())
                frm.ShowDialog(this);
            AppState.configs.LoadUsers();
            LoadRoleFilter();
            LoadAccounts(null);
        }

        void LoadRoleFilter()
        {
            int keepId = cbxRole.SelectedIndex > 0 && cbxRole.SelectedIndex - 1 < roleIds.Count ? roleIds[cbxRole.SelectedIndex - 1] : 0;
            cbxRole.SelectedIndexChanged -= Filter_Changed; // tránh lọc nhiều lần khi nạp danh sách
            cbxRole.Items.Clear();
            cbxRole.Items.Add(T("Tất cả vai trò", "All roles"));
            roleIds.Clear();
            foreach (var r in AppState.configs.VisibleRoles().OrderBy(x => x.Name, StringComparer.CurrentCulture))
            {
                cbxRole.Items.Add(r.Name);
                roleIds.Add(r.Id);
            }
            int keepIdx = roleIds.IndexOf(keepId);
            cbxRole.SelectedIndex = keepIdx >= 0 ? keepIdx + 1 : 0;
            cbxRole.SelectedIndexChanged += Filter_Changed;
        }

        /// <summary>Id vai trò đang lọc; 0 = tất cả.</summary>
        int SelectedRoleId { get { return cbxRole.SelectedIndex > 0 ? roleIds[cbxRole.SelectedIndex - 1] : 0; } }

        void LoadAccounts(string selectLogin)
        {
            string kw = (txtSearch.Text ?? "").Trim().ToLowerInvariant();
            int roleFilter = SelectedRoleId;

            dgvAccounts.SuspendLayout();
            dgvAccounts.Rows.Clear();
            int i = 0, selectRow = -1;
            foreach (var u in AppState.configs.VisibleUsers().OrderBy(x => x.Name, StringComparer.CurrentCulture))
            {
                if (roleFilter != 0 && u.RoleId != roleFilter) continue;
                if (kw.Length > 0 &&
                    (u.Login ?? "").ToLowerInvariant().IndexOf(kw, StringComparison.Ordinal) < 0 &&
                    (u.Name ?? "").ToLowerInvariant().IndexOf(kw, StringComparison.Ordinal) < 0 &&
                    (u.Description ?? "").ToLowerInvariant().IndexOf(kw, StringComparison.Ordinal) < 0) continue;

                Role role = AppState.configs.roles.GetRoleById(u.RoleId);
                int idx = dgvAccounts.Rows.Add((++i).ToString(), u.Login, u.Name, role != null ? role.RoleName : "", u.Description ?? "");
                if (selectLogin != null && u.Login == selectLogin) selectRow = idx;
            }
            dgvAccounts.ResumeLayout();

            if (selectRow >= 0) dgvAccounts.CurrentCell = dgvAccounts[1, selectRow];
            else if (dgvAccounts.RowCount > 0) dgvAccounts.ClearSelection();

            lblCount.Text = En ? "Total: " + i + " account(s)" : "Tổng số: " + i + " tài khoản";
        }

        void Filter_Changed(object sender, EventArgs e) { LoadAccounts(null); }

        User FindUser(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvAccounts.RowCount) return null;
            string login = Convert.ToString(dgvAccounts.Rows[rowIndex].Cells["colLogin"].Value);
            return AppState.configs.users.GetUserByLogin(login);
        }

        void btnAdd_Click(object sender, EventArgs e)
        {
            Role role = SelectedRoleId != 0 ? AppState.configs.roles.GetRoleById(SelectedRoleId) : null;
            if (role == null && AppState.configs.roles.Count > 0) role = AppState.configs.roles[0];

            User userNew = new User();
            if (role != null)
            {
                userNew.RoleId = role.ID;
                userNew.Permissions = new HashSet<string>(role.Permissions);
            }

            using (frmUser frm = new frmUser())
            {
                frm.User = userNew;
                if (frm.ShowDialog(this) == DialogResult.OK && AppState.configs.AddUser(frm.User))
                    LoadAccounts(frm.User.Login);
            }
        }

        void EditAccount(int rowIndex)
        {
            User user = FindUser(rowIndex);
            if (user == null) return;
            using (frmUser frm = new frmUser())
            {
                frm.User = user;
                if (frm.ShowDialog(this) == DialogResult.OK && AppState.configs.EditUser(user, frm.User))
                    LoadAccounts(frm.User.Login);
            }
        }

        void DeleteAccount(int rowIndex)
        {
            User user = FindUser(rowIndex);
            if (user == null) return;
            // DeleteUser tự báo khi xóa tài khoản đang đăng nhập và tự hỏi xác nhận
            if (AppState.configs.DeleteUser(user))
                LoadAccounts(null);
        }

        void dgvAccounts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string col = dgvAccounts.Columns[e.ColumnIndex].Name;
            if (col == "colEdit") EditAccount(e.RowIndex);
            else if (col == "colDelete") DeleteAccount(e.RowIndex);
        }

        void dgvAccounts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !(dgvAccounts.Columns[e.ColumnIndex] is DataGridViewImageColumn))
                EditAccount(e.RowIndex);
        }

        void btnClose_Click(object sender, EventArgs e) { Close(); }
    }
}
