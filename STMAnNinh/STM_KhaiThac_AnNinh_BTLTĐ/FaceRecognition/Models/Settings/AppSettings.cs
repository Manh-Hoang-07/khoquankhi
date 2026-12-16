using STM_KhaiThac_AnNinh.Models.Users;

namespace STM_KhaiThac_AnNinh.Models.Settings
{
    /// <summary>
    /// configFile\appsettings.json: thiết lập của phần mềm trên máy này.
    /// Chưa có file thì phần mềm tạo với giá trị mặc định dưới đây; khóa thiếu trong file cũng lấy mặc định.
    /// </summary>
    public class AppSettings
    {
        /// <summary>Mức log: Verbose, Debug, Information, Warning, Error, Fatal.</summary>
        public string LogLevel { get; set; } = "Information";
        /// <summary>Ngôn ngữ giao diện: vi hoặc en-US.</summary>
        public string Language { get; set; } = "vi";
        /// <summary>Số giây đếm ngược trước khi mở phần mềm (0 = không đếm).</summary>
        public int StartupDelaySeconds { get; set; } = 20;
        /// <summary>Thư mục lưu ảnh.</summary>
        public string ImageFolder { get; set; } = "DuLieuAnh";

        public bool LockMaxMinProgram { get; set; } = true;
        public bool RestartAtMidnight { get; set; } = true;
        /// <summary>Chu kỳ nhận dạng khuôn mặt (timerNDKM cũ); 0 = dùng 300.</summary>
        public int FaceRecognitionTimer { get; set; } = 300;
        public bool MultiFaceRecognition { get; set; }

        public JsonLuaChonCamera CameraSelection { get; set; } = new JsonLuaChonCamera();
        public JsonLuaChonIODevice IoDeviceSelection { get; set; } = new JsonLuaChonIODevice();

        public bool UseIo { get; set; }
        public bool UseSms { get; set; }
        public bool UseEmail { get; set; }

        /// <summary>0 không xóa, 1 xóa theo số ngày, 2 xóa khi đầy ổ.</summary>
        public int DataDeleteMode { get; set; }
        /// <summary>Số ngày giữ dữ liệu (tối thiểu 6).</summary>
        public int AutoDeleteDays { get; set; } = 10;
        /// <summary>Dung lượng trống (GB) bắt đầu xóa.</summary>
        public int DiskFullDeleteGb { get; set; } = 5;
        public int DoorHoldSeconds { get; set; } = 1;

        public FaceApiSettings FaceApi { get; set; } = new FaceApiSettings();
        public string VlcPath { get; set; } = "C:\\Program Files (x86)\\VideoLAN\\VLC\\vlc.exe";
        /// <summary>Loại bản đồ: offline hoặc google. Trống (file cũ): offline nếu đã có MapServerUrl, ngược lại google.</summary>
        public string MapProvider { get; set; } = "";
        public string GoogleMapsApiKey { get; set; } = "";
        /// <summary>Máy chủ bản đồ trong mạng LAN, dùng khi MapProvider = offline.</summary>
        public string MapServerUrl { get; set; } = "";
        /// <summary>Máy nội bộ CATP (tải ảnh qua máy Thủ Đức).</summary>
        public bool IsCatpInternalMachine { get; set; }

        /// <summary>Chỉ để đọc file cũ: tài khoản máy VMS nay nằm ở connections.json (vms.server).</summary>
        [Newtonsoft.Json.JsonProperty(NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore)]
        public VmsAccountSettings Vms { get; set; }
        public RememberLoginSettings RememberLogin { get; set; } = new RememberLoginSettings();
    }

    public class FaceApiSettings
    {
        public string Ip { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 88;
        public string Key { get; set; } = "";
    }

    /// <summary>
    /// Tài khoản VMS lấy token xem lại video. Mật khẩu lưu mã hóa DPAPI (PasswordProtected).
    /// Có thể gõ mật khẩu rõ vào Password: lần chạy sau phần mềm mã hóa lại và xóa bản rõ.
    /// </summary>
    public class VmsAccountSettings
    {
        public string User { get; set; } = "admin";
        public string PasswordProtected { get; set; } = "";
        public string Password { get; set; } = "";
    }

    /// <summary>Ghi nhớ đăng nhập; mật khẩu mã hóa DPAPI theo tài khoản Windows.</summary>
    public class RememberLoginSettings
    {
        public bool Enabled { get; set; }
        public string Login { get; set; } = "";
        public string PasswordProtected { get; set; } = "";
    }
}
