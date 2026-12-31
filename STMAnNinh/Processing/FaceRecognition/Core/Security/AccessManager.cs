using System;
using System.Threading;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.ServiceProcess;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using AForge.Vision.Motion;
using Nest;
using Pg;
using Serilog;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Models.Users;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Data.Connection;

namespace STM_AnNinh.Core.Security
{
    public static class AccessManager
    {
        // Server giÃ¡m sÃ¡t: quyá»n, vai trÃ², ngÆ°á»i dÃ¹ng dÃ¹ng chung + giÃ¡m sÃ¡t + chá»‰ cÃ³ á»Ÿ server (thiáº¿t láº­p camera)
        /// <summary>Module cá»§a pháº§n má»m nÃ y.</summary>
        public const string AppModule = "anninh_xuly";
        // Module mÃ  pháº§n má»m nÃ y tháº¥y quyá»n, vai trÃ². GiÃ¡ trá»‹ cuá»‘i lÃ  tÃªn cÅ©, giá»¯ Ä‘á»ƒ cháº¡y Ä‘Æ°á»£c vá»›i CSDL chÆ°a nÃ¢ng cáº¥p.
        public static readonly string[] AppModules = { "common", "anninh", AppModule, "giamsat", "giamsat_server" };
        // module gÃ¡n cho vai trÃ² táº¡o má»›i trong á»©ng dá»¥ng nÃ y
        const string OwnModule = "anninh";

        public static UserCollection users = new UserCollection();
        public static NhomUserCollection nhomUsers = new NhomUserCollection();
        /// <summary>NgÆ°á»i Ä‘ang Ä‘Äƒng nháº­p (null = chÆ°a Ä‘Äƒng nháº­p).</summary>
        public static User currentUser = null;

        static Repositories Repo { get { return AppState.configs.Repo; } }
        static AppDatabase Database { get { return AppState.Database; } }

        #region RBAC (tbl_users, tbl_roles, tbl_permissions, tbl_role_permissions, tbl_user_roles)
        // NhomUser = Vai trÃ² (tbl_roles). Quyá»n lÃ  mÃ£ tháº­t trong tbl_permissions (vd. "employee.view");
        // quyá»n Ä‘i theo vai trÃ², khÃ´ng lÆ°u riÃªng tá»«ng ngÆ°á»i dÃ¹ng.

        /// <summary>NgÆ°á»i Ä‘ang Ä‘Äƒng nháº­p cÃ³ quyá»n nÃ y khÃ´ng (chÆ°a Ä‘Äƒng nháº­p = khÃ´ng cÃ³ quyá»n).</summary>
        public static bool Can(string code)
        {
            return currentUser != null && currentUser.Has(code);
        }

        /// <summary>ToÃ n bá»™ quyá»n khai bÃ¡o trong DB thuá»™c module cá»§a á»©ng dá»¥ng (dÃ¹ng dá»±ng form phÃ¢n quyá»n).</summary>
        public static List<PermissionRecord> GetAllPermissions()
        {
            return Database.Try(() => Repo.Rbac.GetPermissions().Where(p => AppModules.Contains(p.Module)).ToList(), new List<PermissionRecord>());
        }

        /// <summary>Vai trÃ² thuá»™c module cá»§a á»©ng dá»¥ng (vai trÃ² cá»§a module khÃ¡c khÃ´ng hiá»ƒn thá»‹).</summary>
        public static List<RoleRecord> VisibleRoles()
        {
            return Repo.Rbac.GetRoles().Where(r => AppModules.Contains(r.Module)).ToList();
        }

        /// <summary>NgÆ°á»i dÃ¹ng cÃ³ vai trÃ² hiá»ƒn thá»‹ trong á»©ng dá»¥ng nÃ y (ngÆ°á»i dÃ¹ng cá»§a module khÃ¡c khÃ´ng hiá»ƒn thá»‹, khÃ´ng Ä‘Äƒng nháº­p Ä‘Æ°á»£c).</summary>
        public static List<UserRecord> VisibleUsers()
        {
            var ids = new HashSet<int>(VisibleRoles().Select(r => r.Id));
            return Repo.Rbac.GetUsers().Where(u => ids.Contains(u.RoleId)).ToList();
        }

        /// <summary>NgÆ°á»i Ä‘ang Ä‘Äƒng nháº­p cÃ³ vai trÃ² Chá»§ sá»Ÿ há»¯u.</summary>
        public static bool IsOwner
        {
            get { return currentUser != null && IsOwnerRole(currentUser.IdNhomUser); }
        }

        public static bool IsOwnerRole(int roleId)
        {
            return Database.Try(() => { var r = Repo.Rbac.GetRole(roleId); return r != null && r.Code == RbacRepository.OwnerRoleCode; });
        }

        /// <summary>Vai trÃ² Ä‘Æ°á»£c xem / gÃ¡n á»Ÿ mÃ n quáº£n trá»‹: vai trÃ² Chá»§ sá»Ÿ há»¯u chá»‰ chá»§ sá»Ÿ há»¯u tháº¥y.</summary>
        public static List<RoleRecord> ManageableRoles()
        {
            bool owner = IsOwner;
            return VisibleRoles().Where(r => owner || r.Code != RbacRepository.OwnerRoleCode).ToList();
        }

        /// <summary>TÃ i khoáº£n Ä‘Æ°á»£c xem / sá»­a / xÃ³a á»Ÿ mÃ n quáº£n trá»‹.</summary>
        public static List<UserRecord> ManageableUsers()
        {
            var ids = new HashSet<int>(ManageableRoles().Select(r => r.Id));
            return VisibleUsers().Where(u => ids.Contains(u.RoleId)).ToList();
        }

        #endregion

        #region nhom user

        public static void LoadNhomUsers()
        {
            nhomUsers.Clear();
            try
            {
                foreach (RoleRecord r in VisibleRoles())
                {
                    NhomUser nhomUser = new NhomUser();
                    nhomUser.ID = r.Id;
                    nhomUser.TenNhom = r.Name;
                    nhomUser.GhiChu = r.Description ?? "";
                    nhomUser.IsSystem = r.IsSystem;
                    nhomUser.Permissions = new HashSet<string>(r.Permissions);

                    nhomUsers.Add(nhomUser);
                }
            }
            catch (Exception ex)
            {
                ErrorReporter.Report("KhÃ´ng táº£i Ä‘Æ°á»£c danh sÃ¡ch nhÃ³m ngÆ°á»i dÃ¹ng. " + UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.App, "Lá»—i trong LoadNhomUsers", ex);
            }
        }

        public static bool AddNhomUser(NhomUser nhomUser)
        {
            try
            {
                int newId = Repo.Rbac.AddRole(nhomUser.TenNhom, nhomUser.GhiChu, nhomUser.Permissions, OwnModule);
                if (newId > 0)
                {
                    nhomUser.ID = newId;
                    nhomUsers.Add(nhomUser);

                    string mota = "ThÃªm vai trÃ² má»›i " + nhomUser.TenNhom;
                    ActivityLog.Record("role", "role.create", mota, target: nhomUser.TenNhom);

                    return true;
                }
            }
            catch (Exception ex)
            {
                ErrorReporter.Report(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.App, "Lá»—i trong AddNhomUser", ex);
            }
            return false;
        }

        public static bool EditNhomUser(NhomUser nhomUser, NhomUser nhomUserNew)
        {
            // tÃªn/ghi chÃº láº¥y tá»« nhomUserNew, quyá»n láº¥y tá»« nhomUser (giá»¯ Ä‘Ãºng ngá»¯ nghÄ©a cÅ©)
            var oldPerms = nhomUser.Permissions != null ? new HashSet<string>(nhomUser.Permissions) : new HashSet<string>();
            if (Database.Try(() => { Repo.Rbac.UpdateRole(nhomUser.ID, nhomUserNew.TenNhom, nhomUserNew.GhiChu, nhomUserNew.Permissions); return true; }))
            {
                nhomUser = nhomUserNew;
                // quyá»n Ä‘i theo vai trÃ²: cáº­p nháº­t quyá»n Ä‘ang giá»¯ trong bá»™ nhá»› cá»§a má»i ngÆ°á»i dÃ¹ng thuá»™c vai trÃ² nÃ y
                foreach (User u in users)
                    if (u.IdNhomUser == nhomUser.ID) u.Permissions = new HashSet<string>(nhomUser.Permissions);
                if (currentUser != null && currentUser.IdNhomUser == nhomUser.ID)
                    currentUser.Permissions = new HashSet<string>(nhomUser.Permissions);
                string mota = "Sá»­a vai trÃ² " + nhomUser.TenNhom;
                ActivityLog.Record("role", "role.update", mota, target: nhomUser.TenNhom,
                    detail: new { added = nhomUser.Permissions.Except(oldPerms).ToArray(), removed = oldPerms.Except(nhomUser.Permissions).ToArray() });

                return true;
            }

            return false;
        }

        // xÃ³a toÃ n bá»™ ngÆ°á»i dÃ¹ng thuá»™c 1 vai trÃ² (dÃ¹ng khi xÃ³a vai trÃ²)
        public static bool DeleteUsersOfGroup(int idNhomUser)
        {
            return Database.Try(() => { Repo.Rbac.DeleteUsersOfRole(idNhomUser); return true; });
        }

        // chuyá»ƒn toÃ n bá»™ ngÆ°á»i dÃ¹ng cá»§a vai trÃ² cÅ© sang vai trÃ² má»›i (dÃ¹ng khi xÃ³a vai trÃ²)
        public static bool MoveUsersToGroup(int idNhomUserCu, int idNhomUserMoi)
        {
            return Database.Try(() => { Repo.Rbac.MoveUsers(idNhomUserCu, idNhomUserMoi); return true; });
        }

        #endregion

        #region user
        // Load Users
        public static void LoadUsers()
        {
            LoadNhomUsers();

            users.Clear();
            try
            {
                foreach (UserRecord r in VisibleUsers())
                {
                    User user = new User();
                    user.ID = r.Id;
                    user.Name = r.Name;
                    user.Login = r.Login;
                    user.PasswordHash = r.PasswordHash;   // chá»‰ giá»¯ chuá»—i bÄƒm, khÃ´ng cÃ³ máº­t kháº©u dáº¡ng rÃµ trong bá»™ nhá»›
                    user.IdNhomUser = r.RoleId;
                    user.IsActive = r.IsActive;
                    user.Description = r.Description ?? "";
                    user.Permissions = new HashSet<string>(r.Permissions);

                    users.Add(user);
                }
            }
            catch (Exception ex)
            {
                ErrorReporter.Report("KhÃ´ng táº£i Ä‘Æ°á»£c danh sÃ¡ch ngÆ°á»i dÃ¹ng. " + UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.App, "Lá»—i trong LoadUsers", ex);
            }
        }

        // gáº¯n vai trÃ² cho ngÆ°á»i dÃ¹ng (1 ngÆ°á»i dÃ¹ng = 1 vai trÃ²; quyá»n láº¥y theo vai trÃ², khÃ´ng lÆ°u riÃªng)
        // Ä‘á»“ng bá»™ quyá»n Ä‘ang giá»¯ trong bá»™ nhá»› theo vai trÃ² cá»§a ngÆ°á»i dÃ¹ng
        static void SyncUserPermissions(User user)
        {
            NhomUser nhom = nhomUsers.GetNhomUserByID(user.IdNhomUser);
            user.Permissions = nhom != null ? new HashSet<string>(nhom.Permissions) : new HashSet<string>();
        }

        static UserRecord ToUserRecord(User u)
        {
            return new UserRecord
            {
                Id = u.ID,
                Name = u.Name,
                Login = u.Login,
                // máº­t kháº©u dáº¡ng rÃµ chá»‰ cÃ³ khi táº¡o má»›i / Ä‘á»•i máº­t kháº©u; rá»—ng = giá»¯ máº­t kháº©u Ä‘ang lÆ°u trong DB
                PasswordHash = string.IsNullOrEmpty(u.Password) ? "" : PasswordHasher.Hash(u.Password),
                Description = u.Description
            };
        }

        // Add User
        public static bool AddUser(User user)
        {
            if (string.IsNullOrEmpty(user.Password)) return false;   // tÃ i khoáº£n má»›i báº¯t buá»™c cÃ³ máº­t kháº©u
            int newId = Database.Try(() => Repo.Rbac.AddUser(ToUserRecord(user), user.IdNhomUser), -1);
            if (newId > 0)
            {
                user.ID = newId;
                SyncUserPermissions(user);
                users.Add(user);

                string mota = "ThÃªm tÃ i khoáº£n má»›i " + user.Name;
                ActivityLog.Record("user", "user.create", mota, target: user.Name);

                return true;
            }

            return false;
        }

        // Edit User
        public static bool EditUser(User user, User userNew)
        {
            UserRecord rec = ToUserRecord(userNew);
            rec.Id = user.ID;
            if (Database.Try(() => { Repo.Rbac.UpdateUser(rec, userNew.IdNhomUser); return true; }))
            {
                if (!string.IsNullOrEmpty(rec.PasswordHash)) user.PasswordHash = rec.PasswordHash;
                user.Password = "";
                // quyá»n: láº¥y theo vai trÃ² má»›i (giá»¯ ngá»¯ nghÄ©a cÅ©), nhÃ³m: láº¥y tá»« userNew
                user.IdNhomUser = userNew.IdNhomUser;
                SyncUserPermissions(user);
                user = userNew;
                string mota = "Sá»­a tÃ i khoáº£n " + user.Name;
                ActivityLog.Record("user", "user.update", mota, target: user.Name);

                return true;
            }

            return false;
        }

        public static bool DeleteUser(User user)
        {
            if (user == currentUser) return false;   // khÃ´ng xÃ³a tÃ i khoáº£n Ä‘ang Ä‘Äƒng nháº­p
            if (!Database.Try(() => { Repo.Rbac.DeleteUser(user.ID); return true; }))
            {
                return false;
            }
            users.Remove(user);
            ActivityLog.Record("user", "user.delete", "XÃ³a tÃ i khoáº£n " + user.Name, target: user.Name);
            return true;
        }

        #region Máº­t kháº©u (bÄƒm PBKDF2)
        /// <summary>Kiá»ƒm tra máº­t kháº©u cá»§a ngÆ°á»i dÃ¹ng Ä‘Ã£ náº¡p, so vá»›i chuá»—i bÄƒm PBKDF2.</summary>
        public static bool CheckPassword(User user, string password)
        {
            if (user == null || password == null) return false;
            return PasswordHasher.IsHash(user.PasswordHash) && PasswordHasher.Verify(password, user.PasswordHash);
        }

        /// <summary>ÄÄƒng nháº­p: tráº£ ngÆ°á»i dÃ¹ng náº¿u Ä‘Ãºng tÃªn Ä‘Äƒng nháº­p vÃ  máº­t kháº©u, ngÆ°á»£c láº¡i null.</summary>
        public static User Authenticate(string login, string password)
        {
            User u = users.GetUserByLogin(login);
            return CheckPassword(u, password) && u.IsActive ? u : null;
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
                string mota = "Äá»•i máº­t kháº©u " + currentUser.Name;
                ActivityLog.Record("auth", "auth.change_password", mota, target: currentUser.Name);

                return true;
            }
            return false;
        }

        #endregion
    }
}
