using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pg;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Forms.Setup.Notifications;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Integration.Notify
{
    /// <summary>Một dòng trong tbl_notify_queue.</summary>
    public class NotifyItem
    {
        public long Id { get; set; }
        public string Source { get; set; }
        public string Channel { get; set; }
        public string ToAddress { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string ImagePath { get; set; }
        public int Attempts { get; set; }
        /// <summary>Loại cảnh báo ("face", "plate", mã sự kiện AI); dùng cho kênh loa.</summary>
        public string AlertType { get; set; }
        /// <summary>Số giây từ lúc xếp hàng đến lúc lấy ra gửi (tính theo giờ CSDL).</summary>
        public int AgeSeconds { get; set; }
    }

    /// <summary>Lỗi không đáng thử lại (cấu hình sai, kênh chưa bật): dòng được đánh dấu thất bại ngay.</summary>
    public class NotifyPermanentException : Exception
    {
        public NotifyPermanentException(string message) : base(message) { }
    }

    /// <summary>Kênh gửi. Thêm kênh mới = thêm một lớp và đăng ký trong NotifyService.</summary>
    public interface INotifyChannel
    {
        string Name { get; }
        /// <summary>Gửi một tin; ném lỗi nếu thất bại. configJson là nội dung tbl_notify_channel_config của kênh.</summary>
        void Send(NotifyItem item, string configJson);
    }

    /// <summary>Email qua SMTP (System.Net.Mail). Cấu hình: {"host","port","ssl","user","password","from","from_name"}.</summary>
    public class EmailChannel : INotifyChannel
    {
        public string Name { get { return "email"; } }

        public void Send(NotifyItem item, string configJson)
        {
            JObject c = ParseConfig(configJson, "email");
            string host = (string)c["host"];
            if (string.IsNullOrWhiteSpace(host)) throw new NotifyPermanentException("Chưa cấu hình SMTP (host).");
            int port = c["port"] != null ? (int)c["port"] : 587;
            bool ssl = c["ssl"] != null ? (bool)c["ssl"] : true;
            string user = (string)c["user"];
            string pass = (string)c["password"];
            string from = (string)c["from"];
            if (string.IsNullOrWhiteSpace(from)) from = user;
            if (string.IsNullOrWhiteSpace(from)) throw new NotifyPermanentException("Chưa cấu hình địa chỉ gửi (from).");
            if (string.IsNullOrWhiteSpace(item.ToAddress)) throw new NotifyPermanentException("Người nhận không có email.");

            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            using (var msg = new MailMessage())
            {
                msg.From = new MailAddress(from, (string)c["from_name"] ?? "", Encoding.UTF8);
                msg.To.Add(item.ToAddress);
                msg.Subject = item.Subject ?? "";
                msg.SubjectEncoding = Encoding.UTF8;
                msg.Body = item.Body ?? "";
                msg.BodyEncoding = Encoding.UTF8;
                if (!string.IsNullOrEmpty(item.ImagePath) && File.Exists(item.ImagePath))
                    msg.Attachments.Add(new Attachment(item.ImagePath));
                using (var smtp = new SmtpClient(host, port))
                {
                    smtp.EnableSsl = ssl;
                    smtp.Timeout = 30000;
                    if (!string.IsNullOrEmpty(user)) smtp.Credentials = new NetworkCredential(user, pass);
                    smtp.Send(msg);
                }
            }
        }

        internal static JObject ParseConfig(string json, string channel)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new NotifyPermanentException("Chưa cấu hình kênh " + channel + ".");
            try { return JObject.Parse(json); }
            catch (Exception) { throw new NotifyPermanentException("Cấu hình kênh " + channel + " không phải JSON hợp lệ."); }
        }
    }

    /// <summary>
    /// Zalo Official Account (OA). Cấu hình: {"app_id","secret_key","access_token","refresh_token","expires_at"}.
    /// access_token hết hạn ngắn; refresh_token dùng một lần nên token mới được ghi vào DB ngay sau khi làm mới.
    /// Chỉ gửi được cho người đã quan tâm / đã tương tác OA (quy định của Zalo), nên lỗi "người nhận chưa tương tác" là lỗi cấu hình.
    /// </summary>
    public class ZaloChannel : INotifyChannel
    {
        const string TokenUrl = "https://oauth.zaloapp.com/v4/oa/access_token";
        const string MessageUrl = "https://openapi.zalo.me/v3.0/oa/message/cs";
        const string UploadUrl = "https://openapi.zalo.me/v2.0/oa/upload/image";
        const int MaxImageBytes = 1000 * 1000;   // Zalo giới hạn ảnh 1 MB
        const int SmallImageBytes = 300 * 1000;  // ảnh không quá mức này thì tải lên nguyên bản
        const int ImageMaxSide = 1280;

        static readonly HttpClient http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        static readonly object tokenLock = new object();
        readonly Db db;

        public ZaloChannel(Db db) { this.db = db; }

        public string Name { get { return "zalo"; } }

        public void Send(NotifyItem item, string configJson)
        {
            JObject c = EmailChannel.ParseConfig(configJson, "zalo");
            if (string.IsNullOrWhiteSpace(item.ToAddress)) throw new NotifyPermanentException("Người nhận không có Zalo user id.");
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            string token = GetAccessToken(false);
            string text = string.IsNullOrEmpty(item.Subject) ? item.Body : item.Subject + "\n" + item.Body;
            if (text != null && text.Length > 2000) text = text.Substring(0, 2000);

            // Tải ảnh lên trước rồi gửi chữ kèm ảnh trong một tin: gửi chữ trước thì người nhận còn phải chờ ảnh tải lên xong mới thấy
            var watch = Stopwatch.StartNew();
            int imageBytes;
            string attachmentId = UploadImage(item.ImagePath, ref token, out imageBytes);
            long uploadMs = watch.ElapsedMilliseconds;

            bool combined = false;
            if (attachmentId != null)
            {
                JObject both = SendMessage(item.ToAddress, new JObject { ["text"] = text, ["attachment"] = ImageAttachment(attachmentId) }, ref token);
                combined = ErrorCode(both) == 0;
                if (!combined)
                    AppLog.Add(LogType.Warning, LogModule.Notify, "Zalo: không nhận tin chữ kèm ảnh, gửi tách hai tin", data: new { id = item.Id, error = ErrorCode(both), message = (string)both["message"] });
            }
            if (!combined)
            {
                CheckError(SendMessage(item.ToAddress, new JObject { ["text"] = text }, ref token), "gửi tin Zalo");
                // Ảnh gửi sau tin chữ, thất bại không làm hỏng tin (chữ đã tới nơi).
                if (attachmentId != null)
                {
                    try { CheckError(SendMessage(item.ToAddress, new JObject { ["attachment"] = ImageAttachment(attachmentId) }, ref token), "gửi ảnh Zalo"); }
                    catch (Exception ex) { AppLog.Add(LogType.Warning, LogModule.Notify, "Zalo: gửi ảnh thất bại (tin chữ đã gửi)", ex); }
                }
            }
            // thời gian từng bước, để biết chậm ở tải ảnh hay ở gửi tin
            AppLog.Add(LogType.Info, LogModule.Notify, "Zalo: thời gian gửi", data: new { id = item.Id, imageKb = imageBytes / 1000, uploadMs, sendMs = watch.ElapsedMilliseconds - uploadMs, combined });
        }

        JObject SendMessage(string userId, JObject message, ref string token)
        {
            var payload = new JObject { ["recipient"] = new JObject { ["user_id"] = userId }, ["message"] = message };
            JObject r = PostJson(MessageUrl, payload, token);
            if (IsTokenError(r))
            {
                token = GetAccessToken(true);
                r = PostJson(MessageUrl, payload, token);
            }
            return r;
        }

        static JObject ImageAttachment(string attachmentId)
        {
            return new JObject
            {
                ["type"] = "template",
                ["payload"] = new JObject
                {
                    ["template_type"] = "media",
                    ["elements"] = new JArray(new JObject { ["media_type"] = "image", ["attachment_id"] = attachmentId })
                }
            };
        }

        /// <summary>Tải ảnh lên Zalo, trả attachment_id; null nếu không có ảnh hoặc lỗi (khi đó vẫn gửi tin chữ).</summary>
        string UploadImage(string path, ref string token, out int bytes)
        {
            bytes = 0;
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
            try
            {
                byte[] data = ReadImageForUpload(path);
                if (data == null) return null;
                bytes = data.Length;
                JObject up = PostImage(data, token);
                if (IsTokenError(up))
                {
                    token = GetAccessToken(true);
                    up = PostImage(data, token);
                }
                CheckError(up, "tải ảnh lên Zalo");
                string attachmentId = (string)up.SelectToken("data.attachment_id");
                if (string.IsNullOrEmpty(attachmentId)) throw new UserMessageException("Zalo không trả attachment_id");
                return attachmentId;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.Notify, "Zalo: tải ảnh lên thất bại (vẫn gửi tin chữ)", ex);
                return null;
            }
        }

        JObject PostImage(byte[] data, string token)
        {
            using (var form = new MultipartFormDataContent())
            {
                var file = new ByteArrayContent(data);
                file.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
                form.Add(file, "file", "canhbao.jpg");
                var req = new HttpRequestMessage(HttpMethod.Post, UploadUrl) { Content = form };
                req.Headers.Add("access_token", token);
                return JObject.Parse(http.SendAsync(req).GetAwaiter().GetResult().Content.ReadAsStringAsync().GetAwaiter().GetResult());
            }
        }

        /// <summary>
        /// Ảnh để tải lên: ảnh lớn thì thu cạnh dài còn <see cref="ImageMaxSide"/> điểm và nén JPEG, tải lên nhanh hơn mà xem
        /// trên điện thoại vẫn rõ. Vẫn quá giới hạn 1 MB của Zalo thì bỏ qua (trả null).
        /// </summary>
        static byte[] ReadImageForUpload(string path)
        {
            byte[] raw = File.ReadAllBytes(path);
            if (raw.Length <= SmallImageBytes) return raw;
            using (var src = new Bitmap(new MemoryStream(raw)))
            {
                double scale = Math.Min(1.0, (double)ImageMaxSide / Math.Max(src.Width, src.Height));
                using (var small = new Bitmap(src, Math.Max(1, (int)(src.Width * scale)), Math.Max(1, (int)(src.Height * scale))))
                {
                    var enc = ImageCodecInfo.GetImageEncoders().First(e => e.FormatID == ImageFormat.Jpeg.Guid);
                    foreach (long q in new long[] { 80L, 60L, 40L })
                    {
                        using (var ms = new MemoryStream())
                        using (var ps = new EncoderParameters(1))
                        {
                            ps.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, q);
                            small.Save(ms, enc, ps);
                            if (ms.Length <= MaxImageBytes) return ms.ToArray();
                        }
                    }
                }
            }
            return null;
        }

        JObject PostJson(string url, JObject body, string token)
        {
            var req = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(body.ToString(Formatting.None), Encoding.UTF8, "application/json")
            };
            req.Headers.Add("access_token", token);
            string text = http.SendAsync(req).GetAwaiter().GetResult().Content.ReadAsStringAsync().GetAwaiter().GetResult();
            try { return JObject.Parse(text); }
            catch (Exception) { throw new UserMessageException("Zalo trả dữ liệu không đọc được.", new Exception(text.Length > 200 ? text.Substring(0, 200) : text)); }
        }

        static bool IsTokenError(JObject r)
        {
            int code = r["error"] != null ? (int)r["error"] : 0;
            return code == -216 || code == -124 || code == -118;   // token sai / hết hạn
        }

        static int ErrorCode(JObject r)
        {
            return r["error"] != null ? (int)r["error"] : 0;
        }

        static void CheckError(JObject r, string action)
        {
            int code = ErrorCode(r);
            if (code != 0) throw new UserMessageException("Zalo lỗi khi " + action + ": " + code + " " + (string)r["message"]);
        }

        /// <summary>Lấy access_token còn hạn; làm mới (và ghi DB ngay) nếu sắp hết hạn hoặc force.</summary>
        string GetAccessToken(bool force)
        {
            lock (tokenLock)
            {
                string json = NotifyConfigStore.GetForSend(db, NotifyConfigStore.Zalo);
                JObject c = EmailChannel.ParseConfig(json, "zalo");
                string access = (string)c["access_token"];
                DateTime expires;
                bool valid = !string.IsNullOrEmpty(access)
                             && DateTime.TryParse((string)c["expires_at"], null, System.Globalization.DateTimeStyles.RoundtripKind, out expires)
                             && expires.ToUniversalTime() > DateTime.UtcNow.AddMinutes(5);
                if (valid && !force) return access;

                string appId = (string)c["app_id"], secret = (string)c["secret_key"], refresh = (string)c["refresh_token"];
                if (string.IsNullOrEmpty(appId) || string.IsNullOrEmpty(secret) || string.IsNullOrEmpty(refresh))
                    throw new NotifyPermanentException("Thiếu app_id / secret_key / refresh_token Zalo.");

                var req = new HttpRequestMessage(HttpMethod.Post, TokenUrl)
                {
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>
                    {
                        { "app_id", appId }, { "grant_type", "refresh_token" }, { "refresh_token", refresh }
                    })
                };
                req.Headers.Add("secret_key", secret);
                string text = http.SendAsync(req).GetAwaiter().GetResult().Content.ReadAsStringAsync().GetAwaiter().GetResult();
                JObject t = JObject.Parse(text);
                string newAccess = (string)t["access_token"];
                string newRefresh = (string)t["refresh_token"];
                if (string.IsNullOrEmpty(newAccess) || string.IsNullOrEmpty(newRefresh))
                    throw new NotifyPermanentException("Làm mới token Zalo thất bại: " + (string)t["error"] + " " + (string)t["error_name"]);   // không nối response: có thể chứa token

                int seconds = 3600;
                int.TryParse((string)t["expires_in"], out seconds);
                c["access_token"] = newAccess;
                c["refresh_token"] = newRefresh;
                c["expires_at"] = DateTime.UtcNow.AddSeconds(seconds > 0 ? seconds : 3600).ToString("o");
                // Ghi ngay: refresh_token cũ đã bị vô hiệu, mất token mới là phải cấp lại bằng tay.
                NotifyConfigStore.Save(db, NotifyConfigStore.Zalo, new JObject
                {
                    ["access_token"] = newAccess, ["refresh_token"] = newRefresh, ["expires_at"] = c["expires_at"]
                });
                return newAccess;
            }
        }
    }

    /// <summary>SMS qua modem GSM: sẽ làm sau (đã có máy SMS). Hiện đánh dấu thất bại ngay, không thử lại.</summary>
    public class SmsChannel : INotifyChannel
    {
        public string Name { get { return "sms"; } }

        public void Send(NotifyItem item, string configJson)
        {
            throw new NotifyPermanentException("Kênh SMS chưa được cài đặt.");
        }
    }
}
