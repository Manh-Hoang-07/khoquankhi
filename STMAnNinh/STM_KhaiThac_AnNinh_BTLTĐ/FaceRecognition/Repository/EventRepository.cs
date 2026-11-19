using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using Pg;

namespace STM_KhaiThac_AnNinh
{
    /// <summary>
    /// Các bảng sự kiện (tbl_face_events, tbl_crowd_events, ... và bảng tạm tbl_temp_*_events).
    /// Tên bảng/cột là định danh được kiểm tra chặt; mọi giá trị đều là tham số. Lỗi DB được ném lên.
    /// </summary>
    public class EventRepository
    {
        static readonly Regex TableName = new Regex("^tbl_(temp_)?[a-z_]+_events$", RegexOptions.Compiled);
        static readonly Regex ColumnName = new Regex("^[a-z][a-z0-9_]*$", RegexOptions.Compiled);
        readonly Db db;

        public EventRepository(Db db)
        {
            this.db = db;
        }

        static string Table(string table)
        {
            if (table == null || !TableName.IsMatch(table)) throw new ArgumentException("Tên bảng sự kiện không hợp lệ: " + table);
            return table;
        }

        static string Column(string column)
        {
            if (column == null || !ColumnName.IsMatch(column)) throw new ArgumentException("Tên cột không hợp lệ: " + column);
            return column;
        }

        /// <summary>Thêm 1 sự kiện (khóa = tên cột). Giá trị null được ghi thành chuỗi rỗng như quy ước cũ của ứng dụng. Trả id mới (bảng tạm: tự đưa "id" vào columns).</summary>
        public long Insert(string table, IDictionary<string, object> columns)
        {
            var prm = new Dictionary<string, object>();
            foreach (var kv in columns)
                prm[Column(kv.Key)] = kv.Value ?? "";
            string cols = string.Join(", ", prm.Keys);
            string vals = string.Join(", ", prm.Keys.Select(k => "@" + k));
            return db.Scalar<long>("insert into " + Table(table) + " (" + cols + ") values (" + vals + ") returning id", prm);
        }

        /// <summary>Ghi các cột của 1 sự kiện theo id.</summary>
        public void Update(string table, long id, IDictionary<string, object> columns)
        {
            var prm = new Dictionary<string, object>();
            foreach (var kv in columns)
                prm["c_" + Column(kv.Key)] = kv.Value ?? "";
            string sets = string.Join(", ", columns.Keys.Select(k => k + " = @c_" + k));
            prm["id"] = id;
            db.Execute("update " + Table(table) + " set " + sets + " where id = @id", prm);
        }

        /// <summary>Toàn bộ cột của 1 sự kiện (0 hoặc 1 dòng).</summary>
        public DataTable GetTableById(string table, long id)
        {
            return db.GetTable("select * from " + Table(table) + " where id = @id limit 1", new { id });
        }

        /// <summary>Kiểm duyệt: status 1 = có xử lý (kèm ghi chú), 2 = bỏ qua (note = null).</summary>
        public void SetReview(string table, long id, int status, string reviewer, string note)
        {
            if (note == null)
                db.Execute("update " + Table(table) + " set review_status = @s, reviewer = @r where id = @id", new { s = status, r = reviewer, id });
            else
                db.Execute("update " + Table(table) + " set review_status = @s, reviewer = @r, review_note = @n where id = @id", new { s = status, r = reviewer, n = note, id });
        }

        /// <summary>Gắn mã nhóm UID và số lần lặp lại cho 1 sự kiện (gom nhóm khuôn mặt).</summary>
        public void SetUid(string table, long id, string uid, long repeatCount)
        {
            db.Execute("update " + Table(table) + " set uid_code = @uid, repeat_count = @cnt where id = @id", new { uid, cnt = repeatCount, id });
        }

        static readonly string[] TempTables =
        {
            "tbl_temp_crowd_events", "tbl_temp_restricted_area_events", "tbl_temp_fire_smoke_events",
            "tbl_temp_fight_events", "tbl_temp_fall_events", "tbl_temp_weapon_events"
        };

        /// <summary>Xóa dữ liệu các bảng tạm có event_time trước mốc cho trước.</summary>
        public void CleanTempBefore(DateTime before)
        {
            foreach (string table in TempTables)
                db.Execute("delete from " + table + " where event_time < @t", new { t = before });
        }

        /// <summary>Tạo trước partition theo tháng cho các bảng sự kiện (hàm fn_create_all_event_partitions trong Database\03_partitions.sql).</summary>
        public void CreatePartitions(int months)
        {
            db.Scalar<object>("select fn_create_all_event_partitions(@m)", new { m = months });
        }

        #region Khuôn mặt (tbl_face_events)

        /// <summary>Các sự kiện cùng nhóm UID trong khoảng id lân cận; uid rỗng thì chỉ lấy đúng idMin.</summary>
        public DataTable GetFaceGroup(long idMin, long range, string uid)
        {
            if ((uid ?? "").Trim() == "")
                return db.GetTable("select * from tbl_face_events where id = @id", new { id = idMin });
            return db.GetTable("select * from tbl_face_events where id >= @lo and id <= @hi and uid_code = @uid",
                new { lo = idMin - range, hi = idMin + range, uid });
        }

        /// <summary>Sự kiện mới nhất của camera có chi tiết nhận dạng.</summary>
        public DataTable GetLatestFaceWithDetail(int cameraIndex)
        {
            return db.GetTable("select event_time, original_image_file, rec_list_json, detail_json from tbl_face_events " +
                               "where camera_index = @cam and detail_json is not null order by id desc limit 1", new { cam = cameraIndex });
        }

        /// <summary>Các khuôn mặt cùng khung hình (cùng rec_list_json) quanh 1 sự kiện.</summary>
        public DataTable GetFacesInSameFrame(long idEvent, bool withAgeGender, string recListJson)
        {
            string cols = withAgeGender ? "employee_name, face_rec_x, face_rec_y, face_rec_height, gender, age"
                                        : "employee_name, face_rec_x, face_rec_y, face_rec_height";
            return db.GetTable("select " + cols + " from tbl_face_events where id >= @lo and id <= @hi and rec_list_json = @rec",
                new { lo = idEvent - 30, hi = idEvent + 30, rec = recListJson });
        }

        #endregion
    }

    /// <summary>
    /// Cổng SQL thô cho máy trạm/tool gửi lệnh về trung tâm qua REST (câu lệnh do bên gửi soạn, đã mã hóa).
    /// Chỉ dùng cho đúng việc này; mã của ứng dụng không được viết SQL mới qua đây.
    /// </summary>
    public class RawSqlRepository
    {
        readonly Db db;

        public RawSqlRepository(Db db)
        {
            this.db = db;
        }

        public int Execute(string sql)
        {
            return db.Execute(sql);
        }

        public object Scalar(string sql)
        {
            return db.Scalar<object>(sql);
        }

        public DataTable GetTable(string sql)
        {
            return db.GetTable(sql);
        }
    }
}
