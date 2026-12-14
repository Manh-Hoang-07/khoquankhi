using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Xml;
using System.Windows.Forms;
using System.Reflection;
using System.ComponentModel;
using System.Data;
using Serilog;
using SilverSea.Untilities;
using Pg;
using SilverSea.Registration;
using System.Web.UI.WebControls;
using STM_CanhBao.Data.Repository;
using STM_CanhBao.Integration.Mqtt;
using STM_CanhBao.Models.Domain;
using STM_CanhBao.Models.Users;
using STM_CanhBao.Integration.Io;
using STM_CanhBao.Core.Logging;

namespace STM_CanhBao.Core
{
    public class Configuration
    {
        // config file
        private string appSettingFile = Application.StartupPath + @"\configFile\setting.config";
        private static string databaseConfigFile = Application.StartupPath + @"\configFile\database.config";

        // information about Login
        public bool rememberLogin = true;
        public string login = "";
        public string password = "";   // mật khẩu ghi nhớ: dạng rõ chỉ trong bộ nhớ, trong file được mã hóa DPAPI (LocalSecret)

        //tu dong đăng nhập
        public bool isTuDongDangNhap = false;
        public string tenDangNhap = "admin";
        public string matKhau = "12345";

        public bool isPhanMemServer = false;
        public bool isDaySuKienLenMQTT = false;
        public bool isKhoiDongLai = false;
        public string ipMQTTServer = "127.0.0.1";
        public int portMQTTServer = 1883;

        //bien dat thoi gian
        public int thoiGianCapNhatDuLieu = 3; //giay
        public int soBanGhiCapNhat = 20;
        public int baoCaoChayMacDinh = 0; //0 là không hiện báo cáo nào
        // database config
        // PostgreSQL: databaseType/databaseAuthentication/databaseEnableMARS chỉ còn để đọc/ghi file database.config cũ, không dùng khi kết nối
        public int databaseType = 0;
        public string databaseServerName = "localhost"; // host hoặc host:port
        public string databaseName = "dbstmanninh";
        public int databaseAuthentication = 0;
        public string databaseUserName = "";
        public string databasePassword = "";
        public bool databaseEnableMARS = false;

        public string ipMayChu = "192.168.1.100";
        public int LengthCutString = 3;
        public int soThangCapNhatBienSo = 6;

        //hien thi bang dem nguoc khi khoi dong phan mem
        public static int timeDemNguoc = 20;
        public int gioiHanSoLuotViPham = 1;
        public bool isLoiKetNoiMayChu = false;
        public string linkFolderDuLieuBienSo = "C:\\Database";
        public bool isTuDongLinkAnhToiMayXuLy = false;
        public int thoiGianChiaNhoTimKiem = 1;
        public int soBanGhiTrong1Trang = 6;
        public string diaPhuong = "";

        public bool isBaoCaoCapNhat = false;
        public bool isBaoCaoCapNhatTTP = false;

        // kết nối PostgreSQL dùng chung (xem region Database): lỗi DB được ném lên, lỗi cuối ở lastDbError
        public Db db = null;
        public string lastDbError = "";

        // users collection
        public readonly UserCollection users = new UserCollection();     
        public TuKyThuatCollection tuKyThuats = new TuKyThuatCollection();
        public MayTinhCollection mayTinhs = new MayTinhCollection();
                
        public MqttClient_Publisher mqtt_publisher_WebBaoCao = new MqttClient_Publisher();

        // constructor
        public Configuration()
        {
            //// log4net config
            //BasicConfigurator.Configure();
            //XmlConfigurator.Configure();
        }


        #region database config
        // load database config file
        public void LoadDatabaseConfigFile()
        {
            // check file existance
            if (File.Exists(databaseConfigFile))
            {
                FileStream fs = null;
                XmlTextReader xmlIn = null;

                try
                {
                    // open file
                    fs = new FileStream(databaseConfigFile, FileMode.Open);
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

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for password node
                    if (xmlIn.Name != "Password")
                        throw new ApplicationException("password node not found!");

                    databasePassword = xmlIn.GetAttribute("password");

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

                    // check for enable MARS node
                    if (xmlIn.Name != "TimeDemNguoc")
                        throw new ApplicationException("timeDemNguoc node not found!");

                    timeDemNguoc = Convert.ToInt16(xmlIn.GetAttribute("timeDemNguoc"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    //giai ma username va password cua Database           
                    //Configuration.logger.Info(CryptorEngine.Encrypt("BienBac", true));
                    //Configuration.logger.Info(CryptorEngine.Encrypt("BienBac@12345", true));

                    if (databaseUserName!= "")
                        databaseUserName = CryptorEngine.Decrypt(databaseUserName, true);
                    if(databasePassword != "")
                        databasePassword = CryptorEngine.Decrypt(databasePassword, true);
                }
                // catch any exceptions
                catch (Exception ex)
                {
                    MessageBox.Show("Error while reading database config file: " + ex.ToString());
                    AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong LoadDatabaseConfigFile", ex);
                }
                finally
                {
                    if (xmlIn != null)
                        xmlIn.Close();
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy file cấu hình hệ thống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // save database config file
        public void SaveDatabaseConfigFile()
        {
            // open file
            FileStream fs = new FileStream(databaseConfigFile, FileMode.Create);
            // create XML writer
            XmlTextWriter xmlOut = new XmlTextWriter(fs, Encoding.UTF8);

            // use indenting for readability
            xmlOut.Formatting = Formatting.Indented;

            // start document
            xmlOut.WriteStartDocument();

            // main node
            xmlOut.WriteStartElement("configuration");

            // Database Type node
            xmlOut.WriteStartElement("DatabaseType");
            xmlOut.WriteAttributeString("databaseType", databaseType.ToString());
            xmlOut.WriteEndElement();

            // Server node
            xmlOut.WriteStartElement("Server");
            xmlOut.WriteAttributeString("server", databaseServerName);
            xmlOut.WriteEndElement();

            // Database node
            xmlOut.WriteStartElement("Database");
            xmlOut.WriteAttributeString("database", databaseName);
            xmlOut.WriteEndElement();

            // Authentication node
            xmlOut.WriteStartElement("Authentication");
            xmlOut.WriteAttributeString("authentication", databaseAuthentication.ToString());
            xmlOut.WriteEndElement();

            // User Name node
            xmlOut.WriteStartElement("UserName");
            xmlOut.WriteAttributeString("username", databaseUserName);
            xmlOut.WriteEndElement();

            // Password node
            xmlOut.WriteStartElement("Password");
            xmlOut.WriteAttributeString("password", databasePassword);
            xmlOut.WriteEndElement();

            // Enable MARS node
            xmlOut.WriteStartElement("EnableMARS");
            xmlOut.WriteAttributeString("enableMARS", databaseEnableMARS.ToString());
            xmlOut.WriteEndElement();

            // time dem nguoc
            xmlOut.WriteStartElement("TimeDemNguoc");
            xmlOut.WriteAttributeString("timeDemNguoc", timeDemNguoc.ToString());
            xmlOut.WriteEndElement();

            xmlOut.WriteEndElement();

            // close file
            xmlOut.Close();
        }

        #endregion

        #region Database
        Repositories repo;
        /// <summary>Các repository (tủ kỹ thuật, máy tính giám sát, cảnh báo, người dùng/vai trò) dùng chung kết nối chính.</summary>
        public Repositories Repo
        {
            get
            {
                EnsureDb();
                return repo ?? (repo = new Repositories(db));
            }
        }

        /// <summary>Tạo kết nối nếu chưa có, từ cấu hình đã nạp (database.config): databaseServerName là host hoặc host:port.</summary>
        void EnsureDb()
        {
            if (db != null) return;
            db = new Db(new PgOptions { Host = databaseServerName, Database = databaseName, Username = databaseUserName, Password = databasePassword });
            db.Error += db_Error;
            repo = null;
        }

        /// <summary>Kết nối được CSDL hay không (kết nối lấy từ pool theo từng lệnh; hàm này chỉ kiểm tra). Lý do lỗi ở lastDbError.</summary>
        public bool OpenDatabase()
        {
            EnsureDb();
            string err;
            bool ok = db.Ping(out err);
            if (!ok)
            {
                lastDbError = err;
                AppLog.Add(LogType.Error, LogModule.Db, "Không kết nối được CSDL PostgreSQL", data: new { err = err });
            }
            return ok;
        }

        public bool IsDatabaseConnected()
        {
            if (db == null) return false;
            string err;
            return db.Ping(out err);
        }

        // Db bắn sự kiện trước khi ném lỗi: ghi log + nhớ lỗi cuối
        void db_Error(string sql, Exception ex)
        {
            lastDbError = ex.Message;
            AppLog.Add(LogType.Error, LogModule.Db, "SQL lỗi", ex, new { sql = sql });
        }

        /// <summary>Chạy thao tác DB, lỗi thì trả false (lỗi đã được ghi log qua db_Error). Dùng cho luồng giao diện cần chạy tiếp khi DB lỗi.</summary>
        public bool Try(Func<bool> action)
        {
            return Try(action, false);
        }

        public T Try<T>(Func<T> action, T onError)
        {
            try { return action(); }
            catch { return onError; }
        }
        #endregion

        #region app setting
        // Load app setting file
        public void LoadAppSettingFile()
        {
            // check file existance
            if (File.Exists(appSettingFile))
            {
                FileStream fs = null;
                XmlTextReader xmlIn = null;

                try
                {
                    // open file
                    fs = new FileStream(appSettingFile, FileMode.Open);
                    // create XML reader
                    xmlIn = new XmlTextReader(fs);

                    xmlIn.WhitespaceHandling = WhitespaceHandling.None;
                    xmlIn.MoveToContent();

                    // check for main node
                    if (xmlIn.Name != "configuration")
                    {
                        AppLog.Add(LogType.Error, LogModule.App, "Can not find configuration node");
                        throw new ApplicationException("");
                    }

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for remember login node
                    if (xmlIn.Name != "RememberLogin")
                        throw new ApplicationException("");

                    // read setting
                    rememberLogin = Convert.ToBoolean(xmlIn.GetAttribute("rememberLogin"));
                    login = xmlIn.GetAttribute("login");
                    password = LocalSecret.Unprotect(xmlIn.GetAttribute("passwordProtected"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for remember login node
                    if (xmlIn.Name != "Option")
                        throw new ApplicationException("");

                    // read setting
                    isTuDongDangNhap = Convert.ToBoolean(xmlIn.GetAttribute("isTuDongDangNhap"));
                    tenDangNhap = xmlIn.GetAttribute("tenDangNhap");
                    matKhau = xmlIn.GetAttribute("matKhau");
                    thoiGianCapNhatDuLieu = Convert.ToInt16(xmlIn.GetAttribute("thoiGianCapNhatDuLieu"));
                    soBanGhiCapNhat = Convert.ToInt16(xmlIn.GetAttribute("soBanGhiCapNhat"));
                    baoCaoChayMacDinh = Convert.ToInt16(xmlIn.GetAttribute("baoCaoChayMacDinh"));
                    gioiHanSoLuotViPham = Convert.ToInt16(xmlIn.GetAttribute("gioiHanSoLuotViPham"));
                    linkFolderDuLieuBienSo = xmlIn.GetAttribute("linkFolderDuLieuBienSo");
                    isTuDongLinkAnhToiMayXuLy = Convert.ToBoolean(xmlIn.GetAttribute("isTuDongLinkAnhToiMayXuLy"));
                    thoiGianChiaNhoTimKiem = Convert.ToInt16(xmlIn.GetAttribute("thoiGianChiaNhoTimKiem"));
                    if (thoiGianChiaNhoTimKiem == 0)
                        thoiGianChiaNhoTimKiem = 1;
                    soBanGhiTrong1Trang = Convert.ToInt16(xmlIn.GetAttribute("soBanGhiTrong1Trang"));
                    if (soBanGhiTrong1Trang < 6)
                        soBanGhiTrong1Trang = 6;
                    diaPhuong = xmlIn.GetAttribute("DiaPhuong");
                    isPhanMemServer = Convert.ToBoolean(xmlIn.GetAttribute("isPhanMemServer"));
                    isDaySuKienLenMQTT = Convert.ToBoolean(xmlIn.GetAttribute("isDaySuKienLenMQTT"));
                    isKhoiDongLai = Convert.ToBoolean(xmlIn.GetAttribute("isKhoiDongLai"));
                    ipMQTTServer = xmlIn.GetAttribute("ipMQTTServer");
                    portMQTTServer = Convert.ToInt32(xmlIn.GetAttribute("portMQTTServer"));
                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                }
                // catch any exceptions
                catch (Exception ex)
                {
                    MessageBox.Show("Error while reading config file: " + ex.ToString());
                    AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong LoadAppSettingFile", ex);
                }
                finally
                {
                    if (xmlIn != null)
                        xmlIn.Close();
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy file cấu hình hệ thống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "The config file can not found.");
                SaveAppSettingFile();
            }
        }

        // save app setting file
        public void SaveAppSettingFile()
        {
            try
            {
                // open file
                FileStream fs = new FileStream(appSettingFile, FileMode.Create);
                // create XML writer
                XmlTextWriter xmlOut = new XmlTextWriter(fs, Encoding.UTF8);

                // use indenting for readability
                xmlOut.Formatting = Formatting.Indented;

                // start document
                xmlOut.WriteStartDocument();

                // main node
                xmlOut.WriteStartElement("configuration");

                // remember login node
                xmlOut.WriteStartElement("RememberLogin");
                xmlOut.WriteAttributeString("rememberLogin", rememberLogin.ToString());
                xmlOut.WriteAttributeString("login", login);
                xmlOut.WriteAttributeString("passwordProtected", rememberLogin ? LocalSecret.Protect(password) : "");
                xmlOut.WriteEndElement();

                // option node
                xmlOut.WriteStartElement("Option");
                xmlOut.WriteAttributeString("isTuDongDangNhap", isTuDongDangNhap.ToString());
                xmlOut.WriteAttributeString("tenDangNhap", tenDangNhap.ToString());
                xmlOut.WriteAttributeString("matKhau", matKhau.ToString());
                xmlOut.WriteAttributeString("thoiGianCapNhatDuLieu", thoiGianCapNhatDuLieu.ToString());
                xmlOut.WriteAttributeString("soBanGhiCapNhat", soBanGhiCapNhat.ToString());
                xmlOut.WriteAttributeString("baoCaoChayMacDinh", baoCaoChayMacDinh.ToString());
                xmlOut.WriteAttributeString("gioiHanSoLuotViPham", gioiHanSoLuotViPham.ToString());
                xmlOut.WriteAttributeString("linkFolderDuLieuBienSo", linkFolderDuLieuBienSo);
                xmlOut.WriteAttributeString("isTuDongLinkAnhToiMayXuLy", isTuDongLinkAnhToiMayXuLy.ToString());
                xmlOut.WriteAttributeString("thoiGianChiaNhoTimKiem", thoiGianChiaNhoTimKiem.ToString());
                xmlOut.WriteAttributeString("soBanGhiTrong1Trang", soBanGhiTrong1Trang.ToString());
                xmlOut.WriteAttributeString("DiaPhuong", diaPhuong);
                xmlOut.WriteAttributeString("isPhanMemServer", isPhanMemServer.ToString());
                xmlOut.WriteAttributeString("isDaySuKienLenMQTT", isDaySuKienLenMQTT.ToString());
                xmlOut.WriteAttributeString("isKhoiDongLai", isKhoiDongLai.ToString());
                xmlOut.WriteAttributeString("ipMQTTServer", ipMQTTServer);
                xmlOut.WriteAttributeString("portMQTTServer", portMQTTServer.ToString());

                xmlOut.WriteEndElement();

                xmlOut.WriteEndElement();

                // close file
                xmlOut.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong SaveAppSettingFile", ex);
            }
        }
        #endregion

       

        public void LoadtblOption()
        {
            //try
            //{
            //    string commandString = "Select * from tblOption order by ID";
            //    DataTable table = connectionDD.GetTable(commandString);
            //    if (table != null)
            //    {
            //        int numRows = table.Rows.Count;
            //        if (numRows > 0)
            //        {
            //            try
            //            {
            //                ipMayChu = table.Rows[0]["IPMayChu"].ToString();
            //                LengthCutString = Convert.ToInt16(table.Rows[0]["LengthCutString"].ToString());
            //                soThangCapNhatBienSo = Convert.ToInt16(table.Rows[0]["soThangTuDongCapNhat"].ToString());
            //            }
            //            catch (Exception ex)
            //            {
            //                logger.Error("Load tblOption: " + ex.ToString());
            //            }
            //        }
            //        table.Dispose();
            //    }
         
            //}
            //catch (Exception ex)
            //{
            //    logger.Error(ex.ToString());
            //}
        }

        #region Bộ IO
        /// <summary>Danh sách bộ IO (khai báo riêng ở menu Khai báo &gt; Bộ IO); tủ kỹ thuật chỉ tham chiếu.</summary>
        public List<IoModuleObject> ioModules = new List<IoModuleObject>();
        /// <summary>Đọc input của các bộ IO (mỗi bộ IO một luồng nền; nhiều tủ dùng chung).</summary>
        public IoModuleHub ioHub = new IoModuleHub();

        public IoModuleObject GetIoModule(int id)
        {
            return ioModules.FirstOrDefault(m => m.ID == id);
        }

        public void LoadIoModules()
        {
            try
            {
                var list = new List<IoModuleObject>();
                foreach (IoModuleRecord r in Repo.IoModules.GetAll())
                    list.Add(RepoMap.ToObject(r));
                ioModules = list;
                ioHub.Reload(ioModules);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while loading table IoModules", ex);
            }
        }

        /// <summary>Thêm (ID &lt;= 0) hoặc sửa bộ IO. Trả null nếu thành công, ngược lại là thông báo lỗi cho người dùng.</summary>
        public string SaveIoModule(IoModuleObject m)
        {
            if (m.IsSerial)
            {
                if (m.ComPort < 1 || m.ComPort > 256) return "Chọn cổng COM của bộ IO.";
                if (m.BaudRate < 110) return "Tốc độ baud không hợp lệ.";
                if (m.IP == null) m.IP = "";
            }
            else
            {
                if (string.IsNullOrWhiteSpace(m.IP)) return "Nhập IP của bộ IO.";
                if (m.Port < 1 || m.Port > 65535) return "Cổng phải từ 1 đến 65535.";
            }
            if (m.UnitId < 0 || m.UnitId > 255) return "Địa chỉ thiết bị phải từ 0 đến 255.";
            if (m.ChannelCount < 1 || m.ChannelCount > 64) return "Số kênh đầu vào phải từ 1 đến 64.";
            if (m.DoCount < 0 || m.DoCount > 64) return "Số kênh đầu ra phải từ 0 đến 64.";
            if (m.DiAddress < 1 || m.DoAddress < 1) return "Địa chỉ đầu vào / đầu ra tính từ 1.";
            try
            {
                if (m.IsSerial ? Repo.IoModules.ComExists(m.ComPort, m.UnitId, m.ID > 0 ? m.ID : 0)
                               : Repo.IoModules.IpExists(m.IP, m.Port, m.ID > 0 ? m.ID : 0))
                    return m.IsSerial ? "Cổng COM và địa chỉ thiết bị này đã có trong danh sách bộ IO." : "IP này đã có trong danh sách bộ IO.";

                IoModuleRecord rec = RepoMap.ToRecord(m);
                if (m.ID > 0)
                {
                    if (!Repo.IoModules.Update(rec)) return "Không tìm thấy bộ IO để sửa.";
                }
                else
                {
                    m.ID = (int)Repo.IoModules.Insert(rec);
                }
                return null;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while save IoModule", ex);
                return "Không lưu được bộ IO: " + ex.Message;
            }
        }

        /// <summary>Xóa bộ IO. Trả null nếu thành công; không cho xóa khi còn điểm báo động đang dùng.</summary>
        public string DeleteIoModule(IoModuleObject m)
        {
            try
            {
                int alarms = Repo.IoModules.CountAlarmPoints(m.ID);
                if (alarms > 0)
                    return "Không xóa được: " + alarms + " điểm báo động của " + Repo.IoModules.CountCabinets(m.ID) + " tủ đang dùng bộ IO này. Chuyển hoặc xóa các điểm báo động đó ở form Tủ kỹ thuật trước.";
                int loa = Repo.IoModules.CountSpeakerRelays(m.ID);
                if (loa > 0)
                    return "Không xóa được: " + loa + " loại cảnh báo đang bật loa qua bộ IO này. Đổi ở CMS-AIS (Tùy chọn → Gửi cảnh báo qua loa → Thiết lập) trước.";
                Repo.IoModules.Delete(m.ID);
                return null;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while delete IoModule", ex);
                return "Không xóa được bộ IO: " + ex.Message;
            }
        }

        /// <summary>Danh mục mẫu bộ IO (tbl_io_module_types) để điền sẵn thông số; rỗng nếu chưa có hoặc lỗi.</summary>
        public List<IoModuleTypeRecord> GetIoModuleTypes()
        {
            try { return Repo.IoModules.GetTypes(); }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while loading IoModuleTypes", ex);
                return new List<IoModuleTypeRecord>();
            }
        }

        public void DisplayIoModules(DataGridView dataGridView)
        {
            try
            {
                dataGridView.Rows.Clear();
                Color backColor = Color.White;
                for (int i = 0; i < ioModules.Count; i++)
                {
                    IoModuleObject m = ioModules[i];
                    dataGridView.Rows.Add((i + 1).ToString(), m.ID.ToString(), m.Name, m.Endpoint, m.ModuleType, m.ChannelCount + " / " + m.DoCount);
                    backColor = i % 2 == 0 ? Color.Beige : Color.White;
                    dataGridView.Rows[i].DefaultCellStyle.BackColor = backColor;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while display IoModules", ex);
            }
        }
        #endregion

        #region Tu Ky Thuat
        // load tu ky thuat (kèm điểm báo động và camera); nạp bộ IO trước để tham chiếu
        public void LoadTuKyThuat()
        {
            try
            {
                LoadIoModules();
                tuKyThuats.Clear();
                foreach (CabinetDetail d in Repo.Cabinets.GetAllWithDevices())
                    tuKyThuats.Add(RepoMap.ToObject(d));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while loading table TuKyThuat", ex);
            }
        }

        public bool AddTuKyThuat(TuKyThuatObject tuKyThuat)
        {
            tuKyThuat.ID = -1;
            return Try(() => Repo.Cabinets.Save(RepoMap.ToDetail(tuKyThuat)) > 0);
        }

        public bool EditTuKyThuat(TuKyThuatObject tuKyThuat, TuKyThuatObject tuKyThuat_Moi)
        {
            tuKyThuat_Moi.ID = tuKyThuat.ID;
            return Try(() => Repo.Cabinets.Save(RepoMap.ToDetail(tuKyThuat_Moi)) > 0);
        }

        // delete tu ky thuat (điểm báo động và camera xóa theo khóa ngoại)
        public bool DeleteTuKyThuat(TuKyThuatObject tuKyThuat)
        {
            if (Try(() => Repo.Cabinets.Delete(tuKyThuat.ID)))
            {
                tuKyThuats.Remove(tuKyThuat);
                return true;
            }
            return false;
        }

        // display tu ky thuat
        public void DisplayTuKyThuat(DataGridView dataGridView)
        {
            try
            {
                dataGridView.Rows.Clear();
                List<TuKyThuatObject> list = tuKyThuats.Cast<TuKyThuatObject>().OrderBy(t => t.MaTu).ThenBy(t => t.ID).ToList();
                Color backColor = Color.White;
                for (int i = 0; i < list.Count; i++)
                {
                    TuKyThuatObject t = list[i];
                    string matuString = "TỦ KỸ THUẬT " + t.MaTu;

                    var modNames = new List<string>();
                    var alarms = new List<string>();
                    foreach (AlarmPointObject a in t.AlarmPoints)
                    {
                        IoModuleObject m = GetIoModule(a.IoModuleID);
                        string mn = m != null ? m.ToString() : "(bộ IO đã xóa)";
                        if (!modNames.Contains(mn)) modNames.Add(mn);
                        alarms.Add(a.Name + " (" + mn + ", input " + a.Channel + ")");
                    }
                    var cams = t.Cameras.Select(c => c.Name + " (IP " + c.IP + ")").ToList();

                    dataGridView.Rows.Add((i + 1).ToString(), t.ID.ToString(), matuString, t.ViTri, string.Join(", ", modNames), string.Join("; ", alarms), string.Join("; ", cams));

                    backColor = i % 2 == 0 ? Color.Beige : Color.White;
                    dataGridView.Rows[i].DefaultCellStyle.BackColor = backColor;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while loading and diplay table TuKyThuat", ex);
            }
        }

        #endregion

        #region Máy tính giám sát
        // load máy tính giám sát
        public void LoadMayTinhGiamSat()
        {
            try
            {
                mayTinhs.Clear();
                foreach (MonitoredComputerRecord r in Repo.Computers.GetAll())
                    mayTinhs.Add(RepoMap.ToObject(r));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while loading table MayTinhGiamSat", ex);
            }
        }

        public bool AddMayTinhGiamSat(MayTinhObject mayTinhGS)
        {
            return Try(() => Repo.Computers.Add(mayTinhGS.MaSo, mayTinhGS.TenMayTinh, mayTinhGS.IPMayTinh, DateTime.Now) > 0);
        }

        public bool EditMayTinhGiamSat(MayTinhObject mayTinhGS, MayTinhObject mayTinhGS_Moi)
        {
            return Try(() => Repo.Computers.UpdateBasic(mayTinhGS.ID, mayTinhGS_Moi.MaSo, mayTinhGS_Moi.TenMayTinh, mayTinhGS_Moi.IPMayTinh, mayTinhGS_Moi.ThoiGianUpdate));
        }

        // delete máy tính giám sát
        public bool DeleteMayTinhGiamSat(MayTinhObject mayTinhGS)
        {
            if (Try(() => Repo.Computers.Delete(mayTinhGS.ID)))
            {
                mayTinhs.Remove(mayTinhGS);
                return true;
            }
            return false;
        }

        // display máy tính giám sát
        public void DisplayMayTinhGiamSat(DataGridView dataGridView)
        {
            try
            {
                dataGridView.Rows.Clear();
                List<MonitoredComputerRecord> list = Repo.Computers.GetAllByCode();
                Color backColor = Color.White;
                for (int i = 0; i < list.Count; i++)
                {
                    MonitoredComputerRecord m = list[i];
                    int num = i + 1;
                    string masoString = "MÁY TÍNH " + m.ComputerCode;

                    dataGridView.Rows.Add(num.ToString(), m.Id.ToString(), masoString, m.ComputerName, m.ComputerIp);

                    if (i % 2 == 0)
                        backColor = Color.Beige;
                    else
                        backColor = Color.White;

                    dataGridView.Rows[i].DefaultCellStyle.BackColor = backColor;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while loading and diplay table MayTinhGiamSat", ex);
            }
        }

        #endregion

        #region set control value (using in thread safe)
        delegate void SetControlValueCallback(Control control, string propertyName, object propertyValue);
        public void SetControlPropertyValue(Control control, string propertyName, object propertyValue)
        {
            try
            {
                if (control.InvokeRequired)
                {
                    SetControlValueCallback d = new SetControlValueCallback(SetControlPropertyValue);
                    control.Invoke(d, new object[] { control, propertyName, propertyValue });
                }
                else
                {
                    Type t = control.GetType();
                    PropertyInfo[] props = t.GetProperties();
                    foreach (PropertyInfo p in props)
                    {
                        if (p.Name.ToUpper() == propertyName.ToUpper())
                        {
                            p.SetValue(control, propertyValue, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong SetControlPropertyValue", ex);
            }
        }
        #endregion
        public string GetSyncID()
        {
            string syncID = System.Guid.NewGuid().ToString();
            if (string.IsNullOrEmpty(syncID))
                syncID = DateTime.Now.Ticks.ToString();

            return syncID;
        }

        #region Users
        public User currentUser = null;

        // Quyền, vai trò, người dùng thuộc các module này mới hiển thị / đăng nhập được trong ứng dụng
        public static readonly string[] AppModules = { "common", "canhbao", "canhbao_server" };

        public List<RoleRecord> VisibleRoles()
        {
            return Repo.Rbac.GetRoles().Where(r => AppModules.Contains(r.Module)).ToList();
        }

        public List<UserRecord> VisibleUsers()
        {
            var ids = new HashSet<int>(VisibleRoles().Select(r => r.Id));
            return Repo.Rbac.GetUsers().Where(u => ids.Contains(u.RoleId)).ToList();
        }

        /// <summary>Người đang đăng nhập có vai trò Chủ sở hữu.</summary>
        public bool IsOwner
        {
            get
            {
                if (currentUser == null) return false;
                var r = Repo.Rbac.GetRole(currentUser.IdNhomUser);
                return r != null && r.Code == RbacRepository.OwnerRoleCode;
            }
        }

        /// <summary>Vai trò được xem / gán ở màn quản trị: vai trò Chủ sở hữu chỉ chủ sở hữu thấy.</summary>
        public List<RoleRecord> ManageableRoles()
        {
            bool owner = IsOwner;
            return VisibleRoles().Where(r => owner || r.Code != RbacRepository.OwnerRoleCode).ToList();
        }
        // Load Users (đăng nhập và mật khẩu lưu mã hóa bằng CryptorEngine; quyền lấy từ vai trò)
        public void LoadUser()
        {
            UpgradeLegacyCredentials();

            users.Clear();
            try
            {
                List<RoleRecord> roles = VisibleRoles();
                foreach (UserRecord r in VisibleUsers())
                {
                    User user = new User();
                    user.ID = r.Id;
                    user.Name = r.Name;
                    user.Login = r.Login;
                    user.PasswordHash = r.PasswordHash;   // chỉ giữ chuỗi băm, không có mật khẩu dạng rõ trong bộ nhớ
                    user.IdNhomUser = r.RoleId;   // id vai trò (-1 nếu chưa có)
                    user.Description = r.Description ?? "";

                    RoleRecord role = roles.Find(x => x.Id == r.RoleId);
                    user.IsSystemRole = role != null && role.IsSystem;

                    user.Permissions = new HashSet<string>(r.Permissions);

                    users.Add(user);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading table User: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong LoadUser", ex);
            }
        }

        // Add User: người dùng có đúng 1 vai trò (user.IdNhomUser), quyền đi theo vai trò
        public bool AddUser(User user)
        {
            try
            {
                var rec = new UserRecord
                {
                    Name = user.Name ?? "",
                    Login = user.Login ?? "",
                    PasswordHash = PasswordHasher.Hash(user.Password ?? ""),
                    Description = user.Description ?? ""
                };
                if (string.IsNullOrEmpty(user.Password)) return false;   // tài khoản mới bắt buộc có mật khẩu
                int newId = Repo.Rbac.AddUser(rec, user.IdNhomUser);
                if (newId > 0)
                {
                    user.ID = newId;
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while add table User", ex);
                return false;
            }
        }

        // Update user: tên, đăng nhập, mật khẩu, mô tả và vai trò
        public bool EditUser(User user, User user_Moi)
        {
            try
            {
                UserRecord rec = Repo.Rbac.GetUser(user.ID);
                if (rec == null) return false;
                rec.Name = user_Moi.Name ?? "";
                rec.Login = user_Moi.Login ?? "";
                // mật khẩu mới để trống = giữ mật khẩu hiện tại
                rec.PasswordHash = string.IsNullOrEmpty(user_Moi.Password) ? "" : PasswordHasher.Hash(user_Moi.Password);
                rec.Description = user_Moi.Description ?? "";
                Repo.Rbac.UpdateUser(rec, user_Moi.IdNhomUser);
                if (!string.IsNullOrEmpty(rec.PasswordHash)) user.PasswordHash = rec.PasswordHash;
                return true;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while update table User", ex);
                return false;
            }
        }

        #region Mật khẩu (băm PBKDF2)
        /// <summary>Chuyển login/mật khẩu cũ (mã hóa hai chiều của CryptorEngine) sang login chữ thường + mật khẩu PBKDF2; chạy khi nạp người dùng. Lỗi chỉ ghi log.</summary>
        void UpgradeLegacyCredentials()
        {
            try
            {
                int n = Repo.Rbac.UpgradeLegacyCredentials(s => CryptorEngine.Decrypt(s, true));
                if (n > 0) AppLog.Add(LogType.Info, LogModule.App, "Đã chuyển tài khoản sang định dạng mới (login chữ thường, mật khẩu PBKDF2).", data: new { n = n });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Không nâng cấp được mật khẩu người dùng", ex);
            }
        }

        /// <summary>
        /// Kiểm tra mật khẩu của người dùng đã nạp. Mật khẩu được so với chuỗi băm PBKDF2; mật khẩu cũ chưa được nâng cấp
        /// (ví dụ DB vừa chuyển sang) vẫn so được và được băm lại ngay khi đúng.
        /// </summary>
        public bool CheckPassword(User user, string password)
        {
            if (user == null || password == null) return false;
            if (PasswordHasher.IsHash(user.PasswordHash)) return PasswordHasher.Verify(password, user.PasswordHash);

            string plain = CryptorEngine.Decrypt(user.PasswordHash ?? "", true);
            if (plain == "" || plain != password) return false;
            try
            {
                string hash = PasswordHasher.Hash(password);
                Repo.Rbac.ChangePassword(user.ID, hash);
                user.PasswordHash = hash;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Không băm lại được mật khẩu người dùng", ex, new { userID = user.ID });
            }
            return true;
        }

        /// <summary>Đăng nhập: trả người dùng nếu đúng tên đăng nhập và mật khẩu, ngược lại null.</summary>
        public User Authenticate(string login, string password)
        {
            User u = users.GetUserByLogin(login);
            return CheckPassword(u, password) ? u : null;
        }
        #endregion

        // Delete user - không cho phép xóa người dùng thuộc vai trò hệ thống hoặc login admin
        public bool DeleteUser(User user)
        {
            try
            {
                if (user.IsSystemRole || user.Login.ToLower() == "admin")
                {
                    return false;
                }

                Repo.Rbac.DeleteUser(user.ID);
                return true;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while delete table User", ex);
                return false;
            }
        }

        // Change password - chỉ đổi mật khẩu
        public bool ChangePassword(User user, User user_Moi)
        {
            try
            {
                string hash = PasswordHasher.Hash(user_Moi.Password ?? "");
                Repo.Rbac.ChangePassword(user.ID, hash);
                user.PasswordHash = hash;
                user.Password = "";
                return true;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while change password", ex);
                return false;
            }
        }
        #endregion
    }
}
