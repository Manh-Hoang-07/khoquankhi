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
                MessageBox.Show("Không hiển thị được danh sách nhóm người dùng. " + UserError.Text(ex), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong DisplayNhomUsers", ex);
            }
        }
    }
}
