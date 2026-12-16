
using Newtonsoft.Json;
using Pg;
using System.ServiceProcess;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using SilverSea.IODevice;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using SilverSea.AccessControl;
using System.Security.Cryptography;
using Serilog;
using Nest;
using System.Collections;
using Renci.SshNet;
using System.Security.Policy;
using System.Diagnostics;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Models.Users;
using RestSharp;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Data.Connection;

namespace STM_KhaiThac_AnNinh.Core.Security
{
    /// <summary>Người dùng, vai trò, quyền, mật khẩu.</summary>
    public static class AccessManager
    {
        public static UserCollection users = new UserCollection();
        public static RoleCollection roles = new RoleCollection();
        /// <summary>Người đang đăng nhập (null = chưa đăng nhập).</summary>
        public static User currentUser = null;

        static Repositories Repo { get { return AppState.configs.Repo; } }
        static AppDatabase Database { get { return AppState.Database; } }

        #region RBAC (tbl_users, tbl_roles, tbl_permissions, tbl_role_permissions, tbl_user_roles)
        // Quyền là mã thật trong tbl_permissions (vd. "employee.view"); quyền đi theo vai trò, không lưu riêng từng người dùng.

        // Ứng dụng khai thác (client giám sát): quyền, vai trò, người dùng dùng chung + giám sát
        /// <summary>Module của phần mềm này.</summary>
        public const string AppModule = "anninh_khaithac";
        // Module mà phần mềm này thấy quyền, vai trò. Giá trị cuối là tên cũ (trước V004), giữ để chạy được với CSDL chưa nâng cấp.
        public static readonly string[] AppModules = { "common", "anninh", AppModule, "giamsat" };
        // module gán cho vai trò tạo mới trong ứng dụng này
        const string OwnModule = "anninh";

        static void ShowTryError(string action)
        {
            ErrorReporter.Report(action + ": " + Database.DescribeLastError());
        }

        /// <summary>Toàn bộ quyền khai báo trong DB thuộc module của ứng dụng (dùng dựng form phân quyền).</summary>
        public static List<PermissionRecord> GetAllPermissions()
        {
            return Database.Try(() => Repo.Rbac.GetPermissions().Where(p => AppModules.Contains(p.Module)).ToList(), new List<PermissionRecord>());
        }

        /// <summary>Vai trò thuộc module của ứng dụng (vai trò của module khác không hiển thị).</summary>
        public static List<RoleRecord> VisibleRoles()
        {
            return Repo.Rbac.GetRoles().Where(r => AppModules.Contains(r.Module)).ToList();
        }

        /// <summary>Người dùng có vai trò hiển thị trong ứng dụng này (người dùng của module khác không hiển thị, không đăng nhập được).</summary>
        public static List<UserRecord> VisibleUsers()
        {
            var ids = new HashSet<int>(VisibleRoles().Select(r => r.Id));
            return Repo.Rbac.GetUsers().Where(u => ids.Contains(u.RoleId)).ToList();
        }

        /// <summary>Người đang đăng nhập có vai trò Chủ sở hữu.</summary>
        public static bool IsOwner
        {
            get { return currentUser != null && IsOwnerRole(currentUser.RoleId); }
        }

        public static bool IsOwnerRole(int roleId)
        {
            return Database.Try(() => { var r = Repo.Rbac.GetRole(roleId); return r != null && r.Code == RbacRepository.OwnerRoleCode; });
        }

        /// <summary>Vai trò được xem / gán ở màn quản trị: vai trò Chủ sở hữu chỉ chủ sở hữu thấy.</summary>
        public static List<RoleRecord> ManageableRoles()
        {
            bool owner = IsOwner;
            return VisibleRoles().Where(r => owner || r.Code != RbacRepository.OwnerRoleCode).ToList();
        }

        /// <summary>Tài khoản được xem / sửa / xóa ở màn quản trị.</summary>
        public static List<UserRecord> ManageableUsers()
        {
            var ids = new HashSet<int>(ManageableRoles().Select(r => r.Id));
            return VisibleUsers().Where(u => ids.Contains(u.RoleId)).ToList();
        }

        #endregion

        #region nhom user load từ DB_AnNinh

        public static void LoadRoles()
        {
            var loaded = new RoleCollection();   // tải vào danh sách mới, xong mới thay: giao diện đang duyệt danh sách cũ không bị lỗi
            try
            {
                foreach (RoleRecord r in VisibleRoles())
                {
                    Role role = new Role();
                    role.ID = r.Id;
                    role.RoleName = r.Name;
                    role.GhiChu = r.Description ?? "";
                    role.IsSystem = r.IsSystem;
                    role.Permissions = new HashSet<string>(r.Permissions);

                    loaded.Add(role);
                }
                roles = loaded;
            }
            catch (Exception ex)
            {
                if (Configuration.IsUiThread()) ErrorReporter.Report("Error while loading table Role: " + ex.Message);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong LoadRoles", ex);
            }
        }

        public static bool AddRole(Role role)
        {
            try
            {
                int newId = Repo.Rbac.AddRole(role.RoleName, role.GhiChu, role.Permissions, OwnModule);
                if (newId > 0)
                {
                    role.ID = newId;
                    roles.Add(role);

                    string mota = "Thêm vai trò mới " + role.RoleName;
                    ActivityLog.Record("role", "role.create", mota, target: role.RoleName);

                    return true;
                }
            }
            catch (Exception ex)
            {
                ErrorReporter.Report(ex.ToString());
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong AddRole", ex);
            }
            return false;
        }

        public static bool EditRole(Role role, Role roleNew)
        {
            // tên/ghi chú lấy từ roleNew, quyền lấy từ role (giữ đúng ngữ nghĩa cũ)
            var oldPerms = role.Permissions != null ? new HashSet<string>(role.Permissions) : new HashSet<string>();
            if (Database.Try(() => { Repo.Rbac.UpdateRole(role.ID, roleNew.RoleName, roleNew.GhiChu, roleNew.Permissions); return true; }))
            {
                role = roleNew;
                // quyền đi theo vai trò: cập nhật quyền đang giữ trong bộ nhớ của mọi người dùng thuộc vai trò này
                foreach (User u in users)
                    if (u.RoleId == role.ID) u.Permissions = new HashSet<string>(role.Permissions);
                if (currentUser != null && currentUser.RoleId == role.ID)
                    currentUser.Permissions = new HashSet<string>(role.Permissions);
                string mota = "Sửa vai trò " + role.RoleName;
                ActivityLog.Record("role", "role.update", mota, target: role.RoleName,
                    detail: new { added = role.Permissions.Except(oldPerms).ToArray(), removed = oldPerms.Except(role.Permissions).ToArray() });

                return true;
            }

            return false;
        }

        public static bool DeleteUsersOfRole(int roleId)
        {
            return Database.Try(() => { Repo.Rbac.DeleteUsersOfRole(roleId); return true; });
        }

        // chuyển toàn bộ người dùng của vai trò cũ sang vai trò mới (dùng khi xóa vai trò)
        public static bool MoveUsersToRole(int oldRoleId, int newRoleId)
        {
            return Database.Try(() => { Repo.Rbac.MoveUsers(oldRoleId, newRoleId); return true; });
        }

        #endregion

        #region user load từ DB_AnNinh
        // Load Users
        public static void LoadUsers()
        {
            LoadRoles();

            UpgradeLegacyCredentials();

            var loaded = new UserCollection();   // tải vào danh sách mới, xong mới thay: giao diện đang duyệt danh sách cũ không bị lỗi
            try
            {
                foreach (UserRecord r in VisibleUsers())
                {
                    User user = new User();
                    user.ID = r.Id;
                    user.Name = r.Name;
                    user.Login = r.Login;
                    user.PasswordHash = r.PasswordHash;   // chỉ giữ chuỗi băm, không có mật khẩu dạng rõ trong bộ nhớ
                    user.RoleId = r.RoleId;
                    user.Description = r.Description ?? "";
                    user.Permissions = new HashSet<string>(r.Permissions);

                    loaded.Add(user);
                }
                users = loaded;
            }
            catch (Exception ex)
            {
                if (Configuration.IsUiThread()) ErrorReporter.Report("Error while loading table User: " + ex.Message);   // luồng nền (tải lại cấu hình): chỉ ghi log
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong LoadUsers", ex);
            }
        }

        // Add User
        // gắn vai trò cho người dùng (1 người dùng = 1 vai trò; quyền lấy theo vai trò, không lưu riêng)
        // đồng bộ quyền đang giữ trong bộ nhớ theo vai trò của người dùng
        static void SyncUserPermissions(User user)
        {
            Role nhom = roles.GetRoleById(user.RoleId);
            user.Permissions = nhom != null ? new HashSet<string>(nhom.Permissions) : new HashSet<string>();
        }

        static UserRecord ToUserRecord(User u)
        {
            return new UserRecord
            {
                Id = u.ID,
                Name = u.Name,
                Login = u.Login,
                // mật khẩu dạng rõ chỉ có khi tạo mới / đổi mật khẩu; rỗng = giữ mật khẩu đang lưu trong DB
                PasswordHash = string.IsNullOrEmpty(u.Password) ? "" : PasswordHasher.Hash(u.Password),
                Description = u.Description
            };
        }

        // Add User

        public static bool AddUser(User user)
        {
            if (string.IsNullOrEmpty(user.Password)) return false;   // tài khoản mới bắt buộc có mật khẩu
            int newId = Database.Try(() => Repo.Rbac.AddUser(ToUserRecord(user), user.RoleId), -1);
            if (newId > 0)
            {
                user.ID = newId;
                SyncUserPermissions(user);
                users.Add(user);

                string mota = "Thêm tài khoản mới " + user.Name;
                ActivityLog.Record("user", "user.create", mota, target: user.Name);

                return true;
            }

            ShowTryError(Lang.T("Không thêm được người dùng"));
            return false;
        }

        // Edit User
        public static bool EditUser(User user, User userNew)
        {
            UserRecord rec = ToUserRecord(userNew);
            rec.Id = user.ID;
            if (Database.Try(() => { Repo.Rbac.UpdateUser(rec, userNew.RoleId); return true; }))
            {
                if (!string.IsNullOrEmpty(rec.PasswordHash)) user.PasswordHash = rec.PasswordHash;
                user.Password = "";
                // quyền: lấy theo vai trò mới (giữ ngữ nghĩa cũ), nhóm: lấy từ userNew
                user.RoleId = userNew.RoleId;
                SyncUserPermissions(user);
                user = userNew;
                string mota = "Sửa tài khoản " + user.Name;
                ActivityLog.Record("user", "user.update", mota, target: user.Name);

                return true;
            }

            ShowTryError(Lang.T("Không sửa được người dùng"));
            return false;
        }

        public static bool DeleteUser(User user)
        {
            if (user == currentUser) return false;   // không xóa tài khoản đang đăng nhập
            if (!Database.Try(() => { Repo.Rbac.DeleteUser(user.ID); return true; }))
            {
                ShowTryError(Lang.T("Không xóa được người dùng"));
                return false;
            }
            users.Remove(user);
            ActivityLog.Record("user", "user.delete", "Xóa tài khoản " + user.Name, target: user.Name);
            return true;
        }

        #region Mật khẩu (băm PBKDF2)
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
        #endregion

        // ChangePassword
        public static bool ChangePassword(string newPassword)
        {
            string hash = PasswordHasher.Hash(newPassword);
            if (Database.Try(() => { Repo.Rbac.ChangePassword(currentUser.ID, hash); return true; }))
            {
                currentUser.PasswordHash = hash;
                currentUser.Password = "";
                string mota = "Đổi mật khẩu " + currentUser.Name;
                ActivityLog.Record("auth", "auth.change_password", mota, target: currentUser.Name);

                return true;
            }
            ShowTryError(Lang.T("Không đổi được mật khẩu"));
            return false;
        }

        #endregion

    }
}
