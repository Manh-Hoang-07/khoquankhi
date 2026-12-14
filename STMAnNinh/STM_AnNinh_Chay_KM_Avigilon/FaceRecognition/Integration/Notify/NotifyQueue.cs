using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using Pg;
using STM_AnNinh.Core;
using STM_AnNinh.Properties;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Integration.Notify
{
    /// <summary>
    /// Xếp cảnh báo vào hàng đợi gửi (tbl_notify_queue). Dùng cho luồng quét của NotifyService và cho nơi phát sinh cảnh báo trực tiếp (biển số).
    /// Mỗi người nhận chỉ nhận qua kênh họ đã chọn (tbl_notify_recipients.channels), đúng loại cảnh báo họ đã chọn (alert_types),
    /// và kênh phải đang bật ("enabled" trong tbl_notify_channel_config). Chống gửi lặp theo (khóa, người nhận, kênh) trong min_interval_seconds.
    /// </summary>
    public static class NotifyQueue
    {
        // Mã loại cảnh báo (cùng giá trị lưu trong tbl_notify_recipients.alert_types)
        public const string TypeFace = "face";
        public const string TypePlate = "plate";
        // loại sự kiện camera AI: mã trong tbl_event_types (1, 2, 3...)

        class Settings
        {
            public int MinIntervalSeconds { get; set; } = 300;
            public bool IncludeImage { get; set; } = true;
        }

        /// <summary>Tất cả các kênh: gửi cho người nhận (email, zalo, sms) và loa (bật relay ở máy có gán relay).</summary>
        public static readonly string[] AllChannels = { "email", "zalo", "sms", SpeakerChannel.ChannelName };

        /// <summary>Các kênh đang bật.</summary>
        public static List<string> EnabledChannels(Db db)
        {
            var result = new List<string>();
            foreach (string name in AllChannels)
            {
                string json = db.Scalar<string>("select config_json from tbl_notify_channel_config where channel = @c", new { c = name });
                if (string.IsNullOrWhiteSpace(json)) continue;
                try
                {
                    var o = JObject.Parse(json);
                    if (o["enabled"] != null && (bool)o["enabled"]) result.Add(name);
                }
                catch (Exception) { /* cấu hình hỏng: coi như tắt */ }
            }
            return result;
        }

        /// <summary>Mỗi (người nhận có chọn loại cảnh báo này và kênh đó × kênh đang bật) một dòng hàng đợi.</summary>
        /// <param name="typeToken">Loại cảnh báo: mã sự kiện camera ("1".."7"), "face", "plate".</param>
        /// <param name="keyPrefix">Khóa chống gửi lặp (ví dụ "plate:51A12345").</param>
        /// <summary>
        /// Ảnh lưu vào hàng đợi, dùng được ở máy gửi (có thể khác máy xử lý đã chụp ảnh): file nếu máy này đọc được,
        /// không thì http://{máy chủ ảnh}:85/... (web chia sẻ thư mục ảnh, cùng cách app Khai Thác xem ảnh).
        /// </summary>
        public static string ImageForQueue(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            if (!File.Exists(path))
                return STM_AnNinh.Core.Reports.ReportImages.Locate(path);
            // File có ở máy này: lưu dạng web của máy chủ ảnh để máy gửi khác vẫn lấy được
            return STM_AnNinh.Core.Reports.ReportImages.ToWebUrl(path) ?? path;
        }

        /// <summary>File ảnh để đính kèm lúc gửi: file có sẵn, file cùng đường dẫn web trong thư mục ảnh máy này, hoặc tải về thư mục tạm. null nếu không lấy được.</summary>
        public static string ImageForSend(string image)
        {
            if (string.IsNullOrWhiteSpace(image)) return null;
            try
            {
                if (File.Exists(image)) return image;
                if (image.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                {
                    string local = STM_AnNinh.Core.Reports.ReportImages.LocalFileOfWebUrl(image);
                    if (local != null) return local;
                }
                string file = STM_AnNinh.Core.Reports.ReportImages.ToLocalFile(image);
                return string.IsNullOrEmpty(file) ? null : file;
            }
            catch
            {
                return null;
            }
        }

        public static void EnqueueAlert(Db db, string source, long sourceId, string typeToken, string keyPrefix, string subject, string body, string image)
        {
            List<string> on = EnabledChannels(db);
            if (on.Count == 0) return;
            EnqueueAlert(db, on, source, sourceId, typeToken, keyPrefix, subject, body, image);
        }

        public static void EnqueueAlert(Db db, List<string> channelNames, string source, long sourceId, string typeToken, string keyPrefix, string subject, string body, string image)
        {
            var cfg = db.Query<Settings>("select min_interval_seconds, include_image from tbl_notify_settings where id = 0").FirstOrDefault() ?? new Settings();
            foreach (string ch in channelNames)
            {
                switch (ch)
                {
                    case SpeakerChannel.ChannelName:
                        EnqueueSpeaker(db, source, sourceId, typeToken, keyPrefix, subject, body);
                        break;
                    default:
                        EnqueueRecipients(db, cfg, ch, source, sourceId, typeToken, keyPrefix, subject, body, image);
                        break;
                }
            }
        }

        /// <summary>
        /// Loa: loại cảnh báo này có gán loa (tbl_speaker_relays) thì xếp một dòng (to_address = id bộ IO, alert_type = loại).
        /// Không lọc người nhận, không chống lặp theo min_interval_seconds (loa đang kêu thì chỉ gia hạn);
        /// chỉ bỏ qua khi còn dòng cùng khóa đang chờ. Lỗi ở đây không chặn các kênh khác.
        /// </summary>
        static void EnqueueSpeaker(Db db, string source, long sourceId, string typeToken, string keyPrefix, string subject, string body)
        {
            try
            {
                db.Execute(@"insert into tbl_notify_queue (source, source_id, channel, to_address, alert_type, subject, body, dedupe_key)
                             select @source, @sid, @ch, s.io_module_id::text, @token, @subject, @body, @prefix || ':' || @ch
                             from tbl_speaker_relays s
                             where s.alert_type = @token
                               and not exists (select 1 from tbl_notify_queue q
                                               where q.dedupe_key = @prefix || ':' || @ch
                                                 and q.status in (0, 1))",
                    new
                    {
                        source,
                        sid = sourceId,
                        ch = SpeakerChannel.ChannelName,
                        token = typeToken,
                        subject,
                        body,
                        prefix = keyPrefix
                    });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Notify, "NotifyQueue: không xếp được cảnh báo loa", ex);
            }
        }

        /// <summary>Email / Zalo / SMS: mỗi người nhận có chọn kênh và loại cảnh báo này một dòng.</summary>
        static void EnqueueRecipients(Db db, Settings cfg, string ch, string source, long sourceId, string typeToken, string keyPrefix, string subject, string body, string image)
        {
            db.Execute(@"insert into tbl_notify_queue (source, source_id, recipient_id, channel, to_address, alert_type, subject, body, image_path, dedupe_key)
                         select @source, @sid, r.id, @ch,
                                case @ch when 'email' then r.email when 'zalo' then r.zalo_user_id else r.phone end,
                                @token, @subject, @body, @img, @prefix || ':' || r.id || ':' || @ch
                         from tbl_notify_recipients r
                         where r.is_active
                           and coalesce(case @ch when 'email' then r.email when 'zalo' then r.zalo_user_id else r.phone end, '') <> ''
                           and ',' || coalesce(r.channels, '') || ',' like '%,' || @ch || ',%'
                           and (coalesce(r.alert_types, '') = '' or ',' || r.alert_types || ',' like '%,' || @token || ',%')
                           and not exists (select 1 from tbl_notify_queue q
                                           where q.dedupe_key = @prefix || ':' || r.id || ':' || @ch
                                             and q.created_at > now() - make_interval(secs => @secs))",
                new
                {
                    source,
                    sid = sourceId,
                    ch,
                    token = typeToken,
                    subject,
                    body,
                    img = cfg.IncludeImage ? image : null,
                    prefix = keyPrefix,
                    secs = (double)Math.Max(0, cfg.MinIntervalSeconds)
                });
        }
    }
}
