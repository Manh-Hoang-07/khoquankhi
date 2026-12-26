using System;

namespace STM_AnNinh.Models.Settings
{
    /// <summary>
    /// Relay bộ IO bật thiết bị cảnh báo (loa / còi) cho một loại cảnh báo (một dòng tbl_io_alert_relays, dùng chung toàn hệ thống):
    /// bộ IO nào (tbl_io_modules), kênh đầu ra thứ mấy (0-based) và kêu bao nhiêu giây.
    /// Loại cảnh báo: "face", "plate" hoặc mã sự kiện camera AI ("1".."7"). Loại không có dòng thì không gửi qua bộ IO.
    /// </summary>
    public class IoAlertRelay
    {
        public string AlertType { get; set; }
        public int IoModuleId { get; set; }
        public int OutputChannel { get; set; }
        public int Seconds { get; set; } = 10;

        /// <summary>Thời gian kêu được phép: 1 giây đến 10 phút.</summary>
        public int SecondsClamped
        {
            get { return Math.Max(1, Math.Min(600, Seconds)); }
        }
    }
}
