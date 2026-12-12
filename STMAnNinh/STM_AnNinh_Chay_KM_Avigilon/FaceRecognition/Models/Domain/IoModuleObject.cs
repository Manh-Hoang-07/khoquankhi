using System;

namespace STM_AnNinh.Models.Domain
{
    /// <summary>Bộ IO (vd Adam-6060): khai báo riêng, tủ kỹ thuật chỉ tham chiếu.</summary>
    public class IoModuleObject
    {
        public IoModuleObject()
        {
            ID = -1;
            Name = "";
            IP = "";
            Port = 502;
            ModuleType = "";
            ChannelCount = 6;
            ConnectionType = "tcp";
            BaudRate = 9600;
            DiAddress = 1;
            DiMode = 1;
            DoAddress = 17;
            DoCount = 6;
        }

        public int ID { get; set; }
        public string Name { get; set; }
        public string IP { get; set; }
        public int Port { get; set; }
        public string ModuleType { get; set; }
        /// <summary>Số kênh đầu vào (điểm báo động của tủ chọn trong khoảng này).</summary>
        public int ChannelCount { get; set; }

        // Kết nối và địa chỉ Modbus (tổng quát, xem Integration.IoModuleSpec)
        /// <summary>"tcp" (IP + cổng) hoặc "serial" (cổng COM).</summary>
        public string ConnectionType { get; set; }
        public int ComPort { get; set; }
        public int BaudRate { get; set; }
        /// <summary>Địa chỉ thiết bị Modbus; 0 = mặc định.</summary>
        public int UnitId { get; set; }
        public int DiAddress { get; set; }
        /// <summary>1 = coil (FC01), 2 = discrete input (FC02).</summary>
        public int DiMode { get; set; }
        public int DoAddress { get; set; }
        public int DoCount { get; set; }

        public bool IsSerial
        {
            get { return string.Equals(ConnectionType, "serial", StringComparison.OrdinalIgnoreCase); }
        }

        /// <summary>Địa chỉ kết nối để hiển thị: IP hoặc COMx.</summary>
        public string Endpoint
        {
            get { return IsSerial ? "COM" + ComPort + (UnitId > 0 ? " #" + UnitId : "") : IP; }
        }

        public string DisplayName
        {
            get { return ToString(); }
        }

        public override string ToString()
        {
            return string.IsNullOrEmpty(Name) ? Endpoint : Name;
        }
    }
}
