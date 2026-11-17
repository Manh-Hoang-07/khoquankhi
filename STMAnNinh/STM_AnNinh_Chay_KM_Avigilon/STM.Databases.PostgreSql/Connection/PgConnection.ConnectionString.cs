using System;
using System.Reflection;
using Npgsql;

namespace STM.Databases.PostgreSql
{
    public partial class PgConnection
    {
        private readonly object _cfgLock = new object();
        private string _connectionString;      // chuỗi do người dùng gán trực tiếp
        private string _builtConnectionString; // chuỗi tự ghép từ các thuộc tính
        private string _builtKey;              // khóa nhận biết thuộc tính đã đổi để ghép lại

        public string ServerName { get; set; }
        public string DatabaseName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public int Port { get; set; } = 5432;

        public int MaxPoolSize { get; set; } = 50;
        public int ConnectTimeoutSeconds { get; set; } = 15;
        public int CommandTimeoutSeconds { get; set; } = 60;

        /// <summary>Tên ứng dụng hiện trong pg_stat_activity. Mặc định là tên assembly đang chạy.</summary>
        public string ApplicationName { get; set; } = GetDefaultApplicationName();

        public string ConnectionString
        {
            get { return BuildConnectionString(); }
            set
            {
                lock (_cfgLock)
                {
                    _connectionString = string.IsNullOrWhiteSpace(value) ? null : value;
                    ResetIdentifiers();
                }
            }
        }

        /// <summary>Chuỗi gán trực tiếp nếu có, ngược lại ghép từ ServerName/Port/... (ghép lại khi các thuộc tính đổi).</summary>
        private string BuildConnectionString()
        {
            lock (_cfgLock)
            {
                if (_connectionString != null) return _connectionString;

                string host = ServerName ?? "localhost";
                int port = Port;
                SplitHostPort(ref host, ref port);

                string key = string.Join("|", host, port, DatabaseName, UserName, Password,
                    MaxPoolSize, ConnectTimeoutSeconds, CommandTimeoutSeconds, ApplicationName);

                if (_builtConnectionString == null || key != _builtKey)
                {
                    ResetIdentifiers(); // đổi server/database thì phải đọc lại danh sách bảng/cột
                    _builtConnectionString = new NpgsqlConnectionStringBuilder
                    {
                        Host = host,
                        Port = port,
                        Database = DatabaseName,
                        Username = UserName,
                        Password = Password,
                        Pooling = true,
                        MaxPoolSize = MaxPoolSize,
                        Timeout = ConnectTimeoutSeconds,
                        CommandTimeout = CommandTimeoutSeconds,
                        ApplicationName = ApplicationName,
                        KeepAlive = 30,
                    }.ConnectionString;
                    _builtKey = key;
                }
                return _builtConnectionString;
            }
        }

        /// <summary>Tách "host:port" thành host và port (chỉ khi có đúng một dấu ':' và phần sau là số; IPv6 giữ nguyên).</summary>
        private static void SplitHostPort(ref string host, ref int port)
        {
            int idx = host.LastIndexOf(':');
            if (idx > 0 && idx < host.Length - 1 && host.IndexOf(':') == idx && int.TryParse(host.Substring(idx + 1), out int p))
            {
                port = p;
                host = host.Substring(0, idx);
            }
        }

        private static string GetDefaultApplicationName()
        {
            try
            {
                var asm = Assembly.GetEntryAssembly();
                return asm != null ? asm.GetName().Name : "STM.Databases.PostgreSql";
            }
            catch
            {
                return "STM.Databases.PostgreSql";
            }
        }
    }
}
