using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using STM_CanhBao.Core;
using STM_CanhBao.Data.Repository;
using STM_CanhBao.Models.Users;
using STM_CanhBao.Controls.Common;
using STM_CanhBao.Core.Common;
using STM_CanhBao.Core.Logging;
using STM_CanhBao.Core.Security;

namespace STM_CanhBao.Forms.Admin
{
    /// <summary>Quản lý người dùng: tìm kiếm + lọc vai trò, nút Thêm ở trên, Sửa/Xóa là icon trên từng dòng (cùng kiểu app Avigilon).</summary>
    public partial class frmUsers : Form
    {
        List<RoleRecord> roles = new List<RoleRecord>();   // roles[i] ứng với mục i+1 của cbxVaiTro (mục 0 = tất cả)

        public frmUsers()
        {
            InitializeComponent();
            AppTheme.SetActionIcon(colEdit, AppTheme.EditBitmap, "Sửa người dùng");
            AppTheme.SetActionIcon(colDelete, AppTheme.DeleteBitmap, "Xóa người dùng");
            AppTheme.EnableActionColumns(dataGridViewUser);
            AppTheme.SetPlaceholder(txtSearch, "Tìm theo tên đăng nhập, tên người dùng...");
        }

        private void frmUsers_Load(object sender, EventArgs e)
        {
            cbxVaiTro.SelectedIndexChanged -= Filter_Changed;   // tránh nạp lại nhiều lần khi đổ danh sách
            cbxVaiTro.Items.Clear();
            cbxVaiTro.Items.Add("Tất cả vai trò");
            try { roles = AccessManager.ManageableRoles().OrderBy(r => r.Name, StringComparer.CurrentCulture).ToList(); }
            catch (Exception ex) { AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong frmUsers_Load", ex); roles = new List<RoleRecord>(); }
            foreach (RoleRecord r in roles) cbxVaiTro.Items.Add(r.Name);
            cbxVaiTro.SelectedIndex = 0;
            cbxVaiTro.SelectedIndexChanged += Filter_Changed;

            LoadUsers(true, -1);
        }

        int SelectedRoleId { get { return cbxVaiTro.SelectedIndex > 0 ? roles[cbxVaiTro.SelectedIndex - 1].Id : 0; } }

        string RoleName(int roleId)
        {
            RoleRecord r = roles.FirstOrDefault(x => x.Id == roleId);
            return r != null ? r.Name : "";
        }

        static bool Contains(string s, string kw)
        {
            return (s ?? "").ToLowerInvariant().IndexOf(kw, StringComparison.Ordinal) >= 0;
        }

        private void LoadUsers(bool reload, int selectId)
        {
            try
            {
                // Kiểm tra kết nối database trước khi load
                if (!AppState.Database.IsConnected()) AppState.Database.CheckConnection();

                if (reload) AccessManager.LoadUser();
                string kw = (txtSearch.Text ?? "").Trim().ToLowerInvariant();
                int roleFilter = SelectedRoleId;

                dataGridViewUser.SuspendLayout();
                dataGridViewUser.Rows.Clear();
                int stt = 0, selectRow = -1;
                foreach (User user in AccessManager.users)
                {
                    if (!roles.Any(r => r.Id == user.IdNhomUser)) continue;   // tài khoản chủ sở hữu chỉ chủ sở hữu thấy
                    if (roleFilter != 0 && user.IdNhomUser != roleFilter) continue;
                    if (kw.Length > 0 && !Contains(user.Login, kw) && !Contains(user.Name, kw) && !Contains(user.Description, kw)) continue;

                    int idx = dataGridViewUser.Rows.Add((++stt).ToString(), user.ID, user.Login, user.Name, RoleName(user.IdNhomUser), user.Description ?? "");
                    if (user.ID == selectId) selectRow = idx;
                }
                dataGridViewUser.ResumeLayout();

                if (selectRow >= 0) dataGridViewUser.CurrentCell = dataGridViewUser[colLogin.Index, selectRow];
                else dataGridViewUser.ClearSelection();
                lblCount.Text = "Tổng số: " + stt + " người dùng";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách người dùng: " + UserError.Text(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong LoadUsers", ex);
            }
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            LoadUsers(false, -1);
        }

        private User UserAt(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dataGridViewUser.RowCount) return null;
            int id = Convert.ToInt32(dataGridViewUser.Rows[rowIndex].Cells[colId.Index].Value);
            return AccessManager.users.GetUserByID(id);
        }

        private void btnThemUser_Click(object sender, EventArgs e)
        {
            try
            {
                using (frmUser frm = new frmUser())
                {
                    if (frm.ShowDialog(this) == DialogResult.OK)
                        LoadUsers(true, -1);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + UserError.Text(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnThemUser_Click", ex);
            }
        }

        private void EditUser(int rowIndex)
        {
            try
            {
                User selectedUser = UserAt(rowIndex);
                if (selectedUser == null) return;
                using (frmUser frm = new frmUser(selectedUser))
                {
                    if (frm.ShowDialog(this) == DialogResult.OK)
                        LoadUsers(true, selectedUser.ID);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + UserError.Text(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong EditUser", ex);
            }
        }

        private void DeleteUser(int rowIndex)
        {
            try
            {
                User selectedUser = UserAt(rowIndex);
                if (selectedUser == null) return;

                // Không cho phép xóa admin
                if (selectedUser.IsSystemRole || (selectedUser.Login ?? "").ToLower() == "admin")
                {
                    MessageBox.Show("Không được phép xóa tài khoản admin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    string.Format("Bạn có chắc chắn muốn xóa người dùng '{0}'?", selectedUser.Name),
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                if (AccessManager.DeleteUser(selectedUser))
                    LoadUsers(true, -1);
                else
                    MessageBox.Show("Xóa người dùng thất bại! Có thể đây là tài khoản admin.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + UserError.Text(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong DeleteUser", ex);
            }
        }

        private void dataGridViewUser_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (e.ColumnIndex == colEdit.Index) EditUser(e.RowIndex);
            else if (e.ColumnIndex == colDelete.Index) DeleteUser(e.RowIndex);
        }

        private void dataGridViewUser_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !(dataGridViewUser.Columns[e.ColumnIndex] is DataGridViewImageColumn))
                EditUser(e.RowIndex);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
