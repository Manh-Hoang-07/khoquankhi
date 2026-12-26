using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Pg;
using STM_AnNinh.Core.Reports;

namespace STM_AnNinh.Data.Repository
{
    /// <summary>Một dòng đếm của thống kê: (kỳ hoặc camera, loại cảnh báo AI (0 = khuôn mặt), số lượng).</summary>
    public struct EventCount
    {
        public DateTime Bucket;
        public int CameraId;
        public string CameraName;
        public int AiType;
        public long Count;
    }

    /// <summary>Một dòng đếm chi tiết: (kỳ hoặc camera, trạng thái, nội dung cảnh báo, số lượng).</summary>
    public struct EventBreakdown
    {
        public DateTime Bucket;
        public int CameraId;
        public string CameraName;
        /// <summary>Cảnh báo AI: review_status (0 chưa xử lý, 1 đã xử lý, 2 bỏ qua). Khuôn mặt: 1 khớp người, 0 người lạ.</summary>
        public int Status;
        /// <summary>alert_content viết thường (smoke, fire, sung, dao...); rỗng với khuôn mặt.</summary>
        public string Content;
        public long Count;
    }

    /// <summary>Camera chọn được trên bộ lọc báo cáo (mọi máy xử lý).</summary>
    public sealed class ReportCamera
    {
        public int Id;
        public string Name;
        public int MachineId;
        public override string ToString() { return Name; }
    }

    /// <summary>
    /// Báo cáo cảnh báo AI (tbl_events, phân biệt event_type) và khuôn mặt (tbl_face_events) trên PostgreSQL.
    /// Logic tương tự ReportRepository của Khai Thác nhưng viết thẳng theo tên cột mới. Bỏ các dòng đã xác nhận xóa.
    /// Các bảng partition theo tháng theo event_time nên điều kiện thời gian luôn có để PostgreSQL chỉ đọc các tháng cần.
    /// </summary>
    public sealed class EventReportRepository
    {
        const string AiColumns = "id, event_time, event_type, camera_index, camera_name, point_code, alert_content, review_status, reviewer, review_note, image_file, original_image_file, processing_ip, latitude, longitude";
        const string FaceColumns = "id, event_time, camera_index, camera_name, employee_name, employee_code, department, is_match_success, display_match_score, note, review_status, reviewer, review_note, image_file, original_image_file, processing_ip, latitude, longitude";

        readonly Db db;

        public EventReportRepository(Db db) { this.db = db; }

        public List<ReportCamera> Cameras()
        {
            // tbl_cameras.name thường chỉ là chữ "Camera"; tên người dùng đặt cho camera là địa điểm (điểm giám sát) trong settings_json
            var t = db.GetTable("select id, camera_no, machine_id, coalesce(settings_json::json->>'laneLocation', '') as loc from tbl_cameras order by machine_id, camera_no, id");
            return t.Rows.Cast<DataRow>().Select(r =>
            {
                string no = r["camera_no"] == DBNull.Value ? r["id"].ToString() : r["camera_no"].ToString();
                string loc = r["loc"].ToString().Trim();
                return new ReportCamera
                {
                    Id = Convert.ToInt32(r["id"]),
                    Name = loc == "" ? "Camera " + no : loc + " - Camera " + no,
                    MachineId = Convert.ToInt32(r["machine_id"])
                };
            }).ToList();
        }

        public long Count(ReportFilter f)
        {
            Dictionary<string, object> p;
            string where = Where(f, out p);
            return db.Scalar<long>("select count(*) from " + Table(f.Source) + " where " + where, p);
        }

        /// <summary>Một trang kết quả theo thời gian (mới nhất trước nếu NewestFirst).</summary>
        public List<EventItem> Page(ReportFilter f, long offset, int limit)
        {
            Dictionary<string, object> p;
            string where = Where(f, out p);
            p["lim"] = limit;
            p["off"] = offset;
            string sql = "select " + Columns(f.Source) + " from " + Table(f.Source) + " where " + where
                       + " order by " + Order(f) + " limit @lim offset @off";
            return Map(f.Source, db.GetTable(sql, p));
        }

        /// <summary>Đọc lần lượt toàn bộ kết quả theo lô (xuất file), đi theo con trỏ (event_time, id) nên không chậm dần như offset.</summary>
        public IEnumerable<List<EventItem>> ReadAll(ReportFilter f, int batch)
        {
            DateTime? lastTime = null;
            long lastId = 0;
            string cmp = f.NewestFirst ? "<" : ">";
            while (true)
            {
                Dictionary<string, object> p;
                string where = Where(f, out p);
                if (lastTime.HasValue)
                {
                    where += " and (event_time, id) " + cmp + " (@lastTime, @lastId)";
                    p["lastTime"] = lastTime.Value;
                    p["lastId"] = lastId;
                }
                p["lim"] = batch;
                string sql = "select " + Columns(f.Source) + " from " + Table(f.Source) + " where " + where
                           + " order by " + Order(f) + " limit @lim";
                DataTable t = db.GetTable(sql, p);
                if (t.Rows.Count == 0) yield break;
                DataRow last = t.Rows[t.Rows.Count - 1];
                lastTime = Convert.ToDateTime(last["event_time"]);
                lastId = Convert.ToInt64(last["id"]);
                yield return Map(f.Source, t);
                if (t.Rows.Count < batch) yield break;
            }
        }

        /// <summary>
        /// Các lần khớp của người trong sự kiện khuôn mặt eventId (theo mã nhân viên, không có mã thì theo ID), mới nhất trước,
        /// tối đa limit dòng; total = tổng số khớp. Sự kiện gốc không khớp người nào thì trả về rỗng.
        /// </summary>
        public List<EventItem> SamePersonFaces(long eventId, DateTime from, DateTime to, int limit, out long total)
        {
            total = 0;
            DataTable source = db.GetTable("select employee_code, employee_id from tbl_face_events where id = @id order by event_time desc limit 1", new { id = eventId });
            if (source.Rows.Count == 0) return new List<EventItem>();
            string code = Convert.ToString(source.Rows[0]["employee_code"]);
            long employeeId = source.Rows[0]["employee_id"] == DBNull.Value ? 0 : Convert.ToInt64(source.Rows[0]["employee_id"]);

            var p = new Dictionary<string, object> { { "from", from }, { "to", to } };
            string where = "event_time >= @from and event_time <= @to and is_match_success = true and coalesce(is_temp_deleted, false) = false";
            if (code != "") { where += " and employee_code = @code"; p["code"] = code; }
            else if (employeeId > 0) { where += " and employee_id = @employee"; p["employee"] = employeeId; }
            else return new List<EventItem>();

            var rows = new Dictionary<string, object>(p) { { "lim", limit } };
            List<EventItem> items = Map(ReportSource.Face, db.GetTable("select " + FaceColumns + " from tbl_face_events where " + where + " order by event_time desc, id desc limit @lim", rows));
            total = items.Count < limit ? items.Count : db.Scalar<long>("select count(*) from tbl_face_events where " + where, p);
            return items;
        }

        /// <summary>Số sự kiện theo kỳ (và theo loại với cảnh báo AI). Bucket = đầu kỳ.</summary>
        public List<EventCount> CountByPeriod(ReportFilter f, PeriodKind kind)
        {
            Dictionary<string, object> p;
            string where = Where(f, out p);
            bool ai = f.Source.Kind == SourceKind.Ai;
            string sql = "select date_trunc('" + TruncUnit(kind) + "', event_time) as b, " + (ai ? "event_type" : "0") + " as t, count(*) as n"
                       + " from " + Table(f.Source) + " where " + where + " group by 1, 2";
            return db.GetTable(sql, p).Rows.Cast<DataRow>().Select(r => new EventCount
            {
                Bucket = Convert.ToDateTime(r["b"]),
                AiType = Convert.ToInt32(r["t"]),
                Count = Convert.ToInt64(r["n"])
            }).ToList();
        }

        /// <summary>Số sự kiện theo camera (và theo loại với cảnh báo AI).</summary>
        public List<EventCount> CountByCamera(ReportFilter f)
        {
            Dictionary<string, object> p;
            string where = Where(f, out p);
            bool ai = f.Source.Kind == SourceKind.Ai;
            string sql = "select coalesce(camera_index, 0) as c, max(camera_name) as cn, " + (ai ? "event_type" : "0") + " as t, count(*) as n"
                       + " from " + Table(f.Source) + " where " + where + " group by 1, 3";
            return db.GetTable(sql, p).Rows.Cast<DataRow>().Select(r => new EventCount
            {
                CameraId = Convert.ToInt32(r["c"]),
                CameraName = r["cn"] == DBNull.Value ? "" : r["cn"].ToString(),
                AiType = Convert.ToInt32(r["t"]),
                Count = Convert.ToInt64(r["n"])
            }).ToList();
        }

        /// <summary>
        /// Số sự kiện của một loại (cảnh báo AI cụ thể hoặc khuôn mặt) theo kỳ (kind != null) hoặc theo camera,
        /// chia nhỏ theo trạng thái xử lý (AI) / có khớp người (khuôn mặt) và nội dung cảnh báo.
        /// </summary>
        public List<EventBreakdown> Breakdown(ReportFilter f, PeriodKind? kind)
        {
            Dictionary<string, object> p;
            string where = Where(f, out p);
            bool face = f.Source.Kind == SourceKind.Face;
            string rowCol = kind.HasValue ? "date_trunc('" + TruncUnit(kind.Value) + "', event_time)" : "coalesce(camera_index, 0)";
            string camName = kind.HasValue ? "''" : "max(camera_name)";
            string status = face ? "case when coalesce(is_match_success, false) then 1 else 0 end" : "coalesce(review_status, 0)";
            string content = face ? "''" : "lower(coalesce(alert_content, ''))";
            string sql = "select " + rowCol + " as r, " + camName + " as cn, " + status + " as st, " + content + " as ct, count(*) as n"
                       + " from " + Table(f.Source) + " where " + where + " group by 1, 3, 4";
            return db.GetTable(sql, p).Rows.Cast<DataRow>().Select(r => new EventBreakdown
            {
                Bucket = kind.HasValue ? Convert.ToDateTime(r["r"]) : default(DateTime),
                CameraId = kind.HasValue ? 0 : Convert.ToInt32(r["r"]),
                CameraName = r["cn"] == DBNull.Value ? "" : r["cn"].ToString(),
                Status = Convert.ToInt32(r["st"]),
                Content = r["ct"].ToString(),
                Count = Convert.ToInt64(r["n"])
            }).ToList();
        }

        static string Table(ReportSource s)
        {
            if (s.Kind == SourceKind.Face) return EventTables.Face;
            if (s.Kind == SourceKind.Ai) return EventTables.Events;
            throw new ArgumentException("Biển số không nằm trên PostgreSQL");
        }

        static string Columns(ReportSource s) { return s.Kind == SourceKind.Face ? FaceColumns : AiColumns; }

        static string Order(ReportFilter f) { return f.NewestFirst ? "event_time desc, id desc" : "event_time, id"; }

        static string Where(ReportFilter f, out Dictionary<string, object> p)
        {
            p = new Dictionary<string, object> { { "from", f.From }, { "to", f.To } };
            string w = "event_time >= @from and event_time <= @to";
            // nhóm của người khớp được ghi vào door_not_open_code lúc nhận dạng (cùng cột Khai Thác đang lọc)
            if (f.Source.Kind == SourceKind.Face && !string.IsNullOrEmpty(f.GroupName))
            {
                w += " and door_not_open_code = @group";
                p["group"] = f.GroupName;
            }
            if (f.Source.Kind == SourceKind.Ai)
            {
                w += " and coalesce(is_confirmed_delete, false) = " + (f.Deleted ? "true" : "false");
                if (f.Source.AiType > 0)
                {
                    w += " and event_type = @type";
                    p["type"] = (short)f.Source.AiType;
                }
                else
                {
                    // "Tất cả cảnh báo AI": chỉ gồm các loại đang bật
                    var on = ReportSource.EnabledAiTypes();
                    if (on.Count < ReportSource.AiTypes.Length)
                        w += " and event_type in (" + (on.Count == 0 ? "-1" : string.Join(",", on.Select(t => t.AiType))) + ")";
                }
            }
            else
            {
                w += " and coalesce(is_temp_deleted, false) = " + (f.Deleted ? "true" : "false");
            }
            if (f.CameraId.HasValue)
            {
                w += " and camera_index = @cam";
                p["cam"] = f.CameraId.Value;
            }
            return w;
        }

        static string TruncUnit(PeriodKind kind)
        {
            switch (kind)
            {
                case PeriodKind.Week: return "week";      // ISO: thứ Hai
                case PeriodKind.Month: return "month";
                case PeriodKind.Quarter: return "quarter";
                case PeriodKind.Year: return "year";
                default: return "day";
            }
        }

        static List<EventItem> Map(ReportSource s, DataTable t)
        {
            var list = new List<EventItem>(t.Rows.Count);
            foreach (DataRow r in t.Rows)
                list.Add(s.Kind == SourceKind.Face ? EventItem.FromFaceRow(r) : EventItem.FromAiRow(r));
            return list;
        }
    }
}
