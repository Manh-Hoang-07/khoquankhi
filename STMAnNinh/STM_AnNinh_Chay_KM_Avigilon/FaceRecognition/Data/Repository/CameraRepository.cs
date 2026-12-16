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
using Newtonsoft.Json.Linq;
using STM.Shared.Security;
using SilverSea.AccessControl;
using SilverSea.IODevice;
using SilverSea.Video.Tools;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Logging;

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

        // camera trong bộ nhớ được nạp lúc chưa có key: mật khẩu đang rỗng, lưu lại sẽ xóa mật khẩu trong CSDL
        static bool loadedWithoutSecrets;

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

        // Bảng tbl_cameras / tbl_io_devices do Database\V001__initial_schema.sql tạo.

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
                AppLog.Add(LogType.Error, LogModule.Db, "Lỗi trong LoadMachineId", ex);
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
        /// <param name="displaySlots">Nếu khác null: nhận ô hiển thị cố định (ID camera → display_slot) của các camera có đặt ô.</param>
        public static bool LoadCameras(Db db, int machineId, CameraList list, Dictionary<int, int> displaySlots = null)
        {
            DataTable dt = TryGetTable(db, "select * from tbl_cameras where machine_id = @m order by camera_no", new { m = machineId });
            if (dt == null)
                return false;

            loadedWithoutSecrets = !DbSecrets.HasKey(db) &&
                dt.Rows.Cast<DataRow>().Any(r => (Convert.ToString(r["settings_json"]) ?? "").Contains("enc:v1:"));

            int i = 0;
            foreach (DataRow row in dt.Rows)
            {
                Dictionary<string, string> values = ParseJson(row["settings_json"]);
                RevealSecrets(db, values, row["id"]);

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
                if (displaySlots != null && row.Table.Columns.Contains("display_slot") && row["display_slot"] != DBNull.Value)
                    displaySlots[Convert.ToInt32(row["id"])] = Convert.ToInt32(row["display_slot"]);
                i++;
            }

            // DB có ít camera hơn danh sách trong bộ nhớ
            while (list.Count > i)
                list.RemoveAt(list.Count - 1);

            return true;
        }

        /// <summary>Ghi ô hiển thị của các camera (ID camera → ô, null = tự xếp). Camera không có trong danh sách giữ nguyên.</summary>
        public static bool SaveDisplaySlots(Db db, int machineId, IDictionary<int, int?> slots)
        {
            try
            {
                db.InTransaction(tx =>
                {
                    foreach (KeyValuePair<int, int?> kv in slots)
                        tx.Execute("update tbl_cameras set display_slot = @slot, updated_at = now() where id = @id and machine_id = @m",
                            new { slot = kv.Value, id = kv.Key, m = machineId });
                });
                return true;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Db, "CameraRepository.SaveDisplaySlots", ex);
                return false;
            }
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
                AppLog.Add(LogType.Error, LogModule.Db, "CameraRepository.SaveAll: có nhiều camera cùng ID, không lưu");
                return false;
            }
            var idMoi = new int[list.Count];

            try
            {
                // không có key đúng thì không lưu gì: mật khẩu đọc lên đang rỗng, ghi lại là mất
                DbSecrets.RequireKey(db);
                if (loadedWithoutSecrets)
                    throw new SecretKeyException("Camera được nạp lúc máy này chưa có key mã hóa. Khởi động lại phần mềm rồi lưu.");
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
                        ProtectSecrets(db, values);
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
            catch (SecretKeyException ex)
            {
                AppLog.Add(LogType.Error, LogModule.Db, "CameraRepository.SaveAll", ex);
                STM_AnNinh.Core.Common.ErrorReporter.Show("Chưa lưu được camera. " + ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Db, "CameraRepository.SaveAll", ex);
                return false;
            }

            // chỉ gán sau khi giao dịch thành công
            for (int i = 0; i < list.Count; i++)
                list[i].ID = idMoi[i];
            return true;
        }
        #endregion

        #region giá trị mật
        // Trong settings_json: "password" và "linkGhiHinh" (rtsp://user:pass@...) nằm trong chuỗi JSON của khóa "gps".
        const string PasswordKey = "password", AiSettingsKey = "gps", RecordingLinkKey = "linkGhiHinh";

        static void ProtectSecrets(Db db, Dictionary<string, string> values)
        {
            string password = Get(values, PasswordKey);
            if (!string.IsNullOrEmpty(password))
                values[PasswordKey] = DbSecrets.Protect(db, password);
            MapRecordingLink(values, link => DbSecrets.Protect(db, link));
        }

        static void RevealSecrets(Db db, Dictionary<string, string> values, object cameraId)
        {
            string password = Get(values, PasswordKey);
            if (!string.IsNullOrEmpty(password))
                values[PasswordKey] = DbSecrets.RevealOrEmpty(db, password, "mật khẩu camera " + cameraId);
            MapRecordingLink(values, link => DbSecrets.RevealOrEmpty(db, link, "link ghi hình camera " + cameraId));
        }

        static void MapRecordingLink(Dictionary<string, string> values, Func<string, string> map)
        {
            string json = Get(values, AiSettingsKey);
            if (string.IsNullOrWhiteSpace(json) || !json.TrimStart().StartsWith("{")) return;
            JObject ai;
            try { ai = JObject.Parse(json); }
            catch (JsonReaderException)
            {
                // không đọc được thì không biết có link hay không
                if (json.IndexOf(RecordingLinkKey, StringComparison.OrdinalIgnoreCase) >= 0) values[AiSettingsKey] = "";
                return;
            }
            JProperty p = ai.Property(RecordingLinkKey, StringComparison.OrdinalIgnoreCase);
            if (p == null || p.Value.Type != JTokenType.String || (string)p.Value == "") return;
            p.Value = map((string)p.Value);
            values[AiSettingsKey] = ai.ToString(Formatting.Indented);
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
                    AppLog.Add(LogType.Error, LogModule.Db, "Đọc thuộc tính camera lỗi", ex, new { property = m[1] });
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
                    AppLog.Add(LogType.Error, LogModule.Db, "Gán thuộc tính camera lỗi", ex, new { property = m[1], value = s });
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
