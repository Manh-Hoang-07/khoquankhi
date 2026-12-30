using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using Pg;

using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Data.Repository
{
    /// <summary>MÃ£ loáº¡i sá»± kiá»‡n cáº£nh bÃ¡o AI (cá»™t event_type cá»§a tbl_events; khá»›p báº£ng tbl_event_types). MÃ£ khÃ´ng Ä‘á»•i, khÃ´ng tÃ¡i sá»­ dá»¥ng.</summary>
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

    /// <summary>TÃªn báº£ng sá»± kiá»‡n. Cáº£nh bÃ¡o AI (má»i loáº¡i) dÃ¹ng chung tbl_events / tbl_temp_events, phÃ¢n biá»‡t báº±ng event_type; khuÃ´n máº·t riÃªng.</summary>
    public static class EventTables
    {
        public const string Face = "tbl_face_events";
        public const string Events = "tbl_events";
        public const string TempEvents = "tbl_temp_events";
    }

    /// <summary>
    /// CÃ¡c báº£ng sá»± kiá»‡n: tbl_face_events (khuÃ´n máº·t) vÃ  tbl_events / tbl_temp_events (cáº£nh bÃ¡o AI gá»™p theo event_type).
    /// TÃªn báº£ng/cá»™t lÃ  Ä‘á»‹nh danh Ä‘Æ°á»£c kiá»ƒm tra cháº·t; má»i giÃ¡ trá»‹ Ä‘á»u lÃ  tham sá»‘. Lá»—i DB Ä‘Æ°á»£c nÃ©m lÃªn.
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
            if (table == null || !Tables.Contains(table)) throw new ArgumentException("TÃªn báº£ng sá»± kiá»‡n khÃ´ng há»£p lá»‡: " + table);
            return table;
        }

        // Cá»™t chung cá»§a tbl_events / tbl_temp_events (khÃ´ng gá»“m id, event_type, extra, legacy_id).
        static readonly HashSet<string> CommonColumns = new HashSet<string>
        {
            "event_time", "camera_id", "camera_index", "camera_name", "original_image_file", "image_file", "recognize_time", "is_confirmed_delete",
            "thumbnail_time", "temp_delete_reason", "alert_coordinates", "alert_content", "point_code", "direction_code", "detect_confidence",
            "monitoring_limit_area", "processing_ip", "longitude", "latitude", "review_status", "reviewer", "review_note", "ai_response_json", "rec_list_json"
        };

        // Cá»™t riÃªng cá»§a tá»«ng loáº¡i: lÆ°u trong cá»™t extra (jsonb), khÃ´ng pháº£i cá»™t tháº­t.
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

        /// <summary>ThÃªm 1 sá»± kiá»‡n cáº£nh bÃ¡o AI vÃ o tbl_events (cá»™t riÃªng cá»§a loáº¡i tá»± vÃ o extra). Tráº£ id má»›i. GiÃ¡ trá»‹ null cá»§a cá»™t chung ghi thÃ nh chuá»—i rá»—ng nhÆ° quy Æ°á»›c cÅ©.</summary>
        public long InsertEvent(int eventType, IDictionary<string, object> columns)
        {
            return InsertAi(EventTables.Events, eventType, columns, true);
        }

        /// <summary>ThÃªm vÃ o báº£ng táº¡m tbl_temp_events; columns pháº£i cÃ³ "id" (= id tráº£ vá» cá»§a InsertEvent).</summary>
        public void InsertTemp(int eventType, IDictionary<string, object> columns)
        {
            if (!columns.ContainsKey("id")) throw new ArgumentException("Báº£ng táº¡m cáº§n cá»™t id.");
            InsertAi(EventTables.TempEvents, eventType, columns, false);
        }

        long InsertAi(string table, int eventType, IDictionary<string, object> columns, bool withReturnId)
        {
            Table(table);
            HashSet<string> extraCols;
            if (!ExtraColumns.TryGetValue(eventType, out extraCols)) throw new ArgumentException("Loáº¡i sá»± kiá»‡n khÃ´ng há»£p lá»‡: " + eventType);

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
                if (c != "id" && !CommonColumns.Contains(c)) throw new ArgumentException("Cá»™t khÃ´ng há»£p lá»‡ cho sá»± kiá»‡n loáº¡i " + eventType + ": " + c);
                prm[c] = Value(table, c, kv.Value);
                cols.Add(c);
                vals.Add("@" + c);
            }
            if (extra.Count > 0)
            {
                prm["extra"] = Json.Serialize(extra);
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
            if (column == null || !ColumnName.IsMatch(column)) throw new ArgumentException("TÃªn cá»™t khÃ´ng há»£p lá»‡: " + column);
            return column;
        }

        // Cá»™t kiá»ƒu chá»¯ cá»§a tá»«ng báº£ng (Ä‘á»c 1 láº§n tá»« information_schema): null á»Ÿ cá»™t chá»¯ ghi thÃ nh "" nhÆ° quy Æ°á»›c cÅ©, null á»Ÿ cá»™t kiá»ƒu khÃ¡c ghi NULL.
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
            return text.Contains(column) ? "" : null;   // null tháº­t: Dapper khÃ´ng nháº­n DBNull.Value trong tá»« Ä‘iá»ƒn tham sá»‘
        }

        /// <summary>ThÃªm 1 sá»± kiá»‡n (khÃ³a = tÃªn cá»™t). GiÃ¡ trá»‹ null Ä‘Æ°á»£c ghi thÃ nh chuá»—i rá»—ng nhÆ° quy Æ°á»›c cÅ© cá»§a á»©ng dá»¥ng. Tráº£ id má»›i (báº£ng táº¡m: tá»± Ä‘Æ°a "id" vÃ o columns).</summary>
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

        /// <summary>Ghi cÃ¡c cá»™t cá»§a 1 sá»± kiá»‡n theo id.</summary>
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

        /// <summary>ToÃ n bá»™ cá»™t cá»§a 1 sá»± kiá»‡n (0 hoáº·c 1 dÃ²ng).</summary>
        public DataTable GetTableById(string table, long id)
        {
            return db.GetTable("select * from " + Table(table) + " where id = @id limit 1", new { id });
        }

        /// <summary>Kiá»ƒm duyá»‡t: status 1 = cÃ³ xá»­ lÃ½ (kÃ¨m ghi chÃº), 2 = bá» qua (note = null).</summary>
        public void SetReview(string table, long id, int status, string reviewer, string note)
        {
            if (note == null)
                db.Execute("update " + Table(table) + " set review_status = @s, reviewer = @r where id = @id", new { s = status, r = reviewer, id });
            else
                db.Execute("update " + Table(table) + " set review_status = @s, reviewer = @r, review_note = @n where id = @id", new { s = status, r = reviewer, n = note, id });
        }

        /// <summary>XÃ³a táº¡m (deleted = true) hoáº·c khÃ´i phá»¥c: sá»± kiá»‡n khuÃ´n máº·t dÃ¹ng is_temp_deleted, cáº£nh bÃ¡o AI dÃ¹ng is_confirmed_delete.</summary>
        public void SetDeleted(string table, long id, bool deleted)
        {
            string name = Table(table);
            string column = name == EventTables.Face ? "is_temp_deleted" : "is_confirmed_delete";
            db.Execute("update " + name + " set " + column + " = @d where id = @id", new { d = deleted, id });
        }

        /// <summary>Chá»‰ ghi chÃº, khÃ´ng Ä‘á»•i tráº¡ng thÃ¡i xá»­ lÃ½.</summary>
        public void SetReviewNote(string table, long id, string note)
        {
            db.Execute("update " + Table(table) + " set review_note = @n where id = @id", new { n = note, id });
        }

        /// <summary>Gáº¯n mÃ£ nhÃ³m UID vÃ  sá»‘ láº§n láº·p láº¡i cho 1 sá»± kiá»‡n (gom nhÃ³m khuÃ´n máº·t).</summary>
        public void SetUid(string table, long id, string uid, long repeatCount)
        {
            db.Execute("update " + Table(table) + " set uid_code = @uid, repeat_count = @cnt where id = @id", new { uid, cnt = repeatCount, id });
        }

        /// <summary>XÃ³a dá»¯ liá»‡u báº£ng táº¡m tbl_temp_events cÃ³ event_time trÆ°á»›c má»‘c cho trÆ°á»›c (má»i loáº¡i sá»± kiá»‡n).</summary>
        public void CleanTempBefore(DateTime before)
        {
            db.Execute("delete from " + EventTables.TempEvents + " where event_time < @t", new { t = before });
        }

        /// <summary>Táº¡o trÆ°á»›c partition theo thÃ¡ng cho tbl_face_events vÃ  tbl_events (hÃ m fn_create_all_event_partitions trong Database\V001__initial_schema.sql).</summary>
        public void CreatePartitions(int months)
        {
            db.Scalar<object>("select fn_create_all_event_partitions(@m)", new { m = months });
        }

        /// <summary>XÃ³a partition thÃ¡ng Ä‘Ã£ quÃ¡ tbl_options.event_retention_months (NULL/0 = giá»¯ mÃ£i). Tráº£ vá» sá»‘ partition Ä‘Ã£ xÃ³a.</summary>
        public int DropExpiredPartitions()
        {
            return db.Scalar<int>("select fn_drop_old_event_partitions((select event_retention_months from tbl_options where id = 0))");
        }

        #region KhuÃ´n máº·t (tbl_face_events)

        /// <summary>CÃ¡c sá»± kiá»‡n cÃ¹ng nhÃ³m UID trong khoáº£ng id lÃ¢n cáº­n; uid rá»—ng thÃ¬ chá»‰ láº¥y Ä‘Ãºng idMin.</summary>
        public DataTable GetFaceGroup(long idMin, long range, string uid)
        {
            if ((uid ?? "").Trim() == "")
                return db.GetTable("select * from tbl_face_events where id = @id", new { id = idMin });
            return db.GetTable("select * from tbl_face_events where id >= @lo and id <= @hi and uid_code = @uid",
                new { lo = idMin - range, hi = idMin + range, uid });
        }

        /// <summary>Sá»± kiá»‡n má»›i nháº¥t cá»§a camera cÃ³ chi tiáº¿t nháº­n dáº¡ng.</summary>
        public DataTable GetLatestFaceWithDetail(int cameraIndex)
        {
            return db.GetTable("select event_time, original_image_file, rec_list_json, detail_json from tbl_face_events " +
                               // sáº¯p theo event_time Ä‘á»ƒ dÃ¹ng index (camera_index, event_time DESC) trÃªn tá»«ng partition (Merge Append, dá»«ng sá»›m)
                               "where camera_index = @cam and detail_json is not null order by event_time desc, id desc limit 1", new { cam = cameraIndex });
        }

        /// <summary>CÃ¡c khuÃ´n máº·t cÃ¹ng khung hÃ¬nh (cÃ¹ng rec_list_json) quanh 1 sá»± kiá»‡n.</summary>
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
