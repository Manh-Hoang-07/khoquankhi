using System;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Users;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Core.Logging
{
    /// <summary>Nhật ký thao tác của người dùng (bảng tbl_logs), khác với AppLog là log kỹ thuật.</summary>
    public static class ActivityLog
    {
        /// <summary>Ghi thao tác của người dùng hiện tại (dùng tham số, an toàn với dấu ').</summary>
        public static bool Write(string description)
        {
            Configuration configs = AppState.configs;
            User user = AccessManager.currentUser;
            return AppState.Database.Try(() => configs.Repo.Logs.Write(configs.thisComputerIP, DateTime.Now, user != null ? user.Login : "", user != null ? user.Name : "", description));
        }
    }
}
