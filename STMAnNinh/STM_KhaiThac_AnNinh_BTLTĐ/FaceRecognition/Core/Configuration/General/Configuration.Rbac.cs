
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
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using SilverSea.AccessControl;
using System.Drawing.Drawing2D;
using System.Security.Cryptography;
using Serilog;
using Nest;
using System.Collections;
using Renci.SshNet;
using System.Security.Policy;
using System.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Models.Users;
using RestSharp;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Core
{
    /// <summary>Người dùng, vai trò, quyền, mật khẩu.</summary>
    public partial class Configuration
    {
        #region RBAC (tbl_users, tbl_roles, tbl_permissions, tbl_role_permissions, tbl_user_roles)
        // Quyền là mã thật trong tbl_permissions (vd. "employee.view"); quyền đi theo vai trò, không lưu riêng từng người dùng.

        // Ứng dụng khai thác (client giám sát): quyền, vai trò, người dùng dùng chung + giám sát
        public static readonly string[] AppModules = { "common", "giamsat" };
        // module gán cho vai trò tạo mới trong ứng dụng này
        const string OwnModule = "giamsat";

        void ShowTryError(string action)
        {
            MessageBox.Show(action + ": " + Database.DescribeLastError(), Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>Toàn bộ quyền khai báo trong DB thuộc module của ứng dụng (dùng dựng form phân quyền).</summary>
        public List<PermissionRecord> GetAllPermissions()
        {
            return Database.Try(() => Repo.Rbac.GetPermissions().Where(p => AppModules.Contains(p.Module)).ToList(), new List<PermissionRecord>());
        }

        /// <summary>Vai trò thuộc module của ứng dụng (vai trò của module khác không hiển thị).</summary>
        public List<RoleRecord> VisibleRoles()
        {
            return Repo.Rbac.GetRoles().Where(r => AppModules.Contains(r.Module)).ToList();
        }

        /// <summary>Người dùng có vai trò hiển thị trong ứng dụng này (người dùng của module khác không hiển thị, không đăng nhập được).</summary>
        public List<UserRecord> VisibleUsers()
        {
            var ids = new HashSet<int>(VisibleRoles().Select(r => r.Id));
            return Repo.Rbac.GetUsers().Where(u => ids.Contains(u.RoleId)).ToList();
        }

        /// <summary>Người đang đăng nhập có vai trò Chủ sở hữu.</summary>
        public bool IsOwner
        {
            get { return currentUser != null && IsOwnerRole(currentUser.RoleId); }
        }

        public bool IsOwnerRole(int roleId)
        {
            return Database.Try(() => { var r = Repo.Rbac.GetRole(roleId); return r != null && r.Code == RbacRepository.OwnerRoleCode; });
        }

        /// <summary>Vai trò được xem / gán ở màn quản trị: vai trò Chủ sở hữu chỉ chủ sở hữu thấy.</summary>
        public List<RoleRecord> ManageableRoles()
        {
            bool owner = IsOwner;
            return VisibleRoles().Where(r => owner || r.Code != RbacRepository.OwnerRoleCode).ToList();
        }

        /// <summary>Tài khoản được xem / sửa / xóa ở màn quản trị.</summary>
        public List<UserRecord> ManageableUsers()
        {
            var ids = new HashSet<int>(ManageableRoles().Select(r => r.Id));
            return VisibleUsers().Where(u => ids.Contains(u.RoleId)).ToList();
        }

        #endregion

        #region nhom user load từ DB_AnNinh

        public int nextRoleId = 0;
        public void LoadRoles()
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
                    nextRoleId = role.ID + 1;
                }
                roles = loaded;
            }
            catch (Exception ex)
            {
                if (IsUiThread()) MessageBox.Show("Error while loading table Role: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong LoadRoles", ex);
            }
        }

        public void DisplayRoles(DataGridView dataGridView, string currentRoleName)
        {
            try
            {
                dataGridView.Rows.Clear();
                int i = 1;
                dataGridView.Rows.Add(i.ToString(), StaticPool.language != "en-US" ? "TẤT CẢ" : "ALL", "");
                foreach (RoleRecord r in ManageableRoles().OrderBy(x => x.Name, StringComparer.CurrentCulture))
                {
                    i++;
                    dataGridView.Rows.Add(i.ToString(), r.Name, r.Description ?? "");

                    if (r.Name == currentRoleName)
                        dataGridView.CurrentCell = dataGridView[0, i - 1];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading and diplay table Role: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong DisplayRoles", ex);
            }
        }
        public void DisplayRoles(ComboBox cbxRole)
        {
            try
            {
                cbxRole.Items.Clear();
                foreach (RoleRecord r in ManageableRoles().OrderBy(x => x.Name, StringComparer.CurrentCulture))
                    cbxRole.Items.Add(r.Name);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading and diplay table Role: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong DisplayRoles", ex);
            }
        }

        public bool AddRole(Role role)
        {
            try
            {
                int newId = Repo.Rbac.AddRole(role.RoleName, role.GhiChu, role.Permissions, OwnModule);
                if (newId > 0)
                {
                    role.ID = newId;
                    roles.Add(role);
                    nextRoleId = role.ID + 1;

                    string mota = "Thêm vai trò mới " + role.RoleName;
                    ActivityLog.Write(mota);

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong AddRole", ex);
            }
            return false;
        }

        public bool EditRole(Role role, Role roleNew)
        {
            // tên/ghi chú lấy từ roleNew, quyền lấy từ role (giữ đúng ngữ nghĩa cũ)
            if (Database.Try(() => { Repo.Rbac.UpdateRole(role.ID, roleNew.RoleName, roleNew.GhiChu, roleNew.Permissions); return true; }))
            {
                role = roleNew;
                // quyền đi theo vai trò: cập nhật quyền đang giữ trong bộ nhớ của mọi người dùng thuộc vai trò này
                foreach (User u in users)
                    if (u.RoleId == role.ID) u.Permissions = new HashSet<string>(role.Permissions);
                if (currentUser != null && currentUser.RoleId == role.ID)
                    currentUser.Permissions = new HashSet<string>(role.Permissions);
                string mota = "Sửa vai trò " + role.RoleName;
                ActivityLog.Write(mota);

                return true;
            }

            return false;
        }

        public bool DeleteRole(Role role)
        {
            if (role == roles.GetRoleById(currentUser.RoleId))
            {
                MessageBox.Show(Lang.T("Không thể xóa Vai trò đang đăng nhập."), Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (MessageBox.Show(Lang.T("Bạn có thực sự muốn xóa Vai trò này?"), Lang.T("Thông báo"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (Database.Try(() => Repo.Rbac.DeleteRole(role.ID)))
                    {
                        roles.Remove(role);
                        string mota = "Xóa vai trò " + role.RoleName;
                        ActivityLog.Write(mota);

                        return true;
                    }

                }
            }
            return false;
        }

        public bool DeleteUsersOfRole(int roleId)
        {
            return Database.Try(() => { Repo.Rbac.DeleteUsersOfRole(roleId); return true; });
        }

        // chuyển toàn bộ người dùng của vai trò cũ sang vai trò mới (dùng khi xóa vai trò)
        public bool MoveUsersToRole(int oldRoleId, int newRoleId)
        {
            return Database.Try(() => { Repo.Rbac.MoveUsers(oldRoleId, newRoleId); return true; });
        }

        #endregion

        #region user load từ DB_AnNinh
        // Current User
        public User currentUser = null;

        // Load Users
        public int nextUserID = 0;
        public void LoadUsers()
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
                    nextUserID = user.ID + 1;
                }
                users = loaded;
            }
            catch (Exception ex)
            {
                if (IsUiThread()) MessageBox.Show("Error while loading table User: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);   // luồng nền (tải lại cấu hình): chỉ ghi log
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong LoadUsers", ex);
            }
        }

        // Display User
        public void DisplayUsers(DataGridView dataGridView, string currentLogin)
        {
            try
            {
                dataGridView.Rows.Clear();
                int i = 0;
                foreach (UserRecord r in ManageableUsers().OrderBy(x => x.Name, StringComparer.CurrentCulture))
                {
                    i++;
                    Role nhom = roles.GetRoleById(r.RoleId);
                    string login = r.Login;
                    dataGridView.Rows.Add(i.ToString(), r.Name, login, nhom != null ? nhom.RoleName : "", r.Description ?? "");

                    if (login == currentLogin)
                        dataGridView.CurrentCell = dataGridView[0, i - 1];
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong DisplayUsers", ex);
            }
        }

        public void DisplayUsers(DataGridView dataGridView, string currentLogin, int roleId)
        {
            try
            {
                dataGridView.Rows.Clear();
                int i = 0;
                foreach (UserRecord r in Repo.Rbac.GetUsersOfRole(roleId))
                {
                    i++;
                    string login = r.Login;
                    dataGridView.Rows.Add(i.ToString(), r.Name, login, roles.GetRoleById(roleId).RoleName, r.Description ?? "");

                    if (login == currentLogin)
                        dataGridView.CurrentCell = dataGridView[0, i - 1];
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong DisplayUsers", ex);
            }
        }

        // Add User
        // gắn vai trò cho người dùng (1 người dùng = 1 vai trò; quyền lấy theo vai trò, không lưu riêng)
        // đồng bộ quyền đang giữ trong bộ nhớ theo vai trò của người dùng
        void SyncUserPermissions(User user)
        {
            Role nhom = roles.GetRoleById(user.RoleId);
            user.Permissions = nhom != null ? new HashSet<string>(nhom.Permissions) : new HashSet<string>();
        }

        UserRecord ToUserRecord(User u)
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

        public bool AddUser(User user)
        {
            if (string.IsNullOrEmpty(user.Password)) return false;   // tài khoản mới bắt buộc có mật khẩu
            int newId = Database.Try(() => Repo.Rbac.AddUser(ToUserRecord(user), user.RoleId), -1);
            if (newId > 0)
            {
                user.ID = newId;
                SyncUserPermissions(user);
                users.Add(user);
                nextUserID = user.ID + 1;

                string mota = "Thêm tài khoản mới " + user.Name;
                ActivityLog.Write(mota);

                return true;
            }

            ShowTryError(Lang.T("Không thêm được người dùng"));
            return false;
        }

        // Edit User
        public bool EditUser(User user, User userNew)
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
                ActivityLog.Write(mota);

                return true;
            }

            ShowTryError(Lang.T("Không sửa được người dùng"));
            return false;
        }

        // Delete User
        public bool DeleteUser(User user)
        {
            if (user == currentUser)
            {
                MessageBox.Show(Lang.T("Không thể xóa Người sử dụng đang đăng nhập."), Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (MessageBox.Show(Lang.T("Bạn có thực sự muốn xóa Người sử dụng này?"), Lang.T("Thông báo"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (Database.Try(() => { Repo.Rbac.DeleteUser(user.ID); return true; }))
                    {
                        users.Remove(user);
                        string mota = "Xóa tài khoản mới " + user.Name;
                        ActivityLog.Write(mota);

                        return true;
                    }

                    ShowTryError(Lang.T("Không xóa được người dùng"));

                }
            }
            return false;
        }

        #region Mật khẩu (băm PBKDF2)
        /// <summary>Chuyển login/mật khẩu cũ (mã hóa hai chiều của CryptorEngine) sang login chữ thường + mật khẩu PBKDF2; chạy khi nạp người dùng. Lỗi chỉ ghi log.</summary>
        void UpgradeLegacyCredentials()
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
        public bool CheckPassword(User user, string password)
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
        public User Authenticate(string login, string password)
        {
            User u = users.GetUserByLogin(login);
            return CheckPassword(u, password) ? u : null;
        }
        #endregion

        // ChangePassword
        public bool ChangePassword(string newPassword)
        {
            string hash = PasswordHasher.Hash(newPassword);
            if (Database.Try(() => { Repo.Rbac.ChangePassword(currentUser.ID, hash); return true; }))
            {
                currentUser.PasswordHash = hash;
                currentUser.Password = "";
                string mota = "Đổi mật khẩu " + currentUser.Name;
                ActivityLog.Write(mota);

                return true;
            }
            ShowTryError(Lang.T("Không đổi được mật khẩu"));
            return false;
        }

        #endregion

    }
}
