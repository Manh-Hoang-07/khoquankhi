using System;
using System.Net.Sockets;
using Advantech.Adam;
using Advantech.Common;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Integration.Io
{
    // CÙNG NỘI DUNG với STM_CanhBao (CMS-AIS_TT_ThietBi): Integration/IoModuleClient.cs (chỉ khác namespace). Sửa bên này thì chép sang bên kia.

    /// <summary>
    /// Thông số kết nối và địa chỉ Modbus của một bộ IO (một dòng tbl_io_modules). Không gắn với model cụ thể:
    /// đổi bộ IO khác chỉ cần khai báo lại các thông số này.
    /// </summary>
    public sealed class IoModuleSpec
    {
        public const string Tcp = "tcp", Serial = "serial";

        public int Id { get; set; }
        public string Name { get; set; }
        /// <summary>"tcp" (Modbus TCP) hoặc "serial" (Modbus RTU qua cổng COM).</summary>
        public string ConnectionType { get; set; } = Tcp;
        public string Ip { get; set; }
        public int Port { get; set; } = 502;
        /// <summary>Số cổng COM (3 = COM3).</summary>
        public int ComPort { get; set; }
        public int BaudRate { get; set; } = 9600;
        /// <summary>Địa chỉ thiết bị Modbus; 0 = mặc định của thư viện (ADAM-6000 qua mạng).</summary>
        public int UnitId { get; set; }
        /// <summary>Địa chỉ đầu vào đầu tiên (tính từ 1, như tài liệu ADAM: 00001).</summary>
        public int DiAddress { get; set; } = 1;
        public int DiCount { get; set; } = 6;
        /// <summary>1 = đọc coil (FC01, ADAM-6000); 2 = đọc discrete input (FC02).</summary>
        public int DiMode { get; set; } = 1;
        /// <summary>Địa chỉ đầu ra (relay / DO) đầu tiên (tính từ 1, ADAM-6060: 00017).</summary>
        public int DoAddress { get; set; } = 17;
        public int DoCount { get; set; } = 6;

        public bool IsSerial
        {
            get { return string.Equals(ConnectionType, Serial, StringComparison.OrdinalIgnoreCase); }
        }

        /// <summary>Địa chỉ kết nối để hiển thị / ghi log: "192.168.1.10:502" hoặc "COM3".</summary>
        public string Endpoint
        {
            get { return IsSerial ? "COM" + ComPort + (UnitId > 0 ? " #" + UnitId : "") : Ip + ":" + Port; }
        }

        /// <summary>Hai khai báo có cùng cách kết nối và địa chỉ (đổi thông số nào thì phải kết nối lại).</summary>
        public bool SameConnection(IoModuleSpec o)
        {
            return o != null && string.Equals(ConnectionType, o.ConnectionType, StringComparison.OrdinalIgnoreCase)
                && Ip == o.Ip && Port == o.Port && ComPort == o.ComPort && BaudRate == o.BaudRate && UnitId == o.UnitId
                && DiAddress == o.DiAddress && DiCount == o.DiCount && DiMode == o.DiMode && DoAddress == o.DoAddress && DoCount == o.DoCount;
        }

        public IoModuleSpec Clone()
        {
            return (IoModuleSpec)MemberwiseClone();
        }
    }

    /// <summary>
    /// Kết nối Modbus tới một bộ IO (thư viện Advantech.Adam): qua mạng (AdamSocket) hoặc cổng COM (AdamCom, Modbus RTU).
    /// Đọc các kênh đầu vào và bật / tắt từng kênh đầu ra theo địa chỉ khai báo. Không tự kết nối lại: lỗi thì Dispose và tạo mới.
    /// Các lời gọi được tuần tự hoá (dùng được từ nhiều luồng).
    /// </summary>
    public sealed class IoModuleClient : IDisposable
    {
        const int TimeoutMs = 1000;

        readonly IoModuleSpec spec;
        readonly object gate = new object();
        AdamSocket socket;
        AdamCom com;
        Modbus modbus;

        public IoModuleClient(IoModuleSpec spec)
        {
            if (spec == null) throw new ArgumentNullException("spec");
            this.spec = spec.Clone();
        }

        public IoModuleSpec Spec { get { return spec; } }

        public bool IsConnected
        {
            get { lock (gate) return modbus != null; }
        }

        /// <summary>Mở kết nối. false kèm thông báo lỗi nếu không được.</summary>
        public bool Connect(out string error)
        {
            lock (gate)
            {
                error = null;
                if (modbus != null) return true;
                try
                {
                    if (spec.IsSerial)
                    {
                        if (spec.ComPort < 1) { error = "Chưa chọn cổng COM."; return false; }
                        com = new AdamCom(spec.ComPort);
                        if (!com.OpenComPort()) { error = "Không mở được COM" + spec.ComPort + "."; CloseNoLock(); return false; }
                        com.SetComPortState(ToBaudrate(spec.BaudRate), Databits.Eight, Parity.None, Stopbits.One);
                        com.SetComPortTimeout(TimeoutMs, TimeoutMs, 0, TimeoutMs, 0);
                        modbus = com.Modbus(spec.UnitId > 0 ? spec.UnitId : 1);
                    }
                    else
                    {
                        if (string.IsNullOrWhiteSpace(spec.Ip)) { error = "Chưa nhập IP."; return false; }
                        socket = new AdamSocket();
                        socket.SetTimeout(TimeoutMs, TimeoutMs, TimeoutMs);
                        if (!socket.Connect(spec.Ip, ProtocolType.Tcp, spec.Port))
                        {
                            error = "Không kết nối Modbus " + spec.Endpoint + ".";
                            CloseNoLock();
                            return false;
                        }
                        modbus = spec.UnitId > 0 ? socket.Modbus(spec.UnitId) : socket.Modbus();
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    error = UserError.Text(ex);
                    CloseNoLock();
                    return false;
                }
            }
        }

        /// <summary>Đọc <see cref="IoModuleSpec.DiCount"/> kênh đầu vào. false nếu chưa kết nối hoặc đọc lỗi.</summary>
        public bool ReadInputs(out bool[] data)
        {
            lock (gate)
            {
                data = null;
                if (modbus == null || spec.DiCount < 1) return false;
                bool ok = spec.DiMode == 2
                    ? modbus.ReadInputStatus(spec.DiAddress, spec.DiCount, out data)
                    : modbus.ReadCoilStatus(spec.DiAddress, spec.DiCount, out data);
                return ok && data != null;
            }
        }

        /// <summary>Bật / tắt kênh đầu ra thứ <paramref name="channel"/> (0-based). false nếu chưa kết nối hoặc ghi lỗi.</summary>
        public bool SetOutput(int channel, bool on)
        {
            if (channel < 0 || channel >= Math.Max(1, spec.DoCount))
                throw new ArgumentOutOfRangeException("channel", "Kênh đầu ra " + channel + " không có trên bộ IO (" + spec.DoCount + " kênh).");
            lock (gate)
            {
                if (modbus == null) return false;
                return modbus.ForceSingleCoil(spec.DoAddress + channel, on);
            }
        }

        public void Dispose()
        {
            lock (gate) CloseNoLock();
        }

        void CloseNoLock()
        {
            modbus = null;
            if (socket != null) { try { socket.Disconnect(); } catch { } socket = null; }
            if (com != null) { try { com.CloseComPort(); } catch { } com = null; }
        }

        static Baudrate ToBaudrate(int baud)
        {
            foreach (Baudrate b in Enum.GetValues(typeof(Baudrate)))
                if ((int)b == baud) return b;
            return Baudrate.Baud_9600;
        }
    }
}
