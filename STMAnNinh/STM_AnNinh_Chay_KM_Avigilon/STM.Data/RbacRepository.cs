using System;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using Databases.PostgreSql;

namespace STM.Data
{
    public class RoleRecord
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsSystem { get; set; }
        /// <summary>Mã quyền của vai trò (tbl_permissions.code).</summary>
        public HashSet<string> Permissions { get; set; } = new HashSet<string>();
    }

    public class UserRecord
    {
        public int Id { get; set; }
        public string Name { get; set; }
        /// <summary>Tên đăng nhập đã mã hóa (đúng như lưu trong DB).</summary>
        public string Login { get; set; }
        public string PasswordHash { get; set; }
        public string Description { get; set; }
        public string WebLogin { get; set; }
        public string WebPasswordHash { get; set; }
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
        readonly IPgConnection db;

        public RbacRepository(IPgConnection db)
        {
            this.db = db;
        }

        #region Quyền

        public List<string> GetAllPermissionCodes()
        {
            return db.Query<string>("select code from tbl_permissions order by id") ?? new List<string>();
        }

        #endregion

        #region Vai trò

        class RoleRow { public int Id { get; set; } public string Code { get; set; } public string Name { get; set; } public string Description { get; set; } public bool IsSystem { get; set; } public string Perms { get; set; } }

        const string RoleSelect =
            "select r.id as Id, r.code as Code, r.name as Name, r.description as Description, r.is_system as IsSystem, " +
            "coalesce((select string_agg(p.code, ',' order by p.code) from tbl_role_permissions rp join tbl_permissions p on p.id = rp.permission_id where rp.role_id = r.id), '') as Perms " +
            "from tbl_roles r ";

        static RoleRecord ToRole(RoleRow r)
        {
            return new RoleRecord
            {
                Id = r.Id, Code = r.Code, Name = r.Name, Description = r.Description, IsSystem = r.IsSystem,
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
            return rows == null ? new List<RoleRecord>() : rows.Select(ToRole).ToList();
        }

        public RoleRecord GetRole(int id)
        {
            var r = db.QueryFirstOrDefault<RoleRow>(RoleSelect + "where r.id = @id", new { id });
            return r == null ? null : ToRole(r);
        }

        /// <summary>Thêm vai trò + quyền (1 giao dịch). Trả id mới, -1 nếu lỗi.</summary>
        public int AddRole(string name, string description, IEnumerable<string> permissions)
        {
            string code = "role_" + Guid.NewGuid().ToString("N").Substring(0, 8);
            var prm = new Dictionary<string, object>
            {
                { "code", code }, { "name", name }, { "desc", description ?? "" }
            };
            var codes = (permissions ?? Enumerable.Empty<string>()).Distinct().ToList();
            string inList = codes.Count == 0 ? "null" : string.Join(",", codes.Select((c, i) => { prm["c" + i] = c; return "@c" + i; }));
            // 1 câu duy nhất (CTE): thêm vai trò kèm quyền, lỗi thì không có gì được ghi
            object id = db.GetValue(
                "with r as (insert into tbl_roles (code, name, description) values (@code, @name, @desc) returning id), " +
                "p as (insert into tbl_role_permissions (role_id, permission_id) select r.id, perm.id from r, tbl_permissions perm where perm.code in (" + inList + ")) " +
                "select id from r", prm);
            return id == null ? -1 : Convert.ToInt32(id);
        }

        public bool UpdateRole(int id, string name, string description, IEnumerable<string> permissions)
        {
            if (!db.ExecuteCommand("update tbl_roles set name = @name, description = @desc where id = @id", new { name, desc = description ?? "", id }))
                return false;
            return SetRolePermissions(id, permissions);
        }

        /// <summary>Ghi đè toàn bộ quyền của vai trò (xóa + thêm trong 1 giao dịch). Mã quyền không tồn tại bị bỏ qua.</summary>
        public bool SetRolePermissions(int roleId, IEnumerable<string> permissions)
        {
            var stmts = new List<PgStatement> { new PgStatement("delete from tbl_role_permissions where role_id = @rid", new { rid = roleId }) };
            foreach (string code in (permissions ?? Enumerable.Empty<string>()).Distinct())
                stmts.Add(new PgStatement("insert into tbl_role_permissions (role_id, permission_id) select @rid, id from tbl_permissions where code = @code",
                    new { rid = roleId, code }));
            return db.ExecuteTransaction(stmts);
        }

        /// <summary>Xóa vai trò. Thất bại (false) nếu còn người dùng thuộc vai trò (khóa ngoại RESTRICT) hoặc là vai trò hệ thống.</summary>
        public bool DeleteRole(int id)
        {
            if (CountUsersOfRole(id) > 0) return false;
            object sys = db.GetValue("select is_system from tbl_roles where id = @id", new { id });
            if (sys == null || (sys is bool && (bool)sys)) return false; // không có vai trò đó hoặc là vai trò hệ thống
            return db.ExecuteCommand("delete from tbl_roles where id = @id", new { id });
        }

        public int CountUsersOfRole(int roleId)
        {
            return Convert.ToInt32(db.GetValue("select count(*) from tbl_user_roles where role_id = @r", new { r = roleId }));
        }

        /// <summary>Xóa toàn bộ người dùng thuộc 1 vai trò (dùng trước khi xóa vai trò).</summary>
        public bool DeleteUsersOfRole(int roleId)
        {
            return db.ExecuteCommand("delete from tbl_users where id in (select user_id from tbl_user_roles where role_id = @r)", new { r = roleId });
        }

        /// <summary>Chuyển toàn bộ người dùng sang vai trò khác.</summary>
        public bool MoveUsers(int fromRoleId, int toRoleId)
        {
            return db.ExecuteCommand("update tbl_user_roles set role_id = @to where role_id = @from", new { to = toRoleId, from = fromRoleId });
        }

        #endregion

        #region Người dùng

        class UserRow
        {
            public int Id { get; set; } public string Name { get; set; } public string Login { get; set; } public string PasswordHash { get; set; }
            public string Description { get; set; } public string WebLogin { get; set; } public string WebPasswordHash { get; set; }
            public int? RoleId { get; set; } public string Perms { get; set; }
        }

        const string UserSelect =
            "select u.id as Id, u.name as Name, u.login as Login, u.password_hash as PasswordHash, u.description as Description, " +
            "u.web_login as WebLogin, u.web_password_hash as WebPasswordHash, g.role_id as RoleId, g.perms as Perms " +
            "from tbl_users u left join lateral (" +
            "select r.id as role_id, " +
            "coalesce((select string_agg(p.code, ',' order by p.code) from tbl_role_permissions rp join tbl_permissions p on p.id = rp.permission_id where rp.role_id = r.id), '') as perms " +
            "from tbl_user_roles ur join tbl_roles r on r.id = ur.role_id where ur.user_id = u.id order by ur.role_id limit 1) g on true ";

        static UserRecord ToUser(UserRow r)
        {
            return new UserRecord
            {
                Id = r.Id, Name = r.Name, Login = r.Login, PasswordHash = r.PasswordHash, Description = r.Description,
                WebLogin = r.WebLogin, WebPasswordHash = r.WebPasswordHash,
                RoleId = r.RoleId ?? -1, Permissions = SplitCodes(r.Perms)
            };
        }

        public List<UserRecord> GetUsers()
        {
            var rows = db.Query<UserRow>(UserSelect + "order by u.id");
            return rows == null ? new List<UserRecord>() : rows.Select(ToUser).ToList();
        }

        public List<UserRecord> GetUsersOfRole(int roleId)
        {
            var rows = db.Query<UserRow>("select * from (" + UserSelect + ") x where x.RoleId = @r order by x.Name", new { r = roleId });
            return rows == null ? new List<UserRecord>() : rows.Select(ToUser).ToList();
        }

        public UserRecord GetUser(int id)
        {
            var r = db.QueryFirstOrDefault<UserRow>(UserSelect + "where u.id = @id", new { id });
            return r == null ? null : ToUser(r);
        }

        public List<string> GetUserNames()
        {
            return db.Query<string>("select name from tbl_users order by name") ?? new List<string>();
        }

        /// <summary>Thêm người dùng và gán vai trò trong 1 giao dịch. Trả id mới, -1 nếu lỗi (vd trùng tên đăng nhập).</summary>
        public int AddUser(UserRecord u, int roleId)
        {
            // 1 câu duy nhất (CTE): thêm người dùng và gán vai trò cùng lúc, lỗi thì không có gì được ghi
            object id = db.GetValue(
                "with u as (insert into tbl_users (name, login, password_hash, description, web_login, web_password_hash) " +
                "values (@Name, @Login, @PasswordHash, @Description, @WebLogin, @WebPasswordHash) returning id) " +
                "insert into tbl_user_roles (user_id, role_id) select id, @rid from u returning user_id",
                new { u.Name, u.Login, u.PasswordHash, Description = u.Description ?? "", u.WebLogin, u.WebPasswordHash, rid = roleId });
            return id == null ? -1 : Convert.ToInt32(id);
        }

        /// <summary>Sửa người dùng; roleId &gt; 0 thì đổi luôn vai trò. Cả hai trong 1 giao dịch.</summary>
        public bool UpdateUser(UserRecord u, int roleId)
        {
            var stmts = new List<PgStatement>
            {
                new PgStatement("update tbl_users set name = @Name, login = @Login, password_hash = @PasswordHash, description = @Description, " +
                                "web_login = @WebLogin, web_password_hash = @WebPasswordHash, updated_at = now() where id = @Id",
                    new { u.Name, u.Login, u.PasswordHash, Description = u.Description ?? "", u.WebLogin, u.WebPasswordHash, u.Id })
            };
            if (roleId > 0)
            {
                stmts.Add(new PgStatement("delete from tbl_user_roles where user_id = @uid", new { uid = u.Id }));
                stmts.Add(new PgStatement("insert into tbl_user_roles (user_id, role_id) values (@uid, @rid)", new { uid = u.Id, rid = roleId }));
            }
            return db.ExecuteTransaction(stmts);
        }

        public bool DeleteUser(int id)
        {
            return db.ExecuteCommand("delete from tbl_users where id = @id", new { id });
        }

        public bool ChangePassword(int userId, string passwordHash)
        {
            return db.ExecuteCommand("update tbl_users set password_hash = @p, updated_at = now() where id = @id", new { p = passwordHash, id = userId });
        }

        #endregion
    }
}
