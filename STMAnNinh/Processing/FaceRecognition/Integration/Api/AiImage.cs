using System;
using System.IO;
using System.Linq;
using System.Net;

namespace STM_AnNinh.Integration.Api
{
    /// <summary>Giá trị trường "fileanh" gửi cho server AI.</summary>
    public static class AiImage
    {
        /// <summary>Server chạy trên máy này thì gửi đường dẫn; ở máy khác thì không đọc được file nên gửi nội dung ảnh (base64).</summary>
        public static string ForServer(string serverIp, string path)
        {
            return IsThisMachine(serverIp) ? path : Convert.ToBase64String(File.ReadAllBytes(path));
        }

        static bool IsThisMachine(string host)
        {
            try
            {
                var addresses = Dns.GetHostAddresses((host ?? "").Trim());
                var own = Dns.GetHostAddresses(Dns.GetHostName());
                return addresses.Any(a => IPAddress.IsLoopback(a) || own.Contains(a));
            }
            catch (Exception)
            {
                return false; // không xác định được thì gửi nội dung ảnh: server ở đâu cũng đọc được
            }
        }
    }
}
