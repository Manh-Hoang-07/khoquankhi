using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Pg;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Data.Repository
{
    /// <summary>Một file ghi hình của máy VMS.</summary>
    public class RecordingFile
    {
        public DateTime CreationTime;
        /// <summary>Thời điểm file ghi xong; null khi CSDL VMS không có giá trị (không đoán độ dài file).</summary>
        public DateTime? LastWriteTime;
        /// <summary>Đường dẫn tương đối của file trên máy VMS (phát qua http://ip:10248/record/...).</summary>
        public string Location;
    }

    /// <summary>
    /// Tra file ghi hình trong CSDL ViewPro/VMS (mục "video" của connections.json; bảng tblRecordingFile hoặc tbl_recording_files, tự nhận cột theo tên).
    /// Chuyển từ phần mềm khai thác. Camera của sự kiện được đổi sang camera trong VMS theo IP camera đã sinh sự kiện, không được thì theo IP điểm giám sát, rồi theo tên.
    /// </summary>
    public class RecordingFileRepository
    {
        readonly Db db;
        readonly Db vms;

        string vmsTable;                         // đã trích dẫn, vd "public"."tblRecordingFile"
        Dictionary<string, string> vmsColumns;   // tên chuẩn (cameraid, creationtime...) -> tên cột thật (đã trích dẫn)

        /// <param name="db">CSDL chính (tra điểm giám sát).</param>
        /// <param name="vms">CSDL ghi hình.</param>
        public RecordingFileRepository(Db db, Db vms)
        {
            this.db = db;
            this.vms = vms;
        }

        static string Quote(string s) { return "\"" + s.Replace("\"", "\"\"") + "\""; }
        static string Norm(string s) { return s.Replace("_", "").ToLowerInvariant(); }

        class ColumnInfo { public string Schema { get; set; } public string TableName { get; set; } public string ColumnName { get; set; } }
        class PointInfo { public string Ip { get; set; } public string Name { get; set; } }

        void Resolve()
        {
            if (vmsTable != null) return;
            var rows = vms.Query<ColumnInfo>(
                "select table_schema as Schema, table_name as TableName, column_name as ColumnName from information_schema.columns " +
                "where lower(table_name) in ('tblrecordingfile', 'tbl_recording_files') order by table_schema, table_name, ordinal_position");
            if (rows.Count == 0)
                throw new UserMessageException("Không lấy được video: dữ liệu ghi hình chưa được cấu hình đúng. Vui lòng báo quản trị viên.",
                    new Exception("Không tìm thấy bảng tblRecordingFile hoặc tbl_recording_files trong CSDL ghi hình (mục video trong connections.json)."));
            string schema = rows[0].Schema, table = rows[0].TableName;
            var cols = new Dictionary<string, string>();
            foreach (ColumnInfo c in rows)
                if (c.Schema == schema && c.TableName == table) cols[Norm(c.ColumnName)] = Quote(c.ColumnName);
            if (!cols.ContainsKey("location"))
                throw new UserMessageException("Không lấy được video: dữ liệu ghi hình chưa được cấu hình đúng. Vui lòng báo quản trị viên.", new Exception("Bảng " + table + " không có cột Location."));
            if (!cols.ContainsKey("cameraid"))
                throw new UserMessageException("Không lấy được video: dữ liệu ghi hình chưa được cấu hình đúng. Vui lòng báo quản trị viên.", new Exception("Bảng " + table + " không có cột CameraID/camera_id."));
            if (!cols.ContainsKey("creationtime") && !cols.ContainsKey("createdat"))
                throw new UserMessageException("Không lấy được video: dữ liệu ghi hình chưa được cấu hình đúng. Vui lòng báo quản trị viên.", new Exception("Bảng " + table + " không có cột CreationTime/created_at."));
            vmsColumns = cols;
            vmsTable = Quote(schema) + "." + Quote(table);
        }

        string Col(params string[] names)
        {
            foreach (string n in names) if (vmsColumns.ContainsKey(n)) return vmsColumns[n];
            return null;
        }

        /// <summary>
        /// uuid camera trong tbl_cameras của VMS ứng với sự kiện: trước hết theo camera đã sinh sự kiện (<paramref name="eventCameraId"/>, hai camera chung
        /// địa điểm vẫn ra đúng), không xác định được thì theo điểm giám sát số <paramref name="pointCode"/>: khớp IP camera (point_ip = ip_address),
        /// không thấy thì khớp tên điểm giám sát (hoặc tên camera của sự kiện) với tên camera. Không tìm được thì ném lỗi nói rõ.
        /// </summary>
        Guid FindVmsCamera(int pointCode, string cameraName, int eventCameraId)
        {
            // camera ứng với điểm giám sát ít đổi: nhớ ít phút để các lần xem sau khỏi tra lại (không nhớ kết quả lỗi)
            string key = pointCode + "|" + eventCameraId + "|" + (cameraName ?? "");
            lock (cameraCache)
            {
                CachedCamera hit;
                if (cameraCache.TryGetValue(key, out hit) && (DateTime.UtcNow - hit.At).TotalSeconds < CameraCacheSeconds)
                    return hit.Id;
            }
            Guid id = FindVmsCameraNoCache(pointCode, cameraName, eventCameraId);
            lock (cameraCache) cameraCache[key] = new CachedCamera { Id = id, At = DateTime.UtcNow };
            return id;
        }

        const int CameraCacheSeconds = 600;
        class CachedCamera { public Guid Id; public DateTime At; }
        readonly Dictionary<string, CachedCamera> cameraCache = new Dictionary<string, CachedCamera>();

        Guid FindVmsCameraNoCache(int pointCode, string cameraName, int eventCameraId)
        {
            PointInfo point = pointCode > 0
                ? db.QueryFirstOrDefault<PointInfo>("select point_ip as Ip, name as Name from tbl_monitoring_points where point_code = @c order by id limit 1", new { c = pointCode })
                : null;
            if (point == null && !string.IsNullOrWhiteSpace(cameraName))   // sự kiện không lưu mã điểm giám sát: tìm điểm theo tên để vẫn có IP camera
                point = db.QueryFirstOrDefault<PointInfo>("select point_ip as Ip, name as Name from tbl_monitoring_points where lower(name) = lower(@n) order by id limit 1", new { n = cameraName.Trim() });

            Guid? byEventCamera = FindByEventCamera(eventCameraId, point == null ? null : point.Name, cameraName);
            if (byEventCamera.HasValue) return byEventCamera.Value;

            if (point == null && !string.IsNullOrWhiteSpace(cameraName)) point = new PointInfo { Name = cameraName };
            if (point == null)
                throw new UserMessageException("Không có điểm giám sát số " + pointCode + " trong CSDL chính.");

            string ip = (point.Ip ?? "").Split(':')[0].Trim(), name = (point.Name ?? "").Trim();
            if (ip != "")
            {
                Guid? byIp = vms.QueryFirstOrDefault<Guid?>("select id from tbl_cameras where split_part(trim(ip_address), ':', 1) = @ip limit 1", new { ip });
                if (byIp.HasValue) return byIp.Value;
            }
            if (name != "")
            {
                Guid? byName = vms.QueryFirstOrDefault<Guid?>("select id from tbl_cameras where lower(name) = lower(@n) limit 1", new { n = name });
                if (byName.HasValue) return byName.Value;
            }
            throw new UserMessageException("Không tìm thấy camera ghi hình ứng với điểm giám sát số " + (pointCode > 0 ? pointCode.ToString() : "—") +
                " (IP camera '" + ip + "', tên '" + name + "'). Cần khai báo camera này trong VMS với đúng IP hoặc tên.");
        }

        /// <summary>
        /// Camera VMS cùng IP với camera đã sinh sự kiện (tbl_cameras.id = camera_index lưu trong sự kiện); null nếu không chắc chắn: sự kiện không lưu camera,
        /// camera đã chuyển sang địa điểm khác, VMS không có IP đó, hoặc nhiều camera VMS chung IP mà tên không chỉ ra đúng một camera.
        /// </summary>
        Guid? FindByEventCamera(int eventCameraId, string pointName, string eventName)
        {
            if (eventCameraId <= 0) return null;
            try
            {
                var camera = db.QueryFirstOrDefault<EventCamera>(
                    "select video_source as Source, nullif(trim(settings_json), '')::json->>'laneLocation' as Location from tbl_cameras where id = @id", new { id = eventCameraId });
                if (camera == null) return null;
                string location = (camera.Location ?? "").Trim();
                // camera đã gán sang địa điểm khác sau sự kiện: IP hiện tại của nó không còn ứng với sự kiện
                if (location != "" && !SameText(pointName, location) && !SameText(eventName, location)) return null;
                string ip = SourceHost(camera.Source);
                if (ip == "") return null;
                var matches = vms.Query<VmsCameraName>("select id as Id, name as Name from tbl_cameras where split_part(trim(ip_address), ':', 1) = @ip", new { ip });
                if (matches.Count == 1) return matches[0].Id;
                var named = matches.FindAll(c => location != "" && SameText(c.Name, location));
                return named.Count == 1 ? named[0].Id : (Guid?)null;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.App, "[XemVideo] Không tra được camera của sự kiện, tìm theo điểm giám sát", ex);
                return null;
            }
        }

        class EventCamera { public string Source { get; set; } public string Location { get; set; } }
        class VmsCameraName { public Guid Id { get; set; } public string Name { get; set; } }

        static bool SameText(string a, string b)
        {
            return string.Equals((a ?? "").Trim(), b, StringComparison.CurrentCultureIgnoreCase);
        }

        /// <summary>Tên máy / IP trong nguồn camera: "ip", "ip:cổng" hoặc link đầy đủ.</summary>
        static string SourceHost(string source)
        {
            Uri uri;
            string s = (source ?? "").Trim();
            return s.Contains("://") && Uri.TryCreate(s, UriKind.Absolute, out uri) ? uri.Host : s.Split(':')[0].Trim();
        }

        /// <summary>File ghi hình gần nhất của camera bắt đầu trước (hoặc đúng) thời điểm sự kiện; null nếu không có.</summary>
        public RecordingFile GetLatestBefore(int pointCode, string cameraName, DateTime at, int eventCameraId)
        {
            Resolve();
            string cam = Col("cameraid"), created = Col("creationtime", "createdat"), lastWrite = Col("lastwritetime");
            Guid camGuid = FindVmsCamera(pointCode, cameraName, eventCameraId);
            DataTable t = vms.GetTable(
                "select " + created + " as created, " + (lastWrite ?? "null") + " as last_write, " + Col("location") + " as location from " + vmsTable +
                " where " + cam + " = @cam and " + created + " <= @at order by " + created + " desc limit 1",
                new { cam = camGuid, at });
            if (t.Rows.Count == 0) return null;
            return ToFile(t.Rows[0]);
        }

        static RecordingFile ToFile(DataRow r)
        {
            return new RecordingFile
            {
                CreationTime = Convert.ToDateTime(r["created"]),
                LastWriteTime = r["last_write"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["last_write"]),
                Location = Convert.ToString(r["location"]),
            };
        }

        /// <summary>
        /// Các file ghi hình của camera giao với khoảng [from, to], theo thứ tự thời gian. File chưa có thời điểm ghi xong chỉ lấy khi nó bắt đầu
        /// trong khoảng (không lấy các dòng cũ thiếu giá trị). CSDL VMS không có cột thời điểm ghi xong thì trả danh sách rỗng.
        /// </summary>
        public List<RecordingFile> GetRange(int pointCode, string cameraName, DateTime from, DateTime to, int eventCameraId)
        {
            Resolve();
            var files = new List<RecordingFile>();
            string cam = Col("cameraid"), created = Col("creationtime", "createdat"), lastWrite = Col("lastwritetime");
            if (lastWrite == null) return files;
            Guid camGuid = FindVmsCamera(pointCode, cameraName, eventCameraId);
            DataTable t = vms.GetTable(
                "select " + created + " as created, " + lastWrite + " as last_write, " + Col("location") + " as location from " + vmsTable +
                " where " + cam + " = @cam and " + created + " <= @t2 and (" + lastWrite + " >= @t1 or (" + lastWrite + " is null and " + created + " >= @t1))" +
                " order by " + created,
                new { cam = camGuid, t1 = from, t2 = to });
            foreach (DataRow r in t.Rows) files.Add(ToFile(r));
            return files;
        }
    }

    /// <summary>Một đoạn cần cắt trong một file ghi hình: từ giây <see cref="Start"/> của file, dài <see cref="Seconds"/> giây.</summary>
    public class VideoSegment
    {
        public RecordingFile File;
        public int Start;
        public int Seconds;
        /// <summary>Khoảng hở (giây) giữa đoạn này và đoạn trước, tức thời gian không có ghi hình; 0 với đoạn đầu.</summary>
        public double GapBeforeSeconds;
    }

    /// <summary>Chia khoảng thời gian cần xem thành các đoạn theo từng file ghi hình (sự kiện sát ranh giới thì khoảng xem trải qua nhiều file).</summary>
    public static class VideoSegmentPlanner
    {
        /// <summary>Số đoạn tối đa, để một lần xem không phải cắt quá nhiều file.</summary>
        public const int MaxSegments = 5;

        /// <summary>Đoạn ngắn hơn số giây này (tính trên thời gian thật) bị bỏ qua.</summary>
        public const double MinSegmentSeconds = 1;

        /// <summary>
        /// Các đoạn phủ [from, to], theo thứ tự thời gian. File chưa biết thời điểm ghi xong bị bỏ qua (không biết nó dài tới đâu);
        /// hai file chồng nhau thì đoạn sau bắt đầu từ chỗ đoạn trước kết thúc. Đoạn tính theo giây nguyên của file (làm tròn ra ngoài).
        /// </summary>
        public static List<VideoSegment> Plan(IEnumerable<RecordingFile> files, DateTime from, DateTime to)
        {
            var result = new List<VideoSegment>();
            if (files == null || to <= from) return result;
            DateTime lastEnd = DateTime.MinValue;
            foreach (RecordingFile f in files.Where(x => x != null && x.LastWriteTime.HasValue).OrderBy(x => x.CreationTime))
            {
                if (result.Count >= MaxSegments) break;
                DateTime s = f.CreationTime > from ? f.CreationTime : from;
                if (result.Count > 0 && s < lastEnd) s = lastEnd;
                DateTime e = f.LastWriteTime.Value < to ? f.LastWriteTime.Value : to;
                if ((e - s).TotalSeconds < MinSegmentSeconds) continue;   // lát quá ngắn: không đáng phải cắt thêm một file rồi nối
                int start = (int)Math.Floor((s - f.CreationTime).TotalSeconds);
                int end = (int)Math.Ceiling((e - f.CreationTime).TotalSeconds);
                if (end <= start) end = start + 1;
                result.Add(new VideoSegment
                {
                    File = f,
                    Start = start,
                    Seconds = end - start,
                    GapBeforeSeconds = result.Count == 0 ? 0 : Math.Max(0, (s - lastEnd).TotalSeconds),
                });
                lastEnd = e;
            }
            return result;
        }
    }
}
