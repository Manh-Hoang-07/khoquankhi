using Newtonsoft.Json;

namespace STM_KhaiThac_AnNinh.Models.Settings
{
    /// <summary>
    /// %ProgramData%\STM\STM_AnNinh_KhaiThac\connections.json: mọi kết nối hạ tầng của phần mềm. Mục nào null là chưa cấu hình.
    /// Mật khẩu lưu dạng "dpapi:..." (mã hóa theo máy, chép file sang máy khác phải nhập lại); gõ tay dạng rõ cũng được,
    /// lần đọc đầu phần mềm tự mã hóa rồi ghi lại (Core/ConnectionStore.cs).
    /// </summary>
    public class AppConnections
    {
        public const int CurrentVersion = 1;

        public int Version { get; set; } = CurrentVersion;
        /// <summary>CSDL chính (PostgreSQL).</summary>
        public DatabaseEndpoint Database { get; set; }
        /// <summary>Máy ghi hình ViewPro/VMS: chỉ dùng khi bấm "Xem video".</summary>
        public VmsConnection Vms { get; set; }
        /// <summary>Elasticsearch (tra cứu biển số, khuôn mặt).</summary>
        public ElasticsearchConnection Elasticsearch { get; set; }
        /// <summary>Máy chủ ảnh (web ảnh sự kiện, ảnh khuôn mặt).</summary>
        public ServerEndpoint ImageServer { get; set; } = new ServerEndpoint { Port = 85 };
        /// <summary>Máy chủ sự kiện thời gian thực (MQTT); null = chưa cấu hình.</summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public MqttEndpoint Mqtt { get; set; }
        /// <summary>Key mã hóa các giá trị mật trong CSDL, bọc DPAPI (xem DbSecrets).</summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DataKey { get; set; }
    }

    /// <summary>Máy chủ MQTT. Tài khoản để trống = kết nối không đăng nhập; mật khẩu mã hóa DPAPI.</summary>
    public class MqttEndpoint
    {
        public string Host { get; set; } = "";
        public int Port { get; set; } = 1883;
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public bool UseTls { get; set; }
    }

    public class DatabaseEndpoint
    {
        public string Host { get; set; } = "localhost";
        public int Port { get; set; } = 5432;
        public string Name { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";

        // để null thì dùng mặc định của thư viện kết nối (không ghi ra file)
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? PoolMax { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? ConnectTimeoutSeconds { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? CommandTimeoutSeconds { get; set; }
    }

    public class VmsConnection
    {
        /// <summary>CSDL ghi hình (tra file video theo thời điểm sự kiện); null = đọc bảng ghi hình trong CSDL chính.</summary>
        public DatabaseEndpoint Database { get; set; }
        public VmsServer Server { get; set; } = new VmsServer();
    }

    public class VmsServer
    {
        /// <summary>Máy VMS dùng khi điểm giám sát không khai IP máy VMS.</summary>
        public string Host { get; set; } = "";
        /// <summary>Cổng API đăng nhập lấy token.</summary>
        public int ApiPort { get; set; } = 10243;
        /// <summary>Cổng tải file ghi hình.</summary>
        public int RecordPort { get; set; } = 10248;
        public string Username { get; set; } = "admin";
        public string Password { get; set; } = "";
    }

    public class ElasticsearchConnection
    {
        /// <summary>Ví dụ http://192.168.1.10:9200</summary>
        public string Uri { get; set; } = "http://127.0.0.1:9200";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        /// <summary>Vân tay chứng chỉ khi dùng https; http thì để trống.</summary>
        public string CertificateFingerprint { get; set; } = "";
    }

    public class ServerEndpoint
    {
        public string Host { get; set; } = "127.0.0.1";
        public int Port { get; set; }
    }

    #region cấu trúc cũ (chưa có "version"), chỉ dùng để chuyển sang cấu trúc mới

    public class LegacyConnections
    {
        public LegacyDatabase Database { get; set; }
        public LegacyDatabase VmsDatabase { get; set; }
        public LegacyElasticsearch Elasticsearch { get; set; }
        public string MainServerIp { get; set; } = "127.0.0.1";
        public string FaceServerIp { get; set; } = "127.0.0.1";
    }

    public class LegacyDatabase
    {
        /// <summary>"host" hoặc "host:port".</summary>
        public string Server { get; set; } = "localhost";
        public string Database { get; set; } = "";
        public string UserNameEncrypted { get; set; } = "";
        public string PasswordEncrypted { get; set; } = "";
    }

    public class LegacyElasticsearch
    {
        public string Uri { get; set; } = "http://127.0.0.1:9200";
        public string UserEncrypted { get; set; } = "";
        public string PasswordEncrypted { get; set; } = "";
        public string CertificateFingerprintEncrypted { get; set; } = "";
    }

    #endregion
}
