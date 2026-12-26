using System;
using System.Linq;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Models.Users;

namespace STM_KhaiThac_AnNinh.Forms.Admin
{
    /// <summary>Phần giao diện dùng chung của các màn quản trị người dùng / vai trò.</summary>
    public static class AdminUi
    {
        /// <summary>Hỏi xác nhận rồi xóa tài khoản; true nếu đã xóa.</summary>
        public static bool DeleteUser(User user)
        {
            if (user == AccessManager.currentUser)
            {
                MessageBox.Show(Lang.T("Không thể xóa Người sử dụng đang đăng nhập."), Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (MessageBox.Show(Lang.T("Bạn có thực sự muốn xóa Người sử dụng này?"), Lang.T("Thông báo"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return false;
            return AccessManager.DeleteUser(user);
        }

        public static void DisplayRoles(ComboBox cbxRole)
        {
            try
            {
                cbxRole.Items.Clear();
                foreach (RoleRecord r in AccessManager.ManageableRoles().OrderBy(x => x.Name, StringComparer.CurrentCulture))
                    cbxRole.Items.Add(r.Name);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không hiển thị được danh sách vai trò. " + UserError.Text(ex), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong DisplayRoles", ex);
            }
        }
    }
}
