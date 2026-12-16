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
using SilverSea.IODevice;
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

namespace STM_AnNinh.Core.Storage
{
    /// <summary>
    /// Các thư mục lưu ảnh của máy xử lý này: thư mục mặc định (appsettings.json) và các thư mục thêm ở Tùy chọn → Lưu trữ
    /// (tbl_machine_settings, khóa storageFolders). Camera chọn một trong số đó, khóa storageFolder trong cấu hình camera.
    /// </summary>
    public static class StorageFolders
    {
        public const string FolderName = "DuLieuAnh";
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
            if (string.IsNullOrWhiteSpace(selected)) return Configuration.imageFolder;
            try
            {
                string folder = All().FirstOrDefault(f => Same(f, selected));
                if (folder != null)
                {
                    Directory.CreateDirectory(folder);
                    return folder;
                }
                Warn(selected, "Thư mục lưu của camera không còn trong danh sách, đang lưu vào thư mục mặc định", null);
            }
            catch (Exception ex)
            {
                Warn(selected, "Không dùng được thư mục lưu của camera, đang lưu tạm vào thư mục mặc định", ex);
            }
            return Configuration.imageFolder;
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
            foreach (var drive in GroupByDrive(StorageFolders.All()))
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
}
