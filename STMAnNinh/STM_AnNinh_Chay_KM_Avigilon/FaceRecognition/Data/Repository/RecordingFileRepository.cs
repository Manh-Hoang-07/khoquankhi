using System;
using System.Collections.Generic;
using System.Data;
using Pg;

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
    /// Chuyển từ phần mềm khai thác. Camera của sự kiện được đổi sang camera trong VMS theo IP điểm giám sát, không có thì theo tên.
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
                throw new InvalidOperationException("Không tìm thấy bảng tblRecordingFile hoặc tbl_recording_files trong CSDL ghi hình (mục video trong connections.json).");
            string schema = rows[0].Schema, table = rows[0].TableName;
            var cols = new Dictionary<string, string>();
            foreach (ColumnInfo c in rows)
                if (c.Schema == schema && c.TableName == table) cols[Norm(c.ColumnName)] = Quote(c.ColumnName);
            if (!cols.ContainsKey("location"))
                throw new InvalidOperationException("Bảng " + table + " không có cột Location.");
            if (!cols.ContainsKey("cameraid"))
                throw new InvalidOperationException("Bảng " + table + " không có cột CameraID/camera_id.");
            if (!cols.ContainsKey("creationtime") && !cols.ContainsKey("createdat"))
                throw new InvalidOperationException("Bảng " + table + " không có cột CreationTime/created_at.");
            vmsColumns = cols;
            vmsTable = Quote(schema) + "." + Quote(table);
        }

        string Col(params string[] names)
        {
            foreach (string n in names) if (vmsColumns.ContainsKey(n)) return vmsColumns[n];
            return null;
        }

        /// <summary>
        /// uuid camera trong tbl_cameras của VMS ứng với điểm giám sát số <paramref name="pointCode"/>: khớp IP camera (point_ip = ip_address),
        /// không thấy thì khớp tên điểm giám sát (hoặc tên camera của sự kiện) với tên camera. Không tìm được thì ném lỗi nói rõ.
        /// </summary>
        Guid FindVmsCamera(int pointCode, string cameraName)
        {
            PointInfo point = pointCode > 0
                ? db.QueryFirstOrDefault<PointInfo>("select point_ip as Ip, name as Name from tbl_monitoring_points where point_code = @c order by id limit 1", new { c = pointCode })
                : null;
            if (point == null && !string.IsNullOrWhiteSpace(cameraName))
                point = new PointInfo { Name = cameraName };   // sự kiện không lưu mã điểm giám sát: tìm theo tên camera của sự kiện
            if (point == null)
                throw new InvalidOperationException("Không có điểm giám sát số " + pointCode + " trong CSDL chính.");

            string ip = (point.Ip ?? "").Trim(), name = (point.Name ?? "").Trim();
            if (ip != "")
            {
                Guid? byIp = vms.QueryFirstOrDefault<Guid?>("select id from tbl_cameras where ip_address = @ip limit 1", new { ip });
                if (byIp.HasValue) return byIp.Value;
            }
            if (name != "")
            {
                Guid? byName = vms.QueryFirstOrDefault<Guid?>("select id from tbl_cameras where lower(name) = lower(@n) limit 1", new { n = name });
                if (byName.HasValue) return byName.Value;
            }
            throw new InvalidOperationException("Không tìm thấy camera trong CSDL ghi hình (tbl_cameras) ứng với điểm giám sát số " + pointCode +
                " (IP camera '" + ip + "', tên '" + name + "'). Cần khai báo camera này trong VMS với đúng IP hoặc tên.");
        }

        /// <summary>File ghi hình gần nhất của camera bắt đầu trước (hoặc đúng) thời điểm sự kiện; null nếu không có.</summary>
        public RecordingFile GetLatestBefore(int pointCode, string cameraName, DateTime at)
        {
            Resolve();
            string cam = Col("cameraid"), created = Col("creationtime", "createdat"), lastWrite = Col("lastwritetime");
            Guid camGuid = FindVmsCamera(pointCode, cameraName);
            DataTable t = vms.GetTable(
                "select " + created + " as created, " + (lastWrite ?? "null") + " as last_write, " + Col("location") + " as location from " + vmsTable +
                " where " + cam + " = @cam and " + created + " <= @at order by " + created + " desc limit 1",
                new { cam = camGuid, at });
            if (t.Rows.Count == 0) return null;
            DataRow r = t.Rows[0];
            DateTime c = Convert.ToDateTime(r["created"]);
            return new RecordingFile
            {
                CreationTime = c,
                LastWriteTime = r["last_write"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["last_write"]),
                Location = Convert.ToString(r["location"]),
            };
        }
    }
}
