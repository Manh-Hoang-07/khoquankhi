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
using STM_AnNinh.Models.Users;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Core
{
    public partial class Configuration
    {
        #region Database
        /// <summary>Ghi nhật ký thao tác của người dùng hiện tại vào tbl_logs (dùng tham số, an toàn với dấu ').</summary>
        public bool GhiLog(string mota)
        {
            User u = AppState.configs.currentUser;
            return Try(() => Repo.Logs.Write(thisComputerIP, GetDateTimeFromServer(), u != null ? u.Login : "", u != null ? u.Name : "", mota));
        }

        /// <summary>Chạy thao tác DB, lỗi thì trả false (lỗi đã được ghi log qua db_Error). Dùng cho luồng giao diện cần chạy tiếp khi DB lỗi.</summary>
        public bool Try(Func<bool> action)
        {
            return Try(action, false);
        }

        public T Try<T>(Func<T> action, T onError)
        {
            try { return action(); }
            catch (Exception ex)
            {
                // Trước đây nuốt lỗi im lặng → lỗi DB (ví dụ insert sự kiện) không ai biết. Giờ ghi log.
                try { AppLog.Add(LogType.Error, LogModule.Db, "DB/Try error", ex); } catch { }
                return onError;
            }
        }

        public bool IsMainDatabaseConnected()
        {
            string err;
            return db != null && db.Ping(out err);
        }

        // Kết nối lấy từ pool theo từng lệnh nên không còn "mở/đóng": chỉ kiểm tra lại được hay chưa
        public void OpenMainDatabaseConnection()
        {
            string err;
            if (db != null && !db.Ping(out err))
                lastDbError = err;
        }

        public void CloseDatabaseConnection()
        {
        }

        // Db bắn sự kiện trước khi ném lỗi: ghi log + nhớ lỗi cuối
        void db_Error(string sql, Exception ex)
        {
            lastDbError = ex.Message;
            AppLog.Add(LogType.Error, LogModule.Db, "SQL lỗi", ex, new { sql = sql });
        }


        // get current datetime
        public DateTime GetDateTimeFromServer()
        {
            DateTime dateTime = DateTime.Now;
            return dateTime;
        }


        #region tạo bảng lưu dữ liệu trong database
        public void taoBangLuuDuLieu()
        {
            try     
            {
                //xoa du lieu bang temp ngay hom truoc
                DateTime now_0gio = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);

                // Xóa dữ liệu các bảng tạm của những ngày trước và tạo trước partition 12 tháng cho các bảng sự kiện
                Repo.Events.CleanTempBefore(now_0gio);
                Repo.Events.CreatePartitions(12);

                int daXoa = Repo.Events.DropExpiredPartitions();
                if (daXoa > 0)
                    AppLog.Add(LogType.Info, LogModule.Db, "Đã xóa partition sự kiện quá hạn lưu (tbl_options.event_retention_months)", data: new { daXoa = daXoa });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Db, "Lỗi trong taoBangLuuDuLieu", ex);
            }
        }
        #endregion
        #endregion

        #region database config
        /// <summary>Đọc file database.config cũ (chỉ còn dùng để chuyển sang connection.json). Lỗi thì trả false kèm lý do.</summary>
        public static bool TryLoadDatabaseConfigFile(string path, out string error)
        {
            error = null;
            // check file existance
            if (File.Exists(path))
            {
                FileStream fs = null;
                XmlTextReader xmlIn = null;

                try
                {
                    // open file
                    fs = new FileStream(path, FileMode.Open);
                    // create XML reader
                    xmlIn = new XmlTextReader(fs);

                    xmlIn.WhitespaceHandling = WhitespaceHandling.None;
                    xmlIn.MoveToContent();

                    // check for main node
                    if (xmlIn.Name != "configuration")
                        throw new ApplicationException("database configuration not found!");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for Database Type node
                    if (xmlIn.Name != "DatabaseType")
                        throw new ApplicationException("database type node not found!");

                    // read server name
                    databaseType = Convert.ToInt32(xmlIn.GetAttribute("databaseType"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for Server node
                    if (xmlIn.Name != "Server")
                        throw new ApplicationException("server node not found!");

                    // read server name
                    databaseServerName = xmlIn.GetAttribute("server");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for Database node
                    if (xmlIn.Name != "Database")
                        throw new ApplicationException("database node notfound!");

                    databaseName = xmlIn.GetAttribute("database");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for Authentication node
                    if (xmlIn.Name != "Authentication")
                        throw new ApplicationException("authentication node notfound!");

                    databaseAuthentication = Convert.ToInt32(xmlIn.GetAttribute("authentication"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for user name node
                    if (xmlIn.Name != "UserName")
                        throw new ApplicationException("user name node not found!");

                    databaseUserName = xmlIn.GetAttribute("username");
                    databaseUserName = CryptorEngine.Decrypt(databaseUserName, true);
                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for password node
                    if (xmlIn.Name != "Password")
                        throw new ApplicationException("password node not found!");

                    databasePassword = xmlIn.GetAttribute("password");
                    databasePassword = CryptorEngine.Decrypt(databasePassword, true);
                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for enable MARS node
                    if (xmlIn.Name != "EnableMARS")
                        throw new ApplicationException("mars node not found!");

                    databaseEnableMARS = Convert.ToBoolean(xmlIn.GetAttribute("enableMARS"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    ////giai ma username va password cua Database

                    // check for enable MARS node
                    if (xmlIn.Name != "IPMayChu")
                        throw new ApplicationException("IPMayChu node not found!");

                    IPMayChu = xmlIn.GetAttribute("ipMayChu");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for enable MARS node
                    if (xmlIn.Name != "TenThuMucAnh")
                        throw new ApplicationException("TenThuMucAnh node not found!");

                    imageFolder = xmlIn.GetAttribute("tenThuMucAnh");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for enable MARS node
                    if (xmlIn.Name != "NhanDangKM")
                        throw new ApplicationException("NhanDangKM node not found!");

                    nhanDangKM = Convert.ToBoolean(xmlIn.GetAttribute("nhanDangKM"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for enable MARS node
                    if (xmlIn.Name != "NhanDangNhieuKM")
                        throw new ApplicationException("NhanDangNhieuKM node not found!");

                    nhanDangNhieuKM = Convert.ToBoolean(xmlIn.GetAttribute("nhanDangNhieuKM"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for enable MARS node
                    if (xmlIn.Name != "TimeDemNguoc")
                        throw new ApplicationException("timeDemNguoc node not found!");

                    timeDemNguoc = Convert.ToInt16(xmlIn.GetAttribute("timeDemNguoc"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for enable MARS node
                    if (xmlIn.Name != "ElasticSearch")
                        throw new ApplicationException("ElasticSearch node not found!");

                    uriES = xmlIn.GetAttribute("uriES");
                    userES = xmlIn.GetAttribute("userES");
                    userES = Decrypt(userES);
                    passES = xmlIn.GetAttribute("passES");
                    passES = Decrypt(passES);
                    keyES = xmlIn.GetAttribute("keyES");
                    keyES = Decrypt(keyES);

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                }
                // catch any exceptions
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Db, "Lỗi trong TryLoadDatabaseConfigFile", ex);
                    error = ex.Message;
                    return false;
                }
                finally
                {
                    if (xmlIn != null)
                        xmlIn.Close();
                    if (fs != null)
                        fs.Close();
                }
                return true;
            }

            error = "Không tìm thấy file " + path;
            return false;
        }

        /// <summary>CSDL nằm trên máy này (localhost) mà dịch vụ postgresql* đang dừng thì bật lên (chờ tối đa 30 giây).</summary>
        public static void StartLocalPostgresServiceIfNeeded(string host)
        {
            host = (host ?? "").Split(':')[0].Trim().ToLower();
            if (host != "localhost" && host != "127.0.0.1" && host != "." && host != "::1")
                return;
            try
            {
                foreach (ServiceController sc in ServiceController.GetServices())
                {
                    if (sc.ServiceName.StartsWith("postgresql", StringComparison.OrdinalIgnoreCase) && sc.Status == ServiceControllerStatus.Stopped)
                    {
                        sc.Start();
                        sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(30));
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Db, "Lỗi trong StartLocalPostgresServiceIfNeeded", ex);
            }
        }

        public static void ExecuteCommandSync(object command)
        {
            try
            {
                // create the ProcessStartInfo using "cmd" as the program to be run,
                // and "/c " as the parameters.
                // Incidentally, /c tells cmd that we want it to execute the command that follows,
                // and then exit.
                System.Diagnostics.ProcessStartInfo procStartInfo =
                    new System.Diagnostics.ProcessStartInfo("cmd", "/c " + command);

                // The following commands are needed to redirect the standard output.
                // This means that it will be redirected to the Process.StandardOutput StreamReader.
                procStartInfo.RedirectStandardOutput = true;
                procStartInfo.UseShellExecute = false;
                // Do not create the black window.
                procStartInfo.CreateNoWindow = true;
                // Now we create a process, assign its ProcessStartInfo and start it
                System.Diagnostics.Process proc = new System.Diagnostics.Process();
                proc.StartInfo = procStartInfo;
                proc.Start();
                // Get the output into a string
                string result = proc.StandardOutput.ReadToEnd();
                // Display the command output.
                Console.WriteLine(result);
            }
            catch (Exception objException)
            {
                // Log the exception
                AppLog.Add(LogType.Error, LogModule.Db, "Lỗi ExecuteCommandSync", objException);
            }
        }
        #endregion
    }
}
