using System;
using System.Collections.Generic;
using System.Data;
using Pg;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Reports;

namespace STM_KhaiThac_AnNinh.Data.Repository
{
    /// <summary>Một camera đã khai báo ở phần mềm nhận dạng (tbl_cameras): số camera (= camera_index lưu trong sự kiện) và tên. Dùng làm mục trong ô lọc camera.</summary>
    public class CameraItem
    {
        public int No { get; set; }
        public string Name { get; set; }
        public bool Enable { get; set; }
        public string Source { get; set; }
        public override string ToString() { return No + " - " + (string.IsNullOrWhiteSpace(Name) ? "Camera" : Name) + (Enable ? "" : Lang.T(" (tắt)")); }
    }

    /// <summary>Tên camera đã cấu hình ở phần mềm nhận dạng (tbl_cameras), dùng cho các ô lọc camera ở báo cáo.</summary>
    public class CameraNameRepository
    {
        readonly Db db;
        public CameraNameRepository(Db db) { this.db = db; }

        /// <summary>Camera theo id (tbl_cameras.id). Lọc báo cáo theo camera_index = No.
        /// Y Processing (EventReportRepository.Cameras / StatisticsRepository.Cameras): tbl_cameras.name thường chỉ
        /// là chữ "Camera"; tên người dùng đặt cho camera là địa điểm (điểm giám sát) trong settings_json.laneLocation,
        /// nên hiển thị "Địa điểm - Camera {camera_no}"; không có địa điểm thì "Camera {camera_no}".</summary>
        public List<CameraItem> GetItems()
        {
            return db.Query<CameraItem>(
                "select id as No, " +
                "case when coalesce(trim(coalesce(settings_json::json->>'laneLocation', '')), '') <> '' " +
                "then coalesce(trim(coalesce(settings_json::json->>'laneLocation', '')), '') || ' - Camera ' || coalesce(camera_no::text, id::text) " +
                "else 'Camera ' || coalesce(camera_no::text, id::text) end as Name, " +
                "enable as Enable, video_source as Source from tbl_cameras where enable order by machine_id, camera_no, id");
        }

        /// <summary>Camera theo vị trí trong danh sách (No = camera_no, bắt đầu từ 1), dùng cho quyền mở cửa.</summary>
        public List<CameraItem> GetByPosition()
        {
            return db.Query<CameraItem>("select distinct on (camera_no) camera_no as No, name as Name, enable as Enable, video_source as Source from tbl_cameras order by camera_no, machine_id");
        }

        /// <summary>Tên camera không trùng, theo thứ tự máy/camera; bỏ camera không có tên.</summary>
        public List<string> GetNames()
        {
            return db.Query<string>("select name from tbl_cameras where enable and name is not null and name <> '' group by name order by min(machine_id), min(camera_no)");
        }
    }

    /// <summary>
    /// Bản ghi file ghi hình. Ưu tiên đọc từ CSDL ViewPro/VMS khai báo trong %ProgramData%\Silver Sea Software\CMS-AIS_Reporting\connections.json, mục vms.database (bảng tblRecordingFile hoặc tbl_recording_files,
    /// tự nhận cột theo tên); không có file cấu hình đó thì đọc tbl_recording_files trong CSDL chính.
    /// </summary>
    public class RecordingFileRepository
    {
        readonly Db db;
        readonly Func<Db> vmsProvider;
        public RecordingFileRepository(Db db, Func<Db> vmsProvider = null) { this.db = db; this.vmsProvider = vmsProvider; }

        // cột của bảng ghi hình trong DB VMS, nhận một lần
        string vmsTable;                         // đã trích dẫn, vd "public"."tblRecordingFile"
        Dictionary<string, string> vmsColumns;   // tên chuẩn (cameraid, creationtime...) -> tên cột thật (đã trích dẫn)

        static string Quote(string s) { return "\"" + s.Replace("\"", "\"\"") + "\""; }
        static string Norm(string s) { return s.Replace("_", "").ToLowerInvariant(); }

        void ResolveVms(Db v)
        {
            if (vmsTable != null) return;
            var rows = v.Query<ColumnInfo>(
                "select table_schema as Schema, table_name as TableName, column_name as ColumnName from information_schema.columns " +
                "where lower(table_name) in ('tblrecordingfile', 'tbl_recording_files') order by table_schema, table_name, ordinal_position");
            if (rows.Count == 0)
                throw new UserMessageException(ReportText.T("Không lấy được video: dữ liệu ghi hình chưa được cấu hình đúng. Vui lòng báo quản trị viên.", "Cannot get the video: the recording data is not configured correctly. Please contact the administrator."),
                    new Exception("Không tìm thấy bảng tblRecordingFile hoặc tbl_recording_files trong CSDL ghi hình (vms.database trong connections.json)."));
            string schema = rows[0].Schema, table = rows[0].TableName;
            var cols = new Dictionary<string, string>();
            foreach (ColumnInfo c in rows)
                if (c.Schema == schema && c.TableName == table) cols[Norm(c.ColumnName)] = Quote(c.ColumnName);
            string[] need = { "location" };
            foreach (string n in need)
                if (!cols.ContainsKey(n)) throw new UserMessageException(ReportText.T("Không lấy được video: dữ liệu ghi hình chưa được cấu hình đúng. Vui lòng báo quản trị viên.", "Cannot get the video: the recording data is not configured correctly. Please contact the administrator."),
                    new Exception("Bảng " + table + " không có cột " + n + "."));
            if (!cols.ContainsKey("cameraid"))
                throw new UserMessageException(ReportText.T("Không lấy được video: dữ liệu ghi hình chưa được cấu hình đúng. Vui lòng báo quản trị viên.", "Cannot get the video: the recording data is not configured correctly. Please contact the administrator."),
                    new Exception("Bảng " + table + " không có cột CameraID/camera_id."));
            if (!cols.ContainsKey("creationtime") && !cols.ContainsKey("createdat"))
                throw new UserMessageException(ReportText.T("Không lấy được video: dữ liệu ghi hình chưa được cấu hình đúng. Vui lòng báo quản trị viên.", "Cannot get the video: the recording data is not configured correctly. Please contact the administrator."),
                    new Exception("Bảng " + table + " không có cột CreationTime/created_at."));
            vmsColumns = cols;
            vmsTable = Quote(schema) + "." + Quote(table);
        }

        class ColumnInfo { public string Schema { get; set; } public string TableName { get; set; } public string ColumnName { get; set; } }

        string Col(params string[] names)
        {
            foreach (string n in names) if (vmsColumns.ContainsKey(n)) return vmsColumns[n];
            return null;
        }

        string Alias(string legacy, params string[] names)
        {
            string c = Col(names);
            return (c ?? "null") + " as \"" + legacy + "\"";
        }

        /// <summary>
        /// uuid camera trong vms.tbl_cameras của sự kiện: trước hết theo camera đã sinh sự kiện (<paramref name="eventCameraId"/>, hai camera chung địa điểm vẫn ra đúng),
        /// không xác định được thì theo điểm giám sát số <paramref name="pointCode"/>: khớp IP camera (tbl_monitoring_points.point_ip = tbl_cameras.ip_address),
        /// không thấy thì khớp tên điểm giám sát với tên camera. Không tìm được thì ném lỗi nói rõ.
        /// </summary>
        Guid FindVmsCamera(Db v, int pointCode, string cameraName, int eventCameraId)
        {
            var point = db.QueryFirstOrDefault<PointInfo>("select point_ip as Ip, name as Name from tbl_monitoring_points where point_code = @c order by id limit 1", new { c = pointCode });
            if (point == null && !string.IsNullOrWhiteSpace(cameraName))   // sự kiện không lưu mã điểm giám sát: tìm điểm theo tên để vẫn có IP camera
                point = db.QueryFirstOrDefault<PointInfo>("select point_ip as Ip, name as Name from tbl_monitoring_points where lower(name) = lower(@n) order by id limit 1", new { n = cameraName.Trim() });

            Guid? byEventCamera = FindByEventCamera(v, eventCameraId, point == null ? null : point.Name, cameraName);
            if (byEventCamera.HasValue) return byEventCamera.Value;

            if (point == null && !string.IsNullOrWhiteSpace(cameraName)) point = new PointInfo { Name = cameraName };
            if (point == null)
                throw new UserMessageException(Lang.T("Không có điểm giám sát số ") + pointCode + Lang.T(" trong CSDL chính."));

            string ip = HostOnly(point.Ip), name = (point.Name ?? "").Trim();
            if (ip != "")
            {
                Guid? byIp = v.QueryFirstOrDefault<Guid?>("select id from tbl_cameras where split_part(trim(ip_address), ':', 1) = @ip limit 1", new { ip });
                if (byIp.HasValue) return byIp.Value;
            }
            if (name != "")
            {
                Guid? byName = v.QueryFirstOrDefault<Guid?>("select id from tbl_cameras where lower(name) = lower(@n) limit 1", new { n = name });
                if (byName.HasValue) return byName.Value;
            }
            throw new UserMessageException(Lang.T("Không tìm thấy camera trong CSDL ghi hình (vms.tbl_cameras) ứng với điểm giám sát số ") + (pointCode > 0 ? pointCode.ToString() : "—") +
                " (IP camera '" + ip + Lang.T("', tên '") + name + Lang.T("'). Cần khai báo camera này trong VMS với đúng IP hoặc tên."));
        }

        /// <summary>
        /// Camera VMS cùng IP với camera đã sinh sự kiện (tbl_cameras.id = camera_index lưu trong sự kiện); null nếu không chắc chắn: sự kiện không lưu camera,
        /// camera đã chuyển sang địa điểm khác, VMS không có IP đó, hoặc nhiều camera VMS chung IP mà tên không chỉ ra đúng một camera.
        /// </summary>
        Guid? FindByEventCamera(Db v, int eventCameraId, string pointName, string eventName)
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
                var matches = v.Query<VmsCameraName>("select id as Id, name as Name from tbl_cameras where split_part(trim(ip_address), ':', 1) = @ip", new { ip });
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

        /// <summary>IP lưu dạng "ip" hoặc "ip:cổng": chỉ lấy phần IP để so khớp.</summary>
        static string HostOnly(string address)
        {
            return (address ?? "").Split(':')[0].Trim();
        }

        class PointInfo { public string Ip { get; set; } public string Name { get; set; } }

        class VmsCameraAddress
        {
            public string Ip { get; set; }
            public int? Port { get; set; }
            public string Type { get; set; }
            public string Path1 { get; set; }
            public string Path2 { get; set; }
        }

        class LiveCameraRow
        {
            public string Name { get; set; }
            public string Source { get; set; }
            public string Type { get; set; }
            public string Json { get; set; }
        }

        /// <summary>
        /// Hàm tra cấu hình camera xem trực tiếp theo số điểm giám sát, dùng cho một lượt mở (một hay nhiều camera):
        /// bảng camera chỉ đọc một lần cho cả lượt, lượt sau tạo hàm mới nên thấy cấu hình vừa sửa.
        /// </summary>
        public Func<int, Dictionary<string, string>> CreateLiveCameraLookup()
        {
            var cameras = new Lazy<List<KeyValuePair<LiveCameraRow, Dictionary<string, string>>>>(LoadLiveCameras);
            return pointCode => FindLiveCamera(pointCode, cameras.Value);
        }

        List<KeyValuePair<LiveCameraRow, Dictionary<string, string>>> LoadLiveCameras()
        {
            return db.Query<LiveCameraRow>("select name as Name, video_source as Source, camera_type as Type, settings_json as Json from tbl_cameras order by enable desc, id")
                .ConvertAll(row => new KeyValuePair<LiveCameraRow, Dictionary<string, string>>(row,
                    string.IsNullOrWhiteSpace(row.Json) ? new Dictionary<string, string>() : Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, string>>(row.Json)));
        }

        /// <summary>
        /// Cấu hình camera của điểm giám sát, lấy ở CSDL chính đúng như phần mềm nhận dạng đã khai (tbl_cameras).
        /// Khớp camera theo IP trước (nhiều camera chung IP thì lấy cái đúng địa điểm / tên), không thấy thì theo địa điểm, rồi theo tên.
        /// Điểm chưa có camera nào thì trả null. Kết quả chứa mật khẩu: không hiển thị, không ghi log nguyên văn.
        /// </summary>
        Dictionary<string, string> FindLiveCamera(int pointCode, List<KeyValuePair<LiveCameraRow, Dictionary<string, string>>> cameras)
        {
            var point = db.QueryFirstOrDefault<PointInfo>("select point_ip as Ip, name as Name from tbl_monitoring_points where point_code = @c order by id limit 1", new { c = pointCode });
            if (point == null)
                throw new UserMessageException(Lang.T("Không có điểm giám sát số ") + pointCode + Lang.T(" trong CSDL chính."));

            string ip = HostOnly(point.Ip), name = (point.Name ?? "").Trim();

            Predicate<KeyValuePair<LiveCameraRow, Dictionary<string, string>>> sameLocation = c => name != "" && SameText(Value(c.Value, "laneLocation"), name);
            Predicate<KeyValuePair<LiveCameraRow, Dictionary<string, string>>> sameName = c => name != "" && SameText(c.Key.Name, name);
            var sameIp = cameras.FindAll(c => ip != "" && SameText(SourceHost(c.Key.Source), ip));
            var candidates = sameIp.Count > 0 ? sameIp : cameras;

            var found = candidates.Find(sameLocation);
            if (found.Key == null) found = candidates.Find(sameName);
            if (found.Key == null && sameIp.Count > 0) found = sameIp[0];
            if (found.Key == null) return null;   // điểm chưa gán camera là bình thường, không phải lỗi

            // chép ra bản riêng: hai điểm có thể khớp cùng một camera, mật khẩu chỉ được giải mã một lần trên mỗi bản
            var settings = new Dictionary<string, string>(found.Value);
            settings["name"] = found.Key.Name ?? "";
            settings["videoSource"] = found.Key.Source ?? "";
            settings["cameraType"] = found.Key.Type ?? "";

            string password = Value(settings, "password");
            if (password != "")
            {
                try { settings["password"] = STM.Shared.Security.DbSecrets.Reveal(password); }
                catch (STM.Shared.Security.SecretKeyException ex)
                {
                    throw new UserMessageException(Lang.T("Không lấy được mật khẩu của camera ") + found.Key.Source + ". " + UserError.Text(ex), ex);
                }
            }
            return settings;
        }

        static string Value(Dictionary<string, string> settings, string key)
        {
            string value;
            return settings.TryGetValue(key, out value) ? value ?? "" : "";
        }

        static bool SameText(string a, string b)
        {
            return string.Equals((a ?? "").Trim(), b, StringComparison.CurrentCultureIgnoreCase);
        }

        /// <summary>Tên máy / IP trong nguồn camera: "ip", "ip:cổng" hoặc link đầy đủ.</summary>
        static string SourceHost(string source)
        {
            Uri uri;
            string s = (source ?? "").Trim();
            return s.Contains("://") && Uri.TryCreate(s, UriKind.Absolute, out uri) ? uri.Host : HostOnly(s);
        }

        /// <summary>File ghi hình gần nhất của camera có thời điểm bắt đầu &lt;= thời điểm sự kiện. Cột trả về theo tên cũ: ID, CameraID, CreationTime, LastWriteTime, Location, VideoSize, IsProtected, Description, RecordingServerID.</summary>
        public DataTable GetLatestBefore(int cameraId, DateTime at, string cameraName, int eventCameraId)
        {
            Db v = vmsProvider != null ? vmsProvider() : null;
            if (v != null)
            {
                ResolveVms(v);
                string cam = Col("cameraid"), created = Col("creationtime", "createdat");
                string select = string.Join(", ", new[]
                {
                    Alias("ID", "id"), Alias("CameraID", "cameraid"), Alias("CreationTime", "creationtime", "createdat"),
                    Alias("LastWriteTime", "lastwritetime"), Alias("Location", "location"), Alias("VideoSize", "videosize"),
                    Alias("IsProtected", "isprotected"), Alias("Description", "description"), Alias("RecordingServerID", "recordingserverid")
                });
                // VMS mới dùng uuid cho camera: đổi sang uuid camera trong vms.tbl_cameras (theo camera của sự kiện, không được thì theo điểm giám sát)
                Guid camGuid = FindVmsCamera(v, cameraId, cameraName, eventCameraId);
                return v.GetTable("select " + select + " from " + vmsTable + " where " + cam + " = @cam and " + created + " <= @at order by " + created + " desc limit 1",
                    new { cam = camGuid, at = at });
            }

            return db.GetTable(
                "select id as \"ID\", camera_id as \"CameraID\", created_at as \"CreationTime\", last_write_time as \"LastWriteTime\", " +
                "location as \"Location\", video_size as \"VideoSize\", is_protected as \"IsProtected\", description as \"Description\", recording_server_id as \"RecordingServerID\" " +
                "from tbl_recording_files where camera_id = @cam and created_at <= @at order by created_at desc limit 1",
                new { cam = cameraId > 0 ? cameraId : eventCameraId, at = at });   // sự kiện khuôn mặt không có mã điểm giám sát
        }
    }
}
