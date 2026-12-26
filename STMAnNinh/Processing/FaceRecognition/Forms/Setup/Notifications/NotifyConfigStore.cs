using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pg;
using STM.Shared.Security;

namespace STM_AnNinh.Forms.Setup.Notifications
{
    /// <summary>
    /// Đọc/ghi cấu hình từng kênh thông báo (tbl_notify_channel_config, JSON theo tên kênh: email, zalo, sms).
    /// "enabled" do ô tích ở form Tùy chọn quyết định; các form cấu hình từng kênh chỉ ghi phần cấu hình và giữ nguyên "enabled".
    /// </summary>
    public static class NotifyConfigStore
    {
        public const string Email = "email", Zalo = "zalo", Sms = "sms", IoModule = "io_module";

        /// <summary>Các khóa được mã hóa trước khi ghi CSDL.</summary>
        static string[] SecretFields(string channel)
        {
            switch (channel)
            {
                case Email: return new[] { "password" };
                case Zalo: return new[] { "secret_key", "access_token", "refresh_token" };
                default: return new string[0];
            }
        }

        static string ReadJson(Db db, string channel)
        {
            return db.Scalar<string>("select config_json from tbl_notify_channel_config where channel = @channel", new { channel });
        }

        // nguyên như trong CSDL, giá trị mật còn mã hóa
        static JObject ReadStored(Db db, string channel)
        {
            string json = ReadJson(db, channel);
            try { return string.IsNullOrWhiteSpace(json) ? new JObject() : JObject.Parse(json); }
            catch (Exception) { return new JObject(); }
        }

        /// <summary>Cấu hình với giá trị mật đã giải mã; giá trị không giải được (chưa có key) trả rỗng.</summary>
        public static JObject Get(Db db, string channel)
        {
            JObject cfg = ReadStored(db, channel);
            foreach (string field in SecretFields(channel))
                if (cfg[field] != null) cfg[field] = DbSecrets.RevealOrEmpty((string)cfg[field], channel + "." + field);
            return cfg;
        }

        /// <summary>Cấu hình để gửi tin: null nếu kênh chưa cấu hình. Giá trị mật đã mã hóa thì giải mã;
        /// giá trị cũ chưa mã hóa (chưa qua form cấu hình) vẫn dùng được nhưng ghi log cảnh báo — lưu lại form sẽ mã hóa.
        /// Không giải mã được và không phải bản rõ thì ném <see cref="SecretKeyException"/>.</summary>
        public static string GetForSend(Db db, string channel)
        {
            string json = ReadJson(db, channel);
            if (string.IsNullOrWhiteSpace(json)) return json;
            JObject cfg;
            try { cfg = JObject.Parse(json); }
            catch (JsonReaderException) { return json; }
            foreach (string field in SecretFields(channel))
            {
                if (cfg[field] == null) continue;
                string stored = (string)cfg[field];
                if (string.IsNullOrEmpty(stored)) continue;
                try { cfg[field] = DbSecrets.Reveal(stored); }
                catch (SecretKeyException)
                {
                    if (MasterKey.IsPlain(stored))
                    {
                        if (DbSecrets.LogError != null)
                            DbSecrets.LogError("Giá trị mật của kênh " + channel + "." + field + " chưa được mã hóa. Lưu lại cấu hình kênh để mã hóa.", null);
                    }
                    else throw;
                }
            }
            return cfg.ToString(Formatting.None);
        }

        /// <summary>Ghi cấu hình: các khóa trong <paramref name="values"/> đè lên cấu hình cũ, khóa khác (enabled, expires_at...) giữ nguyên.
        /// Khóa mật luôn được mã hóa bằng DbSecrets (master.key) trước khi ghi; thiếu master.key thì ném
        /// <see cref="SecretKeyException"/> và không ghi gì — form gọi Save phải hiện lỗi, không đóng như đã lưu.</summary>
        public static void Save(Db db, string channel, JObject values)
        {
            string[] secrets = SecretFields(channel);
            JObject cfg = ReadStored(db, channel);
            foreach (var p in values.Properties())
                cfg[p.Name] = Array.IndexOf(secrets, p.Name) >= 0 ? DbSecrets.Protect((string)p.Value) : p.Value;
            Write(db, channel, cfg);
        }

        public static bool IsEnabled(Db db, string channel)
        {
            JObject c = ReadStored(db, channel);
            return c["enabled"] != null && c["enabled"].Type == JTokenType.Boolean && (bool)c["enabled"];
        }

        public static void SetEnabled(Db db, string channel, bool enabled)
        {
            JObject cfg = ReadStored(db, channel);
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
