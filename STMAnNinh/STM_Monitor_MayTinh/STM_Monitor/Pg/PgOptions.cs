using System;
using Npgsql;

namespace Pg
{
    /// <summary>Cấu hình kết nối PostgreSQL. Gán thẳng <see cref="ConnectionString"/> nếu có sẵn, hoặc điền các thuộc tính còn lại.</summary>
    public class PgOptions
    {
        /// <summary>"host" hoặc "host:port".</summary>
        public string Host { get; set; } = "localhost";
        public int Port { get; set; } = 5432;
        public string Database { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public int MaxPoolSize { get; set; } = 50;
        public int ConnectTimeoutSeconds { get; set; } = 15;
        public int CommandTimeoutSeconds { get; set; } = 60;
        /// <summary>Hiện trong pg_stat_activity.</summary>
        public string ApplicationName { get; set; }

        /// <summary>Nếu khác rỗng thì dùng nguyên chuỗi này (bỏ qua các thuộc tính trên).</summary>
        public string ConnectionString { get; set; }

        public string Build()
        {
            if (!string.IsNullOrWhiteSpace(ConnectionString)) return ConnectionString;

            string host = string.IsNullOrWhiteSpace(Host) ? "localhost" : Host.Trim();
            int port = Port;
            // "host:port" (chỉ khi có đúng một dấu ':' và phần sau là số; IPv6 giữ nguyên)
            int i = host.LastIndexOf(':');
            int p;
            if (i > 0 && i < host.Length - 1 && host.IndexOf(':') == i && int.TryParse(host.Substring(i + 1), out p))
            {
                port = p;
                host = host.Substring(0, i);
            }

            return new NpgsqlConnectionStringBuilder
            {
                Host = host,
                Port = port,
                Database = Database,
                Username = Username,
                Password = Password,
                Pooling = true,
                MaxPoolSize = MaxPoolSize,
                Timeout = ConnectTimeoutSeconds,
                CommandTimeout = CommandTimeoutSeconds,
                ApplicationName = ApplicationName ?? "STM",
                KeepAlive = 30,
            }.ConnectionString;
        }
    }
}
