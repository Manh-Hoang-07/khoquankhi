using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace STM_KhaiThac_AnNinh.Integration.Vms
{
    /// <summary>Ảnh gửi kèm sự kiện. Key: "frame" (toàn cảnh), "crop" (đối tượng), "plate" (biển số).</summary>
    public class VmsImage
    {
        public string Key;
        public byte[] Jpeg;
    }

    public class VmsSendResult
    {
        public bool Ok;
        /// <summary>Lỗi có thể tự hết (mạng, quá thời gian, máy chủ báo 5xx, 408, 429): đáng thử lại.</summary>
        public bool Retry;
        /// <summary>VMS có trả lời (mã HTTP), khác với mất kết nối / quá thời gian.</summary>
        public bool Answered;
        public string Error;
    }

    /// <summary>Gửi một sự kiện tới REST URL của VMS (VMS Webhook Protocol, giống event_publisher.py của SS-AITracking).</summary>
    public static class VmsWebhookClient
    {
        public const int TimeoutMs = 5000;

        // hai bộ kết nối tách nhau: chỉ bộ thứ hai nới việc kiểm tra chứng chỉ, và chỉ dùng để gửi tới VMS
        static readonly HttpClient strict = Create(false), selfSigned = Create(true);

        static HttpClient Create(bool acceptSelfSigned)
        {
            var handler = new HttpClientHandler { MaxConnectionsPerServer = 8, AllowAutoRedirect = false, UseProxy = false };
            if (acceptSelfSigned) handler.ServerCertificateCustomValidationCallback = (request, certificate, chain, errors) => IsTrustedOrSelfSigned(chain, errors);
            return new HttpClient(handler) { Timeout = Timeout.InfiniteTimeSpan };   // thời gian chờ đặt theo từng lần gửi
        }

        /// <summary>Chỉ bỏ qua lỗi "không rõ nơi cấp". Chứng chỉ hết hạn hoặc sai tên máy / IP vẫn bị từ chối.</summary>
        static bool IsTrustedOrSelfSigned(X509Chain chain, SslPolicyErrors errors)
        {
            const X509ChainStatusFlags unknownIssuer = X509ChainStatusFlags.UntrustedRoot | X509ChainStatusFlags.PartialChain |
                                                       X509ChainStatusFlags.RevocationStatusUnknown | X509ChainStatusFlags.OfflineRevocation;
            if (errors == SslPolicyErrors.None) return true;
            return errors == SslPolicyErrors.RemoteCertificateChainErrors && chain != null && chain.ChainStatus.All(s => (s.Status & ~unknownIssuer) == 0);
        }

        /// <summary>URL http / https đầy đủ.</summary>
        public static bool IsValidUrl(string url)
        {
            Uri uri;
            return Uri.TryCreate((url ?? "").Trim(), UriKind.Absolute, out uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps) && uri.Host != "";
        }

        /// <param name="multipart">true: ảnh là các file của form, JSON ở trường "json"; false: ảnh base64 nằm trong "images" của JSON.</param>
        public static async Task<VmsSendResult> SendAsync(string url, string token, JObject payload, IList<VmsImage> images, bool multipart, bool acceptSelfSigned)
        {
            if (!IsValidUrl(url)) return new VmsSendResult { Error = "REST URL không hợp lệ" };
            try
            {
                using (var cts = new CancellationTokenSource(TimeoutMs))
                using (var request = new HttpRequestMessage(HttpMethod.Post, url.Trim()))
                {
                    if (!string.IsNullOrWhiteSpace(token)) request.Headers.TryAddWithoutValidation("X-AI-Token", token.Trim());
                    request.Content = BuildContent(payload, images, multipart);
                    using (HttpResponseMessage response = await (acceptSelfSigned ? selfSigned : strict).SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cts.Token).ConfigureAwait(false))
                    {
                        if (response.IsSuccessStatusCode) return new VmsSendResult { Ok = true };
                        int code = (int)response.StatusCode;
                        return new VmsSendResult { Retry = code >= 500 || code == 408 || code == 429, Answered = true, Error = "HTTP " + code + Hint(response.StatusCode) };
                    }
                }
            }
            catch (OperationCanceledException)
            {
                return new VmsSendResult { Retry = true, Error = "Quá " + TimeoutMs / 1000 + " giây không trả lời" };
            }
            catch (HttpRequestException ex)
            {
                Exception inner = ex;
                while (inner.InnerException != null) inner = inner.InnerException;
                if (inner is System.Security.Authentication.AuthenticationException)
                    return new VmsSendResult { Retry = true, Error = acceptSelfSigned
                        ? "Chứng chỉ HTTPS của VMS hết hạn hoặc không đúng với IP / tên máy trong REST URL"
                        : "Chứng chỉ HTTPS của VMS là tự ký, hết hạn hoặc sai tên máy. Nếu tự ký, hãy bật \"Chấp nhận chứng chỉ HTTPS tự ký\"" };
                return new VmsSendResult { Retry = true, Error = "Không kết nối được: " + inner.Message };
            }
            catch (Exception ex)
            {
                return new VmsSendResult { Error = ex.Message };
            }
        }

        static string Hint(HttpStatusCode code)
        {
            switch (code)
            {
                case HttpStatusCode.Unauthorized:
                case HttpStatusCode.Forbidden: return " - VMS từ chối: VMS ID của camera trống hoặc sai dạng, hoặc thiếu / sai token";
                case HttpStatusCode.NotFound: return " - sai REST URL, hoặc AI server chưa đăng ký / đang tắt trên VMS";
                case HttpStatusCode.BadRequest: return " - VMS không nhận dữ liệu";
                default: return "";
            }
        }

        static HttpContent BuildContent(JObject payload, IList<VmsImage> images, bool multipart)
        {
            bool hasImages = images != null && images.Count > 0;
            if (hasImages && multipart)
            {
                string boundary = Guid.NewGuid().ToString("N");
                var form = new MultipartFormDataContent(boundary);
                // boundary không có dấu nháy: vài máy chủ không đọc được dạng có nháy mà .NET ghi mặc định
                form.Headers.Remove("Content-Type");
                form.Headers.TryAddWithoutValidation("Content-Type", "multipart/form-data; boundary=" + boundary);
                var json = new StringContent(payload.ToString(Formatting.None), new UTF8Encoding(false));
                json.Headers.ContentType = null;
                form.Add(json, "\"json\"");
                foreach (VmsImage image in images)
                {
                    var part = new ByteArrayContent(image.Jpeg);
                    part.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
                    // tự ghi Content-Disposition: Add(content, name, fileName) kèm thêm filename* không cần thiết
                    part.Headers.TryAddWithoutValidation("Content-Disposition", "form-data; name=\"" + image.Key + "\"; filename=\"" + image.Key + ".jpg\"");
                    form.Add(part);
                }
                return form;
            }

            if (hasImages)
            {
                var list = new JObject();
                foreach (VmsImage image in images)
                    list[image.Key] = new JObject { ["base64"] = Convert.ToBase64String(image.Jpeg) };
                payload = (JObject)payload.DeepClone();
                payload["images"] = list;
            }
            return new StringContent(payload.ToString(Formatting.None), new UTF8Encoding(false), "application/json");
        }

        /// <summary>Thời điểm UTC dạng 2026-01-31T08:05:09.123Z.</summary>
        public static string Iso(DateTime localTime)
        {
            return localTime.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);
        }

        public static long UnixMs(DateTime localTime)
        {
            return new DateTimeOffset(localTime.ToUniversalTime()).ToUnixTimeMilliseconds();
        }

        /// <summary>Sự kiện "Kiểm tra kết nối" cho nút Gửi thử (aiType 95 = Other).</summary>
        public static JObject BuildTest(int cameraId, string vmsCameraId, string cameraName)
        {
            DateTime now = DateTime.Now;
            string source = Environment.MachineName;
            return new JObject
            {
                ["schemaVersion"] = 1,
                ["eventId"] = source + ":" + cameraId + ":test:connection_test:0:" + UnixMs(now),
                ["sourceId"] = source,
                ["cameraId"] = string.IsNullOrWhiteSpace(vmsCameraId) ? cameraId.ToString(CultureInfo.InvariantCulture) : vmsCameraId.Trim(),
                ["aiType"] = 95,
                ["eventType"] = "Other",
                ["eventDescription"] = "Kiểm tra kết nối - " + cameraName,
                ["eventTime"] = Iso(now),
                ["confidence"] = 90,
                ["data"] = new JObject
                {
                    ["ruleId"] = "test",
                    ["ruleName"] = "Kiểm tra kết nối",
                    ["triggerType"] = "connection_test",
                    ["trackId"] = 0,
                }
            };
        }
    }
}
