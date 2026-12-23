using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Pg;

namespace STM_AnNinh.Data.Repository
{
    /// <summary>Mã loại sự kiện cảnh báo AI (cột event_type của tbl_events; khớp bảng tbl_event_types). Mã không đổi, không tái sử dụng.</summary>
    public static class EventTypes
    {
        public const int FireSmoke = 1;
        public const int Crowd = 2;
        public const int RestrictedArea = 3;
        public const int Fight = 4;
        public const int Fall = 5;
        public const int Weapon = 6;
        public const int CameraTamper = 7;
    }

    /// <summary>Tên bảng sự kiện. Cảnh báo AI (mọi loại) dùng chung tbl_events / tbl_temp_events, phân biệt bằng event_type; khuôn mặt riêng.</summary>
    public static class EventTables
    {
        public const string Face = "tbl_face_events";
        public const string Events = "tbl_events";
        public const string TempEvents = "tbl_temp_events";
    }

    /// <summary>
    /// Các bảng sự kiện: tbl_face_events (khuôn mặt) và tbl_events / tbl_temp_events (cảnh báo AI gộp theo event_type).
    /// Tên bảng/cột là định danh được kiểm tra chặt; mọi giá trị đều là tham số. Lỗi DB được ném lên.
    /// </summary>
    public class EventRepository
    {
        static readonly HashSet<string> Tables = new HashSet<string> { EventTables.Face, EventTables.Events, EventTables.TempEvents };
        static readonly Regex ColumnName = new Regex("^[a-z][a-z0-9_]*$", RegexOptions.Compiled);
        readonly Db db;

        public EventRepository(Db db)
        {
            this.db = db;
        }

        static string Table(string table)
        {
            if (table == null || !Tables.Contains(table)) throw new ArgumentException("Tên bảng sự kiện không hợp lệ: " + table);
            return table;
        }

        // Cột chung của tbl_events / tbl_temp_events (không gồm id, event_type, extra, legacy_id).
        static readonly HashSet<string> CommonColumns = new HashSet<string>
        {
            "event_time", "camera_id", "camera_index", "camera_name", "original_image_file", "image_file", "recognize_time", "is_confirmed_delete",
            "thumbnail_time", "temp_delete_reason", "alert_coordinates", "alert_content", "point_code", "direction_code", "detect_confidence",
            "monitoring_limit_area", "processing_ip", "longitude", "latitude", "review_status", "reviewer", "review_note", "ai_response_json", "rec_list_json"
        };

        // Cột riêng của từng loại: lưu trong cột extra (jsonb), không phải cột thật.
        static readonly Dictionary<int, HashSet<string>> ExtraColumns = new Dictionary<int, HashSet<string>>
        {
            { EventTypes.FireSmoke, new HashSet<string>() },
            { EventTypes.Crowd, new HashSet<string> { "person_count" } },
            { EventTypes.RestrictedArea, new HashSet<string>() },
            { EventTypes.Fight, new HashSet<string> { "ai_person_response_json", "rec_crop_image", "weapon_algorithm", "matched_person_coordinates" } },
            { EventTypes.Fall, new HashSet<string> { "left_angle", "right_angle", "limit_angle", "matched_person_coordinates" } },
            { EventTypes.Weapon, new HashSet<string> { "weapon_algorithm", "matched_person_coordinates" } },
            { EventTypes.CameraTamper, new HashSet<string>() },
        };

        /// <summary>Thêm 1 sự kiện cảnh báo AI vào tbl_events (cột riêng của loại tự vào extra). Trả id mới. Giá trị null của cột chung ghi thành chuỗi rỗng như quy ước cũ.</summary>
        public long InsertEvent(int eventType, IDictionary<string, object> columns)
        {
            return InsertAi(EventTables.Events, eventType, columns, true);
        }

        /// <summary>Thêm vào bảng tạm tbl_temp_events; columns phải có "id" (= id trả về của InsertEvent).</summary>
        public void InsertTemp(int eventType, IDictionary<string, object> columns)
        {
            if (!columns.ContainsKey("id")) throw new ArgumentException("Bảng tạm cần cột id.");
            InsertAi(EventTables.TempEvents, eventType, columns, false);
        }

        long InsertAi(string table, int eventType, IDictionary<string, object> columns, bool withReturnId)
        {
            Table(table);
            HashSet<string> extraCols;
            if (!ExtraColumns.TryGetValue(eventType, out extraCols)) throw new ArgumentException("Loại sự kiện không hợp lệ: " + eventType);

            var prm = new Dictionary<string, object> { { "event_type", eventType } };
            var extra = new Dictionary<string, object>();
            var cols = new List<string> { "event_type" };
            var vals = new List<string> { "@event_type" };
            foreach (var kv in columns)
            {
                string c = Column(kv.Key);
                if (extraCols.Contains(c))
                {
                    if (kv.Value != null) extra[c] = kv.Value;
                    continue;
                }
                if (c != "id" && !CommonColumns.Contains(c)) throw new ArgumentException("Cột không hợp lệ cho sự kiện loại " + eventType + ": " + c);
                prm[c] = Value(table, c, kv.Value);
                cols.Add(c);
                vals.Add("@" + c);
            }
            if (extra.Count > 0)
            {
                prm["extra"] = JsonConvert.SerializeObject(extra);
                cols.Add("extra");
                vals.Add("cast(@extra as jsonb)");
            }
            string sql = "insert into " + Table(table) + " (" + string.Join(", ", cols) + ") values (" + string.Join(", ", vals) + ")";
            if (withReturnId) return db.Scalar<long>(sql + " returning id", prm);
            db.Execute(sql, prm);
            return 0;
        }

        static string Column(string column)
        {
            if (column == null || !ColumnName.IsMatch(column)) throw new ArgumentException("Tên cột không hợp lệ: " + column);
            return column;
        }

        // Cột kiểu chữ của từng bảng (đọc 1 lần từ information_schema): null ở cột chữ ghi thành "" như quy ước cũ, null ở cột kiểu khác ghi NULL.
        readonly Dictionary<string, HashSet<string>> textColumns = new Dictionary<string, HashSet<string>>();

        object Value(string table, string column, object value)
        {
            if (value != null) return value;
            HashSet<string> text;
            lock (textColumns)
            {
                if (!textColumns.TryGetValue(table, out text))
                {
                    text = new HashSet<string>(
                        db.GetTable("select column_name from information_schema.columns where table_schema = current_schema() and table_name = @t and data_type in ('text', 'character varying', 'character')", new { t = table })
                          .Rows.Cast<DataRow>().Select(r => (string)r[0]));
                    textColumns[table] = text;
                }
            }
            return text.Contains(column) ? "" : null;   // null thật: Dapper không nhận DBNull.Value trong từ điển tham số
        }

        /// <summary>Thêm 1 sự kiện (khóa = tên cột). Giá trị null được ghi thành chuỗi rỗng như quy ước cũ của ứng dụng. Trả id mới (bảng tạm: tự đưa "id" vào columns).</summary>
        public long Insert(string table, IDictionary<string, object> columns)
        {
            Table(table);
            var prm = new Dictionary<string, object>();
            foreach (var kv in columns)
                prm[Column(kv.Key)] = Value(table, kv.Key, kv.Value);
            string cols = string.Join(", ", prm.Keys);
            string vals = string.Join(", ", prm.Keys.Select(k => "@" + k));
            return db.Scalar<long>("insert into " + Table(table) + " (" + cols + ") values (" + vals + ") returning id", prm);
        }

        /// <summary>Ghi các cột của 1 sự kiện theo id.</summary>
        public void Update(string table, long id, IDictionary<string, object> columns)
        {
            Table(table);
            var prm = new Dictionary<string, object>();
            foreach (var kv in columns)
                prm["c_" + Column(kv.Key)] = Value(table, kv.Key, kv.Value);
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

        /// <summary>Xóa tạm (deleted = true) hoặc khôi phục: sự kiện khuôn mặt dùng is_temp_deleted, cảnh báo AI dùng is_confirmed_delete.</summary>
        public void SetDeleted(string table, long id, bool deleted)
        {
            string name = Table(table);
            string column = name == EventTables.Face ? "is_temp_deleted" : "is_confirmed_delete";
            db.Execute("update " + name + " set " + column + " = @d where id = @id", new { d = deleted, id });
        }

        /// <summary>Chỉ ghi chú, không đổi trạng thái xử lý.</summary>
        public void SetReviewNote(string table, long id, string note)
        {
            db.Execute("update " + Table(table) + " set review_note = @n where id = @id", new { n = note, id });
        }

        /// <summary>Gắn mã nhóm UID và số lần lặp lại cho 1 sự kiện (gom nhóm khuôn mặt).</summary>
        public void SetUid(string table, long id, string uid, long repeatCount)
        {
            db.Execute("update " + Table(table) + " set uid_code = @uid, repeat_count = @cnt where id = @id", new { uid, cnt = repeatCount, id });
        }

        /// <summary>Xóa dữ liệu bảng tạm tbl_temp_events có event_time trước mốc cho trước (mọi loại sự kiện).</summary>
        public void CleanTempBefore(DateTime before)
        {
            db.Execute("delete from " + EventTables.TempEvents + " where event_time < @t", new { t = before });
        }

        /// <summary>Tạo trước partition theo tháng cho tbl_face_events và tbl_events (hàm fn_create_all_event_partitions trong Database\V001__initial_schema.sql).</summary>
        public void CreatePartitions(int months)
        {
            db.Scalar<object>("select fn_create_all_event_partitions(@m)", new { m = months });
        }

        /// <summary>Xóa partition tháng đã quá tbl_options.event_retention_months (NULL/0 = giữ mãi). Trả về số partition đã xóa.</summary>
        public int DropExpiredPartitions()
        {
            return db.Scalar<int>("select fn_drop_old_event_partitions((select event_retention_months from tbl_options where id = 0))");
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
                               // sắp theo event_time để dùng index (camera_index, event_time DESC) trên từng partition (Merge Append, dừng sớm)
                               "where camera_index = @cam and detail_json is not null order by event_time desc, id desc limit 1", new { cam = cameraIndex });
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

}
