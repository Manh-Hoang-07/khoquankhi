using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pg;
using STM_KhaiThac_AnNinh.Core;

namespace STM_KhaiThac_AnNinh.Forms.Setup
{
    /// <summary>
    /// Đọc/ghi cấu hình từng kênh thông báo (tbl_notify_channel_config, JSON theo tên kênh: email, zalo, sms).
    /// "enabled" do ô tích ở form Tùy chọn quyết định; các form cấu hình từng kênh chỉ ghi phần cấu hình và giữ nguyên "enabled".
    /// </summary>
    public static class NotifyConfigStore
    {
        public const string Email = "email", Zalo = "zalo", Sms = "sms", Speaker = "speaker";

        public static JObject Get(Db db, string channel)
        {
            string json = db.Scalar<string>("select config_json from tbl_notify_channel_config where channel = @channel", new { channel });
            try { return string.IsNullOrWhiteSpace(json) ? new JObject() : JObject.Parse(json); }
            catch (Exception) { return new JObject(); }
        }

        /// <summary>Ghi cấu hình: các khóa trong <paramref name="values"/> đè lên cấu hình cũ, khóa khác (enabled, expires_at...) giữ nguyên.</summary>
        public static void Save(Db db, string channel, JObject values)
        {
            JObject cfg = Get(db, channel);
            foreach (var p in values.Properties()) cfg[p.Name] = p.Value;
            Write(db, channel, cfg);
        }

        public static bool IsEnabled(Db db, string channel)
        {
            JObject c = Get(db, channel);
            return c["enabled"] != null && c["enabled"].Type == JTokenType.Boolean && (bool)c["enabled"];
        }

        public static void SetEnabled(Db db, string channel, bool enabled)
        {
            JObject cfg = Get(db, channel);
            cfg["enabled"] = enabled;
            Write(db, channel, cfg);
        }

        static void Write(Db db, string channel, JObject cfg)
        {
            db.Execute(@"insert into tbl_notify_channel_config (channel, config_json, updated_at) values (@channel, @json, now())
                         on conflict (channel) do update set config_json = excluded.config_json, updated_at = now()",
                new { channel, json = cfg.ToString(Formatting.None) });
        }
    }
}
