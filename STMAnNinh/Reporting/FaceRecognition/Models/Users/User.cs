using System;
using System.Collections.Generic;
using System.Text;

namespace STM_KhaiThac_AnNinh.Models.Users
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
            PasswordHash = "";
            RoleId = 0;
            Description = "";
            Permissions = new HashSet<string>();
        }

        public int ID { get; set; }
        public string Name { get; set; }
        public string Login { get; set; }
        /// <summary>Mật khẩu dạng rõ, CHỈ dùng khi tạo người dùng / đổi mật khẩu (không bao giờ nạp từ DB). Để trống khi sửa = giữ mật khẩu cũ.</summary>
        public string Password { get; set; }
        /// <summary>Mật khẩu đã băm PBKDF2 đúng như lưu trong DB (xem PasswordHasher).</summary>
        public string PasswordHash { get; set; }
        public int RoleId { get; set; }
        /// <summary>Tài khoản còn hoạt động (tbl_users.is_active); false = không đăng nhập được.</summary>
        public bool IsActive { get; set; }
        public string Description { get; set; }
        /// <summary>Mã quyền hiệu lực của người dùng (lấy từ vai trò).</summary>
        public HashSet<string> Permissions { get; set; }

        public bool Has(string permissionCode)
        {
            return Permissions != null && Permissions.Contains(permissionCode);
        }
    }
}
