using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Integration.Api
{
    /// <summary>Transport dÃ¹ng chung cho cÃ¡c API AI nháº­n JSON.</summary>
    internal static class AiHttp
    {
        internal const int DefaultMaxRequestsPerServer = 32;
        private static int maxRequestsPerServer = DefaultMaxRequestsPerServer;
        private static bool clientStarted;
        private static readonly object ConfigLock = new object();
        private static readonly Lazy<HttpClient> Client = new Lazy<HttpClient>(CreateClient);

        private static HttpClient CreateClient()
        {
            lock (ConfigLock)
            {
                clientStarted = true;
                return new HttpClient(new SocketsHttpHandler
                {
                    MaxConnectionsPerServer = maxRequestsPerServer,
                    PooledConnectionLifetime = TimeSpan.FromMinutes(5)
                }) { Timeout = Timeout.InfiniteTimeSpan };
            }
        }

        // Thay Ä‘á»•i giá»›i háº¡n sau request Ä‘áº§u tiÃªn cáº§n khá»Ÿi Ä‘á»™ng láº¡i á»©ng dá»¥ng.
        internal static bool ConfigureMaxRequests(int value)
        {
            int limit = value > 0 ? value : DefaultMaxRequestsPerServer;
            lock (ConfigLock)
            {
                if (clientStarted) return maxRequestsPerServer == limit;
                maxRequestsPerServer = limit;
                return true;
            }
        }

        private static readonly ConcurrentDictionary<string, SemaphoreSlim> Slots =
            new ConcurrentDictionary<string, SemaphoreSlim>(StringComparer.OrdinalIgnoreCase);

        internal sealed class Reply
        {
            public HttpStatusCode StatusCode { get; set; }
            public string Content { get; set; }
            /// <summary>Lá»—i máº¡ng / timeout (khÃ´ng pháº£i lá»—i HTTP): dÃ¹ng Ä‘á»ƒ phÃ¢n biá»‡t vá»›i lá»—i cá»§a server, tÆ°Æ¡ng Ä‘Æ°Æ¡ng RestSharp ErrorException.</summary>
            public Exception ErrorException { get; set; }
            /// <summary>Message cá»§a lá»—i khi khÃ´ng cÃ³ káº¿t ná»‘i; rá»—ng khi Ä‘Ã£ cÃ³ HTTP response.</summary>
            public string ErrorMessage { get; set; }
        }

        internal static async Task<Reply> PostJsonAsync(string address, string resource, object body, int timeoutMs)
        {
            var uri = new Uri(new Uri(address.TrimEnd('/') + "/"), resource.TrimStart('/'));
            return await SendAsync(uri, HttpMethod.Post, Core.Common.Json.Serialize(body), timeoutMs).ConfigureAwait(false);
        }

        /// <summary>GET nhÆ° PostJsonAsync nhÆ°ng khÃ´ng cÃ³ body, dÃ¹ng Ä‘á»ƒ kiá»ƒm tra server Ä‘ang cháº¡y.</summary>
        internal static async Task<Reply> GetAsync(string address, string resource, int timeoutMs)
        {
            var uri = new Uri(new Uri(address.TrimEnd('/') + "/"), resource.TrimStart('/'));
            return await SendAsync(uri, HttpMethod.Get, null, timeoutMs).ConfigureAwait(false);
        }

        /// <summary>POST JSON Ä‘á»“ng bá»™ cho cÃ¡c hÃ m cÅ© cÃ²n cháº¡y trÃªn luá»“ng ná»n / luá»“ng UI.</summary>
        internal static Reply PostJson(string address, string resource, object body, int timeoutMs)
        {
            return PostJsonAsync(address, resource, body, timeoutMs).GetAwaiter().GetResult();
        }

        /// <summary>GET Ä‘á»“ng bá»™ cho cÃ¡c hÃ m cÅ© cÃ²n cháº¡y Ä‘á»“ng bá»™.</summary>
        internal static Reply Get(string address, string resource, int timeoutMs)
        {
            return GetAsync(address, resource, timeoutMs).GetAwaiter().GetResult();
        }

        /// <summary>
        /// POST multipart (má»™t file áº£nh + cÃ¡c trÆ°á»ng vÄƒn báº£n) cho cÃ¡c server nháº­n form-data.
        /// fields: cÃ¡c trÆ°á»ng vÄƒn báº£n, giá»¯ nguyÃªn thá»© tá»± chÃ¨n; fileName + filePath lÃ  file duy nháº¥t gá»­i kÃ¨m.
        /// </summary>
        internal static Reply PostMultipart(string address, string resource, string fileName, string filePath, IEnumerable<KeyValuePair<string, string>> fields, int timeoutMs)
        {
            return PostMultipartAsync(address, resource, fileName, filePath, fields, timeoutMs).GetAwaiter().GetResult();
        }

        internal static async Task<Reply> PostMultipartAsync(string address, string resource, string fileName, string filePath, IEnumerable<KeyValuePair<string, string>> fields, int timeoutMs)
        {
            var uri = new Uri(new Uri(address.TrimEnd('/') + "/"), resource.TrimStart('/'));
            var client = Client.Value;
            var slot = Slots.GetOrAdd(uri.GetLeftPart(UriPartial.Authority), _ => new SemaphoreSlim(maxRequestsPerServer));
            if (!await slot.WaitAsync(timeoutMs).ConfigureAwait(false))
                throw new TimeoutException("Háº¿t thá»i gian chá» lÆ°á»£t gá»­i AI.");

            try
            {
                using (var timeout = new CancellationTokenSource(timeoutMs))
                using (var request = new HttpRequestMessage(HttpMethod.Post, uri))
                {
                    using (var form = new MultipartFormDataContent())
                    {
                        foreach (var field in fields)
                            form.Add(new StringContent(field.Value ?? ""), field.Key);
                        using (var stream = File.OpenRead(filePath))
                        using (var fileContent = new StreamContent(stream))
                        {
                            fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
                            form.Add(fileContent, fileName, Path.GetFileName(filePath));
                            request.Content = form;
                            try
                            {
                                using (var response = await client.SendAsync(request, timeout.Token).ConfigureAwait(false))
                                {
                                    return new Reply
                                    {
                                        StatusCode = response.StatusCode,
                                        Content = await response.Content.ReadAsStringAsync(timeout.Token).ConfigureAwait(false)
                                    };
                                }
                            }
                            catch (Exception ex) when (ex is HttpRequestException || ex is OperationCanceledException || ex is TaskCanceledException)
                            {
                                return new Reply { ErrorException = ex, ErrorMessage = ex.Message };
                            }
                        }
                    }
                }
            }
            finally { slot.Release(); }
        }

        static async Task<Reply> SendAsync(Uri uri, HttpMethod method, string jsonBody, int timeoutMs)
        {
            var client = Client.Value;
            var slot = Slots.GetOrAdd(uri.GetLeftPart(UriPartial.Authority), _ => new SemaphoreSlim(maxRequestsPerServer));
            if (!await slot.WaitAsync(timeoutMs).ConfigureAwait(false))
                throw new TimeoutException("Háº¿t thá»i gian chá» lÆ°á»£t gá»­i AI.");

            try
            {
                using (var timeout = new CancellationTokenSource(timeoutMs))
                using (var request = new HttpRequestMessage(method, uri))
                {
                    if (jsonBody != null)
                        request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                    try
                    {
                        using (var response = await client.SendAsync(request, timeout.Token).ConfigureAwait(false))
                        {
                            return new Reply
                            {
                                StatusCode = response.StatusCode,
                                Content = await response.Content.ReadAsStringAsync(timeout.Token).ConfigureAwait(false)
                            };
                        }
                    }
                    catch (Exception ex) when (ex is HttpRequestException || ex is OperationCanceledException || ex is TaskCanceledException)
                    {
                        // RestSharp tráº£ ErrorException thay vÃ¬ throw: giá»¯ nguyÃªn hÃ nh vi cÅ© cá»§a caller
                        // (báº¯t / kiá»ƒm tra, khÃ´ng cháº¿t luá»“ng). Timeout cá»§a caller lÃ  exception nÃ y.
                        return new Reply { ErrorException = ex, ErrorMessage = ex.Message };
                    }
                }
            }
            finally { slot.Release(); }
        }
    }
}
