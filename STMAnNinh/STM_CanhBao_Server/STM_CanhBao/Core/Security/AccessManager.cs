using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Xml;
using System.Windows.Forms;
using System.Reflection;
using System.ComponentModel;
using System.Data;
using Serilog;
using SilverSea.Untilities;
using Pg;
using SilverSea.Registration;
using System.Web.UI.WebControls;
using STM_CanhBao.Data.Repository;
using STM_CanhBao.Integration.Mqtt;
using STM_CanhBao.Models.Domain;
using STM_CanhBao.Models.Users;
using STM_CanhBao.Integration.Io;
using STM_CanhBao.Core.Logging;
using STM_CanhBao.Data.Connection;
using STM_CanhBao;
using STM_CanhBao.Core;
using STM_CanhBao.Core.Common;
using STM_CanhBao.Core.Reports;
using STM_CanhBao.Core.Ui;

namespace STM_CanhBao.Core.Security
{
    public static class AccessManager
    {
        static Repositories Repo { get { return AppState.configs.Repo; } }

        public static User currentUser = null;

        // Quyền, vai trò, người dùng thuộc các module này mới hiển thị / đăng nhập được trong ứng dụng
        /// <summary>Module của phần mềm này.</summary>
        public const string AppModule = "canhbao_xuly";
        // Module mà phần mềm này thấy quyền, vai trò. Giá trị cuối là tên cũ (trước V004), giữ để chạy được với CSDL chưa nâng cấp.
        public static readonly string[] AppModules = { "common", "canhbao", AppModule, "canhbao_server" };

        // users collection
        public static readonly UserCollection users = new UserCollection();     
        public static List<RoleRecord> VisibleRoles()
        {
            return Repo.Rbac.GetRoles().Where(r => AppModules.Contains(r.Module)).ToList();
        }

        public static List<UserRecord> VisibleUsers()
        {
            var ids = new HashSet<int>(VisibleRoles().Select(r => r.Id));
            return Repo.Rbac.GetUsers().Where(u => ids.Contains(u.RoleId)).ToList();
        }

        /// <summary>Người đang đăng nhập có vai trò Chủ sở hữu.</summary>
        public static bool IsOwner
        {
            get
            {
                if (currentUser == null) return false;
                var r = Repo.Rbac.GetRole(currentUser.IdNhomUser);
                return r != null && r.Code == RbacRepository.OwnerRoleCode;
            }
        }

        /// <summary>Vai trò được xem / gán ở màn quản trị: vai trò Chủ sở hữu chỉ chủ sở hữu thấy.</summary>
        public static List<RoleRecord> ManageableRoles()
        {
            bool owner = IsOwner;
            return VisibleRoles().Where(r => owner || r.Code != RbacRepository.OwnerRoleCode).ToList();
        }
        // Load Users (đăng nhập và mật khẩu lưu mã hóa bằng CryptorEngine; quyền lấy từ vai trò)
        public static void LoadUser()
        {
            UpgradeLegacyCredentials();

            users.Clear();
            try
            {
                List<RoleRecord> roles = VisibleRoles();
                foreach (UserRecord r in VisibleUsers())
                {
                    User user = new User();
                    user.ID = r.Id;
                    user.Name = r.Name;
                    user.Login = r.Login;
                    user.PasswordHash = r.PasswordHash;   // chỉ giữ chuỗi băm, không có mật khẩu dạng rõ trong bộ nhớ
                    user.IdNhomUser = r.RoleId;   // id vai trò (-1 nếu chưa có)
                    user.Description = r.Description ?? "";

                    RoleRecord role = roles.Find(x => x.Id == r.RoleId);
                    user.IsSystemRole = role != null && role.IsSystem;

                    user.Permissions = new HashSet<string>(r.Permissions);

                    users.Add(user);
                }
            }
            catch (Exception ex)
            {
                ErrorReporter.Report("Error while loading table User: " + ex.Message);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong LoadUser", ex);
            }
        }

        // Add User: người dùng có đúng 1 vai trò (user.IdNhomUser), quyền đi theo vai trò
        public static bool AddUser(User user)
        {
            try
            {
                var rec = new UserRecord
                {
                    Name = user.Name ?? "",
                    Login = user.Login ?? "",
                    PasswordHash = PasswordHasher.Hash(user.Password ?? ""),
                    Description = user.Description ?? ""
                };
                if (string.IsNullOrEmpty(user.Password)) return false;   // tài khoản mới bắt buộc có mật khẩu
                int newId = Repo.Rbac.AddUser(rec, user.IdNhomUser);
                if (newId > 0)
                {
                    user.ID = newId;
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while add table User", ex);
                return false;
            }
        }

        // Update user: tên, đăng nhập, mật khẩu, mô tả và vai trò
        public static bool EditUser(User user, User user_Moi)
        {
            try
            {
                UserRecord rec = Repo.Rbac.GetUser(user.ID);
                if (rec == null) return false;
                rec.Name = user_Moi.Name ?? "";
                rec.Login = user_Moi.Login ?? "";
                // mật khẩu mới để trống = giữ mật khẩu hiện tại
                rec.PasswordHash = string.IsNullOrEmpty(user_Moi.Password) ? "" : PasswordHasher.Hash(user_Moi.Password);
                rec.Description = user_Moi.Description ?? "";
                Repo.Rbac.UpdateUser(rec, user_Moi.IdNhomUser);
                if (!string.IsNullOrEmpty(rec.PasswordHash)) user.PasswordHash = rec.PasswordHash;
                return true;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while update table User", ex);
                return false;
            }
        }

        /// <summary>Chuyển login/mật khẩu cũ (mã hóa hai chiều của CryptorEngine) sang login chữ thường + mật khẩu PBKDF2; chạy khi nạp người dùng. Lỗi chỉ ghi log.</summary>
        static void UpgradeLegacyCredentials()
        {
            try
            {
                int n = Repo.Rbac.UpgradeLegacyCredentials(s => CryptorEngine.Decrypt(s, true));
                if (n > 0) AppLog.Add(LogType.Info, LogModule.App, "Đã chuyển tài khoản sang định dạng mới (login chữ thường, mật khẩu PBKDF2).", data: new { n = n });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Không nâng cấp được mật khẩu người dùng", ex);
            }
        }

        /// <summary>
        /// Kiểm tra mật khẩu của người dùng đã nạp. Mật khẩu được so với chuỗi băm PBKDF2; mật khẩu cũ chưa được nâng cấp
        /// (ví dụ DB vừa chuyển sang) vẫn so được và được băm lại ngay khi đúng.
        /// </summary>
        public static bool CheckPassword(User user, string password)
        {
            if (user == null || password == null) return false;
            if (PasswordHasher.IsHash(user.PasswordHash)) return PasswordHasher.Verify(password, user.PasswordHash);

            string plain = CryptorEngine.Decrypt(user.PasswordHash ?? "", true);
            if (plain == "" || plain != password) return false;
            try
            {
                string hash = PasswordHasher.Hash(password);
                Repo.Rbac.ChangePassword(user.ID, hash);
                user.PasswordHash = hash;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Không băm lại được mật khẩu người dùng", ex, new { userID = user.ID });
            }
            return true;
        }

        /// <summary>Đăng nhập: trả người dùng nếu đúng tên đăng nhập và mật khẩu, ngược lại null.</summary>
        public static User Authenticate(string login, string password)
        {
            User u = users.GetUserByLogin(login);
            return CheckPassword(u, password) ? u : null;
        }
        // Delete user - không cho phép xóa người dùng thuộc vai trò hệ thống hoặc login admin
        public static bool DeleteUser(User user)
        {
            try
            {
                if (user.IsSystemRole || user.Login.ToLower() == "admin")
                {
                    return false;
                }

                Repo.Rbac.DeleteUser(user.ID);
                return true;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while delete table User", ex);
                return false;
            }
        }

        // Change password - chỉ đổi mật khẩu
        public static bool ChangePassword(User user, User user_Moi)
        {
            try
            {
                string hash = PasswordHasher.Hash(user_Moi.Password ?? "");
                Repo.Rbac.ChangePassword(user.ID, hash);
                user.PasswordHash = hash;
                user.Password = "";
                return true;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while change password", ex);
                return false;
            }
        }
    }
}
