namespace STM_AnNinh.Models.Settings
{
    /// <summary>
    /// configFile\appsettings.json: thiết lập của phần mềm trên máy này.
    /// File chỉ giữ những gì không có trong CSDL: "ghi nhớ đăng nhập" và mục "machine". Các thuộc tính còn lại của lớp này
    /// lưu trong CSDL theo máy xử lý; chỉ đọc từ appsettings.json để chép lên CSDL.
    /// </summary>
    public class AppSettings
    {
        /// <summary>Số request HTTP AI tối đa đồng thời cho mỗi địa chỉ host và port.</summary>
        public int AiMaxRequestsPerServer { get; set; } = 32;

        /// <summary>Đường dẫn vlc.exe (sửa ở Tùy chọn &gt; Thiết lập chung); để trống thì tự tìm trong Program Files.</summary>
        public string VlcPath { get; set; } = "";

        /// <summary>Chu kỳ nhận dạng khuôn mặt (timerNDKM cũ); 0 = dùng 500.</summary>
        public int FaceRecognitionTimer { get; set; } = 500;
        public bool MultiFaceRecognition { get; set; } = true;
        public bool ShowPopup { get; set; } = true;
        public bool PlaySound { get; set; } = true;
        public bool FormattedAlert { get; set; } = true;

        /// <summary>0 không xóa, 1 xóa theo số ngày, 2 xóa khi đầy ổ.</summary>
        public int DataDeleteMode { get; set; }
        /// <summary>Số ngày giữ dữ liệu (tối thiểu 6).</summary>
        public int AutoDeleteDays { get; set; } = 10;
        /// <summary>Dung lượng trống (GB) bắt đầu xóa.</summary>
        public int DiskFullDeleteGb { get; set; } = 5;
        public int DoorHoldSeconds { get; set; } = 1;
        public int ProcessedFacesShown { get; set; } = 100;
        public int AlertFacesShown { get; set; } = 100;
        public int MaskServicePort { get; set; } = 88;
        public string ComputerIp { get; set; } = "127.0.0.1";
        public bool UsePreciseTimer { get; set; }

        public ApiEndpointSettings FaceApi { get; set; } = new ApiEndpointSettings(88);
        public ApiEndpointSettings FaceEmotionApi { get; set; } = new ApiEndpointSettings(89);
        public ApiEndpointSettings HeadApi { get; set; } = new ApiEndpointSettings(88);
        public ApiEndpointSettings WeaponApi { get; set; } = new ApiEndpointSettings(88);
        /// <summary>Máy chủ SigLIP xác nhận lại khói cháy.</summary>
        public ApiEndpointSettings SigLIPApi { get; set; } = new ApiEndpointSettings(8010);
        public int SigLIPTimeoutMs { get; set; } = 2000;
        public ApiEndpointSettings FightApi { get; set; } = new ApiEndpointSettings(89);
        public ApiEndpointSettings PoseApi { get; set; } = new ApiEndpointSettings(89);
        public ApiEndpointSettings PlateApi { get; set; } = new ApiEndpointSettings(88);

        public RememberLoginSettings RememberLogin { get; set; } = new RememberLoginSettings();
        public PanelLayoutSettings Layout { get; set; } = new PanelLayoutSettings();
    }

    public class ApiEndpointSettings
    {
        public ApiEndpointSettings() { }
        public ApiEndpointSettings(int port) { Port = port; }

        public string Ip { get; set; } = "127.0.0.1";
        public int Port { get; set; }
        public string Key { get; set; } = "";
        public string Path { get; set; } = "";
    }

    /// <summary>Ghi nhớ đăng nhập; mật khẩu mã hóa DPAPI theo tài khoản Windows.</summary>
    public class RememberLoginSettings
    {
        public bool Enabled { get; set; }
        public string Login { get; set; } = "";
        public string PasswordProtected { get; set; } = "";
    }

    /// <summary>Tỉ lệ (%) các khung trên màn hình chính.</summary>
    public class PanelLayoutSettings
    {
        public double CameraPanel { get; set; } = 26.43;
        public double ObjectPanel { get; set; } = 20.11;
        public double FacePanel { get; set; } = 30;
        public double PlatePanel { get; set; } = 30;
    }
}
