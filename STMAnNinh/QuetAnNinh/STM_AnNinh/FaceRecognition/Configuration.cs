using Newtonsoft.Json;

using SilverSea.Databases;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using SilverSea.IODevice;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using SilverSea.AccessControl;
using System.Security.Cryptography;
using System.Diagnostics;
using Serilog;
using Nest;
using System.Text.RegularExpressions;
using AForge.Vision.Motion;
using System.ServiceProcess;
using CefSharp.DevTools.BackgroundService;
using AForge.Imaging.Filters;
using Microsoft.VisualBasic.ApplicationServices;
using System.Runtime.InteropServices;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Database;
using static System.Data.Entity.Infrastructure.Design.Executor;
using OfficeOpenXml.FormulaParsing.LexicalAnalysis;
using System.Collections;
using System.Threading;
using RestSharp;
using FluentFTP;
using CefSharp.DevTools.IO;
using CefSharp.DevTools.Network;
using Microsoft.VisualBasic;
using CefSharp;

namespace STM_AnNinh
{
    public class Configuration
    {
        #region variable
        public string oemInfo = "";
        public string oemLogoFilePath = Application.StartupPath + @"\oemLogo.jpg";
        public static string ResServer = Application.StartupPath + @"\STMAnNinh_RestServer.txt";

        public static string oemInfoFilePath = Application.StartupPath + @"\oemInfo.txt";

        #region config file
        public string duongDanhThuMucChayApp = Application.StartupPath;
        public static string databaseConfigFile = Application.StartupPath + @"\configFile\database.config";
        public static string databaseConfigFile_Cam = Application.StartupPath + @"\configFile\database_Cam.config";
        private string appSettingFile = Application.StartupPath + @"\configFile\setting.config";
        #endregion

        #region database connection info
        // database connection
        public ElasticClient clientES = null;
        public IConnection databaseConnection = null;
        public IConnection databaseConnection_Cam = null;

        // ip server computer
        /// <summary>
        /// IP máy chủ lưu ảnh khuôn mặt, máy chủ xử lý KM
        /// </summary>
        public static string IPMayChu = "192.168.1.1";
        public static string KeyAIFaceMayChu = "";
        public string thisComputerIP = "127.0.0.1";
        // data folder
        public static string imageFolder = "DuLieuAnh";
        public static bool nhanDangKM = true;
        public static bool nhanDangNhieuKM = true;

        // database config
        public static int databaseType = 0; // 0: sql server, 1: ms access
        public static string databaseServerName = "Microsoft.Jet.OLEDB.4.0"; // with access database, this is jet engine
        public static string databaseName = Application.StartupPath + "\\RedLightViolation.mdb"; // with access database, this is database path
        public static int databaseAuthentication = 0;
        public static string databaseUserName = "";
        public static string databasePassword = "spthai";
        public static bool databaseEnableMARS = false;
        //hien thi bang dem nguoc khi khoi dong phan mem
        public static int timeDemNguoc = 20;
        public static string uriES = "http://127.0.0.1:9200";
        public static string keyES = "";
        public static string userES = "";
        public static string passES = "";
        public static Int64 maxRowQuerryES = 200000;

        public static int databaseType_Cam = 0; // 0: sql server, 1: ms access
        public static string databaseServerName_Cam = "Microsoft.Jet.OLEDB.4.0"; // with access database, this is jet engine
        public static string databaseName_Cam = Application.StartupPath + "\\RedLightViolation.mdb"; // with access database, this is database path
        public static int databaseAuthentication_Cam = 0;
        public static string databaseUserName_Cam = "";
        public static string databasePassword_Cam = "spthai";
        public static bool databaseEnableMARS_Cam = false;
        public static string View100Server_Cam = "127.0.0.1";
        public static string PasswordVMS = "12345";
        public static string UserNameVMS = "admin";

        public static string WindowsIDServer1 = "";
        public static string WindowsPasswordServer1 = "";
        public static string IPMayChuLuuAnh = "127.0.0.1";//
        #endregion

        public string fileCauHinh = "view100.json";
        public View100CauHinh view100CauHinh = new View100CauHinh();
        public List<IPAddressByChanel> iPAddressByChanels = new List<IPAddressByChanel>();
        // global variable

        // Thoi gian dong bo voi may chu
        public DateTime ServerTimeNow = DateTime.Now;

        // option check auto start with windows
        public bool autoStartWithWindows = false;
        public bool isLockMaxMinProgram = true;
        public bool isKhoiDongLaiPMLuc0Gio = true;

        public int timerNDKM = 0;
        //public JsonLuaChonCamera jsonLuaChonCamera = new JsonLuaChonCamera();
        //public JsonLuaChonIODevice jsonLuaChonIODevice = new JsonLuaChonIODevice();

        public bool isNhanDienMauXe { get; set; } = true; 
        public bool useMultiPart { get; set; } = true;


        public int CheDoXoaDuLieu = 0;//0 la khong xoa, 1 la xoa theo thoi gian, 2 la xoa tran dung luong
        public int soNgayTuDongXoaDuLieu = 10;
        public int dungLuongXoaTran = 5; //gb gioi han dung luong bat dau xoa      
        public bool isNhanDangNhieuKM = true;
        public int thoiGianGiuMoCua = 1;
        public int soKMXuLyHienThi = 100;
        public int soKMCanhBaoHienThi = 100;
        public int congServiceKhauTrang = 88;

        public string apiFaceIP = "127.0.0.1";
        public int apiFacePort = 88;
        public string apiFaceKey = "";
        public string apiFacePath = "";

        public string apiFaceEmotionIP = "127.0.0.1";
        public int apiFaceEmotionPort = 89;
        public string apiFaceEmotionKey = "";
        public string apiFaceEmotionPath = "";

        public string apiDanhNhauIP = "127.0.0.1";
        public int apiDanhNhauPort = 89;
        public string apiDanhNhauKey = "";
        public string apiDanhNhauPath = "";

        public string apiPoseIP = "127.0.0.1";
        public int apiPosePort = 89;
        public string apiPoseKey = "";
        public string apiPosePath = "";

        public int modelAINguoi { get; set; } = 0;
        public string apiHeadIP = "127.0.0.1";
        public int apiHeadPort = 88;
        public string apiHeadKey = "";
        public string apiHeadPath = "";

        public string apiVuKhiIP = "127.0.0.1";
        public int apiVuKhiPort = 88;
        public string apiVuKhiKey = "";
        public string apiVuKhiPath = "";

        public string apiBienSoIP = "127.0.0.1";
        public int apiBienSoPort = 88;
        public string apiBienSoKey = "";
        public string apiBienSoPath = "";
        public bool isCanhBaoKMLa { get; set; } = false;
        public string ipMayTinh = "127.0.0.1";//mục đích dùng cho 1 số dự án lưu ảnh ở các máy xử lý và chia sẻ hình ảnh qua http
        public bool khongHienThiVideo = true;
        public bool isSuDungTimerChinhXac = false;
        public bool isTestKhongXoaAnh = false;
        public int postRestService = 5501;//cổng 5500 đã có chuong trinh khac sử dụng
        public int gioiHanSoHangDoiGuiDenAi = 3;
        public int gioiHanTongThoiGianNhanDang = 5000;//miligiay

        public static bool allowSaveToFTP { get; set; } = false;
        public static bool allowLuuAnhDungDo { get; set; } = false;
        public static string ipSyncImageServer { get; set; } = "127.0.0.1";
        public static int portSyncImage { get; set; } = 3005;
        public static string tokenSyncImage { get; set; } = "";

        public int portShareImage { get; set; } = 85;
        public bool httpsImage { get; set; } = false;

        #region giá trị lưu trong tblOption

        public bool isSendBuffer = false;
        public int soBanGhiPhanTrang = 1000;
        public int soKhuonMatPhanTrang = 1000;

        public List<string> dsPhongBan = null;
        public List<string> dsChucVu = null;
        public List<string> dsNhom = null;
        public List<string> dsDiaDiem = null;

        public List<string> dsGhiChuXuLyCanhBao = new List<string>();

        public MQTTCauHinh thongTinMQTTServer = new MQTTCauHinh();

        public int gioiHanLicenseCam = 8;
     
        public int minChieuRongKMPhatHien = 3;
        public int maxChieuRongKMPhatHien = 3;

        public bool isKhoaAdamKhiKhongCoSuKien = false;
        public bool isLuuFileAnhTruocKhiNhanDang = false;

        public NguongConfidenceEmotion nguongConfidenceEmotion = new NguongConfidenceEmotion();

        public string thongTinNhanDang = "";
        public int tgGomNhom = 60;
        public bool isLuuKMKhongCoDacTrung = false;

        public double nguongScoreThapNhat = 0.45;
        public double nguongScoreCaoNhat = 0.90;
        public int nguongChonTrackbarDoiChieu = 20;
        public int nguongChonTrackbarDoiChieu2 = 20;
        public bool isDatNguongRiengChoMatRoNet = false;
        public int doRongKMNguong2 = 100;
        public int thoiGianHienCanhBaoPopup = 7;//giay

        public double diemDoiChieuGH = 0.50;
        public double diemDoiChieuGH2 = 0.50;

        public int ghKetQuaTrongElasticSearch = 500;
        public int soThangLuuDuLieuFaceSearch = 12;//thông số này liên quan tới dung lượng file database elasticsearch

        public bool isGomNhomDoiChieuGiong = true;
        public bool isGomNhomDoiChieuKhac = true;
        public double diemGHGomNhomDoiChieuKhac = 0.68;
        public bool isTuoiGioiTinh = false;
        public bool isHienKemAnhDangKy = true;
        public bool isFaceEmotion = false;
        public bool isFaceKhauTrangKinhRau = false;

        #endregion

        public static string connectionString = "";
        public static string ConString { get; set; } = "";
        public List<tblCamera> tblCameras = new List<tblCamera>();
        /// <summary>
        /// Số camera trong Cameras bằng số camera trong tblCameras
        /// </summary>
        public List<Camera> Cameras = new List<Camera>();

        //public MqttClient_Subscriber mqtt_Subscriber = new MqttClient_Subscriber();
        public ThongTinObjectKhongHienThi thongTinObjectKhongHienThi = new ThongTinObjectKhongHienThi();

        public DateTime thoigianStartPhanMem = DateTime.Now;
        public DateTime thoigianTamHoanXuLy = DateTime.Now;
        public bool isKichHienThongTinBS = false;
        public bool isTamDungXuLyDoMoDSKhuonMatCanhBao = false;

        #region remember login
        public bool rememberLogin = true;
        public string login = "admin";
        public string password = "12345";
        #endregion

        #region layout hiển thị đơn vị %
        public double rongPanelCamera = 26.43;
        public double caoPanelDoiTuong = 20.11;
        public double rongPanelKhuonMat = 30;
        public double rongPanelBienSo = 30;
        #endregion

        #region thông tin về đơn vị sử dụng
        public string companyName = "CÔNG TY CỔ PHẦN BIỂN BẠC";
        public string companyAddress = "15 B19 NGHĨA TÂN, CẦU GIẤY, HÀ NỘI";
        public string companyTel = "";
        public string companyWebsite = "www.bienbacsecurity.com.vn";
        public Image logoCompanyImage = null;
        // thông tin in trên hóa đơn
        public string companyNameReport = "CÔNG TY CỔ PHẦN BIỂN BẠC";
        public string companyAddressReport = "15 B19 NGHĨA TÂN, CẦU GIẤY, HÀ NỘI";
        #endregion

        public int idMayTinh = 0;

        // information about ticket
        public UserCollection users = new UserCollection();
        public NhomUserCollection nhomUsers = new NhomUserCollection();
        public NhanVienCollection nhanViens = new NhanVienCollection();
        public VehicleCollection vehicles = new VehicleCollection();
        public DiemGSCollection diemGSs = new DiemGSCollection();
        public LichMoCuaCollection lichMoCuas = new LichMoCuaCollection();

        public string MaDuyNhat_DongCanhBao = "";
        public Int64 IDEvent_DongCanhBao = -1;
        

        public int bienDoID_GomNhom = 100;//Biên độ ID gom nhóm

        //phuong trinh duong thang ap dung cho thanh truong phan tram chinh xac
        //y = ax+b
        //thanh truot 50-100 tuong ung nguong 45-90
        //public double ptdt_a = (double)(MainForm.configs.nguongScoreCaoNhat * 100 - MainForm.configs.nguongScoreThapNhat * 100) / (100 - 50);
        public double ptdt_a = 0;
        public double ptdt_b = 0;

        // logger
        public static ILogger logger = new LoggerConfiguration()
             .MinimumLevel.Debug()
             .WriteTo.File("logs\\" + Application.ProductName + ".txt", retainedFileCountLimit: 30, rollingInterval: RollingInterval.Day)
             .CreateLogger();
        #endregion

        #region Constructor
        public Configuration()
        {
            LoadAppSettingFile();

            // create database connection
            databaseConnection = new SqlServerConnection();
            databaseConnection.ServerName = databaseServerName;
            databaseConnection.DatabaseName = databaseName;
            databaseConnection.Authentication = databaseAuthentication;
            databaseConnection.UserName = databaseUserName;
            databaseConnection.Password = databasePassword;
            databaseConnection.EnableMARS = databaseEnableMARS;
            databaseConnection.DatabaseConnectionErrorEvent += new DatabaseConnectionErrorEventHandler(databaseConnection_DatabaseConnectionErrorEvent);

            if (!databaseConnection.Open())
            {
                frmMessage frm = new frmMessage();
                frm.Message = "Lỗi kết nối tới CSDL SQL";
                frm.ShowDialog();

                Application.Exit();
            }

            LoadOEMinfo();

            databaseConnection_Cam = new SqlServerConnection();
            databaseConnection_Cam.ServerName = databaseServerName_Cam;
            databaseConnection_Cam.DatabaseName = databaseName_Cam;
            databaseConnection_Cam.Authentication = databaseAuthentication_Cam;
            databaseConnection_Cam.UserName = databaseUserName_Cam;
            databaseConnection_Cam.Password = databasePassword_Cam;
            databaseConnection_Cam.EnableMARS = databaseEnableMARS_Cam;
            databaseConnection_Cam.DatabaseConnectionErrorEvent += new DatabaseConnectionErrorEventHandler(databaseConnection_DatabaseConnectionErrorEvent);


            if (!databaseConnection_Cam.Open())
            {
            }

            if (uriES.Contains("https"))
            {
                var settings = new ConnectionSettings(new Uri(uriES))
                    .CertificateFingerprint(keyES)
                    .BasicAuthentication(userES, passES);

                clientES = new ElasticClient(settings);
                string tenBangHangNgay = "tbleventbs_" + DateTime.Now.ToString("yyyy_MM");
                if (!clientES.Indices.Exists(tenBangHangNgay).Exists)
                {
                    clientES.Indices.Create(tenBangHangNgay,c => c.Settings(s => s.Setting(UpdatableIndexSettings.MaxResultWindow, Configuration.maxRowQuerryES)));

                }
            }
            else
            {
                var settings = new ConnectionSettings(new Uri(uriES))
                    .BasicAuthentication(userES, passES);
                
                clientES = new ElasticClient(settings);
                string tenBangHangNgay = "tbleventbs_" + DateTime.Now.ToString("yyyy_MM");
                if (!clientES.Indices.Exists(tenBangHangNgay).Exists)
                {
                    clientES.Indices.Create(tenBangHangNgay, c => c.Settings(s => s.Setting(UpdatableIndexSettings.MaxResultWindow, Configuration.maxRowQuerryES)));
                }
            }

        }
        #endregion

        #region get ip address of this PC
        public void GetIPAddress()
        {
            List<string> allIPs = new List<string>();
            foreach (System.Net.IPAddress _IP in System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName()).AddressList)
            {
                if (_IP.AddressFamily.ToString() == "InterNetwork")
                {
                    allIPs.Add(_IP.ToString());
                }
            }
            if (allIPs.Count > 0) thisComputerIP = allIPs[0];

        }
        #endregion

        #region Database
        public bool ExecuteCommand(string commandString, ref Int64 idTable)
        {
            bool ret = false;
            object ob = databaseConnection.GetValue(commandString + ";SELECT SCOPE_IDENTITY()");
            if (ob != null)
            {
                idTable = Int64.Parse(ob.ToString());
                
                ret = true;
            }

            return ret;
        }

        public bool ExecuteCommand(string commandString)
        {
            bool ret = false;

            if (databaseConnection.ExecuteCommand(commandString))
            {
                ret = true;
            }

            return ret;
        }

        public bool ExecuteCommand(string commandString, string param1, byte[] value1)
        {
            bool ret = false;

            if (databaseConnection.ExecuteCommand(commandString, param1, value1))
            {                
                ret = true;
            }

            return ret;
        }

        public DataTable GetTable(string commandString)
        {
            return databaseConnection.GetTable(commandString);
        }

        public Object GetValue(string commandString)
        {
            return databaseConnection.GetValue(commandString);
        }

        public bool IsMainDatabaseConnected()
        {
            //bool ret = true;

            //if (databaseConnection != null)
            //{
            //    if (databaseConnection.State == ConnectionState.Closed || databaseConnection.State == ConnectionState.Broken)
            //        ret = false;
            //}
            //else
            //    ret = false;

            //return ret;

            if (databaseConnection != null)
            {
                if (databaseConnection.State == ConnectionState.Open)
                    return true;
            }

            return true;
        }

        public void OpenMainDatabaseConnection()
        {
            if (databaseConnection != null)
                databaseConnection.Open();
        }

        public void CloseDatabaseConnection()
        {
            if (databaseConnection != null)
                databaseConnection.Close();
        }

        // database connection errror event
        public void databaseConnection_DatabaseConnectionErrorEvent(string errorEvent)
        {
            logger.Error(errorEvent);
        }


        // get current datetime
        public DateTime GetDateTimeFromServer()
        {
            DateTime dateTime = DateTime.Now;
            return dateTime;
        }

        public bool IsTableExist(string tableName)
        {
            return databaseConnection.IsTableExist(tableName);
        }

        public bool IsColumnExist(string columnName, string tableName)
        {
            return databaseConnection.IsColumnExist(columnName, tableName);
        }


        #region tạo bảng lưu dữ liệu trong database
        public void taoBangLuuDuLieu()
        {
            try     
            {
                //xoa du lieu bang temp ngay hom truoc
                DateTime now_0gio = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);

                string command = "";

                if (File.Exists("taobangsql_DamDong.txt"))
                {
                    command = "delete from tblEventTempDamDong where EventDateTime < '" + now_0gio.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                    databaseConnection.ExecuteCommand(command);
                }

                if (File.Exists("taobangsql_VungCam.txt"))
                {
                    command = "delete from tblEventTempVungCam where EventDateTime < '" + now_0gio.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                    databaseConnection.ExecuteCommand(command);
                }

                if (File.Exists("taobangsql_KhoiChay.txt"))
                {
                    command = "delete from tblEventTempKhoiChay where EventDateTime < '" + now_0gio.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                    databaseConnection.ExecuteCommand(command);
                }

                if (File.Exists("taobangsql_DanhNhau.txt"))
                {
                    command = "delete from tblEventTempDanhNhau where EventDateTime < '" + now_0gio.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                    databaseConnection.ExecuteCommand(command);
                }

                if (File.Exists("taobangsql_Nga.txt"))
                {
                    command = "delete from tblEventTempNga where EventDateTime < '" + now_0gio.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                    databaseConnection.ExecuteCommand(command);
                }
                //string command = "delete from tblEventTempCamChe where EventDateTime < '" + now_0gio + "'";
                //configs.databaseConnection.ExecuteCommand(command);
                //command = "delete from tblEventTempDanhNhau where EventDateTime < '" + now_0gio + "'";
                //configs.databaseConnection.ExecuteCommand(command);
                //command = "delete from tblEventTempKhoiChay where EventDateTime < '" + now_0gio + "'";
                //configs.databaseConnection.ExecuteCommand(command);
                //command = "delete from tblEventTempNga where EventDateTime < '" + now_0gio + "'";
                //configs.databaseConnection.ExecuteCommand(command);
                //command = "delete from tblEventTempVuKhi where EventDateTime < '" + now_0gio + "'";
                //configs.databaseConnection.ExecuteCommand(command);

                TaoBangSQL("taobangsql_KM.txt", "tblEvent_2022_10", "tblEvent_");
                TaoBangSQL("taobangsql_DamDong.txt", "tblEventDamDong_2022_10", "tblEventDamDong_");
                TaoBangSQL("taobangsql_VungCam.txt", "tblEventVungCam_2022_10", "tblEventVungCam_");
                TaoBangSQL("taobangsql_DanhNhau.txt", "tblEventDanhNhau_2022_10", "tblEventDanhNhau_");
                TaoBangSQL("taobangsql_KhoiChay.txt", "tblEventKhoiChay_2024_09", "tblEventKhoiChay_");
                TaoBangSQL("taobangsql_Nga.txt", "tblEventNga_2024_09", "tblEventNga_");
                //TaoBangSQL("taobangsql_VuKhi.txt", "tblEventVuKhi_2022_10", "tblEventVuKhi_");

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void TaoBangSQL(string tenBang, string tenBangKhoiTao, string tienTo)
        {
            try
            {
                if (File.Exists(Application.StartupPath + "\\" + tenBang))
                {
                    string s = File.ReadAllText(Application.StartupPath + "\\" + tenBang);
                    //string tenBangKhoiTao = "tblEventRL_2022_10";
                    if (s != "" && s.Contains(tenBangKhoiTao))
                    {
                        //for (int index = 0; index < configs.cameras.Length; index++)
                        {
                            //if (configs.cameras[index].Enable)
                            {
                                //string tenBangMoi = "tblEventBS_1_1_2022_05";
                                for (int i = 0; i < 12; i++)
                                {
                                    DateTime ngaygio = DateTime.Now.AddMonths(i);
                                    string tenBangMoi = tienTo + ngaygio.ToString("yyyy_MM");
                                    //if (hieuUngAIs[index].tenBangSQL == "")
                                    //{
                                    //    tenBangMoi = "tblEventRL_" + ngaygio.ToString("yyyy_M");
                                    //}
                                    //else
                                    //    tenBangMoi = hieuUngAIs[index].tenBangSQL + ngaygio.ToString("yyyy_M");


                                    if (!databaseConnection.IsTableExist(tenBangMoi))
                                    {
                                        string s_taoBang = s.Replace(tenBangKhoiTao, tenBangMoi);
                                        databaseConnection.ExecuteCommand(s_taoBang).ToString();
                                        //Configuration.logger.Information(s_taoBang);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }
        #endregion
        #endregion

        #region ElasticSearch 

        private readonly string Elasticsearch_serviceName = "elasticsearch-service-x64";
        private readonly int Elasticsearch_serviceTimeOut = 5000;

        public async Task Start_Elasticsearch_service_asynAsync()
        {
            await StartServiceAsyn(Elasticsearch_serviceName, Elasticsearch_serviceTimeOut);
        }

        public void Start_Elasticsearch_service()
        {
            StartService(Elasticsearch_serviceName, Elasticsearch_serviceTimeOut);
        }

        public void Stop_Elasticsearch_service()
        {
            StopService(Elasticsearch_serviceName, Elasticsearch_serviceTimeOut);
        }

        public void Restart_Elasticsearch_service()
        {
            RestartService(Elasticsearch_serviceName, Elasticsearch_serviceTimeOut);
        }

        public bool IsIntalled_Elasticsearch_service()
        {
            return IsServiceInstalled(Elasticsearch_serviceName);
        }

        public string GetStatus_Elasticsearch_service()
        {
           return GetServiceStatus(Elasticsearch_serviceName);
        }

        private async Task StartServiceAsyn(string serviceName, int timeoutMilliseconds)
        {

            Action myaction = () => {
                try
                {
                    ServiceController service = new ServiceController(serviceName);
                    if (service.Status == ServiceControllerStatus.Stopped)
                    {
                        TimeSpan timeout = TimeSpan.FromMilliseconds(timeoutMilliseconds);
                        service.Start();
                        service.WaitForStatus(ServiceControllerStatus.Running, timeout);
                    }
                }
                catch (Exception ex)
                {
                    //MessageBox.Show("Error while start service ["+ serviceName + "]"+ ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    logger.Error("Error while start service [" + serviceName + "]" + ex.ToString());
                }
            };
            Task task = new Task(myaction);
            task.Start();

            await task;

            // Làm gì đó sau khi chạy Task ở đây
            Console.WriteLine("Async2: Làm gì đó sau khi task kết thúc");

            // Không cần trả về vì gốc đồng bộ trả về void, đồng bộ sẽ trả về Task
        }
        //start service
        private void StartService(string serviceName, int timeoutMilliseconds)
        {
            try
            {
                ServiceController service = new ServiceController(serviceName);
                if (service.Status == ServiceControllerStatus.Stopped)
                {
                    TimeSpan timeout = TimeSpan.FromMilliseconds(timeoutMilliseconds);
                    service.Start();
                    service.WaitForStatus(ServiceControllerStatus.Running, timeout);
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Error while start service ["+ serviceName + "]"+ ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error("Error while start service [" + serviceName + "]" + ex.ToString());
            }
        }
        
        //stop service
        private void StopService(string serviceName, int timeoutMilliseconds)
        {
            try
            {
                ServiceController service = new ServiceController(serviceName);
                if (service.Status == ServiceControllerStatus.Running)
                {
                    TimeSpan timeout = TimeSpan.FromMilliseconds(timeoutMilliseconds);

                    service.Stop();
                    service.WaitForStatus(ServiceControllerStatus.Stopped, timeout);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while stop service [" + serviceName + "]" + ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error("Error while stop service [" + serviceName + "]" + ex.ToString());
            }
        }
        
        //restart service
        private void RestartService(string serviceName, int timeoutMilliseconds)
        {
            try
            {
                ServiceController service = new ServiceController(serviceName);

                int millisec1 = Environment.TickCount;
                TimeSpan timeout = TimeSpan.FromMilliseconds(timeoutMilliseconds);

                if (service.Status != ServiceControllerStatus.Stopped)
                {
                    service.Stop();
                    service.WaitForStatus(ServiceControllerStatus.Stopped, timeout);
                }

                // count the rest of the timeout
                int millisec2 = Environment.TickCount;
                timeout = TimeSpan.FromMilliseconds(timeoutMilliseconds - (millisec2 - millisec1));

                service.Start();
                service.WaitForStatus(ServiceControllerStatus.Running, timeout);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while restart service [" + serviceName + "]" + ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error("Error while restart service [" + serviceName + "]" + ex.ToString()); 
            }
        }
        
        //kiểm tra service đã được cài đặt hay chưa
        private bool IsServiceInstalled(string serviceName)
        {
            ServiceController[] services = ServiceController.GetServices();
            foreach (ServiceController service in services)
                if (service.ServiceName == serviceName) return true;
            return false;
        }

        //kiểm tra trạng thái của service
        private string GetServiceStatus(string serviceName)
        {
            try
            {
                ServiceController sc = new ServiceController(serviceName);

                switch (sc.Status)
                {
                    case ServiceControllerStatus.Running:
                        return "Running";
                    case ServiceControllerStatus.Stopped:
                        return "Stopped";
                    case ServiceControllerStatus.Paused:
                        return "Paused";
                    case ServiceControllerStatus.StopPending:
                        return "Stopping";
                    case ServiceControllerStatus.StartPending:
                        return "Starting";
                    default:
                        return "Status Changing";
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Error while get status service [" + serviceName + "]" + ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error("Error while get status service [" + serviceName + "]" + ex.ToString());
            }

            return "Get Status Fail";
        }

        #endregion

        #region create image folder & save image
        #region save image
        public bool SaveImage(Bitmap bmp, string path)
        {
            try
            {
                if (bmp != null)
                {
                    //MessageBox.Show(path);
                    bmp.Save(path, ImageFormat.Jpeg);

                    return true;
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                logger.Error(ex.ToString());
            }
            return false;
        }
        #endregion

        #region tạo thư mục lưu trữ ảnh theo các làn
        public string CreateImageFolder(string tenCam)
        {
            try
            {
                string imageFolder_save = imageFolder;

                if (Directory.Exists(imageFolder_save))
                {
                    DateTime now = GetDateTimeFromServer();
                    // create source directory
                    imageFolder_save += @"\" + DateTime.Now.ToString("yyyy") + "_Thang_" + DateTime.Now.ToString("MM") + @"\" + DateTime.Now.ToString("dd_MM_yyyy");

                    if (tenCam != "")
                        imageFolder_save += @"\" + tenCam;

                    if (CreateDirectory(imageFolder_save))
                    {
                        return imageFolder_save;
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                logger.Error(ex.ToString());
            }

            return "";
        }
        public string CreateImageFolder_DKXeThang()
        {
            try
            {
                //string imageFolder_save = @"D:\" + imageFolder;
                string imageFolder_save = imageFolder;


                if (Directory.Exists(imageFolder_save))
                {
                    DateTime now = GetDateTimeFromServer();
                    // create source directory
                    imageFolder_save += @"\AnhDangKy";
                    string imageFolder_save2 = imageFolder + "\\AnhFaceSearch";

                    if (CreateDirectory(imageFolder_save))
                    {
                        CreateDirectory(imageFolder_save2);
                        return imageFolder_save;
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                logger.Error(ex.ToString());
            }

            return "";
        }

        public string sendGet(string server_path)
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(server_path);
                request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
                request.Timeout = 3000;
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream stream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(stream))
                {
                    return reader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                logger.Error("sendGet:" + ex.ToString());
                return "";
            }
        }

       
        #endregion

        #region create directory
        private bool CreateDirectory(string path)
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
                logger.Error(ex.ToString());
            }
            return false;
        }
        #endregion
        #endregion

        public void LoadOEMinfo()
        {
            oemInfo = "";
            // check file existance
            if (File.Exists(oemInfoFilePath))
            {
                oemInfo = File.ReadAllText(oemInfoFilePath);
            }

        }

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


                    // check for view setting node
                    if (xmlIn.Name != "ViewSetting")
                        throw new ApplicationException("View setting node not found.");

                    #region ViewSetting

                    // read setting
                    isLockMaxMinProgram = Convert.ToBoolean(xmlIn.GetAttribute("isLockMaxMinProgram"));
                    isKhoiDongLaiPMLuc0Gio = Convert.ToBoolean(xmlIn.GetAttribute("isKhoiDongLaiPMLuc0Gio"));
                    isLockMaxMinProgram = true;
                    isKhoiDongLaiPMLuc0Gio = true;

                    timerNDKM = Convert.ToInt32(xmlIn.GetAttribute("timerNDKM"));
                    if (timerNDKM == 0)
                        timerNDKM = 300;
                    //string jsonString = xmlIn.GetAttribute("jsonLuaChonCamera");
                    //if (jsonString != "")
                    //    jsonLuaChonCamera = JsonConvert.DeserializeObject<JsonLuaChonCamera>(jsonString);
                    //else
                    //    jsonLuaChonCamera = new JsonLuaChonCamera();
                                    

                    //jsonString = xmlIn.GetAttribute("jsonLuaChonIODevice");
                    //if (jsonString != "")
                    //    jsonLuaChonIODevice = JsonConvert.DeserializeObject<JsonLuaChonIODevice>(jsonString);
                    //else
                    //    jsonLuaChonIODevice = new JsonLuaChonIODevice();

                    CheDoXoaDuLieu = Convert.ToInt16(xmlIn.GetAttribute("CheDoXoaDuLieu"));
                    soNgayTuDongXoaDuLieu = Convert.ToInt16(xmlIn.GetAttribute("soNgayTuDongXoaDuLieu"));
                    if (soNgayTuDongXoaDuLieu < 6)
                        soNgayTuDongXoaDuLieu = 6;
                    dungLuongXoaTran = Convert.ToInt16(xmlIn.GetAttribute("dungLuongXoaTran"));
                    isNhanDangNhieuKM = Convert.ToBoolean(xmlIn.GetAttribute("isNhanDangNhieuKM"));
                    thoiGianGiuMoCua = Convert.ToInt32(xmlIn.GetAttribute("thoiGianGiuMoCua"));
                    soKMXuLyHienThi = Convert.ToInt32(xmlIn.GetAttribute("soKMXuLyHienThi"));
                    soKMCanhBaoHienThi = Convert.ToInt32(xmlIn.GetAttribute("soKMCanhBaoHienThi"));
                    congServiceKhauTrang = Convert.ToInt32(xmlIn.GetAttribute("congServiceKhauTrang"));

                    apiFaceIP = xmlIn.GetAttribute("apiFaceIP");
                    apiFacePort = Convert.ToInt32(xmlIn.GetAttribute("apiFacePort"));
                    apiFaceKey = xmlIn.GetAttribute("apiFaceKey");
                    apiFacePath = xmlIn.GetAttribute("apiFacePath");

                    apiFaceEmotionIP = xmlIn.GetAttribute("apiFaceEmotionIP");
                    apiFaceEmotionPort = Convert.ToInt32(xmlIn.GetAttribute("apiFaceEmotionPort"));
                    apiFaceEmotionKey = xmlIn.GetAttribute("apiFaceEmotionKey");
                    apiFaceEmotionPath = xmlIn.GetAttribute("apiFaceEmotionPath");

                    apiHeadIP = xmlIn.GetAttribute("apiHeadIP");
                    apiHeadPort = Convert.ToInt32(xmlIn.GetAttribute("apiHeadPort"));
                    apiHeadKey = xmlIn.GetAttribute("apiHeadKey");
                    apiHeadPath = xmlIn.GetAttribute("apiHeadPath");

                    apiVuKhiIP = xmlIn.GetAttribute("apiVuKhiIP");
                    apiVuKhiPort = Convert.ToInt32(xmlIn.GetAttribute("apiVuKhiPort"));
                    apiVuKhiKey = xmlIn.GetAttribute("apiVuKhiKey");
                    apiVuKhiPath = xmlIn.GetAttribute("apiVuKhiPath");

                    apiDanhNhauIP = xmlIn.GetAttribute("apiDanhNhauIP");
                    apiDanhNhauPort = Convert.ToInt32(xmlIn.GetAttribute("apiDanhNhauPort"));
                    apiDanhNhauKey = xmlIn.GetAttribute("apiDanhNhauKey");
                    apiDanhNhauPath = xmlIn.GetAttribute("apiDanhNhauPath");

                    apiPoseIP = xmlIn.GetAttribute("apiPoseIP");
                    apiPosePort = Convert.ToInt32(xmlIn.GetAttribute("apiPosePort"));
                    apiPoseKey = xmlIn.GetAttribute("apiPoseKey");
                    apiPosePath = xmlIn.GetAttribute("apiPosePath");

                    apiBienSoIP = xmlIn.GetAttribute("apiBienSoIP");
                    apiBienSoPort = Convert.ToInt32(xmlIn.GetAttribute("apiBienSoPort"));
                    apiBienSoKey = xmlIn.GetAttribute("apiBienSoKey");
                    apiBienSoPath = xmlIn.GetAttribute("apiBienSoPath");

                    ipMayTinh = xmlIn.GetAttribute("ipMayTinh");
                    isSuDungTimerChinhXac = Convert.ToBoolean(xmlIn.GetAttribute("isSuDungTimerChinhXac"));
                    idMayTinh = Convert.ToInt32(xmlIn.GetAttribute("idMayTinh"));
                    khongHienThiVideo = Convert.ToBoolean(xmlIn.GetAttribute("khongHienThiVideo"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    #endregion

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
                    if (xmlIn.Name != "LayoutHienThi")
                        throw new ApplicationException("");
                    // read setting
                    rongPanelCamera = Convert.ToDouble(xmlIn.GetAttribute("rongPanelCamera"));             
                    caoPanelDoiTuong = Convert.ToDouble(xmlIn.GetAttribute("caoPanelDoiTuong"));
                    rongPanelKhuonMat = Convert.ToDouble(xmlIn.GetAttribute("rongPanelKhuonMat"));
                    rongPanelBienSo = Convert.ToDouble(xmlIn.GetAttribute("rongPanelBienSo"));
                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    if (xmlIn.Name != "FaceServer")
                        throw new ApplicationException("");
                    
                    try
                    {
                        KeyAIFaceMayChu = xmlIn.GetAttribute("keyAIFaceMayChu");
                        isCanhBaoKMLa = Convert.ToBoolean(xmlIn.GetAttribute("isCanhBaoKMLa"));
                        string token = xmlIn.GetAttribute("tokenSyncImage");
                        tokenSyncImage = CryptorEngine.Decrypt(token, true);

                        isNhanDienMauXe = Convert.ToBoolean(xmlIn.GetAttribute("isNhanDienMauXe"));
                        useMultiPart = Convert.ToBoolean(xmlIn.GetAttribute("useMultiPart"));
                        modelAINguoi = Convert.ToInt32(xmlIn.GetAttribute("modelAINguoi"));
                    }
                    catch
                    {
                    }
                    
                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    if (IPMayChu == apiFaceIP)
                    {
                        KeyAIFaceMayChu = apiFaceKey;
                    }
                }
                // catch any exceptions
                catch (Exception ex)
                {
                    //MessageBox.Show("Error while reading config file: " + ex.ToString());
                    logger.Error(ex.ToString());
                    //Application.Restart();
                }
                finally
                {
                    if (xmlIn != null)
                        xmlIn.Close();
                }

                fs.Close();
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
                xmlOut.Formatting = System.Xml.Formatting.Indented;

                // start document
                xmlOut.WriteStartDocument();

                // main node
                xmlOut.WriteStartElement("configuration");

                // view setting node
                xmlOut.WriteStartElement("ViewSetting");

                xmlOut.WriteAttributeString("isLockMaxMinProgram", isLockMaxMinProgram.ToString());
                xmlOut.WriteAttributeString("isKhoiDongLaiPMLuc0Gio", isKhoiDongLaiPMLuc0Gio.ToString());
                xmlOut.WriteAttributeString("timerNDKM", timerNDKM.ToString());
                //xmlOut.WriteAttributeString("jsonLuaChonCamera", JsonConvert.SerializeObject(jsonLuaChonCamera, Newtonsoft.Json.Formatting.Indented));
                //xmlOut.WriteAttributeString("jsonLuaChonIODevice", JsonConvert.SerializeObject(jsonLuaChonIODevice, Newtonsoft.Json.Formatting.Indented));
                xmlOut.WriteAttributeString("CheDoXoaDuLieu", CheDoXoaDuLieu.ToString());
                xmlOut.WriteAttributeString("soNgayTuDongXoaDuLieu", soNgayTuDongXoaDuLieu.ToString());
                xmlOut.WriteAttributeString("dungLuongXoaTran", dungLuongXoaTran.ToString());
                xmlOut.WriteAttributeString("isNhanDangNhieuKM", isNhanDangNhieuKM.ToString());
                xmlOut.WriteAttributeString("thoiGianGiuMoCua", thoiGianGiuMoCua.ToString());
                xmlOut.WriteAttributeString("soKMXuLyHienThi", soKMXuLyHienThi.ToString());
                xmlOut.WriteAttributeString("soKMCanhBaoHienThi", soKMCanhBaoHienThi.ToString());
                xmlOut.WriteAttributeString("congServiceKhauTrang", congServiceKhauTrang.ToString());

                xmlOut.WriteAttributeString("apiFaceIP", apiFaceIP);
                xmlOut.WriteAttributeString("apiFacePort", apiFacePort.ToString());
                xmlOut.WriteAttributeString("apiFaceKey", apiFaceKey);
                xmlOut.WriteAttributeString("apiFacePath", apiFacePath);

                xmlOut.WriteAttributeString("apiFaceEmotionIP", apiFaceEmotionIP);
                xmlOut.WriteAttributeString("apiFaceEmotionPort", apiFaceEmotionPort.ToString());
                xmlOut.WriteAttributeString("apiFaceEmotionKey", apiFaceEmotionKey);
                xmlOut.WriteAttributeString("apiFaceEmotionPath", apiFaceEmotionPath);

                xmlOut.WriteAttributeString("apiHeadIP", apiHeadIP);
                xmlOut.WriteAttributeString("apiHeadPort", apiHeadPort.ToString());
                xmlOut.WriteAttributeString("apiHeadKey", apiHeadKey);
                xmlOut.WriteAttributeString("apiHeadPath", apiHeadPath);

                xmlOut.WriteAttributeString("apiVuKhiIP", apiVuKhiIP);
                xmlOut.WriteAttributeString("apiVuKhiPort", apiVuKhiPort.ToString());
                xmlOut.WriteAttributeString("apiVuKhiKey", apiVuKhiKey);
                xmlOut.WriteAttributeString("apiVuKhiPath", apiVuKhiPath);

                xmlOut.WriteAttributeString("apiDanhNhauIP", apiDanhNhauIP);
                xmlOut.WriteAttributeString("apiDanhNhauPort", apiDanhNhauPort.ToString());
                xmlOut.WriteAttributeString("apiDanhNhauKey", apiDanhNhauKey);
                xmlOut.WriteAttributeString("apiDanhNhauPath", apiDanhNhauPath);

                xmlOut.WriteAttributeString("apiPoseIP", apiPoseIP);
                xmlOut.WriteAttributeString("apiPosePort", apiPosePort.ToString());
                xmlOut.WriteAttributeString("apiPoseKey", apiPoseKey);
                xmlOut.WriteAttributeString("apiPosePath", apiPosePath);

                xmlOut.WriteAttributeString("apiBienSoIP", apiBienSoIP);
                xmlOut.WriteAttributeString("apiBienSoPort", apiBienSoPort.ToString());
                xmlOut.WriteAttributeString("apiBienSoKey", apiBienSoKey);
                xmlOut.WriteAttributeString("apiBienSoPath", apiBienSoPath);

                xmlOut.WriteAttributeString("ipMayTinh", ipMayTinh);
                xmlOut.WriteAttributeString("isSuDungTimerChinhXac", isSuDungTimerChinhXac.ToString());
                xmlOut.WriteAttributeString("idMayTinh", idMayTinh.ToString());
                xmlOut.WriteAttributeString("khongHienThiVideo", khongHienThiVideo.ToString());

                xmlOut.WriteEndElement();

                // remember login node
                xmlOut.WriteStartElement("RememberLogin");
                xmlOut.WriteAttributeString("rememberLogin", rememberLogin.ToString());
                xmlOut.WriteAttributeString("login", login);
                xmlOut.WriteAttributeString("password", password);
                xmlOut.WriteEndElement();

                xmlOut.WriteStartElement("LayoutHienThi");
                xmlOut.WriteAttributeString("rongPanelCamera", rongPanelCamera.ToString());                
                xmlOut.WriteAttributeString("caoPanelDoiTuong", caoPanelDoiTuong.ToString());
                xmlOut.WriteAttributeString("rongPanelKhuonMat", rongPanelKhuonMat.ToString());
                xmlOut.WriteAttributeString("rongPanelBienSo", rongPanelBienSo.ToString());

                xmlOut.WriteEndElement();

                xmlOut.WriteStartElement("FaceServer");
                xmlOut.WriteAttributeString("keyAIFaceMayChu", KeyAIFaceMayChu);
                xmlOut.WriteAttributeString("isCanhBaoKMLa", isCanhBaoKMLa.ToString());
                xmlOut.WriteAttributeString("tokenSyncImage", CryptorEngine.Encrypt(tokenSyncImage, true));
                xmlOut.WriteAttributeString("isNhanDienMauXe", isNhanDienMauXe.ToString());
                xmlOut.WriteAttributeString("useMultiPart", useMultiPart.ToString());
                xmlOut.WriteAttributeString("modelAINguoi", modelAINguoi.ToString());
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

        #region Load Option
        public void LoadOptions()
        {
            try
            {
                DataTable dt = MainForm.configs.databaseConnection.GetTable("select * from tblOption where ID = 0");
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dtr = dt.Rows[0];            
                    soBanGhiPhanTrang = Convert.ToInt32(dtr["SoBanGhiPhanTrang"].ToString());
                    soKhuonMatPhanTrang = Convert.ToInt32(dtr["SoKhuonMatPhanTrang"].ToString());
                    string list_SQL = dtr["ListPhongBan"].ToString();
                    dsPhongBan = JsonConvert.DeserializeObject<List<string>>(list_SQL);
                    list_SQL = dtr["ListChucVu"].ToString();
                    dsChucVu = JsonConvert.DeserializeObject<List<string>>(list_SQL);
                    list_SQL = dtr["ListNhom"].ToString();
                    dsNhom = JsonConvert.DeserializeObject<List<string>>(list_SQL);
                    list_SQL = dtr["ListDiaDiem"].ToString();
                    dsDiaDiem = JsonConvert.DeserializeObject<List<string>>(list_SQL);

                    list_SQL = dtr["ListGhiChuXuLyCanhBao"].ToString();
                    dsGhiChuXuLyCanhBao = JsonConvert.DeserializeObject<List<string>>(list_SQL);

                    thongTinMQTTServer = JsonConvert.DeserializeObject<MQTTCauHinh>(dtr["ThongTinMQTTServer"].ToString());

                    gioiHanLicenseCam = Convert.ToInt32(dtr["GioiHanLicenseCam"].ToString());
             
                    minChieuRongKMPhatHien = Convert.ToInt32(dtr["MinChieuRongKMPhatHien"].ToString());
                    maxChieuRongKMPhatHien = Convert.ToInt32(dtr["MaxChieuRongKMPhatHien"].ToString());
          
                    isKhoaAdamKhiKhongCoSuKien = Convert.ToBoolean(dtr["IsKhoaAdamKhiKhongCoSuKien"].ToString());
                    isLuuFileAnhTruocKhiNhanDang = Convert.ToBoolean(dtr["IsLuuFileAnhTruocKhiNhanDang"].ToString());

                    //string result_XaBon = JsonConvert.SerializeObject(nguongConfidenceEmotion, Newtonsoft.Json.Formatting.Indented);
                    //MessageBox.Show(result_XaBon);
                    string gioiHanEmotion = dtr["NguongConfidenceEmotion"].ToString();
                    if (gioiHanEmotion != "")
                        nguongConfidenceEmotion = JsonConvert.DeserializeObject<NguongConfidenceEmotion>(gioiHanEmotion);
                                             
                    tgGomNhom = Convert.ToInt32(dtr["TGGomNhom"].ToString());
                    isLuuKMKhongCoDacTrung = Convert.ToBoolean(dtr["LuuKMKhongCoDacTrung"].ToString());

                    nguongScoreThapNhat = Convert.ToDouble(dtr["NguongScoreThapNhat"].ToString());
                    nguongScoreCaoNhat = Convert.ToDouble(dtr["NguongScoreCaoNhat"].ToString());
                    nguongChonTrackbarDoiChieu = Convert.ToInt32(dtr["NguongChonTrackbarDoiChieu"].ToString());
                    nguongChonTrackbarDoiChieu2 = Convert.ToInt32(dtr["NguongChonTrackbarDoiChieu2"].ToString());

                    ghKetQuaTrongElasticSearch = Convert.ToInt32(dtr["GHKetQuaTrongElasticSearch"].ToString());
                    soThangLuuDuLieuFaceSearch = Convert.ToInt32(dtr["SoThangLuuDuLieuFaceSearch"].ToString());
                    isGomNhomDoiChieuGiong = Convert.ToBoolean(dtr["IsGomNhomDoiChieuGiong"].ToString());
                    isGomNhomDoiChieuKhac = Convert.ToBoolean(dtr["IsGomNhomDoiChieuKhac"].ToString());
                    diemGHGomNhomDoiChieuKhac = Convert.ToDouble(dtr["DiemGHGomNhomDoiChieuKhac"].ToString());
                    isTuoiGioiTinh = Convert.ToBoolean(dtr["IsTuoiGioiTinh"].ToString());
                    isFaceEmotion = Convert.ToBoolean(dtr["IsCamXuc"].ToString());
                    isFaceKhauTrangKinhRau = Convert.ToBoolean(dtr["IsKhauTrangKinhRau"].ToString());
         
                    isHienKemAnhDangKy = Convert.ToBoolean(dtr["IsHienKemAnhDangKy"].ToString());
                    isDatNguongRiengChoMatRoNet = Convert.ToBoolean(dtr["IsDatNguongRiengChoMatRoNet"].ToString());
                    doRongKMNguong2 = Convert.ToInt32(dtr["DoRongKMNguong2"].ToString());
                    thoiGianHienCanhBaoPopup = Convert.ToInt32(dtr["TGDemNguocCB"].ToString());

                    postRestService = Convert.ToInt32(dtr["PostRestService"].ToString());
                    gioiHanSoHangDoiGuiDenAi = Convert.ToInt32(dtr["SoKMNhanDangThem"].ToString());
                    gioiHanTongThoiGianNhanDang = Convert.ToInt32(dtr["TGKhoaNDSauMoCua"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while get information from tblOption: " + ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error(ex.ToString());
            }
        }
        public void DeleteImage(string path)
        {
            try
            {
                if (path != "" && System.IO.File.Exists(path))
                {

                    System.IO.File.Delete(path);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }

        // cập nhật các tùy chọn
        public void UpdateOption()
        {
            try
            {
                string luuDSPhongBan = JsonConvert.SerializeObject(dsPhongBan, Newtonsoft.Json.Formatting.Indented);
                string luuDSChucVu = JsonConvert.SerializeObject(dsChucVu, Newtonsoft.Json.Formatting.Indented);
                string luuDSNhom = JsonConvert.SerializeObject(dsNhom, Newtonsoft.Json.Formatting.Indented);
                string luuDSDiaDiem = JsonConvert.SerializeObject(dsDiaDiem, Newtonsoft.Json.Formatting.Indented);
                string ttMQTTServer = JsonConvert.SerializeObject(thongTinMQTTServer, Newtonsoft.Json.Formatting.Indented);

                if (!ExecuteCommand("update tblOption set " +
                    "SoBanGhiPhanTrang = " + soBanGhiPhanTrang + ", " +
                    "SoKhuonMatPhanTrang = " + soKhuonMatPhanTrang + " , " +
                    "ListPhongBan = N'" + luuDSPhongBan + "', " +
                    "ListChucVu = N'" + luuDSChucVu + "', " +
                    "ListNhom = N'" + luuDSNhom + "', " +
                    "ListDiaDiem = N'" + luuDSDiaDiem + "', " +
                    "MinChieuRongKMPhatHien = " + minChieuRongKMPhatHien + ", " +
                    "MaxChieuRongKMPhatHien = " + maxChieuRongKMPhatHien + ", " +
                    "TGGomNhom = " + tgGomNhom + ", " +
                    "LuuKMKhongCoDacTrung = '" + isLuuKMKhongCoDacTrung + "', " +
                    "NguongScoreThapNhat = " + nguongScoreThapNhat + ", " +
                    "NguongScoreCaoNhat = " + nguongScoreCaoNhat + ", " +
                    "GHKetQuaTrongElasticSearch = " + ghKetQuaTrongElasticSearch + ", " +
                    "SoThangLuuDuLieuFaceSearch = " + soThangLuuDuLieuFaceSearch + ", " +
                    "NguongChonTrackbarDoiChieu = " + nguongChonTrackbarDoiChieu + ", " +
                    "NguongChonTrackbarDoiChieu2 = " + nguongChonTrackbarDoiChieu2 + ", " +
                    "IsGomNhomDoiChieuGiong = '" + isGomNhomDoiChieuGiong + "', " +
                    "IsGomNhomDoiChieuKhac = '" + isGomNhomDoiChieuKhac + "', " +
                    "DiemGHGomNhomDoiChieuKhac = " + diemGHGomNhomDoiChieuKhac + ", " +
                    "IsTuoiGioiTinh = '" + isTuoiGioiTinh + "', " +
                    "IsHienKemAnhDangKy = '" + isHienKemAnhDangKy + "', " +
                    "IsDatNguongRiengChoMatRoNet = '" + isDatNguongRiengChoMatRoNet + "', " +
                    "DoRongKMNguong2 = " + doRongKMNguong2 + ", " +
                    "ThongTinMQTTServer = N'" + ttMQTTServer + "', " +
                    "TGDemNguocCB = " + thoiGianHienCanhBaoPopup + ", " +         
                    "IsCamXuc = '" + isFaceEmotion + "', " +
                    "SoKMNhanDangThem = '" + gioiHanSoHangDoiGuiDenAi + "', " +
                    "TGKhoaNDSauMoCua = '" + gioiHanTongThoiGianNhanDang + "', " +                    
                    "IsKhauTrangKinhRau = '" + isFaceKhauTrangKinhRau + "' where ID = 0"))
                {
                    MessageBox.Show("Có lỗi lưu dữ liệu");
                }

            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }

        public void UpdateCapNhapThongTinData()
        {
            try
            {
                DateTime dateTime = GetDateTimeFromServer();
                MainForm.thoiGianAutoUpdate = dateTime;
                if (!ExecuteCommand("update tblOption set ThoiGianCoUpdate = '" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "' where ID = 0"))
                {
                    MessageBox.Show("Có lỗi lưu dữ liệu");
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }

        public void UpdateCapNhapThongTinCamera()
        {
            try
            {
                DateTime dateTime = GetDateTimeFromServer();
                MainForm.thoiGianAutoUpdateCamera = dateTime;
                if (!ExecuteCommand("update tblOption set ThoiGianCoUpdateCamera = '" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "' where ID = 0"))
                {
                    MessageBox.Show("Có lỗi lưu dữ liệu");
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }
        #endregion

        #region Load Company Info
        public void LoadCompanyInfo()
        {
            try
            {
                DataTable dt = MainForm.configs.databaseConnection.GetTable("select * from tblCompanyInfo where ID = 0");
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dtr = dt.Rows[0];

                    // read setting
                    companyName = SilverSea.Registration.CryptorEngine.Decrypt(dtr["companyName"].ToString(), true);
                    companyAddress = SilverSea.Registration.CryptorEngine.Decrypt(dtr["companyAddress"].ToString(), true);
                    companyTel = dtr["companyTel"].ToString();
                    companyWebsite = SilverSea.Registration.CryptorEngine.Decrypt(dtr["website"].ToString(), true);
                    if (dtr["logoCompanyImage"] != DBNull.Value)
                    {
                        logoCompanyImage = byteArrayToImage((byte[])dtr["logoCompanyImage"]);
                    }
                    else
                        logoCompanyImage = null;

                    companyNameReport = SilverSea.Registration.CryptorEngine.Decrypt(dtr["companyNameReport"].ToString(), true);
                    companyAddressReport = SilverSea.Registration.CryptorEngine.Decrypt(dtr["companyAddressReport"].ToString(), true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while get information from tblCompanyInfo: " + ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error(ex.ToString());
            }
        }
        public byte[] imageToByteArray(System.Drawing.Image imageIn)
        {
            MemoryStream ms = new MemoryStream();
            imageIn.Save(ms, System.Drawing.Imaging.ImageFormat.Gif);
            return ms.ToArray();
        }
        public Image byteArrayToImage(byte[] byteArrayIn)
        {
            MemoryStream ms = new MemoryStream(byteArrayIn);
            Image returnImage = Image.FromStream(ms);
            return returnImage;
        }

        // cập nhật thông tin về đơn vị sử dụng
        public void UpdateCompanyInfo(string companyName, string companyAddress, string tel, string website, Image logoImage, string companyNameReport, string companyAddressReport)
        {
            #region company info
            string companyName1 = SilverSea.Registration.CryptorEngine.Encrypt(companyName, true);
            string companyAddress1 = SilverSea.Registration.CryptorEngine.Encrypt(companyAddress, true);
            string website1 = SilverSea.Registration.CryptorEngine.Encrypt(website, true);

            string companyNameReport1 = SilverSea.Registration.CryptorEngine.Encrypt(companyNameReport, true);
            string companyAddressReport1 = SilverSea.Registration.CryptorEngine.Encrypt(companyAddressReport, true);

            byte[] logoCompanyByte = SilverSea.Untilities.ByteUntils.GetByteArray(logoImage);
            #endregion

            if (ExecuteCommand("update tblCompanyInfo set companyName = N'" + companyName1 + "', companyAddress = N'" + companyAddress1 + "', companyTel = N'" + tel + "', website = N'" + website1 + "', logoCompanyImage = @LogoCompanyByte, companyNameReport = N'" + companyNameReport1 + "', companyAddressReport = N'" + companyAddressReport1 + "' where ID = 0 ", "LogoCompanyByte", logoCompanyByte))
            {
                this.companyName = companyName;
                this.companyAddress = companyAddress;
                this.companyTel = tel;
                this.companyWebsite = website;
                this.companyNameReport = companyNameReport;
                this.companyAddressReport = companyAddressReport;
            }
            else
            {
                MessageBox.Show("Đã xảy ra lỗi khi cập nhật thông tin về Đơn vị sử dụng");
            }
        }

        #endregion

        #region database config
        // load database config file
        public static void LoadDatabaseConfigFile(string path)
        {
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

                    if (xmlIn.Name != "ImageServer")
                        throw new ApplicationException("");
                    // read setting
                    allowSaveToFTP = Convert.ToBoolean(xmlIn.GetAttribute("allowSaveToFTP"));
                    ipSyncImageServer = xmlIn.GetAttribute("ipSyncImageServer");
                    portSyncImage = Convert.ToInt32(xmlIn.GetAttribute("portSyncImage"));
                    tokenSyncImage = xmlIn.GetAttribute("tokenSyncImage");
                    allowLuuAnhDungDo = Convert.ToBoolean(xmlIn.GetAttribute("allowLuuAnhDungDo"));
                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    if (!string.IsNullOrEmpty(tokenSyncImage))
                    {
                        tokenSyncImage = CryptorEngine.Decrypt(tokenSyncImage, true);
                    }
                    //StaticPool.SaveToLogFile(CryptorEngine.Encrypt("BienBac", true));
                    //StaticPool.SaveToLogFile(CryptorEngine.Encrypt("BienBac@12345", true));
                }
                // catch any exceptions
                catch (Exception ex)
                {
                    //MessageBox.Show("Error while reading database config file: " + ex.ToString());
                    logger.Error(ex.ToString());
                    Application.Restart();
                }
                finally
                {
                    if (xmlIn != null)
                        xmlIn.Close();
                    fs.Close();
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy file cấu hình hệ thống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        public static void LoadDatabaseConfigFile_Cam(string path)
        {
            // check file existance
            if (File.Exists(path))
            {
                FileStream fs = null;
                XmlTextReader xmlIn = null;

                try
                {
                    //string abc = CryptorEngine.Encrypt("Admin123456", true);
                    //Clipboard.SetText(abc);
                    //MessageBox.Show(abc);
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
                    databaseType_Cam = Convert.ToInt32(xmlIn.GetAttribute("databaseType"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for Server node
                    if (xmlIn.Name != "Server")
                        throw new ApplicationException("server node not found!");

                    // read server name
                    databaseServerName_Cam = xmlIn.GetAttribute("server");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for Database node
                    if (xmlIn.Name != "Database")
                        throw new ApplicationException("database node notfound!");

                    databaseName_Cam = xmlIn.GetAttribute("database");

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for Authentication node
                    if (xmlIn.Name != "Authentication")
                        throw new ApplicationException("authentication node notfound!");

                    databaseAuthentication_Cam = Convert.ToInt32(xmlIn.GetAttribute("authentication"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for user name node
                    if (xmlIn.Name != "UserName")
                        throw new ApplicationException("user name node not found!");

                    databaseUserName_Cam = xmlIn.GetAttribute("username");
                    databaseUserName_Cam = CryptorEngine.Decrypt(databaseUserName_Cam, true);
                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for password node
                    if (xmlIn.Name != "Password")
                        throw new ApplicationException("password node not found!");

                    databasePassword_Cam = xmlIn.GetAttribute("password");
                    databasePassword_Cam = CryptorEngine.Decrypt(databasePassword_Cam, true);
                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for enable MARS node
                    if (xmlIn.Name != "EnableMARS")
                        throw new ApplicationException("mars node not found!");

                    databaseEnableMARS_Cam = Convert.ToBoolean(xmlIn.GetAttribute("enableMARS"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();
                }
                // catch any exceptions
                catch (Exception ex)
                {
                    //MessageBox.Show("Error while reading database config file: " + ex.ToString());
                    logger.Error(ex.ToString());
                    Application.Restart();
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
        public static bool CheckDatabaseConnection()
        {
            bool ret = false;

            int index = databaseServerName.IndexOf(@"\");
            if (index >= 0)
            {
                ExecuteCommandSync("net start MSSQL$" + databaseServerName.Substring(index + 1));
            }
            else
            {
                ExecuteCommandSync("net start mssqlserver");
            }

            // database connection
            IConnection connection = null;
            connection = new SqlServerConnection();
            connection.ServerName = databaseServerName;
            connection.DatabaseName = databaseName;
            connection.Authentication = databaseAuthentication;
            connection.UserName = databaseUserName;
            connection.Password = databasePassword;
            connection.EnableMARS = databaseEnableMARS;

            if (!connection.Open())
            {
                ret = false;
            }
            else
            {
                // Closed connection
                connection.Close();
                ret = true;
            }

            return ret;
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
                StaticPool.SaveToLogFile("ExecuteCommandSync error: " + objException.ToString());
            }
        }
        #endregion

        #region nhom user

        public int nextNhomUserID = 0;
        public void LoadNhomUsers()
        {
            nhomUsers.Clear();
            try
            {
                DataTable dt = databaseConnection.GetTable("select * from tblNhomUser order by ID");
                if (dt != null)
                {
                    foreach (DataRow dtr in dt.Rows)
                    {
                        NhomUser nhomUser = new NhomUser();
                        nhomUser.ID = Convert.ToInt32(dtr["ID"].ToString());
                        nhomUser.TenNhom = dtr["TenNhom"].ToString();
                        nhomUser.GhiChu = dtr["GhiChu"].ToString();
                        nhomUser.QuanLyNguoiDung = Convert.ToBoolean(dtr["QuanLyNguoiDung"].ToString());
                        nhomUser.CauHinhHeThong = Convert.ToBoolean(dtr["CauHinhHeThong"].ToString());
                        nhomUser.BaoCaoLog = Convert.ToBoolean(dtr["BaoCaoLog"].ToString());
                        nhomUser.BaoCaoThongKe = Convert.ToBoolean(dtr["BaoCaoThongKe"].ToString());
                        nhomUser.BaoCaoWeb = Convert.ToBoolean(dtr["BaoCaoWeb"].ToString());
                        nhomUser.QuanLyNhanVien = dtr["QuanLyNhanVien"].ToString();

                        nhomUser.BCSuKien = dtr["BCSuKien"].ToString();
                        nhomUser.BCAnhThumbnail = dtr["BCAnhThumbnail"].ToString();
                        nhomUser.BCAnhThumbnail = dtr["BCAnhThumbnail"].ToString();
                        nhomUser.BCDoiChieu = dtr["BCDoiChieu"].ToString();


                        nhomUsers.Add(nhomUser);
                        nextNhomUserID = nhomUser.ID + 1;
                    }
                    dt.Dispose();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading table NhomUser: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error(ex.ToString());
            }
        }

        public void DisplayNhomUsers(DataGridView dataGridView, string currentTenNhom)
        {
            try
            {

                dataGridView.Rows.Clear();
                DataTable dt = databaseConnection.GetTable("select * from tblNhomUser order by TenNhom");
                if (dt != null)
                {
                    int i = 1;
                    dataGridView.Rows.Add(i.ToString(), StaticPool.language != "en-US" ? "TẤT CẢ" : "ALL", "");
                    foreach (DataRow dtr in dt.Rows)
                    {
                        i++;
                        dataGridView.Rows.Add(i.ToString(), dtr["TenNhom"].ToString(), dtr["GhiChu"].ToString());

                        if (dtr["TenNhom"].ToString() == currentTenNhom)
                            dataGridView.CurrentCell = dataGridView[0, i - 1];
                    }
                    dt.Dispose();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading and diplay table NhomUser: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error(ex.ToString());
            }
        }
        public void DisplayNhomUsers(ComboBox cbxTenNhom)
        {
            try
            {
                cbxTenNhom.Items.Clear();
                DataTable dt = databaseConnection.GetTable("select TenNhom from tblNhomUser order by TenNhom");
                if (dt != null)
                {
                    foreach (DataRow dtr in dt.Rows)
                    {
                        cbxTenNhom.Items.Add(dtr["TenNhom"].ToString());
                    }
                    dt.Dispose();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading and diplay table NhomUser: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error(ex.ToString());
            }
        }

        public bool AddNhomUser(NhomUser nhomUser)
        {
            try
            {
                if (ExecuteCommand("insert into tblNhomUser(ID, TenNhom, GhiChu, QuanLyNguoiDung, CauHinhHeThong, BaoCaoLog, BaoCaoThongKe, BaoCaoWeb, QuanLyNhanVien, BCSuKien, BCAnhThumbnail, BCDoiChieu) values (" + nextNhomUserID + ", N'" + nhomUser.TenNhom + "', N'" + nhomUser.GhiChu + "', '" + nhomUser.QuanLyNguoiDung + "', '" + nhomUser.CauHinhHeThong + "', '" + nhomUser.BaoCaoLog + "', '" + nhomUser.BaoCaoThongKe + "', '" + nhomUser.BaoCaoWeb + "', N'" + nhomUser.QuanLyNhanVien + "', N'" + nhomUser.BCSuKien + "', N'" + nhomUser.BCAnhThumbnail + "', N'" + nhomUser.BCDoiChieu + "')"))
                {
                    nhomUser.ID = nextNhomUserID;
                    nhomUsers.Add(nhomUser);
                    nextNhomUserID++;

                    string mota = "Thêm nhóm tài khoản mới " + nhomUser.TenNhom;
                    ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + thisComputerIP + "', '" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                logger.Error(ex.ToString());
            }
            return false;
        }

        public bool EditNhomUser(NhomUser nhomUser, NhomUser nhomUserNew)
        {
            if (ExecuteCommand("update tblNhomUser set TenNhom = N'" + nhomUserNew.TenNhom + "', GhiChu = N'" + nhomUserNew.GhiChu + "', QuanLyNguoiDung = '" + nhomUser.QuanLyNguoiDung + "', CauHinhHeThong = '" + nhomUser.CauHinhHeThong + "', BaoCaoLog = '" + nhomUser.BaoCaoLog + "', BaoCaoThongKe = '" + nhomUser.BaoCaoThongKe + "', BaoCaoWeb = '" + nhomUser.BaoCaoWeb + "', QuanLyNhanVien = N'" + nhomUser.QuanLyNhanVien + "', BCSuKien = N'" + nhomUser.BCSuKien + "', BCAnhThumbnail = N'" + nhomUser.BCAnhThumbnail + "', BCDoiChieu = N'" + nhomUser.BCDoiChieu + "' where ID = " + nhomUser.ID + ""))
            {
                nhomUser = nhomUserNew;
                string mota = "Sửa nhóm User " + nhomUser.TenNhom;
                ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + thisComputerIP + "', '" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                return true;
            }

            return false;
        }

        public bool DeleteNhomUser(NhomUser nhomUser)
        {
            if (nhomUser == nhomUsers.GetNhomUserByID(currentUser.IdNhomUser))
            {
                MessageBox.Show("Không thể xóa Nhóm sử dụng đang đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (MessageBox.Show("Bạn có thực sự muốn xóa Nhóm sử dụng này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (ExecuteCommand("delete from tblNhomUser where ID = " + nhomUser.ID + ""))
                    {
                        nhomUsers.Remove(nhomUser);
                        string mota = "Xóa Nhóm user " + nhomUser.TenNhom;
                        ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + thisComputerIP + "', '" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                        return true;
                    }

                }
            }
            return false;
        }

        #endregion

        #region user
        // Current User
        public User currentUser = null;

        // Load Users
        public int nextUserID = 0;
        public void LoadUsers()
        {
            LoadNhomUsers();

            users.Clear();
            try
            {
                DataTable dt = databaseConnection.GetTable("select * from tblUser order by ID");
                if (dt != null)
                {
                    foreach (DataRow dtr in dt.Rows)
                    {
                        User user = new User();
                        user.ID = Convert.ToInt32(dtr["ID"].ToString());
                        user.Name = dtr["Name"].ToString();
                        user.Login = CryptorEngine.Decrypt(dtr["Logins"].ToString(), true);
                        user.Password = CryptorEngine.Decrypt(dtr["Passwords"].ToString(), true);
                        user.IdNhomUser = Convert.ToInt32(dtr["IDNhomUser"].ToString());
                        user.Description = dtr["Description"].ToString();

                        user.QuanLyNguoiDung = Convert.ToBoolean(dtr["QuanLyNguoiDung"].ToString());
                        user.CauHinhHeThong = Convert.ToBoolean(dtr["CauHinhHeThong"].ToString());
                        user.BaoCaoLog = Convert.ToBoolean(dtr["BaoCaoLog"].ToString());
                        user.BaoCaoThongKe = Convert.ToBoolean(dtr["BaoCaoThongKe"].ToString());
                        user.BaoCaoWeb = Convert.ToBoolean(dtr["BaoCaoWeb"].ToString());
                        user.QuanLyNhanVien = dtr["QuanLyNhanVien"].ToString();
                        user.BCSuKien = dtr["BCSuKien"].ToString();
                        user.BCAnhThumbnail = dtr["BCAnhThumbnail"].ToString();
                        user.BCDoiChieu = dtr["BCDoiChieu"].ToString();

                        users.Add(user);
                        nextUserID = user.ID + 1;
                    }
                    dt.Dispose();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading table User: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error(ex.ToString());
            }
        }

        // Display User
        public void DisplayUsers(DataGridView dataGridView, string currentLogin)
        {
            try
            {
                dataGridView.Rows.Clear();
                DataTable dt = databaseConnection.GetTable("select * from tblUser order by Name");
                if (dt != null)
                {
                    int i = 0;
                    foreach (DataRow dtr in dt.Rows)
                    {
                        i++;
                        int idNhomUser = Convert.ToInt32(dtr["IDNhomUser"].ToString());
                        dataGridView.Rows.Add(i.ToString(), dtr["Name"].ToString(), CryptorEngine.Decrypt(dtr["Logins"].ToString(), true), nhomUsers.GetNhomUserByID(idNhomUser).TenNhom, dtr["Description"].ToString());

                        if (CryptorEngine.Decrypt(dtr["Logins"].ToString(), true) == currentLogin)
                            dataGridView.CurrentCell = dataGridView[0, i - 1];
                    }
                    dt.Dispose();
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }

        public void DisplayUsers(DataGridView dataGridView, string currentLogin, int idNhomUser)
        {
            try
            {
                dataGridView.Rows.Clear();
                DataTable dt = databaseConnection.GetTable("select * from tblUser where IDNhomUser = " + idNhomUser + " order by Name");
                if (dt != null)
                {
                    int i = 0;
                    foreach (DataRow dtr in dt.Rows)
                    {
                        i++;
                        dataGridView.Rows.Add(i.ToString(), dtr["Name"].ToString(), CryptorEngine.Decrypt(dtr["Logins"].ToString(), true), nhomUsers.GetNhomUserByID(idNhomUser).TenNhom, dtr["Description"].ToString());

                        if (CryptorEngine.Decrypt(dtr["Logins"].ToString(), true) == currentLogin)
                            dataGridView.CurrentCell = dataGridView[0, i - 1];
                    }
                    dt.Dispose();
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }

        // Add User
        public bool AddUser(User user)
        {
            if (ExecuteCommand("insert into tblUser(ID, Name, Logins, Passwords, IDNhomUser, Description, QuanLyNguoiDung, CauHinhHeThong, BaoCaoLog, BaoCaoThongKe, BaoCaoWeb, QuanLyNhanVien, BCSuKien, BCAnhThumbnail, BCDoiChieu, LoginWeb, PasswordWeb) values (" + nextUserID + ", N'" + user.Name + "', N'" + CryptorEngine.Encrypt(user.Login, true) + "', N'" + CryptorEngine.Encrypt(user.Password, true) + "', " + user.IdNhomUser + ", N'" + user.Description + "', '" + user.QuanLyNguoiDung + "', '" + user.CauHinhHeThong + "', '" + user.BaoCaoLog + "', '" + user.BaoCaoThongKe + "', '" + user.BaoCaoWeb + "', N'" + user.QuanLyNhanVien + "', N'" + user.BCSuKien + "', N'" + user.BCAnhThumbnail + "', N'" + user.BCDoiChieu + "', N'" + NodeJSWebEncrypt(user.Login) + "', N'" + NodeJSWebEncrypt(user.Password) + "')"))
            {
                user.ID = nextUserID;
                users.Add(user);
                nextUserID++;

                string mota = "Thêm tài khoản mới " + user.Name;
                ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                return true;
            }

            return false;
        }

        // Edit User
        public bool EditUser(User user, User userNew)
        {
            if (ExecuteCommand("update tblUser set Name = N'" + userNew.Name + "', Logins = N'" + CryptorEngine.Encrypt(userNew.Login, true) + "', Passwords = N'" + CryptorEngine.Encrypt(userNew.Password, true) + "', IDNhomUser = " + userNew.IdNhomUser + ", Description = N'" + userNew.Description + "', QuanLyNguoiDung = '" + user.QuanLyNguoiDung + "', CauHinhHeThong = '" + user.CauHinhHeThong + "', BaoCaoLog = '" + user.BaoCaoLog + "', BaoCaoThongKe = '" + user.BaoCaoThongKe + "', BaoCaoWeb = '" + user.BaoCaoWeb + "', QuanLyNhanVien = N'" + user.QuanLyNhanVien + "', BCSuKien = N'" + user.BCSuKien + "', BCAnhThumbnail = N'" + user.BCAnhThumbnail + "', BCDoiChieu = N'" + user.BCDoiChieu + "', LoginWeb = N'" + NodeJSWebEncrypt(userNew.Login) + "', PasswordWeb = N'" + NodeJSWebEncrypt(userNew.Password) + "' where ID = " + user.ID + ""))
            {
                user = userNew;
                string mota = "Sửa tài khoản " + user.Name;
                ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                return true;
            }

            return false;
        }

        // Delete User
        public bool DeleteUser(User user)
        {
            if (user == currentUser)
            {
                MessageBox.Show("Không thể xóa Người sử dụng đang đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (MessageBox.Show("Bạn có thực sự muốn xóa Người sử dụng này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (ExecuteCommand("delete from tblUser where ID = " + user.ID + ""))
                    {
                        users.Remove(user);
                        string mota = "Xóa tài khoản mới " + user.Name;
                        ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                        return true;
                    }

                }
            }
            return false;
        }

        // ChangePassword
        public bool ChangePassword(string newPassword)
        {
            if (ExecuteCommand("update tblUser set Passwords = N'" + CryptorEngine.Encrypt(newPassword, true) + "' where ID = " + currentUser.ID + ""))
            {
                currentUser.Password = newPassword;
                string mota = "Đổi mật khẩu " + currentUser.Name;
                ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                return true;
            }
            return false;
        }

        // Display User
        public void DisplayUsers(ComboBox cbxUser, bool isHienTatCa)
        {
            try
            {
                cbxUser.Items.Clear();
                if (isHienTatCa)
                    cbxUser.Items.Add("Tất cả");

                DataTable dt = databaseConnection.GetTable("select * from tblUser order by Name");
                if (dt != null)
                {
                    foreach (DataRow dtr in dt.Rows)
                    {
                        cbxUser.Items.Add(dtr["Name"].ToString());
                    }
                    dt.Dispose();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading and diplay table User: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error(ex.ToString());
            }
        }
        #endregion

        #region Nhan vien
        public void LoadNhanviens()
        {
            nhanViens.Clear();
            try
            {
                DataTable dt = databaseConnection.GetTable("select * from tblNhanVien order by ID");
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dtr in dt.Rows)
                    {
                        NhanVien nhanVien = new NhanVien();
                        nhanVien.ID = Convert.ToInt32(dtr["ID"].ToString());
                        nhanVien.MaDinhDanh = dtr["MaDinhDanh"].ToString();
                        nhanVien.HoTen = dtr["HoTen"].ToString();
                        nhanVien.NamSinh = dtr["NamSinh"].ToString();
                        nhanVien.GioiTinh = Convert.ToInt16(dtr["GioiTinh"].ToString());
                        nhanVien.DienThoai = dtr["DienThoai"].ToString();
                        nhanVien.DiaChi = dtr["DiaChi"].ToString();
                        nhanVien.MaSoNhanVien = dtr["MaSoNhanVien"].ToString();
                        nhanVien.ChucVu = dtr["ChucVu"].ToString();
                        nhanVien.PhongBan = dtr["PhongBan"].ToString();
                        nhanVien.DonVi = dtr["DonVi"].ToString();
                        nhanVien.GhiChu = dtr["GhiChu"].ToString();

                        string thongTinKhuonMat = dtr["ThongTinKhuonMat"].ToString();
                        if (thongTinKhuonMat != "" && thongTinKhuonMat.Contains('[') && thongTinKhuonMat.Contains(']'))
                        {
                            nhanVien.ThongTinKhuonMat = JsonConvert.DeserializeObject<List<JsonAnhKhuonMat>>(thongTinKhuonMat);

                            for (int i = 0; i < nhanVien.ThongTinKhuonMat.Count; i++)
                            {
                                JsonAnhKhuonMat jsonAnhXeThang = nhanVien.ThongTinKhuonMat[i];
                                if (jsonAnhXeThang.anhChinh)
                                {
                                    nhanVien.FileAnhKhuonMatChinh = jsonAnhXeThang.fileAnh;
                                    //break;
                                }
                            }
                        }

                        nhanVien.NguongChonTrackbarDoiChieu = Convert.ToInt32(dtr["NguongChonTrackbarDoiChieu"].ToString());
                        if (nhanVien.NguongChonTrackbarDoiChieu == 0)
                            nhanVien.NguongChonTrackbarDoiChieu = 1;
                        if (nhanVien.NguongChonTrackbarDoiChieu > 99)
                            nhanVien.NguongChonTrackbarDoiChieu = 99;

                        nhanVien.GioiHanDiemDoiChieu = Convert.ToInt32(dtr["GioiHanDiemDoiChieu"].ToString());

                        if (!string.IsNullOrEmpty(dtr["SoLanNhanDangLapLai"].ToString()))
                        {
                            nhanVien.SoLanNhanDangLapLai = Convert.ToInt32(dtr["SoLanNhanDangLapLai"].ToString());
                        }
                            
                        nhanVien.KhongSoSanhSaiLech = Convert.ToBoolean(dtr["KhongSoSanhSaiLech"].ToString()); 
                        nhanVien.IsKhoaNhanVien = Convert.ToBoolean(dtr["IsKhoaNhanVien"].ToString());
                        nhanVien.IsGioiHanMoCua = Convert.ToBoolean(dtr["IsGioiHanMoCua"].ToString());
                        nhanVien.ListIndexCameraMoCua = dtr["ListIndexCameraMoCua"].ToString();
                        nhanVien.IDLichMoCua = Convert.ToInt32(dtr["IDLichMoCua"].ToString());
                        nhanVien.ADAcount = dtr["ADAcount"].ToString();
                        nhanVien.BienSo = dtr["BienSo"].ToString();
                        nhanVien.BietDanh = dtr["BietDanh"].ToString();
                        nhanVien.VuViec = dtr["VuViec"].ToString();
                        nhanVien.Nhom = dtr["Nhom"].ToString();
                        nhanVien.NgayPhatLenhTruyTim = DateTime.Now;
                        nhanVien.DonViTruyTim = dtr["DonViTruyTim"].ToString();
                        nhanVien.LyDoTruyTim = dtr["LyDoTruyTim"].ToString();
                        nhanVien.DonViCanCanhBao = dtr["DonViCanCanhBao"].ToString();

                        if (!string.IsNullOrEmpty(dtr["BlackList"].ToString()))
                        {
                            nhanVien.BlackList = Convert.ToInt16(dtr["BlackList"].ToString());
                        }
                        nhanVien.BlackListGroupName = dtr["BlackListGroupName"].ToString();
                        if (!string.IsNullOrEmpty(dtr["WhiteList"].ToString()))
                        {
                            nhanVien.WhiteList = Convert.ToInt16(dtr["WhiteList"].ToString());
                        }
                        nhanVien.WhiteListGroupName = dtr["WhiteListGroupName"].ToString();
                        if (!string.IsNullOrEmpty(dtr["Status"].ToString()))
                        {
                            nhanVien.Status = Convert.ToInt16(dtr["Status"].ToString());
                        }
                        nhanVien.Description = dtr["Description"].ToString();


                        nhanViens.Add(nhanVien);                  
                    }

                    dt.Dispose();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                //logger.Error(ex.ToString());
            }
        }

        public bool AddNhanVien(NhanVien nhanVien)
        {
            try
            {
                string commandString = "INSERT INTO tblNhanVien (" +
                                    "MaDinhDanh, " +
                                    "HoTen, " +
                                    "NamSinh, " +
                                    "GioiTinh, " +
                                    "DienThoai, " +
                                    "DiaChi, " +
                                    "MaSoNhanVien, " +
                                    "ChucVu, " +
                                    "PhongBan, " +
                                    "DonVi, " +
                                    "GhiChu, " +
                                    "FileAnhKhuonMatChinh, " +
                                    "ThongTinKhuonMat, " +
                                    "NguongChonTrackbarDoiChieu, " +
                                    "GioiHanDiemDoiChieu, " +
                                    "SoLanNhanDangLapLai, " +
                                    "KhongSoSanhSaiLech, " +
                                    "IsKhoaNhanVien, " +
                                    "IsGioiHanMoCua, " +
                                    "ListIndexCameraMoCua, " +
                                    "IDLichMoCua, " +
                                    "ADAcount, " +
                                    "BienSo, " +
                                    "BietDanh, " +
                                    "VuViec, " +
                                    "Nhom, " +
                                    "NgayPhatLenhTruyTim," +
                                    "DonViTruyTim, " +
                                    "LyDoTruyTim, " +
                                    "DonViCanCanhBao, " +
                                    "BlackList, " +
                                    "BlackListGroupName, " +
                                    "WhiteList, " +
                                    "WhiteListGroupName, " +
                                    "Status," +
                                    " Description) VALUES (" +
                                    "N'" + nhanVien.MaDinhDanh + "', " +
                                    "N'" + nhanVien.HoTen + "', " +
                                    "N'" + nhanVien.NamSinh + "', " +
                                    "  " + nhanVien.GioiTinh + ", " +
                                    " '" + nhanVien.DienThoai + "', " +
                                    "N'" + nhanVien.DiaChi + "', " +
                                    "N'" + nhanVien.MaSoNhanVien + "', " +
                                    "N'" + nhanVien.ChucVu + "', " +
                                    "N'" + nhanVien.PhongBan + "', " +
                                    "N'" + nhanVien.DonVi + "', " +
                                    "N'" + nhanVien.GhiChu + "', " +
                                    "N'" + nhanVien.FileAnhKhuonMatChinh + "', " +
                                    "N'" + JsonConvert.SerializeObject(nhanVien.ThongTinKhuonMat, Newtonsoft.Json.Formatting.Indented) + "', " +
                                    "  " + nhanVien.NguongChonTrackbarDoiChieu + ", " +
                                    "  " + nhanVien.GioiHanDiemDoiChieu + ", " +
                                    "  " + nhanVien.SoLanNhanDangLapLai + ", " +
                                    " '" + nhanVien.KhongSoSanhSaiLech + "', " +
                                    " '" + nhanVien.IsKhoaNhanVien + "', " +
                                    " '" + nhanVien.IsGioiHanMoCua + "', " +
                                    "N'" + nhanVien.ListIndexCameraMoCua + "', " +
                                    "  " + nhanVien.IDLichMoCua + ", " +
                                    "N'" + nhanVien.ADAcount + "', " +
                                    "N'" + nhanVien.BienSo + "', " +
                                    "N'" + nhanVien.BietDanh + "', " +
                                    "N'" + nhanVien.VuViec + "', " +
                                    "N'" + nhanVien.Nhom + "', " +
                                    " '" + nhanVien.NgayPhatLenhTruyTim.ToString("yyyy-MM-dd HH:mm:ss.000") + "'," +
                                    "N'" + nhanVien.DonViTruyTim + "' ," +
                                    "N'" + nhanVien.LyDoTruyTim + "' ," +
                                    "N'" + nhanVien.DonViCanCanhBao + "', " +
                                    "  " + nhanVien.BlackList + ", " +
                                    "N'" + nhanVien.BlackListGroupName + "' ," +
                                    "  " + nhanVien.WhiteList + ", " +
                                    "N'" + nhanVien.WhiteListGroupName + "' ," +
                                    "  " + nhanVien.Status + ", " +
                                    "N'" + nhanVien.Description + "')";

                Int64 idTable = -1;
                if (ExecuteCommand(commandString + ";SELECT SCOPE_IDENTITY()", ref idTable))
                {
                    nhanVien.ID = (Int32)idTable;
                    nhanViens.Add(nhanVien);      

                    string mota = "Thêm mới thông tin nhân viên, họ tên " + nhanVien.HoTen + ", điện thoại: " + nhanVien.DienThoai + ", phòng ban: " + nhanVien.PhongBan;
                    MainForm.configs.ExecuteCommand("INSERT INTO tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) VALUES (" +
                                                        " '" + MainForm.configs.thisComputerIP + "'," +
                                                        " '" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "'," +
                                                        " '" + MainForm.configs.currentUser.Login + "', " +
                                                        "N'" + MainForm.configs.currentUser.Name + "', " +
                                                        "N'" + mota + "', '')");

                    //luu vao ElasticSearch
                    if (nhanVien.ThongTinKhuonMat != null && nhanVien.ThongTinKhuonMat.Count > 0)
                    {
                        //xoa thong tin khuon mat da luu truoc
                        if (XoaFaceDangKyElastic(nhanVien.ID.ToString()))
                        {
                      
                            for (int i = 0; i < nhanVien.ThongTinKhuonMat.Count; i++)
                            {
                                string fileanh = nhanVien.ThongTinKhuonMat[i].fileAnh;
                                if (fileanh != "")// && File.Exists(fileanh + "DacDiemAI"))
                                {                                 
                                    ThemDuLieuDoiTuongVaoElastic(fileanh, nhanVien.ID.ToString(), nhanVien.HoTen);
                                }
                            }
                        }
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return false;
        }

        public bool ThemDuLieuDoiTuongVaoElastic(string fileanh, string iddoituong, string tendoituong)
        {
            try
            {
                Stopwatch st = new Stopwatch();
                st.Start();
                string diaChi = "http://" + IPMayChu + ":" + apiFacePort.ToString();
                var client = new RestSharp.RestClient(diaChi);

                client.Timeout = 60000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/DangKyKhuonMatAI0",
                    Method = RestSharp.Method.POST
                };

                ObjectRequestRegAIFace ttRequet = new ObjectRequestRegAIFace();
                ttRequet.reg_img_path = fileanh;
                ttRequet.face_id = iddoituong;
                ttRequet.face_name = tendoituong;
                ttRequet.reg_mode = 0;
                ttRequet.key = KeyAIFaceMayChu;
                request.AddJsonBody(ttRequet);

                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK && response.Content == "ok")
                {
                    //MessageBox.Show(response.Content);
                    st.Stop();
                    logger.Information("ThemDuLieuDoiTuongVaoElastic: " + st.ElapsedMilliseconds.ToString() + "ms");
                    return true;
                }
                else
                {
                    st.Stop();
                    logger.Information("Loi ThemDuLieuDoiTuongVaoElastic  " + st.ElapsedMilliseconds.ToString());
                    MessageBox.Show("có lỗi kết nối service AI");
                    return false;
                }               
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                return false;
            }
        }

        public bool XoaFaceDangKyElastic(string iddoituong)
        {
            try
            {
                //string diaChi = "http://" + Configuration.IPMayChu + ":5500/api/";
                string diaChi = "http://" + IPMayChu + ":" + apiFacePort.ToString();         
                var client = new RestSharp.RestClient(diaChi);

                client.Timeout = 60000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/DangKyKhuonMatAI0",
                    Method = RestSharp.Method.POST
                };

                ObjectRequestRegAIFace ttRequet = new ObjectRequestRegAIFace();
                //ttRequet.reg_img_path = fileanh;
                ttRequet.face_id = iddoituong;
                ttRequet.face_name = "";
                ttRequet.reg_mode = 2;
                ttRequet.key = KeyAIFaceMayChu;

                request.AddJsonBody(ttRequet);

                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK && response.Content == "ok")
                {
                    return true;
                }
                else
                {
                    MessageBox.Show("có lỗi kết nối service AI");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());

                return false;
            }
        }

        public bool XoaAllFaceDangKyElastic()
        {
            try
            {
                //string diaChi = "http://" + Configuration.IPMayChu + ":5500/api/";
                string diaChi = "http://" + IPMayChu + ":" + apiFacePort.ToString();
                var client = new RestSharp.RestClient(diaChi);

                client.Timeout = 60000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/DangKyKhuonMatAI0",
                    Method = RestSharp.Method.POST
                };

                ObjectRequestRegAIFace ttRequet = new ObjectRequestRegAIFace();
                //ttRequet.reg_img_path = fileanh;
                //ttRequet.face_id = iddoituong;
                //ttRequet.face_name = "";
                ttRequet.reg_mode = 3;
                ttRequet.key = KeyAIFaceMayChu;

                request.AddJsonBody(ttRequet);

                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK && response.Content == "ok")
                {
                    return true;
                }
                else
                {
                    MessageBox.Show("có lỗi kết nối service AI");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());

                return false;
            }
        }

        public bool EditNhomNhanVien(NhanVien nhanVien_Moi)
        {
            try
            {
                if (ExecuteCommand("UPDATE tblNhanVien SET Nhom = N'" + nhanVien_Moi.Nhom + "' WHERE ID = " + nhanVien_Moi.ID + ""))
                {
                    //Log
                    string mota = "Sửa thông tin nhóm, họ tên " + nhanVien_Moi.HoTen;
                    MainForm.configs.ExecuteCommand("INSERT INTO tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) VALUES (" +
                                                       " '" + MainForm.configs.thisComputerIP + "'," +
                                                       " '" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "'," +
                                                       " '" + MainForm.configs.currentUser.Login + "', " +
                                                       "N'" + MainForm.configs.currentUser.Name + "', " +
                                                       "N'" + mota + "', '')");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());

                return false;
            }
        }

        public bool EditNhanVien(NhanVien nhanVien_Moi)
        {
            try
            {
                string thongTinKhuonMat = JsonConvert.SerializeObject(nhanVien_Moi.ThongTinKhuonMat, Newtonsoft.Json.Formatting.Indented);
                string commandString = "UPDATE tblNhanVien SET " +
                                    "MaDinhDanh = N'" + nhanVien_Moi.MaDinhDanh + "', " +
                                    "HoTen = N'" + nhanVien_Moi.HoTen + "', " +
                                    "NamSinh = N'" + nhanVien_Moi.NamSinh + "', " +
                                    "GioiTinh = " + nhanVien_Moi.GioiTinh + ", " +
                                    "DienThoai = '" + nhanVien_Moi.DienThoai + "', " +
                                    "DiaChi = N'" + nhanVien_Moi.DiaChi + "', " +
                                    "MaSoNhanVien = N'" + nhanVien_Moi.MaSoNhanVien + "', " +
                                    "ChucVu = N'" + nhanVien_Moi.ChucVu + "', " +
                                    "PhongBan = N'" + nhanVien_Moi.PhongBan + "', " +
                                    "DonVi = N'" + nhanVien_Moi.DonVi + "', " +
                                    "GhiChu = N'" + nhanVien_Moi.GhiChu + "', " +
                                    "FileAnhKhuonMatChinh = N'" + nhanVien_Moi.FileAnhKhuonMatChinh + "', " +
                                    "ThongTinKhuonMat = N'" + JsonConvert.SerializeObject(nhanVien_Moi.ThongTinKhuonMat, Newtonsoft.Json.Formatting.Indented) + "', " +
                                    "NguongChonTrackbarDoiChieu = " + nhanVien_Moi.NguongChonTrackbarDoiChieu + ", " +
                                    "GioiHanDiemDoiChieu = " + nhanVien_Moi.GioiHanDiemDoiChieu + ", " +
                                    "SoLanNhanDangLapLai = " + nhanVien_Moi.SoLanNhanDangLapLai + ", " +
                                    "KhongSoSanhSaiLech = '" + nhanVien_Moi.KhongSoSanhSaiLech + "', " +
                                    "IsKhoaNhanVien = '" + nhanVien_Moi.IsKhoaNhanVien + "', " +
                                    "IsGioiHanMoCua = '" + nhanVien_Moi.IsGioiHanMoCua + "', " +
                                    "ListIndexCameraMoCua = N'" + nhanVien_Moi.ListIndexCameraMoCua + "', " +
                                    "IDLichMoCua = " + nhanVien_Moi.IDLichMoCua + ", " +
                                    "ADAcount = N'" + nhanVien_Moi.ADAcount + "', " +
                                    "BienSo = N'" + nhanVien_Moi.BienSo + "', " +
                                    "BietDanh = N'" + nhanVien_Moi.BietDanh + "', " +
                                    "VuViec = N'" + nhanVien_Moi.VuViec + "', " +
                                    "Nhom = N'" + nhanVien_Moi.Nhom + "', " +
                                    "NgayPhatLenhTruyTim = '" + nhanVien_Moi.NgayPhatLenhTruyTim.ToString("yyyy-MM-dd HH:mm:ss.000") + "'," +
                                    "DonViTruyTim = N'" + nhanVien_Moi.DonViTruyTim + "' ," +
                                    "LyDoTruyTim = N'" + nhanVien_Moi.LyDoTruyTim + "' ," +
                                    "DonViCanCanhBao = N'" + nhanVien_Moi.DonViCanCanhBao + "', " +
                                    "BlackList = " + nhanVien_Moi.BlackList + ", " +
                                    "BlackListGroupName = N'" + nhanVien_Moi.BlackListGroupName + "' ," +
                                    "WhiteList = " + nhanVien_Moi.WhiteList + ", " +
                                    "WhiteListGroupName = N'" + nhanVien_Moi.WhiteListGroupName + "' ," +
                                    "Status = " + nhanVien_Moi.Status + ", " +
                                    "Description = N'" + nhanVien_Moi.Description + "' " +
                                    "WHERE ID = " + nhanVien_Moi.ID + "";
                if (ExecuteCommand(commandString))
                {
                    //Log
                    string mota = "Sửa thông tin nhân viên, họ tên " + nhanVien_Moi.HoTen;
                    MainForm.configs.ExecuteCommand("INSERT INTO tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) VALUES (" +
                                                       " '" + MainForm.configs.thisComputerIP + "'," +
                                                       " '" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "'," +
                                                       " '" + MainForm.configs.currentUser.Login + "', " +
                                                       "N'" + MainForm.configs.currentUser.Name + "', " +
                                                       "N'" + mota + "', '')");
                    //luu vao ElasticSearch
                    if (nhanVien_Moi.ThongTinKhuonMat != null && nhanVien_Moi.ThongTinKhuonMat.Count > 0)
                    {
                        //xoa thong tin khuon mat da luu truoc
                        if (XoaFaceDangKyElastic(nhanVien_Moi.ID.ToString()))
                        {
                            for (int i = 0; i < nhanVien_Moi.ThongTinKhuonMat.Count; i++)
                            {
                                string fileanh = nhanVien_Moi.ThongTinKhuonMat[i].fileAnh;
                                if (fileanh != "" && File.Exists(fileanh + "DacDiemAI"))
                                    ThemDuLieuDoiTuongVaoElastic(fileanh, nhanVien_Moi.ID.ToString(), nhanVien_Moi.HoTen);
                            }
                        }
                    }

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());

                return false;
            }
        }

        public bool DeleteNhanVien(NhanVien nhanVien)
        {
            if (ExecuteCommand("DELETE FROM tblNhanVien WHERE ID = " + nhanVien.ID + ""))
            {

                nhanViens.Remove(nhanVien);

                string mota = "Xoá thông tin nhân viên, họ tên " + nhanVien.HoTen;
                MainForm.configs.ExecuteCommand("INSERT INTO tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) VALUES (" +
                                                       " '" + MainForm.configs.thisComputerIP + "'," +
                                                       " '" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "'," +
                                                       " '" + MainForm.configs.currentUser.Login + "', " +
                                                       "N'" + MainForm.configs.currentUser.Name + "', " +
                                                       "N'" + mota + "', '')");

                XoaFaceDangKyElastic(nhanVien.ID.ToString());

                return true;
            }

            return false;
        }

        #endregion

        #region diemGS
        public void LoadDiemGS()
        {
            try
            {
                diemGSs.Clear();
                string commandString = "select * from tblDiemGS order by ID";
                DataTable table = databaseConnection.GetTable(commandString);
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

                                DiemGS diemGiamSat = new DiemGS();
                                diemGiamSat.ID = Convert.ToInt32(dtr["ID"].ToString());
                                diemGiamSat.MaSoDiemGS =  Convert.ToInt32(dtr["MaSoDiemGS"].ToString());
                                diemGiamSat.TenDiemGS =  dtr["TenDiemGS"].ToString();
                                diemGiamSat.MoTaDiemGS =  dtr["MoTaDiemGS"].ToString();
                                diemGiamSat.MaSoHuongGS = Convert.ToInt32(dtr["MaSoHuongGS"].ToString());
                                diemGiamSat.MoTaHuongGS =  dtr["MoTaHuongGS"].ToString();
                                diemGiamSat.DonViQuanLy =  dtr["DonViQuanLy"].ToString();
                                diemGiamSat.GhiChu =  dtr["GhiChu"].ToString();
                                diemGiamSat.TenTinhThanh =  dtr["TenTinhThanh"].ToString();
                                diemGiamSat.TenQuanHuyen =  dtr["TenQuanHuyen"].ToString();
                                diemGiamSat.TenPhuongXa =  dtr["TenPhuongXa"].ToString();
                                diemGiamSat.TenTuyenDuong =  dtr["TenTuyenDuong"].ToString();

                                diemGiamSat.DiaChiGPSGoogle =  dtr["DiaChiGPSGoogle"].ToString();
                                diemGiamSat.ToaDoGPS =  dtr["ToaDoGPS"].ToString();
                                diemGiamSat.KinhDo = Convert.ToDouble(dtr["KinhDo"].ToString());
                                diemGiamSat.ViDo = Convert.ToDouble(dtr["ViDo"].ToString());

                                if (dtr["AnhBanDo"] != DBNull.Value)
                                {
                                    diemGiamSat.AnhBanDo = byteArrayToImage((byte[])dtr["AnhBanDo"]);
                                }
                                else
                                    diemGiamSat.AnhBanDo = null;

                                diemGiamSat.CoChuGPS = Convert.ToInt32(dtr["CoChuGPS"].ToString());

                                diemGiamSat.DonViKhaiThac =  dtr["DonViKhaiThac"].ToString();
                                diemGiamSat.IPDiemGiamSat =  dtr["IPDiemGiamSat"].ToString();
                                diemGiamSat.IPMayVMS =  dtr["IPMayVMS"].ToString();
                                diemGiamSat.IPMayXuLy =  dtr["IPMayXuLy"].ToString();
                                diemGiamSat.ThuMucLuuAnh =  dtr["ThuMucLuuAnh"].ToString();
                                diemGiamSat.TrangThaiSuDung = Convert.ToInt32(dtr["TrangThaiSuDung"].ToString());

                                diemGSs.Add(diemGiamSat);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi truy cập CSDL/LoadDiemGiamSats(): " + ex.Message);
                            logger.Error(ex.ToString());
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                logger.Error("Error while loading and diplay table tblDiemGS: " + ex.Message);
            }
        }
        public bool AddDiemGS(DiemGS diemGiamSat)
        {
            try
            {
                int maSoDiemGS = diemGiamSat.MaSoDiemGS;
                string tenDiemGS = diemGiamSat.TenDiemGS;
                string moTaDiemGS = diemGiamSat.MoTaDiemGS;
                int maSoHuongGS = diemGiamSat.MaSoHuongGS;
                string moTaHuongGS = diemGiamSat.MoTaHuongGS;
                string donViQuanLy = diemGiamSat.DonViQuanLy;
                string ghiChu = diemGiamSat.GhiChu;
                string tenTinhThanh = diemGiamSat.TenTinhThanh;
                string tenQuanHuyen = diemGiamSat.TenQuanHuyen;
                string tenPhuongXa = diemGiamSat.TenPhuongXa;
                string tenTuyenDuong = diemGiamSat.TenTuyenDuong;

                byte[] anhBanDo = SilverSea.Untilities.ByteUntils.GetByteArray(diemGiamSat.AnhBanDo);
                int coChuGPS = diemGiamSat.CoChuGPS;

                string diaChiGPSGoogle = diemGiamSat.DiaChiGPSGoogle;
                string toaDoGPS = diemGiamSat.ToaDoGPS;
                string kinhDo = diemGiamSat.KinhDo.ToString();
                string viDo = diemGiamSat.ViDo.ToString();


                string donViKhaiThac = diemGiamSat.DonViKhaiThac;
                string ipDiemGiamSat = diemGiamSat.IPDiemGiamSat;
                string ipMayVMS = diemGiamSat.IPMayVMS;
                string ipMayXuLy = MainForm.configs.ipMayTinh;
                string thuMucLuuAnh = diemGiamSat.ThuMucLuuAnh;
                int trangThaiSuDung = diemGiamSat.TrangThaiSuDung;


                string mota = "Thêm điểm giám sát " + diemGiamSat.MaSoDiemGS.ToString() + "--" + diemGiamSat.TenDiemGS;
                MainForm.configs.databaseConnection.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");



                string commandString = "insert into tblDiemGS (MaSoDiemGS, TenDiemGS, MoTaDiemGS, MaSoHuongGS, MoTaHuongGS," +
                        " DonViQuanLy, GhiChu,TenTinhThanh,TenQuanHuyen,TenPhuongXa,TenTuyenDuong," +
                        " AnhBanDo,CoChuGPS,DiaChiGPSGoogle,ToaDoGPS,KinhDo,ViDo,DonViKhaiThac," +
                        " IPDiemGiamSat,IPMayVMS,IPMayXuLy,ThuMucLuuAnh,TrangThaiSuDung) values ("
                        + maSoDiemGS + ", N'" + tenDiemGS + "', N'" + moTaDiemGS + "'," + maSoHuongGS + ", N'" + moTaHuongGS + "', N'"
                        + donViQuanLy + "', N'" + ghiChu + "', N'" + tenTinhThanh + "',N'" + tenQuanHuyen + "', N'" + tenPhuongXa + "', N'" + tenTuyenDuong 
                        + "',@pAnhBanDoByte," + coChuGPS + ",N'" + diaChiGPSGoogle + "', N'" + toaDoGPS + "', N'" + kinhDo  +"', N'" + viDo + "', N'" + donViKhaiThac 
                        + "',N'" + ipDiemGiamSat + "', N'" + ipMayVMS + "', N'" + ipMayXuLy + "',  N'" + thuMucLuuAnh + "', " + trangThaiSuDung + ")";

                if (ExecuteCommand(commandString,"pAnhBanDoByte", anhBanDo))
                {
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                logger.Error(ex.ToString());
                return false;
            }
        }

        // edit vehicle
        public bool EditDiemGS(DiemGS diemGiamSat, DiemGS diemGiamSatNew)
        {
            try {

                int maSoDiemGS = diemGiamSatNew.MaSoDiemGS;
                string tenDiemGS = diemGiamSatNew.TenDiemGS;
                string moTaDiemGS = diemGiamSatNew.MoTaDiemGS;
                int maSoHuongGS = diemGiamSatNew.MaSoHuongGS;
                string moTaHuongGS = diemGiamSatNew.MoTaHuongGS;
                string donViQuanLy = diemGiamSatNew.DonViQuanLy;
                string ghiChu = diemGiamSatNew.GhiChu;
                string tenTinhThanh = diemGiamSatNew.TenTinhThanh;
                string tenQuanHuyen = diemGiamSatNew.TenQuanHuyen;
                string tenPhuongXa = diemGiamSatNew.TenPhuongXa;
                string tenTuyenDuong = diemGiamSatNew.TenTuyenDuong;

                byte[] anhBanDo = SilverSea.Untilities.ByteUntils.GetByteArray(diemGiamSatNew.AnhBanDo);
                int coChuGPS = diemGiamSatNew.CoChuGPS;

                string diaChiGPSGoogle = diemGiamSatNew.DiaChiGPSGoogle;
                string toaDoGPS = diemGiamSatNew.ToaDoGPS;
                string kinhDo = diemGiamSatNew.KinhDo.ToString();
                string viDo = diemGiamSatNew.ViDo.ToString();


                string donViKhaiThac = diemGiamSatNew.DonViKhaiThac;
                string ipDiemGiamSat = diemGiamSatNew.IPDiemGiamSat;
                string ipMayVMS = diemGiamSatNew.IPMayVMS;
                string ipMayXuLy = MainForm.configs.ipMayTinh;
                string thuMucLuuAnh = diemGiamSatNew.ThuMucLuuAnh;
                int trangThaiSuDung = diemGiamSatNew.TrangThaiSuDung;

                string commandString = "update tblDiemGS set "+
                    "MaSoDiemGS = " + maSoDiemGS + ","+
                    "TenDiemGS = N'" + tenDiemGS + "'," +
                    "MoTaDiemGS = N'" + moTaDiemGS + "'," +
                    "MaSoHuongGS = " + maSoHuongGS + "," +
                    "MoTaHuongGS = N'" + moTaHuongGS + "'," +
                    "DonViQuanLy = N'" + donViQuanLy + "'," +
                    "GhiChu = N'" + ghiChu + "'," +
                    "TenTinhThanh = N'" + tenTinhThanh + "'," +
                    "TenQuanHuyen = N'" + tenQuanHuyen + "'," +
                    "TenPhuongXa = N'" + tenPhuongXa + "'," +
                    "TenTuyenDuong = N'" + tenTuyenDuong + "'," +
                    "AnhBanDo = @pAnhBanDo," +
                    "CoChuGPS = " + coChuGPS + "," +
                    "DiaChiGPSGoogle = N'" + diaChiGPSGoogle + "'," +
                    "ToaDoGPS = N'" + toaDoGPS + "'," +
                    "KinhDo = N'" + kinhDo + "'," +
                    "ViDo = N'" + viDo + "'," +
                    "DonViKhaiThac = N'" + donViKhaiThac + "'," +
                    "IPDiemGiamSat = N'" + ipDiemGiamSat + "'," +
                    "IPMayVMS = N'" + ipMayVMS + "'," +
                    "IPMayXuLy = N'" + ipMayXuLy + "'," +
                    "ThuMucLuuAnh = N'" + thuMucLuuAnh + "'," +
                    "TrangThaiSuDung = " + trangThaiSuDung + " where ID = " + diemGiamSat.ID + "";

                if (ExecuteCommand(commandString, "pAnhBanDo", anhBanDo))
                {
                    diemGiamSat = diemGiamSatNew;
                    string mota = "Sửa điểm giám sát " + diemGiamSat.TenDiemGS;
                    ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
                return false;
            }

        }

        // delete vehicle
        public bool DeleteDiemGS(DiemGS diemGiamSat)
        {
            try
            {
                string mota = "xóa điểm giám sát " + diemGiamSat.MaSoDiemGS.ToString() +"--" + diemGiamSat.TenDiemGS;
                MainForm.configs.databaseConnection.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");
                string commandString = "delete from tblDiemGS where ID = " + diemGiamSat.ID + "";
                if (ExecuteCommand(commandString))
                {
                    diemGSs.Remove(diemGiamSat);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                logger.Error("Error while loading and diplay tblDiemGS: " + ex.Message);
                return false;
            }
        }

        public List<ThongTinDiemGSTheoCam> GetDatasourceCamera()
        {
            List<ThongTinDiemGSTheoCam> thongTinDiemGSTheoCams = new List<ThongTinDiemGSTheoCam>();
            LoadDiemGiamSat(ref thongTinDiemGSTheoCams);

            ThongTinDiemGSTheoCam root = new ThongTinDiemGSTheoCam();
            root.ID = 0;
            root.TenCam = "---Tất cả---";
            thongTinDiemGSTheoCams.Insert(0, root);

            return thongTinDiemGSTheoCams;
        }
        #endregion

        #region vehicle
        // load vehicle, danh sách đen, đặc biệt
        public void LoadVehicle()
        {
            try
            {
                vehicles.Clear();
                string commandString = "select * from tblVehicle where Status = 0 order by ID";
                DataTable table = databaseConnection.GetTable(commandString);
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
                                Vehicle vehicle = new Vehicle();

                                vehicle.ID = Convert.ToInt32(dtr["ID"].ToString());
                                vehicle.PlateNumber = dtr["PlateNumber"].ToString();

                                if (!dtr.IsNull("VehicleType"))
                                {
                                    vehicle.VehicleType = dtr["VehicleType"].ToString();
                                }
                                if (!dtr.IsNull("VehicleColor"))
                                    vehicle.VehicleColor = dtr["VehicleColor"].ToString();

                                if (!dtr.IsNull("VehicleBrand"))
                                    vehicle.VehicleBrand = dtr["VehicleBrand"].ToString();

                                if (!dtr.IsNull("VehicleModel"))
                                    vehicle.VehicleModel = dtr["VehicleModel"].ToString();

                                if (!dtr.IsNull("VehicleGroup"))
                                    vehicle.VehicleGroup = dtr["VehicleGroup"].ToString();

                                if (!dtr.IsNull("VehicleDetailInfo"))
                                    vehicle.VehicleDetailInfo = dtr["VehicleDetailInfo"].ToString();
                                if (!dtr.IsNull("OwnerCode"))
                                    vehicle.OwnerCode = dtr["OwnerCode"].ToString();

                                if (!dtr.IsNull("OwnerName"))
                                    vehicle.OwnerName = dtr["OwnerName"].ToString();

                                vehicle.OwnerBirthday = new DateTime (1970,1,1);

                                if (!dtr.IsNull("OwnerBirthday"))
                                    if (!string.IsNullOrEmpty(dtr["OwnerBirthday"].ToString()))
                                {
                                    vehicle.OwnerBirthday = Convert.ToDateTime(dtr["OwnerBirthday"].ToString());
                                }

                                if (!dtr.IsNull("OwnerSex"))
                                    if (dtr["OwnerSex"].ToString() != null && dtr["OwnerSex"].ToString() != "")
                                {
                                    vehicle.OwnerSex = Convert.ToInt16(dtr["OwnerSex"].ToString());
                                }

                                if (!dtr.IsNull("OwnerPhone"))
                                    vehicle.OwnerPhone = dtr["OwnerPhone"].ToString();

                                if (!dtr.IsNull("OwnerAddress"))
                                    vehicle.OwnerAddress = dtr["OwnerAddress"].ToString();

                                if (!dtr.IsNull("OwnerGroup"))
                                    vehicle.OwnerGroup = dtr["OwnerGroup"].ToString();

                                if (!dtr.IsNull("OwnerCompany"))
                                    vehicle.OwnerCompany = dtr["OwnerCompany"].ToString();

                                if (!dtr.IsNull("OwnerDepartment"))
                                    vehicle.OwnerDepartment = dtr["OwnerDepartment"].ToString();

                                if (!dtr.IsNull("OwnerDetailInfo"))
                                    vehicle.OwnerDetailInfo = dtr["OwnerDetailInfo"].ToString();

                                if (!dtr.IsNull("Nhom"))
                                    vehicle.Nhom = dtr["Nhom"].ToString();

                                if (!dtr.IsNull("NgayPhatLenhTruyTim"))
                                    vehicle.DatePhatLenhTruyTim = Convert.ToDateTime(dtr["NgayPhatLenhTruyTim"].ToString());

                                if (!dtr.IsNull("DonViTruyTim"))
                                    vehicle.DonViTruyTim = dtr["DonViTruyTim"].ToString();

                                if (!dtr.IsNull("LyDoTruyTim"))
                                    vehicle.LyDoTruyTim = dtr["LyDoTruyTim"].ToString();
                                if (!dtr.IsNull("DonViCanCanhBao"))
                                    vehicle.DonViCanCanhBao = dtr["DonViCanCanhBao"].ToString();
                                if (!dtr.IsNull("BlackList"))
                                    if (dtr["BlackList"].ToString() != null && dtr["BlackList"].ToString() != "")
                                {
                                    vehicle.BlackList = Convert.ToInt16(dtr["BlackList"].ToString());
                                }
                                if (!dtr.IsNull("BlackListGroupName"))
                                    vehicle.BlackListGroupName = dtr["BlackListGroupName"].ToString();
                                if (!dtr.IsNull("WhiteList"))
                                    if (dtr["WhiteList"].ToString() != null && dtr["WhiteList"].ToString() != "")
                                {
                                    vehicle.WhiteList = Convert.ToInt16(dtr["WhiteList"].ToString());
                                }
                                if (!dtr.IsNull("WhiteListGroupName"))
                                    vehicle.WhiteListGroupName = dtr["WhiteListGroupName"].ToString();
                                if (!dtr.IsNull("Status"))
                                    if (dtr["Status"].ToString() != null && dtr["Status"].ToString() != "") 
                                { 
                                    vehicle.Status = Convert.ToInt16(dtr["Status"].ToString()); 
                                }
                                if (!dtr.IsNull("Description"))
                                    vehicle.Description = dtr["Description"].ToString();

                                vehicles.Add(vehicle);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi truy cập CSDL/LoadVehicle(): " + ex.Message);
                            logger.Error(ex.ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Error while loading and diplay table User: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error("Error while loading and diplay table User: " + ex.Message);
            }
        }

        // add vehicle
        public bool AddVehicle(string plateNumber, string vehicleType, string vehicleColor, string vehicleBrand, string vehicleModel, string vehicleGroup, string vehicleDetailInfo, 
            string ownerCode, string ownerName, DateTime ownerBirthday, int ownerSex, string ownerPhone, string ownerAddress, string ownerGroup, string ownerCompany, string ownerDepartment, string ownerDetailInfo,
            string nhom, DateTime ngayPhatLenhTruyTim, string donViTruyTim, string lyDoTruyTim, string donViCanCanhBao, int blackList, string blackListGroupName, int whiteList, string whiteListGroupName, int status, string description)
        {


            try
            {
                if (status == 0)
                {
                    string mota = "thêm biển số đen " + plateNumber;
                    MainForm.configs.databaseConnection.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");
                }
                else
                {
                    string mota = "thêm biển số đặc biệt " + plateNumber;
                    MainForm.configs.databaseConnection.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");
                }
                string commandString = "INSERT INTO tblVehicle (PlateNumber, VehicleType, VehicleColor, VehicleBrand, VehicleModel, VehicleGroup, VehicleDetailInfo, "+
                                                                "OwnerCode, OwnerName,OwnerBirthday,OwnerSex, OwnerPhone, OwnerAddress, OwnerGroup, OwnerCompany, OwnerDepartment, OwnerDetailInfo, " +
                                                                "Nhom, NgayPhatLenhTruyTim, DonViTruyTim, LyDoTruyTim,DonViCanCanhBao, BlackList, BlackListGroupName, WhiteList, WhiteListGroupName, Status, Description) "+
                                         "VALUES ('" + plateNumber + "',"+
                                                " N'" + vehicleType + "'," +
                                                " N'" + vehicleColor + "'," +
                                                " N'" + vehicleBrand + "'," +
                                                " N'" + vehicleModel + "'," +
                                                " N'" + vehicleGroup + "'," +
                                                " N'" + vehicleDetailInfo + "'," +
                                                " N'" + ownerCode + "'," +
                                                " N'" + ownerName + "',"+
                                                "  '" + ownerBirthday.ToString("yyyy-MM-dd HH:mm:ss") + "'," +
                                                "   " + ownerSex + ", " +
                                                " N'" + ownerPhone + "'," +
                                                " N'" + ownerAddress + "',"+
                                                " N'" + ownerGroup + "'," +
                                                " N'" + ownerCompany + "', " +
                                                " N'" + ownerDepartment + "', " +
                                                " N'" + ownerDetailInfo + "', " +
                                                " N'" + nhom + "' , " +
                                                "  '" + ngayPhatLenhTruyTim.ToString("yyyy-MM-dd HH:mm:ss") + "',"+
                                                " N'" + donViTruyTim + "' ,"+
                                                " N'" + lyDoTruyTim + "' ,"+
                                                " N'" + donViCanCanhBao + "' ," +
                                                "   " + blackList + ", " +
                                                " N'" + blackListGroupName + "' ," +
                                                "   " + whiteList + ", " +
                                                " N'" + whiteListGroupName + "' ," +
                                                "   " + status + ", "+
                                                " N'" + description + "')";
                //Console.WriteLine(commandString);
                logger.Information(commandString);
                
                if (ExecuteCommand(commandString))
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
                return false;
            }
        }
        public bool AddVehicle(Vehicle vehicle)
        {
            try
            {

                string plateNumber = vehicle.PlateNumber;
                string vehicleType = vehicle.VehicleType;
                string vehicleColor = vehicle.VehicleColor;
                string vehicleBrand = vehicle.VehicleBrand;
                string vehicleModel = vehicle.VehicleModel;
                string vehicleGroup = vehicle.VehicleGroup;
                string vehicleDetailInfo = vehicle.VehicleDetailInfo;
                string ownerCode = vehicle.OwnerCode;
                string ownerName = vehicle.OwnerName;
                DateTime ownerBirthday = vehicle.OwnerBirthday;
                int ownerSex = vehicle.OwnerSex;
                string ownerPhone = vehicle.OwnerPhone;
                string ownerAddress = vehicle.OwnerAddress;
                string ownerGroup = vehicle.OwnerGroup;
                string ownerCompany = vehicle.OwnerCompany;
                string ownerDepartment = vehicle.OwnerDepartment;
                string ownerDetailInfo = vehicle.OwnerDetailInfo;
                string nhom = vehicle.Nhom;
                DateTime ngayPhatLenhTruyTim = vehicle.DatePhatLenhTruyTim;
                string donViTruyTim = vehicle.DonViTruyTim;
                string lyDoTruyTim = vehicle.LyDoTruyTim;
                string donViCanCanhBao = vehicle.DonViCanCanhBao;
                int blackList = vehicle.BlackList;
                string blackListGroupName = vehicle.BlackListGroupName;
                int whiteList = vehicle.WhiteList;
                string whiteListGroupName = vehicle.WhiteListGroupName;
                int status = vehicle.Status;
                string description = vehicle.Description;

                
                if (status == 0)
                {
                    string mota = "thêm biển số đen " + plateNumber;
                    MainForm.configs.databaseConnection.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                }
                else
                {
                    string mota = "thêm biển số đặc biệt " + plateNumber;
                    MainForm.configs.databaseConnection.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                }
                string commandString = "INSERT INTO tblVehicle (PlateNumber, VehicleType, VehicleColor, VehicleBrand, VehicleModel, VehicleGroup, VehicleDetailInfo, " +
                                                                               "OwnerCode, OwnerName, OwnerBirthday, OwnerSex, OwnerPhone, OwnerAddress, OwnerGroup, OwnerCompany, OwnerDepartment, OwnerDetailInfo, " +
                                                                               "Nhom, NgayPhatLenhTruyTim, DonViTruyTim, LyDoTruyTim, DonViCanCanhBao, BlackList, BlackListGroupName, WhiteList, WhiteListGroupName, Status, Description) " +
                                                        "VALUES ('" + plateNumber + "'," +
                                                               " N'" + vehicleType + "'," +
                                                               " N'" + vehicleColor + "'," +
                                                               " N'" + vehicleBrand + "'," +
                                                               " N'" + vehicleModel + "'," +
                                                               " N'" + vehicleGroup + "'," +
                                                               " N'" + vehicleDetailInfo + "'," +
                                                               " N'" + ownerCode + "'," +
                                                               " N'" + ownerName + "'," +
                                                               "  '" + ownerBirthday.ToString("yyyy-MM-dd HH:mm:ss.000") + "'," +
                                                               "   " + ownerSex + ", " +
                                                               " N'" + ownerPhone + "'," +
                                                               " N'" + ownerAddress + "'," +
                                                               " N'" + ownerGroup + "'," +
                                                               " N'" + ownerCompany + "', " +
                                                               " N'" + ownerDepartment + "', " +
                                                               " N'" + ownerDetailInfo + "', " +
                                                               " N'" + nhom + "', " +
                                                               "  '" + ngayPhatLenhTruyTim.ToString("yyyy-MM-dd HH:mm:ss.000") + "'," +
                                                               " N'" + donViTruyTim + "' ," +
                                                               " N'" + lyDoTruyTim + "' ," +
                                                               " N'" + donViCanCanhBao + "' ," +
                                                               "   " + blackList + ", " +
                                                               " N'" + blackListGroupName + "' ," +
                                                               "   " + whiteList + ", " +
                                                               " N'" + whiteListGroupName + "' ," +
                                                               "   " + status + ", " +
                                                               " N'" + description + "')";                //Console.WriteLine(commandString);
                                                                                                          //logger.Warn(commandString);
                Int64 idTable = -1;
                if (ExecuteCommand(commandString + ";SELECT SCOPE_IDENTITY()", ref idTable))
                    //if (ExecuteCommand(commandString))
                {
                    vehicle.ID = (Int32)idTable;
                    vehicles.Add(vehicle);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
                return false;
            }
        }
        
        // edit vehicle
        public bool EditVehicle(Vehicle currentVehicle,
                                string plateNumber, string vehicleType, string vehicleColor, string vehicleBrand, string vehicleModel, string vehicleGroup, string vehicleDetailInfo,
                                string ownerCode, string ownerName,DateTime ownerBirthday, int ownerSex, string ownerPhone, string ownerAddress, string ownerGroup, string ownerCompany, string ownerDepartment, string ownerDetailInfo,
                                string nhom, DateTime ngayPhatLenhTruyTim, string donViTruyTim, string lyDoTruyTim, string donViCanCanhBao, int blackList, string blackListGroupName, int whiteList, string whiteListGroupName, int status, string description
                                )
        {
            try
            {
                if (status == 0)
                {
                    string mota = "sửa biển số đen " + plateNumber;
                    MainForm.configs.databaseConnection.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                }
                else
                {
                    string mota = "sửa biển số đặc biệt " + plateNumber;
                    MainForm.configs.databaseConnection.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                }

                string commandString = "UPDATE tblVehicle SET " +
                                            "PlateNumber = '" + plateNumber + "'," +
                                            "VehicleType = N'" + vehicleType + "'," +
                                            "VehicleColor = N'" + vehicleColor + "'," +
                                            "VehicleBrand = N'" + vehicleBrand + "'," +
                                            "VehicleModel = N'" + vehicleModel + "'," +
                                            "VehicleGroup = N'" + vehicleGroup + "'," +
                                            "VehicleDetailInfo = N'" + vehicleDetailInfo + "'," +

                                            "OwnerCode = N'" + ownerCode + "', " +
                                            "OwnerName = N'" + ownerName + "', " +
                                            "OwnerBirthday = '" + ownerBirthday.ToString("yyyy-MM-dd HH:mm:ss.000") + "', " +
                                            "OwnerSex = " + ownerSex + ", " +
                                            "OwnerPhone = N'" + ownerPhone + "', " +
                                            "OwnerAddress = N'" + ownerAddress + "', " +
                                            "OwnerGroup = N'" + ownerGroup + "', " +
                                            "OwnerCompany = N'" + ownerCompany + "', " +
                                            "OwnerDepartment = N'" + ownerDepartment + "', " +
                                            "OwnerDetailInfo = N'" + ownerDetailInfo + "', " +

                                            "Nhom = N'" + nhom + "', " +
                                            "NgayPhatLenhTruyTim = '" + ngayPhatLenhTruyTim.ToString("yyyy-MM-dd HH:mm:ss.000") + "', " +
                                            "DonViTruyTim = N'" + donViTruyTim + "'," +
                                            "LyDoTruyTim = N'" + lyDoTruyTim + "'," +
                                            "DonViCanCanhBao = N'" + donViCanCanhBao + "', " +

                                            "BlackList = " + blackList + ", " +
                                            "BlackListGroupName = N'" + blackListGroupName + "', " +
                                            "WhiteList = " + whiteList + ", " +
                                            "WhiteListGroupName = N'" + whiteListGroupName + "', " +

                                            "Status = " + status + ", " +
                                            "Description = N'" + description + "' " +
                                            "where ID = " + currentVehicle.ID + "";





                if (ExecuteCommand(commandString))
                {
                    currentVehicle.PlateNumber = plateNumber ;

                    currentVehicle.VehicleType = vehicleType ;
                    currentVehicle.VehicleColor = vehicleColor;
                    currentVehicle.VehicleBrand = vehicleBrand ;
                    currentVehicle.VehicleModel = vehicleModel ;
                    currentVehicle.VehicleGroup = vehicleGroup ;
                    currentVehicle.VehicleDetailInfo =  vehicleDetailInfo ;

                    currentVehicle.OwnerCode =  ownerCode  ;
                    currentVehicle.OwnerName =  ownerName  ;
                    currentVehicle.OwnerBirthday = ownerBirthday;
                    currentVehicle.OwnerSex = ownerSex;
                    currentVehicle.OwnerPhone =  ownerPhone ;
                    currentVehicle.OwnerAddress =  ownerAddress  ;
                    currentVehicle.OwnerGroup =  ownerGroup  ;
                    currentVehicle.OwnerCompany =  ownerCompany  ;
                    currentVehicle.OwnerDepartment =  ownerDepartment  ;
                    currentVehicle.OwnerDetailInfo =  ownerDetailInfo  ;

                    currentVehicle.Nhom = nhom;
                    currentVehicle.DatePhatLenhTruyTim =  ngayPhatLenhTruyTim  ;
                    currentVehicle.DonViTruyTim =  donViTruyTim ;
                    currentVehicle.LyDoTruyTim =  lyDoTruyTim ;
                    currentVehicle.DonViCanCanhBao = donViCanCanhBao;

                    currentVehicle.BlackList =  blackList  ;
                    currentVehicle.BlackListGroupName = blackListGroupName ;
                    currentVehicle.WhiteList =  whiteList ;
                    currentVehicle.WhiteListGroupName =  whiteListGroupName ;

                    currentVehicle.Status =  status ;
                    currentVehicle.Description = description;
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
                return false;
            }
        }

        // delete vehicle
        public bool DeleteVehicle(Vehicle vehicle)
        {
            try
            {
                if (vehicle.Status == 0)
                {
                    string mota = "xóa biển số đen " + vehicle.PlateNumber;
                    MainForm.configs.databaseConnection.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                }
                else
                {
                    string mota = "xóa biển số đặc biệt " + vehicle.PlateNumber;
                    MainForm.configs.databaseConnection.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");

                }

                string commandString = "DELETE FROM tblVehicle WHERE ID = " + vehicle.ID + "";
                if (ExecuteCommand(commandString))
                {
                    vehicles.Remove(vehicle);

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Error while loading and diplay table User: " + ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error("Error while loading and diplay table User: " + ex.Message);
                return false;
            }
        }


        #endregion

        #region delete check in event
        // xóa sự kiện vào
        public bool DeleteEvent_IN_Oto(string currentCardNumber)
        {
            if (ExecuteCommand("DELETE FROM tblEvent_Oto WHERE CardNumber = '" + currentCardNumber + "' order by id desc"))
            { 
                //dữ liệu bảng Temp được xoá tương ứng theo Trigger
                //LogEvent_DeleteVehicleIn(lanXe, ticketName, plateNumber, gioVao);
                return true;
            }
            return false;
        }
        public bool DeleteEvent_IN_Xemay_Dibo(string currentCardNumber)
        {
            if (ExecuteCommand("DELETE top(1) FROM tblEvent_Xemay_DiBo WHERE CardNumber = '" + currentCardNumber + "' order by id desc"))
            {
                return true;
            }
            return false;
        }
        #endregion

        #region play sound file
        public void PlaySoundFile(string alarmFileName)
        {
            try
            {
                if (alarmFileName != "")
                {
                    System.IO.FileInfo fileInfo = new System.IO.FileInfo(alarmFileName);
                    if (fileInfo.Exists && fileInfo.Extension == ".wav")
                    {
                        SoundPlayer soundPlayer = new SoundPlayer();
                        soundPlayer.Play(alarmFileName);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error while play sound file: " + ex.Message);
            }
        }
        #endregion

        #region Set Control Value (Using in Thread Safe)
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
            catch { };
        }

        delegate void SetTextBoxSelectedAllCallback(TextBox control);
        public void SetTextBoxSelectedAll(TextBox control)
        {
            try
            {
                if (control.InvokeRequired)
                {
                    SetTextBoxSelectedAllCallback d = new SetTextBoxSelectedAllCallback(SetTextBoxSelectedAll);
                    control.Invoke(d, new object[] { control });
                }
                else
                {
                    control.SelectAll();
                }
            }
            catch { };
        }

        delegate void SetImagePictureBoxCallback(PictureBox picBox, Image img);
        public void SetImagePictureBox(PictureBox picBox, Image img)
        {
            try
            {
                if (picBox.InvokeRequired)
                {
                    SetImagePictureBoxCallback d = new SetImagePictureBoxCallback(SetImagePictureBox);
                    picBox.Invoke(d, new object[] { picBox, img });
                }
                else
                {
                    picBox.Image = img;
                }
            }
            catch { };
        }

        delegate void SetControlBringToFrontCallBack(Control control);
        public void SetControlBringToFront(Control control)
        {
            try
            {
                if (control.InvokeRequired)
                {
                    SetControlBringToFrontCallBack d = new SetControlBringToFrontCallBack(SetControlBringToFront);
                    control.Invoke(d, new object[] { control });
                }
                else
                {
                    control.BringToFront();
                }
            }
            catch { };
        }

        delegate void SetControlSendToBackCallBack(Control control);
        public void SetControlSendToBack(Control control)
        {
            try
            {
                if (control.InvokeRequired)
                {
                    SetControlSendToBackCallBack d = new SetControlSendToBackCallBack(SetControlSendToBack);
                    control.Invoke(d, new object[] { control });
                }
                else
                {
                    control.SendToBack();
                }
            }
            catch { };
        }

        #endregion


        public Bitmap CropImage(Bitmap img, Rectangle cropArea)
        {
            try
            {
                Bitmap bmpCrop = null;
                if (img != null && cropArea != Rectangle.Empty)
                {
                    using (Bitmap imgNew = new Bitmap(img))
                    {
                        if (cropArea.Width <= img.Width && cropArea.Height <= img.Height)
                        {
                            bmpCrop = new Bitmap(cropArea.Width, cropArea.Height);
                            using (Graphics gph = Graphics.FromImage(bmpCrop))
                            {
                                gph.DrawImage(imgNew, new Rectangle(0, 0, bmpCrop.Width, bmpCrop.Height), cropArea, GraphicsUnit.Pixel);
                                gph.Dispose();
                            }
                        }
                        imgNew.Dispose();
                    }
                }

                GC.Collect();
                return bmpCrop;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                return img;
            }
        }

        public void LoadAnh(string imgURL, PictureBox pic, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                //Configuration.logger.Information(imgURL);
                //MessageBox.Show(imgURL + " " + ipMayXuLy + "=" + IPMayChu);
                if (ipMayXuLy == IPMayChu)
                {
                    string path = imgURL;
                    string path2 = path;
                    //Bitmap bmp = null;
                    //path = "D:\DuLieuAnhKM\2022_Thang_07\13_07_2022\Cam5\214441_889_Cam5BBAI.jpg0.jpg";
                    //path = "D:\DuLieuAnh\2022_Thang_07\13_07_2022\Cam5\214441_889_Cam5BBAI.jpg0.jpg";
                    if (ipMayXuLy != "" && ipMayXuLy != "127.0.0.1" && !imgURL.StartsWith("\\") && !imgURL.StartsWith("http"))
                    {
                        path2 = path.Substring(13);

                        if (httpsImage)
                            path2 = "https://" + ipMayXuLy + $":{portShareImage}/" + path2;
                        else
                            path2 = "http://" + ipMayXuLy + $":{portShareImage}/" + path2;
                        //path2 = "http://" + ipMayXuLy + ":85/" + path2;
                        pic.Load(path2);
                    }
                    else
                        pic.Load(path2);
                }
                else
                {
                    bool useLoaddAsync = false;
                    if (!useLoaddAsync)
                    {
                        pic.Load(imgURL);
                    }
                    else
                    {
                        pic.WaitOnLoad = false;
                        pic.LoadAsync(imgURL);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }

        public Bitmap taiAnh(string path, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                Bitmap bmp = null;
                if (path != "")
                {

                    //path = "D:\DuLieuAnhKM\2022_Thang_07\13_07_2022\Cam5\214441_889_Cam5BBAI.jpg0.jpg";
                    //path = "D:\DuLieuAnh\2022_Thang_07\13_07_2022\Cam5\214441_889_Cam5BBAI.jpg0.jpg";

                    string path2 = path.Substring(13);//mac dinh thu muc la DuLieuAnh
                    //string path2 = path.Substring(15);

                    //if (char.IsDigit(path1[0]))
                    //    path2 = path1;

                    if (httpsImage)
                        path2 = "https://" + ipMayXuLy + $":{portShareImage}/" + path2;
                    else
                        path2 = "http://" + ipMayXuLy + $":{portShareImage}/" + path2;
                    //pic.LoadAsync(path2);
                    //MessageBox.Show(path2);
                    //pic.Load(path2);
                    //MessageBox.Show(path2);
                    Configuration.logger.Information(path2);
                    bmp = DownloadImage(path2, "", "");

                    //SetImagePictureBox(pic, bmp);
                }
                return bmp;
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
                return null;
            }
        }

        public async Task DownloadFileAsync(string path, string ipMayXuLy)
        {
            Action myaction = () => {
                try
                {
                    if (!File.Exists(path))
                    {
                        //D:\DuLieuAnh\2023_Thang_03\13_03_2023\Cam4\044053_000_Cam4_50_1BBAIBS1.jpg
                        string url = path;
                        //string path1 = url.Substring(13);
                        string path2 = url.Substring(13);

                        //if (char.IsDigit(path1[0]))
                        //    path2 = path1;

                        //string path2 = path.Replace("\\DuLieuAnh\\", ":85/");
                        if (httpsImage)
                            path2 = "https://" + ipMayXuLy + $":{portShareImage}/" + path2;
                        else
                            path2 = "http://" + ipMayXuLy + $":{portShareImage}/" + path2;
                        //path2 = "http://" + ipMayXuLy + ":85/" + path2;
                        //Configuration.logger.Information(path2);
                        //Configuration.logger.Information(path);

                        WebRequest req = WebRequest.Create(path2);
                        req.Credentials = new System.Net.NetworkCredential("", "");
                        WebResponse response = req.GetResponse();
                        Stream stream = response.GetResponseStream();

                        using (FileStream outputFileStream = new FileStream(path, FileMode.Create))
                        {
                            stream.CopyTo(outputFileStream);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                    //MessageBox.Show(ex.ToString());
                    //logger.Error(ex.ToString());
                }
            };
            Task task = new Task(myaction);
            task.Start();

            await task;
        }

        public void layDacDiem(string path, ref byte[] dacDiemKM)
        {
            try
            {
                dacDiemKM = null;
                if (path != "" && System.IO.File.Exists(path))
                {
                    dacDiemKM = File.ReadAllBytes(path);
                    ////D:\DuLieuAnh\2018_Thang_02\27_02_2018\115829_996_Oto_LanSPM.Lane.jpg
                    //string path2 = path.Substring(3);
                    //int index = path2.IndexOf(@"\");
                    //path = path2.Substring(index + 1);
                    ////MessageBox.Show(vehicleImagePath);
                    //if (MainForm.configs.sftp.Exists(path))
                    //{
                    //   dacDiemKM = MainForm.configs.sftp.ReadAllBytes(path);
                    //}
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }   

        public Bitmap resizeImage(Bitmap img, int width, int height)
        {
            try
            {
                Bitmap b = new Bitmap(width, height);
                using (Graphics g = Graphics.FromImage(b))
                {
                    g.DrawImage(img, 0, 0, width, height);
                    g.Dispose();
                }
                return b;
            }
            catch
            {
                return null;
            }
        }

        public void LayThongTinKhaiBao()
        {
            try
            {
                LoadDiemGS();

                LoadAppSettingFile();
                LoadOptions();

                LoadUsers();
                LoadNhanviens();
                LoadVehicle();
                LoadCompanyInfo();
                LoadCameras();
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }

        public Bitmap DownloadImage(string url, string dangNhap, string matKhau)
        {
            try
            {
                WebRequest req = WebRequest.Create(url);
                req.Credentials = new System.Net.NetworkCredential(dangNhap, matKhau);
                WebResponse response = req.GetResponse();
                Stream stream = response.GetResponseStream();
                return new Bitmap(stream);
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
            return null;
        }
        public Bitmap DownloadImageRotate(string url, string dangNhap, string matKhau)
        {
            try
            {
                WebRequest req = WebRequest.Create(url);
                req.Credentials = new System.Net.NetworkCredential(dangNhap, matKhau);
                WebResponse response = req.GetResponse();
                Bitmap bmp = new Bitmap(response.GetResponseStream());
                bmp.RotateFlip(RotateFlipType.Rotate90FlipXY);
                return new Bitmap(bmp);
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
            return null;
        }
        public bool CheckDungLuongFreeOCung(string tenOCung, ref double freespace)
        {
            try
            {
                if (tenOCung.StartsWith(@"\\"))
                {
                    DiskInfomation diskInfomation = new DiskInfomation();

                    double free = 0;
                    double total = 0;
                    diskInfomation.GetFree(ref free, ref total);
                    freespace = free;

                    return true;
                }
                else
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

        public void xoaFileTheoDungLuong(bool isHienMessageBox)
        {
            try
            {
                string imageFolderOriginal = Configuration.imageFolder;
                //lay tat ca thu muc yyyy_Thang_MM
                string[] folders = System.IO.Directory.GetDirectories(imageFolderOriginal, "*", System.IO.SearchOption.TopDirectoryOnly);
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
                            MessageBox.Show(folderCuNhat);
                        }
                        else
                        {
                            string[] folderXoas = System.IO.Directory.GetDirectories(folderCuNhat, "*", System.IO.SearchOption.TopDirectoryOnly);
                            //MessageBox.Show(folderXoas.Length.ToString());
                            if (folderXoas.Length > 0)
                            {
                                int count = folderXoas.Length;
                                if (folderXoas.Length > 3)
                                {
                                    count = 3;
                                    for (int i = 0; i < count; i++)
                                    {
                                        //imagePathDel.Enqueue(folderXoas[i]);
                                        MainForm.recycleController.AddFolder(folderXoas[i]);
                                        logger.Information("Xoa du lieu tu dong theo dung luong1: " + folderXoas[i]);
                                    }
                                }
                                else //xoa ca thu muc thang
                                {
                                    //imagePathDel.Enqueue(folderCuNhat);
                                    MainForm.recycleController.AddFolder(folderCuNhat);
                                    logger.Information("Xoa du lieu tu dong theo dung luong2: " + folderCuNhat);
                                }
                            }
                            else //xoa thu muc thang
                            {
                                //imagePathDel.Enqueue(folderCuNhat);
                                MainForm.recycleController.AddFolder(folderCuNhat);
                                logger.Information("1_Xoa du lieu tu dong theo dung luong3: " + folderCuNhat);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }

        #region delete snapshot file
        public void DeleteSnapshotTempFiles()
        {
            try
            {
                foreach (string s in Directory.GetFiles(Application.StartupPath))
                {
                    FileInfo fi = new FileInfo(s);
                    if (fi.Name.StartsWith("tmp_") && (fi.Extension.ToLower() == ".bmp" || fi.Extension.ToLower() == ".jpg"))
                    {
                        File.Delete(s);
                    }
                }
            }
            catch { }
        }
        #endregion

        public void cropAnhRestService(Bitmap bmp, List<KetQuaChonAnh> listKQChonAnh, ref List<Bitmap> listBimaps)
        {
            try
            {
                for (int i = 0; i < listKQChonAnh.Count; i++)
                {
                    int recX = listKQChonAnh[i].recKM.X;
                    int recY = listKQChonAnh[i].recKM.Y;
                    int recWidth = listKQChonAnh[i].recKM.Width;
                    int recHeight = listKQChonAnh[i].recKM.Height;

                    #region mở rộng vùng cắt gương mặt
                    int newRecX = recX - recWidth / 2;
                    int newRecY = recY - recHeight / 2;
                    int newRecWidth = 2 * recWidth;
                    int newRecHeight = 2 * recHeight;
                    if (newRecX < 0)
                        newRecX = 0;
                    if (newRecY < 0)
                        newRecY = 0;
                    if (newRecX + newRecWidth > bmp.Width)
                        newRecWidth = bmp.Width - newRecX;
                    if (newRecY + newRecHeight > bmp.Height)
                        newRecHeight = bmp.Height - newRecY;
                    #endregion

                    Bitmap bmpNew = MainForm.configs.CropImage(bmp, new Rectangle(newRecX, newRecY, newRecWidth, newRecHeight));
                    if (bmpNew != null)
                        listBimaps.Add(bmpNew);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public string GetSyncID()
        {
            string syncID = System.Guid.NewGuid().ToString();
            if (string.IsNullOrEmpty(syncID))
                syncID = DateTime.Now.Ticks.ToString();

            return syncID;
        }

        public void ghiHinhFileMp4(string input, string output)
        {
            try
            {
                //trễ 1giây
                //Thread.Sleep(1500);
                //string input = "http://192.168.10.22:10248/view100/cam1/hls.m3u8";       
                if (input != "" && !File.Exists(output))
                {
                    Process process = new Process();
                    ProcessStartInfo startInfo = new ProcessStartInfo();
                    startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                    startInfo.FileName = "cmd.exe";

                    //startInfo.Arguments = "/c ffmpeg.exe -i " + input + " -t 12 -c:v libx264 -preset veryfast " + output;
                    startInfo.Arguments = "/c ffmpeg.exe -i " + input + " -t 12 -c copy " + output;
                    //ffmpeg.exe -i 
                    process.StartInfo = startInfo;
                    process.Start();
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }

        public Rectangle GetRectangle(Point p1, Point p2)
        {
            int top = Math.Min(p1.Y, p2.Y);
            int bottom = Math.Max(p1.Y, p2.Y);
            int left = Math.Min(p1.X, p2.X);
            int right = Math.Max(p1.X, p2.X);

            Rectangle rect = Rectangle.FromLTRB(left, top, right, bottom);

            return rect;
        }

        #region check format of license plate number bang Regex
        public bool IsLicensePlateNumber(string plateNumber)
        {
            if (!string.IsNullOrEmpty(plateNumber) && plateNumber.Length >= 8 && plateNumber.Contains('-'))
            {
                // 1. car
                string format = "^[0-9]{2}[A-Z]{1}-[0-9]{4,5}$"; // Car: 30A-1234, 30A-12345
                Regex regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 2. motor
                format = "^[0-9]{2}-[A-Z]{1}[1-9]{1}-[0-9]{4,5}$"; // Motor: 30-A1-1234, 30-A1-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 3. car LD
                format = "^[0-9]{2}LD-[0-9]{4,5}$"; // 30LD-1234, 30LD-12345 Xe của các doanh nghiệp có vốn nước ngoài, xe thuê của nước ngoài, xe của Công ty nước ngoài trúng thầu có ký hiệu "LD";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 4. car QĐ
                format = "^[A-Z]{2}-[0-9]{2}-[0-9]{2}$"; // KP-34-56
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 5. motor MĐ
                format = "^[0-9]{2}-MD[1-9]{1}-[0-9]{4,5}$"; // 30-MD1-12345 Xe máy điện có ký hiệu "MĐ";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 6. motor 50cc
                format = "^[0-9]{2}-[A-Z]{2}-[0-9]{4,5}$"; // 30-AB-1234, 30-AB-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 7. car NN
                format = "^[0-9]{2}-[0-9]{3}-NN-[0-9]{2}$"; // 29-636-NN-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 8. car NN old
                format = "^[0-9]{2}-NN-[0-9]{3}-[0-9]{2}$"; // 29-NN-636-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 9. car NG
                format = "^[0-9]{2}-[0-9]{3}-NG-[0-9]{2}$"; // 29-636-NG-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 10. car NG old
                format = "^[0-9]{2}-NG-[0-9]{3}-[0-9]{2}$"; // 29-NG-636-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 11. car QT
                format = "^[0-9]{2}-[0-9]{3}-QT-[0-9]{2}$"; // 29-636-QT-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 12. car QT old
                format = "^[0-9]{2}-QT-[0-9]{3}-[0-9]{2}$"; // 29-QT-636-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 13. car CV
                format = "^[0-9]{2}-[0-9]{3}-CV-[0-9]{2}$"; // 29-636-CV-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 14. KT
                format = "^[0-9]{2}KT-[0-9]{4,5}$"; // 30KT-12345 Xe Quân đội làm kinh tế có ký hiệu "KT";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 15. LA
                format = "^[0-9]{2}LA-[0-9]{4,5}$"; // 30LA-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 16. LB
                format = "^[0-9]{2}LB-[0-9]{4,5}$"; // 30LB-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 17. DA
                format = "^[0-9]{2}DA-[0-9]{4,5}$"; // 30DA-12345 Xe của các Ban quản lý dự án do nước ngoài đầu tư có ký hiệu "DA";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 18. HC
                format = "^[0-9]{2}HC-[0-9]{4,5}$"; // 30HC-12345 - Ô tô phạm vi hoạt động hạn chế có ký hiệu "HC".
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 19. TD
                format = "^[0-9]{2}TD-[0-9]{4,5}$"; // 30TD-12345 - Xe cơ giới sản xuất, lắp ráp trong nước, được Thủ tướng Chính phủ cho phép triển khai thí điểm có ký hiệu "TĐ"
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 20. MK
                format = "^[0-9]{2}MK-[0-9]{4,5}$"; // 30MK-12345 Máy kéo có ký hiệu "MK";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 21. CD
                format = "^[0-9]{2}CD-[0-9]{4,5}$"; // 30CD-12345 - Xe chuyên dùng của lực lượng Công an nhân dân sử dụng vào mục đích an ninh: Biển số nền màu xanh, chữ và số màu trắng có ký hiệu "CD".
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;
            }
            return false;
        }


        public string IsLicensePlateNumberWithVehicleTyoe(string plateNumber)
        {
            if (!string.IsNullOrEmpty(plateNumber) && plateNumber.Length >= 8 && plateNumber.Contains('-'))
            {
                // 1. car
                string format = "^[0-9]{2}[A-Z]{1}-[0-9]{4,5}$"; // Car: 30A-1234, 30A-12345
                Regex regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car";

                // 2. motor
                format = "^[0-9]{2}-[A-Z]{1}[1-9]{1}-[0-9]{4,5}$"; // Motor: 30-A1-1234, 30-A1-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "motor";

                // 3. car LD
                format = "^[0-9]{2}LD-[0-9]{4,5}$"; // 30LD-1234, 30LD-12345 Xe của các doanh nghiệp có vốn nước ngoài, xe thuê của nước ngoài, xe của Công ty nước ngoài trúng thầu có ký hiệu "LD";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car LD";

                // 4. car QĐ
                format = "^[A-Z]{2}-[0-9]{2}-[0-9]{2}$"; // KP-34-56
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car QĐ";

                // 5. motor MĐ
                format = "^[0-9]{2}-MD[1-9]{1}-[0-9]{4,5}$"; // 30-MD1-12345 Xe máy điện có ký hiệu "MĐ";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "motor MĐ";

                // 6. motor 50cc
                format = "^[0-9]{2}-[A-Z]{2}-[0-9]{4,5}$"; // 30-AB-1234, 30-AB-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "motor 50cc";

                // 7. car NN
                format = "^[0-9]{2}-[0-9]{3}-NN-[0-9]{2}$"; // 29-636-NN-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car NN";

                // 8. car NN old
                format = "^[0-9]{2}-NN-[0-9]{3}-[0-9]{2}$"; // 29-NN-636-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car NN old";

                // 9. car NG
                format = "^[0-9]{2}-[0-9]{3}-NG-[0-9]{2}$"; // 29-636-NG-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car NG";

                // 10. car NG old
                format = "^[0-9]{2}-NG-[0-9]{3}-[0-9]{2}$"; // 29-NG-636-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car NG old";

                // 11. car QT
                format = "^[0-9]{2}-[0-9]{3}-QT-[0-9]{2}$"; // 29-636-QT-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car QT";

                // 12. car QT old
                format = "^[0-9]{2}-QT-[0-9]{3}-[0-9]{2}$"; // 29-QT-636-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car QT old";

                // 13. car CV
                format = "^[0-9]{2}-[0-9]{3}-CV-[0-9]{2}$"; // 29-636-CV-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car CV";

                // 14. KT
                format = "^[0-9]{2}KT-[0-9]{4,5}$"; // 30KT-12345 Xe Quân đội làm kinh tế có ký hiệu "KT";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car KT";

                // 15. LA
                format = "^[0-9]{2}LA-[0-9]{4,5}$"; // 30LA-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car LA";

                // 16. LB
                format = "^[0-9]{2}LB-[0-9]{4,5}$"; // 30LB-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car LB";

                // 17. DA
                format = "^[0-9]{2}DA-[0-9]{4,5}$"; // 30DA-12345 Xe của các Ban quản lý dự án do nước ngoài đầu tư có ký hiệu "DA";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car DA";

                // 18. HC
                format = "^[0-9]{2}HC-[0-9]{4,5}$"; // 30HC-12345 - Ô tô phạm vi hoạt động hạn chế có ký hiệu "HC".
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car HC";

                // 19. TD
                format = "^[0-9]{2}TD-[0-9]{4,5}$"; // 30TD-12345 - Xe cơ giới sản xuất, lắp ráp trong nước, được Thủ tướng Chính phủ cho phép triển khai thí điểm có ký hiệu "TĐ"
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car TD";

                // 20. MK
                format = "^[0-9]{2}MK-[0-9]{4,5}$"; // 30MK-12345 Máy kéo có ký hiệu "MK";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car MK";

                // 21. CD
                format = "^[0-9]{2}CD-[0-9]{4,5}$"; // 30CD-12345 - Xe chuyên dùng của lực lượng Công an nhân dân sử dụng vào mục đích an ninh: Biển số nền màu xanh, chữ và số màu trắng có ký hiệu "CD".
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car CD";
            }
            return "";
        }
        #endregion

        #region mã hoá đồng bộ với Nodejs
        public static string Encrypt(string toEncrypt)
        {
            try
            {
                string keyString = "toiyeubienbac0000000000000000000"; //replace with your key
                string ivString = "toiyeubienbac000"; //replace with your iv

                byte[] key = Encoding.ASCII.GetBytes(keyString);
                byte[] iv = Encoding.ASCII.GetBytes(ivString);



                using (var rijndaelManaged = new RijndaelManaged { Key = key, IV = iv, Mode = CipherMode.CBC })
                {
                    rijndaelManaged.BlockSize = 128;
                    rijndaelManaged.KeySize = 256;

                    //key = File.ReadAllBytes("key");
                    //iv = File.ReadAllBytes("iv");

                    var encryptor = rijndaelManaged.CreateEncryptor(key, iv);
                    var msEncrypt = new MemoryStream();
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    using (var swEncrypt = new StreamWriter(csEncrypt))
                    {
                        swEncrypt.Write(toEncrypt);
                    }

                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
            catch (Exception)
            {
                return "";
            }
        }

        public static string Decrypt(string toDecrypt)
        {
            try
            {
                string keyString = "toiyeubienbac0000000000000000000"; //replace with your key
                string ivString = "toiyeubienbac000"; //replace with your iv

                byte[] key = Encoding.ASCII.GetBytes(keyString);
                byte[] iv = Encoding.ASCII.GetBytes(ivString);

                using (var rijndaelManaged = new RijndaelManaged { Key = key, IV = iv, Mode = CipherMode.CBC })
                {
                    rijndaelManaged.BlockSize = 128;
                    rijndaelManaged.KeySize = 256;
                    using (var memoryStream = new MemoryStream(Convert.FromBase64String(toDecrypt)))
                    {
                        using (var cryptoStream = new CryptoStream(
                            memoryStream,
                            rijndaelManaged.CreateDecryptor(key, iv),
                            CryptoStreamMode.Read))
                        {
                            return new StreamReader(cryptoStream).ReadToEnd();
                        }
                    }
                }
            }
            catch (Exception)
            {
                return "";
            }
        }
        #endregion

        public void LogError(string errorString)
        {
            logger.Error(errorString);
        }

        public void LogError(Exception ex)
        {
            logger.Error(ex.ToString());
        }

        public void LogWarning(string warningString)
        {
            logger.Warning(warningString);
        }

        public void LogInfo(string infoString)
        {
            logger.Information(infoString);
        }

        #region motion detection
        public bool ProcessMotionDetection(
            Camera camera,
            ref MotionDetector detector,
            ref bool isSettingMotionZone,
            ref bool lastMotionState,
            ref long detectionTime,
            ref string motionLevelString,
            ref bool isFirstMotionInSeries)
        {
            bool ret = false;

            try
            {
                if (camera != null && camera.IsRunning && detector != null)
                {
                    Stopwatch st = new Stopwatch();
                    st.Restart();

                    // get current frame
                    Bitmap currentFrame = null;
                    float alarmLevel = 0f;
                    currentFrame = camera.GetCurrentVideoFrame();
                    alarmLevel = (float)camera.MotionAlarmLevel / 1000f;

                    if (currentFrame != null)
                    {
                        if (currentFrame.Width > 400) // nếu cỡ ảnh > 320x240 mới cần resize
                        {
                            // resize lại motion zone theo cỡ ảnh mới
                            if (!isSettingMotionZone)
                            {
                                isSettingMotionZone = true;
                                if (camera.MotionRectangles != null && camera.MotionRectangles.Length >= 1)
                                {
                                    detector.MotionZones = new Rectangle[1] { GetResizeMotionRectangle(camera.MotionRectangles[0], currentFrame.Width, currentFrame.Height) };
                                }
                            }

                            // resize image
                            currentFrame = SilverSea.Untilities.ByteUntils.ResizeBitmap(currentFrame, 320, 240);
                        }

                        if (currentFrame != null)
                        {
                            using (Bitmap bmp = new Bitmap(currentFrame))
                            {
                                AForge.Imaging.UnmanagedImage currentVideoFrame = AForge.Imaging.UnmanagedImage.FromManagedImage(bmp);
                                if (detector != null && currentVideoFrame != null)
                                {
                                    // process frame
                                    float motionLevel = detector.ProcessFrame(currentVideoFrame);

                                    motionLevelString = "M: " + (motionLevel * 1000f).ToString("F1") + "/" + (alarmLevel * 1000f).ToString("F1");

                                    if (motionLevel > alarmLevel)
                                    {
                                        if (lastMotionState == false)
                                        {
                                            isFirstMotionInSeries = true;
                                        }

                                        // update current motion state
                                        lastMotionState = true;
                                    }
                                    else
                                    {
                                        // update current motion state
                                        lastMotionState = false;
                                    }
                                }

                                // release image
                                if (currentVideoFrame != null)
                                {
                                    currentVideoFrame.Dispose();
                                }
                            }

                            currentFrame.Dispose();
                            currentFrame = null;
                        }
                    }

                    st.Stop();
                    detectionTime = st.ElapsedMilliseconds;

                    ret = true;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
            finally
            {
                GC.Collect();
            }

            return ret;
        }

        public Rectangle GetResizeMotionRectangle(Rectangle motionRectangle, int originWidth, int originHeight)
        {
            Rectangle rc = new Rectangle();
            rc.X = motionRectangle.X * 320 / originWidth;
            rc.Y = motionRectangle.Y * 240 / originHeight;
            rc.Width = motionRectangle.Width * 320 / originWidth + 1;
            rc.Height = motionRectangle.Height * 240 / originHeight + 1;
            return rc;
        }
        #endregion

        #region mã hoá đồng bộ với Nodejs
        private string NodeJSWebEncrypt(string toEncrypt)
        {
            try
            {
                string keyString = "toiyeubienbac0000000000000000000"; //replace with your key
                string ivString = "toiyeubienbac000"; //replace with your iv

                byte[] key = Encoding.ASCII.GetBytes(keyString);
                byte[] iv = Encoding.ASCII.GetBytes(ivString);



                using (var rijndaelManaged = new RijndaelManaged { Key = key, IV = iv, Mode = CipherMode.CBC })
                {
                    rijndaelManaged.BlockSize = 128;
                    rijndaelManaged.KeySize = 256;

                    //key = File.ReadAllBytes("key");
                    //iv = File.ReadAllBytes("iv");

                    var encryptor = rijndaelManaged.CreateEncryptor(key, iv);
                    var msEncrypt = new MemoryStream();
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    using (var swEncrypt = new StreamWriter(csEncrypt))
                    {
                        swEncrypt.Write(toEncrypt);
                    }

                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
            catch (Exception)
            {
                return "";
            }
        }

        private string NodeJSWebDecrypt(string toDecrypt)
        {
            try
            {
                string keyString = "toiyeubienbac0000000000000000000"; //replace with your key
                string ivString = "toiyeubienbac000"; //replace with your iv

                byte[] key = Encoding.ASCII.GetBytes(keyString);
                byte[] iv = Encoding.ASCII.GetBytes(ivString);

                using (var rijndaelManaged = new RijndaelManaged { Key = key, IV = iv, Mode = CipherMode.CBC })
                {
                    rijndaelManaged.BlockSize = 128;
                    rijndaelManaged.KeySize = 256;
                    using (var memoryStream = new MemoryStream(Convert.FromBase64String(toDecrypt)))
                    {
                        using (var cryptoStream = new CryptoStream(
                            memoryStream,
                            rijndaelManaged.CreateDecryptor(key, iv),
                            CryptoStreamMode.Read))
                        {
                            return new StreamReader(cryptoStream).ReadToEnd();
                        }
                    }
                }
            }
            catch (Exception)
            {
                return "";
            }
        }
        #endregion

        #region Camera configs
        public tblCamera ConvertCameraToTblCamera(Camera camera)
        {
            tblCamera tbl = new tblCamera();
            try
            {
                tbl.ID = camera.ID;
                tbl.Name = camera.Name + "";
                tbl.VideoSource = camera.VideoSource + "";
                tbl.Chanel = camera.Chanel;
                tbl.StreamIndex = camera.StreamIndex;
                tbl.Login = camera.Login + "";
                string pass = "";
                if (!string.IsNullOrEmpty(camera.Password))
                {
                    pass = CryptorEngine.Encrypt(camera.Password, true);
                }
                tbl.Password = pass;
                tbl.CameraType = camera.CameraType + "";
                tbl.StreamType = camera.StreamType + "";
                tbl.ProtocolType = camera.ProtocolType + "";
                tbl.Resolution = camera.Resolution + "";
                tbl.Quality = camera.Quality + "";
                tbl.FrameRate = camera.FrameRate;
                tbl.EnableDualStream = camera.EnableDualStream;
                tbl.StreamType2 = camera.StreamType2 + "";

                tbl.FlipX = camera.FlipX;
                tbl.FlipY = camera.FlipY;
                tbl.Rotare90 = camera.Rotare90;
                tbl.TextOverlay = camera.TextOverlay + "";
                tbl.TextOverlayColor = camera.TextOverlayColor.Name;
                tbl.TextOverlayLocation = camera.TextOverlayLocation + "";
                tbl.TextOverlaySize = camera.TextOverlaySize;
                tbl.ShowOverlayFrameRate = camera.ShowOverlayFrameRate;
                tbl.DisplayRate = camera.DisplayRate;

                tbl.EnableMotionDetection = camera.EnableMotionDetection;
                tbl.MotionDetectionInterval = camera.MotionDetectionInterval;
                if (tbl.MotionDetectionInterval < 100)
                    tbl.MotionDetectionInterval = 100;
                tbl.MotionAlarmLevel = camera.MotionAlarmLevel;
                tbl.MotionRegions = camera.MotionRegions + "";
                tbl.DisplayMotionRegion = camera.DisplayMotionRegion;

                tbl.UsingDeinterlaceFilter = camera.UsingDeinterlaceFilter;
                tbl.DeinterlaceFilterName = camera.DeinterlaceFilterName + "";
                tbl.UsingPlugins = camera.UsingPlugins;
                tbl.Description = camera.Description + "";

                tbl.LPRRegions = camera.LPRRegions + "";
                tbl.RecognitionRegions = camera.RecognitionRegions + "";
                tbl.MinPlateWidth = camera.MinPlateWidth;
                tbl.MinPlateHeight = camera.MinPlateHeight;
                tbl.MaxPlateWidth = camera.MaxPlateWidth;
                tbl.MaxPlateHeight = camera.MaxPlateHeight;

                tbl.MinFaceWidth = camera.MinFaceWidth;
                tbl.MinFaceHeight = camera.MinFaceHeight;
                tbl.MaxFaceWidth = camera.MaxFaceWidth;
                tbl.MaxFaceHeight = camera.MaxFaceHeight;
                //tbl.MinConfidenceDay = 0;
                //tbl.MinConfidenceNight = 0;

                tbl.GateID = camera.GateID;
                tbl.LaneID = camera.LaneID;
                tbl.LaneDirection = camera.LaneDirection;
                tbl.LaneLocation = camera.LaneLocation + "";
                tbl.LaneDescription = camera.LaneDescription + "";
                tbl.GPS = camera.GPS + "";

                tbl.CaptureMode = camera.CaptureMode;
                tbl.CaptureInterval = camera.CaptureInterval;
                if (tbl.CaptureInterval < 300)
                    tbl.CaptureInterval = 300;

                tbl.Input = camera.Input;
                tbl.TGCX = camera.TGCX;
                tbl.TGN = camera.TGN;

                tbl.EnableExternalANPRServer = camera.EnableExternalANPRServer;
                tbl.ExternalANPRServerIP = camera.ExternalANPRServerIP + "";
                tbl.ExternalANPRServerPort = camera.ExternalANPRServerPort;

                tbl.VideoPath = camera.VideoPath + "";

                tbl.MotionPolygonPointString = camera.MotionPolygonPointString + "";
                tbl.SyncID = camera.LaneDescription;
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString());
            }


            return tbl;
        }
        public Camera ConvertTblCameraToCamera(tblCamera tbl)
        {
            Camera camera1 = new Camera();
            try
            {
                if (tbl == null)
                {
                    return camera1;
                }
                camera1.ID = tbl.ID;
                camera1.Name = tbl.Name + "";
                camera1.VideoSource = tbl.VideoSource + "";
                camera1.Chanel = tbl.Chanel.HasValue ? tbl.Chanel.Value : 0;
                camera1.StreamIndex = tbl.StreamIndex.HasValue ? tbl.StreamIndex.Value : 0;
                camera1.Login = tbl.Login + "";
                string pass = "";
                if (!string.IsNullOrEmpty(tbl.Password))
                {
                    if (IsBase64String(tbl.Password))
                        pass = CryptorEngine.Decrypt(tbl.Password, true);
                    else pass = tbl.Password;
                }
                camera1.Password = pass + "";
                if (!string.IsNullOrEmpty(tbl.CameraType))
                {
                    camera1.CameraType = CameraTypes.GetType(tbl.CameraType + "");
                }
                if (!string.IsNullOrEmpty(tbl.StreamType))
                    camera1.StreamType = StreamTypes.GetType(tbl.StreamType + "");
                if (!string.IsNullOrEmpty(tbl.ProtocolType))
                    camera1.ProtocolType = ProtocolTypes.GetType(tbl.ProtocolType + "");
                camera1.Resolution = tbl.Resolution + "";
                camera1.Quality = tbl.Quality + "";
                camera1.FrameRate = tbl.FrameRate.HasValue ? tbl.FrameRate.Value : 20;
                camera1.EnableDualStream = tbl.EnableDualStream.HasValue ? tbl.EnableDualStream.Value : false;
                if (!string.IsNullOrEmpty(tbl.StreamType2))
                    camera1.StreamType2 = StreamTypes.GetType(tbl.StreamType2 + "");

                camera1.FlipX = tbl.FlipX ?? false;
                camera1.FlipY = tbl.FlipY ?? false;
                camera1.Rotare90 = tbl.Rotare90 ?? false;
                camera1.TextOverlay = tbl.TextOverlay + "";
                if (!string.IsNullOrEmpty(tbl.TextOverlayColor))
                    camera1.TextOverlayColor = System.Drawing.Color.FromName(tbl.TextOverlayColor + "");
                if (!string.IsNullOrEmpty(tbl.TextOverlayLocation))
                    camera1.TextOverlayLocation = TextOverlayLocation.BottomLeft;// (TextOverlayLocation)int.Parse(tbl.TextOverlayLocation + "");
                camera1.TextOverlaySize = tbl.TextOverlaySize ?? 20;
                camera1.ShowOverlayFrameRate = tbl.ShowOverlayFrameRate ?? false;
                camera1.DisplayRate = tbl.DisplayRate ?? 20;

                camera1.EnableMotionDetection = tbl.EnableMotionDetection ?? false;
                camera1.MotionDetectionInterval = tbl.MotionDetectionInterval ?? 500;
                if (camera1.MotionDetectionInterval < 100)
                    camera1.MotionDetectionInterval = 100;
                camera1.MotionAlarmLevel = tbl.MotionAlarmLevel ?? 10;
                camera1.MotionRegions = tbl.MotionRegions + "";
                camera1.DisplayMotionRegion = tbl.DisplayMotionRegion ?? false;

                camera1.UsingDeinterlaceFilter = tbl.UsingDeinterlaceFilter ?? false;
                camera1.DeinterlaceFilterName = tbl.DeinterlaceFilterName + "";
                camera1.UsingPlugins = tbl.UsingPlugins ?? 0;
                camera1.Description = tbl.Description + "";

                camera1.LPRRegions = tbl.LPRRegions + "";
                camera1.RecognitionRegions = tbl.RecognitionRegions + "";
                camera1.MinPlateWidth = tbl.MinPlateWidth ?? 0;
                camera1.MinPlateHeight = tbl.MinPlateHeight ?? 0;
                camera1.MaxPlateWidth = tbl.MaxPlateWidth ?? 0;
                camera1.MaxPlateHeight = tbl.MaxPlateHeight ?? 0;

                camera1.MinFaceWidth = tbl.MinFaceWidth ?? 0;
                camera1.MinFaceHeight = tbl.MinFaceHeight ?? 0;
                camera1.MaxFaceWidth = tbl.MaxFaceWidth ?? 0;
                camera1.MaxFaceHeight = tbl.MaxFaceHeight ?? 0;

                camera1.MinConfidenceDay = 0;
                camera1.MinConfidenceNight = 0;

                camera1.GateID = tbl.GateID ?? 1;
                camera1.LaneID = tbl.LaneID ?? 1;
                camera1.LaneDirection = tbl.LaneDirection ?? 0;
                camera1.LaneLocation = tbl.LaneLocation + "";
                camera1.LaneDescription = tbl.SyncID;// tbl.LaneDescription + "";
                camera1.GPS = tbl.GPS + "";
                camera1.CaptureMode = tbl.CaptureMode ?? 0;
                camera1.CaptureInterval = tbl.CaptureInterval ?? 500;
                if (camera1.CaptureInterval < 300)
                    camera1.CaptureInterval = 300;

                camera1.Input = tbl.Input ?? 0;
                camera1.TGCX = tbl.TGCX ?? 0;
                camera1.TGN = tbl.TGN ?? 0;

                camera1.EnableExternalANPRServer = tbl.EnableExternalANPRServer ?? false;
                camera1.ExternalANPRServerIP = tbl.ExternalANPRServerIP + "";
                camera1.ExternalANPRServerPort = tbl.ExternalANPRServerPort ?? 10238;

                camera1.VideoPath = tbl.VideoPath + "";

                camera1.MotionPolygonPointString = tbl.MotionPolygonPointString + "";

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                StaticPool.SaveToLogFile(ex.ToString());
            }
           
            return camera1;
        }
        private bool IsBase64String(string input)
        {
            if (string.IsNullOrEmpty(input))
                return false;

            // Kiểm tra chuỗi có độ dài hợp lệ và khớp với định dạng Base64
            input = input.Trim();
            return (input.Length % 4 == 0) &&
                   Regex.IsMatch(input, @"^[a-zA-Z0-9\+/]*={0,2}$", RegexOptions.None);
        }
        public void LoadCameras()
        {
            Cameras.Clear();
            tblCameras.Clear();
            iPAddressByChanels.Clear();
            TblCameraBusiness cameraBusiness = new TblCameraBusiness();
            var cameraList = cameraBusiness.GetList().ToList();
            if (cameraList != null)
            {
                for (int i = 0; i < cameraList.Count; i++)
                {
                    tblCamera tbl = cameraList[i];

                    Camera camera1 = ConvertTblCameraToCamera(tbl);

                    Cameras.Add(camera1);
                    tblCameras.Add(tbl);

                    IPAddressByChanel iPAddressByChanel = new IPAddressByChanel();
                    iPAddressByChanel.ID = tbl.ID;
                    iPAddressByChanel.Chanel = tbl.Chanel ?? 0;
                    iPAddressByChanel.IPAddress = tbl.VideoSource;
                    iPAddressByChanels.Add(iPAddressByChanel);
                }
            }
        }
        #endregion

        #region Điểm giám sát mới
        public void LoadDiemGiamSat(ref List<ThongTinDiemGSTheoCam> diemGiamSats_AnNinh)
        {
            try
            {
                diemGiamSats_AnNinh.Clear();

                string commandString = "select * from tblCamera order by ID";
                DataTable table = databaseConnection.GetTable(commandString);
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

                                string gps = "";
                                HieuUngAI hieuUngAI = new HieuUngAI();
                                if (!dtr.IsNull("GPS"))
                                {
                                    hieuUngAI = JsonConvert.DeserializeObject<HieuUngAI>(dtr["GPS"].ToString());
                                    if (hieuUngAI == null)
                                        hieuUngAI = new HieuUngAI();
                                }
                                ThongTinDiemGSTheoCam diemGiamSat = new ThongTinDiemGSTheoCam();
                                diemGiamSat.ID = Convert.ToInt32(dtr["ID"].ToString());
                                if (!dtr.IsNull("Chanel"))
                                    diemGiamSat.Chanel = Convert.ToInt32(dtr["Chanel"].ToString());
                                else diemGiamSat.Chanel = 0;
                                if (!dtr.IsNull("GateID"))
                                    diemGiamSat.IDGate = Convert.ToInt32(dtr["GateID"].ToString());
                                else diemGiamSat.IDGate = 0;
                                diemGiamSat.TenCam = dtr["Name"].ToString();
                                diemGiamSat.IPMayVMS = dtr["VideoSource"].ToString();
                                diemGiamSat.IsCoKM = hieuUngAI.isNDKhuonMat;
                                diemGiamSat.IsCoBS = hieuUngAI.isNDBienSo;
                                diemGiamSat.IsCoDD = hieuUngAI.isDamDong;
                                diemGiamSat.KinhDo = hieuUngAI.kinhDo;
                                diemGiamSat.ViDo = hieuUngAI.viDo;

                                diemGiamSats_AnNinh.Add(diemGiamSat);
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
        #endregion

        public string ConvertPathImageToNetworkLink(string path, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                if (path != "" && path.Length > 15)
                {
                    if (path.StartsWith(@"\\") || path.StartsWith("http"))
                    {
                        return path;
                    }
                    else
                    {
                        string path2 = path.Substring(13);
                        if (httpsImage)
                            path2 = "https://" + ipMayXuLy + $":{portShareImage}/" + path2;
                        else
                            path2 = "http://" + ipMayXuLy + $":{portShareImage}/" + path2;
                        return path2;
                    }
                }
                else
                    return path;
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
                return path;
            }
        }

        public DateTime ConvertDatetimeFromES(string dtString)
        {
            DateTime dt = DateTime.Now; 
            try
            {
                CultureInfo provider = CultureInfo.InvariantCulture;
                string format = "yyyy-MM-ddTHH:mm:ss.fffffff+07:00";
                DateTime.TryParseExact(dtString, format, provider, DateTimeStyles.None, out dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return dt;
        }
        public bool DoesImageExistRemotely(string uriToImage)
        {
            return true;
            //HttpWebRequest request = (HttpWebRequest)WebRequest.Create(uriToImage);

            //request.Method = "HEAD";

            //try
            //{
            //    using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            //    {

            //        if (response.StatusCode == HttpStatusCode.OK)
            //        {
            //            return true;
            //        }
            //        else
            //        {
            //            return false;
            //        }
            //    }
            //}
            //catch (WebException) { return false; }
            //catch
            //{
            //    return false;
            //}
        }

        public async void MoVideoTuView100(double deltatime, string fileVideo, string ipView100)
        {
            try
            {
                fileVideo = "http://" + ipView100 + ":10248/record/" + fileVideo;

                fileVideo = fileVideo.Replace(@"\", "/");


                deltatime = deltatime - 7;
                if (deltatime < 0)
                    deltatime = 0;

                logger.Information(deltatime + " " + fileVideo);
                Process process = new Process();
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                startInfo.WorkingDirectory = Path.GetDirectoryName(vlcLink);
                startInfo.FileName = "cmd.exe";
                startInfo.Arguments = "/c vlc.exe --start-time=" + deltatime + " " + fileVideo;

                process.StartInfo = startInfo;
                process.Start();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        public string vlcLink = "C:\\Program Files\\VideoLAN\\VLC\\vlc.exe";
        public void MoVideoTuView100(double deltatime, string fileVideo)
        {
            try
            {
                deltatime = deltatime - 7;
                if (deltatime < 0)
                    deltatime = 0;

                logger.Information(deltatime + " " + fileVideo);
                //string vlcLink = @"C:\Program Files (x86)\VideoLAN\VLC\vlc.exe";
                //System.Diagnostics.Process proc = new System.Diagnostics.Process();
                //proc.StartInfo.WorkingDirectory = Path.GetDirectoryName(vlcFile);
                //proc.StartInfo.FileName = configs.duongDanPM5; ;
                //proc.Start();

                //int deltatime = 100;//giay
                //string fileVideo = @"D:\Projects\STM_AI_AnNinh_ThanhBinh\STM_KhaiThac_AnNinh\FaceRecognition\bin\x64\Release\abc.mp4";
                Process process = new Process();
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                startInfo.WorkingDirectory = Path.GetDirectoryName(vlcLink);
                startInfo.FileName = "cmd.exe";
                startInfo.Arguments = "/c vlc.exe --start-time=" + deltatime + " " + fileVideo;

                process.StartInfo = startInfo;
                process.Start();

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }

        }
        public bool SendCutFileRequest(int IDCamera, string view100Server)
        {
            bool ret = false;
            try
            {
                var client = new RestSharp.RestClient("http://" + view100Server + ":" + 10243 + "/view100/");
                var request = new RestSharp.RestRequest
                {
                    Resource = "/cutfile",
                    Method = RestSharp.Method.POST
                };
                string sData = IDCamera.ToString();

                request.AddParameter("text/xml", sData, ParameterType.RequestBody); ;
                // request.Timeout = 10000;
                var response = client.Execute(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    ret = true;
                }
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile("Send cut file request error:" + ex.ToString());
            }

            return ret;
        }
        public List<ErrorFileEx> GetErrorFiles()
        {
            List<ErrorFileEx> errorFiles = new List<ErrorFileEx>();
            try
            {
                List<int> lstCams = new List<int>();
                //Chỉ đồng bộ 
                if (tblCameras != null && tblCameras.Count > 0)
                {
                    foreach (var item in tblCameras)
                    {
                        lstCams.Add(item.ID);
                    }
                }

                DateTime dateTime = DateTime.Now.Date;
                //Lấy những lần lỗi trước 0h trong ngày
                ISearchResponse<ErrorFile> response = clientES.Search<ErrorFile>(s => s
                        .Index("tblerrorfile")
                        .TrackTotalHits(true)
                        .From(0)
                        .Size(10000)
                        .Scroll("2m")
                        .Query(q => q
                            .Bool(b => b.Must(
                                            mu => mu.Terms(m => m.Field(f => f.camid).Terms(lstCams))//,
                                            //mu => mu.DateRange(r => r.Field(f => f.EventDateTime).LessThanOrEquals(dateTime).TimeZone("+07:00"))
                                        )//endMust
                                    )//endBool
                                )//endQuey
                        .Sort(srt => srt.Ascending(p => p.EventDateTime)) // Sắp xếp theo tgian tăng dần - lấy cái cũ nhất
                        );
                if (response.IsValid && response.Total > 0)
                {
                    Console.WriteLine("Tong file error can dong bo lai: " + response.Total);
                    StaticPool.SaveToLogFile("Tong file error can dong bo lai: " + response.Total);
                    foreach (IHit<ErrorFile> item in response.Hits)
                    {
                        ErrorFileEx errorFileEx = new ErrorFileEx();
                        errorFileEx.id = item.Id;
                        errorFileEx.EventDateTime = item.Source.EventDateTime;
                        errorFileEx.file = item.Source.file;
                        errorFileEx.camid = item.Source.camid;

                        errorFiles.Add(errorFileEx);
                    }
                    return errorFiles;
                }    
            }
            catch (Exception ex)
            {
                Console.WriteLine("error while get list error: " + ex);
                logger.Error(ex.ToString());
            }
            return new List<ErrorFileEx>();
        }
        public async void DeleteDocInES(string id)
        {
            try
            {
                if (!string.IsNullOrEmpty(id))
                {
                    await clientES.DeleteAsync<ErrorFile>(id, d => d.Index("tblerrorfile"));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while DeleteDocInES: " + ex.ToString());
                logger.Error("Error while DeleteDocInES: " + ex.ToString());
            }
        }
        public bool CheckAIServiceHttp(string ip, int port)
        {
            try
            {
                var client = new RestClient($"http://{ip}:{port}");
                client.Timeout = 2000;

                var request = new RestRequest("/", Method.GET);

                var response = client.Execute(request);

                return response.IsSuccessful;
            }
            catch 
            {
            }
            return false;
        }
        public bool CheckAIServiceHttps(string ip, int port)
        {
            try
            {
                var client = new RestClient($"https://{ip}:{port}");
                client.Timeout = 2000;

                var request = new RestRequest("/", Method.GET);

                var response = client.Execute(request);

                return response.IsSuccessful;
            }
            catch
            {
            }
            return false;
        }

        public List<string> GetListFileDungDo()
        {
            List<string> list = new List<string>(); 
            try
            {
                DateTime dateTime = DateTime.Now.Date;
                //Lấy danh sách dừng đỗ của ngày hôm trước
                string sql = "Select VehicleImagePath from tblEventDungDo WHERE EventDateTime <= " + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + " AND EventDateTime >= " + dateTime.AddDays(-1).ToString("yyyy-MM-dd HH:mm:ss") + " Order by EventDateTime asc";

                DataTable dt = GetTable(sql);
                if (dt != null && dt.Rows.Count > 0)
                {
                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        DataRow dtr = dt.Rows[j];
                        string path = dtr["VehicleImagePath"].ToString();
                        list.Add(path);
                        list.Add(path + ".jpg");
                    }    
                }    
                return list;
            }
            catch (Exception ex)
            {
                Console.WriteLine("error while get list dung do: " + ex);
                logger.Error(ex.ToString());
            }
            return new List<string>();
        }

        #region process
        public void KillProcess(string processName)
        {
            try
            {
                Process[] ps = Process.GetProcesses();
                foreach (Process p in ps)
                {
                    if (p.ProcessName.ToLower().Contains(processName.ToLower()))
                    {
                        p.Kill();
                    }
                }
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString());
            }
        }
        public void StartService(string filePath)
        {
            System.Threading.ThreadPool.QueueUserWorkItem(StartService, filePath);
        }
        public void StartService(object obj)
        {
            try
            {
                FileInfo fi = new FileInfo((string)obj);
                if (fi.Exists)
                {
                    string procAIANPRServerName = fi.Name.Replace(".exe", "");

                    KillProcess(procAIANPRServerName);

                    System.Diagnostics.ProcessStartInfo procStartInfo =
                        new System.Diagnostics.ProcessStartInfo("cmd.exe", "/c " + fi.Name);

                    procStartInfo.WorkingDirectory = fi.DirectoryName;
                    procStartInfo.UseShellExecute = false;
                    // Do not create the black window.
                    procStartInfo.CreateNoWindow = true;

                    // Now we create a process, assign its ProcessStartInfo and start it
                    Process procAIANPRServer = new System.Diagnostics.Process();
                    procAIANPRServer.StartInfo = procStartInfo;

                    procAIANPRServer.Start();

                    StaticPool.SaveToLogFile($"Start {procAIANPRServerName} process");
                }
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString());
            }
        }
        #endregion

        public void LoadDiemGiamSat_AnNinh(ref List<ThongTinDiemGSTheoCam> diemGiamSats_AnNinh)
        {
            try
            {
                diemGiamSats_AnNinh.Clear();

                int numRows = tblCameras.Count;
                if (numRows > 0)
                {
                    try
                    {
                        for (int i = 0; i < numRows; i++)
                        {
                            tblCamera cam = tblCameras[i];

                            if (!string.IsNullOrEmpty(cam.GPS))
                            {
                                HieuUngAI hieuUngAI = JsonConvert.DeserializeObject<HieuUngAI>(cam.GPS);
                                if (hieuUngAI != null && (hieuUngAI.isNDKhuonMat || hieuUngAI.isDamDong))
                                {
                                    ThongTinDiemGSTheoCam diemGiamSat = new ThongTinDiemGSTheoCam();
                                    diemGiamSat.ID = cam.ID;
                                    if (cam.Chanel.HasValue)
                                        diemGiamSat.Chanel = cam.Chanel.Value;
                                    else diemGiamSat.Chanel = 0;
                                    diemGiamSat.TenCam = cam.Name;
                                    diemGiamSat.IPMayVMS = cam.VideoSource;
                                    diemGiamSat.IsCoKM = hieuUngAI.isNDKhuonMat;
                                    diemGiamSat.IsCoBS = hieuUngAI.isNDBienSo;
                                    diemGiamSat.IsCoDD = hieuUngAI.isDamDong;
                                    diemGiamSat.KinhDo = hieuUngAI.kinhDo;
                                    diemGiamSat.ViDo = hieuUngAI.viDo;

                                    diemGiamSats_AnNinh.Add(diemGiamSat);
                                }
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        logger.Error(ex.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error while loading and diplay table DiemGiamSat: " + ex.Message);
            }
        }
        public void LoadDiemGiamSat_BienSo(ref List<ThongTinDiemGSTheoCam> diemGiamSats_AnNinh)
        {
            try
            {
                diemGiamSats_AnNinh.Clear();

                int numRows = tblCameras.Count;
                if (numRows > 0)
                {
                    try
                    {
                        for (int i = 0; i < numRows; i++)
                        {
                            tblCamera cam = tblCameras[i];

                            if (!string.IsNullOrEmpty(cam.GPS))
                            {
                                HieuUngAI hieuUngAI = JsonConvert.DeserializeObject<HieuUngAI>(cam.GPS);
                                if (hieuUngAI != null && hieuUngAI.isNDBienSo)
                                {
                                    ThongTinDiemGSTheoCam diemGiamSat = new ThongTinDiemGSTheoCam();
                                    diemGiamSat.ID = cam.ID;
                                    if (cam.Chanel.HasValue)
                                        diemGiamSat.Chanel = cam.Chanel.Value;
                                    else diemGiamSat.Chanel = 0;
                                    diemGiamSat.TenCam = cam.Name;
                                    diemGiamSat.IPMayVMS = cam.VideoSource;
                                    diemGiamSat.IsCoKM = hieuUngAI.isNDKhuonMat;
                                    diemGiamSat.IsCoBS = hieuUngAI.isNDBienSo;
                                    diemGiamSat.IsCoDD = hieuUngAI.isDamDong;
                                    diemGiamSat.KinhDo = hieuUngAI.kinhDo;
                                    diemGiamSat.ViDo = hieuUngAI.viDo;

                                    diemGiamSats_AnNinh.Add(diemGiamSat);
                                }
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        logger.Error(ex.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error while loading and diplay table DiemGiamSat: " + ex.Message);
            }
        }

        public DateTime LayNgayGioTuDuongDanAnh(string path)
        {
            try
            {
                // Lấy thư mục cha (chứa dd_MM_yyyy)
                string dateFolder = Path.GetFileName(Path.GetDirectoryName(Path.GetDirectoryName(path))); // "09_08_2025"
                // Lấy tên file (chứa HHmmss_fff)
                string fileName = Path.GetFileNameWithoutExtension(path);

                string timePart = fileName.Split('_')[0] + "_" + fileName.Split('_')[1]; // "092612_167"
                string ngaygio_string = dateFolder + " " + timePart;

                DateTime finalDateTime = DateTime.ParseExact(ngaygio_string, "dd_MM_yyyy HHmmss_fff", CultureInfo.InvariantCulture);

                return finalDateTime;
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
                return DateTime.Now.AddSeconds(-7);
            }
        }
        public string CreateImageFolderC(string tenCam)
        {
            try
            {
                //string imageFolder_save = @"D:\" + imageFolder;
                string imageFolder_save = @"C:\DuLieuAnh";
                string imageFolder_save2 = @"C:\DuLieuAnh";

                if (CreateDirectory(imageFolder_save))
                {
                    // create source directory
                    imageFolder_save += @"\ChupAnhAI2";
                    imageFolder_save2 += @"\ChupAnhAIResize";

                    if (tenCam != "")
                    {
                        imageFolder_save += @"\" + tenCam;
                        imageFolder_save2 += @"\" + tenCam;
                    }

                    if (CreateDirectory(imageFolder_save))
                    {
                        CreateDirectory(imageFolder_save2);
                        return imageFolder_save;
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                logger.Error(ex.ToString());
            }

            return "";
        }
        public string DeleteImageFolderC(string tenCam)
        {
            try
            {
                //string imageFolder_save = @"D:\" + imageFolder;
                string imageFolder_save = @"C:\DuLieuAnh\ChupAnhAI2\" + tenCam;
                string imageFolder_save2 = @"C:\DuLieuAnh\ChupAnhAIResize\" + tenCam;
                Task.Run(() => DeleteAllFilesAsync(imageFolder_save));
                Task.Run(() => DeleteAllFilesAsync(imageFolder_save2));

            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                logger.Error(ex.ToString());
            }

            return "";
        }
        public async Task DeleteAllFilesAsync(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                Console.WriteLine("Thư mục không tồn tại.");
                return;
            }

            string[] files = Directory.GetFiles(folderPath);

            var deleteTasks = files.Select(file => Task.Run(() =>
            {
                try
                {
                    File.Delete(file);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Không thể xóa file {file}: {ex.Message}");
                }
            }));

            await Task.WhenAll(deleteTasks);
        }

        #region NDBS Test

        #region get plate number from file
        public bool GetPlateNumberFromFile(ref LPRObject lprObject, bool nhanDienMX, bool useMultiPart)
        {
            bool ret = false;

            try
            {
                string vehicleImagePath = lprObject.fileName;

                if (File.Exists(vehicleImagePath))
                {
                    Stopwatch stopwatch = new Stopwatch();
                    stopwatch.Start();

                    Bitmap vehicleImage = lprObject.vehicleImage;
                    if (vehicleImage == null)
                        vehicleImage = new Bitmap(vehicleImagePath);
                    lprObject.fileName = vehicleImagePath;
                    lprObject.vehicleImage = vehicleImage;

                    int rec_gh_x = 0;
                    int rec_gh_y = 0;
                    int rec_gh_w = vehicleImage.Width;
                    int rec_gh_h = vehicleImage.Height;

                    var client = new RestSharp.RestClient("http://" + apiBienSoIP + ":" + apiBienSoPort + "/");
                    client.Timeout = 5000;
                    var request = new RestSharp.RestRequest
                    {
                        Resource = (useMultiPart ? "/ndbs" : "/NhanDangBienSoAI") + lprObject.aiAPIIndex.ToString(),
                        Method = RestSharp.Method.POST
                    };
                    //request.AddHeader("Content-Type", "application/json; charset=utf-8");
                    //request.RequestFormat = DataFormat.Json;

                    ThongTinRequestBS ttRequest = new ThongTinRequestBS();
                    if (!string.IsNullOrEmpty(lprObject.fileName))
                    {
                        if (useMultiPart)
                            request.AddFile("file", lprObject.fileName);
                        else
                            ttRequest.fileanh = lprObject.fileName;
                    }
                    ttRequest.rec_gh_x = rec_gh_x;
                    ttRequest.rec_gh_y = rec_gh_y;
                    ttRequest.rec_gh_w = rec_gh_w;
                    ttRequest.rec_gh_h = rec_gh_h;

                    ttRequest.plate_region_polygon = new List<object>();
                    // min plate width height
                    ttRequest.plate_w_min = 0;
                    ttRequest.plate_h_min = 0;

                    // max plate width height
                    ttRequest.plate_w_max = 0;
                    ttRequest.plate_h_max = 0;

                    ttRequest.key = apiBienSoKey;
                    // chọn mode xử lý
                    if (nhanDienMX)
                        ttRequest.modexuly = 3;
                    else ttRequest.modexuly = 0;

                    if (useMultiPart)
                        request.AddParameter("request_json", JsonConvert.SerializeObject(ttRequest));
                    else
                        request.AddJsonBody(ttRequest);

                    var response = client.Execute(request);
                    Console.WriteLine(response.Content);
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        stopwatch.Stop();
                        lprObject.recognizeTime = (int)stopwatch.ElapsedMilliseconds;
                        ParseANPRResult(response.Content, ref lprObject);
                        ret = true; 
                    }

                    stopwatch.Stop();

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                LogError(ex.ToString());
            }

            return ret;
        }
        public string GetPlateNumberFromFile(string fileName)
        {
            string ret = "";

            try
            {
                if (File.Exists(fileName))
                {
                    Stopwatch stopwatch = new Stopwatch();
                    stopwatch.Start();

                    int rec_gh_x = 0;
                    int rec_gh_y = 0;
                    int rec_gh_w = 0;
                    int rec_gh_h = 0;

                    var client = new RestSharp.RestClient("http://" + apiBienSoIP + ":" + apiBienSoPort + "/");
                    client.Timeout = 5000;
                    var request = new RestSharp.RestRequest
                    {
                        Resource = (useMultiPart ? "/ndbs" : "/NhanDangBienSoAI0"),
                        Method = RestSharp.Method.POST
                    };
                    //request.AddHeader("Content-Type", "application/json; charset=utf-8");
                    //request.RequestFormat = DataFormat.Json;

                    ThongTinRequestBS ttRequest = new ThongTinRequestBS();
                    ttRequest.fileanh = fileName;
                    ttRequest.rec_gh_x = rec_gh_x;
                    ttRequest.rec_gh_y = rec_gh_y;
                    ttRequest.rec_gh_w = rec_gh_w;
                    ttRequest.rec_gh_h = rec_gh_h;

                    ttRequest.plate_region_polygon = new List<object>();
                    // min plate width height
                    ttRequest.plate_w_min = 0;
                    ttRequest.plate_h_min = 0;

                    // max plate width height
                    ttRequest.plate_w_max = 0;
                    ttRequest.plate_h_max = 0;

                    ttRequest.key = apiBienSoKey;
                    ttRequest.modexuly = 0;

                    if (useMultiPart)
                        request.AddParameter("request_json", JsonConvert.SerializeObject(ttRequest));
                    else
                        request.AddJsonBody(ttRequest);

                    var response = client.Execute(request);
                    Console.WriteLine(response.Content);
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        stopwatch.Stop();
                        ret = ParseANPRResult(response.Content);
                    }

                    stopwatch.Stop();

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                LogError(ex.ToString());
            }

            return ret;
        }
        #endregion
        #region get plate number from bitmap
        public bool GetPlateNumberFromBitmap(ref LPRObject lprObject, bool nhanDienMX)
        {
            bool ret = false;

            try
            {
                Bitmap vehicleImage = lprObject.vehicleImage;
                if (vehicleImage != null)
                {
                    Stopwatch stopwatch = new Stopwatch();
                    stopwatch.Start();

                    lprObject.vehicleImage = vehicleImage;

                    int rec_gh_x = 0;
                    int rec_gh_y = 0;
                    int rec_gh_w = vehicleImage.Width;
                    int rec_gh_h = vehicleImage.Height;

                    var client = new RestSharp.RestClient("http://" + apiBienSoIP + ":" + apiBienSoPort + "/");
                    client.Timeout = 5000;
                    var request = new RestSharp.RestRequest
                    {
                        Resource = "/NhanDangBienSoAI" + lprObject.aiAPIIndex.ToString(),
                        Method = RestSharp.Method.POST
                    };
                    //request.AddHeader("Content-Type", "application/json; charset=utf-8");
                    //request.RequestFormat = DataFormat.Json;

                    ThongTinRequestBS ttRequest = new ThongTinRequestBS();
                    ttRequest.fileanh = Convert.ToBase64String(GetByteArray(vehicleImage)); // Get Base64

                    // detection region
                    ttRequest.rec_gh_x = rec_gh_x;
                    ttRequest.rec_gh_y = rec_gh_y;
                    ttRequest.rec_gh_w = rec_gh_w;
                    ttRequest.rec_gh_h = rec_gh_h;

                    // min plate width height
                    ttRequest.plate_w_min = 0;
                    ttRequest.plate_h_min = 0;

                    // max plate width height
                    ttRequest.plate_w_max = 0;
                    ttRequest.plate_h_max = 0;
                    if (lprObject.maxPlateWidth > ttRequest.plate_w_min)
                        ttRequest.plate_w_max = lprObject.maxPlateWidth;
                    if (lprObject.maxPlateHeight > ttRequest.plate_h_min)
                        ttRequest.plate_h_max = lprObject.maxPlateHeight;

                    ttRequest.key = apiBienSoKey;
                    // chọn mode xử lý
                    if (nhanDienMX)
                        ttRequest.modexuly = 3;
                    request.AddJsonBody(ttRequest);

                    var response = client.Execute(request);
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        stopwatch.Stop();
                        lprObject.recognizeTime = (int)stopwatch.ElapsedMilliseconds;

                        ret = ParseANPRResult(response.Content, ref lprObject);
                    }

                    stopwatch.Stop();
                }
                else Console.WriteLine("vehicleImage is null");
            }
            catch (Exception ex)
            {
                LogError(ex.ToString());
            }

            return ret;
        }
        #endregion
        public byte[] GetByteArray(Image image)
        {
            try
            {
                MemoryStream ms = new MemoryStream();
                image.Save(ms, ImageFormat.Jpeg);
                byte[] bytearray = ms.ToArray();
                return bytearray;
            }
            catch// (Exception ex)
            {
                //MessageBox.Show("An error occur while get byte array from image: " + ex.Message);
                return null;
            }
        }
        #region MyRegion
        private bool ParseANPRResult(string retStr, ref LPRObject lprObject)
        {
            bool ret = false;

            try
            {
                if (!string.IsNullOrEmpty(retStr) && retStr.Length > 3)
                {
                    TraLoiFull_AI traLoiFull_AI = JsonConvert.DeserializeObject<TraLoiFull_AI>(retStr);
                    if (traLoiFull_AI != null)
                    {
                        List<BienSoAI> listBienSoAI = traLoiFull_AI.listBienSos;
                        List<LoaiXeAI> listLoaiXeAI = traLoiFull_AI.listLoaiXes;
                        if (listBienSoAI != null && listBienSoAI.Count > 0)
                        {
                            // những biển số đúng định dạng sẽ được cộng thêm 1 vào giá trị confidentWithFormat
                            foreach (BienSoAI bs in listBienSoAI)
                            {
                                string vehicleType = "";
                                bs.confidentWithFormat = bs.confident + (IsLicensePlateNumber(bs.bienso, ref vehicleType) ? 1 : 0);
                            }
                            // sắp xếp danh sách biển số theo thứ tự giảm dần của confidentWithFormat (=> ưu tiên những biển số đúng định dạng trước)
                            listBienSoAI.Sort(new BienSoAIComparer());


                            if (!string.IsNullOrEmpty(listBienSoAI[0].bienso)) // phải có biển số mới lấy
                            {
                                // get plate with best confidence
                                lprObject.plateNumber = listBienSoAI[0].bienso;

                                if (lprObject.plateNumber.Length > 15) //80-636-NG-99; 30A-12345
                                    lprObject.plateNumber = lprObject.plateNumber.Substring(0, 15);

                                lprObject.plateLocation = new Rectangle(
                                    listBienSoAI[0].rec_x,
                                    listBienSoAI[0].rec_y,
                                    listBienSoAI[0].rec_w,
                                    listBienSoAI[0].rec_h);

                                lprObject.plateImage = cropImage(lprObject.vehicleImage, lprObject.plateLocation);
                                lprObject.confidence = listBienSoAI[0].confident;
                                lprObject.plateColor = GetPlateColorString(listBienSoAI[0].maubien);

                                // tìm vehicle location và vehicle type cho biển số này
                                LoaiXeAI lx = GetVehicleLocation(lprObject.plateLocation, listBienSoAI[0].loaixe, listLoaiXeAI);
                                if (lx != null)
                                {
                                    lprObject.vehicleType = lx.loaixe;
                                    lprObject.plateLocation2 = new Rectangle(
                                        lx.rec_x,
                                        lx.rec_y,
                                        lx.rec_w,
                                        lx.rec_h);

                                    // cắt ảnh xe
                                    lprObject.plateImage2 = cropImage(lprObject.vehicleImage, lprObject.plateLocation2);
                                    //màu xe
                                    lprObject.vehicleColor = lx.mauxe;
                                    lprObject.dauduoi = lx.dauduoi;
                                }
                                else
                                {
                                    // lấy loại xe theo format biển số
                                    lprObject.vehicleType = GetVehicleTypeString(listBienSoAI[0].loaixe);
                                }

                                // get other plate
                                lprObject.plateNumberSub = new List<string>();
                                lprObject.plateLocationSub = new List<Rectangle>();
                                lprObject.plateLocationSub2 = new List<Rectangle>();
                                lprObject.plateImageSub = new List<Bitmap>();
                                lprObject.plateImageSub2 = new List<Bitmap>();
                                lprObject.confidenceSub = new List<float>();
                                lprObject.isBlackOnWhiteSub = new List<bool>();
                                lprObject.vehicleTypeSub = new List<string>();
                                lprObject.plateColorSub = new List<string>();
                                lprObject.vehicleColorSub = new List<string>();
                                lprObject.dauduoiSub = new List<string>();

                                if (listBienSoAI.Count > 1)
                                {
                                    for (int i = 1; i < listBienSoAI.Count; i++)
                                    {
                                        //Console.WriteLine(listTraloi[i].bienso);
                                        if (!string.IsNullOrEmpty(listBienSoAI[i].bienso))
                                        {
                                            if (listBienSoAI[i].bienso.Length > 15) //80-636-NG-99; 30A-12345
                                                listBienSoAI[i].bienso = listBienSoAI[i].bienso.Substring(0, 15);

                                            lprObject.plateNumberSub.Add(listBienSoAI[i].bienso);
                                            Rectangle plateLocation = new Rectangle(
                                                listBienSoAI[i].rec_x,
                                                listBienSoAI[i].rec_y,
                                                listBienSoAI[i].rec_w,
                                                listBienSoAI[i].rec_h);
                                            lprObject.plateLocationSub.Add(plateLocation);
                                            lprObject.plateImageSub.Add(cropImage(lprObject.vehicleImage, plateLocation));
                                            lprObject.confidenceSub.Add(listBienSoAI[i].confident);
                                            lprObject.isBlackOnWhiteSub.Add(true);

                                            lprObject.plateColorSub.Add(GetPlateColorString(listBienSoAI[i].maubien));

                                            lx = GetVehicleLocation(plateLocation, listBienSoAI[i].loaixe, listLoaiXeAI);
                                            if (lx != null)
                                            {
                                                lprObject.vehicleTypeSub.Add(lx.loaixe);
                                                Rectangle vehicleLocation = new Rectangle(
                                                    lx.rec_x,
                                                    lx.rec_y,
                                                    lx.rec_w,
                                                    lx.rec_h);
                                                lprObject.plateLocationSub2.Add(vehicleLocation);

                                                lprObject.plateImageSub2.Add(cropImage(lprObject.vehicleImage, vehicleLocation));
                                                //màu xe
                                                lprObject.vehicleColorSub.Add(lx.mauxe);
                                                lprObject.dauduoiSub.Add(lx.dauduoi);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        ret = true;

                        #region overlay result on vehicle image
                        if (lprObject.overlayResult)
                        {
                            lprObject.vehicleImageResult = new Bitmap(lprObject.vehicleImage);
                            using (Graphics gfx = Graphics.FromImage(lprObject.vehicleImageResult))
                            {
                                gfx.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                                gfx.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.Bicubic;
                                gfx.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                                gfx.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                                Pen skyBluePen = new Pen(Brushes.DeepSkyBlue, 1.0f);

                                #region vẽ biển số lên ảnh
                                Color c1 = Color.FromKnownColor(KnownColor.Cyan);
                                Color c2 = Color.FromKnownColor(KnownColor.Yellow);
                                int i = 0;
                                if (listBienSoAI != null && listBienSoAI.Count > 0)
                                {
                                    foreach (BienSoAI bs in listBienSoAI)
                                    {
                                        if (bs.rec_w > 0 && bs.rec_h > 0)
                                        {
                                            Rectangle plateLocation = new Rectangle(
                                            bs.rec_x,
                                            bs.rec_y,
                                            bs.rec_w,
                                            bs.rec_h);

                                            i++;
                                            if (i % 2 == 0)
                                                c2 = Color.FromKnownColor(KnownColor.Blue);

                                            double fLambda = bs.confident;
                                            double fLambda_1 = 1.0 - fLambda;

                                            double fR = (double)c1.R * fLambda + (double)c2.R * fLambda_1;
                                            double fG = (double)c1.G * fLambda + (double)c2.G * fLambda_1;
                                            double fB = (double)c1.B * fLambda + (double)c2.B * fLambda_1;

                                            Color c3 = Color.FromArgb((int)fR, (int)fG, (int)fB);
                                            using (Brush brush = new SolidBrush(c3))
                                            {
                                                skyBluePen = new Pen(brush, 2.0f);
                                                gfx.DrawRectangle(skyBluePen, plateLocation);

                                                if (!string.IsNullOrEmpty(bs.bienso))
                                                {
                                                    float fontSize = (float)bs.rec_h / 4f;
                                                    int y = bs.rec_y - (int)fontSize;
                                                    if (y < 0)
                                                        y = bs.rec_y + bs.rec_h;
                                                    using (Font fnt = new Font("Tahoma", fontSize, GraphicsUnit.Pixel))
                                                    {
                                                        gfx.DrawString(bs.bienso,
                                                                        fnt,
                                                                        brush,
                                                                        bs.rec_x,
                                                                        y);
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    ret = true;
                                }
                                #endregion

                                #region vẽ loại xe lên ảnh
                                if (listLoaiXeAI != null && listLoaiXeAI.Count > 0)
                                {
                                    i = 0;
                                    foreach (LoaiXeAI lx in listLoaiXeAI)
                                    {
                                        //System.Windows.Forms.MessageBox.Show(lx.rec_x + "_" + lx.rec_y + "_" + lx.rec_w + "_" + lx.rec_h);
                                        if (lx.rec_w > 0 && lx.rec_h > 0)
                                        {
                                            Rectangle vehicleLocation = new Rectangle(
                                            lx.rec_x,
                                            lx.rec_y,
                                            lx.rec_w,
                                            lx.rec_h);

                                            i++;
                                            if (i % 2 == 0)
                                                c2 = Color.FromKnownColor(KnownColor.Blue);

                                            double fLambda = lx.confident;
                                            double fLambda_1 = 1.0 - fLambda;

                                            double fR = (double)c1.R * fLambda + (double)c2.R * fLambda_1;
                                            double fG = (double)c1.G * fLambda + (double)c2.G * fLambda_1;
                                            double fB = (double)c1.B * fLambda + (double)c2.B * fLambda_1;

                                            Color c3 = Color.FromArgb((int)fR, (int)fG, (int)fB);
                                            using (Brush brush = new SolidBrush(c3))
                                            {
                                                skyBluePen = new Pen(brush, 2.0f);
                                                gfx.DrawRectangle(skyBluePen, vehicleLocation);

                                                if (!string.IsNullOrEmpty(lx.loaixe))
                                                {
                                                    float fontSize = (float)lx.rec_h / 6f;
                                                    int y = lx.rec_y;

                                                    using (Font fnt = new Font("Tahoma", fontSize, GraphicsUnit.Pixel))
                                                    {
                                                        gfx.DrawString(lx.loaixe,
                                                                        fnt,
                                                                        brush,
                                                                        lx.rec_x,
                                                                        y);
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    ret = true;
                                }
                                #endregion

                                gfx.Flush();
                            }
                        }
                        #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex.ToString());
            }

            return ret;
        }
        private string ParseANPRResult(string retStr)
        {
            string ret = "";

            try
            {
                if (!string.IsNullOrEmpty(retStr) && retStr.Length > 3)
                {
                    TraLoiFull_AI traLoiFull_AI = JsonConvert.DeserializeObject<TraLoiFull_AI>(retStr);
                    if (traLoiFull_AI != null)
                    {
                        List<BienSoAI> listBienSoAI = traLoiFull_AI.listBienSos;
                        List<LoaiXeAI> listLoaiXeAI = traLoiFull_AI.listLoaiXes;
                        if (listBienSoAI != null && listBienSoAI.Count > 0)
                        {
                            // những biển số đúng định dạng sẽ được cộng thêm 1 vào giá trị confidentWithFormat
                            foreach (BienSoAI bs in listBienSoAI)
                            {
                                string vehicleType = "";
                                bs.confidentWithFormat = bs.confident + (IsLicensePlateNumber(bs.bienso, ref vehicleType) ? 1 : 0);
                            }
                            // sắp xếp danh sách biển số theo thứ tự giảm dần của confidentWithFormat (=> ưu tiên những biển số đúng định dạng trước)
                            listBienSoAI.Sort(new BienSoAIComparer());


                            if (!string.IsNullOrEmpty(listBienSoAI[0].bienso)) // phải có biển số mới lấy
                            {
                                // get plate with best confidence
                                ret = listBienSoAI[0].bienso;

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex.ToString());
            }

            return ret;
        }
        public bool IsLicensePlateNumber(string plateNumber, ref string vehicleType)
        {
            if (!string.IsNullOrEmpty(plateNumber) && plateNumber.Length >= 8)
            {
                // 1. car
                string format = "^[0-9]{2}[A-Z]{1}-[0-9]{4,5}$"; // Car: 30A-1234, 30A-12345
                Regex regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "car";
                    return true;
                }

                // 2. motor
                format = "^[0-9]{2}-[A-Z]{1}[1-9]{1}-[0-9]{4,5}$"; // Motor: 30-A1-1234, 30-A1-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "motor";
                    return true;
                }

                // 3. car LD
                format = "^[0-9]{2}LD-[0-9]{4,5}$"; // 30LD-1234, 30LD-12345 Xe của các doanh nghiệp có vốn nước ngoài, xe thuê của nước ngoài, xe của Công ty nước ngoài trúng thầu có ký hiệu "LD";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "car";
                    return true;
                }

                // 4. car QĐ
                format = "^[A-Z]{2}-[0-9]{2}-[0-9]{2}$"; // KP-34-56
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "car";
                    return true;
                }

                // 5. motor MĐ
                format = "^[0-9]{2}-MD[1-9]{1}-[0-9]{4,5}$"; // 30-MD1-12345 Xe máy điện có ký hiệu "MĐ";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "motor";
                    return true;
                }

                // 6. motor 50cc
                format = "^[0-9]{2}-[A-Z]{2}-[0-9]{4,5}$"; // 30-AB-1234, 30-AB-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "motor";
                    return true;
                }

                // 7. car NN
                format = "^[0-9]{2}-[0-9]{3}-NN-[0-9]{2}$"; // 29-636-NN-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "car";
                    return true;
                }

                // 8. car NN old
                format = "^[0-9]{2}-NN-[0-9]{3}-[0-9]{2}$"; // 29-NN-636-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "car";
                    return true;
                }

                // 9. car NG
                format = "^[0-9]{2}-[0-9]{3}-NG-[0-9]{2}$"; // 29-636-NG-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "car";
                    return true;
                }

                // 10. car NG old
                format = "^[0-9]{2}-NG-[0-9]{3}-[0-9]{2}$"; // 29-NG-636-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "car";
                    return true;
                }

                // 11. car QT
                format = "^[0-9]{2}-[0-9]{3}-QT-[0-9]{2}$"; // 29-636-QT-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "car";
                    return true;
                }

                // 12. car QT old
                format = "^[0-9]{2}-QT-[0-9]{3}-[0-9]{2}$"; // 29-QT-636-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "car";
                    return true;
                }

                // 13. car CV
                format = "^[0-9]{2}-[0-9]{3}-CV-[0-9]{2}$"; // 29-636-CV-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "car";
                    return true;
                }

                // 14. KT
                format = "^[0-9]{2}KT-[0-9]{4,5}$"; // 30KT-12345 Xe Quân đội làm kinh tế có ký hiệu "KT";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "car";
                    return true;
                }

                // 15. LA
                format = "^[0-9]{2}LA-[0-9]{4,5}$"; // 30LA-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "car";
                    return true;
                }

                // 16. LB
                format = "^[0-9]{2}LB-[0-9]{4,5}$"; // 30LB-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "car";
                    return true;
                }

                // 17. DA
                format = "^[0-9]{2}DA-[0-9]{4,5}$"; // 30DA-12345 Xe của các Ban quản lý dự án do nước ngoài đầu tư có ký hiệu "DA";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "car";
                    return true;
                }

                // 18. HC
                format = "^[0-9]{2}HC-[0-9]{4,5}$"; // 30HC-12345 - Ô tô phạm vi hoạt động hạn chế có ký hiệu "HC".
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "car";
                    return true;
                }

                // 19. TD
                format = "^[0-9]{2}TD-[0-9]{4,5}$"; // 30TD-12345 - Xe cơ giới sản xuất, lắp ráp trong nước, được Thủ tướng Chính phủ cho phép triển khai thí điểm có ký hiệu "TĐ"
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "car";
                    return true;
                }

                // 20. MK
                format = "^[0-9]{2}MK-[0-9]{4,5}$"; // 30MK-12345 Máy kéo có ký hiệu "MK";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "car";
                    return true;
                }

                // 21. CD
                format = "^[0-9]{2}CD-[0-9]{4,5}$"; // 30CD-12345 - Xe chuyên dùng của lực lượng Công an nhân dân sử dụng vào mục đích an ninh: Biển số nền màu xanh, chữ và số màu trắng có ký hiệu "CD".
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                {
                    vehicleType = "car";
                    return true;
                }
            }

            return false;
        }

        private string GetVehicleTypeString(int loaiXe)
        {
            string ret = loaiXe.ToString();

            if (loaiXe == 1)
                ret = "motor";
            else if (loaiXe == 2)
                ret = "car";

            return ret;
        }
        private LoaiXeAI GetVehicleLocation(Rectangle plateLocation, int loaiXe_FomatByPlateNumber, List<LoaiXeAI> listLoaiXeAI)
        {
            LoaiXeAI ret = null;

            try
            {
                if (listLoaiXeAI != null && listLoaiXeAI.Count > 0)
                {
                    List<LoaiXeAI> listLoaiXeAI_Intersects = new List<LoaiXeAI>();
                    foreach (LoaiXeAI lx in listLoaiXeAI)
                    {
                        if (lx.rec_w > 0 && lx.rec_h > 0)
                        {
                            Rectangle vehicleLocation = new Rectangle(
                            lx.rec_x,
                            lx.rec_y,
                            lx.rec_w,
                            lx.rec_h);

                            if (vehicleLocation.IntersectsWith(plateLocation))
                            {
                                lx.plateIntersect = Rectangle.Intersect(vehicleLocation, plateLocation);
                                listLoaiXeAI_Intersects.Add(lx);
                            }
                        }
                    }

                    if (listLoaiXeAI_Intersects.Count > 0)
                    {
                        // sắp xếp danh sách các loại xe theo thứ tự giảm dần của phần diện tích giao nhau với biển số
                        listLoaiXeAI_Intersects.Sort(new RectangleAreaComparer());

                        if (listLoaiXeAI_Intersects.Count == 1)
                        {
                            ret = listLoaiXeAI_Intersects[0];
                        }
                        else
                        {
                            // 

                            ret = listLoaiXeAI_Intersects[0];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex.ToString());
            }

            return ret;
        }


        //maubien = 0; //0-biển trắng 1-biển xanh 2-biển đỏ 3-biển vàng
        private string GetPlateColorString(int mauBien)
        {
            string ret = mauBien.ToString();

            if (mauBien == 0)
                ret = "trắng";
            else if (mauBien == 1)
                ret = "xanh";
            else if (mauBien == 2)
                ret = "đỏ";
            else if (mauBien == 3)
                ret = "vàng";

            return ret;
        }


        public Bitmap cropImage(Bitmap bitmap, Rectangle cropArea)
        {
            Bitmap ret = null;
            try
            {
                if (bitmap != null && cropArea != Rectangle.Empty)
                {
                    ret = bitmap.Clone(cropArea, bitmap.PixelFormat);
                }
            }
            catch (Exception ex)
            {
                LogError("cropImage error: " + ex.ToString());
            }
            return ret;
        }

        public class BienSoAIComparer : IComparer<BienSoAI>
        {
            public BienSoAIComparer()
            {

            }

            public Int32 Compare(BienSoAI o1, BienSoAI o2)
            {
                Double comparison = o1.confidentWithFormat - o2.confidentWithFormat;
                if (comparison < 0.0) return 1;
                if (comparison > 0.0) return -1;
                return 0;
            }
        }

        public class RectangleAreaComparer : IComparer<LoaiXeAI>
        {
            public RectangleAreaComparer()
            {

            }

            public Int32 Compare(LoaiXeAI o1, LoaiXeAI o2)
            {
                //Double comparison = o1.rec_w * o1.rec_h - o2.rec_w * o2.rec_h;
                Double comparison = o1.plateIntersect.Width * o1.plateIntersect.Height - o2.plateIntersect.Width * o2.plateIntersect.Height;
                if (comparison < 0.0) return 1;
                if (comparison > 0.0) return -1;
                return 0;
            }
        }
        #endregion

        #endregion
    }
}
