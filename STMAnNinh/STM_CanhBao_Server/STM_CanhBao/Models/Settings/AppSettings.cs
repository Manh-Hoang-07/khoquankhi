namespace STM_CanhBao.Models.Settings
{
    /// <summary>
    /// configFile\appsettings.json: thiết lập của phần mềm trên máy này.
    /// Chưa có file thì phần mềm tạo với giá trị mặc định dưới đây; khóa thiếu trong file cũng lấy mặc định.
    /// </summary>
    public class AppSettings
    {
        /// <summary>Chu kỳ cập nhật dữ liệu (giây).</summary>
        public int RefreshSeconds { get; set; } = 3;
        public int RefreshRecordCount { get; set; } = 20;
        /// <summary>Báo cáo mở sẵn; 0 = không mở.</summary>
        public int DefaultReport { get; set; }
        public int ViolationLimit { get; set; } = 1;
        public string PlateDataFolder { get; set; } = "C:\\Database";
        public bool AutoLinkImageToProcessingMachine { get; set; }
        public int SearchSplitTime { get; set; } = 1;
        public int RecordsPerPage { get; set; } = 6;
        public string Locality { get; set; } = "";
        /// <summary>Máy chạy vai trò phần mềm server.</summary>
        public bool ServerMode { get; set; }
        /// <summary>Tự khởi động lại phần mềm định kỳ.</summary>
        public bool AutoRestart { get; set; }
        public bool PublishEventsToMqtt { get; set; }
        public MqttSettings Mqtt { get; set; } = new MqttSettings();
        public RememberLoginSettings RememberLogin { get; set; } = new RememberLoginSettings();
    }

    public class MqttSettings
    {
        public string Host { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 1883;
    }

    /// <summary>Ghi nhớ đăng nhập; mật khẩu mã hóa DPAPI theo tài khoản Windows.</summary>
    public class RememberLoginSettings
    {
        public bool Enabled { get; set; } = true;
        public string Login { get; set; } = "";
        public string PasswordProtected { get; set; } = "";
    }
}
