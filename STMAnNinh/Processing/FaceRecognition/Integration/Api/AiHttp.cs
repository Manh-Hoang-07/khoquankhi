using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace STM_AnNinh.Integration.Api
{
    /// <summary>Transport dùng chung cho các API AI nhận JSON.</summary>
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

        // Thay đổi giới hạn sau request đầu tiên cần khởi động lại ứng dụng.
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
        }

        internal static async Task<Reply> PostJsonAsync(string address, string resource, object body, int timeoutMs)
        {
            var uri = new Uri(new Uri(address.TrimEnd('/') + "/"), resource.TrimStart('/'));
            var client = Client.Value;
            var slot = Slots.GetOrAdd(uri.GetLeftPart(UriPartial.Authority), _ => new SemaphoreSlim(maxRequestsPerServer));
            if (!await slot.WaitAsync(timeoutMs).ConfigureAwait(false))
                throw new TimeoutException("Hết thời gian chờ lượt gửi AI.");

            try
            {
                using (var timeout = new CancellationTokenSource(timeoutMs))
                using (var request = new HttpRequestMessage(HttpMethod.Post, uri))
                {
                    request.Content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
                    using (var response = await client.SendAsync(request, timeout.Token).ConfigureAwait(false))
                    {
                        return new Reply
                        {
                            StatusCode = response.StatusCode,
                            Content = await response.Content.ReadAsStringAsync(timeout.Token).ConfigureAwait(false)
                        };
                    }
                }
            }
            finally { slot.Release(); }
        }
    }
}
