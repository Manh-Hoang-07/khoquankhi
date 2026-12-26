using System;
using System.Collections.Generic;
using System.Text;

namespace STM_CanhBao.Models.Users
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
            IdNhomUser = -1;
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
        /// <summary>Id vai trò của người dùng (-1 nếu chưa có).</summary>
        public int IdNhomUser { get; set; }
        /// <summary>Vai trò hệ thống (không cho xóa người dùng thuộc vai trò này).</summary>
        public bool IsSystemRole { get; set; }
        public string Description { get; set; }
        /// <summary>Mã quyền hiệu lực của người dùng (lấy từ vai trò).</summary>
        public HashSet<string> Permissions { get; set; }

        public bool Has(string permissionCode)
        {
            return Permissions != null && Permissions.Contains(permissionCode);
        }
    }
}