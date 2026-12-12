using System;

namespace STM_AnNinh.Models.Settings
{
    /// <summary>
    /// Relay bật loa / còi cho một loại cảnh báo (một dòng tbl_speaker_relays, dùng chung toàn hệ thống):
    /// bộ IO nào (tbl_io_modules), kênh đầu ra thứ mấy (0-based) và kêu bao nhiêu giây.
    /// Loại cảnh báo: "face", "plate" hoặc mã sự kiện camera AI ("1".."7"). Loại không có dòng thì không bật loa.
    /// </summary>
    public class SpeakerRelay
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
