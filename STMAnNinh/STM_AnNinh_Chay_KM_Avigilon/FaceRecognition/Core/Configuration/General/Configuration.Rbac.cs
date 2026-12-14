using System;
using System.Threading;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.ServiceProcess;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using AForge.Vision.Motion;
using Nest;
using Newtonsoft.Json;
using Pg;
using Serilog;
using SilverSea.IODevice;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Models.Users;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Core
{
    public partial class Configuration
    {
        #region RBAC (tbl_users, tbl_roles, tbl_permissions, tbl_role_permissions, tbl_user_roles)
        // NhomUser = Vai trò (tbl_roles). Quyền là mã thật trong tbl_permissions (vd. "employee.view");
        // quyền đi theo vai trò, không lưu riêng từng người dùng.

        /// <summary>Người đang đăng nhập có quyền này không (chưa đăng nhập = không có quyền).</summary>
        public bool Can(string code)
        {
            return currentUser != null && currentUser.Has(code);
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
            get { return currentUser != null && IsOwnerRole(currentUser.IdNhomUser); }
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

        #region nhom user

        public void LoadNhomUsers()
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
                    nextNhomUserID = nhomUser.ID + 1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading table NhomUser: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong LoadNhomUsers", ex);
            }
        }

        public void DisplayNhomUsers(DataGridView dataGridView, string currentTenNhom)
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

                    if (r.Name == currentTenNhom)
                        dataGridView.CurrentCell = dataGridView[0, i - 1];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading and diplay table NhomUser: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong DisplayNhomUsers", ex);
            }
        }
        public void DisplayNhomUsers(ComboBox cbxTenNhom)
        {
            try
            {
                cbxTenNhom.Items.Clear();
                foreach (RoleRecord r in ManageableRoles().OrderBy(x => x.Name, StringComparer.CurrentCulture))
                    cbxTenNhom.Items.Add(r.Name);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading and diplay table NhomUser: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong DisplayNhomUsers", ex);
            }
        }

        public bool AddNhomUser(NhomUser nhomUser)
        {
            try
            {
                int newId = Repo.Rbac.AddRole(nhomUser.TenNhom, nhomUser.GhiChu, nhomUser.Permissions, OwnModule);
                if (newId > 0)
                {
                    nhomUser.ID = newId;
                    nhomUsers.Add(nhomUser);
                    nextNhomUserID = nhomUser.ID + 1;

                    string mota = "Thêm vai trò mới " + nhomUser.TenNhom;
                    ActivityLog.Write(mota);

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong AddNhomUser", ex);
            }
            return false;
        }

        public bool EditNhomUser(NhomUser nhomUser, NhomUser nhomUserNew)
        {
            // tên/ghi chú lấy từ nhomUserNew, quyền lấy từ nhomUser (giữ đúng ngữ nghĩa cũ)
            if (Database.Try(() => { Repo.Rbac.UpdateRole(nhomUser.ID, nhomUserNew.TenNhom, nhomUserNew.GhiChu, nhomUserNew.Permissions); return true; }))
            {
                nhomUser = nhomUserNew;
                // quyền đi theo vai trò: cập nhật quyền đang giữ trong bộ nhớ của mọi người dùng thuộc vai trò này
                foreach (User u in users)
                    if (u.IdNhomUser == nhomUser.ID) u.Permissions = new HashSet<string>(nhomUser.Permissions);
                if (currentUser != null && currentUser.IdNhomUser == nhomUser.ID)
                    currentUser.Permissions = new HashSet<string>(nhomUser.Permissions);
                string mota = "Sửa vai trò " + nhomUser.TenNhom;
                ActivityLog.Write(mota);

                return true;
            }

            return false;
        }

        public bool DeleteNhomUser(NhomUser nhomUser)
        {
            if (nhomUser == nhomUsers.GetNhomUserByID(currentUser.IdNhomUser))
            {
                MessageBox.Show("Không thể xóa Vai trò đang đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (MessageBox.Show("Bạn có thực sự muốn xóa Vai trò này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (Database.Try(() => Repo.Rbac.DeleteRole(nhomUser.ID)))
                    {
                        nhomUsers.Remove(nhomUser);
                        string mota = "Xóa vai trò " + nhomUser.TenNhom;
                        ActivityLog.Write(mota);

                        return true;
                    }

                }
            }
            return false;
        }

        // xóa toàn bộ người dùng thuộc 1 vai trò (dùng khi xóa vai trò)
        public bool DeleteUsersOfGroup(int idNhomUser)
        {
            return Database.Try(() => { Repo.Rbac.DeleteUsersOfRole(idNhomUser); return true; });
        }

        // chuyển toàn bộ người dùng của vai trò cũ sang vai trò mới (dùng khi xóa vai trò)
        public bool MoveUsersToGroup(int idNhomUserCu, int idNhomUserMoi)
        {
            return Database.Try(() => { Repo.Rbac.MoveUsers(idNhomUserCu, idNhomUserMoi); return true; });
        }

        #endregion

        #region user
        // Load Users
        public void LoadUsers()
        {
            LoadNhomUsers();

            UpgradeLegacyCredentials();

            users.Clear();
            try
            {
                foreach (UserRecord r in VisibleUsers())
                {
                    User user = new User();
                    user.ID = r.Id;
                    user.Name = r.Name;
                    user.Login = r.Login;
                    user.PasswordHash = r.PasswordHash;   // chỉ giữ chuỗi băm, không có mật khẩu dạng rõ trong bộ nhớ
                    user.IdNhomUser = r.RoleId;
                    user.Description = r.Description ?? "";
                    user.Permissions = new HashSet<string>(r.Permissions);

                    users.Add(user);
                    nextUserID = user.ID + 1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading table User: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    NhomUser nhom = nhomUsers.GetNhomUserByID(r.RoleId);
                    string login = r.Login;
                    dataGridView.Rows.Add(i.ToString(), r.Name, login, nhom != null ? nhom.TenNhom : "", r.Description ?? "");

                    if (login == currentLogin)
                        dataGridView.CurrentCell = dataGridView[0, i - 1];
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong DisplayUsers", ex);
            }
        }

        public void DisplayUsers(DataGridView dataGridView, string currentLogin, int idNhomUser)
        {
            try
            {
                dataGridView.Rows.Clear();
                int i = 0;
                foreach (UserRecord r in Repo.Rbac.GetUsersOfRole(idNhomUser))
                {
                    i++;
                    string login = r.Login;
                    dataGridView.Rows.Add(i.ToString(), r.Name, login, nhomUsers.GetNhomUserByID(idNhomUser).TenNhom, r.Description ?? "");

                    if (login == currentLogin)
                        dataGridView.CurrentCell = dataGridView[0, i - 1];
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong DisplayUsers", ex);
            }
        }

        // gắn vai trò cho người dùng (1 người dùng = 1 vai trò; quyền lấy theo vai trò, không lưu riêng)
        // đồng bộ quyền đang giữ trong bộ nhớ theo vai trò của người dùng
        void SyncUserPermissions(User user)
        {
            NhomUser nhom = nhomUsers.GetNhomUserByID(user.IdNhomUser);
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
            int newId = Database.Try(() => Repo.Rbac.AddUser(ToUserRecord(user), user.IdNhomUser), -1);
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

            return false;
        }

        // Edit User
        public bool EditUser(User user, User userNew)
        {
            UserRecord rec = ToUserRecord(userNew);
            rec.Id = user.ID;
            if (Database.Try(() => { Repo.Rbac.UpdateUser(rec, userNew.IdNhomUser); return true; }))
            {
                if (!string.IsNullOrEmpty(rec.PasswordHash)) user.PasswordHash = rec.PasswordHash;
                user.Password = "";
                // quyền: lấy theo vai trò mới (giữ ngữ nghĩa cũ), nhóm: lấy từ userNew
                user.IdNhomUser = userNew.IdNhomUser;
                SyncUserPermissions(user);
                user = userNew;
                string mota = "Sửa tài khoản " + user.Name;
                ActivityLog.Write(mota);

                return true;
            }

            return false;
        }

        // Delete User
        public bool DeleteUser(User user)
        {
            if (user == currentUser)
            {
                MessageBox.Show("Không thể xóa Người sử dụng đang đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (MessageBox.Show("Bạn có thực sự muốn xóa Người sử dụng này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (Database.Try(() => { Repo.Rbac.DeleteUser(user.ID); return true; }))
                    {
                        users.Remove(user);
                        string mota = "Xóa tài khoản mới " + user.Name;
                        ActivityLog.Write(mota);

                        return true;
                    }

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
            return false;
        }

        // Display User
        public void DisplayUsers(ComboBox cbxUser, bool isHienTatCa)
        {
            try
            {
                cbxUser.Items.Clear();
                if (isHienTatCa)
                    cbxUser.Items.Add("Tất cả");

                foreach (string name in Repo.Rbac.GetUserNames())
                    cbxUser.Items.Add(name);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading and diplay table User: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong DisplayUsers", ex);
            }
        }
        #endregion
    }
}
