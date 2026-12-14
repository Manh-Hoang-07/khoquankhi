using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace STM_Monitor.Core.Machine
{
    /// <summary>Chọn card mạng để đo Download/Upload.</summary>
    public static class NetworkCard
    {
        const string Category = "Network Interface";

        /// <summary>
        /// Tên card (theo bộ đếm "Network Interface") cần đo: card đã chọn nếu đang kết nối, nếu không thì card đang dùng
        /// (ưu tiên card có gateway). Không có card nào kết nối thì giữ card đã chọn.
        /// </summary>
        public static string Resolve(string preferred)
        {
            var connected = NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.OperationalStatus == OperationalStatus.Up
                    && n.NetworkInterfaceType != NetworkInterfaceType.Loopback
                    && n.NetworkInterfaceType != NetworkInterfaceType.Tunnel)
                .Select(n => new { Name = CounterName(n.Description), HasGateway = HasGateway(n) })
                .ToList();

            if (connected.Any(c => c.Name == preferred)) return preferred;

            var inUse = connected.OrderByDescending(c => c.HasGateway)
                .FirstOrDefault(c => PerformanceCounterCategory.InstanceExists(c.Name, Category));
            return inUse != null ? inUse.Name : preferred;
        }

        static bool HasGateway(NetworkInterface card)
        {
            return card.GetIPProperties().GatewayAddresses
                .Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork && !g.Address.Equals(IPAddress.Any));
        }

        // Windows đổi vài ký tự trong tên card khi đặt tên bộ đếm
        static string CounterName(string description)
        {
            return description.Replace('(', '[').Replace(')', ']').Replace('#', '_').Replace('/', '_').Replace('\\', '_');
        }
    }
}
