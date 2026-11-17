using Newtonsoft.Json;

using Databases.PostgreSql;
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
//using Microsoft.Web.Administration;
//using System.Windows.Media.Media3D;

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

        private string laneConfigFile = Application.StartupPath + @"\configFile\lane.config";
        private string appSettingFile = Application.StartupPath + @"\configFile\setting.config";
        #endregion

        #region database connection info
        // database connection
        public ElasticClient clientES = null;
        public IPgConnectionCompat databaseConnection = null;
        // ip server computer
        public static string IPMayChu = "192.168.1.1";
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

        #endregion

        public string fileCauHinh = "view100.json";
        public View100CauHinh view100CauHinh = new View100CauHinh();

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

        public string ipMayTinh = "127.0.0.1";//mục đích dùng cho 1 số dự án lưu ảnh ở các máy xử lý và chia sẻ hình ảnh qua http
        public bool isSuDungTimerChinhXac = false;
        public bool isTestKhongXoaAnh = false;
        public int postRestService = 5501;//cổng 5500 đã có chuong trinh khac sử dụng
        public int gioiHanSoHangDoiGuiDenAi = 3;
        public int gioiHanTongThoiGianNhanDang = 5000;//miligiay

        #region giá trị lưu trong tblOption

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
        public bool hienThiPopup = true;
        public bool phatAmThanh = true;

        public double diemDoiChieuGH = 0.50;
        public double diemDoiChieuGH2 = 0.50;

        public int ghKetQuaTrongElasticSearch = 500;
        public int soThangLuuDuLieuFaceSearch = 12;//thông số này liên quan tới dung lượng file database elasticsearch

        public bool isGomNhomDoiChieuGiong = true;
        public bool isGomNhomDoiChieuKhac = true;
        public bool isCanhBaoFormat = true;
        public double diemGHGomNhomDoiChieuKhac = 0.68;
        public bool isTuoiGioiTinh = false;
        public bool isHienKemAnhDangKy = true;
        public bool isFaceEmotion = false;
        public bool isFaceKhauTrangKinhRau = false;

        #endregion

        public List<JsonLichMoCua> listLichThu2 = new List<JsonLichMoCua>();
        public List<JsonLichMoCua> listLichThu3 = new List<JsonLichMoCua>();
        public List<JsonLichMoCua> listLichThu4 = new List<JsonLichMoCua>();
        public List<JsonLichMoCua> listLichThu5 = new List<JsonLichMoCua>();
        public List<JsonLichMoCua> listLichThu6 = new List<JsonLichMoCua>();
        public List<JsonLichMoCua> listLichThu7 = new List<JsonLichMoCua>();
        public List<JsonLichMoCua> listLichCN = new List<JsonLichMoCua>();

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

        #region lane setting
        public int idMayTinh = 0;
        public Camera[] cameras = new Camera[] { new Camera(), new Camera(), new Camera(), new Camera(), new Camera(), new Camera(), new Camera(), new Camera(), new Camera(), new Camera() };
        public IODeviceSource[] ioDevices = new IODeviceSource[] { 
                    new IODeviceSource(), new IODeviceSource(), 
                    new IODeviceSource(), new IODeviceSource(),
                    new IODeviceSource(), new IODeviceSource(),
                    new IODeviceSource(), new IODeviceSource(),
                    new IODeviceSource(), new IODeviceSource() };
        #endregion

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
            // PostgreSQL: ServerName có thể là "host" hoặc "host:port"; Authentication/EnableMARS không còn dùng
            databaseConnection = new PgConnection();
            databaseConnection.ServerName = databaseServerName;
            databaseConnection.DatabaseName = databaseName;
            databaseConnection.UserName = databaseUserName;
            databaseConnection.Password = databasePassword;
            databaseConnection.ThrowOnError = false; // giữ hành vi cũ: lỗi -> trả null/false, ghi log qua sự kiện
            databaseConnection.DatabaseConnectionErrorEvent += new PgErrorEventHandler(databaseConnection_DatabaseConnectionErrorEvent);

            if (!databaseConnection.Open())
            {
                frmMessage frm = new frmMessage();
                frm.Message = "Lỗi kết nối tới CSDL SQL";
                frm.ShowDialog();

                Application.Exit();
            }

            LoadOEMinfo();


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
                //var node = new Uri("http://127.0.0.1:9200");
                //var node = new Uri("http://192.168.100.23:9200");
                //var node = new Uri(uriES);
                //var settings = new ConnectionSettings(node);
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
            // PostgreSQL: lấy id vừa chèn bằng RETURNING (thay cho SELECT SCOPE_IDENTITY() của SQL Server)
            commandString = commandString.TrimEnd(' ', ';');
            object ob = databaseConnection.GetValue(commandString + " RETURNING id");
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
            //try
            //{
            //    DataTable dt = MainForm.configs.databaseConnection.GetTable("SELECT GETDATE() AS CurrentDateTime");
            //    if (dt != null && dt.Rows.Count == 1)
            //    {
            //        dateTime = Convert.ToDateTime(dt.Rows[0]["CurrentDateTime"].ToString());
            //    }
            //}
            //catch
            //{
            //    return dateTime;
            //}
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
                    command = "delete from tbl_temp_crowd_events where event_time < '" + now_0gio.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                    databaseConnection.ExecuteCommand(command);
                }

                if (File.Exists("taobangsql_VungCam.txt"))
                {
                    command = "delete from tbl_temp_restricted_area_events where event_time < '" + now_0gio.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                    databaseConnection.ExecuteCommand(command);
                }

                if (File.Exists("taobangsql_KhoiChay.txt"))
                {
                    command = "delete from tbl_temp_fire_smoke_events where event_time < '" + now_0gio.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                    databaseConnection.ExecuteCommand(command);
                }

                if (File.Exists("taobangsql_DanhNhau.txt"))
                {
                    command = "delete from tbl_temp_fight_events where event_time < '" + now_0gio.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                    databaseConnection.ExecuteCommand(command);
                }

                if (File.Exists("taobangsql_Nga.txt"))
                {
                    command = "delete from tbl_temp_fall_events where event_time < '" + now_0gio.ToString("yyyy-MM-dd HH:mm:ss") + "'";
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

                // Tạo trước partition tháng cho 6 bảng sự kiện (hàm fn_create_all_event_partitions: Database/03_partitions.sql)
                databaseConnection.GetValue("select fn_create_all_event_partitions(12)");

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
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

                    //// thay vì việc lưu ảnh trực tiếp và ổ đĩa mạng
                    //// thì lưu tạm vào ổ local sau đó copy vào ổ đĩa mạng
                    //string tmp = Application.StartupPath + path.Substring(path.LastIndexOf("\\"));
                    //bmp.Save(tmp, ImageFormat.Jpeg);

                    //File.Move(tmp, path);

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
                //string imageFolder_save = @"D:\" + imageFolder;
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
                    imageFolder_save += @"\AnhDangKy\" + now.ToString("yyyy") + "_Thang_" + now.ToString("MM") + @"\" + now.ToString("dd_MM_yyyy");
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
                MessageBox.Show("Error while create data directory: " + ex.Message);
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

            if (oemInfo == "PMH")
            {
                StaticPool.SystemName = "STM AI AN NINH BIỂN BẠC";
                StaticPool.SystemDescription = "PHẦN MỀM NHẬN DẠNG AI AN NINH";
                StaticPool.copyright = "Copyright © Silver Sea Software 2010 - 2023";
                StaticPool.buildDate = "Buid Date: 19/04/2023";
            }

            else if (oemInfo == "MOBIFONE")
            {
                StaticPool.SystemName = "mFACE RECOGNITION";
                StaticPool.SystemDescription = "PHẦN MỀM NHẬN DẠNG AI AN NINH";
                StaticPool.copyright = "Copyright © Mobifone Global - 2023";
                StaticPool.buildDate = "Buid Date: 19/04/2023";
            }
            else
            {
                //StaticPool.SystemName = "STM AI AN NINH BIỂN BẠC";
                //StaticPool.SystemDescription = "PHẦN MỀM NHẬN DẠNG AI AN NINH";
                //StaticPool.copyright = "Copyright © Silver Sea Software 2010 - 2023";
                //StaticPool.buildDate = "Buid Date: 19/04/2023";
            }
        }

        #region Camera config
        // Load lane config file
        public bool isCoKM = false;
        public bool isCoBS = false;
        public bool isCoDD = false;
        public void LoadCameraConfigFile()
        {
            // check file existance
            if (File.Exists(laneConfigFile))
            {
                FileStream fs = null;
                XmlTextReader xmlIn = null;

                try
                {
                    // open file
                    fs = new FileStream(laneConfigFile, FileMode.Open);
                    // create XML reader
                    xmlIn = new XmlTextReader(fs);

                    xmlIn.WhitespaceHandling = WhitespaceHandling.None;
                    xmlIn.MoveToContent();

                    // check for main node
                    if (xmlIn.Name != "configuration")
                    {
                        logger.Error("Can not find configuration node");
                        throw new ApplicationException("Can not find configuration node");
                    }

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for LaneSetting node
                    if (xmlIn.Name != "CameraSetting")
                        throw new ApplicationException("can't find CameraSetting node in config file.");

                    // read lane display
                    idMayTinh = Convert.ToInt32(xmlIn.GetAttribute("idMayTinh"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();


                    #region check for Camera1 node
                    if (xmlIn.Name == "Camera1")
                    {
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enable")))
                            cameras[0].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));

                        cameras[0].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        cameras[0].Name = xmlIn.GetAttribute("name");
                        cameras[0].VideoSource = xmlIn.GetAttribute("videoSource");
                        cameras[0].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                        cameras[0].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                        cameras[0].Login = xmlIn.GetAttribute("login");
                        cameras[0].Password = xmlIn.GetAttribute("password");
                        cameras[0].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                        cameras[0].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                        cameras[0].ProtocolType = ProtocolTypes.GetType(xmlIn.GetAttribute("protocolType"));
                        cameras[0].Resolution = xmlIn.GetAttribute("resolution");
                        cameras[0].Quality = xmlIn.GetAttribute("quality");
                        cameras[0].FrameRate = Convert.ToInt32(xmlIn.GetAttribute("frameRate"));
                        cameras[0].EnableDualStream = Convert.ToBoolean(xmlIn.GetAttribute("enableDualStream"));
                        cameras[0].StreamType2 = StreamTypes.GetType(xmlIn.GetAttribute("streamType2"));

                        cameras[0].FlipX = Convert.ToBoolean(xmlIn.GetAttribute("flipX"));
                        cameras[0].FlipY = Convert.ToBoolean(xmlIn.GetAttribute("flipY"));
                        cameras[0].Rotare90 = Convert.ToBoolean(xmlIn.GetAttribute("rotare90"));
                        cameras[0].TextOverlay = xmlIn.GetAttribute("textOverlay");
                        cameras[0].TextOverlayColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("textOverlayColor"));
                        cameras[0].TextOverlayLocation = (TextOverlayLocation)int.Parse(xmlIn.GetAttribute("textOverlayLocation"));
                        cameras[0].TextOverlaySize = int.Parse(xmlIn.GetAttribute("textOverlaySize"));
                        cameras[0].ShowOverlayFrameRate = Convert.ToBoolean(xmlIn.GetAttribute("showOverlayFrameRate"));
                        cameras[0].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayStream")))
                            cameras[0].DisplayStream = Convert.ToInt32(xmlIn.GetAttribute("displayStream"));

                        cameras[0].EnableMotionDetection = Convert.ToBoolean(xmlIn.GetAttribute("enableMotionDetection"));
                        cameras[0].MotionDetectionInterval = Convert.ToInt32(xmlIn.GetAttribute("motionDetectionInterval"));
                        if (cameras[0].MotionDetectionInterval < 100)
                            cameras[0].MotionDetectionInterval = 100;
                        cameras[0].MotionAlarmLevel = Convert.ToInt32(xmlIn.GetAttribute("motionAlarmLevel"));
                        cameras[0].MotionRegions = xmlIn.GetAttribute("motionRegions");
                        cameras[0].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                        cameras[0].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                        cameras[0].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                        cameras[0].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                        cameras[0].Description = xmlIn.GetAttribute("description");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonPointString")))
                            cameras[0].MotionPolygonPointString = xmlIn.GetAttribute("motionPolygonPointString");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonColor")))
                            cameras[0].MotionPolygonColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("motionPolygonColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionPolygon")))
                            cameras[0].DisplayMotionPolygon = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionPolygon"));

                        cameras[0].LPRRegions = xmlIn.GetAttribute("lprRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("lprRegionColor")))
                            cameras[0].LPRRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("lprRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayLPRRegion")))
                            cameras[0].DisplayLPRRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayLPRRegion"));

                        cameras[0].RecognitionRegions = xmlIn.GetAttribute("recognitionRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("recognitionRegionColor")))
                            cameras[0].RecognitionRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("recognitionRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayRecognitionRegion")))
                            cameras[0].DisplayRecognitionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayRecognitionRegion"));

                        cameras[0].MinPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("minPlateWidth"));
                        cameras[0].MinPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("minPlateHeight"));
                        cameras[0].MaxPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("maxPlateWidth"));
                        cameras[0].MaxPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("maxPlateHeight"));

                        cameras[0].MinFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("minFaceWidth"));
                        cameras[0].MinFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("minFaceHeight"));
                        cameras[0].MaxFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("maxFaceWidth"));
                        cameras[0].MaxFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("maxFaceHeight"));

                        cameras[0].MinConfidenceDay = (float)double.Parse(xmlIn.GetAttribute("minConfidenceDay"), System.Globalization.CultureInfo.InvariantCulture);
                        cameras[0].MinConfidenceNight = (float)double.Parse(xmlIn.GetAttribute("minConfidenceNight"), System.Globalization.CultureInfo.InvariantCulture);

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("gateID")))
                            cameras[0].GateID = Convert.ToInt32(xmlIn.GetAttribute("gateID"));
                        cameras[0].LaneID = Convert.ToInt32(xmlIn.GetAttribute("laneID"));
                        cameras[0].LaneDirection = Convert.ToInt32(xmlIn.GetAttribute("laneDirection"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("laneLocation")))
                        {
                            cameras[0].LaneLocation = xmlIn.GetAttribute("laneLocation");
                            cameras[0].LaneDescription = xmlIn.GetAttribute("laneDescription");                            
                        }
                        cameras[0].GPS = xmlIn.GetAttribute("gps");
                        cameras[0].CaptureMode = Convert.ToInt32(xmlIn.GetAttribute("captureMode"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("captureInterval")))
                            cameras[0].CaptureInterval = Convert.ToInt32(xmlIn.GetAttribute("captureInterval"));
                        if (cameras[0].CaptureInterval < 200)
                            cameras[0].CaptureInterval = 200;

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("ioDevice")))
                            cameras[0].Input = Convert.ToInt32(xmlIn.GetAttribute("ioDevice"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("output")))
                            cameras[0].Output = Convert.ToInt32(xmlIn.GetAttribute("output"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgtd")))
                            cameras[0].TGTD = Convert.ToInt32(xmlIn.GetAttribute("tgtd"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("input")))
                            cameras[0].Input = Convert.ToInt32(xmlIn.GetAttribute("input"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgcx")))
                            cameras[0].TGCX = Convert.ToInt32(xmlIn.GetAttribute("tgcx"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgn")))
                            cameras[0].TGN = Convert.ToInt32(xmlIn.GetAttribute("tgn"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enableExternalANPRServer")))
                            cameras[0].EnableExternalANPRServer = Convert.ToBoolean(xmlIn.GetAttribute("enableExternalANPRServer"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerIP")))
                            cameras[0].ExternalANPRServerIP = xmlIn.GetAttribute("externalANPRServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerPort")))
                            cameras[0].ExternalANPRServerPort = Convert.ToInt32(xmlIn.GetAttribute("externalANPRServerPort"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerIP")))
                            cameras[0].ReportServerIP = xmlIn.GetAttribute("reportServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPort")))
                            cameras[0].ReportServerPort = Convert.ToInt32(xmlIn.GetAttribute("reportServerPort"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPath")))
                            cameras[0].ReportServerPath = xmlIn.GetAttribute("reportServerPath");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath")))
                            cameras[0].VideoPath = xmlIn.GetAttribute("videoPath");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath2")))
                            cameras[0].VideoPath2 = xmlIn.GetAttribute("videoPath2");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region check for Camera2 node
                    if (xmlIn.Name == "Camera2")
                    {
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enable")))
                            cameras[1].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        cameras[1].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        cameras[1].Name = xmlIn.GetAttribute("name");
                        cameras[1].VideoSource = xmlIn.GetAttribute("videoSource");
                        cameras[1].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                        cameras[1].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                        cameras[1].Login = xmlIn.GetAttribute("login");
                        cameras[1].Password = xmlIn.GetAttribute("password");
                        cameras[1].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                        cameras[1].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                        cameras[1].ProtocolType = ProtocolTypes.GetType(xmlIn.GetAttribute("protocolType"));
                        cameras[1].Resolution = xmlIn.GetAttribute("resolution");
                        cameras[1].Quality = xmlIn.GetAttribute("quality");
                        cameras[1].FrameRate = Convert.ToInt32(xmlIn.GetAttribute("frameRate"));
                        cameras[1].EnableDualStream = Convert.ToBoolean(xmlIn.GetAttribute("enableDualStream"));
                        cameras[1].StreamType2 = StreamTypes.GetType(xmlIn.GetAttribute("streamType2"));

                        cameras[1].FlipX = Convert.ToBoolean(xmlIn.GetAttribute("flipX"));
                        cameras[1].FlipY = Convert.ToBoolean(xmlIn.GetAttribute("flipY"));
                        cameras[1].Rotare90 = Convert.ToBoolean(xmlIn.GetAttribute("rotare90"));
                        cameras[1].TextOverlay = xmlIn.GetAttribute("textOverlay");
                        cameras[1].TextOverlayColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("textOverlayColor"));
                        cameras[1].TextOverlayLocation = (TextOverlayLocation)int.Parse(xmlIn.GetAttribute("textOverlayLocation"));
                        cameras[1].TextOverlaySize = int.Parse(xmlIn.GetAttribute("textOverlaySize"));
                        cameras[1].ShowOverlayFrameRate = Convert.ToBoolean(xmlIn.GetAttribute("showOverlayFrameRate"));
                        cameras[1].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayStream")))
                            cameras[1].DisplayStream = Convert.ToInt32(xmlIn.GetAttribute("displayStream"));

                        cameras[1].EnableMotionDetection = Convert.ToBoolean(xmlIn.GetAttribute("enableMotionDetection"));
                        cameras[1].MotionDetectionInterval = Convert.ToInt32(xmlIn.GetAttribute("motionDetectionInterval"));
                        if (cameras[1].MotionDetectionInterval < 100)
                            cameras[1].MotionDetectionInterval = 100;
                        cameras[1].MotionAlarmLevel = Convert.ToInt32(xmlIn.GetAttribute("motionAlarmLevel"));
                        cameras[1].MotionRegions = xmlIn.GetAttribute("motionRegions");
                        cameras[1].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                        cameras[1].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                        cameras[1].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                        cameras[1].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                        cameras[1].Description = xmlIn.GetAttribute("description");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonPointString")))
                            cameras[1].MotionPolygonPointString = xmlIn.GetAttribute("motionPolygonPointString");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonColor")))
                            cameras[1].MotionPolygonColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("motionPolygonColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionPolygon")))
                            cameras[1].DisplayMotionPolygon = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionPolygon"));

                        cameras[1].LPRRegions = xmlIn.GetAttribute("lprRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("lprRegionColor")))
                            cameras[1].LPRRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("lprRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayLPRRegion")))
                            cameras[1].DisplayLPRRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayLPRRegion"));

                        cameras[1].RecognitionRegions = xmlIn.GetAttribute("recognitionRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("recognitionRegionColor")))
                            cameras[1].RecognitionRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("recognitionRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayRecognitionRegion")))
                            cameras[1].DisplayRecognitionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayRecognitionRegion"));

                        cameras[1].MinPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("minPlateWidth"));
                        cameras[1].MinPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("minPlateHeight"));
                        cameras[1].MaxPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("maxPlateWidth"));
                        cameras[1].MaxPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("maxPlateHeight"));

                        cameras[1].MinFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("minFaceWidth"));
                        cameras[1].MinFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("minFaceHeight"));
                        cameras[1].MaxFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("maxFaceWidth"));
                        cameras[1].MaxFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("maxFaceHeight"));

                        cameras[1].MinConfidenceDay = (float)double.Parse(xmlIn.GetAttribute("minConfidenceDay"), System.Globalization.CultureInfo.InvariantCulture);
                        cameras[1].MinConfidenceNight = (float)double.Parse(xmlIn.GetAttribute("minConfidenceNight"), System.Globalization.CultureInfo.InvariantCulture);

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("gateID")))
                            cameras[1].GateID = Convert.ToInt32(xmlIn.GetAttribute("gateID"));
                        cameras[1].LaneID = Convert.ToInt32(xmlIn.GetAttribute("laneID"));
                        cameras[1].LaneDirection = Convert.ToInt32(xmlIn.GetAttribute("laneDirection"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("laneLocation")))
                        {
                            cameras[1].LaneLocation = xmlIn.GetAttribute("laneLocation");
                            cameras[1].LaneDescription = xmlIn.GetAttribute("laneDescription");
                        }
                        cameras[1].GPS = xmlIn.GetAttribute("gps");
                        cameras[1].CaptureMode = Convert.ToInt32(xmlIn.GetAttribute("captureMode"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("captureInterval")))
                            cameras[1].CaptureInterval = Convert.ToInt32(xmlIn.GetAttribute("captureInterval"));
                        if (cameras[1].CaptureInterval < 200)
                            cameras[1].CaptureInterval = 200;

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("ioDevice")))
                            cameras[1].Input = Convert.ToInt32(xmlIn.GetAttribute("ioDevice"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("output")))
                            cameras[1].Output = Convert.ToInt32(xmlIn.GetAttribute("output"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgtd")))
                            cameras[1].TGTD = Convert.ToInt32(xmlIn.GetAttribute("tgtd"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("input")))
                            cameras[1].Input = Convert.ToInt32(xmlIn.GetAttribute("input"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgcx")))
                            cameras[1].TGCX = Convert.ToInt32(xmlIn.GetAttribute("tgcx"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgn")))
                            cameras[1].TGN = Convert.ToInt32(xmlIn.GetAttribute("tgn"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enableExternalANPRServer")))
                            cameras[1].EnableExternalANPRServer = Convert.ToBoolean(xmlIn.GetAttribute("enableExternalANPRServer"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerIP")))
                            cameras[1].ExternalANPRServerIP = xmlIn.GetAttribute("externalANPRServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerPort")))
                            cameras[1].ExternalANPRServerPort = Convert.ToInt32(xmlIn.GetAttribute("externalANPRServerPort"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerIP")))
                            cameras[1].ReportServerIP = xmlIn.GetAttribute("reportServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPort")))
                            cameras[1].ReportServerPort = Convert.ToInt32(xmlIn.GetAttribute("reportServerPort"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPath")))
                            cameras[1].ReportServerPath = xmlIn.GetAttribute("reportServerPath");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath")))
                            cameras[1].VideoPath = xmlIn.GetAttribute("videoPath");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath2")))
                            cameras[1].VideoPath2 = xmlIn.GetAttribute("videoPath2");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region check for Camera3 node
                    if (xmlIn.Name == "Camera3")
                    {
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enable")))
                            cameras[2].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        cameras[2].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        cameras[2].Name = xmlIn.GetAttribute("name");
                        cameras[2].VideoSource = xmlIn.GetAttribute("videoSource");
                        cameras[2].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                        cameras[2].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                        cameras[2].Login = xmlIn.GetAttribute("login");
                        cameras[2].Password = xmlIn.GetAttribute("password");
                        cameras[2].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                        cameras[2].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                        cameras[2].ProtocolType = ProtocolTypes.GetType(xmlIn.GetAttribute("protocolType"));
                        cameras[2].Resolution = xmlIn.GetAttribute("resolution");
                        cameras[2].Quality = xmlIn.GetAttribute("quality");
                        cameras[2].FrameRate = Convert.ToInt32(xmlIn.GetAttribute("frameRate"));
                        cameras[2].EnableDualStream = Convert.ToBoolean(xmlIn.GetAttribute("enableDualStream"));
                        cameras[2].StreamType2 = StreamTypes.GetType(xmlIn.GetAttribute("streamType2"));

                        cameras[2].FlipX = Convert.ToBoolean(xmlIn.GetAttribute("flipX"));
                        cameras[2].FlipY = Convert.ToBoolean(xmlIn.GetAttribute("flipY"));
                        cameras[2].Rotare90 = Convert.ToBoolean(xmlIn.GetAttribute("rotare90"));
                        cameras[2].TextOverlay = xmlIn.GetAttribute("textOverlay");
                        cameras[2].TextOverlayColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("textOverlayColor"));
                        cameras[2].TextOverlayLocation = (TextOverlayLocation)int.Parse(xmlIn.GetAttribute("textOverlayLocation"));
                        cameras[2].TextOverlaySize = int.Parse(xmlIn.GetAttribute("textOverlaySize"));
                        cameras[2].ShowOverlayFrameRate = Convert.ToBoolean(xmlIn.GetAttribute("showOverlayFrameRate"));
                        cameras[2].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayStream")))
                            cameras[2].DisplayStream = Convert.ToInt32(xmlIn.GetAttribute("displayStream"));

                        cameras[2].EnableMotionDetection = Convert.ToBoolean(xmlIn.GetAttribute("enableMotionDetection"));
                        cameras[2].MotionDetectionInterval = Convert.ToInt32(xmlIn.GetAttribute("motionDetectionInterval"));
                        if (cameras[2].MotionDetectionInterval < 100)
                            cameras[2].MotionDetectionInterval = 100;
                        cameras[2].MotionAlarmLevel = Convert.ToInt32(xmlIn.GetAttribute("motionAlarmLevel"));
                        cameras[2].MotionRegions = xmlIn.GetAttribute("motionRegions");
                        cameras[2].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                        cameras[2].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                        cameras[2].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                        cameras[2].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                        cameras[2].Description = xmlIn.GetAttribute("description");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonPointString")))
                            cameras[2].MotionPolygonPointString = xmlIn.GetAttribute("motionPolygonPointString");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonColor")))
                            cameras[2].MotionPolygonColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("motionPolygonColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionPolygon")))
                            cameras[2].DisplayMotionPolygon = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionPolygon"));

                        cameras[2].LPRRegions = xmlIn.GetAttribute("lprRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("lprRegionColor")))
                            cameras[2].LPRRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("lprRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayLPRRegion")))
                            cameras[2].DisplayLPRRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayLPRRegion"));

                        cameras[2].RecognitionRegions = xmlIn.GetAttribute("recognitionRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("recognitionRegionColor")))
                            cameras[2].RecognitionRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("recognitionRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayRecognitionRegion")))
                            cameras[2].DisplayRecognitionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayRecognitionRegion"));

                        cameras[2].MinPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("minPlateWidth"));
                        cameras[2].MinPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("minPlateHeight"));
                        cameras[2].MaxPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("maxPlateWidth"));
                        cameras[2].MaxPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("maxPlateHeight"));

                        cameras[2].MinFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("minFaceWidth"));
                        cameras[2].MinFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("minFaceHeight"));
                        cameras[2].MaxFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("maxFaceWidth"));
                        cameras[2].MaxFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("maxFaceHeight"));

                        cameras[2].MinConfidenceDay = (float)double.Parse(xmlIn.GetAttribute("minConfidenceDay"), System.Globalization.CultureInfo.InvariantCulture);
                        cameras[2].MinConfidenceNight = (float)double.Parse(xmlIn.GetAttribute("minConfidenceNight"), System.Globalization.CultureInfo.InvariantCulture);

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("gateID")))
                            cameras[2].GateID = Convert.ToInt32(xmlIn.GetAttribute("gateID"));
                        cameras[2].LaneID = Convert.ToInt32(xmlIn.GetAttribute("laneID"));
                        cameras[2].LaneDirection = Convert.ToInt32(xmlIn.GetAttribute("laneDirection"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("laneLocation")))
                        {
                            cameras[2].LaneLocation = xmlIn.GetAttribute("laneLocation");
                            cameras[2].LaneDescription = xmlIn.GetAttribute("laneDescription");
                            
                        }
                        cameras[2].GPS = xmlIn.GetAttribute("gps");
                        cameras[2].CaptureMode = Convert.ToInt32(xmlIn.GetAttribute("captureMode"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("captureInterval")))
                            cameras[2].CaptureInterval = Convert.ToInt32(xmlIn.GetAttribute("captureInterval"));
                        if (cameras[2].CaptureInterval < 200)
                            cameras[2].CaptureInterval = 200;

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("ioDevice")))
                            cameras[2].Input = Convert.ToInt32(xmlIn.GetAttribute("ioDevice"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("output")))
                            cameras[2].Output = Convert.ToInt32(xmlIn.GetAttribute("output"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgtd")))
                            cameras[2].TGTD = Convert.ToInt32(xmlIn.GetAttribute("tgtd"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("input")))
                            cameras[2].Input = Convert.ToInt32(xmlIn.GetAttribute("input"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgcx")))
                            cameras[2].TGCX = Convert.ToInt32(xmlIn.GetAttribute("tgcx"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgn")))
                            cameras[2].TGN = Convert.ToInt32(xmlIn.GetAttribute("tgn"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enableExternalANPRServer")))
                            cameras[2].EnableExternalANPRServer = Convert.ToBoolean(xmlIn.GetAttribute("enableExternalANPRServer"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerIP")))
                            cameras[2].ExternalANPRServerIP = xmlIn.GetAttribute("externalANPRServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerPort")))
                            cameras[2].ExternalANPRServerPort = Convert.ToInt32(xmlIn.GetAttribute("externalANPRServerPort"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerIP")))
                            cameras[2].ReportServerIP = xmlIn.GetAttribute("reportServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPort")))
                            cameras[2].ReportServerPort = Convert.ToInt32(xmlIn.GetAttribute("reportServerPort"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPath")))
                            cameras[2].ReportServerPath = xmlIn.GetAttribute("reportServerPath");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath")))
                            cameras[2].VideoPath = xmlIn.GetAttribute("videoPath");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath2")))
                            cameras[2].VideoPath2 = xmlIn.GetAttribute("videoPath2");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region check for Camera4 node
                    if (xmlIn.Name == "Camera4")
                    {
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enable")))
                            cameras[3].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        cameras[3].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        cameras[3].Name = xmlIn.GetAttribute("name");
                        cameras[3].VideoSource = xmlIn.GetAttribute("videoSource");
                        cameras[3].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                        cameras[3].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                        cameras[3].Login = xmlIn.GetAttribute("login");
                        cameras[3].Password = xmlIn.GetAttribute("password");
                        cameras[3].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                        cameras[3].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                        cameras[3].ProtocolType = ProtocolTypes.GetType(xmlIn.GetAttribute("protocolType"));
                        cameras[3].Resolution = xmlIn.GetAttribute("resolution");
                        cameras[3].Quality = xmlIn.GetAttribute("quality");
                        cameras[3].FrameRate = Convert.ToInt32(xmlIn.GetAttribute("frameRate"));
                        cameras[3].EnableDualStream = Convert.ToBoolean(xmlIn.GetAttribute("enableDualStream"));
                        cameras[3].StreamType2 = StreamTypes.GetType(xmlIn.GetAttribute("streamType2"));

                        cameras[3].FlipX = Convert.ToBoolean(xmlIn.GetAttribute("flipX"));
                        cameras[3].FlipY = Convert.ToBoolean(xmlIn.GetAttribute("flipY"));
                        cameras[3].Rotare90 = Convert.ToBoolean(xmlIn.GetAttribute("rotare90"));
                        cameras[3].TextOverlay = xmlIn.GetAttribute("textOverlay");
                        cameras[3].TextOverlayColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("textOverlayColor"));
                        cameras[3].TextOverlayLocation = (TextOverlayLocation)int.Parse(xmlIn.GetAttribute("textOverlayLocation"));
                        cameras[3].TextOverlaySize = int.Parse(xmlIn.GetAttribute("textOverlaySize"));
                        cameras[3].ShowOverlayFrameRate = Convert.ToBoolean(xmlIn.GetAttribute("showOverlayFrameRate"));
                        cameras[3].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayStream")))
                            cameras[3].DisplayStream = Convert.ToInt32(xmlIn.GetAttribute("displayStream"));

                        cameras[3].EnableMotionDetection = Convert.ToBoolean(xmlIn.GetAttribute("enableMotionDetection"));
                        cameras[3].MotionDetectionInterval = Convert.ToInt32(xmlIn.GetAttribute("motionDetectionInterval"));
                        if (cameras[3].MotionDetectionInterval < 100)
                            cameras[3].MotionDetectionInterval = 100;
                        cameras[3].MotionAlarmLevel = Convert.ToInt32(xmlIn.GetAttribute("motionAlarmLevel"));
                        cameras[3].MotionRegions = xmlIn.GetAttribute("motionRegions");
                        cameras[3].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                        cameras[3].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                        cameras[3].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                        cameras[3].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                        cameras[3].Description = xmlIn.GetAttribute("description");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonPointString")))
                            cameras[3].MotionPolygonPointString = xmlIn.GetAttribute("motionPolygonPointString");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonColor")))
                            cameras[3].MotionPolygonColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("motionPolygonColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionPolygon")))
                            cameras[3].DisplayMotionPolygon = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionPolygon"));

                        cameras[3].LPRRegions = xmlIn.GetAttribute("lprRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("lprRegionColor")))
                            cameras[3].LPRRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("lprRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayLPRRegion")))
                            cameras[3].DisplayLPRRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayLPRRegion"));

                        cameras[3].RecognitionRegions = xmlIn.GetAttribute("recognitionRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("recognitionRegionColor")))
                            cameras[3].RecognitionRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("recognitionRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayRecognitionRegion")))
                            cameras[3].DisplayRecognitionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayRecognitionRegion"));

                        cameras[3].MinPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("minPlateWidth"));
                        cameras[3].MinPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("minPlateHeight"));
                        cameras[3].MaxPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("maxPlateWidth"));
                        cameras[3].MaxPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("maxPlateHeight"));

                        cameras[3].MinFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("minFaceWidth"));
                        cameras[3].MinFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("minFaceHeight"));
                        cameras[3].MaxFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("maxFaceWidth"));
                        cameras[3].MaxFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("maxFaceHeight"));

                        cameras[3].MinConfidenceDay = (float)double.Parse(xmlIn.GetAttribute("minConfidenceDay"), System.Globalization.CultureInfo.InvariantCulture);
                        cameras[3].MinConfidenceNight = (float)double.Parse(xmlIn.GetAttribute("minConfidenceNight"), System.Globalization.CultureInfo.InvariantCulture);

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("gateID")))
                            cameras[3].GateID = Convert.ToInt32(xmlIn.GetAttribute("gateID"));
                        cameras[3].LaneID = Convert.ToInt32(xmlIn.GetAttribute("laneID"));
                        cameras[3].LaneDirection = Convert.ToInt32(xmlIn.GetAttribute("laneDirection"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("laneLocation")))
                        {
                            cameras[3].LaneLocation = xmlIn.GetAttribute("laneLocation");
                            cameras[3].LaneDescription = xmlIn.GetAttribute("laneDescription");
                            
                        }
                        cameras[3].GPS = xmlIn.GetAttribute("gps");
                        cameras[3].CaptureMode = Convert.ToInt32(xmlIn.GetAttribute("captureMode"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("captureInterval")))
                            cameras[3].CaptureInterval = Convert.ToInt32(xmlIn.GetAttribute("captureInterval"));
                        if (cameras[3].CaptureInterval < 200)
                            cameras[3].CaptureInterval = 200;

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("ioDevice")))
                            cameras[3].Input = Convert.ToInt32(xmlIn.GetAttribute("ioDevice"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("output")))
                            cameras[3].Output = Convert.ToInt32(xmlIn.GetAttribute("output"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgtd")))
                            cameras[3].TGTD = Convert.ToInt32(xmlIn.GetAttribute("tgtd"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("input")))
                            cameras[3].Input = Convert.ToInt32(xmlIn.GetAttribute("input"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgcx")))
                            cameras[3].TGCX = Convert.ToInt32(xmlIn.GetAttribute("tgcx"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgn")))
                            cameras[3].TGN = Convert.ToInt32(xmlIn.GetAttribute("tgn"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enableExternalANPRServer")))
                            cameras[3].EnableExternalANPRServer = Convert.ToBoolean(xmlIn.GetAttribute("enableExternalANPRServer"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerIP")))
                            cameras[3].ExternalANPRServerIP = xmlIn.GetAttribute("externalANPRServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerPort")))
                            cameras[3].ExternalANPRServerPort = Convert.ToInt32(xmlIn.GetAttribute("externalANPRServerPort"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerIP")))
                            cameras[3].ReportServerIP = xmlIn.GetAttribute("reportServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPort")))
                            cameras[3].ReportServerPort = Convert.ToInt32(xmlIn.GetAttribute("reportServerPort"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPath")))
                            cameras[3].ReportServerPath = xmlIn.GetAttribute("reportServerPath");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath")))
                            cameras[3].VideoPath = xmlIn.GetAttribute("videoPath");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath2")))
                            cameras[3].VideoPath2 = xmlIn.GetAttribute("videoPath2");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region check for Camera5 node
                    if (xmlIn.Name == "Camera5")
                    {
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enable")))
                            cameras[4].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        cameras[4].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        cameras[4].Name = xmlIn.GetAttribute("name");
                        cameras[4].VideoSource = xmlIn.GetAttribute("videoSource");
                        cameras[4].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                        cameras[4].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                        cameras[4].Login = xmlIn.GetAttribute("login");
                        cameras[4].Password = xmlIn.GetAttribute("password");
                        cameras[4].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                        cameras[4].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                        cameras[4].ProtocolType = ProtocolTypes.GetType(xmlIn.GetAttribute("protocolType"));
                        cameras[4].Resolution = xmlIn.GetAttribute("resolution");
                        cameras[4].Quality = xmlIn.GetAttribute("quality");
                        cameras[4].FrameRate = Convert.ToInt32(xmlIn.GetAttribute("frameRate"));
                        cameras[4].EnableDualStream = Convert.ToBoolean(xmlIn.GetAttribute("enableDualStream"));
                        cameras[4].StreamType2 = StreamTypes.GetType(xmlIn.GetAttribute("streamType2"));

                        cameras[4].FlipX = Convert.ToBoolean(xmlIn.GetAttribute("flipX"));
                        cameras[4].FlipY = Convert.ToBoolean(xmlIn.GetAttribute("flipY"));
                        cameras[4].Rotare90 = Convert.ToBoolean(xmlIn.GetAttribute("rotare90"));
                        cameras[4].TextOverlay = xmlIn.GetAttribute("textOverlay");
                        cameras[4].TextOverlayColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("textOverlayColor"));
                        cameras[4].TextOverlayLocation = (TextOverlayLocation)int.Parse(xmlIn.GetAttribute("textOverlayLocation"));
                        cameras[4].TextOverlaySize = int.Parse(xmlIn.GetAttribute("textOverlaySize"));
                        cameras[4].ShowOverlayFrameRate = Convert.ToBoolean(xmlIn.GetAttribute("showOverlayFrameRate"));
                        cameras[4].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayStream")))
                            cameras[4].DisplayStream = Convert.ToInt32(xmlIn.GetAttribute("displayStream"));

                        cameras[4].EnableMotionDetection = Convert.ToBoolean(xmlIn.GetAttribute("enableMotionDetection"));
                        cameras[4].MotionDetectionInterval = Convert.ToInt32(xmlIn.GetAttribute("motionDetectionInterval"));
                        if (cameras[4].MotionDetectionInterval < 100)
                            cameras[4].MotionDetectionInterval = 100;
                        cameras[4].MotionAlarmLevel = Convert.ToInt32(xmlIn.GetAttribute("motionAlarmLevel"));
                        cameras[4].MotionRegions = xmlIn.GetAttribute("motionRegions");
                        cameras[4].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                        cameras[4].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                        cameras[4].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                        cameras[4].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                        cameras[4].Description = xmlIn.GetAttribute("description");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonPointString")))
                            cameras[4].MotionPolygonPointString = xmlIn.GetAttribute("motionPolygonPointString");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonColor")))
                            cameras[4].MotionPolygonColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("motionPolygonColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionPolygon")))
                            cameras[4].DisplayMotionPolygon = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionPolygon"));

                        cameras[4].LPRRegions = xmlIn.GetAttribute("lprRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("lprRegionColor")))
                            cameras[4].LPRRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("lprRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayLPRRegion")))
                            cameras[4].DisplayLPRRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayLPRRegion"));

                        cameras[4].RecognitionRegions = xmlIn.GetAttribute("recognitionRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("recognitionRegionColor")))
                            cameras[4].RecognitionRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("recognitionRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayRecognitionRegion")))
                            cameras[4].DisplayRecognitionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayRecognitionRegion"));

                        cameras[4].MinPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("minPlateWidth"));
                        cameras[4].MinPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("minPlateHeight"));
                        cameras[4].MaxPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("maxPlateWidth"));
                        cameras[4].MaxPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("maxPlateHeight"));

                        cameras[4].MinFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("minFaceWidth"));
                        cameras[4].MinFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("minFaceHeight"));
                        cameras[4].MaxFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("maxFaceWidth"));
                        cameras[4].MaxFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("maxFaceHeight"));

                        cameras[4].MinConfidenceDay = (float)double.Parse(xmlIn.GetAttribute("minConfidenceDay"), System.Globalization.CultureInfo.InvariantCulture);
                        cameras[4].MinConfidenceNight = (float)double.Parse(xmlIn.GetAttribute("minConfidenceNight"), System.Globalization.CultureInfo.InvariantCulture);

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("gateID")))
                            cameras[4].GateID = Convert.ToInt32(xmlIn.GetAttribute("gateID"));
                        cameras[4].LaneID = Convert.ToInt32(xmlIn.GetAttribute("laneID"));
                        cameras[4].LaneDirection = Convert.ToInt32(xmlIn.GetAttribute("laneDirection"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("laneLocation")))
                        {
                            cameras[4].LaneLocation = xmlIn.GetAttribute("laneLocation");
                            cameras[4].LaneDescription = xmlIn.GetAttribute("laneDescription");
                        }
                        cameras[4].GPS = xmlIn.GetAttribute("gps");

                        cameras[4].CaptureMode = Convert.ToInt32(xmlIn.GetAttribute("captureMode"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("captureInterval")))
                            cameras[4].CaptureInterval = Convert.ToInt32(xmlIn.GetAttribute("captureInterval"));
                        if (cameras[4].CaptureInterval < 200)
                            cameras[4].CaptureInterval = 200;

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("ioDevice")))
                            cameras[4].Input = Convert.ToInt32(xmlIn.GetAttribute("ioDevice"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("output")))
                            cameras[4].Output = Convert.ToInt32(xmlIn.GetAttribute("output"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgtd")))
                            cameras[4].TGTD = Convert.ToInt32(xmlIn.GetAttribute("tgtd"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("input")))
                            cameras[4].Input = Convert.ToInt32(xmlIn.GetAttribute("input"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgcx")))
                            cameras[4].TGCX = Convert.ToInt32(xmlIn.GetAttribute("tgcx"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgn")))
                            cameras[4].TGN = Convert.ToInt32(xmlIn.GetAttribute("tgn"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enableExternalANPRServer")))
                            cameras[4].EnableExternalANPRServer = Convert.ToBoolean(xmlIn.GetAttribute("enableExternalANPRServer"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerIP")))
                            cameras[4].ExternalANPRServerIP = xmlIn.GetAttribute("externalANPRServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerPort")))
                            cameras[4].ExternalANPRServerPort = Convert.ToInt32(xmlIn.GetAttribute("externalANPRServerPort"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerIP")))
                            cameras[4].ReportServerIP = xmlIn.GetAttribute("reportServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPort")))
                            cameras[4].ReportServerPort = Convert.ToInt32(xmlIn.GetAttribute("reportServerPort"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPath")))
                            cameras[4].ReportServerPath = xmlIn.GetAttribute("reportServerPath");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath")))
                            cameras[4].VideoPath = xmlIn.GetAttribute("videoPath");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath2")))
                            cameras[4].VideoPath2 = xmlIn.GetAttribute("videoPath2");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region check for Camera6 node
                    if (xmlIn.Name == "Camera6")
                    {
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enable")))
                            cameras[5].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        cameras[5].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        cameras[5].Name = xmlIn.GetAttribute("name");
                        cameras[5].VideoSource = xmlIn.GetAttribute("videoSource");
                        cameras[5].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                        cameras[5].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                        cameras[5].Login = xmlIn.GetAttribute("login");
                        cameras[5].Password = xmlIn.GetAttribute("password");
                        cameras[5].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                        cameras[5].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                        cameras[5].ProtocolType = ProtocolTypes.GetType(xmlIn.GetAttribute("protocolType"));
                        cameras[5].Resolution = xmlIn.GetAttribute("resolution");
                        cameras[5].Quality = xmlIn.GetAttribute("quality");
                        cameras[5].FrameRate = Convert.ToInt32(xmlIn.GetAttribute("frameRate"));
                        cameras[5].EnableDualStream = Convert.ToBoolean(xmlIn.GetAttribute("enableDualStream"));
                        cameras[5].StreamType2 = StreamTypes.GetType(xmlIn.GetAttribute("streamType2"));

                        cameras[5].FlipX = Convert.ToBoolean(xmlIn.GetAttribute("flipX"));
                        cameras[5].FlipY = Convert.ToBoolean(xmlIn.GetAttribute("flipY"));
                        cameras[5].Rotare90 = Convert.ToBoolean(xmlIn.GetAttribute("rotare90"));
                        cameras[5].TextOverlay = xmlIn.GetAttribute("textOverlay");
                        cameras[5].TextOverlayColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("textOverlayColor"));
                        cameras[5].TextOverlayLocation = (TextOverlayLocation)int.Parse(xmlIn.GetAttribute("textOverlayLocation"));
                        cameras[5].TextOverlaySize = int.Parse(xmlIn.GetAttribute("textOverlaySize"));
                        cameras[5].ShowOverlayFrameRate = Convert.ToBoolean(xmlIn.GetAttribute("showOverlayFrameRate"));
                        cameras[5].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayStream")))
                            cameras[5].DisplayStream = Convert.ToInt32(xmlIn.GetAttribute("displayStream"));

                        cameras[5].EnableMotionDetection = Convert.ToBoolean(xmlIn.GetAttribute("enableMotionDetection"));
                        cameras[5].MotionDetectionInterval = Convert.ToInt32(xmlIn.GetAttribute("motionDetectionInterval"));
                        if (cameras[5].MotionDetectionInterval < 100)
                            cameras[5].MotionDetectionInterval = 100;
                        cameras[5].MotionAlarmLevel = Convert.ToInt32(xmlIn.GetAttribute("motionAlarmLevel"));
                        cameras[5].MotionRegions = xmlIn.GetAttribute("motionRegions");
                        cameras[5].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                        cameras[5].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                        cameras[5].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                        cameras[5].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                        cameras[5].Description = xmlIn.GetAttribute("description");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonPointString")))
                            cameras[5].MotionPolygonPointString = xmlIn.GetAttribute("motionPolygonPointString");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonColor")))
                            cameras[5].MotionPolygonColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("motionPolygonColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionPolygon")))
                            cameras[5].DisplayMotionPolygon = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionPolygon"));

                        cameras[5].LPRRegions = xmlIn.GetAttribute("lprRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("lprRegionColor")))
                            cameras[5].LPRRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("lprRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayLPRRegion")))
                            cameras[5].DisplayLPRRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayLPRRegion"));

                        cameras[5].RecognitionRegions = xmlIn.GetAttribute("recognitionRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("recognitionRegionColor")))
                            cameras[5].RecognitionRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("recognitionRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayRecognitionRegion")))
                            cameras[5].DisplayRecognitionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayRecognitionRegion"));

                        cameras[5].MinPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("minPlateWidth"));
                        cameras[5].MinPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("minPlateHeight"));
                        cameras[5].MaxPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("maxPlateWidth"));
                        cameras[5].MaxPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("maxPlateHeight"));

                        cameras[5].MinFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("minFaceWidth"));
                        cameras[5].MinFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("minFaceHeight"));
                        cameras[5].MaxFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("maxFaceWidth"));
                        cameras[5].MaxFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("maxFaceHeight"));

                        cameras[5].MinConfidenceDay = (float)double.Parse(xmlIn.GetAttribute("minConfidenceDay"), System.Globalization.CultureInfo.InvariantCulture);
                        cameras[5].MinConfidenceNight = (float)double.Parse(xmlIn.GetAttribute("minConfidenceNight"), System.Globalization.CultureInfo.InvariantCulture);

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("gateID")))
                            cameras[5].GateID = Convert.ToInt32(xmlIn.GetAttribute("gateID"));
                        cameras[5].LaneID = Convert.ToInt32(xmlIn.GetAttribute("laneID"));
                        cameras[5].LaneDirection = Convert.ToInt32(xmlIn.GetAttribute("laneDirection"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("laneLocation")))
                        {
                            cameras[5].LaneLocation = xmlIn.GetAttribute("laneLocation");
                            cameras[5].LaneDescription = xmlIn.GetAttribute("laneDescription");
                        }
                        cameras[5].GPS = xmlIn.GetAttribute("gps");

                        cameras[5].CaptureMode = Convert.ToInt32(xmlIn.GetAttribute("captureMode"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("captureInterval")))
                            cameras[5].CaptureInterval = Convert.ToInt32(xmlIn.GetAttribute("captureInterval"));
                        if (cameras[5].CaptureInterval < 200)
                            cameras[5].CaptureInterval = 200;

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("ioDevice")))
                            cameras[5].Input = Convert.ToInt32(xmlIn.GetAttribute("ioDevice"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("output")))
                            cameras[5].Output = Convert.ToInt32(xmlIn.GetAttribute("output"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgtd")))
                            cameras[5].TGTD = Convert.ToInt32(xmlIn.GetAttribute("tgtd"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("input")))
                            cameras[5].Input = Convert.ToInt32(xmlIn.GetAttribute("input"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgcx")))
                            cameras[5].TGCX = Convert.ToInt32(xmlIn.GetAttribute("tgcx"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgn")))
                            cameras[5].TGN = Convert.ToInt32(xmlIn.GetAttribute("tgn"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enableExternalANPRServer")))
                            cameras[5].EnableExternalANPRServer = Convert.ToBoolean(xmlIn.GetAttribute("enableExternalANPRServer"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerIP")))
                            cameras[5].ExternalANPRServerIP = xmlIn.GetAttribute("externalANPRServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerPort")))
                            cameras[5].ExternalANPRServerPort = Convert.ToInt32(xmlIn.GetAttribute("externalANPRServerPort"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerIP")))
                            cameras[5].ReportServerIP = xmlIn.GetAttribute("reportServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPort")))
                            cameras[5].ReportServerPort = Convert.ToInt32(xmlIn.GetAttribute("reportServerPort"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPath")))
                            cameras[5].ReportServerPath = xmlIn.GetAttribute("reportServerPath");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath")))
                            cameras[5].VideoPath = xmlIn.GetAttribute("videoPath");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath2")))
                            cameras[5].VideoPath2 = xmlIn.GetAttribute("videoPath2");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region check for Camera7 node
                    if (xmlIn.Name == "Camera7")
                    {
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enable")))
                            cameras[6].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        cameras[6].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        cameras[6].Name = xmlIn.GetAttribute("name");
                        cameras[6].VideoSource = xmlIn.GetAttribute("videoSource");
                        cameras[6].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                        cameras[6].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                        cameras[6].Login = xmlIn.GetAttribute("login");
                        cameras[6].Password = xmlIn.GetAttribute("password");
                        cameras[6].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                        cameras[6].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                        cameras[6].ProtocolType = ProtocolTypes.GetType(xmlIn.GetAttribute("protocolType"));
                        cameras[6].Resolution = xmlIn.GetAttribute("resolution");
                        cameras[6].Quality = xmlIn.GetAttribute("quality");
                        cameras[6].FrameRate = Convert.ToInt32(xmlIn.GetAttribute("frameRate"));
                        cameras[6].EnableDualStream = Convert.ToBoolean(xmlIn.GetAttribute("enableDualStream"));
                        cameras[6].StreamType2 = StreamTypes.GetType(xmlIn.GetAttribute("streamType2"));

                        cameras[6].FlipX = Convert.ToBoolean(xmlIn.GetAttribute("flipX"));
                        cameras[6].FlipY = Convert.ToBoolean(xmlIn.GetAttribute("flipY"));
                        cameras[6].Rotare90 = Convert.ToBoolean(xmlIn.GetAttribute("rotare90"));
                        cameras[6].TextOverlay = xmlIn.GetAttribute("textOverlay");
                        cameras[6].TextOverlayColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("textOverlayColor"));
                        cameras[6].TextOverlayLocation = (TextOverlayLocation)int.Parse(xmlIn.GetAttribute("textOverlayLocation"));
                        cameras[6].TextOverlaySize = int.Parse(xmlIn.GetAttribute("textOverlaySize"));
                        cameras[6].ShowOverlayFrameRate = Convert.ToBoolean(xmlIn.GetAttribute("showOverlayFrameRate"));
                        cameras[6].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayStream")))
                            cameras[6].DisplayStream = Convert.ToInt32(xmlIn.GetAttribute("displayStream"));

                        cameras[6].EnableMotionDetection = Convert.ToBoolean(xmlIn.GetAttribute("enableMotionDetection"));
                        cameras[6].MotionDetectionInterval = Convert.ToInt32(xmlIn.GetAttribute("motionDetectionInterval"));
                        if (cameras[6].MotionDetectionInterval < 100)
                            cameras[6].MotionDetectionInterval = 100;
                        cameras[6].MotionAlarmLevel = Convert.ToInt32(xmlIn.GetAttribute("motionAlarmLevel"));
                        cameras[6].MotionRegions = xmlIn.GetAttribute("motionRegions");
                        cameras[6].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                        cameras[6].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                        cameras[6].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                        cameras[6].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                        cameras[6].Description = xmlIn.GetAttribute("description");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonPointString")))
                            cameras[6].MotionPolygonPointString = xmlIn.GetAttribute("motionPolygonPointString");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonColor")))
                            cameras[6].MotionPolygonColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("motionPolygonColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionPolygon")))
                            cameras[6].DisplayMotionPolygon = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionPolygon"));

                        cameras[6].LPRRegions = xmlIn.GetAttribute("lprRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("lprRegionColor")))
                            cameras[6].LPRRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("lprRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayLPRRegion")))
                            cameras[6].DisplayLPRRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayLPRRegion"));

                        cameras[6].RecognitionRegions = xmlIn.GetAttribute("recognitionRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("recognitionRegionColor")))
                            cameras[6].RecognitionRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("recognitionRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayRecognitionRegion")))
                            cameras[6].DisplayRecognitionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayRecognitionRegion"));

                        cameras[6].MinPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("minPlateWidth"));
                        cameras[6].MinPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("minPlateHeight"));
                        cameras[6].MaxPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("maxPlateWidth"));
                        cameras[6].MaxPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("maxPlateHeight"));

                        cameras[6].MinFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("minFaceWidth"));
                        cameras[6].MinFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("minFaceHeight"));
                        cameras[6].MaxFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("maxFaceWidth"));
                        cameras[6].MaxFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("maxFaceHeight"));

                        cameras[6].MinConfidenceDay = (float)double.Parse(xmlIn.GetAttribute("minConfidenceDay"), System.Globalization.CultureInfo.InvariantCulture);
                        cameras[6].MinConfidenceNight = (float)double.Parse(xmlIn.GetAttribute("minConfidenceNight"), System.Globalization.CultureInfo.InvariantCulture);

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("gateID")))
                            cameras[6].GateID = Convert.ToInt32(xmlIn.GetAttribute("gateID"));
                        cameras[6].LaneID = Convert.ToInt32(xmlIn.GetAttribute("laneID"));
                        cameras[6].LaneDirection = Convert.ToInt32(xmlIn.GetAttribute("laneDirection"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("laneLocation")))
                        {
                            cameras[6].LaneLocation = xmlIn.GetAttribute("laneLocation");
                            cameras[6].LaneDescription = xmlIn.GetAttribute("laneDescription");
                        }
                        cameras[6].GPS = xmlIn.GetAttribute("gps");

                        cameras[6].CaptureMode = Convert.ToInt32(xmlIn.GetAttribute("captureMode"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("captureInterval")))
                            cameras[6].CaptureInterval = Convert.ToInt32(xmlIn.GetAttribute("captureInterval"));
                        if (cameras[6].CaptureInterval < 200)
                            cameras[6].CaptureInterval = 200;

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("ioDevice")))
                            cameras[6].Input = Convert.ToInt32(xmlIn.GetAttribute("ioDevice"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("output")))
                            cameras[6].Output = Convert.ToInt32(xmlIn.GetAttribute("output"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgtd")))
                            cameras[6].TGTD = Convert.ToInt32(xmlIn.GetAttribute("tgtd"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("input")))
                            cameras[6].Input = Convert.ToInt32(xmlIn.GetAttribute("input"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgcx")))
                            cameras[6].TGCX = Convert.ToInt32(xmlIn.GetAttribute("tgcx"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgn")))
                            cameras[6].TGN = Convert.ToInt32(xmlIn.GetAttribute("tgn"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enableExternalANPRServer")))
                            cameras[6].EnableExternalANPRServer = Convert.ToBoolean(xmlIn.GetAttribute("enableExternalANPRServer"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerIP")))
                            cameras[6].ExternalANPRServerIP = xmlIn.GetAttribute("externalANPRServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerPort")))
                            cameras[6].ExternalANPRServerPort = Convert.ToInt32(xmlIn.GetAttribute("externalANPRServerPort"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerIP")))
                            cameras[6].ReportServerIP = xmlIn.GetAttribute("reportServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPort")))
                            cameras[6].ReportServerPort = Convert.ToInt32(xmlIn.GetAttribute("reportServerPort"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPath")))
                            cameras[6].ReportServerPath = xmlIn.GetAttribute("reportServerPath");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath")))
                            cameras[6].VideoPath = xmlIn.GetAttribute("videoPath");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath2")))
                            cameras[6].VideoPath2 = xmlIn.GetAttribute("videoPath2");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region check for Camera8 node
                    if (xmlIn.Name == "Camera8")
                    {
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enable")))
                            cameras[7].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        cameras[7].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        cameras[7].Name = xmlIn.GetAttribute("name");
                        cameras[7].VideoSource = xmlIn.GetAttribute("videoSource");
                        cameras[7].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                        cameras[7].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                        cameras[7].Login = xmlIn.GetAttribute("login");
                        cameras[7].Password = xmlIn.GetAttribute("password");
                        cameras[7].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                        cameras[7].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                        cameras[7].ProtocolType = ProtocolTypes.GetType(xmlIn.GetAttribute("protocolType"));
                        cameras[7].Resolution = xmlIn.GetAttribute("resolution");
                        cameras[7].Quality = xmlIn.GetAttribute("quality");
                        cameras[7].FrameRate = Convert.ToInt32(xmlIn.GetAttribute("frameRate"));
                        cameras[7].EnableDualStream = Convert.ToBoolean(xmlIn.GetAttribute("enableDualStream"));
                        cameras[7].StreamType2 = StreamTypes.GetType(xmlIn.GetAttribute("streamType2"));

                        cameras[7].FlipX = Convert.ToBoolean(xmlIn.GetAttribute("flipX"));
                        cameras[7].FlipY = Convert.ToBoolean(xmlIn.GetAttribute("flipY"));
                        cameras[7].Rotare90 = Convert.ToBoolean(xmlIn.GetAttribute("rotare90"));
                        cameras[7].TextOverlay = xmlIn.GetAttribute("textOverlay");
                        cameras[7].TextOverlayColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("textOverlayColor"));
                        cameras[7].TextOverlayLocation = (TextOverlayLocation)int.Parse(xmlIn.GetAttribute("textOverlayLocation"));
                        cameras[7].TextOverlaySize = int.Parse(xmlIn.GetAttribute("textOverlaySize"));
                        cameras[7].ShowOverlayFrameRate = Convert.ToBoolean(xmlIn.GetAttribute("showOverlayFrameRate"));
                        cameras[7].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayStream")))
                            cameras[7].DisplayStream = Convert.ToInt32(xmlIn.GetAttribute("displayStream"));

                        cameras[7].EnableMotionDetection = Convert.ToBoolean(xmlIn.GetAttribute("enableMotionDetection"));
                        cameras[7].MotionDetectionInterval = Convert.ToInt32(xmlIn.GetAttribute("motionDetectionInterval"));
                        if (cameras[7].MotionDetectionInterval < 100)
                            cameras[7].MotionDetectionInterval = 100;
                        cameras[7].MotionAlarmLevel = Convert.ToInt32(xmlIn.GetAttribute("motionAlarmLevel"));
                        cameras[7].MotionRegions = xmlIn.GetAttribute("motionRegions");
                        cameras[7].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                        cameras[7].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                        cameras[7].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                        cameras[7].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                        cameras[7].Description = xmlIn.GetAttribute("description");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonPointString")))
                            cameras[7].MotionPolygonPointString = xmlIn.GetAttribute("motionPolygonPointString");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonColor")))
                            cameras[7].MotionPolygonColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("motionPolygonColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionPolygon")))
                            cameras[7].DisplayMotionPolygon = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionPolygon"));

                        cameras[7].LPRRegions = xmlIn.GetAttribute("lprRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("lprRegionColor")))
                            cameras[7].LPRRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("lprRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayLPRRegion")))
                            cameras[7].DisplayLPRRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayLPRRegion"));

                        cameras[7].RecognitionRegions = xmlIn.GetAttribute("recognitionRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("recognitionRegionColor")))
                            cameras[7].RecognitionRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("recognitionRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayRecognitionRegion")))
                            cameras[7].DisplayRecognitionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayRecognitionRegion"));

                        cameras[7].MinPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("minPlateWidth"));
                        cameras[7].MinPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("minPlateHeight"));
                        cameras[7].MaxPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("maxPlateWidth"));
                        cameras[7].MaxPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("maxPlateHeight"));

                        cameras[7].MinFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("minFaceWidth"));
                        cameras[7].MinFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("minFaceHeight"));
                        cameras[7].MaxFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("maxFaceWidth"));
                        cameras[7].MaxFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("maxFaceHeight"));

                        cameras[7].MinConfidenceDay = (float)double.Parse(xmlIn.GetAttribute("minConfidenceDay"), System.Globalization.CultureInfo.InvariantCulture);
                        cameras[7].MinConfidenceNight = (float)double.Parse(xmlIn.GetAttribute("minConfidenceNight"), System.Globalization.CultureInfo.InvariantCulture);

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("gateID")))
                            cameras[7].GateID = Convert.ToInt32(xmlIn.GetAttribute("gateID"));
                        cameras[7].LaneID = Convert.ToInt32(xmlIn.GetAttribute("laneID"));
                        cameras[7].LaneDirection = Convert.ToInt32(xmlIn.GetAttribute("laneDirection"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("laneLocation")))
                        {
                            cameras[7].LaneLocation = xmlIn.GetAttribute("laneLocation");
                            cameras[7].LaneDescription = xmlIn.GetAttribute("laneDescription");
                        }
                        cameras[7].GPS = xmlIn.GetAttribute("gps");

                        cameras[7].CaptureMode = Convert.ToInt32(xmlIn.GetAttribute("captureMode"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("captureInterval")))
                            cameras[7].CaptureInterval = Convert.ToInt32(xmlIn.GetAttribute("captureInterval"));
                        if (cameras[7].CaptureInterval < 200)
                            cameras[7].CaptureInterval = 200;

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("ioDevice")))
                            cameras[7].Input = Convert.ToInt32(xmlIn.GetAttribute("ioDevice"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("output")))
                            cameras[7].Output = Convert.ToInt32(xmlIn.GetAttribute("output"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgtd")))
                            cameras[7].TGTD = Convert.ToInt32(xmlIn.GetAttribute("tgtd"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("input")))
                            cameras[7].Input = Convert.ToInt32(xmlIn.GetAttribute("input"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgcx")))
                            cameras[7].TGCX = Convert.ToInt32(xmlIn.GetAttribute("tgcx"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgn")))
                            cameras[7].TGN = Convert.ToInt32(xmlIn.GetAttribute("tgn"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enableExternalANPRServer")))
                            cameras[7].EnableExternalANPRServer = Convert.ToBoolean(xmlIn.GetAttribute("enableExternalANPRServer"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerIP")))
                            cameras[7].ExternalANPRServerIP = xmlIn.GetAttribute("externalANPRServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerPort")))
                            cameras[7].ExternalANPRServerPort = Convert.ToInt32(xmlIn.GetAttribute("externalANPRServerPort"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerIP")))
                            cameras[7].ReportServerIP = xmlIn.GetAttribute("reportServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPort")))
                            cameras[7].ReportServerPort = Convert.ToInt32(xmlIn.GetAttribute("reportServerPort"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPath")))
                            cameras[7].ReportServerPath = xmlIn.GetAttribute("reportServerPath");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath")))
                            cameras[7].VideoPath = xmlIn.GetAttribute("videoPath");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath2")))
                            cameras[7].VideoPath2 = xmlIn.GetAttribute("videoPath2");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region check for Camera9 node
                    if (xmlIn.Name == "Camera9")
                    {
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enable")))
                            cameras[8].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        cameras[8].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        cameras[8].Name = xmlIn.GetAttribute("name");
                        cameras[8].VideoSource = xmlIn.GetAttribute("videoSource");
                        cameras[8].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                        cameras[8].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                        cameras[8].Login = xmlIn.GetAttribute("login");
                        cameras[8].Password = xmlIn.GetAttribute("password");
                        cameras[8].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                        cameras[8].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                        cameras[8].ProtocolType = ProtocolTypes.GetType(xmlIn.GetAttribute("protocolType"));
                        cameras[8].Resolution = xmlIn.GetAttribute("resolution");
                        cameras[8].Quality = xmlIn.GetAttribute("quality");
                        cameras[8].FrameRate = Convert.ToInt32(xmlIn.GetAttribute("frameRate"));
                        cameras[8].EnableDualStream = Convert.ToBoolean(xmlIn.GetAttribute("enableDualStream"));
                        cameras[8].StreamType2 = StreamTypes.GetType(xmlIn.GetAttribute("streamType2"));

                        cameras[8].FlipX = Convert.ToBoolean(xmlIn.GetAttribute("flipX"));
                        cameras[8].FlipY = Convert.ToBoolean(xmlIn.GetAttribute("flipY"));
                        cameras[8].Rotare90 = Convert.ToBoolean(xmlIn.GetAttribute("rotare90"));
                        cameras[8].TextOverlay = xmlIn.GetAttribute("textOverlay");
                        cameras[8].TextOverlayColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("textOverlayColor"));
                        cameras[8].TextOverlayLocation = (TextOverlayLocation)int.Parse(xmlIn.GetAttribute("textOverlayLocation"));
                        cameras[8].TextOverlaySize = int.Parse(xmlIn.GetAttribute("textOverlaySize"));
                        cameras[8].ShowOverlayFrameRate = Convert.ToBoolean(xmlIn.GetAttribute("showOverlayFrameRate"));
                        cameras[8].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayStream")))
                            cameras[8].DisplayStream = Convert.ToInt32(xmlIn.GetAttribute("displayStream"));

                        cameras[8].EnableMotionDetection = Convert.ToBoolean(xmlIn.GetAttribute("enableMotionDetection"));
                        cameras[8].MotionDetectionInterval = Convert.ToInt32(xmlIn.GetAttribute("motionDetectionInterval"));
                        if (cameras[8].MotionDetectionInterval < 100)
                            cameras[8].MotionDetectionInterval = 100;
                        cameras[8].MotionAlarmLevel = Convert.ToInt32(xmlIn.GetAttribute("motionAlarmLevel"));
                        cameras[8].MotionRegions = xmlIn.GetAttribute("motionRegions");
                        cameras[8].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                        cameras[8].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                        cameras[8].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                        cameras[8].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                        cameras[8].Description = xmlIn.GetAttribute("description");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonPointString")))
                            cameras[8].MotionPolygonPointString = xmlIn.GetAttribute("motionPolygonPointString");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonColor")))
                            cameras[8].MotionPolygonColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("motionPolygonColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionPolygon")))
                            cameras[8].DisplayMotionPolygon = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionPolygon"));

                        cameras[8].LPRRegions = xmlIn.GetAttribute("lprRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("lprRegionColor")))
                            cameras[8].LPRRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("lprRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayLPRRegion")))
                            cameras[8].DisplayLPRRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayLPRRegion"));

                        cameras[8].RecognitionRegions = xmlIn.GetAttribute("recognitionRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("recognitionRegionColor")))
                            cameras[8].RecognitionRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("recognitionRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayRecognitionRegion")))
                            cameras[8].DisplayRecognitionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayRecognitionRegion"));

                        cameras[8].MinPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("minPlateWidth"));
                        cameras[8].MinPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("minPlateHeight"));
                        cameras[8].MaxPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("maxPlateWidth"));
                        cameras[8].MaxPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("maxPlateHeight"));

                        cameras[8].MinFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("minFaceWidth"));
                        cameras[8].MinFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("minFaceHeight"));
                        cameras[8].MaxFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("maxFaceWidth"));
                        cameras[8].MaxFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("maxFaceHeight"));

                        cameras[8].MinConfidenceDay = (float)double.Parse(xmlIn.GetAttribute("minConfidenceDay"), System.Globalization.CultureInfo.InvariantCulture);
                        cameras[8].MinConfidenceNight = (float)double.Parse(xmlIn.GetAttribute("minConfidenceNight"), System.Globalization.CultureInfo.InvariantCulture);

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("gateID")))
                            cameras[8].GateID = Convert.ToInt32(xmlIn.GetAttribute("gateID"));
                        cameras[8].LaneID = Convert.ToInt32(xmlIn.GetAttribute("laneID"));
                        cameras[8].LaneDirection = Convert.ToInt32(xmlIn.GetAttribute("laneDirection"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("laneLocation")))
                        {
                            cameras[8].LaneLocation = xmlIn.GetAttribute("laneLocation");
                            cameras[8].LaneDescription = xmlIn.GetAttribute("laneDescription");
                        }
                        cameras[8].GPS = xmlIn.GetAttribute("gps");

                        cameras[8].CaptureMode = Convert.ToInt32(xmlIn.GetAttribute("captureMode"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("captureInterval")))
                            cameras[8].CaptureInterval = Convert.ToInt32(xmlIn.GetAttribute("captureInterval"));
                        if (cameras[8].CaptureInterval < 200)
                            cameras[8].CaptureInterval = 200;

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("ioDevice")))
                            cameras[8].Input = Convert.ToInt32(xmlIn.GetAttribute("ioDevice"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("output")))
                            cameras[8].Output = Convert.ToInt32(xmlIn.GetAttribute("output"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgtd")))
                            cameras[8].TGTD = Convert.ToInt32(xmlIn.GetAttribute("tgtd"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("input")))
                            cameras[8].Input = Convert.ToInt32(xmlIn.GetAttribute("input"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgcx")))
                            cameras[8].TGCX = Convert.ToInt32(xmlIn.GetAttribute("tgcx"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgn")))
                            cameras[8].TGN = Convert.ToInt32(xmlIn.GetAttribute("tgn"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enableExternalANPRServer")))
                            cameras[8].EnableExternalANPRServer = Convert.ToBoolean(xmlIn.GetAttribute("enableExternalANPRServer"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerIP")))
                            cameras[8].ExternalANPRServerIP = xmlIn.GetAttribute("externalANPRServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerPort")))
                            cameras[8].ExternalANPRServerPort = Convert.ToInt32(xmlIn.GetAttribute("externalANPRServerPort"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerIP")))
                            cameras[8].ReportServerIP = xmlIn.GetAttribute("reportServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPort")))
                            cameras[8].ReportServerPort = Convert.ToInt32(xmlIn.GetAttribute("reportServerPort"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPath")))
                            cameras[8].ReportServerPath = xmlIn.GetAttribute("reportServerPath");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath")))
                            cameras[8].VideoPath = xmlIn.GetAttribute("videoPath");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath2")))
                            cameras[8].VideoPath2 = xmlIn.GetAttribute("videoPath2");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region check for Camera10 node
                    if (xmlIn.Name == "Camera10")
                    {
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enable")))
                            cameras[9].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        cameras[9].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        cameras[9].Name = xmlIn.GetAttribute("name");
                        cameras[9].VideoSource = xmlIn.GetAttribute("videoSource");
                        cameras[9].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                        cameras[9].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                        cameras[9].Login = xmlIn.GetAttribute("login");
                        cameras[9].Password = xmlIn.GetAttribute("password");
                        cameras[9].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                        cameras[9].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                        cameras[9].ProtocolType = ProtocolTypes.GetType(xmlIn.GetAttribute("protocolType"));
                        cameras[9].Resolution = xmlIn.GetAttribute("resolution");
                        cameras[9].Quality = xmlIn.GetAttribute("quality");
                        cameras[9].FrameRate = Convert.ToInt32(xmlIn.GetAttribute("frameRate"));
                        cameras[9].EnableDualStream = Convert.ToBoolean(xmlIn.GetAttribute("enableDualStream"));
                        cameras[9].StreamType2 = StreamTypes.GetType(xmlIn.GetAttribute("streamType2"));

                        cameras[9].FlipX = Convert.ToBoolean(xmlIn.GetAttribute("flipX"));
                        cameras[9].FlipY = Convert.ToBoolean(xmlIn.GetAttribute("flipY"));
                        cameras[9].Rotare90 = Convert.ToBoolean(xmlIn.GetAttribute("rotare90"));
                        cameras[9].TextOverlay = xmlIn.GetAttribute("textOverlay");
                        cameras[9].TextOverlayColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("textOverlayColor"));
                        cameras[9].TextOverlayLocation = (TextOverlayLocation)int.Parse(xmlIn.GetAttribute("textOverlayLocation"));
                        cameras[9].TextOverlaySize = int.Parse(xmlIn.GetAttribute("textOverlaySize"));
                        cameras[9].ShowOverlayFrameRate = Convert.ToBoolean(xmlIn.GetAttribute("showOverlayFrameRate"));
                        cameras[9].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayStream")))
                            cameras[9].DisplayStream = Convert.ToInt32(xmlIn.GetAttribute("displayStream"));

                        cameras[9].EnableMotionDetection = Convert.ToBoolean(xmlIn.GetAttribute("enableMotionDetection"));
                        cameras[9].MotionDetectionInterval = Convert.ToInt32(xmlIn.GetAttribute("motionDetectionInterval"));
                        if (cameras[9].MotionDetectionInterval < 100)
                            cameras[9].MotionDetectionInterval = 100;
                        cameras[9].MotionAlarmLevel = Convert.ToInt32(xmlIn.GetAttribute("motionAlarmLevel"));
                        cameras[9].MotionRegions = xmlIn.GetAttribute("motionRegions");
                        cameras[9].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                        cameras[9].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                        cameras[9].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                        cameras[9].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                        cameras[9].Description = xmlIn.GetAttribute("description");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonPointString")))
                            cameras[9].MotionPolygonPointString = xmlIn.GetAttribute("motionPolygonPointString");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionPolygonColor")))
                            cameras[9].MotionPolygonColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("motionPolygonColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionPolygon")))
                            cameras[9].DisplayMotionPolygon = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionPolygon"));

                        cameras[9].LPRRegions = xmlIn.GetAttribute("lprRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("lprRegionColor")))
                            cameras[9].LPRRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("lprRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayLPRRegion")))
                            cameras[9].DisplayLPRRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayLPRRegion"));

                        cameras[9].RecognitionRegions = xmlIn.GetAttribute("recognitionRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("recognitionRegionColor")))
                            cameras[9].RecognitionRegionColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("recognitionRegionColor"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayRecognitionRegion")))
                            cameras[9].DisplayRecognitionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayRecognitionRegion"));

                        cameras[9].MinPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("minPlateWidth"));
                        cameras[9].MinPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("minPlateHeight"));
                        cameras[9].MaxPlateWidth = Convert.ToInt32(xmlIn.GetAttribute("maxPlateWidth"));
                        cameras[9].MaxPlateHeight = Convert.ToInt32(xmlIn.GetAttribute("maxPlateHeight"));

                        cameras[9].MinFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("minFaceWidth"));
                        cameras[9].MinFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("minFaceHeight"));
                        cameras[9].MaxFaceWidth = Convert.ToInt32(xmlIn.GetAttribute("maxFaceWidth"));
                        cameras[9].MaxFaceHeight = Convert.ToInt32(xmlIn.GetAttribute("maxFaceHeight"));

                        cameras[9].MinConfidenceDay = (float)double.Parse(xmlIn.GetAttribute("minConfidenceDay"), System.Globalization.CultureInfo.InvariantCulture);
                        cameras[9].MinConfidenceNight = (float)double.Parse(xmlIn.GetAttribute("minConfidenceNight"), System.Globalization.CultureInfo.InvariantCulture);

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("gateID")))
                            cameras[9].GateID = Convert.ToInt32(xmlIn.GetAttribute("gateID"));
                        cameras[9].LaneID = Convert.ToInt32(xmlIn.GetAttribute("laneID"));
                        cameras[9].LaneDirection = Convert.ToInt32(xmlIn.GetAttribute("laneDirection"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("laneLocation")))
                        {
                            cameras[9].LaneLocation = xmlIn.GetAttribute("laneLocation");
                            cameras[9].LaneDescription = xmlIn.GetAttribute("laneDescription");
                        }
                        cameras[9].GPS = xmlIn.GetAttribute("gps");

                        cameras[9].CaptureMode = Convert.ToInt32(xmlIn.GetAttribute("captureMode"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("captureInterval")))
                            cameras[9].CaptureInterval = Convert.ToInt32(xmlIn.GetAttribute("captureInterval"));
                        if (cameras[9].CaptureInterval < 200)
                            cameras[9].CaptureInterval = 200;

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("ioDevice")))
                            cameras[9].Input = Convert.ToInt32(xmlIn.GetAttribute("ioDevice"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("output")))
                            cameras[9].Output = Convert.ToInt32(xmlIn.GetAttribute("output"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgtd")))
                            cameras[9].TGTD = Convert.ToInt32(xmlIn.GetAttribute("tgtd"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("input")))
                            cameras[9].Input = Convert.ToInt32(xmlIn.GetAttribute("input"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgcx")))
                            cameras[9].TGCX = Convert.ToInt32(xmlIn.GetAttribute("tgcx"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("tgn")))
                            cameras[9].TGN = Convert.ToInt32(xmlIn.GetAttribute("tgn"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("enableExternalANPRServer")))
                            cameras[9].EnableExternalANPRServer = Convert.ToBoolean(xmlIn.GetAttribute("enableExternalANPRServer"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerIP")))
                            cameras[9].ExternalANPRServerIP = xmlIn.GetAttribute("externalANPRServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("externalANPRServerPort")))
                            cameras[9].ExternalANPRServerPort = Convert.ToInt32(xmlIn.GetAttribute("externalANPRServerPort"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerIP")))
                            cameras[9].ReportServerIP = xmlIn.GetAttribute("reportServerIP");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPort")))
                            cameras[9].ReportServerPort = Convert.ToInt32(xmlIn.GetAttribute("reportServerPort"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("reportServerPath")))
                            cameras[9].ReportServerPath = xmlIn.GetAttribute("reportServerPath");

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath")))
                            cameras[9].VideoPath = xmlIn.GetAttribute("videoPath");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("videoPath2")))
                            cameras[9].VideoPath2 = xmlIn.GetAttribute("videoPath2");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region io device 1
                    if (xmlIn.Name == "IODevice1")
                    {
                        ioDevices[0].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        ioDevices[0].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        ioDevices[0].Name = xmlIn.GetAttribute("name");
                        ioDevices[0].DeviceID = Convert.ToInt32(xmlIn.GetAttribute("deviceID"));
                        ioDevices[0].DeviceType = Convert.ToInt32(xmlIn.GetAttribute("deviceType"));
                        ioDevices[0].DeviceModel = xmlIn.GetAttribute("deviceModel");
                        ioDevices[0].CommType = (int)CommunicationTypes.GetType(xmlIn.GetAttribute("commType"));
                        ioDevices[0].ComPort = xmlIn.GetAttribute("comPort");
                        ioDevices[0].BaudRate = Convert.ToInt32(xmlIn.GetAttribute("baudRate"));
                        ioDevices[0].NormalState = Convert.ToInt32(xmlIn.GetAttribute("ioNormalState"));
                        ioDevices[0].Description = xmlIn.GetAttribute("description");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region io device 2
                    if (xmlIn.Name == "IODevice2")
                    {
                        ioDevices[1].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        ioDevices[1].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        ioDevices[1].Name = xmlIn.GetAttribute("name");
                        ioDevices[1].DeviceID = Convert.ToInt32(xmlIn.GetAttribute("deviceID"));
                        ioDevices[1].DeviceType = Convert.ToInt32(xmlIn.GetAttribute("deviceType"));
                        ioDevices[1].DeviceModel = xmlIn.GetAttribute("deviceModel");
                        ioDevices[1].CommType = (int)CommunicationTypes.GetType(xmlIn.GetAttribute("commType"));
                        ioDevices[1].ComPort = xmlIn.GetAttribute("comPort");
                        ioDevices[1].BaudRate = Convert.ToInt32(xmlIn.GetAttribute("baudRate"));
                        ioDevices[1].NormalState = Convert.ToInt32(xmlIn.GetAttribute("ioNormalState"));
                        ioDevices[1].Description = xmlIn.GetAttribute("description");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region io device 3
                    if (xmlIn.Name == "IODevice3")
                    {
                        ioDevices[2].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        ioDevices[2].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        ioDevices[2].Name = xmlIn.GetAttribute("name");
                        ioDevices[2].DeviceID = Convert.ToInt32(xmlIn.GetAttribute("deviceID"));
                        ioDevices[2].DeviceType = Convert.ToInt32(xmlIn.GetAttribute("deviceType"));
                        ioDevices[2].DeviceModel = xmlIn.GetAttribute("deviceModel");
                        ioDevices[2].CommType = (int)CommunicationTypes.GetType(xmlIn.GetAttribute("commType"));
                        ioDevices[2].ComPort = xmlIn.GetAttribute("comPort");
                        ioDevices[2].BaudRate = Convert.ToInt32(xmlIn.GetAttribute("baudRate"));
                        ioDevices[2].NormalState = Convert.ToInt32(xmlIn.GetAttribute("ioNormalState"));
                        ioDevices[2].Description = xmlIn.GetAttribute("description");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region io device 4
                    if (xmlIn.Name == "IODevice4")
                    {
                        ioDevices[3].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        ioDevices[3].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        ioDevices[3].Name = xmlIn.GetAttribute("name");
                        ioDevices[3].DeviceID = Convert.ToInt32(xmlIn.GetAttribute("deviceID"));
                        ioDevices[3].DeviceType = Convert.ToInt32(xmlIn.GetAttribute("deviceType"));
                        ioDevices[3].DeviceModel = xmlIn.GetAttribute("deviceModel");
                        ioDevices[3].CommType = (int)CommunicationTypes.GetType(xmlIn.GetAttribute("commType"));
                        ioDevices[3].ComPort = xmlIn.GetAttribute("comPort");
                        ioDevices[3].BaudRate = Convert.ToInt32(xmlIn.GetAttribute("baudRate"));
                        ioDevices[3].NormalState = Convert.ToInt32(xmlIn.GetAttribute("ioNormalState"));
                        ioDevices[3].Description = xmlIn.GetAttribute("description");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region io device 5
                    if (xmlIn.Name == "IODevice5")
                    {
                        ioDevices[4].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        ioDevices[4].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        ioDevices[4].Name = xmlIn.GetAttribute("name");
                        ioDevices[4].DeviceID = Convert.ToInt32(xmlIn.GetAttribute("deviceID"));
                        ioDevices[4].DeviceType = Convert.ToInt32(xmlIn.GetAttribute("deviceType"));
                        ioDevices[4].DeviceModel = xmlIn.GetAttribute("deviceModel");
                        ioDevices[4].CommType = (int)CommunicationTypes.GetType(xmlIn.GetAttribute("commType"));
                        ioDevices[4].ComPort = xmlIn.GetAttribute("comPort");
                        ioDevices[4].BaudRate = Convert.ToInt32(xmlIn.GetAttribute("baudRate"));
                        ioDevices[4].NormalState = Convert.ToInt32(xmlIn.GetAttribute("ioNormalState"));
                        ioDevices[4].Description = xmlIn.GetAttribute("description");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region io device 6
                    if (xmlIn.Name == "IODevice6")
                    {
                        ioDevices[5].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        ioDevices[5].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        ioDevices[5].Name = xmlIn.GetAttribute("name");
                        ioDevices[5].DeviceID = Convert.ToInt32(xmlIn.GetAttribute("deviceID"));
                        ioDevices[5].DeviceType = Convert.ToInt32(xmlIn.GetAttribute("deviceType"));
                        ioDevices[5].DeviceModel = xmlIn.GetAttribute("deviceModel");
                        ioDevices[5].CommType = (int)CommunicationTypes.GetType(xmlIn.GetAttribute("commType"));
                        ioDevices[5].ComPort = xmlIn.GetAttribute("comPort");
                        ioDevices[5].BaudRate = Convert.ToInt32(xmlIn.GetAttribute("baudRate"));
                        ioDevices[5].NormalState = Convert.ToInt32(xmlIn.GetAttribute("ioNormalState"));
                        ioDevices[5].Description = xmlIn.GetAttribute("description");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region io device 7
                    if (xmlIn.Name == "IODevice7")
                    {
                        ioDevices[6].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        ioDevices[6].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        ioDevices[6].Name = xmlIn.GetAttribute("name");
                        ioDevices[6].DeviceID = Convert.ToInt32(xmlIn.GetAttribute("deviceID"));
                        ioDevices[6].DeviceType = Convert.ToInt32(xmlIn.GetAttribute("deviceType"));
                        ioDevices[6].DeviceModel = xmlIn.GetAttribute("deviceModel");
                        ioDevices[6].CommType = (int)CommunicationTypes.GetType(xmlIn.GetAttribute("commType"));
                        ioDevices[6].ComPort = xmlIn.GetAttribute("comPort");
                        ioDevices[6].BaudRate = Convert.ToInt32(xmlIn.GetAttribute("baudRate"));
                        ioDevices[6].NormalState = Convert.ToInt32(xmlIn.GetAttribute("ioNormalState"));
                        ioDevices[6].Description = xmlIn.GetAttribute("description");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region io device 8
                    if (xmlIn.Name == "IODevice8")
                    {
                        ioDevices[7].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        ioDevices[7].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        ioDevices[7].Name = xmlIn.GetAttribute("name");
                        ioDevices[7].DeviceID = Convert.ToInt32(xmlIn.GetAttribute("deviceID"));
                        ioDevices[7].DeviceType = Convert.ToInt32(xmlIn.GetAttribute("deviceType"));
                        ioDevices[7].DeviceModel = xmlIn.GetAttribute("deviceModel");
                        ioDevices[7].CommType = (int)CommunicationTypes.GetType(xmlIn.GetAttribute("commType"));
                        ioDevices[7].ComPort = xmlIn.GetAttribute("comPort");
                        ioDevices[7].BaudRate = Convert.ToInt32(xmlIn.GetAttribute("baudRate"));
                        ioDevices[7].NormalState = Convert.ToInt32(xmlIn.GetAttribute("ioNormalState"));
                        ioDevices[7].Description = xmlIn.GetAttribute("description");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region io device 9
                    if (xmlIn.Name == "IODevice9")
                    {
                        ioDevices[8].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        ioDevices[8].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        ioDevices[8].Name = xmlIn.GetAttribute("name");
                        ioDevices[8].DeviceID = Convert.ToInt32(xmlIn.GetAttribute("deviceID"));
                        ioDevices[8].DeviceType = Convert.ToInt32(xmlIn.GetAttribute("deviceType"));
                        ioDevices[8].DeviceModel = xmlIn.GetAttribute("deviceModel");
                        ioDevices[8].CommType = (int)CommunicationTypes.GetType(xmlIn.GetAttribute("commType"));
                        ioDevices[8].ComPort = xmlIn.GetAttribute("comPort");
                        ioDevices[8].BaudRate = Convert.ToInt32(xmlIn.GetAttribute("baudRate"));
                        ioDevices[8].NormalState = Convert.ToInt32(xmlIn.GetAttribute("ioNormalState"));
                        ioDevices[8].Description = xmlIn.GetAttribute("description");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                    #region io device 10
                    if (xmlIn.Name == "IODevice10")
                    {
                        ioDevices[9].Enable = Convert.ToBoolean(xmlIn.GetAttribute("enable"));
                        ioDevices[9].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        ioDevices[9].Name = xmlIn.GetAttribute("name");
                        ioDevices[9].DeviceID = Convert.ToInt32(xmlIn.GetAttribute("deviceID"));
                        ioDevices[9].DeviceType = Convert.ToInt32(xmlIn.GetAttribute("deviceType"));
                        ioDevices[9].DeviceModel = xmlIn.GetAttribute("deviceModel");
                        ioDevices[9].CommType = (int)CommunicationTypes.GetType(xmlIn.GetAttribute("commType"));
                        ioDevices[9].ComPort = xmlIn.GetAttribute("comPort");
                        ioDevices[9].BaudRate = Convert.ToInt32(xmlIn.GetAttribute("baudRate"));
                        ioDevices[9].NormalState = Convert.ToInt32(xmlIn.GetAttribute("ioNormalState"));
                        ioDevices[9].Description = xmlIn.GetAttribute("description");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                    #endregion

                }
                // catch any exceptions
                catch (Exception ex)
                {
                    //MessageBox.Show("Error while reading config file: " + ex.ToString());
                    logger.Error(ex.ToString());
                    Application.Restart();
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
                //Creat Lane Config
                SaveCameraConfigFile();
            }
        }

        // save lane config file
        public void SaveCameraConfigFile()
        {
            try
            {
                // open file
                FileStream fs = new FileStream(laneConfigFile, FileMode.Create);
                // create XML writer
                XmlTextWriter xmlOut = new XmlTextWriter(fs, Encoding.UTF8);

                // use indenting for readability
                xmlOut.Formatting = System.Xml.Formatting.Indented;

                // start document
                xmlOut.WriteStartDocument();

                // main node
                xmlOut.WriteStartElement("configuration");

                // CHECK LANE SETTING node
                xmlOut.WriteStartElement("CameraSetting");
                xmlOut.WriteAttributeString("idMayTinh", idMayTinh.ToString());

                xmlOut.WriteEndElement();

                #region Camera1 node
                xmlOut.WriteStartElement("Camera1");
                xmlOut.WriteAttributeString("enable", cameras[0].Enable.ToString());
                xmlOut.WriteAttributeString("id", cameras[0].ID.ToString());
                xmlOut.WriteAttributeString("name", cameras[0].Name);
                xmlOut.WriteAttributeString("videoSource", cameras[0].VideoSource);
                xmlOut.WriteAttributeString("chanel", cameras[0].Chanel.ToString());
                xmlOut.WriteAttributeString("streamIndex", cameras[0].StreamIndex.ToString());
                xmlOut.WriteAttributeString("login", cameras[0].Login);
                xmlOut.WriteAttributeString("password", cameras[0].Password);
                xmlOut.WriteAttributeString("cameraType", cameras[0].CameraType.ToString());
                xmlOut.WriteAttributeString("streamType", cameras[0].StreamType.ToString());
                xmlOut.WriteAttributeString("protocolType", cameras[0].ProtocolType.ToString());
                xmlOut.WriteAttributeString("resolution", cameras[0].Resolution);
                xmlOut.WriteAttributeString("quality", cameras[0].Quality);
                xmlOut.WriteAttributeString("frameRate", cameras[0].FrameRate.ToString());
                xmlOut.WriteAttributeString("enableDualStream", cameras[0].EnableDualStream.ToString());
                xmlOut.WriteAttributeString("streamType2", cameras[0].StreamType2.ToString());

                xmlOut.WriteAttributeString("flipX", cameras[0].FlipX.ToString());
                xmlOut.WriteAttributeString("flipY", cameras[0].FlipY.ToString());
                xmlOut.WriteAttributeString("rotare90", cameras[0].Rotare90.ToString());
                xmlOut.WriteAttributeString("textOverlay", cameras[0].TextOverlay.ToString());
                xmlOut.WriteAttributeString("textOverlayColor", cameras[0].TextOverlayColor.Name);
                xmlOut.WriteAttributeString("textOverlayLocation", ((int)cameras[0].TextOverlayLocation).ToString());
                xmlOut.WriteAttributeString("textOverlaySize", cameras[0].TextOverlaySize.ToString());
                xmlOut.WriteAttributeString("showOverlayFrameRate", cameras[0].ShowOverlayFrameRate.ToString());
                xmlOut.WriteAttributeString("displayRate", cameras[0].DisplayRate.ToString());
                xmlOut.WriteAttributeString("displayStream", cameras[0].DisplayStream.ToString());

                xmlOut.WriteAttributeString("enableMotionDetection", cameras[0].EnableMotionDetection.ToString());
                xmlOut.WriteAttributeString("motionDetectionInterval", cameras[0].MotionDetectionInterval.ToString());
                xmlOut.WriteAttributeString("motionAlarmLevel", cameras[0].MotionAlarmLevel.ToString());
                xmlOut.WriteAttributeString("motionRegions", cameras[0].MotionRegions.ToString());
                xmlOut.WriteAttributeString("displayMotionRegion", cameras[0].DisplayMotionRegion.ToString());

                xmlOut.WriteAttributeString("usingDeinterlaceFilter", cameras[0].UsingDeinterlaceFilter.ToString());
                xmlOut.WriteAttributeString("deinterlaceFilterName", cameras[0].DeinterlaceFilterName.ToString());
                xmlOut.WriteAttributeString("usingPlugins", cameras[0].UsingPlugins.ToString());
                xmlOut.WriteAttributeString("description", cameras[0].Description);

                xmlOut.WriteAttributeString("motionPolygonPointString", cameras[0].MotionPolygonPointString.ToString());
                xmlOut.WriteAttributeString("motionPolygonColor", cameras[0].MotionPolygonColor.Name);
                xmlOut.WriteAttributeString("displayMotionPolygon", cameras[0].DisplayMotionPolygon.ToString());

                xmlOut.WriteAttributeString("lprRegions", cameras[0].LPRRegions.ToString());
                xmlOut.WriteAttributeString("lprRegionColor", cameras[0].LPRRegionColor.Name);
                xmlOut.WriteAttributeString("displayLPRRegion", cameras[0].DisplayLPRRegion.ToString());

                xmlOut.WriteAttributeString("recognitionRegions", cameras[0].RecognitionRegions.ToString());
                xmlOut.WriteAttributeString("recognitionRegionColor", cameras[0].RecognitionRegionColor.Name);
                xmlOut.WriteAttributeString("displayRecognitionRegion", cameras[0].DisplayRecognitionRegion.ToString());

                xmlOut.WriteAttributeString("minPlateWidth", cameras[0].MinPlateWidth.ToString());
                xmlOut.WriteAttributeString("minPlateHeight", cameras[0].MinPlateHeight.ToString());
                xmlOut.WriteAttributeString("maxPlateWidth", cameras[0].MaxPlateWidth.ToString());
                xmlOut.WriteAttributeString("maxPlateHeight", cameras[0].MaxPlateHeight.ToString());

                xmlOut.WriteAttributeString("minFaceWidth", cameras[0].MinFaceWidth.ToString());
                xmlOut.WriteAttributeString("minFaceHeight", cameras[0].MinFaceHeight.ToString());
                xmlOut.WriteAttributeString("maxFaceWidth", cameras[0].MaxFaceWidth.ToString());
                xmlOut.WriteAttributeString("maxFaceHeight", cameras[0].MaxFaceHeight.ToString());

                xmlOut.WriteAttributeString("minConfidenceDay", cameras[0].MinConfidenceDay.ToString());
                xmlOut.WriteAttributeString("minConfidenceNight", cameras[0].MinConfidenceNight.ToString());

                xmlOut.WriteAttributeString("gateID", cameras[0].GateID.ToString());
                xmlOut.WriteAttributeString("laneID", cameras[0].LaneID.ToString());
                xmlOut.WriteAttributeString("laneDirection", cameras[0].LaneDirection.ToString());
                xmlOut.WriteAttributeString("laneLocation", cameras[0].LaneLocation.ToString());
                xmlOut.WriteAttributeString("laneDescription", cameras[0].LaneDescription.ToString());
                xmlOut.WriteAttributeString("gps", cameras[0].GPS.ToString());
                xmlOut.WriteAttributeString("captureMode", cameras[0].CaptureMode.ToString());
                xmlOut.WriteAttributeString("captureInterval", cameras[0].CaptureInterval.ToString());

                xmlOut.WriteAttributeString("ioDevice", cameras[0].IODevice.ToString());
                xmlOut.WriteAttributeString("output", cameras[0].Output.ToString());
                xmlOut.WriteAttributeString("tgtd", cameras[0].TGTD.ToString());

                xmlOut.WriteAttributeString("input", cameras[0].Input.ToString());
                xmlOut.WriteAttributeString("tgcx", cameras[0].TGCX.ToString());
                xmlOut.WriteAttributeString("tgn", cameras[0].TGN.ToString());

                xmlOut.WriteAttributeString("enableExternalANPRServer", cameras[0].EnableExternalANPRServer.ToString());
                xmlOut.WriteAttributeString("externalANPRServerIP", cameras[0].ExternalANPRServerIP.ToString());
                xmlOut.WriteAttributeString("externalANPRServerPort", cameras[0].ExternalANPRServerPort.ToString());

                xmlOut.WriteAttributeString("reportServerIP", cameras[0].ReportServerIP.ToString());
                xmlOut.WriteAttributeString("reportServerPort", cameras[0].ReportServerPort.ToString());
                xmlOut.WriteAttributeString("reportServerPath", cameras[0].ReportServerPath.ToString());

                xmlOut.WriteAttributeString("videoPath", cameras[0].VideoPath);
                xmlOut.WriteAttributeString("videoPath2", cameras[0].VideoPath2);

                xmlOut.WriteEndElement();
                #endregion

                #region Camera2 node
                xmlOut.WriteStartElement("Camera2");
                xmlOut.WriteAttributeString("enable", cameras[1].Enable.ToString());
                xmlOut.WriteAttributeString("id", cameras[1].ID.ToString());
                xmlOut.WriteAttributeString("name", cameras[1].Name);
                xmlOut.WriteAttributeString("videoSource", cameras[1].VideoSource);
                xmlOut.WriteAttributeString("chanel", cameras[1].Chanel.ToString());
                xmlOut.WriteAttributeString("streamIndex", cameras[1].StreamIndex.ToString());
                xmlOut.WriteAttributeString("login", cameras[1].Login);
                xmlOut.WriteAttributeString("password", cameras[1].Password);
                xmlOut.WriteAttributeString("cameraType", cameras[1].CameraType.ToString());
                xmlOut.WriteAttributeString("streamType", cameras[1].StreamType.ToString());
                xmlOut.WriteAttributeString("protocolType", cameras[1].ProtocolType.ToString());
                xmlOut.WriteAttributeString("resolution", cameras[1].Resolution);
                xmlOut.WriteAttributeString("quality", cameras[1].Quality);
                xmlOut.WriteAttributeString("frameRate", cameras[1].FrameRate.ToString());
                xmlOut.WriteAttributeString("enableDualStream", cameras[1].EnableDualStream.ToString());
                xmlOut.WriteAttributeString("streamType2", cameras[1].StreamType2.ToString());

                xmlOut.WriteAttributeString("flipX", cameras[1].FlipX.ToString());
                xmlOut.WriteAttributeString("flipY", cameras[1].FlipY.ToString());
                xmlOut.WriteAttributeString("rotare90", cameras[1].Rotare90.ToString());
                xmlOut.WriteAttributeString("textOverlay", cameras[1].TextOverlay.ToString());
                xmlOut.WriteAttributeString("textOverlayColor", cameras[1].TextOverlayColor.Name);
                xmlOut.WriteAttributeString("textOverlayLocation", ((int)cameras[1].TextOverlayLocation).ToString());
                xmlOut.WriteAttributeString("textOverlaySize", cameras[1].TextOverlaySize.ToString());
                xmlOut.WriteAttributeString("showOverlayFrameRate", cameras[1].ShowOverlayFrameRate.ToString());
                xmlOut.WriteAttributeString("displayRate", cameras[1].DisplayRate.ToString());
                xmlOut.WriteAttributeString("displayStream", cameras[1].DisplayStream.ToString());

                xmlOut.WriteAttributeString("enableMotionDetection", cameras[1].EnableMotionDetection.ToString());
                xmlOut.WriteAttributeString("motionDetectionInterval", cameras[1].MotionDetectionInterval.ToString());
                xmlOut.WriteAttributeString("motionAlarmLevel", cameras[1].MotionAlarmLevel.ToString());
                xmlOut.WriteAttributeString("motionRegions", cameras[1].MotionRegions.ToString());
                xmlOut.WriteAttributeString("displayMotionRegion", cameras[1].DisplayMotionRegion.ToString());

                xmlOut.WriteAttributeString("usingDeinterlaceFilter", cameras[1].UsingDeinterlaceFilter.ToString());
                xmlOut.WriteAttributeString("deinterlaceFilterName", cameras[1].DeinterlaceFilterName.ToString());
                xmlOut.WriteAttributeString("usingPlugins", cameras[1].UsingPlugins.ToString());
                xmlOut.WriteAttributeString("description", cameras[1].Description);

                xmlOut.WriteAttributeString("motionPolygonPointString", cameras[1].MotionPolygonPointString.ToString());
                xmlOut.WriteAttributeString("motionPolygonColor", cameras[1].MotionPolygonColor.Name);
                xmlOut.WriteAttributeString("displayMotionPolygon", cameras[1].DisplayMotionPolygon.ToString());

                xmlOut.WriteAttributeString("lprRegions", cameras[1].LPRRegions.ToString());
                xmlOut.WriteAttributeString("lprRegionColor", cameras[1].LPRRegionColor.Name);
                xmlOut.WriteAttributeString("displayLPRRegion", cameras[1].DisplayLPRRegion.ToString());

                xmlOut.WriteAttributeString("recognitionRegions", cameras[1].RecognitionRegions.ToString());
                xmlOut.WriteAttributeString("recognitionRegionColor", cameras[1].RecognitionRegionColor.Name);
                xmlOut.WriteAttributeString("displayRecognitionRegion", cameras[1].DisplayRecognitionRegion.ToString());

                xmlOut.WriteAttributeString("minPlateWidth", cameras[1].MinPlateWidth.ToString());
                xmlOut.WriteAttributeString("minPlateHeight", cameras[1].MinPlateHeight.ToString());
                xmlOut.WriteAttributeString("maxPlateWidth", cameras[1].MaxPlateWidth.ToString());
                xmlOut.WriteAttributeString("maxPlateHeight", cameras[1].MaxPlateHeight.ToString());

                xmlOut.WriteAttributeString("minFaceWidth", cameras[1].MinFaceWidth.ToString());
                xmlOut.WriteAttributeString("minFaceHeight", cameras[1].MinFaceHeight.ToString());
                xmlOut.WriteAttributeString("maxFaceWidth", cameras[1].MaxFaceWidth.ToString());
                xmlOut.WriteAttributeString("maxFaceHeight", cameras[1].MaxFaceHeight.ToString());

                xmlOut.WriteAttributeString("minConfidenceDay", cameras[1].MinConfidenceDay.ToString());
                xmlOut.WriteAttributeString("minConfidenceNight", cameras[1].MinConfidenceNight.ToString());

                xmlOut.WriteAttributeString("gateID", cameras[1].GateID.ToString());
                xmlOut.WriteAttributeString("laneID", cameras[1].LaneID.ToString());
                xmlOut.WriteAttributeString("laneDirection", cameras[1].LaneDirection.ToString());
                xmlOut.WriteAttributeString("laneLocation", cameras[1].LaneLocation.ToString());
                xmlOut.WriteAttributeString("laneDescription", cameras[1].LaneDescription.ToString());
                xmlOut.WriteAttributeString("gps", cameras[1].GPS.ToString());
                xmlOut.WriteAttributeString("captureMode", cameras[1].CaptureMode.ToString());
                xmlOut.WriteAttributeString("captureInterval", cameras[1].CaptureInterval.ToString());

                xmlOut.WriteAttributeString("ioDevice", cameras[1].IODevice.ToString());
                xmlOut.WriteAttributeString("output", cameras[1].Output.ToString());
                xmlOut.WriteAttributeString("tgtd", cameras[1].TGTD.ToString());

                xmlOut.WriteAttributeString("input", cameras[1].Input.ToString());
                xmlOut.WriteAttributeString("tgcx", cameras[1].TGCX.ToString());
                xmlOut.WriteAttributeString("tgn", cameras[1].TGN.ToString());

                xmlOut.WriteAttributeString("enableExternalANPRServer", cameras[1].EnableExternalANPRServer.ToString());
                xmlOut.WriteAttributeString("externalANPRServerIP", cameras[1].ExternalANPRServerIP.ToString());
                xmlOut.WriteAttributeString("externalANPRServerPort", cameras[1].ExternalANPRServerPort.ToString());

                xmlOut.WriteAttributeString("reportServerIP", cameras[1].ReportServerIP.ToString());
                xmlOut.WriteAttributeString("reportServerPort", cameras[1].ReportServerPort.ToString());
                xmlOut.WriteAttributeString("reportServerPath", cameras[1].ReportServerPath.ToString());

                xmlOut.WriteAttributeString("videoPath", cameras[1].VideoPath);
                xmlOut.WriteAttributeString("videoPath2", cameras[1].VideoPath2);

                xmlOut.WriteEndElement();
                #endregion

                #region Camera3 node
                xmlOut.WriteStartElement("Camera3");
                xmlOut.WriteAttributeString("enable", cameras[2].Enable.ToString());
                xmlOut.WriteAttributeString("id", cameras[2].ID.ToString());
                xmlOut.WriteAttributeString("name", cameras[2].Name);
                xmlOut.WriteAttributeString("videoSource", cameras[2].VideoSource);
                xmlOut.WriteAttributeString("chanel", cameras[2].Chanel.ToString());
                xmlOut.WriteAttributeString("streamIndex", cameras[2].StreamIndex.ToString());
                xmlOut.WriteAttributeString("login", cameras[2].Login);
                xmlOut.WriteAttributeString("password", cameras[2].Password);
                xmlOut.WriteAttributeString("cameraType", cameras[2].CameraType.ToString());
                xmlOut.WriteAttributeString("streamType", cameras[2].StreamType.ToString());
                xmlOut.WriteAttributeString("protocolType", cameras[2].ProtocolType.ToString());
                xmlOut.WriteAttributeString("resolution", cameras[2].Resolution);
                xmlOut.WriteAttributeString("quality", cameras[2].Quality);
                xmlOut.WriteAttributeString("frameRate", cameras[2].FrameRate.ToString());
                xmlOut.WriteAttributeString("enableDualStream", cameras[2].EnableDualStream.ToString());
                xmlOut.WriteAttributeString("streamType2", cameras[2].StreamType2.ToString());

                xmlOut.WriteAttributeString("flipX", cameras[2].FlipX.ToString());
                xmlOut.WriteAttributeString("flipY", cameras[2].FlipY.ToString());
                xmlOut.WriteAttributeString("rotare90", cameras[2].Rotare90.ToString());
                xmlOut.WriteAttributeString("textOverlay", cameras[2].TextOverlay.ToString());
                xmlOut.WriteAttributeString("textOverlayColor", cameras[2].TextOverlayColor.Name);
                xmlOut.WriteAttributeString("textOverlayLocation", ((int)cameras[2].TextOverlayLocation).ToString());
                xmlOut.WriteAttributeString("textOverlaySize", cameras[2].TextOverlaySize.ToString());
                xmlOut.WriteAttributeString("showOverlayFrameRate", cameras[2].ShowOverlayFrameRate.ToString());
                xmlOut.WriteAttributeString("displayRate", cameras[2].DisplayRate.ToString());
                xmlOut.WriteAttributeString("displayStream", cameras[2].DisplayStream.ToString());

                xmlOut.WriteAttributeString("enableMotionDetection", cameras[2].EnableMotionDetection.ToString());
                xmlOut.WriteAttributeString("motionDetectionInterval", cameras[2].MotionDetectionInterval.ToString());
                xmlOut.WriteAttributeString("motionAlarmLevel", cameras[2].MotionAlarmLevel.ToString());
                xmlOut.WriteAttributeString("motionRegions", cameras[2].MotionRegions.ToString());
                xmlOut.WriteAttributeString("displayMotionRegion", cameras[2].DisplayMotionRegion.ToString());

                xmlOut.WriteAttributeString("usingDeinterlaceFilter", cameras[2].UsingDeinterlaceFilter.ToString());
                xmlOut.WriteAttributeString("deinterlaceFilterName", cameras[2].DeinterlaceFilterName.ToString());
                xmlOut.WriteAttributeString("usingPlugins", cameras[2].UsingPlugins.ToString());
                xmlOut.WriteAttributeString("description", cameras[2].Description);

                xmlOut.WriteAttributeString("motionPolygonPointString", cameras[2].MotionPolygonPointString.ToString());
                xmlOut.WriteAttributeString("motionPolygonColor", cameras[2].MotionPolygonColor.Name);
                xmlOut.WriteAttributeString("displayMotionPolygon", cameras[2].DisplayMotionPolygon.ToString());

                xmlOut.WriteAttributeString("lprRegions", cameras[2].LPRRegions.ToString());
                xmlOut.WriteAttributeString("lprRegionColor", cameras[2].LPRRegionColor.Name);
                xmlOut.WriteAttributeString("displayLPRRegion", cameras[2].DisplayLPRRegion.ToString());

                xmlOut.WriteAttributeString("recognitionRegions", cameras[2].RecognitionRegions.ToString());
                xmlOut.WriteAttributeString("recognitionRegionColor", cameras[2].RecognitionRegionColor.Name);
                xmlOut.WriteAttributeString("displayRecognitionRegion", cameras[2].DisplayRecognitionRegion.ToString());

                xmlOut.WriteAttributeString("minPlateWidth", cameras[2].MinPlateWidth.ToString());
                xmlOut.WriteAttributeString("minPlateHeight", cameras[2].MinPlateHeight.ToString());
                xmlOut.WriteAttributeString("maxPlateWidth", cameras[2].MaxPlateWidth.ToString());
                xmlOut.WriteAttributeString("maxPlateHeight", cameras[2].MaxPlateHeight.ToString());

                xmlOut.WriteAttributeString("minFaceWidth", cameras[2].MinFaceWidth.ToString());
                xmlOut.WriteAttributeString("minFaceHeight", cameras[2].MinFaceHeight.ToString());
                xmlOut.WriteAttributeString("maxFaceWidth", cameras[2].MaxFaceWidth.ToString());
                xmlOut.WriteAttributeString("maxFaceHeight", cameras[2].MaxFaceHeight.ToString());

                xmlOut.WriteAttributeString("minConfidenceDay", cameras[2].MinConfidenceDay.ToString());
                xmlOut.WriteAttributeString("minConfidenceNight", cameras[2].MinConfidenceNight.ToString());

                xmlOut.WriteAttributeString("gateID", cameras[2].GateID.ToString());
                xmlOut.WriteAttributeString("laneID", cameras[2].LaneID.ToString());
                xmlOut.WriteAttributeString("laneDirection", cameras[2].LaneDirection.ToString());
                xmlOut.WriteAttributeString("laneLocation", cameras[2].LaneLocation.ToString());
                xmlOut.WriteAttributeString("laneDescription", cameras[2].LaneDescription.ToString());
                xmlOut.WriteAttributeString("gps", cameras[2].GPS.ToString());
                xmlOut.WriteAttributeString("captureMode", cameras[2].CaptureMode.ToString());
                xmlOut.WriteAttributeString("captureInterval", cameras[2].CaptureInterval.ToString());

                xmlOut.WriteAttributeString("ioDevice", cameras[2].IODevice.ToString());
                xmlOut.WriteAttributeString("output", cameras[2].Output.ToString());
                xmlOut.WriteAttributeString("tgtd", cameras[2].TGTD.ToString());

                xmlOut.WriteAttributeString("input", cameras[2].Input.ToString());
                xmlOut.WriteAttributeString("tgcx", cameras[2].TGCX.ToString());
                xmlOut.WriteAttributeString("tgn", cameras[2].TGN.ToString());

                xmlOut.WriteAttributeString("enableExternalANPRServer", cameras[2].EnableExternalANPRServer.ToString());
                xmlOut.WriteAttributeString("externalANPRServerIP", cameras[2].ExternalANPRServerIP.ToString());
                xmlOut.WriteAttributeString("externalANPRServerPort", cameras[2].ExternalANPRServerPort.ToString());

                xmlOut.WriteAttributeString("reportServerIP", cameras[2].ReportServerIP.ToString());
                xmlOut.WriteAttributeString("reportServerPort", cameras[2].ReportServerPort.ToString());
                xmlOut.WriteAttributeString("reportServerPath", cameras[2].ReportServerPath.ToString());

                xmlOut.WriteAttributeString("videoPath", cameras[2].VideoPath);
                xmlOut.WriteAttributeString("videoPath2", cameras[2].VideoPath2);

                xmlOut.WriteEndElement();
                #endregion

                #region Camera4 node
                xmlOut.WriteStartElement("Camera4");
                xmlOut.WriteAttributeString("enable", cameras[3].Enable.ToString());
                xmlOut.WriteAttributeString("id", cameras[3].ID.ToString());
                xmlOut.WriteAttributeString("name", cameras[3].Name);
                xmlOut.WriteAttributeString("videoSource", cameras[3].VideoSource);
                xmlOut.WriteAttributeString("chanel", cameras[3].Chanel.ToString());
                xmlOut.WriteAttributeString("streamIndex", cameras[3].StreamIndex.ToString());
                xmlOut.WriteAttributeString("login", cameras[3].Login);
                xmlOut.WriteAttributeString("password", cameras[3].Password);
                xmlOut.WriteAttributeString("cameraType", cameras[3].CameraType.ToString());
                xmlOut.WriteAttributeString("streamType", cameras[3].StreamType.ToString());
                xmlOut.WriteAttributeString("protocolType", cameras[3].ProtocolType.ToString());
                xmlOut.WriteAttributeString("resolution", cameras[3].Resolution);
                xmlOut.WriteAttributeString("quality", cameras[3].Quality);
                xmlOut.WriteAttributeString("frameRate", cameras[3].FrameRate.ToString());
                xmlOut.WriteAttributeString("enableDualStream", cameras[3].EnableDualStream.ToString());
                xmlOut.WriteAttributeString("streamType2", cameras[3].StreamType2.ToString());

                xmlOut.WriteAttributeString("flipX", cameras[3].FlipX.ToString());
                xmlOut.WriteAttributeString("flipY", cameras[3].FlipY.ToString());
                xmlOut.WriteAttributeString("rotare90", cameras[3].Rotare90.ToString());
                xmlOut.WriteAttributeString("textOverlay", cameras[3].TextOverlay.ToString());
                xmlOut.WriteAttributeString("textOverlayColor", cameras[3].TextOverlayColor.Name);
                xmlOut.WriteAttributeString("textOverlayLocation", ((int)cameras[3].TextOverlayLocation).ToString());
                xmlOut.WriteAttributeString("textOverlaySize", cameras[3].TextOverlaySize.ToString());
                xmlOut.WriteAttributeString("showOverlayFrameRate", cameras[3].ShowOverlayFrameRate.ToString());
                xmlOut.WriteAttributeString("displayRate", cameras[3].DisplayRate.ToString());
                xmlOut.WriteAttributeString("displayStream", cameras[3].DisplayStream.ToString());

                xmlOut.WriteAttributeString("enableMotionDetection", cameras[3].EnableMotionDetection.ToString());
                xmlOut.WriteAttributeString("motionDetectionInterval", cameras[3].MotionDetectionInterval.ToString());
                xmlOut.WriteAttributeString("motionAlarmLevel", cameras[3].MotionAlarmLevel.ToString());
                xmlOut.WriteAttributeString("motionRegions", cameras[3].MotionRegions.ToString());
                xmlOut.WriteAttributeString("displayMotionRegion", cameras[3].DisplayMotionRegion.ToString());

                xmlOut.WriteAttributeString("usingDeinterlaceFilter", cameras[3].UsingDeinterlaceFilter.ToString());
                xmlOut.WriteAttributeString("deinterlaceFilterName", cameras[3].DeinterlaceFilterName.ToString());
                xmlOut.WriteAttributeString("usingPlugins", cameras[3].UsingPlugins.ToString());
                xmlOut.WriteAttributeString("description", cameras[3].Description);

                xmlOut.WriteAttributeString("motionPolygonPointString", cameras[3].MotionPolygonPointString.ToString());
                xmlOut.WriteAttributeString("motionPolygonColor", cameras[3].MotionPolygonColor.Name);
                xmlOut.WriteAttributeString("displayMotionPolygon", cameras[3].DisplayMotionPolygon.ToString());

                xmlOut.WriteAttributeString("lprRegions", cameras[3].LPRRegions.ToString());
                xmlOut.WriteAttributeString("lprRegionColor", cameras[3].LPRRegionColor.Name);
                xmlOut.WriteAttributeString("displayLPRRegion", cameras[3].DisplayLPRRegion.ToString());

                xmlOut.WriteAttributeString("recognitionRegions", cameras[3].RecognitionRegions.ToString());
                xmlOut.WriteAttributeString("recognitionRegionColor", cameras[3].RecognitionRegionColor.Name);
                xmlOut.WriteAttributeString("displayRecognitionRegion", cameras[3].DisplayRecognitionRegion.ToString());

                xmlOut.WriteAttributeString("minPlateWidth", cameras[3].MinPlateWidth.ToString());
                xmlOut.WriteAttributeString("minPlateHeight", cameras[3].MinPlateHeight.ToString());
                xmlOut.WriteAttributeString("maxPlateWidth", cameras[3].MaxPlateWidth.ToString());
                xmlOut.WriteAttributeString("maxPlateHeight", cameras[3].MaxPlateHeight.ToString());

                xmlOut.WriteAttributeString("minFaceWidth", cameras[3].MinFaceWidth.ToString());
                xmlOut.WriteAttributeString("minFaceHeight", cameras[3].MinFaceHeight.ToString());
                xmlOut.WriteAttributeString("maxFaceWidth", cameras[3].MaxFaceWidth.ToString());
                xmlOut.WriteAttributeString("maxFaceHeight", cameras[3].MaxFaceHeight.ToString());

                xmlOut.WriteAttributeString("minConfidenceDay", cameras[3].MinConfidenceDay.ToString());
                xmlOut.WriteAttributeString("minConfidenceNight", cameras[3].MinConfidenceNight.ToString());

                xmlOut.WriteAttributeString("gateID", cameras[3].GateID.ToString());
                xmlOut.WriteAttributeString("laneID", cameras[3].LaneID.ToString());
                xmlOut.WriteAttributeString("laneDirection", cameras[3].LaneDirection.ToString());
                xmlOut.WriteAttributeString("laneLocation", cameras[3].LaneLocation.ToString());
                xmlOut.WriteAttributeString("laneDescription", cameras[3].LaneDescription.ToString());
                xmlOut.WriteAttributeString("gps", cameras[3].GPS.ToString());
                xmlOut.WriteAttributeString("captureMode", cameras[3].CaptureMode.ToString());
                xmlOut.WriteAttributeString("captureInterval", cameras[3].CaptureInterval.ToString());

                xmlOut.WriteAttributeString("ioDevice", cameras[3].IODevice.ToString());
                xmlOut.WriteAttributeString("output", cameras[3].Output.ToString());
                xmlOut.WriteAttributeString("tgtd", cameras[3].TGTD.ToString());

                xmlOut.WriteAttributeString("input", cameras[3].Input.ToString());
                xmlOut.WriteAttributeString("tgcx", cameras[3].TGCX.ToString());
                xmlOut.WriteAttributeString("tgn", cameras[3].TGN.ToString());

                xmlOut.WriteAttributeString("enableExternalANPRServer", cameras[3].EnableExternalANPRServer.ToString());
                xmlOut.WriteAttributeString("externalANPRServerIP", cameras[3].ExternalANPRServerIP.ToString());
                xmlOut.WriteAttributeString("externalANPRServerPort", cameras[3].ExternalANPRServerPort.ToString());

                xmlOut.WriteAttributeString("reportServerIP", cameras[3].ReportServerIP.ToString());
                xmlOut.WriteAttributeString("reportServerPort", cameras[3].ReportServerPort.ToString());
                xmlOut.WriteAttributeString("reportServerPath", cameras[3].ReportServerPath.ToString());

                xmlOut.WriteAttributeString("videoPath", cameras[3].VideoPath);
                xmlOut.WriteAttributeString("videoPath2", cameras[3].VideoPath2);
                xmlOut.WriteEndElement();
                #endregion

                #region Camera5 node
                xmlOut.WriteStartElement("Camera5");
                xmlOut.WriteAttributeString("enable", cameras[4].Enable.ToString());
                xmlOut.WriteAttributeString("id", cameras[4].ID.ToString());
                xmlOut.WriteAttributeString("name", cameras[4].Name);
                xmlOut.WriteAttributeString("videoSource", cameras[4].VideoSource);
                xmlOut.WriteAttributeString("chanel", cameras[4].Chanel.ToString());
                xmlOut.WriteAttributeString("streamIndex", cameras[4].StreamIndex.ToString());
                xmlOut.WriteAttributeString("login", cameras[4].Login);
                xmlOut.WriteAttributeString("password", cameras[4].Password);
                xmlOut.WriteAttributeString("cameraType", cameras[4].CameraType.ToString());
                xmlOut.WriteAttributeString("streamType", cameras[4].StreamType.ToString());
                xmlOut.WriteAttributeString("protocolType", cameras[4].ProtocolType.ToString());
                xmlOut.WriteAttributeString("resolution", cameras[4].Resolution);
                xmlOut.WriteAttributeString("quality", cameras[4].Quality);
                xmlOut.WriteAttributeString("frameRate", cameras[4].FrameRate.ToString());
                xmlOut.WriteAttributeString("enableDualStream", cameras[4].EnableDualStream.ToString());
                xmlOut.WriteAttributeString("streamType2", cameras[4].StreamType2.ToString());

                xmlOut.WriteAttributeString("flipX", cameras[4].FlipX.ToString());
                xmlOut.WriteAttributeString("flipY", cameras[4].FlipY.ToString());
                xmlOut.WriteAttributeString("rotare90", cameras[4].Rotare90.ToString());
                xmlOut.WriteAttributeString("textOverlay", cameras[4].TextOverlay.ToString());
                xmlOut.WriteAttributeString("textOverlayColor", cameras[4].TextOverlayColor.Name);
                xmlOut.WriteAttributeString("textOverlayLocation", ((int)cameras[4].TextOverlayLocation).ToString());
                xmlOut.WriteAttributeString("textOverlaySize", cameras[4].TextOverlaySize.ToString());
                xmlOut.WriteAttributeString("showOverlayFrameRate", cameras[4].ShowOverlayFrameRate.ToString());
                xmlOut.WriteAttributeString("displayRate", cameras[4].DisplayRate.ToString());
                xmlOut.WriteAttributeString("displayStream", cameras[4].DisplayStream.ToString());

                xmlOut.WriteAttributeString("enableMotionDetection", cameras[4].EnableMotionDetection.ToString());
                xmlOut.WriteAttributeString("motionDetectionInterval", cameras[4].MotionDetectionInterval.ToString());
                xmlOut.WriteAttributeString("motionAlarmLevel", cameras[4].MotionAlarmLevel.ToString());
                xmlOut.WriteAttributeString("motionRegions", cameras[4].MotionRegions.ToString());
                xmlOut.WriteAttributeString("displayMotionRegion", cameras[4].DisplayMotionRegion.ToString());

                xmlOut.WriteAttributeString("usingDeinterlaceFilter", cameras[4].UsingDeinterlaceFilter.ToString());
                xmlOut.WriteAttributeString("deinterlaceFilterName", cameras[4].DeinterlaceFilterName.ToString());
                xmlOut.WriteAttributeString("usingPlugins", cameras[4].UsingPlugins.ToString());
                xmlOut.WriteAttributeString("description", cameras[4].Description);

                xmlOut.WriteAttributeString("motionPolygonPointString", cameras[4].MotionPolygonPointString.ToString());
                xmlOut.WriteAttributeString("motionPolygonColor", cameras[4].MotionPolygonColor.Name);
                xmlOut.WriteAttributeString("displayMotionPolygon", cameras[4].DisplayMotionPolygon.ToString());

                xmlOut.WriteAttributeString("lprRegions", cameras[4].LPRRegions.ToString());
                xmlOut.WriteAttributeString("lprRegionColor", cameras[4].LPRRegionColor.Name);
                xmlOut.WriteAttributeString("displayLPRRegion", cameras[4].DisplayLPRRegion.ToString());

                xmlOut.WriteAttributeString("recognitionRegions", cameras[4].RecognitionRegions.ToString());
                xmlOut.WriteAttributeString("recognitionRegionColor", cameras[4].RecognitionRegionColor.Name);
                xmlOut.WriteAttributeString("displayRecognitionRegion", cameras[4].DisplayRecognitionRegion.ToString());

                xmlOut.WriteAttributeString("minPlateWidth", cameras[4].MinPlateWidth.ToString());
                xmlOut.WriteAttributeString("minPlateHeight", cameras[4].MinPlateHeight.ToString());
                xmlOut.WriteAttributeString("maxPlateWidth", cameras[4].MaxPlateWidth.ToString());
                xmlOut.WriteAttributeString("maxPlateHeight", cameras[4].MaxPlateHeight.ToString());

                xmlOut.WriteAttributeString("minFaceWidth", cameras[4].MinFaceWidth.ToString());
                xmlOut.WriteAttributeString("minFaceHeight", cameras[4].MinFaceHeight.ToString());
                xmlOut.WriteAttributeString("maxFaceWidth", cameras[4].MaxFaceWidth.ToString());
                xmlOut.WriteAttributeString("maxFaceHeight", cameras[4].MaxFaceHeight.ToString());

                xmlOut.WriteAttributeString("minConfidenceDay", cameras[4].MinConfidenceDay.ToString());
                xmlOut.WriteAttributeString("minConfidenceNight", cameras[4].MinConfidenceNight.ToString());

                xmlOut.WriteAttributeString("gateID", cameras[4].GateID.ToString());
                xmlOut.WriteAttributeString("laneID", cameras[4].LaneID.ToString());
                xmlOut.WriteAttributeString("laneDirection", cameras[4].LaneDirection.ToString());
                xmlOut.WriteAttributeString("laneLocation", cameras[4].LaneLocation.ToString());
                xmlOut.WriteAttributeString("laneDescription", cameras[4].LaneDescription.ToString());
                xmlOut.WriteAttributeString("gps", cameras[4].GPS.ToString());
                xmlOut.WriteAttributeString("captureMode", cameras[4].CaptureMode.ToString());
                xmlOut.WriteAttributeString("captureInterval", cameras[4].CaptureInterval.ToString());

                xmlOut.WriteAttributeString("ioDevice", cameras[4].IODevice.ToString());
                xmlOut.WriteAttributeString("output", cameras[4].Output.ToString());
                xmlOut.WriteAttributeString("tgtd", cameras[4].TGTD.ToString());

                xmlOut.WriteAttributeString("input", cameras[4].Input.ToString());
                xmlOut.WriteAttributeString("tgcx", cameras[4].TGCX.ToString());
                xmlOut.WriteAttributeString("tgn", cameras[4].TGN.ToString());

                xmlOut.WriteAttributeString("enableExternalANPRServer", cameras[4].EnableExternalANPRServer.ToString());
                xmlOut.WriteAttributeString("externalANPRServerIP", cameras[4].ExternalANPRServerIP.ToString());
                xmlOut.WriteAttributeString("externalANPRServerPort", cameras[4].ExternalANPRServerPort.ToString());

                xmlOut.WriteAttributeString("reportServerIP", cameras[4].ReportServerIP.ToString());
                xmlOut.WriteAttributeString("reportServerPort", cameras[4].ReportServerPort.ToString());
                xmlOut.WriteAttributeString("reportServerPath", cameras[4].ReportServerPath.ToString());

                xmlOut.WriteAttributeString("videoPath", cameras[4].VideoPath);
                xmlOut.WriteAttributeString("videoPath2", cameras[4].VideoPath2);

                xmlOut.WriteEndElement();
                #endregion

                #region Camera6 node
                xmlOut.WriteStartElement("Camera6");
                xmlOut.WriteAttributeString("enable", cameras[5].Enable.ToString());
                xmlOut.WriteAttributeString("id", cameras[5].ID.ToString());
                xmlOut.WriteAttributeString("name", cameras[5].Name);
                xmlOut.WriteAttributeString("videoSource", cameras[5].VideoSource);
                xmlOut.WriteAttributeString("chanel", cameras[5].Chanel.ToString());
                xmlOut.WriteAttributeString("streamIndex", cameras[5].StreamIndex.ToString());
                xmlOut.WriteAttributeString("login", cameras[5].Login);
                xmlOut.WriteAttributeString("password", cameras[5].Password);
                xmlOut.WriteAttributeString("cameraType", cameras[5].CameraType.ToString());
                xmlOut.WriteAttributeString("streamType", cameras[5].StreamType.ToString());
                xmlOut.WriteAttributeString("protocolType", cameras[5].ProtocolType.ToString());
                xmlOut.WriteAttributeString("resolution", cameras[5].Resolution);
                xmlOut.WriteAttributeString("quality", cameras[5].Quality);
                xmlOut.WriteAttributeString("frameRate", cameras[5].FrameRate.ToString());
                xmlOut.WriteAttributeString("enableDualStream", cameras[5].EnableDualStream.ToString());
                xmlOut.WriteAttributeString("streamType2", cameras[5].StreamType2.ToString());

                xmlOut.WriteAttributeString("flipX", cameras[5].FlipX.ToString());
                xmlOut.WriteAttributeString("flipY", cameras[5].FlipY.ToString());
                xmlOut.WriteAttributeString("rotare90", cameras[5].Rotare90.ToString());
                xmlOut.WriteAttributeString("textOverlay", cameras[5].TextOverlay.ToString());
                xmlOut.WriteAttributeString("textOverlayColor", cameras[5].TextOverlayColor.Name);
                xmlOut.WriteAttributeString("textOverlayLocation", ((int)cameras[5].TextOverlayLocation).ToString());
                xmlOut.WriteAttributeString("textOverlaySize", cameras[5].TextOverlaySize.ToString());
                xmlOut.WriteAttributeString("showOverlayFrameRate", cameras[5].ShowOverlayFrameRate.ToString());
                xmlOut.WriteAttributeString("displayRate", cameras[5].DisplayRate.ToString());
                xmlOut.WriteAttributeString("displayStream", cameras[5].DisplayStream.ToString());

                xmlOut.WriteAttributeString("enableMotionDetection", cameras[5].EnableMotionDetection.ToString());
                xmlOut.WriteAttributeString("motionDetectionInterval", cameras[5].MotionDetectionInterval.ToString());
                xmlOut.WriteAttributeString("motionAlarmLevel", cameras[5].MotionAlarmLevel.ToString());
                xmlOut.WriteAttributeString("motionRegions", cameras[5].MotionRegions.ToString());
                xmlOut.WriteAttributeString("displayMotionRegion", cameras[5].DisplayMotionRegion.ToString());

                xmlOut.WriteAttributeString("usingDeinterlaceFilter", cameras[5].UsingDeinterlaceFilter.ToString());
                xmlOut.WriteAttributeString("deinterlaceFilterName", cameras[5].DeinterlaceFilterName.ToString());
                xmlOut.WriteAttributeString("usingPlugins", cameras[5].UsingPlugins.ToString());
                xmlOut.WriteAttributeString("description", cameras[5].Description);

                xmlOut.WriteAttributeString("motionPolygonPointString", cameras[5].MotionPolygonPointString.ToString());
                xmlOut.WriteAttributeString("motionPolygonColor", cameras[5].MotionPolygonColor.Name);
                xmlOut.WriteAttributeString("displayMotionPolygon", cameras[5].DisplayMotionPolygon.ToString());

                xmlOut.WriteAttributeString("lprRegions", cameras[5].LPRRegions.ToString());
                xmlOut.WriteAttributeString("lprRegionColor", cameras[5].LPRRegionColor.Name);
                xmlOut.WriteAttributeString("displayLPRRegion", cameras[5].DisplayLPRRegion.ToString());

                xmlOut.WriteAttributeString("recognitionRegions", cameras[5].RecognitionRegions.ToString());
                xmlOut.WriteAttributeString("recognitionRegionColor", cameras[5].RecognitionRegionColor.Name);
                xmlOut.WriteAttributeString("displayRecognitionRegion", cameras[5].DisplayRecognitionRegion.ToString());

                xmlOut.WriteAttributeString("minPlateWidth", cameras[5].MinPlateWidth.ToString());
                xmlOut.WriteAttributeString("minPlateHeight", cameras[5].MinPlateHeight.ToString());
                xmlOut.WriteAttributeString("maxPlateWidth", cameras[5].MaxPlateWidth.ToString());
                xmlOut.WriteAttributeString("maxPlateHeight", cameras[5].MaxPlateHeight.ToString());

                xmlOut.WriteAttributeString("minFaceWidth", cameras[5].MinFaceWidth.ToString());
                xmlOut.WriteAttributeString("minFaceHeight", cameras[5].MinFaceHeight.ToString());
                xmlOut.WriteAttributeString("maxFaceWidth", cameras[5].MaxFaceWidth.ToString());
                xmlOut.WriteAttributeString("maxFaceHeight", cameras[5].MaxFaceHeight.ToString());

                xmlOut.WriteAttributeString("minConfidenceDay", cameras[5].MinConfidenceDay.ToString());
                xmlOut.WriteAttributeString("minConfidenceNight", cameras[5].MinConfidenceNight.ToString());

                xmlOut.WriteAttributeString("gateID", cameras[5].GateID.ToString());
                xmlOut.WriteAttributeString("laneID", cameras[5].LaneID.ToString());
                xmlOut.WriteAttributeString("laneDirection", cameras[5].LaneDirection.ToString());
                xmlOut.WriteAttributeString("laneLocation", cameras[5].LaneLocation.ToString());
                xmlOut.WriteAttributeString("laneDescription", cameras[5].LaneDescription.ToString());
                xmlOut.WriteAttributeString("gps", cameras[5].GPS.ToString());
                xmlOut.WriteAttributeString("captureMode", cameras[5].CaptureMode.ToString());
                xmlOut.WriteAttributeString("captureInterval", cameras[5].CaptureInterval.ToString());

                xmlOut.WriteAttributeString("ioDevice", cameras[5].IODevice.ToString());
                xmlOut.WriteAttributeString("output", cameras[5].Output.ToString());
                xmlOut.WriteAttributeString("tgtd", cameras[5].TGTD.ToString());

                xmlOut.WriteAttributeString("input", cameras[5].Input.ToString());
                xmlOut.WriteAttributeString("tgcx", cameras[5].TGCX.ToString());
                xmlOut.WriteAttributeString("tgn", cameras[5].TGN.ToString());

                xmlOut.WriteAttributeString("enableExternalANPRServer", cameras[5].EnableExternalANPRServer.ToString());
                xmlOut.WriteAttributeString("externalANPRServerIP", cameras[5].ExternalANPRServerIP.ToString());
                xmlOut.WriteAttributeString("externalANPRServerPort", cameras[5].ExternalANPRServerPort.ToString());

                xmlOut.WriteAttributeString("reportServerIP", cameras[5].ReportServerIP.ToString());
                xmlOut.WriteAttributeString("reportServerPort", cameras[5].ReportServerPort.ToString());
                xmlOut.WriteAttributeString("reportServerPath", cameras[5].ReportServerPath.ToString());

                xmlOut.WriteAttributeString("videoPath", cameras[5].VideoPath);
                xmlOut.WriteAttributeString("videoPath2", cameras[5].VideoPath2);

                xmlOut.WriteEndElement();
                #endregion

                #region Camera7 node
                xmlOut.WriteStartElement("Camera7");
                xmlOut.WriteAttributeString("enable", cameras[6].Enable.ToString());
                xmlOut.WriteAttributeString("id", cameras[6].ID.ToString());
                xmlOut.WriteAttributeString("name", cameras[6].Name);
                xmlOut.WriteAttributeString("videoSource", cameras[6].VideoSource);
                xmlOut.WriteAttributeString("chanel", cameras[6].Chanel.ToString());
                xmlOut.WriteAttributeString("streamIndex", cameras[6].StreamIndex.ToString());
                xmlOut.WriteAttributeString("login", cameras[6].Login);
                xmlOut.WriteAttributeString("password", cameras[6].Password);
                xmlOut.WriteAttributeString("cameraType", cameras[6].CameraType.ToString());
                xmlOut.WriteAttributeString("streamType", cameras[6].StreamType.ToString());
                xmlOut.WriteAttributeString("protocolType", cameras[6].ProtocolType.ToString());
                xmlOut.WriteAttributeString("resolution", cameras[6].Resolution);
                xmlOut.WriteAttributeString("quality", cameras[6].Quality);
                xmlOut.WriteAttributeString("frameRate", cameras[6].FrameRate.ToString());
                xmlOut.WriteAttributeString("enableDualStream", cameras[6].EnableDualStream.ToString());
                xmlOut.WriteAttributeString("streamType2", cameras[6].StreamType2.ToString());

                xmlOut.WriteAttributeString("flipX", cameras[6].FlipX.ToString());
                xmlOut.WriteAttributeString("flipY", cameras[6].FlipY.ToString());
                xmlOut.WriteAttributeString("rotare90", cameras[6].Rotare90.ToString());
                xmlOut.WriteAttributeString("textOverlay", cameras[6].TextOverlay.ToString());
                xmlOut.WriteAttributeString("textOverlayColor", cameras[6].TextOverlayColor.Name);
                xmlOut.WriteAttributeString("textOverlayLocation", ((int)cameras[6].TextOverlayLocation).ToString());
                xmlOut.WriteAttributeString("textOverlaySize", cameras[6].TextOverlaySize.ToString());
                xmlOut.WriteAttributeString("showOverlayFrameRate", cameras[6].ShowOverlayFrameRate.ToString());
                xmlOut.WriteAttributeString("displayRate", cameras[6].DisplayRate.ToString());
                xmlOut.WriteAttributeString("displayStream", cameras[6].DisplayStream.ToString());

                xmlOut.WriteAttributeString("enableMotionDetection", cameras[6].EnableMotionDetection.ToString());
                xmlOut.WriteAttributeString("motionDetectionInterval", cameras[6].MotionDetectionInterval.ToString());
                xmlOut.WriteAttributeString("motionAlarmLevel", cameras[6].MotionAlarmLevel.ToString());
                xmlOut.WriteAttributeString("motionRegions", cameras[6].MotionRegions.ToString());
                xmlOut.WriteAttributeString("displayMotionRegion", cameras[6].DisplayMotionRegion.ToString());

                xmlOut.WriteAttributeString("usingDeinterlaceFilter", cameras[6].UsingDeinterlaceFilter.ToString());
                xmlOut.WriteAttributeString("deinterlaceFilterName", cameras[6].DeinterlaceFilterName.ToString());
                xmlOut.WriteAttributeString("usingPlugins", cameras[6].UsingPlugins.ToString());
                xmlOut.WriteAttributeString("description", cameras[6].Description);

                xmlOut.WriteAttributeString("motionPolygonPointString", cameras[6].MotionPolygonPointString.ToString());
                xmlOut.WriteAttributeString("motionPolygonColor", cameras[6].MotionPolygonColor.Name);
                xmlOut.WriteAttributeString("displayMotionPolygon", cameras[6].DisplayMotionPolygon.ToString());

                xmlOut.WriteAttributeString("lprRegions", cameras[6].LPRRegions.ToString());
                xmlOut.WriteAttributeString("lprRegionColor", cameras[6].LPRRegionColor.Name);
                xmlOut.WriteAttributeString("displayLPRRegion", cameras[6].DisplayLPRRegion.ToString());

                xmlOut.WriteAttributeString("recognitionRegions", cameras[6].RecognitionRegions.ToString());
                xmlOut.WriteAttributeString("recognitionRegionColor", cameras[6].RecognitionRegionColor.Name);
                xmlOut.WriteAttributeString("displayRecognitionRegion", cameras[6].DisplayRecognitionRegion.ToString());

                xmlOut.WriteAttributeString("minPlateWidth", cameras[6].MinPlateWidth.ToString());
                xmlOut.WriteAttributeString("minPlateHeight", cameras[6].MinPlateHeight.ToString());
                xmlOut.WriteAttributeString("maxPlateWidth", cameras[6].MaxPlateWidth.ToString());
                xmlOut.WriteAttributeString("maxPlateHeight", cameras[6].MaxPlateHeight.ToString());

                xmlOut.WriteAttributeString("minFaceWidth", cameras[6].MinFaceWidth.ToString());
                xmlOut.WriteAttributeString("minFaceHeight", cameras[6].MinFaceHeight.ToString());
                xmlOut.WriteAttributeString("maxFaceWidth", cameras[6].MaxFaceWidth.ToString());
                xmlOut.WriteAttributeString("maxFaceHeight", cameras[6].MaxFaceHeight.ToString());

                xmlOut.WriteAttributeString("minConfidenceDay", cameras[6].MinConfidenceDay.ToString());
                xmlOut.WriteAttributeString("minConfidenceNight", cameras[6].MinConfidenceNight.ToString());

                xmlOut.WriteAttributeString("gateID", cameras[6].GateID.ToString());
                xmlOut.WriteAttributeString("laneID", cameras[6].LaneID.ToString());
                xmlOut.WriteAttributeString("laneDirection", cameras[6].LaneDirection.ToString());
                xmlOut.WriteAttributeString("laneLocation", cameras[6].LaneLocation.ToString());
                xmlOut.WriteAttributeString("laneDescription", cameras[6].LaneDescription.ToString());
                xmlOut.WriteAttributeString("gps", cameras[6].GPS.ToString());
                xmlOut.WriteAttributeString("captureMode", cameras[6].CaptureMode.ToString());
                xmlOut.WriteAttributeString("captureInterval", cameras[6].CaptureInterval.ToString());

                xmlOut.WriteAttributeString("ioDevice", cameras[6].IODevice.ToString());
                xmlOut.WriteAttributeString("output", cameras[6].Output.ToString());
                xmlOut.WriteAttributeString("tgtd", cameras[6].TGTD.ToString());

                xmlOut.WriteAttributeString("input", cameras[6].Input.ToString());
                xmlOut.WriteAttributeString("tgcx", cameras[6].TGCX.ToString());
                xmlOut.WriteAttributeString("tgn", cameras[6].TGN.ToString());

                xmlOut.WriteAttributeString("enableExternalANPRServer", cameras[6].EnableExternalANPRServer.ToString());
                xmlOut.WriteAttributeString("externalANPRServerIP", cameras[6].ExternalANPRServerIP.ToString());
                xmlOut.WriteAttributeString("externalANPRServerPort", cameras[6].ExternalANPRServerPort.ToString());

                xmlOut.WriteAttributeString("reportServerIP", cameras[6].ReportServerIP.ToString());
                xmlOut.WriteAttributeString("reportServerPort", cameras[6].ReportServerPort.ToString());
                xmlOut.WriteAttributeString("reportServerPath", cameras[6].ReportServerPath.ToString());

                xmlOut.WriteAttributeString("videoPath", cameras[6].VideoPath);
                xmlOut.WriteAttributeString("videoPath2", cameras[6].VideoPath2);

                xmlOut.WriteEndElement();
                #endregion

                #region Camera8 node
                xmlOut.WriteStartElement("Camera8");
                xmlOut.WriteAttributeString("enable", cameras[7].Enable.ToString());
                xmlOut.WriteAttributeString("id", cameras[7].ID.ToString());
                xmlOut.WriteAttributeString("name", cameras[7].Name);
                xmlOut.WriteAttributeString("videoSource", cameras[7].VideoSource);
                xmlOut.WriteAttributeString("chanel", cameras[7].Chanel.ToString());
                xmlOut.WriteAttributeString("streamIndex", cameras[7].StreamIndex.ToString());
                xmlOut.WriteAttributeString("login", cameras[7].Login);
                xmlOut.WriteAttributeString("password", cameras[7].Password);
                xmlOut.WriteAttributeString("cameraType", cameras[7].CameraType.ToString());
                xmlOut.WriteAttributeString("streamType", cameras[7].StreamType.ToString());
                xmlOut.WriteAttributeString("protocolType", cameras[7].ProtocolType.ToString());
                xmlOut.WriteAttributeString("resolution", cameras[7].Resolution);
                xmlOut.WriteAttributeString("quality", cameras[7].Quality);
                xmlOut.WriteAttributeString("frameRate", cameras[7].FrameRate.ToString());
                xmlOut.WriteAttributeString("enableDualStream", cameras[7].EnableDualStream.ToString());
                xmlOut.WriteAttributeString("streamType2", cameras[7].StreamType2.ToString());

                xmlOut.WriteAttributeString("flipX", cameras[7].FlipX.ToString());
                xmlOut.WriteAttributeString("flipY", cameras[7].FlipY.ToString());
                xmlOut.WriteAttributeString("rotare90", cameras[7].Rotare90.ToString());
                xmlOut.WriteAttributeString("textOverlay", cameras[7].TextOverlay.ToString());
                xmlOut.WriteAttributeString("textOverlayColor", cameras[7].TextOverlayColor.Name);
                xmlOut.WriteAttributeString("textOverlayLocation", ((int)cameras[7].TextOverlayLocation).ToString());
                xmlOut.WriteAttributeString("textOverlaySize", cameras[7].TextOverlaySize.ToString());
                xmlOut.WriteAttributeString("showOverlayFrameRate", cameras[7].ShowOverlayFrameRate.ToString());
                xmlOut.WriteAttributeString("displayRate", cameras[7].DisplayRate.ToString());
                xmlOut.WriteAttributeString("displayStream", cameras[7].DisplayStream.ToString());

                xmlOut.WriteAttributeString("enableMotionDetection", cameras[7].EnableMotionDetection.ToString());
                xmlOut.WriteAttributeString("motionDetectionInterval", cameras[7].MotionDetectionInterval.ToString());
                xmlOut.WriteAttributeString("motionAlarmLevel", cameras[7].MotionAlarmLevel.ToString());
                xmlOut.WriteAttributeString("motionRegions", cameras[7].MotionRegions.ToString());
                xmlOut.WriteAttributeString("displayMotionRegion", cameras[7].DisplayMotionRegion.ToString());

                xmlOut.WriteAttributeString("usingDeinterlaceFilter", cameras[7].UsingDeinterlaceFilter.ToString());
                xmlOut.WriteAttributeString("deinterlaceFilterName", cameras[7].DeinterlaceFilterName.ToString());
                xmlOut.WriteAttributeString("usingPlugins", cameras[7].UsingPlugins.ToString());
                xmlOut.WriteAttributeString("description", cameras[7].Description);

                xmlOut.WriteAttributeString("motionPolygonPointString", cameras[7].MotionPolygonPointString.ToString());
                xmlOut.WriteAttributeString("motionPolygonColor", cameras[7].MotionPolygonColor.Name);
                xmlOut.WriteAttributeString("displayMotionPolygon", cameras[7].DisplayMotionPolygon.ToString());

                xmlOut.WriteAttributeString("lprRegions", cameras[7].LPRRegions.ToString());
                xmlOut.WriteAttributeString("lprRegionColor", cameras[7].LPRRegionColor.Name);
                xmlOut.WriteAttributeString("displayLPRRegion", cameras[7].DisplayLPRRegion.ToString());

                xmlOut.WriteAttributeString("recognitionRegions", cameras[7].RecognitionRegions.ToString());
                xmlOut.WriteAttributeString("recognitionRegionColor", cameras[7].RecognitionRegionColor.Name);
                xmlOut.WriteAttributeString("displayRecognitionRegion", cameras[7].DisplayRecognitionRegion.ToString());

                xmlOut.WriteAttributeString("minPlateWidth", cameras[7].MinPlateWidth.ToString());
                xmlOut.WriteAttributeString("minPlateHeight", cameras[7].MinPlateHeight.ToString());
                xmlOut.WriteAttributeString("maxPlateWidth", cameras[7].MaxPlateWidth.ToString());
                xmlOut.WriteAttributeString("maxPlateHeight", cameras[7].MaxPlateHeight.ToString());

                xmlOut.WriteAttributeString("minFaceWidth", cameras[7].MinFaceWidth.ToString());
                xmlOut.WriteAttributeString("minFaceHeight", cameras[7].MinFaceHeight.ToString());
                xmlOut.WriteAttributeString("maxFaceWidth", cameras[7].MaxFaceWidth.ToString());
                xmlOut.WriteAttributeString("maxFaceHeight", cameras[7].MaxFaceHeight.ToString());

                xmlOut.WriteAttributeString("minConfidenceDay", cameras[7].MinConfidenceDay.ToString());
                xmlOut.WriteAttributeString("minConfidenceNight", cameras[7].MinConfidenceNight.ToString());

                xmlOut.WriteAttributeString("gateID", cameras[7].GateID.ToString());
                xmlOut.WriteAttributeString("laneID", cameras[7].LaneID.ToString());
                xmlOut.WriteAttributeString("laneDirection", cameras[7].LaneDirection.ToString());
                xmlOut.WriteAttributeString("laneLocation", cameras[7].LaneLocation.ToString());
                xmlOut.WriteAttributeString("laneDescription", cameras[7].LaneDescription.ToString());
                xmlOut.WriteAttributeString("gps", cameras[7].GPS.ToString());
                xmlOut.WriteAttributeString("captureMode", cameras[7].CaptureMode.ToString());
                xmlOut.WriteAttributeString("captureInterval", cameras[7].CaptureInterval.ToString());

                xmlOut.WriteAttributeString("ioDevice", cameras[7].IODevice.ToString());
                xmlOut.WriteAttributeString("output", cameras[7].Output.ToString());
                xmlOut.WriteAttributeString("tgtd", cameras[7].TGTD.ToString());

                xmlOut.WriteAttributeString("input", cameras[7].Input.ToString());
                xmlOut.WriteAttributeString("tgcx", cameras[7].TGCX.ToString());
                xmlOut.WriteAttributeString("tgn", cameras[7].TGN.ToString());

                xmlOut.WriteAttributeString("enableExternalANPRServer", cameras[7].EnableExternalANPRServer.ToString());
                xmlOut.WriteAttributeString("externalANPRServerIP", cameras[7].ExternalANPRServerIP.ToString());
                xmlOut.WriteAttributeString("externalANPRServerPort", cameras[7].ExternalANPRServerPort.ToString());

                xmlOut.WriteAttributeString("reportServerIP", cameras[7].ReportServerIP.ToString());
                xmlOut.WriteAttributeString("reportServerPort", cameras[7].ReportServerPort.ToString());
                xmlOut.WriteAttributeString("reportServerPath", cameras[7].ReportServerPath.ToString());

                xmlOut.WriteAttributeString("videoPath", cameras[7].VideoPath);
                xmlOut.WriteAttributeString("videoPath2", cameras[7].VideoPath2);

                xmlOut.WriteEndElement();
                #endregion

                #region Camera9 node
                xmlOut.WriteStartElement("Camera9");
                xmlOut.WriteAttributeString("enable", cameras[9].Enable.ToString());
                xmlOut.WriteAttributeString("id", cameras[8].ID.ToString());
                xmlOut.WriteAttributeString("name", cameras[8].Name);
                xmlOut.WriteAttributeString("videoSource", cameras[8].VideoSource);
                xmlOut.WriteAttributeString("chanel", cameras[8].Chanel.ToString());
                xmlOut.WriteAttributeString("streamIndex", cameras[8].StreamIndex.ToString());
                xmlOut.WriteAttributeString("login", cameras[8].Login);
                xmlOut.WriteAttributeString("password", cameras[8].Password);
                xmlOut.WriteAttributeString("cameraType", cameras[8].CameraType.ToString());
                xmlOut.WriteAttributeString("streamType", cameras[8].StreamType.ToString());
                xmlOut.WriteAttributeString("protocolType", cameras[8].ProtocolType.ToString());
                xmlOut.WriteAttributeString("resolution", cameras[8].Resolution);
                xmlOut.WriteAttributeString("quality", cameras[8].Quality);
                xmlOut.WriteAttributeString("frameRate", cameras[8].FrameRate.ToString());
                xmlOut.WriteAttributeString("enableDualStream", cameras[8].EnableDualStream.ToString());
                xmlOut.WriteAttributeString("streamType2", cameras[8].StreamType2.ToString());

                xmlOut.WriteAttributeString("flipX", cameras[8].FlipX.ToString());
                xmlOut.WriteAttributeString("flipY", cameras[8].FlipY.ToString());
                xmlOut.WriteAttributeString("rotare90", cameras[8].Rotare90.ToString());
                xmlOut.WriteAttributeString("textOverlay", cameras[8].TextOverlay.ToString());
                xmlOut.WriteAttributeString("textOverlayColor", cameras[8].TextOverlayColor.Name);
                xmlOut.WriteAttributeString("textOverlayLocation", ((int)cameras[8].TextOverlayLocation).ToString());
                xmlOut.WriteAttributeString("textOverlaySize", cameras[8].TextOverlaySize.ToString());
                xmlOut.WriteAttributeString("showOverlayFrameRate", cameras[8].ShowOverlayFrameRate.ToString());
                xmlOut.WriteAttributeString("displayRate", cameras[8].DisplayRate.ToString());
                xmlOut.WriteAttributeString("displayStream", cameras[8].DisplayStream.ToString());

                xmlOut.WriteAttributeString("enableMotionDetection", cameras[8].EnableMotionDetection.ToString());
                xmlOut.WriteAttributeString("motionDetectionInterval", cameras[8].MotionDetectionInterval.ToString());
                xmlOut.WriteAttributeString("motionAlarmLevel", cameras[8].MotionAlarmLevel.ToString());
                xmlOut.WriteAttributeString("motionRegions", cameras[8].MotionRegions.ToString());
                xmlOut.WriteAttributeString("displayMotionRegion", cameras[8].DisplayMotionRegion.ToString());

                xmlOut.WriteAttributeString("usingDeinterlaceFilter", cameras[8].UsingDeinterlaceFilter.ToString());
                xmlOut.WriteAttributeString("deinterlaceFilterName", cameras[8].DeinterlaceFilterName.ToString());
                xmlOut.WriteAttributeString("usingPlugins", cameras[8].UsingPlugins.ToString());
                xmlOut.WriteAttributeString("description", cameras[8].Description);

                xmlOut.WriteAttributeString("motionPolygonPointString", cameras[8].MotionPolygonPointString.ToString());
                xmlOut.WriteAttributeString("motionPolygonColor", cameras[8].MotionPolygonColor.Name);
                xmlOut.WriteAttributeString("displayMotionPolygon", cameras[8].DisplayMotionPolygon.ToString());

                xmlOut.WriteAttributeString("lprRegions", cameras[8].LPRRegions.ToString());
                xmlOut.WriteAttributeString("lprRegionColor", cameras[8].LPRRegionColor.Name);
                xmlOut.WriteAttributeString("displayLPRRegion", cameras[8].DisplayLPRRegion.ToString());

                xmlOut.WriteAttributeString("recognitionRegions", cameras[8].RecognitionRegions.ToString());
                xmlOut.WriteAttributeString("recognitionRegionColor", cameras[8].RecognitionRegionColor.Name);
                xmlOut.WriteAttributeString("displayRecognitionRegion", cameras[8].DisplayRecognitionRegion.ToString());

                xmlOut.WriteAttributeString("minPlateWidth", cameras[8].MinPlateWidth.ToString());
                xmlOut.WriteAttributeString("minPlateHeight", cameras[8].MinPlateHeight.ToString());
                xmlOut.WriteAttributeString("maxPlateWidth", cameras[8].MaxPlateWidth.ToString());
                xmlOut.WriteAttributeString("maxPlateHeight", cameras[8].MaxPlateHeight.ToString());

                xmlOut.WriteAttributeString("minFaceWidth", cameras[8].MinFaceWidth.ToString());
                xmlOut.WriteAttributeString("minFaceHeight", cameras[8].MinFaceHeight.ToString());
                xmlOut.WriteAttributeString("maxFaceWidth", cameras[8].MaxFaceWidth.ToString());
                xmlOut.WriteAttributeString("maxFaceHeight", cameras[8].MaxFaceHeight.ToString());

                xmlOut.WriteAttributeString("minConfidenceDay", cameras[8].MinConfidenceDay.ToString());
                xmlOut.WriteAttributeString("minConfidenceNight", cameras[8].MinConfidenceNight.ToString());

                xmlOut.WriteAttributeString("gateID", cameras[8].GateID.ToString());
                xmlOut.WriteAttributeString("laneID", cameras[8].LaneID.ToString());
                xmlOut.WriteAttributeString("laneDirection", cameras[8].LaneDirection.ToString());
                xmlOut.WriteAttributeString("laneLocation", cameras[8].LaneLocation.ToString());
                xmlOut.WriteAttributeString("laneDescription", cameras[8].LaneDescription.ToString());
                xmlOut.WriteAttributeString("gps", cameras[8].GPS.ToString());
                xmlOut.WriteAttributeString("captureMode", cameras[8].CaptureMode.ToString());
                xmlOut.WriteAttributeString("captureInterval", cameras[8].CaptureInterval.ToString());

                xmlOut.WriteAttributeString("ioDevice", cameras[8].IODevice.ToString());
                xmlOut.WriteAttributeString("output", cameras[8].Output.ToString());
                xmlOut.WriteAttributeString("tgtd", cameras[8].TGTD.ToString());

                xmlOut.WriteAttributeString("input", cameras[8].Input.ToString());
                xmlOut.WriteAttributeString("tgcx", cameras[8].TGCX.ToString());
                xmlOut.WriteAttributeString("tgn", cameras[8].TGN.ToString());

                xmlOut.WriteAttributeString("enableExternalANPRServer", cameras[8].EnableExternalANPRServer.ToString());
                xmlOut.WriteAttributeString("externalANPRServerIP", cameras[8].ExternalANPRServerIP.ToString());
                xmlOut.WriteAttributeString("externalANPRServerPort", cameras[8].ExternalANPRServerPort.ToString());

                xmlOut.WriteAttributeString("reportServerIP", cameras[8].ReportServerIP.ToString());
                xmlOut.WriteAttributeString("reportServerPort", cameras[8].ReportServerPort.ToString());
                xmlOut.WriteAttributeString("reportServerPath", cameras[8].ReportServerPath.ToString());

                xmlOut.WriteAttributeString("videoPath", cameras[8].VideoPath);
                xmlOut.WriteAttributeString("videoPath2", cameras[8].VideoPath2);

                xmlOut.WriteEndElement();
                #endregion

                #region Camera10 node
                xmlOut.WriteStartElement("Camera10");
                xmlOut.WriteAttributeString("enable", cameras[9].Enable.ToString());
                xmlOut.WriteAttributeString("id", cameras[9].ID.ToString());
                xmlOut.WriteAttributeString("name", cameras[9].Name);
                xmlOut.WriteAttributeString("videoSource", cameras[9].VideoSource);
                xmlOut.WriteAttributeString("chanel", cameras[9].Chanel.ToString());
                xmlOut.WriteAttributeString("streamIndex", cameras[9].StreamIndex.ToString());
                xmlOut.WriteAttributeString("login", cameras[9].Login);
                xmlOut.WriteAttributeString("password", cameras[9].Password);
                xmlOut.WriteAttributeString("cameraType", cameras[9].CameraType.ToString());
                xmlOut.WriteAttributeString("streamType", cameras[9].StreamType.ToString());
                xmlOut.WriteAttributeString("protocolType", cameras[9].ProtocolType.ToString());
                xmlOut.WriteAttributeString("resolution", cameras[9].Resolution);
                xmlOut.WriteAttributeString("quality", cameras[9].Quality);
                xmlOut.WriteAttributeString("frameRate", cameras[9].FrameRate.ToString());
                xmlOut.WriteAttributeString("enableDualStream", cameras[9].EnableDualStream.ToString());
                xmlOut.WriteAttributeString("streamType2", cameras[9].StreamType2.ToString());

                xmlOut.WriteAttributeString("flipX", cameras[9].FlipX.ToString());
                xmlOut.WriteAttributeString("flipY", cameras[9].FlipY.ToString());
                xmlOut.WriteAttributeString("rotare90", cameras[9].Rotare90.ToString());
                xmlOut.WriteAttributeString("textOverlay", cameras[9].TextOverlay.ToString());
                xmlOut.WriteAttributeString("textOverlayColor", cameras[9].TextOverlayColor.Name);
                xmlOut.WriteAttributeString("textOverlayLocation", ((int)cameras[9].TextOverlayLocation).ToString());
                xmlOut.WriteAttributeString("textOverlaySize", cameras[9].TextOverlaySize.ToString());
                xmlOut.WriteAttributeString("showOverlayFrameRate", cameras[9].ShowOverlayFrameRate.ToString());
                xmlOut.WriteAttributeString("displayRate", cameras[9].DisplayRate.ToString());
                xmlOut.WriteAttributeString("displayStream", cameras[9].DisplayStream.ToString());

                xmlOut.WriteAttributeString("enableMotionDetection", cameras[9].EnableMotionDetection.ToString());
                xmlOut.WriteAttributeString("motionDetectionInterval", cameras[9].MotionDetectionInterval.ToString());
                xmlOut.WriteAttributeString("motionAlarmLevel", cameras[9].MotionAlarmLevel.ToString());
                xmlOut.WriteAttributeString("motionRegions", cameras[9].MotionRegions.ToString());
                xmlOut.WriteAttributeString("displayMotionRegion", cameras[9].DisplayMotionRegion.ToString());

                xmlOut.WriteAttributeString("usingDeinterlaceFilter", cameras[9].UsingDeinterlaceFilter.ToString());
                xmlOut.WriteAttributeString("deinterlaceFilterName", cameras[9].DeinterlaceFilterName.ToString());
                xmlOut.WriteAttributeString("usingPlugins", cameras[9].UsingPlugins.ToString());
                xmlOut.WriteAttributeString("description", cameras[9].Description);

                xmlOut.WriteAttributeString("motionPolygonPointString", cameras[9].MotionPolygonPointString.ToString());
                xmlOut.WriteAttributeString("motionPolygonColor", cameras[9].MotionPolygonColor.Name);
                xmlOut.WriteAttributeString("displayMotionPolygon", cameras[9].DisplayMotionPolygon.ToString());

                xmlOut.WriteAttributeString("lprRegions", cameras[9].LPRRegions.ToString());
                xmlOut.WriteAttributeString("lprRegionColor", cameras[9].LPRRegionColor.Name);
                xmlOut.WriteAttributeString("displayLPRRegion", cameras[9].DisplayLPRRegion.ToString());

                xmlOut.WriteAttributeString("recognitionRegions", cameras[9].RecognitionRegions.ToString());
                xmlOut.WriteAttributeString("recognitionRegionColor", cameras[9].RecognitionRegionColor.Name);
                xmlOut.WriteAttributeString("displayRecognitionRegion", cameras[9].DisplayRecognitionRegion.ToString());

                xmlOut.WriteAttributeString("minPlateWidth", cameras[9].MinPlateWidth.ToString());
                xmlOut.WriteAttributeString("minPlateHeight", cameras[9].MinPlateHeight.ToString());
                xmlOut.WriteAttributeString("maxPlateWidth", cameras[9].MaxPlateWidth.ToString());
                xmlOut.WriteAttributeString("maxPlateHeight", cameras[9].MaxPlateHeight.ToString());

                xmlOut.WriteAttributeString("minFaceWidth", cameras[9].MinFaceWidth.ToString());
                xmlOut.WriteAttributeString("minFaceHeight", cameras[9].MinFaceHeight.ToString());
                xmlOut.WriteAttributeString("maxFaceWidth", cameras[9].MaxFaceWidth.ToString());
                xmlOut.WriteAttributeString("maxFaceHeight", cameras[9].MaxFaceHeight.ToString());

                xmlOut.WriteAttributeString("minConfidenceDay", cameras[9].MinConfidenceDay.ToString());
                xmlOut.WriteAttributeString("minConfidenceNight", cameras[9].MinConfidenceNight.ToString());

                xmlOut.WriteAttributeString("gateID", cameras[9].GateID.ToString());
                xmlOut.WriteAttributeString("laneID", cameras[9].LaneID.ToString());
                xmlOut.WriteAttributeString("laneDirection", cameras[9].LaneDirection.ToString());
                xmlOut.WriteAttributeString("laneLocation", cameras[9].LaneLocation.ToString());
                xmlOut.WriteAttributeString("laneDescription", cameras[9].LaneDescription.ToString());
                xmlOut.WriteAttributeString("gps", cameras[9].GPS.ToString());
                xmlOut.WriteAttributeString("captureMode", cameras[9].CaptureMode.ToString());
                xmlOut.WriteAttributeString("captureInterval", cameras[9].CaptureInterval.ToString());

                xmlOut.WriteAttributeString("ioDevice", cameras[9].IODevice.ToString());
                xmlOut.WriteAttributeString("output", cameras[9].Output.ToString());
                xmlOut.WriteAttributeString("tgtd", cameras[9].TGTD.ToString());

                xmlOut.WriteAttributeString("input", cameras[9].Input.ToString());
                xmlOut.WriteAttributeString("tgcx", cameras[9].TGCX.ToString());
                xmlOut.WriteAttributeString("tgn", cameras[9].TGN.ToString());

                xmlOut.WriteAttributeString("enableExternalANPRServer", cameras[9].EnableExternalANPRServer.ToString());
                xmlOut.WriteAttributeString("externalANPRServerIP", cameras[9].ExternalANPRServerIP.ToString());
                xmlOut.WriteAttributeString("externalANPRServerPort", cameras[9].ExternalANPRServerPort.ToString());

                xmlOut.WriteAttributeString("reportServerIP", cameras[9].ReportServerIP.ToString());
                xmlOut.WriteAttributeString("reportServerPort", cameras[9].ReportServerPort.ToString());
                xmlOut.WriteAttributeString("reportServerPath", cameras[9].ReportServerPath.ToString());

                xmlOut.WriteAttributeString("videoPath", cameras[9].VideoPath);
                xmlOut.WriteAttributeString("videoPath2", cameras[9].VideoPath2);

                xmlOut.WriteEndElement();
                #endregion

                #region io device1
                xmlOut.WriteStartElement("IODevice1");
                xmlOut.WriteAttributeString("enable", ioDevices[0].Enable.ToString());
                xmlOut.WriteAttributeString("id", ioDevices[0].ID.ToString());
                xmlOut.WriteAttributeString("name", ioDevices[0].Name);
                xmlOut.WriteAttributeString("deviceID", ioDevices[0].DeviceID.ToString());
                xmlOut.WriteAttributeString("deviceType", ioDevices[0].DeviceType.ToString());
                xmlOut.WriteAttributeString("deviceModel", ioDevices[0].DeviceModel.ToString());
                xmlOut.WriteAttributeString("commType", ioDevices[0].CommType.ToString());
                xmlOut.WriteAttributeString("comPort", ioDevices[0].ComPort);
                xmlOut.WriteAttributeString("baudRate", ioDevices[0].BaudRate.ToString());
                xmlOut.WriteAttributeString("ioNormalState", ioDevices[0].NormalState.ToString());
                xmlOut.WriteAttributeString("description", ioDevices[0].Description);
                xmlOut.WriteEndElement();
                #endregion

                #region io device2
                xmlOut.WriteStartElement("IODevice2");
                xmlOut.WriteAttributeString("enable", ioDevices[1].Enable.ToString());
                xmlOut.WriteAttributeString("id", ioDevices[1].ID.ToString());
                xmlOut.WriteAttributeString("name", ioDevices[1].Name);
                xmlOut.WriteAttributeString("deviceID", ioDevices[1].DeviceID.ToString());
                xmlOut.WriteAttributeString("deviceType", ioDevices[1].DeviceType.ToString());
                xmlOut.WriteAttributeString("deviceModel", ioDevices[1].DeviceModel.ToString());
                xmlOut.WriteAttributeString("commType", ioDevices[1].CommType.ToString());
                xmlOut.WriteAttributeString("comPort", ioDevices[1].ComPort);
                xmlOut.WriteAttributeString("baudRate", ioDevices[1].BaudRate.ToString());
                xmlOut.WriteAttributeString("ioNormalState", ioDevices[1].NormalState.ToString());
                xmlOut.WriteAttributeString("description", ioDevices[1].Description);
                xmlOut.WriteEndElement();
                #endregion

                #region io device3
                xmlOut.WriteStartElement("IODevice3");
                xmlOut.WriteAttributeString("enable", ioDevices[2].Enable.ToString());
                xmlOut.WriteAttributeString("id", ioDevices[2].ID.ToString());
                xmlOut.WriteAttributeString("name", ioDevices[2].Name);
                xmlOut.WriteAttributeString("deviceID", ioDevices[2].DeviceID.ToString());
                xmlOut.WriteAttributeString("deviceType", ioDevices[2].DeviceType.ToString());
                xmlOut.WriteAttributeString("deviceModel", ioDevices[2].DeviceModel.ToString());
                xmlOut.WriteAttributeString("commType", ioDevices[2].CommType.ToString());
                xmlOut.WriteAttributeString("comPort", ioDevices[2].ComPort);
                xmlOut.WriteAttributeString("baudRate", ioDevices[2].BaudRate.ToString());
                xmlOut.WriteAttributeString("ioNormalState", ioDevices[2].NormalState.ToString());
                xmlOut.WriteAttributeString("description", ioDevices[2].Description);
                xmlOut.WriteEndElement();
                #endregion

                #region io device4
                xmlOut.WriteStartElement("IODevice4");
                xmlOut.WriteAttributeString("enable", ioDevices[3].Enable.ToString());
                xmlOut.WriteAttributeString("id", ioDevices[3].ID.ToString());
                xmlOut.WriteAttributeString("name", ioDevices[3].Name);
                xmlOut.WriteAttributeString("deviceID", ioDevices[3].DeviceID.ToString());
                xmlOut.WriteAttributeString("deviceType", ioDevices[3].DeviceType.ToString());
                xmlOut.WriteAttributeString("deviceModel", ioDevices[3].DeviceModel.ToString());
                xmlOut.WriteAttributeString("commType", ioDevices[3].CommType.ToString());
                xmlOut.WriteAttributeString("comPort", ioDevices[3].ComPort);
                xmlOut.WriteAttributeString("baudRate", ioDevices[3].BaudRate.ToString());
                xmlOut.WriteAttributeString("ioNormalState", ioDevices[3].NormalState.ToString());
                xmlOut.WriteAttributeString("description", ioDevices[3].Description);
                xmlOut.WriteEndElement();
                #endregion

                #region io device5
                xmlOut.WriteStartElement("IODevice5");
                xmlOut.WriteAttributeString("enable", ioDevices[4].Enable.ToString());
                xmlOut.WriteAttributeString("id", ioDevices[4].ID.ToString());
                xmlOut.WriteAttributeString("name", ioDevices[4].Name);
                xmlOut.WriteAttributeString("deviceID", ioDevices[4].DeviceID.ToString());
                xmlOut.WriteAttributeString("deviceType", ioDevices[4].DeviceType.ToString());
                xmlOut.WriteAttributeString("deviceModel", ioDevices[4].DeviceModel.ToString());
                xmlOut.WriteAttributeString("commType", ioDevices[4].CommType.ToString());
                xmlOut.WriteAttributeString("comPort", ioDevices[4].ComPort);
                xmlOut.WriteAttributeString("baudRate", ioDevices[4].BaudRate.ToString());
                xmlOut.WriteAttributeString("ioNormalState", ioDevices[4].NormalState.ToString());
                xmlOut.WriteAttributeString("description", ioDevices[4].Description);
                xmlOut.WriteEndElement();
                #endregion

                #region io device6
                xmlOut.WriteStartElement("IODevice6");
                xmlOut.WriteAttributeString("enable", ioDevices[5].Enable.ToString());
                xmlOut.WriteAttributeString("id", ioDevices[5].ID.ToString());
                xmlOut.WriteAttributeString("name", ioDevices[5].Name);
                xmlOut.WriteAttributeString("deviceID", ioDevices[5].DeviceID.ToString());
                xmlOut.WriteAttributeString("deviceType", ioDevices[5].DeviceType.ToString());
                xmlOut.WriteAttributeString("deviceModel", ioDevices[5].DeviceModel.ToString());
                xmlOut.WriteAttributeString("commType", ioDevices[5].CommType.ToString());
                xmlOut.WriteAttributeString("comPort", ioDevices[5].ComPort);
                xmlOut.WriteAttributeString("baudRate", ioDevices[5].BaudRate.ToString());
                xmlOut.WriteAttributeString("ioNormalState", ioDevices[5].NormalState.ToString());
                xmlOut.WriteAttributeString("description", ioDevices[5].Description);
                xmlOut.WriteEndElement();
                #endregion

                #region io device7
                xmlOut.WriteStartElement("IODevice7");
                xmlOut.WriteAttributeString("enable", ioDevices[6].Enable.ToString());
                xmlOut.WriteAttributeString("id", ioDevices[6].ID.ToString());
                xmlOut.WriteAttributeString("name", ioDevices[6].Name);
                xmlOut.WriteAttributeString("deviceID", ioDevices[6].DeviceID.ToString());
                xmlOut.WriteAttributeString("deviceType", ioDevices[6].DeviceType.ToString());
                xmlOut.WriteAttributeString("deviceModel", ioDevices[6].DeviceModel.ToString());
                xmlOut.WriteAttributeString("commType", ioDevices[6].CommType.ToString());
                xmlOut.WriteAttributeString("comPort", ioDevices[6].ComPort);
                xmlOut.WriteAttributeString("baudRate", ioDevices[6].BaudRate.ToString());
                xmlOut.WriteAttributeString("ioNormalState", ioDevices[6].NormalState.ToString());
                xmlOut.WriteAttributeString("description", ioDevices[6].Description);
                xmlOut.WriteEndElement();
                #endregion

                #region io device8
                xmlOut.WriteStartElement("IODevice8");
                xmlOut.WriteAttributeString("enable", ioDevices[7].Enable.ToString());
                xmlOut.WriteAttributeString("id", ioDevices[7].ID.ToString());
                xmlOut.WriteAttributeString("name", ioDevices[7].Name);
                xmlOut.WriteAttributeString("deviceID", ioDevices[7].DeviceID.ToString());
                xmlOut.WriteAttributeString("deviceType", ioDevices[7].DeviceType.ToString());
                xmlOut.WriteAttributeString("deviceModel", ioDevices[7].DeviceModel.ToString());
                xmlOut.WriteAttributeString("commType", ioDevices[7].CommType.ToString());
                xmlOut.WriteAttributeString("comPort", ioDevices[7].ComPort);
                xmlOut.WriteAttributeString("baudRate", ioDevices[7].BaudRate.ToString());
                xmlOut.WriteAttributeString("ioNormalState", ioDevices[7].NormalState.ToString());
                xmlOut.WriteAttributeString("description", ioDevices[7].Description);
                xmlOut.WriteEndElement();
                #endregion

                #region io device9
                xmlOut.WriteStartElement("IODevice9");
                xmlOut.WriteAttributeString("enable", ioDevices[8].Enable.ToString());
                xmlOut.WriteAttributeString("id", ioDevices[8].ID.ToString());
                xmlOut.WriteAttributeString("name", ioDevices[8].Name);
                xmlOut.WriteAttributeString("deviceID", ioDevices[8].DeviceID.ToString());
                xmlOut.WriteAttributeString("deviceType", ioDevices[8].DeviceType.ToString());
                xmlOut.WriteAttributeString("deviceModel", ioDevices[8].DeviceModel.ToString());
                xmlOut.WriteAttributeString("commType", ioDevices[8].CommType.ToString());
                xmlOut.WriteAttributeString("comPort", ioDevices[8].ComPort);
                xmlOut.WriteAttributeString("baudRate", ioDevices[8].BaudRate.ToString());
                xmlOut.WriteAttributeString("ioNormalState", ioDevices[8].NormalState.ToString());
                xmlOut.WriteAttributeString("description", ioDevices[8].Description);
                xmlOut.WriteEndElement();
                #endregion

                #region io device10
                xmlOut.WriteStartElement("IODevice10");
                xmlOut.WriteAttributeString("enable", ioDevices[9].Enable.ToString());
                xmlOut.WriteAttributeString("id", ioDevices[9].ID.ToString());
                xmlOut.WriteAttributeString("name", ioDevices[9].Name);
                xmlOut.WriteAttributeString("deviceID", ioDevices[9].DeviceID.ToString());
                xmlOut.WriteAttributeString("deviceType", ioDevices[9].DeviceType.ToString());
                xmlOut.WriteAttributeString("deviceModel", ioDevices[9].DeviceModel.ToString());
                xmlOut.WriteAttributeString("commType", ioDevices[9].CommType.ToString());
                xmlOut.WriteAttributeString("comPort", ioDevices[9].ComPort);
                xmlOut.WriteAttributeString("baudRate", ioDevices[9].BaudRate.ToString());
                xmlOut.WriteAttributeString("ioNormalState", ioDevices[9].NormalState.ToString());
                xmlOut.WriteAttributeString("description", ioDevices[9].Description);
                xmlOut.WriteEndElement();
                #endregion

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

                    // Tuy chon canh bao
                    hienThiPopup = Convert.ToBoolean(xmlIn.GetAttribute("hienThiPopup"));
                    phatAmThanh = Convert.ToBoolean(xmlIn.GetAttribute("phatAmThanh"));
                    isCanhBaoFormat = Convert.ToBoolean(xmlIn.GetAttribute("isCanhBaoFormat"));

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

                }
                // catch any exceptions
                catch (Exception ex)
                {
                    //MessageBox.Show("Error while reading config file: " + ex.ToString());
                    logger.Error(ex.ToString());
                    Application.Restart();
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

                // Tuy chon canh bao
                xmlOut.WriteAttributeString("hienThiPopup", hienThiPopup.ToString());
                xmlOut.WriteAttributeString("phatAmThanh", phatAmThanh.ToString());
                xmlOut.WriteAttributeString("isCanhBaoFormat", isCanhBaoFormat.ToString());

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
                DataTable dt = MainForm.configs.databaseConnection.GetTable("select * from tbl_options where ID = 0");
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dtr = dt.Rows[0];            
                    soBanGhiPhanTrang = Convert.ToInt32(dtr["page_record_count"].ToString());
                    soKhuonMatPhanTrang = Convert.ToInt32(dtr["page_face_count"].ToString());
                    string list_SQL = dtr["departments_json"].ToString();
                    dsPhongBan = JsonConvert.DeserializeObject<List<string>>(list_SQL);
                    list_SQL = dtr["positions_json"].ToString();
                    dsChucVu = JsonConvert.DeserializeObject<List<string>>(list_SQL);
                    list_SQL = dtr["groups_json"].ToString();
                    dsNhom = JsonConvert.DeserializeObject<List<string>>(list_SQL);
                    list_SQL = dtr["locations_json"].ToString();
                    dsDiaDiem = JsonConvert.DeserializeObject<List<string>>(list_SQL);

                    list_SQL = dtr["alert_handling_notes_json"].ToString();
                    dsGhiChuXuLyCanhBao = JsonConvert.DeserializeObject<List<string>>(list_SQL);

                    thongTinMQTTServer = JsonConvert.DeserializeObject<MQTTCauHinh>(dtr["mqtt_server_json"].ToString());

                    gioiHanLicenseCam = Convert.ToInt32(dtr["camera_license_limit"].ToString());
             
                    minChieuRongKMPhatHien = Convert.ToInt32(dtr["min_face_detect_width"].ToString());
                    maxChieuRongKMPhatHien = Convert.ToInt32(dtr["max_face_detect_width"].ToString());
          
                    isKhoaAdamKhiKhongCoSuKien = Convert.ToBoolean(dtr["is_lock_adam_when_no_event"].ToString());
                    isLuuFileAnhTruocKhiNhanDang = Convert.ToBoolean(dtr["is_save_image_before_recognition"].ToString());

                    //string result_XaBon = JsonConvert.SerializeObject(nguongConfidenceEmotion, Newtonsoft.Json.Formatting.Indented);
                    //MessageBox.Show(result_XaBon);
                    string gioiHanEmotion = dtr["emotion_confidence_threshold_json"].ToString();
                    if (gioiHanEmotion != "")
                        nguongConfidenceEmotion = JsonConvert.DeserializeObject<NguongConfidenceEmotion>(gioiHanEmotion);
                                             
                    tgGomNhom = Convert.ToInt32(dtr["group_merge_seconds"].ToString());
                    isLuuKMKhongCoDacTrung = Convert.ToBoolean(dtr["is_save_face_without_feature"].ToString());

                    nguongScoreThapNhat = Convert.ToDouble(dtr["min_score_threshold"].ToString());
                    nguongScoreCaoNhat = Convert.ToDouble(dtr["max_score_threshold"].ToString());
                    nguongChonTrackbarDoiChieu = Convert.ToInt32(dtr["match_trackbar_threshold"].ToString());
                    nguongChonTrackbarDoiChieu2 = Convert.ToInt32(dtr["match_trackbar_threshold2"].ToString());

                    ghKetQuaTrongElasticSearch = Convert.ToInt32(dtr["elasticsearch_result_limit"].ToString());
                    soThangLuuDuLieuFaceSearch = Convert.ToInt32(dtr["face_search_retention_months"].ToString());
                    isGomNhomDoiChieuGiong = Convert.ToBoolean(dtr["is_group_similar_match"].ToString());
                    isGomNhomDoiChieuKhac = Convert.ToBoolean(dtr["is_group_different_match"].ToString());
                    diemGHGomNhomDoiChieuKhac = Convert.ToDouble(dtr["different_match_group_score_limit"].ToString());
                    isTuoiGioiTinh = Convert.ToBoolean(dtr["is_age_gender"].ToString());
                    isFaceEmotion = Convert.ToBoolean(dtr["is_emotion"].ToString());
                    isFaceKhauTrangKinhRau = Convert.ToBoolean(dtr["is_mask_glasses_beard"].ToString());
         
                    isHienKemAnhDangKy = Convert.ToBoolean(dtr["is_show_registered_image"].ToString());
                    isDatNguongRiengChoMatRoNet = Convert.ToBoolean(dtr["is_separate_threshold_for_clear_face"].ToString());
                    doRongKMNguong2 = Convert.ToInt32(dtr["face_width_threshold2"].ToString());
                    thoiGianHienCanhBaoPopup = Convert.ToInt32(dtr["alert_countdown_seconds"].ToString());

                    postRestService = Convert.ToInt32(dtr["post_rest_service"].ToString());
                    gioiHanSoHangDoiGuiDenAi = Convert.ToInt32(dtr["extra_recognition_face_count"].ToString());
                    gioiHanTongThoiGianNhanDang = Convert.ToInt32(dtr["lock_recognition_after_open_seconds"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while get information from tbl_options: " + ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                if (!ExecuteCommand("update tbl_options set " +
                    "page_record_count = " + soBanGhiPhanTrang + ", " +
                    "page_face_count = " + soKhuonMatPhanTrang + " , " +
                    "departments_json = '" + luuDSPhongBan + "', " +
                    "positions_json = '" + luuDSChucVu + "', " +
                    "groups_json = '" + luuDSNhom + "', " +
                    "locations_json = '" + luuDSDiaDiem + "', " +
                    "min_face_detect_width = " + minChieuRongKMPhatHien + ", " +
                    "max_face_detect_width = " + maxChieuRongKMPhatHien + ", " +
                    "group_merge_seconds = " + tgGomNhom + ", " +
                    "is_save_face_without_feature = '" + isLuuKMKhongCoDacTrung + "', " +
                    "min_score_threshold = " + nguongScoreThapNhat + ", " +
                    "max_score_threshold = " + nguongScoreCaoNhat + ", " +
                    "elasticsearch_result_limit = " + ghKetQuaTrongElasticSearch + ", " +
                    "face_search_retention_months = " + soThangLuuDuLieuFaceSearch + ", " +
                    "match_trackbar_threshold = " + nguongChonTrackbarDoiChieu + ", " +
                    "match_trackbar_threshold2 = " + nguongChonTrackbarDoiChieu2 + ", " +
                    "is_group_similar_match = '" + isGomNhomDoiChieuGiong + "', " +
                    "is_group_different_match = '" + isGomNhomDoiChieuKhac + "', " +
                    "different_match_group_score_limit = " + diemGHGomNhomDoiChieuKhac + ", " +
                    "is_age_gender = '" + isTuoiGioiTinh + "', " +
                    "is_show_registered_image = '" + isHienKemAnhDangKy + "', " +
                    "is_separate_threshold_for_clear_face = '" + isDatNguongRiengChoMatRoNet + "', " +
                    "face_width_threshold2 = " + doRongKMNguong2 + ", " +
                    "mqtt_server_json = '" + ttMQTTServer + "', " +
                    "alert_countdown_seconds = " + thoiGianHienCanhBaoPopup + ", " +         
                    "is_emotion = '" + isFaceEmotion + "', " +
                    "extra_recognition_face_count = '" + gioiHanSoHangDoiGuiDenAi + "', " +
                    "lock_recognition_after_open_seconds = '" + gioiHanTongThoiGianNhanDang + "', " +                    
                    "is_mask_glasses_beard = '" + isFaceKhauTrangKinhRau + "' where ID = 0"))
                {
                    MessageBox.Show("Có lỗi lưu dữ liệu");
                }

            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }

        public void UpdateCapNhapThongTin()
        {
            try
            {
                if (!ExecuteCommand("update tbl_options set updated_at = '" + GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', camera_updated_at = '" + GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "' where ID = 0"))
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
                if (!ExecuteCommand("update tbl_options set camera_updated_at = '" + GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "' where ID = 0"))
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
                DataTable dt = MainForm.configs.databaseConnection.GetTable("select * from tbl_company_infos where ID = 0");
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dtr = dt.Rows[0];

                    // read setting
                    companyName = SilverSea.Registration.CryptorEngine.Decrypt(dtr["company_name"].ToString(), true);
                    companyAddress = SilverSea.Registration.CryptorEngine.Decrypt(dtr["company_address"].ToString(), true);
                    companyTel = dtr["company_tel"].ToString();
                    companyWebsite = SilverSea.Registration.CryptorEngine.Decrypt(dtr["website"].ToString(), true);
                    if (dtr["logo_company_image"] != DBNull.Value)
                    {
                        logoCompanyImage = byteArrayToImage((byte[])dtr["logo_company_image"]);
                    }
                    else
                        logoCompanyImage = null;

                    companyNameReport = SilverSea.Registration.CryptorEngine.Decrypt(dtr["company_name_report"].ToString(), true);
                    companyAddressReport = SilverSea.Registration.CryptorEngine.Decrypt(dtr["company_address_report"].ToString(), true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while get information from tbl_company_infos: " + ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            if (ExecuteCommand("update tbl_company_infos set company_name = '" + companyName1 + "', company_address = '" + companyAddress1 + "', company_tel = '" + tel + "', website = '" + website1 + "', logo_company_image = @LogoCompanyByte, company_name_report = '" + companyNameReport1 + "', company_address_report = '" + companyAddressReport1 + "' where ID = 0 ", "LogoCompanyByte", logoCompanyByte))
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

                    ////giai ma username va password cua Database
                    //string key = CryptorEngine.key;
                    //CryptorEngine.key = "@#$Le Hong Thai$#@";
                    //databaseUserName = CryptorEngine.Decrypt(databaseUserName, true);
                    //databasePassword = CryptorEngine.Decrypt(databasePassword, true);
                    //CryptorEngine.key = key;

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

        public static bool CheckDatabaseConnection()
        {
            bool ret = false;

            // Nếu CSDL PostgreSQL nằm trên máy này thì bật dịch vụ postgresql* đang dừng
            string host = databaseServerName.Split(':')[0].Trim().ToLower();
            if (host == "localhost" || host == "127.0.0.1" || host == "." || host == "::1")
            {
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
                    logger.Error(ex.ToString());
                }
            }

            // database connection
            IPgConnection connection = new PgConnection();
            connection.ServerName = databaseServerName;
            connection.DatabaseName = databaseName;
            connection.UserName = databaseUserName;
            connection.Password = databasePassword;
            connection.ThrowOnError = false;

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

        #region RBAC (tbl_users, tbl_roles, tbl_permissions, tbl_role_permissions, tbl_user_roles)
        // Nhóm người dùng (NhomUser) = vai trò (tbl_roles). Người dùng có đúng 1 vai trò:
        //  - dùng chung vai trò nhóm (code legacy_x / role_x), hoặc
        //  - vai trò riêng code "user_<id>" (mô tả "group:<id nhóm>") khi quyền riêng khác quyền nhóm.
        // Các trường quyền kiểu cũ trong User/NhomUser (QuanLyNhanVien = "Xem=True;Them=True;..." ...)
        // vẫn được giữ để các form không phải đổi; chúng được tính từ mã quyền ở tbl_permissions.

        static string SqlStr(string s)
        {
            return (s ?? "").Replace("'", "''");
        }

        // lấy 1 cờ trong chuỗi quyền kiểu cũ, ví dụ Flag("Xem=True;Sua=False", "Xem")
        static bool Flag(string legacy, string name)
        {
            return legacy != null && legacy.Contains(name + "=True");
        }

        static HashSet<string> PermissionCodes(bool quanLyNguoiDung, bool cauHinhHeThong, bool baoCaoLog, bool baoCaoThongKe, bool baoCaoWeb,
            string quanLyNhanVien, string bcSuKien, string bcAnhThumbnail, string bcDoiChieu)
        {
            var s = new HashSet<string>();
            if (quanLyNguoiDung) s.Add("user.manage");
            if (cauHinhHeThong) s.Add("system.manage");
            if (baoCaoLog) s.Add("log_report.view");
            if (baoCaoThongKe) s.Add("statistic_report.view");
            if (baoCaoWeb) s.Add("web_report.view");
            if (Flag(quanLyNhanVien, "Xem")) s.Add("employee.view");
            if (Flag(quanLyNhanVien, "Them")) s.Add("employee.create");
            if (Flag(quanLyNhanVien, "Sua")) s.Add("employee.update");
            if (Flag(quanLyNhanVien, "Xoa")) s.Add("employee.delete");
            foreach (var r in new[] { new[] { "event_report", bcSuKien }, new[] { "thumbnail_report", bcAnhThumbnail }, new[] { "match_report", bcDoiChieu } })
            {
                if (Flag(r[1], "Xem")) s.Add(r[0] + ".view");
                if (Flag(r[1], "Sua")) s.Add(r[0] + ".update");
                if (Flag(r[1], "Xoa")) s.Add(r[0] + ".delete");
            }
            return s;
        }

        static string EmployeeString(HashSet<string> p)
        {
            return "Xem=" + p.Contains("employee.view") + ";Them=" + p.Contains("employee.create") + ";Sua=" + p.Contains("employee.update") + ";Xoa=" + p.Contains("employee.delete");
        }

        static string ReportString(HashSet<string> p, string resource)
        {
            return "Xem=" + p.Contains(resource + ".view") + ";Sua=" + p.Contains(resource + ".update") + ";Xoa=" + p.Contains(resource + ".delete");
        }

        static HashSet<string> PermissionCodes(NhomUser n)
        {
            return PermissionCodes(n.QuanLyNguoiDung, n.CauHinhHeThong, n.BaoCaoLog, n.BaoCaoThongKe, n.BaoCaoWeb, n.QuanLyNhanVien, n.BCSuKien, n.BCAnhThumbnail, n.BCDoiChieu);
        }

        static HashSet<string> PermissionCodes(User u)
        {
            return PermissionCodes(u.QuanLyNguoiDung, u.CauHinhHeThong, u.BaoCaoLog, u.BaoCaoThongKe, u.BaoCaoWeb, u.QuanLyNhanVien, u.BCSuKien, u.BCAnhThumbnail, u.BCDoiChieu);
        }

        static HashSet<string> SplitPermissions(string csv)
        {
            return new HashSet<string>((csv ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
        }

        static void ApplyPermissions(NhomUser n, HashSet<string> p)
        {
            n.QuanLyNguoiDung = p.Contains("user.manage");
            n.CauHinhHeThong = p.Contains("system.manage");
            n.BaoCaoLog = p.Contains("log_report.view");
            n.BaoCaoThongKe = p.Contains("statistic_report.view");
            n.BaoCaoWeb = p.Contains("web_report.view");
            n.QuanLyNhanVien = EmployeeString(p);
            n.BCSuKien = ReportString(p, "event_report");
            n.BCAnhThumbnail = ReportString(p, "thumbnail_report");
            n.BCDoiChieu = ReportString(p, "match_report");
        }

        static void ApplyPermissions(User u, HashSet<string> p)
        {
            u.QuanLyNguoiDung = p.Contains("user.manage");
            u.CauHinhHeThong = p.Contains("system.manage");
            u.BaoCaoLog = p.Contains("log_report.view");
            u.BaoCaoThongKe = p.Contains("statistic_report.view");
            u.BaoCaoWeb = p.Contains("web_report.view");
            u.QuanLyNhanVien = EmployeeString(p);
            u.BCSuKien = ReportString(p, "event_report");
            u.BCAnhThumbnail = ReportString(p, "thumbnail_report");
            u.BCDoiChieu = ReportString(p, "match_report");
        }

        // ghi lại toàn bộ quyền của 1 vai trò
        void SaveRolePermissions(long roleId, HashSet<string> perms)
        {
            ExecuteCommand("delete from tbl_role_permissions where role_id = " + roleId);
            if (perms.Count > 0)
            {
                string list = string.Join(",", perms.Select(p => "'" + SqlStr(p) + "'"));
                ExecuteCommand("insert into tbl_role_permissions (role_id, permission_id) select " + roleId + ", id from tbl_permissions where code in (" + list + ")");
            }
        }

        // truy vấn người dùng kèm vai trò đang dùng: group_id = nhóm hiển thị trên UI, perms = mã quyền (phân tách bằng dấu phẩy)
        const string UserSelect =
            "select u.id, u.name, u.login, u.password_hash, u.description, g.role_id, g.group_id, g.perms " +
            "from tbl_users u left join lateral (" +
            "select r.id as role_id, " +
            "case when left(r.code, 5) = 'user_' then nullif(substring(r.description from 7), '')::int else r.id end as group_id, " +
            "coalesce((select string_agg(p.code, ',') from tbl_role_permissions rp join tbl_permissions p on p.id = rp.permission_id where rp.role_id = r.id), '') as perms " +
            "from tbl_user_roles ur join tbl_roles r on r.id = ur.role_id where ur.user_id = u.id order by ur.role_id limit 1) g on true ";

        #endregion

        #region nhom user

        public int nextNhomUserID = 0;
        public void LoadNhomUsers()
        {
            nhomUsers.Clear();
            try
            {
                // chỉ các vai trò nhóm (không lấy vai trò riêng của từng user: code user_*)
                DataTable dt = databaseConnection.GetTable(
                    "select r.id, r.name, r.description, " +
                    "coalesce((select string_agg(p.code, ',') from tbl_role_permissions rp join tbl_permissions p on p.id = rp.permission_id where rp.role_id = r.id), '') as perms " +
                    "from tbl_roles r where left(r.code, 5) <> 'user_' order by r.id");
                if (dt != null)
                {
                    foreach (DataRow dtr in dt.Rows)
                    {
                        NhomUser nhomUser = new NhomUser();
                        nhomUser.ID = Convert.ToInt32(dtr["id"].ToString());
                        nhomUser.TenNhom = dtr["name"].ToString();
                        nhomUser.GhiChu = dtr["description"].ToString();
                        ApplyPermissions(nhomUser, SplitPermissions(dtr["perms"].ToString()));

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
                DataTable dt = databaseConnection.GetTable("select name, description from tbl_roles where left(code, 5) <> 'user_' order by name");
                if (dt != null)
                {
                    int i = 1;
                    dataGridView.Rows.Add(i.ToString(), StaticPool.language != "en-US" ? "TẤT CẢ" : "ALL", "");
                    foreach (DataRow dtr in dt.Rows)
                    {
                        i++;
                        dataGridView.Rows.Add(i.ToString(), dtr["name"].ToString(), dtr["description"].ToString());

                        if (dtr["name"].ToString() == currentTenNhom)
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
                DataTable dt = databaseConnection.GetTable("select name from tbl_roles where left(code, 5) <> 'user_' order by name");
                if (dt != null)
                {
                    foreach (DataRow dtr in dt.Rows)
                    {
                        cbxTenNhom.Items.Add(dtr["name"].ToString());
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
                Int64 newId = 0;
                string code = "role_" + Guid.NewGuid().ToString("N").Substring(0, 8);
                if (ExecuteCommand("insert into tbl_roles (code, name, description) values ('" + code + "', '" + SqlStr(nhomUser.TenNhom) + "', '" + SqlStr(nhomUser.GhiChu) + "')", ref newId))
                {
                    SaveRolePermissions(newId, PermissionCodes(nhomUser));
                    nhomUser.ID = (int)newId;
                    nhomUsers.Add(nhomUser);
                    nextNhomUserID = nhomUser.ID + 1;

                    string mota = "Thêm nhóm tài khoản mới " + nhomUser.TenNhom;
                    ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + thisComputerIP + "', '" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', '" + SqlStr(MainForm.configs.currentUser.Login) + "', '" + SqlStr(MainForm.configs.currentUser.Name) + "', '" + SqlStr(mota) + "', '')");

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
            // tên/ghi chú lấy từ nhomUserNew, quyền lấy từ nhomUser (giữ đúng ngữ nghĩa cũ)
            if (ExecuteCommand("update tbl_roles set name = '" + SqlStr(nhomUserNew.TenNhom) + "', description = '" + SqlStr(nhomUserNew.GhiChu) + "' where id = " + nhomUser.ID + ""))
            {
                SaveRolePermissions(nhomUser.ID, PermissionCodes(nhomUser));
                nhomUser = nhomUserNew;
                string mota = "Sửa nhóm User " + nhomUser.TenNhom;
                ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + thisComputerIP + "', '" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', '" + SqlStr(MainForm.configs.currentUser.Login) + "', '" + SqlStr(MainForm.configs.currentUser.Name) + "', '" + SqlStr(mota) + "', '')");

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
                    if (ExecuteCommand("delete from tbl_roles where id = " + nhomUser.ID + ""))
                    {
                        nhomUsers.Remove(nhomUser);
                        string mota = "Xóa Nhóm user " + nhomUser.TenNhom;
                        ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + thisComputerIP + "', '" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', '" + SqlStr(MainForm.configs.currentUser.Login) + "', '" + SqlStr(MainForm.configs.currentUser.Name) + "', '" + SqlStr(mota) + "', '')");

                        return true;
                    }

                }
            }
            return false;
        }

        // xóa toàn bộ người dùng thuộc 1 nhóm (dùng khi xóa nhóm)
        public bool DeleteUsersOfGroup(int idNhomUser)
        {
            bool ok = ExecuteCommand("delete from tbl_roles where left(code, 5) = 'user_' and description = 'group:" + idNhomUser + "'");
            ok &= ExecuteCommand("delete from tbl_users where id in (select user_id from tbl_user_roles where role_id = " + idNhomUser + ")");
            return ok;
        }

        // chuyển toàn bộ người dùng của nhóm cũ sang nhóm mới (dùng khi xóa nhóm)
        public bool MoveUsersToGroup(int idNhomUserCu, int idNhomUserMoi)
        {
            bool ok = ExecuteCommand("update tbl_user_roles set role_id = " + idNhomUserMoi + " where role_id = " + idNhomUserCu);
            ok &= ExecuteCommand("update tbl_roles set description = 'group:" + idNhomUserMoi + "' where left(code, 5) = 'user_' and description = 'group:" + idNhomUserCu + "'");
            return ok;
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
                DataTable dt = databaseConnection.GetTable(UserSelect + "order by u.id");
                if (dt != null)
                {
                    foreach (DataRow dtr in dt.Rows)
                    {
                        User user = new User();
                        user.ID = Convert.ToInt32(dtr["id"].ToString());
                        user.Name = dtr["name"].ToString();
                        user.Login = CryptorEngine.Decrypt(dtr["login"].ToString(), true);
                        user.Password = CryptorEngine.Decrypt(dtr["password_hash"].ToString(), true);
                        user.IdNhomUser = dtr["group_id"] == DBNull.Value ? -1 : Convert.ToInt32(dtr["group_id"].ToString());
                        user.Description = dtr["description"].ToString();
                        ApplyPermissions(user, SplitPermissions(dtr["perms"].ToString()));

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
                DataTable dt = databaseConnection.GetTable(UserSelect + "order by u.name");
                if (dt != null)
                {
                    int i = 0;
                    foreach (DataRow dtr in dt.Rows)
                    {
                        i++;
                        int idNhomUser = dtr["group_id"] == DBNull.Value ? -1 : Convert.ToInt32(dtr["group_id"].ToString());
                        NhomUser nhom = nhomUsers.GetNhomUserByID(idNhomUser);
                        dataGridView.Rows.Add(i.ToString(), dtr["name"].ToString(), CryptorEngine.Decrypt(dtr["login"].ToString(), true), nhom != null ? nhom.TenNhom : "", dtr["description"].ToString());

                        if (CryptorEngine.Decrypt(dtr["login"].ToString(), true) == currentLogin)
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
                DataTable dt = databaseConnection.GetTable("select * from (" + UserSelect + ") x where x.group_id = " + idNhomUser + " order by x.name");
                if (dt != null)
                {
                    int i = 0;
                    foreach (DataRow dtr in dt.Rows)
                    {
                        i++;
                        dataGridView.Rows.Add(i.ToString(), dtr["name"].ToString(), CryptorEngine.Decrypt(dtr["login"].ToString(), true), nhomUsers.GetNhomUserByID(idNhomUser).TenNhom, dtr["description"].ToString());

                        if (CryptorEngine.Decrypt(dtr["login"].ToString(), true) == currentLogin)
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

        // gắn vai trò cho người dùng: dùng vai trò nhóm nếu quyền riêng = quyền nhóm, ngược lại tạo/cập nhật vai trò riêng user_<id>
        void SaveUserRole(User user)
        {
            ExecuteCommand("delete from tbl_user_roles where user_id = " + user.ID);
            HashSet<string> own = PermissionCodes(user);
            NhomUser nhom = nhomUsers.GetNhomUserByID(user.IdNhomUser);
            string personalCode = "user_" + user.ID;
            if (nhom != null && own.SetEquals(PermissionCodes(nhom)))
            {
                ExecuteCommand("delete from tbl_roles where code = '" + personalCode + "'");
                ExecuteCommand("insert into tbl_user_roles (user_id, role_id) values (" + user.ID + ", " + nhom.ID + ")");
            }
            else
            {
                object roleId = GetValue("select id from tbl_roles where code = '" + personalCode + "'");
                long id;
                if (roleId == null || roleId == DBNull.Value)
                {
                    Int64 newId = 0;
                    ExecuteCommand("insert into tbl_roles (code, name, description) values ('" + personalCode + "', '" + SqlStr("Quyền riêng của " + user.Name) + "', 'group:" + user.IdNhomUser + "')", ref newId);
                    id = newId;
                }
                else
                {
                    id = Convert.ToInt64(roleId);
                    ExecuteCommand("update tbl_roles set name = '" + SqlStr("Quyền riêng của " + user.Name) + "', description = 'group:" + user.IdNhomUser + "' where id = " + id);
                }
                SaveRolePermissions(id, own);
                ExecuteCommand("insert into tbl_user_roles (user_id, role_id) values (" + user.ID + ", " + id + ")");
            }
        }

        // Add User
        public bool AddUser(User user)
        {
            Int64 newId = 0;
            if (ExecuteCommand("insert into tbl_users (name, login, password_hash, description, web_login, web_password_hash) values ('" + SqlStr(user.Name) + "', '" + SqlStr(CryptorEngine.Encrypt(user.Login, true)) + "', '" + SqlStr(CryptorEngine.Encrypt(user.Password, true)) + "', '" + SqlStr(user.Description) + "', '" + SqlStr(NodeJSWebEncrypt(user.Login)) + "', '" + SqlStr(NodeJSWebEncrypt(user.Password)) + "')", ref newId))
            {
                user.ID = (int)newId;
                SaveUserRole(user);
                users.Add(user);
                nextUserID = user.ID + 1;

                string mota = "Thêm tài khoản mới " + user.Name;
                ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', '" + SqlStr(MainForm.configs.currentUser.Login) + "', '" + SqlStr(MainForm.configs.currentUser.Name) + "', '" + SqlStr(mota) + "', '')");

                return true;
            }

            return false;
        }

        // Edit User
        public bool EditUser(User user, User userNew)
        {
            if (ExecuteCommand("update tbl_users set name = '" + SqlStr(userNew.Name) + "', login = '" + SqlStr(CryptorEngine.Encrypt(userNew.Login, true)) + "', password_hash = '" + SqlStr(CryptorEngine.Encrypt(userNew.Password, true)) + "', description = '" + SqlStr(userNew.Description) + "', web_login = '" + SqlStr(NodeJSWebEncrypt(userNew.Login)) + "', web_password_hash = '" + SqlStr(NodeJSWebEncrypt(userNew.Password)) + "', updated_at = '" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "' where id = " + user.ID + ""))
            {
                // quyền: lấy từ user (giữ ngữ nghĩa cũ), nhóm: lấy từ userNew
                user.IdNhomUser = userNew.IdNhomUser;
                SaveUserRole(user);
                user = userNew;
                string mota = "Sửa tài khoản " + user.Name;
                ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', '" + SqlStr(MainForm.configs.currentUser.Login) + "', '" + SqlStr(MainForm.configs.currentUser.Name) + "', '" + SqlStr(mota) + "', '')");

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
                    if (ExecuteCommand("delete from tbl_users where id = " + user.ID + ""))
                    {
                        ExecuteCommand("delete from tbl_roles where code = 'user_" + user.ID + "'");
                        users.Remove(user);
                        string mota = "Xóa tài khoản mới " + user.Name;
                        ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', '" + SqlStr(MainForm.configs.currentUser.Login) + "', '" + SqlStr(MainForm.configs.currentUser.Name) + "', '" + SqlStr(mota) + "', '')");

                        return true;
                    }

                }
            }
            return false;
        }

        // ChangePassword
        public bool ChangePassword(string newPassword)
        {
            if (ExecuteCommand("update tbl_users set password_hash = '" + SqlStr(CryptorEngine.Encrypt(newPassword, true)) + "' where id = " + currentUser.ID + ""))
            {
                currentUser.Password = newPassword;
                string mota = "Đổi mật khẩu " + currentUser.Name;
                ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', '" + SqlStr(MainForm.configs.currentUser.Login) + "', '" + SqlStr(MainForm.configs.currentUser.Name) + "', '" + SqlStr(mota) + "', '')");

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

                DataTable dt = databaseConnection.GetTable("select name from tbl_users order by name");
                if (dt != null)
                {
                    foreach (DataRow dtr in dt.Rows)
                    {
                        cbxUser.Items.Add(dtr["name"].ToString());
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
                DataTable dt = databaseConnection.GetTable("select * from tbl_employees order by ID");
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dtr in dt.Rows)
                    {
                        NhanVien nhanVien = new NhanVien();
                        nhanVien.ID = Convert.ToInt32(dtr["id"].ToString());
                        nhanVien.MaDinhDanh = dtr["identity_code"].ToString();
                        nhanVien.HoTen = dtr["full_name"].ToString();
                        nhanVien.NamSinh = dtr["birth_year"].ToString();
                        nhanVien.GioiTinh = Convert.ToInt16(dtr["gender"].ToString());
                        nhanVien.DienThoai = dtr["phone"].ToString();
                        nhanVien.DiaChi = dtr["address"].ToString();
                        nhanVien.MaSoNhanVien = dtr["employee_code"].ToString();
                        nhanVien.ChucVu = dtr["position"].ToString();
                        nhanVien.PhongBan = dtr["department"].ToString();
                        nhanVien.DonVi = dtr["unit"].ToString();
                        nhanVien.GhiChu = dtr["note"].ToString();

                        string thongTinKhuonMat = dtr["face_info_json"].ToString();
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

                        nhanVien.NguongChonTrackbarDoiChieu = Convert.ToInt32(dtr["match_trackbar_threshold"].ToString());
                        if (nhanVien.NguongChonTrackbarDoiChieu == 0)
                            nhanVien.NguongChonTrackbarDoiChieu = 1;
                        if (nhanVien.NguongChonTrackbarDoiChieu > 99)
                            nhanVien.NguongChonTrackbarDoiChieu = 99;

                        nhanVien.GioiHanDiemDoiChieu = Convert.ToInt32(dtr["match_score_limit"].ToString());

                        if (!string.IsNullOrEmpty(dtr["repeat_recognition_count"].ToString()))
                        {
                            nhanVien.SoLanNhanDangLapLai = Convert.ToInt32(dtr["repeat_recognition_count"].ToString());
                        }
                            
                        nhanVien.KhongSoSanhSaiLech = Convert.ToBoolean(dtr["is_skip_deviation_compare"].ToString()); 
                        nhanVien.IsKhoaNhanVien = Convert.ToBoolean(dtr["is_locked"].ToString());
                        nhanVien.IsGioiHanMoCua = Convert.ToBoolean(dtr["is_door_limited"].ToString());
                        nhanVien.ListIndexCameraMoCua = dtr["door_camera_indexes"].ToString();
                        nhanVien.IDLichMoCua = Convert.ToInt32(dtr["door_schedule_id"].ToString());
                        nhanVien.ADAcount = dtr["ad_account"].ToString();
                        nhanVien.BienSo = dtr["plate_number"].ToString();
                        nhanVien.BietDanh = dtr["alias"].ToString();
                        nhanVien.VuViec = dtr["case_name"].ToString();
                        nhanVien.Nhom = dtr["group_name"].ToString();
                        nhanVien.NgayPhatLenhTruyTim = DateTime.Now;
                        nhanVien.DonViTruyTim = dtr["wanted_unit"].ToString();
                        nhanVien.LyDoTruyTim = dtr["wanted_reason"].ToString();
                        nhanVien.DonViCanCanhBao = dtr["alert_unit"].ToString();

                        if (!string.IsNullOrEmpty(dtr["is_blacklist"].ToString()))
                        {
                            nhanVien.BlackList = Convert.ToInt16(dtr["is_blacklist"].ToString());
                        }
                        nhanVien.BlackListGroupName = dtr["blacklist_group_name"].ToString();
                        if (!string.IsNullOrEmpty(dtr["is_whitelist"].ToString()))
                        {
                            nhanVien.WhiteList = Convert.ToInt16(dtr["is_whitelist"].ToString());
                        }
                        nhanVien.WhiteListGroupName = dtr["whitelist_group_name"].ToString();
                        if (!string.IsNullOrEmpty(dtr["status"].ToString()))
                        {
                            nhanVien.Status = Convert.ToInt16(dtr["status"].ToString());
                        }
                        nhanVien.Description = dtr["description"].ToString();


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

                string commandString = "INSERT INTO tbl_employees (" +
                                    "identity_code, " +
                                    "full_name, " +
                                    "birth_year, " +
                                    "gender, " +
                                    "phone, " +
                                    "address, " +
                                    "employee_code, " +
                                    "position, " +
                                    "department, " +
                                    "unit, " +
                                    "note, " +
                                    "main_face_image_file, " +
                                    "face_info_json, " +
                                    "match_trackbar_threshold, " +
                                    "match_score_limit, " +
                                    "repeat_recognition_count, " +
                                    "is_skip_deviation_compare, " +
                                    "is_locked, " +
                                    "is_door_limited, " +
                                    "door_camera_indexes, " +
                                    "door_schedule_id, " +
                                    "ad_account, " +
                                    "plate_number, " +
                                    "alias, " +
                                    "case_name, " +
                                    "group_name, " +
                                    "wanted_order_date," +
                                    "wanted_unit, " +
                                    "wanted_reason, " +
                                    "alert_unit, " +
                                    "is_blacklist, " +
                                    "blacklist_group_name, " +
                                    "is_whitelist, " +
                                    "whitelist_group_name, " +
                                    "status," +
                                    " description) VALUES (" +
                                    "'" + nhanVien.MaDinhDanh + "', " +
                                    "'" + nhanVien.HoTen + "', " +
                                    "'" + nhanVien.NamSinh + "', " +
                                    "  " + nhanVien.GioiTinh + ", " +
                                    " '" + nhanVien.DienThoai + "', " +
                                    "'" + nhanVien.DiaChi + "', " +
                                    "'" + nhanVien.MaSoNhanVien + "', " +
                                    "'" + nhanVien.ChucVu + "', " +
                                    "'" + nhanVien.PhongBan + "', " +
                                    "'" + nhanVien.DonVi + "', " +
                                    "'" + nhanVien.GhiChu + "', " +
                                    "'" + nhanVien.FileAnhKhuonMatChinh + "', " +
                                    "'" + JsonConvert.SerializeObject(nhanVien.ThongTinKhuonMat, Newtonsoft.Json.Formatting.Indented) + "', " +
                                    "  " + nhanVien.NguongChonTrackbarDoiChieu + ", " +
                                    "  " + nhanVien.GioiHanDiemDoiChieu + ", " +
                                    "  " + nhanVien.SoLanNhanDangLapLai + ", " +
                                    " '" + nhanVien.KhongSoSanhSaiLech + "', " +
                                    " '" + nhanVien.IsKhoaNhanVien + "', " +
                                    " '" + nhanVien.IsGioiHanMoCua + "', " +
                                    "'" + nhanVien.ListIndexCameraMoCua + "', " +
                                    "  " + nhanVien.IDLichMoCua + ", " +
                                    "'" + nhanVien.ADAcount + "', " +
                                    "'" + nhanVien.BienSo + "', " +
                                    "'" + nhanVien.BietDanh + "', " +
                                    "'" + nhanVien.VuViec + "', " +
                                    "'" + nhanVien.Nhom + "', " +
                                    " '" + nhanVien.NgayPhatLenhTruyTim.ToString("yyyy-MM-dd HH:mm:ss.000") + "'," +
                                    "'" + nhanVien.DonViTruyTim + "' ," +
                                    "'" + nhanVien.LyDoTruyTim + "' ," +
                                    "'" + nhanVien.DonViCanCanhBao + "', " +
                                    "  " + nhanVien.BlackList + ", " +
                                    "'" + nhanVien.BlackListGroupName + "' ," +
                                    "  " + nhanVien.WhiteList + ", " +
                                    "'" + nhanVien.WhiteListGroupName + "' ," +
                                    "  " + nhanVien.Status + ", " +
                                    "'" + nhanVien.Description + "')";


                Int64 idTable = -1;
                if (ExecuteCommand(commandString + "", ref idTable))
                {
                    nhanVien.ID = (Int32)idTable;
                    nhanViens.Add(nhanVien);      

                    string mota = "Thêm mới thông tin nhân viên, họ tên " + nhanVien.HoTen + ", điện thoại: " + nhanVien.DienThoai + ", phòng ban: " + nhanVien.PhongBan;
                    MainForm.configs.ExecuteCommand("INSERT INTO tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) VALUES (" +
                                                        " '" + MainForm.configs.thisComputerIP + "'," +
                                                        " '" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "'," +
                                                        " '" + MainForm.configs.currentUser.Login + "', " +
                                                        "'" + MainForm.configs.currentUser.Name + "', " +
                                                        "'" + mota + "', '')");

                    //luu vao ElasticSearch
                    if (nhanVien.ThongTinKhuonMat != null && nhanVien.ThongTinKhuonMat.Count > 0)
                    {
                        //xoa thong tin khuon mat da luu truoc
                        if (XoaFaceDangKyElastic(nhanVien.ID.ToString()))
                        {
                      
                            for (int i = 0; i < nhanVien.ThongTinKhuonMat.Count; i++)
                            {
                                string fileanh = nhanVien.ThongTinKhuonMat[i].fileAnh;
                                if (fileanh != "" && File.Exists(fileanh + "DacDiemAI"))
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
                //string diaChi = "http://" + Configuration.IPMayChu + ":5500/api/";
                string diaChi = "http://" + apiFaceIP + ":" + apiFacePort.ToString();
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
                request.AddJsonBody(ttRequet);

                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK && response.Content.Trim('"') == "ok")
                {
                    //MessageBox.Show(response.Content);
                    st.Stop();
                    logger.Information("ThemDuLieuDoiTuongVaoElastic " + st.ElapsedMilliseconds.ToString());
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
                string diaChi = "http://" + apiFaceIP + ":" + apiFacePort.ToString();         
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

                request.AddJsonBody(ttRequet);

                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK && response.Content.Trim('"') == "ok")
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
                string diaChi = "http://" + apiFaceIP + ":" + apiFacePort.ToString();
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

                request.AddJsonBody(ttRequet);

                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK && response.Content.Trim('"') == "ok")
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
                if (ExecuteCommand("UPDATE tbl_employees SET group_name = '" + nhanVien_Moi.Nhom + "' WHERE ID = " + nhanVien_Moi.ID + ""))
                {
                    //Log
                    string mota = "Sửa thông tin nhóm, họ tên " + nhanVien_Moi.HoTen;
                    MainForm.configs.ExecuteCommand("INSERT INTO tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) VALUES (" +
                                                       " '" + MainForm.configs.thisComputerIP + "'," +
                                                       " '" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "'," +
                                                       " '" + MainForm.configs.currentUser.Login + "', " +
                                                       "'" + MainForm.configs.currentUser.Name + "', " +
                                                       "'" + mota + "', '')");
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
                string commandString = "UPDATE tbl_employees SET " +
                                    "identity_code = '" + nhanVien_Moi.MaDinhDanh + "', " +
                                    "full_name = '" + nhanVien_Moi.HoTen + "', " +
                                    "birth_year = '" + nhanVien_Moi.NamSinh + "', " +
                                    "gender = " + nhanVien_Moi.GioiTinh + ", " +
                                    "phone = '" + nhanVien_Moi.DienThoai + "', " +
                                    "address = '" + nhanVien_Moi.DiaChi + "', " +
                                    "employee_code = '" + nhanVien_Moi.MaSoNhanVien + "', " +
                                    "position = '" + nhanVien_Moi.ChucVu + "', " +
                                    "department = '" + nhanVien_Moi.PhongBan + "', " +
                                    "unit = '" + nhanVien_Moi.DonVi + "', " +
                                    "note = '" + nhanVien_Moi.GhiChu + "', " +
                                    "main_face_image_file = '" + nhanVien_Moi.FileAnhKhuonMatChinh + "', " +
                                    "face_info_json = '" + JsonConvert.SerializeObject(nhanVien_Moi.ThongTinKhuonMat, Newtonsoft.Json.Formatting.Indented) + "', " +
                                    "match_trackbar_threshold = " + nhanVien_Moi.NguongChonTrackbarDoiChieu + ", " +
                                    "match_score_limit = " + nhanVien_Moi.GioiHanDiemDoiChieu + ", " +
                                    "repeat_recognition_count = " + nhanVien_Moi.SoLanNhanDangLapLai + ", " +
                                    "is_skip_deviation_compare = '" + nhanVien_Moi.KhongSoSanhSaiLech + "', " +
                                    "is_locked = '" + nhanVien_Moi.IsKhoaNhanVien + "', " +
                                    "is_door_limited = '" + nhanVien_Moi.IsGioiHanMoCua + "', " +
                                    "door_camera_indexes = '" + nhanVien_Moi.ListIndexCameraMoCua + "', " +
                                    "door_schedule_id = " + nhanVien_Moi.IDLichMoCua + ", " +
                                    "ad_account = '" + nhanVien_Moi.ADAcount + "', " +
                                    "plate_number = '" + nhanVien_Moi.BienSo + "', " +
                                    "alias = '" + nhanVien_Moi.BietDanh + "', " +
                                    "case_name = '" + nhanVien_Moi.VuViec + "', " +
                                    "group_name = '" + nhanVien_Moi.Nhom + "', " +
                                    "wanted_order_date = '" + nhanVien_Moi.NgayPhatLenhTruyTim.ToString("yyyy-MM-dd HH:mm:ss.000") + "'," +
                                    "wanted_unit = '" + nhanVien_Moi.DonViTruyTim + "' ," +
                                    "wanted_reason = '" + nhanVien_Moi.LyDoTruyTim + "' ," +
                                    "alert_unit = '" + nhanVien_Moi.DonViCanCanhBao + "', " +
                                    "is_blacklist = " + nhanVien_Moi.BlackList + ", " +
                                    "blacklist_group_name = '" + nhanVien_Moi.BlackListGroupName + "' ," +
                                    "is_whitelist = " + nhanVien_Moi.WhiteList + ", " +
                                    "whitelist_group_name = '" + nhanVien_Moi.WhiteListGroupName + "' ," +
                                    "status = " + nhanVien_Moi.Status + ", " +
                                    "description = '" + nhanVien_Moi.Description + "' " +
                                    "WHERE ID = " + nhanVien_Moi.ID + "";
                if (ExecuteCommand(commandString))
                {
                    //Log
                    string mota = "Sửa thông tin nhân viên, họ tên " + nhanVien_Moi.HoTen;
                    MainForm.configs.ExecuteCommand("INSERT INTO tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) VALUES (" +
                                                       " '" + MainForm.configs.thisComputerIP + "'," +
                                                       " '" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "'," +
                                                       " '" + MainForm.configs.currentUser.Login + "', " +
                                                       "'" + MainForm.configs.currentUser.Name + "', " +
                                                       "'" + mota + "', '')");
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
            if (ExecuteCommand("DELETE FROM tbl_employees WHERE ID = " + nhanVien.ID + ""))
            {

                nhanViens.Remove(nhanVien);

                string mota = "Xoá thông tin nhân viên, họ tên " + nhanVien.HoTen;
                MainForm.configs.ExecuteCommand("INSERT INTO tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) VALUES (" +
                                                       " '" + MainForm.configs.thisComputerIP + "'," +
                                                       " '" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "'," +
                                                       " '" + MainForm.configs.currentUser.Login + "', " +
                                                       "'" + MainForm.configs.currentUser.Name + "', " +
                                                       "'" + mota + "', '')");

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
                string commandString = "select * from tbl_monitoring_points order by ID";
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
                                diemGiamSat.ID = Convert.ToInt32(dtr["id"].ToString());
                                diemGiamSat.MaSoDiemGS =  Convert.ToInt32(dtr["point_code"].ToString());
                                diemGiamSat.TenDiemGS =  dtr["name"].ToString();
                                diemGiamSat.MoTaDiemGS =  dtr["description"].ToString();
                                diemGiamSat.MaSoHuongGS = Convert.ToInt32(dtr["direction_code"].ToString());
                                diemGiamSat.MoTaHuongGS =  dtr["direction_description"].ToString();
                                diemGiamSat.DonViQuanLy =  dtr["managing_unit"].ToString();
                                diemGiamSat.GhiChu =  dtr["note"].ToString();
                                diemGiamSat.TenTinhThanh =  dtr["province_name"].ToString();
                                diemGiamSat.TenQuanHuyen =  dtr["district_name"].ToString();
                                diemGiamSat.TenPhuongXa =  dtr["ward_name"].ToString();
                                diemGiamSat.TenTuyenDuong =  dtr["street_name"].ToString();

                                diemGiamSat.DiaChiGPSGoogle =  dtr["google_gps_address"].ToString();
                                diemGiamSat.ToaDoGPS =  dtr["gps_coordinates"].ToString();
                                diemGiamSat.KinhDo = Convert.ToDouble(dtr["longitude"].ToString());
                                diemGiamSat.ViDo = Convert.ToDouble(dtr["latitude"].ToString());

                                if (dtr["map_image"] != DBNull.Value)
                                {
                                    diemGiamSat.AnhBanDo = byteArrayToImage((byte[])dtr["map_image"]);
                                }
                                else
                                    diemGiamSat.AnhBanDo = null;

                                diemGiamSat.CoChuGPS = Convert.ToInt32(dtr["has_gps_text"].ToString());

                                diemGiamSat.DonViKhaiThac =  dtr["operating_unit"].ToString();
                                diemGiamSat.IPDiemGiamSat =  dtr["point_ip"].ToString();
                                diemGiamSat.IPMayVMS =  dtr["vms_ip"].ToString();
                                diemGiamSat.IPMayXuLy =  dtr["processing_ip"].ToString();
                                diemGiamSat.ThuMucLuuAnh =  dtr["image_folder"].ToString();
                                diemGiamSat.TrangThaiSuDung = Convert.ToInt32(dtr["status"].ToString());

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
                logger.Error("Error while loading and diplay table tbl_monitoring_points: " + ex.Message);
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
                MainForm.configs.databaseConnection.ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', '" + MainForm.configs.currentUser.Name + "', '" + mota + "', '')");



                string commandString = "insert into tbl_monitoring_points (point_code, name, description, direction_code, direction_description," +
                        " managing_unit, note,province_name,district_name,ward_name,street_name," +
                        " map_image,has_gps_text,google_gps_address,gps_coordinates,longitude,latitude,operating_unit," +
                        " point_ip,vms_ip,processing_ip,image_folder,status) values ("
                        + maSoDiemGS + ", '" + tenDiemGS + "', '" + moTaDiemGS + "'," + maSoHuongGS + ", '" + moTaHuongGS + "', '"
                        + donViQuanLy + "', '" + ghiChu + "', '" + tenTinhThanh + "','" + tenQuanHuyen + "', '" + tenPhuongXa + "', '" + tenTuyenDuong 
                        + "',@pAnhBanDoByte," + coChuGPS + ",'" + diaChiGPSGoogle + "', '" + toaDoGPS + "', '" + kinhDo  +"', '" + viDo + "', '" + donViKhaiThac 
                        + "','" + ipDiemGiamSat + "', '" + ipMayVMS + "', '" + ipMayXuLy + "',  '" + thuMucLuuAnh + "', " + trangThaiSuDung + ")";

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

                string commandString = "update tbl_monitoring_points set "+
                    "point_code = " + maSoDiemGS + ","+
                    "name = '" + tenDiemGS + "'," +
                    "description = '" + moTaDiemGS + "'," +
                    "direction_code = " + maSoHuongGS + "," +
                    "direction_description = '" + moTaHuongGS + "'," +
                    "managing_unit = '" + donViQuanLy + "'," +
                    "note = '" + ghiChu + "'," +
                    "province_name = '" + tenTinhThanh + "'," +
                    "district_name = '" + tenQuanHuyen + "'," +
                    "ward_name = '" + tenPhuongXa + "'," +
                    "street_name = '" + tenTuyenDuong + "'," +
                    "map_image = @pAnhBanDo," +
                    "has_gps_text = " + coChuGPS + "," +
                    "google_gps_address = '" + diaChiGPSGoogle + "'," +
                    "gps_coordinates = '" + toaDoGPS + "'," +
                    "longitude = '" + kinhDo + "'," +
                    "latitude = '" + viDo + "'," +
                    "operating_unit = '" + donViKhaiThac + "'," +
                    "point_ip = '" + ipDiemGiamSat + "'," +
                    "vms_ip = '" + ipMayVMS + "'," +
                    "processing_ip = '" + ipMayXuLy + "'," +
                    "image_folder = '" + thuMucLuuAnh + "'," +
                    "status = " + trangThaiSuDung + " where ID = " + diemGiamSat.ID + "";

                if (ExecuteCommand(commandString, "pAnhBanDo", anhBanDo))
                {
                    diemGiamSat = diemGiamSatNew;
                    string mota = "Sửa điểm giám sát " + diemGiamSat.TenDiemGS;
                    ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', '" + MainForm.configs.currentUser.Login + "', '" + MainForm.configs.currentUser.Name + "', '" + mota + "', '')");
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
                MainForm.configs.databaseConnection.ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', '" + MainForm.configs.currentUser.Name + "', '" + mota + "', '')");
                string commandString = "delete from tbl_monitoring_points where ID = " + diemGiamSat.ID + "";
                if (ExecuteCommand(commandString))
                {
                    diemGSs.Remove(diemGiamSat);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                logger.Error("Error while loading and diplay tbl_monitoring_points: " + ex.Message);
                return false;
            }
        }

        #endregion

        #region vehicle
        // load vehicle, danh sách đen, đặc biệt
        public void LoadVehicle()
        {
            try
            {
                vehicles.Clear();
                string commandString = "select * from tbl_vehicles where status = 0 order by ID";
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

                                vehicle.ID = Convert.ToInt32(dtr["id"].ToString());
                                vehicle.PlateNumber = dtr["plate_number"].ToString();

                                vehicle.VehicleType = dtr["vehicle_type"].ToString();
                                vehicle.VehicleColor = dtr["vehicle_color"].ToString();
                                vehicle.VehicleBrand = dtr["vehicle_brand"].ToString();
                                vehicle.VehicleModel = dtr["vehicle_model"].ToString();
                                vehicle.VehicleGroup = dtr["vehicle_group"].ToString();
                                vehicle.VehicleDetailInfo = dtr["vehicle_detail_info"].ToString();

                                vehicle.OwnerCode = dtr["owner_code"].ToString();
                                vehicle.OwnerName = dtr["owner_name"].ToString();


                                vehicle.OwnerBirthday = new DateTime (1970,1,1);
                                if (!string.IsNullOrEmpty(dtr["owner_birthday"].ToString()))
                                {
                                    vehicle.OwnerBirthday = Convert.ToDateTime(dtr["owner_birthday"].ToString());
                                }
                                    
                                    
                                if (dtr["owner_gender"].ToString() != null && dtr["owner_gender"].ToString() != "")
                                {
                                    vehicle.OwnerSex = Convert.ToInt16(dtr["owner_gender"].ToString());
                                }
                                vehicle.OwnerPhone = dtr["owner_phone"].ToString();
                                vehicle.OwnerAddress = dtr["owner_address"].ToString();
                                vehicle.OwnerGroup = dtr["owner_group"].ToString();
                                vehicle.OwnerCompany = dtr["owner_company"].ToString();
                                vehicle.OwnerDepartment = dtr["owner_department"].ToString();
                                vehicle.OwnerDetailInfo = dtr["owner_detail_info"].ToString();
                                vehicle.Nhom = dtr["group_name"].ToString();
                                vehicle.DatePhatLenhTruyTim = Convert.ToDateTime(dtr["wanted_order_date"].ToString());
                                vehicle.DonViTruyTim = dtr["wanted_unit"].ToString();
                                vehicle.LyDoTruyTim = dtr["wanted_reason"].ToString();
                                vehicle.DonViCanCanhBao = dtr["alert_unit"].ToString();

                                if (dtr["is_blacklist"].ToString() != null && dtr["is_blacklist"].ToString() != "")
                                {
                                    vehicle.BlackList = Convert.ToInt16(dtr["is_blacklist"].ToString());
                                }
                                vehicle.BlackListGroupName = dtr["blacklist_group_name"].ToString();

                                if (dtr["is_whitelist"].ToString() != null && dtr["is_whitelist"].ToString() != "")
                                {
                                    vehicle.WhiteList = Convert.ToInt16(dtr["is_whitelist"].ToString());
                                }
                                vehicle.WhiteListGroupName = dtr["whitelist_group_name"].ToString();

                                if (dtr["status"].ToString() != null && dtr["status"].ToString() != "") 
                                { 
                                    vehicle.Status = Convert.ToInt16(dtr["status"].ToString()); 
                                }
                                vehicle.Description = dtr["description"].ToString();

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
                    MainForm.configs.databaseConnection.ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', '" + MainForm.configs.currentUser.Name + "', '" + mota + "', '')");
                }
                else
                {
                    string mota = "thêm biển số đặc biệt " + plateNumber;
                    MainForm.configs.databaseConnection.ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', '" + MainForm.configs.currentUser.Name + "', '" + mota + "', '')");
                }
                string commandString = "INSERT INTO tbl_vehicles (plate_number, vehicle_type, vehicle_color, vehicle_brand, vehicle_model, vehicle_group, vehicle_detail_info, "+
                                                                "owner_code, owner_name,owner_birthday,owner_gender, owner_phone, owner_address, owner_group, owner_company, owner_department, owner_detail_info, " +
                                                                "group_name, wanted_order_date, wanted_unit, wanted_reason,alert_unit, is_blacklist, blacklist_group_name, is_whitelist, whitelist_group_name, status, description) "+
                                         "VALUES ('" + plateNumber + "',"+
                                                " '" + vehicleType + "'," +
                                                " '" + vehicleColor + "'," +
                                                " '" + vehicleBrand + "'," +
                                                " '" + vehicleModel + "'," +
                                                " '" + vehicleGroup + "'," +
                                                " '" + vehicleDetailInfo + "'," +
                                                " '" + ownerCode + "'," +
                                                " '" + ownerName + "',"+
                                                "  '" + ownerBirthday.ToString("yyyy-MM-dd HH:mm:ss") + "'," +
                                                "   " + ownerSex + ", " +
                                                " '" + ownerPhone + "'," +
                                                " '" + ownerAddress + "',"+
                                                " '" + ownerGroup + "'," +
                                                " '" + ownerCompany + "', " +
                                                " '" + ownerDepartment + "', " +
                                                " '" + ownerDetailInfo + "', " +
                                                " '" + nhom + "' , " +
                                                "  '" + ngayPhatLenhTruyTim.ToString("yyyy-MM-dd HH:mm:ss") + "',"+
                                                " '" + donViTruyTim + "' ,"+
                                                " '" + lyDoTruyTim + "' ,"+
                                                " '" + donViCanCanhBao + "' ," +
                                                "   " + blackList + ", " +
                                                " '" + blackListGroupName + "' ," +
                                                "   " + whiteList + ", " +
                                                " '" + whiteListGroupName + "' ," +
                                                "   " + status + ", "+
                                                " '" + description + "')";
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
                    MainForm.configs.databaseConnection.ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', '" + MainForm.configs.currentUser.Name + "', '" + mota + "', '')");

                }
                else
                {
                    string mota = "thêm biển số đặc biệt " + plateNumber;
                    MainForm.configs.databaseConnection.ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', '" + MainForm.configs.currentUser.Name + "', '" + mota + "', '')");

                }
                string commandString = "INSERT INTO tbl_vehicles (plate_number, vehicle_type, vehicle_color, vehicle_brand, vehicle_model, vehicle_group, vehicle_detail_info, " +
                                                                               "owner_code, owner_name, owner_birthday, owner_gender, owner_phone, owner_address, owner_group, owner_company, owner_department, owner_detail_info, " +
                                                                               "group_name, wanted_order_date, wanted_unit, wanted_reason, alert_unit, is_blacklist, blacklist_group_name, is_whitelist, whitelist_group_name, status, description) " +
                                                        "VALUES ('" + plateNumber + "'," +
                                                               " '" + vehicleType + "'," +
                                                               " '" + vehicleColor + "'," +
                                                               " '" + vehicleBrand + "'," +
                                                               " '" + vehicleModel + "'," +
                                                               " '" + vehicleGroup + "'," +
                                                               " '" + vehicleDetailInfo + "'," +
                                                               " '" + ownerCode + "'," +
                                                               " '" + ownerName + "'," +
                                                               "  '" + ownerBirthday.ToString("yyyy-MM-dd HH:mm:ss.000") + "'," +
                                                               "   " + ownerSex + ", " +
                                                               " '" + ownerPhone + "'," +
                                                               " '" + ownerAddress + "'," +
                                                               " '" + ownerGroup + "'," +
                                                               " '" + ownerCompany + "', " +
                                                               " '" + ownerDepartment + "', " +
                                                               " '" + ownerDetailInfo + "', " +
                                                               " '" + nhom + "', " +
                                                               "  '" + ngayPhatLenhTruyTim.ToString("yyyy-MM-dd HH:mm:ss.000") + "'," +
                                                               " '" + donViTruyTim + "' ," +
                                                               " '" + lyDoTruyTim + "' ," +
                                                               " '" + donViCanCanhBao + "' ," +
                                                               "   " + blackList + ", " +
                                                               " '" + blackListGroupName + "' ," +
                                                               "   " + whiteList + ", " +
                                                               " '" + whiteListGroupName + "' ," +
                                                               "   " + status + ", " +
                                                               " '" + description + "')";                //Console.WriteLine(commandString);
                //logger.Warn(commandString);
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
                    MainForm.configs.databaseConnection.ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', '" + MainForm.configs.currentUser.Name + "', '" + mota + "', '')");

                }
                else
                {
                    string mota = "sửa biển số đặc biệt " + plateNumber;
                    MainForm.configs.databaseConnection.ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', '" + MainForm.configs.currentUser.Name + "', '" + mota + "', '')");

                }

                string commandString = "UPDATE tbl_vehicles SET " +
                                            "plate_number = '" + plateNumber + "'," +
                                            "vehicle_type = '" + vehicleType + "'," +
                                            "vehicle_color = '" + vehicleColor + "'," +
                                            "vehicle_brand = '" + vehicleBrand + "'," +
                                            "vehicle_model = '" + vehicleModel + "'," +
                                            "vehicle_group = '" + vehicleGroup + "'," +
                                            "vehicle_detail_info = '" + vehicleDetailInfo + "'," +

                                            "owner_code = '" + ownerCode + "', " +
                                            "owner_name = '" + ownerName + "', " +
                                            "owner_birthday = '" + ownerBirthday.ToString("yyyy-MM-dd HH:mm:ss.000") + "', " +
                                            "owner_gender = " + ownerSex + ", " +
                                            "owner_phone = '" + ownerPhone + "', " +
                                            "owner_address = '" + ownerAddress + "', " +
                                            "owner_group = '" + ownerGroup + "', " +
                                            "owner_company = '" + ownerCompany + "', " +
                                            "owner_department = '" + ownerDepartment + "', " +
                                            "owner_detail_info = '" + ownerDetailInfo + "', " +

                                            "group_name = '" + nhom + "', " +
                                            "wanted_order_date = '" + ngayPhatLenhTruyTim.ToString("yyyy-MM-dd HH:mm:ss.000") + "', " +
                                            "wanted_unit = '" + donViTruyTim + "'," +
                                            "wanted_reason = '" + lyDoTruyTim + "'," +
                                            "alert_unit = '" + donViCanCanhBao + "', " +

                                            "is_blacklist = " + blackList + ", " +
                                            "blacklist_group_name = '" + blackListGroupName + "', " +
                                            "is_whitelist = " + whiteList + ", " +
                                            "whitelist_group_name = '" + whiteListGroupName + "', " +

                                            "status = " + status + ", " +
                                            "description = '" + description + "' " +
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
                    MainForm.configs.databaseConnection.ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', '" + MainForm.configs.currentUser.Name + "', '" + mota + "', '')");

                }
                else
                {
                    string mota = "xóa biển số đặc biệt " + vehicle.PlateNumber;
                    MainForm.configs.databaseConnection.ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss.000") + "', '" + MainForm.configs.currentUser.Login + "', '" + MainForm.configs.currentUser.Name + "', '" + mota + "', '')");

                }

                string commandString = "DELETE FROM tbl_vehicles WHERE ID = " + vehicle.ID + "";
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

        #region Lịch mở cửa

        public void LoadLichMoCuas()
        {
            lichMoCuas.Clear();

            try
            {
                DataTable dt = databaseConnection.GetTable("select * from tbl_door_schedules order by ID");
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dtr in dt.Rows)
                    {
                        LichMoCua lichMoCua = new LichMoCua();
                        lichMoCua.ID = Convert.ToInt32(dtr["id"].ToString());
                        lichMoCua.TenLich = dtr["name"].ToString();
                        lichMoCua.NgayGio = Convert.ToDateTime(dtr["created_at"].ToString());
                        lichMoCua.NguoiLapLich = dtr["created_by"].ToString();
                        lichMoCua.IsActive = Convert.ToBoolean(dtr["is_active"].ToString());
                        lichMoCua.GhiChu = dtr["note"].ToString();

                        #region lịch thứ 2
                        string thu2SQL = dtr["monday_schedule"].ToString();
                        if (thu2SQL != "" && thu2SQL.Contains("[") && thu2SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu2 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu2SQL);
                        }
                        #endregion
                        #region lịch thứ 3
                        string thu3SQL = dtr["tuesday_schedule"].ToString();
                        if (thu3SQL != "" && thu3SQL.Contains("[") && thu3SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu3 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu3SQL);
                        }
                        #endregion
                        #region lịch thứ 4
                        string thu4SQL = dtr["wednesday_schedule"].ToString();
                        if (thu4SQL != "" && thu4SQL.Contains("[") && thu4SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu4 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu4SQL);
                        }
                        #endregion
                        #region lịch thứ 5
                        string thu5SQL = dtr["thursday_schedule"].ToString();
                        if (thu5SQL != "" && thu5SQL.Contains("[") && thu5SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu5 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu5SQL);
                        }
                        #endregion
                        #region lịch thứ 6
                        string thu6SQL = dtr["friday_schedule"].ToString();
                        if (thu6SQL != "" && thu6SQL.Contains("[") && thu6SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu6 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu6SQL);
                        }
                        #endregion
                        #region lịch thứ 7
                        string thu7SQL = dtr["saturday_schedule"].ToString();
                        if (thu7SQL != "" && thu7SQL.Contains("[") && thu7SQL.Contains("]"))
                        {
                            lichMoCua.ListLichThu7 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu7SQL);
                        }
                        #endregion
                        #region lịch chủ nhật
                        string chuNhatSQL = dtr["sunday_schedule"].ToString();
                        if (chuNhatSQL != "" && chuNhatSQL.Contains("[") && chuNhatSQL.Contains("]"))
                        {
                            lichMoCua.ListLichChuNhat = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(chuNhatSQL);
                        }
                        #endregion

                        lichMoCuas.Add(lichMoCua);

                        if (lichMoCua.IsActive)
                        {
                            #region lịch Active
                            #region lịch thứ 2
                            //string thu2SQL = dtr["monday_schedule"].ToString();
                            if (thu2SQL != "" && thu2SQL.Contains("[") && thu2SQL.Contains("]"))
                            {
                                listLichThu2 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu2SQL);
                            }
                            #endregion
                            #region lịch thứ 3
                            //string thu3SQL = dtr["tuesday_schedule"].ToString();
                            if (thu3SQL != "" && thu3SQL.Contains("[") && thu3SQL.Contains("]"))
                            {
                                listLichThu3 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu3SQL);
                            }
                            #endregion
                            #region lịch thứ 4
                            //string thu4SQL = dtr["wednesday_schedule"].ToString();
                            if (thu4SQL != "" && thu4SQL.Contains("[") && thu4SQL.Contains("]"))
                            {
                                listLichThu4 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu4SQL);
                            }
                            #endregion
                            #region lịch thứ 5
                            //string thu5SQL = dtr["thursday_schedule"].ToString();
                            if (thu5SQL != "" && thu5SQL.Contains("[") && thu5SQL.Contains("]"))
                            {
                                listLichThu5 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu5SQL);
                            }
                            #endregion
                            #region lịch thứ 6
                            //string thu6SQL = dtr["friday_schedule"].ToString();
                            if (thu6SQL != "" && thu6SQL.Contains("[") && thu6SQL.Contains("]"))
                            {
                                listLichThu6 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu6SQL);
                            }
                            #endregion
                            #region lịch thứ 7
                            //string thu7SQL = dtr["saturday_schedule"].ToString();
                            if (thu7SQL != "" && thu7SQL.Contains("[") && thu7SQL.Contains("]"))
                            {
                                listLichThu7 = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(thu7SQL);
                            }
                            #endregion
                            #region lịch chủ nhật
                            //string chuNhatSQL = dtr["sunday_schedule"].ToString();
                            if (chuNhatSQL != "" && chuNhatSQL.Contains("[") && chuNhatSQL.Contains("]"))
                            {
                                listLichCN = JsonConvert.DeserializeObject<List<JsonLichMoCua>>(chuNhatSQL);
                            }
                            #endregion
                            #endregion
                        }
                    }

                    dt.Dispose();
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                logger.Error(ex.ToString());
            }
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
                Configuration.logger.Information(imgURL);
                //MessageBox.Show(imgURL + " " + ipMayXuLy + "=" + IPMayChu);
                if (ipMayXuLy == IPMayChu)
                {
                    string path = imgURL;
                    string path2 = path;
                    //Bitmap bmp = null;
                    //path = "D:\DuLieuAnhKM\2022_Thang_07\13_07_2022\Cam5\214441_889_Cam5BBAI.jpg0.jpg";
                    //path = "D:\DuLieuAnh\2022_Thang_07\13_07_2022\Cam5\214441_889_Cam5BBAI.jpg0.jpg";
                    if (ipMayXuLy != "" && ipMayXuLy != "127.0.0.1")
                    {
                        //string path1 = path.Substring(13);
                        path2 = path.Substring(13);

                        //if (char.IsDigit(path1[0]) || path.Contains("BienSoVideo"))
                        //    path2 = path1;


                        //string path2 = path.Replace("\\DuLieuAnh\\", ":85/");
                        path2 = "http://" + ipMayXuLy + ":85/" + path2;
                        //MessageBox.Show(path2);
                        //pic.LoadAsync(path2);
                        //MessageBox.Show(path2);
                        //if (isHienAnhAsyn)
                        //{
                        //    pic.LoadAsync(path2);
                        //}
                        //else
                        //{
                        Configuration.logger.Information(path2);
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


        //public void hienAnh(string path, PictureBox pic, string ipMayXuLy = "127.0.0.1")
        //{
        //    try
        //    {
        //        if (path != "")
        //        {
        //            pic.Load(path);
        //            ////Bitmap bmp = null;
        //            ////path = "D:\DuLieuAnhKM\2022_Thang_07\13_07_2022\Cam5\214441_889_Cam5BBAI.jpg0.jpg";
        //            ////path = "D:\DuLieuAnh\2022_Thang_07\13_07_2022\Cam5\214441_889_Cam5BBAI.jpg0.jpg";

        //            //string path1 = path.Substring(13);
        //            //string path2 = path.Substring(15);

        //            //if (char.IsDigit(path1[0]))
        //            //    path2 = path1;

        //            ////string path2 = path.Replace("\\DuLieuAnh\\", ":85/");
        //            //path2 = "http://" + ipMayXuLy + ":85/" + path2;
        //            ////pic.LoadAsync(path2);
        //            ////MessageBox.Show(path2);
        //            //pic.Load(path2);
        //            ////MessageBox.Show(path2);
        //            ////bmp = DownloadImage(path2, "", "");

        //            ////SetImagePictureBox(pic, bmp);
        //        }
        //        else
        //            SetImagePictureBox(pic, null);
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.Error(ex.ToString());
        //    }
        //}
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

                    //string path2 = path.Replace("\\DuLieuAnh\\", ":85/");
                    path2 = "http://" + ipMayXuLy + ":85/" + path2;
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
                        path2 = "http://" + ipMayXuLy + ":85/" + path2;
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
                LoadCameraConfigFile();
                LoadDiemGS();

                LoadAppSettingFile();
                LoadOptions();

                LoadUsers();
                LoadNhanviens();
                LoadVehicle();
                LoadCompanyInfo();
                LoadLichMoCuas();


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

        public async Task hienAnh(string path, PictureBox pic, string ipMayXuLy = "127.0.0.1")
        {
            Action myaction = () => {
                try
                {
                    if (path != "" && path.Length > 15)
                    {
                        string path2 = path;
                        ////Bitmap bmp = null;
                        ////path = "D:\DuLieuAnhKM\2022_Thang_07\13_07_2022\Cam5\214441_889_Cam5BBAI.jpg0.jpg";
                        ////path = "D:\DuLieuAnh\2022_Thang_07\13_07_2022\Cam5\214441_889_Cam5BBAI.jpg0.jpg";

                        //string path1 = path.Substring(13);
                        //string path2 = path.Substring(15);

                        //if (char.IsDigit(path1[0]) || path.Contains("BienSoVideo"))
                        //    path2 = path1;


                        ////string path2 = path.Replace("\\DuLieuAnh\\", ":85/");
                        //path2 = "http://" + ipMayXuLy + ":85/" + path2;
                        ////pic.LoadAsync(path2);
                        ////MessageBox.Show(path2);
                        ////if (isHienAnhAsyn)
                        ////{
                        ////    pic.LoadAsync(path2);
                        ////}
                        ////else
                        ////{
                        Configuration.logger.Information(path2);
                        pic.Load(path2);

                        //}
                        //MessageBox.Show(path2);
                        //bmp = DownloadImage(path2, "", "");

                        //SetImagePictureBox(pic, bmp);

                        //pic.Load(path);
                    }
                    else
                        SetImagePictureBox(pic, null);
                }
                catch (Exception ex)
                {
                    logger.Error("hienAnh " + ex.ToString());
                }
            };
            Task task = new Task(myaction);
            task.Start();

            await task;

        }
    }
}
