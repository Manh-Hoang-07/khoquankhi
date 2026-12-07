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
using STM_AnNinh.Core;

namespace STM_AnNinh.Data.Repository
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
            " id integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY," +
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
            " CONSTRAINT ux_tbl_cameras_machine_no UNIQUE (machine_id, camera_no) DEFERRABLE INITIALLY DEFERRED)";

        // bảng tạo từ bản cũ (khóa chính machine_id + camera_no, Camera.ID nằm trong json) -> id làm khóa chính.
        // Giống khối trong Database\11_sua_cau_truc.sql.
        private const string MigrateCamerasSql = @"
DO $$
DECLARE lon integer; mat bigint; r record;
BEGIN
  IF EXISTS (SELECT 1 FROM information_schema.columns
              WHERE table_schema = current_schema() AND table_name = 'tbl_cameras' AND column_name = 'id') THEN
    RETURN;
  END IF;

  ALTER TABLE tbl_cameras ADD COLUMN id integer;

  -- giữ số cũ (Camera.ID nằm trong settings_json) để sự kiện đã lưu vẫn khớp camera_index
  UPDATE tbl_cameras SET id = (settings_json::json ->> 'id')::integer
   WHERE settings_json LIKE '{%' AND settings_json::json ->> 'id' ~ '^[1-9][0-9]{0,8}$';

  -- nhiều camera trùng số: camera đầu tiên giữ số, các camera còn lại được cấp số mới
  UPDATE tbl_cameras c SET id = NULL
    FROM (SELECT machine_id, camera_no, row_number() OVER (PARTITION BY id ORDER BY machine_id, camera_no) AS thu
            FROM tbl_cameras WHERE id IS NOT NULL) t
   WHERE t.thu > 1 AND c.machine_id = t.machine_id AND c.camera_no = t.camera_no;

  -- số mới phải lớn hơn mọi số đã xuất hiện, kể cả của camera đã xóa còn trong sự kiện
  SELECT greatest(coalesce((SELECT max(id) FROM tbl_cameras), 0),
                  coalesce((SELECT max(camera_index) FROM tbl_events), 0),
                  coalesce((SELECT max(camera_index) FROM tbl_face_events), 0)) INTO lon;

  FOR r IN SELECT machine_id, camera_no, name FROM tbl_cameras WHERE id IS NULL ORDER BY machine_id, camera_no LOOP
    lon := lon + 1;
    UPDATE tbl_cameras SET id = lon WHERE machine_id = r.machine_id AND camera_no = r.camera_no;
    RAISE WARNING 'tbl_cameras: máy %, camera thứ % (%) được cấp id mới %; sự kiện cũ của camera này không tự chuyển theo', r.machine_id, r.camera_no, r.name, lon;
  END LOOP;

  ALTER TABLE tbl_cameras ALTER COLUMN id SET NOT NULL;
  ALTER TABLE tbl_cameras ALTER COLUMN id ADD GENERATED BY DEFAULT AS IDENTITY;
  IF lon > 0 THEN
    PERFORM setval(pg_get_serial_sequence('tbl_cameras', 'id'), lon);
  END IF;

  FOR r IN SELECT conname FROM pg_constraint WHERE conrelid = 'tbl_cameras'::regclass AND contype = 'p' LOOP
    EXECUTE format('ALTER TABLE tbl_cameras DROP CONSTRAINT %I', r.conname);
  END LOOP;
  ALTER TABLE tbl_cameras ADD CONSTRAINT pk_tbl_cameras PRIMARY KEY (id);
  ALTER TABLE tbl_cameras ADD CONSTRAINT ux_tbl_cameras_machine_no UNIQUE (machine_id, camera_no) DEFERRABLE INITIALLY DEFERRED;
  ALTER TABLE tbl_cameras DROP COLUMN IF EXISTS camera_code;

  -- id chỉ còn nằm ở cột, bỏ bản sao trong json
  UPDATE tbl_cameras SET settings_json = (settings_json::jsonb - 'id')::text WHERE settings_json LIKE '{%';
END $$";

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
            db.Execute(MigrateCamerasSql);
            db.Execute(CreateIODevicesSql);
        }
        #endregion

        #region machine id (lưu cục bộ)
        private static string MachineFile(string configDir)
        {
            return Path.Combine(configDir, "machine.config");
        }

        public static int LoadMachineId(string configDir)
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
                SetIfNotNull(values, "id", row["id"]);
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
        /// <summary>
        /// Ghi camera + thiết bị IO của máy này trong một transaction. Camera được cập nhật theo id (Camera.ID) nên id giữ nguyên
        /// khi lưu lại; camera mới (ID = 0) được DB cấp id và gán lại vào Camera.ID; camera không còn trong danh sách bị xóa.
        /// </summary>
        public static bool SaveAll(Db db, int machineId, CameraList cameras, IODeviceSource[] devices)
        {
            List<Camera> list = cameras.ToList();
            List<int> giu = list.Where(c => c.ID > 0).Select(c => c.ID).ToList();
            if (giu.Count != giu.Distinct().Count())
            {
                Configuration.logger.Error("CameraRepository.SaveAll: có nhiều camera cùng ID, không lưu");
                return false;
            }
            var idMoi = new int[list.Count];

            try
            {
                db.InTransaction(tx =>
                {
                    // giu chỉ gồm số nguyên nên ghép thẳng vào câu lệnh
                    tx.Execute("delete from tbl_cameras where machine_id = @m" +
                               (giu.Count > 0 ? " and id not in (" + string.Join(",", giu) + ")" : ""), new { m = machineId });

                    for (int i = 0; i < list.Count; i++)
                    {
                        Camera cam = list[i];
                        var values = ReadValues(cam, CameraMap);
                        values.Remove("id"); // id chỉ lưu ở cột
                        var p = new
                        {
                            id = cam.ID,
                            m = machineId,
                            no = i + 1,
                            enable = cam.Enable,
                            name = cam.Name,
                            src = cam.VideoSource,
                            ctype = Get(values, "cameraType"),
                            lane = ToIntOrNull(Get(values, "laneID")),
                            gate = ToIntOrNull(Get(values, "gateID")),
                            json = JsonConvert.SerializeObject(values)
                        };

                        idMoi[i] = cam.ID;
                        if (cam.ID > 0)
                        {
                            // đổi mã máy: camera chuyển sang máy mới và giữ id
                            int n = tx.Execute("update tbl_cameras set machine_id = @m, camera_no = @no, enable = @enable, name = @name, video_source = @src, " +
                                               "camera_type = @ctype, lane_id = @lane, gate_id = @gate, settings_json = @json, updated_at = now() where id = @id", p);
                            if (n == 0)
                            {
                                tx.Execute("insert into tbl_cameras (id, machine_id, camera_no, enable, name, video_source, camera_type, lane_id, gate_id, settings_json, updated_at) " +
                                           "values (@id, @m, @no, @enable, @name, @src, @ctype, @lane, @gate, @json, now())", p);
                                // đẩy bộ đếm qua id vừa ghi tay để lần cấp sau không trùng
                                tx.Execute("select setval(s, greatest(@id, pg_sequence_last_value(s::regclass))) from (select pg_get_serial_sequence('tbl_cameras', 'id') as s) t", p);
                            }
                        }
                        else
                        {
                            idMoi[i] = tx.Scalar<int>("insert into tbl_cameras (machine_id, camera_no, enable, name, video_source, camera_type, lane_id, gate_id, settings_json, updated_at) " +
                                                      "values (@m, @no, @enable, @name, @src, @ctype, @lane, @gate, @json, now()) returning id", p);
                        }
                    }

                    tx.Execute("delete from tbl_io_devices where machine_id = @m", new { m = machineId });
                    for (int i = 0; i < devices.Length; i++)
                    {
                        var values = ReadValues(devices[i], IOMap);
                        tx.Execute("insert into tbl_io_devices (machine_id, device_no, enable, settings_json, updated_at) values (@m, @no, @enable, @json, now())",
                            new { m = machineId, no = i + 1, enable = devices[i].Enable, json = JsonConvert.SerializeObject(values) });
                    }
                });
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("CameraRepository.SaveAll: " + ex.Message);
                return false;
            }

            // chỉ gán sau khi giao dịch thành công
            for (int i = 0; i < list.Count; i++)
                list[i].ID = idMoi[i];
            return true;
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
