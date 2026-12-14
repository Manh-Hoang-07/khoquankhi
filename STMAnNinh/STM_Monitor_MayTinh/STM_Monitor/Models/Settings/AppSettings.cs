using System;

namespace STM_Monitor.Models.Settings
{
    /// <summary>
    /// configFile\appsettings.json: thiết lập của phần mềm trên máy này.
    /// Chưa có file thì phần mềm tạo với giá trị mặc định; khóa thiếu trong file cũng lấy mặc định.
    /// </summary>
    public class AppSettings
    {
        /// <summary>Mật khẩu vào phần mềm, lưu như bản cũ.</summary>
        public string Password { get; set; } = "12345";
        /// <summary>Mật khẩu vạn năng, để trống là không dùng. Gõ tay dạng rõ, phần mềm tự mã hóa thành "dpapi:..." khi mở.</summary>
        public string MasterPassword { get; set; } = "";

        public ScheduleSettings Restart { get; set; } = new ScheduleSettings();
        public ElasticBackupSettings ElasticBackup { get; set; } = new ElasticBackupSettings();
        public SoftwareSettings Software1 { get; set; } = new SoftwareSettings();
        public SoftwareSettings Software2 { get; set; } = new SoftwareSettings();
        public SoftwareSettings Software3 { get; set; } = new SoftwareSettings();

        public long MonitorThreshold { get; set; } = 100000000;
        public int StartCountdown { get; set; } = 10;
        public bool CloseWhenNotResponding { get; set; } = true;
        public bool SyncCameraTime { get; set; }
        public ResolutionSettings Resolution { get; set; } = new ResolutionSettings();

        public CleanupSettings VideoCleanup1 { get; set; } = new CleanupSettings();
        public CleanupSettings VideoCleanup2 { get; set; } = new CleanupSettings();
        public CleanupSettings ImageCleanup1 { get; set; } = new CleanupSettings();
        public CleanupSettings ImageCleanup2 { get; set; } = new CleanupSettings();
        public CleanupSettings ImageCleanup3 { get; set; } = new CleanupSettings();
        public bool TrimElasticIndex { get; set; }

        public InfraredSettings Infrared { get; set; } = new InfraredSettings();
        public ComputerSettings Computer { get; set; } = new ComputerSettings();
    }

    /// <summary>Lịch theo ngày trong tuần, Days[0] là thứ Hai.</summary>
    public class ScheduleSettings
    {
        public bool Enabled { get; set; } = true;
        public bool[] Days { get; set; } = { true, true, true, true, true, true, true };
        public TimeSpan Time { get; set; }
    }

    public class ElasticBackupSettings : ScheduleSettings
    {
        public string SourceFolder { get; set; } = "";
        public string TargetFolder { get; set; } = "";
        public int KeepDays { get; set; } = 10;
    }

    public class SoftwareSettings
    {
        public string Name { get; set; } = "";
        public string Path { get; set; } = "";
        /// <summary>Tên ghi vào CSDL.</summary>
        public string DatabaseName { get; set; } = "";
        public bool CloseWhenHung { get; set; } = true;
        public bool StartWhenStopped { get; set; } = true;
    }

    public class ResolutionSettings
    {
        public bool Enabled { get; set; }
        public int Width { get; set; } = 1920;
        public int Height { get; set; } = 1080;
    }

    public class CleanupSettings
    {
        public bool Enabled { get; set; } = true;
        public string Folder { get; set; } = "";
        /// <summary>Dung lượng trống (GB) bắt đầu xóa, chỉ dùng cho thư mục ảnh.</summary>
        public int FreeGb { get; set; } = 50;
    }

    public class InfraredSettings
    {
        public bool Enabled { get; set; }
        public TimeSpan Start { get; set; }
        public TimeSpan Stop { get; set; }
    }

    public class ComputerSettings
    {
        public int Code { get; set; }
        public string Ip { get; set; } = "";
        public string Name { get; set; } = "";
        public bool MonitorCpuRam { get; set; }
        public bool MonitorSsd { get; set; }
        public bool MonitorDataDisk { get; set; }
        public bool MonitorNetwork { get; set; }
        public string NetworkCard { get; set; } = "";
    }
}
