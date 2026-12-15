using System.Collections.Generic;
using System.Data;
using Pg;
using Pg.Crud;

namespace STM_AnNinh.Data.Repository
{
    public class LogRepository : EntityRepository<LogRecord>
    {
        public LogRepository(Db db) : base(db) { }

        /// <summary>Ghi 1 dòng nhật ký thao tác (bản cũ, chỉ có mô tả).</summary>
        public bool Write(string computerIp, System.DateTime at, string loginName, string fullName, string description)
        {
            return Write(new LogEntry { ComputerIp = computerIp, At = at, LoginName = loginName, FullName = fullName, Description = description });
        }

        // Cột có cấu trúc do Database\V003__activity_log.sql thêm. Phần mềm có thể chạy trước khi CSDL được nâng cấp
        // (CMS-AIS nâng cấp, Khai thác thì không), nên chưa có cột thì ghi theo kiểu cũ.
        static bool structured;
        static System.DateTime nextCheck = System.DateTime.MinValue;

        bool HasStructuredColumns()
        {
            if (structured) return true;
            if (System.DateTime.Now < nextCheck) return false;
            structured = Db.Scalar<bool>("select exists (select 1 from information_schema.columns where table_schema = current_schema() and table_name = 'tbl_logs' and column_name = 'module')");
            if (!structured) nextCheck = System.DateTime.Now.AddMinutes(5);
            return structured;
        }

        /// <summary>Ghi 1 dòng nhật ký hoạt động; ném lỗi nếu CSDL không ghi được (người gọi tự xử lý).</summary>
        public bool Write(LogEntry e)
        {
            if (!HasStructuredColumns())
                return Db.Execute("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values (@ComputerIp, @At, @LoginName, @FullName, @Description, '')", e) > 0;

            return Db.Execute(
                "insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note, module, role_code, role_name, category, action, permission, target, result, detail) " +
                "values (@ComputerIp, @At, @LoginName, @FullName, @Description, '', @Module, @RoleCode, @RoleName, @Category, @Action, @Permission, @Target, @Result, @Detail)", e) > 0;
        }

        /// <summary>Tìm nhật ký trong khoảng thời gian cho báo cáo; cột trả về đặt tên như báo cáo Khai thác (NgayGio, TenDangNhap, TenDayDu, MoTa, Module, RoleCode, RoleName, Category, Action, Permission, Target, Result, Detail). Điều kiện rỗng = bỏ qua.</summary>
        public DataTable Search(System.DateTime from, System.DateTime to, string loginName, string keyword, bool desc, string roleCode = null, string category = null, string result = null)
        {
            var p = new Dictionary<string, object> { { "from", from }, { "to", to } };
            string where = "";
            bool cols = HasStructuredColumns();
            if (!string.IsNullOrEmpty(loginName)) { where += " and login_name = @login"; p["login"] = loginName; }
            if (!string.IsNullOrEmpty(keyword)) { where += " and (description ilike @kw" + (cols ? " or target ilike @kw or action ilike @kw" : "") + ")"; p["kw"] = "%" + keyword + "%"; }
            if (cols)
            {
                if (!string.IsNullOrEmpty(roleCode)) { where += " and role_code = @role"; p["role"] = roleCode; }
                if (!string.IsNullOrEmpty(category)) { where += " and category = @cat"; p["cat"] = category; }
                if (!string.IsNullOrEmpty(result)) { where += " and result = @res"; p["res"] = result; }
            }
            string extra = cols
                ? ", module as \"Module\", role_code as \"RoleCode\", role_name as \"RoleName\", category as \"Category\", action as \"Action\", permission as \"Permission\", target as \"Target\", result as \"Result\", detail as \"Detail\""
                : ", null::text as \"Module\", null::text as \"RoleCode\", null::text as \"RoleName\", null::text as \"Category\", null::text as \"Action\", null::text as \"Permission\", null::text as \"Target\", null::text as \"Result\", null::text as \"Detail\"";
            return Db.GetTable("select logged_at as \"NgayGio\", login_name as \"TenDangNhap\", full_name as \"TenDayDu\", description as \"MoTa\"" + extra + " from tbl_logs where logged_at >= @from and logged_at <= @to" + where + " order by logged_at " + (desc ? "desc" : "asc"), p);
        }

        /// <summary>Xóa nhật ký quá hạn theo tbl_options.log_retention_months (mặc định 12; NULL / &lt;= 0 = giữ mãi). CSDL chưa nâng cấp lên V003 thì bỏ qua.</summary>
        public int PurgeExpired()
        {
            if (!HasStructuredColumns()) return 0;
            return DeleteOlderThanMonths(Db.Scalar<int?>("select log_retention_months from tbl_options where id = 0"));
        }

        /// <summary>Xóa nhật ký cũ hơn số tháng giữ (NULL / &lt;= 0 = giữ mãi). Trả số dòng đã xóa.</summary>
        public int DeleteOlderThanMonths(int? months)
        {
            if (months == null || months.Value <= 0) return 0;
            return Db.Execute("delete from tbl_logs where logged_at < now() - make_interval(months => @m)", new { m = months.Value });
        }
    }

    /// <summary>Một dòng nhật ký hoạt động chờ ghi vào tbl_logs.</summary>
    public class LogEntry
    {
        public string ComputerIp { get; set; }
        public System.DateTime At { get; set; }
        public string LoginName { get; set; }
        public string FullName { get; set; }
        public string Description { get; set; }
        public string Module { get; set; }
        public string RoleCode { get; set; }
        public string RoleName { get; set; }
        public string Category { get; set; }
        public string Action { get; set; }
        public string Permission { get; set; }
        public string Target { get; set; }
        public string Result { get; set; }
        public string Detail { get; set; }
    }

    public class EmployeeRepository : EntityRepository<EmployeeRecord>
    {
        public EmployeeRepository(Db db) : base(db) { }

        /// <summary>Đổi nhóm của 1 nhân viên.</summary>
        public bool SetGroup(long id, string groupName)
        {
            return Db.Execute("update tbl_employees set group_name = @g where id = @id", new { g = groupName ?? "", id }) > 0;
        }

        /// <summary>Đổi tên phòng ban/chức vụ/nhóm hàng loạt. column: department | position | group_name.</summary>
        public bool RenameValue(string column, string oldValue, string newValue)
        {
            if (column != "department" && column != "position" && column != "group_name")
                throw new System.ArgumentException("Cột không hợp lệ: " + column);
            return Db.Execute("update tbl_employees set \"" + column + "\" = @n where \"" + column + "\" = @o", new { n = newValue, o = oldValue }) > 0;
        }

        /// <summary>Cập nhật thông tin khuôn mặt (JSON) và ảnh chính của 1 nhân viên.</summary>
        public bool SetFaceInfo(long id, string faceInfoJson, string mainFaceImageFile)
        {
            return Db.Execute("update tbl_employees set face_info_json = @j, main_face_image_file = @f where id = @id",
                new { j = faceInfoJson, f = mainFaceImageFile, id }) > 0;
        }

        /// <summary>Tìm theo bộ lọc, sắp xếp theo id.</summary>
        public DataTable Search(EmployeeFilter filter)
        {
            var prm = new Dictionary<string, object>();
            string where = filter.Build(prm);
            return Db.GetTable("select * from tbl_employees where id >= 0 " + where + " order by id", prm);
        }

        public int Count(EmployeeFilter filter)
        {
            var prm = new Dictionary<string, object>();
            string where = filter.Build(prm);
            return Db.Scalar<int>("select count(id) from tbl_employees where id >= 0 " + where, prm);
        }

        /// <summary>id, họ tên, thông tin khuôn mặt của mọi nhân viên (đồng bộ sang Elasticsearch).</summary>
        public DataTable GetFaceInfoForSync()
        {
            return Db.GetTable("select id, full_name, face_info_json from tbl_employees");
        }
    }

    /// <summary>Bộ lọc danh sách nhân viên; thuộc tính null/rỗng = không lọc.</summary>
    public class EmployeeFilter
    {
        public string Position, Department, Group;                 // so sánh bằng
        public string FullName, BirthYear, Alias, CaseName, AlertUnit, Note, Phone, EmployeeCode, Address;   // chứa chuỗi (không phân biệt hoa/thường)
        public int Status;                                          // 0 tất cả, 1 bình thường, 2 bị khóa

        static void Eq(ref string sql, IDictionary<string, object> prm, string column, string param, string value)
        {
            if (string.IsNullOrEmpty(value)) return;
            sql += " and " + column + " = @" + param; prm[param] = value;
        }

        static void Like(ref string sql, IDictionary<string, object> prm, string column, string param, string value)
        {
            if (string.IsNullOrEmpty(value)) return;
            sql += " and " + column + " ilike @" + param; prm[param] = "%" + value + "%";
        }

        internal string Build(IDictionary<string, object> prm)
        {
            string s = "";
            Eq(ref s, prm, "position", "p10", Position);
            Eq(ref s, prm, "department", "p11", Department);
            Eq(ref s, prm, "group_name", "p12", Group);
            Like(ref s, prm, "full_name", "p1", FullName);
            Like(ref s, prm, "birth_year", "p2", BirthYear);
            Like(ref s, prm, "alias", "p3", Alias);
            Like(ref s, prm, "case_name", "p4", CaseName);
            Like(ref s, prm, "alert_unit", "p5", AlertUnit);
            Like(ref s, prm, "note", "p6", Note);
            Like(ref s, prm, "phone", "p7", Phone);
            Like(ref s, prm, "employee_code", "p8", EmployeeCode);
            if (Status == 1) s += " and is_locked = false";
            else if (Status == 2) s += " and is_locked = true";
            Like(ref s, prm, "address", "p9", Address);
            return s;
        }
    }

    public class VehicleRepository : EntityRepository<VehicleRecord>
    {
        public VehicleRepository(Db db) : base(db) { }

        /// <summary>Danh sách xe đang dùng (status = 0), sắp xếp theo id.</summary>
        public DataTable GetActiveTable()
        {
            return Db.GetTable("select * from tbl_vehicles where status = 0 order by id");
        }

        public DataTable Search(string plateNumber, string ownerName)
        {
            var prm = new Dictionary<string, object>();
            string where = Where(prm, plateNumber, ownerName);
            return Db.GetTable("select * from tbl_vehicles where status = 0 " + where + " order by id", prm);
        }

        public int Count(string plateNumber, string ownerName)
        {
            var prm = new Dictionary<string, object>();
            string where = Where(prm, plateNumber, ownerName);
            return Db.Scalar<int>("select count(id) from tbl_vehicles where status = 0 " + where, prm);
        }

        static string Where(IDictionary<string, object> prm, string plateNumber, string ownerName)
        {
            string s = "";
            if (!string.IsNullOrEmpty(plateNumber)) { s += " and plate_number ilike @p1"; prm["p1"] = "%" + plateNumber + "%"; }
            if (!string.IsNullOrEmpty(ownerName)) { s += " and owner_name ilike @p2"; prm["p2"] = "%" + ownerName + "%"; }
            return s;
        }
    }

    public class DoorScheduleRepository : EntityRepository<DoorScheduleRecord>
    {
        public DoorScheduleRepository(Db db) : base(db) { }

        /// <summary>Toàn bộ cột của 1 lịch (0 hoặc 1 dòng).</summary>
        public DataTable GetTableById(long id)
        {
            return Db.GetTable("select * from tbl_door_schedules where id = @id", new { id });
        }

        /// <summary>Bỏ kích hoạt mọi lịch (trước khi kích hoạt 1 lịch mới).</summary>
        public void DeactivateAll()
        {
            Db.Execute("update tbl_door_schedules set is_active = false");
        }

        public bool NameExists(string name, long exceptId)
        {
            return Db.Scalar<long>("select count(*) from tbl_door_schedules where name = @n and id <> @id", new { n = name, id = exceptId }) > 0;
        }
    }

    public class MonitoringPointRepository : EntityRepository<MonitoringPointRecord>
    {
        public MonitoringPointRepository(Db db) : base(db) { }
    }
}
