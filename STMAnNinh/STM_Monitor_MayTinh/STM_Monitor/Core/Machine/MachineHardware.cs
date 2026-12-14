using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using STM_Monitor.Core.Logging;

namespace STM_Monitor.Core.Machine
{
    /// <summary>Một dòng trạng thái ổ đĩa: ổ logic (C, D...) hoặc ổ cứng vật lý.</summary>
    public class DiskStatus
    {
        public const string Volume = "volume";
        public const string Physical = "physical";

        public string Kind;
        public string Name;          // "C:" hoặc tên model ổ cứng
        public double? TotalGb;
        public double? FreeGb;
        public string Health = "";   // good / warning / failed / predict_fail / unknown (chỉ ổ vật lý)
        public string Text;          // dòng hiển thị
        public bool Warning;
    }

    /// <summary>Đọc RAM, dung lượng mọi ổ đĩa và sức khỏe ổ cứng của máy này.</summary>
    public static class MachineHardware
    {
        const double GB = 1024d * 1024d * 1024d;
        const double LowFreeRatio = 0.099;                       // còn trống dưới 10% thì cảnh báo
        static readonly TimeSpan HealthInterval = TimeSpan.FromMinutes(5);   // truy vấn WMI chậm, không đọc mỗi chu kỳ

        static readonly object gate = new object();
        static readonly HashSet<string> seenVolumes = new HashSet<string>();
        static List<DiskStatus> physicalCache = new List<DiskStatus>();
        static DateTime physicalReadAt = DateTime.MinValue;

        #region RAM
        [StructLayout(LayoutKind.Sequential)]
        struct MemoryStatusEx
        {
            public uint Length;
            public uint MemoryLoad;
            public ulong TotalPhys, AvailPhys, TotalPageFile, AvailPageFile, TotalVirtual, AvailVirtual, AvailExtendedVirtual;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);

        /// <summary>RAM vật lý còn trống và tổng (GB). false nếu Windows không trả được.</summary>
        public static bool TryGetMemory(out double availableGb, out double totalGb)
        {
            var m = new MemoryStatusEx { Length = (uint)Marshal.SizeOf(typeof(MemoryStatusEx)) };
            bool ok = GlobalMemoryStatusEx(ref m);
            availableGb = ok ? m.AvailPhys / GB : 0;
            totalGb = ok ? m.TotalPhys / GB : 0;
            return ok && totalGb > 0;
        }
        #endregion

        #region Ổ logic
        /// <summary>
        /// Mọi ổ cứng cố định (bỏ USB flash, CD, ổ mạng). Ổ đã thấy từ lúc mở phần mềm mà nay biến mất cũng được báo.
        /// </summary>
        public static List<DiskStatus> GetVolumes(bool includeSystem, bool includeData)
        {
            string system = Path.GetPathRoot(Environment.SystemDirectory).TrimEnd('\\').ToUpper();
            Func<string, bool> wanted = n => n == system ? includeSystem : includeData;

            var list = new List<DiskStatus>();
            var found = new HashSet<string>();
            foreach (DriveInfo di in DriveInfo.GetDrives())
            {
                if (di.DriveType != DriveType.Fixed) continue;
                string name = di.Name.TrimEnd('\\').ToUpper();
                found.Add(name);
                if (!wanted(name)) continue;

                var d = new DiskStatus { Kind = DiskStatus.Volume, Name = name };
                try
                {
                    double total = di.TotalSize / GB, free = di.TotalFreeSpace / GB;
                    d.TotalGb = total;
                    d.FreeGb = free;
                    d.Warning = free < LowFreeRatio * total;
                    d.Text = name + " " + (total - free).ToString("N1") + "/" + total.ToString("N1") + " GB";   // đã dùng / tổng
                }
                catch (Exception)
                {
                    d.Warning = true;
                    d.Text = name + " không truy cập được";
                }
                list.Add(d);
            }

            lock (gate)
            {
                seenVolumes.UnionWith(found);
                foreach (string name in seenVolumes.Where(n => !found.Contains(n) && wanted(n)).OrderBy(n => n))
                    list.Add(new DiskStatus { Kind = DiskStatus.Volume, Name = name, Warning = true, Text = name + " không còn thấy ổ" });
            }
            return list;
        }
        #endregion

        #region Ổ vật lý
        /// <summary>Sức khỏe từng ổ cứng vật lý (đọc lại sau mỗi 5 phút).</summary>
        public static List<DiskStatus> GetPhysicalDisks()
        {
            lock (gate)
            {
                if (DateTime.Now - physicalReadAt < HealthInterval) return physicalCache;
                physicalReadAt = DateTime.Now;
                try
                {
                    physicalCache = ReadPhysicalDisks();
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.App, "Không đọc được trạng thái ổ cứng", ex);
                    physicalCache = new List<DiskStatus>
                    {
                        new DiskStatus { Kind = DiskStatus.Physical, Name = "", Health = "unknown", Text = "Ổ cứng: Không rõ (không đọc được)" }
                    };
                }
                return physicalCache;
            }
        }

        static List<DiskStatus> ReadPhysicalDisks()
        {
            Dictionary<int, List<string>> letters = ReadDriveLetters();
            HashSet<int> predicted = ReadPredictedFailures();

            var list = new SortedDictionary<int, DiskStatus>();
            foreach (ManagementObject o in Query(@"root\Microsoft\Windows\Storage", "SELECT DeviceId, FriendlyName, HealthStatus, BusType FROM MSFT_PhysicalDisk"))
            {
                int number;
                if (!int.TryParse(Convert.ToString(o["DeviceId"]), out number)) continue;
                if (Convert.ToInt32(o["BusType"]) == 7) continue;   // USB

                // HealthStatus: 0 tốt, 1 cảnh báo, 2 hỏng, còn lại không rõ
                int status = o["HealthStatus"] == null ? 5 : Convert.ToInt32(o["HealthStatus"]);
                string health = predicted.Contains(number) ? "predict_fail"
                    : status == 0 ? "good" : status == 1 ? "warning" : status == 2 ? "failed" : "unknown";
                string healthText = health == "predict_fail" ? "Sắp hỏng (SMART)"
                    : health == "good" ? "Tốt" : health == "warning" ? "Cảnh báo" : health == "failed" ? "Hỏng" : "Không rõ";

                string model = (Convert.ToString(o["FriendlyName"]) ?? "").Trim();
                List<string> drives;
                string on = letters.TryGetValue(number, out drives) ? " (" + string.Join(" ", drives) + ")" : "";

                list[number] = new DiskStatus
                {
                    Kind = DiskStatus.Physical,
                    Name = model,
                    Health = health,
                    Warning = health != "good" && health != "unknown",
                    Text = "Đĩa " + number + on + ": " + healthText + " - " + model
                };
            }
            return list.Values.ToList();
        }

        // ổ logic nằm trên đĩa vật lý nào; không đọc được thì chỉ thiếu phần "(C:)"
        static Dictionary<int, List<string>> ReadDriveLetters()
        {
            var map = new Dictionary<int, List<string>>();
            try
            {
                foreach (ManagementObject o in Query(@"root\Microsoft\Windows\Storage", "SELECT DiskNumber, DriveLetter FROM MSFT_Partition"))
                {
                    char letter = Convert.ToChar(o["DriveLetter"] ?? '\0');
                    if (!char.IsLetter(letter)) continue;
                    int number = Convert.ToInt32(o["DiskNumber"]);
                    if (!map.ContainsKey(number)) map[number] = new List<string>();
                    map[number].Add(char.ToUpper(letter) + ":");
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.App, "Không đọc được phân vùng ổ cứng", ex);
            }
            return map;
        }

        // cờ SMART "dự báo sắp hỏng": cần quyền quản trị, nhiều ổ NVMe/RAID không hỗ trợ (khi đó chỉ dựa vào HealthStatus)
        static HashSet<int> ReadPredictedFailures()
        {
            var result = new HashSet<int>();
            try
            {
                var failing = Query(@"root\wmi", "SELECT InstanceName, PredictFailure FROM MSStorageDriver_FailurePredictStatus")
                    .Where(o => Convert.ToBoolean(o["PredictFailure"]))
                    .Select(o => Convert.ToString(o["InstanceName"]))
                    .ToList();
                if (failing.Count == 0) return result;

                foreach (ManagementObject disk in Query(@"root\cimv2", "SELECT Index, PNPDeviceID FROM Win32_DiskDrive"))
                {
                    string pnp = Convert.ToString(disk["PNPDeviceID"]);
                    if (!string.IsNullOrEmpty(pnp) && failing.Any(n => n.StartsWith(pnp, StringComparison.OrdinalIgnoreCase)))
                        result.Add(Convert.ToInt32(disk["Index"]));
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Debug, LogModule.App, "Không đọc được cờ SMART", ex);
            }
            return result;
        }

        static List<ManagementObject> Query(string scope, string wql)
        {
            using (var searcher = new ManagementObjectSearcher(scope, wql))
                return searcher.Get().Cast<ManagementObject>().ToList();
        }
        #endregion
    }
}
