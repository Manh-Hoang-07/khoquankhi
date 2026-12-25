using System;
using System.Collections.Generic;
using System.Linq;
using Pg;

namespace STM_AnNinh.Data.Repository
{
    /// <summary>Cấu hình chung của việc chia sẻ sự kiện sang VMS (tbl_vms_share_settings, 1 dòng).</summary>
    public class VmsShareSettings
    {
        public const string Multipart = "multipart", Base64 = "base64";

        public bool Enabled { get; set; }
        /// <summary>Loại sự kiện được gửi, cách nhau dấu phẩy (giá trị LoaiBaoCao).</summary>
        public string EventTypes { get; set; } = "";
        public string ImageMode { get; set; } = Multipart;
        public bool IncludeFrame { get; set; } = true;
        public bool IncludeCrop { get; set; } = true;
        public bool IncludePlate { get; set; } = true;

        /// <summary>Gửi qua HTTPS: chấp nhận chứng chỉ tự ký của VMS.</summary>
        public bool AcceptSelfSigned { get; set; } = true;

        public bool HasType(string type)
        {
            return ("," + (EventTypes ?? "") + ",").Contains("," + type + ",");
        }

        public bool SameAs(VmsShareSettings other)
        {
            return Enabled == other.Enabled && EventTypes == other.EventTypes && ImageMode == other.ImageMode &&
                   IncludeFrame == other.IncludeFrame && IncludeCrop == other.IncludeCrop && IncludePlate == other.IncludePlate && AcceptSelfSigned == other.AcceptSelfSigned;
        }
    }

    /// <summary>Cấu hình chia sẻ của một camera, kèm tên camera / máy xử lý và kết quả gửi gần nhất.</summary>
    public class VmsShareCamera
    {
        public int CameraId { get; set; }
        public int MachineId { get; set; }
        public string MachineName { get; set; }
        public string CameraName { get; set; }
        /// <summary>Số thứ tự camera trên phần mềm xử lý.</summary>
        public int CameraNo { get; set; }
        /// <summary>Camera đang được bật trên phần mềm xử lý (tắt thì không có sự kiện để gửi).</summary>
        public bool CameraOn { get; set; }
        /// <summary>Tên địa điểm gán cho camera (laneLocation trong settings_json).</summary>
        public string Location { get; set; }
        public string VideoSource { get; set; }

        public bool Enabled { get; set; }
        public string RestUrl { get; set; }
        /// <summary>Token như lưu trong CSDL (đã mã hóa).</summary>
        public string AuthToken { get; set; }
        public string VmsCameraId { get; set; }

        public DateTime? LastSentAt { get; set; }
        public string LastStatus { get; set; }
        public string LastError { get; set; }
        public long SentCount { get; set; }
        public long FailedCount { get; set; }

        public string DisplayName
        {
            get
            {
                string name = (CameraName ?? "").Trim(), location = (Location ?? "").Trim();
                if (name == "") name = location != "" ? location : "Camera " + CameraId;
                return location == "" || location == name ? name : name + " (" + location + ")";
            }
        }
    }

    /// <summary>Đọc / ghi cấu hình chia sẻ sự kiện sang VMS. Lỗi CSDL được ném lên.</summary>
    public class VmsShareRepository
    {
        readonly Db db;

        public VmsShareRepository(Db db)
        {
            this.db = db;
        }

        /// <summary>CSDL đã có đủ bảng và cột chưa (do phần mềm xử lý tạo khi nâng cấp CSDL, phần chia sẻ VMS trong V001).</summary>
        public bool TablesExist()
        {
            return db.Scalar<bool>("select to_regclass('tbl_vms_share_cameras') is not null and exists (select 1 from pg_attribute where attrelid = to_regclass('tbl_vms_share_settings') and attname = 'accept_self_signed')");
        }

        public VmsShareSettings GetSettings()
        {
            return db.QueryFirstOrDefault<VmsShareSettings>(
                "select enabled, event_types, image_mode, include_frame, include_crop, include_plate, accept_self_signed from tbl_vms_share_settings where id = 0") ?? new VmsShareSettings();
        }

        /// <summary>Mọi camera (kể cả camera chưa cấu hình chia sẻ); <paramref name="machineId"/> khác null thì chỉ của máy đó.</summary>
        public List<VmsShareCamera> GetCameras(int? machineId)
        {
            return db.Query<VmsShareCamera>(
                "select c.id as camera_id, c.machine_id, m.name as machine_name, c.name as camera_name, c.camera_no, c.enable as camera_on, c.video_source," +
                " nullif(trim(c.settings_json), '')::json->>'laneLocation' as location," +
                " coalesce(s.enabled, false) as enabled, s.rest_url, s.auth_token, s.vms_camera_id," +
                " s.last_sent_at, s.last_status, s.last_error, coalesce(s.sent_count, 0) as sent_count, coalesce(s.failed_count, 0) as failed_count" +
                " from tbl_cameras c join tbl_processing_machines m on m.id = c.machine_id" +
                " left join tbl_vms_share_cameras s on s.camera_id = c.id" +
                (machineId.HasValue ? " where c.machine_id = @m" : "") +
                " order by c.machine_id, c.camera_no", new { m = machineId ?? 0 });
        }

        /// <summary>Ghi cấu hình chung (null = không đổi) và các camera có thay đổi trong một giao dịch. Không đụng tới các cột kết quả gửi.</summary>
        public void Save(VmsShareSettings settings, IEnumerable<VmsShareCamera> changed)
        {
            db.InTransaction(tx =>
            {
                if (settings != null)
                    tx.Execute("insert into tbl_vms_share_settings (id, enabled, event_types, image_mode, include_frame, include_crop, include_plate, accept_self_signed, updated_at)" +
                           " values (0, @Enabled, @EventTypes, @ImageMode, @IncludeFrame, @IncludeCrop, @IncludePlate, @AcceptSelfSigned, now())" +
                           " on conflict (id) do update set enabled = excluded.enabled, event_types = excluded.event_types, image_mode = excluded.image_mode," +
                           " include_frame = excluded.include_frame, include_crop = excluded.include_crop, include_plate = excluded.include_plate, accept_self_signed = excluded.accept_self_signed, updated_at = now()", settings);
                foreach (VmsShareCamera c in changed)
                    tx.Execute("insert into tbl_vms_share_cameras (camera_id, enabled, rest_url, auth_token, vms_camera_id, updated_at)" +
                               " select @CameraId, @Enabled, @RestUrl, @AuthToken, @VmsCameraId, now() where exists (select 1 from tbl_cameras where id = @CameraId)" +
                               " on conflict (camera_id) do update set enabled = excluded.enabled, rest_url = excluded.rest_url, auth_token = excluded.auth_token," +
                               " vms_camera_id = excluded.vms_camera_id, updated_at = now()", c);
            });
        }

        /// <summary>Cộng số lần gửi và ghi kết quả gần nhất của một camera.</summary>
        public void AddResult(int cameraId, DateTime at, bool ok, string error, int sent, int failed)
        {
            if (error != null && error.Length > 500) error = error.Substring(0, 500);
            db.Execute("update tbl_vms_share_cameras set last_sent_at = @at, last_status = @status, last_error = @error," +
                       " sent_count = sent_count + @sent, failed_count = failed_count + @failed where camera_id = @id",
                new { id = cameraId, at, status = ok ? "ok" : "error", error = ok ? null : error, sent, failed });
        }

        #region dò mã camera trên VMS
        class VmsCameraRow { public Guid Id { get; set; } public string Name { get; set; } public string Ip { get; set; } }

        /// <summary>
        /// Mã camera trên VMS (tbl_cameras.id của CSDL VMS) theo IP camera; nhiều camera chung IP, hoặc VMS không có IP đó, thì theo tên.
        /// Chỉ trả các camera xác định được đúng một mã.
        /// </summary>
        public static Dictionary<int, string> FindVmsCameraIds(Db vms, IEnumerable<VmsShareCamera> cameras)
        {
            List<VmsCameraRow> all = vms.Query<VmsCameraRow>("select id as Id, name as Name, split_part(trim(ip_address), ':', 1) as Ip from tbl_cameras");
            var result = new Dictionary<int, string>();
            foreach (VmsShareCamera c in cameras)
            {
                string ip = SourceHost(c.VideoSource);
                List<VmsCameraRow> found = ip == "" ? new List<VmsCameraRow>() : all.Where(v => v.Ip == ip).ToList();
                if (found.Count != 1)
                    found = (found.Count > 1 ? found : all).Where(v => SameName(v.Name, c.Location) || SameName(v.Name, c.CameraName)).ToList();
                if (found.Count == 1) result[c.CameraId] = found[0].Id.ToString();
            }
            return result;
        }

        static bool SameName(string a, string b)
        {
            return !string.IsNullOrWhiteSpace(b) && string.Equals((a ?? "").Trim(), b.Trim(), StringComparison.CurrentCultureIgnoreCase);
        }

        /// <summary>Tên máy / IP trong nguồn camera: "ip", "ip:cổng" hoặc link đầy đủ.</summary>
        static string SourceHost(string source)
        {
            Uri uri;
            string s = (source ?? "").Trim();
            return s.Contains("://") && Uri.TryCreate(s, UriKind.Absolute, out uri) ? uri.Host : s.Split(':')[0].Trim();
        }
        #endregion
    }
}
