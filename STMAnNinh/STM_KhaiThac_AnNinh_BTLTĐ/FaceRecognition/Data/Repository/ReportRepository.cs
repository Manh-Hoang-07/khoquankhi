using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Pg;

namespace STM_KhaiThac_AnNinh.Data.Repository
{
    /// <summary>
    /// Loại sự kiện báo cáo. Khuôn mặt là bảng riêng tbl_face_events; mọi cảnh báo AI (đám đông, vùng cấm, khói lửa, đánh nhau, ngã, vũ khí, camera bị che)
    /// nằm chung trong tbl_events, phân biệt bằng cột event_type (xem Source / TypeFilter). Giá trị hằng là khóa nội bộ (cũng là khóa của LegacyColumns), không phải tên bảng.
    /// </summary>
    public static class EventTables
    {
        public const string Face = "tbl_face_events";
        public const string Crowd = "ai_crowd";
        public const string RestrictedArea = "ai_restricted_area";
        public const string FireSmoke = "ai_fire_smoke";
        public const string Fight = "ai_fight";
        public const string Fall = "ai_fall";
        public const string Weapon = "ai_weapon";
        public const string CameraTamper = "ai_camera_tamper";

        /// <summary>Bảng cảnh báo AI gộp (cha partition tháng theo event_time).</summary>
        public const string AiEvents = "tbl_events";

        // khóa → mã loại (cột event_type, khớp tbl_event_types)
        static readonly Dictionary<string, int> typeCodes = new Dictionary<string, int>
        {
            { FireSmoke, 1 }, { Crowd, 2 }, { RestrictedArea, 3 }, { Fight, 4 }, { Fall, 5 }, { Weapon, 6 }, { CameraTamper, 7 }
        };

        /// <summary>true nếu là loại sự kiện hợp lệ (danh sách cố định, dùng để chặn tên bảng tùy ý đi vào SQL).</summary>
        public static bool IsKnown(string table) { return table != null && (table == Face || typeCodes.ContainsKey(table)); }

        public static string Check(string table)
        {
            if (!IsKnown(table)) throw new ArgumentException("Bảng sự kiện không hợp lệ: " + table);
            return table;
        }

        /// <summary>Bảng thật chứa loại này (tbl_face_events hoặc tbl_events).</summary>
        public static string Source(string table)
        {
            Check(table);
            return table == Face ? Face : AiEvents;
        }

        /// <summary>Điều kiện lọc loại cho cảnh báo AI (" and event_type = N"); khuôn mặt thì rỗng. Mã loại là hằng số, không đến từ người dùng.</summary>
        public static string TypeFilter(string table)
        {
            Check(table);
            return table == Face ? "" : " and event_type = " + typeCodes[table];
        }

        /// <summary>Bảng sự kiện cũ (tiền tố tblEventXxx_) → bảng mới. Truyền chuỗi bất kỳ bắt đầu bằng tiền tố cũ, ví dụ "tblEventDamDong_2026_11".</summary>
        public static string FromLegacy(string legacyName)
        {
            string n = (legacyName ?? "").ToLowerInvariant();
            if (n.StartsWith("tbleventdamdong")) return Crowd;
            if (n.StartsWith("tbleventvungcam")) return RestrictedArea;
            if (n.StartsWith("tbleventkhoichay")) return FireSmoke;
            if (n.StartsWith("tbleventdanhnhau")) return Fight;
            if (n.StartsWith("tbleventnga")) return Fall;
            if (n.StartsWith("tbleventvukhi")) return Weapon;
            if (n.StartsWith("tbleventcamche")) return CameraTamper;
            if (n.StartsWith("tblevent_") || n == "tblevent") return Face;
            if (IsKnown(legacyName)) return legacyName;
            throw new ArgumentException("Không có bảng PostgreSQL tương ứng với " + legacyName);
        }
    }

    /// <summary>Điều kiện lọc sự kiện: tên cột theo tên cũ (xem LegacyColumns), toán tử trong danh sách cố định, giá trị luôn là tham số.</summary>
    public class EventCond
    {
        public string Column { get; private set; }
        public string Op { get; private set; }
        public object Value { get; private set; }

        public EventCond(string oldColumn, string op, object value)
        {
            Column = oldColumn;
            Op = (op ?? "=").ToLowerInvariant();
            Value = value;
        }
    }

    /// <summary>
    /// Truy vấn báo cáo sự kiện (khuôn mặt, đám đông, vùng cấm, khói cháy, đánh nhau, ngã) và nhật ký.
    /// Kết quả là DataTable có **tên cột cũ** để form giữ nguyên cách đọc; mọi giá trị đi qua tham số.
    /// </summary>
    public class ReportRepository
    {
        readonly Db db;
        public ReportRepository(Db db) { this.db = db; }

        static readonly HashSet<string> ops = new HashSet<string> { "=", "<>", ">=", "<=", ">", "<", "like", "ilike", "in" };

        // ghép điều kiện: trả về chuỗi " and ..." và nạp tham số
        static string BuildWhere(string table, IEnumerable<EventCond> conds, Dictionary<string, object> p)
        {
            var sb = new System.Text.StringBuilder();
            if (conds == null) return "";
            int i = 0;
            foreach (EventCond c in conds)
            {
                if (!ops.Contains(c.Op)) throw new ArgumentException("Toán tử không hợp lệ: " + c.Op);
                string col = LegacyColumns.Column(table, c.Column);
                string name = "c" + (i++);
                if (c.Op == "in")
                {
                    sb.Append(" and " + col + " = any(@" + name + ")");
                    p[name] = ((System.Collections.IEnumerable)c.Value).Cast<object>().Select(x => x == null ? null : x.ToString()).ToArray();
                }
                else if (c.Op == "=" && c.Value is bool && !(bool)c.Value)
                {
                    // Cờ boolean (đã xóa tạm, xác nhận xóa, đối chiếu thành công...) có thể NULL ở dữ liệu cũ
                    // hoặc khi phần mềm ghi không điền: NULL được tính là false, nếu không "= false" sẽ bỏ sót cả dòng.
                    sb.Append(" and " + col + " is not true");
                }
                else
                {
                    sb.Append(" and " + col + " " + c.Op + " @" + name);
                    p[name] = c.Value;
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// Sự kiện trong khoảng thời gian [from, to], theo thứ tự thời gian. cols = tên cột cũ cần lấy (null = tất cả).
        /// limit/offset để lấy từng trang (phân trang phía server, thứ tự ổn định nhờ sắp thêm theo id).
        /// </summary>
        public DataTable Events(string table, DateTime from, DateTime to, IEnumerable<EventCond> conds, string[] cols = null, bool desc = false, int? limit = null, int? offset = null)
        {
            EventTables.Check(table);
            var p = new Dictionary<string, object> { { "from", from }, { "to", to } };
            string where = BuildWhere(table, conds, p);
            string select = cols == null ? LegacyColumns.SelectList(table) : string.Join(", ", cols.Select(c => LegacyColumns.Column(table, c) + " as \"" + c + "\""));
            string sql = "select " + select + " from " + EventTables.Source(table) + " where event_time >= @from and event_time <= @to" + EventTables.TypeFilter(table) + where +
                         " order by event_time " + (desc ? "desc" : "asc") + ", id " + (desc ? "desc" : "asc") +
                         (limit.HasValue ? " limit " + Math.Max(0, limit.Value) : "") +
                         (offset.HasValue && offset.Value > 0 ? " offset " + offset.Value : "");
            return db.GetTable(sql, p);
        }

        /// <summary>Số sự kiện khớp điều kiện trong khoảng [from, to] (đi cùng Events(..., limit, offset) để phân trang).</summary>
        public long CountEventsMatching(string table, DateTime from, DateTime to, IEnumerable<EventCond> conds)
        {
            EventTables.Check(table);
            var p = new Dictionary<string, object> { { "from", from }, { "to", to } };
            string where = BuildWhere(table, conds, p);
            return db.Scalar<long>("select count(*) from " + EventTables.Source(table) + " where event_time >= @from and event_time <= @to" + EventTables.TypeFilter(table) + where, p);
        }

        /// <summary>Đếm sự kiện theo ngày (và theo trạng thái đối chiếu nếu withMatch, chỉ có ở bảng khuôn mặt). Cột: Ngay, SoLuong, IsDoiChieuThanhCong.</summary>
        public DataTable CountByDate(string table, DateTime from, DateTime to, IEnumerable<EventCond> conds, bool withMatch)
        {
            EventTables.Check(table);
            var p = new Dictionary<string, object> { { "from", from }, { "to", to } };
            string where = BuildWhere(table, conds, p);
            string src = EventTables.Source(table);
            string type = EventTables.TypeFilter(table);
            string sql = withMatch
                ? "select cast(event_time as date) as \"Ngay\", count(id) as \"SoLuong\", is_match_success as \"IsDoiChieuThanhCong\" from " + src + " where event_time >= @from and event_time <= @to" + type + where + " group by cast(event_time as date), is_match_success order by cast(event_time as date)"
                : "select cast(event_time as date) as \"Ngay\", count(id) as \"SoLuong\" from " + src + " where event_time >= @from and event_time <= @to" + type + where + " group by cast(event_time as date) order by cast(event_time as date)";
            return db.GetTable(sql, p);
        }

        /// <summary>Một sự kiện theo id (event_time nếu biết giúp bỏ qua các partition khác).</summary>
        public DataTable Event(string table, long id, string[] cols = null, DateTime? eventTime = null)
        {
            EventTables.Check(table);
            var p = new Dictionary<string, object> { { "id", id } };
            string select = cols == null ? LegacyColumns.SelectList(table) : string.Join(", ", cols.Select(c => LegacyColumns.Column(table, c) + " as \"" + c + "\""));
            string time = "";
            if (eventTime.HasValue)
            {
                DateTime m = new DateTime(eventTime.Value.Year, eventTime.Value.Month, 1);
                p["t0"] = m; p["t1"] = m.AddMonths(1);
                time = " and event_time >= @t0 and event_time < @t1";
            }
            return db.GetTable("select " + select + " from " + EventTables.Source(table) + " where id = @id" + EventTables.TypeFilter(table) + time + " order by event_time desc limit 1", p);
        }

        /// <summary>Một sự kiện theo tên file ảnh.</summary>
        public DataTable EventByImage(string table, string imageFile, DateTime? eventTime = null)
        {
            EventTables.Check(table);
            var p = new Dictionary<string, object> { { "f", imageFile } };
            string time = "";
            if (eventTime.HasValue)
            {
                DateTime m = new DateTime(eventTime.Value.Year, eventTime.Value.Month, 1);
                p["t0"] = m; p["t1"] = m.AddMonths(1);
                time = " and event_time >= @t0 and event_time < @t1";
            }
            return db.GetTable("select " + LegacyColumns.SelectList(table) + " from " + EventTables.Source(table) + " where image_file = @f" + EventTables.TypeFilter(table) + time + " limit 1", p);
        }

        /// <summary>Số sự kiện của bảng trong khoảng thời gian (from/to null = tất cả).</summary>
        public long CountEvents(string table, DateTime? from, DateTime? to)
        {
            EventTables.Check(table);
            var p = new Dictionary<string, object>();
            string where = "";
            if (from.HasValue) { where += " and event_time >= @from"; p["from"] = from.Value; }
            if (to.HasValue) { where += " and event_time <= @to"; p["to"] = to.Value; }
            return db.Scalar<long>("select count(*) from " + EventTables.Source(table) + " where 1 = 1" + EventTables.TypeFilter(table) + where, p);
        }

        /// <summary>Sửa cột của một sự kiện (tên cột cũ → giá trị). Trả true nếu có dòng được sửa.</summary>
        public bool UpdateEvent(string table, long id, IDictionary<string, object> setByOldColumn, DateTime? eventTime = null)
        {
            EventTables.Check(table);
            var p = new Dictionary<string, object> { { "id", id } };
            var sets = new List<string>();
            int i = 0;
            foreach (var kv in setByOldColumn)
            {
                if (table != EventTables.Face && LegacyColumns.IsExtra(table, kv.Key))
                    throw new ArgumentException("Cột " + kv.Key + " nằm trong extra (jsonb), không sửa trực tiếp được.");
                string name = "s" + (i++);
                sets.Add(LegacyColumns.Column(table, kv.Key) + " = @" + name);
                p[name] = kv.Value;
            }
            string time = "";
            if (eventTime.HasValue)
            {
                DateTime m = new DateTime(eventTime.Value.Year, eventTime.Value.Month, 1);
                p["t0"] = m; p["t1"] = m.AddMonths(1);
                time = " and event_time >= @t0 and event_time < @t1";
            }
            return db.Execute("update " + EventTables.Source(table) + " set " + string.Join(", ", sets) + " where id = @id" + EventTables.TypeFilter(table) + time, p) > 0;
        }

        /// <summary>Các khuôn mặt cùng khung hình (cùng ListRec) quanh một sự kiện (id ± 30). Cột cũ: TenNhanVien, FaceRecX, FaceRecY, FaceRecHeight [, GioiTinh, Tuoi].</summary>
        public DataTable FacesInSameFrame(long idEvent, bool withAgeGender, string recListJson)
        {
            string cols = "employee_name as \"TenNhanVien\", face_rec_x as \"FaceRecX\", face_rec_y as \"FaceRecY\", face_rec_height as \"FaceRecHeight\"" +
                          (withAgeGender ? ", gender as \"GioiTinh\", age as \"Tuoi\"" : "");
            return db.GetTable("select " + cols + " from tbl_face_events where id >= @lo and id <= @hi and rec_list_json = @rec",
                new { lo = idEvent - 30, hi = idEvent + 30, rec = recListJson });
        }

        /// <summary>Các sự kiện khuôn mặt đối chiếu thành công kể từ thời điểm from, mới nhất trước (cột cũ).</summary>
        public DataTable LatestMatchedFaces(DateTime from, int limit)
        {
            return db.GetTable("select " + LegacyColumns.SelectList(EventTables.Face) + " from tbl_face_events where event_time >= @from and is_match_success = true order by id desc limit " + limit, new { from });
        }

        /// <summary>Các sự kiện cùng nhóm UID quanh idMin (± range); uid rỗng thì chỉ lấy đúng idMin (cột cũ).</summary>
        public DataTable FaceGroup(long idMin, long range, string uid)
        {
            if ((uid ?? "").Trim() == "")
                return db.GetTable("select " + LegacyColumns.SelectList(EventTables.Face) + " from tbl_face_events where id = @id", new { id = idMin });
            return db.GetTable("select " + LegacyColumns.SelectList(EventTables.Face) + " from tbl_face_events where id >= @lo and id <= @hi and uid_code = @uid",
                new { lo = idMin - range, hi = idMin + range, uid });
        }

        /// <summary>Các ảnh khuôn mặt (cột FileAnh) cắt từ cùng một ảnh toàn cảnh, tối đa limit ảnh.</summary>
        public DataTable FaceImagesOfOriginal(string originalImageFile, int limit)
        {
            return db.GetTable("select image_file as \"FileAnh\" from tbl_face_events where original_image_file = @f limit " + Math.Max(1, limit), new { f = originalImageFile });
        }

        /// <summary>Chi tiết JSON (detail_json) của sự kiện khuôn mặt theo tên file ảnh; null nếu không có.</summary>
        public string FaceDetailJsonByImage(string imageFile)
        {
            return db.Scalar<string>("select detail_json from tbl_face_events where image_file = @f limit 1", new { f = imageFile });
        }

        /// <summary>Báo cáo tổng hợp giờ đến/giờ về theo nhân viên và ngày. mode: 0 tất cả, 1 đi muộn (giờ đến &gt; ca1From), 2 về sớm (giờ về &lt; ca1To), 3 cả hai. Cột: TenNhanVien, PhongBan, Ngay, GioDen, GioVe.</summary>
        public DataTable AttendanceSummary(DateTime from, DateTime to, string nameLike, string departmentLike, int mode, TimeSpan ca1From, TimeSpan ca1To)
        {
            var p = new Dictionary<string, object> { { "from", from }, { "to", to } };
            string where = "";
            if (!string.IsNullOrEmpty(nameLike)) { where += " and employee_name ilike @n"; p["n"] = "%" + nameLike + "%"; }
            if (!string.IsNullOrEmpty(departmentLike)) { where += " and department ilike @d"; p["d"] = "%" + departmentLike + "%"; }
            string having = "";
            if (mode == 1) { having = " having cast(min(event_time) as time) > @t1"; p["t1"] = ca1From; }
            else if (mode == 2) { having = " having cast(max(event_time) as time) < @t2"; p["t2"] = ca1To; }
            else if (mode == 3) { having = " having cast(min(event_time) as time) > @t1 and cast(max(event_time) as time) < @t2"; p["t1"] = ca1From; p["t2"] = ca1To; }
            string sql = "select employee_name as \"TenNhanVien\", department as \"PhongBan\", cast(event_time as date) as \"Ngay\", min(event_time) as \"GioDen\", max(event_time) as \"GioVe\" " +
                         "from tbl_face_events where employee_name <> '' and employee_name is not null and event_time >= @from and event_time <= @to" + where + " and id > 0 " +
                         "group by employee_name, department, cast(event_time as date)" + having + " order by 3, 2, 1";
            return db.GetTable(sql, p);
        }

        // ---- danh sách nhân viên / đối tượng (cột cũ của tblNhanVien) ----
        public DataTable Employees(EmployeeFilter filter)
        {
            var prm = new Dictionary<string, object>();
            string where = filter.Build(prm);
            return db.GetTable("select " + LegacyColumns.SelectList("tbl_employees") + " from tbl_employees where id >= 0 " + where + " order by id", prm);
        }

        public int EmployeeCount(EmployeeFilter filter)
        {
            var prm = new Dictionary<string, object>();
            string where = filter.Build(prm);
            return db.Scalar<int>("select count(id) from tbl_employees where id >= 0 " + where, prm);
        }

        /// <summary>ID, HoTen, ThongTinKhuonMat của mọi nhân viên (cột cũ), để đồng bộ khuôn mặt sang Elasticsearch.</summary>
        public DataTable EmployeeFaceInfo()
        {
            return db.GetTable("select id as \"ID\", full_name as \"HoTen\", face_info_json as \"ThongTinKhuonMat\" from tbl_employees");
        }

        // ---- danh sách xe (cột cũ của tblVehicle) ----
        public DataTable Vehicles(string plateNumber, string ownerName)
        {
            var prm = new Dictionary<string, object>();
            string where = VehicleWhere(prm, plateNumber, ownerName);
            return db.GetTable("select " + LegacyColumns.SelectList("tbl_vehicles") + " from tbl_vehicles where status = 0 " + where + " order by id", prm);
        }

        public int VehicleCount(string plateNumber, string ownerName)
        {
            var prm = new Dictionary<string, object>();
            string where = VehicleWhere(prm, plateNumber, ownerName);
            return db.Scalar<int>("select count(id) from tbl_vehicles where status = 0 " + where, prm);
        }

        static string VehicleWhere(IDictionary<string, object> prm, string plateNumber, string ownerName)
        {
            string s = "";
            if (!string.IsNullOrEmpty(plateNumber)) { s += " and plate_number ilike @p1"; prm["p1"] = "%" + plateNumber + "%"; }
            if (!string.IsNullOrEmpty(ownerName)) { s += " and owner_name ilike @p2"; prm["p2"] = "%" + ownerName + "%"; }
            return s;
        }

        // ---- nhật ký hệ thống (tbl_logs) ----
        static bool logColumns;   // tbl_logs đã có cột của V001__initial_schema.sql (CMS-AIS nâng cấp CSDL, Khai thác không tự nâng)
        static DateTime logColumnsCheck = DateTime.MinValue;

        bool HasLogColumns()
        {
            if (logColumns) return true;
            if (DateTime.Now < logColumnsCheck) return false;
            logColumns = db.Scalar<bool>("select exists (select 1 from information_schema.columns where table_schema = current_schema() and table_name = 'tbl_logs' and column_name = 'module')");
            if (!logColumns) logColumnsCheck = DateTime.Now.AddMinutes(5);
            return logColumns;
        }

        /// <summary>Nhật ký trong khoảng thời gian, tên cột cũ (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) và cột mới (Module, RoleCode, RoleName, Category, Action, Permission, Target, Result, Detail; NULL nếu CSDL chưa nâng cấp); các điều kiện rỗng = bỏ qua.</summary>
        public DataTable Logs(DateTime from, DateTime to, string loginName, string keyword, bool desc, string module, string category = null, string result = null)
        {
            var p = new Dictionary<string, object> { { "from", from }, { "to", to } };
            string where = "";
            bool cols = HasLogColumns();
            if (!string.IsNullOrEmpty(loginName)) { where += " and login_name = @login"; p["login"] = loginName; }
            if (!string.IsNullOrEmpty(keyword)) { where += " and (description ilike @kw" + (cols ? " or target ilike @kw or action ilike @kw" : "") + ")"; p["kw"] = "%" + keyword + "%"; }
            if (cols)
            {
                where += " and (module = @module or coalesce(module, '') = '')"; p["module"] = module;   // chỉ log của phần mềm đang chạy; dòng cũ chưa ghi module vẫn hiện
                if (!string.IsNullOrEmpty(category)) { where += " and category = @cat"; p["cat"] = category; }
                if (!string.IsNullOrEmpty(result)) { where += " and result = @res"; p["res"] = result; }
            }
            string extra = cols
                ? ", module as \"Module\", role_code as \"RoleCode\", role_name as \"RoleName\", category as \"Category\", action as \"Action\", permission as \"Permission\", target as \"Target\", result as \"Result\", detail as \"Detail\""
                : ", null::text as \"Module\", null::text as \"RoleCode\", null::text as \"RoleName\", null::text as \"Category\", null::text as \"Action\", null::text as \"Permission\", null::text as \"Target\", null::text as \"Result\", null::text as \"Detail\"";
            return db.GetTable("select " + LegacyColumns.SelectList("tbl_logs") + extra + " from tbl_logs where logged_at >= @from and logged_at <= @to" + where + " order by logged_at " + (desc ? "desc" : "asc"), p);
        }

        // ---- cảnh báo thiết bị (do STM_CanhBao_Server ghi) ----
        /// <summary>Cảnh báo tủ kỹ thuật, cột mới (alert_time, technical_cabinet_id, cabinet_code, location, ...). orderByCabinet: sắp theo mã tủ rồi thời gian.</summary>
        public DataTable CabinetAlerts(DateTime from, DateTime to, long? cabinetId, bool orderByCabinet)
        {
            var p = new Dictionary<string, object> { { "from", from }, { "to", to } };
            string where = "";
            if (cabinetId.HasValue) { where += " and technical_cabinet_id = @cab"; p["cab"] = cabinetId.Value; }
            return db.GetTable("select * from tbl_cabinet_alerts where alert_time >= @from and alert_time <= @to" + where + " order by " + (orderByCabinet ? "cabinet_code, alert_time" : "alert_time"), p);
        }

        public DataTable ComputerAlerts(DateTime from, DateTime to, int? computerCode, bool orderByComputer)
        {
            var p = new Dictionary<string, object> { { "from", from }, { "to", to } };
            string where = "";
            if (computerCode.HasValue) { where += " and computer_code = @code"; p["code"] = computerCode.Value; }
            return db.GetTable("select * from tbl_computer_alerts where alert_time >= @from and alert_time <= @to" + where + " order by " + (orderByComputer ? "computer_code, alert_time" : "alert_time"), p);
        }
    }
}
