using System;
using System.Collections.Generic;
using System.Data;
using Pg;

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

        /// <summary>Camera theo id (tbl_cameras.id). Lọc báo cáo theo camera_index = No.</summary>
        public List<CameraItem> GetItems()
        {
            return db.Query<CameraItem>("select id as No, name as Name, enable as Enable, video_source as Source from tbl_cameras where enable order by id");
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
                throw new InvalidOperationException(Lang.T("Không tìm thấy bảng tblRecordingFile hoặc tbl_recording_files trong CSDL ghi hình (mục vms.database trong connections.json)."));
            string schema = rows[0].Schema, table = rows[0].TableName;
            var cols = new Dictionary<string, string>();
            foreach (ColumnInfo c in rows)
                if (c.Schema == schema && c.TableName == table) cols[Norm(c.ColumnName)] = Quote(c.ColumnName);
            string[] need = { "location" };
            foreach (string n in need)
                if (!cols.ContainsKey(n)) throw new InvalidOperationException(Lang.T("Bảng ") + table + Lang.T(" không có cột ") + n + ".");
            if (!cols.ContainsKey("cameraid"))
                throw new InvalidOperationException(Lang.T("Bảng ") + table + Lang.T(" không có cột CameraID/camera_id."));
            if (!cols.ContainsKey("creationtime") && !cols.ContainsKey("createdat"))
                throw new InvalidOperationException(Lang.T("Bảng ") + table + Lang.T(" không có cột CreationTime/created_at."));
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
        /// uuid camera trong vms.tbl_cameras ứng với điểm giám sát số <paramref name="pointCode"/>: khớp IP camera (tbl_monitoring_points.point_ip = tbl_cameras.ip_address),
        /// không thấy thì khớp tên điểm giám sát với tên camera. Không tìm được thì ném lỗi nói rõ.
        /// </summary>
        Guid FindVmsCamera(Db v, int pointCode, string cameraName = null)
        {
            var point = db.QueryFirstOrDefault<PointInfo>("select point_ip as Ip, name as Name from tbl_monitoring_points where point_code = @c order by id limit 1", new { c = pointCode });
            if (point == null && !string.IsNullOrWhiteSpace(cameraName))
                point = new PointInfo { Name = cameraName };   // sự kiện không lưu mã điểm giám sát: tìm camera theo tên camera của sự kiện
            if (point == null)
                throw new InvalidOperationException(Lang.T("Không có điểm giám sát số ") + pointCode + Lang.T(" trong CSDL chính."));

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
            throw new InvalidOperationException(Lang.T("Không tìm thấy camera trong CSDL ghi hình (vms.tbl_cameras) ứng với điểm giám sát số ") + pointCode +
                " (IP camera '" + ip + Lang.T("', tên '") + name + Lang.T("'). Cần khai báo camera này trong VMS với đúng IP hoặc tên."));
        }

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

        class CameraAccount { public string Login { get; set; } public string Password { get; set; } public string Type { get; set; } }

        /// <summary>
        /// Đường dẫn luồng RTSP mặc định của hãng, dùng khi VMS để trống video_path.
        /// brand: tên hãng / loại camera như lưu trong CSDL. null nếu không biết đường dẫn của hãng đó.
        /// </summary>
        static string DefaultStreamPath(string brand, bool subStream)
        {
            // bỏ dấu cách, gạch nối để "i-PRO", "KB Vision" vẫn nhận ra
            string b = (brand ?? "").Replace(" ", "").Replace("-", "").Replace("_", "").ToLowerInvariant();
            if (b.Contains("hik")) return subStream ? "Streaming/Channels/102" : "Streaming/Channels/101";
            if (b.Contains("dahua") || b.Contains("kbvision")) return "cam/realmonitor?channel=1&subtype=" + (subStream ? "1" : "0");
            if (b.Contains("uniview") || b.Contains("unv")) return subStream ? "unicast/c1/s1/live" : "unicast/c1/s0/live";
            if (b.Contains("axis")) return subStream ? "axis-media/media.amp?resolution=640x360" : "axis-media/media.amp";
            if (b.Contains("avigilon")) return subStream ? "defaultSecondary?streamType=u" : "defaultPrimary?streamType=u";
            if (b.Contains("panasonic") || b.Contains("ipro")) return subStream ? "Src/MediaInput/stream_2" : "Src/MediaInput/stream_1";
            return null;
        }

        /// <summary>
        /// Link RTSP xem trực tiếp camera của điểm giám sát, nối thẳng tới camera: IP, cổng RTSP lấy ở vms.tbl_cameras,
        /// tài khoản lấy ở tbl_cameras của CSDL chính (khai báo trong phần mềm nhận dạng, khớp theo IP camera).
        /// Kết quả chứa mật khẩu: không hiển thị, không ghi log nguyên văn.
        /// </summary>
        public string GetLiveStreamUrl(int pointCode, bool subStream)
        {
            Db v = vmsProvider != null ? vmsProvider() : null;
            if (v == null)
                throw new InvalidOperationException(Lang.T("Chưa cấu hình kết nối CSDL ghi hình (VMS) nên không lấy được địa chỉ camera."));

            VmsCameraAddress cam = v.QueryFirstOrDefault<VmsCameraAddress>(
                "select ip_address as Ip, rtsp_port as Port, camera_type as Type, video_path1 as Path1, video_path2 as Path2 from tbl_cameras where id = @id",
                new { id = FindVmsCamera(v, pointCode) });
            string ip = cam == null ? "" : HostOnly(cam.Ip);
            if (ip == "")
                throw new InvalidOperationException(Lang.T("Camera của điểm giám sát số ") + pointCode + Lang.T(" chưa khai báo IP trong VMS."));

            CameraAccount account = db.QueryFirstOrDefault<CameraAccount>(
                "select settings_json::json->>'login' as Login, settings_json::json->>'password' as Password, camera_type as Type from tbl_cameras " +
                "where split_part(trim(video_source), ':', 1) = @ip order by enable desc, id limit 1", new { ip });

            // luồng phụ chưa khai thì xem luồng chính; cả hai để trống thì lấy theo hãng (VMS trước, phần mềm nhận dạng sau)
            string path = ((subStream ? cam.Path2 : cam.Path1) ?? "").Trim();
            if (path == "") path = (cam.Path1 ?? "").Trim();
            if (path == "") path = DefaultStreamPath(cam.Type, subStream) ?? DefaultStreamPath(account == null ? null : account.Type, subStream);
            if (path == null)
            {
                string brand = !string.IsNullOrWhiteSpace(cam.Type) ? cam.Type : account == null ? null : account.Type;
                throw new InvalidOperationException(Lang.T("Camera của điểm giám sát số ") + pointCode + Lang.T(" chưa khai báo đường dẫn luồng video (video_path) trong VMS.") +
                    (string.IsNullOrWhiteSpace(brand) ? "" : Lang.T(" Loại camera: ") + brand + "."));
            }

            if (account == null || string.IsNullOrEmpty(account.Login))
                throw new InvalidOperationException(Lang.T("Chưa có tài khoản của camera ") + ip + Lang.T(" trong bảng tbl_cameras. Khai báo camera này ở phần mềm nhận dạng."));

            if (!string.IsNullOrEmpty(account.Password))
            {
                try { account.Password = STM.Shared.Security.DbSecrets.Reveal(account.Password); }
                catch (STM.Shared.Security.SecretKeyException ex)
                {
                    throw new InvalidOperationException(Lang.T("Không lấy được mật khẩu của camera ") + ip + ". " + Lang.T(ex.Message), ex);
                }
            }

            int port = cam.Port.HasValue && cam.Port.Value > 0 ? cam.Port.Value : 554;
            return "rtsp://" + Uri.EscapeDataString(account.Login) + ":" + Uri.EscapeDataString(account.Password ?? "") +
                "@" + ip + ":" + port + "/" + path.TrimStart('/');
        }

        /// <summary>File ghi hình gần nhất của camera có thời điểm bắt đầu &lt;= thời điểm sự kiện. Cột trả về theo tên cũ: ID, CameraID, CreationTime, LastWriteTime, Location, VideoSize, IsProtected, Description, RecordingServerID.</summary>
        public DataTable GetLatestBefore(int cameraId, DateTime at, string cameraName = null)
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
                // VMS mới dùng uuid cho camera: đổi điểm giám sát (số) sang uuid camera trong vms.tbl_cameras (theo IP camera, không có thì theo tên)
                Guid camGuid = FindVmsCamera(v, cameraId, cameraName);
                return v.GetTable("select " + select + " from " + vmsTable + " where " + cam + " = @cam and " + created + " <= @at order by " + created + " desc limit 1",
                    new { cam = camGuid, at = at });
            }

            return db.GetTable(
                "select id as \"ID\", camera_id as \"CameraID\", created_at as \"CreationTime\", last_write_time as \"LastWriteTime\", " +
                "location as \"Location\", video_size as \"VideoSize\", is_protected as \"IsProtected\", description as \"Description\", recording_server_id as \"RecordingServerID\" " +
                "from tbl_recording_files where camera_id = @cam and created_at <= @at order by created_at desc limit 1",
                new { cam = cameraId, at = at });
        }
    }
}
