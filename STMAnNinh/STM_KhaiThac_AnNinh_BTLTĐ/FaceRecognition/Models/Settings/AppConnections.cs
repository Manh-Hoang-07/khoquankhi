namespace STM_KhaiThac_AnNinh.Models.Settings
{
    /// <summary>
    /// configFile\connections.json: mọi kết nối của phần mềm. Mục nào null là chưa cấu hình.
    /// Tài khoản/mật khẩu lưu dạng mã hóa, sửa bằng phần mềm hoặc công cụ chứ không gõ tay:
    /// CSDL dùng CryptorEngine (form cấu hình PostgreSQL), Elasticsearch dùng AES (Tools\DatTaiKhoanElastic.ps1).
    /// </summary>
    public class AppConnections
    {
        /// <summary>CSDL chính (PostgreSQL).</summary>
        public DatabaseConnection Database { get; set; }
        /// <summary>CSDL ghi hình ViewPro/VMS: chỉ để tra file video khi bấm "Xem video".</summary>
        public DatabaseConnection VmsDatabase { get; set; }
        /// <summary>Elasticsearch (tra cứu biển số, khuôn mặt).</summary>
        public ElasticsearchConnection Elasticsearch { get; set; }

        /// <summary>IP máy chủ (tải ảnh, phân tích video...).</summary>
        public string MainServerIp { get; set; } = "127.0.0.1";
        /// <summary>IP máy xử lý khuôn mặt.</summary>
        public string FaceServerIp { get; set; } = "127.0.0.1";
    }

    public class DatabaseConnection
    {
        /// <summary>"host" hoặc "host:port".</summary>
        public string Server { get; set; } = "localhost";
        public string Database { get; set; } = "";
        public string UserNameEncrypted { get; set; } = "";
        public string PasswordEncrypted { get; set; } = "";
    }

    public class ElasticsearchConnection
    {
        /// <summary>Ví dụ http://192.168.1.10:9200</summary>
        public string Uri { get; set; } = "http://127.0.0.1:9200";
        public string UserEncrypted { get; set; } = "";
        public string PasswordEncrypted { get; set; } = "";
        /// <summary>Vân tay chứng chỉ khi dùng https (mã hóa như tài khoản); http thì để trống.</summary>
        public string CertificateFingerprintEncrypted { get; set; } = "";
    }
}
