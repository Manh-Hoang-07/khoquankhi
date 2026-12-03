using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Pg;
using Newtonsoft.Json;
using SilverSea.AccessControl;
using SilverSea.IODevice;
using SilverSea.Video.Tools;

namespace STM_AnNinh
{
    /// <summary>
    /// Danh sách camera động. Chỉ chứa các camera thật sự được cấu hình (lưu trong DB).
    /// Chỉ số vượt quá Count trả về camera "trống" (Enable = false, không được lưu) để code cũ
    /// vốn duyệt cố định 10 camera (cameras[i], i = 0..9) không bị lỗi ngoài phạm vi.
    /// </summary>
    public class CameraList : IEnumerable<Camera>
    {
        private readonly List<Camera> items = new List<Camera>();
        private readonly Dictionary<int, Camera> placeholders = new Dictionary<int, Camera>();

        public int Count
        {
            get { return items.Count; }
        }

        public Camera this[int index]
        {
            get
            {
                if (index < 0)
                    throw new ArgumentOutOfRangeException("index");
                if (index < items.Count)
                    return items[index];

                lock (placeholders)
                {
                    Camera cam;
                    if (!placeholders.TryGetValue(index, out cam))
                    {
                        cam = new Camera();
                        cam.Enable = false;
                        placeholders[index] = cam;
                    }
                    return cam;
                }
            }
        }

        public void Add(Camera camera)
        {
            items.Add(camera);
        }

        public void RemoveAt(int index)
        {
            items.RemoveAt(index);
        }

        public IEnumerator<Camera> GetEnumerator()
        {
            return items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return items.GetEnumerator();
        }
    }

    /// <summary>
    /// Đọc/ghi cấu hình camera và thiết bị IO vào PostgreSQL (tbl_cameras, tbl_io_devices),
    /// theo từng máy (machine_id = idMayTinh). idMayTinh lưu cục bộ trong configFile\machine.config
    /// (vì phải biết trước khi truy vấn DB).
    /// </summary>
    public static class CameraRepository
    {
        private const int IODeviceCount = 10;

        // [tên thuộc tính trong XML cũ / json, tên property của Camera]
        private static readonly string[][] CameraMap = new string[][]
        {
            new[] {"enable", "Enable"}, new[] {"id", "ID"}, new[] {"name", "Name"},
            new[] {"videoSource", "VideoSource"}, new[] {"chanel", "Chanel"}, new[] {"streamIndex", "StreamIndex"},
            new[] {"login", "Login"}, new[] {"password", "Password"}, new[] {"cameraType", "CameraType"},
            new[] {"streamType", "StreamType"}, new[] {"protocolType", "ProtocolType"}, new[] {"resolution", "Resolution"},
            new[] {"quality", "Quality"}, new[] {"frameRate", "FrameRate"}, new[] {"enableDualStream", "EnableDualStream"},
            new[] {"streamType2", "StreamType2"},
            new[] {"flipX", "FlipX"}, new[] {"flipY", "FlipY"}, new[] {"rotare90", "Rotare90"},
            new[] {"textOverlay", "TextOverlay"}, new[] {"textOverlayColor", "TextOverlayColor"},
            new[] {"textOverlayLocation", "TextOverlayLocation"}, new[] {"textOverlaySize", "TextOverlaySize"},
            new[] {"showOverlayFrameRate", "ShowOverlayFrameRate"}, new[] {"displayRate", "DisplayRate"},
            new[] {"displayStream", "DisplayStream"},
            new[] {"enableMotionDetection", "EnableMotionDetection"}, new[] {"motionDetectionInterval", "MotionDetectionInterval"},
            new[] {"motionAlarmLevel", "MotionAlarmLevel"}, new[] {"motionRegions", "MotionRegions"},
            new[] {"displayMotionRegion", "DisplayMotionRegion"},
            new[] {"usingDeinterlaceFilter", "UsingDeinterlaceFilter"}, new[] {"deinterlaceFilterName", "DeinterlaceFilterName"},
            new[] {"usingPlugins", "UsingPlugins"}, new[] {"description", "Description"},
            new[] {"motionPolygonPointString", "MotionPolygonPointString"}, new[] {"motionPolygonColor", "MotionPolygonColor"},
            new[] {"displayMotionPolygon", "DisplayMotionPolygon"},
            new[] {"lprRegions", "LPRRegions"}, new[] {"lprRegionColor", "LPRRegionColor"}, new[] {"displayLPRRegion", "DisplayLPRRegion"},
            new[] {"recognitionRegions", "RecognitionRegions"}, new[] {"recognitionRegionColor", "RecognitionRegionColor"},
            new[] {"displayRecognitionRegion", "DisplayRecognitionRegion"},
            new[] {"minPlateWidth", "MinPlateWidth"}, new[] {"minPlateHeight", "MinPlateHeight"},
            new[] {"maxPlateWidth", "MaxPlateWidth"}, new[] {"maxPlateHeight", "MaxPlateHeight"},
            new[] {"minFaceWidth", "MinFaceWidth"}, new[] {"minFaceHeight", "MinFaceHeight"},
            new[] {"maxFaceWidth", "MaxFaceWidth"}, new[] {"maxFaceHeight", "MaxFaceHeight"},
            new[] {"minConfidenceDay", "MinConfidenceDay"}, new[] {"minConfidenceNight", "MinConfidenceNight"},
            new[] {"gateID", "GateID"}, new[] {"laneID", "LaneID"}, new[] {"laneDirection", "LaneDirection"},
            new[] {"laneLocation", "LaneLocation"}, new[] {"laneDescription", "LaneDescription"}, new[] {"gps", "GPS"},
            new[] {"captureMode", "CaptureMode"}, new[] {"captureInterval", "CaptureInterval"},
            new[] {"output", "Output"}, new[] {"tgtd", "TGTD"},
            new[] {"input", "Input"}, new[] {"tgcx", "TGCX"}, new[] {"tgn", "TGN"},
            new[] {"enableExternalANPRServer", "EnableExternalANPRServer"}, new[] {"externalANPRServerIP", "ExternalANPRServerIP"},
            new[] {"externalANPRServerPort", "ExternalANPRServerPort"},
            new[] {"reportServerIP", "ReportServerIP"}, new[] {"reportServerPort", "ReportServerPort"},
            new[] {"reportServerPath", "ReportServerPath"},
            new[] {"videoPath", "VideoPath"}, new[] {"videoPath2", "VideoPath2"}
        };

        private static readonly string[][] IOMap = new string[][]
        {
            new[] {"enable", "Enable"}, new[] {"id", "ID"}, new[] {"name", "Name"}, new[] {"deviceID", "DeviceID"},
            new[] {"deviceType", "DeviceType"}, new[] {"deviceModel", "DeviceModel"}, new[] {"commType", "CommType"},
            new[] {"comPort", "ComPort"}, new[] {"baudRate", "BaudRate"}, new[] {"ioNormalState", "NormalState"},
            new[] {"description", "Description"}
        };

        #region schema
        private const string CreateCamerasSql =
            "CREATE TABLE IF NOT EXISTS tbl_cameras (" +
            " machine_id integer NOT NULL," +
            " camera_no integer NOT NULL," +
            " enable boolean NOT NULL DEFAULT false," +
            " name text," +
            " video_source text," +
            " camera_type text," +
            " lane_id integer," +
            " gate_id integer," +
            " settings_json text," +
            " updated_at timestamp NOT NULL DEFAULT now()," +
            " PRIMARY KEY (machine_id, camera_no))";

        private const string CreateIODevicesSql =
            "CREATE TABLE IF NOT EXISTS tbl_io_devices (" +
            " machine_id integer NOT NULL," +
            " device_no integer NOT NULL," +
            " enable boolean NOT NULL DEFAULT false," +
            " settings_json text," +
            " updated_at timestamp NOT NULL DEFAULT now()," +
            " PRIMARY KEY (machine_id, device_no))";

        public static void EnsureTables(Db db)
        {
            db.Execute(CreateCamerasSql);
            db.Execute(CreateIODevicesSql);
        }
        #endregion

        #region machine id (lưu cục bộ)
        private static string MachineFile(string configDir)
        {
            return Path.Combine(configDir, "machine.config");
        }

        public static int LoadMachineId(string configDir, string legacyLaneConfigFile)
        {
            try
            {
                string f = MachineFile(configDir);
                if (File.Exists(f))
                {
                    int v;
                    if (int.TryParse(File.ReadAllText(f).Trim(), out v))
                        return v;
                }

                // lần đầu: lấy từ lane.config cũ (nếu còn)
                if (File.Exists(legacyLaneConfigFile))
                {
                    var el = XDocument.Load(legacyLaneConfigFile).Root.Element("CameraSetting");
                    int v;
                    if (el != null && int.TryParse((string)el.Attribute("idMayTinh"), out v))
                        return v;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
            return 0;
        }

        public static void SaveMachineId(string configDir, int idMayTinh)
        {
            if (!Directory.Exists(configDir))
                Directory.CreateDirectory(configDir);
            File.WriteAllText(MachineFile(configDir), idMayTinh.ToString(CultureInfo.InvariantCulture));
        }
        #endregion

        #region đọc
        /// <summary>true nếu đã có camera của máy này trong DB, false nếu chưa có, null nếu lỗi truy vấn.</summary>
        public static bool? HasCameras(Db db, int machineId)
        {
            try
            {
                return db.Scalar<long>("select count(*) from tbl_cameras where machine_id = @m", new { m = machineId }) > 0;
            }
            catch
            {
                return null;   // lỗi đã được ghi log qua Db.Error
            }
        }

        /// <summary>Một câu lệnh trong giao dịch của SaveAll.</summary>
        class Stmt
        {
            public readonly string Sql;
            public readonly object Param;
            public Stmt(string sql, object param) { Sql = sql; Param = param; }
        }

        static DataTable TryGetTable(Db db, string sql, object param)
        {
            try { return db.GetTable(sql, param); }
            catch { return null; }
        }

        /// <summary>Nạp camera từ DB vào danh sách. Camera đã có trong danh sách được cập nhật tại chỗ (giữ nguyên đối tượng).</summary>
        public static bool LoadCameras(Db db, int machineId, CameraList list)
        {
            DataTable dt = TryGetTable(db, "select * from tbl_cameras where machine_id = @m order by camera_no", new { m = machineId });
            if (dt == null)
                return false;

            int i = 0;
            foreach (DataRow row in dt.Rows)
            {
                Dictionary<string, string> values = ParseJson(row["settings_json"]);

                // các cột riêng được ưu tiên hơn json
                values["enable"] = Convert.ToBoolean(row["enable"]).ToString();
                SetIfNotNull(values, "name", row["name"]);
                SetIfNotNull(values, "videoSource", row["video_source"]);
                SetIfNotNull(values, "cameraType", row["camera_type"]);
                SetIfNotNull(values, "laneID", row["lane_id"]);
                SetIfNotNull(values, "gateID", row["gate_id"]);

                Camera cam;
                if (i < list.Count)
                    cam = list[i];
                else
                {
                    cam = new Camera();
                    list.Add(cam);
                }
                ApplyValues(cam, CameraMap, values);
                i++;
            }

            // DB có ít camera hơn danh sách trong bộ nhớ
            while (list.Count > i)
                list.RemoveAt(list.Count - 1);

            return true;
        }

        public static bool LoadIODevices(Db db, int machineId, IODeviceSource[] devices)
        {
            DataTable dt = TryGetTable(db, "select * from tbl_io_devices where machine_id = @m order by device_no", new { m = machineId });
            if (dt == null)
                return false;

            foreach (DataRow row in dt.Rows)
            {
                int no = Convert.ToInt32(row["device_no"]);
                if (no < 1 || no > devices.Length)
                    continue;
                Dictionary<string, string> values = ParseJson(row["settings_json"]);
                values["enable"] = Convert.ToBoolean(row["enable"]).ToString();
                ApplyValues(devices[no - 1], IOMap, values);
            }
            return true;
        }
        #endregion

        #region ghi
        /// <summary>Ghi toàn bộ camera + thiết bị IO của máy này (xóa cũ, ghi mới trong một transaction).</summary>
        public static bool SaveAll(Db db, int machineId, CameraList cameras, IODeviceSource[] devices)
        {
            var statements = new List<Stmt>();
            statements.Add(new Stmt("delete from tbl_cameras where machine_id = @m", new { m = machineId }));
            statements.Add(new Stmt("delete from tbl_io_devices where machine_id = @m", new { m = machineId }));

            int no = 1;
            foreach (Camera cam in cameras)
            {
                var values = ReadValues(cam, CameraMap);
                statements.Add(new Stmt(
                    "insert into tbl_cameras (machine_id, camera_no, enable, name, video_source, camera_type, lane_id, gate_id, settings_json, updated_at) " +
                    "values (@m, @no, @enable, @name, @src, @ctype, @lane, @gate, @json, now())",
                    new
                    {
                        m = machineId,
                        no = no,
                        enable = cam.Enable,
                        name = cam.Name,
                        src = cam.VideoSource,
                        ctype = Get(values, "cameraType"),
                        lane = ToIntOrNull(Get(values, "laneID")),
                        gate = ToIntOrNull(Get(values, "gateID")),
                        json = JsonConvert.SerializeObject(values)
                    }));
                no++;
            }

            for (int i = 0; i < devices.Length; i++)
            {
                var values = ReadValues(devices[i], IOMap);
                statements.Add(new Stmt(
                    "insert into tbl_io_devices (machine_id, device_no, enable, settings_json, updated_at) values (@m, @no, @enable, @json, now())",
                    new { m = machineId, no = i + 1, enable = devices[i].Enable, json = JsonConvert.SerializeObject(values) }));
            }

            try
            {
                db.InTransaction(tx => { foreach (Stmt s in statements) tx.Execute(s.Sql, s.Param); });
                return true;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("CameraRepository.SaveAll: " + ex.Message);
                return false;
            }
        }
        #endregion

        #region import từ lane.config cũ
        /// <summary>Đọc lane.config cũ (XML): các nút Camera1..CameraN và IODevice1..IODeviceN.</summary>
        public static void ImportFromLaneConfig(string laneConfigFile, CameraList cameras, IODeviceSource[] devices)
        {
            XElement root = XDocument.Load(laneConfigFile).Root;

            foreach (XElement el in OrderedNodes(root, "Camera"))
            {
                var values = AttributesToDict(el);
                // file cũ: thuộc tính "ioDevice" được nạp vào Input, sau đó "input" ghi đè
                string io;
                if (values.TryGetValue("ioDevice", out io) && !values.ContainsKey("input"))
                    values["input"] = io;

                var cam = new Camera();
                ApplyValues(cam, CameraMap, values);
                cameras.Add(cam);
            }

            foreach (XElement el in OrderedNodes(root, "IODevice"))
            {
                int no = NodeNumber(el.Name.LocalName, "IODevice");
                if (no < 1 || no > devices.Length)
                    continue;
                ApplyValues(devices[no - 1], IOMap, AttributesToDict(el));
            }
        }

        private static IEnumerable<XElement> OrderedNodes(XElement root, string prefix)
        {
            return root.Elements()
                .Where(e => Regex.IsMatch(e.Name.LocalName, "^" + prefix + @"\d+$"))
                .OrderBy(e => NodeNumber(e.Name.LocalName, prefix));
        }

        private static int NodeNumber(string name, string prefix)
        {
            return int.Parse(name.Substring(prefix.Length), CultureInfo.InvariantCulture);
        }

        private static Dictionary<string, string> AttributesToDict(XElement el)
        {
            var d = new Dictionary<string, string>();
            foreach (XAttribute a in el.Attributes())
                d[a.Name.LocalName] = a.Value;
            return d;
        }
        #endregion

        #region bản sao cấu hình
        /// <summary>Tạo camera mới (chưa kết nối) mang cấu hình của camera nguồn, để sửa mà không đụng camera đang chạy.</summary>
        public static Camera TaoBanSao(Camera nguon)
        {
            var banSao = new Camera();
            ChepCauHinh(nguon, banSao);
            return banSao;
        }

        /// <summary>Chép các thuộc tính được lưu trong DB (CameraMap) từ nguon sang dich.</summary>
        public static void ChepCauHinh(Camera nguon, Camera dich)
        {
            ApplyValues(dich, CameraMap, ReadValues(nguon, CameraMap));
        }
        #endregion

        #region chuyển đổi giá trị
        private static Dictionary<string, string> ReadValues(object obj, string[][] map)
        {
            var d = new Dictionary<string, string>();
            Type t = obj.GetType();
            foreach (var m in map)
            {
                try
                {
                    PropertyInfo p = t.GetProperty(m[1]);
                    if (p == null || !p.CanRead)
                        continue;
                    string s = ToStr(p, p.GetValue(obj, null));
                    if (s != null)
                        d[m[0]] = s;
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error("Đọc thuộc tính " + m[1] + ": " + ex.Message);
                }
            }
            return d;
        }

        private static void ApplyValues(object obj, string[][] map, Dictionary<string, string> values)
        {
            Type t = obj.GetType();
            foreach (var m in map)
            {
                string s;
                if (!values.TryGetValue(m[0], out s) || s == null)
                    continue;
                try
                {
                    PropertyInfo p = t.GetProperty(m[1]);
                    if (p == null || !p.CanWrite)
                        continue;
                    object v = FromStr(p, s);
                    if (v != null)
                        p.SetValue(obj, v, null);
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error("Gán thuộc tính " + m[1] + " = '" + s + "': " + ex.Message);
                }
            }
        }

        private static string ToStr(PropertyInfo p, object v)
        {
            if (v == null)
                return null;
            if (v is Color)
                return ((Color)v).Name;
            if (v is Enum)
                return p.Name == "TextOverlayLocation" ? Convert.ToInt32(v).ToString(CultureInfo.InvariantCulture) : v.ToString();
            if (v is IFormattable)
                return ((IFormattable)v).ToString(null, CultureInfo.InvariantCulture);
            return v.ToString();
        }

        private static object FromStr(PropertyInfo p, string s)
        {
            Type t = p.PropertyType;
            if (t == typeof(string))
                return s;

            switch (p.Name)
            {
                case "CameraType": return CameraTypes.GetType(s);
                case "StreamType":
                case "StreamType2": return StreamTypes.GetType(s);
                case "ProtocolType": return ProtocolTypes.GetType(s);
                case "CommType":
                    int ct;
                    return int.TryParse(s, out ct) ? ct : (int)CommunicationTypes.GetType(s);
            }

            if (s.Length == 0)
                return null;
            if (t == typeof(bool))
                return Convert.ToBoolean(s);
            if (t == typeof(Color))
                return Color.FromName(s);
            if (t.IsEnum)
                return Enum.ToObject(t, int.Parse(s, CultureInfo.InvariantCulture));

            try
            {
                return Convert.ChangeType(s, t, CultureInfo.InvariantCulture);
            }
            catch (FormatException)
            {
                // file XML cũ có thể ghi số thực theo culture của máy (vd "0,5")
                return Convert.ChangeType(s, t, CultureInfo.CurrentCulture);
            }
        }

        private static Dictionary<string, string> ParseJson(object json)
        {
            string s = (json == null || json is DBNull) ? null : json.ToString();
            if (string.IsNullOrWhiteSpace(s))
                return new Dictionary<string, string>();
            return JsonConvert.DeserializeObject<Dictionary<string, string>>(s) ?? new Dictionary<string, string>();
        }

        private static void SetIfNotNull(Dictionary<string, string> d, string key, object v)
        {
            if (v != null && !(v is DBNull))
                d[key] = Convert.ToString(v, CultureInfo.InvariantCulture);
        }

        private static string Get(Dictionary<string, string> d, string key)
        {
            string s;
            return d.TryGetValue(key, out s) ? s : null;
        }

        private static int? ToIntOrNull(string s)
        {
            int v;
            return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? v : (int?)null;
        }
        #endregion
    }
}
