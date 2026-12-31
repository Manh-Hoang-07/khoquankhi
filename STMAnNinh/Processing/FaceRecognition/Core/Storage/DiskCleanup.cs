using System;
using System.Threading;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.ServiceProcess;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using AForge.Vision.Motion;
using Nest;
using Newtonsoft.Json;
using Pg;
using Serilog;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Services;
using STM_AnNinh.Data.Connection;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Models.Users;
using STM_AnNinh.Models.Settings;
using STM.Shared.Security;

namespace STM_AnNinh.Core.Storage
{
    /// <summary>
    /// Các thư mục lưu ảnh của máy xử lý này: thư mục mặc định (appsettings.json) và các thư mục thêm ở Tùy chọn → Lưu trữ
    /// (tbl_machine_settings, khóa storageFolders). Camera chọn một trong số đó, khóa storageFolder trong cấu hình camera.
    /// </summary>
    public static class StorageFolders
    {
        const char Separator = '|';

        public static string Normalize(string folder)
        {
            string full = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, folder ?? ""));
            return full.Length > 3 ? full.TrimEnd('\\', '/') : full;
        }

        public static bool Same(string a, string b)
        {
            return string.Equals(Normalize(a), Normalize(b), StringComparison.OrdinalIgnoreCase);
        }

        public static List<string> Parse(string value)
        {
            return (value ?? "").Split(new[] { Separator }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim()).Where(p => p != "").ToList();
        }

        public static string Join(IEnumerable<string> folders)
        {
            return string.Join(Separator.ToString(), folders);
        }

        /// <summary>Đường dẫn UNC (\\máy\share\...) thay vì ổ local. Rỗng / không phải đường dẫn đầy đủ thì false.</summary>
        public static bool LaDuongDanMang(string folder)
        {
            try
            {
                string root = Path.GetPathRoot(Normalize(folder));
                return !string.IsNullOrEmpty(root) && root.StartsWith(@"\\", StringComparison.Ordinal);
            }
            catch { return false; }
        }

        /// <summary>Có bất kỳ thư mục nào trong danh sách là đường dẫn mạng không.</summary>
        public static bool CoThuMucMang(IEnumerable<string> folders)
        {
            return folders != null && folders.Any(LaDuongDanMang);
        }

        /// <summary>
        /// Thư mục nằm <em>bên trong</em> một share: UNC phải sâu hơn \\máy\share, ổ local phải sâu hơn X:\.
        /// Chọn đúng gốc share hoặc cả ổ đĩa thì bị chặn để tránh xóa/đổi cấu hình ngoài ý muốn.
        /// <paramref name="chonGocShareDuoc"/> cho phép chọn đúng gốc share (\\máy\share) khi dùng
        /// thư mục gốc của share làm thư mục lưu mặc định, thay vì bắt phải thêm một cấp con.
        /// </summary>
        public static bool LaThuMucTrongShare(string folder, bool chonGocShareDuoc = false)
        {
            if (string.IsNullOrWhiteSpace(folder)) return false;
            try
            {
                string full = Normalize(folder);
                string root = Path.GetPathRoot(full);
                if (string.IsNullOrEmpty(root)) return false;
                if (root.StartsWith(@"\\", StringComparison.Ordinal))
                {
                    // \\máy\share: GetPathRoot trả về chính \\máy\share, nên chọn đúng gốc
                    // share thì full == root (rest rỗng). Cho phép khi chonGocShareDuoc,
                    // ngược lại phải sâu hơn một cấp nữa (rest có dấu \) sau share.
                    string rest = full.Substring(root.Length);
                    return chonGocShareDuoc ? string.IsNullOrEmpty(rest)
                                            : rest.Length > 0 && rest.Contains("\\");
                }
                return full.Length > root.Length;
            }
            catch { return false; }
        }

        /// <summary>Tách \\192.168.1.20\DuLieuAnh\Cam1 → may = 192.168.1.20, share = DuLieuAnh. Đường dẫn không phải UNC thì trả false.</summary>
        public static bool ChiaUNC(string folder, out string may, out string share)
        {
            may = ""; share = "";
            if (string.IsNullOrWhiteSpace(folder)) return false;
            try
            {
                string full = Normalize(folder);
                if (!full.StartsWith(@"\\", StringComparison.Ordinal)) return false;
                string[] parts = full.TrimStart('\\').Split(new[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2) return false;
                may = parts[0];
                share = parts[1];
                return true;
            }
            catch { return false; }
        }

        /// <summary>Tên máy của đường dẫn UNC (\\IP\Share → IP); rỗng nếu không phải UNC.</summary>
        public static string MayCua(string folder)
        {
            string may, share;
            return ChiaUNC(folder, out may, out share) ? may : "";
        }

        /// <summary>Thử tạo thư mục rồi ghi + đọc lại + xóa một file probe. Trả về lỗi rõ ràng; null = ghi được.</summary>
        public static string KiemTraGhiDuoc(string folder, bool chonGocShareDuoc = false)
        {
            if (!LaThuMucTrongShare(folder, chonGocShareDuoc))
                return "Thư mục phải nằm trong một share (ví dụ \\\\MáyLưu\\Share\\DuLieuAnh) hoặc trong một ổ đĩa.";
            try
            {
                Directory.CreateDirectory(folder);
                string probe = Path.Combine(folder, ".stm_write_test_" + Guid.NewGuid().ToString("N") + ".tmp");
                try
                {
                    File.WriteAllText(probe, "ok");
                    if (File.ReadAllText(probe) != "ok") return "Ghi được nhưng đọc lại nội dung không khớp.";
                }
                finally
                {
                    try { if (File.Exists(probe)) File.Delete(probe); } catch { }
                }
                return null;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>Thư mục mặc định đứng đầu, sau đó là các thư mục thêm; không trùng.</summary>
        public static List<string> All()
        {
            var all = new List<string> { Configuration.imageFolder };
            foreach (string folder in Parse(AppState.configs.storageFolders))
                if (!all.Any(f => Same(f, folder)))
                    all.Add(folder);
            return all;
        }

        /// <summary>Thư mục camera đã chọn; rỗng là theo mặc định. cameraSettings là JSON cấu hình camera (Camera.GPS).</summary>
        public static string SelectedBy(string cameraSettings)
        {
            if (string.IsNullOrWhiteSpace(cameraSettings)) return "";
            try
            {
                var token = Newtonsoft.Json.Linq.JObject.Parse(cameraSettings)["storageFolder"];
                return token == null ? "" : ((string)token ?? "");
            }
            catch (JsonException)
            {
                return "";
            }
        }

        static readonly Dictionary<string, DateTime> lastWarning = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Thư mục gốc để lưu ảnh lúc này. Thư mục đã chọn không còn trong danh sách hoặc ổ đang mất thì trả về mặc định.</summary>
        public static string Resolve(string selected)
        {
            if (string.IsNullOrWhiteSpace(selected))
            {
                if (LaDuongDanMang(Configuration.imageFolder))
                {
                    string loiMang = UncCredentials.DamBaoKetNoi(Configuration.imageFolder);
                    if (loiMang == null)
                    {
                        Directory.CreateDirectory(Configuration.imageFolder);
                        return Configuration.imageFolder;
                    }
                    // UNC không tới được (tài khoản/sai mật khẩu/share chưa mở) thì rơi về thư mục local
                    // mặc định: nếu vẫn trả UNC, CreateImageFolder trả "" và tên file thành "\xxx.jpg",
                    // ghi thẳng vào gốc ổ đĩa hoặc lỗi. Thư mục local phải nằm trong một ổ thật.
                    string local = ThuMucMacDinhLocal();
                    if (local != null && !Same(local, Configuration.imageFolder))
                    {
                        Warn(Configuration.imageFolder, "Không kết nối được thư mục mạng mặc định, đang lưu tạm vào " + local + ": " + loiMang, null);
                        return local;
                    }
                    Warn(Configuration.imageFolder, "Không kết nối được thư mục mạng mặc định: " + loiMang, null);
                }
                return Configuration.imageFolder;
            }
            try
            {
                string folder = All().FirstOrDefault(f => Same(f, selected));
                if (folder != null)
                {
                    string loiMang = UncCredentials.DamBaoKetNoi(folder);
                    if (loiMang == null)
                    {
                        Directory.CreateDirectory(folder);
                        return folder;
                    }
                    // Thư mục mạng đã chọn không tới được mà thư mục mặc định cũng là UNC không tới được
                    // thì rơi về thư mục local, tránh CreateImageFolder trả "" (tên file "\xxx.jpg").
                    string local = LaDuongDanMang(Configuration.imageFolder) && UncCredentials.DamBaoKetNoi(Configuration.imageFolder) != null
                        ? ThuMucMacDinhLocal() : null;
                    if (local != null)
                    {
                        Warn(selected, "Không kết nối được thư mục mạng, đang lưu tạm vào " + local + ": " + loiMang, null);
                        return local;
                    }
                    Warn(selected, "Không kết nối được thư mục mạng, đang lưu vào thư mục mặc định: " + loiMang, null);
                }
                Warn(selected, "Thư mục lưu của camera không còn trong danh sách, đang lưu vào thư mục mặc định", null);
            }
            catch (Exception ex)
            {
                Warn(selected, "Không dùng được thư mục lưu của camera, đang lưu tạm vào thư mục mặc định", ex);
            }
            return Configuration.imageFolder;
        }

        /// <summary>
        /// Thư mục local mặc định để ghi tạm khi thư mục mạng mặc định không tới được:
        /// <c>D:\DuLieuAnh</c> nếu ổ D: có, ngược lại thư mục dữ liệu của chương trình.
        /// Null khi không có nơi local nào dùng được.
        /// </summary>
        static string ThuMucMacDinhLocal()
        {
            try
            {
                string d = @"D:\DuLieuAnh";
                if (Directory.Exists(@"D:\") && Directory.GetParent(d).FullName == @"D:\")
                    return d;
            }
            catch { }
            try
            {
                string fallback = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DuLieuAnh");
                return Directory.Exists(Path.GetPathRoot(fallback)) ? fallback : null;
            }
            catch { return null; }
        }

        // gọi ở mỗi lần chụp nên chỉ ghi log 10 phút một lần cho mỗi thư mục
        static void Warn(string folder, string message, Exception ex)
        {
            lock (lastWarning)
            {
                DateTime last;
                if (lastWarning.TryGetValue(folder, out last) && DateTime.UtcNow - last < TimeSpan.FromMinutes(10)) return;
                lastWarning[folder] = DateTime.UtcNow;
            }
            AppLog.Add(LogType.Warning, LogModule.Storage, message, ex, new { folder });
        }
    }

    public static class DiskCleanup
    {
        /// <summary>Gốc ổ đĩa chứa thư mục (vd D:\). Đường dẫn tương đối tính từ thư mục phần mềm.</summary>
        public static string DriveRootOf(string folder)
        {
            return Path.GetPathRoot(Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, folder ?? "")));
        }

        /// <summary>Các thư mục ngày (yyyy_Thang_MM\dd_MM_yyyy) trong root có ngày &lt;= deleteTo. Thư mục tên khác dạng không bao giờ được trả về.</summary>
        public static List<string> FindExpiredDayFolders(string root, DateTime deleteTo)
        {
            var expired = new List<string>();
            if (string.IsNullOrEmpty(root) || !Directory.Exists(root)) return expired;

            foreach (string month in Directory.GetDirectories(root))
            {
                if (!Regex.IsMatch(Path.GetFileName(month), @"^\d{4}_Thang_\d{1,2}$")) continue;
                string[] days = Directory.GetDirectories(month);
                foreach (string day in days)
                {
                    DateTime date;
                    if (DateTime.TryParseExact(Path.GetFileName(day), "dd_MM_yyyy", System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out date) && date <= deleteTo.Date)
                        expired.Add(day);
                }
                // tháng cũ đã xóa hết ngày ở các lượt trước: bỏ luôn thư mục rỗng
                if (days.Length == 0 && Directory.GetLastWriteTime(month) < deleteTo)
                {
                    try { Directory.Delete(month); } catch (IOException) { } catch (UnauthorizedAccessException) { }
                }
            }
            return expired;
        }

        public static bool CheckDungLuongFreeOCung(string tenOCung, ref double freespace)
        {
            try
            {
                DriveInfo di = new DriveInfo(tenOCung);

                if (di.IsReady)
                {
                    freespace = di.TotalFreeSpace / 1024.00 / 1024.00 / 1024.00; //don vi Gb
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch { return false; }
        }
        public static bool CheckDungLuongFullOCung(string tenOCung, ref double fullspace)
        {
            try
            {
                if (StorageFolders.LaDuongDanMang(tenOCung)) return false;
                if (!string.IsNullOrEmpty(tenOCung) && tenOCung.Length > 3)
                {
                    string root = Path.GetPathRoot(tenOCung);
                    if (!string.IsNullOrEmpty(root) && !root.StartsWith(@"\\", StringComparison.Ordinal))
                        tenOCung = root;
                    else return false;
                }
                DriveInfo di = new DriveInfo(tenOCung);

                if (di.IsReady)
                {
                    fullspace = di.TotalSize / 1024.00 / 1024.00 / 1024.00; //don vi Gb
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch { return false; }
        }

        /// <summary>Nhóm các thư mục lưu theo ổ chứa chúng.</summary>
        public static Dictionary<string, List<string>> GroupByDrive(IEnumerable<string> folders)
        {
            var byDrive = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            foreach (string folder in folders)
            {
                string drive = DriveRootOf(folder);
                List<string> list;
                if (!byDrive.TryGetValue(drive, out list)) byDrive[drive] = list = new List<string>();
                list.Add(folder);
            }
            return byDrive;
        }

        /// <summary>Xét riêng từng ổ: ổ nào còn trống dưới ngưỡng thì xóa dữ liệu cũ nhất trong các thư mục lưu trên ổ đó.</summary>
        public static void DeleteOldestOnFullDrives(int limitGb)
        {
            // Có thư mục mạng thì không xóa theo dung lượng: DriveInfo không đọc được UNC.
            // Lớp chặn cuối, kể cả khi CheDoXoaDuLieu bị set lại từ nguồn khác.
            var folders = StorageFolders.All();
            if (StorageFolders.CoThuMucMang(folders))
            {
                AppLog.Add(LogType.Warning, LogModule.Storage, "Bỏ qua xóa theo dung lượng vì có thư mục lưu qua mạng.");
                return;
            }
            foreach (var drive in GroupByDrive(folders))
            {
                double free = 0;
                if (CheckDungLuongFreeOCung(drive.Key, ref free) && free <= limitGb)
                    xoaFileTheoDungLuong(false, drive.Value);
            }
        }

        public static void xoaFileTheoDungLuong(bool isHienMessageBox, List<string> roots)
        {
            try
            {
                //lay tat ca thu muc yyyy_Thang_MM cua cac thu muc luu tren o nay
                string[] folders = roots.Where(Directory.Exists)
                    .SelectMany(root => System.IO.Directory.GetDirectories(root, "*", System.IO.SearchOption.TopDirectoryOnly)).ToArray();
                //lay thu muc dau tien
                if (folders.Length > 0)
                {
                    //chỉ lọc lấy thu muc yyyy_Thang_MM
                    List<string> foldersList = new List<string>();
                    for (int i = 0; i < folders.Length; i++) //2016_Thang_10
                    {
                        if (folders[i] != null && folders[i].Contains("\\") && folders[i].Contains("_Thang_") && folders[i].Substring(folders[i].LastIndexOf("\\") + 1).Length > 11)
                            foldersList.Add(folders[i]);
                    }
                    if (foldersList != null && foldersList.Count > 0)
                    {
                        string folderCuNhat = foldersList[0];
                        string folderCuNhatTen = folderCuNhat.Substring(folderCuNhat.LastIndexOf("\\") + 1);
                        int nam = Int16.MaxValue;
                        int thang = Int16.MaxValue;
                        int.TryParse(folderCuNhatTen.Substring(0, folderCuNhatTen.IndexOf('_')), out nam);
                        int.TryParse(folderCuNhatTen.Substring(folderCuNhatTen.LastIndexOf('_') + 1), out thang);
                        if (foldersList.Count > 1)
                        {
                            for (int i = 1; i < foldersList.Count; i++)
                            {
                                string folderSoSanh = foldersList[i];
                                string folderSoSanhTen = folderSoSanh.Substring(folderSoSanh.LastIndexOf("\\") + 1);

                                int namSoSanh = Int16.MaxValue;
                                int thangSoSanh = Int16.MaxValue;
                                int.TryParse(folderSoSanhTen.Substring(0, folderSoSanhTen.IndexOf('_')), out namSoSanh);
                                int.TryParse(folderSoSanhTen.Substring(folderSoSanhTen.LastIndexOf('_') + 1), out thangSoSanh);
                                if (namSoSanh < nam)
                                {
                                    folderCuNhat = folderSoSanh;
                                    nam = namSoSanh;
                                    thang = thangSoSanh;
                                }
                                else if (namSoSanh == nam)
                                {
                                    if (thangSoSanh < thang)
                                    {
                                        nam = namSoSanh;
                                        thang = thangSoSanh;
                                        folderCuNhat = folderSoSanh;
                                    }
                                    else if (thangSoSanh == thang)
                                    {
                                        //xu ly truong hop 2 thang 2016_Thang_8 va 2016_Thang_08 (se phai chon xoa thang_8 để xóa)
                                        if (folderCuNhat.Length > folderSoSanh.Length)
                                        {
                                            nam = namSoSanh;
                                            thang = thangSoSanh;
                                            folderCuNhat = folderSoSanh;
                                        }
                                    }
                                }
                            }
                        }

                        if (isHienMessageBox)
                        {
                            ErrorReporter.Report(folderCuNhat);
                        }
                        else
                        {
                            string[] folderXoas = System.IO.Directory.GetDirectories(folderCuNhat, "*", System.IO.SearchOption.TopDirectoryOnly);
                            if (folderXoas.Length > 0)
                            {
                                int count = folderXoas.Length;
                                if (folderXoas.Length > 3)
                                {
                                    count = 3;
                                    for (int i = 0; i < count; i++)
                                    {
                                        AppState.recycleController.AddFolder(folderXoas[i]);
                                        AppLog.Add(LogType.Info, LogModule.Storage, "Xoa du lieu tu dong theo dung luong1", data: new { folderXoas = folderXoas[i] });
                                        ActivityLog.Record("data", "data.auto_delete", "Xóa dữ liệu tự động theo dung lượng: " + folderXoas[i], target: folderXoas[i], detail: new { mode = "by_space", limitGb = AppState.configs.dungLuongXoaTran });
                                    }
                                }
                                else //xoa ca thu muc thang
                                {
                                    AppState.recycleController.AddFolder(folderCuNhat);
                                    AppLog.Add(LogType.Info, LogModule.Storage, "Xoa du lieu tu dong theo dung luong2", data: new { folderCuNhat = folderCuNhat });
                                    ActivityLog.Record("data", "data.auto_delete", "Xóa dữ liệu tự động theo dung lượng: " + folderCuNhat, target: folderCuNhat, detail: new { mode = "by_space", limitGb = AppState.configs.dungLuongXoaTran });
                                }
                            }
                            else //xoa thu muc thang
                            {
                                AppState.recycleController.AddFolder(folderCuNhat);
                                AppLog.Add(LogType.Info, LogModule.Storage, "1_Xoa du lieu tu dong theo dung luong3", data: new { folderCuNhat = folderCuNhat });
                                ActivityLog.Record("data", "data.auto_delete", "Xóa dữ liệu tự động theo dung lượng: " + folderCuNhat, target: folderCuNhat, detail: new { mode = "by_space", limitGb = AppState.configs.dungLuongXoaTran });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Storage, "Lỗi trong xoaFileTheoDungLuong", ex);
            }
        }
    }

    /// <summary>
    /// Tài khoản của một máy lưu ảnh qua mạng (share UNC). Nhập một lần, lưu mã hóa; phần mềm tự kết nối lại
    /// bằng WNetAddConnection2 khi cần nên người dùng không phải nhập lại sau khi khởi động lại máy.
    /// </summary>
    public sealed class TaiKhoanMang
    {
        /// <summary>IP hoặc tên máy (phần sau \\ trong đường dẫn UNC).</summary>
        public string May { get; set; } = "";
        /// <summary>Tài khoản trên máy lưu: user hoặc MÁY_LƯU\user.</summary>
        public string TaiKhoan { get; set; } = "";
        /// <summary>Mật khẩu đã mã hóa (DbSecrets qua tbl_machine_settings). Không hiển thị lại dạng rõ.</summary>
        [JsonProperty("passwordProtected")]
        public string MatKhauMaHoa { get; set; } = "";
        /// <summary>Mật khẩu bản rõ, chỉ dùng tạm lúc tra từ connections.json (ShareCredential); không được lưu.</summary>
        [JsonIgnore]
        public string MatKhauRo { get; set; } = "";
    }

    /// <summary>
    /// Kết nối share UNC bằng tài khoản đã lưu. Kết nối là tạm (CONNECT_TEMPORARY) nên chỉ sống trong tiến trình:
    /// mỗi lần mở app / lần ghi đầu / khi mất kết nối phải gọi lại DamBaoKetNoi.
    /// </summary>
    public static class UncCredentials
    {
        const int ResourceGlobalNet = 0x1;
        const int ConnectTemporary = 1;
        const int ErrorAlreadyConnected = 1219;   // ERROR_ALREADY_CONNECTED: máy đã kết nối bằng tài khoản khác

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct NetResource
        {
            public int Scope;
            public int Type;
            public int DisplayType;
            public int Usage;
            [MarshalAs(UnmanagedType.LPWStr)] public string LocalName;
            [MarshalAs(UnmanagedType.LPWStr)] public string RemoteName;
            [MarshalAs(UnmanagedType.LPWStr)] public string Comment;
            [MarshalAs(UnmanagedType.LPWStr)] public string Provider;
        }

        [DllImport("mpr.dll", EntryPoint = "WNetAddConnection2", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern int WNetAddConnection2(ref NetResource resource, string password, string userName, int flags);

        [DllImport("mpr.dll", EntryPoint = "WNetCancelConnection2", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern int WNetCancelConnection2(string remoteName, int force, bool interactive);

        /// <summary>
        /// Kết nối \\may\share bằng tài khoản cho trước. Trả về lỗi rõ ràng; null = đã kết nối.
        /// </summary>
        public static string KetNoi(string may, string share, string taiKhoan, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(may) || string.IsNullOrWhiteSpace(share))
                return "Thiếu tên máy hoặc tên share.";
            string remote = @"\\" + may.Trim() + @"\" + share.Trim();
            var resource = new NetResource { RemoteName = remote, Type = 0 };
            int result = WNetAddConnection2(ref resource, matKhau ?? "", taiKhoan ?? "", ConnectTemporary);
            if (result == 0) return null;
            if (result == ErrorAlreadyConnected)
            {
                // Máy đã có session tới \\may bằng tài khoản khác (Explorer mở sẵn share):
                // ngắt hẳn share rồi toàn bộ máy, chờ session cũ đóng, thử lại một lần.
                NgatKetNoi(may, share);
                System.Threading.Thread.Sleep(700);
                result = WNetAddConnection2(ref resource, matKhau ?? "", taiKhoan ?? "", ConnectTemporary);
                if (result == 0) return null;
                return "Máy " + may + " đã kết nối bằng tài khoản khác. Hãy đóng Explorer/ứng dụng đang mở share đó rồi thử lại."
                    + " (Mã lần thử lại: " + result + ".)";
            }
            return "Kết nối " + remote + " lỗi (" + result + "): " + new System.ComponentModel.Win32Exception(result).Message;
        }

        /// <summary>
        /// Ngắt kết nối tới máy (mọi share trên máy) để kết nối lại bằng tài khoản khác.
        /// <paramref name="share"/> có thì ngắt đúng \\may\share trước, rồi mới ngắt cả máy.
        /// </summary>
        public static void NgatKetNoi(string may, string share = null)
        {
            if (string.IsNullOrWhiteSpace(may)) return;
            try
            {
                if (!string.IsNullOrWhiteSpace(share))
                    WNetCancelConnection2(@"\\" + may.Trim() + @"\" + share.Trim(), 1, false);
            }
            catch { }
            try { WNetCancelConnection2(@"\\" + may.Trim(), 1, false); } catch { }
        }

        /// <summary>Tra credential đã lưu cho máy của thư mục UNC; null nếu chưa lưu.</summary>
        public static TaiKhoanMang LayChoMay(string folder)
        {
            string may = StorageFolders.MayCua(folder);
            if (may == "") return null;
            TaiKhoanMang tk = LayTatCa().FirstOrDefault(c => string.Equals(c.May, may, StringComparison.OrdinalIgnoreCase));
            if (tk != null) return tk;
            // Thư mục mặc định UNC: credential nằm ở mục "imageServer" của connections.json (ShareCredential),
            // mật khẩu mã hóa bằng MasterKey như mật khẩu CSDL, không qua DbSecrets. Máy lấy từ imageFolder, không còn
            // trường "may" trong credential nữa.
            try
            {
                var onDisk = STM_AnNinh.Core.Stores.ConnectionConfigStore.Load();
                var sc = onDisk != null ? onDisk.ShareCredential : null;
                if (sc != null && string.Equals(StorageFolders.MayCua(onDisk.ImageFolder ?? ""), may, StringComparison.OrdinalIgnoreCase))
                    return new TaiKhoanMang { May = may, TaiKhoan = sc.TaiKhoan, MatKhauRo = MasterKey.Unprotect(sc.PasswordProtected, ex => AppLog.Add(LogType.Error, LogModule.Storage, "Không giải mã được mật khẩu máy lưu (connections.json)", ex, new { may = may })) };
            }
            catch { }
            return null;
        }

        /// <summary>
        /// Đảm bảo thư mục UNC tới được. Thử đường dẫn trước (phiên hiện tại có thể đã mở sẵn);
        /// không tới được thì kết nối bằng credential đã lưu. Trả về lỗi rõ ràng; null = tới được.
        /// </summary>
        public static string DamBaoKetNoi(string folder)
        {
            if (!StorageFolders.LaDuongDanMang(folder)) return null;
            try
            {
                if (TonTai(folder)) return null;
            }
            catch { }
            TaiKhoanMang tk = LayChoMay(folder);
            if (tk == null || string.IsNullOrWhiteSpace(tk.TaiKhoan))
                return "Chưa có tài khoản lưu cho máy " + StorageFolders.MayCua(folder) + ". Hãy nhập tài khoản/mật khẩu của máy lưu trong cấu hình.";
            string may, share;
            if (!StorageFolders.ChiaUNC(folder, out may, out share))
                return "Đường dẫn mạng không hợp lệ: " + folder;
            string loi = KetNoi(may, share, tk.TaiKhoan, GiaiMa(tk));
            if (loi != null) return loi;
            try
            {
                if (!TonTai(folder))
                    return "Đã kết nối nhưng không thấy " + folder + ". Kiểm tra tên share/thư mục.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return null;
        }

        /// <summary>Đường dẫn UNC tới được: là thư mục hoặc là file sẵn có. Chỗ đọc ảnh gọi với
        /// đường dẫn file (\\máy\share\...\ảnh.jpg) nên <c>Directory.Exists</c> luôn trả false;
        /// chỉ kiểm tra thư mục sẽ ép kết nối lại mỗi lần đọc và báo lỗi giả dù file đang có.</summary>
        static bool TonTai(string path)
        {
            return Directory.Exists(path) || File.Exists(path);
        }

        /// <summary>Giải mã mật khẩu đã lưu; rỗng nếu giải không được (master.key không khớp).</summary>
        static string GiaiMa(TaiKhoanMang tk)
        {
            if (!string.IsNullOrEmpty(tk.MatKhauRo)) return tk.MatKhauRo;
            if (string.IsNullOrEmpty(tk.MatKhauMaHoa)) return "";
            try { return DbSecrets.Reveal(tk.MatKhauMaHoa); }
            catch (SecretKeyException ex)
            {
                AppLog.Add(LogType.Error, LogModule.Storage, "Không giải mã được mật khẩu share mạng", ex, new { may = tk.May });
                return "";
            }
        }

        /// <summary>Tất cả credential của thư mục thêm (khóa shareCredentials trong tbl_machine_settings).</summary>
        public static List<TaiKhoanMang> LayTatCa()
        {
            try
            {
                string json = AppState.configs != null ? AppState.configs.shareCredentials : "";
                if (string.IsNullOrWhiteSpace(json)) return new List<TaiKhoanMang>();
                var list = JsonConvert.DeserializeObject<List<TaiKhoanMang>>(json);
                return list ?? new List<TaiKhoanMang>();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.Storage, "Đọc danh sách tài khoản máy lưu lỗi", ex);
                return new List<TaiKhoanMang>();
            }
        }

        /// <summary>Ghi lại danh sách credential (mật khẩu đã mã hóa sẵn trong MatKhauMaHoa).</summary>
        public static void LuuTatCa(IEnumerable<TaiKhoanMang> danhSach)
        {
            AppState.configs.shareCredentials = JsonConvert.SerializeObject(danhSach?.ToList() ?? new List<TaiKhoanMang>());
        }

        /// <summary>Thêm hoặc thay credential cho một máy.</summary>
        public static void DatChoMay(TaiKhoanMang tk)
        {
            if (tk == null || string.IsNullOrWhiteSpace(tk.May)) return;
            var list = LayTatCa();
            int i = list.FindIndex(c => string.Equals(c.May, tk.May, StringComparison.OrdinalIgnoreCase));
            if (i >= 0) list[i] = tk; else list.Add(tk);
            LuuTatCa(list);
        }

        /// <summary>Đã lưu tài khoản cho máy này chưa (danh sách thư mục thêm hoặc mục "imageServer" trong connections.json).</summary>
        public static bool CoChoMay(string may)
        {
            if (string.IsNullOrWhiteSpace(may)) return false;
            if (LayTatCa().Any(c => string.Equals(c.May, may, StringComparison.OrdinalIgnoreCase))) return true;
            try
            {
                var onDisk = STM_AnNinh.Core.Stores.ConnectionConfigStore.Load();
                var sc = onDisk != null ? onDisk.ShareCredential : null;
                return sc != null && string.Equals(StorageFolders.MayCua(onDisk.ImageFolder ?? ""), may, StringComparison.OrdinalIgnoreCase);
            }
            catch { return false; }
        }
    }
}
