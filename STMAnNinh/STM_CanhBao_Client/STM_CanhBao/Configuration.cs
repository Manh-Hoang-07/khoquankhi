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
using SilverSea.Databases;
using SilverSea.Registration;
using System.Web.UI.WebControls;

namespace STM_CanhBao
{
    public class Configuration
    {
        // config file
        private string appSettingFile = Application.StartupPath + @"\configFile\setting.config";
        private static string databaseConfigFile = Application.StartupPath + @"\configFile\database.config";

        // information about Login
        public bool rememberLogin = true;
        public string login = "admin";
        public string password = "12345";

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
        public int databaseType = 0; // 0: sql server, 1: access
        public string databaseServerName = "Microsoft.Jet.OLEDB.4.0"; // with access database, this is jet engine
        public string databaseName = Application.StartupPath + "\\RedLightViolation.mdb"; // with access database, this is database path
        public int databaseAuthentication = 0;
        public string databaseUserName = "";
        public string databasePassword = "spthai";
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

        public IConnection connectionDD = new SqlServerConnection();

        // users collection
        public readonly UserCollection users = new UserCollection();     
        public TuKyThuatCollection tuKyThuats = new TuKyThuatCollection();
        public MayTinhCollection mayTinhs = new MayTinhCollection();

        public MqttClient_Subscriber mqtt_Subscriber = new MqttClient_Subscriber();
        // logger
        //public static ILog logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public static ILogger logger = new LoggerConfiguration()
             .MinimumLevel.Debug()
             .WriteTo.File("logs\\" + Application.ProductName + ".txt", retainedFileCountLimit: 10, rollingInterval: RollingInterval.Day)
             .CreateLogger();
        // constructor
        public Configuration()
        {
            // log4net config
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
                    if(databaseUserName != "")
                        databaseUserName = CryptorEngine.Decrypt(databaseUserName, true);
                    if(databasePassword != "")
                        databasePassword = CryptorEngine.Decrypt(databasePassword, true);
                
                }
                // catch any exceptions
                catch (Exception ex)
                {
                    MessageBox.Show("Error while reading database config file: " + ex.ToString());
                    logger.Error(ex.ToString());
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

        #region Command SQL
        public bool ExecuteCommand(IConnection databaseConnection, string commandString)
        {
            bool ret = false;

            if (databaseConnection.ExecuteCommand(commandString))
            {
                //dua cac cau lenh update vao bang tblCommandString de dong bo du lieu voi C67
                if (commandString.Contains("update top (1)"))
                {
                    //MessageBox.Show("insert into tblCommandString (CommandString) values ('" + commandString + "')");
                    databaseConnection.ExecuteCommand("insert into tblCommandString (CommandString) values ('" + commandString + "')");
                }
                ret = true;
            }

            return ret;
        }

        #endregion

        #endregion

        #region Database
        //RL
        public bool IsRLDatabaseConnected()
        {
            bool ret = true;

            if (connectionDD != null)
            {
                if (connectionDD.State == ConnectionState.Closed || connectionDD.State == ConnectionState.Broken)
                    ret = false;
            }
            else
                ret = false;

            return ret;
        }

        public void OpenRLDatabaseConnection()
        {
            if (connectionDD != null)
                connectionDD.Open();
        }
        public void CloseRLDatabaseConnection()
        {
            if (connectionDD != null)
                connectionDD.Close();
        }
        //SP
        public bool IsSPDatabaseConnected()
        {
            bool ret = true;

            if (connectionDD != null)
            {
                if (connectionDD.State == ConnectionState.Closed || connectionDD.State == ConnectionState.Broken)
                    ret = false;
            }
            else
                ret = false;

            return ret;
        }

        public void OpenSPDatabaseConnection()
        {
            if (connectionDD != null)
                connectionDD.Open();
        }
        public void CloseSPDatabaseConnection()
        {
            if (connectionDD != null)
                connectionDD.Close();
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
                        logger.Error("Can not find configuration node");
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
                    password = xmlIn.GetAttribute("password");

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
                    logger.Error(ex.ToString());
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
                logger.Error("The config file can not found.");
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
                xmlOut.WriteAttributeString("password", password);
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
                logger.Error(ex.ToString());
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

        #region Tu Ky Thuat
        // load tu ky thuat
        public void LoadTuKyThuat()
        {
            try
            {
                tuKyThuats.Clear();
                string commandString = "select * from tblTuKyThuat order by ID";
                DataTable table = connectionDD.GetTable(commandString);
                if (table != null)
                {
                    int numRows = table.Rows.Count;
                    if (numRows > 0)
                    {
                        try
                        {
                            for (int i = 0; i < numRows; i++)
                            {
                                DataRow dtr = table.Rows[i];

                                TuKyThuatObject tuKyThuat = new TuKyThuatObject();
                                tuKyThuat.ID = Convert.ToInt32(dtr["ID"].ToString());
                                tuKyThuat.MaTu = Convert.ToInt16(dtr["MaTu"].ToString());
                                tuKyThuat.ViTri = dtr["ViTri"].ToString();

                                tuKyThuat.IPIOAdam = dtr["IPIOAdam"].ToString();
                                tuKyThuat.TenBoBaoDong1 = dtr["TenBoBaoDong1"].ToString();
                                tuKyThuat.InputIOBaoDong1 = Convert.ToInt32(dtr["InputIOBaoDong1"].ToString());
                                tuKyThuat.TenBoBaoDong2 = dtr["TenBoBaoDong2"].ToString();
                                tuKyThuat.InputIOBaoDong2 = Convert.ToInt32(dtr["InputIOBaoDong2"].ToString());
                                tuKyThuat.TenBoBaoDong3 = dtr["TenBoBaoDong3"].ToString();
                                tuKyThuat.InputIOBaoDong3 = Convert.ToInt32(dtr["InputIOBaoDong3"].ToString());
                                if (!dtr.IsNull("TenBoBaoDong4"))
                                    tuKyThuat.TenBoBaoDong4 = dtr["TenBoBaoDong4"].ToString();
                                if (!dtr.IsNull("InputIOBaoDong4"))
                                    tuKyThuat.InputIOBaoDong4 = Convert.ToInt32(dtr["InputIOBaoDong4"].ToString());
                                if (!dtr.IsNull("TenBoBaoDong5"))
                                    tuKyThuat.TenBoBaoDong5 = dtr["TenBoBaoDong5"].ToString();
                                if (!dtr.IsNull("InputIOBaoDong5"))
                                    tuKyThuat.InputIOBaoDong5 = Convert.ToInt32(dtr["InputIOBaoDong5"].ToString());

                                tuKyThuat.IPCam1 = dtr["IPCam1"].ToString();
                                tuKyThuat.TenCam1 = dtr["TenCam1"].ToString();
                                tuKyThuat.IPCam2 = dtr["IPCam2"].ToString();
                                tuKyThuat.TenCam2 = dtr["TenCam2"].ToString();
                                tuKyThuat.IPCam3 = dtr["IPCam3"].ToString();
                                tuKyThuat.TenCam3 = dtr["TenCam3"].ToString();
                                tuKyThuat.IPCam4 = dtr["IPCam4"].ToString();
                                tuKyThuat.TenCam4 = dtr["TenCam4"].ToString();
                                tuKyThuat.IPCam5 = dtr["IPCam5"].ToString();
                                tuKyThuat.TenCam5 = dtr["TenCam5"].ToString();
                                tuKyThuat.IPCam6 = dtr["IPCam6"].ToString();
                                tuKyThuat.TenCam6 = dtr["TenCam6"].ToString();

                                tuKyThuats.Add(tuKyThuat);
                            }
                        }
                        catch (Exception ex)
                        {
                            //MessageBox.Show("Lỗi truy cập CSDL/Load Diem Giam Sat: " + ex.Message);
                            logger.Error(ex.ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Error while loading and diplay table User: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error("Error while loading and diplay table DiemGiamSat: " + ex.Message);
            }
        }

        public bool AddTuKyThuat(TuKyThuatObject tuKyThuat)
        {
            try
            {
                string commandString = "insert into tblTuKyThuat (MaTu, ViTri, IPIOAdam, TenBoBaoDong1, InputIOBaoDong1, TenBoBaoDong2, InputIOBaoDong2, TenBoBaoDong3, InputIOBaoDong3, TenBoBaoDong4, InputIOBaoDong4, TenBoBaoDong5, InputIOBaoDong5, IPCam1, TenCam1, IPCam2, TenCam2, IPCam3, TenCam3, IPCam4, TenCam4, IPCam5, TenCam5, IPCam6, TenCam6) values (" + tuKyThuat.MaTu + ", N'" + tuKyThuat.ViTri + "', N'" + tuKyThuat.IPIOAdam
                    + "', N'" + tuKyThuat.TenBoBaoDong1 + "', " + tuKyThuat.InputIOBaoDong1
                    + ", N'" + tuKyThuat.TenBoBaoDong2 + "', " + tuKyThuat.InputIOBaoDong2
                    + ", N'" + tuKyThuat.TenBoBaoDong3 + "', " + tuKyThuat.InputIOBaoDong3
                    + ", N'" + tuKyThuat.TenBoBaoDong4 + "', " + tuKyThuat.InputIOBaoDong4
                    + ", N'" + tuKyThuat.TenBoBaoDong5 + "', " + tuKyThuat.InputIOBaoDong5
                    + ",'" + tuKyThuat.IPCam1 + "', N'" + tuKyThuat.TenCam1 + "', '" + tuKyThuat.IPCam2 + "', N'" + tuKyThuat.TenCam2 + "', '" + tuKyThuat.IPCam3 + "', N'" + tuKyThuat.TenCam3 + "', '" + tuKyThuat.IPCam4 + "', N'" + tuKyThuat.TenCam4 + "', '" + tuKyThuat.IPCam5 + "', N'" + tuKyThuat.TenCam5 + "', '" + tuKyThuat.IPCam6 + "', N'" + tuKyThuat.TenCam6 + "')";

                if (ExecuteCommand(connectionDD, commandString))
                {
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                logger.Error("Error while add table TuKyThuat: " + ex.Message);
                return false;
            }
        }


        public bool EditTuKyThuat(TuKyThuatObject tuKyThuat, TuKyThuatObject tuKyThuat_Moi)
        {
            try
            {
                string commandString = "update tblTuKyThuat set MaTu = " + tuKyThuat_Moi.MaTu + ", ViTri = N'" + tuKyThuat_Moi.ViTri + "', IPIOAdam = N'" + tuKyThuat_Moi.IPIOAdam + "', TenBoBaoDong1 = N'" + tuKyThuat_Moi.TenBoBaoDong1 + "', InputIOBaoDong1 = " + tuKyThuat_Moi.InputIOBaoDong1
                    + ", TenBoBaoDong2 = N'" + tuKyThuat_Moi.TenBoBaoDong2 + "', InputIOBaoDong2 = " + tuKyThuat_Moi.InputIOBaoDong2
                    + ", TenBoBaoDong4 = N'" + tuKyThuat_Moi.TenBoBaoDong4 + "', InputIOBaoDong4 = " + tuKyThuat_Moi.InputIOBaoDong4
                    + ", TenBoBaoDong5 = N'" + tuKyThuat_Moi.TenBoBaoDong5 + "', InputIOBaoDong5 = " + tuKyThuat_Moi.InputIOBaoDong5
                    + ", TenBoBaoDong3 = N'" + tuKyThuat_Moi.TenBoBaoDong3 + "', InputIOBaoDong3 = " + tuKyThuat_Moi.InputIOBaoDong3 + ", IPCam1 = '" + tuKyThuat_Moi.IPCam1 + "', TenCam1 = N'" + tuKyThuat_Moi.TenCam1 + "', IPCam2 = '" + tuKyThuat_Moi.IPCam2 + "', TenCam2 = N'" + tuKyThuat_Moi.TenCam2 + "', IPCam3 = '" + tuKyThuat_Moi.IPCam3 + "', TenCam3 = N'" + tuKyThuat_Moi.TenCam3 + "', IPCam4 = '" + tuKyThuat_Moi.IPCam4 + "', TenCam4 = N'" + tuKyThuat_Moi.TenCam4 + "', IPCam5 = '" + tuKyThuat_Moi.IPCam5 + "', TenCam5 = N'" + tuKyThuat_Moi.TenCam5 + "', IPCam6 = '" + tuKyThuat_Moi.IPCam6 + "', TenCam6 = N'" + tuKyThuat_Moi.TenCam6 + "' where ID = " + tuKyThuat.ID + "";
                if (ExecuteCommand(connectionDD, commandString))
                {
                    tuKyThuat = tuKyThuat_Moi;
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                logger.Error("Error while loading and diplay table DiemGiamSat: " + ex.Message);
                return false;
            }
        }
        // delete diem giam sat
        public bool DeleteTuKyThuat(TuKyThuatObject tuKyThuat)
        {
            try
            {
                string commandString = "delete from tblTuKyThuat where ID = " + tuKyThuat.ID + "";
                if (ExecuteCommand(connectionDD, commandString))
                {
                    tuKyThuats.Remove(tuKyThuat);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                logger.Error("Error while delete table TuKyThuat: " + ex.Message);
                return false;
            }
        }

        // display diem giam sat
        public void DisplayTuKyThuat(DataGridView dataGridView)
        {
            try
            {
                dataGridView.Rows.Clear();
                string commandString = "select * from tblTuKyThuat order by MaTu";
                DataTable table = connectionDD.GetTable(commandString);
                if (table != null)
                {
                    int numRows = table.Rows.Count;
                    if (numRows > 0)
                    {
                        try
                        {
                            Color backColor = Color.White;
                            for (int i = 0; i < numRows; i++)
                            {
                                DataRow dtr = table.Rows[i];
                                int num = i + 1;
                                int matu = Convert.ToInt16(dtr["MaTu"].ToString());
                                string matuString = "TỦ KỸ THUẬT " + matu;
                                string boBaoDong1 = dtr["TenBoBaoDong1"].ToString() + "(Input " + dtr["InputIOBaoDong1"].ToString() + ")";
                                string boBaoDong2 = dtr["TenBoBaoDong2"].ToString() + "(input " + dtr["InputIOBaoDong2"].ToString() + ")";
                                string boBaoDong3 = dtr["TenBoBaoDong3"].ToString() + "(input " + dtr["InputIOBaoDong3"].ToString() + ")";
                                string boBaoDong4 = "";
                                string boBaoDong5 = "";
                                if (!dtr.IsNull("TenBoBaoDong4") && !dtr.IsNull("InputIOBaoDong4"))
                                {
                                    boBaoDong4 = dtr["TenBoBaoDong4"].ToString() + "(input " + dtr["InputIOBaoDong4"].ToString() + ")";
                                }
                                if (!dtr.IsNull("TenBoBaoDong5") && !dtr.IsNull("InputIOBaoDong5"))
                                {
                                    boBaoDong5 = dtr["TenBoBaoDong5"].ToString() + "(input " + dtr["InputIOBaoDong5"].ToString() + ")";
                                }
                                string cam1 = dtr["TenCam1"].ToString() + "(IP " + dtr["IPCam1"].ToString() + ")";
                                string cam2 = dtr["TenCam2"].ToString() + "(IP " + dtr["IPCam2"].ToString() + ")";
                                string cam3 = dtr["TenCam3"].ToString() + "(IP " + dtr["IPCam3"].ToString() + ")";
                                string cam4 = dtr["TenCam4"].ToString() + "(IP " + dtr["IPCam4"].ToString() + ")";
                                string cam5 = dtr["TenCam5"].ToString() + "(IP " + dtr["IPCam5"].ToString() + ")";
                                string cam6 = dtr["TenCam6"].ToString() + "(IP " + dtr["IPCam6"].ToString() + ")";

                                dataGridView.Rows.Add(num.ToString(), dtr["ID"].ToString(), matuString, dtr["ViTri"].ToString(), dtr["IPIOAdam"].ToString(), boBaoDong1, boBaoDong2, boBaoDong3, boBaoDong4, boBaoDong5, cam1, cam2, cam3, cam4, cam5, cam6);

                                if (i % 2 == 0)
                                    backColor = Color.Beige;
                                else
                                    backColor = Color.White;

                                dataGridView.Rows[i].DefaultCellStyle.BackColor = backColor;
                            }
                        }
                        catch (Exception ex)
                        {
                            //MessageBox.Show("Lỗi truy cập CSDL/DisplayDiemGiamSat(): " + ex.Message);
                            logger.Error("Lỗi truy cập CSDL/DisplayTuKyThuat(): " + ex.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Error while loading and diplay table User: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error("Error while loading and diplay table TuKyThuat: " + ex.Message);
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
                string commandString = "select * from tblMayTinhGiamSat order by ID";
                DataTable table = connectionDD.GetTable(commandString);
                if (table != null)
                {
                    int numRows = table.Rows.Count;
                    if (numRows > 0)
                    {
                        try
                        {
                            for (int i = 0; i < numRows; i++)
                            {
                                DataRow dtr = table.Rows[i];

                                MayTinhObject mayTinhGS = new MayTinhObject();
                                mayTinhGS.ID = Convert.ToInt32(dtr["ID"].ToString());
                                mayTinhGS.MaSo = Convert.ToInt16(dtr["MaSo"].ToString());
                                mayTinhGS.TenMayTinh = dtr["TenMayTinh"].ToString();

                                mayTinhGS.IPMayTinh = dtr["IPMayTinh"].ToString();
                                mayTinhGS.ThoiGianUpdate = Convert.ToDateTime(dtr["ThoiGianUpdate"].ToString());
                                
                            
                                mayTinhGS.trangThaiCPU = dtr["TrangThaiCPU"].ToString();                      
                                mayTinhGS.trangThaiRam = dtr["TrangThaiRam"].ToString();
                                mayTinhGS.trangThaiDownload = dtr["TrangThaiDownload"].ToString();
                                mayTinhGS.trangThaiUpload = dtr["TrangThaiUpload"].ToString();
                                mayTinhGS.trangThaiOssd = dtr["TrangThaiOssd"].ToString();
                                mayTinhGS.trangThaiOdata = dtr["TrangThaiOdata"].ToString();

                                mayTinhGS.tenPM1 = dtr["TenPM1"].ToString();
                                mayTinhGS.trangThaiPM1 = dtr["trangThaiPM1"].ToString();
                                mayTinhGS.tenPM2 = dtr["TenPM2"].ToString();
                                mayTinhGS.trangThaiPM2 = dtr["trangThaiPM2"].ToString();
                                mayTinhGS.tenPM3 = dtr["TenPM3"].ToString();
                                mayTinhGS.trangThaiPM3 = dtr["trangThaiPM3"].ToString();

                                mayTinhs.Add(mayTinhGS);
                            }
                        }
                        catch (Exception ex)
                        {
                            //MessageBox.Show(ex.ToString());
                            //MessageBox.Show("Lỗi truy cập CSDL/Load Diem Giam Sat: " + ex.Message);
                            logger.Error(ex.ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Error while loading and diplay table User: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error("Error while loading and diplay table DiemGiamSat: " + ex.Message);
            }
        }

        public bool AddMayTinhGiamSat(MayTinhObject mayTinhGS)
        {
            try
            {
                string commandString = "insert into tblMayTinhGiamSat (MaSo, TenMayTinh, IPMayTinh, ThoiGianUpdate) values (" + mayTinhGS.MaSo + ", N'" + mayTinhGS.TenMayTinh + "', N'" + mayTinhGS.IPMayTinh + "', '" + DateTime.Now + "')";
                if (ExecuteCommand(connectionDD, commandString))
                {
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                logger.Error("Error while loading and diplay table MayTinhGiamSat: " + ex.Message);
                return false;
            }
        }


        public bool EditMayTinhGiamSat(MayTinhObject mayTinhGS, MayTinhObject mayTinhGS_Moi)
        {
            try
            {
                string commandString = "update tblMayTinhGiamSat set MaSo = " + mayTinhGS_Moi.MaSo + ", TenMayTinh = N'" + mayTinhGS_Moi.TenMayTinh + "', IPMayTinh = N'" + mayTinhGS_Moi.IPMayTinh + "', ThoiGianUpdate = '" + mayTinhGS_Moi.ThoiGianUpdate + "' where ID = " + mayTinhGS.ID + "";
                if (ExecuteCommand(connectionDD, commandString))
                {
                    mayTinhGS = mayTinhGS_Moi;
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                logger.Error("Error while loading and diplay table MayTinhGiamSat: " + ex.Message);
                return false;
            }
        }

        // delete diem giam sat
        public bool DeleteMayTinhGiamSat(MayTinhObject mayTinhGS)
        {
            try
            {
                string commandString = "delete from tblMayTinhGiamSat where ID = " + mayTinhGS.ID + "";
                if (ExecuteCommand(connectionDD, commandString))
                {
                    mayTinhs.Remove(mayTinhGS);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                logger.Error("Error while delete table MayTinhGiamSat: " + ex.Message);
                return false;
            }
        }

        // display diem giam sat
        public void DisplayMayTinhGiamSat(DataGridView dataGridView)
        {
            try
            {
                dataGridView.Rows.Clear();
                string commandString = "select * from tblMayTinhGiamSat order by MaSo";
                DataTable table = connectionDD.GetTable(commandString);
                if (table != null)
                {
                    int numRows = table.Rows.Count;
                    if (numRows > 0)
                    {
                        try
                        {
                            Color backColor = Color.White;
                            for (int i = 0; i < numRows; i++)
                            {
                                DataRow dtr = table.Rows[i];
                                int num = i + 1;
                                int maSo = Convert.ToInt16(dtr["MaSo"].ToString());
                                string masoString = "MÁY TÍNH " + maSo;
                                string tenMayTinh = dtr["TenMayTinh"].ToString();
                                string ipMayTinh = dtr["IPMayTinh"].ToString();

                                dataGridView.Rows.Add(num.ToString(), dtr["ID"].ToString(), masoString, tenMayTinh, ipMayTinh);

                                if (i % 2 == 0)
                                    backColor = Color.Beige;
                                else
                                    backColor = Color.White;

                                dataGridView.Rows[i].DefaultCellStyle.BackColor = backColor;
                            }
                        }
                        catch (Exception ex)
                        {
                            //MessageBox.Show("Lỗi truy cập CSDL/DisplayDiemGiamSat(): " + ex.Message);
                            logger.Error("Lỗi truy cập CSDL/DisplayMayTinhGiamSat(): " + ex.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Error while loading and diplay table User: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error("Error while loading and diplay table TuKyThuat: " + ex.Message);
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
                logger.Error(ex.ToString());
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

        // Load Users
        public int nextUserID = 0;
        public void LoadUser()
        {

            users.Clear();
            try
            {
                // Kiểm tra kết nối database trước khi truy vấn
                if (connectionDD == null)
                {
                    throw new Exception("Kết nối cơ sở dữ liệu chưa được khởi tạo.");
                }

                if (!IsRLDatabaseConnected())
                {
                    // Thử kết nối lại
                    try
                    {
                        OpenRLDatabaseConnection();
                    }
                    catch (Exception connEx)
                    {
                        throw new Exception("Không thể kết nối đến cơ sở dữ liệu: " + connEx.Message);
                    }
                }

                DataTable dt = connectionDD.GetTable("select * from tblUser order by ID");
                if (dt != null)
                {
                    foreach (DataRow dtr in dt.Rows)
                    {
                        User user = new User();
                        user.ID = Convert.ToInt32(dtr["ID"].ToString());
                        user.Name = dtr["Name"].ToString();
                        user.Login = CryptorEngine.Decrypt(dtr["Logins"].ToString(), true);
                        user.Password = CryptorEngine.Decrypt(dtr["Passwords"].ToString(), true);
                        user.IdNhomUser = Convert.ToInt32(dtr["IDNhomUser"].ToString()); //Không sử dụng thông tin này ở phần mềm này
                        user.Description = dtr["Description"].ToString();

                        user.QuanLyNguoiDung = Convert.ToBoolean(dtr["QuanLyNguoiDung"].ToString());
                        user.CauHinhHeThong = Convert.ToBoolean(dtr["CauHinhHeThong"].ToString());
                        user.BaoCaoLog = Convert.ToBoolean(dtr["BaoCaoLog"].ToString()); //Sử dụng cho báo cáo chung
                        user.BaoCaoThongKe = Convert.ToBoolean(dtr["BaoCaoThongKe"].ToString());//Không sử dụng thông tin này ở phần mềm này
                        user.BaoCaoWeb = Convert.ToBoolean(dtr["BaoCaoWeb"].ToString());//Không sử dụng thông tin này ở phần mềm này
                        user.QuanLyNhanVien = dtr["QuanLyNhanVien"].ToString();//Không sử dụng thông tin này ở phần mềm này
                        user.BCSuKien = dtr["BCSuKien"].ToString();//Không sử dụng thông tin này ở phần mềm này
                        user.BCAnhThumbnail = dtr["BCAnhThumbnail"].ToString();//Không sử dụng thông tin này ở phần mềm này
                        user.BCDoiChieu = dtr["BCDoiChieu"].ToString();//Không sử dụng thông tin này ở phần mềm này

                        users.Add(user);
                        nextUserID = user.ID + 1;
                    }
                    dt.Dispose();
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error in LoadUser: " + ex.ToString());
                MessageBox.Show("Error while loading table User: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //Khi add user chỉ thêm các thông tin sử dụng, các trường không sử dụng đặt giá trị mặc định
        public bool AddUser(User user)
        {
            string commandString = "";
            try
            {
                // Lấy ID lớn nhất hiện tại và tăng lên 1
                int nextID = 1;
                try
                {
                    DataTable dt = connectionDD.GetTable("select MAX(ID) as MaxID from tblUser");
                    if (dt != null && dt.Rows.Count > 0 && dt.Rows[0]["MaxID"] != DBNull.Value)
                    {
                        nextID = Convert.ToInt32(dt.Rows[0]["MaxID"]) + 1;
                    }
                    if (dt != null) dt.Dispose();
                }
                catch (Exception ex)
                {
                    logger.Error("Error while getting max ID: " + ex.Message);
                    // Nếu lỗi, dùng nextUserID từ LoadUser
                    nextID = nextUserID > 0 ? nextUserID : 1;
                }

                // Giá trị mặc định cho các trường quản lý (string)
                string defaultQuanLyValue = "Xem=False;Them=False;Sua=False;Xoa=False";

                // Đặt giá trị mặc định cho các trường không sử dụng
                string quanLyNhanVien = string.IsNullOrEmpty(user.QuanLyNhanVien) ? defaultQuanLyValue : user.QuanLyNhanVien;
                string bcSuKien = string.IsNullOrEmpty(user.BCSuKien) ? defaultQuanLyValue : user.BCSuKien;
                string bcAnhThumbnail = string.IsNullOrEmpty(user.BCAnhThumbnail) ? defaultQuanLyValue : user.BCAnhThumbnail;
                string bcDoiChieu = string.IsNullOrEmpty(user.BCDoiChieu) ? defaultQuanLyValue : user.BCDoiChieu;

                // Các trường bool không sử dụng đặt false
                bool baoCaoThongKe = user.BaoCaoThongKe;
                bool baoCaoWeb = user.BaoCaoWeb;

                // Escape single quotes trong các string values (SQL Server: ' -> '')
                string name = (user.Name ?? "").Replace("'", "''");
                string login = CryptorEngine.Encrypt(user.Login ?? "", true).Replace("'", "''");
                string password = CryptorEngine.Encrypt(user.Password ?? "", true).Replace("'", "''");
                string description = (user.Description ?? "").Replace("'", "''");
                quanLyNhanVien = quanLyNhanVien.Replace("'", "''");
                bcSuKien = bcSuKien.Replace("'", "''");
                bcAnhThumbnail = bcAnhThumbnail.Replace("'", "''");
                bcDoiChieu = bcDoiChieu.Replace("'", "''");

                // Convert bool to bit (0/1) for SQL Server - không có dấu nháy
                int quanLyNguoiDungBit = user.QuanLyNguoiDung ? 1 : 0;
                int cauHinhHeThongBit = user.CauHinhHeThong ? 1 : 0;
                int baoCaoLogBit = user.BaoCaoLog ? 1 : 0;
                int baoCaoThongKeBit = baoCaoThongKe ? 1 : 0;
                int baoCaoWebBit = baoCaoWeb ? 1 : 0;

                // IDNhomUser = 0 nếu được tích cả 3 quyền (QuanLyNguoiDung, CauHinhHeThong, BaoCaoLog), còn lại = 1
                int idNhomUser = (user.QuanLyNguoiDung && user.CauHinhHeThong && user.BaoCaoLog) ? 0 : 1;

                // LoginWeb và PasswordWeb = ''
                string loginWeb = "";
                string passwordWeb = "";

                commandString = "insert into tblUser (ID, Name, Logins, Passwords, Description, QuanLyNguoiDung, CauHinhHeThong, BaoCaoLog, BaoCaoThongKe, BaoCaoWeb, QuanLyNhanVien, BCSuKien, BCAnhThumbnail, BCDoiChieu, IDNhomUser, LoginWeb, PasswordWeb) values (" +
                    nextID + ", N'" +
                    name + "', N'" +
                    login + "', N'" +
                    password + "', N'" +
                    description + "', " +
                    quanLyNguoiDungBit + ", " +
                    cauHinhHeThongBit + ", " +
                    baoCaoLogBit + ", " +
                    baoCaoThongKeBit + ", " +
                    baoCaoWebBit + ", N'" +
                    quanLyNhanVien + "', N'" +
                    bcSuKien + "', N'" +
                    bcAnhThumbnail + "', N'" +
                    bcDoiChieu + "', " +
                    idNhomUser + ", N'" +
                    loginWeb + "', N'" +
                    passwordWeb + "')";

                if (ExecuteCommand(connectionDD, commandString))
                {
                    // Cập nhật nextUserID sau khi thêm thành công
                    nextUserID = nextID + 1;
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                logger.Error("Error while add table User: " + ex.Message);
                if (!string.IsNullOrEmpty(commandString))
                    logger.Error("SQL Command: " + commandString);
                return false;
            }
        }

        //Update user chỉ cập nhật các thông tin sử dụng
        public bool EditUser(User user, User user_Moi)
        {
            try
            {
                // Escape single quotes trong các string values (SQL Server: ' -> '')
                string name = (user_Moi.Name ?? "").Replace("'", "''");
                string login = CryptorEngine.Encrypt(user_Moi.Login ?? "", true).Replace("'", "''");
                string password = CryptorEngine.Encrypt(user_Moi.Password ?? "", true).Replace("'", "''");
                string description = (user_Moi.Description ?? "").Replace("'", "''");

                // Convert bool to bit (0/1) for SQL Server
                int quanLyNguoiDungBit = user_Moi.QuanLyNguoiDung ? 1 : 0;
                int cauHinhHeThongBit = user_Moi.CauHinhHeThong ? 1 : 0;
                int baoCaoLogBit = user_Moi.BaoCaoLog ? 1 : 0;

                string commandString = "update tblUser set Name = N'" + name + "', Logins = N'" + login + "', Passwords = N'" + password + "', Description = N'" + description + "', QuanLyNguoiDung = " + quanLyNguoiDungBit + ", CauHinhHeThong = " + cauHinhHeThongBit + ", BaoCaoLog = " + baoCaoLogBit + " where ID = " + user.ID + "";
                if (ExecuteCommand(connectionDD, commandString))
                {
                    user = user_Moi;
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                logger.Error("Error while loading and diplay table User: " + ex.Message);
                return false;
            }
        }

        //Delete user - không cho phép xóa admin
        public bool DeleteUser(User user)
        {
            try
            {
                // Kiểm tra không cho phép xóa admin (IdNhomUser == 0 hoặc Login == "admin")
                if (user.IdNhomUser == 0 || user.Login.ToLower() == "admin")
                {
                    return false;
                }

                string commandString = "delete from tblUser where ID = " + user.ID + "";
                if (ExecuteCommand(connectionDD, commandString))
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                logger.Error("Error while delete table User: " + ex.Message);
                return false;
            }
        }

        //Change password - chỉ đổi mật khẩu
        public bool ChangePassword(User user, User user_Moi)
        {
            try
            {
                // Escape single quotes trong các string values (SQL Server: ' -> '')
                string password = CryptorEngine.Encrypt(user_Moi.Password ?? "", true).Replace("'", "''");

                string commandString = "update tblUser set Passwords = N'" + password + "' where ID = " + user.ID + "";
                if (ExecuteCommand(connectionDD, commandString))
                {
                    user.Password = user_Moi.Password;
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                logger.Error("Error while change password: " + ex.Message);
                return false;
            }
        }
        #endregion
    }
}
