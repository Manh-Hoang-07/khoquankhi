using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Pg;
using STM_KhaiThac_AnNinh.Core.Reports;

namespace STM_KhaiThac_AnNinh.Data.Repository
{
    /// <summary>Một dòng đếm chi tiết: (kỳ hoặc camera, trạng thái, nội dung cảnh báo, số lượng).</summary>
    public struct EventBreakdown
    {
        public DateTime Bucket;
        public int CameraId;
        public string CameraName;
        /// <summary>Cảnh báo AI: review_status (0 chưa xử lý, 1 đã xử lý, 2 bỏ qua). Khuôn mặt: 1 khớp người, 0 người lạ.</summary>
        public int Status;
        /// <summary>alert_content viết thường (smoke, fire...); rỗng với khuôn mặt.</summary>
        public string Content;
        public long Count;
    }

    /// <summary>Camera chọn được trên bộ lọc báo cáo thống kê.</summary>
    public sealed class ReportCamera
    {
        public int Id;
        public string Name;
        public int MachineId;
        public override string ToString() { return Name; }
    }

    /// <summary>
    /// Số liệu cho báo cáo thống kê cảnh báo AI (tbl_events, phân biệt event_type) và khuôn mặt (tbl_face_events) trên PostgreSQL.
    /// Bảng partition theo tháng theo event_time nên điều kiện thời gian luôn có. Bỏ các dòng đã xác nhận xóa.
    /// </summary>
    public sealed class StatisticsRepository
    {
        readonly Db db;

        public StatisticsRepository(Db db) { this.db = db; }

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
            if (s.Kind == SourceKind.Face) return "tbl_face_events";
            if (s.Kind == SourceKind.Ai) return "tbl_events";
            throw new ArgumentException("Biển số không nằm trên PostgreSQL");
        }

        static string Where(ReportFilter f, out Dictionary<string, object> p)
        {
            p = new Dictionary<string, object> { { "from", f.From }, { "to", f.To } };
            string w = "event_time >= @from and event_time <= @to";
            if (f.Source.Kind == SourceKind.Ai)
            {
                w += " and coalesce(is_confirmed_delete, false) = false";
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
                w += " and coalesce(is_temp_deleted, false) = false";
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
    }
}
