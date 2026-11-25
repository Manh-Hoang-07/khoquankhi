using System;
using System.Collections.Generic;
using System.Text;

namespace STM_KhaiThac_AnNinh
{
    /// <summary>Người dùng (tbl_users). Quyền đi theo vai trò (tbl_user_roles → tbl_role_permissions), không lưu riêng.</summary>
    public class User
    {
        public User()
        {
            ID = 0;
            Name = "";
            Login = "";
            Password = "";
            RoleId = 0;
            Description = "";
            WebLogin = "";
            WebPassword = "";
            Permissions = new HashSet<string>();
        }

        public int ID { get; set; }
        public string Name { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public int RoleId { get; set; }
        public string Description { get; set; }
        public string WebLogin { get; set; }
        public string WebPassword { get; set; }
        /// <summary>Mã quyền hiệu lực của người dùng (lấy từ vai trò).</summary>
        public HashSet<string> Permissions { get; set; }

        public bool Has(string permissionCode)
        {
            return Permissions != null && Permissions.Contains(permissionCode);
        }
    }
}
