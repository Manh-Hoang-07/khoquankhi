using System;
using System.Net;
using System.Net.Http;
using System.Threading;

namespace STM_AnNinh.Core.Common
{
    internal static class HttpGet
    {
        static readonly HttpClient Shared = CreateClient(true);
        static readonly HttpClient Direct = CreateClient(false);

        static HttpClient CreateClient(bool useProxy, NetworkCredential credentials = null)
        {
            return new HttpClient(new HttpClientHandler
            {
                UseProxy = useProxy,
                Credentials = credentials,
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            }) { Timeout = Timeout.InfiniteTimeSpan };
        }

        // Buffer the response before disposing a credential-specific handler.
        internal static HttpResponseMessage Send(string url, int timeoutMs = 100000,
            NetworkCredential credentials = null, bool useProxy = true, bool head = false)
        {
            using var owned = credentials == null ? null : CreateClient(useProxy, credentials);
            var client = owned ?? (useProxy ? Shared : Direct);
            using var timeout = new CancellationTokenSource(timeoutMs);
            using var request = new HttpRequestMessage(head ? HttpMethod.Head : HttpMethod.Get, url);
            return client.SendAsync(request, HttpCompletionOption.ResponseContentRead, timeout.Token)
                .GetAwaiter().GetResult();
        }

        internal static string Text(string url, int timeoutMs = 100000)
        {
            using var response = Send(url, timeoutMs);
            response.EnsureSuccessStatusCode();
            return response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        }

        internal static byte[] Bytes(string url, NetworkCredential credentials = null)
        {
            using var response = Send(url, credentials: credentials);
            response.EnsureSuccessStatusCode();
            return response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
        }
    }
}
