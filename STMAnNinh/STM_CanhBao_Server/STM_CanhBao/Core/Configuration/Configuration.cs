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
using STM_CanhBao.Data.Connection;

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

        AppDatabase database;
        /// <summary>Kết nối CSDL chính, tạo ở lần dùng đầu từ cấu hình đã nạp (databaseServerName là host hoặc host:port).</summary>
        public AppDatabase Database
        {
            get { return database ?? (database = new AppDatabase(new Db(new PgOptions { Host = databaseServerName, Database = databaseName, Username = databaseUserName, Password = databasePassword }))); }
        }
        public Db db { get { return Database.Connection; } }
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
                return repo ?? (repo = new Repositories(db));
            }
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

       

    }
}
