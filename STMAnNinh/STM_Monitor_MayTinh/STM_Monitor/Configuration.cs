using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Xml;
using System.Data;
using System.Reflection;
using Serilog;
using System.Management;
using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Threading.Tasks;
using SilverSea.Databases;
using SilverSea.Registration;

namespace STM_Monitor
{
    public class Configuration
    {
        private string settingsFile = Application.StartupPath + @"\configFile\setting.config";
        public string dongboThoiGianFile = Application.StartupPath + @"\configFile\dongbothoigian.config";
        private static string databaseConfigFile = Application.StartupPath + @"\configFile\database.config";

        // database config
        public int databaseType = 0; // 0: sql server, 1: access
        public string databaseServerName = "Microsoft.Jet.OLEDB.4.0"; // with access database, this is jet engine
        public string databaseName = Application.StartupPath + "\\RedLightViolation.mdb"; // with access database, this is database path
        public int databaseAuthentication = 0;
        public string databaseUserName = "";
        public string databasePassword = "spthai";
        public bool databaseEnableMARS = false;
        //hien thi bang dem nguoc khi khoi dong phan mem
        public static int timeDemNguoc = 20;

        public IConnection connectionDD = new SqlServerConnection();

        public bool isLogin = false;
        public string PassWord = "12345";

        public bool isTuDongKhoiDongLaiMayTinh = true;
        public bool[] ngayKhoiDongLai = new bool[7] { true, true, true, true, true, true, true };
        public DateTime gioKhoiDongLai = DateTime.Now;

        public bool isTuDongBackUpES = true;
        public bool[] ngayBackUpES = new bool[7] { true, true, true, true, true, true, true };
        public DateTime gioBackUpES = DateTime.Now;
        public string inputES = "";
        public string outputES = "";
        public int soNgayLuuTruBackup = 10;

        public bool isGiamSatPMKhiBiTreo1 = true;
        public string tenPhanMem1 = "";
        public bool isBatPMKhiKhongChay1 = true;
        public string duongDanPM1 = "";     
        public string tenPhanMemLuuSQL1 = "";

        public bool isGiamSatPMKhiBiTreo2 = true;
        public string tenPhanMem2 = "";
        public bool isBatPMKhiKhongChay2 = true;
        public string duongDanPM2 = "";       
        public string tenPhanMemLuuSQL2 = "";

        public bool isGiamSatPMKhiBiTreo3 = true;
        public string tenPhanMem3 = "";
        public bool isBatPMKhiKhongChay3 = true;
        public string duongDanPM3 = "";     
        public string tenPhanMemLuuSQL3 = "";

        public bool isTuDongXoaFolderVideo = true;
        public string tenFolderVideo = "";

        public bool isTuDongXoaFolderVideo2 = true;
        public string tenFolderVideo2 = "";

        public bool isTuDongXoaFolderAnh = true;
        public int dungLuongXoaTran = 50;//gb
        public string tenFolderAnh = "";

        public bool isTuDongXoaFolderAnh2 = true;
        public int dungLuongXoaTran2 = 50;//gb
        public string tenFolderAnh2 = "";

        public bool isTuDongXoaFolderAnh3 = true;
        public int dungLuongXoaTran3 = 50;//gb
        public string tenFolderAnh3 = "";
        public bool isXoaTranIndexES = false;
        public bool isDongPMKhiNotResponding = true;
        public int masoMayTinh = 0;
        public string IPMayTinh = "";
        public string TenMayTinh = "";
        public bool isGiamSatCPURam = false;
        public bool isGiamSatDiskSSD = false;
        public bool isGiamSatDiskData = false;
        public bool isGiamSatBangThongMang = false;
        public string tenCardMang = "";

        public long nguongGS = 100000000;
        public bool isSetDoPhanGiai = false;
        public int chieuRong = 1920;
        public int chieuCao = 1080;
        public bool isTestBackupES = false;

        public bool isDongBoThoiGianCamera = false;
        public int soLanDemKhoiDongPhanMem = 10;

        //dieu khien hong ngoai
        public bool enableIRControl = false;
        public DateTime timeStartIR = DateTime.Now;
        public DateTime timeStopIR = DateTime.Now;

        public static RecycleController recycleController = new RecycleController();
        // logger
        public static ILogger logger = new LoggerConfiguration()
             .MinimumLevel.Debug()
             .WriteTo.File("logs\\" + Application.ProductName + ".txt", retainedFileCountLimit: 10, rollingInterval: RollingInterval.Day)
             .CreateLogger();
        public Configuration()
        {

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

                    ////giai ma username va password cua Database
                    databaseUserName = CryptorEngine.Decrypt(databaseUserName, true);
                    databasePassword = CryptorEngine.Decrypt(databasePassword, true);         
                    //MessageBox.Show(databaseUserName + "  " + databasePassword);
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

        // database connection error
        private void databaseConnection_DatabaseConnectionErrorEvent(string errorEvent)
        {
            logger.Error(errorEvent);
        }

        public void LoadSetting()
        {
            // check file existance
            if (File.Exists(settingsFile))
            {
                FileStream fs = null;
                XmlTextReader xmlIn = null;

                try
                {
                    // open file
                    fs = new FileStream(settingsFile, FileMode.Open);
                    // create XML reader
                    xmlIn = new XmlTextReader(fs);

                    xmlIn.WhitespaceHandling = WhitespaceHandling.None;
                    xmlIn.MoveToContent();

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for RADA GUN node
                    if (xmlIn.Name != "Option")
                        throw new ApplicationException("Option setting node not found");

                    PassWord = xmlIn.GetAttribute("PassWord");

                    isTuDongKhoiDongLaiMayTinh = Convert.ToBoolean(xmlIn.GetAttribute("isTuDongKhoiDongLaiMayTinh"));
                    ngayKhoiDongLai[0] = Convert.ToBoolean(xmlIn.GetAttribute("ngayKhoiDongLai_T2"));
                    ngayKhoiDongLai[1] = Convert.ToBoolean(xmlIn.GetAttribute("ngayKhoiDongLai_T3"));
                    ngayKhoiDongLai[2] = Convert.ToBoolean(xmlIn.GetAttribute("ngayKhoiDongLai_T4"));
                    ngayKhoiDongLai[3] = Convert.ToBoolean(xmlIn.GetAttribute("ngayKhoiDongLai_T5"));
                    ngayKhoiDongLai[4] = Convert.ToBoolean(xmlIn.GetAttribute("ngayKhoiDongLai_T6"));
                    ngayKhoiDongLai[5] = Convert.ToBoolean(xmlIn.GetAttribute("ngayKhoiDongLai_T7"));
                    ngayKhoiDongLai[6] = Convert.ToBoolean(xmlIn.GetAttribute("ngayKhoiDongLai_CN"));
                    gioKhoiDongLai = Convert.ToDateTime(xmlIn.GetAttribute("gioKhoiDongLai"));
                    gioKhoiDongLai = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, gioKhoiDongLai.Hour, gioKhoiDongLai.Minute, gioKhoiDongLai.Second);

                    isTuDongBackUpES = Convert.ToBoolean(xmlIn.GetAttribute("isTuDongBackUpES"));
                    ngayBackUpES[0] = Convert.ToBoolean(xmlIn.GetAttribute("ngayBackUpES_T2"));
                    ngayBackUpES[1] = Convert.ToBoolean(xmlIn.GetAttribute("ngayBackUpES_T3"));
                    ngayBackUpES[2] = Convert.ToBoolean(xmlIn.GetAttribute("ngayBackUpES_T4"));
                    ngayBackUpES[3] = Convert.ToBoolean(xmlIn.GetAttribute("ngayBackUpES_T5"));
                    ngayBackUpES[4] = Convert.ToBoolean(xmlIn.GetAttribute("ngayBackUpES_T6"));
                    ngayBackUpES[5] = Convert.ToBoolean(xmlIn.GetAttribute("ngayBackUpES_T7"));
                    ngayBackUpES[6] = Convert.ToBoolean(xmlIn.GetAttribute("ngayBackUpES_CN"));
                    gioBackUpES = Convert.ToDateTime(xmlIn.GetAttribute("gioBackUpES"));
                    gioBackUpES = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, gioBackUpES.Hour, gioBackUpES.Minute, gioBackUpES.Second);
                    inputES = xmlIn.GetAttribute("inputES");
                    outputES = xmlIn.GetAttribute("outputES");
                    soNgayLuuTruBackup = Convert.ToInt32(xmlIn.GetAttribute("soNgayLuuTruBackup"));

                    isGiamSatPMKhiBiTreo1 = Convert.ToBoolean(xmlIn.GetAttribute("isGiamSatPMKhiBiTreo1"));
                    tenPhanMem1 = xmlIn.GetAttribute("tenPhanMem1");
                    isBatPMKhiKhongChay1 = Convert.ToBoolean(xmlIn.GetAttribute("isBatPMKhiKhongChay1"));
                    duongDanPM1 = xmlIn.GetAttribute("duongDanPM1");                    
                    tenPhanMemLuuSQL1 = xmlIn.GetAttribute("tenPhanMemLuuSQL1");

                    isGiamSatPMKhiBiTreo2 = Convert.ToBoolean(xmlIn.GetAttribute("isGiamSatPMKhiBiTreo2"));
                    tenPhanMem2 = xmlIn.GetAttribute("tenPhanMem2");
                    isBatPMKhiKhongChay2 = Convert.ToBoolean(xmlIn.GetAttribute("isBatPMKhiKhongChay2"));
                    duongDanPM2 = xmlIn.GetAttribute("duongDanPM2");             
                    tenPhanMemLuuSQL2 = xmlIn.GetAttribute("tenPhanMemLuuSQL2");

                    isGiamSatPMKhiBiTreo3 = Convert.ToBoolean(xmlIn.GetAttribute("isGiamSatPMKhiBiTreo3"));
                    tenPhanMem3 = xmlIn.GetAttribute("tenPhanMem3");
                    isBatPMKhiKhongChay3 = Convert.ToBoolean(xmlIn.GetAttribute("isBatPMKhiKhongChay3"));
                    duongDanPM3 = xmlIn.GetAttribute("duongDanPM3");              
                    tenPhanMemLuuSQL3 = xmlIn.GetAttribute("tenPhanMemLuuSQL3");

                    nguongGS = Convert.ToInt64(xmlIn.GetAttribute("nguongGS"));
                    isSetDoPhanGiai = Convert.ToBoolean(xmlIn.GetAttribute("isSetDoPhanGiai"));
                    chieuRong = Convert.ToInt32(xmlIn.GetAttribute("chieuRong"));
                    chieuCao = Convert.ToInt32(xmlIn.GetAttribute("chieuCao"));

                    isDongBoThoiGianCamera = Convert.ToBoolean(xmlIn.GetAttribute("isDongBoThoiGianCamera"));
                    soLanDemKhoiDongPhanMem = Convert.ToInt32(xmlIn.GetAttribute("soLanDemKhoiDongPhanMem"));

                    isTuDongXoaFolderVideo = Convert.ToBoolean(xmlIn.GetAttribute("isTuDongXoaFolderVideo"));
                    tenFolderVideo = xmlIn.GetAttribute("tenFolderVideo");
                    isTuDongXoaFolderVideo2 = Convert.ToBoolean(xmlIn.GetAttribute("isTuDongXoaFolderVideo2"));
                    tenFolderVideo2 = xmlIn.GetAttribute("tenFolderVideo2");

                    isTuDongXoaFolderAnh = Convert.ToBoolean(xmlIn.GetAttribute("isTuDongXoaFolderAnh"));
                    dungLuongXoaTran = Convert.ToInt32(xmlIn.GetAttribute("dungLuongXoaTran"));
                    tenFolderAnh = xmlIn.GetAttribute("tenFolderAnh");

                    isTuDongXoaFolderAnh2 = Convert.ToBoolean(xmlIn.GetAttribute("isTuDongXoaFolderAnh2"));
                    dungLuongXoaTran2 = Convert.ToInt32(xmlIn.GetAttribute("dungLuongXoaTran2"));
                    tenFolderAnh2 = xmlIn.GetAttribute("tenFolderAnh2");

                    isTuDongXoaFolderAnh3 = Convert.ToBoolean(xmlIn.GetAttribute("isTuDongXoaFolderAnh3"));
                    dungLuongXoaTran3 = Convert.ToInt32(xmlIn.GetAttribute("dungLuongXoaTran3"));
                    tenFolderAnh3 = xmlIn.GetAttribute("tenFolderAnh3");

                    isXoaTranIndexES = Convert.ToBoolean(xmlIn.GetAttribute("isXoaTranIndexES"));
                    isDongPMKhiNotResponding = Convert.ToBoolean(xmlIn.GetAttribute("isDongPMKhiNotResponding"));
                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for RADA GUN node
                    if (xmlIn.Name != "IRControl")
                        throw new ApplicationException("IRControl node not found");

                    enableIRControl = Convert.ToBoolean(xmlIn.GetAttribute("enableIRControl"));
                    timeStartIR = Convert.ToDateTime(xmlIn.GetAttribute("timeStartIR"));
                    timeStopIR = Convert.ToDateTime(xmlIn.GetAttribute("timeStopIR"));
                    masoMayTinh = Convert.ToInt32(xmlIn.GetAttribute("masoMayTinh"));
                    IPMayTinh = xmlIn.GetAttribute("IPMayTinh");
                    TenMayTinh = xmlIn.GetAttribute("TenMayTinh");
                    isGiamSatCPURam = Convert.ToBoolean(xmlIn.GetAttribute("isGiamSatCPURam"));
                    isGiamSatDiskSSD = Convert.ToBoolean(xmlIn.GetAttribute("isGiamSatDiskSSD"));
                    isGiamSatDiskData = Convert.ToBoolean(xmlIn.GetAttribute("isGiamSatDiskData"));
                    isGiamSatBangThongMang = Convert.ToBoolean(xmlIn.GetAttribute("isGiamSatBangThongMang"));
                    tenCardMang = xmlIn.GetAttribute("tenCardMang");
                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();


                }
                // catch any exceptions
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Error while load setting file: " + ex.Message);
                }
                finally
                {
                    if (xmlIn != null)
                        xmlIn.Close();
                }
            }
            else
            {
                SaveSetting();
            }
        }
        public void SaveSetting()
        {
            try
            {
                // open file
                FileStream fs = new FileStream(settingsFile, FileMode.Create);
                // create XML writer
                XmlTextWriter xmlOut = new XmlTextWriter(fs, Encoding.UTF8);

                // use indenting for readability
                xmlOut.Formatting = Formatting.Indented;

                // start document
                xmlOut.WriteStartDocument();

                // main node
                xmlOut.WriteStartElement("configuration");


                xmlOut.WriteStartElement("Option");
                xmlOut.WriteAttributeString("PassWord", PassWord);

                xmlOut.WriteAttributeString("isTuDongKhoiDongLaiMayTinh", isTuDongKhoiDongLaiMayTinh.ToString());
                xmlOut.WriteAttributeString("ngayKhoiDongLai_T2", ngayKhoiDongLai[0].ToString());
                xmlOut.WriteAttributeString("ngayKhoiDongLai_T3", ngayKhoiDongLai[1].ToString());
                xmlOut.WriteAttributeString("ngayKhoiDongLai_T4", ngayKhoiDongLai[2].ToString());
                xmlOut.WriteAttributeString("ngayKhoiDongLai_T5", ngayKhoiDongLai[3].ToString());
                xmlOut.WriteAttributeString("ngayKhoiDongLai_T6", ngayKhoiDongLai[4].ToString());
                xmlOut.WriteAttributeString("ngayKhoiDongLai_T7", ngayKhoiDongLai[5].ToString());
                xmlOut.WriteAttributeString("ngayKhoiDongLai_CN", ngayKhoiDongLai[6].ToString());
                xmlOut.WriteAttributeString("gioKhoiDongLai", gioKhoiDongLai.ToString());

                xmlOut.WriteAttributeString("isTuDongBackUpES", isTuDongBackUpES.ToString());
                xmlOut.WriteAttributeString("ngayBackUpES_T2", ngayBackUpES[0].ToString());
                xmlOut.WriteAttributeString("ngayBackUpES_T3", ngayBackUpES[1].ToString());
                xmlOut.WriteAttributeString("ngayBackUpES_T4", ngayBackUpES[2].ToString());
                xmlOut.WriteAttributeString("ngayBackUpES_T5", ngayBackUpES[3].ToString());
                xmlOut.WriteAttributeString("ngayBackUpES_T6", ngayBackUpES[4].ToString());
                xmlOut.WriteAttributeString("ngayBackUpES_T7", ngayBackUpES[5].ToString());
                xmlOut.WriteAttributeString("ngayBackUpES_CN", ngayBackUpES[6].ToString());
                xmlOut.WriteAttributeString("gioBackUpES", gioBackUpES.ToString());
                xmlOut.WriteAttributeString("inputES", inputES);
                xmlOut.WriteAttributeString("outputES", outputES);
                xmlOut.WriteAttributeString("soNgayLuuTruBackup", soNgayLuuTruBackup.ToString());

                xmlOut.WriteAttributeString("isGiamSatPMKhiBiTreo1", isGiamSatPMKhiBiTreo1.ToString());
                xmlOut.WriteAttributeString("tenPhanMem1", tenPhanMem1);
                xmlOut.WriteAttributeString("isBatPMKhiKhongChay1", isBatPMKhiKhongChay1.ToString());
                xmlOut.WriteAttributeString("duongDanPM1", duongDanPM1);       
                xmlOut.WriteAttributeString("tenPhanMemLuuSQL1", tenPhanMemLuuSQL1);


                xmlOut.WriteAttributeString("isGiamSatPMKhiBiTreo2", isGiamSatPMKhiBiTreo2.ToString());
                xmlOut.WriteAttributeString("tenPhanMem2", tenPhanMem2);
                xmlOut.WriteAttributeString("isBatPMKhiKhongChay2", isBatPMKhiKhongChay2.ToString());
                xmlOut.WriteAttributeString("duongDanPM2", duongDanPM2);      
                xmlOut.WriteAttributeString("tenPhanMemLuuSQL2", tenPhanMemLuuSQL2);

                xmlOut.WriteAttributeString("isGiamSatPMKhiBiTreo3", isGiamSatPMKhiBiTreo3.ToString());
                xmlOut.WriteAttributeString("tenPhanMem3", tenPhanMem3);
                xmlOut.WriteAttributeString("isBatPMKhiKhongChay3", isBatPMKhiKhongChay3.ToString());
                xmlOut.WriteAttributeString("duongDanPM3", duongDanPM3);           
                xmlOut.WriteAttributeString("tenPhanMemLuuSQL3", tenPhanMemLuuSQL3);

                xmlOut.WriteAttributeString("nguongGS", nguongGS.ToString());
                xmlOut.WriteAttributeString("isSetDoPhanGiai", isSetDoPhanGiai.ToString());
                xmlOut.WriteAttributeString("chieuRong", chieuRong.ToString());
                xmlOut.WriteAttributeString("chieuCao", chieuCao.ToString());

                xmlOut.WriteAttributeString("isDongBoThoiGianCamera", isDongBoThoiGianCamera.ToString());
                xmlOut.WriteAttributeString("soLanDemKhoiDongPhanMem", soLanDemKhoiDongPhanMem.ToString());

                xmlOut.WriteAttributeString("isTuDongXoaFolderVideo", isTuDongXoaFolderVideo.ToString());
                xmlOut.WriteAttributeString("tenFolderVideo", tenFolderVideo);

                xmlOut.WriteAttributeString("isTuDongXoaFolderVideo2", isTuDongXoaFolderVideo2.ToString());
                xmlOut.WriteAttributeString("tenFolderVideo2", tenFolderVideo2);

                xmlOut.WriteAttributeString("isTuDongXoaFolderAnh", isTuDongXoaFolderAnh.ToString());
                xmlOut.WriteAttributeString("dungLuongXoaTran", dungLuongXoaTran.ToString());
                xmlOut.WriteAttributeString("tenFolderAnh", tenFolderAnh);

                xmlOut.WriteAttributeString("isTuDongXoaFolderAnh2", isTuDongXoaFolderAnh2.ToString());
                xmlOut.WriteAttributeString("dungLuongXoaTran2", dungLuongXoaTran2.ToString());
                xmlOut.WriteAttributeString("tenFolderAnh2", tenFolderAnh2);

                xmlOut.WriteAttributeString("isTuDongXoaFolderAnh3", isTuDongXoaFolderAnh3.ToString());
                xmlOut.WriteAttributeString("dungLuongXoaTran3", dungLuongXoaTran3.ToString());
                xmlOut.WriteAttributeString("tenFolderAnh3", tenFolderAnh3);
                xmlOut.WriteAttributeString("isXoaTranIndexES", isXoaTranIndexES.ToString());
                xmlOut.WriteAttributeString("isDongPMKhiNotResponding", isDongPMKhiNotResponding.ToString());

                xmlOut.WriteEndElement();

                //dieu khien den hong ngoai
                xmlOut.WriteStartElement("IRControl");
                xmlOut.WriteAttributeString("enableIRControl", enableIRControl.ToString());
                xmlOut.WriteAttributeString("timeStartIR", timeStartIR.ToString());
                xmlOut.WriteAttributeString("timeStopIR", timeStopIR.ToString());
                xmlOut.WriteAttributeString("masoMayTinh", masoMayTinh.ToString());
                xmlOut.WriteAttributeString("TenMayTinh", TenMayTinh);
                xmlOut.WriteAttributeString("IPMayTinh", IPMayTinh);
                xmlOut.WriteAttributeString("isGiamSatCPURam", isGiamSatCPURam.ToString());
                xmlOut.WriteAttributeString("isGiamSatDiskSSD", isGiamSatDiskSSD.ToString());
                xmlOut.WriteAttributeString("isGiamSatDiskData", isGiamSatDiskData.ToString());
                xmlOut.WriteAttributeString("isGiamSatBangThongMang", isGiamSatBangThongMang.ToString());
                xmlOut.WriteAttributeString("tenCardMang", tenCardMang);

                xmlOut.WriteEndElement();

                xmlOut.WriteEndElement();

                // close file
                xmlOut.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while save setting file: " + ex.ToString());
            }
        }

        #region set control value (using in thread safe)
        delegate void SetControlValueCallback(Control control, string propertyName, object propertyValue);
        public void SetControlPropertyValue(Control control, string propertyName, object propertyValue)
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
        #endregion

        public bool checkRunning(string processName)
        {
            foreach (Process p in Process.GetProcesses("."))
            {
                try
                {
                    string processNameDangChay = p.ProcessName.ToString().ToUpper();
                    string processNameUpper = processName.ToUpper();
                    if (string.Equals(processNameUpper, processNameDangChay))
                    {

                        if (p.Responding)
                        {
                            //MessageBox.Show(" is reponding.");
                        }
                        else
                        {
                            try
                            {
                                if(isDongPMKhiNotResponding)
                                    //kill ứng dung
                                    p.Kill();
                            }
                            catch { }
                            
                            //MessageBox.Show(" IS NOT RESPONDING.");
                        }
                        
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    //MessageBox.Show(ex.ToString());
                }
            }

            return false;
        }

        private Task<bool> CheckRunning_Asyn(string processName)
        {
            Func<bool> myfunc = () => {
                try
                {
                    foreach (Process p in Process.GetProcesses("."))
                    {
                        try
                        {
                            string processNameDangChay = p.ProcessName.ToString().ToUpper();
                            string processNameUpper = processName.ToUpper();
                            if (processNameDangChay.Contains(processNameUpper))
                            {

                                if (p.Responding)
                                {
                                    //MessageBox.Show(" is reponding.");
                                }
                                else
                                {
                                    try
                                    {
                                        if (isDongPMKhiNotResponding)
                                            //kill ứng dung
                                            p.Kill();
                                    }
                                    catch { }

                                    //MessageBox.Show(" IS NOT RESPONDING.");
                                }

                                return true;
                            }
                        }
                        catch (Exception ex)
                        {
                            //MessageBox.Show(ex.ToString());
                        }
                    }

                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
                return false;
            };

            Task<bool> task = new Task<bool>(myfunc);
            task.Start(); // chạy thread

            //// Làm gì đó sau khi chạy Task ở đây
            //Console.WriteLine("Async1: Làm gì đó sau khi task chạy");
            return task;
        }

        public bool CreateDirectory(string path)
        {
            try
            {
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while create data directory: " + ex.Message);
                logger.Error(ex.ToString());
            }
            return false;
        }

        public bool CheckDungLuongFreeOCung(string tenOCung, ref double freespace)
        {
            try
            {
                //DriveInfo di = new DriveInfo("D");
                DriveInfo di = new DriveInfo(tenOCung);

                if (di.IsReady)
                {
                    freespace = di.TotalFreeSpace / 1024.00 / 1024.00 / 1024.00; //don vi Gb
                    //lblTotalFreeSize.Text = freespace.ToString();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch { return false; }
        }
        public bool CheckDungLuongFullOCung(string tenOCung, ref double fullspace)
        {
            try
            {
                //DriveInfo di = new DriveInfo("D");
                DriveInfo di = new DriveInfo(tenOCung);

                if (di.IsReady)
                {
                    fullspace = di.TotalSize / 1024.00 / 1024.00 / 1024.00; //don vi Gb
                    //lblTotalFreeSize.Text = freespace.ToString();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch { return false; }
        }

        public void batHongNgoai()
        {
            try
            {
                if (linkCGIAxis.linkDem != "")
                {
                    WebRequest req = WebRequest.Create(linkCGIAxis.linkDem);
                    req.Credentials = new System.Net.NetworkCredential("BienBac", "SocTrang12345");
                    req.GetResponse();
                    System.Threading.Thread.Sleep(3000);
                }
                if (linkCGIAxis.linkWDRON != "")
                {
                    WebRequest req = WebRequest.Create(linkCGIAxis.linkWDRON);
                    req.Credentials = new System.Net.NetworkCredential("BienBac", "SocTrang12345");
                    req.GetResponse();
                    System.Threading.Thread.Sleep(3000);
                }
                Configuration.logger.Information("BatHongNgoai");
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }
        public LinkCGIAxis linkCGIAxis = new LinkCGIAxis();
        public void tatHongNgoai()
        {
            try
            {
                if (linkCGIAxis.linkNgay != "")
                {
                    WebRequest req = WebRequest.Create(linkCGIAxis.linkNgay);
                    req.Credentials = new System.Net.NetworkCredential("BienBac", "SocTrang12345");
                    req.GetResponse();
                    System.Threading.Thread.Sleep(3000);
                }
                if (linkCGIAxis.linkWDROFF != "")
                {
                    WebRequest req = WebRequest.Create(linkCGIAxis.linkWDROFF);
                    req.Credentials = new System.Net.NetworkCredential("BienBac", "SocTrang12345");
                    req.GetResponse();
                    System.Threading.Thread.Sleep(3000);
                }
                Configuration.logger.Information("TatHongNgoai");
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }

    }
    public class LinkCGIAxis
    {
        // constructor
        public LinkCGIAxis()
        {
            linkNgay = "";
            linkDem = "";
            linkWDRON = "";
            linkWDROFF = "";
        }

        public string linkNgay { get; set; }
        public string linkDem { get; set; }
        public string linkWDRON { get; set; }
        public string linkWDROFF { get; set; }


    }
}
