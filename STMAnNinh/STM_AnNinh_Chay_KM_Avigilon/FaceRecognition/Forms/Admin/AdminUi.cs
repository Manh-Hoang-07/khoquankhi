using System;
using System.Linq;
using System.Windows.Forms;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Models.Users;

namespace STM_AnNinh.Forms.Admin
{
    /// <summary>Phần giao diện dùng chung của các màn quản trị người dùng / vai trò.</summary>
    public static class AdminUi
    {
        /// <summary>Hỏi xác nhận rồi xóa tài khoản; true nếu đã xóa.</summary>
        public static bool DeleteUser(User user)
        {
            if (user == AccessManager.currentUser)
            {
                MessageBox.Show("Không thể xóa Người sử dụng đang đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (MessageBox.Show("Bạn có thực sự muốn xóa Người sử dụng này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return false;
            return AccessManager.DeleteUser(user);
        }

        public static void DisplayNhomUsers(DataGridView dataGridView, string currentTenNhom)
        {
            try
            {
                dataGridView.Rows.Clear();
                int i = 1;
                dataGridView.Rows.Add(i.ToString(), StaticPool.language != "en-US" ? "TẤT CẢ" : "ALL", "");
                foreach (RoleRecord r in AccessManager.ManageableRoles().OrderBy(x => x.Name, StringComparer.CurrentCulture))
                {
                    i++;
                    dataGridView.Rows.Add(i.ToString(), r.Name, r.Description ?? "");

                    if (r.Name == currentTenNhom)
                        dataGridView.CurrentCell = dataGridView[0, i - 1];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading and diplay table NhomUser: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong DisplayNhomUsers", ex);
            }
        }
        public static void DisplayNhomUsers(ComboBox cbxTenNhom)
        {
            try
            {
                cbxTenNhom.Items.Clear();
                foreach (RoleRecord r in AccessManager.ManageableRoles().OrderBy(x => x.Name, StringComparer.CurrentCulture))
                    cbxTenNhom.Items.Add(r.Name);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading and diplay table NhomUser: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong DisplayNhomUsers", ex);
            }
        }

        // Display User
        public static void DisplayUsers(DataGridView dataGridView, string currentLogin)
        {
            try
            {
                dataGridView.Rows.Clear();
                int i = 0;
                foreach (UserRecord r in AccessManager.ManageableUsers().OrderBy(x => x.Name, StringComparer.CurrentCulture))
                {
                    i++;
                    NhomUser nhom = AccessManager.nhomUsers.GetNhomUserByID(r.RoleId);
                    string login = r.Login;
                    dataGridView.Rows.Add(i.ToString(), r.Name, login, nhom != null ? nhom.TenNhom : "", r.Description ?? "");

                    if (login == currentLogin)
                        dataGridView.CurrentCell = dataGridView[0, i - 1];
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong DisplayUsers", ex);
            }
        }

        public static void DisplayUsers(DataGridView dataGridView, string currentLogin, int idNhomUser)
        {
            try
            {
                dataGridView.Rows.Clear();
                int i = 0;
                foreach (UserRecord r in AppState.configs.Repo.Rbac.GetUsersOfRole(idNhomUser))
                {
                    i++;
                    string login = r.Login;
                    dataGridView.Rows.Add(i.ToString(), r.Name, login, AccessManager.nhomUsers.GetNhomUserByID(idNhomUser).TenNhom, r.Description ?? "");

                    if (login == currentLogin)
                        dataGridView.CurrentCell = dataGridView[0, i - 1];
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong DisplayUsers", ex);
            }
        }
    }
}
