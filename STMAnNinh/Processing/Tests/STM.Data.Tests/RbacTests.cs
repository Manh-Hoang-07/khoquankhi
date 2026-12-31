using System;
using System.Linq;
using Xunit;

namespace STM.Data.Tests
{
    [Collection("db")]
    public class RbacTests
    {
        readonly DbFixture fx;
        public RbacTests(DbFixture fx) { this.fx = fx; }

        static string U() { return Guid.NewGuid().ToString("N").Substring(0, 10); }

        UserRecord NewUser(string tag)
        {
            return new UserRecord { Name = "Người dùng ' " + tag, Login = "login-" + tag, PasswordHash = "pw'" + tag, Description = "mô tả" };
        }

        [SkippableFact]
        public void Seed_Has_All_Permissions()
        {
            fx.RequireDb();
            var codes = new RbacRepository(fx.Strict).GetAllPermissionCodes();
            Assert.Equal(32, codes.Count); // 28 quyền ở Database/V002__initial_data.sql + 4 quyền menu mới ở V003__rbac_menu_moi.sql
            Assert.Contains("user.manage", codes);
            Assert.Contains("employee.delete", codes);
            Assert.Contains("summary_report.view", codes);
            Assert.Contains("device_status.view", codes);
        }

        [SkippableFact]
        public void Seed_Owner_Has_All_And_Admin_Lacks_Role_And_Database()
        {
            fx.RequireDb();
            var repo = new RbacRepository(fx.Strict);
            var all = repo.GetAllPermissionCodes();
            var roles = repo.GetRoles();
            var owner = roles.Single(x => x.Code == RbacRepository.OwnerRoleCode);
            var admin = roles.Single(x => x.Code == "admin");

            Assert.True(owner.IsSystem);
            Assert.True(all.OrderBy(x => x).SequenceEqual(owner.Permissions.OrderBy(x => x)));
            Assert.Equal(new[] { "device_status.view", "machine.manage", "role.manage", "system.backup", "system.connection", "system.restore", "system_data.manage" }, all.Except(admin.Permissions).OrderBy(x => x, StringComparer.Ordinal).ToArray()); // V003: admin không nhận device_status.view; sắp theo mã ký tự: sắp theo văn hóa thì "system_data" đứng trước "system."
            // mỗi vai trò mặc định có một tài khoản trùng tên với mã vai trò (test khác có thể thêm vai trò "role_...")
            foreach (var r in roles.Where(x => !x.Code.StartsWith("role_")))
                Assert.Contains(repo.GetUsersOfRole(r.Id), u => u.Login == r.Code);
        }

        [SkippableFact]
        public void Role_Add_Get_Update_Permissions_RoundTrip()
        {
            fx.RequireDb();
            var repo = new RbacRepository(fx.Strict);
            int id = repo.AddRole("Vai trò ' " + U(), "ghi chú", new[] { "employee.view", "employee.create", "user.manage" });
            Assert.True(id > 0);

            var r = repo.GetRole(id);
            Assert.StartsWith("Vai trò '", r.Name);
            Assert.False(r.IsSystem);
            Assert.True(new[] { "employee.view", "employee.create", "user.manage" }.OrderBy(x => x).SequenceEqual(r.Permissions.OrderBy(x => x)));

            repo.UpdateRole(id, "Tên khác", "gc", new[] { "event_report.view" });
            r = repo.GetRole(id);
            Assert.Equal("Tên khác", r.Name);
            Assert.Equal(new[] { "event_report.view" }, r.Permissions.ToArray());

            // mã quyền không tồn tại bị bỏ qua, không làm hỏng giao dịch
            repo.SetRolePermissions(id, new[] { "system_log.view", "khong.ton.tai" });
            Assert.Equal(new[] { "system_log.view" }, repo.GetRole(id).Permissions.ToArray());

            Assert.True(repo.GetRoles().Any(x => x.Id == id));
        }

        [SkippableFact]
        public void Role_With_No_Permissions()
        {
            fx.RequireDb();
            var repo = new RbacRepository(fx.Strict);
            int id = repo.AddRole("Rỗng " + U(), null, new string[0]);
            Assert.True(id > 0);
            Assert.Empty(repo.GetRole(id).Permissions);
        }

        [SkippableFact]
        public void User_Add_Get_Update_ChangePassword_Delete()
        {
            fx.RequireDb();
            var repo = new RbacRepository(fx.Strict);
            int role = repo.AddRole("R " + U(), "", new[] { "employee.view", "system.option" });
            string tag = U();
            int uid = repo.AddUser(NewUser(tag), role);
            Assert.True(uid > 0);

            var u = repo.GetUser(uid);
            Assert.Equal("login-" + tag, u.Login);
            Assert.Equal("pw'" + tag, u.PasswordHash);
            Assert.Equal(role, u.RoleId);
            Assert.True(new[] { "employee.view", "system.option" }.OrderBy(x => x).SequenceEqual(u.Permissions.OrderBy(x => x))); // quyền đi theo vai trò

            // sửa + đổi vai trò
            int role2 = repo.AddRole("R2 " + U(), "", new[] { "match_report.view" });
            u.Name = "Tên ' mới";
            repo.UpdateUser(u, role2);
            var u2 = repo.GetUser(uid);
            Assert.Equal("Tên ' mới", u2.Name);
            Assert.Equal(role2, u2.RoleId);
            Assert.Equal(new[] { "match_report.view" }, u2.Permissions.ToArray());

            // sửa không đổi vai trò
            u2.Description = "d2";
            repo.UpdateUser(u2, -1);
            Assert.Equal(role2, repo.GetUser(uid).RoleId);

            repo.ChangePassword(uid, "mk-moi'");
            Assert.Equal("mk-moi'", repo.GetUser(uid).PasswordHash);

            Assert.Contains(uid, repo.GetUsersOfRole(role2).Select(x => x.Id));
            Assert.DoesNotContain(uid, repo.GetUsersOfRole(role).Select(x => x.Id));

            repo.DeleteUser(uid);
            Assert.Null(repo.GetUser(uid));
        }

        [SkippableFact]
        public void User_Duplicate_Login_Is_Rejected_And_Leaves_No_Orphans()
        {
            fx.RequireDb();
            var repo = new RbacRepository(fx.Strict);
            int role = repo.AddRole("R " + U(), "", new string[0]);
            string tag = U();
            int first = repo.AddUser(NewUser(tag), role);
            Assert.True(first > 0);

            int before = repo.CountUsersOfRole(role);
            Assert.ThrowsAny<Exception>(() => repo.AddUser(NewUser(tag), role)); // trùng login (UNIQUE)
            Assert.Equal(before, repo.CountUsersOfRole(role)); // không để lại dòng nửa vời
        }

        [SkippableFact]
        public void Role_Delete_Blocked_While_Users_Exist_Then_Allowed()
        {
            fx.RequireDb();
            var repo = new RbacRepository(fx.Strict);
            int role = repo.AddRole("R " + U(), "", new[] { "employee.view" });
            int uid = repo.AddUser(NewUser(U()), role);

            Assert.False(repo.DeleteRole(role)); // còn người dùng
            Assert.NotNull(repo.GetRole(role));

            repo.DeleteUsersOfRole(role);
            Assert.Null(repo.GetUser(uid));
            Assert.True(repo.DeleteRole(role));
            Assert.Null(repo.GetRole(role));
        }

        [SkippableFact]
        public void Role_Delete_After_MoveUsers()
        {
            fx.RequireDb();
            var repo = new RbacRepository(fx.Strict);
            int from = repo.AddRole("F " + U(), "", new[] { "employee.view" });
            int to = repo.AddRole("T " + U(), "", new[] { "employee.create" });
            int u1 = repo.AddUser(NewUser(U()), from);
            int u2 = repo.AddUser(NewUser(U()), from);

            repo.MoveUsers(from, to);
            Assert.Equal(0, repo.CountUsersOfRole(from));
            Assert.Equal(2, repo.CountUsersOfRole(to));
            Assert.Equal(to, repo.GetUser(u1).RoleId);
            Assert.True(repo.DeleteRole(from));
            Assert.Equal(new[] { "employee.create" }, repo.GetUser(u2).Permissions.ToArray());
        }

        [SkippableFact]
        public void System_Role_Cannot_Be_Deleted()
        {
            fx.RequireDb();
            var repo = new RbacRepository(fx.Strict);
            int id = repo.AddRole("Hệ thống " + U(), "", new string[0]);
            fx.Strict.Execute("update tbl_roles set is_system = true where id = @id", new { id });
            Assert.False(repo.DeleteRole(id));
            Assert.NotNull(repo.GetRole(id));
        }

        [SkippableFact]
        public void Deleting_User_Removes_Its_Role_Link()
        {
            fx.RequireDb();
            var repo = new RbacRepository(fx.Strict);
            int role = repo.AddRole("R " + U(), "", new string[0]);
            int uid = repo.AddUser(NewUser(U()), role);
            Assert.Equal(1, repo.CountUsersOfRole(role));
            repo.DeleteUser(uid);
            Assert.Equal(0, repo.CountUsersOfRole(role)); // ON DELETE CASCADE
        }
    }
}
