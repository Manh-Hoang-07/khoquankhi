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
using SilverSea.Video.Tools;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Data.Repository
{
    /// <summary>
    /// Danh sÃ¡ch camera Ä‘á»™ng. Chá»‰ chá»©a cÃ¡c camera tháº­t sá»± Ä‘Æ°á»£c cáº¥u hÃ¬nh (lÆ°u trong DB).
    /// Chá»‰ sá»‘ vÆ°á»£t quÃ¡ Count tráº£ vá» camera "trá»‘ng" (Enable = false, khÃ´ng Ä‘Æ°á»£c lÆ°u) Ä‘á»ƒ code cÅ©
    /// vá»‘n duyá»‡t cá»‘ Ä‘á»‹nh 10 camera (cameras[i], i = 0..9) khÃ´ng bá»‹ lá»—i ngoÃ i pháº¡m vi.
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
    /// Äá»c/ghi cáº¥u hÃ¬nh camera vÃ o PostgreSQL (tbl_cameras),
    /// theo tá»«ng mÃ¡y (machine_id = idMayTinh). idMayTinh lÆ°u cá»¥c bá»™ trong configFile\machine.config
    /// (vÃ¬ pháº£i biáº¿t trÆ°á»›c khi truy váº¥n DB).
    /// </summary>
    public static class CameraRepository
    {

        // camera trong bá»™ nhá»› Ä‘Æ°á»£c náº¡p lÃºc chÆ°a cÃ³ key: máº­t kháº©u Ä‘ang rá»—ng, lÆ°u láº¡i sáº½ xÃ³a máº­t kháº©u trong CSDL

        // [tÃªn thuá»™c tÃ­nh trong XML cÅ© / json, tÃªn property cá»§a Camera]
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
            new[] {"gpuAdapter", "GPUAdapter"},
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


        // Báº£ng tbl_cameras do Database\V001__initial_schema.sql táº¡o.

        #region machine id (lÆ°u cá»¥c bá»™)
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
                AppLog.Add(LogType.Error, LogModule.Db, "Lá»—i trong LoadMachineId", ex);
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

        #region Ä‘á»c
        static DataTable TryGetTable(Db db, string sql, object param)
        {
            try { return db.GetTable(sql, param); }
            catch { return null; }
        }

        /// <summary>Náº¡p camera tá»« DB vÃ o danh sÃ¡ch. Camera Ä‘Ã£ cÃ³ trong danh sÃ¡ch Ä‘Æ°á»£c cáº­p nháº­t táº¡i chá»— (giá»¯ nguyÃªn Ä‘á»‘i tÆ°á»£ng).</summary>
        /// <param name="displaySlots">Náº¿u khÃ¡c null: nháº­n Ã´ hiá»ƒn thá»‹ cá»‘ Ä‘á»‹nh (ID camera â†’ display_slot) cá»§a cÃ¡c camera cÃ³ Ä‘áº·t Ã´.</param>
        public static bool LoadCameras(Db db, int machineId, CameraList list, Dictionary<int, int> displaySlots = null)
        {
            DataTable dt = TryGetTable(db, "select * from tbl_cameras where machine_id = @m order by camera_no", new { m = machineId });
            if (dt == null)
                return false;

            int i = 0;
            foreach (DataRow row in dt.Rows)
            {
                Dictionary<string, string> values = ParseJson(row["settings_json"]);
                RevealSecrets(db, values, row["id"]);

                // cÃ¡c cá»™t riÃªng Ä‘Æ°á»£c Æ°u tiÃªn hÆ¡n json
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

            // DB cÃ³ Ã­t camera hÆ¡n danh sÃ¡ch trong bá»™ nhá»›
            while (list.Count > i)
                list.RemoveAt(list.Count - 1);

            return true;
        }

        /// <summary>Ghi Ã´ hiá»ƒn thá»‹ cá»§a cÃ¡c camera (ID camera â†’ Ã´, null = tá»± xáº¿p). Camera khÃ´ng cÃ³ trong danh sÃ¡ch giá»¯ nguyÃªn.</summary>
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
#endregion
#region ghi
        /// <summary>
        /// Ghi camera cá»§a mÃ¡y nÃ y trong má»™t transaction. Camera Ä‘Æ°á»£c cáº­p nháº­t theo id (Camera.ID) nÃªn id giá»¯ nguyÃªn
        /// khi lÆ°u láº¡i; camera má»›i (ID = 0) Ä‘Æ°á»£c DB cáº¥p id vÃ  gÃ¡n láº¡i vÃ o Camera.ID; camera khÃ´ng cÃ²n trong danh sÃ¡ch bá»‹ xÃ³a.
        /// </summary>
        public static bool SaveAll(Db db, int machineId, CameraList cameras)
        {
            List<Camera> list = cameras.ToList();
            List<int> giu = list.Where(c => c.ID > 0).Select(c => c.ID).ToList();
            if (giu.Count != giu.Distinct().Count())
            {
                AppLog.Add(LogType.Error, LogModule.Db, "CameraRepository.SaveAll: cÃ³ nhiá»u camera cÃ¹ng ID, khÃ´ng lÆ°u");
                return false;
            }
            var idMoi = new int[list.Count];

            try
            {
                db.InTransaction(tx =>
                {
                    // giu chá»‰ gá»“m sá»‘ nguyÃªn nÃªn ghÃ©p tháº³ng vÃ o cÃ¢u lá»‡nh
                    tx.Execute("delete from tbl_cameras where machine_id = @m" +
                               (giu.Count > 0 ? " and id not in (" + string.Join(",", giu) + ")" : ""), new { m = machineId });

                    for (int i = 0; i < list.Count; i++)
                    {
                        Camera cam = list[i];
                        var values = ReadValues(cam, CameraMap);
                        values.Remove("id"); // id chá»‰ lÆ°u á»Ÿ cá»™t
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
                            // Ä‘á»•i mÃ£ mÃ¡y: camera chuyá»ƒn sang mÃ¡y má»›i vÃ  giá»¯ id
                            int n = tx.Execute("update tbl_cameras set machine_id = @m, camera_no = @no, enable = @enable, name = @name, video_source = @src, " +
                                               "camera_type = @ctype, lane_id = @lane, gate_id = @gate, settings_json = @json, updated_at = now() where id = @id", p);
                            if (n == 0)
                            {
                                tx.Execute("insert into tbl_cameras (id, machine_id, camera_no, enable, name, video_source, camera_type, lane_id, gate_id, settings_json, updated_at) " +
                                           "values (@id, @m, @no, @enable, @name, @src, @ctype, @lane, @gate, @json, now())", p);
                                // Ä‘áº©y bá»™ Ä‘áº¿m qua id vá»«a ghi tay Ä‘á»ƒ láº§n cáº¥p sau khÃ´ng trÃ¹ng
                                tx.Execute("select setval(s, greatest(@id, pg_sequence_last_value(s::regclass))) from (select pg_get_serial_sequence('tbl_cameras', 'id') as s) t", p);
                            }
                        }
                        else
                        {
                            idMoi[i] = tx.Scalar<int>("insert into tbl_cameras (machine_id, camera_no, enable, name, video_source, camera_type, lane_id, gate_id, settings_json, updated_at) " +
                                                      "values (@m, @no, @enable, @name, @src, @ctype, @lane, @gate, @json, now()) returning id", p);
                        }
                    }
                });
            }
            catch (SecretKeyException ex)
            {
                AppLog.Add(LogType.Error, LogModule.Db, "CameraRepository.SaveAll", ex);
                STM_AnNinh.Core.Common.ErrorReporter.Show("ChÆ°a lÆ°u Ä‘Æ°á»£c camera. " + UserError.Text(ex));
                return false;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Db, "CameraRepository.SaveAll", ex);
                return false;
            }

            // chá»‰ gÃ¡n sau khi giao dá»‹ch thÃ nh cÃ´ng
            for (int i = 0; i < list.Count; i++)
                list[i].ID = idMoi[i];
            return true;
        }
        #endregion

        #region giÃ¡ trá»‹ máº­t
        // Trong settings_json: "password" vÃ  "linkGhiHinh" (rtsp://user:pass@...) náº±m trong chuá»—i JSON cá»§a khÃ³a "gps".
        const string PasswordKey = "password", AiSettingsKey = "gps", RecordingLinkKey = "linkGhiHinh";

        static void ProtectSecrets(Db db, Dictionary<string, string> values)
        {
            string password = Get(values, PasswordKey);
            if (!string.IsNullOrEmpty(password))
                values[PasswordKey] = DbSecrets.Protect(password);
            MapRecordingLink(values, link => DbSecrets.Protect(link));
        }

        static void RevealSecrets(Db db, Dictionary<string, string> values, object cameraId)
        {
            string password = Get(values, PasswordKey);
            if (!string.IsNullOrEmpty(password))
                values[PasswordKey] = DbSecrets.RevealOrEmpty(password, "máº­t kháº©u camera " + cameraId);
            MapRecordingLink(values, link => DbSecrets.RevealOrEmpty(link, "link ghi hÃ¬nh camera " + cameraId));
        }

        static void MapRecordingLink(Dictionary<string, string> values, Func<string, string> map)
        {
            string json = Get(values, AiSettingsKey);
            if (string.IsNullOrWhiteSpace(json) || !json.TrimStart().StartsWith("{")) return;
            JObject ai;
            try { ai = JObject.Parse(json); }
            catch (JsonReaderException)
            {
                // khÃ´ng Ä‘á»c Ä‘Æ°á»£c thÃ¬ khÃ´ng biáº¿t cÃ³ link hay khÃ´ng
                if (json.IndexOf(RecordingLinkKey, StringComparison.OrdinalIgnoreCase) >= 0) values[AiSettingsKey] = "";
                return;
            }
            JProperty p = ai.Property(RecordingLinkKey, StringComparison.OrdinalIgnoreCase);
            if (p == null || p.Value.Type != JTokenType.String || (string)p.Value == "") return;
            p.Value = map((string)p.Value);
            values[AiSettingsKey] = ai.ToString(Formatting.Indented);
        }
        #endregion

        #region báº£n sao cáº¥u hÃ¬nh
        /// <summary>Táº¡o camera má»›i (chÆ°a káº¿t ná»‘i) mang cáº¥u hÃ¬nh cá»§a camera nguá»“n, Ä‘á»ƒ sá»­a mÃ  khÃ´ng Ä‘á»¥ng camera Ä‘ang cháº¡y.</summary>
        public static Camera TaoBanSao(Camera nguon)
        {
            var banSao = new Camera();
            ChepCauHinh(nguon, banSao);
            return banSao;
        }

        /// <summary>ChÃ©p cÃ¡c thuá»™c tÃ­nh Ä‘Æ°á»£c lÆ°u trong DB (CameraMap) tá»« nguon sang dich.</summary>
        public static void ChepCauHinh(Camera nguon, Camera dich)
        {
            ApplyValues(dich, CameraMap, ReadValues(nguon, CameraMap));
        }
        #endregion

        #region chuyá»ƒn Ä‘á»•i giÃ¡ trá»‹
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
                    AppLog.Add(LogType.Error, LogModule.Db, "Äá»c thuá»™c tÃ­nh camera lá»—i", ex, new { property = m[1] });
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
                    AppLog.Add(LogType.Error, LogModule.Db, "GÃ¡n thuá»™c tÃ­nh camera lá»—i", ex, new { property = m[1], value = s });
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
                // file XML cÅ© cÃ³ thá»ƒ ghi sá»‘ thá»±c theo culture cá»§a mÃ¡y (vd "0,5")
                return Convert.ChangeType(s, t, CultureInfo.CurrentCulture);
            }
        }

        private static Dictionary<string, string> ParseJson(object json)
        {
            string s = (json == null || json is DBNull) ? null : json.ToString();
            if (string.IsNullOrWhiteSpace(s))
                return new Dictionary<string, string>();
            return Json.Deserialize<Dictionary<string, string>>(s) ?? new Dictionary<string, string>();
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
