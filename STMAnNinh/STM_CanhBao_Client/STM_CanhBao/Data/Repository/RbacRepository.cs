using System;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using Pg;

namespace STM_CanhBao.Data.Repository
{
    public class PermissionRecord
    {
        public int Id { get; set; }
        /// <summary>Dạng &lt;resource&gt;.&lt;action&gt;, vd. employee.update.</summary>
        public string Code { get; set; }
        public string Resource { get; set; }
        public string Action { get; set; }
        /// <summary>Nhóm chức năng của quyền (common, anninh, anninh_xuly, anninh_khaithac, canhbao...) để mỗi ứng dụng chỉ hiển thị quyền của nó.</summary>
        public string Module { get; set; }
        public string Description { get; set; }
    }
    public class RoleRecord
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsSystem { get; set; }
        /// <summary>Nhóm ứng dụng dùng vai trò này (cùng bộ giá trị với quyền: common, giamsat, canhbao...).</summary>
        public string Module { get; set; }
        /// <summary>Mã quyền của vai trò (tbl_permissions.code).</summary>
        public HashSet<string> Permissions { get; set; } = new HashSet<string>();
    }

    public class UserRecord
    {
        public int Id { get; set; }
        public string Name { get; set; }
        /// <summary>Tên đăng nhập đã mã hóa (đúng như lưu trong DB).</summary>
        public string Login { get; set; }
        /// <summary>Mật khẩu đã băm PBKDF2 (xem PasswordHasher). Rỗng khi sửa người dùng = giữ mật khẩu hiện tại.</summary>
        public string PasswordHash { get; set; }
        public string Description { get; set; }
        /// <summary>Vai trò của người dùng; -1 nếu chưa có.</summary>
        public int RoleId { get; set; } = -1;
        public HashSet<string> Permissions { get; set; } = new HashSet<string>();
    }

    /// <summary>
    /// Người dùng / vai trò / quyền (RBAC). Mỗi người dùng đúng 1 vai trò, quyền đi theo vai trò.
    /// Các thao tác nhiều bước (thêm vai trò + quyền, thêm người dùng + vai trò) chạy trong 1 giao dịch.
    /// </summary>
    public class RbacRepository
    {
        /// <summary>Mã vai trò Chủ sở hữu (tbl_roles.code): chỉ chủ sở hữu mới thấy và gán được.</summary>
        public const string OwnerRoleCode = "owner";

        readonly Db db;

        public RbacRepository(Db db)
        {
            this.db = db;
        }

        #region Quyền

        /// <summary>Toàn bộ quyền trong tbl_permissions (mỗi dòng = 1 hành động trên 1 chức năng).</summary>
        public List<PermissionRecord> GetPermissions()
        {
            return db.Query<PermissionRecord>(
                "select id as Id, code as Code, resource as Resource, action as Action, coalesce(module, 'common') as Module, coalesce(description, '') as Description from tbl_permissions order by id");
        }
        public List<string> GetAllPermissionCodes()
        {
            return db.Query<string>("select code from tbl_permissions order by id");
        }

        #endregion

        #region Vai trò

        class RoleRow { public int Id { get; set; } public string Code { get; set; } public string Name { get; set; } public string Description { get; set; } public bool IsSystem { get; set; } public string Module { get; set; } public string Perms { get; set; } }

        const string RoleSelect =
            "select r.id as Id, r.code as Code, r.name as Name, r.description as Description, r.is_system as IsSystem, r.module as Module, " +
            "coalesce((select string_agg(p.code, ',' order by p.code) from tbl_role_permissions rp join tbl_permissions p on p.id = rp.permission_id where rp.role_id = r.id), '') as Perms " +
            "from tbl_roles r ";

        static RoleRecord ToRole(RoleRow r)
        {
            return new RoleRecord
            {
                Id = r.Id, Code = r.Code, Name = r.Name, Description = r.Description, IsSystem = r.IsSystem, Module = r.Module,
                Permissions = SplitCodes(r.Perms)
            };
        }

        static HashSet<string> SplitCodes(string csv)
        {
            return new HashSet<string>((csv ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
        }

        public List<RoleRecord> GetRoles()
        {
            var rows = db.Query<RoleRow>(RoleSelect + "order by r.id");
            return rows.Select(ToRole).ToList();
        }

        public RoleRecord GetRole(int id)
        {
            var r = db.QueryFirstOrDefault<RoleRow>(RoleSelect + "where r.id = @id", new { id });
            return r == null ? null : ToRole(r);
        }

        /// <summary>Thêm vai trò + quyền (1 câu SQL duy nhất). Trả id mới; lỗi thì ném exception.</summary>
        public int AddRole(string name, string description, IEnumerable<string> permissions, string module = "common")
        {
            string code = "role_" + Guid.NewGuid().ToString("N").Substring(0, 8);
            var prm = new Dictionary<string, object>
            {
                { "code", code }, { "name", name }, { "desc", description ?? "" }, { "module", module ?? "common" }
            };
            var codes = (permissions ?? Enumerable.Empty<string>()).Distinct().ToList();
            string inList = codes.Count == 0 ? "null" : string.Join(",", codes.Select((c, i) => { prm["c" + i] = c; return "@c" + i; }));
            // 1 câu duy nhất (CTE): thêm vai trò kèm quyền, lỗi thì không có gì được ghi
            return db.Scalar<int>(
                "with r as (insert into tbl_roles (code, name, description, module) values (@code, @name, @desc, @module) returning id), " +
                "p as (insert into tbl_role_permissions (role_id, permission_id) select r.id, perm.id from r, tbl_permissions perm where perm.code in (" + inList + ")) " +
                "select id from r", prm);
        }

        /// <summary>Sửa tên/mô tả và ghi đè quyền của vai trò (1 giao dịch).</summary>
        public void UpdateRole(int id, string name, string description, IEnumerable<string> permissions)
        {
            db.InTransaction(tx =>
            {
                tx.Execute("update tbl_roles set name = @name, description = @desc where id = @id", new { name, desc = description ?? "", id });
                WritePermissions(tx, id, permissions);
            });
        }

        /// <summary>Ghi đè toàn bộ quyền của vai trò (xóa + thêm trong 1 giao dịch). Mã quyền không tồn tại bị bỏ qua.</summary>
        public void SetRolePermissions(int roleId, IEnumerable<string> permissions)
        {
            db.InTransaction(tx => WritePermissions(tx, roleId, permissions));
        }

        static void WritePermissions(DbTx tx, int roleId, IEnumerable<string> permissions)
        {
            tx.Execute("delete from tbl_role_permissions where role_id = @rid", new { rid = roleId });
            foreach (string code in (permissions ?? Enumerable.Empty<string>()).Distinct())
                tx.Execute("insert into tbl_role_permissions (role_id, permission_id) select @rid, id from tbl_permissions where code = @code",
                    new { rid = roleId, code });
        }

        /// <summary>Xóa vai trò. false nếu còn người dùng thuộc vai trò, không có vai trò đó hoặc là vai trò hệ thống.</summary>
        public bool DeleteRole(int id)
        {
            if (CountUsersOfRole(id) > 0) return false;
            bool? sys = db.Scalar<bool?>("select is_system from tbl_roles where id = @id", new { id });
            if (sys == null || sys.Value) return false;
            return db.Execute("delete from tbl_roles where id = @id", new { id }) > 0;
        }

        public int CountUsersOfRole(int roleId)
        {
            return db.Scalar<int>("select count(*) from tbl_user_roles where role_id = @r", new { r = roleId });
        }

        /// <summary>Xóa toàn bộ người dùng thuộc 1 vai trò (dùng trước khi xóa vai trò).</summary>
        public void DeleteUsersOfRole(int roleId)
        {
            db.Execute("delete from tbl_users where id in (select user_id from tbl_user_roles where role_id = @r)", new { r = roleId });
        }

        /// <summary>Chuyển toàn bộ người dùng sang vai trò khác.</summary>
        public void MoveUsers(int fromRoleId, int toRoleId)
        {
            db.Execute("update tbl_user_roles set role_id = @to where role_id = @from", new { to = toRoleId, from = fromRoleId });
        }

        #endregion

        #region Người dùng

        class UserRow
        {
            public int Id { get; set; } public string Name { get; set; } public string Login { get; set; } public string PasswordHash { get; set; }
            public string Description { get; set; }
            public int? RoleId { get; set; } public string Perms { get; set; }
        }

        const string UserSelect =
            "select u.id as Id, u.name as Name, u.login as Login, u.password as PasswordHash, u.description as Description, " +
            "g.role_id as RoleId, g.perms as Perms " +
            "from tbl_users u left join lateral (" +
            "select r.id as role_id, " +
            "coalesce((select string_agg(p.code, ',' order by p.code) from tbl_role_permissions rp join tbl_permissions p on p.id = rp.permission_id where rp.role_id = r.id), '') as perms " +
            "from tbl_user_roles ur join tbl_roles r on r.id = ur.role_id where ur.user_id = u.id order by ur.role_id limit 1) g on true ";

        static UserRecord ToUser(UserRow r)
        {
            return new UserRecord
            {
                Id = r.Id, Name = r.Name, Login = r.Login, PasswordHash = r.PasswordHash, Description = r.Description,
                RoleId = r.RoleId ?? -1, Permissions = SplitCodes(r.Perms)
            };
        }

        public List<UserRecord> GetUsers()
        {
            var rows = db.Query<UserRow>(UserSelect + "order by u.id");
            return rows.Select(ToUser).ToList();
        }

        public List<UserRecord> GetUsersOfRole(int roleId)
        {
            var rows = db.Query<UserRow>("select * from (" + UserSelect + ") x where x.RoleId = @r order by x.Name", new { r = roleId });
            return rows.Select(ToUser).ToList();
        }

        public UserRecord GetUser(int id)
        {
            var r = db.QueryFirstOrDefault<UserRow>(UserSelect + "where u.id = @id", new { id });
            return r == null ? null : ToUser(r);
        }

        public List<string> GetUserNames()
        {
            return db.Query<string>("select name from tbl_users order by name");
        }

        /// <summary>Thêm người dùng và gán vai trò (1 câu SQL duy nhất). Trả id mới; lỗi (vd trùng tên đăng nhập) thì ném exception.</summary>
        public int AddUser(UserRecord u, int roleId)
        {
            return db.Scalar<int>(
                "with u as (insert into tbl_users (name, login, password, description) " +
                "values (@Name, @Login, @PasswordHash, @Description) returning id) " +
                "insert into tbl_user_roles (user_id, role_id) select id, @rid from u returning user_id",
                new { u.Name, u.Login, u.PasswordHash, Description = u.Description ?? "", rid = roleId });
        }

        /// <summary>Sửa người dùng; roleId &gt;= 0 thì đổi luôn vai trò (-1 = giữ nguyên). Cả hai trong 1 giao dịch.</summary>
        public void UpdateUser(UserRecord u, int roleId)
        {
            db.InTransaction(tx =>
            {
                tx.Execute("update tbl_users set name = @Name, login = @Login, password = coalesce(nullif(@PasswordHash, ''), password), description = @Description, " +
                           "updated_at = now() where id = @Id",
                    new { u.Name, u.Login, u.PasswordHash, Description = u.Description ?? "", u.Id });
                if (roleId >= 0)
                {
                    tx.Execute("delete from tbl_user_roles where user_id = @uid", new { uid = u.Id });
                    tx.Execute("insert into tbl_user_roles (user_id, role_id) values (@uid, @rid)", new { uid = u.Id, rid = roleId });
                }
            });
        }

        public void DeleteUser(int id)
        {
            db.Execute("delete from tbl_users where id = @id", new { id });
        }

        /// <summary>
        /// Chuyển tài khoản cũ sang định dạng mới: login (chuỗi mã hóa 3DES của CryptorEngine) về chữ thường, mật khẩu (mã hóa hai chiều) về băm PBKDF2.
        /// <paramref name="legacyDecrypt"/> giải mã chuỗi cũ, trả rỗng nếu không phải chuỗi mã hóa (login/mật khẩu đã ở định dạng mới thì giữ nguyên).
        /// Chạy được nhiều lần / nhiều máy cùng lúc: chỉ cập nhật dòng còn nguyên giá trị cũ. Trả số tài khoản đã chuyển.
        /// </summary>
        public int UpgradeLegacyCredentials(Func<string, string> legacyDecrypt)
        {
            int n = 0;
            foreach (var row in db.Query<LegacyUserRow>("select id as Id, login as Login, password as Password from tbl_users order by id"))
            {
                string newLogin = null, newPassword = null;

                string plainLogin = legacyDecrypt(row.Login ?? "");
                if (IsPlainText(plainLogin) && plainLogin != row.Login) newLogin = plainLogin;

                if (!string.IsNullOrEmpty(row.Password) && !PasswordHasher.IsHash(row.Password))
                {
                    string plain = legacyDecrypt(row.Password);
                    if (!string.IsNullOrEmpty(plain)) newPassword = PasswordHasher.Hash(plain);
                }
                if (newLogin == null && newPassword == null) continue;

                try
                {
                    n += db.Execute("update tbl_users set login = coalesce(@newLogin::varchar, login), password = coalesce(@newPassword::text, password), updated_at = now() " +
                                    "where id = @id and login = @oldLogin and password = @oldPassword",
                        new { newLogin, newPassword, id = row.Id, oldLogin = row.Login, oldPassword = row.Password });
                }
                catch (Npgsql.PostgresException)
                {
                    // ví dụ login sau khi giải mã trùng một tài khoản khác: bỏ qua dòng này (lỗi đã được ghi log), tài khoản còn lại vẫn được chuyển
                }
            }
            return n;
        }

        // kết quả giải mã hợp lệ là chuỗi chữ thường: không rỗng, không có ký tự lỗi/điều khiển (tránh nhầm login chữ vô tình giải mã "được")
        static bool IsPlainText(string s)
        {
            return !string.IsNullOrEmpty(s) && !s.Any(c => c == '\uFFFD' || char.IsControl(c));
        }

        class LegacyUserRow { public int Id { get; set; } public string Login { get; set; } public string Password { get; set; } }

        public void ChangePassword(int userId, string passwordHash)
        {
            db.Execute("update tbl_users set password = @p, updated_at = now() where id = @id", new { p = passwordHash, id = userId });
        }

        #endregion
    }
}
